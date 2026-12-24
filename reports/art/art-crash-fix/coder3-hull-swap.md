# ART-CRASH-FIX in the game: Art's turned hulls are in (Coder 3)

Stills: `reports/world/crash-watcher/hull_seed1_*.png` (seeds 2, 3: outside and one end). Captions: `stills_gaze_hull.txt`. Facts: `facts27hull_seed1..3.txt`, `facts6_hullfix_seed1.txt`.

## Gaps and what looks wrong, first
1. **The hull floor shows, and in large patches.** Not small spots. Under the roofs the floor stands over the snow on 5 to 29 m2 per hull, depending on the seed's ground.
2. **The tail hull is the worst.** Its floor lies at or over the snow on average on all three seeds (7 cm under, 3 cm over, 2 cm over). Art's 7 cm average does not hold there.
3. Nose and middle: the floor is 15 to 33 cm under the snow on average, but still bare over 5 to 13 m2 (middle hull on seed 3: 29 m2). The hulls sit as rigid pieces on uneven ground, so one end is buried and the other end is bare.
4. The floor is found only under part of each roof (17 to 57 m2 of 44 to 70 m2). Where it was not found it is more than 1 m under the snow or my line missed it. I did not find out which.
5. **The snow banks are grey lumps on white snow.** They read as rock or concrete, not as snow. They look fuller than before, as Art said.
6. Only 1 of the 17 banks is solid (BERM_NoseBank). The other 16 are look only: he walks through them. That was so before the swap.
7. The bot did not walk up a bank, climb it or shoot the gun at it. It proved: a line from above hits it, lines from 8 sides hit it (8 of 8), and a falling body stops on it. Before the swap, lines from outside would have passed through, so this is better.
8. The bot's own placing put him 2 m under the bank's top. I believe the placing snaps him to the snow under the bank. Not proven. A person should walk onto that bank once.
9. Inside the hulls it is very dark at noon. The inside stills show little. The stills from the open ends show more.
10. The playground yard's checks were NOT run. They are the climbing bots of another coder, about ten of them. Say if you want them and I run them.
11. The weather was the game's own at noon: light snowfall, wind 1.2 m/s. The hour was SET to 12:00, because the crash world wakes at 20:00.
12. The hull is nearly black in the white day. That is the grey-box material, not the swap.

## What I did
- Replaced `CrashSite_v02.fbx` with Art's `v02b_faces` file. The old `.meta` is kept. No game code changed.
- New bot check `-cw27` (`CwProbeHull.cs`).

## What I see in the stills
- From outside each hull is a closed dark body. No see-through wall on any of the three.
- Looking in from an end: the 18 cm wall is drawn with an outer skin, an inner skin and the torn edge between.
- The floor is a dark curved slab. In the middle hull, seed 1, it is bare for the first metres from the open end and snowed over deeper in.
- The tail hull, seed 1: the ground in front of and inside it is dark, with almost no snow on the floor.

## Measured (floor under the roof, 25 cm grid)
| Seed | Hull | Floor under the snow, average | Floor over the snow | Highest |
|---|---|---|---|---|
| 1 | Nose | 32 cm | 5.2 m2 | 35 cm |
| 1 | Middle | 20 cm | 9.8 m2 | 26 cm |
| 1 | Tail | 7 cm | 8.8 m2 | 34 cm |
| 2 | Nose | 26 cm | 5.6 m2 | 35 cm |
| 2 | Middle | 33 cm | 5.1 m2 | 35 cm |
| 2 | Tail | 3 cm OVER | 16.3 m2 | 35 cm |
| 3 | Nose | 15 cm | 12.7 m2 | 34 cm |
| 3 | Middle | 15 cm | 29.4 m2 | 28 cm |
| 3 | Tail | 2 cm OVER | 13.8 m2 | 35 cm |

"Highest" stops at 35 cm because my line starts there. The real highest can be more.

## The hull shelter check (seed 1), old model against new
| | Old | New |
|---|---|---|
| Middle: shelter mean, half sheltered or better | 0.84, 13.4 of 13.9 m2 | the same |
| Nose | 0.68, 11.9 of 15.2 m2 | the same |
| Tail | 0.36, 8.4 of 23.5 m2 | 0.36, 8.4 of 23.3 m2 |
| Standing room, tail | 20.8 m2 | 20.5 m2 |
| Blizzard, best spot in the nose, without fire heat | shelter 0.90, wind on him 3.5 m/s | the same |

The shelter did not change. The colliders were already two-sided.

## The crash regression
Seeds 1 to 3 pass with the new model, 0 exceptions (`facts22_seed1..3.txt`).

## My suggestion
The patches need a decision, not a tweak by me. Either the hulls sink deeper (today 25 cm), or the floor is left out of the model and the snow is the floor, or the bare steel floor is wanted. The tail hull needs it most.

## Added after the Checker's notes on 9a3eaa482

1. The bare-floor table is too low. My measure dropped all floor more than 0.35 m over the snow. Seed 2's middle hull has an open end in the air and still got the smallest number. A new measure without that limit comes with the next push.
2. The still "bank he stands" shows nobody on the bank. The facts have him 205 cm under its top. The still and its caption are wrong and will be replaced or removed.
3. The solid bank's top against the snow beside it: 0.1 m over on seed 1, 1.4 m UNDER on seed 2, 1.6 m over on seed 3. So on seed 2 the bank is buried and does nothing.
