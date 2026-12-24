# CLIFF-PG-1, second pass: Art's newest cliff kit in the climbing playground

**VOID (24 Dec 2026): the director rejected the closed cliff line and the wall look ("Not this blocky straight line"), so no more work is done on this wall, its hand ways, its far pieces or the swap.** Con 2 still counts for every rock: the walk rules read the land hidden in the rock.

Two short test walls on flat ground. Not the world.
- **Main wall:** 16 columns, 82 pieces, way A, way B and plain columns.
- **Bend wall:** 13 columns, 68 pieces, the 15 degree turns in the order Out, OutB, Out, OutB and In, InB, In, InB.

Stand there: Survival_Playground, key **U** = foot of way A, again = foot of way B, again = the bend.
The first pass (old hand pieces, swap at 120 m) is commit `fe9a8e6b8`.

## Cons first

1. **Nobody got to the top with the new hand pieces.** From the foot: A 0 of 6 tries, B 0 of 6, and none of them reached the notch.
   - **Way A stops at 11.8 m.** The next edge is 2.4 m up and `Cliff_Hand_A2` leans out over him, as in the first pass. When the bot did get past it, it found no way on from 16.0 to 16.4 m. Put at 14.1 m: 0 of 3.
   - **Way B stops at 3.7 to 5.3 m**, where the bot finds no way on. Put at 13.5 m he reaches the notch in 3 of 3 tries, and then sticks in it (con 2).
   - The game's own ledge finder does name a full way for both (A 6 climbs, B 7). So the way to the notch exists, but the bot does not get through it. A person may.
2. **The notch holds him, on A and on B, so neither way can be finished today.** He climbs onto its floor and stops at 7.0 to 7.4 m behind the front. Put on its floor 7.5 or 8.5 m behind the front, he sticks too. From 9.5 m he walks out. With the walk rules off (test only) he walks out from all of these. The rules read the land's height hidden in the rock, not what he stands on.
   - From the step in front (5.2 m) he sticks at 7.0 m behind, with the rules or without, and there the rules read 0 degrees. So that stop has another cause. I have not found it.
3. **The far snow caps are wrong in the files.** They turn dark at the swap.
   - The second UV set tells the snow shader where not to draw rock. The near caps hold -0.26 and -0.35 there, the far caps -0.10 and 0.25 (read from the raw FBX in Blender).
   - With the near caps' values put in for a test, in memory only, the dark edge is gone. Art's fix, in every `Cliff_Snow_Cap_*_Far.fbx`.
4. **210 m does not hide the swap with today's files.** See the table below.
5. **The far turn pieces have pale upright slits.** Clear at 210 m without fog, still there at 400 m (`swap/bend_clear_0m_straighton_400.png`); faint in fog at 210 m.
6. **Snow on top:** of 13 walks along the caps he goes over the edge 13 times at 6.4 m behind the front, 10 at 7.2 m, 6 at 8.0 m, never at 9.0 m. Steps in the snow stop him up to 6 times of 13 (10 with the walk rules off).
7. **The plain wall is not a clean fall.** From the top he never reaches the foot: in all 14 falls the row seams stop him, 13 times at 16.3 to 18.8 m and once at 10.0 m. It costs 10 to 66 of 100 life; the one at 10.0 m (column 10, running) killed him.
8. **See-through gaps at the ends of the rows:** main wall 417 of 72,320 looks, 414 of them in columns 1 and 16. Bend 409 of 58,760, 406 of them at its two ends.
9. **Seen in the stills, cause unknown:** the kit's snow (the cones, the shelves) is much greyer than the ground by day. The end drifts stand up like thick petals; Art's answer to that (`187ea5b8f`) was not ordered, so it is not in.

## The swap: where can you see it pop?

By eye, near and far picture side by side, straight on. Numbers for every distance, height and angle: `swap/swap.txt`.

| | Files as they are | Far caps mended (test only) |
|---|---|---|
| Day fog, foot level with the eye | to about 150 m; faint at 210 | |
| Day fog, foot 40 m over the eye | to about 300 m; faint at 400 | |
| No fog | at every distance tried, to 400 m | at 210 m, by eye, only the notch's side still changes; the number is not fine: 20.4 of 255 straight on and 121 from the side, limit 3 |

- From the side it is worse than straight on: at 210 m in fog, foot 40 m up, the worst patch moves 27 of 255 at 45 degrees and 11 straight on.
- Art's limit is 3 of 255. In fog, straight on, the main wall meets it from 300 m with the foot level. With the foot 40 m up it does not meet it even at 400 m (3.3). Without fog nothing meets it.
- **My view:** keep 210 m as the number, mend the far caps and the turn slits, then measure once more. A longer distance would hide neither in clear air.
- Not measured by eye at 20 m foot height; the numbers there lie between the two.
- The swap was compared as still pictures, not in motion.

## Asked, and answered

| Question | Answer |
|---|---|
| Which way does a piece face? | The raw files look to **+Z** in Unity at turn 0, the turn pieces too. The Level Designer is right, Art's page is wrong. `facing.txt` |
| Can he get up where he should not? | No. Plain columns 3.5 m at most (112 runs), turns 2.3 m, wall ends 7.6 m, side banks 14.1 m of 24. No place beside A or B leads on. |
| Does a shelf stop a fall? | Yes: the Ledge_4 column holds him at 18.6 and 18.8 m. So does the plain wall (con 7). |
| Do the solid shapes fit? | Mean about 1 cm. Worst 43 cm on `Hand_B1`, 34 on `Hand_A1`. |
| Does steep snow draw as grey rock? | Near caps and end drifts: 0.0 %. The land's own 46 degree banks beside them: 89 %. Far caps: yes, con 3. |
| Does a back face show where a bend turns to the player? | Not in the turns. From the ground at most 0.02 % of a picture, as specks along the crest, the same as on the straight wall (0.05 %). At the top, seen from 1.5 m out in the air, 0.5 % on both walls. |
| Way A from 25 m out against Art's Blender still | Same notch, same shelves, about the same darkness. In the game the rock looks flatter, the snow on the way is greyer, and the hills show through the fog. |

## Not tested

- A person climbing A or B. The bot repeats itself: many tries are the same step for step, so 3 of 3 or 0 of 3 is often one result, not three.
- The corner pieces (In and Out, 45 degrees) and the new step pieces: imported, not in either wall.
- Climbing with gear. The real place, where the ground and the fog differ.

## Who could fix what (my view)

- Con 1: Art cuts the lean of `Hand_A2` under the edge at 14.3 m, or lowers that edge to under 1.9 m.
- Cons 3 and 5: Art, in the far files.
- Cons 2 and 6 (the most important one): `Move/MoveBody.cs` leaves out land that lies well below his feet. Coder 5's file; I changed nothing.
- Con 7: a decision. Keep the set-backs as mercy, or slope them off.
- Found on the way, not cliff: `Walker.Place` puts him on the land's height, and the debug save (F5) loads with it. Saved on a ledge, he would load inside the rock. Read in the code, not tried.

## Stills

`1_day_foot`, `2_day_120m`, `4_night_foot`, `5_day_wayA_40m_along`. Each says what is set by hand. Nothing is saved in the world.
The night still is almost black: that is the game's night without a fire.

## Files

`FILES.md` lists the commit every imported file came from. `gate_all.txt` holds all results of this pass, `gate_fall.txt` the falls, `swap/` the numbers and seven telling pairs (left near, right far; "mended" = test only).
`climb_A.png` and `climb_B.png` are from the first pass, with the old pieces; `climb_B_upper.png` is new; its last picture is with the walk rules off (test only).
Run again: `FreeClimbGate.Cliff` with `CLIFF_ONLY=pics,holes,search,climb,upper,notch,push,banks,fall,caps,backs,bend` (in parts, it is long); `HudGate.CliffStills`, `HudGate.CliffSwap`, `HudGate.CliffSwapBend` (`CLIFF_BEND=1` = far caps mended); then `tools/climb/label_cliff.py`.
