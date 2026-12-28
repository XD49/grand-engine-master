# Check: PATROL-ON, the attack on the box with the crash patrol on

**PASS WITH NOTES.** The attack works with the patrol on, in two runs. The second half of both runs had the wrong goal, and the page does not say what that does to its numbers.

Checked at `0c32f100c` on `coder4/walls-cw-patrol`: the page, both stills, the test change, the patrol's code and both logs (`wp1.log`, `wp3.log`). I did not run Unity.

1. **Bites and "pieces down" were mostly measured after the goal had jumped.** The late patrol came about 22 s into the attack, in both runs. From then on the swarm's goal was the crash, 371 m and 402 m away. The time of the first broken wall (21 s and 18 s) is from before the jump. Seed 1's first bite (26 s) and its count of broken pieces are not. The page should say so.
2. **The patrol fault is in tonight's play build too, but he can hardly reach it.** `CrashWatchPatrol.cs` is the same file on `4a89f59e5`.
   - The first patrol comes 75 s after waking, or sooner if he takes the axe.
   - He must then be within 90 m of a sleeper. On seed 1 the first sleeper is 364 m from the crash, so he must cover 274 m in 75 s, about 3.7 m a second. His walk is set to about 1.7.
   - During a raid this code does not run. The page has both points right, without the numbers.
3. **"Works" means 16 machines by day on 10 degrees.** The uphill box, 20 degrees, night and a real sleeper raid were not run. The page says so first.

**Holds up:**
- Every number in the "patrol ON" columns matches the logs. The OFF columns match WALLS-CW-2.
- The game itself put the swarm's map round the sleeper. With the new switch the test sets neither map nor goal.
- Nobody bit him before a wall was down, and no machine sank. 0 errors logged in both runs.
- Only the test file changed. The stills say what was forced.
- "0 of 3" is in both logs, and the code does count that patrol as sent.

**The point I left open in WALLS-CW-2, the attack with the patrol on, is closed for the downhill box on 10 degrees.**

**Not proved:** a real raid with a fire, a breaker and up to 40 machines, and play by a person.

---

# Check: WALLS-CW-2, second read

**Update at `43f7f6095`: PASS.** The three text fixes below are on the page, and nothing else changed. The attack with the crash patrol on is still open.

**PASS WITH NOTES.** All six notes are corrected. The new runs show three small points; none of them stops the job.

Checked at `9d8a23518` (coder4/walls-cw-1): the page, the gate change, the six new stills and the five new logs. All numbers in the gate table match the logs. The five runs used a merge with `8ca10b18a`, as the page says. I did not run Unity.

1. **On 20 degrees the uphill box has an open gap inside.** The upper floor lies 1.41 m above the lower one, and nothing closes the space between them (`s3_20deg_up_slope_box_downhill.png`). The page gives the step, but not the gap. Whether machines or wind come in there is not tested on its own.
2. **What the feet do changes from run to run.** The page says they add nothing for his body from 1 to 3 m, which I also wrote. In the new logs that is not always so:
   - Seed 1, 10 degrees, uphill run, 2 m: his body has 0.84 without feet and 0.96 with them.
   - Seed 3, 20 degrees, uphill run: a fire below the box gets nothing from the feet at 1, 2 or 3 m, though the page says they help it.
   - So "mostly nothing for his body, often a little for a fire" is as far as the numbers go.
3. **The walk over the floors was measured uphill only.** Con 3 does not say so. Walking down over the steps is not tested.

**Holds up:**
- The uphill box has now been climbed and attacked on all three slopes: 25 of 25 floors, up the stair with W only, 0 errors logged.
- On 10 degrees it is level, and he crosses the floor in 3 s.
- The walk is logged as a measure and not as a check. The page lists the failed walks as a con, so nothing is hidden behind "passed".
- The stills with the patrol off say so on the picture.

**For the Lead, as before:** the two rules added without an order (the grid grows 4 m, joins within 8 m), and whether a bare 10 degree slope should stop 80 to 90 % of a wind that blows down it.

**Not proved:** the attack with the crash patrol on (it waits for Coder 3), jumping over the steps, building by a person, the panel by mouse, and seed 2 beyond the flat-ground count.

---

## Older check

# Check: WALLS-CW-2, the first wall starts the grid

**PASS WITH NOTES.** The send-back point is fixed and tested, and the numbers on the page match the logs. The main note: the box the page would ship was never climbed or attacked.

Checked at `a573faf8b` (coder4/walls-cw-1): the page, all 18 stills, the code, the gate, and the logs of the three building runs, the two-Plays run, the three old gates and the flat-ground probes. I did not run Unity.

1. **The box "I would ship" was not tested in use.** The page picks the box begun uphill. In the gate that box has walls only: no floor, no stair, no attack. The stair, the floor and the attack all ran on the box begun **downhill** (`WallsWorldGate.cs`, section 5b starts after the attack). The page does not say this. Its table rows "Attack" do not name the box.
2. **On 20 degrees the reason for the pick falls away.** "It is level, so the floor has no steps" is true at 10 degrees only. At 20 degrees that box is 1.44 m from highest to lowest. Con 4 says that it steps down, but the pick does not repeat it, and no biggest step is given for it.
3. **"Its feet also stop wind" holds for a fire, hardly for him.** From 1 to 3 m the feet add nothing for his body, in all three runs and all three winds. The logs have these numbers. The table shows "no feet" for the fire only.
4. **The three building runs used an older play branch.** They ran on a merge with `b3becce2b`, before Coder 3's step 3 (`8ca10b18a`). Only the two-Plays run used `8ca10b18a`. The page names no commit.
5. **The flat-ground table leaves out the crash, where he lives.** By the new rule a 5 x 5 box fits at 17, 26 and 26 of 50 places there on seeds 1, 2 and 3 (`wp_1` to `wp_3.log`). At the sleeper it is 40, 46 and 46.
6. **Walls are not saved.** The Lead's note on WALLS-CW-1 lists this as a con (park, add 121). I found no saving code for them on this branch, and the page does not say it.

**The changed wind check: fair, but weak on one side.**
- The reason is true. With the wind coming down the slope, the bare ground stops 78 to 96 % within 3 m, so 0.05 more is often not possible.
- The change is stated openly in con 5, and all the measured numbers are on the page.
- Below the box the new check asks for almost nothing: any gain from the feet over 0.005 passes. So for that wind, read the table and not the word "passed". At 20 degrees and 3 m the box adds nothing for a fire.
- The two other winds have a real check: a quarter more at 1 m.

**The changed two-Plays test: fair.** It only turns him to another side if the slab is refused. It still needs the slab set, 3 stones paid and the wall held next. The log of the failed run is gone, so I could not check its cause.

**Holds up:**
- B holds the wood wall at once, 3 sticks and no stone. The next wall joins without a new B. Old scenes keep the slab, and the three old gates pass.
- 20 degrees on seed 3: 0 of 49 cells flat by the old rule, 16 of 16 walls, 25 of 25 floors, and he walks up the stair with W only.
- First wall down after 16 to 17 s, first bite at 18 to 22 s. Every run logged 0 errors.
- The forced states are written on `machines` and `snow_gone`. 55 of 55 and 77 of 77 are now with the right seeds.
- It merges with the play branch without a conflict.

**For the Lead:**
- Two rules were added without an order, and the page says so: the grid grows 4 m round each wall, and a wall within 8 m joins the old rows. They are yours to keep or drop.
- The game counts a bare 10 degree slope as stopping about 80 to 90 % of a wind that blows down it. This is the old shelter rule (`SnowRig.cs`, `Rays`), not Coder 4's work. It decides how much a wall is worth on a slope. Whether that is right for a realistic wind is not checked anywhere I found.

**Not proved:** the attack with the crash patrol on (it waits for Coder 3), a raid while the sleeper wakes, building by a person, the panel by mouse, walking over stepped floors, and seed 2 beyond the flat-ground count.

---

## Older check

# Check: WALLS-CW-1, building in the crash world

**SEND BACK, for one thing: the first wall must start the grid.** The rest holds up, and the measured numbers match the logs.

Checked at `5cde590ba` (coder4/walls-cw-1): the report, the code, the gate, the logs and the five stills. I did not run Unity.

1. **The slab is already decided, and the branch does the opposite.** DECISIONS.md, 24 December: "In the crash world the first wall starts the grid, with no slab of three stones. Old scenes keep the slab." It is the Lead's decision (park, add 112) and can be taken back. In the branch the first press of B still holds the slab, and it costs 3 stones. Coder 4's own probe says why it matters: the nearest stone to the sleeper is 172, 49 and 56 m away on seeds 1, 2 and 3.
2. **The new steepness rule was not tested by building.** A wall may now stand where the height differs by up to 0.7 m in one cell, about 27 degrees. But on both seeds the gate's spot was flat by the old rule too: "49 of 49 cells flat by the old rule". At the sleeper on seed 3 only 47% of cells are flat by the old rule. So a box on a slope steeper than about 10 degrees has not been built, climbed or attacked.
3. **Machines do not reach a box at the sleeper in the real game yet.** The crash patrol moves the swarm back every frame (`CrashWatchPatrol.cs:266`), and the gate turns the patrol off. The report says so. The raid with walls is proved only when Coder 3's fix is in and the gate runs with the patrol on.
4. **The wind behind a wall was not measured.** The walls and their feet are given to the wind as shelter in the code. No run measured it on a slope, and the report does not say so.
5. **The stills and logs are not in the repo.** They are only on this PC. Two stills show a forced state: `machines.png` with the patrol off, and `snow_gone.png` with the snow taken away by the test. The rule asks for that to be written on the still.
6. **Small: "77 of 77" is seed 3 only.** Seed 1 is 55 of 55.

**Holds up:**
- Costs as approved: wall 3 sticks, floor 2. The stair's 3 is the price the game had.
- 16 of 16 walls, 25 of 25 floors, no foot above the firm ground, and he walks up the stair with W only.
- The first wall breaks after 16 and 21 s. The first bite comes after that, at 22 and 24 s.
- The crash gate passed on seeds 1 and 3 and the two-Plays gate on seed 1, on a local merge with the play branch. The three old gates passed too. All logged 0 errors.
- It merges with the play branch without a conflict.

**For the Lead:** the question "keep the slab?" is your own add 112. If you now want to keep the slab, tell Coder 4, and point 1 falls away.

**Not proved:** play by a person, a raid while the sleeper wakes, seed 2, and slopes over about 10 degrees.
