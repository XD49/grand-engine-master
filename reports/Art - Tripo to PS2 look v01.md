# Art: from Tripo to the PS2 look, v01 (one page, for the Lead)
2026-12-09, Art seat (ART-1). The question is why our in-game models (turret, pistol) read flatter and blurrier than the concept pictures next to them. The evidence is `ArtSource/Buildings/_batch1/batch1_set_v01_sheet.jpg`. Nothing here is built yet.

## Why they read flatter and blurrier (biggest cause first)
1. **Too few texels, and smeared.** The turret's 256 atlas gives about 51 px/m on the main parts and 41 px/m on the smallest. The lock for stage 2 is 128 px/m (`Studio - Locked.md`, art-density), so we are at 40% of our own rule. On top of that, the packer shrinks each part's 1-2k Tripo texture with a box average (`_resize` in `tools/art/art_rigid_common.py`). That averages away every rivet edge and scratch, which is the "blurry" look.
2. **Albedo only.** Tripo's look in the concept comes from light: bright bevel edges, dark crevices, rough against shiny areas. Our material is one colour map with a single roughness (0.6) and metallic (0.55) for the whole object. So every surface shines the same, and the model reads as one grey lump.
3. **Low poly has no bevels.** The concept's edge highlights come from rounded edges. A smart_low_poly mesh has hard 90-degree edges with FACE smoothing, so nothing catches the light. The PS2 answer is to paint the bright edge into the texture.
4. **We skipped the approved PS2 texture steps.** `Art - PS2 materials plan.md` (12-01) locks the method as: photo, then grade, then baked light, then painted detail, then 128 px/m, then 16 colours, then point filter, then a per-model dirt map. The Tripo route jumps straight to "downscale Tripo's texture", so the models don't match the rest of the world's materials either.
5. **Minor causes:**
   - The renders are honest: flat grey sky and one sun, while the concepts have studio rim light.
   - Frost is a separate white shell, not part of the texture, so the cold doesn't show in the warm sheets.

## The cheapest fixes, in order of value per hour
| # | Fix | What it does | Hours | Cost |
|---|---|---|---|---|
| 1 | **Baked edge wear + cavity into the atlas** (Blender bake of AO + pointiness, combined over the albedo: convex edges lighter, crevices darker) | Brings back the bevel highlight and the depth of the concept; the PS2 "baked light" step | 3 h to add to the pipeline once (bake script in `art_rigid_common.py`), then ~0.3 h per model | Free. Uses Cycles **for texture baking only**, which the Eevee rule allows |
| 2 | **512 atlas on buildings + a sharper shrink** (Lanczos in place of the box average, then 16-colour quantise + point filter as the PS2 plan says) | Turret goes from 51 to about 100 px/m (still under the 128 lock; 1024 would reach it). Rivets and plate seams survive | 0.5 h once, then a rerun per model (minutes) | Texture memory x4: 512² DXT1 is about 128 KB per building. Fine for a few dozen kinds |
| 3 | **One shared machine material** (spec for the Coder; Unity is the Coder's): roughness and metal from a mask in the atlas alpha (steel / brass / frost-able), plus frost from a world-up shader term driven by the heat mask in `Art - Frost mask shader plan v01.md`, instead of frost shells | Brass looks like brass, steel like steel, one draw call per kind. Frost follows the heat for free, and the frost shells go away (-1,972 tris on the turret) | Art 1 h (mask channel + spec), Coder about 3 h | Free in credits; needs the Coder's time |

My order: 1 and 2 together first (about 4 h of Art, no Coder needed, no credits). Rerun the turret and pistol and put the before/after on one sheet for the director. Fix 3 goes in when the Coder has a slot; the frost shells stay until then.

## What will not close the gap, and why
- **More Tripo polygons:** the face limit is not the problem. Light and texels are.
- **Tripo's own PBR maps:** they are 1-2k each per model and don't pack into our atlas. They also look like modern PBR, not PS2.
- **Matching the concept 1:1:** the concepts are painted renders. Even with all three fixes the model will be cruder. That is the PS2 look we want, as long as it reads clearly.
