#!/usr/bin/env bash
# Usage: ./add-migration.sh MigrationName
set -e
NAME=${1:?Migration name required}
dotnet ef migrations add "$NAME" \
  --project src/api/SportInMe.Data \
  --startup-project src/api/SportInMe.ApiHost \
  --output-dir Db/Migrations
