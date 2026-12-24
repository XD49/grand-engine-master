# LD-CLIFF-3: the cliff line on the round 8 km land, six seeds

Level Designer, 24 Dec 2026. For the Lead and the Checker. **Planning only. Nothing is built.** The land is the real generator's. The line, the gates and the ways up are my rule, run by a script.

**The answer: the rule works on all six seeds.** Three gates come 7-11 minutes from the crash, and the first way up by hand is 251-313 m away. Both versions of LD-CLIFF-1 question 1 are ready. **My pick stays the closed line.**

![Seed 1](cliff8_seed1.png)

The other maps: [seed 2](cliff8_seed2.png), [seed 3](cliff8_seed3.png), [seed 4](cliff8_seed4.png), [seed 5](cliff8_seed5.png), [seed 6](cliff8_seed6.png). Each map shows both versions. The gates, the ways up and the longest walk round on it belong to the closed one.

## Faults first

1. **The ground still does not fit the pieces.** It changes by more than 0.5 m on 52-61% of the joins. Art's step piece alone does not solve that: 526-639 places on each map would need one. The ground must be shaped to the pieces, as LD-CLIFF-2 asks.
2. **A hand way fits on only 10-15% of the line.** The snow cone alone fits on 48-60%. The dip behind the notch and five pieces in one straight row take the rest away.
3. **The longest walk round is 55-98 minutes.** It is always far out, on seeds 1, 2, 3, 4 and 6 near the storm. A fourth and fifth gate help on seeds 1, 2, 3 and 6, not on 4 and 5.
4. **On seed 1, 10% of the line has land above it that no gate leads to.** On the other seeds it is 0-4%.
5. **It is a lot of rock:** 2,231-2,738 columns, about 6-7 million triangles on the whole map. The far version is still to come from Art.
6. **The two sled ramps of LD-MAP8-1 are not in these numbers.** They will cut the line in more places.

## The closed line, 3 gates

| Seed | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|
| Line length | 17.6 km | 20.9 km | 18.8 km | 21.7 km | 19.9 km | 19.8 km |
| Columns of three pieces | 2,231 | 2,652 | 2,379 | 2,738 | 2,527 | 2,511 |
| Of them corners | 28% | 25% | 28% | 23% | 28% | 25% |
| Places that need a step | 636 | 639 | 528 | 607 | 526 | 634 |
| Line's height over the crash | 25 m | 34 m | 24 m | 26 m | 37 m | 21 m |
| Gates, minutes from the crash | 8, 8, 9 | 7, 7, 11 | 7, 7, 8 | 7, 8, 9 | 7, 8, 9 | 7, 7, 10 |
| **Hand ways** | 11 | 15 | 12 | 12 | 12 | 10 |
| Of them within 1.5 km | 9 | 11 | 11 | 8 | 8 | 7 |
| Nearest one | 286 m | 265 m | 251 m | 295 m | 313 m | 276 m |
| **Longest walk round, on foot** | 73 min | 65 min | 65 min | 73 min | 55 min | 98 min |
| Typical walk round, on foot | 24 min | 26 min | 22 min | 34 min | 26 min | 23 min |
| Longest, if he knows every hand way | 31 min | 31 min | 16 min | 26 min | 23 min | 33 min |
| Longest with 5 gates, on foot | 47 min | 41 min | 50 min | 73 min | 55 min | 39 min |

"Walk round" is from the foot of the cliff to the ground right above it, one way.

## The two versions

"Open" means: at one place near the crash the mountain comes down as a slope he can walk, 350-520 m wide. Two gates are added, so both versions have three ways up on foot.

| Seed | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---|---|---|---|---|---|
| Open slope, minutes from the crash | 5 | 9 | 4 | 4 | 3 | 6 |
| First gate if closed | 8 | 7 | 7 | 7 | 7 | 7 |
| Hand ways if open | 11 | 14 | 11 | 15 | 12 | 11 |
| Longest walk round if open | 73 min | 62 min | 67 min | 79 min | 54 min | 75 min |
| **Land above where climbing saves 5 min or more: closed** | 42% | 51% | 48% | 49% | 38% | 35% |
| **The same: open** | 25% | 48% | 35% | 39% | 26% | 21% |

The last two rows count land within 2 km of the crash.

- **The open slope takes away reasons to climb,** on every seed.
- **It barely helps the far walks.** Only seed 6 gets clearly better, from 98 to 75 minutes.
- **On seed 2 it is not even the quickest way up.** The first gate is nearer.

## The rule, changed for this land

1. **The lowest eighth is counted only on land more than 800 m inside the storm edge.** The outer 800 m sink towards the storm. If they counted, the line would drop to 10 m or less over the crash, and on seed 6 below it.
2. **In that outer strip the line runs straight out to the storm.** So he cannot walk round the end.
3. **No gate and no hand way in the last 400 m before the storm.**
4. **The line wanders a quarter as much as in LD-CLIFF-1,** as LD-CLIFF-2 asked.
5. **A hand way needs all of this:** a foot of 20° or less, level within 2 m over 16 m, dry ground, 35° or less behind the notch, two plain pieces on each side in one straight row. They stand 450 m apart, nearest the crash first.
6. **A gate needs a slope of 22° or less.** Gates stand 900 m apart.

## What I guessed, and what is not checked

- **My guesses:** 20°, 22°, 35°, 450 m, 900 m, and the 350-520 m width of the open slope.
- **Walking time is a formula:** 1.75 m/s on flat ground, slower uphill. Snow depth, load and wind are not in it.
- **The land data has one height every 9.8 m.** A step or a dip smaller than that does not show. So the number of steps is an estimate.
- **Nobody has walked or climbed any of this in the game.**

## For the director (still the question from LD-CLIFF-1)

**Is the line closed, or is there one open mountain foot near the crash?** My pick: **closed**. The first gate is only 7-8 minutes away, so he is not shut in, and climbing stays worth it.

Scripts: `tools/level/ld_gen8/cliff8.py`, `cliff8_draw.py`.
