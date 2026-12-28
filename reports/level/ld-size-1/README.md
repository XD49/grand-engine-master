**Counted on a changed copy of the round land (not in the game), seed 1, at 8, 12 and 16 km. The Valheim part is measured on three Valheim worlds.**

# LD-SIZE-1: how big are Valheim's biomes, and how big should our world be?

Level Designer, 25 Dec 2026. A study in my tools. Nothing was run in Unity and no game code was touched.

**Answer on biomes:** a common Valheim biome patch is about 400 to 600 m across. The largest are 1.0 to 1.5 km across.

**Answer on the world:** the whole Valheim map is far bigger than ours. But its five main biomes together cover only about 64 km² of land. Our 8 km land has 50 km², and 12 km has 113 km².

**My advice:** aim for Valheim's area, not Valheim's crossing time. 12 km is the size I would look at next. The director has since decided on 12 km.

## Weak points first

1. **Above 8 km the start rules often fail.** I asked for a start with all rules on seeds 1 to 5. At 8 km all five seeds have one. At 12 km only seeds 1 and 5 do. At 16 km only seeds 4 and 5 do. A bigger world needs work on the start search first.
2. **At 16 km I had to switch off a rule on seed 1.** The rule says the start must see the top of the mountain. In the 16 km picture a near hill hides it.
3. **The ground near the start is not the same land.** On seed 1 the start moves about 430 m from 8 to 12 km. Laid start on start, the heights differ by 48 m on average within 1.5 km, and by 81 m from 1.5 to 3 km. Only the mix of low and high ground is alike. The Checker measured this.
4. **Only seed 1 is counted at 12 and 16 km.** Other seeds will differ.
5. **The counts use a 9.8 m grid.** Walking times on it are rough.
6. **Valheim's running speed of 7 m/s is the number I was given.** I did not measure it.

## 1. Valheim's biomes

Three worlds, seeds HHcLC5acQt, abcdefghij and KpQ7r2LmX9, game version 1.0.32.

| Biome | Share of the land | Middle patch | Patch you usually stand in | Largest patch |
|---|---|---|---|---|
| Meadows | 3 to 4 % | 0.11 km², about 370 m across | 0.31 km², about 630 m | 1.66 km², about 1450 m |
| Black Forest | 12 to 13 % | 0.14 km², about 420 m | 0.27 km², about 590 m | 1.86 km², about 1540 m |
| Swamp | 5 to 6 % | 0.14 km², about 420 m | 0.28 km², about 600 m | 0.94 km², about 1090 m |
| Mountain | 7 to 8 % | 0.11 km², about 370 m | 0.25 km², about 560 m | 0.72 km², about 960 m |
| Plains | 12 to 15 % | 0.18 km², about 480 m | 0.38 km², about 700 m | 1.28 km², about 1280 m |

- **"Middle patch"** is the middle one in a list sorted by size.
- **"Patch you usually stand in"** counts big patches more, because the player spends more time in them. Half of the biome's ground lies in patches this big or bigger.
- **"About X m across"** is the width of a circle with the same area.
- **The smallest patch has no honest number.** Each world has many specks. I left out everything under 0.05 km² (250 m across), and that limit is my choice.
- **That limit sets the "middle patch" column.** With patches down to 0.01 km² the middle one is only 280 to 360 m across. The other column holds: with every speck counted it is 540 to 690 m. So trust the 600 m, not the 400 m.
- **There are many patches.** One world has 23 to 27 of Meadows, 35 to 42 of Swamp and 84 to 91 of Black Forest.
- **The rest of the land,** about 58 %, is Mistlands and the far north and south.
- **All land in one Valheim world is about 151 km².** The map is 21 km across, and more than half of it is water.

**How exact is it?** I counted pixels by colour in a public map viewer, valheim-map.world. One pixel is about 11 m. About 9 % of the pixels are blurred borders, and I gave each one to the nearest biome. How far that moves a patch's area I did not measure. My guess is up to about 8 %, and more for small ones. Water splits patches, as it does in the game.

## 2. The target for our sub-biomes

Valheim's player runs 7 m/s. Ours walks 2.6 m/s at best, and the Checker found that the game's walking speed is really 2.18 m/s.

| | Same area as Valheim | Same time to cross |
|---|---|---|
| Middle patch | 420 m across | 160 m across (130 m at 2.18 m/s) |
| Patch you usually stand in | 620 m across, 0.30 km² | 230 m across, 0.04 km² (190 m at 2.18 m/s) |
| Time to cross the 620 m or 230 m patch on foot | 4 minutes | 1.5 minutes |
| The same at 10 m/s, in a vehicle | 1 minute | 23 seconds |

**I argue against "same time to cross".** Three reasons:

- 230 m is small on our land. The large basin alone is wider than that, and tier 1 would hold more than 600 such patches.
- He will have vehicles and trains. At 10 m/s a 230 m biome is gone in 23 seconds.
- An outpost with a rail home needs a place worth the trip.

**My target:** 600 m across as the common size, up to about 1.5 km for the big ones. This is my judgement, not a measurement.

## 3. Our land at three sizes

![Three sizes at one scale](three_sizes.png)

| | 8 km | 12 km | 16 km |
|---|---|---|---|
| Land | 50 km² | 113 km² | 201 km² |
| Tier 1 | 25.7 km² | 43.6 km² | 63.7 km² |
| Tier 2 | 12.8 km² | 33.5 km² | 60.1 km² |
| Tier 3 | 7.8 km² | 22.6 km² | 45.2 km² |
| Tier 4 | 3.9 km² | 12.8 km² | 31.7 km² |
| Straight across on foot, 2.6 m/s | 51 min | 77 min | 102 min |
| The same at 2.18 m/s | 61 min | 92 min | 122 min |
| At 10 m/s | 13 min | 20 min | 27 min |
| At 20 m/s | 7 min | 10 min | 13 min |
| Room for 0.30 km² patches, tiers 1 / 2 / 3 / 4 | 86 / 43 / 26 / 13 | 145 / 112 / 75 / 43 | 212 / 200 / 151 / 106 |

- **The tiers hang on steps that are not decided:** 1.5, 3 and 4.5 km on foot, and 95, 191 and 286 m up. I did not stretch them with the land. If the distance steps grow 1.5 times at 12 km, tier 4 is 2.5 % of the land, not 11.4 %. Then it has room for about 9 patches, not 43.
- The crossing times are straight lines. Real ways round hills are longer.
- "Room for patches" is only area divided by 0.30 km². Real patches have odd shapes and will not all fit.
- **The added land goes mostly to tiers 2, 3 and 4.** Tier 1 falls from 51 % of the land to 39 % and then 32 %.

**How I made the bigger ones:** the giant stays 1.7 km from the middle. Its front, its crown and all heights stay. Only its back and its far wings grow, 1.5 times at 12 km and 2 times at 16 km. The rest is new land on the outside.

![The mountain from the start](three_skylines.png)

## 4. What gets worse with size

| | 8 km | 12 km | 16 km |
|---|---|---|---|
| Seeds with a start that passes all rules, of 5 | 5 | 2 | 2 |
| Time to make one land in my tool, many at once | 8 to 9 s | 18 to 21 s | 34 to 41 s |
| Nearest storm ring from the start | 1.8 km | 3.4 km | 5.3 km |
| Storm ring, mean of all directions | 3.8 km | 5.8 km | 7.8 km |
| Longest walk from the start | 7.0 km | 9.6 km | 12.3 km |

- **Empty ground:** 16 km has four times the land of 8 km. It needs four times the places, or it will feel four times as empty.
- **The storm ring matters less.** At 16 km the nearest edge is 34 minutes away on foot, against 12 minutes at 8 km.
- **The mountain no longer rules the far side.** On seed 1 its top can be seen from 38 % of the land at 8 km, 29 % at 12 km and 23 % at 16 km. The light of a tower 60 m high would reach 43 %, 34 % and 28 %. The 60 m is a guess.

## Why I would look at 12 km next

- It has room for many Valheim-size patches in every tier. Tier 4 gets 43 in place of 13, if the tier steps stay as they are.
- The mountain still stands over the start on seed 1.
- 16 km adds land mostly beyond 6 km from the start, which is far on foot.
- 8 km is enough if each tier needs only a few sub-biomes.

Numbers: [sizes.json](sizes.json), [valheim.json](valheim.json), [starts.json](starts.json) (starts and build times), [top_seen.json](top_seen.json). Tools: `tools/level/ld_gen8/make_massif.py` (formScale), `sizes.py`, `sizes_draw.py`, `valheim_count.js` (the Valheim count).
