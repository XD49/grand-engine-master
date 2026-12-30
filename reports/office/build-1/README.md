# BUILD-1: the count, its sheets and the switch (30 Dec 2026)

Branch `office/build-1`, from `origin/survival/trunk-next` db621ca97. New files only, plus one entry in `reports/gate/SWITCHES.md`. Nothing in Loop/Grid, Swarm or any owned folder is touched.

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

## On paper: the lines to change

Line numbers are those of `origin/survival/trunk-next` db621ca97. Under `Assets/_Survival/`.

### Step 1: one level per build, pieces as rows, height in 0.5 m steps

Way: under the switch a level is a count of 0.5 m steps. Today's pieces are all 2 steps high. So every "the piece above / below" becomes plus or minus `Up`, where `Up` is 2 with the switch on and 1 with it off. OFF then runs the very same numbers as today.

| File (owner) | Lines | Change |
|---|---|---|
| `Loop/GE.Survival.Loop.asmdef` (Loop; Lead holds) | references | add `GE.Survival.Frame` |
| `Loop/Grid/GridBuild.cs` (Loop: Grid; Lead holds, owner named after 1 Jan) | 1-7 | `using GE.Survival.Frame;` |
| | 49, 54, 59 | `wallSticks`, `wallHp`, `floorSticks`, `stairSticks` stay as the OFF values. New: `int Up`, `float StepM`, and `TableRow Row(Piece)` that gives the piece's row of `pieces.csv` |
| | 67 | `Slab` gets `Level0` and `HasLevel0`: one level per build |
| | 158-160 | `Cost`, `Need`, `NeedN`: with the switch on, cost and what pays come from the row |
| | 246 (`SetSlab`) | sets `Level0` from the highest ground under the first piece's square |
| | 281-286 (`BaseY`) | switch on: `Level0 + lv * 0.5`. Off: as it is. The three `GridWall.LevelH` here are 283, 285 and 323 |
| | 323 | "you stand there": the piece's height from its steps |
| | 359 | `w.MaxHp = wallHp` becomes the row's health; the piece gets its row id and its steps |
| | 419 | the floor gets its row id |
| | 214, 294, 299, 317, 331, 332, 420, 429, 442, 464, 475, 489, 507, 539, 557, 579, 648, 662, 681 | each `+ 1` or `- 1` on a level becomes `+ Up` or `- Up` |
| | 309, 363, 509, 648 | `lv == 0`, `lv > 0`, `lv >= 1`: unchanged in meaning (level 0 is the foot), 363 says the level in metres |
| | 367 (`PiecesHigh`, the swarm's question) | switch on: steps divided by 2, so the swarm still gets whole metres. The interface (`Core/IBreakCell.cs:49`, Core) is not changed |
| `Loop/Grid/GridWall.cs` (same owner) | 23 | new fields `Steps = 2` and `RowId`. Nothing else in step 1: `PoleH`, `ArmH`, `LevelH` (18, 57, 89, 90, 149, 159, 176) change only with the half pieces, step 6 |
| `Loop/Grid/GridFloor.cs` (same owner) | 15 | new field `RowId`; the comment on `Level` |
| `Playground/PlaygroundYard.cs` (Coder 6) | 70, 73 | uses `GridWall.LevelH`. No change in step 1; named so its owner knows before step 6 |

Not changed in step 1: the held rule (`Held`, 343-353), the floor's reach of 3 (55, 427-470), `Support` and `SagTick` (481-528). They go in step 5, to `FrameCount`.

### Step 2: the save

Today no build is saved. The only save of the play world is the debug one, F5 and F9 (`One/OneRig.cs:189-190`). `World/WorldSave.cs` belongs to the older world scene.

| File (owner) | Lines | Change |
|---|---|---|
| `Frame/FrameSave.cs` (new, this branch's) | new | builds to bytes and back: origin, angle, level 0, and each piece's row id, square, level in steps, health and length. Plain C#, with its own version number and tests |
| `Loop/Grid/GridBuild.cs` (Loop: Grid) | new methods; 378, 829 | `Capture()` and `Restore(bytes)`; `OnEnable` and `OnDisable` set and clear the hook below. A loaded piece has no paid list, and `Give` (234-238) already makes new sticks for such a piece |
| `One/OneSave.cs` (One; Coder 4) | 16-20 | `Rest` gets `byte[] Builds` |
| | new, 2 lines | `public static Func<byte[]> BuildsOut; public static Action<byte[]> BuildsIn;` One cannot see Loop, so Loop hangs itself in here |
| | 14, 39, 56 and 79, 83, 94 | version 1 becomes 2 in both savers; version 1 files still load, with no builds |
| | after 86, after 98 (and the same two places in `Write`, `Read`, 36-73) | write, and read when version 2, the length and the bytes |
| `One/OneRig.cs` (One; Coder 4) | 199-200 | `SaveDebug`: `r.Builds = OneSave.BuildsOut?.Invoke()` |
| | after 236, in `LoadDebug` | `OneSave.BuildsIn?.Invoke(r.Builds)` |

**Questions for home**

1. Is the F5 and F9 debug save the save that step 2 means? If a real save is planned, where?
2. Who owns `Loop/GE.Survival.Loop.asmdef`? It must name the new `Frame` assembly.
3. May a new folder `Frame` stand beside the others, and who owns it? OWNERS.md does not list it.
4. Who adds `log` to `things.csv`: the office Coder, as Items' owner?

## Picture 9: the axe on place 1

The axe is a tool on the bar in the game today. READ:
- `things.csv`: `axe` is `carried = pack`; `rifle` and `pistol` are `carried = hands`.
- `Loop/Editor/LoopPlayF.cs:132`: a check of the play run demands "the axe on the bar".
- `CrashWatch/CrashWatchPatrol.cs:15, 213`: "a bar slot picked (the axe, the matches) puts it [the rifle] away".

So the rifle is never on the bar, and the axe is. Picture 9 shows what the game does. NOT READ: the text of the director's rule itself. If he counts the axe as a weapon too, the picture and the game both break it, and that is his word to give.
