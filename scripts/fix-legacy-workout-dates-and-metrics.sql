-- Fix legacy workout migration for UserId=2 -> Dmitry Ivanov
-- 1) WorkoutDate from Body text (DD.MM.YYYY) instead of import date
-- 2) Activity items for all child types (0,1,4,8,9) and parent-only workouts
-- 3) Duration/distance from linked DeviceData
-- Safe to re-run: rebuilds activity items only for legacy-mapped sessions

SET statement_timeout = 0;

BEGIN;

CREATE TEMP TABLE legacy_activity_map ON COMMIT DROP AS
SELECT
    l."ActivityId" AS legacy_activity_id,
    s."Id" AS new_activity_id
FROM legacy_mssql."Activity" l
JOIN sport.activities s ON lower(trim(s."Name")) = lower(trim(l."Name"));

CREATE TEMP TABLE legacy_workout_fix ON COMMIT DROP AS
SELECT
    m.workout_session_id,
    p."Id" AS legacy_comment_id,
    p."Date" AS parent_ts,
    NULLIF(trim(p."Body"), '') AS parent_body,
    COALESCE(
        CASE
            WHEN p."Body" ~ '^\d{2}\.\d{2}\.\d{4}'
                THEN make_date(
                    (regexp_match(p."Body", '^(\d{2})\.(\d{2})\.(\d{4})'))[3]::int,
                    (regexp_match(p."Body", '^(\d{2})\.(\d{2})\.(\d{4})'))[2]::int,
                    (regexp_match(p."Body", '^(\d{2})\.(\d{2})\.(\d{4})'))[1]::int
                )
        END,
        CASE
            WHEN p."Body" ~ '\d{4}-\d{2}-\d{2}'
                THEN (substring(p."Body" FROM '(\d{4}-\d{2}-\d{2})'))::date
        END,
        child_start.start_date,
        p."Date"::date
    ) AS workout_date,
    COALESCE(
        CASE
            WHEN p."Body" ~ '^\d{2}\.\d{2}\.\d{4}\s+\d{1,2}:\d{2}'
                THEN (regexp_match(p."Body", '^\d{2}\.\d{2}\.\d{4}\s+(\d{1,2})'))[1]::int
        END,
        CASE
            WHEN p."Body" ~ '^\d{2}\.\d{2}\.\d{4}\s+\d{1,2}:\d{2}:\d{2}'
                THEN (regexp_match(p."Body", '^\d{2}\.\d{2}\.\d{4}\s+(\d{1,2})'))[1]::int
        END,
        EXTRACT(HOUR FROM p."Date")::int
    ) AS workout_hour
FROM sport._migration_legacy_workout_map m
JOIN legacy_mssql."Comment" p ON p."Id" = m.legacy_comment_id
LEFT JOIN LATERAL (
    SELECT MIN(dd."Start"::date) AS start_date
    FROM legacy_mssql."Comment" c
    JOIN legacy_mssql."DeviceData" dd ON dd."CommentId" = c."Id"
    WHERE c."ParentId" = p."Id" AND NOT c."IsDeleted" AND dd."Start" IS NOT NULL
) child_start ON true
WHERE p."UserId" = 2
  AND p."TypeId" = 6
  AND NOT p."IsDeleted";

UPDATE sport.workout_sessions ws
SET
    "WorkoutDate" = f.workout_date,
    "DayTime" = CASE
        WHEN f.workout_hour BETWEEN 6 AND 11 THEN 0
        WHEN f.workout_hour BETWEEN 12 AND 16 THEN 2
        WHEN f.workout_hour BETWEEN 17 AND 20 THEN 1
        ELSE 3
    END,
    "UpdatedAt" = NOW()
FROM legacy_workout_fix f
WHERE ws."Id" = f.workout_session_id
  AND (
      ws."WorkoutDate" IS DISTINCT FROM f.workout_date
      OR ws."DayTime" IS DISTINCT FROM CASE
          WHEN f.workout_hour BETWEEN 6 AND 11 THEN 0
          WHEN f.workout_hour BETWEEN 12 AND 16 THEN 2
          WHEN f.workout_hour BETWEEN 17 AND 20 THEN 1
          ELSE 3
      END
  );

DELETE FROM sport.workout_activity_items wai
USING sport._migration_legacy_workout_map m
WHERE wai."WorkoutSessionId" = m.workout_session_id;

INSERT INTO sport.workout_activity_items (
    "Id",
    "WorkoutSessionId",
    "SortOrder",
    "ActivityId",
    "PlaceTitle",
    "ValuePlanMeters",
    "ValueFactMeters",
    "DurationPlanSeconds",
    "DurationFactSeconds"
)
SELECT
    gen_random_uuid(),
    src.workout_session_id,
    src.sort_order,
    src.activity_id,
    src.place_title,
    0,
    src.value_fact_meters,
    0,
    src.duration_fact_seconds
FROM (
    SELECT
        f.workout_session_id,
        row_number() OVER (PARTITION BY f.workout_session_id ORDER BY src_kind, src_id) - 1 AS sort_order,
        COALESCE(
            lam.new_activity_id,
            CASE
                WHEN src_body ILIKE '%swim%' THEN 3
                WHEN src_body ILIKE '%bike%' OR src_body ILIKE '%biking%' OR src_body ILIKE '%велосипед%' THEN 2
                WHEN src_body ILIKE '%gym%' OR src_body ILIKE '%strength%' THEN 4
                WHEN src_body ILIKE '%rest%' OR src_body ILIKE '%отдых%' THEN 8
                ELSE 1
            END
        ) AS activity_id,
        NULLIF(trim(LEFT(src_body, 256)), '') AS place_title,
        COALESCE(dd."Distance"::bigint, 0) AS value_fact_meters,
        CASE
            WHEN dd."Duration" IS NULL THEN 0
            WHEN dd."Duration" > 864000 THEN (dd."Duration" / 1000)::integer
            ELSE dd."Duration"::integer
        END AS duration_fact_seconds,
        src_kind,
        src_id
    FROM legacy_workout_fix f
    JOIN legacy_mssql."Comment" p ON p."Id" = f.legacy_comment_id
    LEFT JOIN legacy_mssql."Comment" c
        ON c."ParentId" = p."Id"
       AND NOT c."IsDeleted"
       AND c."TypeId" IN (0, 1, 4, 8, 9)
    LEFT JOIN legacy_mssql."DeviceData" dd ON dd."CommentId" = c."Id"
    LEFT JOIN legacy_activity_map lam ON lam.legacy_activity_id = dd."Activityid"
    CROSS JOIN LATERAL (
        SELECT
            COALESCE(c."Id", p."Id") AS src_id,
            COALESCE(NULLIF(trim(c."Body"), ''), f.parent_body, '') AS src_body,
            CASE WHEN c."Id" IS NULL THEN 1 ELSE 0 END AS src_kind
    ) src
    WHERE c."Id" IS NOT NULL
       OR NOT EXISTS (
           SELECT 1
           FROM legacy_mssql."Comment" child
           WHERE child."ParentId" = p."Id"
             AND NOT child."IsDeleted"
             AND child."TypeId" IN (0, 1, 4, 8, 9)
       )
) src;

COMMIT;

SELECT 'workout_sessions' AS entity, COUNT(*) AS total
FROM sport.workout_sessions
WHERE "UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
UNION ALL
SELECT 'workout_activity_items', COUNT(*)
FROM sport.workout_activity_items wai
JOIN sport.workout_sessions ws ON ws."Id" = wai."WorkoutSessionId"
WHERE ws."UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
UNION ALL
SELECT 'items_with_duration', COUNT(*)
FROM sport.workout_activity_items wai
JOIN sport.workout_sessions ws ON ws."Id" = wai."WorkoutSessionId"
WHERE ws."UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
  AND wai."DurationFactSeconds" > 0
UNION ALL
SELECT 'items_with_distance', COUNT(*)
FROM sport.workout_activity_items wai
JOIN sport.workout_sessions ws ON ws."Id" = wai."WorkoutSessionId"
WHERE ws."UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
  AND wai."ValueFactMeters" > 0
UNION ALL
SELECT 'aug30_2011_sessions', COUNT(*)
FROM sport.workout_sessions
WHERE "UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
  AND "WorkoutDate" = '2011-08-30'
UNION ALL
SELECT 'mar_apr_2011_sessions', COUNT(*)
FROM sport.workout_sessions
WHERE "UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
  AND "WorkoutDate" BETWEEN '2011-03-01' AND '2011-04-30';
