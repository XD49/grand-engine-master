# Check: LD-SLEEPER-GAME-2, sleeper places for seeds 1 to 40

**PASS WITH NOTES.** The table, the text file and the json agree in all 120 places. The first line says which land it is.

Checked at `40b23fdab`: the page, both data files and the script. I did not run the land again.

1. **The ice on the way is not on the page.** 50 of the 89 easy places have ice on the way, up to 113 m (seed 14, place 2). 17 have more than 33 m, the longest crossing in seeds 1 to 3. No crossing has been tried in the game. The number is in both files, but not in the table or the weak points.
2. **Three of the six "good seeds" have ice on the way to place 1:** 7 (25 m), 18 (35 m) and 24 (31 m). 13, 29 and 33 have none.
3. **"Easy" means two things.** The page allows ice. The game's own rule for places calls a way easy only with no ice and 15 degrees at most (`CrashWatchSleepers.cs:151`). The game takes the easy places first, so the word matters.
4. **Seed 11 also fits the words for a good seed:** 6 trees within 60 m, 10 within 100 m, 4.2 minutes, flat land. It is not in the list, and the page does not say why. Its way has 20 degrees and 46 m of ice.

**Holds up:**
- Seeds 1 to 3 are the same lines as LD-RAID-GROUND-1.
- No easy place on 6, 8, 12, 20 and 35. One on 10 and 19.
- The crash stands in open water on 12 and 20, on ice on 3, 14 and 19, and on more than 20 degrees on the eight seeds named.
- Sleepers stand at least 153 m apart. The farthest lie 532 m out.
- Nothing here is a plan for him: the places follow from the land, with no marker.

**For the Lead:** the crash on water or on a steep slope in ten seeds is a fault of the start, not of this list. Who takes it?

**Not proved:** the game on seeds 4 to 40, and the rocks. The page says both.
