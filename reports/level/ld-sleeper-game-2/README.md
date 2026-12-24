# LD-SLEEPER-GAME-2: sleeper places for seeds 1 to 40

**Counted on the land the game has today. Not the 8 km land.** Nobody has played these places, and only seeds 1 to 3 have run in the game.

**Every one of the 40 seeds has three places. No seed has none.** All 120 pass the game's own check exactly as listed, and the Watcher sees all 120. (I ran a copy of Coder 3's check outside Unity.)

**Overtaken by LD-CRASH-PLACE-1 version 2.** The crash now moves on 32 seeds, and 20 of these 120 places change. Use `crash_and_sleepers_game_40.txt` from that page. The numbers below are for the old crash point.

**Correction, LD-PLAY-MAP-3:** "ice on the way" and "no open water" are counted on the easiest way round, not on the straight line. On 46 of the 120 places the straight line crosses open water. See [LD-PLAY-MAP-3](../ld-play-map-3/README.md).

## Weak points first

1. **Five seeds have no easy place: 6, 8, 12, 20 and 35.** Do not use them for a first play.
2. **On seeds 12 and 20 the crash stands in open water,** 0.7 and 0.8 m deep. The shore is 14 and 11 m away. He must wade out before he can go anywhere. This is a fault of the start, not of the sleepers.
3. **On eight more seeds the crash stands on a slope over 20°:** 8 (38°), 25 (34°), 40 (30°), 35 (29°), 21 (29°), 30 (28°), 38 (22°) and 26 (22°). On seeds 3, 14 and 19 it stands on ice.
4. **Why:** the game puts the crash at one fixed point, 8 m east and 130 m south of the land's start, on every seed. That point was chosen for seed 1. I did not check how the hull looks there.
5. **Seeds 6, 8 and 10 needed a wider search,** 540 m from the crash and not 460. Seed 8 has only one tree within 60 m at two of its places.
6. **There is ice on the way to 50 of the 89 easy places.** On 17 of them it is more than 33 m, and up to 113 m (seed 14, place 2). No ice crossing has been tried in the game.
7. **My "easy" is wider than the game's.** The game calls a way easy only with no ice and nothing over 15° (`CrashWatchSleepers.cs`, line 151). Mine allows ice and 20°.
8. **Rocks are not in the count,** and the minutes are my guess (1.7 m/s, no deep snow).

## The rule, and what happens when places are used up

**Weak: places can run out near the crash.** Within 540 m each seed holds 4 to 15 places, 10 in the middle. Seed 9 has only four. Seeds 6, 36 and 39 have five.

The rule can be run again with a list of places to avoid:

1. Take a spot 300 to 460 m from the crash that is 150 m or more from every place on the list.
2. The ground, the water, the Watcher's sight and the walk from the crash must be good, as in the game's own check.
3. Prefer more dead trees near it, a shorter and flatter way, and open sight round it.
4. If fewer than three are left, look out to 540 m. Then accept one tree, then none.
5. Then look farther out. This is now counted out to 1,400 m in [LD-SLEEPER-FAR-1](../ld-sleeper-far-1/README.md): 20 to 63 more places on every seed.

- I tried it on seed 1 with its three places on the list. It gave three new ones, 385, 375 and 443 m from the crash. None is easy.
- The later places are harder: on most seeds only a few of them are easy. That fits "not easy to find".
- The extra places in `more_places.json` were for the old crash point and have not been through the game's own check. Use the list of LD-SLEEPER-FAR-1, which has, and which gives the ice too.
- How many sleepers a world has, and when they come back, is not decided here.

## Which seeds to play

- **First play: seed 1, place 1.** Nothing changes there. Seeds 1 to 3 are the same as in LD-RAID-GROUND-1.
- **Good seeds after that, by the numbers:** 7, 13, 18, 24, 29 and 33. All stand on land under 10°. Their first place has 5 trees or more within 60 m, 10 or more within 100 m, and is 3 to 4 minutes from home.
- **Ice on the way to place 1:** 25 m on seed 7, 35 m on seed 18, 31 m on seed 24. None on 13, 29 and 33.
- **Seed 11 fits these words too and belongs on the list.** The Checker found that I had left it out. Its weak point: the way to place 1 has a stretch of 20°, the steepest that still counts as easy.
- **Only one easy place:** seeds 10 and 19.

## What "easy" means here

All of these, for seeds 4 to 40:

- Nothing over 20° on the way, no open water, 6 minutes or less.
- At least 2 trees within 60 m, and 5 within 100 m.
- He sees the machines at 40 m or more in at least 33 of 36 directions.

On seeds 1 to 3 I set "easy" by hand before. By this rule seed 2, place 3 would be easy too. I left it as it is.

## All places

Each place: metres east and north of the crash; walk, steepest part of the way, trees within 60 and 100 m.

| Seed | Place 1 | Place 2 | Place 3 |
|---|---|---|---|
| 1 | **easy**: 20, 360; 4.6 min, 18°, wood 4/10 | **easy**: 290, 340; 5.6 min, 11°, wood 4/6 | hard: -360, -120; 4.4 min, 12°, wood 3/4 |
| 2 | **easy**: -290, 220; 4.4 min, 12°, wood 5/8 | **easy**: 100, 350; 4.0 min, 11°, wood 4/8 | hard: -270, -320; 4.7 min, 12°, wood 2/8 |
| 3 | **easy**: 20, -400; 4.4 min, 10°, wood 3/5 | **easy**: 210, 380; 4.8 min, 7°, wood 2/5 | hard: -40, 420; 6.4 min, 25°, wood 3/8 |
| 4 | **easy**: 320, -310; 4.6 min, 9°, wood 5/8 | **easy**: 440, 30; 4.8 min, 10°, wood 7/10 | **easy**: -400, 220; 4.9 min, 8°, wood 4/6 |
| 5 | **easy**: -330, 200; 4.2 min, 16°, wood 5/6 | **easy**: -20, -390; 4.0 min, 13°, wood 4/7 | **easy**: 200, -230; 3.2 min, 10°, wood 4/7 |
| 6 | hard: 310, -200; 4.5 min, 21°, wood 5/11 | hard: -240, 440; 5.4 min, 8°, wood 3/4 | hard: 110, -520; 6.2 min, 18°, wood 5/8 |
| 7 | **easy**: 0, 310; 3.3 min, 10°, wood 5/11 | **easy**: -170, -330; 4.1 min, 13°, wood 4/6 | **easy**: 300, 0; 3.9 min, 12°, wood 3/6 |
| 8 | hard: -320, 310; 5.6 min, 15°, wood 3/4 | hard: 500, 160; 6.9 min, 31°, wood 1/4 | hard: 490, -160; 7.3 min, 32°, wood 1/2 |
| 9 | **easy**: 0, -400; 4.3 min, 14°, wood 4/10 | **easy**: 250, -370; 5.2 min, 17°, wood 3/6 | hard: 110, -280; 3.3 min, 11°, wood 4/5 |
| 10 | **easy**: -30, -500; 5.1 min, 7°, wood 4/8 | hard: 120, 380; 6.5 min, 35°, wood 5/9 | hard: 500, -40; 7.6 min, 28°, wood 3/6 |
| 11 | **easy**: -240, 260; 4.2 min, 20°, wood 6/10 | **easy**: 320, 330; 5.1 min, 16°, wood 3/8 | **easy**: 30, 320; 3.4 min, 10°, wood 3/5 |
| 12 | hard: -330, -100; 3.7 min, 8°, wood 4/6 | hard: -50, -330; 4.6 min, 11°, wood 3/6 | hard: 300, -20; 4.1 min, 8°, wood 2/6 |
| 13 | **easy**: -350, -130; 4.1 min, 12°, wood 5/10 | **easy**: 350, 170; 4.2 min, 15°, wood 6/9 | **easy**: 180, 420; 4.9 min, 10°, wood 4/5 |
| 14 | **easy**: -70, 310; 3.4 min, 7°, wood 3/5 | **easy**: -190, -370; 5.5 min, 17°, wood 2/7 | **easy**: -260, 370; 4.9 min, 10°, wood 2/5 |
| 15 | **easy**: 260, 150; 3.5 min, 16°, wood 5/5 | hard: 40, 300; 3.6 min, 12°, wood 2/4 | **easy**: 420, 150; 5.0 min, 16°, wood 2/6 |
| 16 | **easy**: 330, 170; 4.2 min, 20°, wood 4/8 | **easy**: -40, -360; 4.2 min, 13°, wood 2/7 | **easy**: -350, 0; 4.0 min, 17°, wood 4/5 |
| 17 | **easy**: -330, -250; 4.5 min, 10°, wood 5/7 | **easy**: 70, 430; 4.5 min, 4°, wood 4/7 | **easy**: 300, -60; 3.5 min, 13°, wood 4/5 |
| 18 | **easy**: -220, -210; 3.2 min, 10°, wood 7/11 | **easy**: -450, -10; 4.7 min, 12°, wood 4/9 | **easy**: 170, 310; 3.8 min, 9°, wood 3/7 |
| 19 | hard: 40, -350; 4.4 min, 31°, wood 5/10 | hard: -330, -250; 5.0 min, 18°, wood 4/4 | **easy**: -340, 0; 5.6 min, 12°, wood 2/5 |
| 20 | hard: -20, -370; 4.6 min, 10°, wood 5/9 | hard: -390, 220; 5.1 min, 15°, wood 5/9 | hard: -40, 350; 3.8 min, 11°, wood 4/6 |
| 21 | hard: 300, 160; 4.1 min, 23°, wood 5/8 | **easy**: 280, -270; 4.9 min, 18°, wood 6/6 | **easy**: -130, 310; 3.8 min, 15°, wood 3/7 |
| 22 | **easy**: -160, 270; 3.5 min, 11°, wood 6/9 | **easy**: -100, -300; 3.4 min, 10°, wood 3/6 | hard: 300, -120; 4.0 min, 21°, wood 3/5 |
| 23 | **easy**: 360, -60; 4.0 min, 11°, wood 5/6 | **easy**: 220, -320; 4.2 min, 9°, wood 5/7 | **easy**: -240, -180; 3.9 min, 13°, wood 4/9 |
| 24 | **easy**: -220, 320; 4.3 min, 11°, wood 5/10 | **easy**: 280, -230; 3.9 min, 11°, wood 5/8 | **easy**: 170, 290; 3.6 min, 4°, wood 3/5 |
| 25 | hard: 290, 310; 5.4 min, 25°, wood 5/9 | **easy**: 210, -380; 5.0 min, 16°, wood 3/6 | **easy**: 290, -80; 3.6 min, 18°, wood 2/5 |
| 26 | **easy**: 100, 290; 3.4 min, 13°, wood 3/6 | **easy**: 340, 100; 4.9 min, 16°, wood 4/8 | hard: -340, -30; 3.9 min, 22°, wood 3/4 |
| 27 | **easy**: -410, 60; 4.5 min, 9°, wood 5/9 | **easy**: -260, -330; 4.5 min, 13°, wood 4/7 | **easy**: -220, 240; 3.5 min, 14°, wood 4/6 |
| 28 | **easy**: -40, -350; 3.7 min, 11°, wood 3/5 | **easy**: -130, 310; 3.7 min, 12°, wood 2/6 | hard: 90, 450; 5.5 min, 22°, wood 3/4 |
| 29 | **easy**: -330, -160; 3.9 min, 3°, wood 5/10 | **easy**: 160, -350; 4.5 min, 14°, wood 4/6 | hard: -360, 270; 8.2 min, 21°, wood 4/4 |
| 30 | **easy**: -200, -240; 4.0 min, 13°, wood 5/9 | **easy**: -290, 150; 3.7 min, 15°, wood 5/9 | **easy**: 210, 390; 4.9 min, 15°, wood 4/5 |
| 31 | **easy**: 300, 240; 4.1 min, 9°, wood 4/7 | **easy**: -300, 50; 3.3 min, 10°, wood 3/6 | **easy**: -450, -50; 4.8 min, 18°, wood 2/8 |
| 32 | **easy**: -360, 40; 4.0 min, 20°, wood 5/8 | **easy**: -140, -270; 3.4 min, 9°, wood 4/7 | **easy**: 130, -380; 4.4 min, 10°, wood 4/6 |
| 33 | **easy**: 110, 280; 3.2 min, 5°, wood 5/11 | **easy**: -140, 270; 4.0 min, 10°, wood 2/8 | **easy**: -280, -140; 3.7 min, 14°, wood 3/5 |
| 34 | **easy**: -350, 250; 4.5 min, 9°, wood 5/8 | **easy**: 300, -120; 3.8 min, 11°, wood 5/6 | **easy**: 110, 300; 3.5 min, 15°, wood 4/9 |
| 35 | hard: 10, -360; 4.5 min, 24°, wood 4/7 | hard: 80, 430; 5.3 min, 25°, wood 2/2 | hard: -120, -440; 5.5 min, 18°, wood 2/3 |
| 36 | **easy**: -150, 300; 3.8 min, 15°, wood 5/8 | **easy**: -20, -450; 5.1 min, 11°, wood 6/8 | **easy**: -210, -250; 3.4 min, 8°, wood 5/5 |
| 37 | **easy**: -90, -330; 3.8 min, 12°, wood 5/8 | **easy**: -150, 430; 4.9 min, 6°, wood 5/9 | **easy**: 100, 340; 3.9 min, 10°, wood 4/6 |
| 38 | **easy**: 90, 300; 3.4 min, 11°, wood 5/5 | **easy**: -170, 320; 4.3 min, 19°, wood 5/10 | **easy**: -300, 60; 3.4 min, 11°, wood 4/6 |
| 39 | **easy**: 20, 320; 3.3 min, 12°, wood 4/9 | hard: 400, -210; 5.0 min, 11°, wood 2/5 | **easy**: 220, 390; 4.9 min, 10°, wood 4/9 |
| 40 | **easy**: 40, -340; 4.5 min, 12°, wood 5/11 | **easy**: -310, -20; 3.7 min, 15°, wood 4/8 | **easy**: -50, 320; 3.7 min, 19°, wood 3/8 |

## For Coder 3

- [first_sleepers_game_40.txt](first_sleepers_game_40.txt): the same columns as `first_sleepers.txt`. It can replace that file.
- [sleepers_game_land_40.json](sleepers_game_land_40.json): the same fields as before, plus `open_water_on_way_m` and `crash_stands` (what is under the crash).
- To repeat: `tools/level/ld_gen8/sleeper_game2.py`. Seed 11 needs the extra words `430,30 450,60`: the Watcher does not see those two spots. Add `avoid=x,z` for every place to avoid. Add `all` to list every place left.
- [more_places.json](more_places.json): the places left on each seed after the first three.
