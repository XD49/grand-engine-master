# Crash site looks right: hulls sunk, Art's drifts, rocks sunk (Coder 3, 12-24)

Branch `claude/coder3-crash-watcher-460f05`. Bots: `-cw27` (hulls and drifts), `-cw28` (rocks), `-cw6 -cwHullOnly` (shelter), seeds 1, 2, 3. Facts: `facts27hull_seedN.txt`, `facts28rocks_seedN.txt`, `facts6_seed1.txt`. Stills: `hull_seedN_*.png`, `rock_seedN_*.png`, captions in `stills_gaze_hull.txt`.

## Gaps first

1. **The tail hull's shelter is outside the Lead's limit.** Mid 0.85 (was 0.84). Nose 0.67 (was 0.68). **Tail 0.63 (was 0.36).** The limit was 0.05. Seed 1 only. I did not find how much of the Tail's change is real. The measure now counts 38.6 m2 of tail floor, where it counted 23.5 m2, because he can stand on the steel and on the wedge. The drifts are not in the wind rays, so they do not cause it.
2. **Seed 2's whole site lies on a hillside of 17 to 27 degrees.** The hulls lean with it: Nose 27.8, Mid 16.8, Tail 17.1 degrees. It looks like a wreck sliding down a slope. That comes from where the site is placed, not from the sinking. The hull fire there is laid in the Mid hull, because the nose has no level place.
3. **He leaves no tracks on the drifts, and falling snow does not lie on them.** They are meshes, not part of the snow surface. What it would take is in the last section.
4. **Parts of a floor end still show up to 28 cm over the snow.** The rule is met on the average of the last 1.5 m of each end (15 to 27 cm under). Single bits stand higher (seed 1 Nose 28 cm, seed 2 Nose 26 cm).
5. **The floor in the middle stands bare over the snow.** Wanted by the Lead. On seed 3 the Mid hull shows 39 m2 of floor over the snow, 7.4 m2 of it more than 35 cm over.
6. **Steep drift faces, for Art.** After laying on the ground, faces over 36 degrees: seed 1 230 m2, seed 2 595 m2, seed 3 198 m2. On the stills I looked at (seed 1 and 3 site, seed 2 nose bank from 25 m, seed 3 ends) they draw white, no grey rock patches. I did not look at every still.
7. **The drift at a rock's foot is a trail bank squeezed to fit.** It is not made for a rock. It lies on the Watcher's side only.
8. **Nobody walked up a bank by the keys.** The bot sets him 0.3 m over the top of the nose bank and lets go. He stands (all seeds).
9. **"One fire lights the walls" is judged by eye, not measured.** Seed 1 night still: walls warm orange, the open end shows against the sky. Seeds 2 and 3 I did not look at.
10. **The crash regression failed one line once on seed 2** ("set beside the fire ... did not catch"). The same code passed on the run after. Not hunted.
11. **The stills carry the old HUD text.** Coder 6's HUD top is not on main.
12. **Some stills are badly framed.** One 25 m end still has wreckage right in front of the camera.

## What was built

- Art's `CrashSite_v03.fbx` in place of the old model (name and meta kept), and `CrashDrifts_col.fbx` for the solid shapes.
- **Hulls.** Each hull leans with the ground under it (at most 28 degrees), sinks, and is then fitted: the floor is measured, the hull is pitched (at most 12 degrees) and moved until both ends lie 20 cm under the snow. Settings `hullTiltMaxDeg`, `hullEndUnderM`, `hullFitMaxDeg`.
- **Drifts.** The 23 `BERM_` parts take the ground's own material and snow colour. They are laid on the ground whole, never cut, and keep `uv` and `uv2`. All 23 are solid by Art's `COL_` shapes. Settings `banksAsSnow`, `banksSolid`.
- **Hull fire.** The floor search stands on the steel or on a wedge, and never lays the fire, his place or the wood pile under a drift. If the nose has no place, another hull is taken. His place is now picked by his body's own wind rays (it used rays 1.8 times as high, a mistake of mine).
- **Rocks.** Each sinks (A to E 25 cm, low ones 10 cm), leans with the ground (at most 8 degrees), and has a drift at its foot. Numbers are on the rocks page, `reports/art/art-rock-1/coder3-rocks-in-crash-world.md`, second pass.

## Checks (final code)

| Check | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| cw27 hulls and drifts | PASS | PASS | PASS |
| Floor ends under the snow, cm: Nose / Mid / Tail | 20,19 / 19,15 / 17,20 | 18,27 / 17,19 / 18,19 | 19,20 / 20,19 / 18,20 |
| Hull lean, degrees: Nose / Mid / Tail | 14.0 / 5.2 / 7.0 | 27.8 / 16.8 / 17.1 | 10.6 / 8.9 / 4.2 |
| Solid drifts hit from above | 23 of 23 | 23 of 23 | 23 of 23 |
| He stands on the nose bank (1.7 m over the snow) | yes | yes | yes |
| Hull fire laid in | Nose | Mid | Nose |
| Fire, his place, wood pile free of drifts | yes | yes | yes |
| cw28 rocks (7 of 7, drift at every foot) | PASS | PASS | PASS |
| cw22 crash regression | PASS | 1 FAIL, then PASS | PASS |
| cw24 gaze step 1 | PASS | PASS | PASS |
| cw25 gaze step 2 (found after) | 6.2 s | 6.3 s | 6.2 s |

cw26 siege field: PASS, found 5.0 s after the first beat.

**Shelter, seed 1, blizzard** (mean over the roofed floor he can reach):

| Hull | Before | Now, old measure | Now, his body's rays | Floor counted, m2 (before / now) |
|---|---|---|---|---|
| Mid | 0.84 | 0.85 | 0.83 | 13.9 / 30.6 |
| Nose | 0.68 | 0.67 | 0.73 | 15.2 / 15.8 |
| Tail | 0.36 | 0.63 | 0.64 | 23.5 / 38.6 |

The best spot by his body's rays is in the Tail: shelter 1.00, feels like -17.6 C in a blizzard.

## Three stills per seed for the board

`hull_seedN_site_outside.png`, `hull_seedN_inside_by_fire.png`, `hull_seedN_bank_he_stands.png`. All noon, hour SET, written on the picture. Night ones: `hull_seedN_night_by_fire.png`, `_night_to_end_a.png`, `_night_to_end_b.png`. My view: seed 1 and 3 can go to the board, seed 2 should not until the Lead has seen the slope.

## Making the drifts part of the snow surface

- It can be done in my own files: at laying time write each drift's height into the snow grid and do not draw the mesh.
- Then tracks, falling snow and the ground's look follow by themselves.
- Cost 1: he sinks into it like any deep snow. He no longer stands on top of a drift.
- Cost 2: shape finer than the snow grid is lost, and so are Art's UV marks.
- Cost 3: faces of 50 to 60 degrees would be painted as rock by the ground's 36 degree rule.
- Cost 4: wind and settling may flatten them, and the snow save must carry them.
- My guess: half a day to one day to try.
