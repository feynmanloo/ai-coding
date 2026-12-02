#!/usr/bin/env bash
# Regenerate a product's merged spec, AutoSDK client and CLI command manifest.
# Usage: scripts/generate-sdk.sh <qoder|trae|workbuddy>
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

product="${1:?usage: generate-sdk.sh <product>}"
case "$product" in
  qoder)     ns="Qoder.Admin";     client="QoderAdminClient";     proj="src/Qoder.Admin.Cli"     ;;
  trae)      ns="Trae.Admin";     client="TraeAdminClient";      proj="src/Trae.Admin.Cli"      ;;
  workbuddy) ns="WorkBuddy.Admin"; client="WorkBuddyAdminClient"; proj="src/WorkBuddy.Admin.Cli" ;;
  *) echo "unknown product: $product" >&2; exit 2 ;;
esac

[[ -d scripts/node_modules ]] || (cd scripts && npm install --silent)

# Spec merge: qoder/trae use fragments+raw-docs coverage; workbuddy uses the
# official source.yaml + annotation overlay (no raw scraped docs to diff).
case "$product" in
  workbuddy)
    node scripts/apply-workbuddy-annotations.mjs
    ;;
  *)
    node scripts/merge-spec.mjs "$product"
    node scripts/check-coverage.mjs "$product"
    ;;
esac

node scripts/gen-cli-manifest.mjs "$product" "$proj/Manifest/CommandManifest.g.cs"

mkdir -p "$proj"
rm -rf "$proj/Sdk"
dotnet tool restore >/dev/null
dotnet autosdk generate "docs/$product-admin-openapi.yaml" \
  --namespace "$ns" --clientClassName "$client" --targetFramework net10.0 \
  --output "$proj/Sdk" 2>&1 | grep -v '^Missing path parameter' || true
[[ -f "$proj/Sdk/$ns.$client.g.cs" ]] || { echo "AutoSDK generation failed" >&2; exit 1; }
rm -f "$proj/Sdk/autosdk.generated-examples.json"
node scripts/escape-sdk-paths.mjs "$proj/Sdk"
echo "generated $(ls "$proj/Sdk" | wc -l | tr -d ' ') files into $proj/Sdk"
