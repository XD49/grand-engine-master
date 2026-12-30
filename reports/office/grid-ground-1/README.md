# GRID-GROUND-1: can the ground level itself to the building grid?

Office, 30 December. Ordered by home (mail `20261230-115555`). A study from the code; no game file changed, nothing run in the game.

## For the director

- **Yes, the ground can do it.** Near you the ground is a sheet of points half a metre apart that the game already changes while you play: digging does it today. Your idea needs no new kind of ground.
- **The building grid already waits for it.** A build square is refused today when its ground is uneven. When you level it with the dig tool, the square turns valid within half a second. Your idea does that levelling by itself.
- **Today you cannot build on a slope steeper than about 10 to 14 degrees.** With your idea you can.
- **Snow, footprints and packed trails ride along.** They lie on the ground as a layer and move up or down with it.
- **Loose things must be made to follow:** sticks, stones, logs and the forest's litter lie everywhere, so they cannot be a reason to refuse a square. They are lifted or settled with the ground. For loose wood the game has that rule already; for the other things it is a small new piece of code.
- **Four things refuse a square:** a tree or stump standing on it, a wreck piece, a burning fire, and water close by.
- **In the dead forest a tree must refuse only its own square.** If every tree within 2 m refused, 14 squares in 100 would be left in a normal patch of forest, and no room for a 3 by 3 build. With "only its own square", 90 in 100 are left, and 4 places in 10 take a 3 by 3 build. For more room you fell trees first.
- **The enemies' map does not follow by itself either.** It gets one call after each change.
- **A step in the ground is not a wall.** The ground cannot make an upright face. A half-metre step comes out as a short bank, half a metre long and 45 degrees steep. You walk up it, and so do the machines. A one-metre step comes out as a 63-degree bank: closed to you and to them.
- **Snapping every square near a piece (your shape a) does not give a flat floor under a big build.** On a 20-degree slope a 6 by 6 build stands on 5 different levels. That is the nature of a slope, not a fault of the code.
- **One flat floor under a whole build moves a lot of earth.** A 6 by 6 build on a 20-degree slope would cut 1.4 m into the hill and move 64 cubic metres. On 10 degrees it is 0.7 m and 31 cubic metres.
- **Posts and walls already standing do not move with the ground.** So a square that carries a piece must never change. The first piece on a square fixes its level.
- **The save has a place for it already**, and it is small.

**My pick.** Only the square that gets a piece is levelled, to the nearest half metre, and only if no tree, wreck piece, fire or water is in the way. Loose things on it ride along. One metre round it the ground slopes back to the natural land, with no step on the outside. The more you build, the more squares are level: the terraces grow with the build, as you said. Price: about 6 to 8 days for the real land (a guess), mostly for the things that do not follow by themselves.

**The smallest thing to try first.** In the building test scene, behind a switch that is off: placing a piece levels its own square. About 2 days (a guess). You would see at once whether half steps look right.

**Three look questions for you.**

1. **The step between two levels**: a short steep bank of earth (what the ground can do today, my pick), or a real upright face (a new drawn piece, more work)?
2. **Half steps**: a wall on a square half a metre higher stands half a wall higher than its neighbour. Is that the look you want, or should walls only meet at whole steps?
3. **The outside edge**: sloped back into the land (my pick), or a visible step all round the build?

---

## For the coders

- **READ** = seen in the code, file and line. **WORKED OUT** = computed from what was read (`slope_sums.py`, here, with its output `slope_sums.txt`). **MEASURED** = an earlier run, named. **GUESSED** = my judgement.
- Lines are at trunk `db621ca97`, under `GrandEngine/Assets/_Survival`, unless marked **[F]** = `survival/play-forest-1 835e42435` (the 12 km land).
- **No cost in milliseconds was measured for this study.** Where an older run gives a number it is named; else the test that would give it is named.

### 0. The root fact: a stored sheet near him, a pure function far away

READ.
- **Near him the ground is stored.** `Terrain/GroundWindow.cs:10-16`: one `GroundData` that follows the player. `Terrain/TerrainSettings.cs:64, 65, 71`: points 0.5 m apart, pages of 32 m (64 x 64 points), 16 pages a side = 512 m.
- **Entering pages are made from the seed on worker threads** (`GroundWindow.cs:27-33, 98, 145`), "then any kept changes put back" (`:14-15`).
- **Past the window the ground is the pure function** `TerrainGen.Height` (`Terrain/TerrainGen.cs:177`).
- **The layer he asks for exists.** `Core/GroundData.cs:51-59`: `CellEdit`, "the player's change to one cell, kept apart from what the generator made (saves store only these)", with `Ground` = "metres added to the ground height (negative = dug)". Kept sparse (`:84`), read by every height call (`:135 GroundAt`), changed by `ChangeGround` (`:253`), which raises `CellChanged` (`:88, 297`).
- **It is in use today**: the dig tool (`Dig/DigRules.cs:49, 220`), and the build grid knows it: "Dig levelling flattens: the cells are read again every reReadS, so a levelled cell turns valid" (`Loop/Grid/GridBuild.cs:14-15`).
- **[F] The 12 km land uses the same window and the same layer.** The diff of `GroundWindow.cs`, `GroundData.cs` and `FarLand.cs` from trunk to `835e42435` adds only a copy of the freshly made base for a faster restart (`GroundWindow.cs` `CopyBase`, `PutBase` [F]: "only right after the land is made: nothing has changed a point yet") and one ground kind. Nothing in it touches the edit layer.

So a changed square is not a new layer to invent. The question is who reads the window and who reads the function.

### 1. Changing the height at run time

**Can it be done per 1 m square?** READ: yes, per 0.5 m point. A 1 m square is 3 x 3 points with its edges, or 2 x 2 if the square lies between points.

**A limit that matters for the look.** READ: between points the height is bilinear (`GroundData.cs:70, 495-503`). WORKED OUT: there is no upright face. Two neighbouring points at different levels give a ramp 0.5 m long: 0.25 m = 27 degrees, 0.5 m = 45 degrees, 1.0 m = 63 degrees. A square of 1 m then has at most 0.5 m of flat top beside a riser. The dig scenes have a finer ground over the same data (`Dig2/FineGround.cs:105`, used by the grid at `GridBuild.cs:243`); I did not read how fine it is or what it costs.

**What one change costs.** 
- READ: the change itself is one dictionary write and one event (`GroundData.cs:292-297`).
- READ: the drawn chunk (32 m) and its collider are made again: at once for a player's edit (`Core/GroundChunks.cs:326-331`), the collider "4-5 ms a chunk (laptop)" (`:382`, a comment in the code, not a run of ours).
- MEASURED, old: "worst chunk rebuild" 18 to 27 ms on 10 Dec (`reports/session-log/2026-12-10 Coder 4 - S0-MOVE*.md`), in the valley scene of that day, before the PERF work. Not the real land of today.
- **Not measured: a levelled 5 x 5 m box on the real land.** The test: as `Core/Tests/PerfChunkTests.cs:31-32, 93-119` digs a 3 x 3 patch, level a 5 x 5 m box on `TerrainOne`'s window, call `FlushTracked`, time the frame; once inside one chunk and once on a corner of four.
- Memory: 4 floats a changed point (`GroundData.cs:53-59`), plus the dictionary's own cost. GUESSED: under 100 bytes a point, so 500 squares (about 2,000 points) under 200 KB.

**The far land and the 12 km tiles.** READ: `Terrain/FarLand.cs:8-10`: drawn "straight from the generator", "with a hole wherever the real ground chunk is drawn", 4 m cells near, 8 and 16 m farther, no colliders. So it never sees a change, and it does not need to: a changed square is always inside the near chunks while he is within the window. From farther than about 250 m he would see the natural land under a build; a half-metre difference on 4 m cells is not visible. GUESSED: no work needed there.

### 2. What follows the ground today

| Thing | Follows? | How |
|---|---|---|
| The drawn ground and its collider | Yes | READ `GroundChunks.cs:129` hears every change |
| Snow depth and its drawing | Yes | READ `GroundData.cs:147-161`: the surface is ground plus snow, one layer per point. The snow rides up or down, its depth unchanged |
| Footprints and packed trails | Yes | READ: packed and loose are numbers of the same point (`:82`); the fine prints hear changes (`Core/SnowPrints.cs:56`) |
| Drifting snow | Yes | READ `Snow/ValleyDrift.cs:76, 118` reads `GroundAt`. GUESSED: snow will gather at the foot of risers |
| The player | Yes | He walks on the collider (`Core/Walker.cs:135`) |
| Loose wood: sticks, logs, kindling, held and laid pieces | Down: yes. Up: **buried** | READ `Core/RestRule.cs:22-40`: a piece wakes and settles when its ground is "dug, levelled or melted". But where the rule is set to bury (`FireScene/WoodBodies.cs:86`, `Bury = true`), ground that **rises** under a piece leaves it where it lies (`RestRule.cs:36-38`). The lift exists: `IRestPiece.Lift` (`:18`), used when the rule is not set to bury |
| The forest's litter [F] | As loose wood | READ `Camp/ForestLitter.cs:65` [F]: laid as the game's own wood when he comes near, at the surface of that moment. A piece not laid yet takes the new ground by itself; a laid one is loose wood |
| Soot on snow | GUESSED yes | It is kept per snow point (`Core/SnowSoot.cs:83`); not read further |
| Things of the item sheet (stones, rocks, reeds and the rest) | **No** | READ `Items/ItemsRig.cs:218-221, 262`: the height is asked once, when the thing is made. No call seats a made thing again; it follows only after its cell left and came back. A rock has a body that sleeps until `ItemThing.Disturb` wakes it (`:17`): that lets it fall when the ground drops, and does not lift it when the ground rises |
| Trees and stumps | **No** | READ `Terrain/TerrainTrees.cs:82, 123`: once, when made |
| Cover rocks, crash pieces, sleepers | **No** (GUESSED) | Laid once; `CrashWatch/CrashWatchRig.cs:2272` asks the height when it lays. Not read piece by piece |
| Enemies standing | Yes for their bodies (GUESSED), **no for their map** | READ `Swarm/SwarmRig.cs:185-201`: the 1 m map's heights are read at the start and when a scene hands over solids (`:474`), not when the ground changes. A call for a box exists (`:187`) and the ice scene uses it (`Loop/IcePlay/IceField.cs:216`) |
| Water | Half | READ `GroundData.cs:140, 145`: a point is wet where the water level is over its ground, so lowering ground beside a pond floods it. The drawn water sheet is a stand-in made from the land (`Terrain/WaterSurfaces.cs`, head); GUESSED: not made again |
| Building pieces | **No** | See point 6 |
| The item placer, the rocks' and sleepers' rules | No, and they should not | READ: they ask the pure function (`Items/ItemPlacer.cs:212, 256`). A levelled square must not change what the seed places |

**What that means.** Each "No" is a thing that floats or sinks by up to the height moved.

**Corrected 30 Dec (the Lead):** the first version said "a square with a thing on it is not moved". That fails in the forest: 1,000 to 2,000 placed things lie within 125 m of him, plus the litter, so nearly every square would be refused. Loose things must move with the ground.

| Loose thing | The call that lifts or settles it | Exists? |
|---|---|---|
| Loose wood and litter, ground goes **down** | `RestRule`: the piece wakes, falls, freezes again | Yes (READ `RestRule.cs:22-27`) |
| Loose wood and litter, ground goes **up** | `IRestPiece.Lift(dy)`, then wake | The call exists (`:18`); the fire scene's rule buries instead (`Bury = true`). **To write:** a rise made by levelling lifts, a rise by snowfall still buries. A few lines in `Core/RestRule.cs` or `FireScene/WoodBodies.cs` |
| Things of the item sheet | none | **To write** in `Items/ItemsRig.cs`: for the changed box, every made thing whose spot lies in it is set to the new surface (the same `SurfaceY` it was made with). The thing's saved place is its x and z, so nothing in the save changes |
| The swarm's map | `SwarmRig.ReadGround(min, max)` | Yes (`Swarm/SwarmRig.cs:187`); it must be called |

**What still refuses a square**, GUESSED: a tree or stump on it, a wreck piece, a burning fire, water within 2 m. These cannot ride along: a tree's and a wreck piece's place is worked out from the seed, a fire's snow and soot are bound to its points, and water floods lowered ground.

**How much forest that leaves.** WORKED OUT by `forest_room.py` (output `forest_room.txt`) from the dead forest's own rule [F]: cells of 3.4 m, one tree at most per cell, moved up to 0.36 of a cell, a tree in 72 of 100 cells in a normal patch (35 in the thinnest, 95 in the thickest; `Terrain/DeadForest.cs:16, 78-81` [F], `Tables/forests.csv` row `dead_tree`). Share of places left free, in per cent:

| Patch of forest | A tree refuses | One square | A 3 x 3 build | A 6 x 6 build |
|---|---|---|---|---|
| Thinnest (3.0 trees per 100 m2) | its own square | 95 | 69 | 24 |
| | squares within 1 m | 76 | 43 | 10 |
| | squares within 2 m | 46 | 20 | 3 |
| Normal (6.2) | its own square | 90 | 41 | 3 |
| | squares within 1 m | 53 | 12 | 0 |
| | squares within 2 m | 14 | 1 | 0 |
| Thickest (8.2) | its own square | 86 | 26 | 0 |
| | squares within 1 m | 39 | 2 | 0 |
| | squares within 2 m | 3 | 0 | 0 |

- **"Within 2 m" closes the forest**: 14 squares in 100 in a normal patch, 3 in the thickest.
- **So a tree should refuse only the square it stands on.** In the sloped rim beside it, the ground point nearest a trunk is left as it is, so the tree's foot does not move.
- **A 6 x 6 build needs felled trees in any patch but the thinnest.** That holds without any levelling too: the trees stand in the way of the walls. Whether a stump refuses like a tree is his to say; here it is counted as one.
- The sum leaves out the forest's 1.8 m least gap between trees (a little more room than shown) and the living forest, whose spacing was not read.

### 3. Saving

READ.
- The window's changes are in the save already: `Terrain/TerrainOne.cs:271-277` (`WriteWindow`), `GroundWindow.cs:216-250`. A page with any change is kept whole.
- One page costs (`GroundData.cs:386-395`): 2 floats for every point's snow = 64 x 64 x 8 = 32,768 bytes, plus 20 bytes for each changed point, plus its water if it has some.

WORKED OUT, 500 changed squares:
- About 2,000 changed points x 20 bytes = **40 KB**.
- The pages they lie in: a camp of 500 squares fits in 1 to 4 pages = 33 to 131 KB of snow. Those pages are kept anyway as soon as he has walked on them, since footprints are changes too.
- **My KEPT list is not the place for the squares.** It holds things with an id; ground points have a home that already loads, shifts and saves them. Putting them in both would give two truths.
- Not measured: the bytes of a real save with 500 levelled squares. The test: level them in the window, write, compare the file's size before and after.

### 4. Co-op later

GUESSED, from what was read.
- **The order of changes matters.** Whether a square may move depends on what stands on it at that moment. So the host must decide and send each change; a guest must not work it out for itself.
- **Send heights, not rules.** The result of a levelling is a few points with a height each. Sent as numbers, both PCs hold the same ground whatever their floats do.
- **A guest that joins late** needs the host's changed pages. The page format for the save (`GroundData.cs:386`) can carry them.
- **Loose things that wake and fall** (`RestRule`) are physics and will not land the same on two PCs. The host owns where they come to rest.
- Nothing in the ground layer itself stands in the way: it is small, sparse data keyed by world point.

### 5. The two shapes on 10, 20 and 35 degrees

WORKED OUT by `slope_sums.py` on a plane, squares of 1 m along the world's axes. "Within 2" = a square whose middle is within 2 m of the build's outline. The bench is taken as one square (GUESSED: its real footprint was not read). (c) is a third shape I add: the build's own squares all at ONE level, the rings outside sloped back.

**One bench alone**

| Slope | Shape | Squares moved | Highest riser | Jump at the outer edge | Most a point moves | Earth moved |
|---|---|---|---|---|---|---|
| 10 | (a) | 24 | 0.5 m | 0.24 m | 0.31 m | 3.2 m3 |
| 10 | (b) | 24 | 0.5 m | none | 0.31 m | 2.2 m3 |
| 20 | (a) | 24 | 0.5 m | 0.36 m | 0.33 m | 3.4 m3 |
| 20 | (b) | 24 | 0.5 m | none | 0.33 m | 2.0 m3 |
| 35 | (a) | 24 | **1.0 m** | 0.40 m | 0.53 m | 4.9 m3 |
| 35 | (b) | 24 | **1.0 m** | none | 0.43 m | 2.8 m3 |

**A 6 x 6 build**

| Slope | Shape | Squares moved | Levels under the build | Highest riser | Jump at the outer edge | Most a point moves | Earth moved |
|---|---|---|---|---|---|---|---|
| 10 | (a) | 96 | 3 | 0.5 m | 0.24 m | 0.31 m | 13 m3 |
| 10 | (b) | 96 | 3 | 0.5 m | none | 0.31 m | 11 m3 |
| 10 | (c) one level | 96 | 1 | none | none | 0.69 m | 31 m3 |
| 20 | (a) | 96 | 5 | 0.5 m | 0.32 m | 0.37 m | 15 m3 |
| 20 | (b) | 96 | 5 | 0.5 m | none | 0.37 m | 12 m3 |
| 20 | (c) one level | 96 | 1 | none | none | **1.42 m** | 64 m3 |
| 35 | (a) | 96 | 6 | **1.0 m** | 0.50 m | 0.53 m | 20 m3 |
| 35 | (b) | 96 | 6 | **1.0 m** | none | 0.53 m | 16 m3 |
| 35 | (c) one level | 96 | 1 | none | none | **2.73 m** | 123 m3 |

**Turned 15 degrees**: the same within a few squares (100 squares, not 96, for the 6 x 6), but the build stands on 7 or 8 levels at 20 and 35 degrees, not 5 or 6: the world's squares cut across the build's own squares, so one build square can lie on two levels. Full numbers in `slope_sums.txt`.

**What the numbers say.**

- **In words, (a):** a patch of small flat squares like a paved stair, each half a metre above the last, every 2.8 m on 10 degrees, every 1.4 m on 20, and on 35 degrees a step of half a metre or a whole metre on every square. Round the patch a small lip of up to half a metre against the untouched ground.
- **In words, (b):** the same stair, but the lip is gone: the outer metre slopes back into the land. It moves less earth than (a), not more.
- **The 1 m cap of (b) never bites.** A square that snaps to the nearest half metre of its own middle moves 0.25 m there and at most 0.53 m at a corner, on any of the three slopes. The cap only matters for (c).
- **Neither (a) nor (b) gives a level floor under a build.** They give a stair. Building pieces stand a whole metre high (`Loop/Grid/GridWall.cs:18`) on the level of their own square (`GridBuild.cs:281-286`), so walls on a stair of half steps stand at half heights beside each other. That is look question 2.
- **(c) is the level floor, and it is dear.** At 20 degrees a 6 x 6 floor cuts 1.42 m and leaves a bank of up to 56 degrees above it. At 35 degrees it is 2.73 m. With a 1 m cap, one level carries a 6 x 6 build up to about 14 degrees and a 3 x 3 build up to about 25 (WORKED OUT: half the build's width times the slope).
- **Today's rule** (5 heights of a square within 0.25 m, `GridBuild.cs:14, 48`) passes a square up to 14 degrees when it lies along the slope and 10 degrees when turned 45. Past that he cannot build at all today.

**When a riser becomes a wall.**

| Riser | As the ground draws it | He | Small machines |
|---|---|---|---|
| 0.25 m | a 27 degree bank | walks it | walks it |
| 0.5 m | a 45 degree bank | walks it slowly: his cap is 50 degrees (`Move/MoveSettings.cs:96`) | walks it: under 0.9 m a square (`Swarm/SwarmRig.cs:29, 222`) |
| 1.0 m | a 63 degree bank | **closed** to walking | **closed** going up (over 0.9 m); they jump down it (under 2.5 m, `:30`) |

READ for the limits, WORKED OUT for the banks. If a riser were a real upright face (look question 1), he could not walk up even 0.5 m: his step is 0.3 m (`Core/ValleySettings.cs:71`, `Walker.cs:135`). So upright half steps would need a jump or a stair piece everywhere, and banks do not.

**Turned grids.** READ: a build's squares lie on its slab's own axes (`GridBuild.cs:12-14`); the ground's points lie on the world's. WORKED OUT: levelling by WORLD squares under a turned build leaves build squares that straddle two levels, which today's flatness rule then refuses. So the square to level must be the **build's own square**: every ground point inside it gets the level. That works at any angle, because a flat patch is flat however it is turned; only its rim is cut in half-metre points and so is a little ragged (GUESSED: up to half a point, 0.25 m).

### 6. Posts and walls already standing

READ.
- A column's foot is fixed by its ground piece: `GridBuild.cs:281-283`, "the column's ground piece sets it (so a stack is straight)". The piece keeps its own height once it stands.
- Nothing in `Loop/Grid` hears a ground change (no listener on `CellChanged`; the cells' heights are only read again for the validity of EMPTY squares, `:14-15`).

WORKED OUT: so when the ground of a square with a post moves, the post stays where it was.
- **Ground goes up 0.5 m:** the post's lower half is in the earth. The wall is half a metre lower than it looks to the enemies' climbing rule, which measures wall top over ground (`SwarmRig.cs:245`).
- **Ground goes down 0.5 m:** the post hangs with a half-metre gap under it. The support rule counts a level-0 piece as standing on the ground (`GridBuild.cs:326-339`); GUESSED: it does not look at the real height, so nothing falls, and he and the machines' bites can pass under it.
- **A neighbour square moves:** the post's own square is not changed, but the ramp between them starts at the shared edge points. If those move, the ground at the post's foot tilts.

**The safe order**, GUESSED:
1. **The first piece on a square fixes its level.** The square is levelled before the piece is set, never after.
2. **Only free squares move.** A square with a piece, and the ring of points round it, is frozen. A neighbour's ramp must fit inside the neighbour's own square.
3. **A square that cannot be levelled within the cap is refused**, with the reason on screen, as an uneven square is refused today.
4. **Taking the last piece away does not put the ground back.** (Else a wall taken and set again would pump earth.) Whether old terraces should heal is a later question.

### 7. Recommendation

**The pick: level only the build square that receives a ground piece, to the nearest half metre, with a sloped rim, free squares only.**

- The level is the half metre nearest the natural height at the square's middle, so no point moves more than about 0.55 m up to 35 degrees.
- The rim: the metre outside the square slopes back to the natural ground, except toward a square that is already levelled or frozen.
- Between two levelled squares the riser is the ground's own bank (0.5 m = 45 degrees).
- Loose things on the square and its rim ride along (point 2). A square is refused only for a tree or stump on it, a wreck piece, a burning fire, or water within 2 m.
- After each change: the swarm map is read again for the box (`SwarmRig.cs:187`).
- No "every square within 2": it moves five times the squares for the same build (WORKED OUT: 96 against 36 for a 6 x 6), and each moved square is one more place where a thing can float. The terraces still grow with the build, square by square.

**Price**, GUESSED:

| Part | Days |
|---|---|
| The smallest version: in the building test scene, one switch, off. A ground piece levels its own square and rim; free squares only; check that off changes nothing | 2 |
| The real land's window: the refusal rules for trees, wreck pieces, fires, water; the swarm map's re-read | 2 |
| Loose things ride along: the item sheet's things seated again, loose wood lifted on a rise, with a check that nothing floats or sinks after 100 levelled squares in the forest | 1 to 2 |
| Proofs: save and load with levelled squares, the frame's cost for one change (the test of point 1), turned builds at 15 degrees | 1 to 2 |
| Together | 6 to 8 |

"Loose things ride along" is the day or two the correction adds.

Not in that price: an upright riser as a drawn piece (look question 1), healing old terraces, co-op.

**Whose files.** The ground layer is called, not changed: `GroundData.ChangeGround` is public. The new lines would be in `Loop/Grid/` and one call into `Swarm/` (owners at home), in `Items/ItemsRig.cs` (office), and a few in `Core/RestRule.cs` or `FireScene/WoodBodies.cs` (their owners). `Terrain/` and `Snow/` need no line (GUESSED until the smallest version is built).

### Weak points

- **Nothing was run.** Every "follows" in point 2 is from reading; the drift and the soot were read only at the lines named.
- **No cost was measured**; the two numbers given are a code comment and runs of 10 December on older code.
- **The bench's real footprint was not read**, nor the crash pieces' and rocks' code piece by piece.
- **The fine ground of the dig scenes was not read.** If the real land gets it, risers could be sharper than 0.5 m ramps.
- **The building grid is in test scenes only today** (GRID-PATH-1, READ there). How it comes to the real land is not part of this study.
- **The sums are on a plane.** Real slopes are uneven; the squares and risers will scatter round these numbers.
- **"Within 2" and "the bench is one square" are my reading** of his sentence.
- **The forest sum is for the dead forest only**, from its rule, not from a count in the game. The living forest's spacing and the cover rocks' were not read.
- **Whether a made item has a body that physics can move** was read only for rocks (`ItemsRig.cs:17`); the page assumes every made thing can simply be set to the new height.
