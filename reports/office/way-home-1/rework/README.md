# Way home, rework (seeds 1–3)

**These results are for game 498873ce1 only.**
- Every run on this page is on 498873ce1.
- sleeper-1 has since had new nose models (778586049), and struts on closed hull cells and filled pockets (fbb1c412a).
- So the nose and hull results here (seed 1 NW and W, seed 3 NE and N) do not count for fbb1c412a or later. RETEST-5 tests those places again.

**Builds.**
- Game: **498873ce1** for every run.
- Test code:
  - **591b02bac**: the rework runs of seeds 1–3.
  - **3a191b01e**: the seed 1 climb (point 3) and the grid-only runs with the mended step rule. Same game.
  - **d05256f51**: the face sample (the Lead's 19 rows) and the back-out at every hold, seeds 1–3. Same game.
    - A first try on 677852d71 was stopped. Its back-out walked him toward the place where he had stopped, so it could not show him coming free. That try's lines are not used.
- Branch: office/way-home-1. The first pass (55b30b516) stays as it was in `../README.md`.

**What is forced.**
- Every walked row: **FORCED (machines removed, warmth and health held)**. Warmth and health are set back to 100 every editor frame. The switch is `CW62_HOLD` (1 = hold, 0 = no hold); every line in the run lines starts with which one was on.
- The 20:00 stills, the grids and the maps are **without the hold**. For the stills the clock is set to 20:00 (FORCED). It reads 20:02–20:04 when the picture is taken.
- In the seed 1 extras, placing him at a step or at a row's foot is FORCED (said on each line).
- Warmth and time-to-death are not in these tables.

**The words in "back".**
- **died at**: he died there. This did not happen with the hold.
- **held at … after N STUCK lines**: the walker gave up after N STUCK lines.
- **not there in time**: time ran out with no STUCK line.

**After every hold or stop: "dead end, came free" or "HELD, did not come free".**
- The test: S held for 2 s, facing the way he was going. Then W held, with the mouse turned, toward a point 8 m back the way he came, for up to 10 s.
- If the furthest he gets from where he stopped is 3 m or more, he came free.
- Only "HELD, did not come free" is a finding.
- The rework runs (591b02bac) did not do this, so every hold was walked again (section "The holds again").

**Grid NO marks.**
- "grid only" = the grid said NO and nobody walked it.
- "[grid, old step rule]" = the first-pass rule: a rise of more than 0.30 m in one 0.25 m cell was refused. That rule is wrong; see "Where 0.30 m comes from" and "The two steps".

## Where 0.30 m comes from (MoveBody read only)

- The player is made in `SurvivalValley.cs:48`: `Player.Settings = settings.walker`.
- The valley settings asset has `stepOffset: 0.3` (`OneValleySettings.asset:66`; default in `ValleySettings.cs:71`).
- `Walker.ApplyBody` (`Walker.cs:109`) puts it on the CharacterController: `c.stepOffset = s.stepOffset` (0.30). It also sets `c.slopeLimit = max(slopeLimitDeg 45, MoveBody.MinSlopeLimitDeg)`.
- `MoveBody.cs:95`: MinSlopeLimitDeg = max(walkCapDeg 50, handsToDeg 50) + 5 = **55°**. The log says the same: "controller step 0.30, slope limit 55".
- **MoveBody has no step rule of its own.** It refuses by slope. It takes the steeper of a centred and a forward probe (0.75 m), then `MoveRules.Slope(steep / k)` with k = walkCapDeg / refuseUpDeg = 50/42, so it refuses at **50°** and over. Hands come in from 42° to 50°.
- So 0.30 m is only the controller's step offset. A cell rise of 0.30 m in 0.25 m is not a refusal in the game. The grid's old one-cell test refused things he walks over.
- `MoveRig.cs:166` (stepOffset = min(0.4, height × 0.3)) is for MoveRig walkers, not the player.

**The mend (test code only, 00ea64240).** The grid now refuses only where the game's own slope reading over 0.75 m is 50° or more. `CW62_STEP=old` gives the old rule back.

## The two steps on seed 1 (with the hold)

| | Step E (24.4, -157.6) | Step W (-34.3, -155.8) |
|---|---|---|
| going up is | west | east |
| ground height −1.5 … +1.5 m | 12.01, 12.35, 12.71, 12.90, **13.20**, 13.21, 13.22, 13.24, 13.27 | 12.06, 12.16, 12.27, 12.32, **12.70**, 12.89, 12.96, 13.54, 13.67 |
| collider, low side | `Chunk 8,7 ground` (MeshCollider) | `Chunk 6,7 ground` (MeshCollider) |
| collider, the step | `Chunk 8,7 ground`: a rise in the ground mesh (0.30 m between −0.25 and 0 m) | `COL_BERM_NoseBank` (CrashDrifts_col, MeshCollider): the bank's edge |
| the game's slope reading (0.75 m) | 25° | 37° |
| W only, 6 s | **WALKED OVER**, +1.88 m past | **WALKED OVER**, +0.93 m past |
| W + Space, 3 tries | 3/3 over | 3/3 over |

Stills: `seed1/04_step_E.png`, `05_step_E_space.png`, `06_step_W.png`, `07_step_W_space.png`.

**What this means.**
- Seed 1 W and seed 3 E: he walked past a step the old grid refused. The old rule was wrong, so the step rule was mended and the grids were rerun for every seed (below).
- **Seed 1 E, correction b):** he is not held by the 0.30 m step; he walks over it. He is held at x 22.3–22.6, where the ground rises about 6.3 m in 2 m. **The steep face holds him.** His own walk read 56.7° there.

## The holds again: did he come free? (d05256f51, with the hold)

Each place where he was held in the rework runs:
- He was placed FORCED 3 m before it, on the way he came.
- W was held toward the point he had been going to, for up to 10 s.
- Then the back-out.

| place (the rework's hold) | this time | S 2 s | the furthest from the stop | result |
|---|---|---|---|---|
| seed 1 E back, the face (22.4, -157.9) | stopped at (22.6, -158.1); slope 32.8°, the game refuses | 3.93 m | 7.80 m | **dead end, came free** |
| seed 1 NW back, the nose pinch (-23.3, -151.6) | stopped at (-23.0, -151.6) | 3.68 m | 7.81 m | **dead end, came free** |
| seed 1 W back, the nose pinch (-24.1, -152.7) | stopped at (-24.1, -152.6) | 3.83 m | 7.81 m | **dead end, came free** |
| seed 2 SE out (50.0, -132.3) | stopped at (49.3, -131.9); slope -54° on rock | 0.95 m | 4.85 m | **dead end, came free** |
| seed 3 NE out, the nose (38.5, -106.6) | stopped at (38.6, -106.5); **after S, a second stop at (35.6, -105.1), cause not measured**: up to 10 s of W toward (31.5, -102.7) moved him nowhere | 3.29 m | 3.29 m (W back moved him no further) | **dead end, came free**, only just: all of it from S |
| seed 3 N back, the nose (34.8, -104.6) | stopped at (34.7, -104.8) | 3.78 m | 7.82 m | **dead end, came free** |

- **No "HELD, did not come free" anywhere.** Each place was tried once.
- **Came free is not got home.** On seed 1 NW and W he came free, but neither way took him home: the back-out walks him away from home, and the test did not walk him home after it. The back-out runs did not test getting home; the line walks above did: after the stop, seed 1 E and seed 3 N got home by the grid's other way, seed 2 SE and seed 3 NE got home the same way, and seed 1 NW and W did not get home.
- **Seed 3 NE: the back-out target lay west, (31.5, -102.7), 8 m back the way he came, while his hull place is north-east of the stop.** So the second stop at (35.6, -105.1) was on a way that leads away from home. Its cause was not measured.
- The 31 nose-pinch stops on seed 1 are all within 3 m of the pinch (-23.2, -151.6). Both nose-pinch holds tried here are 0.1–0.9 m from it, and he came free from both. The other stops were not tried one by one.
- Stills (stop and after): `sample/seed{1,2,3}/`.

## Seed 1 (with the hold)

| line | way out [grid] | back the same way [grid, old step rule] | shortest home [grid] | out [walked] | back [walked] | steepest on the way home |
|---|---|---|---|---|---|---|
| E | 65.1 m | NO at (24.4, -157.6), 0.30 m step: **wrong, he walks over it**; the face holds him | 72.8 m, **grid only, slanting across the face** | there; 65.7 m in 59 s | **HOME**. Same way: **held at (22.4, -157.9) after 8 STUCK lines** (on the face). Then the grid's way: home. In all 157.5 m in 189 s | walked **56.7° at (22.3, -157.7), at or over the cap**; grid back 77° at (21.7, -157.6) |
| NE | 61.3 m | YES | 61.3 m | there; 59.2 m in 40 s | **HOME** the same way, 59.2 m in 38 s | walked 16.2°; grid 23° |
| N | 61.4 m | YES | 61.4 m | there; 59.2 m in 38 s | **HOME** the same way, 59.4 m in 40 s | walked 12.1°; grid 21° |
| NW | 65.0 m | YES | 65.0 m | there; 63.0 m in 41 s | **NOT home**. Same way: **held at (-23.3, -151.6) after 9 STUCK lines**. Grid's way from there: **held at (-23.2, -151.6) after 9 STUCK lines**. Touching `COL_BERM_Wedge_Nose_Open`, `HULL_Nose` | walked 13.9°; grid 27° |
| W | 70.0 m | NO at (-34.3, -155.8): **wrong, he walks over it** | 70.0 m | there; 67.6 m in 42 s | **NOT home**. Same way: **held at (-24.1, -152.7) after 2 STUCK lines**. Grid's way: **held at (-24.0, -152.4) after 9 STUCK lines**. Nose pinch, as NW | walked 15.1°; grid 42° |
| SW | 74.1 m | YES | 74.1 m | there; 71.8 m in 43 s | **HOME** the same way, 71.4 m in 63 s | walked 13.1°; grid 29° |
| S | 74.2 m | YES | 74.2 m | there; 72.3 m in 55 s | **HOME** the same way, 71.1 m in 44 s | walked 12.0°; grid 41° |
| SE | 70.3 m | YES | 70.3 m | there; 68.5 m in 58 s | **HOME** the same way, 69.3 m in 44 s | walked 12.4°; grid 41° |
| NE, **no hold** (first pass, 55b30b516) | 61.3 m | YES | 61.3 m | 59.1 m in 40 s | **HOME** the same way, 59.1 m in 42 s | – |

- **Nose pinch stops: 31** (held within 3 m of (-23.2, -151.6)).
- In the seed 1 rows, the grid's "steepest fall line crossed" reads 55° at (-23.1, -157.3) on every line. That is the bank beside his hull place. It is 0.5 m from home and is not a face on the way, so it is left out above.
- "Close to the cap" (45–50°) on seed 1: none walked. Only E is at or over the cap, at the face.

### Seed 1 E: the grid's way and a straight gap (correction c)

**The grid's E way home, 72.8 m: grid only, slanting across the face.**
- The grid reads 49° along the way at (21.7, -144.8), close to the cap.
- It crosses a fall line of 60° there; the way goes across the face, under the cap.
- **Walked with the hold: HOME.** 70.6 m in 51 s. His walk read 33.0° at most, at (19.6, -144.5).
- Still: `seed1/02_extra_E_grid_end.png`.

**The shortest way through a gap open straight up.** Rows z -106 … -112 were scanned every 0.25 m, straight west x 30 → 14, old step rule:

| rows | straight west | steepest reading |
|---|---|---|
| -106.00 … -107.75 | OPEN | 43–45° |
| -108.00 … -108.75 | refused (old one-cell rule) | 38–48° |
| **-109.00** | **OPEN** | 46°, close to the cap |
| -109.25 … -110.25 | refused | 46–53° (-109.75 reads 53°) |
| -110.50 … -112.00 | OPEN | 47–48°, close to the cap |

- The gap chosen was z -109.00, the one nearest the -108..-110 band asked for. The way is 51.5 m to the gap, 16.0 m straight west through it, then 64.6 m home by the grid = 132.1 m. Steepest along it: 47° at (1.4, -126.8), close to the cap.
- **Walked with the hold: HOME.** 128.6 m in 84 s. His walk read 35.7° at most, at (20.4, -109.1).
- Still: `seed1/03_extra_E_gap_end.png`.

### Seed 1: the face north and south (rows)

**The step rule used for the rows: the mended one.**
- A row is refused only where the game's slope reading over 0.75 m is 50° or more going up.
- The one-cell test (more than 0.30 m in a 0.25 m cell) is dropped. He walks over both steps that test refused (see "The two steps"), and MoveBody has no step rule of its own.
- An "open" row also needs a reading of 35° or more, so that it is part of the face.

**The face:** from **z -43** (north end: 5 rows under 35°) to **z -308** (south end), 266 rows of 1 m.

**The walk:**
- Placed FORCED 6 m east of the face's steepest cell, then W held west at the row's far point (6 m west of the face) for 25 s. No way round, no jump.
- The test's "over" needs him within 0.6 m of the far point.

**The Lead's sample (d05256f51, 19 rows; each walked once):**

| row z | the grid's steepest reading going west | the test's mark | where he stopped | after |
|---|---|---|---|---|
| -50 | 39° | over | – | – |
| -55 | 48°, close to the cap | over | – | – |
| -60 | 48°, close to the cap | over | – | – |
| -65 | 49°, close to the cap | over | – | – |
| -73 | 48°, close to the cap | over | – | – |
| -78 | 46°, close to the cap | over | – | – |
| -84 | 48°, close to the cap | over | – | – |
| -90 | 44° | over | – | – |
| -95 | 45° | over | – | – |
| -100 | 46°, close to the cap | NOT over | (19.84, -100.22): 5.41 m **west of** (past) the face, +2.03 m up; 0.63 m from the far point | dead end, came free |
| -105 | 44° | NOT over | (18.84, -105.57): 6.41 m past the face, +2.35 m up; 0.70 m from the far point | dead end, came free |
| -110 | 47°, close to the cap | over | – | – |
| -115 | 50°, close to the cap (rounded; under the cap, or the row would be refused) | over | – | – |
| -280 | 49°, close to the cap | over | – | – |
| -285 | 45° | NOT over | (19.05, -284.36): 6.20 m past the face, +2.19 m up; 0.67 m from the far point | dead end, came free |
| -291 | 43° | NOT over | (20.07, -291.27): 5.43 m past the face, +1.76 m up; 0.63 m from the far point | dead end, came free |
| -296 | 44° | NOT over | (20.75, -296.03): 5.25 m past the face, +1.64 m up; 0.75 m from the far point | dead end, came free |
| -301 | 38° | over | – | – |
| -303 | 36° | NOT over | (21.26, -303.43): 6.49 m past the face, +1.90 m up; 0.65 m from the far point | dead end, came free |

- **He got past the face's steepest cell on all 19 rows,** 1.6–3.0 m up.
- On 13 rows the test marks "over". On 6 rows the walk ended 0.63–0.75 m from the far point, just outside the test's 0.6 m mark, so the test printed "NOT over". Those 6 were all 5.3–6.5 m past the face.
  - What stopped him there was not measured; this walk logs no STUCK count.
  - So "NOT over" on these rows is the test's own end mark, **not the face**. No row disagrees with the grid: the grid called all 19 open.
- No row was HELD, so no neighbouring rows were added.
- The row stills were not taken; the lines are in `runlines/wh_sample_s1.txt`.

**All 81 open rows (the mended grid, 3a191b01e), with what was done:**
- Walked (above): -50, -55, -60, -65, -73, -78, -84, -90, -95, -100, -105, -110, -115, -280, -285, -291, -296, -301, -303.
- **Open by the grid, not walked:** -48, -49, -51, -52, -53, -54, -56, -58, -59, -61, -64, -71, -72, -74, -75, -76, -77, -79, -81, -82, -83, -85, -86, -87, -89, -91, -92, -93, -94, -96, -97, -98, -99, -101, -102, -103, -104, -106, -107, -108, -109, -111, -112, -113, -114, -281, -282, -283, -284, -286, -287, -288, -289, -290, -292, -293, -294, -295, -297, -298, -299, -300 (62 rows).
- **Refused (a reading of 50° or more going up):** every row from -116 to -279 (164 rows, 50–85°; the face rises up to 14 m in 8 m), and -57, -62, -63, -66 … -70, -80, -88 (50–54°).
- **Not part of the face (open, but under 35°):** -43 … -47 and -302, -304 … -308 (30–34°).

**The old-rule walks (test build 591b02bac, the old step rule, 15 open rows, all walked):**
- 11 marked "over": -108 … -113, -280 … -284.
- 4 marked "NOT over": -288, -289, -294, -299. They stopped at x 19.75–20.02, 5.38–6.75 m past the face, +1.8–1.9 m up, 0.62–0.78 m from the far point. That is the same end-mark miss as above, past the face.
- Whether he came free on those 4: **not known**. The log shows none; the next row was placed FORCED.

### Seed 1: the tree climb, point 3 (with the hold, 3a191b01e)

| try | took hold | highest | end |
|---|---|---|---|
| bare hands, no tree, y -145 | 1 | 5.00 m (top about 3.33 m) | over: 'over the laid-back crest' |
| bare hands, no tree, y -142 | 1 | 4.47 m (top about 2.77 m) | over |
| the trunk at the foot, y -145 | 2, lunges 2 | 3.32 m | **not over**: on the wall, 1.50 m up; let go with Left Ctrl |
| the trunk at the foot, y -142 | 1 | 4.36 m (top about 2.75 m) | over |

- The tree: the nearest live one was a dead tree at (113.9, -135.9), 92 m from the face's foot.
- The grid had no way there from the hull side, so the game's own way was used: there, 103 m in 118 s.
- The axe: 4 strikes in 19 s, felled. A 3.9 m thin tree, 14 kg, dragged 91 m in 106 s.
- Stills: `seed1_point3/01…10`. Map: `seed1_point3/map_seed1.png`.

## Seed 2 (with the hold)

| line | way out [grid] | back the same way [grid, old step rule] | shortest home [grid] | out [walked] | back [walked] | steepest on the way home |
|---|---|---|---|---|---|---|
| E | 61.9 m | YES | 61.0 m | there; 78.7 m in 149 s | **HOME** the same way, 62.9 m in 51 s | walked 39.5° at (38.4, -126.8); grid crosses a 53° fall line at (46.9, -128.2), **slanting across the face** |
| NE | 62.2 m | NO at (50.1, -102.4), 0.34 m (54°): walked, **he came home that way** | 62.0 m | there; 62.0 m in 52 s | **HOME** the same way, 62.0 m in 46 s | walked 27.9°; grid 51° at the refusal |
| N | 65.4 m | NO at (29.1, -104.7), 0.45 m (52°): walked, **he came home that way** | 65.4 m | there; 63.2 m in 45 s | **HOME** the same way, 62.6 m in 61 s | walked 25.1°; grid 44° |
| NW | 70.0 m | YES | 70.0 m | there; 67.1 m in 46 s | **HOME** the same way, 69.1 m in 72 s | walked 18.8°; grid 35° |
| W | 72.6 m | YES | 72.6 m | there; 73.0 m in 58 s | **HOME** the same way, 73.6 m in 79 s | walked 41.4° at (-5.9, -127.2); grid **45°, close to the cap** |
| SW | 74.5 m | NO at (13.1, -145.2), 0.33 m (53°): walked, **he came home that way** | 74.5 m | there; 76.7 m in 62 s | **HOME** the same way, 78.5 m in 85 s | walked 43.4° at (-9.7, -161.7); grid **46°, close to the cap** |
| S | 70.0 m | NO at (31.4, -131.9), 0.36 m (55°): walked, **he came home that way** | 70.0 m | there; 77.1 m in 94 s | **HOME** the same way, 72.0 m in 70 s | walked 38.8°; grid 42° |
| SE | 74.4 m | YES | 64.9 m | **NOT there: held at (50.0, -132.3) after 10 STUCK lines**, `Chunk 9,7 ground`, slope 33.9° under him; 38.7 m in 91 s | **HOME** the same way, 36.1 m in 47 s | walked 41.8° at (50.1, -130.7) |

- Correction a): in the first pass, seed 2 E (66.4, -127.6) and SE (50.0, -132.3) said "died". With the hold, **E gets out and home**. **SE is held at (50.0, -132.3) after 10 STUCK lines**, the same place, so that one is a hold, not only a death.
- The four seed 2 NOs (NE, N, SW, S) are not "grid only" any more: he walked them home.
- Nose pinch stops: 0.

## Seed 3 (with the hold)

| line | way out [grid] | back the same way [grid, old step rule] | shortest home [grid] | out [walked] | back [walked] | steepest on the way home |
|---|---|---|---|---|---|---|
| E | 70.4 m | NO at (49.3, -104.7), 0.31 m (51°): **wrong, he walks over it** | 70.4 m | there; 67.6 m in 49 s | **HOME** the same way, 69.9 m in 50 s | walked 7.3°; grid **45°, close to the cap** |
| NE | 73.8 m | YES | 73.8 m | **NOT there: held at (38.5, -106.6) after 9 STUCK lines**, `HULL_Nose`, `COL_BERM_Wedge_Nose_Open`; 22.6 m in 71 s | **HOME** the same way, 3.6 m | walked 10.4° |
| N | 74.0 m | NO at (33.8, -96.2), 0.31 m (51°) | 74.0 m | there; 71.5 m in 43 s | **HOME**. Same way: **held at (34.8, -104.6) after 2 STUCK lines**, touching `HULL_Nose`, `COL_BERM_Wedge_Nose_Open`. Then the grid's way: home. In all 79.0 m in 70 s | walked 11.3°; grid 36° |
| NW | 69.6 m | YES | 69.6 m | there; 67.8 m in 43 s | **HOME** the same way, 68.9 m in 53 s | walked 13.9°; grid 38° |
| W | 63.8 m | YES | 63.8 m | there; 61.8 m in 41 s | **HOME** the same way, 62.0 m in 41 s | walked 12.9°; grid **45°, close to the cap** |
| SW | 60.9 m | YES | 60.9 m | there; 59.0 m in 37 s | **HOME** the same way, 58.7 m in 33 s | walked 9.5°; grid 40° |
| S | 61.1 m | YES | 61.1 m | there; 59.1 m in 43 s | **HOME** the same way, 59.0 m in 33 s | walked 4.4°; grid 26° |
| SE | 65.3 m | YES | 65.3 m | there; 62.6 m in 46 s | **HOME** the same way, 62.7 m in 36 s | walked 3.4°; grid 24° |

- Nose pinch stops: 0 (counted within 3 m of (38.7, -102.3)). The NE hold is 4.4 m from it, at `HULL_Nose`.

## The grids again, with the mended step rule (no hold, no walking; 3a191b01e)

| seed | back the same way refused | the rest |
|---|---|---|
| 1 | **E only**: at (22.4, -157.6), a face of **52°** (the game's reading). Shortest home 72.4 m, **grid only, slanting across the face** (49–50° along it, close to the cap). | NE, N, NW, W, SW, S, SE: YES |
| 2 | **NE only**: at (50.1, -102.4), a face of **51°**. He walked it home anyway (above). | all YES |
| 3 | none | all YES |

- The mended grid still does not see the nose holds: seed 1 NW, W; seed 3 NE, N. Those are colliders (`HULL_Nose`, `COL_BERM_Wedge_Nose_Open`), not slope.
- The maps: `grid_mended/seed{1,2,3}/map_seed{N}.png`; the rework runs' own maps are in `seed2/`, `seed3/` and `seed1_point3/`.

## The 20:00 stills (no hold)

| seed | where | what the still rule found |
|---|---|---|
| 1 | (24.1, -149.9), 20:04 | the line from the nearest tree first meets a 55° face at (22.4, -150.6) |
| 2 | (-53.0, -146.6), 20:02 | a 55° face at (-51.6, -146.4) |
| 3 | (41.1, -110.0), 20:02 | no face on the tree's line; taken instead at the steepest face he can reach within 60 m, 59° at (43.3, -111.0) |

Files: `seed{1,2,3}/01_still_below_face.png`.

### The question on seed 2's still: the white beam with the bright point, and the fires

The probe lists every light and every drawn thing in view, with its height over the ground under it (`SKY` lines in `runlines/wh_s2.txt`).

- **The bright point at upper left is the watcher's halo.**
  - `Watcher_Halo` (parent `Watcher_Body`, material `CW Watcher halo`), 2598 m from his eye, its bottom 756 m over the ground.
  - On screen at (0.38, 0.80). The bright point in the picture is at about (0.38, 0.82).
- **The slanted white beam is most likely the watcher's gaze beam.**
  - `Watcher gaze beam (no fog, no light)` (parent `CrashWatch (WORLD-CW-1)`, material `CW Watcher gaze beam`).
  - Its bounds are 40,000 m wide, so the probe cannot say where on screen its line is.
  - It is the only beam-like thing in the list beside the bright point. The rifle's `drop beam` is a 4 m line on the ground, 85 m away.
- **The fires are on the ground, on higher ground far off.**
  - Each `Firelight` is 0.6–1.4 m over the ground under it.
  - Each `Glow` (material `GE/Survival/Flame`) has its bottom 0.8–1.6 m into the ground.
  - Most are 67–123 m from him and stand about 12–52 m higher than the ground where he is (about y -27.7; the fires are at y -13 to +25). One, `Wood fire 10`, is 38 m away at about his own height.
  - So they stand on far, higher ground that is dark in the still, above the line of the near slope. That is my reading of the numbers; I did not check what is lit in the picture.
- Whether the watcher's halo and beam are meant to be seen from here is for the people who made them. **Not called a bug.**

## Errors, exceptions and asserts (full logs)

| run | test build | Debug errors / exceptions / asserts from the game | other lines |
|---|---|---|---|
| wh_s1 | 591b02bac | 0 | 1 `IndexOutOfRangeException` from the **test** (Point3_60 → To60 outside the grid after the face rows; fixed in 16197ae90, and point 3 was rerun); licensing token line; `Curl error 42` |
| wh_s2 | 591b02bac | 0 | licensing token line |
| wh_s3 | 591b02bac | 0 | licensing token line |
| wh_s1_point3 | 3a191b01e | 0 | licensing token line; 2 compile warnings UAC0005 |
| wh_grid_s1, s2, s3 | 3a191b01e | 0 | licensing token line |
| wh_sample_s1 | d05256f51 | 0 | licensing token line; 2 compile warnings UAC0005 |
| wh_sample_s2 | d05256f51 | 0 | licensing token line; `Curl error 42` |
| wh_sample_s3 | d05256f51 | 0 | licensing token line |

- Exit codes: wh_s1 3 (the test's own exception); all others 0.

## Files

- `seed1/`, `seed2/`, `seed3/`: stills and `stills.txt`. The seed 1 extras are in `seed1/02…07`.
- `seed1_point3/`: the climb stills and the map.
- `grid_mended/`: the mended grids' maps.
- `sample/`: the stills at each hold, before and after the back-out.
- `runlines/`: every probe line of every run. They are scrubbed of personal details.
- `tools/`:
  - `table62.py` makes these tables from the run lines.
  - `wh60_map.py` draws the maps.
  - `errs61.py` counts errors.

