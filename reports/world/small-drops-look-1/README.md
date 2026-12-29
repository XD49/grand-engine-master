# SMALL-DROPS-LOOK-1: fatter sticks, kindling and stones; and the two rock sizes

Branch `survival/haul-weight-1`.

**Decided by the director on 29 Dec: 1.6x for sticks and kindling.** It is on in the play world and in the playground. The 2.2x variant is gone. Hand stones stay as they were.

| Row in numbers.csv | Value | |
|---|---|---|
| `drops.stick` | 1.6 | 4.0 cm drawn before, 6.4 cm now |
| `drops.kindling` | 1.6 | the same |
| `drops.stone` | 1 | as before |

- 1 is the thin look. The numbers can be changed in play, and what lies about changes at once.
- **Mended on 29 Dec, late:** the first build of these numbers did nothing to sticks and kindling in the play world, only in the playground, so the first play world pictures at 1x and 1.6x showed the same sticks. The test now reads the thickness itself: 4.0 cm at 1x, 6.4 cm at 1.6x.
- In the play world a kindling is one rod: 2.0 cm before, 3.2 cm now. The 4.0 and 6.4 cm above are the playground's bundle.
- **No longer look only (the director, 29 Dec):** weight is to follow the drawn volume. The office changes the masses; the numbers are in `reports/world/weights-1/README.md`.
- Kg, length, stacks and burning are as before. **What he grabs is as thick as what he sees**, so a pile stands a little higher.
- Pictures in the play world, day, 15 m, on the PC only: `stills/play_day_15m_0` to `_3`, each at x1.6 and x1.0. Number 3 shows it best.

What follows is the study he picked from; "Step 1" is what was picked.

## Weak points first

1. **Fat helps near, not far.** At 30 m a stick is still a hard, jagged dark line: 1 to 2 pixels high today, 2 to 3 at 1.6x, about 4 at 2.2x. The fade or lower contrast is still needed there.
2. **The ground looks like the sticks.** The dark bare patches in the playground's snow have the size and colour of sticks, so from 15 m on a stick is hard to tell from the ground at every step.
3. **The body grows with the look.** What he grabs is as thick as what he sees, so a pile of sticks stands higher and takes more room.
4. **A big bundle of sticks in a fire hardly changes.** It already draws thicker than one stick; it only grows if the fat stick would be thicker than it.
5. **Seen while testing, older than this work:** with a hand rock close to a stick, F can take the rock although the crosshair is on the stick. The rule compares two near-equal numbers. Not changed.
6. **The hand rocks count as rock by kg only through `HaulStock`.** Laying one on the sledge or in a fire ring is not built.
7. **The river itself has no big rocks yet.** The big rock exists as the playground's grey boulder; placing it along the river is world work.

## The pick

Step 1 (x1.6) was my pick. Step 2 (x2.2) makes a stick 9 cm across, as thick as a young tree.

| Row at the time | Value | Drawn thin | Step 1 | Step 2 |
|---|---|---|---|---|
| `drops.step` | 0 | | playground 1 | |
| `drops.stick_1`, `_2` | 1.6, 2.2 | 4.0 cm | 6.4 cm | 8.8 cm |
| `drops.kindling_1`, `_2` | 1.6, 2.2 | 4.0 cm (a small bundle already) | 6.4 cm | 8.8 cm |
| `drops.stone_1`, `_2` | 1.15, 1.35 | 29 x 24 cm, 18 high | 33 x 28, 26 high | 39 x 32, 30 high |

## What the pictures show

On the PC only: `reports/world/small-drops-look-1/stills/`. In it `compare/` has today, 1.6x and 2.2x side by side, and `walk_side_by_side.mp4` is the walk toward the scatter.

| Distance | Day | Night, by a fire |
|---|---|---|
| 5 m | 1.6x clearly fuller. At 2.2x sticks look like short logs and hand rocks like smooth balls | reads at every step |
| 15 m | sticks hold together from 1.6x on | only what lies near the fire |
| 30 m | see weak point 1 | dark shapes beside the fire |
| 60 m | nearly lost in the fog at every step | black |

- "Today, 5 m, day" was the first picture and has thinner fog than the others: compare thickness there, not haze.
- The first part of the walk goes over bare brown ground outside the yard.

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

## Runs

- `runs/gate_hwg14.txt`: the haul gate with the new part 1c, PASSED. It failed twice before: once on my own check of ore against rock, twice on the F press in the crowded patch (weak point 5).
- Crash night, seed 1, on this code with the switch off: PASS, and the fat look never ran in it. The slider in the playground was added after that run; the haul gate was run again with it.

The logs in `runs/` are on the PC only, not in git (rule of 29 Dec).
