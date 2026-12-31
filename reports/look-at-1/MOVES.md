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
