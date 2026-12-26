# Check: FIRE-WORDS-1, the small-fires gate, both notes mended

**PASS by reading; not run.** At `fa41f152a` a fed fire that never flames ends normally and is judged, and every later count is judged too.

Checked 26 Dec: the change since `d68cfcb96`. I ran no Unity.

1. **The first count can be red although it is right.** If the fed wood goes out before the first count is read, the real time is negative, and a right "0 s" comes out as too long. This can only give a false red, not a false green.
2. **Two limits are Coder 2's stand-ins, not the Lead's:** 5 s of promised flame for wood that never flames, and 10 s of slack for later counts.
3. **Later counts are taken only while something flames.** Coder 2 says so.

**Not proved:** everything the gate is for. The stick fire's cause is not known, and the words stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, the small-fires gate before its run

**PASS WITH NOTES, by reading.** The gate at `d68cfcb96` now has old fires and falling snow, the two things I missed. It has not run.

Checked 26 Dec: `FireStickGate.cs`. I ran no Unity.

1. **A fed fire that never flames ends in the wrong branch.** `OutAt` becomes -1, and the loop reads that as "not out yet". The round then waits the full 1500 s and the fire ends red, as "no measure". The line "the fed wood never flamed" cannot be reached. If it is mended, a count that promised flames there must not pass silently.
2. **Later counts are printed, not judged.** The gate is red only for the first count of each fire. The words also go by every later count.

**Holds up:** 8 fires in 3 rounds (1 m/s, 6 m/s, 6 m/s with the Snowfall weather's snow). Half are old and fed 2 s after their last flame. Each fire is burnt again with one left-out thing put back at a time.

**What it can and cannot show:** if falling snow makes the count too long, that is a possible cause. The walk's log does not say if snow fell at 04:05. Coder 2 says the same.

**For the Lead:** the count's copy knows neither falling snow nor roofs. The words stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, notes mended, and the small-fires gate read

**PASS for the page, all five notes mended** (`6e2c02a78`). The words stay out of the play branch: the stick fire's cause is not known.

Checked 26 Dec: the page's changes, and the new gate `a99a476d9` by reading only. The gate has not run.

**What the new gate cannot show:**
1. It holds snowfall at 0. So it cannot test Coder 2's idea that snow puts the real fire out.
2. Its fires are fresh: two sticks burn 20 s and are then fed. The fire that went wrong was old and had no flame when it was fed (2.0 kW, 3 pieces). No case starts like that, so a green gate does not clear it.

**Not proved:** the five new runs, the full tests, the frame at 2.2 ms.

---

## Older check

### Check: FIRE-WORDS-1, the page anew: five runs, walks, full tests

**PASS WITH NOTES for the page. The words are not ready for the play branch,** and the page does not claim they are. The numbers match the logs. The likely cause given for the stick fire does not fit the log.

Checked at `2fdf16d4e` on `survival/fire-words-1`, 26 Dec, park read to add 374: the page, the code since `ab71f77f4`, `WoodFireLast.cs`, both walks, the five runs, the old burn and the test list. There are no pictures. I ran no Unity.

1. **Moved wood earlier in the burn does not explain the stick fire.** The page calls moved wood likely, because the pile went from 4 pieces to 2.
   - The game counts again about once a second while he looks, on the wood as it lies then (`recountS = 1`). The log shows it: 144 counts at 01:41, 259 at 04:05.
   - At 03:41 and 04:05 the pile already had 2 pieces, and the new counts still said 109 and 91 s.
   - The flames went from 4 to 0 between 04:05 and 04:09. That is about 3 seconds. In the same step the pile went from 2 pieces to 1 and from 2.33 to 1.44 kW.
   - So the question is what put the flames out in those 3 seconds. The log does not show it.
2. **The mended test no longer tries a small fire.** `AColdLogThatNeverCatchesDoesNotShortenTheFire` ran at 5, 2, 1.2 and 0.7 kW. It now runs at 10, 7 and 5. The stick fire that went wrong had 6.2 down to 2.3 kW. The page says "mended", but not that the low end is left out. The gate has no small fire either, so today no test covers one.
3. **The frame limit was broken in four of the five runs, not one.** Worst frames: 2.42, 2.53, 2.61, 2.52 and 2.52 ms, limit 2.5. The page gives only the range.
4. **"Within 0.1 min in all five" is 0.2 in run 2** (17.2 against 17.0).
5. **The last line about the fact files is wrong.** It says files without `_2` belong to `8619e6590`. The five run files have no `_2` and are from `19c2117a0`.

**Holds up:**
- The stick fire: 208 s said at 01:25, flames gone after about 133 to 137 s by the game clock. That is 52 to 56 % too long; the page says about 60.
- It is the only one. I went through the other fires in both walks. None was counted more than 10 % too long, where the log lets me tell.
- The table of the five runs, and the column at 0.92, which I counted again: 18, 28 short, 9 long, 34, 19 short.
- Run 3 (12 % long) and run 4 (32 % short) are red in the logs, as the page says.
- 0 of 121 readings empty (61 and 60). Forced silence 1.14 to 1.42 s.
- Tests: 200 of 208, 2 failed, 6 without a result. The change after that is in the test file only.

**Not proved, and the page says so:** 0.92 and 35 %, the frame at 2.2 ms, the two mended tests, the 26.6 min burn.

---

## Older check

### Check: FIRE-WORDS-1, the fire's words at the edge and on embers

**PASS WITH NOTES.** Both changes do what the Lead asked, and the build walks show them. The cause of the empty moments is told wrong.

Checked at `8619e6590` on `survival/fire-words-1`: the page, the code since `7b757e767`, and the five fact files. There are no pictures in this job. I ran no Unity.

1. **The empty words come from a new look, not from the count running.**
   - All five empty readings come at the moment he has just walked up to the fire (walk_night 20:55, 22:38, 01:24; walk_low 20:36, 13:03).
   - In the code, looking away drops the count. A new look then shows nothing until its first count is done (WoodFireLast.cs, `LastTick`, "he looks at it").
   - Many other lines also say "counting" and still have words (walk_low 21:48, 12:50; walk_night 01:16, 04:40, 08:26).
   - Your BUILD-1 page told it right: "He has just turned to it".
   - It matters for the ordered mend. "Keep the last words" while he looks is already so. On a new look the last words can belong to another fire, or be old.
2. **At 0.6 kW the walk proves the mend, and the page does not say so.** At 08:18 the fire had 0.58 kW. The old way was 13.2 degrees off its middle, and the words were there. At 04:31 it had 1.15 kW, and the old way was 12.9 degrees off. BUILD-1 gives the old limit as 13 on such a fire, so both are just past it. Weak point 1 is true only of the test.
3. **The time without a flame but over 0.5 kW keeps the old words and the short wait.** In walk_low from 23:47 to 02:11 nothing flames, from 3.5 down to 0.6 kW, and it says "Will not last the night". For such a fire the count gives new wood 20 s to flame; embers get 90 s (`GoneS`). In the walk wood was hot after 12 s at 0.6 kW, and embers took 28 s at 0.4 kW. So wood that needs more than 20 s would be counted as never burning. That is from the code; no run shows it.
4. **The gate has one good run.** Line 6 went from 12 % to 1 %, and the page says so. The Lead has asked for five runs.
5. **The full tests are not from the last code.** 188 of 190 is from before the last test changes. After that only 7 were run again. The page says so, and the Lead has asked for all 190 before a merge.
6. **`facts/tests.txt` does not name its commits.** `fw_t1` and `fw_t3` stand there without one, so I could not tie the runs to the code.

**Holds up:**
- Look test: 0 misses of 720 at each of the three strengths. The old rule missed 0, 184 and 248.
- Edge test: the words turn off once at most.
- Embers: "Catching." at 0.4, 0.2 and 0.15 kW, and the wood flamed after 31.1, 34.1 and 34.2 s.
- Walks: 52 word lines in the night one, "not looked at" 0 times in both. "Embers. Will not last." and "Catching." are both there, from 0.50 down to 0.06 kW. The wood caught after 28 and 29 s. No errors in the low-fire walk.
- The blind gate: it read '' everywhere, with 0 counts. One line turns F12 on, and all lines then pass.
- The words stay behind F12. The fire model, the heat step and `WoodFireRig.cs` are not touched.
- It joins sleeper-1 at `fbb1c412a` with no clash. I tried it.

**Not proved:** the look at a wide fire or at two fires side by side, and how long the empty moment lasts.

**For the Lead:** the director decided two texts only, "Lasts the night" and "Will not last the night". So the FIRE-STATUS card must say that the two ember texts are new stand-ins.
