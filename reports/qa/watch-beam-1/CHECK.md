# Check: WATCH-BEAM-1, the gates and tests on the last code (fifth read)

**PASS WITH NOTES.** The gates and the 130 tests are now run on this code. Three lines are newly red, and one run cannot say why.

Checked at `809577922` on `survival/watch-beam-1`: `gates.txt` and `tests_core_move.txt`. I read the change in Core. I ran no Unity.

1. **Newly red against `38cf2adab`, unexplained:** Swarm 2, Swarm 2c and the axe on a thin dead tree. The message says so.
   - Swarm 2 was also red on the older code: 28 hits, 0 killed. So this code did not start it.
   - Swarm 2c and the axe line were green on both earlier codes.
   - **Nobody plans to run the axe line again.** One miss in one run stays open.
2. **Loop still stops at its time limit.** What comes after that point was not tested on any of the codes. The message names the time limit, not this.
3. **"FreeClimb 8 word for word" cannot be checked from the files.** For the two older codes `gates.txt` keeps only "8 lines". MixPlay 11 is word for word the same.

**Closed:** my note 2 of the fourth read, the gates and tests on this code. Note 3 there too: Swarm on the old code is now in the file.

**Holds up:**
- 130 of 130 tests pass. Move, Snow and GridPlay pass.
- No game file differs between `ea8d7330b` and this commit.
- The change in Core only marks the trodden snow for drawing. I found nothing in it that touches shots or the axe.

**Still open from the fourth read:** the defaults are not the look he approved, the grey slabs after a load, and the 28 to 69 points that differ after a load.

---

## Older check: WATCH-BEAM-1, WB-11 and the answers to my notes (fourth read)

**PASS WITH NOTES.** The numbers in the message match the files. The branch is not ready to merge: three things are still open, and the message says so.

Checked at `ea8d7330b` on `survival/watch-beam-1`: `facts_prints.txt`, `facts_save.txt`, the end of `gates.txt`, and the stills wb11_day, wb11_night and wb11_load_3s. I did not read the shader change line by line, and I ran no Unity.

1. **Still open: the defaults are not what he approved.** They are all smoothed at 1024. He approved the unsmoothed light at 2048.
2. **Still open: the gates and the 130 tests were not run on this code.** It changes `SnowPrints.cs`, `PrintSheets.cs` and the shader, so the older green runs do not cover it.
3. **Still open: Swarm on the old code.** `gates.txt` ends with "OLD swarm: not run".
4. **After a load, far tracks stand up as grey slabs** for up to about 5 seconds. `wb11_load_3s.jpg` shows them clearly. It is equally long with the join off, so the join is not the cause. Nobody has it as a job yet.
5. **28 to 69 of 90,601 points differ after the load, by up to 13 cm, unexplained.** It is small, but it is the saved snow. The pressed and hidden points all come back.

Closed: my notes 2, 3, 5 and 6 of the third read.
- The approved look drawn twice at night: at most 1 step of 255 outside the text rows.
- His brightness is in the log: average 169 approved and 158 today by day, 117 and 99 at night.

Holds up:
- Footprints alone at 2048 keep his body: 22 of 23,214 pixels are more than 6 steps off by day, 13 of 26,478 at night. Today it is 7,133 and 7,991.
- In the stills his body looks the same as approved, and the ragged shapes in the prints are gone.
- The cost is right as written: 1.45 against 1.32 ms at night alone, 1.56 against 1.42 with 80 machines.

**For the Lead:** the director's question now has a third answer: as approved, all smoothed, or footprints alone at 2048. `wb11_day.jpg` and `wb11_night.jpg` show them side by side.

---

## Older check: WATCH-BEAM-1, answers to my notes (third read)

**PASS WITH NOTES.** The raid numbers match the log. One thing must not slip through: the branch turns on a look the director has not approved.

Checked at `bfd4b7c2a` (code `38cf2adab`) on `survival/watch-beam-1`: `facts_tread.txt`, `gates.txt`, `tests_core_move.txt`, the four wb10 stills, and the code change since `066c5b099`. I ran no Unity.

1. **The defaults are not what he approved.** `WatchBeamSettings.asset` has `smooth: 1` and `shadowPx: 1024`. He approved the unsmoothed light with 2048. Both are waiting for his answer. If this merges before he answers, the approved look changes without him.
2. **The change on his body is easy to see.** In `wb10_samepose_day.jpg` and `wb10_samepose_night.jpg` the ragged edge becomes a clean one, and the dark half covers more of him. I measured a strip left of the middle of the chest: 137 to 92 by day, 100 to 36 at night. The snow around him stays the same, 239 and 199.
3. **His brightness numbers have no log line.** 208 to 202, 189 to 181, 158 to 110 and 116 to 50 are only in the message. My own measures go the same way.
4. **"At most 1 step of 255 outside the HUD text" at night has no proof.** The log says 14,609 and 13,701 pixels differ, by up to 167 and 170. Nothing in the log splits off the text. By day the claim is proved: 0 pixels differ.
5. **Joined snow gains nothing by day and about 1 ms at night.** Middle frame: 34.5 to 34.8 and 34.7 to 34.7 by day, 36.3 to 35.4 and 37.7 to 36.4 at night. The price is 0.7 to 0.9 ms of processor time and up to 56.5 MB. The message says this openly.
6. **The slow frames are not explained.** About 35 ms is 28 frames a second. The earlier 16 to 27 ms run has no file here.
7. **"Same four gates fail as before" holds, but Swarm was not run on the old code.** `gates.txt` says "OLD swarm: not run". So its red check 5 has no line to compare.
8. **Save and load with joined snow was still not run.** Snowfall is now covered: the night runs had 1.5 cm an hour and 6 m/s of wind.

Holds up:
- The shadow check is proved. With all shadows taken away it calls 306 of 306 lost, by day and at night.
- With one machine taken away, the same-place check finds 142 of 142 by day and 139 of 141 at night.
- In the real run the same-place check finds 0 lost and 0 jumps, in 538 shadows by day and 556 at night.
- The night's 6 lost and 2 jumps come from the beside check only. The same-place check reads 89 to 97% in those frames.
- 4 of 5,026 joins took over 1.5 ms, the worst 5.07 ms.
- 130 of 130 tests pass, now with a file.
- The Core change is only a switch for the tests. Nothing in it touches presses or saves.

**For the Lead:**
- Ask the director before the merge: 1024 or 2048, and smooth or as approved. The two samepose stills show smooth against approved.
- Is about 1 ms at night worth the memory? That is yours to weigh.

---

## Older check: WATCH-BEAM-1, the joined snow code (second read)

**PASS WITH NOTES.** I found no fault in the code. Three things are right by reading only: no run shows them.

Checked: `PrintSheets.cs` and `SnowPrints.cs` at `066c5b099`, line by line, with the ground window (`GroundData.Shift`), the tests and the bench tool. The Lead has confirmed the Core permission.

The Lead's four questions:

1. **Does a piece trodden again leave its sheet in the same frame? Yes, in the frame it is redrawn.** `BuildTile` calls `Built`, which wipes the piece out of the sheet and switches its own drawing on. No hole and no double. Within 12 m of the focus, the redraw is in the frame of the step. Farther away it can wait for the 3 ms budget, and shows the old shape until then. That was so before this change.
2. **Is anything lost on save and load? No, by reading.** Presses, hidden points and lift are kept and stored as before. The change does not touch them. A sheet is only a drawing and is made again after loading.
3. **What happens at a sheet border? Nothing new.** A sheet takes whole 1 m pieces, copied byte for byte. So a sheet border is the same as the border between two pieces today. When the ground window moves, world positions stay fixed, so the sheets stay in the right place.
4. **The doubled memory: about 9 KB more for each full piece, twice.** Once in graphics memory, once in main memory, because the meshes stay readable. For the 1,970 pieces of the raid that is at most about 18 MB each. This is my sum (144 points of 56 bytes, 600 indices), not a measurement. It grows with the trodden ground inside the window.

Notes:

1. **No test covers the joining.** Sheets are made only in Play. The window test (`WindowShiftTests.cs`) runs outside Play, so it never has a sheet. Save and load, and a window move with sheets, were not run.
2. **Snowfall and drift were not measured.** When the snow top moves more than 3 mm, trodden pieces are redrawn. Each one leaves its sheet and joins again after 0.5 s. In a long blizzard the gain may be smaller, and the joining work steady. The bench runs do not cover it.
3. **Joining copies the whole sheet again** each time one piece in it comes to rest, at most twice a second for a sheet and one sheet a frame. That fits the measured 0.39 to 3.74 ms.

---

## Older check: WATCH-BEAM-1, trodden snow drawn joined, shadow picture 1024

**PASS WITH NOTES.** The numbers in the message match the facts file. The gain in a moving raid is not proved.

Checked: `066c5b099` on `survival/watch-beam-1`: `facts_tracks.txt`, `facts_raid.txt`, the five wb9 stills, `PrintSheets.cs` and the change in `SnowPrints.cs`. I ran nothing in Unity.

1. **A real raid is not measured.** Every before and after time was taken with the machines held still. While 80 machines tread, only the joining work was timed: 0.39 ms by day and 0.62 at night in the middle, 1.11 and 3.74 at worst. The message says this. So "80 machines, 13.2 to 10.4 ms" must not be quoted as the gain in a raid.
2. **He is lit differently in the old and new stills.** His lit side reads 135 before and 191 now by day, 103 and 176 at night (OLDNEW lines). The dark side is the same (67 and 65, 25 and 26). In the stills he is turned differently, which may explain it. It is not proved, and the message gives no numbers for it. `wb9_size_only.jpg` does show that 2048 and 1024 look alike: 196 and 191, 171 and 176.
3. **The footprints also differ from the approved look.** They were faceted and are now smooth (`wb9_oldnew_day.jpg`). That comes from the earlier commit `d1a873370`, not from this one. The message should say it, since the still is titled "as he approved it".
4. **The night row "0 machines, before the raid" is not clean snow.** It already holds 1,718 trodden pieces from the day raid. So there is no night number for his footprints alone.
5. **Joining draws more points.** 80 machines by day: 1,618k to 1,758k in the frame, 238k to 279k in the shadow picture. The message leaves this out. The times still went down.
6. **"130 Core and Move tests pass" has no line of proof on the branch.**
7. **The night shadow check is weaker than the day one.** Day: 59 of 59 judged, none lost, no jumps. Night: 45 of 76 judged, 2 jumps, cause unknown. The message says this.

Holds up:
- Draw calls with 80 machines: 3,095 to 492 by day, 3,525 to 502 at night. In the shadow picture: 227 to 25, and 230 to 25. That answers the Lead's order.
- The lock light costs at most 1.02 ms with joined snow, under the 1.5 ms the Lead accepted.
- Joined and unjoined snow look alike: at most 1 pixel of 921,600 differs, by 1 step of 255.
- The code changes drawing only. I found nothing in it that touches presses, pages or saves.
- What the test set by hand is written on every still.

For the Lead: Coder 2 changed two files in Core and took your message as the permission. Please confirm it.
