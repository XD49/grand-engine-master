# LD-ABOVE-1: two stops above the cliff

Level Designer, 24 Dec 2026. A proposal, for the director through the Lead. **Calculated on the generator's land, not walked in the game. Nothing is built.**

**My answer: the small wreck stands 5 to 6 minutes past the marked way up on seeds 1 and 2, and 12 minutes past it on seed 3. The cold camp stands half way from the wreck to the Watcher.**

He then reaches the wreck 10.5, 14 and 16 minutes after leaving the crash.

Pictures: `above1_seed1.png`, `above1_seed2.png`, `above1_seed3.png`.

## Faults first

1. **Three to five minutes, as asked, is too near.** On seeds 1 and 3 the walk from such a wreck to 820 m from the Watcher and back takes 22 and 26 minutes. A day has 20. So he could not use the wreck as his camp for that trip.
2. **On seed 3 the wreck comes late.** Between 8 and 11 minutes past the way up, the flattest ground is 16 to 17 degrees. My limit is 16, the same as Systems uses.
3. **This way does not pass the last gate.** SYS-WRECK-2 version 5 puts the warm flight suit there. A player who climbs by the marked way never finds it. The two proposals do not fit together yet.
4. **One wreck cannot serve both ways in.** On seeds 1 and 3 no place is within 8 minutes of both the marked way and the last gate. On seed 2 there are places.
5. **The Watcher can see all of it.** Every step of the direct way and both stops lie in its line of sight, on all three seeds, with the cliff counted. It sees 81 to 85% of the upper land within 2 km of the crash. The body is hard to make out that far, but there is no hiding.
6. **He does not see the wreck's lamp from the top of the way up.** The lamp would have to stand 124, 60 and 37 m high. An 8 m lamp shows on 68%, 91% and 20% of the walk to it. The land hides it again until 2 to 5 minutes before he arrives. On seed 3 he needs another sign on the way.
7. **300 m from the Watcher and back does not fit in a day from the wreck** (39, 31 and 25 minutes). From the camp it does on all three, but only just on seeds 1 and 2 (19 minutes).
8. **I did not count the cold.** Two of the wrecks stand higher than the 34 m where Systems finds that the wind starts to bite.

## The walk

Minutes on foot, one way. The climb counts as 1.5 minutes, which is a guess.

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Crash to the top of the marked way | 4.1 | 8.7 | 4.1 |
| Top to **the wreck** | 6.4 | 5.4 | **11.8** |
| Wreck to **the cold camp** | 9.7 | 7.0 | 6.3 |
| Camp to 300 m from the Watcher | 9.7 | 9.5 | 6.3 |
| **Crash to the wreck** | **10.5** | **14.1** | **15.9** |
| Crash to the camp | 20.3 | 21.1 | 22.2 |
| Crash to 300 m from the Watcher | 30.0 | 30.6 | 28.4 |
| Longest empty walk above, without the stops | 25.8 | 20.8 | 23.9 |
| Longest empty walk above, with them | **9.7** | **9.5** | **11.8** |

- **The empty walk is longer than the 10 to 13 minutes in the task.** That number ended at 820 m from the Watcher. Counted from the marked way to 300 m it is 21 to 26 minutes.
- **The two stops cut it to less than half.** They add at most about a minute to the way.
- **By way of the last gate** Systems counts 21, 20 and 19 minutes from the crash to its wreck. The marked way is 10, 6 and 3 minutes shorter to mine. These are different places.

## The places

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| **Wreck**, from the crash | 814 m east, 49 m south | 833 m west, 765 m north | 1157 m north |
| Height above the crash | +51 m | +38 m | +28 m |
| Slope | 11° | 3° | 2° |
| From the Watcher | 1436 m | 1411 m | 1225 m |
| To 820 m from the Watcher and back | 18 min | 14 min | 10 min |
| **Camp**, from the crash | 1627 m east, 108 m south | 1353 m west, 1078 m north | 490 m east, 1353 m north |
| Height above the crash | +38 m | +77 m | +59 m |
| Slope | 2° | 4° | 6° |
| From the Watcher | 837 m | 827 m | 790 m |
| To 300 m from the Watcher and back | 19 min | 19 min | 12.5 min |

**If the wreck must be as near as asked:** 4.5, 5.7 and 3.8 minutes past the top. It is then 8.7, 14.4 and 7.9 minutes from the crash. Seed 2 has no fitting ground nearer than 5 minutes. The next empty walk is then 10.6, 7.0 and 10.4 minutes.

## The rule, for the generator

1. The wreck stands on the upper land, at most 1 minute off the way to the Watcher.
2. The slope is at most 16 degrees. It is at least 25 m from water and from the cliff edge.
3. From the wreck to 820 m from the Watcher and back takes at most 19 minutes.
4. Of these places, take one that is near the way up, flat, and shows its lamp well.
5. The camp stands half way from the wreck to 300 m from the Watcher, on at most 12 degrees.

## For the director

**Does the first trip up go by the marked way, straight to the wreck?** My pick: yes. It is 3 to 10 minutes shorter than Systems' trip by the last gate, and the lamp already leads him there. Then the flight suit must move from the gate to this way.

## What I guessed

- **The limits:** 1 minute off the way, 16 degrees, 25 m, 19 minutes. I set them on these three seeds only. Seeds 4 to 6 are not tested. On seed 3 a limit of 17 degrees may bring the wreck 2 to 3 minutes nearer.
- **The land has points 9.8 m apart.** Rocks and trees are not in it. A rock beside the camp can hide him, and that is not counted.
- **Walking times** come from the slope formula of my earlier reports. Load and deep snow are not in them.
- **The closed cliff line** is not decided. Every number here counts on it.
- **Whether the lamp shows through fog** is not counted here, only whether land hides it.

Script: `tools/level/ld_gen8/above1.py`, after `cliff8.py` and `mark1.py`.
