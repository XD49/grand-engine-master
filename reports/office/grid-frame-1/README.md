# GRID-FRAME-1: building on uneven ground with columns, beams and rock blocks

A plan. Text only: nothing is built, no game file changed, nothing was run in the game.

## For the director

**The plan in one line:** the land stays as it is. A build keeps one set of whole-step levels, and columns go down from a level to the ground, as far as the ground asks.

**The four new pieces**

| Piece | Size | Stands on | What may rest on it |
|---|---|---|---|
| Wood column, short | 1 square, 1 high | the ground (its foot sinks in), a rock block, a column | column, beam, floor, wall, stair |
| Wood column, long | 1 square, 2 high | the same | the same |
| Wood beam | 2 squares long, lies at the top of a level, you walk on it | a column, a wall top, a rock block, or sideways from one | walls, columns, stairs. It is a floor that carries |
| Rock foundation | 1 full block | the ground only (its foot sinks in), or rock | everything |

**One rule for what holds**

> A piece holds if it rests on the ground or on a piece that holds. Or if it lies at most as many squares to the side of such a piece as its material allows.

| Material | Squares to the side |
|---|---|
| Wood | 3 |
| Rock | 0 |

This is your floor rule of 20 December, made the rule for every piece. What loses its hold creaks and falls, as floors do today.

**What the sums say**

- **A column is whole metres, the ground is not.** The foot sinks in by what is left over: at most about 1.1 m on a gentle slope and 1.5 m on the steepest. No foot ever hangs in the air.
- **A 3 by 3 floor** needs 4 corner columns: all 1 m on 10 degrees, two of 1 m and two of 2 m on 20 and 35 degrees.
- **A 6 by 6 floor** needs 9 columns for a frame built by eye. The tallest is 2 m on 10 degrees, 3 m on 20 and 5 m on 35.
- **The rule itself asks for far fewer**: one column holds a 3 by 3 floor, three hold a 6 by 6. That is today's reach of 3. It will look thin; the number is yours to tune.
- **In the forest, columns alone hardly help.** A tree goes through the floor, so its square is lost anyway: 45 places in 100 take a 3 by 3 floor, against 41 for walls on the ground. If a floor may leave a hole round a tree, it is 77 in 100.

**Enemies**

- The space under a raised floor is open ground to them. They walk in under you and gnaw the columns.
- They do not walk on your floors, and the plan does not ask for that. Their map has one height per square.
- A rock block is how you close the underside.

**Three questions for you**

1. **Should walls follow the same rule?** Today a row of wall pieces can hang off one piece without end. Our pick: yes, 3 squares like everything else, under the new switch.
2. **Is the open underside what you want?** Machines get under a raised floor, and you close it with rock blocks. Our pick: yes.
3. **May a floor leave a hole round a standing tree?** Our pick: yes. It makes the forest buildable without felling first.

**Size and order (guesses):** about 9 to 12 days, in six steps you can play one after another, all behind a switch that is off. The first step you can play is "a floor on columns on a slope in the building test scene": about 3 days.

---

## For the coders

- **READ** = seen in the code. **WORKED OUT** = computed by `frame_sums.py` here (output `frame_sums.txt`). **GUESSED** = my judgement.
- Lines are at trunk `db621ca97`, under `GrandEngine/Assets/_Survival`. **[F]** = `survival/play-forest-1` `835e42435`.
- The enemies' side builds on `e30bcaf68:reports/office/grid-path-1/README.md`; only what is new is here.
- His standing decisions are taken as given: 15-degree turns per build, a toggle to line up with a build nearby, whole-step levels with a stair block, the bench a 1 x 2 piece, posts and walls as they are, no solid wood blocks, rock the only foundation.

### 1. What `Loop/Grid` has today

All READ, `Loop/Grid/GridBuild.cs` unless said.

| Thing | What it is | Line |
|---|---|---|
| The grid | A stone slab sets it: origin, angle, radius 4 m, squares of 1 m on the slab's own axes | `:48, 246-258` |
| A square is valid | When 5 ground heights under it differ by less than 0.25 m. Asked only for a piece on the ground | `:14, 48, 304-309` |
| Wall piece | A post 0.5 x 0.5 x 1.0 m in the square's middle, plank arms to neighbours; 60 hit points | `GridWall.cs:7-18`, `:49` |
| Wall holds | When a chain of pieces leads to a piece on the ground: below, above, or **beside on its level, with no limit** | `:343-353` (`Held`, 6 ways) |
| Wall placed | On the ground on a valid square; higher up on a piece below or beside one on that level | `:296-320` |
| Floor unit | 1 x 1 m, 0.08 m thick, its top flush with the level's top | `GridFloor.cs:5-14` |
| Floor holds | Within **3** floor units (4 ways, same level) of a unit that lies right on a held wall top or a held stair's top | `:55, 457-470` (`FloorHold`) |
| Floors fall | `Support`: units without hold creak 0.6 s, then fall one every 0.3 s, nearest to the change first; a support set back in time saves them | `:56-57, 478-501` |
| Walls fall | `SagTick`: a wall piece with no hold is broken one frame after the break that left it | `:517-528` |
| Stair | A wall piece in every rule, 4 steps of 0.25 m; holds a floor at its top; nothing goes on it | `:40-44, 60, 472-476` |
| **Level of a column** | **Each square has its own height**: the foot of a stack is that square's ground, or its ground piece. There is no level shared by the build | `:281-286` (`BaseY`) |
| Floors meet | Two units count as one floor when their tops differ by under 0.3 m | `:433, 466` |
| The grid shown | Valid squares as thin outlines 3 cm over the ground, while a grid piece is held | `:721-732` |
| The build in a save | No save call found in `GridBuild.cs` | searched, not read line by line |

**The 20 December rule** is the floor's: 3 units past a wall top, creak, fall outward. Its text is the header of `GridBuild.cs` (`:33-39`). No report page of that day about it was found under `reports/`.

**What already does a column's or a beam's job**

- **A wall piece alone is a column**: a post, 1 m, stacks straight, holds a floor on its top, is gnawed, and is never climbed onto while a floor caps it (`Swarm/SwarmRig.cs:238`). What it lacks: it needs flat ground, and it takes its height from its own square.
- **A floor unit is a beam that carries nothing**: it reaches 3 squares. What it lacks: a wall may not stand on it (`:314-316`: only a piece below or beside holds a wall).
- **Nothing does the rock block's job.** The slab has no collider and carries nothing (`:15-16`).

### 2. The smallest set of new pieces

GUESSED (a plan), built on the READ lines above.

| Piece | Material | Rests on | May carry | Reads the ground |
|---|---|---|---|---|
| Column 1 | wood | ground (any slope), rock block, column | column, beam, floor, wall, stair | yes: sinks |
| Column 2 | wood | the same | the same | yes: sinks |
| Beam 2 | wood | column, wall top, rock block; or sideways within the reach | wall, column, stair | no |
| Rock block | rock | ground (any slope), rock block | everything | yes: sinks |

**The level.** The one change under all of it: a build has **one** set of levels, `Y0 + n` metres, in place of a height per square. See point 6.

**How a foot reads the ground.** WORKED OUT.
- A column's top is at a level. Its parts are whole metres.
- Its length is the smallest whole number of metres that reaches the **lowest** ground under its foot (0.5 x 0.5 m; a rock block: 1 x 1 m). So no corner of the foot hangs.
- What is too long sinks into the ground. Nothing is cut, and the ground is not changed.

| Slope | Ground drops across a column's foot | The foot sinks at most | Turned 45 degrees |
|---|---|---|---|
| 10 degrees | 0.09 m | 1.09 m | 1.12 m |
| 20 degrees | 0.18 m | 1.18 m | 1.26 m |
| 35 degrees | 0.35 m | 1.35 m | 1.50 m |

- The worst case is a column that misses the ground by a hair and takes a whole part more.
- A rock block's foot is 1 m wide: at 35 degrees the ground drops 0.70 m under it (0.99 m turned), so its body must reach up to 2 m below its top. It is one block to him; its foot is drawn longer.
- **Which height is read:** the ground, not the snow's top, so snowfall does not change a column. GUESSED. Today's squares read `G(x, z)`; which of the two that is was not read.
- **A foot dug free:** if the ground under a foot is dug lower than the foot's end, the column no longer rests on the ground and the rule drops it. The grid already hears ground changes by reading its squares again every 0.5 s (`:48`).

**The beam is a floor that carries.** It takes two floor squares, its top is the level's top, and he walks on it. So a wall on a beam stands exactly where a wall on a wall top stands, and no height changes. How thick and how wide it looks is not decided here.

**No special cases.** Each piece is one row: size in squares, levels high, material, "its foot sinks" yes or no, "carries" yes or no. Wall, stair and floor become rows too, with today's values.

### 3. One support rule

> **A piece holds if it rests on the ground or on a piece that holds, or if it is at most N squares to the side, on its own level, of a piece that rests so. N belongs to its material.**

| Material | N |
|---|---|
| wood | 3 |
| rock | 0 |

- **Built on 20 December:** for a floor this is today's rule word for word (`floorReachN = 3`, `:55`). "Rests on" is today's capped unit.
- **What changes for walls:** today N is endless for wall pieces beside each other (`:343-353`). Under the new switch they get 3. This changes what he has played, so it is question 1 and stays behind the switch.
- **How far a beam reaches past a column:** 3 squares. One beam with one end on a column has its far square at 1. A second beam ends at 3. A third is refused.
- **How high a column stack may go:** the rule has no limit, as wall stacks have none today (READ: no cap in `PieceOk`, `:296-320`). The sums below ask for 5 m under a 6 x 6 floor at 35 degrees, so a low cap would forbid steep ground. If he wants a cap, it is one more number in the material's row.
- **What falls when a column is gnawed:** everything that then neither rests on a holding piece nor lies within N of one. Floors and beams creak 0.6 s and fall one every 0.3 s, nearest first (`Support`). Walls and columns standing on them are broken one frame later (`SagTick`). Both exist; they need the new pieces added, not a new mechanism.
- **A column 2 high is one piece.** Gnawed through, the whole 2 m goes.
- **Hit points** are one more column of the same table. Today a wall piece has 60 (`:49`).

**Three worked examples**

**A. A hut on 20 degrees.** A 3 x 3 floor, the uphill edge flush with the ground. WORKED OUT.
- 4 corner columns: two of 1 m uphill, two of 2 m downhill. The downhill edge is 1.09 m over the ground.
- The uphill feet sink 0.91 m (a 1 m column where the floor meets the ground is almost all in the earth). The downhill feet sink 1.18 m.
- The edge ring is 8 squares: 4 beams. The middle square is one floor unit.
- Walls stand on the beams. Every square is at most 2 from a corner column, inside the 3.
- Wood: 6 m of column, 4 beams, 1 floor unit, plus the walls.

**B. A floor 3 m past the last column.** READ, today's rule.
- Squares 1, 2 and 3 past the column hold: the game says "2 from a wall top (3 at most)".
- Square 4 is refused.
- A wall on the beam at square 3 holds, because it rests on a piece that holds. Its weight does not shorten the reach: there are no weights in the rule.

**C. One foot column gnawed away.** The hut of A.
- **One downhill corner goes:** nothing falls. The farthest square is 2 from another corner column.
- **Both downhill corners go:** still nothing falls: the downhill row is 2 or 3 from the uphill columns, just inside the reach.
- **Three go, one uphill corner left:** the far corner square is 4 away. It creaks 0.6 s and falls; the wall on it breaks a frame later. The other 8 squares hold.
- **The thinnest hut, one column under the middle:** when it goes, all 9 squares fall, the last 3.0 s after the break (0.6 + 8 x 0.3). A column set back within that time saves what has not fallen yet.

So a frame "by eye" forgives a lot, and the fewest-columns frame forgives nothing. The number that sets this is N.

**The slope sums.** WORKED OUT. One flat floor, the slope along its rows, the uphill edge flush with the ground. If the level falls badly, every column is up to 1 m longer.

| Floor | Slope | Drop under the downhill edge | Frame by eye: columns and lengths | Wood | Fewest the rule allows |
|---|---|---|---|---|---|
| 3 x 3 | 10 | 0.53 m | 4: 1, 1, 1, 1 | 4 m | 1 column of 1 m |
| 3 x 3 | 20 | 1.09 m | 4: 1, 1, 2, 2 | 6 m | 1 of 1 m |
| 3 x 3 | 35 | 2.10 m | 4: 1, 1, 2, 2 | 6 m | 1 of 1 m |
| 6 x 6 | 10 | 1.06 m | 9: six of 1, three of 2 | 12 m | 3: 1, 1, 1 |
| 6 x 6 | 20 | 2.18 m | 9: three each of 1, 2, 3 | 18 m | 3: 1, 1, 3 |
| 6 x 6 | 35 | 4.20 m | 9: three each of 1, 3, 5 | 27 m | 3: 1, 2, 4 |

- "By eye" is a column under each corner and every third square of the edge and the middle.
- With parts of 1 and 2 m: a 3 m column is 2 + 1, a 5 m column 2 + 2 + 1.
- The deepest foot in these frames sinks 0.82 to 1.32 m.
- The corner columns at 35 degrees are shorter than the drop under the edge (2 m for 2.10 m, 5 m for 4.20 m) because a column stands in the middle of its square, a quarter of a square uphill of the edge.

### 4. Enemies: what is new

Built on GRID-PATH-1. READ where a line is given.

**The space under a raised floor**
- A floor unit is not on the enemies' list of wall pieces (no `IBreakCell` on `GridFloor`). So to their map it is not there.
- A wall piece that starts more than 0.95 m over the ground blocks nothing: "the bodies walk under it" (`Swarm/SwarmRig.cs:51, 240`). So a wall on a beam 1 m up is open underneath on their map, which is true: there is a gap.
- So they walk in under a raised floor. The small machines are 0.33 m high and fit under any raised level. GUESSED: the charger, 1.3 m high, has no test for a floor and would run through a low one.
- A column makes its whole map square a wall (`:232-243`), though the post is 0.5 m wide. Columns one square apart read as a closed wall on the map; the real gap of 0.5 m is too small for them anyway (they need about 1.05).

**Columns as gnaw targets**
- A column should be a wall piece on their list, as a stair is. Then a column with a beam or floor on it is "capped": gnawed, piled to bite height, never climbed onto (`:238, 245`). That is the behaviour wanted, and it exists.
- The cap flag is set for a wall right under a floor unit (`:486-491`). It must be set for whatever a piece carries.
- GRID-PATH-1's fault 2 matters more now: when a foot is gnawed, the enemies' own `BreakAbove` (`Swarm/SwarmLife.cs:493`) drops too much on turned builds. With columns, the fall should come from the one rule only.

**Climbing a column**
- A free column up to 1.5 m with nothing on it is climbed over in 1 s like any low wall (`:35, 245`). Harmless.
- High climbing is behind `enemy.climb_high`, OFF, and uses rays on real faces. Not looked at for columns. GUESSED: a 0.5 m post is a face like any other.

**Two levels on one map square**
- The map has one height and one wall flag per square (`:185-201, 232-246`). It cannot say "ground below, floor above".
- The plan does not need it: they stay on the ground, gather under him, and take the build down by its feet.
- If he wants them **on** his floors, the map needs levels and links between them. GUESSED: over 5 days, and not in this plan.
- Not read: whether a bite reaches him through a floor from below. GRID-PATH-1 found they bite through a thin wall.

**Rock blocks**
- GRID-PATH-1's fault 3 stands: a low foundation wider than 4 blocks would stop them, neither climbed nor gnawed. A skirt of rock blocks round an underside is exactly that. It needs a decision in enemy code (climb it, or go round) before rock blocks reach the real land.

### 5. Wind, fire shelter, snow

| Thing | Today | With a raised floor |
|---|---|---|
| Wind against walls | Works. Each standing box of a wall piece blocks the wind (READ `:379-392`) | A column would block like a full wall piece. GUESSED: too much shelter from a post; one number (its share) mends it |
| Wind against a floor | Nothing. A floor unit is not given to the wind (READ: only `GridWall` in `WindIn`) | The wind blows under and over it as if it were not there |
| Roof over a fire or wood | One ray straight up; any solid thing is a roof (READ `FireScene/GridWoodSnow.cs:78-81`), behind the switch `RoofOn` (`FireScene/WoodFireRig.cs:179, 191`) | A floor has a collider, so it counts as a roof for what lies under it, where that switch is on. Not read: where it is on |
| Snow under a raised floor | Not read whether the falling snow asks for a roof | GUESSED: it snows under the floor as in the open |
| Snow on a floor | Not read. The snow layer belongs to the ground's points | GUESSED: a floor stays bare, and his prints do not show on it |
| A fire on a raised floor | The fire's wood lives in a physics scene of its own (`GridWoodSnow.cs:80`) | GUESSED: wood laid on a raised floor lies on the ground under it. A fire up there does not work today |
| Fire burning the build | Not looked at | Not in this plan |

### 6. The first piece and the level; what he is shown

**The level.** GUESSED (a plan).
- The first piece of a build fixes three things: the origin, the angle (15-degree steps, or taken from a build nearby with the toggle), and `Y0`.
- `Y0` is the **highest** ground under the first piece's square. So that piece's top is never under the earth, and every level of the build is `Y0 + n`.
- Each later piece goes on the level he aims at. A column or rock block set from above goes **down** from that level to the ground.
- Today's flat-square rule (0.25 m) stays for a wall piece set straight on the ground. Columns and rock blocks do not ask it: they sink.
- Old builds keep their height per square; the shared level is for builds started with the switch on.

**What he must be able to see before he clicks.** What, not how it looks:
- which level the piece will be on;
- for a column: how long it will be (1, 2, or a stack), and that it reaches the ground;
- for a beam or floor: how far it is from its support, and the last square that still holds;
- why not, in words, as today ("4 from a support (3 at most)").
Today's outline of valid squares lies on the ground (`:721-732`). On a slope the grid to show is the level's plane. How that is drawn is his.

**Trees.** WORKED OUT, the dead forest [F] (`Terrain/DeadForest.cs:16, 78-81`; 76 poles, 16 snags, 8 stumps in 100, `Tables/forests.csv`). Share of places that take the build, in per cent:

| Patch | Build | Walls on the ground, all squares free | Floor 1 m up, stumps stay under it | One hole left round a tree | Two holes |
|---|---|---|---|---|---|
| Thinnest | 3 x 3 | 68 | 70 | 89 | 98 |
| | 6 x 6 | 24 | 27 | 51 | 74 |
| Normal | 3 x 3 | 41 | 45 | 77 | 95 |
| | 6 x 6 | 3 | 4 | 15 | 34 |
| Thickest | 3 x 3 | 26 | 31 | 68 | 92 |
| | 6 x 6 | 0 | 0 | 3 | 13 |

- **Columns alone help little** (41 to 45). Only the column squares must be free on the ground, but a standing tree goes through the floor, so its square is lost at every level. The gain is the stumps (up to 0.8 m high), which stay under a floor 1 m up.
- **A hole round a tree helps a lot** (45 to 77). The floor is simply not laid on that square; the rule holds the rest from columns on free squares.
- A 6 x 6 in a normal patch still needs felling.
- The thinnest row differs by 1 from GRID-GROUND-1's table (68 against 69): another set of random places.

### 7. Size and order

All days GUESSED. Every step behind one switch, OFF (`grid.frame`), in the building test scene (`Loop/Grid/Scenes/Survival_GridPlay`) first.

| Step | He can play | Days |
|---|---|---|
| 1. One level per build (`Y0 + n`) for builds started with the switch on; the piece table as rows | Walls and floors as today, on one level | 1 |
| 2. Column 1 and 2: sinks, holds a floor as a wall top does, on the enemies' list | **A floor on columns on a slope** | 2 |
| 3. The beam, and the one rule with N per material for every piece | A hut on a slope; things fall by one rule | 2 |
| 4. The rock block | A closed underside | 1 |
| 5. Enemies: the cap flag for all carriers, the fall from the one rule only, the rock skirt decision | Machines under the hut, gnawing its feet | 2 to 3 |
| 6. Wind share of a column, a floor as wind and snow cover | Shelter that matches what he sees | 1 to 2 |
| Together | | 9 to 12 |

Not counted: the 15-degree turn and the line-up toggle (decided before this page), the build in the save, a fire on a raised floor, enemies on floors.

**Whose files:** `Loop/Grid/` and `Swarm/` have owners at home. The office wrote none of this.

### The three questions

1. **Walls under the one rule?** Today a wall row hangs off one piece without end; under the switch it would be 3 squares. Our pick: yes.
2. **The open underside?** Machines walk under a raised floor and gnaw the columns; rock blocks close it. Our pick: yes, open.
3. **A hole round a tree?** A floor may leave one square out for a standing tree. Our pick: yes.

### Weak points

- **Nothing was run.** Every "works today" is from reading.
- **The sums are on a flat slope**, with the uphill edge flush. Real ground is bumpy; a level that falls badly adds up to 1 m to every column.
- **N = 3 for everything is thin**: one column holds a 3 x 3 hut. That is today's number, not a new one. It is his to tune, and example C shows what it does.
- **No weights.** A wall on the far end of a beam costs nothing. Valheim-like sag with load would be a second number and is not planned.
- **Not read:** which ground height a square reads (earth or snow top), whether falling snow asks for a roof, where `RoofOn` is on, whether a bite goes through a floor, the charger against a floor, high climbing on a post, whether builds are saved.
- **The forest sum** is for the dead forest only, with a trunk taken as a point 0.15 m from the square. The living forest was not read.
- **Days are guesses** by someone who has not built in `Loop/Grid`.
