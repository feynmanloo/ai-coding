#!/bin/sh
# Install an admin CLI (and optionally its Agent SKILL) from GitHub Releases.
#
#   After downloading and reviewing the script from the selected release:
#   sh ./install.sh qoder --version v0.1.0 --skill-dir ~/.claude/skills
#
# Options:
#   <product>          qoder (trae / workbuddy once released)
#   --version <tag>    release tag, default: latest
#   --dir <path>       install directory, default: $INSTALL_DIR or ~/.local/bin
#   --skill-dir <path> also install the SKILL into <path>/<product>-admin-cli/ (e.g. ~/.claude/skills)
#
# Env: INSTALL_DIR, AI_CODING_REPO (owner/repo), AI_CODING_BASE_URL (mirror serving the release assets)
#
# Supported: Linux x64/arm64 (glibc or musl), macOS x64/arm64. Windows: use install.ps1.
set -eu

REPO="${AI_CODING_REPO:-feynmanloo/ai-coding}"
product=""
version="latest"
dir="${INSTALL_DIR:-$HOME/.local/bin}"
skill_dir=""

die() { echo "install: $*" >&2; exit 1; }

while [ $# -gt 0 ]; do
  case "$1" in
    --version) [ $# -ge 2 ] || die "--version needs a value"; version="$2"; shift 2 ;;
    --dir) [ $# -ge 2 ] || die "--dir needs a value"; dir="$2"; shift 2 ;;
    --skill-dir) [ $# -ge 2 ] || die "--skill-dir needs a value"; skill_dir="$2"; shift 2 ;;
    -h|--help) sed -n '2,14p' "$0" 2>/dev/null || true; exit 0 ;;
    -*) die "unknown option: $1" ;;
    *) product="$1"; shift ;;
  esac
done

case "$product" in
  qoder|trae|workbuddy) ;;
  "") die "usage: install.sh <qoder|trae|workbuddy> [--version vX.Y.Z] [--dir PATH] [--skill-dir PATH]" ;;
  *) die "unknown product: $product" ;;
esac
if [ -n "${AI_CODING_BASE_URL:-}" ]; then base="$AI_CODING_BASE_URL"; else
case "$version" in
  latest) base="https://github.com/$REPO/releases/latest/download" ;;
  v[0-9]*) base="https://github.com/$REPO/releases/download/$version" ;;
  *) die "--version must look like v1.2.3" ;;
esac
fi

os=$(uname -s)
arch=$(uname -m)
case "$arch" in
  x86_64|amd64) arch=x64 ;;
  aarch64|arm64) arch=arm64 ;;
  *) die "unsupported architecture: $arch" ;;
esac
case "$os" in
  Darwin) rid="osx-$arch" ;;
  Linux)
    if ls /lib/ld-musl-* >/dev/null 2>&1 || (ldd --version 2>&1 | grep -qi musl); then
      rid="linux-musl-$arch"
    else
      rid="linux-$arch"
    fi ;;
  *) die "unsupported OS: $os (on Windows use install.ps1)" ;;
esac

name="$product-admin-cli"
asset="$name-$rid.tar.gz"
if [ -e "$dir/$name" ] || [ -L "$dir/$name" ]; then die "already installed: $dir/$name (choose a new --dir)"; fi
if [ -n "$skill_dir" ] && { [ -e "$skill_dir/$name" ] || [ -L "$skill_dir/$name" ]; }; then die "SKILL already exists: $skill_dir/$name"; fi
tmp=$(mktemp -d)
cleanup() {
  rm -f "$tmp/SHA256SUMS" "$tmp/$asset" "$tmp/$name" "$tmp/$name-skill.tar.gz"
  rmdir "$tmp"
}
trap cleanup EXIT

fetch() { curl -fsSL --retry 3 -o "$2" "$1" || die "download failed: $1"; }
sha256() {
  if command -v sha256sum >/dev/null 2>&1; then sha256sum "$1" | cut -d' ' -f1
  else shasum -a 256 "$1" | cut -d' ' -f1; fi
}
verify() {
  expected=$(grep " \*\{0,1\}$1\$" "$tmp/SHA256SUMS" | cut -d' ' -f1)
  [ -n "$expected" ] || die "$1 not listed in SHA256SUMS"
  [ "$(sha256 "$tmp/$1")" = "$expected" ] || die "checksum mismatch for $1"
}

echo "Downloading $asset ($version) from $REPO ..."
fetch "$base/SHA256SUMS" "$tmp/SHA256SUMS"
fetch "$base/$asset" "$tmp/$asset"
verify "$asset"

tar -xzf "$tmp/$asset" -C "$tmp" "$name"
mkdir -p "$dir"
install -m 0755 "$tmp/$name" "$dir/$name" 2>/dev/null || { cp "$tmp/$name" "$dir/$name"; chmod 0755 "$dir/$name"; }
echo "Installed $dir/$name ($("$dir/$name" --version 2>/dev/null || echo '?'))"

if [ -n "$skill_dir" ]; then
  skill_asset="$name-skill.tar.gz"
  fetch "$base/$skill_asset" "$tmp/$skill_asset"
  verify "$skill_asset"
  mkdir -p "$skill_dir"
  tar -xzf "$tmp/$skill_asset" -C "$skill_dir"
  echo "Installed SKILL to $skill_dir/$name/"
fi

case ":$PATH:" in
  *":$dir:"*) ;;
  *) echo "Note: $dir is not on PATH. Add it, e.g.: export PATH=\"$dir:\$PATH\"" ;;
esac
