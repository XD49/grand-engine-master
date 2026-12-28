# HULL-METHOD-1: how the crash is spawned today, and who reads what

Coder 3, 28 Dec. Facts from the code on `survival/sleeper-1` and from seed 1 batch runs on the home PC. Nothing here was run on the laptop.

## The frank part first

1. **Today's crash layout is fixed, not from the seed.** The whole crash is ONE model, `CrashSite_v02`: three hulls, wings, engines, 200+ debris parts, two soot sheets and the drift banks, all at hand-set places inside that model. The seed picks only where the model stands and its turn (the flattest of 24 turns). The fire places, the bench, the wake spot and the banks are a Level Designer plan in metres for this one layout.
2. **A crash laid out by the seed is a new piece of work, and it is over 3 days.** It needs a layout rule (where pieces go, where the fires go, where he wakes), not only a solid rule. It also replaces the fire places he has played and locked (the walk between the long fires). I stop and report here, as the order says.
3. **The present method is closer to "one shape" than it looks.** Every hull, wing, engine and debris part already uses its drawn mesh as its solid. The bugs come from five readers that do not use that solid (list below), not from the hull solids being wrong.
4. **1.3 times cannot be done on the old model piece by piece without overlap.** The banks, wedges and soot sheets are drawn to hug the hulls at today's size. Scaling only the hulls leaves gaps and overlaps against them. Scaling the whole model moves the fires 1.3 times further apart (the locked night walk).
5. Art's new hauler pieces (stand-alone, own COL_ solid, built at 1.3, no soot sheets) are the right base for the new method. Building the method on the old one-piece model first would be mostly thrown away.

## Counts (seed 1, batch)

Stick drop: 636 pieces let go 1 m up on a 1 m grid over every soot sheet within 15 m of a fire, plus 8 round each of 10 fires. Machines: a full hull night, never fed, 4824 samples, one each 0.5 s.

| | 3882b266b (before) | 099982ea0 (soot and low solids are floor) | with the dig line back |
|---|---|---|---|
| Pieces under a drawn face | 212 | 17 | 7 |
| of them under soot | 174 | 0 | 0 |
| of them under drawn bank snow | 21 | 7 | 5 |
| of them inside a hull or debris shape | 15 (some are roof cases) | 10 (7 are roof cases) | 2 |
| Lying in open air under a roof (not a bug, counted apart) | not split | not split | 8 |
| Machine samples inside a wreck solid | 641 | 303 | 745 |
| Machine samples inside a closed bank | 0 | 1 | 0 |
| Machine crossed an upright wreck face | not measured | 0 | 0 |
| Machine samples standing in a floor plate | not measured | 1494 | 2176 |

Before, by place: F1 7, F3 31, F4 40, F5 45, F6 45, F7 24, the hull fire 20, F8 F9 F10 0.
The machine samples inside a solid are one case: a machine biting him at the hull fire stands at (-23.8, -154.5), 0.5 m from him, 15 cm or more inside HULL_Nose. 641, 303 and 745 are run to run (how long it bites), not a mend or a harm.
Not measured: the start wood in the stick drop; seeds 2 and 3.

## Spawn order today

1. **Land.** The world's height field and its snow, from the seed.
2. **Wake spot** (`LayStart`). Kept from the first start of a seed.
3. **Crash model** (`LayCrash`). `CrashSite_v02` is put with its spawn point on the wake spot. The turn is the flattest of 24.
4. **Hulls sunk and tilted.** Each of the three hulls is moved to its own mean ground, sunk, and leaned with the slope. Each other part is moved to the ground under its own centre.
5. **Solids.** Each HULL_, WING_, ENG_, DEB_ part gets a mesh collider from its drawn mesh (hulls both sides). In the same loop.
6. **Banks and soot draped.** Each point of BERM_, COL_BERM_ and SCORCH_ is laid on the ground height, the soot 6 cm up. COL_BERM_ (Art's closed shapes) are the banks' solids; the drawn BERM_ is a separate mesh.
7. **Fires.** The plan's fire places; start wood is built at each.
8. **Hull night** (`LayHullNight`, one frame and one physics step later). Picks his standing spot and the hull fire spot inside a hull by trying cells; lays the hull fire and the pile.
9. **Plugs and fills** (`LayPlugs`, `FillPockets`, `NoseGap`, `PlugMesh`, `FloorFill`). Snow and debris stand-ins put into gaps found by walking tests.
10. **When "the wreck is whole"** (later, behind the black): soot pressed to 3 cm over the highest solid (`SootPress`), start wood moved onto what is seen (`WoodOntoSeen`), the plate floors read (`PlateFloors`).
11. **Finds and loot** (`CrashWatchSearch`, mags, rifle). Use walking tests against the solids.
12. **Machines' map.** Built by the Swarm when the patrol starts, 1 m cells, each cell asked once.

The steps wait on each other by flags and frame counts, not by one order. Steps 8 to 11 each test the world as it stands at their moment.

## Where each reader gets the hull

| Reader | Source |
|---|---|
| Player body | The ground height, plus the rig's own rules over the wreck's colliders: `StandY` (ray down), `BodyFree` (capsule). Banks count as ground, steel as wall or floor. |
| Dropped wood, in flight | Physics against the colliders. |
| Dropped wood, at rest | The rest rule's floor: ground height, plus `FloorOver`. Until 099982ea0 that was a plate list within 2.5 m of a fire. |
| Start wood placement | Drawn mesh top (`ModelTop`, `LayY`) and the ground height. |
| Fire and heat | No hull. Heat has no wall test. Wind shelter uses rays against a list of hull colliders (`ExtraWalls`). |
| Snow depth and banks | The height field. Banks are Art's COL_ shapes. Snow does not know the hull except by the plugs and fills. |
| Roof rule | Drawn mesh top (`ModelTop`) for open sky; a ray up for "under steel". |
| Camera | Physics sphere casts against all colliders. |
| Machine pathing | The closed-cell map: one box test per 1 m cell against the wreck's colliders. |
| Machine body | Nothing. Only the cell map keeps it out. |
| Machine feet | The ground height. Not the plates, not the banks. |
| Bullets | Physics rays (not re-read in this pass). |
| Soot | Drawn only, no solid, until 099982ea0. |

## Where they disagree

- **Soot against solid:** drawn 3 cm over the solid after the press (it hung up to 22.5 cm before the press existed). Twigs are 1 cm and sticks 2 cm, so they lay under it. 174 of the 212.
- **Drawn bank against its solid:** the drawn BERM_ snow is 1 to 8 cm over Art's COL_ shape in places.
- **Wood at rest against wood in flight:** a thin piece can pass a thin plate in one physics step; the rest rule then knew only the ground. F7 had no plate in the list.
- **Machine cells against the walls:** a wall in the edge of a 1 m cell leaves the cell open. A machine stands up to half a cell into the wall.
- **Machine feet against the floor:** on a hull floor plate its feet are up to 17 cm in the steel.
- **The 5 m open ring at the hull fire:** with every bank closed the machines could not reach him there. Cause still not known.
- **Parts with no solid:** 3 of 273 (two plug stand-ins and "stem").
- **Start wood against the rest:** laid by drawn tops before the soot is pressed, then moved again.

## Sizes today

| Piece | Length | Outside height | Outside width | Faces |
|---|---|---|---|---|
| HULL_Mid | 15.7 m | 4.4 m | 4.2 m | 64 |
| HULL_Nose | 11.1 m | 4.4 m | 4.2 m | 266 |
| HULL_Tail | 11.4 m | 4.4 m | 4.0 m | 124 |

Inside, by Art's 18 cm wall: about 4.0 m wide and 3.8 m high where the tube is whole. I did not measure the inside myself. He is 1.8 m tall. The hulls are sunk in the snow, so the room he stands in is lower than 3.8 m.
The size is baked into the model: the scale on each part is 1. At 1.3: 20.4, 14.4 and 14.8 m long, 5.7 by 5.5 m outside.
What 1.3 touches on the old model: the banks and wedges fitted to the hulls, both soot sheets, the plugs and fills, the hull fire spot and his standing spot (picked by cells, so they move), the pile, the finds, the wind shelter rays, the camera inside, the machines' map. The texture would be 1.3 times coarser; I have not looked at it.
All the wreck's solids together have 59,030 faces in 238 shapes. The three hulls are 454 of them. The cost is in the banks and debris, not the hulls.

## The wake-on-dig line (`bodies.Rest.Hook(bound)`)

A slip, mine. In 14ba97dc9 my edit put the comment before the call, so the call ended up inside the comment. It did not break anything in the floor hook. It is restored as its own commit.
Proof run (seed 1): 25 cm of snow taken from under a resting stick and a resting log. The log dropped 25.5 cm. **The stick dropped 0.4 cm: it did not fall in 8 s.** I do not know why yet.

## My proposal

**Piece = drawn model + one COL_ solid + one scale number.** A general rule for any landmark.

Order that follows:
1. Land.
2. Layout from the seed: which pieces, where, which turn. Fire places and the wake spot come from the pieces (each piece names its own points), not from a plan in metres.
3. Each piece set on the ground, scaled, with its solid. One loop, nothing after it moves a piece.
4. Snow pressed to the solids: banks are made by rule against the solid (lee side, by the wind), not drawn by hand. No soot sheets: soot is a tint on the snow and the solid (a mark in the ground's own draw), so nothing hovers.
5. Wood and loot dropped by physics onto what is there, then left.
6. The machines' map last, from the same solids, with a finer test at walls. Machine bodies pushed out of solids and standing on the solid's top.
7. The start check: the stick drop and a solid test, as one log line.

Deleted by it: the soot press, the soot bands and cut, the plate list, `FloorFill`, `FillPockets`, `NoseGap`, `PlugMesh`, `LayPlugs`, `WoodOntoSeen`, the kept-turn and kept-hull tables, the hull sink and tilt per group, the Level Designer plan fit (`FitPlan`, `LdRef`), most of `PickHullSpot`. Roughly 600 to 900 lines of the rig.

Cost, rough:
- Piece rule, scale, one lay loop, start check: 1.5 days.
- Layout from the seed with fire places and wake spot: 2 days, plus the Lead's and the director's say on the rule (it is design).
- Banks by rule and soot as tint: 1.5 days, and it changes how the banks look (Art's banks go).
- Machines (body out of solids, feet on solids, finer cells): 1 day, and it needs a Swarm grant.
- Proof on seeds 1, 2, 3 and the laptop: 1 day.
About 7 days. It changes the first night's layout, so the locked night has to be judged again.

**What I would do instead, now:** keep the old model as it is until Art's pieces are in. Ship the five gap mends on it (2 are done): soot solid, low solids as floor, machines out of walls, machine feet on plates, drawn bank on its solid. Build the piece rule and the seed layout on Art's new pieces, at 1.3, where it is not thrown away.

## Layout rule for a seed-made crash (proposal, no code yet)

For the director. Taken from the layout he has played and locked (seed 1, batch start, 28 Dec). A new seed must give a similar night.

**Frank first.** Today there is only ONE layout, so every "min to max" below is the spread inside that one layout. It is not a tested range. Numbers I did not measure are marked.

| What | Today (seed 1) | Rule for a new seed |
|---|---|---|
| Fires burning at the start | 9: the hull fire and 8 site fires | 8 to 10 |
| Long-burning fires | All 9. Hull fire 9 game hours untended. Site fires end 6 to 11 hours after the start, spread evenly (02:00 to 07:00) | Same hours; which fire gets which by the seed (as today) |
| Where he wakes | Inside the nose hull, 1.3 m from the hull fire, shelter 0.93 | Inside one walk-in hull, 1.2 to 1.5 m from its fire, shelter 0.9 or more |
| Heat where he wakes | Feels-like +5 to +15 through a fed night | Must stay above 0 at his place while the hull fire flames |
| Nearest site fire to his place | 4 m (F7), next 14 m (F6) | One at 4 to 6 m, one at 12 to 16 m |
| Middle ring of fires | 44, 48, 60, 64, 66 m from his place | 3 to 5 fires at 40 to 70 m |
| Far fire | 127 m (F8), 63 m from any other fire | 0 or 1 fire at 100 to 130 m |
| Fire to its nearest other fire | 5 to 41 m (the far one 63 m) | 5 to 45 m; never under 4 m (the pile rule already keeps 4 m) |
| The cold walk between fires | About -19 feels-like (locked as a feeling) | No rule on the number. The distances above make the walk; the cold itself is not touched |
| Wood pile | 5.5 m from his place, 6.5 m from the hull fire | 5 to 7 m, outside the hull, 4 m clear of any other fire |
| Axe | 1.4 m from his place | Within 2 m, inside the wake hull |
| Bench | Not measured in this run | At the wake hull. I owe the number |
| Trees for wood | 12 dead trees 8 to 40 m from his place; 3 within 15 m; nearest 12 m | Same sheet rows (zone.start.trees_*); no change |
| Lying sticks and logs | 8, at 4 to 15 m | Same sheet rows (zone.start.lying_*); no change |
| Places to search | 8 within 40 m (24 to 37 m), each beside a wreck part, under open sky | 6 to 10 within 40 m, none nearer than 20 m, each beside a piece |
| Walk-in hulls | 3 (mid 15.7 m, nose 11.1 m, tail 11.4 m long) | 3 (Art's three pieces at 1.3) |
| Patrol route | 4 points, 30 to 40 m from his place | Same sheet rows (patrol.route_*); each point on open ground |
| Where machines appear | 61 to 80 m from him, out of his sight (sheet: 60 to 120 m) | Same rule; no change |
| Open ground for machines | Not measured as a number. Today 1411 of 4458 machine samples were in a cell closed on their map | Rule to add: every fire and his hull door reachable on their map by a lane 2 m wide or more. I owe today's lane widths |

**What "similar" would mean in the start check** (one log line per seed, refused if out of range): fire count; the two near fires; the middle ring; his place's shelter and heat; pile, axe and bench in reach; trees and search places in range; every fire reachable on the machines' map.

**What will differ even inside these ranges.** The direction of each fire from the hull changes with the seed. So the wind side of the walk changes, and a walk that was downwind today can be upwind on another seed. If he wants the same wind side, that is one more rule (fires placed relative to the night wind).

**Not decided here.** Whether the far fire stays. Whether the wake hull is always the nose piece. Both change what he sees first.

## The stick that did not drop when the snow under it was dug (28 Dec, found)

**Cause, proven in two batch nights (seed 1).** It is a side effect of my own floor patch, not of free wood.

- The wood's floor is "the snow, or the wreck floor read if that is higher". The wreck floor read is the 10 cm grid I added for this order (hull plates, low debris, soot sheets, bank tops).
- The rest rule holds a piece back as "buried by snow" if any of its 7 points is more than 1 cm under that floor. A held piece is never woken, whatever happens under it.
- At the edge of a wreck floor (a soot sheet's rim, a bank's foot) a stick lies on the snow with one point 1.4 to 1.5 cm under the floor read. The rule calls it buried. The snow is dug away; it stays in the air.

**The proof.** Ten pieces on snow, 25 cm dug from under them:

| Piece | Wreck floor read along it | Lowest point against that floor | Dropped |
|---|---|---|---|
| 5 pieces (2 logs, 3 sticks) and 2 twigs | none | n/a | 24.7 to 25.1 cm |
| stick | up to 5.6 cm over the snow | 1.5 cm under it | 0.0 cm, hangs 26.7 cm up |
| stick | up to 8.0 cm over the snow | 1.4 cm under it | 0.0 cm, hangs 27.6 cm up |
| branch | 28.4 cm over the snow | rests on it | 0.0 cm (right: it lies on a wreck part) |
| log | 14 cm under the snow | n/a | 17.9 cm, then lies on that part (right) |

The rule's own count in that run: "held back as buried by snow: 2". Those are the two sticks.

**Not mended.** The mend is in the rest rule and the wood bodies (`Core/RestRule.cs` line 118 and `FireScene/WoodBodies.cs` Buried), which are not my files and Coder 2 is working there. Proposal: "buried" is tested against the SNOW only, never against a wreck floor. That is 3 lines in the rule, 1 in the bodies, 1 in the floor hook. It changes nothing about how a free stick lands or rolls. It needs the Lead's word on who edits those files.

**What this means in play today.** A stick lying across the rim of a soot lane or the foot of a bank may stay in the air when the snow beside it is dug or melts. Before this order the same sticks lay UNDER the black lane (212 of 636). So it is a smaller fault that replaced a bigger one, and it is still a fault.

## What is still a patch (28 Dec)

All of these go when the piece rule stands (piece = drawn model + its COL_ solid + a scale number):

1. **The wreck floor read** (10 cm grid, made once at the start from the solids and the drawn bank tops). It is a second reading of the shapes. It causes the buried-stick fault above.
2. **The soot solid**, 1 cm over the drawn sheet, so wood rests on the black lane.
3. **The drawn bank top as floor.** The bank's solid is lower than its drawn snow; the floor read papers over the gap.
4. **The machine body rule** (a per-step test: slide along the wall or hold the step). The machines' map still does not know the walls' true shape.
5. **The plugs and fills** (snow boxes in gaps, the pocket fill, the nose gap, the floor fill).
6. **The soot press and "wood onto the seen top"** at the start.
7. **The `solidFloors` switch.** Still there; it goes with the old model.

## Counts after the three grants (seed 1, hull night, patrol cap 9)

| Night | Machine samples | Crossed an upright wreck face | Body inside a wreck solid | Feet in a plate |
|---|---|---|---|---|
| 1 | 4458 | 0 | 0 | 0 |
| 2 | 5682 | 0 | 0 | 114 (at most 20 cm) |
| 3 | 5673 | 0 | 5 (one spot in HULL_Nose, 15 cm) | 0 |
| 4 | 5682 | 0 | 0 | 5 (a low wing piece the floor read left out; wings and engines are now in it, start check only) |

Before the grants: 303 to 745 inside a solid, 1494 to 2176 feet in a plate. So it is far lower, and it is not 0 on every night.

Wood under a drawn face in the 636-piece drop: 4 to 5 (2 under drawn bank snow, 2 under the leaning skin of HULL_Nose, 0 to 1 in DEB_Crate_27). Start wood: 4 of 83 under drawn bank snow (11 to 15 cm).

The two HULL_Nose pieces lie on open ground with the hull's leaning skin 13 to 14 cm over them. Wood uses continuous collision, and no piece was found inside the hull's closed volume. I read them as sticks that slid under an overhang, which is how a real stick lies. Not proven by eye; no window run was made.
