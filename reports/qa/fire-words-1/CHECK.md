# Check: FIRE-WORDS-1, the fire's words at the edge and on embers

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
