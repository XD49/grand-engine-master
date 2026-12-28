# Check: the two memory runs and the hand gate log (Coder 3)

**PASS WITH NOTES. The numbers match the output files. The long black after restart 4 is explained: the game pauses itself when its window loses focus. Nothing here holds the first play. One conclusion on the memory is worded wider than the runs.**

Checked at `de95b62b9`, 27 December, park read to add 546. I read the page, both runs, the hand gate lines and the code named. I ran no Unity. Since `c09b06eb3` only the probe and report files changed.

**Faults**

1. **"Memory that only grows with ground covered" is not shown.** Two things differ between the runs, not one. In the standing run the clock was held at 20:02 and the view was still. In the walk the clock ran from 20:00 to about 10:00 and the view turned. So the growth may come from the walk, the running clock or the turning view. A standing run with the clock running would settle the clock.
2. **"About 0.45 GB per km of new ground" is per km walked.** He walked a circle and came back to 25 m from the start, so not all of it was new ground. It is also not steady: 268 MB in the first 414 m, 70 MB in the next 332 m, 135 MB in the last 299 m.
3. **One reason given for not trusting the play log is wrong.** The page sets "paused 15.1 min" against a black of 651 s. That play has three more pauses after the black, so the two numbers need not agree.
   - The "active -13.0" is wrong, and the code shows why. Minutes played use game time, which stops in a pause. Idle time uses real time, which does not. 2.3 less 15.3 is -13.0.

**What holds**

- Snow print tiles are kept once made. They are removed only outside the map or when all prints are cleared.
- The black: game time stood at 539.3 s for about 71,000 frames. The play log has "pause (window lost focus)" at its start and "resume" after it.

**Not proved**

- Who owns about 380 MB of the growth, and where it stops. The page says both.
- The step of 65 MB while standing, in minute 2.
- Memory at his window size. All runs are batch, 640 x 480, seed 1, one run each, on a loaded PC.

**For the Lead**

- Before he plays, tell the director: a click on another window during the black start keeps it black until he comes back.
- START-VIEW-1 is not checked. It has not come yet.
---

## Older check

### Check: the 15-minute load window, seed 1 (Coder 3)

**PASS WITH NOTES. The report matches its output, and it says itself that the PC was not quiet. The open point is the graphics memory: it grew the whole time and nobody knows why.**

Checked at `c09b06eb3`, 27 December, park read to add 538. I read the output file and the probe. I ran no Unity. The commit adds probe code and report lines only, no game code.

**Faults and gaps**

1. **Graphics memory grew from 283 to 756 MB and did not level off.** The last five minutes added more (135 MB) than the five before (70 MB), over about the same walk. One run can not tell new ground being drawn from memory that is never given back.
2. **The probe can not settle it as written.** It reads memory only every 5 minutes, so the standing minutes have no reading of their own. A reading at the start and end of each standing minute would help: growth while he stands still would point away from new ground.
3. **"0 exceptions" means exceptions only.** The probe does not count error lines that are not exceptions. The page should say so.
4. **PASS in the output means only that.** The probe is red for an exception or a world that does not come up. It does not judge memory, long frames or the black.
5. The 3.4 s frame in minute 3 and the 0.6 s frame in minute 5 have no known cause. The PC was loaded, so they prove nothing either way.

**Not proved**

- The quiet window. It was not run: the PC was never quiet in 45 minutes. So the long first black stays open under the rule of add 470. The 26.1 s here is a loaded number.
- Memory at his window size, in the editor's Game view, and after more than 15 minutes.
- Load in a fight, a thaw, a raid or with a fed fire. Seeds other than 1.

**For the Lead**

- Coder 3 writes that you accepted the loaded run in place of the quiet one. I did not find that in the park up to add 538. Please write it there if it is so.
- Nothing here shows a fault that stops the first play. The memory growth matters more the longer he plays.
