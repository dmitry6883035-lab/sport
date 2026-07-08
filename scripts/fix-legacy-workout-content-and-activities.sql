-- Fix legacy workout migration for UserId=2 -> Dmitry Ivanov
-- 1) Rebuild activity items with correct sport types and metrics (CommentId + WorkoutId DeviceData)
-- 2) Enrich Description from child PlaceTitle when parent body is date-only
-- 3) Remove ghost sessions that were empty in legacy
-- Safe to re-run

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
    NULLIF(trim(p."Body"), '') AS parent_body
FROM sport._migration_legacy_workout_map m
JOIN legacy_mssql."Comment" p ON p."Id" = m.legacy_comment_id
WHERE p."UserId" = 2
  AND p."TypeId" = 6
  AND NOT p."IsDeleted";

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
                WHEN src_body ~* '\s-\s*swim\s*-' OR src_body ILIKE '%swim%' OR src_body ILIKE '%плава%'
                    OR src_body ILIKE '%брасс%' OR src_body ILIKE '%спина%' OR src_body ILIKE '%в/с%'
                    OR src_body ILIKE '%ласт%' OR src_body ILIKE '%pool%' THEN 3
                WHEN src_body ~* '\s-\s*bike\s*-' OR src_body ILIKE '%bike%' OR src_body ILIKE '%biking%'
                    OR src_body ILIKE '%велосипед%' OR src_body ILIKE '%проехал%' OR src_body ILIKE '%катал%'
                    OR src_body ILIKE '%велo%' OR src_body ILIKE '%эллипс%' THEN 2
                WHEN src_body ~* '\s-\s*run\s*-' OR src_body ILIKE '%run%' OR src_body ILIKE '%бег%' THEN 1
                WHEN src_body ~* '\s-\s*gym\s*-' OR src_body ILIKE '%gym%' OR src_body ILIKE '%strength%'
                    OR src_body ILIKE '%силов%' OR src_body ILIKE '%зал%' THEN 4
                WHEN src_body ~* '\s-\s*ski(?:ing)?\s*-' OR src_body ILIKE '%ski%' OR src_body ILIKE '%лыж%' THEN 9
                WHEN src_body ILIKE '%rest%' OR src_body ILIKE '%отдых%' THEN 8
                WHEN src_body ILIKE '%yoga%' OR src_body ILIKE '%йога%' THEN 5
                ELSE 1
            END
        ) AS activity_id,
        NULLIF(trim(LEFT(src_body, 256)), '') AS place_title,
        COALESCE(dd_comment."Distance", dd_workout."Distance", 0)::bigint AS value_fact_meters,
        CASE
            WHEN COALESCE(dd_comment."Duration", dd_workout."Duration") IS NULL THEN 0
            WHEN COALESCE(dd_comment."Duration", dd_workout."Duration") > 864000
                THEN (COALESCE(dd_comment."Duration", dd_workout."Duration") / 1000)::integer
            ELSE COALESCE(dd_comment."Duration", dd_workout."Duration")::integer
        END AS duration_fact_seconds,
        src_kind,
        src_id
    FROM legacy_workout_fix f
    JOIN legacy_mssql."Comment" p ON p."Id" = f.legacy_comment_id
    LEFT JOIN legacy_mssql."Comment" c
        ON c."ParentId" = p."Id"
       AND NOT c."IsDeleted"
       AND c."TypeId" IN (0, 1, 4, 8, 9)
    LEFT JOIN LATERAL (
        SELECT dd.*
        FROM legacy_mssql."DeviceData" dd
        WHERE dd."CommentId" = c."Id"
        ORDER BY dd."Id"
        LIMIT 1
    ) dd_comment ON true
    LEFT JOIN LATERAL (
        SELECT dd.*
        FROM legacy_mssql."DeviceData" dd
        WHERE dd."WorkoutId" = p."Id"
          AND c."Id" IS NULL
        ORDER BY dd."Id"
        LIMIT 1
    ) dd_workout ON true
    LEFT JOIN legacy_activity_map lam
        ON lam.legacy_activity_id = COALESCE(dd_comment."Activityid", dd_workout."Activityid")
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

UPDATE sport.workout_activity_items wai
SET
    "ValueFactMeters" = dd."Distance"::bigint,
    "DurationFactSeconds" = CASE
        WHEN dd."Duration" IS NULL THEN 0
        WHEN dd."Duration" > 864000 THEN (dd."Duration" / 1000)::integer
        ELSE dd."Duration"::integer
    END,
    "ActivityId" = COALESCE(
        lam.new_activity_id,
        wai."ActivityId"
    )
FROM sport._migration_legacy_workout_map m
JOIN legacy_mssql."Comment" p ON p."Id" = m.legacy_comment_id
JOIN sport.workout_sessions ws ON ws."Id" = m.workout_session_id
JOIN LATERAL (
    SELECT dd.*
    FROM legacy_mssql."DeviceData" dd
    WHERE dd."WorkoutId" = p."Id"
      AND (dd."Duration" IS NOT NULL OR dd."Distance" IS NOT NULL)
    ORDER BY dd."Id"
    LIMIT 1
) dd ON true
LEFT JOIN legacy_activity_map lam ON lam.legacy_activity_id = dd."Activityid"
WHERE wai."WorkoutSessionId" = m.workout_session_id
  AND wai."SortOrder" = 0
  AND wai."DurationFactSeconds" = 0
  AND wai."ValueFactMeters" = 0;

UPDATE sport.workout_sessions ws
SET
    "Description" = LEFT(enriched.combined_text, 2000),
    "UpdatedAt" = NOW()
FROM (
    SELECT
        ws2."Id" AS workout_session_id,
        CASE
            WHEN ws2."Description" ~ '^\d{2}\.\d{2}\.\d{4}(\s+\d{1,2}:\d{2}(:\d{2})?)?\s*$'
                OR COALESCE(length(trim(ws2."Description")), 0) <= 12
            THEN COALESCE(
                NULLIF(trim(string_agg(DISTINCT NULLIF(trim(wai."PlaceTitle"), ''), E'\n')), ''),
                NULLIF(trim(ws2."Description"), '')
            )
            ELSE ws2."Description"
        END AS combined_text
    FROM sport.workout_sessions ws2
    JOIN sport._migration_legacy_workout_map m ON m.workout_session_id = ws2."Id"
    LEFT JOIN sport.workout_activity_items wai ON wai."WorkoutSessionId" = ws2."Id"
    GROUP BY ws2."Id", ws2."Description"
) enriched
WHERE ws."Id" = enriched.workout_session_id
  AND enriched.combined_text IS NOT NULL
  AND enriched.combined_text IS DISTINCT FROM ws."Description";

CREATE TEMP TABLE ghost_workout_sessions ON COMMIT DROP AS
SELECT m.workout_session_id
FROM sport._migration_legacy_workout_map m
JOIN legacy_mssql."Comment" p ON p."Id" = m.legacy_comment_id
WHERE COALESCE(NULLIF(trim(p."Body"), ''), '') = ''
  AND NOT EXISTS (
      SELECT 1
      FROM legacy_mssql."Comment" c
      WHERE c."ParentId" = p."Id"
        AND NOT c."IsDeleted"
        AND NULLIF(trim(c."Body"), '') IS NOT NULL
  )
  AND NOT EXISTS (
      SELECT 1
      FROM legacy_mssql."DeviceData" dd
      WHERE dd."WorkoutId" = p."Id"
  );

DELETE FROM sport.workout_activity_items wai
USING ghost_workout_sessions g
WHERE wai."WorkoutSessionId" = g.workout_session_id;

DELETE FROM sport.workout_sessions ws
USING ghost_workout_sessions g
WHERE ws."Id" = g.workout_session_id;

COMMIT;

SELECT 'workout_sessions' AS entity, COUNT(*) AS total
FROM sport.workout_sessions
WHERE "UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
UNION ALL
SELECT 'date_only_desc', COUNT(*)
FROM sport.workout_sessions
WHERE "UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
  AND "Description" ~ '^\d{2}\.\d{2}\.\d{4}(\s+\d{1,2}:\d{2}(:\d{2})?)?\s*$'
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
SELECT 'run_items', COUNT(*)
FROM sport.workout_activity_items wai
JOIN sport.workout_sessions ws ON ws."Id" = wai."WorkoutSessionId"
WHERE ws."UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
  AND wai."ActivityId" = 1
UNION ALL
SELECT 'swim_items', COUNT(*)
FROM sport.workout_activity_items wai
JOIN sport.workout_sessions ws ON ws."Id" = wai."WorkoutSessionId"
WHERE ws."UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
  AND wai."ActivityId" = 3
UNION ALL
SELECT 'bike_items', COUNT(*)
FROM sport.workout_activity_items wai
JOIN sport.workout_sessions ws ON ws."Id" = wai."WorkoutSessionId"
WHERE ws."UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
  AND wai."ActivityId" = 2;
