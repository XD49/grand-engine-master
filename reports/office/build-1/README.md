# BUILD-1: the count, its sheets and the switch (30 Dec 2026)

Branch `office/build-1`, from `origin/survival/trunk-next` db621ca97.

**Status, 31 Dec 03:30: steps 1 and 2 have run in Unity and are green on aed2d2fc8 (the commits after it change only this page and the switch page); see "The Unity runs of 31 Dec" below.** The trunk moved to 221d21481 meanwhile and is merged in once (5d9307374); it changed nothing in Loop/Grid or Loop/BuildPlay.

| Commit | What |
|---|---|
| cb38d0e9e | The count, its two sheets, the switch `grid.frame` (off) |
| a4c46f400 | Step 1: one level per build, half-metre steps, wall / stair / floor from `pieces.csv`. Also the OWNERS.md row |
| c857702d0, 2f4b4c9a5 | Step 2: the builds in the save |
| 708e81fa0 | Step 2 fix: a land page that gets builds is marked as changed, or the save leaves it out (seed 1 lost its builds) |
| e235e2e7d | Step 3, part 1: the hammer's arithmetic (`Frame/HammerRule.cs`), read by nothing yet |
| 5d9307374 | The trunk 221d21481 merged in |
| c72e2682f, 24cf06c7d | A tool that takes game stills of step 1 |
| a7a8bb023 | A check that really places with the switch off (`GridOffSameGate`) |
| 590c1ee72 | `pieces.csv` gets `kg` and `wind_share` for the two building tiers (director, 31 Dec). Nothing reads them |
| aef8b28cf | F5 and F9 on fixed ground tell the builder: two events in `One/OneRig.cs` (home's yes of 30 Dec; the file is Coder 4's) |
| 051bff133 | With the switch on the builder is also in the seeded world, Survival_Loop (home's yes of 30 Dec) |
| cef2a49c3, 40c93a433, aed2d2fc8 | Changes to the checks only |

## The Unity runs of 31 Dec

All through the office runner, one Unity at a time, in batch mode. The stills run alone used the graphics card (no window).

| Check | Result |
|---|---|
| Compile, the switch list (38 switches), the crash world's start on seed 1 | green |
| Unit tests: Frame, Core, Loop | green, 219 of 219 |
| Step 1 on the grid pad (`GridFrameGate`) | green |
| Save on the grid pad (`GridSaveGate`), with F5 and F9 themselves | green |
| Save in the seeded world, seed 1 and seed 19 (`GridSaveWorldGate`) | green on both |
| Off equals today, by really placing (`GridOffSameGate`), seeds 1 and 19 | the same to the letter, 350 lines each |

**Off equals today.** `GridOffSameGate` never touches the switch and uses only calls the builder had before BUILD-1. On a slope of the seeded world it lays a slab, a row of walls at three levels, floors, stairs with every face, hurts one piece and breaks one, and asks the rule about a strip of squares at four levels before and after. It writes every square, every answer with its words, and every piece's place, turn and health with all digits. Run on the trunk 221d21481 (plus this one tool) and on this branch, the two files are identical on seeds 1 and 19, four refusals each included. **The pieces are set through the build code, not by a real click:** his aim and the paying from the pack are not in this proof.

**The four old grid checks** (grid-play, grid-2, grid-floor, grid-stair) are red on the trunk itself (db621ca97) and red in the same way on this branch: with the numbers blanked, every pass and fail line is the same. They are not mended here. Since when they are red was not quick to see.

**Found: the snow's look breaks on the grid pad under the runner.** `Weather/Look/SnowIntensity.cs` (home's) gets a place that is not a number, every frame, and Unity logs about a thousand errors ("transform.position assign attempt for 'Falling snow'", "Invalid worldAABB"). The three snow objects end up out of bounds; no build piece does. This is probably why the old grid checks are red (a real click finds no square); that was not proven. The two grid pad checks of this branch count those errors apart, check that nothing of a build is out of bounds, and still fail on any other error.

**Two bugs the runs found, both mended:**
- Seed 1 lost its builds on load. The save writes only changed land pages, and the builds stood on untouched land. A page that gets builds is now marked as changed (708e81fa0).
- "Exactly as it stood" failed once by 0.00000012 m on one piece's height. The kept numbers were the same to the bit; Unity's own transform gave the place back with another last digit. The check now says what it means: every kept number to the bit, a piece's place in the scene within 0.002 mm.

**Stills of the game, outside git:** `D:/Game Dev/Grand Engine Master/office-stills/build-1/seed19/` and `seed1/`: `step1_on_side.png` (tops in one line, pieces uphill sunk, downhill squares empty where refused), `step1_off_side.png` (tops step with the land), `step1_both.png`, `_other_side` views, and `stills.txt` with every square's answer. Seed 19: 4 walls stand, 4 squares refused. Seed 1: 5 stand, 3 refused.

Since home's mail of 30 Dec the office owns Loop/Grid and Loop/BuildPlay, so steps 1 and 2 change `GridBuild.cs`, `GridWall.cs` and `GridFloor.cs`. All of it sits behind `grid.frame`, which is OFF.

## What is in

| File | What |
|---|---|
| `GrandEngine/Assets/_Survival/Frame/FrameCount.cs` | The decided counted rule (BUILD-SYSTEM-1, 7e) as plain C#. No scene, no Unity type, whole numbers only |
| `Frame/FrameSheet.cs` | Defines and reads the two sheets |
| `Frame/FrameSheetRows.cs` | The switch `grid.frame`, OFF |
| `StreamingAssets/Tables/pieces.csv` | 15 pieces: kind, material, health, cost, what pays, height in 0.5 m steps, family, what it may stand on, where the value comes from |
| `StreamingAssets/Tables/frame_reach.csv` | Wood's reach numbers. None is in code |
| `Frame/Tests/` | The tests and `frame_builds.txt` (120 builds of the page's script) |
| `reports/office/build-1/dump_fixture.py` | Writes `frame_builds.txt` from `rules_brace.py` |

**Braces and walls as braces are written now.** The script has them woven through the count (the fill of a bay, the rows braced together, the base). Cutting them out and leaving room would have cost more than porting the script whole, and the count could then not be held against the script's builds. A build with no brace piece never meets them. Step 9 still owes the brace as a piece, its ghost words and its menu entry.

## What was checked, and where

| Check | Result | Where it ran |
|---|---|---|
| What holds and what stands, piece by piece, on 120 builds of `rules_brace.py` (16,430 pieces) | the same on every piece | outside Unity (dotnet), on this PC |
| What falls when one piece goes: 19 builds of the page's gnaw table | the page's numbers | the same |
| Any order of placing, 6 builds, 12 random orders each | every order ends in the whole build | the same |
| The new files compile against the game's Core and NUnit | yes | outside Unity |
| The same tests in Unity, the switch list, the crash world's start | see the commit message of the push | Unity, through the lock |

Speed of one count of the whole build, and of one ghost question (would this piece hold), outside Unity:

| Pieces | One count | One ghost question |
|---|---|---|
| 100 | 0.07 ms | 0.06 ms |
| 500 | 0.7 ms | 0.7 ms |
| 2,000 | 1.9 ms | 1.9 ms |

Unity's own numbers are written to the test log (`FRAME-COUNT speed`); expect them a few times slower.

## Weak points

- **One material per build.** The count takes one row of `frame_reach.csv` for a whole build, as the script does (wood only). A rock block under a wood beam is not decided. `frame_reach.csv` has no rock row: the page gives rock no numbers.
- **No `log` in `things.csv`.** Columns, beams and the brace cost logs in the sheet, as on the page. The thing does not exist on trunk. Items is the office Coder's.
- **A stair in the count** is read as a cell that holds like a wall and braces nothing. The script has no stair.
- **Stand-in values** in `pieces.csv` are marked in its `source` column: door, window, brace health, the half pieces.
- **`stands_on`** is data only. The count does not read it; placing will (step 1).
- **Two pieces in one cell:** the first counts. The script's wall-row builds put a wall in the column's cell at the support; `dump_fixture.py` drops that column cell, and checks that the reaches stay the page's.
- **The new assembly is referenced by nobody.** In the editor it is loaded, so the switch is in the list. A built player may not load it until Loop references it (step 1).
- **OFF equals today, with one difference:** the game reads two more sheets as Play starts, so the log has two more `TABLE ... loaded` lines.
- The speed test's bar is wide on purpose (2,000 pieces under 525 ms), so a slow PC does not turn a gate red.

## Waiting branches that touch Loop/Grid or Loop/BuildPlay

Checked against `origin/survival/trunk-next` db621ca97 before the first edit.

| Branch | What it changes there | Clash with steps 1 and 2 |
|---|---|---|
| `office/harm-2` 294fb43cd, and local `office/charger-harm` | `GridWall.cs`: the class line gets `IMaterial`, plus one line `Material => "plank"` | Same file, other lines. Should merge clean; not tried |
| local `office/rework-1` 1f48b2aa5 | `BuildPlay/BuildPlayRules.cs`, 2 lines | None, I do not touch that file |
| `origin/coder4/walls-cw-1` (24 Dec), `origin/coder4/walls-cw-patrol` (25 Dec) | `GridBuild.cs` 200 to 300 lines, `GridWall.cs` 39, new `GridWorld.cs`, `WallsTune.cs` | Heavy, if they are ever merged. Old home branches |
| `origin/survival/swarm5-try` (19 Dec), `origin/survival/wip-floor-1b` (20 Dec) | `GridBuild.cs`, `GridWall.cs`, the scene | Heavy, if ever merged. Old |
| About 30 office and home branches | Only `Loop/Grid/MatTrial/WallPlate.shader` | None |

## Step 1: one level per build (a4c46f400)

- A slab set while the switch is on makes a **frame build**. Its level 0 is the highest ground under the slab's own square. Every piece stands on that level or a whole metre over it. `Level` counts half metres, so today's pieces sit on even levels until the half pieces come (step 6).
- A slab set while the switch is off makes a build of today, and keeps today's rules for good. So turning the switch on or off in the middle of play breaks nothing.
- A square's lowest level, its foot, comes from its ground: up to 25 cm of air is let through under a piece, a piece uphill stands sunk by up to 75 cm, then the square goes one level up.
- Where the ground lies more than 25 cm under level 0 a piece is refused, with the words that it takes a column or a rock block. Those are step 4.
- "Not flat here" stays as today.
- Cost, what pays and health of wall, stair and floor come from `pieces.csv` when the switch is on. The values in the sheet are today's.
- The switch is read from Core's list by its name, so the Loop assembly file is not touched.

**OFF equal to today.** With the switch off every changed line takes the old path: a build of today has step 1 and foot 0, so each `± Up(s)` is `± 1` and each ground test is `level == 0`. To prove it the four grid checks of today (GridPlayGate, Grid2Gate, FloorGate, StairGate) are queued on the trunk and on this branch, to compare their lines. Not run yet.

## Step 2: the builds in the save (c857702d0)

What is written for a build: frame or not, where its first piece stands, its angle, its radius, its level 0, then each piece with kind, square, level, health, full health, a length, and three numbers of its kind (a stair's side, an ammo box's magazines). A version number comes first.

- **In the seeded, moving world** the builds go with the land page under their first piece, the way the wood does. The game's own save (F5 and F9 with the debug keys) then holds them, with no change to the save's code or format. When that page leaves the window its builds leave the scene and are kept with it; they are set again when it comes back.
- **On fixed ground** (the Playground, the grid pad) there is a builds file beside the save. F5 and F9 write and read it, through two events in `One/OneRig.cs` (`DebugSaved`, `DebugLoaded`). With the switch off no file is written or read.
- A load first takes away every standing build, then sets the saved ones. So what was built after the save goes, and what was broken after it stands again.
- A piece's health, a broken piece's stump, a stair's side and a box's magazines come back. A floor that was already falling is not saved. Sounds and the "piece set" lines are held back during a load.

**The three saving questions**

| Case | What happens |
|---|---|
| Saved and loaded with the switch on, seeds 1 and 19 | Meant: exactly what stood. Places may differ by a hundredth of a millimetre on the moving land, because a place is written relative to its page. Health, squares and levels are exact. Run on both seeds, green: the largest difference of a place 0.000004 m after a walk of 300 m away and back |
| Saved with the switch off | No builds are written. The save is today's save, and a load leaves the standing builds alone, as today |
| Saved with the switch on, loaded with it off | The load works as today. The builds stay as they stand at that moment: none lost, none brought back. With the switch on again the same save brings them back |
| Saved with the switch off, loaded with it on | The save holds no builds, so none stand after the load. This is the one case where the switch takes something away |

## Step 3: the hammer, the pieces of other files, and one place for costs (31 Dec)

All behind `grid.frame`. Off, there is no hammer recipe, no menu, and B works as before.

- **The hammer** (b7b871708, 89cb5fbd2): a thing in things.csv, made by hand, held from the bar. In the hand it is build mode. The wheel walks the pieces; hold B opens the menu (a marked stand-in for hold Q, which the pack reads today). A wall under the crosshair shows its health line; hold F mends it. F and the wheel have one reader each while the hammer is held.
- **Pieces of other files** (d568db503 merges home's `Loop/BuildExtras.cs`; 7d06d1c62, `Loop/Grid/GridExtras.cs`): every piece in `BuildExtras.All` comes after the builder's own, on the wheel and in the menu (column: its row's family in pieces.csv, else "camp"). An `IBuildExtraAt` gets the aim, R, a box ghost of its `Size`, `OkAt` each frame, `SetAt` on the left mouse and then `SayPlaced`; only its three At calls are used. A plain `IBuildExtra` gets `Ok` and `Set`, no ghost, no `SayPlaced`. The right mouse asks the extras first.
- **One place for costs** (2b8364e8c, `Loop/Grid/BuildPay.cs`): `BuildPay.CostOf(row id)`, `Can`, `Take`, `Line`. A cost is `pay` + `cost` (count) or `pay` + `kg` (weight), and the new column `also_kg` of pieces.csv for more kinds by weight (`metal:20`); empty in every row today. The pack pays first, then what lies free within `grid.near_m`. By weight a wood piece counts with its drawn weight, a thing with its kg in things.csv; whole things only. `Take` is all or nothing. Wood that burns, is burnt out or is dragged never counts.

Checked on 5fa4fe98f: compile, seed1-start, grid-frame (0 errors logged), grid-save and the save on seeds 1 and 19 green; tests of Loop, Frame and Inventory 170 of 170.

Found on the stills and mended (5fa4fe98f): a mended wall kept its cracks and lean; mending now gives back the look of its health. A load is untouched.

Stills of the hammer (outside git): `office-stills/build-1/hammer/seed1` (building and mending; on seed 19 only building came out right), made by `LoopTools.GridHammerStills`.

### Weak points of step 3

- The menu was not tried with real keys or a pointer (it is drawn with IMGUI, which a batch run does not draw).
- The wheel rule with full hands is not run by a check.
- The extras' aim was checked only for "on the ground and within reach", not for "where he looks": the check's camera turn may not work on the pad. Not tried indoors on a hull floor.
- No rows for bench, box, hearth or the sawing place in pieces.csv yet, and no owner adds itself in the trunk: the hook has only run with the check's stand-ins.
- A held extra shows no near marks; its ghost is a plain box.
- Paying from near takes any free stick, also one laid for a fire that is not yet fixed in a lay.
- By count, a land thing that gives several at once is not paid with. By weight the last thing may overshoot, and the rest is lost.
- The health line and mending are for walls and stairs only.
- The by-hand BENCH row still shows while a bench owner is in the list: hiding it needs a line in home's `Loop/LoopInventory.cs`.
- Hold B is a stand-in for hold Q: Q needs one claim in home's `Loop/LoopInventory.cs`.

## Step 4: columns of 1 m and 2 m (99fce2830, de848f9ef)

Behind `grid.frame`. `Loop/Grid/GridColumns.cs`; rows `column_2` and `column_4` of pieces.csv (a row's number is its length in half metres).

- A column stands on the ground of any square of a build, flat or not, also where the ground lies under the build's level. Until now such a square took nothing.
- Its foot reads the earth under the snow, at the lowest point under the foot. Its top is on the highest whole level its length reaches from there; the rest (under 1 m) sinks into the earth.
- Its top holds a floor, a wall piece or a stair. Walls do not join it and it stops no wind. In every other rule it is a wall piece: held, health, take-down by health, mending, and a wall to the machines (a stand-in until the plan's step 12).
- It costs 1 log (1 m) or 2 logs (2 m), taken from what lies near him. Taken down, the logs it still holds are laid beside it.
- The save keeps its length and its sink as a new kind (4). Kinds 0 to 3 are written as before.
- With it: no ghost of a new piece while he aims at a damaged piece with the hammer.

### Weak points of step 4

- **Level 0 is still the snow's top, the column reads the earth.** On flat ground under more than about 0.1 m of snow the 1 m column is "too short" and only the 2 m column fits. The plan says level 0 should come from the earth; that changes where step 1's walls stand, so it is not done here. A question for the Lead.
- A column goes on the ground only: not on a piece, a column or a floor. No 3 m or 4 m column, no half metres.
- A square with a tree trunk or a wreck piece in it is not refused.
- Setting it with the mouse, the ghost, and paying with a real log were not run by a check: the check sets it by the builder's own call. The take-down's log was checked; a log that was paid and comes back was not.
- A wall beside a column does not join it: there is a gap of look, not of rule.
- Broken, its stump lies at the level under its top metre, which may be in the air on a slope.

## A key change he must feel: hold Q (c4722c929)

With home's yes of 31 Dec, two lines in home's `Loop/LoopInventory.cs`, behind `grid.frame`. Coder 5 reviews it before the joint.

| Q | Hammer away, or the switch off | Hammer in the hand, switch on |
|---|---|---|
| Tap | One thing down, or on the fire: as today | As today |
| Hold 0.25 s | Nothing yet | **The hammer's menu of pieces opens; no armful goes down** |
| Hold 0.5 s | The whole armful down: as today | The menu is already up |

- The menu key was B as a stand-in. B still takes the next piece.
- What is new for his hand: with the hammer out, a hold of Q between 0.25 s and 0.5 s used to end as a tap. Now it opens the menu. With the hammer out he cannot drop the whole armful with Q.
- The by-hand BENCH row of the pack is hidden while a piece with the id `bench` is in the hammer's list. No such piece is in the game yet, so the row shows as today.

Weak points: the id `bench` is my guess of what the bench's owner will name it (`GridBuild.BenchId`). The check proves the claim and the hidden row by the builder's own calls, not by a held key.

## Stand-in cost rows (58e24ef1f) and a cost by material (7f358705a to e8ba8e05a)

`pieces.csv`, a new kind and family `camp`: bench 30 kg logs + 5 kg metal, sawing place 40 kg logs + 10 kg metal, hearth 40 kg of rock by material (as `LoopHearth` today), standing on `fire`. Health and steps in these rows are my stand-ins and nothing reads them yet.

- The storage box: 12 kg of planks, by weight. 12 is my stand-in; the Lead's word of 31 Dec is only that the first box costs planks.
- **A cost by material.** A cost word that is a row of `materials.csv` and no thing (rock, plank) means anything of that material pays, by weight: the pack's things of that material first, then home's `Loop/HaulStock.cs` for what lies near (only called, not changed). Checked: the pack side. NOT checked: taking from near through `HaulStock`, and whether it counts rocks on the sledge.
- The same slip may sit in the older pay by one thing's weight: a cobble in the pack has no object of its own, and that take stops when it gets none. Not touched here.
- "Metal" by weight counts the thing `metal` (20 kg each) only, not scrap. 5 kg of metal therefore takes one whole 20 kg piece.

## The two tiers as rows (ed7d0d459)

The director with home, 31 Dec: stick pieces are weak and let wind through; plank pieces are sawn, paid by weight, strong and wind-tight. In `pieces.csv` a tier is the word in the new `tier` column (`stick`, `plank`, `none`), with `wind_share` beside it. No code knows a tier.

| Stand-in (mine) | Stick | Plank |
|---|---|---|
| Wall, stair: health | 60 | 180 |
| Floor: health | 40 | 120 |
| Wall, stair: cost | 3 sticks | 8 kg of planks |
| Floor: cost | 2 sticks | 6 kg of planks |
| Wind share | 0.5 | 1 |
| Reach (`frame_reach.csv`): floor, beam, column | 1, 4 m, 8 m (decided 30 Dec) | 2, 6 m, 12 m |

- **Nothing reads these yet.** The game does not read `wind_share`, `tier`, the plank rows or the plank reach row. Today's stick wall still stops the wind whole in play. Letting wind through a stick wall changes what he has played, so it goes behind `grid.frame` when it is built.
- No piece of the hammer builds a plank row yet, and "plank" is not a thing of the pack (`things.csv` has no row): paying in planks needs the sawing place's output first.

## Before the shared part: metal, held Q, real input, stills (31 Dec, on 5dda2af7e)

**Pay by material (0bd387fae).** A row in pieces.csv now says in its own column `by_material` which of its cost words mean the MATERIAL
(rock, wood, metal, plank) and not a thing of that name: bench and sawing place `metal`, hearth `rock`, the plank pieces and the storage box
`plank`. Everything of that material counts, smallest pieces first, so 5 kg of metal takes five scraps and leaves a 20 kg piece alone.
If only a big piece is there it goes and the rest is laid back as loose weight at his feet (home's `HaulStock.Put`); where the ground gives
no height (the far test pad) the rest comes back as the smallest things into the pack. The older `TakeKg` was mended the same way: it no
longer stops after one cobble. Changed outside my folders, to be named: `things.csv` rows `scrap` and `metal` now have material `metal`
(`machine_scrap` left as it was); `pieces.csv` was rewritten by a csv tool, so many of its lines show as changed though only the new column is new.

**Held Q (702c391b6, a follow-up on c4722c929).** With the hammer in his hand a held Q is the hammer's from the moment it is pressed:
the pack's own hold does not count at all (`LoopInventory.QHoldOff`, one more line in home's file), so it no longer hangs on which of two
timers is first. A tap is as today. With the hammer away, or with grid.frame off, nothing changes.

**Real input, in the builder's check (block "R:"), through the gate's mouse and keys:**
- a column set by the left mouse with its ghost showing, paid with two logs lying near;
- Q held with the hammer in the hand: the menu comes up and the armful stays (held 3.3 game seconds against 0.9 real seconds, so the armful's own timer was long over);
- Q held with the hammer away: the armful goes down as today, no menu;
- 8 kg of rock paid from a 10 kg rock lying near;
- 8 kg of rock paid off a 12 kg rock on a sledge, with hauling by weight turned on for that line.

Batch mode has no window, so the check sets two gate-only flags (`GridBuild.GateLocked`, `CursorGate.Driven`) to have the mouse and keys read as with a locked cursor.

**A question for home: the sledge.** Home's `HaulStock` counts a sledge's load only while hauling by weight (`haul.by_weight`,
`HaulRules.byWeight`) is on, and the note in `HaulRules.cs` says that is off in the play world. `haul.one_weight` does not change it.
So in play today nothing on a sledge is counted for pay. Should `HaulStock` count a sledge's load without hauling by weight, or does pay
off a sledge wait until that rule is on in play?

**Stills of columns on a slope** (outside git: `office-stills/build-1/columns/seed1` and `seed19`, four each, notes in `stills.txt`;
tool `LoopTools.GridColumnStills`). Seed 1: the ground falls 1.17 m over 4 m; four 2 m columns go down the slope with their tops level and
four floors on them; the two squares furthest down are refused with "the earth lies 1.4 m under the build's level here: a column of 2 m is
too short". The best ones: `step4_columns_1_side.png` and `step4_columns_4_ghost.png` (his view, the green ghost on the next square).
On seed 19 the view from below is hidden by boulders.

**Weak points.** The far test pad has no ground height, so "the rest laid loose at his feet" is proven only by the pad's other path (into
the pack); the loose path gave the right weights once (15 kg at his feet), but with the pad's not-a-number errors in the log, so it is not proven clean: it wants a look in the seeded world. A rest smaller than the smallest thing is
lost only on that pack path. If game time runs faster than real time the menu opens later counted in game seconds; it can no longer drop the armful.

## No piece in a rock or trunk, the sledge always pays, a log laid at its weight (31 Dec, on 8e9b3cc8d)

All behind `grid.frame`. Full check on 5eff2c7ea: every step green (fresh checkout, switches, sheet rows, compile, seed 1 start,
grid-frame, the three save checks, the new seeded-world step), tests 222 run, 220 passed. The 2 red ones are
`OneWeightTests.OnlyMeasuredThingsHaveAVolumeAndEachNamesAMaterialWithADensity` and
`ThingTableTests.MaterialAndVolumeAreSetOnlyForTheMeasuredPieces` in `GE.Survival.Items.Tests`: scrap and metal have a material
without a volume since 0bd387fae. Known; the Office Coder mends them on the joint branch, not here.

**No piece inside a rock or through a trunk** (`Loop/Grid/GridRocks.cs`, 5b3808474). A wall piece, stair, column, floor, box or slab
whose box overlaps a boulder, an edge rock or a standing trunk is refused; the ghost is red and says "a rock stands there: no piece
goes into it" or "a tree stands there: no piece goes through it". Nothing of the land is removed. The box is asked smaller by
`grid.rock_allow_m` (0.15 m, a stand-in row he tunes), so a piece that only touches a rock at its edge still goes. A load sets pieces
without asking, so what stands in an old save stays.
- Seed 19, at the place of the column stills: beside a boulder 7 m wide 40 of a slab's 49 squares are refused and 8 right beside them
  go; a column is refused there too; with the switch off nothing is asked. In his view, crosshair on a square at the rock's edge: refused.
- The answer on the old seed 19 column stills: four of their six squares, (1,0), (2,0), (1,1), (2,1), were INSIDE that boulder. They are refused now.
- Seed 1, a standing trunk 0.78 m thick: its square is refused for a wall piece and for a column, all 4 squares beside it go, switch off asks nothing.
- Stills, outside git: `office-stills/build-1/rocks/seed19/` (`rock_1_red_ghost.png`: the red ghost is small, at the boulder's foot; `rock_2_side.png`; `stills.txt`).

**A sledge's load near him always pays** (`Loop/Grid/BuildPay.cs`, 9ffe986f5; Lead's pick, home agreed). HaulStock counts a sledge's
load only with `haul.by_weight` on, which is off in the play world. With that rule off the builder counts and takes the load itself,
each piece at what it weighs as a thing. Seed 1, `haul.one_weight` on, `haul.by_weight` off: a 30.48 kg split log on the sledge,
18.29 kg paid, the log leaves the sledge, and the rest lies at his feet on real ground as a log of 12.19 kg, 0.08 m over the ground.

**A log laid by `HaulStock.Put` weighs what was asked** (`Loop/HaulStock.cs`, `Make`, 5eff2c7ea; home's yes, mail 20261231-095754).
With `haul.one_weight` on, Make sized a log by its plain weight and the maker then gave it the drawn weight: 12.19 kg owed back lay
there as a trunk of 48.77 kg. Make now sizes the log by the factor of the kind it ends up as. Checked: 6, 20 and 60 kg, switch on and
off, wood sizes 1 and 2, each weighs what was asked, each setting makes both a log and a trunk. Off, the numbers are as before.

**The weight that is not a number** (Lead's question): only the far pad. In the seeded world with `haul.one_weight` on, the land's
wood, made wood, a stick through the pack and out, held Q, save and load, all read clean. A stick laid where the pad gives no height
gave the error lines by itself.

**Weak points.** The red ghost in the still is small. The trunk line ran on one tree of seed 1 only. Only bulk material on a sledge
(log, rock, plank) is counted with the weight rule off, not counted items such as sticks. Axe-felled and branch-broken wood was not
driven in the weight run. Nothing here was tried by hand in a window.

## Not yet seen by him

| Step | How he turns it on | What to try | What he would see |
|---|---|---|---|
| 1 | `grid.frame,1` in `my-switches.csv` | In the Playground lay a slab on a gentle slope and set walls up and down the slope. Then do the same with the switch off | On: all wall tops in one line, pieces uphill sunk in the snow, squares downhill refused with the column words. Off: tops step with the ground, as today |
| 2 | The same switch | In the Playground: build, F5, smash a wall and build another, F9. In the crash world (now with the builder, B picks a piece): the same, and walk far away and back | After F9 exactly what stood at F5: the new piece gone, the smashed one whole |
| 3: the hammer | The same switch. Make the hammer by hand (its recipe shows only with the switch on) and hold it from the bar | Hold it and aim at the ground by a slab; turn the wheel; hold B; set a wall with sticks lying near and few in the pack; harm a wall and hold F on it | In the hand it is build mode. The wheel walks the pieces, hold B opens the menu of all pieces by family. A green disc marks each stick on the ground the piece would take. Aimed at a wall: its health line; hold F mends it hit by hit for sticks |
| 3: pieces of other files | The same switch, and the switch of an owner that has added itself (none in the trunk yet) | Turn the wheel past the last piece | The owner's piece with a box ghost, R turns it, left mouse sets it, right mouse takes it back. Seen so far only with the check's two stand-in pieces |
| 4: columns | The same switch, the hammer in the hand, logs lying within 5 m | On a slope set a slab, turn the wheel to COLUMN 2 M, aim at squares downhill, set four, then floors on their tops | A post from the earth up to the level of the wall tops, its foot in the ground; floors across the posts, level, over the slope |
| Hold Q for the menu | The same switch, the hammer in the hand | Hold Q a quarter second; let go over a piece. Then put the hammer away and hold Q with an armful | The menu of pieces on Q; with the hammer away the armful drops as before |
| Metal by material | The same switch, the hammer in the hand, six scraps and one 20 kg metal piece in the pack, 30 kg of logs near | Set the BENCH (5 kg metal). Then with only the 20 kg piece | Five scraps go and the big piece stays. With only the big piece: it goes and 15 kg of metal lies at his feet |
| Held Q, the new rule | The same switch, the hammer in the hand, an armful of sticks | Hold Q for a long time | The menu, and the armful never goes down, however long |
| The builder in the crash world | The same switch | Start the crash world, press B | The build pieces of the grid pad, in the seeded world. Not tried by hand: other keys or the gun may clash there |
| No piece in a rock or trunk | The same switch, the hammer in the hand | Aim a wall piece, a column or a floor at a square inside a boulder, at its edge, and on a tree | Red ghost and the line "a rock stands there: no piece goes into it" (or the tree line); beside the rock the piece goes |
| The sledge pays | The same switch, a log on the sledge within 5 m, no logs in the pack | Set a column or the bench | The log leaves the sledge; if it was more than owed, the rest lies at his feet as a smaller log |

Stills: see "The Unity runs of 31 Dec". The older drawn picture `step1-one-level-drawn.png` is drawn from the rule, not from the game.

## Found on the way, and answered by home (30 Dec)

1. **The builder was in no scene with the seeded world.** Home said yes: with `grid.frame` on, `Loop/Grid/GridBuildHome.cs` adds it to Survival_Loop when the world is up. Off, nothing is added; both are checked on seeds 1 and 19. The scene's name is in that file, not in a sheet.
2. **F5 and F9 in the Playground belong to OneRig.** Home said yes to two lines; it became four (a comment, the event line, and one call each in the fixed-ground save and load). The moving world's save needed none.

## Weak points of steps 1 and 2

- Nobody has played any of it. Every check sets pieces through the build code; no check clicks.
- The builder in the crash world is proven to be there and to save. How its keys (B, R, the mouse) sit with the rest of that world was not tried.
- `pieces.csv` can carry stick and plank pieces as rows, but the count takes one material's reach for a whole build. A build mixing the two tiers is not handled.
- Level 0 reads the top of the snow, as today's pieces do. The page wants the earth; that comes with columns in step 4. Until then snowfall can change a square's foot between two pieces.
- With the switch on he can build on less of a slope than today, because downhill squares are refused until columns exist.
- A piece in the air by up to 25 cm at its low edge is allowed. That is the same number as "flat here".
- The swarm still gets its height in pieces. A sunk piece stands lower over the ground than it counts.
- Old Loop editor tools that read `Level` are only right for builds of today.
- A falling floor and a box's "being refilled" state are not saved. Counters for checks are put back after a load, the damage total of a piece is not.
- The Frame assembly is still referenced by nobody. The builder finds the switch by its name in Core's list. In the editor that works; in a built player the switch may be missing, and then he builds as today.
- A build is kept with the page of its first piece only. A build that reaches over a page edge leaves the scene whole when that one page leaves.

## Picture 9: the axe on place 1

The axe is a tool on the bar in the game today. READ:
- `things.csv`: `axe` is `carried = pack`; `rifle` and `pistol` are `carried = hands`.
- `Loop/Editor/LoopPlayF.cs:132`: a check of the play run demands "the axe on the bar".
- `CrashWatch/CrashWatchPatrol.cs:15, 213`: "a bar slot picked (the axe, the matches) puts it [the rifle] away".

So the rifle is never on the bar, and the axe is. Picture 9 shows what the game does. NOT READ: the text of the director's rule itself. If he counts the axe as a weapon too, the picture and the game both break it, and that is his word to give.

Later, the director's idea (BEAM-1, not built): a fence 3 m high that blocks the machines' sight and their way.
