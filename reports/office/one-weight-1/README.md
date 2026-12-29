# ONE-WEIGHT-1: a thing weighs what it is

Home, 29 Dec: every density in one place, and a weight counted from the drawn size times the density, behind a switch.
Switch `haul.one_weight`, **default OFF** (OFF = every weight and every size as before).
Branch office/one-weight-2: 96cc915c5 + ca358efce (step 1, the densities), b63cebe2e + 0fba5a6b7 (step 2, the switch), 93fd450d2 (test mends), and the commit with this page.

## Step 1: every density in one place (no switch, nothing changes)

- New table `StreamingAssets/Tables/materials.csv` with six rows, today's numbers: wood 500, rock 2600, ore 4000, metal 7800,
  plank 500, plate 7800 kg per cubic metre. Each row's source says which numbers.csv row it came from.
- The six `haul.*_kg_m3` rows have left numbers.csv. The sheet dump has six rows fewer; no other row moves.
- Every reader now asks `Fire/Materials.cs` (`Materials.KgM3`): HaulRules (sledge and drag), WoodFire (the fire's wood and stones),
  HaulWeight (the switch-off reset), ItemShapes (the hand rock). If a row is missing, the old number stays and the Console says so once.
- **Left where they are**, as they belong to others or to old code (no reader in the play world):
  - `HoldRig.WoodKgM3` 500: saved in Survival_Hold.unity (Coder 6's Hold).
  - `TrunkSettings.dryKgM3`: the old FireRig/Haul code.
  - `ItemShapes.FrozenLogKgM3` 700: the frozen log, a wet wood, not one of the six.

## Step 2: the switch

With `haul.one_weight` ON:

1. **The pack** reads `things.csv` volume_l x the material's density, for the things with a measured piece (Coder 6,
   reports/world/weights-1). Every other thing keeps its typed weight. The pack screen, the hold-F limit and the sledge's share all
   read the same `CarrySettings.KgOf`, so they agree.
2. **The arms, the drag and the sledge** weigh a piece of wood as it is drawn: the fire's wood and water x (drawn thickness / the
   fire's thickness) squared (`ArmfulSettings.DrawnKg`). One function for every piece, a standard stick or an odd one: a cut log or
   a burnt end counts what is left of it. Stone pieces are drawn as the fire counts them, so they stay.
3. **The hand rock** is drawn 14 x 9 x 12 cm (`ItemRule.Size`; the asset stays 28.8 x 17.6 x 24 cm). It fills its box as the big one
   does: 0.775 l, **2.0 kg**, as before. Still a pack thing.
4. **Not touched:** the fire (its thickness and fuel), the physics bodies' mass, the 500 limit, the 600 top, every stack.

| Thing (pack) | Material, litres | OFF | ON |
|---|---|---|---|
| stick | wood, 2.215 | 2 | 1.1 |
| kindling | wood, 0.396 | 0.5 | 0.2 |
| twig | wood, 0.396 | 1 | 0.2 |
| hand rock (cobble) | rock, 0.775 | 2 | 2.0 |
| flake | rock, 0.083 | 1 | 0.2 |

| Piece (dry, held or dragged) | Fire's mass | ON, as drawn | What changes ON |
|---|---|---|---|
| twig | 0.02 | 0.08 | nothing |
| stick | 0.11 | 1.1 | nothing (the arms count sticks by cost, not kg) |
| branch | 0.63 | 2.5 | at 2 kg or more a piece is carried **alone** (`pieceMaxKg`): one branch at a time |
| split log | 2.1 | 8.6 | already carried alone |
| round | 9.8 | 39 | over the hands' 25 kg (`handsMaxKg`): **dragged** |
| trunk | 39 | 157 | dragged, much slower (below) |

Coder 6 measured the drawn rods at 1.6 % less than a round rod of their size (trunk 154.5, round 38.6, split log 8.4). The code
counts a round rod. The groove a dragged piece ploughs follows kg per metre, so a dragged trunk or round cuts the deepest groove
(12 cm, or as deep as the loose snow).

## Findings

- **Twig:** where the wood rules are off, kindling goes into the pack as "twig". Twig had no weight row, so it weighed 1 kg (the
  table's `otherKg`), not kindling's 0.5. A `twig` row is now in things.csv (1 kg, stack 20, as today; ON 0.2 kg, the kindling piece).
- **At real weights the 500 limit almost never bites.** The first day drops from 315 to 273, and the metal (160) is most of that.
  Only metal and stone blocks (20 each, heavy on purpose) still fill the pack.
- **The fire keeps its mass (a known gap).** A stick weighs 1.1 kg in the pack and the arms but burns as the fire's 0.11 kg (0.28
  with `fire.fat_sticks`). The physics bodies also keep the fire's mass, so a thrown or rolled piece moves as before.

## Three loads, OFF against ON

The pack, of 500. Unchanged things are summed in one number.

| Load | OFF | ON | What moves |
|---|---|---|---|
| **First day** (SYS-CARRY-1.md:75): 40 sticks, 20 kindling, 10 hand rocks, 8 metal, + 45 of the rest | 315 | 273 | sticks 80 -> 44, kindling 10 -> 4, rocks 20 -> 20 |
| the same day, wood rules off (kindling as twig) | 325 | 273 | twig 20 -> 4 |
| **Wood run**: pack 50 sticks + 20 kindling | 110 | 59 | sticks 100 -> 55, kindling 10 -> 4 |
| wood run: the arms | 5 branches (3.1 kg) | 1 branch (2.5 kg) | a branch is carried alone |
| wood run: dragged | trunk 39 kg | trunk 157 kg | the speed below |
| **Raid kit**: 4 rifle mags, 2 injectors, 2 tins, flare, blanket, 10 sticks, 5 kindling, 2 hand rocks | 38.5 | 28.1 | sticks 20 -> 11, kindling 2.5 -> 1 |

**Drag speed** (the walk's share while dragging; Hold's default drag settings, half the weight on the ground, flat):

| Dragged | Firm snow OFF -> ON | 20 cm loose snow OFF -> ON |
|---|---|---|
| trunk | 0.79 -> 0.48 | 0.63 -> 0.30 |
| round (dragged only ON) | (carried) -> 0.79 | (carried) -> 0.63 |
| split log (if dragged) | 0.99 -> 0.94 | 0.97 -> 0.89 |

## Every reader of a weight

| Reader | Reads | ON |
|---|---|---|
| WorldHud.cs:140, the pack screen | `CarrySettings.Weigh` -> `KgOf` | by volume |
| PlaygroundPack (hold F stops at 500, the 600 top) | `KgOf`, `Weigh` | by volume |
| HaulWeight.cs:73 (pack share), :163, :230 (sledge) | `KgOf` | by volume |
| HaulStock.cs:84 `HandRockKg`, `KgNear` | `KgOf` | by volume (hand rock 2.0) |
| PlaygroundPack, PackLoad (Coder 6) | `CarrySettings` | follow it, no edit |
| WoodFireRig `HandsKg`, `CanTake` (the hands' 25 kg) | `HandKg` | as drawn |
| ArmfulSettings cost (`pieceMaxKg`) | `KgOf(piece)` | as drawn |
| WoodFireDrag2: drag only, drag feel, groove | `KgOf(piece)` | as drawn |
| WoodFireRig `DragKg` (PlayLog) | `KgOf(piece)` | as drawn |
| HaulWeight.cs:65 (the haul drag), :560 (the sledge's bulk count) | `KgOf(piece)` | as drawn |
| HaulWeight.cs:138 `StoneCost` (stones in the arms) | `KgOf(piece)` | unchanged (stone) |
| WorldHud.cs:355, the weight shown on a looked-at piece | `KgOf(piece)` | as drawn |
| LoopInventory.cs:78, the one-hand check before the pack | `FireKg(piece)` | **unchanged on purpose**: as drawn, a snow-soaked stick (water over a third of its wood) would pass 1.5 kg and be refused, while the pack counts every stick the same |
| Editor bots and gates (CwProbe, Night1BotP, Night1HandsGate, Night1DragTry, LoopTools) | `KgOf(piece)` | log as drawn |
| WoodFireHold.cs:347, the physics twin's mass | `p.Kg` | unchanged (physics keeps the fire's mass) |
| the fire, its fuel and burn | `p.Kg` | unchanged |

## Things with no real piece: play weight against a proposed real weight

For home to rule. Not changed in the game. The source is the usual weight of the real thing (an estimate, not measured).

| Thing | Play | Proposed | Source |
|---|---|---|---|
| matches | 0 | 0.02 | a box of matches, about 20 g |
| reeds (a bundle) | 0.5 | 0.3 | a hand bundle of dry reeds |
| axe | 5 | 1.5 | a felling axe, 1.3 to 1.8 kg |
| pickaxe | 8 | 3 | a pickaxe, 2.5 to 3.5 kg |
| tin of food | 1 | 0.4 | a 400 g tin |
| bar | 0.5 | 0.1 | a food bar, 50 to 100 g |
| injector | 1 | 0.05 | an auto-injector, about 50 g |
| rifle | 10 | 4 | an assault rifle, 3.5 to 4.5 kg |
| pistol | 4 | 1 | a loaded pistol, about 0.9 kg |
| shotgun | 10 | 3.5 | a pump shotgun, 3 to 4 kg |
| sniper | 15 | 6.5 | a bolt rifle with scope, 5 to 8 kg |
| mg | 25 | 10 | a light machine gun, 8 to 12 kg |
| launcher | 20 | 7 | a shoulder launcher, about 7 kg |
| rifle_mag | 1 | 0.5 | a loaded 30-round mag |
| pistol_mag, mag | 0.5 | 0.25 | a loaded pistol mag |
| sniper_clip | 0.5 | 0.1 | a 5-round clip |
| mg_belt | 5 | 3 | a 100-round belt |
| shotgun_shells | 1 | 1 | a box of 25: already right |
| flare | 1 | 0.3 | a hand flare |
| flashbang | 1 | 0.4 | a stun grenade |
| blanket | 3 | 2 | a wool blanket, 1.5 to 2.5 kg |
| coat | 5 | 2.5 | a winter coat |
| clothes | 10 | 4 | a full set of winter clothes |

Kept as they are (game things, or heavy on purpose by SYS-CARRY-1 section 4): stone block 20, metal 20, scrap, core, component,
powder, mod, officer, shell, mount, coal, burnt.

## The cobble ring with the small stone

`fire.rocks` counts a cobble whose middle is within 1.5 m of a burning piece, up to eight. The count reads only where the stone
lies, not its size, so the small stone counts as the big one did. The stone's block for rolling wood is its new size: a log stops
at a 14 x 9 x 12 cm stone instead of a 29 x 18 x 24 cm one.

**One picture:** the crash world, seed 1, switches `fire.rocks,1` and `haul.one_weight,1`. Press Play and look ahead and to the right
in the first 10 s, before walking 25 m: four loose cobbles lie 2.2 to 3.4 m away, 50 to 130 degrees to the right of where he faces
(`FireRocks.LayAt`). Take one stone and set it by a fire to see it at hand size.

## Proof

- Own tests on 0fba5a6b7 (Fire, FireScene, Items, Inventory, Loop, Core): compile green, switches-list green (18 switches), 497 run,
  2 failed, both mistakes in the new tests (a 1 m test trunk; an empty pairs column read as set), mended in 93fd450d2.
- Sheet dump (no switches) against the joint 348d20092: exactly 7 lines, the six `haul.*_kg_m3` rows gone and the switch
  `haul.one_weight` 0 added.
- Tests: `Items/Tests/OneWeightTests.cs` (the volumes, ON against OFF, the hand rock's size, the fire keeps its mass),
  `Fire/Tests/MaterialsTests.cs` (the six densities, the fire reads them, the sheet has none, a missing row keeps the number),
  `Items/Tests/ThingTableTests.cs` (the materials rows, the twig row).
