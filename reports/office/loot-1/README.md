# LOOT-1 step 2: one drop table for machines

Switch: `loot.parts`, **OFF**. Off is today's drops (machine scrap, 1 kill in 5). How to turn it on: `reports/gate/SWITCHES.md`.

## What it does when on

A killed machine asks two tables what it leaves. The things fall on the snow, each with a small light in its rarity's colour, and he takes one by walking over it. A full pack leaves it lying.

- `Tables/drop_lists.csv`: which machine rolls which list, and how often.
- `Tables/drops.csv`: what is in a list, the weight of each thing, the least and most of it.

| Machine | Chance | Leaves |
|---|---|---|
| small | 1 in 5 | 2 to 4 wire, or 1 to 3 moving parts |
| small | 1 in 15 | 1 power cell |
| small | 1 in 20 | 1 chip or 1 lens |
| charger | always | 1 chip or 1 lens |

To move a thing to another list or chance, change its row. No code knows a thing or a machine by name. The amounts 2 to 4 and 1 to 3 are office stand-ins, and so are the light's rows (`loot.*` in `numbers.csv`).

## Proven (30 December)

By `gate.txt`, in the crash world, seed 1, no window. The planted fault (`gate_red.txt`) fails as it should.

- **Off equals today:** 300 forced kills leave 40 machine scraps, the count of the old rule for the same draws, and nothing new is made.
- **On:** 300 forced kills leave 98 drops, no scrap and no `component`. All lie on the snow with a light in their rarity's colour, and at most 40 lie about.
- **Taking them:** wire is taken by standing on it. A lens stays when the pack is full and is taken when there is room. A killed charger leaves one chip.
- **In play:** patrol machines came at him and died by the real rifle in two runs, 24 and 21 of them. They left 9 and 3 drops, about 7.6 and 6.7 due. All are things and amounts the table allows.
- **Cost:** 40 lying drops take 0.024 ms a frame, measured alone on the PC. Drawing them takes about 0.3 ms at 1920 x 1080 (5.70 to 5.98).
- 257 of 257 tests of the tables, pack, core, loop and fire passed on 29 December.

## The light, from pictures (night, blizzard)

**Set to strength 0.05, reach 1 m** (`loot.light_strength`, `loot.light_range_m`; still office stand-ins). Strengths 0.05 to 0.3 and reaches 1 to 1.5 m were compared at 5 m. The first try was 1.2 and 3.5 m.

- **5 m:** a faint patch in the drop's colour, with the drop dark in the middle. White and blue are easy to tell apart. From 0.1 up the patch begins to look like a lamp; at 0.3 it is one.
- **12 m:** no patch, only two small sharp dots, one white and one blue.
- **28 m:** two dots so faint in this fog that he must know where to look.
- **40 drops together:** this picture was taken at 0.1, where the near ones light the snow like a row of lamps. At 0.05 it was not taken.

The glint is a ball 0.07 m wide at every distance:

| From him | On a screen of 1080 lines | Strength left after the 30 m fade |
|---|---|---|
| 5 m | 7.5 to 7.7 pixels | 100 % |
| 12 m | 3.8 to 3.9 pixels | 100 % |
| 28 m | 1.8 pixels | 17 to 19 % |

`loot.seen_m` stays 30.

## Known limit

Drops lying on the ground are not kept by a save. Home accepts this for now: the save belongs to step 10 of the plan. `SWITCHES.md` says so too.

## Not part of this job

- The head lamp and its recipe: home's Coder 5 builds them.
- `component` is not retired. With `loot.parts` on, no machine leaves one.

## For the director to look at

Kill small machines at night with the switch on. Can he see what fell, and tell its rarity, from where he shot? Is the pile of wire worth the walk?
