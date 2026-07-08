-- Supplement: migrate remaining device data linked to user 2 workouts via external comments
SET statement_timeout = 0;

BEGIN;

INSERT INTO sport._migration_legacy_comment_map (legacy_comment_id, comment_id)
SELECT c."Id", c."GUID"::uuid
FROM legacy_mssql."Comment" c
WHERE c."Id" IN (
    SELECT DISTINCT dd."CommentId"
    FROM legacy_mssql."DeviceData" dd
    WHERE dd."WorkoutId" IN (SELECT legacy_comment_id FROM sport._migration_legacy_workout_map)
      AND dd."CommentId" IS NOT NULL
      AND NOT EXISTS (
          SELECT 1 FROM sport._migration_legacy_comment_map m WHERE m.legacy_comment_id = dd."CommentId"
      )
)
ON CONFLICT (legacy_comment_id) DO NOTHING;

INSERT INTO sport.comments ("Id", "UserId", "Date", "Body", "Type", "IsDeleted", "ParentId", "RootId")
SELECT cm.comment_id, 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid, c."Date" AT TIME ZONE 'UTC', LEFT(c."Body", 4000), c."TypeId", c."IsDeleted", NULL, NULL
FROM legacy_mssql."Comment" c
JOIN sport._migration_legacy_comment_map cm ON cm.legacy_comment_id = c."Id"
WHERE NOT EXISTS (SELECT 1 FROM sport.comments sc WHERE sc."Id" = cm.comment_id);

UPDATE sport.comments sc
SET "ParentId" = pm.comment_id
FROM sport._migration_legacy_comment_map cm
JOIN legacy_mssql."Comment" c ON c."Id" = cm.legacy_comment_id
JOIN sport._migration_legacy_comment_map pm ON pm.legacy_comment_id = c."ParentId"
WHERE sc."Id" = cm.comment_id AND c."ParentId" IS NOT NULL AND (sc."ParentId" IS DISTINCT FROM pm.comment_id);

UPDATE sport.comments sc
SET "RootId" = rm.comment_id
FROM sport._migration_legacy_comment_map cm
JOIN legacy_mssql."Comment" c ON c."Id" = cm.legacy_comment_id
JOIN sport._migration_legacy_comment_map rm ON rm.legacy_comment_id = c."RootId"
WHERE sc."Id" = cm.comment_id AND c."RootId" IS NOT NULL AND (sc."RootId" IS DISTINCT FROM rm.comment_id);

INSERT INTO sport._migration_legacy_device_data_map (legacy_device_data_id, device_data_id)
SELECT dd."Id", gen_random_uuid()
FROM legacy_mssql."DeviceData" dd
WHERE (
    dd."CommentId" IN (SELECT "Id" FROM legacy_mssql."Comment" WHERE "UserId" = 2)
    OR dd."WorkoutId" IN (SELECT "Id" FROM legacy_mssql."Comment" WHERE "UserId" = 2)
)
AND NOT EXISTS (SELECT 1 FROM sport._migration_legacy_device_data_map m WHERE m.legacy_device_data_id = dd."Id");

CREATE TEMP TABLE legacy_activity_map ON COMMIT DROP AS
SELECT l."ActivityId" AS legacy_activity_id, s."Id" AS new_activity_id
FROM legacy_mssql."Activity" l
JOIN sport.activities s ON lower(trim(s."Name")) = lower(trim(l."Name"));

INSERT INTO sport.device_data ("Id", "UserId", "DeviceId", "ActivityId", "WorkoutSessionId", "StoredFileId", "CommentRootId", "FileName", "LoadTime", "Note", "ActivitySport", "DeviceFileId", "Start", "DurationSeconds", "DistanceMeters", "Status")
SELECT dm.device_data_id, 'b4c6abaa-b33f-4bca-b1e1-09732b763d6d'::uuid, dd."DeviceId", lam.new_activity_id, wm.workout_session_id, sf."Id", cr.comment_id,
  COALESCE(NULLIF(trim(dd."FileName"), ''), 'legacy-device-' || dd."Id"::text),
  dd."LoadTime" AT TIME ZONE 'UTC', dd."Note", dd."ActivitySport", dd."DeviceFileId", dd."Start" AT TIME ZONE 'UTC',
  CASE WHEN dd."Duration" IS NULL THEN NULL WHEN dd."Duration" > 864000 THEN dd."Duration" / 1000 ELSE dd."Duration" END,
  dd."Distance", COALESCE(dd."Status", 0)
FROM legacy_mssql."DeviceData" dd
JOIN sport._migration_legacy_device_data_map dm ON dm.legacy_device_data_id = dd."Id"
LEFT JOIN sport._migration_legacy_workout_map wm ON wm.legacy_comment_id = dd."WorkoutId"
LEFT JOIN sport._migration_legacy_file_map fm ON fm.legacy_file_id = dd."FileId"
LEFT JOIN sport.stored_files sf ON sf."Id" = fm.stored_file_id
LEFT JOIN sport._migration_legacy_comment_map cr ON cr.legacy_comment_id = dd."CommentId"
LEFT JOIN legacy_activity_map lam ON lam.legacy_activity_id = dd."Activityid"
WHERE NOT EXISTS (SELECT 1 FROM sport.device_data sd WHERE sd."Id" = dm.device_data_id);

INSERT INTO sport._migration_legacy_lap_map (legacy_lap_id, lap_id)
SELECT dl."Id", gen_random_uuid()
FROM legacy_mssql."DeviceDataLap" dl
JOIN sport._migration_legacy_device_data_map dm ON dm.legacy_device_data_id = dl."DeviceDataId"
WHERE NOT EXISTS (SELECT 1 FROM sport._migration_legacy_lap_map lm WHERE lm.legacy_lap_id = dl."Id");

INSERT INTO sport.device_data_laps ("Id", "DeviceDataId", "StartTime", "TotalTimeSeconds", "DistanceMeters", "MaximumSpeed", "Calories", "AverageHeartRateBpm", "MaximumHeartRateBpm")
SELECT lm.lap_id, dm.device_data_id, dl."StartTime" AT TIME ZONE 'UTC', dl."TotalTimeSeconds", dl."DistanceMeters", dl."MaximumSpeed", dl."Calories", dl."AverageHeartRateBpm", dl."MaximumHeartRateBpm"
FROM legacy_mssql."DeviceDataLap" dl
JOIN sport._migration_legacy_lap_map lm ON lm.legacy_lap_id = dl."Id"
JOIN sport._migration_legacy_device_data_map dm ON dm.legacy_device_data_id = dl."DeviceDataId"
WHERE NOT EXISTS (SELECT 1 FROM sport.device_data_laps sdl WHERE sdl."Id" = lm.lap_id);

INSERT INTO sport.device_data_track_points ("Id", "DeviceDataLapId", "Time", "LatitudeDegrees", "LongitudeDegrees", "AltitudeMeters", "DistanceMeters", "HeartRateBpm", "Cadence", "Power", "Speed", "Interval")
SELECT gen_random_uuid(), lm.lap_id, dt."Time" AT TIME ZONE 'UTC', dt."LatitudeDegrees", dt."LongitudeDegrees", dt."AltitudeMeters", dt."DistanceMeters", dt."HeartRateBpm", dt."Cadence", dt."Power", dt."Speed", dt."Interval"
FROM legacy_mssql."DeviceDataLapTrack" dt
JOIN sport._migration_legacy_lap_map lm ON lm.legacy_lap_id = dt."LapId"
WHERE lm.lap_id NOT IN (SELECT DISTINCT tp."DeviceDataLapId" FROM sport.device_data_track_points tp WHERE tp."DeviceDataLapId" IS NOT NULL);

COMMIT;

SELECT COUNT(*) AS device_data FROM sport.device_data WHERE "UserId"='b4c6abaa-b33f-4bca-b1e1-09732b763d6d';
