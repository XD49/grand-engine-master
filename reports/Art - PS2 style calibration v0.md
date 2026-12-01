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

## Round 2: textures from real photos (director's revise)
Director: level B is right, but only its concept frame works. The in-game frame "felt like noise all over base colour". Game textures must **come from real images**, made the way PS2-era games made them, and fill in detail the model can't show, pixelated.

**Research: how PS2-era textures were made.**
- **Size and colours:** mostly 128 × 128 at 4 bits (16 colours, from a palette lookup table), so they fit the GS's 8 KB texture cache. Bigger hero textures used 8 bits (256 colours).
- **Photo start, then paint:** artists photographed or scanned real surfaces, then cut them up and painted over them. One developer guessed 75% painted and 25% photo; it varied per texture.
- **Light baked in:** no normal maps. Form shading, AO and grime were painted in or baked to vertex colours, and the texture was multiplied by the vertex light.
- **Tiling:** wide tiling textures. Shadow of the Colossus's colossi mostly use tiling textures too.
- **Detail the model can't show:** joints, seams, bolts and edge wear were painted in, with lit top edges and shaded undersides.
- Sources:
  - [Polycount, PS2 textures](https://polycount.com/discussion/comment/2523526/)
  - [Polycount, photos vs painting](https://polycount.com/discussion/comment/2802319)
  - [Polycount, baked vertex light](https://polycount.com/discussion/comment/2802144/)
  - [Froyok, Shadow of the Colossus PS2 breakdown](https://hn.jakechampion.name/reader/http://www.froyok.fr/blog/2012-10-breakdown-shadow-of-the-colossus-pal-ps2)
  These are developers' own accounts, not official documents.

**Our 5 steps** (`tools/blender/make_ps2_tex.py`), per material:
1. **Photo:** a CC0 photo scan from ambientCG, stored in `ArtSource/_PhotoSource/` with its licence note.
2. **Grade:** pulled to our palette colour, with contrast set per material and only 25% of the photo's own colour kept. This removes rust and odd hues.
3. **Bake:** the scan's AO multiplied in, plus light from above baked from the scan's normal map.
4. **Paint:** detail the low-poly model can't show:
   - stone: dressed courses, 2 per metre, with joints, lit top and left edges and a shaded underside;
   - steel: 1 m plates with lit seams and rivets;
   - Siphon hide: overlapping plates, 4 per metre.
5. **Reduce:** area-averaged to 128 px, sharpened, then 16 colours (a 4-bit palette).

The game material has no normal map and sharp pixels: 128 px/m on the tower and creatures, 64 px/m on the ground.

**Result:** the noise is gone, each surface keeps the character of a real surface, and the big painted details read at PS2 size.

**Pictures:**
- `Art - PS2 calib v2 compare.png`: round 1 B, round 2, the B concept target, and a round 2 close-up.
- `Art - PS2 calib v2 how a texture is made.png`: the 5 steps for stone, steel and hide.
- `Art - PS2 calib v2 photo method in-game.png`: round 2 in-game, full frame.

**Limits:**
- Box projection puts the seams on the world grid; real assets get UVs, so seams go where we choose.
- The light is still the dark dusk from round 1; the day and night sky is #23.

**Versions:**
- v03 graded the photo too flat.
- v04 had seams across the door and speckled snow.
- v05 is the one shown.

## #21: still-image model + ControlNet (installed with the director's OK)
- **Models:**
  - `checkpoints/sd_xl_base_1.0.safetensors` (6.9 GB);
  - `controlnet/xinsir_union_sdxl_promax.safetensors` (2.5 GB, one ControlNet that does canny, depth, lineart and more).
  The workflow uses only core ComfyUI nodes, with no custom nodes.
- **Client:** `tools/comfy/comfy_sdxl_cn.py` (canny or depth control, optional start from the grey box colours). About 20 s per picture at 1344 × 768.
- **First test** on the round 1 B render (`ArtSource/Concept/T19_Calib/sdxl/`):
  - it reads clearly as a PS2-era screenshot and holds the layout;
  - small things drift: the Siphons became dogs, the door became wood, the dome turned brown.
- **For first look v02:** use Blender depth renders (not canny), raise the strength on small creatures, and use shorter prompts (SDXL reads only about 75 words).
