# PACK-WINDOW-1: the one pack and make window (steps 1 to 3 of 6, and the two modes)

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
  - **Hammer** (the director, 12-30: building goes by a hammer): stick 1 + cobble 1, by hand. Its `shown` is 0, so he can't make a tool that does nothing. It turns 1 when build mode exists.
  - **Work bench**, by hand: 6 metal, as the crash bench costs today (`craft.bench_metal`). Its `shown` is 1, so he can still get a bench with the switch on until the hammer works; then it turns 0 and becomes a hammer piece. With the switch off today's list stays as it is.
  - **Torch wrap: no such thing exists today.** The torch of today (TORCH-1) is a burning stick, with nothing wrapped and no cost, so there is no row. It needs a thing and a cost first.
  - A test checks every part against today's numbers: `craft.*`, `clothes.cloth`, `lamp.cost_*`, and the axe's 1 stick + 1 cobble.
  - `make_s` is 0, as today's play (every make is instant). `make_s_window` is 3 s: **the director's stand-in**, read only by the window's queue.
- **stations:** HAND is always there. BENCH counts when he is within `reach_m` 5 of it, and lying materials count within `near_m` 5 **of the bench**. That is today's `craft.near_bench_m` meaning, kept, in one function.
- **craft_tabs:** TOOLS, LIGHT, CLOTHES, AMMO (stand-in names). No build tab.
- **gear_slots:**
  - Left: HEAD, BODY, BACK, BELT, FEET. Right: HEAT, DEVICE, DEVICE, INJECTOR, THROW. Under: WEAPON 1, WEAPON 2.
  - Plus **PISTOL** under the weapons (the director, 12-30: key 3 is the pistol, which gets a slot of its own).
  - `holds_today` names only real things: clothes (BODY), the head light (DEVICE, **a stand-in**), the axe and the rifle (weapons), the pistol.
  - `key` is the fight-mode key of a slot: weapon 1 = 1, weapon 2 = 2, pistol = 3, THROW = 4 (empty while no grenade exists), every other slot 0. Two slots on one key is a fault.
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

## Keys and the two modes

- **The window:** I opens it, Esc closes it. Tab no longer opens it (the director, 12-30). With the switch off, Tab opens the pack as today.
- **Work and fight mode** (the director, 12-30): Tab switches. Work mode: 1 to 0 pick the bar, as today. Fight mode: 1 weapon 1, 2 weapon 2, 3 pistol, 4 throw. The bar stays 10 places, and nothing moves out of it.
- **`Inventory/HandMode.cs` is the one place that holds the mode.** Every reader of the number keys asks `Press`, so a press never does two things.
  - Stand-ins: start in work mode. Going to fight draws the weapon last held (none: empty hands). Back to work brings the last bar place. In fight mode 5 to 0 and an empty slot's key do nothing. Tab does nothing while the window is open. A weapon that left its slot is not drawn.
  - The small sign's text is `HandMode.Sign` (WORK / FIGHT). It is not drawn yet; it goes beside the bar, in the game's own HUD style.
  - Drawing a weapon waits for home's answer on owners (the gun frames).
- **Both arms full of a carried log, today:** a number key marks that bar place as picked and says so, but the log stays in his arms (`LoopInventory.Select` → `StowHand` puts away only a piece that came from the bar). Fight mode keeps that: the mode changes, and the log stays.
- **I** is taken today by the test HUD's debug toggle (`LoopInventory.cs:135`, `OldHud.Tests && kb.iKey` → `rig.DebugShown`). Under the switch it gives way: one line, listed below.

### Every reader of 1 to 0 and Tab today (play code, not tests or editor tools)

| File | Keys | What | In the crash world? |
|---|---|---|---|
| `Loop/LoopInventory.cs:140` | Tab | opens and closes the pack | yes: becomes the mode under the switch |
| `Loop/LoopInventory.cs:141` | 1-0 | pick a bar place (skipped while `DigitsTaken`) | yes: asks `HandMode.Press` under the switch |
| `Loop/GunPlay/LoopGun.cs:418` | 1-4 | gun frames: pistol, launcher, axe, rifle (sets `DigitsTaken`) | the gun playground; fight mode takes this over once drawing is decided |
| `CrashWatch/CrashWatchPatrol.cs:218` | 1-0 | the patrol's own bar pick | the patrol playground |
| `CrashWatch/CraftSlice.cs:319` | Tab | closes the bench list | yes: the old list is not opened under the switch |
| `FireScene/WoodFireHold.cs:57` | Tab | swaps hands (fire scene) | fire playground |
| `Hold/HoldRig.cs:581` | Tab | debug: swap the mover (only with debug on) | hold bench |
| `FireScene/Tools/ToolBar.cs:101` | 1-7 | the tool bar (sets `Dig.DigitKeysOff`) | Night1 tool bar |
| `Dig/DigRig.cs:156-161`, `Dig2/Dig2Rig.cs:248-252` | 1-6, 1-5 | dig tools | dig playgrounds |
| `One/OneRig.cs:172-175` | 5-8 | debug: weather (only with `dbg`) | yes, debug only: clashes with nothing in fight mode (5-0 do nothing there) but does clash with work mode's bar as today |
| `Snow/SnowRig.cs:379-381` | 1-3 / 7-9 | debug: weather | snow test scene |
| `Haul/TrunkRig.cs:57` | 9 | debug key (only with `DebugKey`) | haul test |
| `Move/MoveRig.cs:217`, `Move/WalkPlay/WalkPlayHost.cs:195-199`, `Playground/PlaygroundHost.cs:179-184`, `Playground/Pack/PlaygroundPack.cs:561-627` | 1-0, Tab | lanes, spots, readout, the playground pack | playgrounds only |
| `Anim/Mix/MixPlayHost.cs:225`, `Swarm/SwarmPlay.cs:23-27` | Tab, 1-4, 0 | readout, swarm test sends | test scenes |

## Lines in other owners' files the window will need (not touched; one line each)

1. `CrashWatch/CraftSlice.cs` `Make(int)`: it pays and gives in one step. The window pays at the start, so it needs a give-only entry, `public void Give(string recipe)`, doing what `Make` does after `Spend` (clothes: `fd.SetClothes(true)`; head light: `HeadLamp.I.Wear()`; ammo: `pat.AddMags(mags)`).
2. `CrashWatch/CraftSlice.cs:159` `Remove(int i)` is private: the window's reader needs to take a lying piece (`public bool Take(int i)`).
3. `CrashWatch/CraftSlice.cs` `bool bench`: whether the bench stands, needed as a public read (`BenchAt` is public already).
4. `CrashWatch/CraftSlice.cs:36` `Powder = "powder tin"`: the thing table's id is `powder_tin`. Rename the const, or the window's reader maps the one id.
5. `CrashWatch/CraftSlice.cs` `OpenList()`: with the switch on, the bench click must not open the old list (`if (GE.Survival.Inventory.OneWindow.On) return;`).
6. `Camp/FrozenDead.cs:154` `ClothPrice`: 3 cloth with a coat, 6 without. The row holds 3. The window's reader asks `ClothPrice` while that rule lives (read only).
7. `Loop/LoopCraft.cs:128` `MakeAxe()`: pays and gives in one step. It needs a give-only entry (the axe to the first free bar place), as in 1.
8. `Hud/World/WorldHud.cs:99-100`: the old BY HAND tiles (axe, bench) in the pack. With the switch on, not added (the make pane draws them).
9. `Loop/LoopInventory.cs:135` (the I debug toggle) gives way under the switch, and I opens the window. `:140`: under the switch, Tab calls `HandMode.Live.Tab` instead of opening the pack. `:141`: under the switch, the number keys go through `HandMode.Live.Press`.
10. `Loop/LoopInventory.cs` (the call to `InventoryView.Press`): pass shift and ctrl, and route drag and drop to `Moves`.
11. `Rig/HeadLamp/HeadLamp.cs`: `Worn` and `Power` are public already, so no change. The DEVICE slot's charge bar reads them.
12. Gun frames (`Loop/GunPlay/LoopGun.cs:418`, Coder 5): fight mode's 1 to 4 replace the frame keys there, drawing the gear slot's thing. Waiting for home's answer on owners.
13. `One/OneRig.cs:172-175`: the debug weather keys 5 to 8 still fire beside the bar in work mode, as today. Not changed; noted.

Not in this job: building (the hammer's row waits hidden), and the torch wrap (no such thing in the game yet).

## Time each step really took (for the next estimate)

| Step | Guess (for a person) | Took (wall clock) |
|---|---|---|
| reading and the size answer | | about 20 min |
| 1 rows + tests | 1 day | about 10 min |
| 2 reach + tests | 1-1.5 days | about 5 min (written beside step 1) |
| 3 moves + view + tests | 1.5 days | about 5 min |
| hand compile of the new assembly and tests | | about 5 min |
| the director's three answers (hammer and bench rows, pistol slot and keys, work and fight mode with tests, the key readers list) | | about 25 min |
| Unity test run of steps 1-3 | | queued on lock 2 after the clump run |

The precompile can't compile a new assembly. The new `GE.Survival.Inventory.Make` and the tests were compiled by hand with Unity's own compiler and the gate's response files, and both compile clean. The tests have not run in Unity yet.
