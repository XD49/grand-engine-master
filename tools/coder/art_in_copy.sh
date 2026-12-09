#!/usr/bin/env bash
# ART-IN-1 (Coder 3): copy Art's batch 1 base models into Resources/Base. Art's files are only read, never moved or edited.
# Re-run after Art makes new versions with the same names:  bash tools/coder/art_in_copy.sh ["<art checkout>"]
# Then let Unity import (any batch run does it) and commit the copies (FBX and PNG go through LFS).
set -e
SRC="${1:-D:/Game Dev/Dopamine Factory}/ArtSource"
DST="$(cd "$(dirname "$0")/../.." && pwd)/GrandEngine/Assets/_Game/Resources/Base"
cp1() { mkdir -p "$DST/$1"; cp -v "$SRC/$2/$3" "$DST/$1/$3"; }
cp1 HomeHeat  Buildings/HomeHeat/s1_v01  HomeHeat_s1_v01.fbx
cp1 HomeHeat  Buildings/HomeHeat/s1_v01  HomeHeat_s1_v01_atlas_512.png
cp1 HomeHeat  Buildings/HomeHeat/s1_v01  HomeHeat_s1_v01_atlas_512_out.png
cp1 HomeHeat  Buildings/HomeHeat/s1_v01  HomeHeat_s1_v01_emit_512.png
cp1 Hopper    Buildings/Hopper/s1_v01    Hopper_s1_v01.fbx
cp1 Hopper    Buildings/Hopper/s1_v01    Hopper_s1_v01_atlas_512.png
cp1 Bunk      Buildings/Bunk/s1_v01      Bunk_s1_v01.fbx
cp1 Bunk      Buildings/Bunk/s1_v01      Bunk_s1_v01_atlas_512.png
cp1 ScrapPile Buildings/ScrapPile/s1_v01 ScrapPile_s1_v01.fbx
cp1 ScrapPile Buildings/ScrapPile/s1_v01 ScrapPile_s1_v01_atlas_256.png
cp1 Pick      Props/Pick/s1_v01          Pick_s1_v01.fbx
cp1 Pick      Props/Pick/s1_v01          Pick_s1_v01_atlas_128.png
