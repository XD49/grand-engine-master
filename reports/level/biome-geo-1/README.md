**Counted on the new 12 km land in the Level Designer's tools, seeds 1, 2, 4 and 19. It is not the game's land, and nothing here is in the game.**

# BIOME-GEO-1: what if the land itself decides the biomes?

Level Designer, 30 Dec 2026. The kept version, [LD-BIOME-1](../ld-biome-1/12km/README.md), is unchanged. We can go back to it at any time.

**Answer: it works, and the map is easier to read than the kept one.** The river lies in the valley. The forest lies on the side that is sheltered from the wind. The snowfield lies on the open side. The cliffs lie round the mountain.

**Weak points first**

1. **The forest hangs on one wind direction, and that direction is my pick.** If the wind turns right round, only 24 % of the forest stays where it is on seed 1.
2. **The start must move.** Today's start stands on the river flats on all four seeds. The new one is 582 m to 2.5 km away.
3. **The tiers and the daughters are still measured from today's start.** Both must be made again if the start moves.
4. **Seed 1 cannot hold the 14 / 6 / 2 / 2 split.** Its maps show 15 / 5 / 2 / 2.
5. **The forest is not gentle ground.** Half of it is steeper than 26°. This land is steep almost everywhere.
6. **Two biomes are long rings that look the same all the way.** They are Storm coast and Cliffs and scree.
7. **The hill country is a patchwork of small strips.** It looks like noise in places.

**The five maps of seed 1**, same view as the old map:

- A: the kept version, drawn again because the land is newer. The eight boss places are the older ones.
- B: the biomes from the land.
- C: B with the tier borders as black lines.
- D: B with the mother and the 24 daughters.
- D, second map: A with the same daughters.

The pictures are not in git. They lie in this folder on the home PC.

## 1. The rules

Each spot is judged by facts of the land only. No chance is used. The first rule that fits wins.

| Order | Biome | Rule |
|---|---|---|
| 1 | Storm coast | Within 450 m of the edge of the land |
| 2 | Cliffs and scree | 36° or steeper, as a mean over 100 m |
| 3 | Frozen river and lake flats | Low, within 260 m of ice, 17° or less |
| 4 | Drift hollows | 30 m or more under the land round it, and well sheltered (17° or more) |
| 5 | Bare ridges | 22 m or more over the land round it, and open to the wind (under 8°) |
| 6 | Dead tree forest | Low and sheltered (8° or more) |
| 7 | Open snowfield | Low and open to the wind |
| 8 | Sheltered high slopes, Open high slopes | 95 to 286 m above home, split by the same shelter rule |
| 9 | Crown basins, Crown shelves | 286 m or more above home, split by the same shelter rule |

- **Low** means under 95 m above today's home. 95 m and 286 m are the height steps of tiers 2 and 4.
- **Shelter** is how high the land stands up towards the wind, within 600 m. It is an angle seen from the spot.
- **The land round it** is the mean height 1 km round.
- **Snow depth is not in this land.** Drift hollows are where wind-blown snow should gather. It is not a snow count.
- **Drift hollows also cover narrow valley floors with no ice beside them.** On the back of the massif that makes one long strip.
- **"Gentle" could not be kept as a rule for the forest and the snowfield.** Only the cliffs are cut out.
- Borders are smoothed over about 60 m. Patches under 5 ha join their neighbour.
- All these numbers are my choices. The names of the high ground are only landforms, with no content.

## 2. Each biome on seed 1

Tier 1 is 50 % of the land on seed 1.

| Biome | Land | Share of the land | Share of tier 1 | Patches | Largest | Common patch, across | Longest straight line in it | Middle slope |
|---|---|---|---|---|---|---|---|---|
| Dead tree forest | 14.2 km² | 12 % | 24 % | 26 | 382 ha | 1.3 km | 2.8 km | 26° |
| Frozen river and lake flats | 6.9 km² | 6 % | 12 % | 16 | 134 ha | 1.0 km | 1.9 km | 3° |
| Open snowfield | 7.9 km² | 7 % | 14 % | 19 | 235 ha | 1.6 km | 3.4 km | 23° |
| Bare ridges | 12.9 km² | 12 % | 3 % | 66 | 82 ha | 0.6 km | 1.7 km | 30° |
| Cliffs and scree | 17.3 km² | 15 % | 8 % | 45 | 1024 ha | 3.6 km | 3.7 km | 44° |
| Drift hollows | 7.1 km² | 6 % | 8 % | 38 | 130 ha | 0.5 km | 2.4 km | 20° |
| Storm coast | 17.2 km² | 15 % | 29 % | 1 | 1719 ha | 4.7 km | 5.1 km | 16° |
| Sheltered high slopes | 15.3 km² | 14 % | 2 % | 31 | 625 ha | 1.3 km | 2.5 km | 34° |
| Open high slopes | 3.3 km² | 3 % | 0 % | 17 | 105 ha | 0.7 km | 2.3 km | 26° |
| Crown basins | 6.5 km² | 6 % | 0 % | 12 | 466 ha | 2.4 km | 2.6 km | 15° |
| Crown shelves | 4.1 km² | 4 % | 0 % | 8 | 108 ha | 1.1 km | 1.9 km | 6° |

"Common patch" means half of that ground lies in patches this big or bigger.

**Share of tier 1 on the four seeds**

| Biome | Seed 1 | Seed 2 | Seed 4 | Seed 19 |
|---|---|---|---|---|
| Dead tree forest | 24 % | 19 % | 19 % | 21 % |
| Frozen river and lake flats | 12 % | 13 % | 11 % | 10 % |
| Open snowfield | 14 % | 15 % | 16 % | 16 % |
| Bare ridges | 3 % | 4 % | 4 % | 4 % |
| Cliffs and scree | 8 % | 4 % | 4 % | 8 % |
| Drift hollows | 8 % | 10 % | 10 % | 9 % |
| Storm coast | 29 % | 31 % | 32 % | 28 % |

The rest of tier 1 is high ground close to the start.

## 3. The start

It goes in the largest forest patch that has a deep, gentle, walkable spot within 2 km of the middle of the land. 2 km is my pick.

| Seed | Moves, straight | On foot from today's start | Its forest patch | From the middle of the land | To the nearest ice | Slope |
|---|---|---|---|---|---|---|
| 1 | 582 m | 614 m | 197 ha | 1148 m | 687 m | 13° |
| 2 | 1771 m | 1816 m | 350 ha | 1996 m | 536 m | 12° |
| 4 | 2534 m | 2590 m | 325 ha | 1974 m | 1130 m | 14° |
| 19 | 1325 m | 1368 m | 183 ha | 1177 m | 735 m | 15° |

- On seed 1 a larger forest patch, 382 ha, lies farther out. Its deep spot is 2.4 km from the middle.
- On seed 1 no daughter is nearer than 1092 m to the new start. The 900 m rule holds there.

## 4. The daughters in map D, seed 1

**The split:** I tried 14 / 6 / 2 / 2 on seed 1 at 35°. No placement exists, even when the walking rules are given up. 15 / 5 / 2 / 2 keeps every rule, also the order of the bosses. So 15 of 24 are in tier 1.

The other seeds hold 14 / 6 / 2 / 2. That was counted before, on seeds 2 to 50.

| Daughter | Tier | On foot from today's start | Biome under B | That biome within 250 m of her | Sub-biome under A |
|---|---|---|---|---|---|
| 1 The Cut, the first | 1 | 1.1 km | Drift hollows | 44 % | Open slopes |
| 1 The Cut | 1 | 2.6 km | Drift hollows | 56 % | Valley floor |
| 1 The Cut | 1 | 2.7 km | Dead tree forest | 56 % | Open slopes |
| 1 The Cut | 1 | 5.8 km | Dead tree forest | 30 % | Far valleys |
| 1 The Cut | 1 | 5.9 km | Drift hollows | 68 % | Far valleys |
| 1 The Cut | 1 | 6.0 km | Dead tree forest | 13 % | Far hills |
| 1 The Cut | 1 | 6.7 km | Drift hollows | 50 % | Far hills |
| 1 The Cut | 1 | 7.4 km | Drift hollows | 68 % | Far hills |
| 2 Still Lake, the first | 1 | 2.2 km | Open snowfield | 54 % | Open slopes |
| 2 Still Lake | 1 | 2.8 km | Frozen river and lake flats | 84 % | Open slopes |
| 2 Still Lake | 1 | 3.9 km | Frozen river and lake flats | 53 % | Open slopes |
| 2 Still Lake | 1 | 4.4 km | Frozen river and lake flats | 81 % | Open slopes |
| 2 Still Lake | 1 | 6.0 km | Storm coast | 62 % | Storm coast |
| 2 Still Lake | 1 | 6.1 km | Storm coast | 65 % | Storm coast |
| 2 Still Lake | 1 | 6.5 km | Storm coast | 82 % | Storm coast |
| 3 Great Step, the first | 2 | 2.3 km | Bare ridges | 47 % | Broken foot |
| 3 Great Step | 2 | 3.0 km | Crown shelves | 93 % | Mountain foot |
| 3 Great Step | 2 | 5.1 km | Storm coast | 65 % | Upper valleys |
| 3 Great Step | 2 | 5.1 km | Storm coast | 52 % | Upper valleys |
| 4 Lone Hill, the first | 2 | 2.2 km | Bare ridges | 68 % | High ridges |
| 5 Closed Bowl, the first | 3 | 3.5 km | Crown shelves | 67 % | High walls |
| 6 Wind Gap, the first | 3 | 4.1 km | Sheltered high slopes | 72 % | High basins |
| 7 White Table, the first | 4 | 5.8 km | Bare ridges | 56 % | Black walls |
| 8 Long Spur, the first | 4 | 7.3 km | Crown shelves | 58 % | High shelves |

- **The daughters do not pick a biome.** They pick a landform. Under B the two often agree: 3 of the 7 Still Lakes stand on the river flats, and 5 of the 8 Cuts in drift hollows.
- **4 of 24 have less than half of the ground round them in their own biome.** They stand on a border.
- **No daughter stands in Cliffs and scree, Open high slopes or Crown basins.**
- **3 daughters are in the forest.** None of them is the first of her type.

## 5. The minimum per biome

The minimum is 1 km² and one patch as big as a circle 600 m across.

- **It never had to step in on these four seeds.** Every biome passes by itself.
- **How it would work:** the rule of the short biome is eased in small steps until it has enough.
- **I tested it once on seed 1 with a far higher minimum, 6 km².** It lifted Open high slopes from 3.3 to 6.3 km². It could not lift the two crown biomes to 6 km² each, because the crown holds only about 10 km² of such ground.
- So it can fail if the ground is not there. Then the land must be thrown away.

## 6. Where it looks like noise, and where it repeats

- **Noise:** the hill country across the valley from the massif. Bare ridges, drift hollows and high slopes change every few hundred metres there.
- **How much of the land is close to a border:** 71 % lies within 100 m of one. On map A it is 81 %. So B is calmer than A, but still busy.
- **Repeats:** Storm coast is one ring of 17 km². You can walk 5.1 km straight in it.
- **Repeats:** one cliff belt goes round most of the massif, 10 km² in one piece.
- **Repeats:** the open snowfield along the river is 3.4 km long in a straight line.
- **The massif can hide the wind rule.** On seeds 2, 4 and 19 the forest lies at the foot of the massif. On seed 1 it lies across the valley, away from the massif.

## 7. What was not counted

- **Seeds other than 1, 2, 4 and 19.** A full count would say how often the minimum steps in, how far the start moves at worst, and whether any land has no forest near the middle.
- Tiers, daughters, rail and the front from the new start.
- Whether the new start keeps the other rules of today's start: the crash site, the view and the first walks.
- The walk through the biomes: how often he changes biome on a real trip.
- The game's own land.

Files: `numbers.json`, `daughters_seed1.json`. Tools: `tools/level/ld_gen8/geo.py` (the rule) and `geo_draw.py` (the maps and counts).
