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

## Proven (29 December, no picture drawn)

- With trunk `e8887fb9b` merged in (29 Dec): 257 of 257 tests of the tables, pack, core, loop and fire passed, and the check below passed again.
- The check passed (`gate.txt`): off, 300 forced kills leave 40 machine scraps, the count of the old rule for the same draws, and nothing new is made. On, they leave 97 drops and no scrap; all lie on the snow with a light in their rarity's colour; at most 40 lie about; a killed charger leaves one chip; wire is taken by standing on it; a lens stays when the pack is full and is taken when there is room.
- The red run (`gate_red.txt`) fails as it should.

## Not proven

- A small machine of the patrol killed in play: none was alive in the check, so its kills were forced through the same code. The charger's kill was real.
- How the light looks, and whether it reads through fog.
- Drops are not kept by a save.
- What it costs in play with many drops.

## Not done, waiting for the Office Lead's answer

- The head lamp recipe (1 lens, 2 wire, 2 cloth) is in Coder 3's file, and there is no head lamp item yet.
- Retiring `component` touches files of the Office Coder and Coder 6.

## For the director to look at

Kill small machines at night with the switch on. Can he see what fell, and tell its rarity, from where he shot? Is the pile of wire worth the walk?
