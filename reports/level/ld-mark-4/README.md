# LD-MARK-4: the mast on the slope, counted again

> **VOID as a rule, 24 December 2026.** The director rejected the closed cliff line and the planned ways ("too hand made"). Cold is the gate, cliffs come where the land makes them, and loot goes on cliffs. Kept for its numbers only. Do not build from this page.

Level Designer, 24 Dec 2026. A proposal. **Calculated on the real generator's land, seeds 1 to 40. Not the game. Nothing is built.**

**The answers:**
1. **8 of 40 worlds are thrown away now,** not 25. The mast stands on the slope as it lies, and nothing is cut.
2. **No world needs the third mast file.** 12 worlds use the level one, 20 use the one for 3 to 6 m. The file for 6 m and more can be left out.
3. **A fourth limit threw away most of the 14 worlds,** none of the three you named. It was "at most 4 minutes longer to the Watcher than the best gate". It is gone now.
4. **Yes, the generator can make a place cheaply.** It fills snow at the foot of the climb, at most about 2.6 m. Then only 2 of 40 are lost.
5. **One night of computing gives about 500 good seeds** on this computer.

![seeds](mark4_seeds.png)

## Faults first

1. **Six of the 32 good worlds hang on one single crash spot.** The table shows them. A change to the generator can lose them, so the check must then run again.
2. **40 worlds are few.** 8 of 40 can be anything from about 9% to 36% of all worlds.
3. **The storm limit costs seed 8, and I could not show that it costs nothing.** Its best spot lies at 1,452 m. Seed 5 stays: it has other spots, at 1,555 to 1,587 m.
4. **The mast may stand on up to 22 degrees.** Art's test hill has that slope behind the mast, but is flat for 4.5 m around the foot. Real ground at the foot is not flat. Art must say if the two skids bridge it. If the foot must have less than 17 degrees, 10 are lost, and with less than 11 degrees 19.
5. **The land has one point each 9.8 m.** Bumps and rocks are not seen.
6. **On 4 worlds more than 1 m of the mast is hidden,** at most 1.5 of 16 m. If nothing at all may be hidden, 10 worlds are lost.
7. **It all stands on the closed cliff line,** which the director has not decided.
8. **My first count today was wrong.** It measured the side stay's end on the cliff's edge, not beside the mast. It gave 12 to 20 lost. LD-MARK-3 has the same mistake in its "land as it lies" rows.

## Which limit threw away the 14

I took one limit away at a time from the first row of LD-MARK-3.

| Limit taken away | Still lost, of 40 | Worlds it saves |
|---|---|---|
| None | 14 | |
| Sight of mast and lamp | 13 | 1 |
| 4 minutes on foot | 11 | 3 |
| 250 m | 14 | None |
| **At most 4 minutes longer to the Watcher** | **5** | **9** |

**Of the 8 lost today,** taking away the 4 minutes saves four (16, 23, 27, 39), the slope at the mast three (16, 23, 35), and sight one (16). The 250 m, the lamp and the ice save none.

**The two numbers I would not make stricter:** 3.5 minutes instead of 4 loses 14, and 3 minutes loses 23. 300 m instead of 250 loses 12.

## Can the generator make a place?

| What it may do | Lost, of 40 | What it costs |
|---|---|---|
| Nothing | 8 | |
| Lay the marked way first, before the other ways | 8 | It saves nothing |
| **Fill snow at the foot of the climb. My pick** | **2** | At most about 2.6 m of snow, on 14 m in front of the wall |
| And straighten the wall there | 1 | The cliff line changes on about 40 m |

- **Why the foot:** on seeds 14, 16, 23, 27, 35 and 39 the snow before the wall is 22 to 29 degrees steep. My limit is 20.
- **This is filling, not cutting.** It is a snow drift against the wall. Art already makes drifts for a wall's foot.
- **I did not check the land after filling.** The mast stands above it, so its sight should not change.
- **It still searches for the crash spot.** It only needs fewer worlds.

## Seeds in one night

| Step | On 8 cores |
|---|---|
| One world, all its crash spots tested | About 55 seconds |
| 10 hours | About 650 worlds |
| **Good ones, 80%** | **About 500** |
| With snow filled at the foot, 95% | About 600 |

- The tests are measured on 40 worlds, while other programs used the computer too. The time for making the land is from LD-MARK-3.
- 500 seeds are enough for a first list. A week of nights gives over 3,000.

## The rule now

1. The crash rules as before. **The storm is at least 1.5 km away.**
2. The foot of the marked way is at most 4 minutes on foot, and at least 250 m straight. The way crosses no lake ice.
3. The mast stands 14 m behind the front of the wall and 10 m to one side of the notch. If that place fails, it may stand 8 to 16 m to the side and 12 to 20 m behind.
4. **Back stay:** the ground 15 m behind is 0 to 6 m higher. **Side stay:** its ground is level or up to 3 m higher, never lower. A stay that ends lower hangs in the air.
5. The ground at the mast's foot is at most 22 degrees steep.
6. At most 1.5 m of the mast is hidden from the crash. The lamp shows on at least 90% of the walk.
7. Of several good spots take the one with the shortest first walk.
8. No good spot: next seed. This runs on our side. The game ships the list.

**Gone:** the 45 minutes and the 4 minutes longer to the Watcher, the second spot, the cut, and the pilot's 1 by 1.4 m.

## The good worlds

| Seed | First walk, min | Straight, m | Storm, m | Mast file | Hidden of 16 m | Spots that pass |
|---|---|---|---|---|---|---|
| 1 | 2.6 | 290 | 2,162 | R3 | 0.0 | 1 |
| 2 | 3.4 | 308 | 1,750 | R3 | 0.0 | 7 |
| 3 | 2.3 | 256 | 2,117 | Level | 1.3 | 16 |
| 4 | 3.0 | 299 | 2,250 | Level | 1.1 | 1 |
| 5 | 3.6 | 345 | 1,587 | Level | 0.0 | 3 |
| 6 | 3.1 | 318 | 2,092 | Level | 0.0 | 2 |
| 7 | 3.0 | 269 | 1,697 | R3 | 1.0 | 2 |
| 9 | 2.6 | 277 | 1,739 | Level | 0.0 | 2 |
| 10 | 3.6 | 344 | 1,594 | R3 | 0.0 | 3 |
| 11 | 3.5 | 332 | 1,701 | R3 | 0.0 | 1 |
| 12 | 3.5 | 345 | 2,181 | Level | 0.7 | 1 |
| 13 | 3.0 | 301 | 2,090 | R3 | 0.0 | 3 |
| 17 | 2.4 | 264 | 1,544 | R3 | 0.0 | 3 |
| 18 | 3.6 | 341 | 1,534 | R3 | 1.1 | 1 |
| 19 | 3.6 | 365 | 2,243 | R3 | 0.5 | 4 |
| 20 | 2.9 | 281 | 1,721 | R3 | 0.0 | 7 |
| 21 | 3.3 | 338 | 1,907 | Level | 0.0 | 7 |
| 22 | 3.2 | 309 | 1,552 | R3 | 0.0 | 3 |
| 24 | 2.4 | 272 | 2,093 | R3 | 0.0 | 6 |
| 25 | 2.6 | 260 | 2,008 | R3 | 0.3 | 8 |
| 26 | 3.3 | 309 | 1,753 | R3 | 0.0 | 8 |
| 28 | 2.2 | 259 | 2,564 | Level | 0.0 | 21 |
| 29 | 2.9 | 289 | 1,753 | Level | 0.0 | 2 |
| 30 | 3.6 | 338 | 1,621 | Level | 0.0 | 3 |
| 31 | 3.3 | 300 | 1,819 | Level | 0.3 | 2 |
| 32 | 2.8 | 267 | 1,625 | R3 | 1.5 | 3 |
| 33 | 3.3 | 322 | 1,644 | R3 | 0.6 | 9 |
| 34 | 2.8 | 259 | 1,848 | R3 | 0.3 | 9 |
| 36 | 2.9 | 284 | 2,054 | R3 | 0.0 | 1 |
| 37 | 2.8 | 285 | 1,795 | Level | 0.0 | 7 |
| 38 | 3.1 | 297 | 1,509 | R3 | 0.0 | 3 |
| 40 | 2.9 | 255 | 1,711 | R3 | 0.5 | 3 |

**Six more with snow filled at the foot:** 14, 16, 23, 27, 35, 39. **Lost in any case:** 8 and 15.

Crash spot, place of the way, side of the mast and all numbers: `good_seeds.json`. All counts: `counts.txt`.

## For the director

**May the generator push a snow drift against the wall where the marked way goes up?** My pick: yes. He sees only snow, and six more worlds of 40 work.

## What I did not check

- Walking times are my formula (1.75 m/s), without deep snow or load.
- How any of these places looks from the crash. On seed 1 a hill stands behind the mast (LD-CLIFF-TEST-3). I did not count that here.

Scripts in `tools/level/ld_gen8`, in this order: `mark4.py` tests the spots, `mark4b.py` places the mast, `mark4_read.py` counts, `mark4_draw.py` draws.
