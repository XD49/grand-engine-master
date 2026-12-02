# Art 3D: Tripo 3D best practice v01 (for raider models)

Date: 2026-12-03. Seat: Office Art 3D. Read-only research: official developer docs, the installed SDK source (`tripo3d` 1.0.1) and a few guides. Nothing was submitted. Prices are from the official pricing page. 1 credit = $0.01.

## The short version
- **Use API v3 through SDK 1.x.** The v2 API shut down on 2026-10-31, and model v2.5 was retired on 2026-12-01 (it returns an error).
- **For a ~4,000-triangle game model, use the P series.**
  - Pick `P1-20260311` with `face_limit=4000`.
  - The docs say the P series gives "cleaner topology and more precise face-count control". P1 handles 50-20,000 faces; P2 adds native quads.
  - The fallback is H3.1 (`v3.1-20260211`, the SDK default) with `smart_low_poly=true` and `face_limit=4000`. The docs warn that complex models may fail this way.
- **To split parts, run segmentation after generation.** `generate_parts` can't be combined with texture or low-poly.
- **One image only shows what the camera saw.** For a hero character, multiview (2-4 views, front required) is the stronger input.
- **Rig check is free; a rig costs 25 credits.** Rig v3.0 is the one recommended for humanoids.

## 1. Input image prep
- PNG, JPEG or WebP, up to 20 MB, at least 256x256. The docs ask for the subject clearly visible, a clean background and little occlusion. [image-to-model]
- `enable_image_autofix` (off by default) cleans up low-res or poor images. [image-to-model]
- Not covered in the official docs:
  - framing or padding
  - white or transparent background
  - pixel-art input
  - 3/4 or front view
- What we do, as house rules from the Meshy tests:
  - one subject, cut out on a plain background
  - no ground line, scale figure, text or shadow
  - about 8% margin, square, 1,000-1,500 px
  - upscale pixel art with nearest-neighbour so it stays sharp
- Guides suggest an A- or T-pose and no props fused to the body for anything you plan to rig. The blog pages blocked automated reading, so this point is unconfirmed. [scenario guide; tripo blog, unconfirmed]
- `orientation=align_image` turns the model to match the camera in the picture. It needs texture on. [image-to-model]

## 2. Models and low-poly settings
| Model | ID | Use | Faces |
|---|---|---|---|
| H3.1 | `v3.1-20260211` | high detail; SDK default | adaptive; under 20k only with smart_low_poly |
| H3.0 | `v3.0-20250812` | legacy | |
| P1 | `P1-20260311` | "best low-poly performance" | 50 - 20,000 |
| P2 | `P2-20260801` | native quads | up to 50k tris / 25k quads |
[models-and-versions]

- **P series settings:**
  - `face_limit`
  - `quad` (P2 only)
  - No smart_low_poly, geometry_quality or generate_parts settings. [image-to-model P]
- **H series settings:**
  - `smart_low_poly`: clean hand-made-style low poly, 500-20k triangles. It can fail on complex models.
  - `quad`: defaults to 10k faces and forces FBX output.
  - `geometry_quality`: standard or detailed.
  - `auto_size`: real-world metres.
  - `export_orientation`: defaults to +X. Leave it unset if Blender post-processes the model.
  - [image-to-model]
- **Lowering faces after generation:**
  - Use `smart_lowpoly` in the SDK, which is `/v3/mesh/decimate`.
  - Model v3.0 takes 500-20k triangles and has `smart_uv`.
  - Bake is on by default.
  - It can work on named parts only (`part_names`).
  - [mesh-decimate; SDK client.py]

## 3. Separating parts (the hammer arm for the swing)
- **`generate_parts=true` while generating:**
  - H v3.0+ only.
  - Needs texture and PBR off, is blocked by smart_low_poly, and ignores quad.
  - So it can't be done in one low-poly textured job.
  - [image-to-model]
- **`mesh_segmentation` (SDK), which is `/v3/mesh/segment` (v2.0-20260430):**
  - Takes a task id or a GLB.
  - `segmentation_granularity` is simple, balanced or detailed.
  - `split_by_connectivity` is on by default.
  - Gives a GLB whose parts are named `tripo_part_N`.
  - 40 credits.
  - [mesh-segment]
- **`/v3/mesh/smartsegment`:**
  - Takes a text hint such as "hammer arm" and returns a mask and parts.
  - 55 credits on a model.
  - Not in the SDK: it needs a raw call.
  - [mesh-smartsegment]
- **`mesh_completion`, which is `/v3/mesh/complete`:**
  - Fills the hole where a part was cut off.
  - ai_completion costs 50 credits; quick_cap costs 30.
  - Its input must be a segmentation task from the last 7 days.
  - [mesh-complete]
- **Our route:**
  1. Generate low-poly.
  2. Segment on simple.
  3. Check whether the hammer arm is its own part.
  4. If not, split it in Blender ourselves (free).

## 4. Texture
- Texture and PBR are on by default.
- `texture_quality` is fast, standard, detailed or extreme (8K).
- `texture_alignment` is original_image or geometry.
- Keep `model_seed` fixed and change `texture_seed` to re-roll only the texture.
- `/v3/models/texture` re-textures a model, and can do only some parts.
- [image-to-model; models-texture]
- For us: turn PBR off. We repaint to the palette and do the PS2 pass in Blender anyway, so standard quality is enough.

## 5. Multiview input rules
- 2-4 images. The front is required; left, back and right are optional.
- The SDK takes them in the order `[front, left, back, right]`, with `None` for a missing view. [SDK client.py; multiview docs]
- Same object and the same light in every view. The docs say nothing about orthographic views or matching scale. We keep ours orthographic, same scale, same foot line, as for Meshy.
- A 3/4 view has no slot in multiview.

## 6. Rig
- `rig_check` is free and returns `riggable` and `rig_type`. [rig-check]
- `rig`:
  - Rig types: biped, quadruped, hexapod, octopod, avian, serpentine, aquatic, others.
  - Model v1.0 is biped only, v2.5 is for non-humanoids, and v3.0-20260909 is recommended for humanoids and adds "others".
  - Specs: tripo, mixamo, actorcore, unity, unreal, vrm.
  - Output GLB or FBX. It also works on models not made by Tripo.
  - [animations-rig]
- Our raiders have a giant one-sided arm, so rig in Blender as we do now. Use Tripo rig only as a test.

## 7. Credit cost per step
| Step | Credits |
|---|---|
| Image / multiview to 3D, untextured / textured | 20 / 30 |
| + HD texture / 8K / HD geometry | +10 / +20 / +20 |
| + quad / smart low poly / generate parts | +5 / +10 / +20 |
| Texture task (standard / HD / 8K) | 10 / 20 / 30 |
| Segmentation | 40 |
| Completion (AI / quick cap) | 50 / 30 |
| Smart segment (image / model) | 85 / 55 |
| Retopology / decimate (tris / quads) | 35 / 40 |
| Smart UV | 20 |
| Rig check / rig / retarget per animation | free / 25 / 10 |
| Convert (basic / advanced) | 5 / 10 |
- Failed or cancelled tasks are not charged. [billing]
- The pricing page does not say whether P1/P2 cost the same as H. **Measured on 2026-12-03:** P1 image to model, textured, PBR off, 4,000 faces = **50 credits** (not 30). Segmentation = 40, as listed.
- There is no free API tier: it's pay-as-you-go from $1. [pricing]
- **Our planned tests:**
  - Test A (image to 3D on P1, textured, plus segmentation): about 30 + 40 = **70 credits**.
  - Test B (multiview, same settings, plus segmentation): about **70 credits**.

## 8. Plan for the Knocker tests
- **Test A:** the Knocker cut out of the concept (left panel, 3/4 action pose, hammer raised).
  - `image_to_model` with `P1-20260311`, `face_limit=4000`, texture on, PBR off.
  - Then `mesh_segmentation` (simple) to see whether the hammer arm comes off.
- **Test B, only if A fails:** `multiview_to_model` with the Codex v02 front / left (claw side) / back views, same settings, then the same segmentation.
- **Blender pass:** the same cameras and lights as the Meshy compare. Count triangles, parts and open edges.

## Sources
- [developers.tripo3d.ai](https://developers.tripo3d.ai/) (API v3 home)
- [Models and versions](https://developers.tripo3d.ai/en/docs/models-and-versions)
- [Image to model, standard (H series)](https://developers.tripo3d.ai/en/docs/generation-image-to-model/standard)
- [Image to model, P series](https://developers.tripo3d.ai/en/docs/generation-image-to-model/p)
- [Multiview to model](https://developers.tripo3d.ai/en/docs/generation-multiview-to-model/standard)
- [Files (upload)](https://developers.tripo3d.ai/en/docs/files)
- [Mesh segment](https://developers.tripo3d.ai/en/docs/mesh-segment)
- [Mesh complete](https://developers.tripo3d.ai/en/docs/mesh-complete)
- [Mesh smart segment](https://developers.tripo3d.ai/en/docs/mesh-smartsegment)
- [Mesh decimate](https://developers.tripo3d.ai/en/docs/mesh-decimate)
- [Models: texture](https://developers.tripo3d.ai/en/docs/models-texture)
- [Rig check](https://developers.tripo3d.ai/en/docs/animations-rig-check)
- [Rig](https://developers.tripo3d.ai/en/docs/animations-rig)
- [Pricing](https://developers.tripo3d.ai/en/pricing) and [billing](https://developers.tripo3d.ai/en/docs/billing)
- [SDK repository](https://github.com/VAST-AI-Research/tripo-python-sdk) and [PyPI](https://pypi.org/project/tripo3d/). Also the installed `tripo3d/client.py` 1.0.1, read locally: method names, the multiview order, the decimate/segment routes.
- [Guide: Scenario on Tripo image to 3D](https://www.scenario.com/blog/tripo-image-to-3d-model-ai-2026)
- A Tripo blog post on rigging: the page blocked automated reading, so it is unconfirmed.
