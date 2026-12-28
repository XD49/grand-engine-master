# LD-CLIFF-2: what my cliff line must change to fit Art's kit

Level Designer, 24 Dec 2026. A short note for the Lead. Nothing is built. Sizes follow Art's newest pieces, ART-CLIFF-1c and ART-CLIFF-3. **The line itself still waits for the director's answer on LD-CLIFF-1.**

**Two answers**

1. **The line needs six changes.** The two biggest: the ground must be shaped to fit the pieces, and a hand way with a cone fits on only about a fifth to a third of the line.
2. **No 4th gate on seed 2.** It hardly changes the typical walk. Seed 2 lacks a hand way near home, and a gate does not mend that.

![A hand way from the side and from the front](hand_way.png)

## Faults first

1. **The pieces cannot follow my line, and the ground does not fit under them.** Art's walls are straight and turn only by 45 degrees. My line bends softly, 6-7 degrees in 24 m. I laid the pieces along the calmer line (see below) with a script:

   | | Close to the line | In between | Few corners |
   |---|---|---|---|
   | Pieces that are corners | 44-46% | 24% | 14-15% |
   | Off the line, middle case | 1.2-1.3 m | 1.6-1.8 m | 2.6-2.7 m |
   | Off the line, worst twentieth | 3 m or more | about 5 m or more | 7 m or more |

   In all three, the ground changes by more than 0.5 m from one piece to the next on 70-77% of the steps. On slopes this steep, 1-3 m to the side is already 1-2 m up or down.
2. **My line runs along valley sides that are already steep.** The ground at the foot has a middle slope of 33 / 41 / 31 degrees on seeds 1 / 2 / 3. A cone of snow would slide off.
3. **With the cone, there are far fewer hand ways.** 6 / 8 / 11 in all on today's line, where LD-CLIFF-1 said 17 / 15 / 19. **On the calmer line I ask for below it is 6 / 6 / 8.**
4. **Seed 2 has only one hand way within 1.5 km,** and it is 1.3 km from the crash.
5. **The ground above is steep too,** 42-48 degrees. Behind a notch the player would mostly see a snowy hillside, not sky. I do not know if it reads in fog.
6. **It is a lot of rock.** Traced in 8 m steps the line is about 19 km. That is about 2300 columns of three pieces, or 5-6 million triangles on the whole map. (LD-CLIFF-1 says 15 km. That was a rough count of map squares along his first land only. This one traces the whole edge, closed loops too, so it is the one that counts rock.) There is no far version yet.

## What must change in the line

| | Today | Art's kit needs | Change |
|---|---|---|---|
| **Ground** | The cliff follows the ground | Level ground under straight pieces | **Lay the pieces first, then shape the fine ground to them:** a level strip at the foot, a strip at the top. In between, about a quarter corners |
| **Level** | The foot falls more than 0.5 m within 8 m on 16-22% of the line | Pieces that join must stand level | **Let the line wander only a quarter as much.** Then it is 2-3% on the line itself, so less ground has to be moved, and level stretches grow from about 45 m to about 170-250 m |
| **Height** | 19 to 35 m, leaving out the lowest and highest twentieth. Only 18-37% is 20-26 m | Always 24 m | **Set the top 24 m over the foot,** instead of lifting the land by 18 m |
| **Hand ways** | Any place, drawn by lot | 10 m of room at the foot, 20 degrees or less, and a dip behind the top | **Only take places that fit, nearest to the crash first** |
| **Bends** | Soft, any angle | Straight, then 45 degrees at once | See fault 1. A piece that turns 15 degrees would help most |
| **Rest shelves** | 3 m deep (LD-CLIFF-1) | Typical depth: way A 1.0, 1.6 and 1.9 m going up; way B 1.7, 1.9 and 2.8 m going up, all three level since ART-CLIFF-4b, at 5.3, 10.9 and 16.8 m | **I take Art's for the first game test.** He can stand and rest on them. I do not count on them to stop a fall, least of all the 1.0 m one. If they must, Art makes them deeper |
| **Gates** | A ramp through the line | The cliff's ends must run into a slope | **Let the cliff sink into the hill on both sides of each gate.** That is 6 ends on the map |

**Three rules for whoever places the pieces**

- **Bury plain walls by up to 2 m, but never a Ledge_4b or a hand way.** Art's new lowest ledge is 4.2 m up and bare hands reach 3.2 m. The Checker got onto it from about 0.9 m of snow. So it goes only where the ground meets its foot.
  - **Deep snow will still lift him onto that ledge at times.** I accept that. It is a dead end: the Checker found no way on to the top. That was tested with up to 2 m of snow, and with plain walls beside the ledges. If that annoys players, use Art's older Ledge_6, 5.6 m up.
- **No row 1 ledge beside a hand way.** From the cone he steps straight onto it. Keep two plain pieces on each side. Art's demo line has only one.
- **The dip follows the shape of the notch,** about 2 m deep. It runs back about 8 m, then the ground rises again.
  - Way A: about 2.2 m wide at the bottom and 5 m at the top. Its middle is 0.5 m left of the piece's middle, seen from the front.
  - Way B: about 2.5 m wide at the bottom and 4.5 m at the top. Its middle is 0.8 m to the right.
  - Art's 3.5 m is the width halfway up. Ground cut that wide at full depth would show up to about 1 m of bare rock back.
  - The ground must be back at full height at the piece's edges, 8 m apart. All these sizes were measured by the Checker on Art's models.

**The price of less wander:** the line follows the hills' own height more closely. It looks a little calmer. On seed 1 the typical walk round falls from 43 to 33 minutes, so climbing saves less there. **On seed 2 the far places get worse:** the slowest tenth goes from over 59 to over 66 minutes. On seed 3 it gets better, from over 80 to over 48.

## The 4th gate

Hand ways here are only those where a cone fits. Wander is as in LD-CLIFF-1, not the calmer line.

| Land above the line, within 2 km | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Typical walk, 3 gates, no hand way found | 43 min | 27 min | 41 min |
| **Typical walk, 4 gates, no hand way found** | **43 min** | **26 min** | **40 min** |
| Slowest tenth, 3 gates | over 57 min | over 59 min | over 80 min |
| **Slowest tenth, 4 gates** | **over 57 min** | **over 43 min** | **over 55 min** |
| Typical walk, 3 gates and hand ways | 21 min | 25 min | 25 min |
| The 4th gate is | 32 min away | 19 min away | 29 min away |

- **On seed 2 it only helps the far places.** Land more than 40 minutes away falls from 20% to 14%.
- **With the calmer line it helps seed 2 not at all.** The slowest tenth is over 66 minutes with three gates and with four.
- **The better fix for seed 2:** make room for one hand way 300-600 m from the crash. Lay a fan of rubble at the foot, the way the sled ramps are made in LD-MAP8-1. I have not worked out a place.

## What I need from Art

1. **A wall that turns 15 degrees,** left and right. My line bends softly nearly everywhere. The Checker tried it with my script, against the middle column of fault 1: the wall is 0.8 m off the line instead of 1.6-1.8, 18-20% of the pieces turn instead of 24%, and the ground changes by more than 0.5 m on 39-48% of the steps instead of 71-77%.
2. **A step piece,** for where one level stretch meets the next, about 2 m higher or lower. There are 65-80 such places on a map, once the ground is shaped to the pieces. Before that there are far more. A gully or a big boulder would do.
3. **A far version** of the pieces.

The cone's size is known now: way A 14.6 m wide and 3.0 m high, way B 11.2 m and 2.7 m. I had guessed 14 m and 4 m. The hand way counts stay, because they ask for 10 m of room and not for a cone size.

## How sure is this?

- **These are the old 5 km seeds.** On the round 8 km land everything moves, so this must be run again there.
- **On the 8 km land the rule needs one more change.** The land sinks at the storm's edge. "The lowest eighth" must leave that edge out, or it will count as his first land.
- **It is coarse.** One point each 9.8 m. The level figures come from straight lines between those points, so the real ground is rougher.
- **20 degrees for the cone** is my guess. At 15 degrees seed 2 falls from 7 to 5 hand ways (places drawn by lot).
- **The laying script is simple.** It looks only a few pieces ahead. A better one would find a somewhat closer fit.
- **The hand ways still count as free climbing** at 0.84 m a second. Art's way goes from ledge to ledge, so the time and stamina will be different.

Scripts: `tools/level/ld_gen2/cliff_kit.py` (the line against the kit), `cliff_kit2.py` (hand ways and 4th gate), `cliff_kit3.py` (calmer line, nearest first), `cliff_kit4.py` (the pieces laid along the line), `cliff_kit_draw.py` (the picture).
