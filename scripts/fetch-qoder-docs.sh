#!/usr/bin/env bash
# Fetch Qoder Teams OpenAPI markdown docs into docs/qoder/raw/ (re-runnable; diff with git).
set -euo pipefail

BASE="https://docs.qoder.com/zh/account/teams"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$ROOT/docs/qoder/raw"
PAGES=(conventions get-api-key api-key-security service-egress-ips members groups
       billing-groups models usage ai-code-metrics service-accounts enterprise-market)

mkdir -p "$OUT"

clean() {
  # Drop the Mintlify "Documentation Index" header block and anchor-only lines.
  sed -e '/^> ## Documentation Index/,/^$/d' -e '/^<a id="[^"]*" style=/d' | cat -s
}

fetch() {
  local url="$1" dest="$2" tmp
  tmp="$(mktemp)"
  curl -fsSL --retry 3 "$url" -o "$tmp"
  clean <"$tmp" >"$dest"
  rm -f "$tmp"
  echo "fetched $url -> ${dest#"$ROOT"/}"
}

fetch "$BASE/openapi.md" "$OUT/index.md"
for p in "${PAGES[@]}"; do
  fetch "$BASE/openapi/$p.md" "$OUT/$p.md"
done

# Warn about subpages linked from the docs that are not in PAGES.
linked="$(grep -ohE '\(/zh/account/teams/openapi/[a-z0-9-]+' "$OUT"/*.md | sed 's#.*/##' | sort -u)"
missing=0
for l in $linked; do
  if [[ ! " ${PAGES[*]} " =~ " $l " ]]; then
    echo "WARNING: linked page '$l' is not in PAGES list" >&2
    missing=1
  fi
done
exit $missing
