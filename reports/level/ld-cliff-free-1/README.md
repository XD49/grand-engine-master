# LD-CLIFF-FREE-1: free cliffs, with the finds on them

**Counted on the new round 8 km land, which is not in the game yet.** These places do not fit the land the game runs today (24 Dec). 

A proposal. Counted from the numbers of 40 plain seeds. Nothing is built, and nothing is played in the game.

## Weak points first

1. **Near the crash there is little rock.** The nearest rock lies 392 m away on the middle seed. Seeds 1, 9, 11, 15, 29, 31 and 36 have no find on rock within 10 minutes.
2. **In made clothes he gets almost none of these finds.** On 28 of 40 seeds he gets none within 10 minutes and home warm. Rock starts too high, in the cold. So the first loot must lie on open ground, and rock is for the man with the suit.
3. **Many climbs are longer than one bar of stamina.** One bar climbs about 13 m. Within 15 minutes of the crash 4 in 10 finds need more, and on the whole map 8 in 10. Without small ledges to rest on, he falls.
4. **My land points are 9.8 m apart.** I cannot see a cliff lower than about 10 m, or any ledge. The game may show more small rock than I count, also near the crash.
5. **Seeds 17, 19 and 32 have no place for the small wreck** that he can reach and leave warm. There he needs a fire on the way.
6. **The small wreck can be missed.** On 24 of 37 seeds he can see it from the crash or from the pilot. On 13 he must come across it.

## Three seeds

![Three plain seeds](cliff_free_1.png)

The red lines also end where I stopped counting, 15 minutes from the crash.

## The rules

Each rule had to pass one question: would a natural world do this by itself?

| Rule | Would nature do it? |
|---|---|
| **A cliff stands wherever the land is too steep to walk, over 42 degrees.** | Yes. Snow and soil slide off, and bare rock stays. |
| **The rock is broken by small ledges, at most 10 m apart in height.** | Yes, many cliffs weather in steps. ART-CLIFF-REAL-1 must confirm the look. |
| **Things lie where they came down: on a ledge, a top or in a notch.** | Yes. What falls from the sky stops where it can lie. |
| **Higher is windier and colder.** | Yes. It is Systems' curve, and it is the only gate. |

**It does not look planned** because the generator has no rule about the player. It has no line, no closed ring and no straight run. The rock stands along the sides of valleys, where the land's own rivers cut.

I also tried to break gentle slopes into steps, to get rock near the crash. It gave no more finds there, so I dropped it.

## How a find is placed

**After the land is made, the game throws one random point into each 60 m square. If the point falls on rock with at least 6 m to climb, a find goes to the nearest ledge, top or notch.**

- The 60 m and the 6 m are my picks. A larger square means fewer finds.
- With 60 m a map holds 947 such spots on the middle seed. With 100 m it holds 335. This is room for finds. What lies there, and in how many of them, is not decided here.

## Finds near the crash

| | Fewest | Middle seed | Most |
|---|---|---|---|
| **Finds within 10 minutes, one way** | 0 | 4 | 14 |
| Of these, by bare hands | 0 | 4 | 14 |
| Of these, only with climbing gear | 0 | 0 | 0 |
| Home warm in made clothes | 0 | 0 | 9 |
| Home warm in the flight suit | 0 | 4 | 14 |
| **Finds within 15 minutes** | 2 | 20 | 31 |

On the whole map 7 in 10 spots go by bare hands and 3 in 10 need gear. So gear matters later, far out and high up.

## The cold is the gate

There, one minute, and back, on a calm day, with some warmth left. The numbers come from SYS-COLD-GATE-1 version 2. Each cell gives the highest place he reaches within 10 minutes' walk.

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Coat | 21 m up | 21 m up | 21 m up |
| **Made clothes** | 46 m up | 46 m up | 46 m up |
| **Flight suit** | 103 m up | 106 m up | 108 m up |

- **Up is the limit, not far.** On low ground he walks the full 10 minutes, about 1 km, in made clothes.
- In the coat alone he gets only about 240 m from the crash.
- Wind makes all of this less. I counted calm days only.

## The pilot, the mast and the small wreck

1. **The pilot with the suit lies 25 to 45 m up, 4 to 6 minutes from the crash.** He gets there in made clothes. All 40 seeds have such a place, and the walk needs no climbing.
2. **The mast stands beside the pilot.** Its lamp shows from the crash on all 40 seeds. It marks the first place worth going to.
3. **The small wreck lies 80 to 110 m up, on ground he can stand on.** He needs the suit. It is 6 to 11 minutes from the crash. On 33 of 37 seeds he can walk there, and on 4 he climbs a short piece by hand.

So one find opens the next: lamp, pilot, suit, wreck. All of it fits in one day of 20 minutes.

On 21 of 37 seeds the wreck stands on ground of 16 to 21 degrees. Its model stands well up to 15 and at most 20, so the game must look for the flattest spot nearby.

## Questions for the director

1. **May the mast stand beside the pilot, and not beside the small wreck?** My pick: yes. The lamp then leads him to the suit first.
2. **May the first finds lie on open low ground, and finds on rock start with the suit?** My pick: yes. Forcing rock near the crash would be planning the land again.
3. **Is a seed with no rock near the crash all right?** My pick: yes. Worlds should differ.

## For the others

- [finds.json](finds.json): per seed the pilot, the mast, the small wreck and every find within 15 minutes.
- To repeat, in `tools/level/ld_gen8/`: `free1.py` (rock and finds, with SQ=60), `free2.py` (cold and places), `free3.py` (sight), `free1_draw.py` (maps).
