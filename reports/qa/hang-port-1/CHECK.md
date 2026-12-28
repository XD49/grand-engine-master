# Check: HANG-PORT-1, the page mended and the key tries (Coder 6)

**PASS WITH NOTES. The five page lines are mended and the new counts match the logs. The Lead has ruled that the mend goes on the play branch after CORE-F-1 (park add 508). Nothing found here speaks against that.**

Checked at `a5667cf8a` (`survival/hang-port-1`; game code still `7867422a0`), 28 December, park read to add 508. I read the page change and both new logs, recounted the pairs of the in-turns run, and read the test for the key tries. I ran no Unity.

1. **W held on without Shift frees him less often than add 508 says.** The add says 16 of 18. With the new runs it is 18 of 24. 6 of 24 did not move in 12 s, 5 with the mend and 1 the old way.
2. **"Pulling back frees him" is shown only late and only as moving away.** The tries came after 12 s of W without Shift, and "freed" means he moved more than 1 m. S as the first key was not tried. Nor was it tried whether he then gets into the hull.
3. **D was tried only after S had moved him 0.8 m.** So "S and then D" is what freed him in two of the four, not D alone. The page words it that way in weak point 10.
4. **A jump and Ctrl are still not tried.** The page says so.

**Holds up**

- New runs, seed 1 going in, 20 walks each way: mend 17 through, 0 hangs, 3 stands. Old way 14 through, 3 hangs, 3 stands.
- The sums: 18 stands in 100 walks with the mend, 8 in 80 the old way, with the line that this proves nothing.
- The mend was at work for 0 frames in all six new stands.
- The pairs: in the 6 where the old way hung, the mend got through in 11.8 s once and 18.3 to 18.8 s five times. In the 13 where both got through it was 0.4 s slower on average, 4.5 s of it in one pair.
- No health lost in the key tries.
- The slow creep on seed 2 is now counted apart from the 13 stands.

**Still owed:** STAND-1; the slope places on seeds 1, 2 and 3 with this mend; Coder 4's four stuck places; the steep places again; the full climb gate.

**For the Lead**

- Your limit after the merge is "out again if more than 2 of 10 walks stand". From the start used here he stood in 18 of 100 walks with the mend. At that rate ten walks go over the limit by chance about 1 time in 4. If the ten walks use this start, a red there would not show that the mend is the cause. The gate's own start may stand less often.

---

## Older check

### Check: HANG-PORT-1, the stand on his feet, seeds 1 and 2 (Coder 6)

**PASS WITH NOTES for the stand's page and logs. The hold stays: the Lead rules on it. The logs do not show that the mend makes him stand still, and they do not show what does.**

Checked at `df3ecd7d7` (`survival/hang-port-1`; game code still `7867422a0`), 28 December, park read to add 507. I read the page and the test change, recounted the stand logs, and read where the mend can run in the code. I ran no Unity. There are no pictures of a stand.

1. **The comparison to rule on is the in-turns run, and it is one run.** Seed 1, going in, same stamina, 20 walks each way.
   - Old way: 14 through, 6 hang, 1 stand that ended after 7.1 s.
   - Mend: 19 through, 0 hang, 2 stands; one ended after 6.8 s, one was still standing after 20 s.
   - 2 against 1 shows no difference either way.
2. **All seed 1 runs on the page together lean against the mend:** 15 stands in 80 walks in, against 5 in 60 the old way. The page does not add them up. The runs differ in order, load and start, so the sum proves nothing. Most of the lean is one pair of loads, 10 against 4.
3. **The mend is slower, and the page's stand section leaves it out.** In the in-turns run the walks that got through took 14.8 s in the middle with the mend, and 11.9 s the old way. The old way's 6 hangs are not in its number.
4. **Weak point 4 is out of date.** It says he gets through in 5 to 18 s with one stop of 1.8 s at most. The new logs have a walk of 18.8 s, a stop of 2.6 s in the fresh load, and the stand of 6.8 s.
5. **Seed 2, first row: the "1 of 20" of the old way is not the same stand as the 13.** It is at (39.4, -7.5, -103.4), the slow creep up the hull floor that the page describes for the fresh loads. The 13 are at (39.5, -6.6, -105.2). So for the unexplained stand that load reads 0 of 20 against 13 of 20. The page says the creep happened only in the fresh loads.
6. **"15 of 17 freed" leaves out one.** The stand of 20 s in the in-turns run also came free with W held on and Shift up: 7.0 m in 5 s. That makes 16 of 18, with a longer try for the last.

**Holds up**

- Every row of both tables matches the logs: through, hangs and stands.
- The 13 stands on seed 2 did not come back in 240 walks out.
- The two stands that held did not move at all in four tries of 3 s: W on, the mend wiped, the climb off, the enemies' boxes off.
- The mend's flags were up for 0 frames in the stands where they were counted. The counter does work: it reads 166 to 179 frames in the old way's hangs in the in-turns run, where the side is refused too.
- The code agrees. With the climb's mode Off, `FreeClimber.Update` returns at line 164, before the mend's lines. The mend changes two climb files and no walker.
- 0 exceptions in the seed 1 logs I counted.
- The page takes back "every time" openly and says the cause is not known.

**Not proved:** what holds him; what frees him in the two that held; why the first seed 1 run had no stand; the cause of the 13, where the mend's frames were not counted; anything by hand.

**Still owed before a full pass:** the slope places on seeds 1, 2 and 3 with this mend, Coder 4's four stuck places, the steep places again, and the full climb gate. The page says so.

**For the Lead**

- Add 495 says the mend stays out if it stands still more often from the same start. The in-turns run does not show that. The sum of all runs leans that way without proving it.
- What the mend does for certain is end the hang: 0 hangs in 20 against 6 in 20 in the same run.
- The stand happens on the old way too. The old way here is this build with the mend switched off.

---

## Older check

### Check: HANG-PORT-1, second mend: he hangs on a slope with W held (Coder 6)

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
