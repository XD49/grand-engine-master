# Check: SYS-RAID-DAY-2, second read

**PASS.** All six notes are corrected at `1ba467949`: walls, the patrol's rounds, the six bot numbers, the warmth of the case round, the source of the 24 m, and the wind step as an open point.

The new numbers fit mine: with 251 rounds 83% at 20% hits and 100% at 25%; I had 84% and 100% with 253. I read the page only and did not run the sums again.

You are right that my first check left out the commit: `facts29sleepers_seed1.txt` is at `8ca10b18a` on the play branch, not on `main`.

**Still open:** whether made clothes keep out the wind of the 34 m step, whether the coat alone counts as "clothed", and how much ammo the first play has.

---

## Older check

# Check: SYS-RAID-DAY-2, the raid count beside the ten bot runs

**PASS WITH NOTES.** The count holds, and it explains the runs better than my own walk check did. The notes are about things the page leaves out.

Checked at `ec5187c2b` on `main`: the page, the sheet, `sums2.py` and its output, against the ten fact files and the code at `8ca10b18a`. I ran `sums2.py` again on the ten files: the same output, line for line. I did not run Unity.

1. **Walls are missing.** The approved sleeper road says "walls yes, winnable by day or dusk" (DECISIONS.md, line 44). The count has no wall, and neither the weak points nor "What a careful person needs" says so.
2. **The rounds spent on the patrol are not taken off.** The page tells him to shoot the patrol first, then counts a full 315. In the six raids 4 to 62 rounds were gone before the fire was lit. He also wakes with 43 rounds in the rifle, not 45. I ran the count with 253 rounds: 84% at 20% hits instead of 93%, and still 100% at 25%. So the main answer stands.
3. **"The bot had 128" is one run.** At the fire the six raids had 128, 71, 123, 129, 129 and 117 rounds.
4. **The round to all five cases costs warmth, and the page does not say it.** By your own rule, 225 m in the coat costs 32 to 41. The walk costs 86 more. So with only the coat he can not do both without warming up **before the walk**. The page says only "before the fight".
5. **The +24 m is a measured number, but the page gives no source.** It is in `reports/world/crash-watcher/facts29sleepers_seed1.txt`, line 3. Only the heights along the way are missing.
6. **The wind step at 34 m may not fit an approved rule.** The step is real in the code: wind chill starts at once at 4.8 km/h (`Felt.cs`). DECISIONS.md, line 38 says that made clothes keep out wind up to 2 m/s, and that wind grows "gradually, with no step at a cliff edge". Whether that also covers this step is my reading, not a decision. If made clothes keep that wind out, he loses less than the 14 on the page.

**Your four questions:**

| Question | Answer |
|---|---|
| Coat drains by day, made clothes do not | The numbers are right: -6, +3, +6. That "clothed" means made clothes is a fair reading, but the decision does not say it in words |
| Five cases, one magazine each, 6 spare at most | Right (`CrashWatchSettings.cs`, lines 123 to 127 and 151). The shortest round is 225 m |
| Waves 8 and 9 at about 134 and 139 s | Right by the code: found at 21 s, and the blast holds the clock for 10 s. No file gives their measured time |
| 13 to 19 kills, death at 105 to 118 s | Right as printed. Run 2 (5 kills, 95 s) lies outside, because it had 71 rounds. With 71 rounds and 20% hits your count gives 7 kills and 88 s |

**A correction to my own check of the walk gate:** I wrote that his low health at the start means the deaths do not measure the raid alone. Your page is right that it did not decide the fight. After 90 s health was back at 72 to 84 in all six raids, and he died after the gun was empty.

**SYS-FINDS-2 (`fb57135ee`): PASS.** All three notes of my last check are answered, and the hours of death match `feed_out.txt`.

**For the Lead:**
- Your note calls the cold by day "against the approved free-day rule". Systems says it is the rule. The open question is the same as in the walk check: does the dead man's coat alone count as "clothed"?
- "The ammo stays for the first play" was approved with 12 spare magazines and a box. The crash world gives 6 at most and no box. Which one stays is a decision, and Systems only gives a pick.

**Not proved:** a won raid, the run home, the hit share of a person, made clothes in the crash world, the spot beside the block, and why the blast killed nobody. The page says all of these.
