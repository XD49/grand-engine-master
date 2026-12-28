# LD-SOUND-LAND-1: does the land drain, does it fit its grid, and is it the same on every machine

**Counted on the new 12 km land in the Level Designer's tools, seeds 1 to 50, after the 900 m rebuild. It is not the game's land, and nothing here is in the game.**

Three weak points I had named myself. All three turned out to be real faults, and two are worse than I had written.

## Mended on 26 December: a and b are clean, c is not touched

The Lead said yes to the outlet, home's hollows and the larger grid. All 50 lands were built again and both tests ran again.

| Test | Before | After, 50 seeds |
|---|---|---|
| A river ends in a dry hole | 22 seeds, a trace on 2 more | **0** |
| A dry hollow near home | 19 seeds | **0** |
| Coast cut straight by the grid | 2.9 to 6.6 km on every seed | **0 m on every seed** |
| Land to the grid's end, at the nearest | 20 m | **196 m** (seed 41) |
| A daughter's levelled square makes a hollow | 2 of 400 | **17 of 1200, left as it is.** The worst is 1.9 m deep on 384 m², seed 37, third Closed Bowl |

**What is left:**

- **The land is still not the same on every machine.** Part c is as it was. The mended code was not run on Mono.
- **The land inland changed more than I said.** On eight seeds I compared, 7 to 13 % of the old square moved by over 1 m. On seed 9 it was 24 %, by up to 299 m. That is a different hill, not a small difference.
- **The larger grid did that, not the river mend.** The mend moved over 1 m on 2 % of the ground at most. The old grid cut the coast off in a straight line. Without that cut the coast is longer, and the hills and rivers behind it grow differently. I kept the old cut on the larger grid for four seeds, and got the old land back to the metre.
- **Home moved on 8 seeds** because of it: 6 (263 m), 16 (400), 29 (585), 33 (354), 40 (1517), 43 (212), 46 (211) and 49 (453).
- The massif's peak did not move. The larger grid adds 10 to 39 ha of coast that was cut off before.
- A daughter's levelled ground no longer lies in a river's bed. What that costs is line 30 on [the rules page](../foundry-rules-1/README.md).
- The new maps have 24 daughters: [LD-DAUGHTERS-24](../ld-daughters-24/README.md).

**Everything below is the study from before the mends.** The Checker's five notes are worked in.

## Weak points first, before the mends

1. **On 22 of 50 seeds a river ends in a dry hole.** The worst is 32 m deep, the largest 118 ha. On two seeds a daughter stands in one.
2. **On 19 of 50 seeds the ground near home has a dry hollow.** The worst is 9.5 m deep and starts 93 m from home.
3. **The grid cuts the coast straight on every seed.** It is 2.9 to 6.6 km of coast a land. I had written only "close: 20 m at the nearest".
4. **The same seed gives another land in Unity's Mono than in .NET.** I ran it on one PC. Seed 1 differs by up to 7.5 m.
5. **I said the drain test passed when the lands were made, and it could not have failed here.** It counts the hole as the way out. The new test does not.
6. **I did not test the cause of the difference in c.** That missing casts do it is worked out, not run.

## a. The drain test

I filled each finished land with water that may leave anywhere at its edge. A hollow counts when it is 0.4 m deep or more and the generator has no lake there. 0.4 m is the game's own least lake depth.

| Cause | Seeds | Worst | What to do (not done) |
|---|---|---|---|
| The river mouth has a plug | 22, and a trace on 2 more | 32.1 m deep, seed 44. 118 ha, seed 17 | Put the outlet on the flat outside the coast |
| Home's circle was made level | 19 | 9.5 m deep, seed 9. 1.6 ha, seed 18 | Fill what the levelling closes |
| A daughter's square was made level | 2 of 400 daughters | 1.2 m deep, 0.1 ha, seed 4, Great Step | Nothing, or fill it too |
| The cut flat steps, Lone Hill and Wind Gap | 0 of 100 | None | Nothing |
| Anything else | 0 | None | Nothing |

### The plug

![Seed 44](mouth_seed44.png)

Each land has one outlet cell, where the water is allowed to vanish. On 25 seeds that cell sits on the land, a little short of the coast. The ice then digs the valley below the plain, and the water still leaves through the cell.

- 21 holes are 24 to 32 m deep and 58 to 118 ha. Seed 15 has a small one, 8 m and 13 ha. Seeds 14 and 23 have a trace. Seed 34 has the cell on the land and no hole.
- **The sizes include lakes that were there already.** Dry ground is 102 of 118 ha on seed 17, 39 of 110 on seed 39 and 28 of 66 on seed 48.
- The nearest to home is 3661 m.
- **Still Lake's daughter stands in the hole on seeds 3 and 7.** Full, the water would be 24 m and 7 m over her ground.
- The rail runs through the hole on seeds 3, 7 and 10. The masts do on 3 and 7.

![Seed 3](mouth_seed3.png)

**The mend and its cost.** With the outlet on the flat, the hole becomes a frozen lake of the same size. The other river mouth of each land already looks like that. Two daughters have to move, and the rail and masts with them. The rivers may cut a little differently, so all 50 lands must be built again.

**The game's own land does not have this fault by its layout.** Its outlet is on the edge of the grid. I read that in the code, I did not run this test on it.

### Home

![Seed 9](home_seed9.png)

Home's circle is raised or lowered to one height and blended out over 90 m. Where a small valley comes down to it, the raised ground closes the valley. All 19 seeds were levelled ones.

- The hollows start 75 to 136 m from home.
- 18 of the 19 are over 1 m deep, 13 are over 2 m.
- **The mend:** after the levelling, fill each new hollow to where it spills. That takes 44,000 m³ at most, on seed 18. It lifts the ground by 9.5 m at most.

### Rivers through a daughter's square

This is not a hollow, but the count showed it. **On 113 of 400 squares a river of the game's size comes within the 49 m I levelled.** That means 25 ha or more drains through. The Cut has 42 of them, Still Lake 37, Closed Bowl 21, Great Step 9, White Table 2, Long Spur 2. The river is frozen, but it is still a stream bed through her floor. My placement rule knows lakes and does not know rivers. I counted cells of 9.8 m. On 88 of the 113 the river comes within one cell of the middle (29 m), on 41 it is in the middle cell.

**Not counted:** whether the mother's wall holds water back. It stands across a valley.

## b. The edge of the grid

![Seed 50](edge_seed50.png)

**All 50 seeds are cut.** The coast wanders up to 216 m past the end of the grid (seed 41). One line in my land code then cuts it 2 cells before the end. It would pass 187 of the 200 sides.

| | Least | Middle | Most |
|---|---|---|---|
| Coast cut straight | 2.9 km, seed 25 | 4.2 km | 6.6 km, seed 50 |
| Whole coast | 34.4 km | 34.8 km | 35.2 km |

**What is there:** Storm coast, almost only. The cut coast is flat ground at most 0.6 m up, and he can walk to nearly all of it. No home, place, daughter or summit is near. The nearest daughter is 392 m from the grid's end, the nearest rail 216 m, the nearest place 392 m.

**Why it matters:** the director wants deep snow and a blizzard ring round the land. Along the cut there are 20 m for it.

| Way to keep a margin | For 100 m | For 200 m | What it does |
|---|---|---|---|
| **1. The smallest: one number.** The cut comes 100 or 200 m before the end | Loses 55 ha (0.5 %) | Loses 155 ha (1.4 %) | **The straight coast grows** to 7.8 or 11.8 km. No daughter, rail or place is touched |
| **2. A larger grid.** Same cells, same land | 1288 cells, 12.63 km, 11 % more to compute | 1308 cells, 12.82 km, 14 % more | **No straight coast at all.** Loses nothing |
| **3. A smaller land.** The radius shrinks | Loses about 11 km² (10 %) | Loses about 14 km² (13 %) | No straight coast. All places come nearer each other |

Numbers for way 1 are the middle of 50 seeds. Way 2 is worked out from the furthest coast of the 50. It also shifts the noise, so the seeds give new lands unless the code counts from the land's middle. Way 3 is a rough sum: the coast's length times the shrink.

**My pick is way 2.** Way 1 is the smallest rule, but it makes the ugly part longer. The land stays 12 km, only the empty snow round it grows. I do not know how wide the blizzard ring should be, so 200 m is a guess.

## c. The same land on every machine

The full part is in [the build spec, section 8](../ld-handover-1/README.md). In short, all on one PC:

| Code | .NET against Unity's Mono |
|---|---|
| The game's own land, seeds 1 to 5 | **The same,** every one |
| My 12 km land, seeds 1 to 3 | **Different,** every one |
| My 12 km land with the sine, cosine, arctangent and exponent taken out | Still different, by exactly as much |

So the game's rule works. **I think my break is one thing: float steps that are not cast back to `float` one by one.** That is worked out, not tested: no run added the casts. I also ran Mono with `-O=float32` on seeds 1 to 3. It gave the same bytes as without, which neither proves nor rules out the casts. The other calls are still not safe between makes of PC, but they did no harm here.

| Seed | Cells that differ, of 1.5 million | Most | Cells over 1 m apart |
|---|---|---|---|
| 1 | 931,442 | 7.5 m | 952 |
| 2 | 598,903 | 6.5 m | 224 |
| 3 | 664,062 | 1.5 m | 13 |

Home and the massif stayed at the same spot on all three. **Not tested:** two PCs, a built game (IL2CPP), and the placement, which is Python only.

## For the card

**The card's map is now [the new seed 1](../ld-daughters-24/map_seed1.png).** The old one, [map_seed1.png](map_seed1.png), is seed 1 of the 900 m rebuild. It did not change from the last rebuild. **Seed 1 has a plug too.** Its river mouth on the right of the map is drawn as a dry valley and would become a lake. No daughter, rail or mast is in it. The map's last line names "the next picture", which is not on this page.

## Questions for the Lead (all three answered on 26 December: yes, way 2 with 200 m, and only the levelled 40 m)

1. May I mend the outlet and home's hollows at the next rebuild? Both are faults, not placement rules.
2. Way 1, 2 or 3 for the margin, and how wide?
3. Should a daughter's square keep off rivers? It would move many: The Cut has a river on 42 of 50 seeds.

## How it was made

`drain50.py` (a), `edge50.py` (b), `two_runtimes.sh` (c) and `sound_draw.py` (pictures), in tools/level/ld_gen8. All counts are in [numbers.json](numbers.json). [uncut_coast.txt](uncut_coast.txt) has, for each seed, how many cells the coast would pass each side of the grid.
