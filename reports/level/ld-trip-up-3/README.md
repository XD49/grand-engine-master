# LD-TRIP-UP-3: the first trip on the approved wind curve

**Counted on the new 8 km land, on 1 m ground. It is not in the game yet, and nobody has played it.** The wind curve is approved (SYS-COLD-GATE-1 version 2).

**The answer: with the wreck soonest from the pilot, 27 of 40 seeds work in one day. All 40 work in one day or two.** With today's wreck place only 14 work in one day.

![The first trip](first_trip.png)

## Weak points first

1. **"80 to 110 m" and "soonest from the pilot" do pull against each other.** They do not break each other: all 40 seeds have a place that obeys both. The price is in the next part.
2. **On seeds 19, 24, 32 and 38 he freezes on the way home if he does not stay the night.** Today's place has 8 such seeds.
3. **On seeds 22 and 23 the night in the wreck kills him** if he keeps all but two pieces of wood until 20:00. He freezes before that. Both seeds work in one day, so he must go home, or light the fire sooner.
4. **He arrives colder.** The middle warmth at the wreck is 61, and 84 at today's place. The walk after the pilot is shorter, so the suit has less time to warm him.
5. **On a windy day (2 m/s) seed 2 is hard:** he arrives with no warmth and 42 health. Nobody dies on the way up on any seed.
6. **If the pilot's suit is torn (SYS-CLOTHES-CRAFT-1, not decided), going straight on does not work on any seed.** On 18 of 40 he dies before the wreck. On the rest he dies on the way home.
7. The walking minutes are a guess: about 1.75 m/s on the flat, slower uphill, no deep snow.

## Do the two rules fight?

This is the soonest good ground from the pilot, by height. Middle of 40 seeds, all other rules the same. The need for the suit is not checked here.

| Height of the wreck | Minutes from the pilot | Minutes from the crash |
|---|---|---|
| 45 to 60 m | 1.0 | 4.7 |
| 60 to 80 m | 2.4 | 6.0 |
| **80 to 110 m** | **4.9** | **7.8** |
| 110 to 140 m | 6.9 | 10.2 |

- **The height costs about two and a half minutes of walking after the pilot,** against 60 to 80 m.
- **Soonest from the pilot means farther from home.** The way home is 8.0 minutes, and 6.3 from today's place.
- **I would keep both rules.** The height makes the suit needed. The near place gives more seeds the trip in one day.

## Seeds 1 to 3 in full

Start 07:00 in made clothes, calm day, one minute at the pilot and one in the wreck.

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Pilot with the suit, above the crash | 36 m | 37 m | 25 m |
| Wreck, above the crash | 81 m | 83 m | 94 m |
| Minutes: crash to pilot, to wreck, home | 4.0, 6.3, 6.0 | 4.9, 3.2, 7.4 | 4.3, 5.4, 9.4 |
| At the wreck | 13:47, warmth 92 | 12:27, warmth 35 | 13:26, warmth 62 |
| Home the same day | 17:59 | 17:30 | **20:23, after dusk, alive** |
| A night in the wreck, then home | works | works | works |
| Windy day, at the wreck | warmth 52 | **warmth 0, health 42** | warmth 37 |
| Latest start from the crash | 12:06 | 13:27 | 12:33 |
| Without the suit | dies 13:43 | dies 12:01 | dies 12:40 |

Seed 1's wreck stays where it was. On seeds 2 and 3 it moves (LD-WRECK-SEEN-1).

## All 40 seeds

| | Today's place | Soonest from the pilot |
|---|---|---|
| Reaches the wreck alive, also on a windy day | 40 | 40 |
| **One day: home before dusk (19:00)** | **14** | **27** |
| Home after dusk, alive | 18 | 9 |
| Freezes on the way home | 8 | 4 |
| **Two days: a night in the wreck, then home** | **40** | **38** |
| Works in one day or in two | 40 | 40 |
| Two days the other way: pilot and home, then the wreck and home on day two | 36 | 35 |

- One day works on: 1, 2, 5 to 12, 15 to 18, 21, 22, 23, 25, 28, 29, 30, 33, 34, 35, 37, 39, 40.
- The last row is Systems' idea with the bench. It fails on 19, 24, 31, 32 and 38: he comes home after dusk, but alive.

## Kept from the first version: other curves I tried

Systems' curve is approved now. This table only shows why it is a good one.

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

## To repeat

`tools/level/ld_gen8/trip1.py` counts one trip, `trip3.py` the 40 seeds, and `trip3_draw.py` draws the picture. All numbers are in `trip_40.json`. The 1 m land files are not in the repository.
