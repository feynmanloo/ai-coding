#!/usr/bin/env bash
# Fetch TRAE Enterprise OpenAPI markdown docs (the "## API 参考" section of llms.txt) into docs/trae/raw/.
# docs.trae.cn rejects generic User-Agents ("Please use your Agent Model Name as User-Agent").
set -euo pipefail

UA="${TRAE_DOCS_UA:-claude-opus-5-5}"
INDEX_URL="https://docs.trae.cn/llms.txt"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="$ROOT/docs/trae/raw"

get() { curl -fsSL --retry 3 -A "$UA" "$1"; }

index="$(get "$INDEX_URL")"
section="$(awk '/^## API 参考/{f=1;next} /^## /{f=0} f' <<<"$index")"
if [[ -z "$section" ]]; then
  echo "ERROR: '## API 参考' section not found in $INDEX_URL" >&2
  exit 1
fi

rm -rf "$OUT" && mkdir -p "$OUT"
printf '%s\n' "$section" >"$OUT/_index.txt"

count=0
for url in $(grep -oE 'https://docs\.trae\.cn/[A-Za-z0-9_-]+\.md' <<<"$section" | sort -u); do
  slug="$(basename "$url" .md)"
  slug="${slug#enterprise_}"
  body="$(get "$url")"
  if grep -q 'UA Forbidden' <<<"$body"; then
    echo "ERROR: UA rejected for $url (set TRAE_DOCS_UA)" >&2
    exit 1
  fi
  sed -e '/^> ## Documentation Index/,/^$/d' -e '/^<!-- @cols-width:.*-->$/d' <<<"$body" | cat -s >"$OUT/$slug.md"
  echo "fetched $url -> docs/trae/raw/$slug.md"
  count=$((count + 1))
done
echo "done: $count pages"
