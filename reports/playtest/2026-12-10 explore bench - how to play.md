# Explore bench - how to play

**Open:** Unity, scene `Assets/_Game/Scenes/Bench_Explore.unity`, press Play. Click in the Game view once so the mouse is caught.

**The goal, one line:** leave the start fire, bring ore home, and do not freeze or get killed on the way.

## Keys

| Key | What it does |
|---|---|
| W A S D | walk (you always run) |
| Mouse | look |
| Hold right mouse | mine the seam you stand at (coal or ore, one lump every few seconds) |
| Hold E | feed the brazier you stand at: 1 coal, 0.8 s |
| Hold Tab | radar |
| N | mast |
| Hold L | level view |
| Esc | free the mouse |

## What is on screen

- **Left bar = warmth.** Blue is fine. Orange = under 30 s left. Red and blinking = under 10 s. Empty = you start losing health fast.
- **Right bar = health.** The hunter's strikes and the cold take it. At zero you wake at the start fire and lose the sack.
- **Ten pips above the bars = the sack.** Grey = coal, rust = ore, dim = empty slot. Ten slots for both together.

## How the trip works

- The **start fire** fills warmth and gives 2 coal.
- **Braziers** stand along the way. An unfed one has only a small pilot flame: it warms slowly and only to 40% of the bar. Fed with 1 coal it burns big: full warmth, and **the hunter cannot enter its light**.
- **Coal seams** sit by some braziers. Mine coal on the way out, you need it to get home.
- **Near seam** (poor, faint rust glow, by the second light): 4 ore, short trip, no hunter.
- **Far seam** (rich): more ore. The 3rd lump you mine there **wakes the hunter**.
- **The hunter** runs a little faster than you. It shrinks back from your hand lamp for about a second when it gets close, then comes again, so between lights you get hit now and then, not all the time. It stops at the edge of a fed light and prowls there. If you get more than 60 m away and stay away 20 s it goes home to sleep. At the start fire it gives up.
- **The lake ice** is a shortcut that skips a light. It is colder there, and the hunter is faster on ice than on land.

## Knobs to turn things off

File `Assets/_Game/Resources/Data/knobs.csv` (set the value, then press Play again):

| Knob | Set to | Result |
|---|---|---|
| `explore_hunter_on` | 0 | no hunter |
| `explore_cold_on` | 0 | no cold (warmth never drops) |
| `explore_colossus_on` | 0 | no colossus beyond the fog |
| `explore_seed` | 1 to 10 | another world; every seed has both seams and an ice crossing |

Hunter feel: `explore_hunter_speed_mult` (1.08 = 8% faster than you), `explore_hunter_hit` (health per strike), `explore_hunter_lamp_m` and `explore_hunter_recoil_s` (the lamp flinch), `explore_hunter_ice_mult` (speed on ice), `explore_hunter_hold_s` (how long a fed light holds it after you leave).
