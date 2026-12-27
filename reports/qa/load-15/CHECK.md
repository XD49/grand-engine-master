# Check: the 15-minute load window, seed 1 (Coder 3)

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
