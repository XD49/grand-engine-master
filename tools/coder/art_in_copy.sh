#!/usr/bin/env bash
# ART-IN-1 (Coder 3): copy the NEWEST version of Art's five base models into Resources/Base, under stable names (the game loads
# Base/<Part>/<Part>, Base/<Part>/<Part>_atlas_512 ...), so a new version from Art needs no code change. Art's files are only read.
#   bash tools/coder/art_in_copy.sh ["<art checkout>"]      (default D:/Game Dev/Dopamine Factory)
# HomeHeat v01c comes in two variants (vents, coal): VARIANT picks the file.
# Newest = the highest s1_* folder (s1_v01 < s1_v01b < s1_v02). Each Base/<Part>/VERSION.txt says which one is in.
# Then let Unity import (any batch run does it) and commit the copies (FBX and PNG go through LFS).
set -e
SRC="${1:-D:/Game Dev/Dopamine Factory}/ArtSource"
DST="$(cd "$(dirname "$0")/../.." && pwd)/GrandEngine/Assets/_Game/Resources/Base"
one() # <Part> <art folder> <file stem in Art's names> <png suffixes...>
{
  local part=$1 dir=$2 stem=$3; shift 3
  local v; v=$(ls -d "$SRC/$dir"/s1_* | xargs -n1 basename | sort -V | tail -1)
  mkdir -p "$DST/$part"
  local fbx="$SRC/$dir/$v/${stem}_$v.fbx"
  [ -n "$VARIANT" ] && [ -f "$SRC/$dir/$v/${stem}_${v}_$VARIANT.fbx" ] && fbx="$SRC/$dir/$v/${stem}_${v}_$VARIANT.fbx"
  cp -v "$fbx" "$DST/$part/$part.fbx"
  # a png Art did not redo in this version comes from the newest version (or its .fbm) that has it
  for s in "$@"; do
    local f; f=$(ls "$SRC/$dir"/s1_*/${stem}_s1_*_$s.png 2>/dev/null | sort -V | tail -1)
    [ -z "$f" ] && f=$(ls "$SRC/$dir"/s1_*/*.fbm/${stem}_s1_*_$s.png 2>/dev/null | sort -V | tail -1) # only in an .fbm (new in this version)
    cp -v "$f" "$DST/$part/${part}_$s.png"
  done
  [ -n "$VARIANT" ] && v="$v $VARIANT"
  echo "$v" > "$DST/$part/VERSION.txt"; echo "$part = $v"
}
VARIANT=vents one HomeHeat Buildings/HomeHeat HomeHeat atlas_512 atlas_512_out emit_512 parts_128 # v01c: the vents variant (director-locked); its atlas and emission are v01b's
one Hopper    Buildings/Hopper    Hopper    atlas_512
one Bunk      Buildings/Bunk      Bunk      atlas_512
one ScrapPile Buildings/ScrapPile ScrapPile atlas_256
one Pick      Props/Pick          Pick      atlas_128
