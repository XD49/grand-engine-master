# CLIFF-PG-1: Art's cliff kit in the climbing playground

One short wall of 16 columns (82 pieces) with way A, way B and plain columns, on flat ground. A playground test, not the world.
Stand there: Survival_Playground, key **U** = foot of way A, again = foot of way B.

## Cons first

1. **Way A nearly always ends at 11.8 m: 1 of 22 tries reached the notch (22 m).** The next edge there is 2.4 m up, which is a jump and a catch: 182 misses against 13 catches over all runs. The rock of `Cliff_Hand_A2` leans out: 0.4 m in front of him only 0.2 to 0.5 m of air is left over his head. The jump carries him under it, he stops at 0.4 m and comes down. All nine jumps that were traced show this. In one frame of `climb_A.png` (third row, first picture) his head is inside the rock.
2. **Both ways end stuck in the notch.** Way B got there in 4 of 20 tries, way A in 1, and none walked out. His walk rules read the height of the LAND, not of what he stands on. The land's jump is hidden in the rock under him, so he reads a slope of 70 to 79 degrees and may not walk. With the walk rules off (test only) he walks out, on A and on B.
3. **The same fault throws him off the snow on top.** Walks on the caps that slid or fell off: 10 of 15 at 7.2 m behind the front, 7 of 15 at 8.0 m, at 9.0 m none, but 2 slid down onto the wall. With the rules off: 1 of 15, then none. At 6.4 m all 15 fall with or without the rules: that is the cap's own lip.
4. **The top row has snow steps he stops at**: 6 to 11 of 15 walks along the caps with the walk rules off, so it is not con 3. A jump there was not tried.
5. **The plain wall is not a clean fall.** From the top he never reaches the foot. The row seams stop him at 16 to 19 m (once 10 m), so the 2 m set-backs work as shelves. He then stands on a plain column with no way up or down but to drop on.
6. **At 120 m on a calm day the wall is nearly gone in the haze.** The bays, the shelves and ways A and B cannot be told apart.
7. **Two see-through gaps at the ends of the rows** (columns 1 and 16), and one-ray gaps in columns 2, 8 and 13: 417 of 72 320 looks.
8. **The end drifts stand up like thick petals** on the 46 degree banks.
9. **By day the kit's snow is much darker than the ground beside it** (still 1: the cone against the ground). Cause not looked for.

## Asked, and answered

| Question | Answer |
|---|---|
| Which way does a piece face? | The raw files look to **+Z** in Unity at turn 0. The Level Designer is right (194 for that wall), Art's page is wrong. `facing.txt` |
| Can he get up where he should not? | No. Plain columns 3.5 m at most (112 runs), ends 9.0 m, side banks 14.1 m of 24. No place beside A and B leads on by the game's own ledge finder. |
| Does a shelf stop a fall? | Yes, and so does the plain wall (con 5). Column with Ledge_4: rests at 18.6 and 18.8 m. A fall from full life cost 10 to 66 of 100, and one killed him (column 10, running).  |
| Solid against drawn? | Mean about 1 cm, worst 43 cm (`Hand_B1`). |
| Does steep snow draw as grey rock? | Caps and end drifts: **0.0 %**. The land's own 46 degree banks beside them: grey (89 % of what is seen there). |
| Near to far swap at 120 m? | Not seen: 0.5 of 255 mean difference, 1.8 % of the pixels over 8. Measured on a calm day only. |
| Cliff in the game's fog? | Same fog as the land. The wall looks paler than the banks because they stand up to 20 m nearer (same tone with the materials swapped). |

## Not tested

- Way A without holding W in the jump. A person may find a spot the bot does not.
- How often a person gets up: the bot's tries are no fair odds. It changed between runs and many tries repeat the same steps. Most of B's failed tries end at 3.7 to 5.3 m, where it finds no way on.
- A landing on Ledge_4 or Ledge_6 from just above; Ledge_4b (not in the Level Designer's list).
- The swap in motion, and in clear air.
- The real place: the ground there is higher, so the fog is thinner than in these stills.
- Climbing with gear.

## Who could fix what (my view)

- Con 1: Art cuts the lean of `Hand_A2` under that edge, or the Level Designer moves the edge under 1.9 m. Not a climb change.
- Cons 2 and 3: `Move/MoveBody.cs` leaves out land that lies well below his feet. Coder 5's file; I changed nothing. Or the land's cut goes 2 m further back.
- Con 5: a decision. Keep the set-backs as mercy, or make them slope off.

## Stills

`1_day_foot`, `2_day_120m_near_pieces`, `3_day_120m_far_pieces`, `4_night_foot`. The wall, the hill behind it, the place, the hour and the weather are set by hand; it says so on each. They were taken in Survival_Loop in Play only, nothing is saved in the world.
The night still is almost black: that is the game's night without a fire.

## Files

`gate_climb.txt` (last run of A and B: A 0 of 3, B 1 of 3), `gate_banks.txt`, `gate_climb_push_fall.txt`, `gate_climb_fall.txt`, `gate_climb_caps.txt`, `gate_search_climb.txt`, `gate_stills.txt`, `climb_A.png` and `climb_B.png` (the tries that got up), `facing.txt`. The counts of tries for A and B are over all runs; only the last run of each part is kept as a file.
Run again: `FreeClimbGate.Cliff` with `CLIFF_ONLY=pics,holes,search,climb,push,banks,fall,caps`; `HudGate.CliffStills`; then `tools/climb/label_cliff.py`.
