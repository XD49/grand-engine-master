# FROST-BODY v05: growth recipe for the Coder (Art and Layout, 2026-12-13)

Director's call: "I like first pass. And make 60% the cap. The rest ... slowly be readable since 10%."
Sheet: `ArtSource/Characters/Frost/v05/frost_body_sheet_v05.png`. It shows 10 / 30 / 60 / 100 % close and at play distance, by day and at night.

This replaces the procedural patchy mask in `BodyFrost.shader`. Remove the height-from-feet term (`_FeetY`, `_H`) and the world value noise.

## Input
- `F` = `ColdBody.FrostShown`, 0..1 (game number, unchanged).
- Put it through this curve first, linear between the points (an AnimationCurve or a 5-point lerp):

| game F | 0 | 0.10 | 0.30 | 0.60 | 1.00 |
|---|---|---|---|---|---|
| shader S | 0 | 0.23 | 0.333 | 0.44 | 0.60 |
| body cover by day (measured) | 0 % | 7 % | 20 % | 40 % | 68 % |

- S = 0.60 is the cap: the coldest look. Never feed S above 0.60.
- Frost starts to show at game F of about 0.035.

## Textures (all linear except the albedo)
| path | use |
|---|---|
| `ArtSource/Characters/Frost/v01/rime_albedo_128.png` | sRGB, tileable frost colour |
| `ArtSource/Characters/Frost/v01/rime_normal_128.png` | normal map, OpenGL (+Y up, Unity default) |
| `ArtSource/Characters/Frost/v01/rime_rough_128.png` | roughness (Unity smoothness = 1 - value) |
| `ArtSource/Characters/Frost/v01/rime_grow_128.png` | growth threshold (no sRGB) |
| `ArtSource/Characters/Frost/v01/frost_prio_BodyA_256.png` | Body A only, sampled with UV0 (no sRGB, bilinear, no mips needed): R = area priority, G = breath zone, B = openness (unused in v05) |

The 256 px versions next to them are sources only. Rime pieces (`v01/rime_pieces_v01.fbx`) are not used; they don't read.

## Shader (per pixel)
```
float4 pr  = tex2D(_FrostPrio, uv0);                         // R area, G breath
float3 nW  = normalize(worldNormal);
float  P   = saturate(pr.r + 0.25 * max(nW.y, 0));          // priority + facing up (no wind term)
float  g   = saturate((S - 0.75 * (1 - P)) / 0.35);         // each area starts on its own
g          = max(g, saturate(4 * S) * pr.g);                // breath frost on the mask leads
// triplanar in OBJECT space (bind pose / bone space so it sticks to the body), tile ~0.17 m: uvw = objectPos * 6
float  th  = triplanar(_RimeGrow, objectPos * 6, objectNormal, blend 0.25);
float  cov = saturate((g - th + 0.02) * 25);                // crisp edge (0.04 wide)
albedo     = lerp(baseAlbedo, triplanar(_RimeAlbedo), cov);
rough      = lerp(baseRough,  triplanar(_RimeRough).r, cov);   // base was 0.75 in the mockup
normalTS   = lerp(baseNormal, triplanar(_RimeNormal) at strength 1.2, cov);
```
- Do not use Body A's UVs for the rime textures. The Tripo atlas is cut into tiny islands, so a tiling texture breaks there. Only the priority map uses UV0, and it is smooth.
- The mockup tile is about 0.17 m (object scale 6). Keep it so the patches match the sheet.
- The colour stays white-grey with a little cold blue, matte. Do not add gloss.

## Another body (A2, A2b or a new one)
1. Open `ArtSource/Characters/Frost/v05/frost_mockup_v05.py` and change at the top:
   - `BODY`: the .blend path.
   - The object name `"Body_A"`.
   - `mouth`: the respirator front in world space. Body A: (1.215, -0.385, 1.60).
   - The pack rule `pack = (P[:,1] > 0.10) & (P[:,2] > 0.75)`: the region behind the back, chest height and up, in that file's world space. Body A stands at x = 1.25, facing -Y.
2. Set the bake output (`pim.filepath_raw`; in v05 it points to a temp file) to a new file, e.g. `frost_prio_<Body>_256.png`, in a new version folder. Never overwrite.
3. Run `SAMPLE=1 blender -b --factory-startup -P frost_mockup_v05.py` to bake. It takes about 1 min.
4. Optional: check the cover per step and re-fit the curve if that body's cover differs a lot from the table above.
5. The textures and the shader stay the same.

## Files in v05
`frost_mockup_v05.py` (bake + mockup; `SAMPLE=1` renders a cover sweep, `FS=0.23,0.333,0.44,0.60` renders the sheet), `frost_mockup_v05.blend` (reference node setup), `renders/`, `frost_body_sheet_v05.png`.

## v05b fix (pack)
Use `ArtSource/Characters/Frost/v05/frost_prio_BodyA_v05b_256.png` in place of the v01 priority map: same format, same shader.
- The pack now freezes top-down: its rim first, then down the back face. Before, it froze first.
- Bake: `BACK=1 PACKFIX=1 blender -b --factory-startup -P frost_bake_v05b.py`.
- Strip: `frost_back_strip_v05b.png`.
