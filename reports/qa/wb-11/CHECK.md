# Check: may WB-11 go in? (gate for the Lead)

**PASS WITH NOTES for the WB-11 change itself. Not a pass for merging the branch into `main`.**

Checked: `ec9ca0f22` against the code before it (`14ab78a70`), RERUN-1 at `d454c2ec0`, Coder 2's answer to my notes, and trial merges that wrote nothing to any branch. I ran no Unity.

1. **A merge into `main` would bring far more than WB-11.** `main` has no file in `_Survival`. The merge brings 1,383 commits, and 70 files clash: 68 placeholder sounds and 2 pages. I checked none of that. WB-11 itself is 18 commits and 21 game files.
2. **The play branches take it cleanly.** `survival/one-1`, `survival/sleeper-1` and `survival/env-1` do not have it yet, and merge without a clash. `sleeper-1` already holds the first half of it.
3. **Five runs a side are enough to say "the red lines are not new". They are not enough to say "nothing got worse".**
   - The rifle, the axe and the breaker line each failed on the old code too. So WB-11 did not create them.
   - A line that fails 2 of 5 and 3 of 5 could hide a real difference. Only a very large one would show.
   - The shot that passed through (Swarm 2c) was seen once on WB-11, then 0 of 5, and 0 of 6 on the old code. If it came once in six runs, five clean runs would still happen 4 times in 10. It stays open, not cleared.
4. **Coder 2 adds a third flipping line:** "three breaker deaths in a row", 2 of 5 on the old code and 1 of 5 on the new. The cause is not known. The corrected page is written and not pushed.
5. **The axe cause is shown for the runs of RERUN-1.** For the earlier blow at -30 degrees it is likely, not shown.

**Holds up:**
- The defaults are what the director chose ("All smoothed, small shadow"): smoothing on, his body too, shadow 1024.
- The light's switch is off, so merging it changes no light until somebody turns it on. **The joined snow is different: it is on at once,** for every scene with footprints.
- `ec9ca0f22` differs from `ea8d7330b`, where the gates and 130 tests ran, by one editor tool file only.

**For the Lead:** which did you mean by "main"?
- (a) the play branch, `survival/sleeper-1`: my pass covers this.
- (b) the real `main`: it does not. That is a move of the whole survival game and needs its own check.
