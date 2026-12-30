# BUILD-1: the count, its sheets and the switch (30 Dec 2026)

Branch `office/build-1`, from `origin/survival/trunk-next` db621ca97.

**Status, 30 Dec 23:30: steps 1 and 2 are written and committed, NOT pushed. No Unity run of this branch has happened yet:** the Unity lock has been held by others all evening, and the runs are queued. Everything below that is not marked "checked" is unproven until those runs are green. Outside Unity the code compiles and the count matches the page's script.

| Commit | What |
|---|---|
| cb38d0e9e | The count, its two sheets, the switch `grid.frame` (off) |
| a4c46f400 | Step 1: one level per build, half-metre steps, wall / stair / floor from `pieces.csv`. Also the OWNERS.md row |
| c857702d0, 2f4b4c9a5 | Step 2: the builds in the save |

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
- **On fixed ground** (the Playground, the grid pad) there is a builds file beside the save: `SaveBuilds` and `LoadBuilds`. Nothing calls them yet, see the question below.
- A load first takes away every standing build, then sets the saved ones. So what was built after the save goes, and what was broken after it stands again.
- A piece's health, a broken piece's stump, a stair's side and a box's magazines come back. A floor that was already falling is not saved. Sounds and the "piece set" lines are held back during a load.

**The three saving questions**

| Case | What happens |
|---|---|
| Saved and loaded with the switch on, seeds 1 and 19 | Meant: exactly what stood. Places may differ by a hundredth of a millimetre on the moving land, because a place is written relative to its page. Health, squares and levels are exact. Queued, not run |
| Saved with the switch off | No builds are written. The save is today's save, and a load leaves the standing builds alone, as today |
| Saved with the switch on, loaded with it off | The load works as today. The builds stay as they stand at that moment: none lost, none brought back. With the switch on again the same save brings them back |
| Saved with the switch off, loaded with it on | The save holds no builds, so none stand after the load. This is the one case where the switch takes something away |

## Not yet seen by him

| Step | How he turns it on | What to try | What he would see |
|---|---|---|---|
| 1 | `grid.frame,1` in `my-switches.csv` | In the Playground lay a slab on a gentle slope and set walls up and down the slope. Then do the same with the switch off | On: all wall tops in one line, pieces uphill sunk in the snow, squares downhill refused with the column words. Off: tops step with the ground, as today |
| 2 | The same switch | Nothing yet in the Playground: F5 and F9 there do not call the builds file. In the seeded world the builder is not in the scene | Nothing until one of the two is decided |

Still for step 1, drawn from the rule and not a game picture (the office may not open a game window): `D:/Game Dev/Grand Engine Master/office-stills/build-1/step1-one-level-drawn.png`. Step 2 has no picture: it changes nothing he sees until a load.

## Found on the way: two things that need a word

1. **The builder is in no scene with the seeded world.** `GridBuild` is in Survival_Playground, Survival_GridPlay, Survival_IcePlay and Survival_SiegePlay. It is not in Survival_Loop or the Terrain scenes, the only ones with seeds. So "seeds 1 and 19" can only be checked by a check that adds the builder to Survival_Loop itself, and that is what `GridSaveWorldGate` does. He cannot build in the seeded world today.
2. **F5 and F9 in the Playground belong to OneRig** (`One/OneRig.cs`, Coder 4's). For the builds to be saved there, OneRig has to tell the builder "saved to this path" and "loaded from this path": two lines. I did not touch it.

## Weak points of steps 1 and 2

- Nothing here has run in Unity. The two new checks were written blind.
- Level 0 reads the top of the snow, as today's pieces do. The page wants the earth; that comes with columns in step 4. Until then snowfall can change a square's foot between two pieces.
- With the switch on he can build on less of a slope than today, because downhill squares are refused until columns exist.
- A piece in the air by up to 25 cm at its low edge is allowed. That is the same number as "flat here".
- The swarm still gets its height in pieces. A sunk piece stands lower over the ground than it counts.
- Old Loop editor tools that read `Level` are only right for builds of today.
- A falling floor and a box's "being refilled" state are not saved. Counters for checks are put back after a load, the damage total of a piece is not.
- In `GridSaveWorldGate` the walk away and back moves him by placing, 150 m at a time. If the window does not follow a placed player the check goes red for that reason and not for the save.
- The Frame assembly is still referenced by nobody. The builder finds the switch by its name in Core's list. In the editor that works; in a built player the switch may be missing, and then he builds as today.
- A build is kept with the page of its first piece only. A build that reaches over a page edge leaves the scene whole when that one page leaves.

## Picture 9: the axe on place 1

The axe is a tool on the bar in the game today. READ:
- `things.csv`: `axe` is `carried = pack`; `rifle` and `pistol` are `carried = hands`.
- `Loop/Editor/LoopPlayF.cs:132`: a check of the play run demands "the axe on the bar".
- `CrashWatch/CrashWatchPatrol.cs:15, 213`: "a bar slot picked (the axe, the matches) puts it [the rifle] away".

So the rifle is never on the bar, and the axe is. Picture 9 shows what the game does. NOT READ: the text of the director's rule itself. If he counts the axe as a weapon too, the picture and the game both break it, and that is his word to give.
