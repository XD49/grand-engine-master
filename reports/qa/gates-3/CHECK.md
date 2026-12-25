# Check: GATES-3, second pass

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

## Older check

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
