# Check: WATCH-BEAM-1, the joined snow code (second read)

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
