-- One-time migration: legacy_mssql UserId=2 -> sport.users Dmitry Ivanov
-- Target: b4c6abaa-b33f-4bca-b1e1-09732b763d6d (dmitryaivanov@yandex.ru)
-- Idempotent: safe to re-run (skips already mapped legacy workout comments)

BEGIN;

CREATE TABLE IF NOT EXISTS sport._migration_legacy_workout_map (
    legacy_comment_id integer PRIMARY KEY,
    workout_session_id uuid NOT NULL UNIQUE
);

CREATE TEMP TABLE legacy_activity_map ON COMMIT DROP AS
SELECT
    l."ActivityId" AS legacy_activity_id,
    s."Id" AS new_activity_id
FROM legacy_mssql."Activity" l
JOIN sport.activities s ON lower(trim(s."Name")) = lower(trim(l."Name"));

INSERT INTO sport._migration_legacy_workout_map (legacy_comment_id, workout_session_id)
SELECT
    p."Id",
    gen_random_uuid()
FROM legacy_mssql."Comment" p
WHERE p."UserId" = 2
  AND p."TypeId" = 6
  AND NOT p."IsDeleted"
  AND NOT EXISTS (
      SELECT 1
      FROM sport._migration_legacy_workout_map m
      WHERE m.legacy_comment_id = p."Id"
  );

INSERT INTO sport.workout_sessions (
    "Id",
    "UserId",
    "CalendarId",
    "WorkoutDate",
    "DayTime",
    "Description",
    "PreActivityComment",
    "PostActivityComment",
    "Tags",
    "CreatedAt",
    "UpdatedAt"
)
SELECT
    m.workout_session_id,
    'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid,
    2,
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
        p."Date"::date
    ),
    CASE
        WHEN COALESCE(
            CASE
                WHEN p."Body" ~ '^\d{2}\.\d{2}\.\d{4}\s+\d{1,2}:\d{2}'
                    THEN (regexp_match(p."Body", '^\d{2}\.\d{2}\.\d{4}\s+(\d{1,2})'))[1]::int
            END,
            EXTRACT(HOUR FROM p."Date")::int
        ) BETWEEN 6 AND 11 THEN 0
        WHEN COALESCE(
            CASE
                WHEN p."Body" ~ '^\d{2}\.\d{2}\.\d{4}\s+\d{1,2}:\d{2}'
                    THEN (regexp_match(p."Body", '^\d{2}\.\d{2}\.\d{4}\s+(\d{1,2})'))[1]::int
            END,
            EXTRACT(HOUR FROM p."Date")::int
        ) BETWEEN 12 AND 16 THEN 2
        WHEN COALESCE(
            CASE
                WHEN p."Body" ~ '^\d{2}\.\d{2}\.\d{4}\s+\d{1,2}:\d{2}'
                    THEN (regexp_match(p."Body", '^\d{2}\.\d{2}\.\d{4}\s+(\d{1,2})'))[1]::int
            END,
            EXTRACT(HOUR FROM p."Date")::int
        ) BETWEEN 17 AND 20 THEN 1
        ELSE 3
    END,
    NULLIF(trim(p."Body"), ''),
    NULL,
    NULL,
    NULL,
    p."Date",
    p."Date"
FROM legacy_mssql."Comment" p
JOIN sport._migration_legacy_workout_map m ON m.legacy_comment_id = p."Id"
WHERE NOT EXISTS (
    SELECT 1
    FROM sport.workout_sessions ws
    WHERE ws."Id" = m.workout_session_id
);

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
        m.workout_session_id,
        row_number() OVER (PARTITION BY m.workout_session_id ORDER BY src_kind, src_id) - 1 AS sort_order,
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
    FROM legacy_mssql."Comment" p
    JOIN sport._migration_legacy_workout_map m ON m.legacy_comment_id = p."Id"
    LEFT JOIN legacy_mssql."Comment" c
        ON c."ParentId" = p."Id"
       AND NOT c."IsDeleted"
       AND c."TypeId" IN (0, 1, 4, 8, 9)
    LEFT JOIN legacy_mssql."DeviceData" dd ON dd."CommentId" = c."Id"
    LEFT JOIN legacy_activity_map lam ON lam.legacy_activity_id = dd."Activityid"
    CROSS JOIN LATERAL (
        SELECT
            COALESCE(c."Id", p."Id") AS src_id,
            COALESCE(NULLIF(trim(c."Body"), ''), NULLIF(trim(p."Body"), ''), '') AS src_body,
            CASE WHEN c."Id" IS NULL THEN 1 ELSE 0 END AS src_kind
    ) src
    WHERE p."UserId" = 2
      AND p."TypeId" = 6
      AND (
          c."Id" IS NOT NULL
          OR NOT EXISTS (
              SELECT 1
              FROM legacy_mssql."Comment" child
              WHERE child."ParentId" = p."Id"
                AND NOT child."IsDeleted"
                AND child."TypeId" IN (0, 1, 4, 8, 9)
          )
      )
      AND NOT EXISTS (
          SELECT 1
          FROM sport.workout_activity_items wai
          WHERE wai."WorkoutSessionId" = m.workout_session_id
      )
) src;

CREATE TABLE IF NOT EXISTS sport._migration_legacy_coach_note_map (
    legacy_coach_note_id integer PRIMARY KEY,
    coach_note_id uuid NOT NULL UNIQUE
);

INSERT INTO sport._migration_legacy_coach_note_map (legacy_coach_note_id, coach_note_id)
SELECT
    n."Id",
    gen_random_uuid()
FROM legacy_mssql."CoachNote" n
WHERE n."UserId" = 2
  AND NOT EXISTS (
      SELECT 1
      FROM sport._migration_legacy_coach_note_map m
      WHERE m.legacy_coach_note_id = n."Id"
  );

INSERT INTO sport.coach_notes (
    "Id",
    "UserId",
    "CreatorId",
    "Start",
    "End",
    "Message",
    "Type",
    "CreatedAt",
    "UpdatedAt"
)
SELECT
    m.coach_note_id,
    'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid,
    'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid,
    COALESCE(n."Date1"::date, n."Date2"::date, CURRENT_DATE),
    CASE
        WHEN n."Date2" IS NOT NULL AND n."Date2"::date <> COALESCE(n."Date1"::date, n."Date2"::date)
            THEN n."Date2"::date
        ELSE NULL
    END,
    COALESCE(NULLIF(trim(n."Message"), ''), '(legacy note)'),
    0,
    COALESCE(n."Date1", n."Date2", NOW()),
    COALESCE(n."Date2", n."Date1")
FROM legacy_mssql."CoachNote" n
JOIN sport._migration_legacy_coach_note_map m ON m.legacy_coach_note_id = n."Id"
WHERE NOT EXISTS (
    SELECT 1
    FROM sport.coach_notes cn
    WHERE cn."Id" = m.coach_note_id
);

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
SELECT 'coach_notes', COUNT(*)
FROM sport.coach_notes
WHERE "UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid;
