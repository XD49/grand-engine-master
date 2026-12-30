# BUILD-SYSTEM-1: the whole building system

A design. Nothing is built, no game file changed, nothing was run in the game.

## For the director

**What stays.** Every piece sits in the middle of its 1 m square. Posts, walls, floors, the stair and their rules are as you played them. The land is never changed.

**What is new.** Four pieces and one way of counting.

| Piece | What it does |
|---|---|
| Wood column, 1 or 2 high | Goes from a level down to the ground, as far as the ground asks. Its foot sinks in; it never hangs |
| Wood beam, 2 long | Lies at the top of a level; you walk on it. Walls and columns may stand on it |
| Rock block | The only foundation: one full block, its foot sinks in. Carries everything; closes the space under a floor |

**The rule, three sentences**

1. A piece holds if what it stands on holds.
2. A floor holds 3 squares from a column top, a wall top or a beam. (Today's rule.)
3. A line of beams holds 4 squares past its last column, and 8 squares between two columns.

So a floor alone still reaches 3, as today. With beams you build longer: walls 4 squares out over a cliff and a deck 7 out, or 8 clear squares between two columns. A floor carries no wall, so a house needs beams under its walls, and beams need real columns: one column no longer holds a house.

**On the land**

| Where | What happens |
|---|---|
| Flat ground | As today. Columns are not needed |
| Slopes of 10, 20, 35 degrees | The first piece fixes the level. A 3 by 3 hut stands on 4 columns of 1 and 2 m. A 6 by 6 needs columns up to 2, 3 and 5 m |
| Cliff edge | Beams 4 out, floors 3 more |
| Hollow | 8 squares of beam from rim to rim; wider needs a column in the hollow |
| Rock step | Like a slope: columns or rock blocks below the step |
| Frozen pond | A foot on ice or in water is refused. You bridge it from the shore |
| Deep snow | A foot goes down to the earth under the snow, so melting never leaves it hanging |
| Thick dead forest | A floor may leave a hole round a standing tree: 77 places in 100 take a 3 by 3, against 45 without the hole. A 6 by 6 still needs felling |
| Wreck piece | You build beside it. It carries nothing |

**Turning.** Our pick stays: each build turns freely in 15-degree steps. Two builds never share a piece; to join them you extend one. Raised floors do not change this pick.

**Enemies.** The space under a raised floor is open to them. They gather under you and gnaw the columns; what loses its hold creaks and falls, nearest the break first. Today they could bite you through a floor 1 m up; the plan closes that.

**Cold and fire.** A floor is already a roof against falling snow where that switch is on. It gives no wind shelter today, and wood laid on a raised floor falls through it. Both are in the plan. Snow load: not worth it.

**Size (guesses).** About 17 to 22 days in eight steps, each of which you can play, all behind one switch that is off. The first, a floor on columns on a slope, is about 3 days.

**Five questions for you**

1. **Open underside?** Machines walk under a raised floor; rock blocks close it. Our pick: yes.
2. **A hole round a tree?** A floor may leave one square out for a standing tree. Our pick: yes.
3. **A longest column?** The rule lets a column go 9 m down a cliff if you can pay for it. Our pick: no limit; its cost is the limit.
4. **Fire on a wood floor?** Our pick: at first a fire burns only on the ground or on a rock block.
5. **A bite through the floor?** Our pick: no. A floor stops a bite from below, so they must gnaw.

Seven rough pictures go with this page (shapes and counts only).

---

## For the coders

- **READ** = seen in the code at trunk `db621ca97`, paths under `GrandEngine/Assets/_Survival`. **READ (OC)** = read by the Office Coder for this page (`grid-facts.md` in the notes folder), not by me. **WORKED OUT** = computed by `rules.py` here or `frame_sums.py` in GRID-FRAME-1. **CHECKED** = looked up on the web. **GUESSED** = my judgement.
- Base: `office/grid-frame-1` `bd503520f` (what `Loop/Grid` has today, the foot sums, the forest sums). **[F]** = `survival/play-forest-1` `835e42435`.
- What the order FIXES is not reopened.

## 1. Structural integrity

### The rule (the pick)

> **A piece holds if what it stands on holds.**
> **A floor holds 3 squares from a column top, a wall top or a beam.**
> **A line of beams holds 4 squares past its last column, and 8 squares between two columns.**

| Piece | Number | In his words |
|---|---|---|
| Floor | 3 from a support | as today (20 Dec) |
| Beam, past its last column | 4 squares | two beams |
| Beam, between two columns | 8 squares | four beams |
| Column, wall, stair, rock block | none | hold if what is under them holds; walls beside each other as today |

- **What carries what:** ground carries rock block, column, wall. Rock block and column carry everything. A beam carries walls, columns and stairs. A wall top carries a floor or a beam. A floor carries nothing but him and a box, as today.
- **A support for a beam line** is a column, wall top or rock block under it, or its end lying against a beam that sits on a support or between two.
- **Height:** no limit on a column stack, as wall stacks have none today (READ `Loop/Grid/GridBuild.cs:296-320`).
- **What it does to what he has played: nothing.** Floors keep 3 (READ `:55, 457-470`). Walls keep today's rule. Only the new pieces get the new numbers. This withdraws question 1 of GRID-FRAME-1 (walls under one rule): the order fixes walls as they are.
- **Why the beam is the "integrity":** a floor carries no wall. So a house needs beams under its walls, and beams need a column at their end or two columns. One column can still hold a patch of floor, as one wall post does today, but not a house.

### Three rules, six builds

WORKED OUT, `rules.txt`. Rule 1 is GRID-FRAME-1's (everything lying reaches 3). Rule 2 is the pick. Rule 3 is the fading strength of Valheim's kind: 100 at the ground, less 10 a metre up, less 25 a square sideways (12 along a beam), holds from 10.

| Build | 1. Reach 3 for all | 2. Reach and span (pick) | 3. Fading strength |
|---|---|---|---|
| Hut 3 x 3 on 20 degrees, 4 corner columns, walls on beams | holds | holds | holds |
| The same hut on one corner column | 7 of 8 walls hold | **4 of 8 walls hold** | all hold |
| The same hut on one column under the middle | all hold | **no wall holds**, the floor does | all hold |
| Fewest columns for the whole hut | 1 | **2** | 1 |
| 6 x 6 on 9 columns by eye | holds | holds | holds |
| 6 x 6 on its 4 corner columns | 4 floors fall | **holds** (beams span the sides) | 2 floors fall |
| Off a cliff: walls how far out | 2 m | **4 m** | 6 m |
| Off a cliff: deck how far out | 3 m | **7 m** (4 of beam, 3 of floor) | 6 m |
| Bridge between two columns: floors alone | 6 m | 6 m | 4 m |
| Bridge between two columns: beams | 6 m | **8 m** | 10 m |
| Platform on a tower 1 / 3 / 5 / 8 m high: floor reach | 3 / 3 / 3 / 3 | 3 / 3 / 3 / 3 | 3 / 2 / 1 / 0 |
| Hut loses one downhill corner column | nothing falls | nothing falls | nothing falls |
| Hut loses both downhill columns | nothing falls | **2 walls and their beam fall** | nothing falls |

**Why rule 2**
- **Rule 1 has no beams to speak of.** A beam reaches no farther than a floor, a bridge is no longer with beams than without, and one column holds a hut.
- **Rule 3 breaks a fixed rule.** "Floor on any wall height, 3 m reach" does not survive a strength that fades with height: on a 5 m tower the floor reaches 1. Its numbers can be tuned, but then he must read colours to know what holds. He cannot predict it by counting.
- **Rule 2 is counted on one hand:** 3 for a floor, two beams out, four beams between. Beams build longer (8 against 6, 7 m off a cliff against 3). A house needs real columns under its walls.
- **Its weak spot:** nothing weighs anything. A wall at the far end of a beam costs nothing. That is the price of a rule he can count.

### How other games do it (method only)

CHECKED on the web, 30 Dec; community pages, not the makers' own.

| Game | Method | Source |
|---|---|---|
| Valheim | A support number spreads from the ground and fades with each piece: a cap per material, a loss going up and a bigger loss going sideways. Wood: 100, loses 1/8 up, 1/5 sideways. Stone: a high cap, but loses everything in one sideways step. Weight plays no part. The best colour is blue | gamever.io "Why your Valheim build collapsed"; valheim.fandom.com "Stone structures", "Wood iron structures" |
| 7 Days to Die | Each block has a mass and a load it can hold sideways; a block's reach is load divided by mass (wood about 8 blocks). Straight up is unlimited | 7daystodie.fandom.com "Max Load"; gamever.io "How structural integrity works in 7 Days to Die" |
| Rust | A percentage per piece: full on the ground, less the farther up or out. Shown when he looks at a piece with the hammer | xgamingserver.com "Rust base building guide"; rust.facepunch.com devblog 35 |
| Conan Exiles | Foundations on the ground are full; each piece away loses some; at nothing it falls; a piece at 20 or less takes no more | xgamingserver.com "Conan Exiles building guide"; conanexiles.com wiki copy |

- All four are of rule 3's kind: a number that fades from the ground. None counts squares between two supports.
- **On home's "similar to Valheim":** in Valheim nothing snaps to a grid, and support fades with height. Ours is a grid with whole levels and a count that does not fade with height. The likeness is only that columns and beams carry.
- I could not confirm Valheim's full colour scale (green, yellow, red) or Conan's exact loss per piece from these pages, so the page does not state them.


**How he sees it.** What, not how it looks.
- **Before placing (picture 6):** the ghost says the level; for a column its length in parts and how much of it sinks; for a beam or floor its count from the support ("4 of 4"); and when it does not fit, why, in words, with what to do ("6 past the column (4 at most): set a column").
- **After placing:** a piece at the end of its count (a floor at 3, a beam at 4) is the one that falls first. Whether that is shown on the piece is his to say; the count is known to the game for every piece.
- **Today:** the game already says "2 from a wall top (3 at most)" when a floor is set (READ `Loop/Grid/GridBuild.cs:423`), and the refusal reasons in words (`:296-320`).

**What falls, in what order (picture 7).** READ, today's two mechanisms, kept:
- Lying pieces (floor, beam) that lost their hold creak 0.6 s, then fall one every 0.3 s, nearest the break first; a support set back in time saves the rest (`Support`, `:478-501`; `:56-57`).
- Standing pieces (wall, column, stair) left with nothing under them break one frame later (`SagTick`, `:517-528`).
- A falling unit drops everything on it, and the fall hurts 10 per 2 m (FIXED, 20 Dec).
- A column 2 high is one piece: gnawed through, all of it goes.

## 2. The landscape

Foot and column sums are WORKED OUT in GRID-FRAME-1 (`frame_sums.txt`), forest sums there too, spans in `rules.txt` here.

**The level, everywhere.** GUESSED (a plan). Today every square has its own height (READ `:281-286`). New: the first piece of a build (bench, rock block or column) fixes level 0 at the highest ground under its square; all levels are whole steps from it. Builds started before the switch keep their height per square.

**What a foot reads.** Today a build square reads the **snow's top** (READ (OC) `:243`, `Core/GroundData.cs:147-151`), and nothing moves a piece after it is set (READ (OC) `GridWall.cs:62`). So a piece set on deep snow hangs after a melt. A column's or rock block's foot must read the **earth** under the snow, at the lowest point under the foot.

| Landscape | How a build starts | What the columns do | Refused, and what he is told |
|---|---|---|---|
| Flat ground | As today; walls straight on the ground | Not needed | As today |
| Slope 10 / 20 / 35 (picture 1) | First piece fixes level 0 | Whole metres down to the lowest ground under the foot; the rest sinks: at most 1.1 / 1.2 / 1.35 m (1.5 m turned 45). 3 x 3 hut: 4 columns of 1 and 2 m. 6 x 6: tallest 2 / 3 / 5 m | A wall straight on the slope, as today "not flat here"; add "set a column or a rock block" |
| Cliff edge (picture 2) | On the top | Beams 4 past the last column, walls that far; floors 3 more: a deck 7 m out. A column from the overhang goes down to the ground below, however deep | The 5th beam square: "6 past the column (4 at most): set a column" |
| Hollow (picture 3) | On one rim | 8 squares of beam rim to rim; wider: a column in the hollow, as long as it is deep | Nothing new |
| Rock step | On the upper side, or below with columns up to it | As a slope: the foot finds the lowest ground. A rock block under the step's edge sinks up to its own depth | A wall on the step's edge: "not flat here" |
| Frozen pond | On the shore | Beams 4 out over the ice, or 8 across a narrow arm | A foot on ice or water: "ice does not carry a build" (GUESSED pick: the ice can break, and a hole floods) |
| Deep snow | Level 0 from the earth, not the snow | The foot goes through the snow to the earth | Nothing; the snow round a foot is left as it lies |
| Thick dead forest [F] | Anywhere a first piece fits | Only column squares must be free on the ground; a floor may leave a hole round a tree | A floor or beam on a square a trunk stands in: "a tree stands there: leave the square open, or fell it" |
| Wreck piece | Beside it | Columns and rock blocks as on any ground | A square a wreck piece fills; a beam resting on the wreck: "the wreck carries nothing" (rock is the only foundation) |

**The forest in numbers.** WORKED OUT (GRID-FRAME-1). Places in 100 that take the build:

| Patch | Build | Walls on the ground | Floor 1 m up | One hole round a tree | Two holes |
|---|---|---|---|---|---|
| Normal | 3 x 3 | 41 | 45 | 77 | 95 |
| Normal | 6 x 6 | 3 | 4 | 15 | 34 |
| Thickest | 3 x 3 | 26 | 31 | 68 | 92 |
| Thickest | 6 x 6 | 0 | 0 | 3 | 13 |

## 3. Rotation

**Pick: free 15-degree steps per build**, as in GRID-PATH-1. Raised floors do not change it.

| Choice | With columns, beams and raised floors |
|---|---|
| 15 degrees per build (pick) | Each build has its own grid and levels. The machines read real shapes for pushing and climbing; only their map is in world squares |
| 45 degrees | Saves nothing in enemy code: the same faults need the same mends (GRID-PATH-1) |
| One world grid | Cheapest for the map (GRID-PATH-1: 1.5 to 2 days against 3). But a hut cannot face the slope it stands on, and on a slope that is what makes columns short |

- **The machines' map and a turned raised floor (picture 5).** WORKED OUT. A column closes every map square its world box touches. Five columns close 5 squares straight and 11 turned 30 degrees. So under a turned floor more ground reads as wall than is wall. The floor itself is not on their map at all (READ: no `IBreakCell` on `GridFloor`). Harmless: they are pushed by the real shapes.
- **Gaps of 1 to 2.5 squares between two builds** stay a matter of luck for them (GRID-PATH-1). Raised floors add nothing: the gap is judged on the ground.
- **Two builds never share a piece.** A beam belongs to one grid. To join two builds he extends one of them; its grid grows with it. GUESSED: the grid reaches 4 m past any piece of the build, as the slab's 4 m today (READ `:48`).
- **Which build he adds to:** the build of the piece under his crosshair; else the nearest build whose grid holds the aimed point (READ: today's rule, `:626`); else, with a starter piece in hand, a new build.
- **The line-up toggle:** on, a new build takes the angle of the nearest build. It does not take its squares or levels: a second build beside the first, same angle, its own origin.
- **Fault 2 comes back** (too much falls when the foot of a turned wall is gnawed): the enemies' own `BreakAbove` (`Swarm/SwarmLife.cs:493`) works in world boxes. With columns it matters more. Mend: for grid pieces the fall comes from the build's rule only. GUESSED 1 day.
- **Fault 3 comes back** (a row of rock blocks): a low foundation wider than 4 blocks is neither climbed nor gnawed. A rock skirt is exactly that. Mend: rock tops count as ground height on their map, so they go over a 1 m block as over a low wall. GUESSED 1.5 days.

## 4. The grid shown

What he must be able to read while a piece is held. How it is drawn is his.

- **The squares of the level he aims at**, lying in that level's plane, not on the ground. Today's outlines lie 3 cm over the ground (READ `:721-732`); on a slope that plane is in the air on one side and under the earth on the other.
- **Where the plane meets the land:** squares under the earth are not offered; squares in the air are.
- **Which level:** a number or a mark; and one key to step the aimed level up and down, since in the air there is nothing to aim at.
- **Only near what holds:** the squares within the counts of the rule from the pieces that stand. That is also the answer to "where can I build next".
- **The ghost** as in point 1.

## 5. Enemies

Built on GRID-PATH-1 and GRID-FRAME-1 point 4. New facts READ (OC).

| Thing | Today | Needs | Days (guess) |
|---|---|---|---|
| Under a raised floor | Open ground on their map; they walk in | Nothing, if question 1 is yes | 0 |
| Columns as targets | A wall under a floor is "capped": gnawed, never climbed onto (`Swarm/SwarmRig.cs:238`) | Columns on their wall list; the cap set by anything a piece carries, not only a floor unit | 0.5 |
| What falls | Their `BreakAbove` plus the grid's own | The grid's rule alone for grid pieces (fault 2) | 1 |
| Rock skirt | Neither climbed nor gnawed when wide (fault 3) | Rock tops as ground height on their map | 1.5 |
| A bite through the floor | In reach at 1.35 m sideways and under 1.5 m of height, with no test for a floor (`Swarm/SwarmLife.cs:24, 344`): a body under a floor 1 m up bites him on it; 2 m up is safe | A floor between them stops the bite (question 5) | 0.5 |
| The charger and a floor | A floor edge 1 m up that hangs past its walls is "a rock": it crashes and is stunned, the floor unhurt (`Swarm/SwarmBreaker.cs:272-282`) | The charger knows floor, beam and column as pieces it smashes; rides on the Office Coder's charger mend | 0.5 to 1 |
| Climbing | Stairs and walls are climbed or gnawed, never walked (`:40-42`); high climbing is behind a switch, off | Nothing for this plan | 0 |
| Two levels on one map square | One height per square | Not in the plan: they stay on the ground | 0 |
| Together | | | 4 to 4.5 |

## 6. Cold, wind, fire, snow

READ (OC) unless said.

| Thing | Today | In the plan |
|---|---|---|
| Wind against walls and posts | Every collider of a standing wall or stair blocks it (`:381-397`) | Columns the same; a post shelters by its own width, which is right |
| Wind against a floor | None: a floor is never given to the wind; the rays go sideways | A floor shelters what is under it from wind coming down a slope only if rays cross it. GUESSED: leave it; walls and rock blocks are the wind break |
| Falling snow under a floor | A floor's collider counts as a roof, but only with the switch `fire.roof` on, which is off by default (`FireScene/WoodFireRig.cs:191`, `GridWoodSnow.cs:118-151`) | Works when that switch is on. Not this plan's switch |
| Drifting snow under a floor | Never asks for a roof, by design (`GridWoodSnow.cs:81, 154-155`) | Stays: drift blows in under a raised floor. Rock blocks on the windward side stop it as walls do |
| Snow on a floor | None: snow is one layer per land point | Stays bare. **Snow load: not worth it.** There is no snow on pieces to weigh, and the rule has no weights |
| A fire on a raised floor | Wood falls through: the wood's floor is the ground or the hull's plates (`WoodFireRig.cs:192`); `GridFloor` never sets it | The build hands the wood its floor tops. GUESSED 1 day, in the Office Coder's files |
| Fire against wood pieces | No fire code touches a building piece | Not in this plan. So a fire on a wood floor would never harm it: question 4 picks ground and rock only until fire can burn a build |
| A fire on a rock block | The slab has no collider; wood on it lies on the ground | The rock block's top is a hearth: the same hand-over as for a floor |

## 7. Cost and hauling

Today, READ (OC): wall 3 sticks, floor unit 2, stair 3, slab 3 cobbles (`:48, 54, 58`); a stick and a cobble count 2 kg each in the pack, stacks of 50. No total pack limit was found.

Proposed rows, GUESSED, his to tune:

| Piece | Cost |
|---|---|
| Column 1 high | 1 log |
| Column 2 high | 2 logs |
| Beam | 2 logs |
| Rock block | 6 cobbles |
| Wall, floor, stair | as today |

What four builds would cost (WORKED OUT from these rows):

| Build | Sticks | Logs |
|---|---|---|
| First shelter on flat ground: 3 x 3, walls 2 high with a door, a roof of floor units | 60 | 0 |
| The same hut on a 20 degree slope: 4 columns (6 m), 4 beams | 62 | 14 |
| 6 x 6 on 20 degrees: 9 columns (18 m), 10 beams, walls 2 high, roof | 218 | 38 |
| A lookout 5 m up: 4 columns of 5 m, 4 beams, a floor | 2 | 28, plus the way up |

- So the first shelter is sticks only, about two pack loads, as today. Slopes and height cost logs. That makes a tower a project by hauling, without a height rule.
- Not known: how many logs he can carry or haul at once, and how long gathering takes. An "evening's work" cannot be checked from the code.

## 8. Save, and co-op later

- **Builds are not saved today** (READ (OC): no save code in `GridBuild.cs`; `One/OneSave.cs:8-11`). The whole system needs a save before it reaches the real land.
- **What a build's record needs:** origin, angle as a count of 15-degree steps (a whole number, not a float), level 0, and per piece: square, level, kind, hit points, and for a column its **length as placed**.
- **Why the length is stored:** it was worked out from the ground on the day he placed it. Snow and dug ground differ at load; working it out again could change a column.
- **Ids:** pieces have square and level but no id (READ (OC)). The KEPT store's made ids (`office/kept-2`) fit: a build piece is a made thing.
- **Co-op:** the rule is a pure count over the set of pieces, so every machine gets the same answer from the same set. What bites is time: the 0.6 s creak and the 0.3 s steps must be started by the host, and a support set back "in time" is the host's call.

## 9. Order of building it

All days GUESSED. One switch, OFF (`grid.frame`); the building test scene first.

| Step | He can play | Days |
|---|---|---|
| 1. One level per build; pieces as rows of a table | Today's pieces on one level | 1 |
| 2. Columns 1 and 2: the foot reads the earth and sinks; a column top holds a floor | **A floor on columns on a slope** | 2 |
| 3. The beam and the counts 4 and 8; walls on beams; the ghost's words | A hut on a slope, an overhang, a bridge | 3 |
| 4. The rock block; the grid shown on the level's plane with a level key | A closed underside; building in the air without guessing | 2 to 3 |
| 5. Turning in 15-degree steps, the line-up toggle, which build he adds to | Two builds at two angles | 2 |
| 6. Enemies (point 5) | Machines under the hut, gnawing its feet | 4 to 4.5 |
| 7. A fire on a rock block; wood lies on a floor | A hearth in the hut | 1 to 2 |
| 8. The save | It is still there after a load | 2 to 3 |
| Together | | 17 to 21.5 |

Not counted: holes round trees if question 2 is yes (in step 3, about half a day), fire that burns a build, enemies on floors, co-op.

**Whose files:** `Loop/Grid/` and `Swarm/` have owners at home; the fire's files are the Office Coder's. The office wrote none of this.

## The five questions

1. **Open underside?** Pick: yes; rock blocks close it.
2. **A hole round a standing tree?** Pick: yes.
3. **A longest column?** Pick: none; cost is the limit.
4. **Fire on a wood floor?** Pick: ground and rock block only, until fire can burn a build.
5. **A bite through a floor from below?** Pick: no; they must gnaw.

## Weak points

- **Nothing was run in the game.** The six builds are a model on squares, one level at a time.
- **4 and 8 are my numbers**, picked so beams count in whole beams and a bridge beats a floor.
- **A beam's end against a supported beam counts as a support.** It is why the hut stands with one column gone, and the least obvious part of the rule for a player.
- **Nothing weighs anything.** A wall at the far end of a beam costs nothing.
- **The facts marked READ (OC)** I took from the Office Coder's note and did not check in the code.
- **Costs and days are guesses.** Gathering and hauling rates were not read.
- **The forest sums** are for the dead forest only; the living forest was not read.
- **The other games' numbers** are from community pages and change with patches.
- **Not designed here:** how anything looks, the bench as a 1 x 2 piece beyond "it may start a build", doors, roofs that slope.

## Pictures

In `office-stills/build-system-1/` (SVG and PNG, 35 to 86 KB each as PNG). Each looked at.

1. `1_slope_20`: the hut on a 20 degree slope, levels, sunk feet.
2. `2_cliff_overhang`: beams 4 out, floors 3 more, the refused square.
3. `3_deck_over_hollow`: 8 squares of beam between two columns.
4. `4_the_rule`: the three sentences as four small drawings.
5. `5_two_builds_from_above`: a straight and a turned build on the machines' 1 m map: 5 columns close 5 map squares straight, 11 turned 30 degrees.
6. `6_ghost_before_placing`: the ghost says a column's length and how much sinks, a beam's count, and why not.
7. `7_what_falls`: a gnawed column: what holds, what falls, in what order.

They show shapes and counts only. Thickness, colours and how the ghost looks are not decided by them.

