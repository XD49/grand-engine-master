# HAUL-MERGE-1: survival/haul-weight-1 (217ea04cb) merged into the trunk line

Office Coder, 29 Dec. Merge commit `0c5918e1c` on top of the thing table (`17271da41`), and `de1996abc`, a read-only measure tool for the fire. Home confirmed the whole branch, everything new off as built; the Office Lead decided drops at 1.6 within home's terms.

## What came in

The whole branch, 19 commits: HAUL-WEIGHT-1, THINGS-1, WEIGHTS-1, FIRE-WORDS-SHOW-1, FIRE-SHADOW-RANK-1, SMALL-DROPS-LOOK-1.

| Switch or row | Setting | |
|---|---|---|
| `haul.by_weight` | 0 in numbers.csv | the playground sets it to 1 itself |
| `haul.camera`, `haul.look_back` | 0 | off |
| `fire.shadow_brightest` | 0 | off |
| `fire.words` | off | no words with or without F12, as on the trunk |
| `drops.stick`, `drops.kindling` | 1.6 | the director's decision of 29 Dec; 1 = the thin look |
| `drops.stone` | 1 | as before |

The densities (`haul.*_kg_m3`) stay in numbers.csv for now. They move to the MATERIALS table in the one-weight step, so they end up in one place.

## The one conflict

`GrandEngine/Assets/_Survival/FireScene/WoodFireRig.cs`, lines 189 and 190. Both sides are kept:

- line 189, the branch: `new WoodDraw(..., StoneKind())`, a third draw kind for hauled rock, ore and metal pieces;
- line 190, the trunk: `FireRocks.Hook(W)`, the cobbles round a fire, which are items, not wood pieces.

They do not draw the same stones. The auto-merged `WoodFire.cs`, `FireSceneSheetRows.cs`, `ItemsRig.cs`, `PlaygroundWorld.cs` and `reports/gate/SWITCHES.md` were read by eye: both sides are there.

## Seen with no switch thrown (sent to home before the push; home agreed)

1. Crash world: sticks and kindling are drawn 1.6 times thicker (`drops.stick`, `drops.kindling`).
2. Playground: hauling by weight is on there, with one pack. The playground's own test pack stands down beside the world's rigs, and "nothing there to take" no longer shows near the hauling yard.
3. Not seen until something new happens: clothes and an ammo box as loot rows, laid only when the bench makes them. Hauled rock, ore, metal, plate and glow scrap pieces never take heat.

## Does 1.6 move the fire?

The fat look adds the extra radius to every gap the fire counts (`WoodFire.ExtraR`). The bodies grow by the same amount (`WoodBodies.cs:26` RadiusM = `WoodFireRig.VisR`, and the pieces lying about are rested again, `DropsLook.cs:29`). So for pieces that rest by their bodies, the fire's gap is the real surface gap, thin or fat. This stays as it is.

Measured with `Loop/Editor/FatFireMeasure.cs`: the fire run alone, wind 2 m/s, steps of 0.5 s, drops 1 against 1.6.

| Fire | Hours | Heat | Catching |
|---|---|---|---|
| The fire tests' standard pile (`FireOf(4, 3, 2)`), calm | 0.66 h both | 4.835 kWh both | all lit at the start |
| The same, wind 2 m/s | 0.56 h both | 4.835 kWh both | all lit at the start |
| Small start (6 kindling, 6 sticks, 2 logs), laid touching | 0.73 h both | 2.283 kWh both | up to one step later at 1.6 (ten of fourteen pieces) |
| The same, at the thin centres | 0.73 h both | 2.283 kWh both | the same in every piece |
| Loose scatter, gaps 2 to 10 cm beside a burning lay | | | two of eight pieces one step sooner at 1.6; all eight catch either way |

A step is 0.5 s, so the real size of the shifts is not known more finely than that. The same pieces catch, nothing new catches or fails to, and the hours and the heat are the same.

## Proof

- Full gate on `de1996abc`: GATE GREEN, 799 tests run, 791 passed, 0 failed, no failure outside the baseline; the fat-fire measure ran as a gate step.
- Sheet dumps, no switches, all, three: against the thing table only the 35 new rows and the new switch `fire.shadow_brightest` (0). No existing row changed.
- Thing dumps, all seven GREEN to run, compared with the thing table (`e58819d0e`):
  - Crash world (no switches, all, three) and plain loop (no switches, all): one new object only, `ItemTable(Clone)`, a runtime copy of the item table with today's 15 rows plus `clothes` and `ammo_box` (the merge's loot rows, `ItemsRig.Loot`). Nothing existing changed.
  - Playground (no switches, all): the one pack. The playground's own test pack kinds (cobble 5, kindling 20, metal 5, stick 10, stone block 5) are gone. The HUD's pack is now the world's pack: its 70 stacks are line for line the world pack's, so twig reads 20 where the test pack said 5, and the world pack is no longer listed twice. This is the "one pack" item home agreed to.

## Known gaps

- The densities are still in numbers.csv (one-weight step).
- The fire's own thickness and fuel do not follow the fat look yet. The director decided the fat stick burns longer; that comes as `fire.fat_sticks`, the first commit of one weight.
