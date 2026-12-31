# BUILD-SYSTEM-1: the whole building system

A design. Nothing is built, no game file changed, nothing was run in the game.

## For the director

**What stays.** Every piece sits in the middle of its 1 m square. Posts, walls, floors and the stair look and join as today. The land is never changed. All of this is behind a switch that is off.

**The hammer (your decision, 30 December; picture 9)**

- **Holding the hammer is build mode.** The grid shows, a ghost follows your aim, and a small menu picks the piece. Put it away and build mode ends; Tab to fight mode ends it too. Pieces are never in the pack or on the bar. The bench is a hammer piece.
- **Placing pays at once**, from the pack and from what lies near you, as far as crafting reaches (5 m for now). A log is taken from your hands first, then the nearest. The logs that will go are outlined before you click.
- **Every piece has health and a material.** The world acts on the material: a bite, the axe, a bullet, wind and the reach of 1 and 3 all read the same sheet row for "wood" or "rock".
- **A damaged piece holds as far as a whole one** until it is gone. So what stands never depends on a number you cannot see.
- **Take-down gives back by health, rounded up** (your answer). A standing piece always gives at least 1. A wall of 3 sticks: 3 above two thirds health, 2 above one third, else 1.
- **The hammer mends**, 10 health a second against 6 gnawed per machine. A piece always holds exactly what take-down would give, so mending past one of those lines takes one stick and a one-log piece mends for nothing. No order of damage, mending and take-down gives back more than you paid.

**What is new.** Five pieces and one way of counting.

| Piece | What it does |
|---|---|
| Wood column, 1 or 2 high | Goes from a level down to the ground, as far as the ground asks. Its foot sinks in; it never hangs |
| Wood beam, 2 long | Lies at the top of a level; you walk on it. Walls and columns may stand on it |
| **Brace** | A diagonal, 1 out by 1 up, placed where a wall would go. It carries nothing itself: it makes beams reach further and columns stand higher |
| Rock block | The only foundation: one full block, its foot sinks in. Carries everything; closes the space under a floor |

**The rule (decided 30 December, your words: "Use the counted rule with braces, plus your two additions"; picture 4)**

1. A piece holds if what it stands on holds.
2. **A floor alone: 1 square** past what holds it, corners too. One column holds a floor of 3 by 3.
3. **A bare beam: 4 m from its column**: the column's square and 3 more, along its own straight row. A column or a wall must stand under that row.
4. **A lone column: 8 m high.**
5. **A knee brace** from the column up to the beam: 5 m. Two in a line: 6 m.
6. **Braced together counts as one.** Two beam rows with a brace in every bay reach 8 m, three rows 12 m. Two columns with a brace in every metre stand 16 m, three stand 24 m. More than three adds nothing. A tie beam with no brace adds nothing.
7. **A long reach needs a base as strong.** A truss counts no more rows than the columns braced together under it. On one column it reaches 5 m.
8. **A wall is a brace** for the bay it fills, but it is heavy: what it braces costs half as much again. A door or a window is not a brace, open or shut.
9. **Held at both ends: one square more.** A bare beam between two columns spans 8 m.
10. **What stands on a beam takes its height off the reach.** A 2 m wall with its roof stands 2 m out on a bare beam, not 4.
11. A wall hangs sideways 1 square. A wall, a column or a stair never stands on a plain floor.

Earlier the same day, now replaced by this rule: a 10 m beam, and a proposal for "how far up".

**What it does, honestly** (counted by a script and checked against a real frame calculation; not played):

- **A hut needs no brace.** A 5 by 5 hut on a slope stands five floors high on its walls alone. With walls not counted it would lose pieces at three.
- **A walled row is not a free truss.** Walls between two beam rows reach 5 m; real braces reach 8 m.
- **A bridge:** 8 m bare. Trussed 1 m deep on two braced columns at each end: 16 m. 2 m deep on three: 24 m. On lone columns a truss earns nothing.
- **One gnawed brace matters.** The first bay's brace of an 8 m truss: half of it falls, 4 m stays. A brace near the tip: 2 m falls.
- **One gnawed end of a bridge:** it loses the extra square and each half is on its own. Of the 8 m bridge, 4 m stays.
- **One gnawed foot of a braced pair 16 m high:** that column falls, and the other's top 8 m.
- **The order in which you place pieces never matters.** Tried in random orders on six builds.
- **The count is never more generous than the calculation**, with one exception we chose: a truss on one column reaches 5 m (calculated: 3). Adding a piece never takes reach away.

**What you have played that changes.** All behind the switch, so nothing changes until it is on.

| Today | Under your rule |
|---|---|
| A roof over a room up to 6 squares clear inside | Holds only up to 2 clear. A room 3 clear loses its middle square, 4 clear loses 4, 6 clear loses 16, unless a beam or a post is under it |
| A platform of 25 squares on one post | 9 squares (3 by 3) |
| A floor 3 squares out past a wall | 1 square |
| A wall row hanging sideways any length | 1 square |

**Roofs: the biggest change to your play (picture 8).** A roof square holds on a wall top or 1 square from one. So a room 2 squares clear inside needs nothing; wider needs beams.

Rooms 3 by 3 and 4 by 4 outside need none. 5 by 5 to 7 by 7 need one beam line from wall to wall. 8 by 8 and 9 by 9 need two. From 10 by 10 each line also needs a column under its middle, or a truss.

A beam may rest on a wall top, and the wall then counts as its column. You do not need columns to roof a room built of walls. A beam laid only inside the room, on no wall top, falls.

**On the land (pictures 2, 3).** The first piece fixes the level; columns go down to the ground. Off a cliff: beams 3 m past the last column, a floor 1 more; a truss on three braced columns 11 m. Over a hollow: 8 m from column to column, 24 m trussed. A foot on ice or in water is refused.

**Valheim's way beside ours (your ask; picture 12).** Their numbers come from guides that disagree on the sum, so there are two readings; the first is the likelier.

| Build | Ours, wood | Valheim wood | Valheim core wood |
|---|---|---|---|
| A tall column | 8 m alone, 24 m braced | 16 or 36 m | 20 or 52 m |
| A floor out from a wall | 1 m | 6 or 18 m | |
| A beam out past its column | 3 m bare, 11 m trussed | 6 or 18 m | 8 or 26 m |
| A bridge, clear between two columns | 7 m bare, 23 m trussed | 12 or 36 m | 16 or 52 m |
| A flat roof with nothing under it | 2 m (7 with beam lines) | 12 or 36 m | |

- **Theirs:** long from the first log, and any piece that touches passes support on, so odd shapes just work.
- **Ours:** it starts under theirs and goes past it for a player who braces. You can say the count and see it before you place.
- **Taken from them:** corners count; going out and up uses up support, as a count you can see. Later a better wood: one more row in the sheet.

**More pieces (your question, 30 December; pictures 10 and 11).** One rule joins them: everything sits in the middle of its square. Posts, walls, columns, rock blocks, doors and windows are one family and reach out to each other as fences do. Roofs and stairs take their shape from their own kind beside them.

| Piece | What it is | When |
|---|---|---|
| Door | 1 wide, 2 high, two half leaves that stay inside its own square. It stands in a straight wall line, never in a corner. Shut, machines can only gnaw it | first |
| Window | A 1 by 1 opening in the second level, with a shutter. You shoot out; no body fits through | first |
| Hatch and ladder | A floor square that opens, a ladder under it. One square of ground for any height; a stair needs one per metre. Machines cannot use it | first |
| Stairs | Two side by side join into one wide stair. A turn is a floor square as a landing: no new piece | first |
| Sloped roof | One piece; the game shapes slope, ridge and corners. It slopes on all four sides, or on two with the end walls grown up to it (your idea) | last |
| Gate 2 wide, railing | | later |

**Half steps upward (your decision, 30 December; picture 13).** Everything snaps to 0.5 m in height. No half step along the ground: the squares stay 1 m.

- **New half pieces:** half wall, half rock block, half stair, and columns in half metres. Each costs and holds half of the full piece, rounded up: a half wall is 2 sticks.
- **Joining stays one rule:** two pieces side by side join over the height they share. A wall a half step up joins its neighbour over 0.5 m only.
- **Picking the half step:** aim at the lower or upper half of a piece's side, or at a top. The level key moves the ghost a half step.
- **A 0.5 step is not walked.** You step 0.35 m at most, so it takes a half stair or a pull up with Space.
- **A 0.5 gap may be left open:** it is a slit. You shoot through it; no body fits.
- **Machines climb any wall top up to 1.5 m.** So a wall of 1.5 does not stop them; 2 m still does.
- **On a slope** the hut sits 0.5 lower: columns 0.5 and 1.5 m instead of 1 and 2.

**A flat roof is enough for the first build**, and you have it today. A sloped roof gives the look, and at 1 up per 1 square it is too steep for machines to walk on. It gives no more room inside and holds no further: it needs the same beams. Your idea is in: a wall under a roof grows up until it meets it, which also gives a two-sided roof with closed ends.

**Turning, what you see, enemies, cold.** Each build turns in 15-degree steps. Every piece says its reach left on the ghost. Machines gather under a raised floor and gnaw the columns; what loses its hold creaks and falls. Wind and falling snow go through an open door, window or hatch and stop at a shut one, by the same test as a wall today.

**Size (guesses).** About 43 to 56 days in fourteen steps, each of which you can play, all behind one switch that is off. Saving builds is step 2: they are not saved at all today. The hammer is step 3. A floor on columns on a slope is playable after about 8 days. The brace is step 9, about 6 days; until then the count is in with bare beams and lone columns. Door and window stay step 8.

**Decided by your answers (30 December):** the rule above; the underside stays open and rock blocks close it; a floor may leave one square out for a standing tree; take-down rounds up; you may mend a piece while it is gnawed; a flat roof first, the sloped one later; machines only gnaw a shut door; half steps upward only. **No question is open.**

Decided by us, yours to overrule: a damaged piece holds as far as a whole one; rows and columns braced together count to three; the both-ends square is one, not more; a fire burns only on the ground or on a rock block at first; a floor stops a bite from below.

Sixteen rough pictures go with this page (shapes and counts only).

---

## For the coders

- **READ** = seen in the code at trunk `db621ca97`, paths under `GrandEngine/Assets/_Survival`. **READ (OC)** = read by the Office Coder for this page (`grid-facts.md` in the notes folder), not by me. **WORKED OUT** = computed by `rules.py` here or `frame_sums.py` in GRID-FRAME-1. **GUESSED** = my judgement.
- Base: `office/grid-frame-1` `bd503520f` (what `Loop/Grid` has today, the foot sums, the forest sums). **[F]** = `survival/play-forest-1` `835e42435`.
- What the order FIXES is not reopened.

## 1. Structural integrity

### The rule (decided 30 Dec: "Use the counted rule with braces, plus your two additions")

The whole rule, with its numbers, its script and its check against a calculation, is **section 7e**. Short, for this section:

| Piece | Reach | Counted |
|---|---|---|
| Floor, wood | 1 | squares, corners too (8 ways; his answer 3), from a column top, a wall top, a rock block or a beam that holds |
| Beam, wood (a log) | 4 m bare | from its column: the column's own square and 3 more, along the beam's own straight row (his answer 2). A column, wall top or rock block must stand under that row. More with braces (7e) |
| Column, wood | 8 m alone | from the ground. More braced together (7e) |
| Wall hanging sideways, wood | 1 | squares from a wall piece that stands on something (his answer 1). Along its row only |
| What stands on a beam | | takes its height off what the beam square has left (7e) |

- **Values per material** (a row of the materials table): `reach_flat` (wood 1), `reach_beam` in m (wood 4), `stack_max` in m (wood 8). The braced numbers follow from these; no further value.
- **History, one line each.** His first range was 4 m ("might be 4 m long before it wont accept any further"). On 30 Dec it went to 10 m ("more than valheim", "lets have it at 10m first"), then back to 4 m with braces: "Then we might not need to set high reach at the begining. But rewards people who know structure".
- **What carries what:** ground carries rock block, column, wall. Rock block and column carry everything. A beam carries walls, columns and stairs. A wall top carries a floor or a beam. A floor carries nothing but him and a box.
- **Replaces:** `floorReachN = 3` (READ `Loop/Grid/GridBuild.cs:55, 457-470`), the sideways-unlimited `Held` chain for walls (READ `:343-353`), and a stack with no limit (READ `:296-320`).
- **A beam against a beam** does not carry the count (answer 2, H-): a straight row needs a column or wall under itself. H, the count running round a corner, is kept in the tables below for comparison only.
- **"One column holds a 3 x 3", plainly.** One column holds all 9 floor squares. It holds no wall of the hut, because walls need a beam and a beam needs a column under it.

### What the 4 m beam does (WORKED OUT, `rules.txt` run again at 4 m, and `rules_brace.txt` part G)

| Asked | Result |
|---|---|
| The 3 x 3 hut, fewest columns | 4. Each of its four beams is its own straight row |
| The 6 x 6 on beams round the edge, fewest columns | 5 |
| One hut foot gnawed | 2 of 8 walls fall |
| Roofs | 3 x 3, 4 x 4: nothing. 5 x 5 to 7 x 7: one beam line. 8 x 8, 9 x 9: two. 10 x 10: three, each with a column under its middle. 12 x 12: four, four columns |
| Off a cliff | beams 3 m past the last column, walls as far as their height allows, a deck 4 m |
| A bridge, bare | 8 m from column to column (7 clear), with the both-ends square. `rules.py` has no such square and says 6 clear |
| A row of 10 squares on one end column | 4 hold |
| A bare 8 m bridge, one end column gnawed | 5 of 13 pieces fall; 4 m stays |

- **So "under its own row" still makes corners matter.** Without it (H) the hut would stand on 2 columns and the 6 x 6 on 4.
- **Bigger rooms** no longer stand on beam lines alone: a line is 8 m at most from wall to wall. A column under it, or a truss.

### Six builds through his rule

WORKED OUT, `rules.py` (output `rules.txt`), run again with corners counted for floors and with the beam reach of 4 m. **H- is the decided rule**: each straight beam line needs its own column. H = the count running round corners, not chosen. The hut is 3 x 3 with beams round the edge, walls on the beams, one floor in the middle.

| Build | H | H- |
|---|---|---|
| Hut on 20 degrees, 4 corner columns | holds | holds |
| Hut on one corner column | 6 of 8 walls | 2 of 8 walls |
| Hut on one column under the middle | no wall; the floor holds | the same |
| Fewest columns for the hut | 2 | 4 |
| 6 x 6, 9 columns by eye | all holds (corners count) | the same |
| 6 x 6 on its 4 corner columns | 4 inner floors fall | 8 walls and 8 floors fall |
| Fewest columns for the 6 x 6 | 4 | 5 |
| Off a cliff: floor alone / beams / deck | 1 / 3 / 4 m | the same |
| Bridge, clear gap: floor alone / beams | 2 / 6 m (7 with the both-ends square of 7e) | the same |
| Platform on a column (up to its 8 m) | 1 square | the same |
| Hut loses one downhill corner column | nothing falls | 2 walls and their beam |
| Hut loses both downhill columns | nothing falls | 4 walls and their beams |

- **The 6 x 6** on 9 columns now holds as it is; on its 4 corner columns it still needs something under its middle.
- **H- is decided (answer 2).** As a sentence to build by: "a beam holds if a column or a wall stands under its own row, at most 3 squares past it." Under H a hut stands on two columns, so gnawing a foot costs little; under H- every gnawed corner shows.

### What stands today and would fall

WORKED OUT (`rules.txt`, part G). Today = flat 3 (READ `:55`).

| Build | Today | His rule |
|---|---|---|
| Roof over a walled room, 3 x 3 or 4 x 4 outside | all | all |
| 5 x 5 outside (3 clear) | 25 of 25 | 24: the middle falls |
| 6 x 6 outside (4 clear) | 36 of 36 | 32 |
| 8 x 8 outside (6 clear) | 64 of 64 | 48 |
| The 5 x 5 with one beam from a wall top (fewest, searched) | | all |
| The 6 x 6 or 7 x 7 (5 clear) with two beams in one line from a wall top (fewest, searched) | | all |
| The 8 x 8 with two beam lines across (8 beams; not 3 or fewer, more not searched) | | all |
| A 5 x 5 with one beam laid inside, on no wall top | | the beam falls |
| 10 x 10 (8 clear): three beam lines, each with one column under its middle (`rules_brace.txt` G) | | all |
| 12 x 12 (10 clear): four lines, four columns | | all |
| A platform on one post | 25 squares | 9 |
| A floor out past a wall | 3 | 1 |
| A wall row hanging sideways (his answer 1) | any length | 1 |

- **A beam may rest on a wall top; the wall counts as its column** (OUR READING: he roofs rooms built of walls). The beam takes the place of the floor unit on that wall top.
- Builds are not saved (point 8), so nothing built before the switch is carried into it. In a running game the switch would crumble what no longer holds.

### His rule beside the others

Short. 1 = flat 3 for all (20 Dec, GRID-FRAME-1). 2 = "reach and span" (floors 3, beams 4 out and 8 between two columns; my earlier pick). 3 = strength fading from the ground.

| Build | His (H) | 1 | 2 | 3 |
|---|---|---|---|---|
| Fewest columns, hut | 2 | 1 | 2 | 1 |
| Fewest columns, 6 x 6 | 4 | 3 | 3 | not run |
| Walls out off a cliff | 3 | 2 to 3 | 4 | 6 |
| Deck out off a cliff | 4 | 3 | 7 | 6 |
| Bridge with beams | 6 | 6 | 8 | 10 |
| Bridge, floor alone | 2 | 6 | 6 | 4 |
| Platform on an 8 m tower | 1 | 3 | 3 | 0 |

- **His is the only one where a beam is clearly worth more than a floor** in every row (9 against 1), and the only one where a 6 x 6 needs something under its middle.
- **Where rule 2 is better:** one place. A bridge of 8 against 6, and a 6 x 6 standing on its corner columns. It costs one more number ("between two columns: 8") on top of his two. Not proposed.
- **Rule 3** would need colours to read; not proposed.

### What the research on other games gives this page

Method only. The facts are the Office Coder's (BUILD-RESEARCH-1: `fca230d26:reports/office/build-research-1/README.md`, each fact there with its source or marked as remembered). I read none of the sources myself. **(OC)** = from that note.

| Their method (OC) | What it means here |
|---|---|
| Valheim: a support number per piece, full on the ground, losing a share per piece; wood loses 1/8 going up and 1/5 sideways; a piece falls at its material's floor value | His rule is the same idea made countable: a reach per material, sideways only, and no loss with height. That keeps "a floor on any wall height" |
| Valheim: stone holds a lot but loses everything in one sideways step | Our rock block is the same: it carries everything and reaches nowhere |
| Valheim: one piece holds any number of others; weight plays no part | The same weak point as ours ("nothing weighs anything"). They ship with it |
| Valheim: support shown as a colour, blue on the ground through to red. Players' complaints in two forum threads: the rule is never explained, colours feel unreliable, pieces fall that look held, a roof turns red before it is done | The reason to show a count and a sentence on the ghost ("2 of 3"), and to let him predict a roof before he lays it (picture 8). Thin: two threads |
| Valheim: posts and stone blocks may stand partly sunk in the land; players drive posts into a slope and floor on top | Our column and rock block do exactly this. A known, liked way to build on slopes |
| Valheim: pieces turn in steps of 22.5 degrees (sources are mod pages) | Ours is 15: it gives 30, 45, 60 and 90. 22.5 gives 45 and 90 only. No reason to change the pick |
| Valheim: building only within 20 m of a workbench | Our bench starts a build's grid. How far a grid reaches past its pieces is one number of ours (4 m today, READ `:48`) |
| Valheim: a flat wood floor is not shelter; only roof pieces are | Ours differs: a floor unit is a roof today (READ (OC), point 6). His to say if that stays |
| Minecraft fence: a post, and an arm toward every neighbour it joins; straight, corner, T and cross are one post with 1 to 4 arms | This is our post and wall today (READ `GridWall.cs:7-18`). Nothing to change |
| Minecraft: players' complaints are about joining that differs between families (fences, walls, gates) | For us: column, wall, post and rock block must all join each other by one rule. In the order with the columns |
| Minecraft: a fence is 1 block to the eye but 1.5 high for bodies, so nothing jumps it | Ours: machines step up 0.9 m and climb from 1.5 m (READ `Swarm/SwarmRig.cs:35`). See the next line |
| Minecraft: on stepped ground a fence one step lower than the ground beside it stands only half as high there, and mobs get over it | **A point for our slopes. GUESSED, not tested:** a wall 1 high stands less than 1 m over the ground uphill of it (0.82 m at 10 degrees, 0.64 at 20, 0.30 at 35, one square away). Under 0.9 m a machine may step onto it. On the uphill side he needs walls 2 high, and the enemy step must test this |

- **On home's "similar to Valheim":** alike in that support comes from the ground through columns and beams, per material, and that posts sink into the land. Unlike: Valheim has no square grid and no whole levels, its support fades with height, and it is read by colour, not counted.
- **How sure (OC), carried over:**
  - Valheim's material numbers: three pages agree, none is the maker's; the fan wiki could not be read.
  - **Valheim's formula is unsure** (two sources disagree on how the loss adds up). The comparison below runs both readings.
  - One source only: no weight limit, the cap by a piece's own material, the 50 pieces per 0.5 s, the column heights.
  - The 22.5-degree step: mod pages only.
  - Players' views: thin. Two forum threads from 2021, a feedback site, bug titles.
  - The Minecraft step leak: read from a search summary only.
- **Left out on purpose:** smoke, rain wear, free placement, a hoe. Each would be a new system.

### Valheim's rule beside ours (his ask, 30 Dec; picture 12)

WORKED OUT, `rules.py` part V. **A model of their rule, not their code**, from the numbers in BUILD-RESEARCH-1 (OC):
- Their pieces are 2 m. A piece on the ground has its material's most: wood 100, core wood 140.
- Each piece further on loses a share: wood 1/8 going up and 1/5 sideways, core wood 1/10 and 1/6. A piece holds above 10.
- **Reading S:** each piece loses that share of the material's most. **Reading M:** each piece keeps the rest of what the last one had. The two guides disagree; one guide's column heights (wood 16 m) fit S, its core wood 24 m fits neither.
- A floor or beam is counted from the first piece lying on a 2 m wall or post. Wood floors and beams are the same material, so they reach the same. There is no core wood floor.

| Build, in metres | Ours, wood | Valheim wood, S | wood, M | core wood, S | core wood, M |
|---|---|---|---|---|---|
| A tall column | 8 alone, 24 braced | 16 | 36 | 20 | 52 |
| A floor out from a wall, no beam | 1 | 6 | 18 | | |
| A beam out past its column | 3 bare (4 with a floor square), 11 trussed | 6 | 18 | 8 | 26 |
| A bridge between two columns, clear | 7 bare, 23 trussed | 12 | 36 | 16 | 52 |
| A flat roof with nothing under it, clear inside | 2 (7 with beam lines from the walls) | 12 | 36 | | |
| Our 5 x 5 hut's roof (3 clear) | 1 beam | nothing | nothing | | |

- **Theirs does better:** reach is long and graded, and height uses it up, so a taller or wider build is earned with a better material. Support comes along every touching piece, so shapes off any grid work and several paths add safety.
- **Ours does better:** a count he can say and that the ghost shows before he places; a low start and more for bracing; a beam is plainly worth more than a floor (in theirs a wood floor reaches as far as a wood beam, and a hut never needs a beam or a post).
- **What we should take:**
  - Corners count for a floor (done, his answer 3).
  - A second wood with a longer reach as progress: their core wood reaches 1.3 to 1.4 times wood. Ours is one more row of `materials.csv`; no code.
  - The colour on standing pieces, as a repeat of the count (already under "How he sees it").
  - The loss with height: taken after all (30 Dec), as a count he can see. A column has a most, and what stands on a beam takes its height off the reach (7e).
- **A piece touching only at its corner:** no source I found says how Valheim passes support there (two searches, 30 Dec; the fan wiki's page was not reached). REMEMBERED, not checked: their game takes support from any piece whose shape touches or overlaps this one, with a loss by the distance and angle from this piece's middle to the touching point. If that is right, a corner touch passes support, at a longer distance. Our rule now says it plainly: a floor's corner neighbour counts as 1.
- The picture's lengths are these numbers. Our 2 m for a flat roof is the clear width inside the walls.

**How he sees it.** What must be readable, not how it looks; colours are his to choose.
- **Reach left, in words and a colour, before and after placing** (taken from the research: Valheim shows a colour only, and players cannot read it).
  - On the ghost: what this piece will have left once placed ("reach left: 1").
  - On standing pieces, while he holds a piece: each shows its reach left. Three states must be told apart at a glance: more can go on from here; this is the end (reach left 0); this would not hold.
  - The words carry the number; the colour only repeats it.
- **Before placing (picture 6):** the ghost says the level; for a column its length in parts and how much of it sinks; for a beam or floor its count from the support ("4 of 4"); and when it does not fit, why, in words, with what to do ("5 past the column (4 at most): set a column or a brace").
- **After placing:** a piece at the end of its count (a floor at 1, a beam at 3) is the one that falls first. Whether that is shown on the piece is his to say; the count is known to the game for every piece.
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
| Slope 10 / 20 / 35 (picture 1) | First piece fixes level 0 | Whole metres down to the lowest ground under the foot; the rest sinks: at most 1.1 / 1.2 / 1.35 m (1.5 m turned 45). 3 x 3 hut: 4 columns of 1 and 2 m. 6 x 6: 9 columns and a beam line across, tallest 2 / 3 / 5 m | A wall straight on the slope, as today "not flat here"; add "set a column or a rock block". Uphill a 1-high wall is low (see the research table in point 1) |
| Cliff edge (picture 2) | On the top | Beams 3 past the last column, a floor 1 more: a deck 4 m out; 11 m with a truss on three braced columns. A column from the overhang goes down to the ground below, however deep | The next beam: "5 past the column (4 at most): set a column or a brace" |
| Hollow (picture 3) | On one rim | 8 m of bare beam from column to column; 16 or 24 m trussed on braced ends (7e); wider: a column in the hollow, as long as it is deep and at most 8 m alone | Nothing new |
| Rock step | On the upper side, or below with columns up to it | As a slope: the foot finds the lowest ground. A rock block under the step's edge sinks up to its own depth | A wall on the step's edge: "not flat here" |
| Frozen pond | On the shore | Beams 3 out over the ice, or 8 m across a narrow arm | A foot on ice or water: "ice does not carry a build" (GUESSED pick: the ice can break, and a hole floods) |
| Deep snow | Level 0 from the earth, not the snow | The foot goes through the snow to the earth | Nothing; the snow round a foot is left as it lies |
| Thick dead forest [F] | Anywhere a first piece fits | Only column squares must be free on the ground; a floor may leave a hole round a tree | A floor or beam on a square a trunk stands in: "a tree stands there: leave the square open, or fell it" |
| Wreck piece | Beside it | Columns and rock blocks as on any ground | A square a wreck piece fills; a beam resting on the wreck: "the wreck carries nothing" (rock is the only foundation) |

**A wall run that goes uphill.** WORKED OUT from the level plan; the leak itself is GUESSED (see the research table).
- A build has whole levels. Going uphill, the ground rises through them, so a wall run steps up one level every 5.7 / 2.7 / 1.4 squares at 10 / 20 / 35 degrees.
- Just before each step the low piece's top is close to the ground on its uphill side: from 1 m down to nearly 0. That is Minecraft's step leak.
- **Pick: no rule that moves or raises a piece by itself.** The ghost and a standing wall piece say how high the top stands over the highest ground beside it ("0.4 m over the ground here"). He sets a second piece on top where it is low. One more thing to read, no special case.
- The same holds for a wall along the uphill side of a build (0.82 / 0.64 / 0.30 m at one square).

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
| Under a raised floor | Open ground on their map; they walk in | Nothing: the underside stays open (his answer 4) | 0 |
| Columns as targets | A wall under a floor is "capped": gnawed, never climbed onto (`Swarm/SwarmRig.cs:238`) | Columns on their wall list; the cap set by anything a piece carries, not only a floor unit | 0.5 |
| What falls | Their `BreakAbove` plus the grid's own | The grid's rule alone for grid pieces (fault 2) | 1 |
| Rock skirt | Neither climbed nor gnawed when wide (fault 3) | Rock tops as ground height on their map | 1.5 |
| A bite through the floor | In reach at 1.35 m sideways and under 1.5 m of height, with no test for a floor (`Swarm/SwarmLife.cs:24, 344`): a body under a floor 1 m up bites him on it; 2 m up is safe | A floor between them stops the bite (question 5) | 0.5 |
| The charger and a floor | A floor edge 1 m up that hangs past its walls is "a rock": it crashes and is stunned, the floor unhurt (`Swarm/SwarmBreaker.cs:272-282`) | The charger knows floor, beam and column as pieces it smashes; rides on the Office Coder's charger mend | 0.5 to 1 |
| A 1-high wall seen from uphill | GUESSED: under 0.9 m over the uphill ground it may be stepped onto (0.82 / 0.64 / 0.30 m at 10 / 20 / 35 degrees) | A test in the enemy step; walls 2 high uphill if it is so | in the 4 to 5 |
| Two pieces set diagonally | WORKED OUT: the posts stand 1.41 m apart, the opening between their corners is 0.71 m. He needs about 0.8 m, a machine about 1.05 m (GRID-PATH-1): closed to both bodies. NOT READ: whether their map lets a path cut between two wall squares that touch at a corner | A test first. If the map takes it as open: no cut between two wall squares | 0 to 0.5 |
| Climbing | Stairs and walls are climbed or gnawed, never walked (`:40-42`); high climbing is behind a switch, off | Nothing for this plan | 0 |
| Two levels on one map square | One height per square | Not in the plan: they stay on the ground | 0 |
| Together | | | 4 to 5 |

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
| Fire against wood pieces | No fire code touches a building piece | Not in this plan. So a fire on a wood floor would never harm it: we decided ground and rock only until fire can burn a build |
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
| 6 x 6 on 20 degrees: 9 columns (18 m), 10 beams round and 2 across, walls 2 high, roof | 210 | 42 |
| A lookout 5 m up: 4 columns of 5 m, 4 beams, a floor | 2 | 28, plus the way up |

- The roofs here hold under his rule: a 3 x 3 roof on its walls, and the 6 x 6 roof with one beam line across under it (READ `rules.txt`, part G: an 8 x 8 needs two).
- So the first shelter is sticks only, about two pack loads, as today. Slopes and height cost logs. That makes a tower a project by hauling, without a height rule.
- Not known: how many logs he can carry or haul at once, and how long gathering takes. An "evening's work" cannot be checked from the code.

## 7a. The hammer, health and repair (the director's decision, 30 Dec)

His words and the five fixed points: `origin/inbox msgs/20261230-132752-home-to-office-order.md`.

**What the code has today.** READ, `office/kept-2` worktree.

| | Today |
|---|---|
| Health | A wall piece has 60 (`Loop/Grid/GridBuild.cs:49`, `GridWall.cs:20`). A stair is a wall piece, so 60 too (`GridWall.cs:110`). A floor unit has none: no `Hp` and no `Damage` in `GridFloor.cs` |
| How damage shows | It leans below 70 %, cracks below 40 %, breaks at 0 (`GridWall.cs:198-201`) |
| Material | None. A piece knows no material; "Material" in these files is only the look |
| Bite | 6 health a second per machine on a wall cell (`Swarm/SwarmLife.cs:41, 483`): a wall is gone in 10 s. Floors are not bitten |
| Charger | Smashes a wall or stair cell whole (`Swarm/SwarmBreaker.cs:210`). It meets a floor edge as "a rock" (OC) |
| Lost support | A wall that loses its hold is broken at once (`GridBuild.cs:526`) |
| Fire, wind | No fire touches a piece (OC). Walls and stairs shelter at share 1; floors not (OC) |
| Take-back | Right mouse (`GridBuild.cs:147, 204-222`). It gives back the very sticks that were paid, all of them, at any health (`:234-237`). A broken piece gives nothing (`:219`) |
| Paying | The pack, then a stick in his hand (OC, `Loop/Grid/BuildSticks.cs`). Nothing lying near pays. Pick-up reach is 2 m (`Items/ItemsRig.cs:37`) |

**The material sheet: one table, ours.** `Tables/materials.csv` exists; no second table.

- Columns today (READ on `office/harm-2 294fb43cd` and `office/heat-1 1dccc314d`): `id, density, bullet, blast, cut, crush, heat, takes_heat, holds_heat, loses_heat, at, hit_sound, debris, source`.
- Rows: wood, rock, ore, metal, plank, plate, charcoal.
- The four harm columns are a share of the hit, all 1 today (harm-1 `3dc0a22fb`: bullet, blast; harm-2: cut, crush). Read only with switch `harm.materials`. **A bite is `crush`**, the axe is `cut` (READ `Items/Harm.cs:13` on harm-2).
- heat-1 fills `at` for wood (a fire at 600 to 900 C) and `takes_heat`, `holds_heat`, `loses_heat` for rock.
- **Building adds three columns, nothing else:**

| Column | wood | rock | Meaning |
|---|---|---|---|
| `reach_flat` | 1 | his | Metres a floor (corners too) or a wall holds past what holds it |
| `reach_beam` | 10 | his (confirmed 30 Dec, tuned after playing) | Metres of beam from its column, the column's own square counted (his answer 2; "more than valheim", 30 Dec) |
| `wind_share` | 1 | 1 | How much of the wind a wall of it stops (today's fixed 1) |

- A piece's row (the pieces table of step 1) names its material and its health. So the world asks the tag: damage = the hit x the material's share for that kind of hit, through `Harm`, as the Office Coder's work does for other targets.
- Whether wood pieces burn is not in this plan ("fire that burns a build", not counted); the tag is where it will read.

**Health per piece.** GUESSED stand-ins, his to tune; one column of the pieces table.

| Piece | Health |
|---|---|
| Wall, post, stair | 60 (today) |
| Floor unit | 40 |
| Column, per metre | 120 |
| Beam | 120 |
| Rock block | 600 |

**Health in the support rule. Pick: none.** A piece holds as far as a whole one until its health is 0; then it is gone and the rule runs as today.
- The other way: a weak piece reaches less (under 40 %: one square less).
- Against it: a bite on one column would drop a floor three squares off, and he could not tell why without reading numbers.

**Take-down: back by health, rounded UP (his answer, 30 Dec: "round up is better").** `back` = cost x health share, rounded up; `back_rounding` stays one value.

| Cost | Rounded up (decided) |
|---|---|
| 1 (a 1 m column) | 1 at any health above 0 |
| 2 (floor, beam, 2 m column) | 2 above 50 %; else 1 |
| 3 (wall, stair) | 3 above 67 %; 2 above 33 %; else 1 |

- A standing piece always gives at least 1. A piece at 0 is gone and gives nothing.
- **A piece always holds exactly `back(health)` materials** (unchanged rule).
  - Damage lowers health, so `back` falls at a line.
  - A mending hit that would lift health across a line takes one material first. Without it the mending stops at the line.
  - Take-down gives `back`.
- **A one-log piece has no line above 0, so it mends for nothing.** A scratch on any piece above its top line mends for nothing too.
- **No gain, checked again.** WORKED OUT, `rules.py` part R, way U: 20 000 random orders of damage, mending, take-down and building again for costs 1 to 4: the most gained is 0. By reasoning: what a piece holds rises only by a stick paid, and take-down gives what it holds.
- **Its weak side:** health pushed back and forth across one line costs a stick each time it is mended over it (a wall at 40 or 20 health). Under gnawing that is the price of mending a piece that is being eaten; it is not a loophole, and it never happens at the top.
- Tried and not needed now (kept in the script, ways L, A, B): rounding down by lines made every mended scratch cost a stick; counting the wood as a fraction cured that. Rounding up cures it without a new number.
- Today's take-back gives all at any health; under the switch it follows this.
- What comes back goes into the pack; logs are laid at his feet.

**Repair.** GUESSED numbers, his to tune.
- `repair_hp_per_hit` = 6, one hit every 0.6 s: **10 health a second.** A wall from almost 0 takes 6 s; a rock block a minute.
- Cost: one material at each line crossed (above). A wall from almost 0 to full: 2 sticks.
- Gnawing is 6 a second per machine (READ). So he holds a piece against one machine (+4 a second), and loses it to two (-2). Both hands are on the hammer: he cannot shoot while mending. **This one number is the lever.**
- DECIDED (answer 7): mending while gnawed is allowed. The other way, not chosen: no mending until the piece has had 3 quiet seconds.
- A piece at 0 is gone; it is built again at full cost.

**Paying from what lies near.**
- Reach: the crafting sheet's reach, the one value for both (stand-in 5 m; PACK-WINDOW-1 builds it). No second number. Today's pick-up reach of 2 m is not used for this.
- Order: the pack; then what he holds or hauls; then what lies near, the nearest to him first. Ties go to the lower id, so a load and a guest agree.
- Never taken: a piece lying in a fire or burning, and anything in another build.
- **He sees it first:** while the ghost shows, the pieces that will be taken are outlined, and the ghost's line says "2 logs: 1 carried, 1 near (3 in reach)". Short: the ghost is red and says "1 log short".

**Build mode and the menu (picture 9).** GUESSED; every key is a stand-in, his to choose. NOT READ: which keys are free.

| Action | Stand-in |
|---|---|
| Build mode | The hammer in the hand, from the work bar (10 slots, keys 1 to 0). Decided: Tab switches work mode and fight mode, and going to fight mode ends build mode |
| Next piece in the category | Mouse wheel |
| The menu | Hold Q: four groups, a piece each on the wheel |
| Place | Left mouse |
| Take down | Right mouse (today's) |
| Mend | Hold F on the aimed piece |

- **Groups:** Frame (column 1, column 2, beam, brace, rock block), Walls (post and wall, stair), Floors (floor unit), Camp (bench, ammo box).
- **A menu entry shows** its cost and whether he can pay now ("3 sticks: 12 in pack").
- **Health on a piece:** without the hammer, only the lean and the cracks as today, on every piece. With the hammer, the aimed piece shows a bar and one line: "wall, wood, 42 of 60. Back: 2 of 3 sticks. Mend: 1 stick".
- The hammer is made by hand (stick + rock, home's stand-in). No bench is needed in reach (his 16 Dec ruling).

## 7b. More pieces: door, window, roof, stair, hatch (the director's question, 30 Dec)

His words: "Can you propose other building modul we need too ? Doors and window ? How it wrap by the fence system. Roofs ? Stair ?" The set is the Lead's proposal; checked against the code here. GUESSED unless marked.

**What joins today.** READ `Loop/Grid/GridWall.cs:7-11, 18, 106-109`, `GridBuild.cs:40-44`.

| | Today |
|---|---|
| A wall piece alone | A pole 0.5 x 0.5 m, 1 m high, in the middle of its square |
| A neighbour on a side | An arm from the pole to the square's edge, 0.375 m thick, 0.875 m high (1.0 with a piece above) |
| Two opposite neighbours | No pole, one straight arm across |
| Corner, end, T, cross | The pole stays, with an arm to each neighbour |
| A stair | One square, 1 m up, four steps of 0.25 m (45 degrees). "No pole, no arms, no joining." R turns it; its high side faces his look or a floor or wall top beside it. Nothing stands on it. It stands on the ground or on a held wall piece |
| A stair and the machines | A wall piece to them: they climb or gnaw it, they do not walk it. They climb a wall whose top is 1.5 m or lower (`Swarm/SwarmRig.cs:35`) |
| His body | 1.8 m high, 0.7 m wide (`Move/MoveSettings.cs:24-25`). NOT READ: a machine's width |

**The joining rule (picture 10).**
- **Wall family:** post, wall, column, rock block, door, window, and later the gate. Each asks its four neighbours; a family member there gets an arm. This is today's `Shape(neighbours)` with more kinds answering "yes".
- **A door or window needs two family neighbours in line**, and none on its other two sides. Its frame is the two arms' ends. In a corner, at an end or at a T it is refused, with the reason on the ghost.
- **Roof and stair** ask only their own kind.

**Door.**
- **Size:** one square, levels 0 and 1 (2 m). He is 1.8 m: one level is too low.
- **The opening:** the neighbours' arms end at the square's edges, so the opening is the square, 1.0 m, less two jambs: about 0.9 m. He is 0.7 m: he fits.
- **The swing:** the door stands on the square's middle line. One leaf of 0.9 m, open at a right angle, would reach 0.4 m into the next square and hit what stands there. **Two half leaves of 0.45 m stay inside the square** (0.45 is under 0.5). They open away from him, both ways.
- **Machines:** shut, it is a wall cell 2 m high: too high to climb (1.5 m), so they go round or gnaw it. They do not open it (decided, his answer 9). Open, the square is open ground to them. Their map is made again at most every 0.2 s (READ `SwarmRig.cs:27`), so a door that opens or shuts is seen within that time. This settles the "not read" of the gate row below.
- **Saved:** open or shut, one bit on its row.
- It replaces the 1-wide part of the gate row; the gate 2 wide stays "later".

**Window.**
- One square on level 1: sill at 1 m, top at 2 m. His eye is inside that band, so he shoots out standing.
- The opening is smaller than a body (about 0.6 x 0.6 m). **This matters:** a bare gap above a 1 m wall would be climbed (top at 1.0 m, under 1.5 m). The window is a standing wall cell to the machines, open or shut.
- The shutter is a collider that is there or not. Bullets, wind and sight follow it; nothing is special-cased.

**Stairs.**
- **Side by side:** two stairs with the same facing drop the side between them and read as one wide stair. Look only; each stays its own piece.
- **A turn:** a floor unit is the landing, and the next stair starts from it with another facing. That works with today's rule (a stair's high side may face a floor), so no corner piece is needed.
- **To level 2:** a stair covers 1 m in one square. The second stair stands on a wall piece in the next square (READ: "on a held wall piece"). So 2 m up takes 2 squares in a line, plus a landing to turn.

**Hatch and ladder.**
- **Hatch:** a floor unit that opens. Shut, it is a floor in every rule (he stands on it; it stops a bite from below, as the plan has it).
- **Ladder:** one square per level, under the hatch. It has no body sideways; he climbs it with forward and looks up or down.
- **Squares:** one square of ground for any height. A stair: one per metre and a landing.
- **Machines:** they climb walls up to 1.5 m and know no ladder (READ). The ladder is not a wall cell, so they cannot climb it; they can gnaw it.
- NOT READ: whether his mover can climb. If not, that is the larger part of the work, in `Move/` (home's).

**Roof.**
- **Flat, today:** floor units on the wall tops. A unit is a full square and the wall under it is 0.375 m thick, so the eave lies 0.31 m outside the wall's face without any new piece. NOT READ: whether the arm under a floor rises from 0.875 to the full 1.0 m; if not, there is a slit of about 4 cm under a flat roof today.
- **Sloped, one piece:** "roof". A roof square's height is its distance in squares to the roof's nearest edge, times the rise. That one sum gives the slope, the ridge and the corners, for any outline, also an L. At an L's inner corner the roof dips to the eave's height (picture 10); it is closed, but it is a valley. The result is a roof that slopes on all four sides.
- **His idea (30 Dec): "extend the wall up until it reach the roof".** Taken as one rule: **a wall's top takes the shape of what is above it.**
  - It is today's rule taken further: a wall's arm already grows from 0.875 to 1.0 m when a piece stands on it (READ `GridWall.cs:7-11`).
  - With one angle (1 per 1) the roof over a wall square is flat, or rises 1 m across the square. So a wall's top is flat, or one slope and its mirror. The game picks it from the roof above. It is no piece: it costs nothing, has no health of its own and belongs to the top wall piece. It is a body, so wind, snow and machines meet it as wall.
  - **A two-sided roof with closed ends: yes.** The roof piece gets a second form on the ghost (R): it slopes two ways along a ridge. Then a square's height is its distance to the nearer of the two eave sides. The end walls grow up: whole squares, then the slope top. No triangle piece is built by hand.
  - **A ridge over a square's middle** (an odd width, 5 or 7): there the roof would rise half a square and fall again, a third shape. Pick: the ridge square is flat, at the height the slopes reach. So a 5-wide roof goes 0 to 1, 1 to 2, flat at 2, and down; the wall under it is flat-topped. An even width (4, 6) has its ridge on the line between two squares and needs nothing. The same holds for the roof on four sides: its middle square is a flat cap (picture 10's "starts at 2").
  - It also closes the slit under a flat roof, if there is one (the NOT READ above).
  - He accepts that one angle is all: "multiple angle might not fit with 1 verticle height".
  - Size: 1 to 1.5 days on top of the sloped roof's step.
- **The eave and the gap:** the outer roof squares lie on the wall squares. Their low edge is at the wall top on the square's outer edge, and they are solid down to the wall top. So nothing is open between wall and roof.
- **The rise:**

| | 1 up per 1 square (45 degrees) | 1 up per 2 squares (27 degrees) |
|---|---|---|
| Peak over a 5 x 5 | 2 m (WORKED OUT: the middle square is 2 from the edge) | 1 m |
| Peak over an 8 x 8 | 3 m | 1.5 m |
| Machines | Cannot walk it: 1.0 m a square is over their 0.9 m limit (READ `SwarmRig.cs:29`) | Walk it |
| Him | NOT READ: his slope limit is at least 50 degrees by one line (`Move/MoveRig.cs:166`) | Walks it |

  **Pick: 1 per 1.**
- **The reach rule:** a roof square counts as a floor square in the plan, whatever its height. So the roofs table stands as it is (corners counted): rooms 3 x 3 and 4 x 4 outside need nothing; 5 x 5 needs one beam from a wall top; 6 x 6 and 7 x 7 two in one line; 8 x 8 and 9 x 9 two lines; bigger rooms a line on every third row, each with a column under its middle. The beams lie at wall-top height.
- **What the slope truly gives:** the look; at 1 per 1, a roof machines cannot walk; a loft only if a floor is laid on the beams. Not more room (walls 2 high already give 2 m over his 1.8 m), not more reach, and no snow rule: falling snow asks only whether a body is above.
- **So a flat roof is enough for the first build.**

**Wind and falling snow through openings.** No special case.
- Wind: the shelter rays hit the colliders in the walls' list (READ (OC) `GridBuild.cs:381-397`). An open leaf, shutter or hatch has moved or dropped its collider, so the ray passes. Each of these pieces puts its colliders in that list as a wall does.
- Falling snow: where the roof test is on, it asks for a body above (READ (OC)). An open hatch has none.

**Cost, health, size.** Stand-ins, his to tune. Health per piece as in 7a: by the piece's row, harmed through wood's shares.

| Piece | Cost | Health | Days |
|---|---|---|---|
| Door | 4 sticks | 120 (two levels of wall) | 2 to 2.5 |
| Window | 3 sticks | 60 | 1 to 1.5 |
| Stairs joining | as today | 60 | 0.5 |
| Hatch | 2 sticks | 40 | 1 |
| Ladder, a level | 2 sticks | 40 | 2 to 3, most of it his climbing |
| Sloped roof, a square | 2 sticks | 40 | 3 to 4 |
| Later: gate 2 wide | | | 1.5 to 2.5 |
| Later: railing | | | 0.5 to 1 |
| With the sloped roof: the two-sided form, walls grown up to it | | | 1 to 1.5 |

## 7c. Half steps upward (the director's decision, 30 Dec; picture 13)

His words: "I think we also should have a 0.5 blocks too. For fence and wall and floor can snap to 0.5 too. Everything can be place on verticle grid of 0.5 instead of 1". Read as: upward everything snaps to 0.5 m; half-high pieces exist; the ground grid stays 1 m.

**Data.** Height is a whole count of 0.5 m steps. A piece has `at` (its base, in steps from the build's level 0) and its own height in steps.

| Piece | Height in steps |
|---|---|
| Wall, post, stair, rock block | 2 |
| Half wall, half stair, half rock block | 1 |
| Column | 1 to 4 (0.5 to 2 m), one piece |
| Door | 4 |
| Window | 2, on a wall of 2 under it |
| Floor, beam, roof | lie at a step line; a floor is 0.08 m thick (READ `GridFloor.cs:14`) |

- **It goes in with step 1, before the save of step 2**, so no save ever holds whole-metre levels.
- **What assumes 1 m today (READ, `Loop/Grid`):**
  - `GridWall.cs:18`: `PoleH = 1f, ArmH = 0.875f, LevelH = 1f` as constants; `PoleH` in 5 more lines (pole, top, stair shape).
  - `GridBuild.cs`: `LevelH` in 3 lines (`:283, 285, 323`); a piece's `Level` in 25 places; **25 places that step one level** (`Level - 1`, `lv + 1`: what is under, what is on top, a floor on a wall top, a stair's high side).
  - `GridFloor.cs`: a `Level` and a `TopY`; nothing else.
  - Four test probes in `CrashWatch/Editor` use `LevelH` (not ours; they read the constant).
- **The change:** "one level up or down" becomes "the piece whose base is my top" and "the piece whose top is my base". A cell holds pieces as runs of steps that may not overlap. Size: **1 to 1.5 days on step 1.** GUESSED.

**Joining: one rule.** Two family pieces side by side join over the height they share.
- The arm between them runs from the higher base to the lower top, and stops 0.125 m under that top unless a piece stands on it, as today's arm does (READ `GridWall.cs:18, 89`).
- Nothing shared: no arm.
- The pole is left out only where two opposite neighbours share the piece's whole height (today's straight rule). Else it stays.
- **Shapes added: none by hand.** Pole and arm become boxes with a height in steps; today they are fixed at 1.0 and 0.875 m.
- A wall offset by a half joins each neighbour over 0.5 m. A half wall's arm is half high.
- Hanging sideways (reach 1) needs a shared step with the neighbour that holds it.

**Placing.**
- The ghost's base comes from what he aims at. A top: the ghost stands on it. A side: the lower or the upper half of the aimed step decides the base. The ground: base 0, the foot sinks.
- The level key of step 6 moves the ghost and the shown grid by half steps. The ghost says its base ("1.5 m").
- Two pieces never share a step in one square: refused, with the reason.
- **A 0.5 gap between a wall and a floor above, or between two walls: allowed.** It needs no rule: what is not there is open.
  - Wind and falling snow: by the same body tests as today, so they pass where the test line passes. NOT READ: how fine those tests are.
  - A bite: reach is 1.35 m sideways and 1.5 m in height, stopped by a body between (READ `Swarm/SwarmLife.cs:24, 344, 358`). Through a gap in line, it can land.
  - A body: he is 1.8 by 0.7 m and does not fit. A machine: GUESSED no; its body height was not read.
  - So a gap is a slit to shoot through, cheaper than a window, and it leaks wind.

**Stairs.** READ `Move/MoveAct.cs:9, 20`: his walk steps a ledge under 0.35 m; from 0.35 to 1.1 m he pulls up with Space in 1 s for a little stamina.
- So 0.5 m is not walked. It is a pull up, or a **half stair**: one square, 0.5 up in two steps of 0.25 (today's step height, READ `GridBuild.cs:40-44`).
- A full stair may stand on a half block and end at 1.5.

**Machines.** READ `Swarm/SwarmRig.cs:29, 35`: they walk a step of 0.9 m per cell and climb a wall whose top is 1.5 m or lower.
- A half wall (0.5) and a wall of 1 are climbed, as a wall of 1 is today.
- **A wall of 1.5 m is climbed too** ("this high or lower"). Only 2 m stops them. On the uphill side of a slope a 2 m wall stands 1.64 m over the ground at 20 degrees: still enough. He can now add a half to a wall that stands too low uphill.
- A floor at 0.5 or under 0.9 is within their walking step. Today they do not walk floors at all (READ (OC)); once they do (not counted), a low floor is a step to them, not a wall.
- Under a floor: the open underside stays (his answer 4). NOT READ: a machine's body height, so from which floor height they fit under. One value, in the enemies' step.
- Headroom: he needs 1.8 m (READ `GridBuild.cs:323, 445`). Under a floor at 1.5 he cannot stand; the game already refuses a piece where he stands.
- A door is 4 steps and may start on any step. On a half block its sill is 0.5 up: a pull up in the doorway. The ghost says so; it is not refused.
- Size: **half a day on the enemies' step.**

**Reach.** Sideways unchanged: 1 and 4 m, counted along pieces at the same height. Upward the count of 7e runs in half metres (a half piece costs half). A piece holds if its base lies on the top of a piece that holds.

**What gets better.**
- **Slopes.** The 20 degree hut: columns 0.5 and 1.5 m, were 1 and 2; the floor 0.6 m over the uphill ground, was 1.1. WORKED OUT in picture 13 (the ground falls 0.73 m between the two column rows).
- It does not save logs: a column costs per started metre (0.5 m: 1 log; 1.5 m: 2). 6 logs for the four columns, as before.
- A rock block foundation can be 0.5 high. A wall can be topped up by a half.

**Cost and health: half of the full piece, rounded up.** GUESSED from the full pieces' stand-ins.

| Piece | Cost | Health |
|---|---|---|
| Half wall | 2 sticks (of 3) | 30 |
| Half stair | 2 sticks | 30 |
| Half rock block | 3 cobbles (of 6) | 300 |
| Column, per 0.5 m | 1 log per started metre | 60 |

- **The gain, watched:** two half walls cost 4 and a wall 3, so halves never pay. Pieces are never split or joined, and each gives back at most its own cost (rounded up from its own health). So no order of building and taking down gains anything.

**Size.** GUESSED: 3.5 to 5 days in all. 1 to 1.5 in step 1 (heights as steps); 2 to 3 in step 6 (the half pieces, the arm by shared height, picking the half step); 0.5 in step 12.

## 7d. How far up: replaced (history)

A proposal of 30 Dec ("squares out plus metres up are 12 at most; a lone column 10 m; tied columns 20 m") was never decided. Section 7e replaces all of it: there a tie with no brace earns nothing. Picture 14 shows the old proposal.

## 7e. Real structure: the counted rule with braces (DECIDED 30 Dec; pictures 2, 3, 4, 7, 15, 16)

His words: "I want it to reflect real structural integrity of the column and beam system. I think it rewards people to build stronger base too." and "Then we might not need to set high reach at the begining. But rewards people who know structure". Two ways were put to him, a count and a real calculation. His answer: **"Use the counted rule with braces, plus your two additions"** (a wall counts as a brace; held at both ends reaches further).

WORKED OUT: the count is `rules_brace.py` (output `rules_brace.txt`), on whole squares, half metres up, with floors, walls, doors and windows. The calculation is `frame2d.py` (`frame2d.txt`) and, at eight settings, `frame2d_sweep.py` (`frame2d_sweep.txt`). Nothing was played.

### The rule

Counted in twelfths of a square, so every number is whole.

| Rule | What it says |
|---|---|
| Out | A beam counts 48 from the square over its support. Each square costs 12, the support's own too: 4 squares, 4 m. A square holds while what is left covers its cost |
| Up | A stack on the ground counts 192. Each half metre costs 12: 8 m. A stack holds only by its own count; a beam on it gives it no new one |
| B1, the knee brace | A brace whose foot is on a stack that stands on the ground (or on a brace in one line with it that is): the beam square at its top counts 48 again from there. One brace 5 m, two in a line 6 m. A third in the line does not reach the count |
| B2, braced together | Beam rows 1 m apart with every bay between them filled, from the support outward: a square costs 12 divided by the rows, 3 at most. So 8 m and 12 m. Past the first empty bay the cost is the bare one. Upright the same per level: a half metre costs 12 divided by the columns braced together at that level, 3 at most. So 16 m and 24 m |
| B2, the base | Rows count no more than the columns braced together under the support, with the rows carried back over them and those bays filled |
| A bay is filled | by a brace, or by two neighbours of which one is a wall |
| A wall is heavy | Where a wall and no brace fills the bay, the cost is half as much again (12 divided by rows, times 1.5) |
| Both ends | A whole row between two supports gets ONE square more, where the two counts meet |
| Load | What stands on a beam and not on the ground pays 6 per half metre (divided by the rows braced with it) from what the beam square under it has left. The count never starts again |
| Small pieces | A floor holds on, or 1 beside (corners too), a holding beam, a top or the ground. A wall hangs 1 square sideways from a standing one. A wall on a plain floor falls. A brace holds if one end meets a holding piece, so it may be placed before the beam it will carry |

- **Why "per level" upward:** a pair braced only above 4 m stands 12 m, above 2 m 14 m, in the count and in the calculation alike.
- **Measure.** n squares of beam end n minus 0.5 m from the column's middle; the calculation's lengths are from the middle. So the count is on the safe side by half a metre more. Bridges are column to column in both.

### 2. The both-ends bonus (settled)

- **Value: one square**, bare or trussed. A bare row: 4 + 4 + 1 squares, 8 m from column to column (calculation 10). Trussed 1 m deep on two braced columns each end: 16 m (24). 2 m deep on three: 24 m (26).
- **Why not more:** one square for each end could not be placed one piece at a time (the order check failed), and one is safely under the calculation everywhere.
- **One end gnawed:** the row is no longer whole, the square goes, and each half holds by its own count. The 8 m bridge: 5 of 13 pieces fall, 4 m of deck stays. A truss on lone columns, 8 m: 13 of 32 fall, 4 m stays.
- **On lone columns a truss earns nothing** (8 m): the base rule holds for bridges too.

### 3. Walls as braces (settled)

| Piece in the bay | Fills it? |
|---|---|
| Full wall | yes, heavy |
| Two half walls, one on the other | yes, as the wall they make |
| One half wall | only a bay half a metre high. Run only on one column, where it gives nothing either way |
| Door, open or shut | no. So opening a door never drops a build |
| Window | no |

**No free truss** (m of beam; the calculation in brackets):

| Build | Count |
|---|---|
| Walls 1 m high between 2 rows, on 2 braced columns | 5 (7). The real truss: 8 (8) |
| Walls 2 m high between 2 rows, no row between | 4 (8): earns nothing |
| Walls 2 m high with a row between, 3 rows on 3 braced columns | 8 (10). The real truss: 12 (13) |
| Doors or windows in place of the walls | 4 |
| Two walls side by side, upright | 10 m high (21). Three: 16 (22). A braced pair: 16 (24) |

**What the walls do for a hut** (5 by 5 on a slope of half a metre a square, 6 columns, a door and a window, no brace): one to five floors stand; the sixth loses 12 pieces. With walls NOT counted: three floors lose 9 pieces, four lose 64.

### 4. The builds, count against calculation (wood)

Out, in m of beam from the column:

| Build | Count | Calculation |
|---|---|---|
| Bare beam | 4 | 4 |
| Knee brace; two in a line; three in a line | 5; 6; 4 | 5; 6; 6 |
| Truss 1 m deep on 2 braced columns | 8 | 8 |
| Truss 2 m deep on 2 / on 3 braced columns | 8 / 12 | 10 / 13 |
| Truss 3 m deep on 3 | 12 | 13 |
| **Truss 1 m deep on ONE column** | **5** | **3** |
| The first bay's brace missing; bay 5 of 7; the last | 4; 6; 7 | 4; 8; 10 |
| A 2 m wall with its roof beam, furthest square: bare / knee / truss 1 m / truss 2 m | 2 / 3 / 6 / 10 | 2 / 3 / 9 / 12 |

Up, in m:

| Build | Count | Calculation |
|---|---|---|
| Lone column | 8 | 9 |
| Two columns tied every 2 m, no brace | 8 | 11 |
| Two, three, four columns braced | 16, 24, 24 | 24, 25, 27 |
| A pair braced up to 8 m, bare above | 12 | 16 |
| A pair braced only above 4 m / above 2 m | 12 / 14 | 12 / 14 |
| A pair, the lowest brace missing | 15 | 17 |

**Never above the calculation: true for every row but one.** The truss on one column counts 5 and calculates 3: its first brace is a knee brace by B1, and in the calculation the second row's weight bends the lone column. Kept on purpose: adding a piece never takes reach away, and 5 m is what the same column gives with a knee brace alone.

**Gnawed** (the count; pieces that fall, the fall followed until the rest stands):

| Build | Gnawed | Falls |
|---|---|---|
| A standing 8 m truss, 39 pieces | the first bay's brace | 11: 8 beam squares, 3 braces. 4 m stays |
| | the brace of bay 5 | 5 |
| | the base's lowest brace | 10 |
| | the column under the support (34 left) | 10 |
| A braced pair 16 m, 79 pieces | its lowest brace, or one half way up | 4: the top 1 m |
| | one foot | 55: that column, the other's top 8 m, the braces above |
| A two-floor hut, about 290 pieces | a corner column | 5: 3 beam squares, 2 walls |
| | a column in the middle of a side | 3 |

**Order of placing does not matter.** Six builds (truss, bare bridge, trussed bridge, braced pair 16 m, two-floor hut, wall rows), 12 random orders each, a piece placed only when it would hold: every order ends with the whole build.

**Other strengths and pushes** (`frame2d_sweep.txt`). The calculation was run at eight settings: as it is; all wood 0.6 and 1.6 times as strong; columns half and twice as strong; a sideways push of 0.10 and 0.50 in place of 0.25; brace ends ten times stiffer. **The order of the builds held in all eight**, for all 14 pairs checked (bare, knee, two-long, truss 1 m, truss 2 m; one column under two; bare bridge under trussed; lone under braced pair under three; a wall on a bare tip under one on a truss; wall rows under real trusses). The numbers themselves move with the setting; the count's numbers are tied to the first one.

**Cost in play.** The count of today with a few more passes, whole numbers, the same on every machine.

### The calculation, and why it is not in the game

A 2D frame calculation: every piece has a weight, a stiffness and a strength, joints are stiff, feet are held in the ground, and a piece fails when push or pull and bending together pass its strength, or it buckles. The beam's strength was set so a bare beam reaches 4 m; every other number follows. Towers get a sideways push of a quarter of their weight. It stays on paper as the check that sets the count's numbers. In the game it would be about three times the days (15 to 25, GUESSED), a wait on big bases (one 2D solve of 1,670 pieces took 1.1 s here), fractions that differ between machines, and falls nobody can explain.

### The brace as a piece

| Question | Answer |
|---|---|
| Size | 1 out by 1 up. A flatter one (1 out by 0.5 up) is not needed by any rule; it can come with the sloped roof |
| Placing | It fills the bay a wall would fill: between two posts, one level high, leaning either way (R turns it). A wall or a brace per bay, not both |
| Menu | Frame group, beside the beam (7a, picture 9). Cost GUESSED: 1 log, as a beam square |
| Ghost | "knee brace: this beam 5 m", "braced: 8 m", "one brace missing 2 squares back", "too high for one column: brace it to a second" (picture 6) |
| Machines | Not walked on, not climbed. It has health and is gnawed like a column |
| Walking under | A knee brace on a 2 m column leaves 1.5 m under its middle; he is 1.8 m. So a brace has no body for walking: he and the machines pass through its bay. Bullets and bites still meet it |
| Save | One more kind of piece with a lean (2 values) |

### Other games (looked up 30 Dec; how sure)

| Game | What it does | How sure |
|---|---|---|
| 7 Days to Die | A count: a block holds sideways as many blocks as its max load divided by their mass. No brace | Fairly: community wiki and player guides |
| Medieval Engineers | Calculated from weight and material; a colour view in creative mode only. Players reported it as "super sensitive" | Fairly for the colour view; the method is from player reports |
| Valheim | A count with a colour per piece (section 1). A diagonal beam is only a beam | As in section 1 |
| Conan Exiles | A count from foundations, with diagonal support beams | Low: forum posts only |
| RuneScape: Dragonwilds | A count. An angled beam passes stability only if it ends on a post or a foundation | Low: one guide |

No game was found that counts a truss by its depth.

### Weak

- **Nothing was played and no C# was written.** The count is a Python script on squares; the days are guesses.
- **The count is one square wide in most builds.** Trusses, bridges and towers were run as one line. Only the hut and the rooms are whole in plan. Two trusses side by side, braced across, were not run.
- **The calculation is 2D with stiff joints.** The count's numbers are set at its first setting. At weaker wood the calculation's numbers fall under the count's; only the order of builds was checked at the other settings.
- **One case above the calculation**, the truss on one column (5 against 3), kept on purpose.
- **On a cliff** only columns on the cliff top were run. A beam lying on rock, or a brace footed in a rock face, is not in the script.
- **A single half wall as a brace** was run only on one column.
- **A row of three knee braces** counts less than the calculation (4 against 6): the rule stops at two.
- **Rows and columns stop at three.** Four braced columns stand 24 m against a calculated 27.
- **Order of placing** was tried on six builds, 12 random orders each, not proved.
- **The hut** is the 5 by 5 of picture 11 with a flat roof per floor; the sloped roof was not counted.

## 7f. Edge wear from the piece's place (the director's ask, 30 Dec; picture 18; NOT built)

His words: "Can we add procedule edge decal too ? So event column doesnt look the same ?"

**What it would be.** No decal objects. Each piece takes a seed from where it stands on its build's grid (square, level, kind), and its material uses that seed for:

- edge wear: the long edges rubbed pale, in broken strokes;
- chips: small bites out of the edges;
- grain shift: the wood's lines moved, bent, a knot here or there;
- frost creeping in from the edges, and snow on the top edges, each column with its own amount;
- two or three mesh variants of each piece (a hair out of true, a little thinner at the top), picked and turned by the same seed.

**Two tiers, one system (the director's direction, 31 Dec; pictures 19 and 20; he said YES to the look; NOT built: it is this step, after the steps before it).**

**What he said yes to (31 Dec; picture 20, at game size).** His words: "I like it", "Yes thinner pole", "wall need to be thinner than column", "same proportion as what we play test before. Similar to minecraft".

- **Sizes and joining stay exactly today's** (`Loop/Grid/GridWall.cs`): post 0.5 x 0.5 x 1 m, arm 0.375 m thick and 0.875 m high, no post in a straight run. Colliders, health and cost do not change: this step is look only.
- **Stick tier.** The post is a round log with bark, year rings on its top. The arm is horizontal poles: two rows deep, 5 high, about 18 cm thick each. They run on without a joint across squares. Past an end post or a corner post they stick out about 10 cm, so the cut ends with their rings show.
- **Plank tier.** A square post; upright boards with two cross boards; worn light edges, knots.
- **No two alike**, by the per-piece seed, in both tiers.
- **The poles that stick out are look only: no collider.** To check when it is built: they must not poke into a door's opening or into a neighbour's post. The rule proposed: a pole end sticks out only on a side where the next square holds no piece and no door; beside a post of another run it ends flush.
- **Batching must hold.** Ten poles as ten renderers per arm would multiply the draws. Proposed: one mesh per arm (the poles built into it, two or three variants), sharing the tier's one material; the seed still comes from the piece's place in the shader. NOT MEASURED.
- 5 poles of 18 cm are 0.9 m, the arm is 0.875 m high: the poles are about 17.5 cm, or the top one sits a little into the piece above. To settle on the first still.

| Tier | Which pieces | How it should feel |
|---|---|---|
| `stick` | The first wall and column, paid in sticks and logs: split anywhere, carried in the pack, built anywhere, weak, lets wind through | Round wood: bark on the sides, year rings on the cut ends |
| `plank` | The pieces of sawn wood: sawn only at the sawing place at home from hauled logs, paid by weight, strong, wind-tight, holds heat | As the four-columns sketch (picture 18): knots, worn light edges, frost, no two alike |

- **One system for both.** The seed is the same one, from the piece's place. The tier decides only two things: the shape (round stock or square stock, and its two or three variants) and the skin (bark and rings, or grain, knots and worn edges). Frost, snow on top edges, chips and the "no two alike" all come from the shared part and are written once.
- **A tier is a column in `pieces.csv`, not code.** A column `tier` on every row (`stick`, `plank`, `none`; in the sheet since BUILD-1 ed7d0d459, with `wind_share` beside it; later tiers are new words, with the shape and skin they name in one small table of looks). The builder reads the row and hands the tier to the look; no piece kind and no file knows a tier by name. A piece changes tier by a change in the sheet.
- **What follows for today's rows.** `wall`, `stair`, `floor` and the columns are the first tier: `stick`. The plank pieces have their own rows (`plank_wall`, `plank_stair`, `plank_floor`, stand-in numbers); no piece of the hammer builds them yet. Building does not move wholly to logs; the hauler and the sawing place cost no planks. The rock block has no wood tier.
- **Batching.** Two skins are two materials, so two batches instead of one. That is still a handful, as today.
- **Days.** The round skin (bark, rings on cut ends) and round stock variants add a guess of 1.5 to 2 days to the 3.5 to 5 below, since the worn-edge work is for square stock only.

**The same after a save.** The seed is worked out from the piece's place, never rolled and never saved. A piece at the same place gets the same seed after a load, so the save (step 2) needs no new field. A piece taken down and set again on the same square looks as before; whether that is wanted is his call.

**Does it keep the batching? Read in the game, 31 Dec.**

- How pieces are drawn today (READ, `Loop/Grid/GridWall.cs`, `GridFloor.cs`, `GridBuild.cs`): every piece is a few plain boxes, each its own renderer, all sharing a handful of materials. Both render settings have Unity's SRP batcher ON and dynamic batching off (READ, `Settings/PC_RPAsset.asset`, `Mobile_RPAsset.asset`).
- The usual way to give one renderer its own value (a property block) takes that renderer OUT of the SRP batcher. With hundreds of pieces that would cost; so that way is not proposed.
- **Proposed: no per-piece value at all.** The shader works the seed out from the piece's own place in the world, which every draw already carries. The wall trial shader does this today for its plate pattern (READ, `Loop/Grid/MatTrial/WallPlate.shader:72`). All pieces keep sharing one material, and the batch stays whole.
- The mesh variants do not break the SRP batcher either: it groups by shader and material, not by mesh. They do cost a little memory, and they would split GPU instancing if the pieces ever move to that.
- NOT MEASURED: the frame time of the wear shader itself. It adds a few noise look-ups per pixel on every piece; on a build of some hundred pieces that is a guess of well under a millisecond on the office PC, unproven.

**Weak.**
- A build that is turned or moved keeps its look only if the seed is taken from the grid square and not from the raw world place; the shader then needs the build's origin and angle, which are per build, not per piece. One material per build would keep the batch inside a build.
- Frost and snow on edges should follow the weather, not only the seed; the seed gives the pattern, the weather the amount. The link to the snow is not designed here.
- Today's pieces are boxes without bevelled edges, so "edge" is found by distance to the box's faces in the shader. Real meshes later need the edges painted in or baked.

**Days (guess): 3.5 to 5.** Shader with wear, chips and grain 1.5 to 2; frost and snow on edges 1; two or three mesh variants for wall, column and beam 1 to 1.5; a still check in the game and tuning 0.5. More for every further piece kind that gets its own variants.

## 8. Save, and co-op later

- **Builds are not saved today** (READ (OC): no save code in `GridBuild.cs`; `One/OneSave.cs:8-11`). The whole system needs a save before it reaches the real land.
- **What a build's record needs:** origin, angle as a count of 15-degree steps (a whole number, not a float), level 0, and per piece: square, level, kind, hit points, and for a column its **length as placed**. A brace is one more kind of piece, with its lean (2 values).
- **Why the length is stored:** it was worked out from the ground on the day he placed it. Snow and dug ground differ at load; working it out again could change a column.
- **Ids:** pieces have square and level but no id (READ (OC)). The KEPT store's made ids (`office/kept-2`) fit: a build piece is a made thing.
- **Co-op:** the rule is a pure count over the set of pieces, so every machine gets the same answer from the same set. What bites is time: the 0.6 s creak and the 0.3 s steps must be started by the host, and a support set back "in time" is the host's call.

## 9. Order of building it

All days GUESSED. One switch, OFF (`grid.frame`); the building test scene first.

| Step | He can play | Days |
|---|---|---|
| 1. One level per build; pieces as rows of a table with material and health; **height as a count of 0.5 m steps** (7c) | Today's pieces on one level | 2 to 2.5 |
| 2. **The save**: a build's origin, angle, level 0 and its pieces, each with kind, square, level, health and a length field | Today's builds are still there after a load | 2 |
| 3. **The hammer**: build mode on the bar, the menu, paying from the pack and from what lies near with the outline | He builds today's pieces with the hammer | 2.5 to 3 |
| 4. Columns 1 and 2: the foot reads the earth and sinks; a column top holds a floor; the length is saved | **A floor on columns on a slope** | 2 to 2.5 |
| 5. The beam and **the count** (7e without braces): a bare beam 4 m, a lone column 8 m, the both-ends square, height off the reach, in place of the flat 3; walls on beams; beams on wall tops; the ghost's words | A hut on a slope, an overhang, a bridge, a roof on beams | 4 to 5 |
| 6. The rock block; the grid shown on the level's plane with a level key; **the half pieces** (half wall, half block, half stair, columns in halves), joined over the shared height (7c) | A closed underside; building in the air without guessing; a hut a half step off the slope | 4 to 6 |
| 7. **Health on every piece, damage through the material's shares, take-down by health, mending** | He mends a bitten wall and takes a hut down for its wood | 2.5 to 3 |
| 8. **Door and window** (7b): the wall family, leaves and shutter, the machines' map, open or shut saved | A hut he walks into and shoots out of | 3 to 4 |
| 9. **The brace** (7e): the piece, the knee brace, braced together counts as one, the base, walls as braces, the ghost's words, the tests from `rules_brace.py` | A truss, a braced tower, a long bridge; a hut over two floors | 5.5 to 6.5 |
| 10. **Hatch and ladder, stairs joining** (7b) | An upper floor by one square of ladder | 3.5 to 4.5 |
| 11. Turning in 15-degree steps, the line-up toggle, which build he adds to; the angle is saved as a count of steps | Two builds at two angles | 2 to 2.5 |
| 12. Enemies (point 5), with half walls and low floors | Machines under the hut, gnawing its feet | 4.5 to 5.5 |
| 13. A fire on a rock block; wood lies on a floor | A hearth in the hut | 1 to 2 |
| 14. **The sloped roof** (7b), on four sides or two, walls grown up to it | A hut with a roof machines cannot walk | 4 to 5.5 |
| 15. **The look of the pieces, one system for both tiers** (7f; pictures 18 and 19): round wood with bark and year rings for the first tier, sawn wood with knots and worn edges for the second; the tier is a column in `pieces.csv`. He said yes to the look on 31 Dec (picture 20); sizes, joining, colliders, health and cost stay today's | No two columns look the same; a stick wall reads as round wood, a sawn wall as boards; the same piece looks the same after a load | 5 to 7 |
| Together, without step 15 | | 43 to 56 |

- **Why doors come after health (step 7):** a door is gnawed and its state is saved; both exist by then.
- **Why the sloped roof is last:** the flat roof does the work; the slope is look and one enemy rule.
- **Why the hammer is step 3:** every later piece is placed through it, so its menu and paying are tested with today's pieces first.
- **Why health is step 7, before the enemies:** the machines of step 12 gnaw columns and floors, which have no health today.
- Step 7 needs `harm.materials` (office/harm-1, harm-2) in trunk; if it is not, the step uses share 1 and reads the sheet later.
- **Why the brace is step 9:** door and window keep step 8 (the Lead's word). Until step 9 the count already holds every hut of one or two floors; a third floor needs the walls counted as braces, which comes with the brace.
- **Why the save is step 2:** columns add a length and turning adds an angle to what is saved. With the save in place first, each later step adds its own field and is tested through a save and a load. Done last, it would be written against four new kinds of piece at once.

**Later, his choice (not in the plan, not ordered)**

| Thing | What it would be | Days (guess) |
|---|---|---|
| A gate piece | Sits in the middle of a square and joins as a wall does. Open, it has no body and he walks through; closed, it is a wall piece that is gnawed. Under the reach rule it holds and carries as a wall, open or shut. The 1-wide case is the door of 7b; this row is the gate 2 wide. The machines' map reads an open gate as open squares; it is made again at most every 0.2 s (READ `SwarmRig.cs:27`) | 1.5 to 2.5 |
| A bench range | Building only within some distance of the bench. Valheim's is about 20 m (OC). Ours today: the bench starts a grid, he reaches 9 m (READ (OC) `:48`), a grid reaches 4 m past its pieces | not priced |

Not counted: holes round trees (his answer 5: yes; in step 4, about half a day), fire that burns a build, enemies on floors, co-op.

**Whose files:** `Loop/Grid/` and `Swarm/` have owners at home; the fire's files are the Office Coder's. The office wrote none of this.

## Decided (no question is open)

His answers of 30 December, in his words: "1. yes / 2. Yes.. but it should have range (forexample might be 4 m long before it wont accept any further or else we will always have 2 m column array). / 3. It should include corners too. ( i think we should study how valheim do structure integrity) / 4. Yes / 5. Yes / 6. Yes nearest whole number rounding down / 7. Yes"

| | Decided | Where |
|---|---|---|
| 1 | Walls sideways: 1 | point 1 |
| 2 | A column or wall under every straight beam row (H-); a bare beam 4 m (10 m for a few hours on 30 Dec, then replaced, row 10); a floor alone stays 1. No half step along the ground | point 1, `reach_beam`, 7c |
| 3 | A floor's 1 counts corners; the Valheim study | point 1, "Valheim's rule beside ours" |
| 4 | Open underside; rock blocks close it | point 5 |
| 5 | A hole round a standing tree | point 2 |
| 6 | Back at take-down rounded UP (his later answer: "round up is better") | point 7a |
| 7 | Mend while gnawed, 10 a second against 6 per machine | point 7a |
| 8 | Flat roof first; the sloped one later, with his idea of walls grown up to it ("Ok sloped roof can come later (but i think your problem can be solved through extend the wall up until it reach the roof.") | point 7b |
| 9 | A shut door is only gnawed ("No only gnawed through it") | point 7b |
| 10 | Real structure by a count: "Use the counted rule with braces, plus your two additions". Bare beam 4 m, lone column 8 m, knee brace, braced together counts as one, the base, height off the reach | 7e |
| 11 | His two additions: a wall is a brace for the bay it fills; a row held at both ends reaches further | 7e |

No question is open.

Decided by us, his to overrule: health changes nothing in the reach; braced rows and columns count to three; the both-ends bonus is one square; a wall that braces costs half as much again; a door or window never braces; a fire only on the ground or a rock block at first; a floor stops a bite from below; the ridge square of an odd-width roof is flat.

## Weak points

- **Nothing was run in the game.** The builds are a model on squares, one level at a time.
- **The count of 7e is a script on squares, the calculation is 2D.** Their weak points are listed at the end of 7e.
- **The Valheim comparison is a model from guides, not their game.** Two readings of the sum differ by two to three times. How a corner touch passes support there is remembered, not sourced. I ran nothing in Valheim.
- **Take-down and mending were tried in random orders and reasoned**, not proved by a checker; the piece sizes tried were cost 1 to 4.
- **Half steps (7c)** are a design on paper. Not read: a machine's body height, how fine the wind and snow tests are, and what else outside `Loop/Grid` reads a level (only the four probes were found by name).
- **Walls grown up to a roof** is a design on paper: how the wall's shape is made, and whether today's arm really meets a floor above, were not read beyond the two heights in `GridWall.cs`.
- **Walls at 1 sideways** was run for one wall (1 holds, 2 falls); a door 1, 2 or 3 wide in a wall row was only reasoned.
- **The facts marked READ (OC)** I took from the Office Coder's note and did not check in the code.
- **Costs and days are guesses.** Gathering and hauling rates were not read.
- **The forest sums** are for the dead forest only.
- **The other games' facts are the Office Coder's.** I read no source myself; their note says which numbers have one source only.
- **The low uphill wall** is a sum, not a test: whether a machine steps onto a wall square at all was not read.
- **The diagonal gap and the gate** rest on a fact not read: how and when the machines' map is read.
- **The hammer part's numbers** (health per piece, 10 a second, the keys) are stand-ins. The free keys were not read; the crafting reach of 5 m is a stand-in. `harm.materials` is on office branches, not in trunk.
- **Not designed here:** how anything looks, the bench as a 1 x 2 piece beyond "it may start a build".
- **The new pieces of 7b** are a model on paper. Not read: a machine's width, whether his mover can climb a ladder, his slope limit, and whether a floor closes on the wall under it. The door's 0.9 m opening and the window's 0.6 m are my sizes.

## Pictures

In `office-stills/build-system-1/`, outside git. Each looked at. Pictures 2, 3, 4, 6, 7, 8 and 12 were drawn again for the decided rule (PNG, `draw17.py`); the SVG files of those numbers are the old drawings.

1. `1_slope_20`: the hut on a 20 degree slope, levels, sunk feet.
2. `2_cliff_overhang`: a bare beam 3 m out, a knee brace 4 m, a truss on three braced columns 11 m.
3. `3_deck_over_hollow`: a bare bridge 8 m, trussed 16 m and 24 m on braced ends, each with the calculation's number.
4. `4_the_rule`: the decided rule as eight small drawings.
5. `5_two_builds_from_above`: a straight and a turned build on the machines' 1 m map: 5 columns close 5 map squares straight, 11 turned 30 degrees.
6. `6_ghost_before_placing`: what the ghost says for a beam square, a brace, a column and a wall on a beam, and why not.
7. `7_what_falls`: one gnawed piece in a truss, a bridge, a braced pair (twice) and a two-floor hut.
8. `8_roofs_from_above`: rooms 4 by 4 to 12 by 12 with their beam lines and columns.
9. `9_build_mode_menu`: his view with the hammer out: the bar, the menu's four groups (the brace under Frame), the ghost with its line, the outlined logs, a damaged wall's bar (`draw9.py`).
10. `10_how_pieces_join`: from above: the wall family straight, at a corner, a T and a cross; a door and a window in line; a door in a corner refused; stairs side by side; the roof's heights (`draw10.py`).
11. `11_hut_5x5`: a 5 by 5 hut from the side and in rough 3D, with door, window, sloped roof, stair, hatch and ladder (`draw10.py`).
12. `12_valheim_beside_ours`: column, beam and bridge as lengths to one scale: ours bare and braced, Valheim wood and core wood, both readings.
13. `13_half_steps`: a wall beside a half wall and a wall a half step up; a floor at 0.5 with a half stair and a 0.5 gap; the 20 degree hut in whole metres and in half steps (`draw13.py`).
14. `14_how_far_up_proposal`: HISTORY, the replaced proposal of 7d. Not the rule.
15. `15_braces_reach`: a bare beam, a knee brace, a brace two long, trusses 1 m and 2 m deep, walls between two rows, a bare bridge and a walled hut, with the count and the calculation (`draw15.py`).
16. `16_braces_towers`: a lone column, a tied pair, a braced pair and three braced columns, with their heights both ways (`draw15.py`).
18. `18_edge_wear_old_new.png`: four columns as today (old) and four with edge wear, chips, grain shift, frost and snow from each one's place (new). A DRAWN SKETCH (`draw18.py`), not the game and not a shader; it shows the idea, not the final look.
19. `19_round_and_sawn_wood.png` (the Office Lead's drawing, in `office-stills/build-system-1/`, outside git): the two tiers side by side, round wood with bark and year rings, and sawn wood as picture 18. A drawing, not the game; the director has it and has not said yes.
20. `20_walls_game_size.png` (the Office Lead's drawing, in `office-stills/build-system-1/`, outside git): both tiers' walls at the game's sizes. The director said yes to it on 31 Dec.

They show shapes and counts only. Thickness, colours and how the ghost looks are not decided by them.

