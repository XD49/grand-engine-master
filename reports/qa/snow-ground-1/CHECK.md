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

---

# Check: SNOW-GROUND-1 way A, run 1 (batch)

**PASS WITH NOTES.** The mesh is the same and the sums are cheaper, as claimed. The laptop run cannot be done as planned yet: see notes 1 and 2.

Checked at `0b4eb5815` (survival/env-1). I read the code change, the tests and the two result files. I did not run Unity.

1. **The "before" half of the laptop run has no timers.** The four timers came in with the new code. The old way now lives only in the test file, and there is no switch back to it in the game. So the four parts can be measured after, but not before, on this commit. The page asks for before and after "on the same commit".
2. **The raid probe is on another branch.** Coder 2's raid split of LOAD-1 is on survival/watch-beam-1 (`ec9ca0f22`), and the two branches differ in the swarm code too. Before and after must both run on one branch. The page does not say which.
3. **8 ms is close, not safe.** 3.46 ms saved a chunk, at 1.5 to 1.7 chunks a frame, takes 13.7 ms down to about 7.8 to 8.5. That uses the home PC's saving. The laptop's saving is not known.
4. **The four timers do not add up to a whole redraw.** `OwnMoved`, `Remember` and `FirmChanged` run after the Send timer stops and before the Collider timer starts. The page's third table row, 0.3 to 0.7 ms, has hiding, remembering and the collider check together. Now only the hiding is timed.
5. **Two limits for the waiting chunks are in the code.** `TerrainOne.cs:152` sets 4, `SnowRig.cs:156` sets 2 from the settings. I did not trace which one is set last in the raid's scene. `LastWaiting` can only be read against the right one, so the run should print `MaxRebuildsPerFrame` as well.
6. **The page is behind the code.** It still says "No fix is built" and "No game code changed". The 80 of 80 and the 4.51 to 1.05 ms are only in the commit message. The result files are in a temporary folder, not in the repo.
7. **A small cost is not said.** The kept colour takes about 72 KB a drawn chunk. With chunks drawn to 128 m and dropped past 176 m, that is about 5 to 8.5 MB.

**Holds up:**
- 80 of 80 passed, 13 of them new. With the check broken, exactly the four named tests are red.
- Heights, colours, snow cover and triangles are compared exactly. Slopes and bend are compared to 0.00001.
- The kept colour depends only on the kinds of ground, one ring round the chunk, and the four colours of the look. The check compares all of these at every redraw, so a land shift cannot leave an old colour.
- 4.51 to 1.05 ms is the best of 40 for one chunk whose colour was already kept. The first redraw of a new chunk still makes its colour once.
- `LastWaiting` is what my first check asked for in note 2. It counts only while the timers are on.

**Not proved:** anything on the laptop or in a raid. The message says so.

**Added for the Lead: would the tests catch a wrong mesh? Yes.**
- **The test compares with the real old code.** I compared the test's copy of the old fill with the game's code before the change (`9d18ea1f6`). It is the same, word for word. The helpers both use (snow cover, packed snow, ground colour, triangles) did not change in this commit.
- **I tried 53 wrong meshes** in my own small copy of the height sums, on the test's land and with its limit of 0.00001. Each one reads one neighbour height from the wrong point, or measures the slope wrong at the edge of the land. All 53 would turn the test red.
- **One gap:** no whole 32 m chunk (64 x 64 cells) is compared. The test's land is 47 x 39 points, so its largest piece is smaller. The size is only a number in the code, so I see no reason for a difference.
- **Not into main** until I have seen both laptop runs, as you ruled.
