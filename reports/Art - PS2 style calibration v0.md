# Art - PS2 style calibration v0 (work list #19)

Art Director, 2026-12-01. Board card: **art-ps2-calib**, "Rule: how real is our PS2?".
The director wants concept art and the game to stay on the PS2 look without going "too real" (a past project overshot). This is the test before any more concept art.

## The test
- **Subject:** one bore tower (style A, lit dot row) and two Siphons at cold dusk, with three far towers and the smoke wall.
- **Fixed:** the same models, light and camera every time. Only the textures change.
- **True PS2 size:** rendered at 500 × 282 with little anti-aliasing, then shown ×2 with sharp (nearest) pixels.
- **Texture rules kept:**
  - 128 px tiles, point-filtered and box-projected;
  - 128 px/m on the tower and creatures (stage 2), 64 px/m on the ground (stage 1).
- **Concept frame per level:** a Meshy paint-over (nano-banana-pro) of that level's render, scaled down to the same 500 × 282.

| Level | Textures | In the game view | Concept frame |
|---|---|---|---|
| A, photo-real | 5 noise octaves, cracks, pits, fine grit, strong normal map | Busy speckle and noise; the shapes and dot row fight the grit | Photo stone and dust clouds; it added rust (against the lore) |
| **B, simple real, lightly painted (pick)** | 2 broad octaves posterised to a few tones, darks cool and lights warm, gentle normal | Stone reads as stone and steel as steel; shapes and the orange dots read first | Clean and readable, slightly painted; the best match for the game |
| C, painted, stylised | Nearly flat tone, sparse brush strokes, no normal map | Very clean, but drifts toward a cartoon look and away from forged steel | Flat cel-painted; a different game |
| D, modern concept, shrunk | (concept only) | — | Even at PS2 size, the haze, light rays and fine detail read as modern. This is the "too high-res" risk |

## Pictures (`reports/board/img/`)
- `Art - PS2 calib compare.png`: top row A and B (orange frame = pick); bottom row C and D. All four at 1:1 PS2 pixels.
- `Art - PS2 calib {A,B,C} in-game.png`: the render ×2, with that level's stone, steel and Siphon-hide tiles below it at ×2.
- `Art - PS2 calib {A,B,C,D} concept.png`: the concept frames at PS2 size, shown ×2.
- `Art - PS2 calib zoom ABC.png`: the front Siphon and steps at ×4, so single texels show.

## Proposed rule (if B is approved)
1. **Textures:**
   - a few broad tones per material, with soft painted variation;
   - darks drift cool and lights drift warm;
   - no fine grit, hairline cracks or pits;
   - a gentle normal map, about 0.5–0.6 strength.
   Big, simple wear marks are still OK at 128 px.
2. **Check at size:** every texture and concept picture is checked at 500 × 282 before it goes on the board.
3. **Concept art:** paint-overs use the B prompt wording ("PS2-era, realistic but simplified, lightly painted, few broad tones, little fine grit"). D-style painting is not used for the game's look.
4. The Style Guide line "photo-like detail (hammer marks, scratches, grime)" changes to the B wording.

## Files
- Script: `tools/blender/make_style_calib.py` (`-- render`, then `-- cards`).
- Sources in `ArtSource/Concept/T19_Calib/`:
  - the renders, scenes and Meshy references (v02);
  - the textures in `tex/v02/`;
  - the prompts (`prompt_A..D.txt`) and Meshy outputs with meta (`meshy_*_v01/`).
- v01 renders and tiles are kept. In v01, B and C looked like camo blobs and the dots were blown out.
- **Cost:** 36 Meshy credits.
