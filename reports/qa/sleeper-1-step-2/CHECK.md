# Check: sleeper-1 step 2, three sleepers in the crash world

**SEND BACK, the page only.** The seed 1 column is not from the fact file beside it. I found no fault that stops the next step in the code.

Checked at `f2d7f570d` on `survival/sleeper-1`: both pages, the three fact files, `CwProbeSleepers.cs`, `CrashWatchSleepers.cs`. I did not run Unity.

1. **Seed 1 on the page does not match `facts29sleepers_seed1.txt`.** Seeds 2 and 3 match.

| Seed 1 | Page | Fact file |
|---|---|---|
| Machines made | 55 | 51 |
| Reached the fire or him | 55 of 55 | 49 of 51 |
| Middle, slowest time | 23.4 s, 35.1 s | 27.0 s, 47.3 s |
| Steepest birth place, most height | 23 deg, 10.2 m | 25 deg, 11.1 m |

2. **So "all but 4 of 160" in the message is wrong.** The files give 150 of 156. Six did not arrive.
3. **The check for standing still was made softer after it failed.** A first run failed it. Now a machine counts only when it is more than 16 m from the fire. The reason in the code is clear: nearer than that they wait their turn. The page gives the 16 m, but not that the rule changed after a red.
4. **The line "found starts the raid clock" does not show that.** It passes 0.0 s after the part begins, with "found 0". By my reading the clock was already running from the 75 seconds before. So the start came, but this line did not measure when.
5. **The times from birth are partly too short.** "Quickest 0.0 s" cannot be a walk of 40 m. By my reading the machines already alive when the part begins are counted as born at that moment. How many is not printed.
6. **The full raid was not seen.** Of 84 machines 51 to 54 were made, because of the limit of 40 alive. One wave had none at all. The page gives the numbers.
7. **Only sleeper 1 of each seed had a fire and a raid,** with the thaw's warmth forced and a player who cannot die. The page says so.
8. **Still open from step 1:** three red lines are not traced (FR13 twice, M5), and one more here (found 10.3 s, limit 10.2).

**Holds up:** all nine places stand where the list has them, none moved. The steepest ground is 18.7 degrees. The trees, the Watcher's sight, the fire of 69 C and the thaw of 0.618 in 75 s match in all three seeds. There is no marker and no lamp. The page says that coming back is not built.

**For the Lead:** way A sits in this branch, and Coder 2's timing of it has no final verdict yet.

**Not proved:** the walk from the crash, the ice on it, places 2 and 3 in a raid, and a raid with real thaw warmth.
