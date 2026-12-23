# Check: WATCH-GAZE step 1

**PASS WITH NOTES.** Accept the step. Fix points 1 to 3 before he plays it.

Checked: `58383656a`: the report, the plan, the raid clock hooks, the fact files of seeds 1 to 3, and `GazeRig.cs`. Compared with SYS-WATCH-1 version 6. Nothing was run.

1. **A flash in the last seconds makes him found.**
   - `GazeRig.cs` line 83: "a flash in the last seconds does not undo the call". It sets found and wanted 60.
   - SYS-WATCH-1 lines 45 and 214: a flash in those seconds stops it, and the call starts again from zero.
   - The report does not say it differs.
2. **After a flash it can lock again after 13 s, not 18.**
   - Line 150 goes straight to searching. The 5 s on the lost spot are skipped.
   - SYS-WATCH-1, flashbang section: 10 s blind, 5 s on the lost spot, 3 s in the wide light.
   - The report does not say it.
3. **The world stays dim for 5 s after it has lost him** (line 118).
   - Decided: it dims only while the gaze is on him (`the-watcher-idea`).
   - The report says it itself, line 6.
4. **The approved light is not in it.**
   - This branch has `b0357f63d`. He approved `63fb1f1ad`: one-sided, cast shadows, strength 4.
   - It must be merged before any still or play.
5. **The blind beam does not go pale.** The setting `blindPale` exists and `GazeRig.cs` never uses it. Not said.
6. **Every check ran at night.** The dimming by day was not seen. The report says so.
7. **Escape on firm snow was not measured.** The sprint left the pool after 15.0, 8.6 and 11.9 s, all in deep snow. SYS-WATCH-1 expects about 5 s on firm snow. The report says so.
8. **The crash and soldier checks ran before the last merge.** After it, only the compile and the gaze check. The seed 2 failure is still not explained. The report says both.
9. **These numbers still wait for his yes:** -2 a second out of sight, +10 for a new lock, 5 s on the lost spot. They are sliders.

Matches: turn 15 degrees a second, hold 5 s, found at 60, +0.4 a second, 12 m wide pool (6 m radius), 3 s to lock again, light white only, search setting not touched, switch off by default.
