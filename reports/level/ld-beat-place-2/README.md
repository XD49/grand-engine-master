# LD-BEAT-PLACE-2: the placeholders again, for the 65 % walk, seeds 1 to 3

**On the land the game has today. Not the 8 km land.** Counted, not played. This takes the place of LD-BEAT-PLACE-1.

**Repaired on 24 December 2026:** a sleeper of seed 2 moved, and four things stood inside its raid ground. K15, K16, K08 and K10 moved 22 to 39 m. Seeds 1 and 3 did not change. All three seeds are now clear for the places of [LD-SLEEPER-LIST-5](../ld-sleeper-list-5/README.md).

Counted with the game's 70 degree camera and Art's real sizes. **The glow of K17 to K20 is not counted on.** Only interesting things count, no ordinary rocks or trees.

## Weak points first

1. **"65 % in sight" is all round him.** In front of him only, it is 43 to 49 %.
2. **If the glow does cut the fog, he sees more than 65 %:** 70 to 75 %. So look first whether K17 to K20 show from 150 m.
3. **Long empty stretches stay.** On my 1 km walks the longest is 14 to 16 minutes. On 800 other walks per seed the Checker found up to 17, 16 and 19 minutes on seeds 1, 2 and 3. The middle one is about 3 minutes.
4. **He will often see one kind twice.** That happens on 68 to 81 % of the 1 km walks, and on 4 to 34 % of the walks of 600 m from the crash. Two of one kind lie 375 m apart or more, but there are only 20 kinds.
5. **Things stand along the valleys.** They need ground up to 25°, so steep land stays empty. On seed 2 the land south-east of the crash has almost nothing.
6. **Single walks differ a lot.** Of ten walks from the crash, one has less than 31 to 44 % and one more than 86 to 92 %.
7. **"He notices it" is a guess:** 15 lines tall on a 1080 screen, with 40 % of its darkness left in my model of the day fog. The bright colours are not in the count, so he may notice more. This walk is the test of that.
8. K07, the slab, is 0.45 m high. He sees it only from about 23 m, and snow can hide it.

## The numbers

I chose the places on one set of walks and counted them on another, 200 walks of each kind. The Checker's 800 new walks per seed give 61 to 66 % from the crash and 63 to 67 % on 1 km.

**Seeds 1 and 3 are thinner near the crash:** within 650 m I kept only 80 % of the things. Otherwise he sees too much there and too little farther out.

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| **Things** | **155** | **137** | **121** |
| Things before (LD-BEAT-PLACE-1) | 110 | 51 | 71 |
| Per square km of dry land | 54 | 50 | 43 |
| **In sight, 600 m from the crash** | **66 %** | **63 %** | **67 %** |
| **In sight, 1 km anywhere** | **64 %** | **69 %** | **65 %** |
| The old file on the same walks | 58 and 52 % | 58 and 53 % | 58 and 54 % |
| Front half, from the crash | 43 % | 47 % | 48 % |
| Front half, 1 km anywhere | 44 % | 49 % | 43 % |
| If the glow shows from 150 m | 75 and 74 % | 70 and 74 % | 75 and 72 % |
| Longest empty stretch, from the crash | 7 min | 7 min | 10 min |
| Longest empty stretch, 1 km anywhere | 14 min | 16 min | 16 min |
| Front half: longest empty stretch, 1 km | 18 min | 16 min | 21 min |

A walk of 600 m takes about 8 minutes, one of 1 km about 15 to 17.

**This is more per square km than in LD-BEAT-4 (34).** That count was for things 3 m high on the 8 km land. Here 12 of the 20 kinds are 2 m or lower, and this land is another one.

Maps: [seed 1](places_seed1.png), [seed 2](places_seed2.png), [seed 3](places_seed3.png).

## What is kept clear

- 80 m round the crash, for today's crash and the new one of LD-CRASH-PLACE-1.
- 70 m round every sleeper place, old and new, which holds the raid ground. The farther places of LD-SLEEPER-FAR-1 are **not** kept clear: 35 of 61, 15 of 28 and 23 of 41 on seeds 1, 2 and 3 have a thing within 70 m. This matters only when that list goes into the game.
- 6 m from water and ice, 60 m from the west and south edge of the land.
- Under K09 and K10, which are 7 m wide, the ground falls 1.3 m at most. Art allows 2 m.
- Rocks, trees and wreck parts of the game are **not** checked. A thing may touch one.

## For Coder 5

- File: [beat_places_game_seeds1-3.json](beat_places_game_seeds1-3.json). **The same shape and the same kind ids as before, so only the file changes.** The counts per seed are higher.
- Use `scene_xz`, and take the height from the game's ground.
- Still for today's start point (8, -130). The scene places also stay right if the crash moves.
- **If you already copied the file, copy it again.** Only four places on seed 2 differ: numbers 49, 50, 63 and 70.
- The totals per seed (`in_sight` and so on) now stand in `crash_600m` and `anywhere_1km`. The lists of places have not changed shape.

To repeat: `tools/level/ld_gen8/beat_place2.py place`, then `draw`. The repair is `beat_fix2.py`.
