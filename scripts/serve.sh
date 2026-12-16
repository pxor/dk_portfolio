#!/usr/bin/env bash
# Serve the site in Production mode so it can be shown to someone on the same network.
# Reads the admin password from .share.env (created on first run, never committed).
set -euo pipefail
cd "$(dirname "$0")/.."

ENV_FILE=.share.env
if [[ ! -f $ENV_FILE ]]; then
  umask 077
  printf 'ADMIN_PASSWORD=%s\n' "$(head -c 24 /dev/urandom | base64 | tr -d '/+=' | head -c 20)" > "$ENV_FILE"
  echo "Created $ENV_FILE with a random admin password."
fi
# shellcheck disable=SC1090
source "$ENV_FILE"

PORT="${PORT:-5080}"
export ASPNETCORE_ENVIRONMENT=Production
export ASPNETCORE_URLS="http://0.0.0.0:${PORT}"
export Admin__Password="$ADMIN_PASSWORD"

echo "Site:  http://localhost:${PORT}"
echo "Admin: http://localhost:${PORT}/admin   (user: admin, password in $ENV_FILE)"
cd src/DKPortfolio.Web
exec dotnet run -c Release --no-launch-profile
