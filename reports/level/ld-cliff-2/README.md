# LD-CLIFF-2: what my cliff line must change to fit Art's kit

Level Designer, 24 Dec 2026. A short note for the Lead. Nothing is built. **The line itself still waits for the director's answer on LD-CLIFF-1.**

**Two answers**

1. **The line needs five changes.** The biggest: a hand way with a cone fits on only about a fifth to a third of the line.
2. **No 4th gate on seed 2.** It hardly changes the typical walk. Seed 2 lacks a hand way near home, and a gate does not mend that.

![A hand way from the side and from the front](hand_way.png)

## Faults first

1. **My line runs along valley sides that are already steep.** The ground at the foot has a middle slope of 33 / 41 / 31 degrees on seeds 1 / 2 / 3. A cone of snow would slide off.
2. **With the cone, there are far fewer hand ways.** 6 / 8 / 11 in all, where LD-CLIFF-1 said 17 / 15 / 19.
3. **Seed 2 has only one hand way within 1.5 km,** and it is 1.3 km from the crash.
4. **The ground above is steep too,** 42-48 degrees. Behind a notch the player would mostly see a snowy hillside, not sky. I do not know if it reads in fog.
5. **It is a lot of rock.** Traced in 8 m steps the line is about 19 km. That is about 2300 columns of three pieces, or 5-6 million triangles on the whole map. There is no far version yet.

## What must change in the line

| | Today | Art's kit needs | Change |
|---|---|---|---|
| **Level** | The foot falls more than 0.5 m within 8 m on 16-22% of the line | Pieces that join must stand level | **Let the line wander only a quarter as much.** Then it is 2-3%, and level stretches grow from about 45 m to about 170-250 m |
| **Height** | 19 to 35 m. Only 18-37% is 20-26 m | Always 24 m | **Set the top 24 m over the foot,** instead of lifting the land by 18 m |
| **Hand ways** | Any place, drawn by lot | 10 m of room at the foot, 20 degrees or less, and a dip behind the top | **Only take places that fit, nearest to the crash first** |
| **Bends** | Any angle | 45 degrees | None. Only 2-4% of the line bends more than that within 24 m |
| **Gates** | A ramp through the line | The cliff's ends must run into a slope | **Let the cliff sink into the hill on both sides of each gate.** That is 6 ends on the map |

**Three rules for whoever places the pieces**

- **Never bury the bottom row by more than 2 m.** The first ledge is 5.6 m up and bare hands reach 3.2 m. With 2 m buried, only 0.4 m is left for lying snow.
- **No row 1 ledge beside a hand way.** The cone lifts him towards it. Keep two plain pieces on each side.
- **The dip:** about 2 m deep and 8 m wide, one piece. It runs back about 8 m, then the ground rises again.

**The price of less wander:** the line follows the hills' own height more closely. It looks a little calmer. On seed 1 the typical walk round falls from 43 to 33 minutes, so climbing saves less there.

## The 4th gate

Hand ways here are only those where a cone fits. Wander is as in LD-CLIFF-1.

| Land above the line, within 2 km | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Typical walk, 3 gates, no hand way found | 43 min | 27 min | 41 min |
| **Typical walk, 4 gates, no hand way found** | **43 min** | **26 min** | **40 min** |
| Slowest tenth, 3 gates | over 57 min | over 59 min | over 80 min |
| **Slowest tenth, 4 gates** | **over 57 min** | **over 43 min** | **over 55 min** |
| Typical walk, 3 gates and hand ways | 21 min | 25 min | 25 min |
| The 4th gate is | 32 min away | 19 min away | 29 min away |

- **On seed 2 it only helps the far places.** Land more than 40 minutes away falls from 20% to 14%.
- **With the calmer line it helps seed 2 not at all.** The slowest tenth stays over 66 minutes.
- **The better fix for seed 2:** make room for one hand way 300-600 m from the crash. Lay a fan of rubble at the foot, the way the sled ramps are made in LD-MAP8-1. I have not worked out a place.

## What I need from Art

1. **A step piece,** for where one level stretch meets the next, about 2 m higher or lower. There are 65-80 such places on a map. A gully or a big boulder would do.
2. **A far version** of the pieces.
3. **The cone's size.** I used 4 m high and 14 m wide. That is my guess.

## How sure is this?

- **These are the old 5 km seeds.** On the round 8 km land everything moves, so this must be run again there.
- **On the 8 km land the rule needs one more change.** The land sinks at the storm's edge. "The lowest eighth" must leave that edge out, or it will count as his first land.
- **It is coarse.** One point each 9.8 m. The level figures come from straight lines between those points, so the real ground is rougher.
- **20 degrees for the cone** is my guess.
- **The hand ways still count as free climbing** at 0.84 m a second. Art's way goes from ledge to ledge, so the time and stamina will be different.

Scripts: `tools/level/ld_gen2/cliff_kit.py` (the line against the kit), `cliff_kit2.py` (hand ways and 4th gate), `cliff_kit3.py` (calmer line, nearest first), `cliff_kit_draw.py` (the picture).
