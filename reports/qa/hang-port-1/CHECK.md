# Check: HANG-PORT-1, he hangs on a slope with W held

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
