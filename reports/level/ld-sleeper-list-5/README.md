# LD-SLEEPER-LIST-5: the three sleepers lie in different directions

**Land: the one the game's crash world runs on 24 December 2026 (5 km), with the new crash places of LD-CRASH-PLACE-1. Not the 8 km land.** The list is not in the game, and goes in only on the Lead's word, together with the crash places.

**The list:** [crash_and_sleepers_game_40_v5.txt](crash_and_sleepers_game_40_v5.txt). It replaces the one of LD-SLEEPER-LIST-4. The columns are the same.

## Weak points first

1. **Three seeds do not reach 30°: seed 8 (25°), 9 (24°) and 35 (14°).** No three places there are 30° apart and keep the other rules. See "The three seeds".
2. **Seed 1 still breaks both rules for the first walk:** 19 m of open water and a steep bank. It stays as it is, as ordered.
3. **21 far places must now be left out of the far list,** 6 more than before. They are at the end of this page.
4. **Nobody has walked these ways in the game.** I ran a copy of the game's place check, not the game. Rocks and trees are not counted.

## Result

| Seed | Least angle before | Now | What changed |
|---|---|---|---|
| 6 | 22° | 31° | Place 3 is new |
| 15 | 9° | 59° | Old place 2 is out, place 3 is new |
| 39 | 26° | 35° | Old place 2 is out, place 3 is new |
| 8 | 20° | **25°** | Place 2 is new |
| 9 | 19° | **24°** | Places 2 and 3 are new |
| 35 | 3° | **14°** | Place 3 is new |

- **37 of 40 seeds have at least 30° between any two sleepers.**
- **Place 1 did not move on any seed.** So the rules for the first walk still hold on 39 of 40 seeds.
- **All other rules hold on all 120 places:** the longest dry way is 48 m longer than the straight line (limit 50), and all pass the copy of the game's check.
- **The smallest distance between two places** is 193 m on seed 39. The game allows 150.
- 41 of 120 places have open water on the straight line. The list marks each one.

All 120 places are in [table.md](table.md).

## The three seeds

I tried every set of three from all places my search finds, 300 to 540 m from the crash.

| Seed | Where places can be at all | Why not 30° |
|---|---|---|
| 8 | In the west (240° to 296°) and two spots in the east (115° to 117°) | It works (37°) only with an easy place in the south-west. The game takes easy places first, so that place would become the first one. Its straight line breaks the rules for place 1 |
| 9 | Only in the south, 144° to 191° | That is 47° wide. Three places 30° apart need 60° |
| 35 | A strip in the north (9° to 16°) and one in the south (176° to 193°) | Two of the three must share a strip, and the wider one is 17° |

0° is north and 90° is east. On seed 35, 17° is possible, but then the first sleeper is 471 m away instead of 304 m. I kept the near one.

**For the Lead to decide:** are these three seeds good enough as they are? The other ways:
- Only two sleepers on seeds 9 and 35. The game would then look for a third place by its own rule.
- For seed 8, the game takes the list in its own order instead of the easy places first. That is one small change for Coder 3.

## Far places that must be left out

From `ld-sleeper-far-1/far_places_game_40.json`, because a near place is less than 150 m away. This list replaces the one in LD-SLEEPER-LIST-4. **New ones are bold.**

| Seed | Far place, from the crash (east, north) |
|---|---|
| 2 | (-60, 520) and (-200, 610) |
| 6 | **(350, -410)** and **(220, -490)** |
| 8 | (-300, 0) and **(-540, 290)** |
| 9 | (320, -500) |
| 10 | (-520, 130) |
| 12 | (-190, -350) and (-270, -480) |
| 15 | **(-520, 140)** |
| 19 | (430, 280) |
| 23 | (-120, -290) |
| 26 | (290, 210) and (-120, 290) |
| 29 | (220, 210) |
| 31 | (350, 90) |
| 33 | (-60, 500) and (-210, 450) |
| 35 | **(20, -560)** |
| 39 | **(190, 240)** |

The walk limit, the ice and the play map of seed 1 are in [LD-SLEEPER-LIST-4](../ld-sleeper-list-4/README.md), and still right.

**Files:** `places.json` has every number. Script: `tools/level/ld_gen8/sleeper_list4.py` with `TURN=30`, and `PLACES` for seeds 8, 9 and 35.
