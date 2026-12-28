# Check: GATES-3, fourth pass: the tester takes the tree's end (Coder 4)

**PASS WITH NOTES.** The tester's reach is mended: no take was refused as out of reach in four runs. The Loop gate itself is still red, and the page says so first.

Checked at `ec9dbbb1b` on `coder4/gates-3` (code `4ad6f1238`), 26 Dec, park read to add 365: both code changes, `tree_end_takes.txt` against every number on the page, and the game's F code. I ran no Unity.

1. **The upwind side (-110) is a fire fault, not a tester fault.** With Coder 2's mend it lit in 2 of 3 runs. The page says so. Coder 2 has put the red run on the PIT-DROP-1 page too (`4fbde0de7`).
2. **The cobble fault is in the game, and the player can meet it.** The code confirms it. `WorldHud.cs:297` looks for a cobble only when no wood is aimed at, so the prompt names the tree. `LoopInventory.cs:128` gives F to the cobble when it is nearer the aim. So the prompt can name one thing while F takes another. Nobody is named to mend it.
3. **The tester's second try now steps over that fault.** The gate can be green with it still there. All four cobbles came at the same place, bearing -110.
4. **The nearest take was at 0.45 m, not 0.43.** At 0.43 m he aimed at nothing and went to the next side.
5. **The one-frame press rests on one run**, as the page says.

**Holds up:**
- Only `LoopGate.cs` changed. The game's 0.95 m reach is the same.
- 8 refusals: 4 long presses (two each in t2 and t3) and 4 cobbles (one in each run).
- The axe line is red in all four runs, and so are the slow night frames.

**For the Lead:** who mends the prompt that names the tree while F takes the cobble, and is it before or after the first play?

---

## Older check

### Check: GATES-3, the dropped-step mend (Coder 4)

**PASS.** The double snowfall is mended, and the new test shows it for all four ways a step is dropped. My four page points from the third pass are worked in.

Checked at `ca5857535` on `coder4/gates-3` (code `441c5a5d6`), 26 Dec, park read to add 323: the `AbortStep` change, everything in the code that uses a step's time, the new test, the page and `dropped_step_tests.txt`. I ran no Unity.

**The change, by reading:**
- When a step is dropped while it puts snow back, its snowfall is already in the total. The rows left are behind by that much and get it when they are caught up. The time is not handed on, so it falls once.
- Its time goes to the fire's melt instead, once (`SnowRig.cs:207`). So the fire loses no melting either.
- The other two cases are unchanged: dropped earlier, the time goes to the next step. Dropped while the marks go out, nothing is owed.

**The test:** with the old line put back, all four cases fail, on nearly every point. Mended, 0 points are off. The whole suite reads 626 tests, 617 passed, 9 skipped, 0 failed.

**Notes, none blocking:**
1. **The test has no wind.** So the page's line on the wind's part rests on reading. The line is also a little short. The rows already done keep their wind change and the others do not get theirs. So a little snow can go missing or appear, up to one step's worth of drift. This is older than the mend.
2. **The timed runs need no repeat for this mend.** It changes which counter one number is added to, and only when a step is dropped.

**Still open, and the page says so:** the shift together with the redraw of the ground pieces, the time of a shift, a long walk, land just loaded, a quiet PC. The Loop gate is still red on the axe, the upwind catch and the night frames.

**For the Lead:** nothing to decide.

---

## Older check

### Check: GATES-3, third pass (Coder 4)

**PASS WITH NOTES.** The burst is mended, and by reading the code no snow is lost when a step is dropped. One small double count stays, as the page says.

Checked at `b68604d95` on `coder4/gates-3` (code `7dced2dfa`), 26 Dec, park read to add 321: the code change since `d7556def4`, the whole of `SnowField.cs`, both log files. I ran no Unity.

**Dropped steps, which you asked about:**
- **Dropped while it gathers or drifts: counted once.** The fall total rises only when the drift part is done, so catching a row up adds only older snowfall. The step's time then goes to the next step.
- **Dropped while its marks go out: nothing lost.** All its snow is back in the ground by then. The marks wait and go out later.
- **Dropped while it puts snow back: that step's snowfall is counted twice.** The total has already risen, and the same time is given to the next step.
  - The page names only the window move. A world shift, a new wall and a removed wall drop a step the same way.
  - After those three, the rows not yet put back were right before this job. Now they are caught up too, so they also get it twice.
  - The size is one step of snowfall, a sixth of a second at normal speed.

**Notes:**

1. **The "after" runs never had land behind him to catch up.** In all three, every window move reads "cells caught up 0". So 0.18 to 0.25 ms is the price of a move with nothing to do. The run on `b189004af` had 625 cells to catch up near him: 0.92 to 1.03 ms. That is the better figure for a move onto land that is behind, and the page does not give it.
2. **The log has a red drift run that the page leaves out.** With mend 1 alone (`b189004af`) the gate's drift line read 18.93 ms, 349 frames at 2 ms or more. The later runs read 2.61, 1.92 and 1.89. The page should list it, with its cause if known.
3. **"The night was a little faster each time" holds for the middle frame and the share of slow frames, not for the worst frame.** In run 2 the worst was at night: 516 ms against 178.
4. **The shift is still not tested with the redraw of the ground pieces** (`GroundChunks`). This is note 4 of my second check. The page says that no game run was timed.

**Holds up:**
- Both tables match the logs. So do the four older gate runs (1.87 to 1.99) and the 14 to 20 ms for 14,400 cells, about 70 % of it marks.
- The timed runs are on `56161b61a`. After it only the gate and a test changed, so they count for the final code.
- Tests: 622, 613 passed, 9 skipped, 0 failed at `7dced2dfa`. The three that failed once are named in the log.
- The new window test: 0.0000 mm difference, 0 changed points unmarked.
- The upwind catch is red the same way in all three runs, and 0 errors are logged.
- The branch joins `0f1b95144` and today's `survival/sleeper-1` (`3c907c0f7`) with no clash.

**Not proved, and the page says so:** the drift line and the slow frames on a quiet PC, the time of a world shift, a long walk, land just loaded.

**For the Lead:** nothing to decide. The upwind catch is with Coder 2 (add 321).

---

### Older check

### Check: GATES-3, second pass

**PASS WITH NOTES.** The world shift is mended, and the test shows it. All my earlier notes are worked in. The gates themselves are still red, and the page says so first.

Checked at `d7556def4` on `coder4/gates-3` (code `64b934dd3`): the code change since `abaaae7d9`, the page, the new log parts and `step_end_pairs.png`. I ran no Unity.

1. **The 14.2 ms burst has a likely source: the drift window moving with him.** This is from reading the code, not from a run.
   - `SetFocus` catches up every cell of the new window, then sends all their marks in one go (SnowField.cs, the end of `SetFocus`).
   - The rig calls it outside the timed part (SnowRig.cs, `Update`, just before `CatchUpSome`). That fits "outside the time the gate counts".
   - It is an older cost, not from this job. The spreading does not touch it.
   - So the gate's drift line does not see this hitch at all.
2. **The second Loop run was slow by day too, not only at night.** In the 5 s of the axe swing it drew 147 frames, against 513 in the first run. At night it was 571 against 1848. Both are about 3.3 times fewer. So the 457 slow frames say little about the night itself. The page can say this.
3. **After a shift the waiting marks all go out in one frame, not 32 at a time.** `CatchUpSome` sends the whole rest when no step is running. For a full step that is about 2600 marks, or 2.6 ms, once for each shift. The page says "right after the shift", but not that they go in one piece.
4. **The shift test has one listener.** It proves that the marks name the right ground. It does not test the redraw of the ground pieces (`GroundChunks`) after a real shift. The page says that no played run was made.

**`OnShifted` and `MoveMarks`, which you asked about:**
- The new numbers are right: point (i, j) becomes (i - di, j - dj), as in `GroundData.Shift`.
- Marks that were already sent are not sent again. Marks whose land left the grid go.
- A step that was only sending marks ends there. Its snow is all put back by then, so its time is not counted again. The fire's melt has already run for it.
- Shifts that are not whole cells send the marks at once by their new numbers. The game shifts by whole pages, so that is only for safety.

**Holds up:**
- Tests: 610 of 620 pass, 9 are skipped, 1 is red (the known fire cost). With the old line put back, the three shift cases go red with 592, 1904 and 2752 points missed.
- Probe: 48 slow frames, 10 of them sent marks, 39 slow without them. 2.05 ms by the clock, 1.93 by CPU time.
- Loop gate: 846 s, 11 walks round the bank, none stuck, the same three reds, 0 errors.
- A stuck walk is now a real check (`LoopGate.cs`, the end of `Walk`).
- The picture shows none, part and all, with 81, 122 and 25 mm. They match the log. It says what is forced.
- The branch joins sleeper-1 at `fbb1c412a` with no clash.

**Not proved, and the page says so:** the drift line on a quiet PC, a shift in a played run, a stuck walk or a sunk stick going red, any seed but 1.

**For the Lead:** still nobody named for the upwind catch, the axe swing and the slow night frames. New: does the window-move burst (14.2 ms, not seen by the gate) get an owner?

---

### Older check

### Check: GATES-3, the Loop gate repairs and the drift marks

**PASS WITH NOTES.** The drift change does what the page says, and I found no snow lost or counted twice. One line about a world shift is wrong.

Checked at `abaaae7d9` on `coder4/gates-3`: the page, the code change since `456fe0b54`, the three log files, `step_end_pairs.png` and five of the nine stills. I ran no Unity.

1. **A world shift while marks wait sends them to the wrong places.** The page says they go out at once, "as before".
   - `GroundData.Shift` moves the ground first and calls the listeners after (GroundData.cs:319-340).
   - `SnowField.OnShifted` then sends the waiting marks with the OLD cell numbers (SnowField.cs:57-61, and `SendSome`).
   - So the boxes named are one shift away from the snow that changed. The snow itself is right; only the redraw misses.
   - The fault is older than this job, but it could only hit an unfinished step's marks before. Now it can hit all the marks of a finished step (about 2600, 7500 at most).
   - It should be small in play: the band is 30 m or more away, and the next step marks it again. That is from reading the code, not from a run.
2. **The frame probe does not show where the marks went.** In both new runs it reads 0 marks in the step-end frames, because they now go out in other frames too. "None is a step's end" is true. It does not tell whether the 52 and 50 slow frames left are frames that send marks.
3. **790 s and 1710 s are not the same count.** 790 s is from the scene to the end. GATES-2's 1710 s includes the start-up. The gate is still well under 1500 s.
4. **A stuck walk is only a log line** (`LOOPA walk STUCK`, LoopGate.cs, end of `Walk`). It does not turn the gate red. No walk was stuck in this run.
5. **The forced middle picture is worse than the one shown.** With part of the marks sent, the biggest gap is 122 mm; with none sent it is 81 mm (`step_end_log.txt`). The page shows only "none". Both are forced, and the pair says so.
6. **The red fire test already has a ruling.** The Lead moved the `CostOfABurningStand` limit from 0.20 to 0.45 ms (park add 262). This branch still has 0.20. At 0.232 ms it would pass.

**The two places you asked about:**
- **Seam or pop:** none in the two real steps. At x1 no pixel changes. At x60, 336 pixels of 921,600 change by more than 3; they are specks on the bare rock edge, and I counted them again from the stills. The same specks came with the old way.
- **Abort while marks wait:** right for a window move, a new wall, a wall taken away, a new step and a load. The snow is all put back by then, the marks go out at once, and the step's time is not given to the next one. The fire's melt runs once for each step. Only the world shift has note 1.

**Holds up:**
- All times and frame counts match `one_timing.txt`, old and new.
- 30 m is right: the window reaches 60 m, and it moves once he is 30 m off its middle.
- The Loop gate: 11 walks round the bank, 0 stuck, catch 2 of 3, twig and stick at their ends, rim 76 %.
- The walk to the axe tree did not go round the bank and did not get stuck. So the new walking is not the cause of the 0 axe contacts.
- `SnowField.cs` and `SnowRig.cs` are the same on sleeper-1 (`fbb1c412a`), foot-prints-1, hud-sleeper-1 and snow-reload-1. The branch joins today's sleeper-1 with no clash.
- The 90 % rim limit, the walk round the bank and the spread marks are the Lead's orders.

**Not proved, and the page says so:** the drift line on a quiet PC, a sunk stick going red, a world shift, any seed but 1, and the step's end in the crash world.

**For the Lead:** the Loop gate is still red on the upwind catch, the axe swing and the slow night frames. Nobody has been named for them.
