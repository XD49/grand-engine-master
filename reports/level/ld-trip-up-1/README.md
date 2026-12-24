# LD-TRIP-UP-1: the first trip up

**Counted on the new 8 km land, which is not in the game yet.** The pilot, the mast and the small wreck have places only there.

Crash, then the pilot with the suit and the mast, then the small wreck with ten pieces of wood and a worn light gun. Counted with Systems' cold rules, not played.

**Taken as true, not yet answered by the director:** the mast stands beside the pilot, the first finds lie on open low ground, and a seed with no rock near the crash is all right. These are the Lead's picks.

## Faults first

1. **Going up and home in one day works on seed 1 only.** Seed 2 needs 29.6 minutes and seed 3 needs 25.9. The day has 20, and he dies in the dark on the way home. My earlier page said one day is enough. That was wrong, and the Checker found it.
2. **On seed 2 the pilot and the wreck lie on opposite sides of the crash.** He walks 14 minutes from one to the other, back past the crash. He must leave by 07:45, or it is dark before he reaches the wreck.
3. **He may never find the wreck.** On seeds 2 and 3, 0 to 15 parts in 100 of it come through the day fog, from the crash or from the pilot. On seed 1 it is 35 to 39. Nothing else tells him that it is there.
4. **If he walks 30% slower, as in deep snow, seed 2 kills him before he reaches the wreck.** On seed 3 he arrives at 22:00 with half his health.
5. **On seed 1 ten pieces lit on arrival kill him.** The fire is out before morning, and he dies at 04:21. He must keep most of the wood for the night.
6. **It starts in made clothes, with full warmth, at 07:00.** Making the clothes comes before, and is not counted.

## Seeds 1 to 3

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Crash to pilot | 4 min, 36 m up | 4 min, 34 m up | 4 min, 25 m up |
| Warmth at the pilot, made clothes | 82 | 83 | 91 |
| Pilot to wreck | 6 min, 81 m up | 14 min, 80 m up | 11 min, 86 m up |
| He reaches the wreck at | 13:38 | 18:14 | 16:37 |
| Warmth there, in the suit | 91 | 87 | 75 |
| Lowest warmth on the way, suit | 66 | 69 | 75 |
| The same on a windy day (2 m/s) | 17 | 18 | 67 |
| Leaves the crash by, at the latest | 12:15 | 07:45 | 09:15 |
| Without the suit | dead 13:41 | dead 16:55 | dead 15:28 |
| Wreck to home | 6 min | 10 min | 9 min |
| **Up and home in one go** | **18.1 min, home 17:51** | **29.6 min, dies 22:30** | **25.9 min, dies 22:41** |
| **Night in the wreck, home next day** | lives | lives | lives |

Sheets: [seed 1](trip_seed1.png), [seed 2](trip_seed2.png), [seed 3](trip_seed3.png).

![Seed 1](trip_seed1.png)

## Where he needs a fire

- **On the way up, by day: nowhere,** on these three seeds, calm or windy.
- **In the wreck at night: always.** With no wood he dies between 20:55 and 22:11.
- **The ten pieces are enough on all three seeds, if he makes two fires:** two pieces when he arrives, eight at 20:00. He then keeps full health and walks home warm in the morning.
- He sleeps on the bed inside. I counted the usual wind side and the worst one, and both are safe.

## All 40 seeds

- **Three have no wreck place:** 17, 19 and 32. My rule wants flat dry ground 80 to 110 m up that he can reach and leave warm in the suit. It finds none there.
- **On seed 27 he dies on the way from the pilot.** The shortest way climbs over 109 m.
- **On the other 36 he reaches the wreck before dark,** if he starts at 07:00. He gets there after 8 to 20 minutes, 14.6 on the middle seed.
- **Only 8 let him go up and home in one day:** 1, 8, 10, 12, 28, 30, 31 and 34. On 19 other seeds he dies on the way home.
- **On all 36, two pieces and then eight keep him alive.** Seed 10 is the hardest, with 31 health left.
- **Ten pieces lit at once kill him on 13 seeds,** and on 21 with the wind on the bad side.
- **30% slower, he dies before the wreck on 12 seeds.**

## What this means

- The trip is a two-day trip on most seeds. I think that is good: the wood in the wreck then has a clear use, and the night up there is the event.
- But the game must show him that he should stay. By 16:37 or 18:14 the light is going, and home is 9 or 10 minutes away.
- The pilot and the wreck are placed by a rule about walking time and clothes. LD-CLIFF-FREE-1 says how. Whether that is all right is a question for the Lead.

## What is a guess

- His speed (2.18 m/s on firm ground, slower on slopes), one minute at each place, and a full warmth at the start.
- Systems' wind curve above 20 m, and the suit's +9.
- The ground is on 9.8 m cells. Creeks and small banks are missing, so the real ways are a little longer.
- How far the mast's lamp carries in fog. A third of the mast itself comes through from the crash.

## For the others

- [trips.json](trips.json): every seed, with ways, clock, warmth and nights.
- To repeat, in `tools/level/ld_gen8/`: `free1.py`, `free2.py`, then `trip1.py` and `trip1_draw.py`.
