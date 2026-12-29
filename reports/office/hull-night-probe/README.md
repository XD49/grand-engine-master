# The hull night with the patrol on (30 December 2026)

**At his own place by the hull fire the patrol bites him all night. At the roofed spot with most steel nothing bites him, but he freezes.** No game number was changed; this is a measuring tool and three runs.

In every run he is held in place from 20:07 to 07:12, the fire is never fed, and his health is held at 100 (FORCED). So the bites are counted, not suffered. One run each, no window.

| | Seed 1, patrol off | Seed 2, patrol on | Seed 1, patrol on, most steel |
|---|---|---|---|
| Where he stands | his place, 1.3 m from the hull fire | his place, 1.3 m from the hull fire | under the nose, 3.0 m from the hull fire |
| First bite | none | 22:29, **2.0 real minutes** after the black lifted | none |
| Bites in the night | 0 | 325 | 0 |
| Most machines within 2 m at once | - | 4 (at 05:39) | 0 |
| Lowest "feels like" | 5.2 C | 5.5 C | -13.4 C |
| Lowest warmth | 100 | 100 | **0 at 03:11** |

A bite takes 14 health (`swarm.bite`), so the eighth kills him. On seed 2 the eighth came at 22:50, 21 game minutes after the first.

**Machines within 2 m of him, seed 2, average for each hour**

| 20 | 21 | 22 | 23 | 00 | 01 | 02 | 03 | 04 | 05 | 06 | 07 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 0 | 0 | 0.4 | 1.4 | 1.4 | 1.5 | 1.5 | 1.4 | 1.6 | 2.5 | 2.6 | 2.5 |

At the steel spot it is 0 in every hour. The machines did see him there, 6 times, and lost him 5 times. They came to about 2.6 m and no nearer.

## Not proven

- Why they stop at 2.6 m at the steel spot: whether steel closes the way or they lose sight of him first.
- That the steel spot is safe on another seed, or when he moves. It is one run.
- A night with the fire fed at the steel spot. It would be warmer; how much was not measured.
- What a real player does: he would shoot, move or feed the fire.

## The probe

`CrashWatch/Editor/CwProbeFireNight.cs`. `-cwPatrolOn` keeps the patrol and the search on, `-cwMostSteel` puts him at the roofed spot with most steel, `-cwSeed` picks the world. Without `-cwPatrolOn` both are now really off; before, the switch came too late. A run fails if they are not as asked. The runs' own lines are in `runs.txt`.
