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
| c154e6bb5 | Loop/FTake.cs, LoopBushes, LoopHotStone, LoopEmbers | bush, hot stone (above stone); embers has no row | bush and hot stone yes; embers no |
| d0f32198d | Camp/WorldBoxes.cs, Camp/Expedition.cs, Loop/Grid/GridHammer.cs | buried box; the mending has no row | the world's box yes; mending no |

Still to move: CrashWatch/CraftSlice.cs (after office/window-rows-1), Swarm/SwarmSleeper.cs, then the go-first lines in FPick.Pick.

**Who calls FTake:** only LoopBushes and LoopHotStone (Join, Mine, Pressed). LoopEmbers never did: it read the key by itself. Moving FTake alone could not move the two: each drew its outline through WillAct.Say, and the arbiter lets a part that still says so go first, so the go-first lines could never come out. So both now offer their thing themselves, and FTake only passes the press on.

**Not in the pair check, and why:** a kind with no row in f_order.csv comes last in a tie and is not asked for by the check.
- embers: a live pit with a hot piece takes seconds of fire to form; it cannot be laid at once.
- mending: needs the hammer in the hand and a damaged piece of a frame build; the check empties the hands before each press.
Both need a press of their own in a run (not done).

**The check's switch file must turn the parts on**, or their row has nothing to lay and the line "every kind in f_order.csv can be laid" is red: `gear.storage_box`, `craft.slice`, `make.processes`, `item.berry_bush`, `item.hot_stone`, `fire.hot_stones`, `box.loot`. This is the check's rule, not the game's: in play a row whose part is off does nothing.

**The laid box of the check** is added to the box store under a number from 990000 and taken out of its list again; its number stays in the store's "hump laid" and "opened" notes of that check world. Do not save a world the pair check ran in.

**Changed for him with the switch on (not yet seen by him):** with a core that owns F, the world's box no longer says the core's word; the arbiter gives the box nothing then.
