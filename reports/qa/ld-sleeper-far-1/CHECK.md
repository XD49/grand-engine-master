# Check: LD-SLEEPER-FAR-1, sleeper places out to 1,400 m

**PASS WITH NOTES.** The count is right: 1,685 places on 40 seeds, 20 to 63 on each. The page is too mild about how few are easy and how few fit in one day.

Checked at `db69f44b0`: the page, the picture, both data files, the script and the Level Designer's saved check logs. I ran the search again for seed 8, the seed with the fewest places. I did not run Unity.

1. **Hardly any of them are easy.** Weak point 3 says "Not all are easy". By the page's own data 65 of 1,685 are, all within 540 m. Seven seeds have no easy one left: 3, 8, 9, 14, 28, 35 and 36.
2. **The one-day limit starts nearer than 1,000 m.** By the page's own minutes, there and back takes more than the 20 minutes of daylight for 303 of the 453 places at 750 to 1,000 m. It also does for 38 of the 324 at 540 to 750 m. So 682 of the 1,685 fit in a day, before any time for the raid: 8 to 28 per seed, 17 in the middle.
3. **The game does not use this list or its crash places yet.** The play branch `survival/sleeper-1` still has the old list, with the crash at (8, -130) on every seed. On the 32 seeds where the crash moves, this list must go in together with LD-CRASH-PLACE-1. The page does not say so.
4. **"About 1 in 8 has fewer than two dead trees" is 1 in 9** (187 of 1,685, 11%).

**Holds up:**
- Every row of the table, the 11 left out, the 24 that the game moves, and the 28 seeds where the land ends early.
- No two places on a seed are nearer than 150 m, the first three included. None is outside the land. The two data files agree.
- All 1,685 stand as passed in the saved check logs. The limits I looked at (150 m apart, 20 degrees, 25 m from water, moved up to 20 m) are the same in the play branch.
- My run of seed 8 gave the same 20 places.
- The first line names the land, and the weak points come first.
- It fits the director's words: many sleepers, never at the same place, not easy to find. The page leaves "how many and how often" open, as it is.

**Not proved:** the places in the game itself, the walking minutes, ice crossings, rocks, and machines that walk 1 km. The page says so.

**Second look (24 December, 9e4ec0d41):** all four notes are on the page, and the numbers are right. Beyond 1,000 m none fits in one day, as the page now says. Nothing is left open from this check.
