# Check: RERUN-1, the three red lines run again (second read)

**PASS.** All my notes are worked in.

Checked at `a189cec89` on `survival/watch-beam-1`: the page, the new lines in `rerun_lines.txt`, and the files that `0b81a409f` changes. I ran no Unity.

1. **Swarm F is on the page:** 2 of 5 failed on the old code, 1 of 5 on the new. The lines agree. It was the third red line that had been cut off.
2. **The earlier axe runs are counted:** 1 of 4 on `38cf2adab`, 1 of 4 on the new code. The page says that the cause of the earlier blow is likely, not shown.
3. **`0b81a409f` changes one file, in an Editor folder** (`WatchBeam/Editor/WatchBeamTools.cs`). No game code changed.

**Still open, and the page says so:** why the rifle line and Swarm F flip, and the one far shot that passed through.

---

## Older check

### Check: RERUN-1, the three red lines run again

**PASS WITH NOTES.** The counts follow from the runs. The rifle and axe lines fail on the old code too. The far shot that passed through is not explained.

Checked at `d454c2ec0` on `survival/watch-beam-1`: `RERUN-1.md`, all ten Swarm runs and all 24 axe blows in `rerun_lines.txt`, and the earlier runs in `gates.txt`. I ran no Unity.

1. **Two runs had a third red line that the file cuts off.** The Swarm gate counts 3 failed lines in old run 5 and in new run 3. The file shows two, the rifle and the wall row. The page says "Every line: rerun_lines.txt", and does not mention a third.
2. **Old run 2 also failed "three breaker deaths in a row, 2 of 3 clean".** The page's table leaves it out. The third line in finding 1 may be the same one, but the file does not show it.
3. **The axe row counts only the new runs.** The earlier run on WB-11 failed too, with a blow at -30 degrees (`gates.txt` line 100). So WB-11 stands at 1 of 4, not 0 of 3. The page adds the earlier runs for the rifle, but not for the axe.
4. **That earlier failed blow has no frame time.** Its -30 degrees fits the page's table, at about 40 ms late. That it had the same cause is likely, not shown.
5. **Swarm 2c stays open:** 1 of 6 on the new code, 0 of 6 on the old. The page says so. These runs cannot tell a rare fault from chance.

**Holds up:**
- Rifle: 2 of 5 failed on the old code and 3 of 5 on the new. Hits 26 to 40 and 26 to 34, killed 0 to 2 and 0 to 3. The run with 40 hits killed none.
- With the earlier runs: 4 of 8 and 4 of 6.
- Far shots: 0 passed through in all ten runs. The wall row: red in all ten.
- Axe: 12 blows on each code. The angle follows how late the contact frame lands, on both codes alike. The failed blow is on the old code, 45.5 ms late, in a 45.9 ms frame.
- No game file differs between `ea8d7330b` (WB-11) and the new code that was run.

**Closed:** the unexplained rifle and axe lines from my fifth read of WATCH-BEAM-1, and note 1 of LOAD-1 (the long single frames are on the page now).

**For the Lead:** these runs show no line that fails clearly more often on WB-11. Whether it goes to main is your ruling.
