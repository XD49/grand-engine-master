# REWORK-1 (home 12-29: data-model-v1, system-audit-20261229, build-systems-properly-once)

Office Coder. Three steps: 1 the thing table, 2 the recipe table, 3 the stat list and modifiers. Each step lands through the gate with
proof that every number and behaviour reads the same before and after. No balance or look change inside a conversion.

## Step 1

| piece | what | proof |
|---|---|---|
| 1d | the axe's durability goes (director 12-29: no durability on anything for now). LoopSettings.axeDurability removed; LoopCraft.NewAxe() makes a plain "axe" everywhere (8 makers); the wear and break beat removed | Loop/Tests/AxeNoWearTests (no field; a new axe never wears); thing dump: the only change is `axeDurability` gone |
| 1a | the thing dump: Items/Editor/ThingDump.RunScene writes every thing value the running game reads (settings objects, the playground's kinds, each live pack's stack for every id, the carry table's kg/stack/known); tools/studio/thing-dump-compare.sh | before (trunk 9a46e28b2 + the tool) vs after (1d + 1a): GREEN with `axeDurability` left out, RED without it (the compare goes red on a real change) |
| 1a+ | the thing dump covers the crash world: with -thingDump and no -dumpScene it writes during a CwProbe run, 1 s after the patrol is armed | before (trunk + the tool) vs after, crash world, switches none / all / three: GREEN but `axeDurability`; none vs all shows the switches (Armful loads) |
| reader | an empty Optional cell is "not set", never 0 (TableSpec.Optional / OptionalText, TableRow.Has) | Core/Tests: AnEmptyOptionalCellIsNotSetNeverZero |
| 1b | the thing table: StreamingAssets/Tables/things.csv (Items/ItemsTables.cs: kg 0..500, stack 1..999, material, volume_l, today). 39 `carry` rows = the carry table's live rows; 6 `fallback` rows = things with no carry row at today's fallback numbers (1 kg, stack 5; magazine 6). material and volume_l empty (not set) until Coder 6's pieces. materials.csv: the shape only, no rows | Items/Tests/ThingTableTests: no fault; carry rows row for row as CarrySettings.asset; fallback rows have no carry row and today's fallback numbers; material/volume not set; materials shape. Nothing reads either table yet |
| 1c | readers moved one at a time, only values every source agrees on | (next) |

## What the running game gives (the dump, Survival_Loop and Survival_Playground, plain Play)

Every pack asks the carry table first and uses its stack whenever the row has one (LoopInventory.StackOf, Loop/LoopInventory.cs:58;
PlaygroundPack.StackOf, Playground/Pack/PlaygroundPack.cs:208), so every live pack in both scenes gives the same stack for every
carry-table id. The other numbers for those ids are shadowed and never read while the row exists:

- LoopSettings stackStick 10, stackStickBuild 50, stackMatches 20 (LoopInventory.cs:64)
- the playground's kinds: stick 10, kindling 20, cobble 5, metal 5, stone 5 (PlaygroundPack.cs ~474)

They stay where they are until 1c; 1c removes a shadowed number only with the dump green.

## The disagreeing cases (kept as each scene gives them today, not picked)

1. twig in the playground: PlaygroundPack gives 5 (no carry row, no kind: LoopSettings.stackOther, PlaygroundPack.cs:208), LoopInventory
   gives 20 (stackTwig, LoopInventory.cs:64). Probably never reached there: the wood rules rename twig to kindling (LoopInventory.cs:114).
2. magazine (CrashWatchMags.cs:18) has no carry row: 5 by the fallback in plain Play, 6 where CrashWatchMags.cs:73 wraps the pack (the crash world).
3. HudBench gives 50 for everything (Hud/HudBench.cs:49), a test bench; PlaygroundPackGate forces stick 10 (Playground/Editor/PlaygroundPackGate.cs:476), a gate.
4. Systems' weights.csv (reports/systems/sys-carry-1/weights.csv, read by the menu in Playground/Editor/PlaygroundPackSetup.cs:15) names
   `scrap_cloth` where the live table has `scrap` (same 1 kg, 50). The menu is the old way into the carry table: 1c retires it.
5. Things with no carry row get the fallbacks (1 kg, stack 5): powder tin / powder_tin, boughs, flake, machine_scrap, ammo_box, magazine, twig.
   "powder" (0.5 kg, 50) is its own row. The powder tin -> powder_tin rename is its own commit with a test, later.

## Coder 6's thing list (survival/haul-weight-1 0bfa5e583, reports/world/things-1; data only, the branch not merged)

- Its "not in game" list names 14 ids; these have live carry rows and are in the table: burnt, component, flashbang, shotgun, sniper, mg,
  pistol_mag, shotgun_shells, sniper_clip, mg_belt, mod, pickaxe, mount, coal. Also live and not on its list: rifle_mag, powder.
- Its rows with no carry row stay out of the table (their kg/stack come from the fallbacks, the wood's physics or nowhere today):
  branch, log, trunk, round, twigs, charred_bark, grass, boughs, flake, machine_scrap, ammo_box, powder_tin, magazine, shovel, pick, level;
  the fixed things edge_rock, log_jam, dead_tree, machine, boulder, bench; and the hauled plank, rock, ore, plate, glow_scrap, sledge.
- Where both have the row, every kg and stack is the same.
- Weights against the wood's physics (stick 2 kg on the carry row, a real piece about 0.11 kg) are not in the dump: it reads carry tables, not piece masses.

## The crash world (CwProbe -cw41 -cw19, the dump 1 s after the patrol is armed, 2438 lines)

- Every carry id gives the carry stack; magazine gives 6 (CrashWatchMags.cs:73); the other no-row things 5; twig 20 (LoopInventory).
- Switches none / three (fire.roof, craft.slice, fire.cold_wood_sleeps 0) give the same things. All switches (adds cam.tight, fire.words,
  fire.log_turn, fire.rocks) differ only by the Armful settings being loaded by then.
- Plain Play reads only fire.rocks from -mySwitches (its dump shows FireRocks.On True); its things are the same either way, so its "all"
  run proves nothing about the other switches. The crash-world run does.

## Proof of 1b + 1c (e58819d0e, own tests and dumps, 29 Dec)

- Own tests (Items, Inventory, Loop, Core): 138 run, 138 passed.
- Crash world, switches none / all / three: all 2438 / 2454 / 2438 lines read the same as before the table (794ea054a).
- Plain Play, Survival_Loop and Survival_Playground, none / all: all 1928 / 2084 lines read the same as 1a (d28d7e226), leaving out
  only the dump tool's own new lines (`where`, and the switch lines FireRocks.On and CrashWatchSheet.SwitchedOff it began to print in 794ea054a).
- Planted fault (stick stack 49 in things.csv, scratch, never pushed): shows in both, plain Play and the crash world (the pack's stack and the carry line).
- Two red compiles on the way, both mine and caught by the gate before any push: an asmdef line outside its list (fixed d2416e2cd), Length for Count in a test (fixed e58819d0e).

## carried, hit_sound, debris (home 12-29, before the full gate)

- THINGS `carried` = pack / hands / hauled / fixed (any other word is refused), from Coder 6's list (survival/haul-weight-1
  reports/world/things-1/things.csv), matched by id. Today's things are all pack, except rifle, launcher and pistol = hands (as in his list).
- Not set, not in his list (not guessed): burnt, rifle_mag, component, powder, flashbang, shotgun, sniper, mg, pistol_mag, shotgun_shells,
  sniper_clip, mg_belt, mod, pickaxe, mount, coal.
- To check by home: his list says hands for rifle, launcher and pistol, while the pack carries them today (a carry row, stack 1). Kept as he wrote it.
- MATERIALS `hit_sound`, `debris`: text, empty today. Not harm; later they replace guessing "wood" from an object's name.
- Nothing reads any of the three yet. Hauling stays one rule (a hauled thing + a carrier as rows); nothing else goes into the thing table for it.

## Two questions from the Lead

- Armful (30 points, 10 sticks): read in play. WoodFireRig.cs:383 refuses a pick-up when the arms are full, :724 shows "arms n/30";
  ArmfulSettings.Live loads Resources/Armful on first use (so the dump shows it only once wood has been carried).
- The Night1 bar (ToolBar, FireScene/Tools/ToolBar.cs:43, ToolBar.asset): read in the playground only; not loaded in Survival_Loop or the crash world.

## Dead numbers (shadowed; they stay until the table is the only reader, then go in their own commit)

LoopSettings stackStick 10, stackStickBuild 50, stackMatches 20; the playground's kinds stick 10, kindling 20, cobble 5, metal 5, stone 5.

## The materials principle (director 12-29)

Every thing names a material; MATERIALS carries density, the share from each of the five harms (bullet, blast, cut, crush, heat), takes /
holds / loses heat, and `at` = what happens at which temperature as result:C pairs (several per material: steel softens near 600, melts
later). Every number is Optional: empty = not set, never 0 (a 0 share would mean "cannot be harmed"). Things with no item row (a wall,
a tree, a machine plate) will name their material in their own table (RESOURCES, Placeable, ENEMIES); the heat and harm rules take a
material id, never a thing id. A thing of several materials gets a parts list when the first one comes.
