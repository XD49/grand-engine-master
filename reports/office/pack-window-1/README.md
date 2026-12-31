# PACK-WINDOW-1: the one pack and make window (steps 1 to 6, and the two modes)

Order: home 12-30, `msgs/20261230-132153-home-to-office-order.md`. The director approved the layout ("Agree.. approve this layout").
Branch `office/pack-window-1`, from trunk `db621ca97`. Switch `play.one_window`, default OFF. With it off nothing changes.

## What is built

| Step | Commit | What |
|---|---|---|
| 1 rows | `212a03a93` | Four tables in `StreamingAssets/Tables`: `recipes`, `stations`, `craft_tabs`, `gear_slots`. A new recipe, station, tab or slot is a new row. The pack defaults to 30 places. |
| 2 reach | `ffbced9a9` | `Inventory/Make/Reach.cs`: one question, "what stations and materials are in reach", read by the list, the have / need numbers and the queue. Pay at the start, cancel gives everything back, and the queue waits out of reach. |
| 3 moves | `e6a813836` | `Inventory/Moves.cs`: one move function for drag, split, swap, shift-click, drag out and ctrl-click. With the switch on, the pack draws 6 x 5 and its clicks go through it. |
| 4 window | `f41d865a7`, `09a56b814` | `Inventory/View/OneWindowLook.cs` (where everything sits, from the slot rows) and `OneWindowView.cs` (draws it, reads the mouse). EQUIPMENT: the slots around a plain figure, dashed when empty, a charge bar on a DEVICE that holds a light. PACK: 6 x 5, the count, the weight line, a box for what the mouse points at (with "worn in X now" for gear), one line of key help. MAKE: the panel and its title only (step 5). I opens it, Esc shuts it, the bar of 10 stays below it. |
| 5 make side | (this step) | `Inventory/View/OneWindowMake.cs`: station marks (HAND always lit, BENCH lit in its reach), the tabs from `craft_tabs`, the tiles three to a row (lit: can make; dim: short, or held back by the game; dashed: needs a station not in reach), the parts box (have / need, a missing part in red, the part it can make first), the MAKING queue with a cancel on each row. `Hud/World/WindowMake.cs`: the game's side: the bench, the pieces lying by it, and the gives. A no is said in the window's help line for 3 s. |

What is playable with the switch on, so far: the one window on I. Drag, right click (split, or wear / take off on gear), shift click to the bar and back, ctrl click and drag out (dropped at his feet), all through the one move rule. The window gate `HudGate.Window` plays these with the virtual keyboard and mouse.

Slots come from `gear_slots.csv`: name, side (left, right, under), order. A longer or shorter list moves the places, with no code change (a test adds two rows and checks nothing overlaps). Gear the game already tracks (warm clothes, the head light, the rifle) shows in its slot from the game's own flags. Moving a light into DEVICE in the window does not yet put it on his head: that is the head light's owner line, with the make side (step 5).

## The rows

- **recipes:** what each recipe gives, its parts (`id:amount`, the inventory's own ids), station, tab, `make_s`, `make_s_window` and `maker` (whose code makes it today).
  - Today's four makers are rows: stone axe (hand), head light, warm clothes and rifle ammo (bench).
  - **Hammer** (the director, 12-30: building goes by a hammer): stick 1 + cobble 1, by hand. Its `shown` is 0, so he can't make a tool that does nothing. It turns 1 when build mode exists.
  - **Work bench**: a BUILD, not a make (the director: the bench is a hammer piece). Its `shown` is 0, so there is no bench tile in MAKE. Until the hammer exists it is built by hand at the hull, as today (`craft.bench_metal`, 6 metal; the row keeps that number for the hammer).
  - **Torch wrap: no such thing exists today.** The torch of today (TORCH-1) is a burning stick, with nothing wrapped and no cost, so there is no row. It needs a thing and a cost first.
  - **Warm clothes, two prices, today's rule kept** (FrozenDead.ClothPrice): `parts` 3 cloth + 2 metal with the coat worn, `parts_no_coat` 6 cloth + 2 metal without. The window shows and takes the one that holds now. No balance change.
  - A test checks every part against today's numbers: `craft.*`, `clothes.cloth`, `clothes.cloth_no_coat`, `lamp.cost_*`, and the axe's 1 stick + 1 cobble.
  - `make_s` is 0, as today's play (every make is instant). `make_s_window` is 3 s: **the director's stand-in**, read only by the window's queue.
- **stations:** HAND is always there. BENCH counts when he is within `reach_m` 5 of it, and lying materials count within `near_m` 5 **of the bench**. That is today's `craft.near_bench_m` meaning, kept, in one function.
- **craft_tabs:** TOOLS, LIGHT, CLOTHES, AMMO (stand-in names). No build tab.
- **gear_slots:** FINAL (the director, 12-30: "agree with the slot list").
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

- **The window:** I opens it, Esc closes it (the director, 12-30). With the switch off, Tab opens the pack as today.
- **Work and fight mode** (the director, 12-30): Tab switches; work mode = the bar of 10 as today; fight mode = 1 weapon 1, 2 weapon 2, 3 pistol, 4 throw.
- **These modes already exist: survival/modes-1 (Coder 6, `play.two_modes`), merged in here by a normal merge at its tip `5cec8bb13`.** My own mode file is dropped. One switch in the end: **`play.one_window` implies the modes** (`LoopModes.Active` = its own row or the window's switch; turning the window's switch tells the modes at once). `play.two_modes` still works alone. Test: `Loop/Tests/OneWindowModesTests.cs`.
- **modes-1 against the director's words and the Lead's list:**

| Point | Director / list | modes-1 today | Same? |
|---|---|---|---|
| Key | Tab switches; pack on I | Tab switches; pack on I; Tab does nothing while the pack or a list is open | same |
| Work mode | the bar of 10, keys 1 to 0 | the bar as it is | same |
| Fight key 1 | weapon 1 | the rifle (the one weapon there is) | same: WEAPON 1 now holds the rifle in the slot row |
| Fight key 2 | weapon 2 | a dull "no" (no second weapon yet) | same while WEAPON 2 is empty |
| Fight key 3 | **pistol** | injector (a dull "no") | **changed with the window's switch:** the key is read from the pistol's slot row (3). No pistol in the slot: nothing happens. The injector isn't built, so it gets no key with the window's switch on. Off: modes-1 as it was |
| Fight key 4 | throw | throwable (a dull "no") | same |
| Fight keys 5 to 0 | idle (our stand-in, not his word) | 5 (or U) = the head lamp, 6 to 0 idle | kept (the Lead, 12-30) |
| To fight | draws the weapon last held, none = empty hands | always the rifle (if he has it) | the rifle now; "last held" comes when a second weapon can be drawn |
| Back to work | the last bar thing | the bar place he had comes back to his hand | same |
| What he carries | (our stand-in) | laid at his feet; a burning stick laid lit beside him | kept as modes-1 has it (the Lead, 12-30) |
| Change time | not said | `mode.draw_s` 0.5 s, no shot and no bar meanwhile | extra |
| Mode sign | a small sign in the game's UI style | no word sign | **added with the window's switch:** WORK / FIGHT just above the bar plate's left end, in the HUD's own letters (the gun name's font, size and colour). Not looked at on screen yet |
| Names | work / fight | work / weapon (in the code only) | the sign says WORK / FIGHT, the only place he reads it |

- **The pistol, once one can be in its slot:** today nothing puts a pistol in a gear slot (the window's slots come in step 4), so key 3 does nothing yet. With a pistol in the slot it says that drawing comes with the window. Drawing it is the gun frames' `SetFrame(GunFrame.Pistol)`, in the gun frames' file.
- **Both arms full of a carried log, today without the modes:** a number key marks that bar place as picked and says so, but the log stays in his arms (`LoopInventory.Select`, then `StowHand` puts away only a piece that came from the bar). With the modes it is laid at his feet (above).
- **I** is taken today by the test HUD's debug toggle (`LoopInventory.cs:135`, `OldHud.Tests && kb.iKey` → `rig.DebugShown`). With the modes on, the pack is on I as well. Under the switch the debug toggle gives way: one line, listed below.

### Every reader of 1 to 0 and Tab today (play code, not tests or editor tools)

| File | Keys | What | In the crash world? |
|---|---|---|---|
| `Loop/LoopInventory.cs:140` | Tab | opens and closes the pack | yes: the mode key with the modes on (modes-1) |
| `Loop/LoopInventory.cs:141` | 1-0 | pick a bar place (skipped while `DigitsTaken`) | yes: the modes own it in fight mode (modes-1) |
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

## Lines in other owners' files

Home (12-30, `msgs/20261230-134154`): I may change these, only behind `play.one_window`, as few lines as do it, with OFF proven equal, for this job only. Coders 3, 5 and 6 read this list after 1 Jan.

**Changed so far:**
- Coder 6, `Loop/LoopModes.cs` (from modes-1): the field `active` becomes `own`, plus `active => own || OneWindow.On`; `Own` for the switch row's reader; one line in `ResetStatics` so turning the window's switch tells the modes. OFF: `OneWindow.On` is false, so `active == own`, the same as before.

- Coder 6, `Loop/LoopModes.cs` `ReadKeys`: with the window's switch on, `Pistol(kb)` takes the place of the injector's "no" (one line), plus the small `Pistol` method under it (the key and the gear place from the slot row; no pistol: return).
- `Hud/World/WorldHud.cs` `Pack()`: one line, the mode word into the HUD state, with the window's switch only.
- `Hud/HudParts.cs`, `Hud/HudState.cs`, `Hud/GameHud.cs`: the `mode sign` part. Drawn only when the word is set, so it is never drawn with the switch off. It is made from the gun name's letters until the look has a part of that name.

- `Hud/GameHud.cs`: `Window` and `ShowWindow(inv)` (6 lines), made only when the window's switch is on.
- `Hud/World/WorldHud.cs` `Pack()`: with the switch on the old pack stays shut and the window opens instead (3 lines), and the mouse goes to the window (1 line); the new `Window()` method below it feeds the window its names, weights, feels-like and the worn flags. OFF: `oneWin` is false, so the first line is the old one and nothing else runs.
- `Hud/World/GE.Survival.Hud.World.asmdef`: reads `GE.Survival.Camp` (for `FrozenDead.ClothesOn`, read only).
- `Loop/Editor/GateInput.cs` (a gate tool): a right mouse button.

- Step 5, `CrashWatch/CraftSlice.cs` (Coder 3): `TakePiece(int)`, 1 line, called only by the window's make, which pays with a piece lying by the bench. `OpenList()`: with the window's switch on, a click on the bench opens the one window instead of the old list (1 line). OFF: `OneWindow.On` is false, the old list opens as before.
- Step 5, `Loop/LoopInventory.cs`: `DropThings(things)`, 1 line, a make's give-back that found no room laid before him as a bundle (today's bundle). Called only by the window.
- Step 5, `Hud/World/WorldHud.cs`: the window's make side is fed by the new `Hud/World/WindowMake.cs` (3 lines), its queue ticks each frame with the switch on (1 line), and turning the switch off gives back anything still queued (in the same line as the window's shut).

Not changed after all: `LoopCraft.MakeAxe` (the window gives the axe with the public `LoopCraft.NewAxe()`, as `MakeAxe` does), `CraftSlice.Make` (the window gives through the public `HeadLamp.Wear`, `FrozenDead.SetClothes`, `CrashWatchPatrol.AddMags`), the bench's `bool` (`BenchBuilt` is public), and the powder id (the window maps the row's `powder_tin` to the pack's `"powder tin"` in one place, `Reach.InPack`).

**Still to change (one line each), before step 5:**

1. `CrashWatch/CraftSlice.cs` `Make(int)`: it pays and gives in one step. The window pays at the start, so it needs a give-only entry, `public void Give(string recipe)`, doing what `Make` does after `Spend` (clothes: `fd.SetClothes(true)`; head light: `HeadLamp.I.Wear()`; ammo: `pat.AddMags(mags)`).
2. `CrashWatch/CraftSlice.cs:159` `Remove(int i)` is private: the window's reader needs to take a lying piece (`public bool Take(int i)`).
3. `CrashWatch/CraftSlice.cs` `bool bench`: whether the bench stands, needed as a public read (`BenchAt` is public already).
4. `CrashWatch/CraftSlice.cs:36` `Powder = "powder tin"`: the thing table's id is `powder_tin`. Rename the const, or the window's reader maps the one id.
5. `CrashWatch/CraftSlice.cs` `OpenList()`: with the switch on, the bench click must not open the old list (`if (GE.Survival.Inventory.OneWindow.On) return;`).
6. `Camp/FrozenDead.cs:154` `ClothPrice`: 3 cloth with a coat, 6 without. The row holds 3. The window's reader asks `ClothPrice` while that rule lives (read only).
7. `Loop/LoopCraft.cs:128` `MakeAxe()`: pays and gives in one step. It needs a give-only entry (the axe to the first free bar place), as in 1.
8. `Hud/World/WorldHud.cs:99-100`: no change needed: with the switch on the old pack, and its BY HAND tiles, stays shut.
9. `Loop/LoopInventory.cs:135` (I): no change needed: I still flips `PackShown`, and the HUD opens the window instead of the old pack.
10. `Loop/LoopInventory.cs`: no change needed: the window reads the mouse itself and calls the public `HandBack` and `DropOut`.
11. `Rig/HeadLamp/HeadLamp.cs`: `Worn` and `Power` are public already, so no change. The DEVICE slot's charge bar reads them.
12. Gun frames (`Loop/GunPlay/LoopGun.cs:418`, Coder 5): the modes already take the rifle's frame. Pistol on 3: one line in `LoopModes` once decided (above).
13. `One/OneRig.cs:172-175`: the debug weather keys 5 to 8 still fire beside the bar in work mode, as today. Not changed; noted.

**Answered 12-30** (the Lead): the bench is a build (no tile, above); the clothes keep both prices (above).

**Notes from the stills (not changed):**
- "nothing to strike in reach" in fight mode with the rifle out is older work (LOOP-C, `Loop/LoopRig.cs:301`, 12-17), not this job's.
- The window covers the compass at the top. Fine for now.
- The player sees the item sheet's name everywhere: "Head light" (ItemTable). "head_lamp" is only the id. Things without an icon show their name as words; an icon would be a new picture, which this job may not push.
- The avatar is a stand-in box ("him").

**Shaped gear** (the director: "gear takes several square by size", and "Ok. Can have them as one square per item first"): its own step after he has played the window with 1 x 1. The only thing done now: the pack draws each thing on its own rect from its place and its size (`SizeOf`, 1 x 1 for all today), not one picture per square, so the drawing is not done twice.

What shaped gear changes, in short:
- **Moving:** a place becomes a top-left corner and a size. A drop must check every square the thing covers is free (or is the thing itself); a swap only when both fit. Shift-click needs a find-a-free-area search, not the first empty place.
- **The bar:** home's pick holds: a bar place takes any one thing, whatever its size. Going back to the pack must find an area big enough, or say "no room".
- **Saving:** a saved place gains a size and a turned flag. Old saves have neither: read them as 1 x 1 at their place, then a one-time repack moves anything that now overlaps; what cannot fit is dropped at the player's feet, with a line telling him.
- **Splitting and stacks:** only things of 1 x 1 stack. Shaped gear does not split. A split looks for a free 1 x 1 place.
- **The 500 kg count:** does not change. It is weight, not squares.
- **A full pack:** "full" becomes "no area big enough", even with free squares left. The words must say which.
- **Days:** about 3 working days (moving and the bar 1, saving and the repack 1, the window, the tests and the gate 1), after he has played the 1 x 1 window.

Not in this job: building (the hammer's row waits hidden), and the torch wrap (no such thing in the game yet).

## Time each step really took (for the next estimate)

| Step | Guess (for a person) | Took (wall clock) |
|---|---|---|
| reading and the size answer | | about 20 min |
| 1 rows + tests | 1 day | about 10 min |
| 2 reach + tests | 1-1.5 days | about 5 min (written beside step 1) |
| 3 moves + view + tests | 1.5 days | about 5 min |
| hand compile of the new assembly and tests | | about 5 min |
| the director's three answers (hammer and bench rows, pistol slot and keys, a mode file with tests, the key readers list) | | about 25 min |
| reading modes-1, merging it, dropping my mode file, one switch, the comparison | | about 20 min |
| the pistol key from the row, the mode sign | | about 25 min |
| Unity test run of steps 1-3 | | about 10 min (GATE GREEN on `4f6c33a83`) |
| 4 window: layout, view, mouse, HUD lines, tests | 2 days | about 60 min |
| 4 window gate with stills | | about 20 min |
| a Unity run lost to a broken reference line | | about 5 min |

The precompile can't compile a new assembly. The new `GE.Survival.Inventory.Make` and the tests were compiled by hand with Unity's own compiler and the gate's response files, and both compile clean. The tests have not run in Unity yet.
