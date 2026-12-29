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

## Second sweep, 29 Dec evening (asked by the director: "check again")
Read by one reader on a copy of the trunk, static only; the Lead checked the quoted lines of 1-5, 7, 9, 12, 13 himself. Counts are from searches. Not checked: scenes and assets (which copy runs live is inferred), whether grid walls can burn.

1. HARM: no common "can be harmed". Core/IHit.cs:7 Hit(dmg, point, weakPoint) has no kind of harm and no material; walls use a second interface (Core/IBreakCell.cs:8); trees count axe swings (FireScene/WoodAxe.cs:313); the core blast handles swarm, breakers, ice by hand (Swarm/SwarmSleeper.cs:419-431). Harm to the player is the same four lines copied in Swarm/SwarmLife.cs:394, Swarm/SwarmBreaker.cs:324, Camp/FallHurt.cs:50, NightHealth, LoopGun.
2. MATERIAL guessed from object names: LoopGun.cs:1066 (n.Contains("wood") || "log" || "plank" ...), FireScene/FireRig.cs:588 (n == "Metal plate"), weak point = a collider named "eye" (LoopGun.cs:681), wreck parts by name prefix. Name tests in 33 runtime files.
3. CATCHING FIRE x4: loose wood (Fire/WoodFire.cs), standing trees (Fire/ForestStand.cs), wall posts with their own timer (Camp/PostWall.cs:241-245), old Fire/Burn.cs.
4. HEAT GIVEN OFF: one function slot, Snow/SnowRig.cs:54 ExtraHeat, wrapped by each new source (FireScene/WoodFireRig.cs:167, Camp/WindShelter.cs:62); wind weakening of fire heat has two formulas (WoodFireRig.cs:497, WindShelter.cs:70); fire burn harm reaches the player only (FireScene/Night/NightHealth.cs:34-42).
5. SIGNALS AND SENSES: CrashWatchOwnJob.cs:36-48 Interest.Raise(kind, at) is a good start but has only Fire and Shot and only patrols listen; shots found by polling a counter twice; "nearest fire" written 8+ times; line of sight ~4 times; fog share twice.
6. KEPT CHANGES AND FAR-AWAY RUNNING: four users each packing their own numbers (snow, prints, picked items, fires); nothing for walls, felled trees, bodies, loot, sleepers, enemies; only fires advance while away; four save formats.
7. GROUND KINDS as if-chains: speed (Move/MoveRules.cs:90), sliding (:123), haul friction (Haul/TrunkRules.cs:118), colour, climbing; GroundKind tested in 28 files. Live footsteps always "footstep_snow" (Camp/LoopSfx.cs:70).
8. THIN ICE x2: Terrain/ThinIce.cs player only, no weight; Loop/IcePlay/IceField.cs has weight, blast, fire melt but is used in Loop only.
9. TEXT drives behaviour: refusal sound by matching message words (Camp/LoopSfx.cs:46,64), self-harm by why.StartsWith("your") (LoopGun.cs:756); ~20 Say() methods, WorldHud.cs:259-347 nine fixed branches; no text table, no map-marker list.
10. PLACING: Items/ItemPlacer rows are right; dead wood, trees, wreck rocks, sleepers, frozen dead, camp stones each have own code; no general respawn rule.
11. WEATHER read by its name: WeatherKind tested in 14 files instead of reading wind or snowfall.
12. CLIMB MOVES by clip name: `climb.name == "climb low b"` style in 7 files (Anim/Mix/MixBody.cs:103).
13. LIGHTS: AddComponent<Light> in 14 files with typed-in colour and range; fire lamps found by the name "Firelight" (FireScene/FireLampShadows.cs:51).
14. HOOKS: features extend others by wrapping one function slot (order matters); command-line switches parsed by hand in 11 files.

Already a system: Core/WalkerEnv (cold + wind per walker), Snow/Felt.cs feels-like, Weather/WeatherSim + ClimateMap, One/DayClock, Items/ItemRules, Core/RestRule, Core/SheetRows, Core/Sfx.

Duplicates, the Lead's pick: fire = Fire/WoodFire; digging = Dig2; stack = CarrySettings; health = the body's (ColdBody), then a STATS row; building = Loop/Grid/GridBuild (his 26 Dec "from the wall mechanic we already build"); pack = Inventory (drop PlaygroundPack copy); food into the inventory; thin ice = IceField's rules in the world; hand lights not yet picked. DIRECTOR 29 Dec: the grid is the main building system; hauling = one rule, a hauled thing + a carrier (hands, sledge, vehicle, later automation), hand hauling stays as the base.
