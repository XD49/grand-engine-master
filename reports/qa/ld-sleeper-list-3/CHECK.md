# Check: LD-SLEEPER-LIST-3, the near sleeper list

**PASS WITH NOTES.** The list is counted right. One thing is not on the page: on some seeds two sleepers now lie almost in the same direction.

Checked at `969214648`: the page, the list, `table.md`, `places.json`, the scripts and the play map of seed 1. I counted all 120 places again with a script of my own, on the Level Designer's land files and with their way-finding code: open water, distance to water, steepest ground, height and the longer way. Every value is the same. I also ran the copy of the game's place check on 12 seeds, among them all ten with new places: 36 of 36 pass where they stand. I did not run Unity.

1. **On three seeds two sleepers lie less than 10 degrees apart, seen from the crash.** The list before this one had one such seed (15).

| Seed | Places | Apart in direction | Before |
|---|---|---|---|
| 33 | 1 and 3 | 4 degrees | 47 (place 1 to its nearest) |
| 10 | 1 and 3 | 6 degrees | 88 (place 1 to its nearest) |
| 15 | 1 and 2 | 9 degrees | 9 |

   - Under 20 degrees: 5 seeds, before 3. Under 60 degrees: 31 seeds, before 29.
   - The game's own rule asks for 60 degrees (`CrashWatchSettings.cs`, `sleeperTurnDeg`), but it only works when the list has no place left. The code's comment on the list says "in three directions" (`CrashWatchSleepers.cs`, line 9).
   - I found no decision of the director on this. The chooser script does not look at direction, and the page does not say so.
2. **The new places may also lie closer together.** The chooser asks for 250 m first and then takes 150 m. On seed 33 it is 151 m, and on 10 and 29 it is 182 and 185 m. The game's limit is 150 m, so this is allowed. The page does not give the distance.
3. **The play map of seed 1 shows one way only.** It says "go LEFT", and the page says that he will probably go right. The right side is dry too, but its ice is 8 to 9 cm. The map does not say this, and it does not warn him off that side or allow it.

**Holds up:**
- 0 of 120 places fail the 50 m rule with 8 m from water and 7.2 cm of ice. The longest is 47 m longer.
- Place 1 has open water on its line on seed 1 only. The six steep seeds, the 5 m on seeds 14 and 21, and the four high places are right.
- 41 places have open water on the line, 19 are higher than 20 m, 17 seeds changed, 12 places are new.
- The crash places are the ones of LD-CRASH-PLACE-1 on all 40 seeds. The game skips the lines with `#`, as the page says.
- The page says on its first lines which land it is, and that the list must go in together with the crash places.

**For the Lead:**
- Must the three near sleepers lie in clearly different directions, and by how many degrees? If yes, it fits into LD-SLEEPER-LIST-4, which is already ordered.
- The list changes again in LIST-4 (steep lines, seeds 14 and 21). So this version is right, but not the last one.

**Not proved:** walking these ways in the game, rocks and trees, and whether ice and water look different enough (WATER-LOOK-1). The page says the first two. I did not repeat the sight lines on seed 1.
