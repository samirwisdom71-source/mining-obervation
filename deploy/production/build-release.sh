#!/usr/bin/env bash
# Build publish artifacts for fmo.fnrc.gov.ae
# Publishes: MiningObservatory.API + MiningObservatory.Web (Razor/Blazor)
# Run from repository root: bash deploy/production/build-release.sh

set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
BACK_ROOT="$ROOT/MiningObservatoryBack-main/MiningObservatoryBack-main"
API_PROJECT="$BACK_ROOT/MiningObservatory.API/MiningObservatory.API.csproj"
WEB_PROJECT="$BACK_ROOT/MiningObservatory.Web/MiningObservatory.Web.csproj"
OUT_DIR="$ROOT/deploy/production/artifacts"

echo "==> Cleaning output folder"
rm -rf "$OUT_DIR"
mkdir -p "$OUT_DIR/api" "$OUT_DIR/web"

echo "==> Publishing API (Release)"
dotnet publish "$API_PROJECT" -c Release -o "$OUT_DIR/api" /p:EnvironmentName=Production

echo "==> Publishing Web — Razor/Blazor (Release)"
dotnet publish "$WEB_PROJECT" -c Release -o "$OUT_DIR/web" /p:EnvironmentName=Production

echo ""
echo "Done. Artifacts:"
echo "  API:  $OUT_DIR/api"
echo "  Web:  $OUT_DIR/web"
echo ""
echo "Upload to server:"
echo "  rsync -avz $OUT_DIR/api/ user@SERVER:/var/www/mining-observatory/api/"
echo "  rsync -avz $OUT_DIR/web/ user@SERVER:/var/www/mining-observatory/web/"
