# Check: HANG-PORT-1, second mend: he hangs on a slope with W held (Coder 6)

**HOLD, 27 December: do not take this mend onto the play branch.** Coder 6 reports the stand-still walks, by message. On seed 2 going out, 0.6 m to the side and sprinting, he stood still in 13 of 20 walks with the mend and 1 of 20 the old way, at (39.5, -105.2). By the Lead's order (park add 495) the mend now waits for the Lead. The logs are not pushed, so I have not checked these numbers. The mend walks all ran after the old-way ones, so the order of the runs may play a part. The cause is not known.

**Added 28 December: the hold stays.** New numbers from Coder 6, again by message. The logs are not pushed, so I have not checked them. Park read to add 503.

- **Seed 1, going in, 20 walks each way from a fresh load:** mend 10 stand still, 0 hang, 10 through. Old way 4 stand still, 4 hang, 12 through. Every stand is at (-19.2, -153.9).
- **So standing still is not only the mend's.** The old way does it too, on the same spot, and the mend was at work in 0 frames in all 14 stands.
- **"More often with the mend" is not proved by these counts.** 10 against 4 of 20 comes up by chance about 1 time in 10. The walks that did not go straight through are 10 against 8.
- **The Lead's test is still not met.** By add 495 the mend stays out if it stands still more often from the same start. These counts lean that way.
- **Seed 2:** 0 of 40 each way in turns, 1 of 80 each way from fresh loads. The 13 stands of the first order have not come back.
- **The page must say why seed 1 gave 0 stands in 40 walks each way before (add 500) and 14 in 40 now.**
- **With W held on he was away within 3 s, all 14 times.** How long a stand lasts decides how much the player would notice, and it is not measured yet.

**PASS WITH NOTES for the hull's mouth. The hang there is gone in every walk that was run. It does not go on the play branch yet: the Lead's stand-still walks are still queued.**

Checked at `53f9a9a6b` (code `7867422a0`), 27 December, park read to add 498. I read the page, the code change against `3c907c0f7`, the sum lines of the second mend's logs, and the test source for how a hang is counted. There are no pictures. I ran no Unity.

1. **Standing still is the open point.** With the mend he stood still on his feet in 3 of 280 mouth walks: 1 on seed 1 and 2 on seed 2.
   - The old way did so in 0 of 120.
   - The numbers are too small to say the mend causes it. The two on seed 2 had not touched the climb.
   - The same start on the old way was walked once a run, so it is hardly tested. The 40 walks each way answer this for seed 1 only.
2. **Four of the numbers in the steep place table have no log in `runs/`.** These are: 92 to 95 health and the death at (20.1, -163.9), 26 health at (20.2, -229.0), "still hangs after 60 s", and the 46 to 49 s with no key.
   - The logs do hold 106 and 109 at (19.9, -214.0), 54 at (20.2, -229.0), and 0 at (134.8, -78.2).
   - The line proposed for the director rests on this table. It should wait for the logs.
3. **"Half down is the direction the second mend changes" does not follow from the code.** The test walks half down at 113 degrees off straight up (`LegHangs.cs.txt` line 132).
   - The new rule starts only when W points between about 11 and 19 degrees below level, so up to about 109 degrees off.
   - At 113 it starts only if the slope bends his angle back into that range. The rerun must show it. Until then nothing should be promised for half down.
4. **The gap from my first check, point 3, is still there.** Further than 19 degrees below level, with packed snow beside and below him, the mend does not start. `trace_last_hang.txt` shows it at 113 to 115 degrees. The page no longer says so.
5. **The slope places are not run on this mend,** and the full climb gate is not run. The page says both.
6. **Small:** of the 30 trodden walks, the 20 that ended on the wall were 0.9 to 2.7 m from the place. The page says 3.6 m, which is a walk that ended on his feet.

**Holds up**

- Seed 1, W held: old way 35 of 60 hang, mend 0 of 140. Rifle out, sprinting and shifted starts are in both.
- Seeds 2 and 3: 0 of 70 each. The old way did not hang there either, so they show no harm, not a mend.
- The longest stop with the mend on seed 1 is 1.8 s, and he gets through in 5.4 to 17.6 s.
- Straight way: 0 hangs in 18 walks. The falls of 3.9 and 4.7 m and the stand-still counts, 7, 0 and 4, match the logs.
- Seed 2's old places: 0 of 30 fresh and 0 of 30 trodden. The key table's second mend side matches the logs.
- Gear: 15 of 18 hang before and 0 of 18 after on slopes. The mend is at work in 0 frames on the six real faces.
- Edges: the same 3 red lines before and after. The legs gate passed.
- Code: ice is still refused first. Overhang and too steep still stop him. Only packed snow is let through, and only on the way down.
- The climb folder is the same in `3c907c0f7` and on the play branch, and a trial merge has no clash.

**Correction to my first check, point 4.** I wrote that the line for the director must stay left Ctrl. That holds for the trodden snow places only. At the steep places left Ctrl drops him up to 12 m and can kill.

**Not proved:** other seeds; real keys in a window; the play branch itself.

**For the Lead**

- Before it joins: the stand-still walks, and your ruling if the mend is worse.
- After it joins: the ten first hull walks at 0, and the night gate's check 7.
- Points 2, 3 and 4 are page and log mends. They need not hold the join.

**Page mends re-read at `2128dc040`, 27 December (page and logs only, code unchanged)**

- Points 2, 3, 4 and 6 are mended. The new logs hold the 92 health, the death, the 26 health, the 60 s and the 49 s.
- The 95 health at (20.1, -163.9) is worked out from the fall rule, not logged. The author says the page will say so.
- Point 1 is on the page. The stand-still walks now cover seeds 1 and 2, 80 each.
- **New, small:** the steep place table mixes two clocks. At (134.8, -78.2) the times count from when he took hold (21 and 49 s). At (19.9, -214.0) they count from the hang (3.1 and 16.1 s). From the hang, the first pair is 12.4 and 40.2 s in the log I read.
- The verdict stands. The join still waits for the stand-still walks.

---

## Older check

### Check: HANG-PORT-1, he hangs on a slope with W held

**PASS WITH NOTES. The mend works at both seed 2 places. The merge waits for one thing: the search of whole lands with the mend in, which is still running.**

Checked at `0c04e061f` (code `e3e52a707`), 27 Dec, park read to add 462: the page, the code, all logs in `runs/`, the test source. I ran no Unity.

1. **With the mend, only three headings at two places were walked bare-handed, and six slopes in gear.** The Lead's order (add 387) also names the 213 slope walks. The mend changes a rule on every steep slope, so new hangs elsewhere are not ruled out. The page says that seeds 1, 3 and 2 are running.
2. **"No hang" does not mean "he got past".** The test calls it a hang when he moves under 0.3 m for 3 s. In the 30 walks with W alone on trodden snow, 9 ended on his feet. The other 21 were still on the wall when the walk ended, most of them after 10 s, 0.9 to 2.7 m from the place. Slow swaying of more than 0.3 m would not be counted. The first version did sway in one spot (`trace_pocket_first_version.txt`). The page should give the 9 and 21, and say how a hang is counted.
3. **The hang that is left is a gap in the rule, not a rare spot.** The mend acts only when W points within about 19 degrees of level along the slope. At 23 degrees below level he hung (`trace_last_hang.txt`: `dropped 0` in every line). Any slope with packed snow beside and below him can do the same. How often is not known. S and Ctrl were not tried there. The page says that.
4. **S is still no way off:** 5 of 24. The line for the director must stay left Ctrl. That is 48 of 48 on trodden snow.
5. **Not compiled on the play commit.** The page says so. The climb folder is the same in `3c907c0f7` and `321f8f238`, so I expect no trouble. Compile it and run the two seed 2 places once after the merge.

**Holds up:**
- W alone, trodden: 8, 10 and 6 of 10 without; 0, 0 and 0 with. Fresh snow: 8, 0 and 0 without; 0 with.
- Every cell of the key table matches the logs. So do the seed 1 bank, 15 of 18 to 0 of 18 in gear, and 20 of 20 straight up.
- The keys were live before he was moved, in every log I looked at for that line. The first proof was void for this.
- **The code does what the page says.** In `FreeClimberSlope.cs`, `DownOver` lifts only the packed snow rule. Ice is refused before it. Overhang and too steep are refused in `FreeClimber.cs`, untouched. Letting go of W clears it.
- The hull: 5 of 20 walks end up to 0.2 m apart, all in gear. The edge gate has the same 3 red lines with and without.

**Not proved:** seeds 1 and 3 on slopes; ledges and edges on seeds 2 and 3; real keys in a window (Office).

**For the Lead:** the hold in add 384 was the hang at the two seed 2 places. Those are mended. Whether point 3 may stay for the first play is yours.
