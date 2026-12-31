# F: the lines each owner changes to join the arbiter

For the Lead to order. How it works: [README.md](README.md).
With `look.aim_outline` off, `FPick.Down/Held/Up` are the plain key, so the old path stays as it is.
Line numbers are those of the commit that brought this page.

Each part, in the same change:

- takes its own line(s) out of `Core/Tests/f_readers.txt`
- adds its kinds to `f_order.csv`
- adds an `FPick.Lays[...]` for each kind, so the check of every two kinds covers it
- takes out its `WillAct.Say(...F...)`; its `WillAct.Did(...)` stays
- where it hooks `LoopInventory.FClaimed`: the hook answers false while `FPick.On`, or the pack stands down for a thing that did not win

## Coder 3 (first: these two still act together)

**`CrashWatch/CrashWatchSearch.cs`**
- at its start: `FPick.Register(this, to => { var s = InAim(); if (s != null) to.Add(new FPick.Offer { Kind = "search place", What = s, Root = Shown(s) }); });`
- 260: `var best = FPick.On ? FPick.Wins(this) ? FPick.What as Spot : null : InAim(); bool hold = FPick.Held(this);`
- 263 out

**`CrashWatch/CrashWatchPatrol.cs`**
- `SayF` becomes the offers: the rifle, the case and the sleeper's box, each one that is in reach, not the first only
- 736 out
- 738: `if (FPick.Down(this))`, then with `FPick.On` act by `FPick.What`: `rifleLie` takes the rifle, a `Case` takes that case

**`CrashWatch/CrashWatchMags.cs`**
- 203: `FPick.Down(this)` and `FPick.Held(this)` for the key
- the case and the box: with `FPick.On` from `FPick.What`, not `CaseInReach()` and `BoxInReach()`

**`CrashWatch/CraftSlice.cs`**
- offers: `Token(i)` with the ends that `SayAimed` gives; while the list is open only the list, with `Rule = FPick.Rule.Always`
- 331, 334, 346, 348, 349, 351: `Down`, `Held` and `Up` for the key
- the piece it takes: with `FPick.On` the one whose token is `FPick.What`

## Coder 4

**`Camp/FrozenDead.cs`** 123: `hold = FPick.Held(this)`; `best` from `FPick.What` with `FPick.On`; 127 out; offers: the bodies in reach.

**`Camp/WorldBoxes.cs`** 83, 84: `FPick.Held(this)`; `aimed` from `FPick.What` with `FPick.On`; `BoxParts.OwnsF` is asked only with it off; 85 out; offers: the closed boxes in reach.

**`Camp/Expedition.cs`** 441, 442: the same for `boxT`; 444 out. Its `FClaimed` hook (440) answers false while `FPick.On`.

## Coder 6

**`Loop/FTake.cs`**
- `Pressed(owner)`: `if (FPick.On) return FPick.Down(owner);` first
- `Mine(owner)`: `if (FPick.On) return FPick.Wins(owner);` first
- `Spent()` and the `FClaimed` hook answer false while `FPick.On`

**`Loop/LoopBushes.cs`** 193: `Tell` becomes the offer; the bush it picks is `FPick.What` with `FPick.On`.

**`Loop/LoopHotStone.cs`** 161: the same. The pack offers the same stone as `stone`: its row `hot stone` stands above `stone` in `f_order.csv`, and the tie is its own.

**`Loop/LoopEmbers.cs`** 126 becomes the offer (`pitAimed` with its ends); 135: `FPick.Held(this)`; the `FClaimed` hook answers false while `FPick.On`.

## The office

**`Loop/Grid/GridHammer.cs`**
- 80: `FPick.Held(this)` for `kb.fKey.isPressed`
- offers, only with the hammer in his hand: the built piece that `MendTick` would mend, kind `built piece`, with its transform as `Root`
- its `FClaimed` hook answers false while `FPick.On`; the one for Q stays

## Enemy Coder (last)

**`Swarm/SwarmSleeper.cs`** 103, 358, 370: `FPick.Held(this)`; offer: kind `core`, `What = this`, `Root = core`; `OwnsF` answers false while `FPick.On`.
This one goes after all the others: a part that still reads the key stands down for the core only through `FKey.CoreOwns`.

## Then

When the second block of `f_readers.txt` is empty, the lines in `FPick.Pick` that let such parts go first come out, and so does `WillAct.Say` for F.

## Moved by the office (31 Dec, branch office/look-at-1 on joint-16 c849ae836)

Written and committed, NOT compiled and NOT run yet (the office's Unity turn waits). All behind `look.aim_outline`; with it off every part reads the plain key through `FPick.Down/Held/Up`, which is the old key.

| commit | parts | kind in f_order.csv | laid for the pair check |
|---|---|---|---|
| f640c43b4 | Camp/FrozenDead.cs | frozen soldier | yes |
| 7e11a066e | CrashWatchSearch, CrashWatchPatrol, CrashWatchMags | search place, rifle, ammo case, sleeper's box | yes |
| b098cab65 | Loop/Processes.cs (not in the list above: it came with joint-15 and read F by itself) | station | yes; no outline yet, it has no shape |
| c154e6bb5 | Loop/FTake.cs, LoopBushes, LoopHotStone, LoopEmbers | bush, hot stone (above stone), embers | bush and hot stone yes; embers by its own press |
| d0f32198d | Camp/WorldBoxes.cs, Camp/Expedition.cs, Loop/Grid/GridHammer.cs | buried box, mend | the world's box yes; mending by its own press |

Still to move: CrashWatch/CraftSlice.cs (after office/window-rows-1), Swarm/SwarmSleeper.cs, then the go-first lines in FPick.Pick.

**Who calls FTake:** only LoopBushes and LoopHotStone (Join, Mine, Pressed). LoopEmbers never did: it read the key by itself. Moving FTake alone could not move the two: each drew its outline through WillAct.Say, and the arbiter lets a part that still says so go first, so the go-first lines could never come out. So both now offer their thing themselves, and FTake only passes the press on.

**Embers and mending: their rows, and a press of their own.** Both have a row in f_order.csv now, at the top: `mend`, then `embers`, above `hot stone` and `stone`. This is TODAY'S order, not "embers next to the other fire acts": in today's code the tin with embers in reach and the hammer on a damaged piece each take F before the pack picks anything up (their FClaimed hooks), and the hot stone and the bush stand down for the embers. The two never meet: one needs the tin in the hand, the other the hammer. The row only settles an exact tie; which thing wins is first the crosshair, as for every kind.
Neither can be laid at once for the pair check (a live pit takes seconds of fire; the check empties the hands before each press). Each part says so in `FPick.OwnPress`, the pair check lists them and does not ask them to be laid, and each has a press of the real key where its setup already stands:
- embers: the forest check (Hud/Editor/HudForest.cs, step 2): after the gate's own fill, a second empty tin, the pit must be the arbiter's pick, F really held fills it.
- mending: the frame build check (Loop/Editor/GridFramePlayTools.cs, H2): the damaged piece must be the arbiter's pick, F really held mends it. The piece is under the crosshair by the gate's aim (GateAim), not by a turned camera.
Both lines only run when that check is started with `look.aim_outline,1`.

**The check's switch file must turn the parts on**, or their row has nothing to lay and the line "every kind in f_order.csv can be laid" is red: `gear.storage_box`, `craft.slice`, `make.processes`, `item.berry_bush`, `item.hot_stone`, `fire.hot_stones`, `box.loot`, `item.embers_tin`, `grid.frame`. This is the check's rule, not the game's: in play a row whose part is off does nothing.

**The laid box of the check** is added to the box store under a number from 990000 and taken out of its list again; its number stays in the store's "hump laid" and "opened" notes of that check world. Do not save a world the pair check ran in.

**A core that owns F:** the box he aims at (the world's and the first one) still says the core's word with the switch on. While a core owns F the arbiter gives nobody the press, so the box is found the old way for that word only.

## The sign follows the arbiter (31 Dec, after home's red hot stone line)

Home's hot stone check read "too strong for bare hands" under a small fire: a thick tree stood behind the stone, inside the hands' flat cone (LoopRig.InReach looks at no pitch), and the HUD drew the tree's line before the fire's and the stone's signs.
With look.aim_outline on: when the arbiter has a thing for F, the tree's line gives way (Hud/World/WorldHud.cs), so key, outline and words name the same thing. Off: as today. The tree's cone is not touched.
The pair check has one line for it: a stone he looks at, a thick tree forced into his hands, the sign must stay the stone's.
Not done: the words still come from the HUD's own chain, not from the arbiter's offer. Where the HUD's order and f_order.csv differ for two F things, the words can still name the other one; the pair check does not read the sign for every pair.

The pair check now also reads the words: first each kind lying alone (what its sign reads when the arbiter has it), then for every pair whether the sign is the picked thing's. Every mismatch is printed by name ("WORDS MISMATCH"), as a note and not a red line; one the player can really meet is mended on its own.
NEXT STEP AFTER JOINT-16: the full rule. Each offer carries its words, and the HUD shows the winner's; then the HUD's own chain of F signs goes.

## The rows' ids (31 Dec, first run)

A sheet id takes small letters, digits and `_` only, so the first run refused f_order.csv and with it every F. The six ids with a space are now `hot_stone`, `frozen_soldier`, `search_place`, `ammo_case`, `sleepers_box`, `buried_box`, in the sheet and in the parts that offer them; where this page says them with a space it means these rows. No test reads f_order.csv, so the tests were green on the refused sheet: only a run in play shows it.
