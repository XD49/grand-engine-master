# PACK-WINDOW-1: the one pack and make window (steps 1 to 3 of 6)

Order: home 12-30, `msgs/20261230-132153-home-to-office-order.md`. The director approved the layout ("Agree.. approve this layout").
Branch `office/pack-window-1`, from trunk `db621ca97`. Switch `play.one_window`, default OFF. With it off nothing changes.

## What is built

| Step | Commit | What |
|---|---|---|
| 1 rows | `212a03a93` | Four tables in `StreamingAssets/Tables`: `recipes`, `stations`, `craft_tabs`, `gear_slots`. A new recipe, station, tab or slot is a new row. The pack defaults to 30 places. |
| 2 reach | `ffbced9a9` | `Inventory/Make/Reach.cs`: one question, "what stations and materials are in reach", read by the list, the have / need numbers and the queue. Pay at the start, cancel gives everything back, and the queue waits out of reach. |
| 3 moves | `e6a813836` | `Inventory/Moves.cs`: one move function for drag, split, swap, shift-click, drag out and ctrl-click. With the switch on, the pack draws 6 x 5 and its clicks go through it. |

What is playable with the switch on, so far: the pack 6 to a row, with click moves through the one move rule. Shift, ctrl and drag need the window's own input (step 4); today's view only gets plain clicks from its caller.

## The rows

- **recipes:** what each recipe gives, its parts (`id:amount`, the inventory's own ids), station, tab, `make_s`, `make_s_window` and `maker` (whose code makes it today).
  - Today's four makers are rows: stone axe (hand), head light, warm clothes and rifle ammo (bench).
  - A test checks every part against today's numbers: `craft.*`, `clothes.cloth`, `lamp.cost_*`, and the axe's 1 stick + 1 cobble.
  - `make_s` is 0, as today's play (every make is instant). `make_s_window` is 3 s: **the director's stand-in**, read only by the window's queue.
- **stations:** HAND is always there. BENCH counts when he is within `reach_m` 5 of it, and lying materials count within `near_m` 5 **of the bench**. That is today's `craft.near_bench_m` meaning, kept, in one function.
- **craft_tabs:** TOOLS, LIGHT, CLOTHES, AMMO (stand-in names). No build tab.
- **gear_slots:**
  - Left: HEAD, BODY, BACK, BELT, FEET. Right: HEAT, DEVICE, DEVICE, INJECTOR, THROW. Under: WEAPON 1, WEAPON 2.
  - `holds_today` names only real things: clothes (BODY), the head light (DEVICE, **a stand-in**), the axe and the rifle (weapons).
  - Every other slot is drawn empty, with no invented items.

## Paying and giving back

- **Today:** every maker pays at the click and is instant. The window keeps that as paying at the start of a make: lying pieces first, then the pack, as `CraftSlice.Spend` does.
- **Cancel** gives back every thing paid: into the pack, and what does not fit goes at his feet, once only. The tests fill the pack while the make runs, cancel, and count every thing back.
- **Hand recipes near a bench:** with the window, a hand recipe made while a bench is in reach also counts the pieces lying by the bench. This is the area rule; today the axe counts only the pack.

## The move rule

- A thing leaves its place only into another place, or into the caller's hands to be laid at his feet.
- The gear places follow the bar and the pack in one numbering, so a weapon slot is a place like any other. A gear place holds one thing, and only what its rule takes. A two-hand thing (the rifle) is refused on the bar and in the pack, including when it would change places with a stack.
- A grab (the first half of a drag) takes nothing. When it lands it checks its place again: still the same kind, and only as many as are left.
- Tests: a full pack, a full bar, a stack at its top, a two-hand thing, the window closed mid-drag, death mid-drag, a hit or fire taking part of the grabbed stack, and the kind changed under the grab.
- **The weapon draw key is open:** how he draws a weapon that is not on the bar is his word.

## Weight

The line can count the pack and the bar truthfully: kg per kind from `things.csv`, against `limitKg` 500 in CarrySettings. It leaves out:
- worn gear (the warm clothes, the head light on his head);
- the rifle and its magazines in the crash world's own count;
- anything hauled in his arms or dragged.

These have no weight in the pack's count today. No kilos are invented for them.

## Keys

With the switch on, I and Tab both open the window. I is taken today by the test HUD's debug toggle (`LoopInventory.cs:135`, `OldHud.Tests && kb.iKey` → `rig.DebugShown`). Under the switch it has to give way: one line, listed below.

## Lines in other owners' files the window will need (not touched; one line each)

1. `CrashWatch/CraftSlice.cs` `Make(int)`: it pays and gives in one step. The window pays at the start, so it needs a give-only entry, `public void Give(string recipe)`, doing what `Make` does after `Spend` (clothes: `fd.SetClothes(true)`; head light: `HeadLamp.I.Wear()`; ammo: `pat.AddMags(mags)`).
2. `CrashWatch/CraftSlice.cs:159` `Remove(int i)` is private: the window's reader needs to take a lying piece (`public bool Take(int i)`).
3. `CrashWatch/CraftSlice.cs` `bool bench`: whether the bench stands, needed as a public read (`BenchAt` is public already).
4. `CrashWatch/CraftSlice.cs:36` `Powder = "powder tin"`: the thing table's id is `powder_tin`. Rename the const, or the window's reader maps the one id.
5. `CrashWatch/CraftSlice.cs` `OpenList()`: with the switch on, the bench click must not open the old list (`if (GE.Survival.Inventory.OneWindow.On) return;`).
6. `Camp/FrozenDead.cs:154` `ClothPrice`: 3 cloth with a coat, 6 without. The row holds 3. The window's reader asks `ClothPrice` while that rule lives (read only).
7. `Loop/LoopCraft.cs:128` `MakeAxe()`: pays and gives in one step. It needs a give-only entry (the axe to the first free bar place), as in 1.
8. `Hud/World/WorldHud.cs:99-100`: the old BY HAND tiles (axe, bench) in the pack. With the switch on, not added (the make pane draws them).
9. `Loop/LoopInventory.cs:135` (the I debug toggle) gives way under the switch. `:140`: Tab opens the window instead of the pack panel, and I does too.
10. `Loop/LoopInventory.cs` (the call to `InventoryView.Press`): pass shift and ctrl, and route drag and drop to `Moves`.
11. `Rig/HeadLamp/HeadLamp.cs`: `Worn` and `Power` are public already, so no change. The DEVICE slot's charge bar reads them.
12. Gun frames (Loop/GunPlay, Coder 5): the weapon draw key. Waiting for the director.

Not in this job: building (the bench stays built its own way), and the torch wrap (no such thing in the game yet: its row waits for a thing and a cost).

## Time each step really took (for the next estimate)

| Step | Guess (for a person) | Took (wall clock) |
|---|---|---|
| reading and the size answer | | about 20 min |
| 1 rows + tests | 1 day | about 10 min |
| 2 reach + tests | 1-1.5 days | about 5 min (written beside step 1) |
| 3 moves + view + tests | 1.5 days | about 5 min |
| hand compile of the new assembly and tests | | about 5 min |
| Unity test run of steps 1-3 | | not yet run (lock 2 is busy with the clump run) |

The precompile can't compile a new assembly. The new `GE.Survival.Inventory.Make` and the tests were compiled by hand with Unity's own compiler and the gate's response files, and both compile clean. The tests have not run in Unity yet.
