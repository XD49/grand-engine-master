**Counted on the new 12 km land with the last crown, peak and dip (a changed copy in my tools, not the game's land), seeds 1 to 50.**

**Newer:** the boss places were built again on 26 Dec, see [LD-REBUILD-1](../ld-rebuild-1/README.md). Places and rail below are the older ones.

# LD-GIANT-6: the summit as the last biome, and eight boss places

Level Designer, 26 Dec 2026. A study in my tools. Nothing was run in Unity and no game code was touched. It builds on [LD-GIANT-5](../ld-giant-5/README.md). The sub-biomes and the rail are on [the biome page](../ld-biome-1/12km/README.md).

**Third version, 26 Dec.** It answers the Checker's send-back and the director's pick of the crown. All 50 seeds were built and counted again.

- The peak and the dip are back, in part 5.
- The first version said "he can walk to all eight". That was true for one spot in each place only. Now most of each whole place must be walkable.
- The first version said the places off the path are 1 km from the walk to the summit. On 35 seeds my rule had left that walk out without saying so. Now it is counted on every seed.
- The second version (44663d243) went out before I had seen the send-back and the crown decision. Do not use it.

**Answer: the summit and all eight boss places are on 50 of 50 seeds, and all the placing rules hold. But the summit is not yet a real last step: bare hands reach it on every seed.**

| Order | Result on 50 seeds |
|---|---|
| The last crown, peak and dip | **Yes** |
| The summit is its own biome, one in the world | **Yes** |
| Two boss places in each tier, no kind twice | **Yes**, on three seeds with softer limits |
| He can walk in 60 % or more of each place, in one piece | **Yes**, on all 400 places |
| The two of one tier are 1.5 km apart or more, middle to middle | **Yes**, 1.52 km at least. Edge to edge 0.97 km at least |
| The ones on the way out: each walk is 1.5 times the last | **Yes** |
| The four off the path are 1 km or more from every walk on the way out and to the summit | **Yes**, 1.11 km at least, from the middle |
| The one off the path is never nearer than its tier's other one | **Yes** |
| No more than two in one sixth of the circle, five sixths used | **Yes.** Five are used on 40 seeds, all six on 10 |

## Weak points first

1. **The cliff band does not close the summit.** Bare hands reach the top on 50 of 50 seeds. Rock over 60° stands in 64 to 99 % of the directions. The rest are gaps. Closing it waits for the director's answer on gear.
2. **The tower is nearer than the last boss.** The walk and climb to it is 3.2 to 4.4 km. Boss place 7 is 5.0 to 6.7 km. So distance does not make the summit last. Only the band or a lock can.
3. **The summit does not look like another place yet.** From the start it is a small cap of the same rock. It needs its own rock, snow or light. That is Art's.
4. **The summit is small:** 4.4 to 8.2 ha, about 285 m across. It is about half of one boss place.
5. **Some places are hard to see from 500 m.** 103 of the 400 show from under a quarter of the sides. 12 show from under a tenth. White Table on seed 41 does not show at all.
6. **White Table is the weakest shape.** A flat top seen from below is only an edge.
7. **Long Spur is the hardest to walk in.** On the middle seed he can walk in 78 % of it. The rest is steep. 43 of the 400 places are under 75 %, and 60 % is the least.
8. **On seven seeds place 1 lies away from the mountain:** 4, 11, 12, 15, 20, 34 and 37. There it is close to home, but not on the way out.
9. **Seeds 6, 23 and 31 needed softer limits,** 15 % lower. Their places show their shape less clearly.
10. **Most of the eight cannot be seen from the start.** On 19 of 20 seeds he sees one or none. The numbers are in part 4.
11. **"On the way out" is only an order of walks,** each 1.5 times the last. It is not one road. See part 2.

## 1. The summit

![The summit from the start](summit_from_start.png)

- **The rule:** all ground inside the foot of the cliff band round the top is the summit. No distance is used.
- It lies outside the four tiers. Its violet is used for nothing else on the map.
- Tier 4 lies all round it on every seed.
- "Dark crown" is gone. That tier 4 sub-biome is now **Black walls**.

| | Least | Middle seed | Most | Seed 1 |
|---|---|---|---|---|
| Area | 4.4 ha | 6.4 ha | 8.2 ha | 6.6 ha |
| Across | 236 m | 285 m | 323 m | 289 m |
| Width of the band, seen from above | 26 m | 32 m | 46 m | 31 m |
| Foot of the band, above the start | 879 m | 896 m | 933 m | 893 m |
| Directions with rock over 60° | 64 % | 89 % | 99 % | 79 % |

The band is about 50 m high. That is the height I count, not a result.

## 2. The eight boss places

![Eight places, seed 1](eight_seed1.png)

The names are working names. The sizes, shares and walk limits are my choices.

| No. | Name | Tier | Kind | The land it sits in | Walk, seed 1 | Walk, 50 seeds | Middle seed | Walkable, worst seed | Walkable, middle seed |
|---|---|---|---|---|---|---|---|---|---|
| 1 | The Cut | 1 | on the way out | a narrow valley between two walls | 1.3 km | 0.8 to 1.4 km | 1.2 km | 61 % | 90 % |
| 2 | Still Lake | 1 | off the path | a wide frozen lake | 5.2 km | 2.4 to 7.6 km | 4.9 km | 97 % | 100 % |
| 3 | Great Step | 2 | on the way out | a ledge: a wall behind, a drop in front | 2.0 km | 1.9 to 2.7 km | 2.2 km | 77 % | 99 % |
| 4 | Lone Hill | 2 | off the path | a hill that stands alone | 2.8 km | 2.1 to 8.3 km | 2.8 km | 89 % | 100 % |
| 5 | Closed Bowl | 3 | on the way out | a round basin, closed on most sides | 3.5 km | 3.2 to 4.2 km | 3.5 km | 61 % | 94 % |
| 6 | Wind Gap | 3 | off the path | a gap between two heights | 3.9 km | 3.5 to 8.0 km | 4.3 km | 74 % | 100 % |
| 7 | White Table | 4 | on the way out | a flat top, high up | 5.7 km | 5.0 to 6.7 km | 5.7 km | 63 % | 94 % |
| 8 | Long Spur | 4 | off the path | a long arm of the mountain | 5.8 km | 5.1 to 8.6 km | 6.7 km | 60 % | 78 % |

- **"Walkable"** is the share of the place he can reach and walk in as one piece, with its middle in it. The limit of 60 % is my choice.
- **He can walk to all eight** on every seed. No climb is needed.
- **Size:** 8 to 16 ha, 380 to 600 m at the longest. Most are 15 ha.
- **Off the path** means the middle of the place is 1 km or more from every walk to places 1, 3, 5 and 7 and to the summit. From the edge of the place it is 0.86 km at least, and under 1 km on 7 of 200 places.
- **Two ways to the summit are counted:** the quickest one, which uses hands, and the walk on foot to the nearest ground below the tower. That ground is 120 to 500 m from the tower.
- **On the way out** means only that each walk is 1.5 times the last. The four do not lie along one road. Place 5 is over 1 km from the walk to the summit on 26 of 50 seeds, and place 7 on 43. Place 3 is over 1 km from the walk to place 5 on 37.
- **Counted twice:** a separate tool with its own path search counted the finished maps again. It found three seeds (15, 34, 50) where place 8 stood too near the walk to the summit. The rule was mended and all 50 were built again.
- **No chance is used.** The same seed always gives the same places.
- **Either answer works** on "all eight, or one in each tier". The four on the way out work alone.
- **One order to know:** Still Lake is a tier 1 place, but it is a longer walk than Closed Bowl on 42 of 50 seeds.

![Six more seeds](eight_six_seeds.png)

## 3. Does each place read as different?

![From 500 m](places_seed1.png)

- **The land kind is measured in metres** from the heights 350 m round the spot. The Cut has walls 46 m or more above it on the weakest seed, Lone Hill stands 50 m or more above its surroundings, and Still Lake has 71 m or more of ice to the nearest shore.
- **From 500 m:** I stood 24 eyes round each spot. A quarter of them or more see its middle, on all 400 spots. The finished place has its own outline, so its count can be lower. That is weak point 5.
- **To my eye on seed 1:** The Cut, Still Lake, Great Step and Closed Bowl read well. Lone Hill and Wind Gap read from some sides. White Table and Long Spur do not read without the colour.

## 4. What he sees near home

Seeds 1 to 20, a clear day, eyes 1.7 m up. "In view" means 2 ha or more of the place's ground shows. The best lookout is the spot within 1 km of the start that shows most of the eight.

| Place | In view from the start | In view from the best lookout | In view from some spot within 1 km |
|---|---|---|---|
| 1 The Cut | 2 of 20 | 19 of 20 | 20 of 20 |
| 2 Still Lake | 0 | 9 | 17 |
| 3 Great Step | 9 | 19 | 19 |
| 4 Lone Hill | 1 | 11 | 15 |
| 5 Closed Bowl | 0 | 5 | 6 |
| 6 Wind Gap | 1 | 3 | 5 |
| 7 White Table | 0 | 5 | 5 |
| 8 Long Spur | 0 | 1 | 1 |
| The summit | **20** | 20 | 20 |

- **From the start he sees one of the eight** on the middle seed, and none on 8 of 20 seeds. He sees two on one seed.
- **From the best lookout he sees three or four** on the middle seeds, two at least. It is a walk of 0.5 to 1.1 km, and 80 to 280 m higher on 19 of 20 seeds.
- **A 30 m stack in the middle of each place** hardly changes the count from the start. It helps Lone Hill most: 5 of 20 instead of 1.
- **This counts land only.** Fog, snow and distance haze are not counted. Smoke is not counted either, and it would rise above the ridges.

## 5. The peak and the dip are back

![The withdrawn top and the top now](crown_back.png)

- **The director chose the last version:** a clear peak with the dip beside it. The part-filled dip (saddle B) is withdrawn, and so is the full fill (A). The top is not to be flattened again.
- **What the fill was meant to mend:** on ten of the first 20 seeds a deep dip cut the ridge beside the top. The block next to it looked like a separate mountain. I filled the dip so that the ridge read as one body. It also took the peak away.
- **So the dip is now on the land by choice.** It is 47 to 153 m deep, 85 m on the middle seed. On 17 of 50 seeds it is 100 m or more.
- **The land is the LD-GIANT-4 land again,** byte for byte on 49 of 50 seeds. Seed 34 differs, because the later start rule moved its start.
- **The start rule of LD-GIANT-5 stays:** he sees 15 % or more of the high pocket's floor from the start, on 50 of 50 seeds. The withdrawn dip had moved the start on seed 5 by about 400 m. It is back now, so its two pictures are from different spots.

## Questions for the director

1. **Answered 26 December: A.** The director said yes to climbing gear for the crown and one band of cliff round it. It is the one exception to the rule that every cliff keeps a barefoot path. The question was: what stops him at the summit? A: a closed cliff band, so he needs climbing gear. B: a lock that opens when bosses are beaten. C: nothing but the cold, he may try at any time.
   **A would be an exception to two of your answers.** You said every cliff keeps at least one path walkable barefoot (25 Dec). You also refused closed cliff lines, because "Cold is the main thing" (24 Dec). I suggested A before without saying so. If you want no exception, it is B or C.
2. **How large should the summit be?** A: as now, about 285 m across. B: about 500 m across, with the band lower on the mountain. I suggest B if the last fight needs room.

Numbers: [eight.json](eight.json) (every place and summit on 50 seeds), [sight.json](sight.json) (what he sees near home, 20 seeds), [dip.json](dip.json) (the dip beside the top). Tools in `tools/level/ld_gen8`: `eight.py`, `landform.py`, `eight_draw.py`, `eight_sight.py`, `eight_check.py`, `biomes12.py`.
