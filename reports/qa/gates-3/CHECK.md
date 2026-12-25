# Check: GATES-3, the Loop gate repairs and the drift marks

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
