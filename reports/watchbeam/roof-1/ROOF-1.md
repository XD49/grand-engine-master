# ROOF-1: a roof keeps the falling snow off what is under it

Branch `survival/roof-1`. The fire part was run at 399ce7671; the two small mends (e28aa1d26) and stored wood (f1b1ce3f8) at eb63550f3 on 27 December: 226 of 227 tests, the red one is the known wood pile (`facts/second_runs.txt`). Nothing merged.
Director, 12-26: "Agree. Hull count as roof." and "Yes.. and that is how roof work everywhere".

## Weak points first

1. **The ground has run in the game (5e3535d47, 27 December, one walk; `facts/ground_walk.txt`), and four things are wrong or weak:**
   - **It goes over the 2.5 ms limit.** In 300 s at the hull the store took 3.7 ms in its worst frame and far ground that catches up 4.3 (both 0.11 to 0.12 ms on the mean). A jump of 300 m or more took 11 to 16 ms for about 15,000 looks in one frame; 45 m 3.1 ms. Nothing limits that yet.
   - **After a long jump back, none of the hull's 50 roofed cells was known at once; 30 s later all were.** The cause, by reading: when the old window's land has left the ground the snow makes a new window, and the roof's store then started from empty, so the looks that jump had just made were thrown away. Until the slow pass came by, falling snow could land under the hull.
     Mended after the walk, with a test (`ALongJumpThatMakesANewWindowKeepsWhatItLookedAt`): **compiled, not run.** The test for a jump that passed in this run keeps its old window, so it could not show this.
   - **Almost no snow fell: 0.07 cm in the 300 s,** so the walk does not show that a roof keeps real snow off. Only the tests show that. Under the hull the snow went down 2.8 cm on the mean (its fire is there; that this is melting is my reading), in the open 0.3. The most any roofed cell gained was 0.04 cm, 4 m from his place, with 2 minutes of 6 m/s wind.
   - 18 and 20 of about 350,000 and 320,000 looks that said "open" on the way back lay under a roof 30 s later. Which cells they are was not looked at; what stands over them may come in after the ground does.
   Round the hull 50 cells of 1 m are under a roof within 16 m, 1,039 are open. Stored wood is proved in a test, not in a walk: 10 minutes of snow laid 180 g on the wood beside the roof and at most 0.03 g on the 12 pieces under it.
   Its cost by itself is not measured either: at most 20 new looks a frame, so by the prices below up to about 0.03 ms at the hull and 0.12 under a lean-to with a big fire at the mean price of a look, 0.16 at the price in the worst frame (8.0 us). That is worked out.
2. **At the hull's mouth the count was too long, on a sheltered fire.** (A blizzard blew, 6.0 m/s; the wind at the fire was 0.00 m/s in every second from 190 s, when it was laid; the rows before that in `facts/mouth_wind.txt`, up to 0.04, are the hull fire's.) A fire of two branches 5.9 m from the hull fire took no snow and no wind, and still burnt out sooner than said: 72 of 210 counts over 10 % too long, the worst 270 s said and 210 s real. The count got right only in the last 90 s or so. The roof is not the cause (the snow took 0 in both); the count is wrong in the same way as in one earlier calm walk. What its log shows, that the two branches probably shifted, is on the FIRE-WORDS-1 page. It belongs to FIRE-WORDS-1 and stays open there.
   **Four more walks, 27 December (`facts/mouth_walks.txt`), two without and two with the log mend b153983fe (that build is the run branch survival/roof-mouth-1, af378db69):**

   | walk | over 10 % and 5 s too long | told / real 30 s after laying | the end told moved by over 2.5 s |
   |---|---|---|---|
   | without the mend, 26 December | 72 of 210 | 270 / 210 s | often, 491 to 448 |
   | without, 1 | 0 of 168 | 184 / 168 s | 3 times, 405 to 392 |
   | without, 2 | 38 of 204 | 249 / 204 s | often, 475 to 435 |
   | with, 1 | **0 of 167** | 165 / 167 s | never |
   | with, 2 | **0 of 157** | 164 / 157 s | never |

   With the mend it was right both times: 7 s too much at the most, or 2 s too little, 30 s after laying. **Without it all three said too much there: 60, 16 and 45 s.** The 0 of 168 is not a right one: 184 s said with 168 left is 9.5 % too long, just inside the 10 % this page counts by (the Checker). **Weak:** two walks only, and the bot's branches fell differently in each walk (dropped from 1 to 28 cm).
   The two branches of 1.8 cm drop 1 to 2 cm at 215 to 219 s in all four, as the wood under them burns; the end told holds still all the same with the mend. This branch itself does not have the mend.
3. **When a roof goes, the words are late, on the long side.** The kept answer is at most 0.5 s old; the walk measured 0.36 s until no part was told as under the tiles. Until the next count (1 s apart) the old words stand. How long he sees them was not measured.
4. **After the tiles fell the gate's own count said 131 s and the fire flamed 82 s.** That count takes the wind of that second (1.6 m/s) for the whole time; the wind rose to 4.8. The game's own count, which knows the weather ahead, said 94 s at that second: still 12 s too long.
5. **Two of 16 squares inside a finished lean-to had no roof** (test red at 399ce7671). Its cover rows lie 33 cm apart and the rule closed only about 27. Mended in e28aa1d26: gaps up to 35 cm are closed. **Run: 16 of 16 inside, turned 0, 20, 45 and 70 degrees.**
6. **The worst frame with a lean-to over a big fire is now 0.95 ms** (119 looks in one frame); it was 2.29 before e28aa1d26, which asks the whole piece before its parts. In the open 0.43 ms. One walk; that fire was forced: 24 pieces, 81 hot parts.
7. The tests of 2 and 4 branches half under the edge burn 225.1 s with or without snow. They prove only that each part is asked for itself, not that the roof matters to them. One branch shows it: 0 s in the snow, 58.7 s under a roof.
8. The lean-to tested is the older one of 21 pieces. The director's has 24 sticks since SYS-COST-1.
9. The other red test is the known wood pile case (seed 1, 3.4 min).

## What it does

**How "overhead" is asked.** Each part of the wood that burns, glows or lies in a fire asks for itself: is there something solid straight above, within 20 m? One ray up from the middle of its 25 cm square; the answer is kept 0.5 s. Built wood has no body in the world, so its pieces are asked directly.
**A roof:** the hull, the wrecks, sleepers, the grid's floors, rock, and wood he has built.
**No roof:** he himself, the raiders, the breaker, anything loose, anything that can be shot, loose wood, a plain trigger. The walk held a real breaker and a real raider over the point: a bare ray meets them, the rule says no roof.
**Words and fire ask the same function,** so they cannot disagree about a roof.
**Not touched:** wind cover, cold, wet and drying rules; how fast wood burns.

**At the hull's mouth** (`facts/hull_map.txt`, 25 cm a letter): 759 of 3249 squares lie under the hull. The hull fire has the nose 3.7 m above it; the mouth is 5.9 m from it and its own point is open sky. A fire laid there lay under the edge in every part: the snow took 0 of its 8.99 kW, without a roof it would take 0.44.
**Half under the edge:** the parts under it take no snow, the parts outside take all of it. In the walk, nine tiles over a fire in the open covered 9 of 13 hot parts: the snow took 0.06 kW, without the roof 0.58; the count 235 s against 133 s.
**Just outside the mouth** (the edge 20 cm from the wood): all the snow, as in the open.
**A sleeper is a roof** where its own box or a part of it is overhead. Wood 10 cm outside the box still has it over 5 to 9 of 36 points; from 30 cm out, none.

The "no roof" heat figures are worked out with the fire's own formula, not measured on a second fire.

## The hull fire at night, before and after

| three walks each | the snow takes, blizzard | the snow takes, by day | hot parts told as under a roof |
|---|---|---|---|
| before | 0.27 to 0.29 kW of 4.0 to 4.3 (7 %) | 0.02 kW (1 %) | 0 |
| after | 0 of 3.9 to 4.0 | 0 of 1.9 to 2.1 | all |

**The fourth walk** (27 December): while snow fell, all 7,571 looks at a hot part said "under a roof" and the snow took 0; 593 counts, none too long (`facts/walk_night4_worked_out.txt`, from the log beside it). This page first said 9,515 looks and 603 counts; those two numbers cannot be found again in the log, and are taken back.

**The count against the fire** in the three walks after, from 30 s after the last wood: 1795 counts, none too long by the rule used here (more than 10 % and 5 s over; `facts/hull.py`), the worst 3 s too long. Too short by up to 87 s, all of it between about 440 and 560 s, round dawn; why was not looked into.

**Branches needed, as a fact for the director.** Dawn comes at about 550 s. The bot laid two branches, at about 50 s and 260 s, and a third at about 430 s.

| walk | with no roof, two branches flamed until | with the roof, two branches would flame until |
|---|---|---|
| 1 | 407 s | 565 s |
| 2 | 406 s | 468 s |
| 3 | before 408 s | 558 s |
| 4 (27 December) | not known | **453 s** |

So with the roof two branches carried the hull fire to dawn in 2 of 4, by 8 to 15 s; in the other two they fell short by about 80 and 100 s; without it never. The right column is the count's last word just before the third branch came, not a fire watched to its end. Unfed after the first branch the flames were gone at about 240 s, with the roof or without. Decided on 22 December: about 5 to 6 wood trips through that night. The walks still made 5 to 6 trips, because the bot goes whatever the fire needs. Whether this is too easy is the director's to judge; nothing was changed for it.

## What it costs

| | mean a frame | worst frame |
|---|---|---|
| a big fire in the open (81 hot parts) | 0.018 ms + 0.005 for kept answers | 0.43 ms |
| the same with a lean-to over it (174 hot parts) | **0.052 ms** + 0.009 (before the mend 0.120) | **0.95 ms** (before the mend 2.29) |

One new look costs about 1.6 us at the hull, 4.7 for a big fire in the open (81 hot parts), 6.2 with a lean-to over it (14.4 before e28aa1d26): it grows with the built wood near. A kept one 0.06 to 0.08.
**Kept answers** (the Checker): past 4,096 squares all were dropped at once, and stored wood then counted as without a roof until it was asked again. Now only those nobody asked anew for 60 s go. Left open: if the game clock ever jumped more than 60 s in one frame with more than that kept, all would go at once; not checked whether anything does that. Test: 5,000 squares under one roof: all 5,000 known, none lost again, at most 20 looks a frame.
**Stored wood:** the same look, but an answer serves for 5 s and at most 20 new looks are made in a frame. Its cost in the game is not measured (point 1).
**Ground snow** (built, run once in the game; its own commit, can be left out of a merge): no snow falls on ground under a roof, by the same roof rule.
- `SnowField.CatchUp`: one test. A cell under a roof counts as up to date and gets nothing.
- `DriftGrid.FallRow`: one test in the one line, for a list of covered cells.
- With no roof function and no list, both act as before. A test compares every ground point to the last bit.
- `GroundRoof` (GridWoodSnow.cs) fills the list: one look for each 1 m cell, at most 32 a frame. Half go to the 24 m square round him, half to the rest and to 32 m past the window's edge, unknown cells first.
- Past the 24 m square a roof that comes or goes can take about 35 s to be seen (16 cells a frame of about 33,900, at 60 frames a second).
- Ground that catches up outside that is looked at then and there, with no limit of its own: `CatchUpSome` passes 256 cells a frame, and a window that jumps far asks for all its 14,400 cells in one frame: about 23 ms at 1.6 us a look, more near built wood (the Checker). Measured since: 11 to 16 ms (point 1). What such a jump looks at is kept, so no cell counts as open until a second look. **The price (the Checker):** a cell told open before a wreck there has its collider now counts as known, so it waits for the slow pass: about 35 s, longer after a jump. Before, unknown cells were looked at first. The 24 m square round him is not touched.
- Land that comes in new gets all the snow since the start at once, and the roof is asked only then. Whether wrecks and rocks have their colliders by that time is not known: the walk looks again 30 s later at every cell told open and counts those now under a roof.
- The wind is untouched: a roof changes nothing it does.
- **Run, 27 December (`facts/ground_tests.txt`):** 360 of 361 fire, snow and core tests pass; the red one is the known wood pile case (seed 1). Three hours at 3 cm: 30.00 cm under a slab as before, 39.00 beside it, the same far off. The slab's 36 cells were all known after 21 frames, at most 32 looks a frame. With no roof the snow is the same to the last bit.
- **Run again at 5e3535d47 (`facts/ground_tests.txt`):** 363 of 364 pass, the red one is the same wood pile case. The ground moved by whole pages: 30.00 cm under the roof, 39.00 beside it; on land that came in, 30.00 and 36.00. A jump: 1,600 looks in one frame, 8.6 ms in the editor, 36 cells known in that frame.
- **Still to do:** the new test and the walk again after the mend; a limit on the looks of one frame. My proposal, not built: one wide look for a block of cells first, and single looks only where something stands above it.

## My picks, stand-ins until someone decides

- Bare poles count as strips of roof; gaps up to 35 cm between two sticks are closed.
- Snow driven by the wind is left as it is. The director spoke of what is under a roof; that the wind may still blow snow in is my pick. How much it lays inside the hull is not measured yet.
- For the ground: the edge goes in steps of 1 m; snow that already lies stays; far ground goes by the roof that stands when he comes near. If a sleeper counts, the ground under it stays bare too.

## Merging it without the words

The branch stands on FIRE-WORDS-1, whose words stay out of the play branch. Without them: take `Fire/WoodFire.cs`, `FireScene/GridWoodSnow.cs`, the one line in `WoodFireRig.cs` and the tests; leave `WoodFireLast.cs`. The older count then does not know the roof and errs short under one. That merge has not been tried.

## Smoke (nothing built; "burning indoor should consider the ventilation for smoke just like valheim")

1. The ray already tells, for each part of a fire, whether something is over it and how high (the hull: 3.7 m); the rule throws the height away.
2. Asked over a circle round the fire it gives how much of the sky is closed, for about 1.6 us a square at the hull and about 6 under built wood.
3. It does not know the sides. How open the walls are needs rays outward; the wind cover rule already casts such rays.
4. Missing: where the smoke gathers and how fast it leaves, by a hole in the roof or by the mouth.
5. Missing: what smoke does to him, how he sees it coming, and the numbers. Those are the director's.
