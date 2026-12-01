# Art Director: PS2 look on every model, materials plan (art-ps2-try revise, round 7)
Art Director, 2026-12-01. Director: "On the other models the materials don't look right; we need more materials ... big objects need more detail in the texture ... Can we do that?"

**Answer: yes.** The test is on the board: `reports/board/img/Art - PS2 big-object texture test.png`.

## Why the other models looked wrong
- Every face used one 1 m photo tile (128 px) repeated. On a 20 m wall that becomes a fine, even noise with nothing to read, and the baked dirt is the only large shape.
- There were only 4 photo sources (stone, steel, rock, snow) for every material, so brass, blued steel, brick and ruin stone all came out as tinted versions of the same two tiles.

## The fix: three kinds of texture, all made the approved way
Every texture keeps the same method: real photo → graded → baked light → painted detail → 128 px/m → 16 colours → point-filtered → the per-model baked dirt map on top.

1. **Base tiles** (1 m, 128 px, repeat anywhere): for small parts, floors and creatures.
   - Have: stone, rock, frost, forged steel, dark iron, scrap, hide.
   - New: ruin stone, blued steel, brass, ground ash, brick.
2. **Detail sheets** (4 m wide, 512 px, still 128 px/m): for any face wider than about 3 m. The sheet paints what the mesh can't afford: blocks of mixed sizes, rivets, vents, bands, hatches, plates, runes.
   - Tested: temple step wall, tower wall, forged steel.
   - New: machine housing (engine blocks, smelters), factory wall, apex crown (the most detailed sheet, for round 7's "the top needs detail").
3. **Trims** (4 m × 0.5 m strips): rune frieze, rivet band, heat band (glows when hot), worn edge lip.

The textures are packed into 3 atlases per area (tiles, sheets + trims, glow), so the engine stays at about 3 materials and few draw calls. The test cost no extra polygons.

## Test result (SE corner of the engine v1 grey box at 1.5×, calib light, same dirt)
- **A (today):** the walls read as noise.
- **B (sheets):** the walls read as built stone, with courses, a vented plinth, a carved frieze, iron clamps, and a tower with iron bands, a louvre vent, a hatch and a rune plate.
- Script: `tools/blender/make_ps2_bigtex.py`. Sheets: `ArtSource/Concept/T19_Calib/tex/v13/SHEET_*.png`. Card script: `tools/comfy/make_ps2_bigtex_sheet.py`.

## Next, if approved
1. Make the 5 new tiles, the 3 new sheets and the 4 trims.
2. Re-run the "other models" test (engine, buildings, Home) with the full set.
3. Lock the set in the Style Guide with the per-metre rule: faces under 3 m use tiles, faces over 3 m use sheets, edges use trims.
