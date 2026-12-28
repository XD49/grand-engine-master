# SMALL-DROPS-LOOK-1: fatter sticks, kindling and stones; and the two rock sizes

Branch `survival/haul-weight-1`. Built for the playground. The play world keeps today's look: `drops.step` is 0 in numbers.csv.

## Weak points first

1. **Nobody has seen it.** Every run was without a graphics card. The stills and the walk clip have their own run ready (`LoopTools.DropsStills`), which has never been run.
2. **Whether fat alone stops the broken pixels is not known.** The fade, the clumps and the lower contrast are not built: they wait for the stills.
3. **The body grows with the look.** What he grabs is as thick as what he sees, so a pile of sticks stands higher and takes more room.
4. **A big bundle of sticks in a fire hardly changes.** It already draws thicker than one stick; it only grows if the fat stick would be thicker than it.
5. **Seen while testing, older than this work:** with a hand rock close to a stick, F can take the rock although the crosshair is on the stick. The rule compares two near-equal numbers. Not changed.
6. **The hand rocks count as rock by kg only through `HaulStock`.** Laying one on the sledge or in a fire ring is not built.
7. **The river itself has no big rocks yet.** The big rock exists as the playground's grey boulder; placing it along the river is world work.

## The pick

Step 1 (x1.6) is my pick and what the playground starts with. Step 2 (x2.2) makes a stick 9 cm across, as thick as a young tree.

| Row in numbers.csv | Value | Drawn today | Step 1 | Step 2 |
|---|---|---|---|---|
| `drops.step` | 0 | | playground 1 | |
| `drops.stick_1`, `_2` | 1.6, 2.2 | 4.0 cm | 6.4 cm | 8.8 cm |
| `drops.kindling_1`, `_2` | 1.6, 2.2 | 4.0 cm (a small bundle already) | 6.4 cm | 8.8 cm |
| `drops.stone_1`, `_2` | 1.15, 1.35 | 29 x 24 cm, 18 high | 33 x 28, 26 high | 39 x 32, 30 high |

All values are stand-ins. Changing `drops.step` in play changes what already lies about.

## What stays the same (checked by the gate, at both steps)

- Length and kg of sticks and kindling.
- A cold stick resting on a burning one catches after 8.4 s, thin or fat. The fire takes the added thickness off every gap it counts.
- The same things are under the crosshair thin and fat, and F puts a fat stick in the pack.

## The two rock sizes

| | Hand rock | River rock |
|---|---|---|
| What | the stone that is in the game ("cobble") | a piece broken off the boulder |
| Weight | 2 kg (the pack's own table) | about 25 to 31 kg (stand-in) |
| Carried | in the pack | both arms, one at a time, or the sledge |
| In a recipe | counted (the axe asks for one); also rock by its kg | rock by its kg |

A recipe that asks for kg of rock takes big pieces as before and makes up the rest with hand rocks. The calls crafting uses have not changed.

## How to see it

1. Open the project on this branch, menu `Survival/Playground`, press Play.
2. The patch of sticks, kindling and hand rocks lies about 28 m to the side of the haul yard.
3. Click the object `WoodFireRig` in the Hierarchy; its part `Haul Yard` has the slider `fat`: 0 thin, 1 fat, 2 fatter. The patch changes at once.

## Runs

- `runs/gate_hwg14.txt`: the haul gate with the new part 1c, PASSED. It failed twice before: once on my own check of ore against rock, twice on the F press in the crowded patch (weak point 5).
- Crash night, seed 1, on this code with the switch off: PASS, and the fat look never ran in it. The slider in the playground was added after that run; the haul gate was run again with it.

The logs in `runs/` are on the PC only, not in git (rule of 29 Dec).
