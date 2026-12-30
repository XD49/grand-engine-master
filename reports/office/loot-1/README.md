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
- **On:** 300 forced kills leave 95 drops, no scrap and no `component`. All lie on the snow with a light in their rarity's colour, and at most 40 lie about.
- **Taking them:** wire is taken by standing on it. A lens stays when the pack is full and is taken when there is room. A killed charger leaves one chip.
- **In play:** the patrol came at him and 22 machines died by the real rifle. They left 8 drops; about 7 are due by the chances. All are things and amounts the table allows. Earlier runs: 4 from 22, 9 from 24 and 3 from 21.
- **Cost:** 40 lying drops take 0.045 ms a frame, measured alone on the PC. Drawing them takes about 0.1 to 0.3 ms at 1920 x 1080 (three runs).
- 257 of 257 tests of the tables, pack, core, loop and fire passed on 29 December.

## The light, from pictures (night, blizzard)

**Set to strength 0.05, reach 1 m** (`loot.light_strength`, `loot.light_range_m`; still office stand-ins). Strengths 0.05 to 0.3 and reaches 1 to 1.5 m were compared at 5 m. The first try was 1.2 and 3.5 m.

- **5 m:** a faint patch in the drop's colour, with the drop dark in the middle. White and blue are easy to tell apart. From 0.1 up the patch begins to look like a lamp; at 0.3 it is one.
- **12 m:** no patch, only two small sharp dots, one white and one blue.
- **40 drops round him:** faint patches in white and blue. They do not light the snow between them.

## The glint, from pictures

It is 0.07 m wide near him. Further off it grows in metres, so it is never drawn under 3 pixels wide at 1080 lines (`loot.glint_min_px`). It allows for the camera's angle, and at another screen height it keeps the same share of the picture. It keeps its strength to 30 m (`loot.glint_far_strength`) and is gone by 33 m. A slow twinkle takes up to 30 % of it, about once in 4 seconds, each drop on its own beat (`loot.glint_twinkle`).

Far off it has a white core with the drop's colour as the rim (`loot.glint_core`, 0.7 of its width; 0 = all colour everywhere). Near him, to 7.5 m, it is all colour. The core grows in from there to 20 m.

| From him | Width | On a screen of 1080 lines | Strength in the check, twinkle and all |
|---|---|---|---|
| 5 m | 0.07 m | 7.5 to 8.0 pixels | 75 to 97 % |
| 12 m | 0.07 m | 3.9 to 4.1 pixels | 73 to 100 % |
| 28 m | 0.11 m | 3.0 pixels | 70 to 100 % |
| 30 m | 0.11 to 0.12 m | 3.0 pixels | 68 to 86 % |

- **5 m:** all colour, one white and two blue. The colour reads at once.
- **12 m:** one white dot and two blue ones. The core is about one pixel, so they still read as blue.
- **28 m:** three small near-white points, equally easy to find, also the blue one in front of the distant fire. Close up in the picture the blue ones have a thin blue edge; in play he will hardly read the colour until he comes nearer.
- **40 drops, 14 to 30 m off** (home accepts it for now): scattered sparks, white and blue, sharp and without a glow. It is close to a string of lights along the slope, but the uneven places keep it from that. Strengths 0.7 and 0.4 at the far end look nearly the same with 40, and only make one drop harder to find. So it stays at 1.
- The twinkle was not watched moving: these are still pictures.

`loot.seen_m` stays 30.

## Known limit

Drops lying on the ground are not kept by a save. Home accepts this for now: the save belongs to step 10 of the plan. `SWITCHES.md` says so too.

## Not part of this job

- The head lamp and its recipe: home's Coder 5 builds them.
- `component` is not retired. With `loot.parts` on, no machine leaves one.

## For the director to look at

Kill small machines at night with the switch on. Can he see what fell, and tell its rarity, from where he shot? Is the pile of wire worth the walk?
