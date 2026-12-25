# Check: OFFICE-FIRST-TEN-3, restart, first start, rifle, keys, texts (Office)

**PASS WITH NOTES.** All three bugs are real. Bugs 2 and 3 are worse on the screen than the page and the message say.

Checked at `be689dff3` and the correction `638624488` (`office/first-ten-3`), game `498873ce1`, 25 Dec, park read to add 245. I read the page, searched the three run logs and read the code behind bug 1. I opened 12 in-game stills, all 57 outside pictures of the first start and one of a restart stop. I measured the brightness of the first death's pictures on all seeds. No Unity run.

1. **The first start is wrong for about 4 to 6 seconds, not 0.3.** The outside pictures (`seedN/outside_first_start/`, one every 0.33 s) show three wrong pictures in a row on every seed:

| what the screen shows | seed 1 | seed 2 | seed 3 |
|---|---|---|---|
| the blue daylight, old white slot bar | 0.33 s | about 0.3 s | 0.33 s |
| night, but he **stands** away from his place, gauge -14, the picture frozen | 0.66 to 2.26 s | 0.65 to 4.19 s | 0.66 to 2.89 s |
| seated at the fire **with the rifle on him** | 2.60 to 5.54 s | 4.50 s | 3.22 to 3.54 s |
| the first right picture | 5.86 s | 4.83 s | 3.86 s |

The page says it is right by 0.66 to 0.9 s, apart from the camera jump. The Lead's rule in add 225 is that no piece he can see may arrive late.

2. **The rifle is not "gone by 3 s".** On seed 1 the picture with the rifle stands on the screen from 2.6 to 5.5 s. The names of the in-game stills (0.8 s, 0.9 s, 3.0 s) are not the times those pictures were on the screen.
3. **"Starting again ..." is dim in four of the five frames, not only the first.** After a first death the words are 15 to 26 of 255 in frames 00 to 03 and 230 only in frame 04, on all three seeds. Only that one last frame is clear before the stop. In the stop the editor's own notice lies over the words.
4. **The cause of bug 1 is well supported, but not tested.** The words turn clear in the first frame after the old scene is taken away, and the old scene holds the death fade. That fits "the fade lies over the words". It does not prove that the place of the `GUI.depth` line is the reason. The same order of lines stands at `CrashWatchRestart.cs:135` and `:177`.
5. **The page counts 8 restarts, 5 by death. The logs hold 7, 4 by death.** Seed 1 has 3, seeds 2 and 3 have 2 each. The page's own table has 7 rows.
6. **One stop is left out.** Seed 2's log has a stop at (29.5, -124.8), between `COL_BERM_Wedge_Mid_Front` and `HULL_Mid`, on the way to the rifle. The page counts stops on seed 1 only. It is not the nose pinch.
7. **"The beam is not in his view" is a weak measure.** The log tests a point about 130 m from his eye, not the beam's foot by the rifle. At halfway on seed 1 it says "not in view", and the still shows the beam (`seed1/07_rifle_halfway.png`). The stills are the proof here, not that line.

**Holds up:**
- The death line is 28 to 29 of 255 on black of 0 to 1, on all three seeds. The fade stops at 2.2 of 2.5 s, which is 88 %.
- The stop's load times and black times agree with the logs for all 7 restarts. So do the times to the first picture.
- The editor's notice "No cameras rendering" lies over the words in the stop picture I opened.
- F takes the rifle on the first try on all three seeds. The name reads close up. It does not read at halfway on seeds 1 and 2.
- No prompt while dead in the logs of all three first deaths, with a dead crewman 2.5 m away on seed 2.
- With F12 off the pack reads "0.0 kg" in the log.
- Point 6 is corrected on the page: 2 stops in 2 laps, both at the known pinch.

**Not proved:** a normal build, which does not work yet (BUILD-1); a death beside the lying rifle; the other 72 keys, where I read only a few of the log lines.

**For the Lead:** whether the name RIFLE should read from afar is yours, as the Office says. The page still marks it as a bug.
