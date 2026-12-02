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

## v1 (2026-12-02): the REV view, then B2 for the ship
**Director:** picked A, the **1.5× plus crest**. On the camera: while revving, the camera should sit "in between B2 and section view" so the mechanism reads clearly; when the stroke fires, it moves to B2, which shows the light beam better.

**Sheet v1:** `reports/board/img/GM cylinder camera mockup v1/GM - Cyl cam SHEET v1.png`. It has 4 panels:
- G: top view with both glides;
- H: REV view, candidate R1;
- I: REV view, candidate R2;
- J: the ship shot at B2 with the beam.

The single panels are in the same folder, `GM - Cyl cam v1 7 … 10 ….png`. Rebuild with `GM_V1=1` set on the same script.

F now has **two framings**: the **REV view** (the whole burn) and **B2** (the ship).

### The REV view: two candidates, pick R1
| | Camera (a, o, h) | Aim (a, o, h) | Lens | Angle off the cut face | Reads |
|---|---|---|---|---|---|
| **R1 (pick)**, panel H | **−17.0, −12.5, 9.6** | 0, −13.9, 7.6 | **24 mm** (74° wide) | about 5°: almost a section | all 4 pistons, the rods, the whole crank, the pulley and the flywheel edge, all large and square to the screen. The 1-3-4-2 order reads left to right. |
| R2, panel I | −14.0, −4.0, 9.4 | 0, −13.5, 7.6 | 20 mm | about 34°: halfway to B2 | the same parts, but foreshortened. The flywheel and the Casting Wheel come into frame. |

- **Why R1:** it's closest to what the director asked for (a clear mechanism, almost a section). The pistons are about twice as big on screen as in B2, and it still has some depth (the crest, the flywheel and the far arm), so it doesn't read as a flat diagram.
- **Not in frame:** the Master and the lectern are outside R1's frame. The rev dial, shift window and firing lamps are on the HUD (as already said in v0, clash 6). R2 keeps the deck at the frame edge, if the director wants the Master visible.
- **Clear line of sight:** R1 sits over the step 1 terrace at the outer-left corner, 9.6 m up. Its line to the crank (h 4.5) clears step 2 (6.6) at the edge of the cut corridor. No stair, deck or rail is in the frustum.
- **Corner tower check (Art):** option 2's corner exhaust tower is at about a −14, o −9 at 1.5×, which is about 4 m from R1. Art should keep the tower outside R1's frustum (it would sit at the right edge) or keep it slim.

### F glide in (changed)
- **Trigger:** F in the lever ring (unchanged).
- **The move:** from the 3rd-person camera behind the Master (a +0.25, o +3.4, h 6.4) to **R1**. That's about 18 m, so it's **1.3 s** (was 1.1). It's ease-in-out, rising about 2 m mid-way so it passes over the stair rail and step corners. Pink in panel G.
- **The x-ray** opens in the last 0.4 s, as in v0.

### REV → B2 (the ship)
- **Trigger: the lever pull completing.** That's the moment `ShipHold` (0.45 s held) runs out and the engine ships, not the moment the hold starts. A cancelled hold must not move the camera.
- **Timing (proposal):**
  - t 0: the ship. The camera leaves R1, the crank spins up and all 16 stacks fire.
  - t 0–1.2 s: the glide R1 → B2 (green in panel G). It's about 15 m, ease-in-out, with a 1 m rise. During the glide the aim tilts up from the arm (h 7.6) to (a 0, o −15.5, h 12), so the beam's root at the Core comes into frame.
  - t **1.6 s: the beam fires.** The camera has been still at B2 for 0.4 s, so the beam and the explosion read cleanly (panel J).
  - **Out:** after the beam and its explosion, the camera glides back to 3rd person as in v0 (1.1 s).
- **Needs a beam delay (Coder/Systems):** if the beam fires at once when the engine ships today, it needs about **1.6 s between ship and beam** (the spin-up beat). Systems sets the number.
- **Path:** R1 (a −17, o −12.5, h 9.6) → B2 (a −8.5, o +1.5, h 8.2). It moves out and toward the face, so the Master and the deck come back into frame at the end. The ship is the Master's act.

### X-ray rules: unchanged, one note
- They are the same as in v0. It opens late in the glide in, stays open through the ship, and closes after the beam.
- **Note:** R1 looks almost straight at the cut face, so the trench walls of the cut corridor show at the frame's bottom edge (panel H). Art may want the cut box to end flush with the step 1 terrace (h 4.4) on the camera side. It's look-only and doesn't change the rules.

### Updates to the v0 clashes
- Clash 1 (crest height) is closed: A, the 1.5× crest.
- Clash 5: the code camera is replaced by **R1 + B2**, not by B2 alone.
- Clash 6 (the dial on the HUD) matters even more now: R1 has no lectern in frame.

## v2 (2026-12-02): the final REV view (R1 v2)
**Director:** picked R1, with these notes: keep the Master at the far right; square the camera to the section so horizontals stay straight; lower, closer and a wider lens, tilted up a little so it feels big.

**Pictures** (in `reports/board/img/GM cylinder camera mockup v2/`):
- `GM - Cyl cam v2 12 REV hero.png`: the hero shot (panel L);
- `GM - Cyl cam v2 11 top.png`: the top view with both glides (panel K).

**What it shows:**
- All 4 pistons (1 and 4 up, 2 and 3 down), the rods, the whole crank, the front pulley, the flywheel and the Casting Wheel.
- The Master at the lectern, at the far right.
- The horizontals are level. The verticals lean in slightly, because of the 5° pitch-up.
- **I used both:** a small pitch (5°) for the "big" feel, plus lens shift to frame the heads without more pitch.

### Camera numbers for the Coder (south face; turn with `RelicBuild.Turn(side)` like today)
| | Value |
|---|---|
| Position | a −9.5, o −9.7, h 5.0 → **Unity south (−9.5, 5.0, −13.8)** (×1.5 engine units, not ×ArmScale) |
| Aim | straight along +a (east), square to the cut plane a = 0, **pitch +5°** → forward **(0.996, 0.087, 0)** |
| Lens | **12 mm** on a 36 mm sensor = **112.6° horizontal FOV** |
| Lens shift | up **0.08 of the frame width**. Unity Physical Camera `lensShift.y` = 0.08 × aspect (0.142 at 16:9). No x shift |
| Glide in (F) | from the 3rd-person camera to here: about 15.5 m, **1.3 s**, ease-in-out, rising 2 m mid-way (pink in K) |
| Ship glide | the trigger is unchanged (the lever pull completes): here → B2 (Unity south (−8.5, 8.2, −25.0)), **1.2 s**, rising 1 m, the aim tilting up to (0, 12, −8); **beam at 1.6 s** (green in K) |
| Back out | the same as v0: to 3rd person in 1.1 s, after the beam (or on F or a move key during the rev) |

### One x-ray rule change
- The camera stops 0.3 m outside the step 2 face (r 13.8 vs 13.5) and 0.6 m above the step 1 terrace. That's inside the cut corridor, so the stone there is only clear while the cut is open.
- **The cut must be fully open before the camera gets close:** open it over the **first 0.6 s** of the glide in (v1 said the last 0.4 s).
- On the way out, close it only after the camera has left (B2 → 3rd person).
- Everything else is unchanged: only the active face's corridor is cut; deck, lectern, stairs and the other faces never.

## Not done
- The Level Designer was not asked; every geometry number above is measured straight from the v07c and outline v12 FBX.
- There is no board card yet. If the Lead wants one, the sheet is the picture, and the questions are clash 1 (crest height) and the B2 framing.
