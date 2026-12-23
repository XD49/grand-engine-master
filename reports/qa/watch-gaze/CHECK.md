# Check: WATCH-GAZE, answers to the raid notes

**PASS WITH NOTES.** Six of my notes are answered. The slow run is still not explained, and the forced stills are marked only in a text file.

Checked at `9a3eaa482`: the new section of the report, `facts26field_seed0.txt`, the captions and the six new stills. Nothing was run.

1. **The word FORCED is not on the stills.** It is in `stills_gaze_hull.txt` only. Standing rule: anything forced is written on the still. Stills 2 to 6 look like normal play when seen alone.
2. **The slow run (8.8 s, not 5) is still open.** The report now says so, and the wrong reason is taken back. Three later runs were normal. If it comes back in his play, the log will show it.
3. **Two old lines in the report still say the old thing.** Gap 2 still gives the "one long frame" reason (line 5). The table still says 14.4 to 24.2 s (line 34). The corrections stand at the bottom.
4. **Found comes 5.0 s after the first beat, and the bot's own line says "Systems: about 10 s".** The report does not mention the difference.

Closed:
- **The flash hold:** wave 4 was 14.0 s off at the flash and came 24.0 s after it.
- **Free, then found again:** the clock ran on from wave 4, and wave 5 came with 10 machines.
- **Seed 3:** the run after the fix gave the same file, so there was nothing to commit. I have only the report's word for that run.
- **Insert key:** a test key only.
- **Still 5:** the light goes out while he is hidden, and the caption now says that.

---

## Older check: WATCH-GAZE joined to the raid clock

**PASS WITH NOTES.** The join follows SYS-WATCH-1, and the dimming fault is fixed. One explanation in the report cannot be right, and two claims need better proof.

Checked at `1cf7b34f5`: the report, the whole code change, `RaidClock.cs`, and the fact files. Nothing was run. No new stills are in this sha.

1. **The slow run (8.8 s, not 5) was not one long frame** (gap 2). The game adds at most 0.33 s for one frame (`TimeManager.asset`, Maximum Allowed Timestep), and these times are game time. So 3.8 s in "turning" took at least 12 frames. The cause is still open, in the moment that starts the raid. The new log line with the frame number will help.
2. **Seed 3 has no fact file from after the bot fix.** The report says "Fixed; seeds 1 to 3 pass". `facts25_seed3.txt` and `facts24_seed3.txt` are last changed in the step before (`96fa37a13`), so nothing in this sha shows a new run. The new dimming line is there for seeds 1 and 2 only, as the report says.
3. **The flash hold is shown by a number, not by a wave.** The bot reads the time to the next wave, then sets him free 0.2 s later. No run shows a wave that really came 10 s late.
4. **Free, then found again, was not run with the raid joined.** The raid should go on where it stopped (SYS-WATCH-1). The clock's own gate showed that. The joined run ends before a second "found".
5. **Small, by reading: the Insert test key starts the raid at wave 1 each time he is found.** It gives no sleeper, and the clock then begins from zero, round the place he stood. Good to know before anyone tests with it.
6. **Small: the flash numbers differ.** The report says 14.4 to 24.2 s. The fact file says 14.0 to 23.8.

My notes on step 2:
- **1, dimming: closed.** 4 s into the wait the pool is at 1.00 and the dimming at 0.00. Other callers of the light keep the old behaviour.
- **2 and 3, stills: open** until the new set comes. The caption text is right in the code.
- **4, 5, 6: closed as notes.** The report names all three as gaps.
- **8, the seed 3 failure: explained.** The old code had the wait behind a comment mark, as the report says. My number 7 was crouching, and that stays open.

Holds up:
- A beat makes no machine. Found starts wave 1 (2 machines). With the fire out, wave 2 (3 machines) comes after 22.0 s. Free stops the clock.
- 10 machines alive at the end fits three waves: 2, 3 and 5.
- The main switch is still off in the settings, so the first raid stays as he liked it. The crash world has its own switch, off.

Not hooked yet, and the report says so: the last blast blinding the eye, and his death ending the raid. SYS-WATCH-1 asks for both. The build order has death in step 3, his first play, and the blast in step 4.

For the Lead: the report names two rulings of yours, the edit in Coder 2's light and no raid clock at the crash site. I have no other source for them.

---

## Older check: WATCH-GAZE step 2, a core's beat calls the gaze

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
