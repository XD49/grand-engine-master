# Check: SNOW-GROUND-1, why a track redraws a whole piece of ground

**PASS WITH NOTES.** The cause is right and the measured numbers match the output. One statement about the budget is not true in a common case.

Checked at `d15f0ea8d` (survival/env-1): the page, the test program and its output. I read `GroundChunks.cs` and `SnowPrints.cs` at `ec9ca0f22`. I did not run the test program or Unity.

1. **With one or two pieces waiting there is no time limit at all.** The page says the 3 ms budget is checked from the second far chunk on, and that near chunks share 10 ms. `FlushBudget` first asks if the waiting chunks are 2 or fewer (`chunksPerFrame: 2` in `OneSnowSettings.asset`). Then it draws all of them and checks no budget. The raid draws 1.5 to 1.7 a frame, so many of its frames may take this way. Nobody has counted them.
2. **So the con of way A needs the same care.** "The budget may use part of the gain to draw more chunks" can happen only when more than 2 wait. Count the waiting chunks in the proving run, beside your four timers.
3. **Way B's gain leaves out a part.** Hiding, remembering and the collider check still go over the whole chunk, 0.3 to 0.7 ms each redraw. The page measures that part, but does not say if B keeps it. The 0.013 ms does not include it.

**Your three questions:**
- **"After" numbers:** they follow from the measured parts, and the page calls them estimates. A saves about 3 to 6 ms a chunk on your PC, at 1.7 chunks a frame. Your 6 to 8 ms is on the careful side of that. The 30 and 26 ms frames add up.
- **The two parts not measured:** said clearly, in the cons and in the table.
- **Section 1:** right apart from note 1. I count 14 height reads a point too. A track does not change the ground colour: it depends only on the kind of ground.

**Holds up:** every figure in the table against `bench_out.txt`, 12 runs, and the same mesh to 0.000003. LOAD-1 names the same file as the place to save.

**Not proved:** any saving in the game or on the laptop. Hidden points and chunk edges were not in the test. The page says both.

**For the Lead:** the page asks for your yes for the code change and both runs. Coder 2's load fix is in `SnowPrints.cs`, this one is in `GroundChunks.cs`.
