# F: one arbiter

One part of the game decides whose F it is: `Core/FPick.cs`.
The outline, the word on the screen and the press all come from its one pick.
It runs only with `look.aim_outline` on. Off, F works as before.

## The rule

1. At the end of each frame every part says what F could do for it now.
2. The thing the crosshair is on wins. If it is on several, the nearest one wins.
3. If it is on none, the thing nearest to the crosshair's line wins.
4. A tie goes to the upper line in `StreamingAssets/Tables/f_order.csv`.
5. The winner gets the outline. The next press of F is its owner's alone, until the key comes up.
6. While the key is down only the thing he pressed on can win. If its part stops offering it, nobody acts.
7. The outlined thing keeps the outline until another is 3 cm nearer to the line. This stops the outline from jumping between two.

Two kinds of offer stand outside the crosshair rule:

- `Rule.Always`: before everything, wherever he looks. For a ghost he is placing or a list that is open.
- `Rule.Last`: only when nothing else is offered. For the rope in his hand.

## How a new thing takes F

One row in `f_order.csv` with its kind, and three lines in the part:

```csharp
// 1. once, when the part starts
FPick.Register(this, to => { if (InReach(out var well)) to.Add(new FPick.Offer { Kind = "well", What = well, Root = well.transform }); });

// 2. the word, where the part writes it
if (FPick.Wins(this)) Say("F: draw water");

// 3. the press
if (FPick.Down(this)) { WillAct.Did(WillAct.Key.F, this, FPick.What); Draw((Well)FPick.What); }
```

- For a hold, use `FPick.Held(this)` for as long as F is down and `FPick.Up(this)` when it comes up.
- Offer everything in reach, not only the best one. The arbiter chooses.
- Offer a thing that F would refuse too: he should see what refuses him.
- Act on `FPick.What`, never on a thing the part finds again by itself.
- A piece of wood has no mesh of its own: give its ends `A`, `B` and its radius `R` in place of `Root`.

One more line brings it into the check, so that it is pressed beside every other kind:

```csharp
FPick.Lays["well"] = at => new FPick.Laid { What = ..., LookAt = ..., State = ..., Away = ... };
```

`State` is any word that changes when F has acted on the thing.

## Never

- Never read F yourself: no `kb.fKey`, `Key.F` or `KeyCode.F`. A test goes red (`FReadersTests`).
- Never add your new file to `Core/Tests/f_readers.txt`. It lists old code that waits for its move, and scenes outside the game.
- Never call `WillAct.Say` for F. That is only for the parts that wait.
- Never use a number or a struct for `What`, and do not make a new object for it each frame.
- Never hook `LoopInventory.FClaimed` in new code.

## What holds it

| Check | What it catches |
|---|---|
| `FReadersTests` (Core tests, no scene) | any file that reads F and is not on the list, or reads it on more lines than the list says |
| `CwProbeLookPairs` (in `-cwLook`) | every two kinds side by side: one press must change one thing, the outlined one |
| `FPick.Bypassed` | a part that acted on F without having won |

## Who is on it

On it now: wood, heavy logs, stones, bundles, the sledge, the bench, the storage box.

Waiting for their owners: see the second block of `Core/Tests/f_readers.txt`.
Until a part is moved it cannot stand down, so what it says goes first. Two waiting parts side by side can still both act.

## Where it stands (31 Dec)

This page is the design, and the arbiter, the guard and the check are built to it. The switch is off. What is left is to move the parts that wait: [MOVES.md](MOVES.md).

Two faults are open, both of parts that wait. The check stays red on them until those parts move:

1. A place to search beside an ammo case, F held: `CrashWatchSearch` and `CrashWatchPatrol` both act.
2. Metal beside an ammo case, F tapped: `CraftSlice` and `CrashWatchPatrol` both act.

To move a part:

1. Change its lines as MOVES.md says, and take it out of `f_readers.txt`.
2. Run the Core and Loop tests.
3. Run the check with the switch on: `-batchmode -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw31 -cw38 -cwLook -cwSeed 1 -mySwitches <file>`, the file with `look.aim_outline,1`, `gear.storage_box,1` and `craft.slice,1`. Its last line is `RESULT look at seed 1: PASS` when nothing is open.
4. Run it once more with `look.aim_outline,0`: PASS.
