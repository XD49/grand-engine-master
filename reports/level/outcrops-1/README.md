# OUTCROPS-1: rock in the dead forest, and what lies at its foot

Counted on the game's own 12 km land (trunk-next 67923c3d4), outside Unity. Page only. The pictures are drawn by my tool and are not the game.

## Faults first
1. **I may be answering about the wrong rocks.** The land's net has 10 m cells, so its smallest rock face is about 20 m tall. If the director meant rocks of 3 to 8 m, those are Art's cover rocks near the wake spot. They are models, not land, and this finder does not see them. They would need their own row, "near a cover rock group". Ask which ones, with one still of each.
2. **From 100 m an outcrop does not read as a landmark.** In calm air it is a pale hill with a grey band behind the trunks. In snowfall only its upper edge is left. The find at its foot is not seen at all: loot shows through fog from 30 m.
3. **There is not always one near the start.** On seed 2 the nearest is 1231 m away, on seed 19 it is 812 m.
4. **The find does not lie against the rock.** Level ground starts a middle of 42 to 49 m from the bare face.

## What counts as an outcrop
| Rule | Number | Why |
|---|---|---|
| Steepness | joined ground of 42 degrees or more | the game draws rock from 36 and bare rock from 46 |
| Size | 30 to 150 m corner to corner | longer is a cliff of the land |
| Height | its top 8 m or more over its own foot | in practice 20 m or more |
| Place | more than half of it in dead forest | |
| Joined | two nearer than 60 m count as one | stand-in |

I first tried "a top that stands over its surround". It found hilltops, not rocks, so I dropped it.

## How many
| Seed | Outcrops | Height, middle (range), m | To the next one, middle, m | From any forest spot to the nearest, middle / worst, m | From the new start, m |
|---|---|---|---|---|---|
| 1 | 58 | 53 (27 to 82) | 274 | 312 / 2051 | 317 |
| 2 | 37 | 59 (26 to 88) | 514 | 478 / 5079 | 1231 |
| 4 | 45 | 54 (20 to 86) | 325 | 415 / 1844 | 245 |
| 7 | 36 | 54 (29 to 74) | 333 | 471 / 4963 | 373 |
| 19 | 43 | 46 (20 to 84) | 382 | 402 / 2756 | 812 |

On 50 seeds: 24 (seed 37) to 60 (seed 18), middle 38.

## Which get a find, and what
- Of those with level ground at the foot, the seed picks **two in three**. This share is a stand-in.
- Each takes the rarest kind that its spacing allows: dead machine 200 m, then crate 150 m, then soldier 90 m.
- The machine is drawn in 34 % and the crate in 60 % of the tries. These are stand-ins too.
- It lies on the nearest level spot, on the side away from the wind where there is a choice.
- Nothing is tied to the first wreck and nothing is placed by hand.

| Seed | Dead machine | Crate | Soldier | With a find | Nothing: no level foot | Nothing: the seed says no |
|---|---|---|---|---|---|---|
| 1 | 10 | 11 | 8 | 29 of 58 | 12 | 17 |
| 2 | 9 | 7 | 5 | 21 of 37 | 6 | 10 |
| 4 | 5 | 10 | 8 | 23 of 45 | 9 | 13 |
| 7 | 7 | 8 | 5 | 20 of 36 | 5 | 11 |
| 19 | 8 | 10 | 5 | 23 of 43 | 9 | 11 |

- **No bush row at rocks.** A bush is food, not a reason for a dead man to stop there. That is my choice.
- **No thaw site row either.** What he can thaw here is the frozen soldier or the crate. A separate thaw site would be a new kind: his call.
- **Luck already does part of it.** With today's rows and no outcrop rule, about half of the outcrops have some find within 60 m (my copy of the fill, 50 seeds). The rule makes it dependable; it does not start from zero.

## For the office: what the placement system needs
1. A land fact "outcrop", computed when the land is made: the rock's cells and its level foot.
2. Three rows (machine, crate, soldier) on that fact, placed above the ordinary rows.
3. A "same kind as" link, so an ordinary soldier still keeps 90 m from an outcrop's soldier, also when finds return.

## How it reads from 100 m
| Weather | Fog at 100 m, low ground | What he sees |
|---|---|---|
| Calm | about 60 % | a pale hill, a grey band, trunks in front |
| Snowfall | about 99 % | only the upper edge, because the fog thins with height |
| Blizzard | gone at 30 m | nothing |

**My proposal:** let the find itself carry the sign, not the rock. A dead machine is the only one of the three big enough to work from outside 30 m. For crate and soldier something dark and upright beside them would do it. That is a job for Art and it is not decided.

## Pictures (home PC, not in git)
`D:/Game Dev/Dopamine Factory/reports/lead/outcrops-1/`: `outcrops_seed1.png`, `2`, `4`, `7`, `19`, and `outcrop_in_fog.png` (seed 1; trunks are rough stand-ins, their width is not matched between the four views).

Data: `outcrops.json` (five seeds, every outcrop), `outcrops_50.json` (counts). Tools: `tools/level/ld_gen8/outcrops.py`, `outcrops_draw.py`, `outcrops_fog.py`.
