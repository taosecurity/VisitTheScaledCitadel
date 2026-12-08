#!/usr/bin/env bash
# Builds Visit the Scaled Citadel with sf-mod-build (https://github.com/taosecurity/sf-mod-build; the project file is
# sfmod.json). It compiles the Papyrus scripts with the Creation Kit's compiler (never -release), writes
# VisitTheScaledCitadel.esm with the Mutagen builder in Builder\ (it reads the game's Data folder), packs
# "VisitTheScaledCitadel - Main.ba2", writes VisitTheScaledCitadel-<version>.zip and runs sf-mod-check's release
# check on it when sf-mod-check is found.
#
# Needs the Starfield Creation Kit (Steam), Shattered Space, the .NET 8 SDK and sf-mod-build. Don't commit or share
# anything sf-mod-build unpacks from the Creation Kit's ContentResources.zip: those are Bethesda's scripts.
#
# Usage (Git Bash):  ./build.sh [<version>]     The version lives in sfmod.json; an argument must match it.
#   SF_MOD_BUILD=<sf-mod-build.exe>   use this sf-mod-build (otherwise the pinned copy, then sf-mod-build on PATH)
#   SF_MOD_CHECK=<sf-mod-check.exe>   use this checker (otherwise the pinned copy, then sf-mod-check on PATH)
#   GAME_DIR=<Starfield folder>       when Starfield isn't in the default Steam folder
# The builder passes the version to the controller script's ModVersion, so the log names it. FEATURES' Version line
# must match it.
set -euo pipefail
cd "$(dirname "$0")"
TOOLS="${HOUSE_TOOLS:-../tools}"   # optional house tools beside this repo
P=VisitTheScaledCitadel

VERSION=$(sed -n 's/^ *"version": *"\([0-9.]*\)".*/\1/p' sfmod.json | head -1)
[ -n "$VERSION" ] || { echo "sfmod.json has no version"; exit 1; }
[ -z "${1:-}" ] || [ "$1" = "$VERSION" ] || { echo "sfmod.json says $VERSION, not $1: change the version there"; exit 1; }

# One document per mod: FEATURES is the source and README.md must be an exact copy; its Version line must match.
cmp -s README.md "FEATURES-$P.md" || { echo "ERROR: README.md differs from FEATURES-$P.md (cp FEATURES-$P.md README.md)"; exit 1; }
grep -qE -- "^Version: ${VERSION//./[.]}([[:space:]]|$)" "FEATURES-$P.md" || { echo "ERROR: FEATURES-$P.md's Version line is not $VERSION"; exit 1; }

pmt() { [ -f "$TOOLS/pmt/pmt_get.py" ] && python -I "$TOOLS/pmt/pmt_get.py" "$1"; }
SMB="${SF_MOD_BUILD:-$(pmt sf-mod-build || command -v sf-mod-build || true)}"
[ -n "$SMB" ] || { echo "sf-mod-build not found: install it (see its README) or set SF_MOD_BUILD"; exit 1; }
SFMC="${SF_MOD_CHECK:-$(pmt sf-mod-check || command -v sf-mod-check || true)}"
GAME=()
[ -z "${GAME_DIR:-}" ] || GAME=(--game "$GAME_DIR")
CHECKER=()
if [ -n "$SFMC" ]; then
  CHECKER=(--checker "$SFMC")
  export BUILDKIT_SFMODCHECK="$SFMC"   # the builder's BuildKit gap check runs sf-mod-check gap
fi

mkdir -p .build
"$SMB" build ${GAME[@]+"${GAME[@]}"} ${CHECKER[@]+"${CHECKER[@]}"} --log .build/sf-mod-build.log
ZIP="$P-$VERSION.zip"

if [ -f "$TOOLS/package-check.py" ]; then
  echo "== House checks"
  cp "dist/$P.esm" .build/stage/
  python -I "$TOOLS/package-check.py" --plugin "dist/$P.esm" --data .build/stage --ba2 "dist/$P - Main.ba2" \
    --zip "$ZIP" --psc Scripts/Source
fi
echo "Release: $ZIP"
