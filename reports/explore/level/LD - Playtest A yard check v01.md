# LD - Playtest A yard check v01 (Level Designer, 2026-12-06)

Sheet: `LD - Playtest A yard check v01.png` (same folder). Script: `tools/level/ld_yard_check_a.py`.

All positions are read from main (75ea7dbf), not guessed:
- Layout.cs (SouthTrayTiles, StarterRun, ring 0/1 rules) and Data/trays.csv (Z2 inL / shelf / inR).
- Tutorial.cs (the spilled pile at (2.5, -26)) and knobs.csv.
- Fight.EdgeFar and Fronts (the raid 1 front).

The ore is seeded, so the sheet shows where it **can** land. The black pockets are every legal spot for the starter coal.

## Distances from the S face centre (walk 4.5 / sprint 6.75 m/s)

| # | thing | m | walk s | sprint s | from the lever s |
|---|---|---|---|---|---|
| 1 | Spilled pile (12 coal + 6 iron), step 1 | 4 | 0.8 | 0.5 | 5.2 |
| 2 | Fuel tray, inR fuel half | 12 | 2.6 | 1.7 | 5.0 |
| 3 | Ore tray, inR ore half | 14 | 3.0 | 2.0 | 5.3 |
| 4 | Bar shelf, step 5 | 1 | 0.2 | 0.1 | 5.5 |
| 5 | Starter coal, nearest legal spot | 19 | 4.1 | 2.8 | 7.9 |
| 6 | Starter coal, farthest legal spot | 22 | 5.0 | 3.3 | 7.1 |
| 7 | Ring-0 iron, far edge of its band | 30 | 6.6 | 4.4 | 9.8 |
| 8 | Ring-1 iron, nearest (frozen at stage 0) | 34 | 7.4 | 5.0 | 9.5 |
| 9 | Warm ring edge, R 50 due south | 26 | 5.9 | 3.9 | 8.5 |
| 10 | Gasket S port, row 73 | 50 | 11.1 | 7.4 | 11.9 |
| 11 | Raid front (EdgeFar 108.5), due south | 85 | 18.9 | 12.6 | 17.0 |

"From the lever" = 2.75 m across the deck, ~4 s down the stairs, then a sprint from the stair foot.

**Raid 1:**
- The front sits 108.5 m out, at a bearing of S ±30°, about 33 m wide.
- The off-line group can come from anywhere in the S quarter (±45°).
- The two groups land 20-40 s apart and come through the 25 m port to the pile and the trays: about 85 m, ~13 s at 6.5 m/s.

## Findings

Nothing a first-timer needs in the first 30 min is far: everything is inside a 7 s sprint. The problems are what is outside the ring, what hides, and what sits in the lane.

**Outside the ring**
1. The Gasket S port (50 m from the face) is 23.5 m outside the stage-0 warm ring, so the first wall can't close the port.
   - The wall must stand in the open at ≤ 49 m from the centre.
   - Systems/the Lead should check that the M1 "wall on the smoke side" step expects this.
2. Ring-1 iron, and all copper past ring 0, is outside R 50, so builds there freeze.
   - This is the intended 0:20 "ring too small" lesson.
   - But nothing on the ground marks the edge. Ask Art/VFX for a visible frost line.

**Hides behind something**

3. The lever is 3.9 m up inside the face slot.
   - From the yard it can't be seen, and from the lever the deck lip hides the pile and the near coal.
   - Most of raid 1's 13 s run-in happens out of sight.
4. The spilled pile sits one tile in front of the bar shelf. Until step 1 clears it, it covers the shelf's front edge, where step 5 sends you for bars.
   - The fix is cheap: move the pile to (±7, -27), off the shelf apron.

**In a belt run or a lane**

5. The starter coal can only land in two small pockets straight south of the trays: x ±9..16, 16-17 m off the face.
   - Its 14-belt run goes straight north into a tray, across the walk lane (row 5) and up the raid line.
   - This works, but every seed gives the same two spots.
6. Raid 1 runs from the port to the pile and trays along one ~25 m lane, and the drill, belt and pile all sit in it.
   - That is fine for the lesson.
   - It also means the first Ground Shaft must not leave the S face centre, or it fences that lane (see the socket question).
