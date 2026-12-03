#!/usr/bin/env bash
set -euo pipefail

ENV_FILE="${1:?usage: scripts/migrate.sh .env | .env.neon}"
[ -f "$ENV_FILE" ] || { echo "Missing file: $ENV_FILE"; exit 1; }

HOST=$(grep -E '^ConnectionStrings__DefaultConnection=' "$ENV_FILE" | sed -E 's/.*Host=([^;]*).*/\1/' || true)
echo "Env file : $ENV_FILE"
echo "DB host  : ${HOST:-unknown}"
read -rp "Apply migrations to this database? Type yes to continue: " ok
[ "$ok" = "yes" ] || { echo "Cancelled."; exit 1; }

DOTENV_FILE="$ENV_FILE" dotnet run --project src/Host/DoubleStar.API -- --migrate-only