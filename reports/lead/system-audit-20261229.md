# System audit, 29 Dec 2026 (Lead)

Asked by the director: find every spot coded piece by piece that should be a system.
Read on survival/trunk-next ba269c6f0, runtime code only (no Editor, no Tests), by four readers.
Not checked: values in Unity assets and scenes; which old versions are still used by a scene.

## Totals
84 patterns in about 120 runtime files. About 215 key reads written straight into about 44 files.
No table exists for: things, recipes, loot, enemy types, tiers, biomes, keys.
The numbers sheet (Core/SheetRows + <Area>SheetRows) holds single numbers and switches only:
no text, no row-per-thing table, a new row needs a code line, only the crash world loads it.

## Things that exist more than once
- Building x5: Loop/Grid/GridBuild (Piece enum), Dig/Pieces (PieceKind), FireScene/Structures/LeanTo, Camp/PostWall, snow test wall. The bench has its own placer (Loop/LoopCraft 213-361).
- Digging x2 (Dig/DigRig old, Dig2). Wood fire x2 (FireScene/FireRig old, Fire/WoodFire).
- Player health x2 (LoopGun and ColdBody). Hauling x2 (LoopHaul sledge, Haul/TrunkRig).
- Hand lights x3. Food store beside the inventory. Pack code copied in PlaygroundPack.
- Ground hardness x2 with different values. Stack sizes disagree (ArmfulSettings 20/10, ToolBarSettings 30/15).

## Piece by piece, by target
- WEAPON: Loop/GunPlay/LoopGun GunFrame {Pistol, Launcher, Axe, Rifle}, 25+ checks; ammo = 3 named counters; body animation knows only "Rifle" (Anim/Mix/MixBody, MixBodyRifle, FreeClimberRifle; base clips hold a rifle); hit zones by object name.
- TOOL: Dig2Tool enum (~12 edits per tool), ToolBar switches, MixBodyChop (axe only), one swingCost for all tools, harvest by name ("big tree", "burnt").
- CONSUMABLE: ArmAct {Eat, Inject, SetDown, PickUp, Search}; matches inside the inventory; injector own path; food in its own int[] store.
- EQUIPMENT: coat = one static flag + number (Camp/FrozenDead); snowshoes = a bool no item sets.
- FUEL/BASE: wood kinds by name in ~35 live places; LoopInventory OwnStack chain; ~40 per-thing fields in LoopSettings.
- STATS: stamina written directly in 9 places; speed = fixed chain of named multipliers; status effects one field + one if each (Hud/HudBody).
- RECIPES: axe, sledge, split, shave (Loop/LoopCraft, LoopInventory), clothes + ammo (CrashWatch/CraftSlice), building costs; Core/CraftAsk shows one recipe.
- ENEMY: swarm and charger are two unrelated classes, no type id per body; charger named in ~7 general files; patrol = overwrite of raid numbers; 9 waves = 18 flat rows, no enemy column.
- LOOT: six routes (finds, extras, soldier rule, wreck injectors, ammo cases, sleeper box); literal "machine_scrap" and "core".
- PLACES: start zone = 15 dedicated rows + own laying code; trees from 4 layers; sleeper has no type/tier/reward; BadCrashSeeds {8,12,20,21,25,26,30,35,38,40} sent to seed 1.
- BIOMES: SubBiome enum of 8, one tree kind; the 4 tiers decided 25 Dec are not in code.
- INTERACT: what F does = a chain of ~10 cases written 3 times (action, prompt, key help); Core/FKey has the core as built-in first owner.
- SOUND: group chosen by id prefix (Core/Sfx); refusal found by matching message words (Camp/LoopSfx:43).
- SAVE: One/OneSave saves no inventory.

## Already right (the base)
WoodFire burn solver (properties, never names); MoverSpec + MoveRules; Walker.SetLoad/SetSpeedShare;
Inventory/Inventory.cs (pure slots); CarrySettings (kg + stack per id); ItemTable/ItemRules; PlaygroundPack.Know registry;
LoopGun FrameRow/ModRow; FoodKind rows; CrashWatchSettings.finds; CrashWatchOwnJob interest; SwarmWaves; LeanTo slots by size; Dig/Pieces snapping; HUD parts as rows.

## Lead's proposed order (NOT approved)
0 table reader beside the sheet; 1 thing table; 2 recipes; 3 stat list + modifiers; 4 held thing + weapon rows + ammo as item;
5 enemy table; 6 loot + container; 7 one building system; 8 zone/biome rows. Side: key table, interact list, delete old duplicates.
