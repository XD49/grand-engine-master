# Check: LD-SLEEPER-GAME-2, with the places that are left

**PASS WITH NOTES.** The new part is right in every number I counted. My four earlier notes are not answered.

Checked at `be1b9d1ad`: the page, `more_places.json`, `sleepers_game_land_40.json` and the changed script. I did not run the land.

1. **The ice on the way is still not on the page.** 50 of the 89 easy places have ice on the way, up to 113 m. Walking on ice is not tested in the game (Coder 3, step 2, gap 10).
2. **Three of the "good seeds" still have ice on the way to place 1:** 7 (25 m), 18 (35 m) and 24 (31 m). The page does not say so.
3. **"Easy" still means two things.** The game's own rule allows no ice and 15 degrees at most (`CrashWatchSleepers.cs:151`). The page allows ice and 20 degrees.
4. **Seed 11 still fits the words for a good seed,** and the page does not say why it is left out.
5. **`more_places.json` has no ice number at all.** So notes 1 and 3 cannot be answered for the extra 265 places.

**Holds up:**
- 4 to 15 places on each seed, 10 in the middle. Seed 9 has four; seeds 6, 36 and 39 have five.
- All extra places lie 300 to 540 m out. No two places on a seed are nearer than 150 m.
- 87 of the 265 extra places are easy. On 11 seeds none is.
- The three new places on seed 1 lie 385, 375 and 443 m out, and none is easy.
- The rule works from the land and a list of used places. It serves no hand-made plan.
- The page says that the extra places have not been through the game's check, and that nothing beyond 540 m is counted.

**Not proved:** the extra places in the game, and all seeds after 3.

---

## Older check

### Check: LD-SLEEPER-GAME-2, sleeper places for seeds 1 to 40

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
