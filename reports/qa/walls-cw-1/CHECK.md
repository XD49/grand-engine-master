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
