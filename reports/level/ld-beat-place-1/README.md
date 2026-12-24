# LD-BEAT-PLACE-1: places for the 20 placeholders, seeds 1 to 3

**Out of date. Use [LD-BEAT-PLACE-2](../ld-beat-place-2/README.md).**

**On the land the game has today. Not the 8 km land.** Counted, not played. Nothing is in the game yet.

Only interesting things count here: made by people, or one-off nature. Ordinary rocks and trees do not count.

## Weak points first

1. **"65 % in sight" is all round him.** Counting only what is in front of him, it is 42 to 44 %.
2. **The count used a camera of 60 degrees, and the game has 70.** The Checker counted again: 62, 62 and 64 % on seeds 1, 2 and 3. If the glow of the tall ones does not cut the fog either, it is 56, 55 and 60 %. On the 1 km walks it is then 53, 55 and 50 %.
3. **I chose the arrangement on the same walks that give the 65 %.** On other walks from the crash the Checker gets 65 to 77 %, 61 to 75 % and 50 to 73 %.
4. **On the 1 km walks the longest empty stretch is 13.4, 16.4 and 17.8 minutes.** The 5.3, 5.0 and 10.6 below are only for the 600 m walks.
5. **It is a guess from numbers.** I assume that he notices a thing 15 lines tall on a 1080 screen with 40 % of its darkness left in the day fog. The game may differ. That is what this test is for.
6. **The four tall ones (K17 to K20) are counted as visible from 150 m.** Art says that they glow by their material only. If the glow does not cut the fog, he sees less than I count.
7. **Single walks differ a lot:** 21 to 91 % on seed 1. On seed 3 one slow walk uphill has 10.6 minutes with nothing.
8. **Some corners are empty.** Things stand only on ground up to 25°, so steep land has few. Seed 2 has only 51 things for that reason.
9. **I tried 96 arrangements a seed and took the one nearest to 65 %.** So the number of things per seed is not a rule yet. LD-BEAT-4 gives that.
10. K07 is 0.45 m high (Art's number). He will see it only from about 23 m.

## The numbers

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Things | 110 | 51 | 71 |
| Per square km of dry land | 38 | 19 | 25 |
| In sight, 20 walks of 600 m from the crash | 65 % | 65 % | 68 % |
| In sight, 60 walks of 1 km anywhere | 62 % | 66 % | 63 % |
| In sight, only the front half | 44 % | 42 % | 44 % |
| Longest empty stretch, 600 m walks | 5.3 min | 5.0 min | 10.6 min |
| Nearest two of one kind | 469 m | 812 m | 653 m |
| 1 km walks where he sees one kind twice | 36 of 60 | 18 of 60 | 18 of 60 |

Maps: [seed 1](places_seed1.png), [seed 2](places_seed2.png), [seed 3](places_seed3.png). The colours are Art's.

## What is kept clear

- 80 m round the crash. The dead pilot of the crash lies inside that. The pilot with the mast is not on this land.
- 70 m round every sleeper place, which holds the raid ground: the machines start 40 to 55 m out.
- All of this for today's crash place and also for the new one of LD-CRASH-PLACE-1. If the crash moves on seeds 2 and 3, these scene places stay right.
- 6 m from water and ice, and 60 m from the west and south edge of the land.
- Rocks, trees and wreck parts of the game are **not** checked. A thing may touch one.

## For Coder 5

- File: [beat_places_game_seeds1-3.json](beat_places_game_seeds1-3.json), the shape of `crash_places_game_40.json`: `worlds`, one per seed, each with `places`.
- Use **`scene_xz`** (metres, x east, z north). It holds for today's start point (8, -130). `from_crash_xz` is the same place from the crash.
- `kind` is K01 to K20, the name of Art's file in `ArtSource/Props/BeatKinds/v01/fbx/`.
- Take the height from the game's ground. `ground_m` is my own number, for a check.
- `big` and `tall_or_lit` come from Art's list.

To repeat: `tools/level/ld_gen8/beat4.py place`, then `draw`.
