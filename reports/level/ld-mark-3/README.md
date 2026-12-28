# LD-MARK-3: the mast rule as a check on every new world

> **VOID as a rule, 24 December 2026.** The director rejected the closed cliff line and the planned ways ("too hand made"). Cold is the gate, cliffs come where the land makes them, and loot goes on cliffs. Kept for its numbers only. Do not build from this page.

Level Designer, 24 Dec 2026. A proposal. **Calculated on the real generator's land, seeds 1 to 40. Not the game. Nothing is built.**

> **This page is old. Do not build from it.** The Lead refused the 6 m cut (rule 5): the mast stands on the slope instead. The Watcher is no longer the goal of any trip, so the 45 minutes and rule 7 are dropped too. The list "Good worlds with my pick" is old. The new rule and the new list are in `../ld-mark-4`.
>
> **Corrections after the check:**
> - **With the storm at 1.5 km or more, the third row throws away 17, not 16.** The best spot of seed 8 lies at 1,452 m.
> - **The 2 m limit along the cliff costs worlds too.** With the back stay up to 6 m higher, 25 are thrown away at 2 m and 21 at 5 m. With 10 m behind and 5 m along it is 16.
> - **"With 3 m the count does not change" is true for my pick only.** With 1 m it is 27.
> - **The time in "How long it takes" does not fit rule 7.** Rule 7 compares all spots: 2.8 minutes on average, 8.5 at most. The 2 minutes stop at the first good spot.
> - **Sight and ground were tested at two different places.** LD-MARK-4 tests both where the mast really stands.
> - **"Land as it lies" measured the side stay in the wrong place,** on the edge and not beside the mast. Those rows throw away too many worlds.
> - **The "155 ways" check had no file behind it.** I took the line out.

**My answer:**
1. **The whole rule as ordered throws away 36 of 40 worlds.** That is too strict.
2. **My pick throws away 25 of 40.** The worst run is 7 bad worlds, so the 8th try works.
3. **The pick changes two things.** The generator cuts a level place for the mast, at most 6 m deep. And one passing spot is enough.
4. **Do not run the check while the player waits.** Run it once, on our side, and ship a list of good seeds.

![seeds](mark3_seeds.png)

## Faults first

1. **Even my pick loses more than half of the worlds.** The level ground for the mast is the reason. Without it 16 of 40 are lost.
2. **The check is slow.** One world takes about 2 minutes on one core with my script, and up to 8. Finding a good world takes about 6 minutes on average.
3. **40 worlds are few.** 25 of 40 can be anything from about 47% to 76% for all worlds.
4. **The land has points 9.8 m apart.** I cannot see rocks or small dips. The pilot's 1 by 1.4 m cannot be checked at all. On a cut level place he fits.
5. **6 m deep is a real cut in the hill.** It is about 23 m long and 26 m wide, 0 m deep at the front and 6 m at the back. I have not drawn it, and I have not looked at it from the crash.
6. **"Level" is my own number.** Along the cliff I allow 2 m up or down over the 15 m to the stay. With 3 m the count does not change.
7. **On two of the 15 good worlds the storm is nearer than 1.5 km:** 1,470 m on seed 5 and 1,420 m on seed 8. Today's search allows those spots, my wider one does not. If 1.5 km is a hard limit, 26 are lost.
8. **All of it stands on the closed cliff line,** which is not decided.

## What each limit costs

Each row adds one limit to the row above it.

| The rule | Worlds thrown away, of 40 | Worst run | Tries then |
|---|---|---|---|
| LD-MARK-2: at most 4 minutes, in sight, slightly wider crash rules | 14 | 4 | 5 |
| At most 45 minutes in all to the Watcher | 15 | 4 | 5 |
| **New 1:** no lake ice on the first walk | 16 | 4 | 5 |
| **New 2:** level ground for the mast, **cut at most 6 m deep (my pick)** | **25** | **7** | **8** |
| New 2, on the land as it lies | 32 | 12 | 13 |
| **New 3:** two spots pass, 20 m apart (on the land as it lies) | 36 | 19 | 20 |

**The three new limits, each alone on top of the 45 minutes:**

| Limit | Worlds it costs | What I think |
|---|---|---|
| No ice on the first walk | 1 (seed 2) | Keep. If he may walk round the ice it costs none, but he will not know that |
| Level ground for the mast, as the land lies | 16 | Too dear. Behind the cliff the ground rises 4 to 7 m in most places |
| Two spots, 20 m apart | 9 | Drop. See below |

**Why I drop the two spots:** the check runs on the finished land. If somebody changes the generator, all seeds are checked again. A place that is lost is then just one more seed thrown away. So the second spot protects nothing that the check does not protect.

I counted any two passing spots of one world. If the second must lie right beside the first, it costs 12 worlds, not 9.

## The mast's ground

The mast is 16 m tall here, with a stay along the cliff and one straight back, 15 m each.

| How deep the generator may cut | Worlds thrown away, of 40 |
|---|---|
| 4 m | 32 |
| **6 m** | **25** |
| 8 m | 22 |
| No limit | 16 |

- **A mast with one cloth** has only the stay along the cliff. On the land as it lies it throws away 24. That is as good as the 6 m cut, but he must see that cloth from the front.
- **A question for Art, through the Lead:** may the stay at the back be tied higher, on the slope? If it may be 6 m higher than the mast's foot, much of the cutting goes away. I do not know if the cloth then touches the ground.

## What the nearer storm costs the player

| | Storm at 2 km | Storm at 1.5 km |
|---|---|---|
| Straight walk from the crash to the storm, on that side | 19 min | **14 min** |
| Land he can use with the sled on that side (it stops 400 m before) | 1.6 km | **1.1 km** |
| Land lost within 2 km of the crash | None | **About 4%** |
| Worlds thrown away with my pick, of 40 | 34 | 26 |

- **It takes a slice off one side.** I did not check on every world that this side is not the Watcher's.
- **It takes away freedom:** on that side he meets the end of the world on the first day.
- **It saves 8 of 40 worlds.** I think that is worth it.

## How long it takes

One core, my Python script:

| Step | Time |
|---|---|
| Make the land | About 8 s |
| Find the cliffs on it | 27 s |
| Test one crash spot | 8 s |
| Spots in one world | 16 on average, from 1 to 62 |
| **One world, stopping at the first good spot** | **About 2 min, the slowest about 8** |

- **The game's own code should be faster.** I did not measure it, so I do not promise a number.
- **With my pick about 1 player in 1,000 would need more than 15 tries.** With the whole rule as ordered, more than 65.
- **So: make a list.** A machine on our side with 8 cores checks some thousand seeds in a day. A new game takes the next good seed from the list. Every player still gets his own world, and the start costs no time.
- **If a player types in his own seed,** the game needs an answer. Either it checks and says "no good place, next one", or it uses the best place it finds.

## The rule, for the generator

1. The crash rules as in LD-MARK-2, the slightly wider ones.
2. The mast is at most 4 minutes away on foot and at least 250 m straight. All 16 m show from the crash. The lamp shows on at least 90% of the walk.
3. That walk crosses no frozen lake.
4. From the crash over the mast to 300 m from the Watcher takes at most 45 minutes, and at most 4 more than by the best gate.
5. The mast gets a level place: 15 m along the cliff on the side away from the climb, and 15 m back. It is cut at most 6 m deep, and filled at most 2 m.
6. **Lay this way first,** then all other ways up.
7. Of several good spots take the one with the shortest way to the Watcher, then the shortest first walk.
8. No good spot: next seed.

**Good worlds with my pick:** 1, 3, 4, 5, 6, 8, 9, 16, 20, 21, 29, 33, 37, 38, 40. Seed 2 is thrown away.

## For the director

**May the generator cut a level place into the hill for the mast?** My pick: yes. He will only see a flat place at the top, as if somebody had chosen it.

## What I did not check

- The land after the cut: if the mast's whole length still shows, and how the back wall of the cut looks.
- Walking times are my formula (1.75 m/s) and 1.5 minutes for the climb.
- The ice is counted on the shortest way. If he walks straight at the mast instead, one more world is lost (seed 29).

Scripts: `tools/level/ld_gen8/mark3.py` tests, `mark3_read.py` counts, `mark3_draw.py` draws. All counts: `counts.txt`.
