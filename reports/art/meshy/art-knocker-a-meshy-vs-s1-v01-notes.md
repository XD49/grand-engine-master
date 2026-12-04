# Knocker A: Meshy test vs Blender s1 (v01 notes)

Date: 2026-12-03. Seat: Office Art 3D. One-raider test of Meshy for low-poly game models.

## What went in
- Source: `grand-engine/office-board/img/art-knocker-a-refined-v01.png` (refined sheet).
- Cropped to single views on white, no text, no scale figure, no ground line:
  `input/knocker_a_front.png`, `_three4.png`, `_side.png`, `_back.png`.
- No prompt text was sent (image-to-3D takes the picture only).

## Meshy jobs (cap 6)
| # | Input | Settings | Result | Credits |
|---|---|---|---|---|
| 1 | 3/4 view | image-to-3D, smart topology (meshy-t2.5), target 4,000 tris, texture meshy-n1 2K | 3,835 tris. Good shape; sack and hammer shaft painted grey-blue (wrong). | 15 |
| 2 | front view | same | 4,054 tris. Best: slit, plate, hammer, spikes, wheel, claw all read. | 15 |
| - | front + side + back | multi-image-to-3D (meshy-7.1) | Refused at submission: Meshy's content filter wrongly flagged it as NSFW. Not run, not charged. | 0 |

Total: 2 jobs run, 30 credits (account balance before: 2,548). 1 refused attempt.
Each job took about 2-3 minutes. Task IDs are in the `_meta.json` sidecar next to each GLB.

## Files
- `job1-three4/knocker_a_meshy_three4.glb` + `preview.png`
- `job2-front/knocker_a_meshy_front.glb` + `preview.png`

Reserve: the Office Lead keeps 3 jobs in reserve. Use one only if the Blender cleanup shows a real gap (for example a back-view job for the open back).

## First read (from Meshy's own preview renders only)
- Shape: close to the sheet. Hammer arm on its right, spiked block at the ground, front plate, dark hood with the red slit, sack and junk on the back, claw arm on its left.
- Colour: Meshy paints a soft, painterly texture, not our flat PS2 look. We would recolour to the palette and do the PS2 pass in Blender anyway.
- The previews say nothing yet about holes, thin bits, floating parts or the back. That is checked in Blender.

## Blender pass (GPU cleared by the Office Lead; 3 short background runs, Eevee + ray tracing, never Cycles)
- Script: `make_knocker_a_meshy_compare_v01.py`. Opens the s1 v02 blend (not saved over), hides the s1 Knocker,
  imports the job 2 GLB, faces it +X, scales it to 5.0 m, origin at the feet, recolours it, renders through the s1 cameras.
- Recolour: flat steps from the Meshy texture's own brightness: hood dark #2A1A1A, body #6A2E28 / #7A3A30, worn #8A4A3A,
  sack #6E5A44; bright red texels -> the slit #FF3B2E (emissive), plus one point light at the slit. No other light on it.
- Gotcha: the GLB comes in facing -Y and the glTF importer leaves the object in quaternion mode, so rotate the mesh data.
- Outputs: `renders/KnA_meshy_{front,side,back,threeq}_v01.png`, `renders/stats.json`, `PH_KnockerA_meshy_v01.blend`.
- Sheet: `art-knocker-a-meshy-vs-s1-v01.png` (top s1 v02, bottom Meshy; same cameras; the Master 1.8 m), made by
  `compose_knocker_a_meshy_vs_s1_v01.py` (Pillow, no GPU).

## Comparison
| | Blender s1 v02 | Meshy job 2 |
|---|---|---|
| Triangles | 4,192 | 4,054 (target 4,000) |
| Height | 5.3 m to the spikes | 5.0 m (scaled, as asked) |
| Time to first model | a script session by hand | ~3 min, 15 credits |
| Parts | named, split parts | one mesh: 73 pieces after welding seams, 56 of them tiny floaters (chain links, rods) |
| Holes | none | 56 open edges after welding (at the floaters); 3,090 before welding are just UV seams |
| Hammer arm reads? | yes, clear of the body (v02 fix) | yes (shaft + spiked block on the ground), but close to the body like the sheet: the v02 clearance fix is not there |
| Back (weak side) | open frame, pipes | closed body under the sack: the open frame is missing (Meshy guessed the back) |
| Colour | flat palette + PS2 noise | from Meshy's 2K painted texture: patchy, lower body too dark |
| Ready to rig? | yes | no: cut the hammer arm out, clean the floaters |

## Verdict
- Meshy gets closer to the concept's shape (round hood, sack, junk, chains, claw) at the same triangle budget, in minutes.
- It is not game-ready as is: one fused mesh, small floaters, the hammer arm not split for the swing, the weak back missing,
  and a texture that needs a repaint for the PS2 pass.
- Best use: a fast first shape for busy, junk-covered raiders, then a Blender cleanup pass (weld, delete floaters, split
  the hammer arm, model the open-frame back, recolour + PS2 pass). Simple raiders stay faster in Blender by script.
- Reserve jobs not used. A back-view job would not fix the back on its own (it makes a separate model); the 3-view job that
  would have helped was refused by Meshy's filter. The back is quicker to model in Blender.
