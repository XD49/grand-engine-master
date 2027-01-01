# WORN-BY-HAND-1: hand-in note for joint-17 (Coder 5, 1 January 2027)

Branch `survival/joint-17-coder5` (before: `survival/worn-by-hand-17`), on joint-16 276ea3144. Switch `gear.worn_by_hand`, OFF. Turn it on with `play.one_window`.

## Weak points first

1. OFF being the same as joint-16 in every pixel is not compared. The Unity check with it off looks at what the game does (five lines), not at the pictures. The shift click on the rifle that did nothing in the first run was the check's fault, not the game's: about once in 100 clicks it aimed over the top of the screen, because it asked for the screen's height outside the game's own frame. It now asks inside; 300 of 300 clicks worked.
2. Things on the ground are not kept by a save, as today. A dropped rifle lies at the hull again after a load; a dropped coat is lost.
3. With the rifle in the pack, the weapon keys answer "no weapon" (`Loop/LoopModes.cs`, not changed).
4. The `about` and `said` words of `recipes.csv` for snowshoes and heater still say "worn at once". No window shows them today.
5. Co-op: each player's pack has its own worn things. But the devices themselves (head light, heater, snowshoes, clothes, rifle) are still one of each in the code, and the makers' shared calls (`Core/WearRule.cs`) ask the one player this machine plays.

## What it does when ON

Coat, warm clothes, head light, snowshoes, heater and rifle go into the pack when found or made. A right click or a shift click in the pack window wears a thing or takes it off; a drag onto its place works too. The bench takes a coat from the pack, never off his back. Death drops worn things. Worn things weigh nothing (`gear.worn_weighs`).

## The office's files: every changed hunk

Line numbers are of this branch. With the switch off `bag.Worn` is null and `WearClick` is null, so each goes the old way.

| file | line | why |
|---|---|---|
| `Inventory/View/OneWindowView.cs` | 31 | `WearClick`, a question the caller may answer: can this place's thing be worn |
| | 47 | the help line that names shift click for wearing |
| | 152 | shift click on such a thing does what right click does |
| | 297 | which of the two help lines shows |
| `Hud/World/WorldHud.cs` | 185 | a worn thing lies in its place, so the old "worn by flag" picture is not drawn beside it |
| | 186 | the charge bar of a head light that lies in its place |
| | 197 | gives the window `WearClick` from this player's own pack |
| | 204 | the line "warmth from gear" is read from his worn things |
| `Hud/World/WindowMake.cs` | 24 | a coat in the pack is a part of the cheaper clothes, and is used up |
| | 85 | "made already" when he has one, worn or in the pack |
| | 103 | head light and clothes go into the pack; no room: all is handed back |

## CrashWatchPatrol

No line of `CrashWatchPatrol.cs` changed. The rifle's part is the new file `CrashWatchWornRifle.cs`, with two added calls in `CrashWatchMags.cs` (`TakeRifle`, `HoldFTick`).

## Hot stones

A hot stone dropped from the window keeps its name (`HotThing.ToString`). Its test passed in Unity on 1 Jan (all 184 tests of Loop).

## What my check showed

**Unity, 1 Jan, seed 1, the director's rows:** `HudGate.WornByHand` with the switch on passed, `HudGate.WornAgain` (a new start that loads the first run's save: 11 lines of worn things, 0 differ) passed, `WornByHand` with the switch off passed, the storage box check passed.

Offline compile: 96 assemblies, 0 errors. Worn gear: 19 tests, all pass. The 8 red tests are the same old ones.
