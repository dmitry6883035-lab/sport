-- One-time migration (part 2): remaining legacy UserId=2 data -> sport schema
-- Target: b4c6abaa-b33f-4bca-b1e1-09732b763d6d (dmitryaivanov@yandex.ru)
-- Requires part 1: migrate-legacy-user-2-to-dmitry.sql
-- Idempotent: safe to re-run

SET statement_timeout = 0;
SET lock_timeout = 0;

BEGIN;

CREATE TABLE IF NOT EXISTS sport._migration_legacy_user_map (
    legacy_user_id integer PRIMARY KEY,
    user_id uuid NOT NULL
);

INSERT INTO sport._migration_legacy_user_map (legacy_user_id, user_id)
VALUES (2, 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid)
ON CONFLICT (legacy_user_id) DO NOTHING;

CREATE TABLE IF NOT EXISTS sport._migration_legacy_comment_map (
    legacy_comment_id integer PRIMARY KEY,
    comment_id uuid NOT NULL UNIQUE
);

INSERT INTO sport._migration_legacy_comment_map (legacy_comment_id, comment_id)
SELECT c."Id", c."GUID"::uuid
FROM legacy_mssql."Comment" c
WHERE c."UserId" = 2
   OR c."Id" IN (
       SELECT "ParentId"
       FROM legacy_mssql."Comment"
       WHERE "UserId" = 2 AND "ParentId" IS NOT NULL
       UNION
       SELECT "RootId"
       FROM legacy_mssql."Comment"
       WHERE "UserId" = 2 AND "RootId" IS NOT NULL
   )
ON CONFLICT (legacy_comment_id) DO NOTHING;

INSERT INTO sport.comments (
    "Id",
    "UserId",
    "Date",
    "Body",
    "Type",
    "IsDeleted",
    "ParentId",
    "RootId"
)
SELECT
    cm.comment_id,
    'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid,
    c."Date" AT TIME ZONE 'UTC',
    LEFT(c."Body", 4000),
    c."TypeId",
    c."IsDeleted",
    NULL,
    NULL
FROM legacy_mssql."Comment" c
JOIN sport._migration_legacy_comment_map cm ON cm.legacy_comment_id = c."Id"
WHERE NOT EXISTS (
    SELECT 1 FROM sport.comments sc WHERE sc."Id" = cm.comment_id
);

UPDATE sport.comments sc
SET "ParentId" = pm.comment_id
FROM sport._migration_legacy_comment_map cm
JOIN legacy_mssql."Comment" c ON c."Id" = cm.legacy_comment_id
JOIN sport._migration_legacy_comment_map pm ON pm.legacy_comment_id = c."ParentId"
WHERE sc."Id" = cm.comment_id
  AND c."ParentId" IS NOT NULL
  AND (sc."ParentId" IS DISTINCT FROM pm.comment_id);

UPDATE sport.comments sc
SET "RootId" = rm.comment_id
FROM sport._migration_legacy_comment_map cm
JOIN legacy_mssql."Comment" c ON c."Id" = cm.legacy_comment_id
JOIN sport._migration_legacy_comment_map rm ON rm.legacy_comment_id = c."RootId"
WHERE sc."Id" = cm.comment_id
  AND c."RootId" IS NOT NULL
  AND (sc."RootId" IS DISTINCT FROM rm.comment_id);

CREATE TABLE IF NOT EXISTS sport._migration_legacy_file_map (
    legacy_file_id integer PRIMARY KEY,
    stored_file_id uuid NOT NULL UNIQUE
);

INSERT INTO sport._migration_legacy_file_map (legacy_file_id, stored_file_id)
SELECT DISTINCT ids.file_id, gen_random_uuid()
FROM (
    SELECT NULLIF(fi."FileId", '')::integer AS file_id
    FROM legacy_mssql."FileInfo" fi
    WHERE fi."UserId" = 2
       OR fi."CommentId" IN (SELECT legacy_comment_id FROM sport._migration_legacy_comment_map)
    UNION
    SELECT dd."FileId"
    FROM legacy_mssql."DeviceData" dd
    WHERE (
        dd."CommentId" IN (SELECT legacy_comment_id FROM sport._migration_legacy_comment_map)
        OR dd."WorkoutId" IN (SELECT legacy_comment_id FROM sport._migration_legacy_workout_map)
    )
    AND dd."FileId" IS NOT NULL
) ids
JOIN legacy_mssql."File" f ON f."Id" = ids.file_id
WHERE ids.file_id IS NOT NULL
  AND NOT EXISTS (
      SELECT 1
      FROM sport._migration_legacy_file_map fm
      WHERE fm.legacy_file_id = ids.file_id
  );

CREATE TEMP TABLE legacy_activity_map ON COMMIT DROP AS
SELECT
    l."ActivityId" AS legacy_activity_id,
    s."Id" AS new_activity_id
FROM legacy_mssql."Activity" l
JOIN sport.activities s ON lower(trim(s."Name")) = lower(trim(l."Name"));

INSERT INTO sport.stored_files (
    "Id",
    "StorageKey",
    "UserId",
    "CommentId",
    "CreatedAt",
    "MimeType",
    "Name",
    "Extension",
    "ContentLength",
    "FileType",
    "Body"
)
SELECT
    fm.stored_file_id,
    'legacy-file-' || fm.legacy_file_id::text,
    'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid,
    cm.comment_id,
    COALESCE(fi."Date", NOW()) AT TIME ZONE 'UTC',
    COALESCE(NULLIF(trim(fi."MimeType"), ''), 'application/octet-stream'),
    COALESCE(NULLIF(trim(fi."Name"), ''), 'legacy-file-' || fm.legacy_file_id::text),
    COALESCE(NULLIF(trim(fi."Extension"), ''), NULLIF(trim(f."Extension"), ''), 'bin'),
    COALESCE(fi."ContentLength", length(f."Body"), 0),
    CASE
        WHEN COALESCE(fi."MimeType", '') ILIKE 'image/%' THEN 1
        ELSE 0
    END,
    f."Body"
FROM sport._migration_legacy_file_map fm
JOIN legacy_mssql."File" f ON f."Id" = fm.legacy_file_id
LEFT JOIN LATERAL (
    SELECT fi.*
    FROM legacy_mssql."FileInfo" fi
    WHERE NULLIF(fi."FileId", '')::integer = fm.legacy_file_id
    ORDER BY fi."Id"
    LIMIT 1
) fi ON true
LEFT JOIN sport._migration_legacy_comment_map cm ON cm.legacy_comment_id = fi."CommentId"
WHERE NOT EXISTS (
    SELECT 1 FROM sport.stored_files sf WHERE sf."Id" = fm.stored_file_id
);

CREATE TABLE IF NOT EXISTS sport._migration_legacy_device_data_map (
    legacy_device_data_id integer PRIMARY KEY,
    device_data_id uuid NOT NULL UNIQUE
);

INSERT INTO sport._migration_legacy_device_data_map (legacy_device_data_id, device_data_id)
SELECT dd."Id", gen_random_uuid()
FROM legacy_mssql."DeviceData" dd
WHERE (
    dd."CommentId" IN (SELECT "Id" FROM legacy_mssql."Comment" WHERE "UserId" = 2)
    OR dd."WorkoutId" IN (SELECT "Id" FROM legacy_mssql."Comment" WHERE "UserId" = 2)
)
ON CONFLICT (legacy_device_data_id) DO NOTHING;

INSERT INTO sport.device_data (
    "Id",
    "UserId",
    "DeviceId",
    "ActivityId",
    "WorkoutSessionId",
    "StoredFileId",
    "CommentRootId",
    "FileName",
    "LoadTime",
    "Note",
    "ActivitySport",
    "DeviceFileId",
    "Start",
    "DurationSeconds",
    "DistanceMeters",
    "Status"
)
SELECT
    dm.device_data_id,
    'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid,
    dd."DeviceId",
    lam.new_activity_id,
    wm.workout_session_id,
    sf."Id",
    cr.comment_id,
    COALESCE(NULLIF(trim(dd."FileName"), ''), 'legacy-device-' || dd."Id"::text),
    dd."LoadTime" AT TIME ZONE 'UTC',
    dd."Note",
    dd."ActivitySport",
    dd."DeviceFileId",
    dd."Start" AT TIME ZONE 'UTC',
    CASE
        WHEN dd."Duration" IS NULL THEN NULL
        WHEN dd."Duration" > 864000 THEN dd."Duration" / 1000
        ELSE dd."Duration"
    END,
    dd."Distance",
    COALESCE(dd."Status", 0)
FROM legacy_mssql."DeviceData" dd
JOIN sport._migration_legacy_device_data_map dm ON dm.legacy_device_data_id = dd."Id"
LEFT JOIN sport._migration_legacy_workout_map wm ON wm.legacy_comment_id = dd."WorkoutId"
LEFT JOIN sport._migration_legacy_file_map fm ON fm.legacy_file_id = dd."FileId"
LEFT JOIN sport.stored_files sf ON sf."Id" = fm.stored_file_id
LEFT JOIN sport._migration_legacy_comment_map cr ON cr.legacy_comment_id = dd."CommentId"
LEFT JOIN legacy_activity_map lam ON lam.legacy_activity_id = dd."Activityid"
WHERE NOT EXISTS (
    SELECT 1 FROM sport.device_data sd WHERE sd."Id" = dm.device_data_id
);

CREATE TABLE IF NOT EXISTS sport._migration_legacy_lap_map (
    legacy_lap_id integer PRIMARY KEY,
    lap_id uuid NOT NULL UNIQUE
);

INSERT INTO sport._migration_legacy_lap_map (legacy_lap_id, lap_id)
SELECT dl."Id", gen_random_uuid()
FROM legacy_mssql."DeviceDataLap" dl
JOIN sport._migration_legacy_device_data_map dm ON dm.legacy_device_data_id = dl."DeviceDataId"
ON CONFLICT (legacy_lap_id) DO NOTHING;

INSERT INTO sport.device_data_laps (
    "Id",
    "DeviceDataId",
    "StartTime",
    "TotalTimeSeconds",
    "DistanceMeters",
    "MaximumSpeed",
    "Calories",
    "AverageHeartRateBpm",
    "MaximumHeartRateBpm"
)
SELECT
    lm.lap_id,
    dm.device_data_id,
    dl."StartTime" AT TIME ZONE 'UTC',
    dl."TotalTimeSeconds",
    dl."DistanceMeters",
    dl."MaximumSpeed",
    dl."Calories",
    dl."AverageHeartRateBpm",
    dl."MaximumHeartRateBpm"
FROM legacy_mssql."DeviceDataLap" dl
JOIN sport._migration_legacy_lap_map lm ON lm.legacy_lap_id = dl."Id"
JOIN sport._migration_legacy_device_data_map dm ON dm.legacy_device_data_id = dl."DeviceDataId"
WHERE NOT EXISTS (
    SELECT 1 FROM sport.device_data_laps sdl WHERE sdl."Id" = lm.lap_id
);

INSERT INTO sport.device_data_track_points (
    "Id",
    "DeviceDataLapId",
    "Time",
    "LatitudeDegrees",
    "LongitudeDegrees",
    "AltitudeMeters",
    "DistanceMeters",
    "HeartRateBpm",
    "Cadence",
    "Power",
    "Speed",
    "Interval"
)
SELECT
    gen_random_uuid(),
    lm.lap_id,
    dt."Time" AT TIME ZONE 'UTC',
    dt."LatitudeDegrees",
    dt."LongitudeDegrees",
    dt."AltitudeMeters",
    dt."DistanceMeters",
    dt."HeartRateBpm",
    dt."Cadence",
    dt."Power",
    dt."Speed",
    dt."Interval"
FROM legacy_mssql."DeviceDataLapTrack" dt
JOIN sport._migration_legacy_lap_map lm ON lm.legacy_lap_id = dt."LapId"
WHERE lm.lap_id NOT IN (
    SELECT DISTINCT tp."DeviceDataLapId"
    FROM sport.device_data_track_points tp
    WHERE tp."DeviceDataLapId" IS NOT NULL
);

UPDATE sport.workout_sessions ws
SET "CommentRootId" = cm.comment_id
FROM sport._migration_legacy_workout_map wm
JOIN sport._migration_legacy_comment_map cm ON cm.legacy_comment_id = wm.legacy_comment_id
WHERE ws."Id" = wm.workout_session_id
  AND ws."CommentRootId" IS DISTINCT FROM cm.comment_id;

UPDATE sport.coach_notes cn
SET "CommentRootId" = cm.comment_id
FROM sport._migration_legacy_coach_note_map cnm
JOIN legacy_mssql."CoachNote" n ON n."Id" = cnm.legacy_coach_note_id
JOIN sport._migration_legacy_comment_map cm ON cm.legacy_comment_id = n."CommentId"
WHERE cn."Id" = cnm.coach_note_id
  AND n."CommentId" IS NOT NULL
  AND cn."CommentRootId" IS DISTINCT FROM cm.comment_id;

COMMIT;

SELECT 'comments' AS entity, COUNT(*) AS total
FROM sport.comments
WHERE "UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
UNION ALL
SELECT 'stored_files', COUNT(*)
FROM sport.stored_files
WHERE "UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
UNION ALL
SELECT 'device_data', COUNT(*)
FROM sport.device_data
WHERE "UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
UNION ALL
SELECT 'device_data_laps', COUNT(*)
FROM sport.device_data_laps dl
JOIN sport.device_data dd ON dd."Id" = dl."DeviceDataId"
WHERE dd."UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
UNION ALL
SELECT 'device_data_track_points', COUNT(*)
FROM sport.device_data_track_points tp
JOIN sport.device_data_laps dl ON dl."Id" = tp."DeviceDataLapId"
JOIN sport.device_data dd ON dd."Id" = dl."DeviceDataId"
WHERE dd."UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
UNION ALL
SELECT 'workout_sessions', COUNT(*)
FROM sport.workout_sessions
WHERE "UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
UNION ALL
SELECT 'coach_notes', COUNT(*)
FROM sport.coach_notes
WHERE "UserId" = 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid
UNION ALL
SELECT 'legacy_blog_records', COUNT(*)
FROM legacy_mssql."BlogRecord"
WHERE "UserId" = 2
UNION ALL
SELECT 'legacy_media', COUNT(*)
FROM legacy_mssql."Media"
WHERE "UserId" = 2;
