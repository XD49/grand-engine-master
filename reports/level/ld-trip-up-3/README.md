# LD-TRIP-UP-3: the first trip on Systems' wind curve

**Counted on the new 8 km land, on 1 m ground. It is not in the game yet. The curve is not yet decided.** Nobody has played it.

**The answer: nothing has to move because of the curve.** LD-TRIP-UP-1 version 2 already used it: wind as today to 20 m, then 0.05 m/s more for each metre, up to 50 m, then flat. The pilot and the wreck already stand at the heights Systems asks for, on all 40 seeds.

## Faults first

1. **A windy day (2 m/s) is hard at my proposed place on seed 2.** He reaches the wreck with no warmth and 42 health. At today's place he has 63 warmth.
2. **If the wind did not stop growing at 50 m,** a windy day would kill him before the wreck at my proposed places on seeds 2 and 3. So the flat part of the curve matters.
3. **If it grew twice as fast (0.1),** he would reach the proposed place on seed 2 with no warmth, even on a calm day.
4. **Without any growth the suit is no longer needed** on seeds 1 and 3: he reaches the wreck alive in made clothes. On seed 2, today's place, he dies at 16:43, just as he arrives.
5. The minutes are a guess: about 1.75 m/s on the flat, slower uphill, no deep snow.

## Where they stand, metres above the crash

| | Seed 1 | Seed 2 | Seed 3 | Systems asks |
|---|---|---|---|---|
| Pilot with the suit | 36 | 37 | 25 | 45 or lower |
| Wreck, today's place | 81 | 89 | 105 | 80 to 110 |
| Wreck, proposed (LD-WRECK-SEEN-1) | 81, same | 83 | 94 | 80 to 110 |

## How the trip changes with the curve

Calm day, start at 07:00 in made clothes. "Dies" is without the suit.

| Curve | Seed 1 | Seed 2, today | Seed 2, proposed | Seed 3, today | Seed 3, proposed |
|---|---|---|---|---|---|
| **Systems, 0.05 to 50 m:** warmth at the wreck | 92 | 81 | 35 | 76 | 62 |
| without the suit | dies 13:43 | dies 15:38 | dies 12:01 | dies 14:25 | dies 12:40 |
| windy day: warmth at the wreck | 52 | 63 | 0, health 42 | 71 | 37 |
| **No growth:** without the suit | lives | dies 16:43 | lives | lives | lives |
| **Gentle, 0.03 to 70 m:** without the suit | dies 13:56 | dies 16:04 | dies 12:25 | dies 14:34 | dies 12:54 |
| **Steep, 0.1 to 35 m:** warmth at the wreck | 72 | 65 | 0, health 83 | 76 | 62 |
| **Grows to +2.4 at 68 m,** windy day: warmth at the wreck | 15 | 0, health 79 | dies 12:14 | 0, health 90 | dies 13:28 |

So Systems' curve is the one I would keep. The gentle one also works, and is a little kinder on seed 2 on a windy day: 82 health, not 42.

## To repeat

`tools/level/ld_gen8/trip1.py` with `P` set to (growth per metre, start height, top). The places come from `land1m.py` and `wreck_seen.py`. The 1 m land files are not in the repository.
