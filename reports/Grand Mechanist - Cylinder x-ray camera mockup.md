# Grand Mechanist: cylinders, x-ray and camera mockup (v0)

GM, 2026-12-02, for the Lead. The director asked for a mockup of where the cylinders go, and how the x-ray and the camera work, because both change how the game plays. Nothing is committed.

**Sheet:** `reports/board/img/GM cylinder camera mockup/GM - Cyl cam SHEET.png` (6 panels, A to F).
**Single panels:** in the same folder, `GM - Cyl cam 1 top.png` … `6 code F cam today.png`, plus `5b F end framing no xray.png`.
**Script:** `tools/blender/gm_cylinder_camera_mockup.py`. It imports the real outline v12 FBX and the v07c FBX and adds proxy cylinders. It's a mockup only and exports nothing to the game. Blend: `…/_gm_cyl_cam_mockup.blend`.

**Built on what's locked:** 4 straight-4 engines in a plus, vertical pistons, one row per face, firing order 1-3-4-2. The pulley (front) end faces the centre; the flywheel (bellhousing) and the lever are at the outer end. That's option 2, the Flywheel Throne. Engine scale is 1.5×. The v07c fixes the flywheel at centre (a 0, o −7.5, h 4.5), Ø 6.8, so **the crank axis is h 4.5**. F works only on the Pulpit and glides the camera to the director's B framing with the x-ray on.

Terms (south face): **a** = metres along the face (+ east), **o** = metres out from the face line (− = into the engine; r = 23.5 + o), **h** = height.

## (a) Where the cylinders go: panels A, B, C
| Part | Where | Size |
|---|---|---|
| Cylinders 1–4 (1 is innermost) | a 0, **o −19, −16, −13, −10** (r 4.5 / 7.5 / 10.5 / 13.5) | bore 1.8, stroke 2.7, rod 4.8, pitch 3.0 (option 2 numbers ×1.5) |
| Pistons, swept | **h 7.5–11.7** (top dead centre: piston top at 11.7) | — |
| Crank | along the arm at h 4.5, from the flywheel hub (o −8) in to o −20.3 | pulley/front power take-off at o −20.3..−20.5, under the Core |
| Crankcase | a ±2.1, o −20.1..−8.6, h 0.45–7.3 | buried in the steps |
| Cylinder jacket + head | a ±1.3 / ±1.45, h 7.3–13.05 | **stands 4.25 m above the pyramid top (8.8)** |
| Exhaust headers | off the a+ side (east, away from the F camera), to the corner tower | — |

How each part relates to v07c (measured from the FBX files):
- **Deck and lever:** the lever stands at o −1.55, h 4.06. The outermost bore (cylinder 4) is 8.4 m further in, behind the Casting Wheel (o −4.2) and the flywheel (o −7.5). From the deck, the lectern, the Casting Wheel, the flywheel and the cylinder row line up one behind another, straight in from the Master.
- **Trays and P2 shelf:** at o 0..+2, out at a ±10.5..14.5 and a ±4.5. They're nowhere near the cylinders, which stay within a ±2.1 and o ≤ −8.6.
- **Stairs:** in the face slot at o −1.55..−0.35. Nothing crosses them.
- **Flywheel bay reserve** (o −7..−8): the crankcase ends 0.6 m short of it. ✓
- **Iso rule B8** (nothing over 4.9 m within 7 m of the face): the nearest block is at o −8.6. ✓ The lever and the shelf stay visible in iso (panel C).
- **In the factory view (panel C)** the four rows read as a plus crest on the temple: one crest per face, which matches "learn one face, know all four".

## (b) The play camera, the F glide and the end framing: panels A, B, D, E
1. **Factory iso (C):** the normal build view. The cylinders are closed (no cut); the heads and stack fire show which face is running.
2. **3rd person (D):** on foot, on the trays, stairs and deck. On the deck, facing in, the flywheel (Ø 6.8) fills the view and hides the block behind it. That's fine: you press F here.
3. **F glide:** F works only in the lever ring. The camera glides about 9 m in 1.1 s (today's timing), on an ease-in-out arc with a small rise. It goes from behind the Master (a +0.25, o +3.4, h 6.4) to the **outer-left** (the director's side):
   - **Proposed end framing "B2"** (panel E): camera at **a −8.5, o +1.5, h 8.2**, aimed at (a 0, o −11, h 7.0), **14 mm lens** (the director's lens, 104° wide).
   - In frame: the cut arm's flank with all 4 pistons, the crank, the flywheel and the Casting Wheel. The Master and the lectern sit lower right.
   - It keeps B's idea: an off-axis wide lens, looking across the arm's side from the outer left. It's simply set higher, because the bores now run at h 7.5–11.7.
4. **Leaving:** F again or a move key glides back the same way (1.1 s). The x-ray closes during the first 0.3 s.

## (c) The x-ray: panels B and E
- **What it cuts:** the camera-side half (a < 0) of the **active face's arm corridor**, at o −20.2..−8.0 and h 2.2–16. That covers the crankcase, the jacket, the head **and the steps 1–3 stone** in the corridor. The cut faces are lit orange, with dark bore liners.
- **What it reveals:** pistons 1–4 running 1-3-4-2, the rods, the crank, the inner face of the flywheel, and the bevel shaft to the Casting Wheel.
- **Never cut:** the deck, the lectern, the lever, the stairs, the trays and the other three faces. Only the face you stand on is cut, even when two faces run at once.
- **When it turns on and off:**
  - **On** during the last 0.4 s of the glide in: the cut sweeps open from the near end.
  - **Stays open** for the whole burn, including the ship finale. All 16 stacks firing is the reveal.
  - **Closes** when you leave (F or a move key), when the face stalls, or after the beam fires.
  - Open for Systems: does a raid alarm kick you out of the burn view? My suggestion is no; you leave yourself.

## (d) What the player does in each view
| View | The player… |
|---|---|
| Factory iso | builds belts and inserters into the trays, sets up the shelf picks, and reads which crest is firing |
| 3rd person (ground) | hand-feeds with E at the trays, then climbs a stair (the rite: feed below, climb, burn) |
| 3rd person (deck) | walks into the lever ring; the F prompt shows |
| F burn view (B2 + x-ray) | revs (gas), shifts in the shift window (rev-and-shift), watches the pistons and fire to read the stroke, pulls the lever to ship; the rev dial is on the HUD, low left (as in B) |
| Raid 3rd person | fights; the engine is closed, and the crests are the landmark |

## Clashes with v07c and today's code (please route)
1. **Height (needs a director call).** With the crank at h 4.5 (set by the v07c flywheel) and 1.5× parts, the heads reach **13.05 m, 4.25 m above the pyramid top**. The cylinders can't fit inside the pyramid, which changes the silhouette into a "plus crest".
   - Alternative: keep the moving parts at 1.0×. The crest top is then about 10.2 m (1.4 m above the top), but the pistons are smaller in the x-ray.
   - I recommend the 1.5× crest: the pistons read big in F, and the crest is the temple's reason to exist.
2. **The x-ray must cut stone, not just Block** (Coder, Art). The crank (h 4.5) and the lower part of the cylinders 1–2 sweep (below 8.8) are inside steps 1–3. Today `Section.shader` cuts only Block, StackBases and Stack_*.
3. **The outline needs a channel per arm** (Art): a ±2.1, o −20.1..−8.6, through steps 1–3. Also, cylinder 4 (o −10) sits right on the step 2 edge (o −10). Pick one: move the step edge, or accept the overhang shown.
4. **Block vs Core sockets:** the block's inner end (r 3.4) is only 0.16 m from the socket ring (r ≤ 3.24). It's tight; Art may trim the head end.
5. **Today's F camera** (`RelicView.CamPos` R15 pose ×1.516 = a −14.95, o −0.57, h 3.3; panel F):
   - it sits **below the deck top (3.9) and the rails**;
   - it sees the lectern **edge-on from 15 m away**;
   - the step 1–2 corner fills the lower left.
   It should be replaced by B2 (Systems' C3 item 2 already flags it).
6. **The lectern faces south (out), but the cut faces west**, so no single camera reads the dial and the pistons well. **The rev dial has to live on the HUD** in F (B's low-left dial). The world lectern stays in frame as the anchor.
7. **Systems' parts list A8 says "bores x-ray at h ≈ 6.45".** With these numbers the swept band is h 7.5–11.7. Update A8.

## Not done
- The Level Designer was not asked; every geometry number above is measured straight from the v07c and outline v12 FBX.
- There is no board card yet. If the Lead wants one, the sheet is the picture, and the questions are clash 1 (crest height) and the B2 framing.
