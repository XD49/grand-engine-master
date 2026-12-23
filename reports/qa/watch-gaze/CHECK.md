# Check: WATCH-GAZE step 2, a core's beat calls the gaze

**PASS WITH NOTES.** Accept the step. The old points 1, 2 and 4 are fixed, and 5 in the crash world. Point 3 is open.

Checked: `96fa37a13`: the report, `GazeCalls.cs`, the changes in `GazeRig.cs`, the fact files and the six stills. Compared with SYS-WATCH-1. Nothing was run.

1. **The world still stays dim for 5 s after it has lost him.** Decided: it dims only while the gaze is on him. It needs a separate switch in Coder 2's light. The report says so. Fix it before he plays.
2. **The stills do not say that the beat was given by hand.** There is no core in the crash world. Standing rule: anything forced is written on the still. This holds for stills 2 to 6.
3. **Still 5 does not show what its name says.** "Lost behind cover" should show the light waiting on the lost spot. I see no light in the picture, only him beside a fire.
4. **The blind light goes pale only in the crash world.** The report's gap list says the wide light is not drawn on the siege field, but not that the pale look is missing there too.
5. **The two scenes prove different halves.** A real core's beat was checked only on the siege field. Hiding and escape were checked only in the crash world, on seeds 1 and 2. No run has both.
6. **A carried or dropped core being silent was not tested.** It is in the code, but the siege field run counted "silent 0". The report states it without saying so.
7. **New decision, 24 Dec: crouching helps him hide.** `SightFree` always tests 1.6 m and 0.9 m over his feet, so it does not help yet. This came after the delivery and is not a fault of it.
8. **One failure is not explained:** seed 3, "the fire out during the hold", failed twice and passed the third time. The report says so.

Matches the rules and the fact files:
- Found 6.3, 6.2, 6.3 and 5.0 s after the beat. Locked again 18.0 to 18.1 s after a flash. Free after 29 s hidden.
- A beat does nothing while he is found. The fire out before it settles takes the call back. A flash in those seconds stops it.

Still missing, and the report says so: a core at the crash site, trees as "seen poorly", the raid clock, sliders on a panel, any check by day.

---

## Older check: WATCH-GAZE step 1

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
