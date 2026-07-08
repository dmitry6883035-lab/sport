#!/usr/bin/env python3
"""Migrate legacy dbo.User + UserInfo (+ roles, relations, company members) into sport schema."""

from __future__ import annotations

import os
import uuid
from collections import defaultdict
from datetime import date, datetime, time, timezone

import psycopg
import pymssql

def load_mssql_config() -> dict:
    env_path = os.environ.get("SPORTINME_MIGRATION_ENV", "/tmp/sportinme_remote_migration.env")
    values: dict[str, str] = {}
    if os.path.exists(env_path):
        with open(env_path, encoding="utf-8") as handle:
            for line in handle:
                line = line.strip()
                if not line or line.startswith("#") or "=" not in line:
                    continue
                key, value = line.split("=", 1)
                values[key] = value.strip().strip("'").strip('"')
    return dict(
        server=values.get("MSSQL_HOST", os.environ.get("MSSQL_HOST", "")),
        port=int(values.get("MSSQL_PORT", os.environ.get("MSSQL_PORT", "1433"))),
        user=values.get("MSSQL_USER", os.environ.get("MSSQL_USER", "")),
        password=values.get("MSSQL_PASSWORD", os.environ.get("MSSQL_PASSWORD", "")),
        database=values.get("MSSQL_DATABASE", os.environ.get("MSSQL_DATABASE", "sportinme")),
        login_timeout=15,
        timeout=0,
    )


def load_pg_dsn() -> str:
    if os.environ.get("PG_DSN"):
        return os.environ["PG_DSN"]
    return "host=localhost port=5432 dbname=sport user=sportin password=sportin_local"


MSSQL = load_mssql_config()
PG = load_pg_dsn()


def normalize_email(email: str | None) -> str:
    return (email or "").strip().lower()


def build_display_name(first_name: str | None, last_name: str | None, alias: str | None, public_email: str | None, legacy_id: int) -> str:
    alias = (alias or "").strip()
    first_name = (first_name or "").strip()
    last_name = (last_name or "").strip()
    public_email = (public_email or "").strip()
    if alias:
        return alias[:256]
    if first_name or last_name:
        return f"{last_name} {first_name}".strip()[:256]
    if public_email:
        return public_email[:256]
    return f"User {legacy_id}"


def resolve_email(legacy_id: int, email: str | None, seen: dict[str, int]) -> str:
    base = normalize_email(email)
    if not base:
        return f"legacy-{legacy_id}@import.sportin.local"
    if base not in seen:
        seen[base] = legacy_id
        return base
    return f"legacy-{legacy_id}@import.sportin.local"


def fetch_legacy_users() -> list[dict]:
    conn = pymssql.connect(**MSSQL)
    cur = conn.cursor(as_dict=True)
    cur.execute(
        """
        SELECT
            u.UserId AS legacy_user_id,
            u.Email,
            u.Password,
            u.CreationDate,
            ui.FirstName,
            ui.LastName,
            ui.Alias,
            ui.PublicEmail
        FROM dbo.[User] u
        LEFT JOIN dbo.UserInfo ui ON ui.UserId = u.UserId
        ORDER BY u.UserId
        """
    )
    users = cur.fetchall()

    cur.execute(
        """
        SELECT ur.UserId AS legacy_user_id, ur.RoleId
        FROM dbo.UserRole ur
        """
    )
    trainer_ids: set[int] = set()
    for row in cur.fetchall():
        if row["RoleId"] in (2, 3):
            trainer_ids.add(row["legacy_user_id"])

    for user in users:
        user["is_trainer"] = user["legacy_user_id"] in trainer_ids
    conn.close()
    return users


def ensure_tables(cur: psycopg.Cursor) -> None:
    cur.execute(
        """
        CREATE TABLE IF NOT EXISTS sport._migration_legacy_user_map (
            legacy_user_id integer PRIMARY KEY,
            user_id uuid NOT NULL UNIQUE
        )
        """
    )


def load_maps(cur: psycopg.Cursor) -> tuple[dict[int, uuid.UUID], dict[str, uuid.UUID]]:
    legacy_map: dict[int, uuid.UUID] = {}
    email_map: dict[str, uuid.UUID] = {}

    cur.execute('SELECT legacy_user_id, user_id FROM sport._migration_legacy_user_map')
    for legacy_id, user_id in cur.fetchall():
        legacy_map[int(legacy_id)] = user_id

    cur.execute('SELECT "Id", "Email" FROM sport.users WHERE "Email" IS NOT NULL')
    for user_id, email in cur.fetchall():
        email_map[normalize_email(email)] = user_id

    return legacy_map, email_map


def upsert_user(
    cur: psycopg.Cursor,
    *,
    user_id: uuid.UUID,
    email: str,
    display_name: str,
    role: str,
    password_hash: str | None,
    created_at: datetime,
) -> None:
    normalized_email = normalize_email(email)
    cur.execute(
        """
        INSERT INTO sport.users (
            "Id", "DisplayName", "Role", "CreatedAt",
            "UserName", "NormalizedUserName", "Email", "NormalizedEmail",
            "EmailConfirmed", "PasswordHash", "SecurityStamp", "ConcurrencyStamp",
            "PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEnabled", "AccessFailedCount"
        ) VALUES (
            %(id)s, %(display_name)s, %(role)s, %(created_at)s,
            %(email)s, %(normalized_email)s, %(email)s, %(normalized_email)s,
            true, %(password_hash)s, %(security_stamp)s, %(concurrency_stamp)s,
            false, false, true, 0
        )
        ON CONFLICT ("Id") DO NOTHING
        """,
        {
            "id": user_id,
            "display_name": display_name,
            "role": role,
            "created_at": created_at,
            "email": email[:256],
            "normalized_email": normalized_email[:256],
            "password_hash": password_hash,
            "security_stamp": str(uuid.uuid4()),
            "concurrency_stamp": str(uuid.uuid4()),
        },
    )


def migrate_users(cur: psycopg.Cursor, legacy_users: list[dict]) -> dict[int, uuid.UUID]:
    legacy_map, email_map = load_maps(cur)
    seen_emails: dict[str, int] = {}
    created = 0
    mapped = 0

    for user in legacy_users:
        legacy_id = int(user["legacy_user_id"])
        if legacy_id in legacy_map:
            continue

        email = resolve_email(legacy_id, user.get("Email"), seen_emails)
        normalized = normalize_email(email)

        if normalized in email_map:
            user_id = email_map[normalized]
            mapped += 1
        else:
            user_id = uuid.uuid4()
            created_at = user.get("CreationDate") or datetime.now(timezone.utc)
            if isinstance(created_at, datetime):
                if created_at.tzinfo is None:
                    created_at = created_at.replace(tzinfo=timezone.utc)
            else:
                created_at = datetime.combine(created_at, time.min, tzinfo=timezone.utc)
            password = (user.get("Password") or "").strip()
            password_hash = f"LEGACY:{password}" if password else None
            upsert_user(
                cur,
                user_id=user_id,
                email=email,
                display_name=build_display_name(
                    user.get("FirstName"),
                    user.get("LastName"),
                    user.get("Alias"),
                    user.get("PublicEmail"),
                    legacy_id,
                ),
                role="Trainer" if user["is_trainer"] else "Athlete",
                password_hash=password_hash,
                created_at=created_at,
            )
            email_map[normalized] = user_id
            created += 1

        cur.execute(
            """
            INSERT INTO sport._migration_legacy_user_map (legacy_user_id, user_id)
            VALUES (%s, %s)
            ON CONFLICT (legacy_user_id) DO NOTHING
            """,
            (legacy_id, user_id),
        )
        legacy_map[legacy_id] = user_id

    print(f"users created={created} mapped_to_existing={mapped} total_mapped={len(legacy_map)}")
    return legacy_map


def migrate_relations(cur: psycopg.Cursor) -> None:
    conn = pymssql.connect(**MSSQL)
    mcur = conn.cursor()
    mcur.execute(
        """
        SELECT UserWhoId, UserForWhomId, IsTrainer
        FROM dbo.UserRelation
        WHERE IsTrainer = 1
        """
    )
    rows = mcur.fetchall()
    conn.close()

    inserted = 0
    for who_id, for_id, is_trainer in rows:
        cur.execute(
            """
            INSERT INTO sport.user_relations ("UserWhoId", "UserForWhomId", "IsTrainer")
            SELECT w.user_id, f.user_id, %s
            FROM sport._migration_legacy_user_map w
            JOIN sport._migration_legacy_user_map f ON f.legacy_user_id = %s
            WHERE w.legacy_user_id = %s
            ON CONFLICT ("UserForWhomId", "UserWhoId") DO NOTHING
            """,
            (bool(is_trainer), int(for_id), int(who_id)),
        )
        inserted += cur.rowcount
    print(f"user_relations inserted={inserted}")


def migrate_company_members(cur: psycopg.Cursor) -> None:
    cur.execute(
        """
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
        )
        """
    )
    print(f"coaching_company_members inserted={cur.rowcount}")


def print_summary(cur: psycopg.Cursor) -> None:
    cur.execute('SELECT COUNT(*) FROM sport._migration_legacy_user_map')
    mapped_users = cur.fetchone()[0]
    cur.execute('SELECT COUNT(*) FROM sport.users')
    total_users = cur.fetchone()[0]
    cur.execute('SELECT COUNT(*) FROM sport.coaching_company_members')
    members = cur.fetchone()[0]
    cur.execute('SELECT COUNT(*) FROM sport.user_relations')
    relations = cur.fetchone()[0]
    print(f"summary mapped_users={mapped_users} sport_users={total_users} company_members={members} relations={relations}")


def main() -> None:
    print("loading legacy users from MSSQL...")
    legacy_users = fetch_legacy_users()
    print(f"legacy users fetched={len(legacy_users)}")

    with psycopg.connect(PG) as pg:
        with pg.transaction():
            with pg.cursor() as cur:
                ensure_tables(cur)
                migrate_users(cur, legacy_users)
                migrate_relations(cur)
                migrate_company_members(cur)
                print_summary(cur)


if __name__ == "__main__":
    main()
