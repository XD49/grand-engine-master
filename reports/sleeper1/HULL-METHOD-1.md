# HULL-METHOD-1: the crash site, how it is made today and how it should be made

Coder 3, 28 Dec. Part A is for the director. Part B is the working record for the Lead and the coders.
All facts are from the code on `survival/sleeper-1` and from seed 1 batch runs on the home PC. Nothing here was run on the laptop. Seeds 2 and 3 were not run.

# Part A: for the director

## A1. In short

- **Today the crash is one hand-made model.** The seed only picks where it stands and how it is turned. Every fire place is a fixed plan for that one model.
- **The proposal:** the seed lays the crash out from Art's new pieces, at 1.3 times the size, and the crash cuts the land (a gouge, banks, burnt ground).
- **It must give the same kind of first night.** The ranges in A2 say what "the same kind" means in numbers.
- **Cost: about 14 days of my work**, after Art's pieces pass the Lead's look. It is an estimate; nothing is built.
- **Until then the old model stays**, with the mends in A6. No more new work goes into it.

## A2. What every seed must keep

Taken from the layout you played and locked (seed 1).

**Frank first.** There is only ONE layout today. So each "today" number is the spread inside that one layout, not a tested range.

| What | Today (seed 1) | Rule for a new seed |
|---|---|---|
| Fires burning at the start | 9: the hull fire and 8 site fires | 8 to 10 |
| Long-burning fires | All 9. Hull fire 9 game hours untended. Site fires end 6 to 11 hours after the start, spread evenly (02:00 to 07:00) | Same hours; which fire gets which by the seed (as today) |
| Where he wakes | Inside the nose hull, 1.3 m from the hull fire, shelter 0.93 | Inside one walk-in hull, 1.2 to 1.5 m from its fire, shelter 0.9 or more |
| Heat where he wakes | Feels-like +5 to +15 through a fed night | Must stay above 0 at his place while the hull fire flames |
| Nearest site fire to his place | 4 m (F7), next 14 m (F6) | One at 4 to 6 m, one at 12 to 16 m, **counted from the wake hull's open edge** (the new hulls are bigger; counted from his place, 4 m could fall inside the hull) |
| Middle ring of fires | 44, 48, 60, 64, 66 m from his place | 3 to 5 fires at 40 to 70 m |
| Far fire | 127 m (F8), 63 m from any other fire | 0 or 1 fire at 100 to 130 m |
| Fire to its nearest other fire | 5 to 41 m (the far one 63 m) | 5 to 45 m; never under 4 m (the pile rule already keeps 4 m) |
| The cold walk between fires | About -19 feels-like (locked as a feeling) | No rule on the number. The distances above make the walk; the cold itself is not touched |
| Wood pile | 5.5 m from his place, 6.5 m from the hull fire | 5 to 7 m, outside the hull, 4 m clear of any other fire |
| Axe | 1.4 m from his place | Within 2 m, inside the wake hull |
| Bench | None is laid at the start on seed 1; he builds it | No rule needed unless a bench is given at the start |
| Trees for wood | 12 dead trees 8 to 40 m from his place; 3 within 15 m; nearest 12 m | Same sheet rows (zone.start.trees_*); no change |
| Lying sticks and logs | 8, at 4 to 15 m | Same sheet rows (zone.start.lying_*); no change |
| Places to search | 8 within 40 m (24 to 37 m), each beside a wreck part, under open sky | 6 to 10 within 40 m, none nearer than 20 m, each beside a piece |
| Walk-in hulls | 3 (mid 15.7 m, nose 11.1 m, tail 11.4 m long) | 3, Art's new pieces. Whole piece / hull / floor to walk on: nose 16.1 / 13.8 / 11.3 m, mid 22.0 / 19.4 / 18.2 m (15.0 m wide with its wing), tail 15.6 / 14.2 / 9.7 m |
| Step into a hull | Old model: floor up to 65 cm over the ground in places | 30 cm or less at every way in (the body steps 30 cm). The start check tests each way in, on every seed. Art's corrected pieces have a bent floor plate at each way in; see the test below the table |
| Patrol route | 4 points, 30 to 40 m from his place | Same sheet rows (patrol.route_*); each point on open ground |
| Where machines appear | 61 to 80 m from him, out of his sight (sheet: 60 to 120 m) | Same rule; no change |
| The wake hull's opening | Open over 185 degrees from his place, 9.7 m across at 3 m. Machines get in, but over ground their map calls closed | Every fire and the hull's opening reachable ON their map by a lane 3 m wide or more (their map has 1 m cells, so a lane is 1, 3 or 5 m) |
| Narrowest lane on their map, from 70 m out (measured 28 Dec) | To each fire: 3 m (F3, F4, F5, F6), 5 m (F7), 19 m and 23 m or more (F10, F9). To the hull's opening: 3 m. To his place and to the hull fire: 1 m, one cell. F8 is outside the measured box | Seeds 2 and 3 read the same, but seed 2's opening has only a 1 m lane: it would fail the rule |

The start check would print one line per seed and refuse a layout that is out of range.

**Art's corrected hulls, tried in a test scene (28 Dec, main 594c98867).** My own test: the body's size and its 30 cm step, on a flat floor, not the walker in Play.

| Hull | Flat, sunk 10 / 25 / deepest | Tilted to Art's limit, 8 sides down, 3 depths | Floor reached, least case | Lane on the machines' map |
|---|---|---|---|---|
| Nose | entered at all three | entered 24 of 24 | 35 of 36 m2 | 3 m to his standing point; 5 to 7 m into the hull |
| Mid (deepest 35 cm) | entered at all three | entered 24 of 24 | 78 of 86 m2 | 3 m to his standing point; 5 m into the hull |
| Tail | entered at all three | entered 24 of 24 | 39 of 43 m2 | 3 m at one turn, **1 m at another** |

- The plates slope 26 degrees flat. The body's limit is 45.
- At full tilt the highest step he needed onto a piece was 27 to 30 cm. My test lets him use the whole 30 cm, so it does not prove Art's 5 cm of spare.
- At full tilt he also walked some face of 44 to 45 degrees. I cannot say which face from this test; it is not a plate.
- **The tail still has only a 1 m lane at some turns.** Its roofed cave lies behind the narrow part. The layout must turn the tail's open front to the machines, as Art says, and the start check must measure it.

## A3. The wind rule for fire places

The seed turns the crash. Today that also turns the cold walk against the wind. One seed would walk into the wind, another would have it at its back.

**Rule: the layout is laid relative to the night WIND, never to north.**

- The first hull's opening, the start fire and the nearest long fires keep the same bearing from the wind on every seed.
- So the walk from the start fire to the nearest long fire has the same wind side on every seed.
- The seed still turns everything else: which pieces, their order, the far fires, the finds.
- One number is pinned in the sheet: the bearing of the slide line from the wind, with a small seed swing (stand-in: 15 degrees either way).
- **Each hull's open side is turned away from where its bank grows.** Art's pieces push their closed side into the bank; the drift then piles on the wind side. The rule keeps both off the ways in.

**Seed 1 today, read at the start (28 Dec):**

| Walk from the hull fire (the start fire) | Bearing | Against the wind |
|---|---|---|
| The wind blows toward | 170 degrees (about south) | |
| The middle of the hull's opening (from his place) | 90 degrees | 80 degrees off: the wind crosses the opening, it does not blow in |
| To F7, 5 m | 10 degrees | 160 off downwind: he walks into the wind |
| To F6, 14 m | 44 degrees | 126 off downwind: mostly into the wind |
| To the third fire, 45 m | 336 degrees | 166 off downwind: into the wind |

So the night you locked has **the wind across the hull's opening and every cold walk outward into the wind**. Coming home the wind is at your back. The rule pins those: opening 80 degrees off the wind, the near fires 120 to 160 degrees off downwind.

**Seeds 2 and 3 are the other way round today.** The crash is turned by the seed and the wind is not. There the wind blows toward 180 degrees; F7 lies 0 to 2 degrees off downwind and F6 about 40. He walks out to the near fires with the wind at his back and comes home into it. The opening is 75 degrees off on seed 2 and 20 on seed 3 (the wind blows nearly out of it). So the wind side you played is seed 1's alone until the rule is built.

**The cold uses 170 degrees (seed 1).** Read in the code, 28 Dec. The cold, the wind shelter, the snow and the flames all read one number, the snow's wind. The start sets it from the land: the wind blows from the land side of the camp. The other number in the logs (258 on seed 1) is the land's own regional wind. It only makes the wind stronger or weaker by place; nothing that chills him reads its direction.

Nothing turns the wind during the night. Only a debug key or a loaded save changes it. So the wind side of a walk holds from dusk to dawn.

**Seed 1 is the reference** (the Lead, 28 Dec): outward into the wind, home with it at your back. The rule must make every seed match that.

One caution. The opening's middle is a rough read (it is 185 degrees wide).

## A4. How it would be made

**A piece** is a drawn model, one solid shape, and one size number. Every landmark uses the same rule.

**A stamp** is a small change to the land's height, made from the seed alone: a place, a footprint, a height curve with a soft rim, and an optional ground tint. A crash, a daughter foundry or a tower is a list of stamps plus a list of pieces.

The order, in one pass:

1. The land, with every landmark's stamps already in it.
2. The crash cuts it: a gouge along the slide line, banks at its sides and nose, burnt ground as a tint. Each gouge is as wide as the wider of two measures: its piece's dug-in edge (Art marks it on every piece) or the piece's own width across the slide. That gives about 6 m for the nose and tail (their marked edges are only 2.4 to 2.6 m, narrower than the hull) and 18 to 20 m for the mid body, which slid sideways.
3. The pieces settle on the cut land and tilt with it.
4. Snow drifts against the pieces.
5. Wood and loot are laid on what is there.
6. The machines' map is made last.

No step reads a later step. Today's faults come from steps that lay a thing, then read the world again seconds later and move it.

What goes away: Art's bank models and snow plugs (a bank becomes real ground), the black soot sheets (burnt ground becomes a tint, so nothing can lie under a black lane), and most of the patches in B.

Two checks stay locked in the start line: the banks still shelter the start fire (shelter 0.9 or more at his place), and no bank at the hull is steeper than he walks (60 degrees, a stand-in).

## A5. Cost (estimate, nothing timed)

| Part | Days |
|---|---|
| Piece rule, size number, one lay loop, start check | 1.5 |
| Layout from the seed: fire places, wake spot, the wind rule | 2 |
| Banks by rule, soot as tint | 1.5 |
| Machines: body out of solids, feet on solids, real openings on their map | 1 |
| Proof on seeds 1 to 3 and the laptop | 1 |
| Stamp rule in the land, with proof that the kept land is identical | 2 |
| Crash stamps: gouge, side banks, nose bank, tint | 1.5 |
| Pieces settle and tilt on the cut land | 1 |
| Snow drift against the pieces | 1.5 |
| Start checks for shelter and slope | 1 |
| **Total** | **14** |

- "Banks by rule" and "crash stamps" partly cover the same work. The total may come down by about 1.5 days. I have not recounted it.
- Added start time: I expect under 0.5 s. The stamp rule itself is still not timed; the table below is the "before".

**The start today, timed on the home PC in batch (28 Dec; the laptop is slower and is not timed):**

| Step | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| First start: black until the world's scene is in | 11.6 s | 13.6 s | 12.2 s |
| A restart: black until the world is ready | 9.7 s | 15.2 s | 13.0 s |
| Land: the height field (1024 x 1024) | 7.7 to 8.0 s | 7.2 to 7.4 s | 7.5 to 7.8 s |
| Land: drawn ring and far land | 0.24 + 0.73 s | 0.25 + 0.72 s | 0.23 + 0.73 s |
| Biome map | 5.8 to 6.1 s | 5.7 to 5.9 s | 5.8 to 6.0 s |
| River surface | 1.2 s | 2.4 s | 1.2 s |
| Crash: the model laid and its floors read | 1.5 s | 1.5 s | 1.5 s |
| Crash: snow plugs at the hull (three passes) | 4.0 s | 8.1 s | 7.2 s |
| of that, in the two frames as the black lifts | 2.2 s | 3.8 s | 2.9 s |
| Crash: every other step of mine together | 0.4 s | 0.6 s | 0.5 s |

- The land and the biome map together are longer than the first-start black. Some of that work must run off the main thread or before the black is counted; I did not read which. Read them as each step's own time, not as a sum.
- **The snow plugs are the slow crash step, and they change most with the seed** (4 to 8 s). **This is a gain of the rebuild:** real ground replaces the plugs, so 4 to 8 s of the black start should go. They are not touched on the old model.
- Steps spread over many frames (wood laid, trees, finds) are not in the table.
- The land code is Coder 4's. It needs the Lead's grant, about 60 lines in two files.

## A6. What is yours to judge

1. **Does the far fire stay?** One fire stands 127 m out today. It changes what you see first.
2. **Is the wake hull always the nose piece?**
3. **Three fires moved by half a metre** so their start wood lies clear of the banks: F4, F5 and F6. Fire places are locked, so this is yours to accept or refuse.
4. **Banks made by snow drift may look worse than Art's sculpted banks.** Only a window can show that.
5. **A 2 m bank may not show from far**, or may pop in when you come near. The far land is coarser than the near ground.

## A7. The old model today (seed 1)

| What | Before this order | Now |
|---|---|---|
| Sticks lying under the black lane or a drawn face (636 dropped) | 212 | 4 to 5 |
| Start wood under a drawn face (83 pieces) | 4 | 0 in three nights; 1 to 2 in the start check |
| Machine samples with the body inside wreck steel, per night | 303 to 745 | 0 to 5 |
| Machine samples with feet sunk in a floor plate, per night | 1494 to 2176 | 0 in the last three nights |
| Machine crossed a wreck wall, per night | not measured | 0 in six nights, 1 in the seventh (a crate) |
| A bite through steel | possible | stopped by rule; none has come up in three nights |
| A stick left in the air when the snow under it is dug | 2 of 10 | those 2 now wake and drop until the wreck holds them |

Still wrong, and known:

- Two twigs in the dig test never fell. Unexplained. Left as it is on the old model.
- The two sticks at a wreck floor rim wake, drop 4 to 6 cm, then rest on the rim. Left as it is.
- One machine ran through a crate once in seven nights. Left as it is.
- Machines reach you inside the hull, which is what you chose. But they do it by chasing straight at you over ground their own map calls closed. That is a patch; the new pieces need real openings on the map.
- One spot in the nose hull lets a machine stand 15 cm inside the steel, on some nights.
- Stills of a machine held at the wall could not be made in batch: away from a fire the night is near black.

## A8. A bench at the wake hull

**Since 28 Dec the start reserves one bench spot** (the Lead's ruling: he builds the bench by hand, on one reserved spot). It is picked with his place and the hull fire. Lying wood keeps off it and its cell is closed on the machines' map from the start. The five points below are what stood before that.

| Seed | Bench spot from his place | From the hull fire | From the axe | Off his way out | Spots that fit, of 120 tried |
|---|---|---|---|---|---|
| 1 | 3.0 m, under the roof | 2.0 m | 4.0 m | 2.6 m | 2 |
| 2 | 3.0 m, under the roof | 2.7 m | 2.4 m | 2.4 m | 1 |
| 3 | 3.0 m, under the roof | 1.8 m | 3.0 m | 2.1 m | 3 |

- The spot is found on all three seeds, but with little to spare: one to three places fit. Most are refused because the old hull's floor is not level with his.
- Read it with `CrashWatchRig.BenchSpot(out at, out yawDeg)`; the bench faces him. When it is built, `CrashWatchRig.BenchStands(its solid)` makes it a wall to machines and bites and its top a floor for wood. 
- The spot's height is the floor he stands on (since 28 Dec; it was 14 cm too low on seed 1). On seed 1 that is 57 cm above his own feet: the old hull's floor is that uneven.
- `BenchStands` has now run once, in Coder 5's build: 58 floor spots. **Known and left:** wood laid by the fire's own lay does not see the bench top and is pushed out by the bench's solid. That lay is Coder 2's and wood behaviour is locked.
- The bench stands 1.8 to 2.7 m from the hull fire (accepted for the first slice). Whether that is too near the flame for a wooden-looking bench is yours and Art's to say.

No bench is laid at the start today. Coder 5 builds one there. From reading my own start code, not from a run, and without having seen the bench's code:

- **The start does not know a bench is coming.** His standing spot, the hull fire, the pile and the axe are picked by trying cells. A bench placed after them can land on one of them, or in his way out.
- **Lying sticks keep clear of a bench only if it stands before they are laid.**
- **The machines' map is made once, when the patrol starts.** A bench placed later is not on it, so machines would walk at it and be stopped only if its solid counts as a wreck wall.
- **The steel rule does not count a bench.** A machine could bite across it.
- **Wood dropped on the bench:** the wood's floor read is made once at the start and would not know the bench top. I do not know how such a piece would rest.

The simple way round all five: the bench's place is chosen in the same step as his spot and the hull fire, before the wood and the map.

# Part B: the working record (for the Lead and the coders)

## B1. The frank part, as first reported

1. **Today's crash layout is fixed, not from the seed.** The whole crash is ONE model, `CrashSite_v02`: three hulls, wings, engines, 200+ debris parts, two soot sheets and the drift banks, all at hand-set places inside that model. The seed picks only where the model stands and its turn (the flattest of 24 turns). The fire places, the bench, the wake spot and the banks are a Level Designer plan in metres for this one layout.
2. **A crash laid out by the seed is a new piece of work, and it is over 3 days.** It needs a layout rule (where pieces go, where the fires go, where he wakes), not only a solid rule. It also replaces the fire places he has played and locked (the walk between the long fires). I stop and report here, as the order says.
3. **The present method is closer to "one shape" than it looks.** Every hull, wing, engine and debris part already uses its drawn mesh as its solid. The bugs come from five readers that do not use that solid (list below), not from the hull solids being wrong.
4. **1.3 times cannot be done on the old model piece by piece without overlap.** The banks, wedges and soot sheets are drawn to hug the hulls at today's size. Scaling only the hulls leaves gaps and overlaps against them. Scaling the whole model moves the fires 1.3 times further apart (the locked night walk).
5. Art's new hauler pieces (stand-alone, own COL_ solid, built at 1.3, no soot sheets) are the right base for the new method. Building the method on the old one-piece model first would be mostly thrown away.

## B2. Counts before the grants (seed 1, batch)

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

## B3. Spawn order today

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

## B4. Where each reader gets the hull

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

## B5. Where they disagree

- **Soot against solid:** drawn 3 cm over the solid after the press (it hung up to 22.5 cm before the press existed). Twigs are 1 cm and sticks 2 cm, so they lay under it. 174 of the 212.
- **Drawn bank against its solid:** the drawn BERM_ snow is 1 to 8 cm over Art's COL_ shape in places.
- **Wood at rest against wood in flight:** a thin piece can pass a thin plate in one physics step; the rest rule then knew only the ground. F7 had no plate in the list.
- **Machine cells against the walls:** a wall in the edge of a 1 m cell leaves the cell open. A machine stands up to half a cell into the wall.
- **Machine feet against the floor:** on a hull floor plate its feet are up to 17 cm in the steel.
- **The 5 m open ring at the hull fire:** with every bank closed the machines could not reach him there. Cause still not known.
- **Parts with no solid:** 3 of 273 (two plug stand-ins and "stem").
- **Start wood against the rest:** laid by drawn tops before the soot is pressed, then moved again.

## B6. Sizes today

| Piece | Length | Outside height | Outside width | Faces |
|---|---|---|---|---|
| HULL_Mid | 15.7 m | 4.4 m | 4.2 m | 64 |
| HULL_Nose | 11.1 m | 4.4 m | 4.2 m | 266 |
| HULL_Tail | 11.4 m | 4.4 m | 4.0 m | 124 |

Inside, by Art's 18 cm wall: about 4.0 m wide and 3.8 m high where the tube is whole. I did not measure the inside myself. He is 1.8 m tall. The hulls are sunk in the snow, so the room he stands in is lower than 3.8 m.
The size is baked into the model: the scale on each part is 1. At 1.3: 20.4, 14.4 and 14.8 m long, 5.7 by 5.5 m outside.
What 1.3 touches on the old model: the banks and wedges fitted to the hulls, both soot sheets, the plugs and fills, the hull fire spot and his standing spot (picked by cells, so they move), the pile, the finds, the wind shelter rays, the camera inside, the machines' map. The texture would be 1.3 times coarser; I have not looked at it.
All the wreck's solids together have 59,030 faces in 238 shapes. The three hulls are 454 of them. The cost is in the banks and debris, not the hulls.

## B7. The piece rule, as first proposed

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

Cost: see A5.

**What I would do instead, now:** keep the old model as it is until Art's pieces are in. Ship the five gap mends on it (2 are done): soot solid, low solids as floor, machines out of walls, machine feet on plates, drawn bank on its solid. Build the piece rule and the seed layout on Art's new pieces, at 1.3, where it is not thrown away.

## B8. The stamp rule: what it touches in Terrain/ and its risks

The rule itself is in A4, its cost in A5. The director, 28 Dec: "Yes crash shape the land. All thing can shape the land to help the biomes or its land mark procedule generation."

Because a stamp is made from the seed alone, the land comes out the same every time it is made. So the kept land on Alt+R (Coder 2's LAND-KEEP-1) stays identical. Near ground and far land read the same height function, so they agree.

### What I would need to touch in Terrain/ (Coder 4's files)

| File | Change |
|---|---|
| `TerrainGen.cs` | `Height(x, z)` adds the stamps that cover the point. A stamp list on the generator, filled from the seed before any height is asked. About 40 lines |
| `TerrainOne.cs` | Builds the stamp list at start, before the ground window and the far land are made. About 20 lines |
| `GroundWindow.cs`, `FarLand.cs` | No change if both only call `Height`. I have not checked every path; a tint needs one more channel in the near ground's colour |
| `ValleyNet.cs` | None. It already stamps the river floor in its own way; I would not merge the two now |

### Risks

1. Snow drift from the grid may not look as good as Art's sculpted banks. That is a look he must judge in a window.
2. The far land is coarser than the near ground. A 2 m bank may not show from far, or may pop when he comes near.
3. The slide line gives the crash a direction. With the wind rule for the fires, that is two directions per seed to keep sensible.

## B9. What is still a patch

All of these go when the piece rule stands (piece = drawn model + its COL_ solid + a scale number):

1. **The wreck floor read** (10 cm grid, made once at the start from the solids and the drawn bank tops). It is a second reading of the shapes. It causes the buried-stick fault above.
2. **The soot solid**, 1 cm over the drawn sheet, so wood rests on the black lane.
3. **The drawn bank top as floor.** The bank's solid is lower than its drawn snow; the floor read papers over the gap.
4. **The machine body rule** (a per-step test: slide along the wall or hold the step). The machines' map still does not know the walls' true shape.
5. **The plugs and fills** (snow boxes in gaps, the pocket fill, the nose gap, the floor fill).
6. **The soot press and "wood onto the seen top"** at the start.
7. **The `solidFloors` switch.** Still there; it goes with the old model.
8. **Machines reach him over closed ground.** His hull place is closed on the machines' map; they get in by chasing him directly. The piece rule must give the map real openings (the Lead, 28 Dec).

## B10. Counts after the three grants (seed 1, hull night, patrol cap 9)

| Night | Machine samples | Crossed an upright wreck face | Body inside a wreck solid | Feet in a plate |
|---|---|---|---|---|
| 1 | 4458 | 0 | 0 | 0 |
| 2 | 5682 | 0 | 0 | 114 (at most 20 cm) |
| 3 | 5673 | 0 | 5 (one spot in HULL_Nose, 15 cm) | 0 |
| 4 | 5682 | 0 | 0 | 5 (a low wing piece the floor read left out; wings and engines are now in it, start check only) |

Before the grants: 303 to 745 inside a solid, 1494 to 2176 feet in a plate. So it is far lower, and it is not 0 on every night.

Wood under a drawn face in the 636-piece drop: 4 to 5 (2 under drawn bank snow, 2 under the leaning skin of HULL_Nose, 0 to 1 in DEB_Crate_27). Start wood: 4 of 83 under drawn bank snow (11 to 15 cm).

The two HULL_Nose pieces lie on open ground with the hull's leaning skin 13 to 14 cm over them. Wood uses continuous collision, and no piece was found inside the hull's closed volume. I read them as sticks that slid under an overhang, which is how a real stick lies. Not proven by eye; no window run was made.

## B11. Steel protects, and wood after the hull

**Steel protects** (the director: "No, steel protects"). A bite now needs a clear line from the machine to him. A wreck solid or a closed bank between them stops it: no harm, and the machine goes back to hunting him.

| Seed 1 hull night, cap 9 | Night A | Night B |
|---|---|---|
| Bites landed | 188 | 221 |
| Bites stopped by steel | 0 | 0 |
| Different machines that bit him | 7 | 7 |
| Biter's distance from him | 0.4 to 1.4 m | not read |

- **Machines do reach him inside the hull.** Seven different machines got in and bit him with a clear line. The hull is not a safe box.
- **No bite was stopped in either night.** Since the body rule keeps machines out of the walls, none stood behind a wall to bite. So the wall test has not fired in play yet.
- The test itself is checked at each start: of 16 places 6 m round his hull place, 12 have steel between them and him; the clear lines are 0 to 68 degrees (the hull's open mouth).
- His spot still counts as closed ground on the machines' map, yet they reach him. They come in by chasing him directly, not by the map. I did not measure the opening's width.

**Wood after the hull** (the director: "we should spawn the wood after the hull"). A fire's spot is now read over the whole lay of its wood (0.6 m round it), not only its middle. Start wood under a drawn face: 4 of 83 before; 0 of 83 in two nights; 1 to 2 of 83 in the start check's restart lives (1 to 4 cm, soot rim and one bank). Three fires moved for it: F4 1.0 m (was 0.5), F5 0.5 m (was 0), F6 2.0 m (was 1.5).

## B12. The wake-on-dig line (`bodies.Rest.Hook(bound)`)

A slip, mine. In 14ba97dc9 my edit put the comment before the call, so the call ended up inside the comment. It did not break anything in the floor hook. It is restored as its own commit.
Proof run (seed 1): 25 cm of snow taken from under a resting stick and a resting log. The log dropped 25.5 cm. **The stick dropped 0.4 cm: it did not fall in 8 s.** The cause was found later: see B13.

## B13. The stick that did not drop: the cause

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

**Mended later, by the Lead's order: see B14.**

**What it meant in play before the mend.** A stick lying across the rim of a soot lane or the foot of a bank may stay in the air when the snow beside it is dug or melts. Before this order the same sticks lay UNDER the black lane (212 of 636). So it is a smaller fault that replaced a bigger one, and it is still a fault.

## B14. The stick that did not drop: the mend, and the last night

The rule now tests "buried" against the snow alone, never against a wreck floor. Files: `Core/RestRule.cs` (a `Snow` read, used on the buried line), `FireScene/WoodBodies.cs` (takes the snow read, `Buried` uses it), `FireScene/WoodFireRig.cs` (hands the snow read in). Nothing about how a free stick lands or rolls.

Ten pieces, the snow under them dug 25 cm (seed 1):

| Piece | Before the mend | After |
|---|---|---|
| 5 on open snow (1 log, 4 sticks) | fell 24.7 to 25.1 cm; one stick only 0.4 | all fell 24.8 to 25.1 cm |
| 2 sticks at a wreck floor rim | 0.0 and 0.0 cm, never woken | woken; fell 5.9 and 4.2 cm, then rest 17 and 19 cm over the dug snow |
| 1 branch, 1 log on a wreck part | 0.0 and 17.9 cm | the same (right: the wreck holds them) |
| 2 twigs | 0.4 cm | 0.4 cm (the probe says "not at rest"; I have not found why) |

- The two rim sticks now wake. They stop after 4 to 6 cm. My reading is that the wreck floor's rim holds them. I have no still that proves it.
- The two twigs never fell, before or after. That is not this fault. Unexplained.
- The rule's own "held back as buried" count read 33 in this night and 2 in the night before. The new test can only hold fewer pieces per check than the old one, so I read this as a longer count, not more holding. Not proven.

**Hull opening (seed 1):** from his place the hull is open over 185 degrees, 9.7 m across at 3 m. 24 of those 37 places are open ground on the machines' map. No bench is laid at the start, so there is no bench distance to give.

**New in this night:** one machine crossed DEB_Crate_24 once (15 cm inside it for one sample, running, 51 m from him). First crossing in seven nights. Not chased on the old model.

## B15. Noted, not chased

One spot in HULL_Nose at (-20.8, -156.5) lets a machine body stand up to 15 cm inside the steel. Seen in 1 night of 4 at first, then 0 and 1 samples in two more nights. It stays as it is on the old model; it goes with the model.
