-- Restore coaching companies (teams) from legacy_mssql -> sport schema
-- Idempotent: safe to re-run

BEGIN;

CREATE TABLE IF NOT EXISTS sport._migration_legacy_company_map (
    legacy_company_id integer PRIMARY KEY,
    company_id uuid NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS sport._migration_legacy_company_member_map (
    legacy_member_id integer PRIMARY KEY,
    member_id uuid NOT NULL UNIQUE
);

DELETE FROM sport.coaching_company_members
WHERE "CoachingCompanyId" IN (
    SELECT "Id" FROM sport.coaching_companies WHERE "Name" = 'SportInMe Demo Team'
);

DELETE FROM sport.coaching_companies
WHERE "Name" = 'SportInMe Demo Team';

INSERT INTO sport._migration_legacy_company_map (legacy_company_id, company_id)
SELECT lc."Id", gen_random_uuid()
FROM legacy_mssql."CoachingCompany" lc
WHERE NOT lc."IsDeleted"
  AND NOT EXISTS (
      SELECT 1
      FROM sport._migration_legacy_company_map m
      WHERE m.legacy_company_id = lc."Id"
  );

INSERT INTO sport.coaching_companies (
    "Id",
    "Name",
    "Website",
    "Description",
    "IsDeleted",
    "IsPending"
)
SELECT
    m.company_id,
    LEFT(lc."Name", 256),
    LEFT(NULLIF(trim(lc."WebSite"), ''), 512),
    LEFT(NULLIF(trim(lc."Description"), ''), 4000),
    lc."IsDeleted",
    lc."IsPending"
FROM legacy_mssql."CoachingCompany" lc
JOIN sport._migration_legacy_company_map m ON m.legacy_company_id = lc."Id"
WHERE NOT EXISTS (
    SELECT 1 FROM sport.coaching_companies c WHERE c."Id" = m.company_id
);

INSERT INTO sport._migration_legacy_company_map (legacy_company_id, company_id)
SELECT 100000 + c."Id", gen_random_uuid()
FROM legacy_mssql."Club" c
WHERE NOT EXISTS (
    SELECT 1
    FROM sport._migration_legacy_company_map m
    WHERE m.legacy_company_id = 100000 + c."Id"
);

INSERT INTO sport.coaching_companies (
    "Id",
    "Name",
    "Website",
    "Description",
    "IsDeleted",
    "IsPending"
)
SELECT
    m.company_id,
    LEFT(COALESCE(NULLIF(trim(c."Name"), ''), NULLIF(trim(c."Title"), ''), 'Club'), 256),
    NULL,
    LEFT(NULLIF(trim(c."Description"), ''), 4000),
    false,
    false
FROM legacy_mssql."Club" c
JOIN sport._migration_legacy_company_map m ON m.legacy_company_id = 100000 + c."Id"
WHERE NOT EXISTS (
    SELECT 1 FROM sport.coaching_companies cc WHERE cc."Id" = m.company_id
);

INSERT INTO sport.coaching_company_members (
    "Id",
    "CoachingCompanyId",
    "UserId",
    "IsAdmin",
    "IsTrainer",
    "IsAthlete",
    "IsAthletePending",
    "StartDate",
    "EndDate",
    "Note"
)
SELECT
    gen_random_uuid(),
    cm.company_id,
    um.user_id,
    agg.is_admin,
    agg.is_trainer,
    agg.is_athlete,
    agg.is_athlete_pending,
    agg.start_date,
    agg.end_date,
    LEFT(agg.note, 2000)
FROM (
    SELECT
        ccu."CoachingCompanyId",
        ccu."UserId",
        bool_or(ccu."IsAdmin") AS is_admin,
        bool_or(ccu."IsTrainer") AS is_trainer,
        bool_or(ccu."IsSportsman") AS is_athlete,
        bool_or(ccu."IsSportsmanPending") AS is_athlete_pending,
        min(ccu."BeginDate") AS start_date,
        max(ccu."EndDate") AS end_date,
        max(NULLIF(trim(ccu."Note"), '')) AS note
    FROM legacy_mssql."CoachingCompanyUsers" ccu
    JOIN legacy_mssql."CoachingCompany" lc ON lc."Id" = ccu."CoachingCompanyId"
    WHERE NOT lc."IsDeleted"
    GROUP BY ccu."CoachingCompanyId", ccu."UserId"
) agg
JOIN sport._migration_legacy_company_map cm ON cm.legacy_company_id = agg."CoachingCompanyId"
JOIN sport._migration_legacy_user_map um ON um.legacy_user_id = agg."UserId"
WHERE NOT EXISTS (
    SELECT 1
    FROM sport.coaching_company_members existing
    WHERE existing."CoachingCompanyId" = cm.company_id
      AND existing."UserId" = um.user_id
);

COMMIT;

SELECT 'coaching_companies' AS entity, COUNT(*) AS total
FROM sport.coaching_companies
WHERE NOT "IsDeleted" AND NOT "IsPending"
UNION ALL
SELECT 'coaching_company_members', COUNT(*)
FROM sport.coaching_company_members
UNION ALL
SELECT 'mapped_legacy_companies', COUNT(*)
FROM sport._migration_legacy_company_map;
