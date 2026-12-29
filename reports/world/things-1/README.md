# THINGS-1: every thing that exists today, in the agreed shape (data only)

Shaped to `reports/lead/data-model-v1.md` (THINGS tab) and `reports/office/table-reader-1/HOW-TO-WRITE-A-TABLE.md`. No game code reads or changes because of these files.

| file | what | rows |
|---|---|---|
| `things.csv` | everything the game makes today | 51 |
| `things_not_in_game.csv` | weight rows for things nothing makes yet, same columns | 14 |
| `things_fuel.csv` | what burns | 10 |
| `things_held.csv` | what goes in the hand | 21 |
| `things_container.csv` | what holds things | 2 |
| `things_hauled.csv` | what is weighed by its size | 9 |
| `things_sources.csv` | not a table for the game: the wide list with every value's file and line, and every value that disagrees | 65 |

## Empty on purpose
- **tier, model, sound_set:** the game has none of these per thing today. Shapes are made in code, and sounds do not differ by thing.
- **icon:** filled only where a picture exists in `Hud/Resources/HudLook.asset`.
- **kg of the hauled things:** it depends on the size; `things_hauled.csv` has kg per m3 instead. `lump_share` is the part of its box a lump fills.
- **second_hand, stows, clip_set:** not kept per thing in data today.

## What was chosen for one value
- Where files disagree, the tables hold **what the game uses today**: for the pack that is CarrySettings. The disagreements are still listed below, yours to rule.
- `powder_tin` was "powder tin": an id may not have a space. When code moves to the table, that name changes too.
- `pack` in `things_container.csv` has no row in `things.csv`: it is not a thing one can pick up today. A reader that checks ids across files will name it.
- No durability column, by the director's decision.
- Not run through the office's reader in Unity: ids, columns, numbers and yes/no were checked by a script against its page.

The sources were read on survival/haul-weight-1 at 4c9222322. Paths start at `GrandEngine/Assets/_Survival/`. The line numbers were looked up by a script, not typed.

## Weak points first
- Read from the files, not from a running game.
- The trunk ba269c6f0 is newer in some of these files, so its line numbers differ. The haul rows are not on it.
- One trunk change matters: the bench work there makes "metal" a pack item in the play world (`CrashWatch/CraftSlice.cs:36` on ba269c6f0), so the 20 kg row is live there.
- "Which land things lie in the play world" was not checked.
- "Real piece" weights are my sums: size x size x length x 500 kg/m3, dry. Water comes on top.
- Magazine numbers saved in old gun scenes are named in the row; other scene values were not searched one by one.

## Two files disagree: yours to rule
Both values are listed. " | " in `things_sources.csv` keeps values and their lines in the same order.

| what | values | where |
|---|---|---|
| stick: stack | 50; 10 arms (30 points / 3); 15 Night1 bar; 10 own number (used only with no CarrySettings row); 50 own number (used only with no CarrySettings row) | Inventory/Resources/CarrySettings.asset:29; FireScene/Resources/Armful.asset:17; FireScene/Resources/ToolBar.asset:16; Loop/LoopSettings.cs:70; Loop/LoopSettings.cs:71 |
| stick: weight | 2; 0.11 real piece (2 cm x 0.7 m x 500); 0.25 split stick (2.5 cm x 1.0 m x 500) | Inventory/Resources/CarrySettings.asset:28; Fire/WoodFire.cs:269; Loop/LoopSettings.cs:51 |
| kindling: stack | 50; 30 arms (30 points / 1); 30 Night1 bar; 20 own number (used only with no CarrySettings row); 20 own number (used only with no CarrySettings row) | Inventory/Resources/CarrySettings.asset:32; FireScene/Resources/Armful.asset:16; FireScene/Resources/ToolBar.asset:15; Loop/LoopSettings.cs:78; Loop/LoopSettings.cs:69 |
| kindling: weight | 0.5; 0.02 real piece (1 cm x 0.5 m x 500) | Inventory/Resources/CarrySettings.asset:31; Fire/WoodFire.cs:269 |
| matches: stack | 50; 20 own number (used only with no CarrySettings row) | Inventory/Resources/CarrySettings.asset:44; Loop/LoopSettings.cs:23 |
| metal: weight | 20; 7800 kg/m3 x its size x 2/3 (hauled piece) | Inventory/Resources/CarrySettings.asset:85; Loop/HaulRules.cs:19 |
| metal: stack | 20; 5 playground (used only with no CarrySettings row); arms by kg: 40 kg = full | Inventory/Resources/CarrySettings.asset:86; Playground/Pack/PlaygroundPack.cs:483; Loop/HaulWeight.cs:136 |
| stone block: stack | 20; 5 playground (used only with no CarrySettings row) | Inventory/Resources/CarrySettings.asset:83; Playground/Pack/PlaygroundPack.cs:482 |
| hand rock: stack | 50; 5 playground (used only with no CarrySettings row) | Inventory/Resources/CarrySettings.asset:38; Playground/Pack/PlaygroundPack.cs:481 |
| powder tin: weight | 1 (no row: otherKg); 0.5 for id "powder" | Inventory/Resources/CarrySettings.asset:25; Inventory/Resources/CarrySettings.asset:91 |
| powder tin: stack | 5 (no row: stackOther); 50 for id "powder" | Loop/LoopSettings.cs:79; Inventory/Resources/CarrySettings.asset:92 |
| rifle magazine: weight | 1 (no row: otherKg); 1 for id "rifle_mag" | Inventory/Resources/CarrySettings.asset:25; Inventory/Resources/CarrySettings.asset:67 |
| rifle magazine: stack | 6; 6 for id "rifle_mag"; 6 at most (gun counter) | CrashWatch/CrashWatchSettings.cs:185; Inventory/Resources/CarrySettings.asset:68; Loop/GunPlay/LoopGun.cs:61 |
| pistol magazine: stack | 16; 16 at most (counter; 8 in Survival_GunPlay.unity:583; 6 in Survival_Swarm.unity:692) | Inventory/Resources/CarrySettings.asset:71; Loop/GunPlay/LoopGun.cs:67 |
| launcher shell: stack | 10; 20 at most (counter; 10 in Survival_GunPlay.unity:585) | Inventory/Resources/CarrySettings.asset:74; Loop/GunPlay/LoopGun.cs:67 |
| injector: most | 2; 2 at most carried; 2 at most carried (playground) | Inventory/Resources/CarrySettings.asset:65; CrashWatch/CrashWatchSettings.cs:124; Food/FoodSettings.cs:41 |

In the game today CarrySettings wins for every pack stack (Loop/LoopInventory.cs:62). The other numbers are the arms, the old Night1 bar, or fallbacks that only things with no weight row reach (the list below).
The tooltip of the arms' budget says 20 twigs, 10 sticks; its own numbers give 30 and 10 (FireScene/ArmfulSettings.cs:12).
Big one: a stick is 2 kg in the pack and about a tenth of that as a piece of wood. Putting one down makes it lighter.

## One name, two things; one thing, two names
- `metal`: a pack item (20 kg each) and a hauled piece (weight by size).
- "powder tin" is what the game stores; the weight table calls it `powder`, so it gets the fallback.
- "magazine" is what the game stores; the weight table calls it `rifle_mag`. The values agree today by luck.
- Pistol magazines have two rows: `mag` (16) and `pistol_mag` (10).
- Cloth is `cloth` in the finds and `scrap` in the pack. `machine_scrap` is another thing.
- Kindling is `twig` to the fire and `kindling` in the pack.
- A `branch` is shown as "stick" but does not stack with sticks.
- The dig tool is `pick`; the weight table says `pickaxe`.
- `rock` is the big rock, `cobble` the hand rock, `stone` a playground block.
- `sledgeKg` is the sledge's own 15 kg in LoopSettings and its 300 kg limit in HaulRules.

## No weight row: they get 1 kg and 5 in a place
boughs, flake, machine_scrap, ammo_box, powder tin, magazine

## Rows for things that are not in the game
burnt, component, flashbang, shotgun, sniper, mg, pistol_mag, shotgun_shells, sniper_clip, mg_belt, mod, pickaxe, mount, coal

## Places in my folders that must stop naming an item (68)
Editor tools and tests are not in this list. Neighbouring lines that do one job are one entry.

**Items**

- `Items/ItemsPack.cs:11` the names "kindling" and "flake"
- `Items/ItemsPack.cs:16` everything marked Kindling becomes that one id
- `Items/ItemsRig.cs:105` "clothes" as a row in code
- `Items/ItemsRig.cs:106` "ammo_box" as a row in code
- `Items/ItemShapes.cs:17` "edge_rock"; "boulder"
- `Items/WoodScatter.cs:39` "twig"; "stick"
- `Items/ItemTable.cs:21` the whole default table is in code beside the asset; the first of its rows

**Inventory**

- `Inventory/View/CarrySettings.cs:40` "metal"; "stone" (order of taking)

**LoopInventory**

- `Loop/LoopInventory.cs:64` a chain over six names; the second stack source
- `Loop/LoopInventory.cs:74` plank and stones: not in the pack
- `Loop/LoopInventory.cs:75` stick bundles
- `Loop/LoopInventory.cs:76` round; log; trunk: not in the pack
- `Loop/LoopInventory.cs:115` twig to kindling
- `Loop/LoopInventory.cs:199` "cobble": what can be thrown
- `Loop/LoopInventory.cs:275` kindling is stored as a wood piece
- `Loop/LoopInventory.cs:281` builds it from the "twig" row
- `Loop/LoopInventory.cs:284` reeds stay reeds
- `Loop/LoopInventory.cs:369` "matches"; used at the next four
- `Loop/LoopInventory.cs:132` C strikes a match
- `Loop/LoopInventory.cs:373` match in the hand
- `Loop/LoopInventory.cs:382` uses one up
- `Loop/LoopInventory.cs:412` given after a death
- `Loop/LoopInventory.cs:589` the by-hand list is two names

**LoopWood; DropsLook**

- `Loop/LoopWood.cs:56` size of a stick on screen
- `Loop/LoopWood.cs:57` size of kindling on screen
- `Loop/LoopWood.cs:69` what cannot be split
- `Loop/LoopWood.cs:137` splitting makes sticks
- `Loop/LoopWood.cs:146` shaving asks for a stick
- `Loop/LoopWood.cs:161` shaving takes the stick from the hand
- `Loop/LoopWood.cs:162` shaving takes the stick from the pack
- `Loop/LoopWood.cs:169` shaving makes twigs
- `Loop/LoopWood.cs:170` and stores kindling
- `Loop/LoopWood.cs:281` hearth bundles
- `Loop/LoopWood.cs:302` hearth bundles
- `Loop/LoopWood.cs:305` hearth bundles
- `Loop/LoopWood.cs:337` hearth bundles
- `Loop/DropsLook.cs:29` small drops

**LoopHaul; Haul rules; Haul stock**

- `Loop/LoopHaul.cs:134` what a log is
- `Loop/LoopHaul.cs:70` "big tree" (a tree; not an item)
- `Loop/LoopHaul.cs:105` "big tree" (a tree; not an item)
- `Loop/HaulRules.cs:16` six densities; one field per material (:16 to :21; their sheet rows from :75)
- `Loop/HaulRules.cs:158` plurals by name
- `Loop/HaulSource.cs:16` the default
- `Loop/HaulStock.cs:76` "cobble" counts as rock
- `Loop/HaulStock.cs:30` material by name
- `Loop/HaulStock.cs:31` three kinds are one material
- `Loop/HaulStock.cs:33` counted things by name
- `Loop/HaulStock.cs:87` rock = hand rocks too
- `Loop/HaulStock.cs:198` kindling and stick are made as wood
- `Loop/HaulStock.cs:241` length by name
- `Loop/HaulStock.cs:244` log to trunk by thickness
- `Loop/HaulWeight.cs:493` the counted name
- `Loop/HaulWeight.cs:553` bundles are counted as sticks

**Hud**

- `Hud/World/WorldHud.cs:99` the by-hand list again
- `Hud/World/WorldHud.cs:100` the by-hand list again
- `Hud/World/WorldHud.cs:218` spare ammo: one counter per gun
- `Hud/HudBench.cs:50` test bench only (:50 to :52)

**Playground (Food is Coder 4's and not listed)**

- `Playground/Pack/PlaygroundPack.cs:479` five kinds known in code (:479 to :483) with a third set of stacks
- `Playground/Pack/PlaygroundPack.cs:495` where they lie (:495 to :500)
- `Playground/PlaygroundWorld.cs:64` starts with an axe
- `Playground/PlaygroundWorld.cs:140` piles (:139 to :142)
- `Playground/HaulYard.cs:91` rock source
- `Playground/HaulYard.cs:96` ore source
- `Playground/HaulYard.cs:107` hand rocks
- `Playground/HaulYard.cs:114` hand rocks
- `Playground/HaulYard.cs:120` sticks and kindling

**Hold; Move (test scenes only)**

- `Hold/HoldRig.cs:139` five kinds laid for the test (:139 to :143)
- `Move/WalkPlay/WalkPlayHost.cs:119` looks the boulder row up by name

Not mine, only so they are not forgotten: LoopCraft, LoopGun, Grid, Camp, CrashWatch, FireScene, Fire, Swarm and Food also name items.
