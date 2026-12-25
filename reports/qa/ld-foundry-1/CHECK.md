# Check: LD-FOUNDRY-1, the foundry on the map

**PASS WITH NOTES.** The numbers match the maps, but part 6 misses some picks and the page leaves out a weak point at Still Lake.

Checked at `42717f754`, against `reports/lead/WORLD-RULES-1.md`. This covers the study only, not the rebuild on the Lead's picks (park add 314).

## Findings

1. **Still Lake has the third ground problem, and the page does not say so.**
   - On seeds 32 and 48 there is no dry ground there that he can reach on foot. The script then puts the daughter on the middle of the boss place (`foundry.py`, `works`, last line).
   - Only 12 of 50 seeds have a dry middle with a square of 80 m at least 90 % inside the place.
   - On 36 other seeds the counted square reaches further over the edge of the place or over the ice. The 9.6 m and "21 seeds" in part 4 include those squares.
2. **`numbers.json` holds what part 6 says was left out.** Every daughter has a `makes` (barrels, cores, plate and so on) and a `state` (sleeps or runs, split at 4 km on foot). WORLD-RULES-1 lists both under "Not decided (do not build on these)". Take them out, or mark them as picks.
3. **Part 6 does not name these picks:**
   - the rail keeps about 250 m from home;
   - a daughter stands on the flattest square, up to 250 m from the middle of her boss place on the five seeds;
   - the rail and the masts all start at the mother's gate.
4. **"About 28 % of the track stands on pylons and 20 % runs in a cut" is not a share of the track.** It is the plain mean of 40 lines, short and long alike. By length it is 21 % and 15 %. Both ways count shared track more than once.
5. **"Trench 1, 250 m" is measured along the valley.** The page says so. In a straight line the nearest piece is 167 to 210 m from home.

## Holds up

- My own count of the flattest 80 m square on 50 seeds gives the same result for the seven other places. Lone Hill is never under 15.1 m, Wind Gap never under 8.1 m, and neither has a seed at 8 m or less.
- 21 of 50 seeds have a daughter within 600 m of the gate: Great Step on 18, The Cut on 4. The nearest is 214 m, in a straight line.
- The wall: 358 m on the middle seed, 80 m at the shortest, under 250 m on 9 seeds, 35 m high on one seed (11).
- The rail table matches the stored runs at 8, 15 and 25 m: 34, 38 and 40 lines arrive. 22 of the 40 are steeper than 10 %, and 9 of those are in the 25 % class.
- The rail is never nearer to home than 239 m on the five seeds.
- With the wall in place, the stored runs lose none of tiers 3 and 4 on foot, on all five seeds.
- No standing tree is counted in the kill ground or the trenches.
- The front table, the eight remains and their distances match `numbers.json`.
- All three pictures were opened. They say they are not from the game. No ring, no written word in the world and no lighthouse beam is shown.
- The first line says the land is the new 12 km land, not the game's.
- All eight boss places holding a daughter is marked as open. The questions in part 7 are asked as questions.

## Not checked

- I did not search the rail or the mast lines again with a method of my own. I compared the page with the Level Designer's stored runs.
- The share of the wall seen from home and the way round the wall are read from those runs, not recounted.
- I did not run `foundry.py` again from the start.

## For the Lead

- The rebuild needs a ground rule for Still Lake as well, not only for Lone Hill and Wind Gap.
