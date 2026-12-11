# Survival_Fire today: every fire rule and every key (for the cut talk)

Coder 3, 12-12. Trunk 59fa0508. Read-only list; nothing changed.

There are 153 settings: 82 in BurnSettings (the fire's physics) and 71 in FireSceneSettings (the scene, wood, looks).

## Fire rules

| # | Rule | What the player sees of it | Settings |
|---|---|---|---|
| 1 | Size by output: Dead / Ember / Small / Steady / Big from kW | flame size and light; the readout (I) names it | 6 |
| 2 | Burn clock: wood burns on the day clock x48 (a pole is about 3.5 game min of Steady) | wood shrinks fast in real time; the fire falls by half in about 30 real s unfed | 3 |
| 3 | Wood pieces: twig / branch / log / pole round / big round, each with kg, cm, water | the pieces' shapes and sizes; "branch, dry" on the label | 15 + 12 |
| 4 | Catch curve: in a living fire every dry piece catches, thicker slower (log in Big: about 1 real s) | looks instant, which is the director's complaint (GROW-1, on hold) | 4 |
| 5 | Keep rule: a lit piece goes out if the fire is too small for its thickness | a piece goes dark in a small fire | 2 |
| 6 | Drying: wet wood dries before it burns and takes the fire's heat | steam; the fire dips | 3 |
| 7 | Coals: embers stay after the flame and can relight wood | glowing bed, Ember size | 6 |
| 8 | Wind: blows out a small fire, feeds a big one; shelter (walls, pit) cuts it | flame lean, a small fire dying in wind | 8 |
| 9 | Snow under the fire: melts a pit, the fire sinks, drowns without a base of stones | the pit, "drowning", sinking | 12 |
| 10 | Snowfall wets the fire; thrown snow (V) boils off, soaks the wood and knocks the coals down | "hiss", steam, the fire falls | 3 + 4 |
| 11 | Heat out: one heat field; "feels like" and "fire +N°" on the HUD | the HUD numbers | 7 + 1 |
| 12 | Spread: dry wood next to a fire catches (the side-fire rule) | a laid piece by the fire becomes its own small fire | 1 (+ 2 in the scene) |
| 13 | Oil: poured by the litre, a flare on the fire, coats wood, trails and spills on snow / bare ground, lit by match or flame, a metal plate | the flare, running trail flames, spills | 11 + 13 |
| 14 | Matches: counted (4), need dry tinder; a match never blows out | "the match took (3 left)" | 3 |
| 15 | Hurt: standing inside the flame radius (or the 0.35 m ember bed, or a lit spill) | "burning: step out of the fire" | 3 |
| 16 | Brand: a burning piece in the hands burns 30 s, then goes out; laid on wood it lights it | "F: branch, burning", flame in the hands | 3 |
| 17 | Feed reach: X reaches farther the bigger the fire (2 m up to 4.5 m); X feeds the fire you aim at | "X: into the fire (big)" | 3 + 1 const |
| 18 | Trunks: a trunk across a fire burns through into two; an end pushed in burns back | the trunk shortens or splits | (in Haul's TrunkRig) |
| 19 | New fire place (L, Shift+L on stones) | a new ring / stones | 1 |
| 20 | Looks and light: flame, pile, smoke, firelight | the fire itself | 1 + 9 + 10 |
| 21 | Scene: the dusk start, the live start, the dead tree, the forest camp, night | where you start and what lies around | 7 + 18 + 3 + 18 + 1 |

## Keys in the scene

| Key | What it does | Fire or other |
|---|---|---|
| WASD, Shift, mouse | walk, run, look | move |
| F tap | pick up a piece / grab or drop a trunk's end / take a burning piece out of a side fire (not from the main fire) | fire |
| F hold | the axe: dead tree, rounds off a trunk, split a round | fire |
| X | put the held piece in the fire you aim at (a burning one with no fire in reach is laid down) | fire |
| Q | lay the held piece down (a brand on wood lights it) | fire |
| C | strike a match (fire place, or oil in reach) | fire |
| O hold | pour oil where the crosshair points | fire |
| V | a shovel of snow on the nearest fire within 3 m | fire |
| L / Shift+L | a new fire place / on stones | fire |
| K | shoot (a spark off metal or stone may light oil) | fire |
| I | fire readout (debug numbers) | fire |
| H | all keys + the dig panel | help |
| 1 2 3 4 + click | shovel, pick, raise, level (Dig2); T, E stakes, B big brush, G sizes | dig |
| 5 6 7 8, [ ], Y | weather, wind direction, time speed | debug |
| N, Shift+N, P | clock +3 min, next dusk / dawn, pause the clock | debug |
| R, F5, F9 | start over, save, load | debug |

That is 11 fire keys, 4 dig tools with 5 more dig keys, and about 10 debug keys.

## Two things the talk should know

- Two ways put snow on a fire, and they share nothing:
  - **V** (FireRig.ThrowSnow) scoops up to 5 kg from the deepest snow in reach and hands it to the fire's rules (Burn.ThrowSnow). Nothing is piled on the ground. If no fire is within 3 m of the player, it piles the snow 1.5 m ahead instead, which can be under a fire that is 3-4 m away.
  - The **Dig2 shovel** (1 + click) throws its load onto the snow field at the crosshair (Dig2Rules.Throw). It never tells the fire. The fire sits on the top surface (FirePos reads GroundData.SurfaceHeight, which is ground + snow), so the thrown snow raises the ground under it and the fire rides up on the pile. This is what the director saw.
  - The fire only melts that snow slowly from below. Nothing buries or smothers it.
- **1 l of oil burned the walker in the gate.** The pour spot was 2.2 m from the fire's middle, with a 0.3 m walk tolerance, so the walker stood 1.9-2.5 m away. The exact distance was not logged.
  - 1 l on a Steady fire gives about 400 kW and a flame radius of 1.81 m. The hurt radius is the flame radius, and the hurt is 0.8 × kW per s, so about 320 a second inside it.
  - Feed reach at 400 kW is the 4.5 m cap. A player standing anywhere from 1.8 m to 4.5 m can feed and pour without being hurt. Closer than 1.8 m during a flare burns, and burns hard.
