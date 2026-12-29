# WEIGHTS-1: the volume and the mass of every wood and stone piece

Branch `survival/haul-weight-1`. Measured in the play world, seed 1, 29 Dec, from the meshes the game draws. **No mass was changed.** The same numbers as a table: `weights.csv`.

## Read first

1. **All wood he sees is too light, not only the stick.** The play world draws every wood piece twice as thick as the fire counts it (`sizeCWood: 2`, `LoopScene/Settings/LoopTerrainSettings.asset:18`). Thickness counts twice in volume, so wood as drawn is 127 kg/m3 instead of 500.
2. **1.6x is on thickness only, the length stays.** Volume grows 2.56 times. The stick and the kindling as drawn are then 50 kg/m3.
3. **The hand rock has the largest gap in the pack.** It is drawn 29 x 18 x 24 cm. That is 6.2 litres, and in stone 16 kg. The pack says 2 kg.
4. **The river rock is right:** 24.5 kg, 2670 kg/m3.
5. **I reported something wrong before.** The 1.6x did nothing to sticks and kindling in the play world until today, only in the playground. It is mended; the code is pushed after its test set. The test now reads the thickness itself: 4.0 cm at 1x, 6.4 cm at 1.6x.

## The table (play world)

"Mass now" is what the fire and the physics use. "Mass by volume" is the volume at 1.6x times 500 (wood) or 2600 (stone).

| Piece | Drawn today | Drawn at 1.6x | Litres today | Litres at 1.6x | Mass now, kg | Density now | Mass by volume, kg | Flag |
|---|---|---|---|---|---|---|---|---|
| Kindling | 2.0 cm x 0.5 m | 3.2 cm x 0.5 m | 0.155 | 0.396 | 0.020 | 127, then 50 | 0.20 | OFF |
| Stick | 4.0 cm x 0.7 m | 6.4 cm x 0.7 m | 0.865 | 2.215 | 0.110 | 127, then 50 | 1.1 | OFF |
| Branch | 8.0 cm x 1.0 m | same | 4.94 | same | 0.63 | 127 | 2.5 | OFF |
| Split log | 22 cm x 0.45 m | same | 16.8 | same | 2.14 | 127 | 8.4 | OFF |
| Trunk | 40 cm x 2.5 m | same | 309 | same | 39.3 | 127 | 155 | OFF |
| Round | 50 cm x 0.4 m | same | 77.3 | same | 9.8 | 127 | 39 | OFF |
| Hand rock (cobble) | 28.8 x 17.6 x 24 cm | same (row is 1) | 6.23 | same | none; pack 2 | 321 by the pack | 16.2 | OFF |
| River rock piece | 24.5 x 24.5 x 30 cm | same | 9.20 | same | 24.5 | 2670 | 24 | right |
| Ore piece | 20 x 20 x 24 cm | same | 4.90 | same | 20.1 | 4100 | 20 (at 4000) | right |
| Flake | 9 x 3 x 6 cm | same | 0.083 | same | none; pack 1 | 12000 by the pack | 0.2 | OFF, too heavy |
| Dead twigs, lying | 4 rods, 1.8 cm x 0.5 m | 2.9 cm x 0.5 m | 0.50 | 1.28 | none | none | 0.64 | no mass |
| Charred bark | 25 x 35 x 4 cm | same | 3.5 | same | none | none | 1.75 | no mass |

- Sizes are the kinds' own. Loose sticks and kindling vary by 20% in length; a felled tree's pieces have their own thickness and length. The density is the same for all of them.
- The river rock and the ore are in the playground only. Their sizes vary by 15%.
- Boughs, reeds and grass are not in the table: boughs are drawn as a solid stand-in blob, so their volume means nothing.
- Edge rocks and boulders cannot be picked up. They are off too: drawn 2.5 times bigger on every axis, with the mass of the small size (121 and 170 kg/m3).
- **The playground differs.** Its wood is not doubled by the land, but the stick is doubled by a rule of its own, so a stick has the same 4.0 and 6.4 cm. A kindling is a bundle there, 4.0 and 6.4 cm. By reading, logs and trunks there are the fire's own size, so about 500 kg/m3.

## Where each number is set

| What | File |
|---|---|
| The fire's thickness and length of each kind | `Fire/WoodFire.cs:282` |
| The mass: round rod x density | `Fire/WoodFire.cs:294` |
| Density by kind; stone counts as two thirds of the rod | `Fire/WoodFire.cs:291` |
| Density rows | `numbers.csv:176` to `178` (`haul.wood_kg_m3` 500, `haul.rock_kg_m3` 2600, `haul.ore_kg_m3` 4000) |
| Body in the physics: takes the fire's mass | `FireScene/WoodBodies.cs:121` |
| Wood drawn 2x | `LoopScene/Settings/LoopTerrainSettings.asset:18` |
| Stick and kindling 1.6x | `numbers.csv`, `drops.stick`, `drops.kindling` |
| Pack weights | `Inventory/Resources/CarrySettings.asset:27` (stick 2), `:30` (kindling 0.5), `:36` (cobble 2); anything not listed is 1. By reading: in the play world a kindling goes into the pack under the old name `twig`, which is not listed, so it weighs 1 there, not 0.5 |
| Hand rock and flake size | `Items/Resources/ItemTable.asset:18` and `:315`; no mass, pack only |
| River rock size | `Playground/HaulYard.cs:84` |

Paths are under `GrandEngine/Assets/_Survival/`.

## What it does to the fire

Run in the game's own fire, dry, no wind, lit all at once. Times are play seconds, per stick.

| Stick | Kg | Flame, 4 together | Hot, 4 together | Strongest heat | All heat | Alone |
|---|---|---|---|---|---|---|
| Today, the fire counts 2 cm | 0.11 | 223 s | 443 s | 3.0 kW | 539 kJ | flames 557 s |
| Mass x2.56, thickness left | 0.28 | **223 s** | 443 s | 7.7 kW | 1379 kJ | flames 557 s |
| Mass x2.56 through thickness (3.2 cm) | 0.28 | 473 s | 939 s | 3.6 kW | 1379 kJ | flames 718 s |
| Mass as drawn, thickness left | 1.13 | **223 s** | 443 s | **30.9 kW** | 5517 kJ | flames 557 s |
| Mass as drawn, through thickness (6.4 cm) | 1.13 | 1433 s | 2848 s | 4.8 kW | 5517 kJ | **no flame, it only glows** |

- **Burn time follows the thickness, not the mass.** More mass alone burns in the same time, only hotter.
- **If the 1.6x goes into the fire's thickness, a stick flames 2.1 times as long** and gives 2.6 times the heat.
- **If the fire counts the full drawn stick, it flames 6.4 times as long** and gives 10 times the heat. A single stick then no longer holds a flame, so it is no torch.
- By reading: a match lights wood up to 1.5 cm (`Fire/WoodFire.cs:118`). Kindling is 1 cm in the fire today. At 1.6 cm or 3.2 cm a match no longer lights it.

## What the office should watch

- One weight by volume makes a stick lighter in the pack (2 to 1.1 kg) and a hand rock 8 times heavier (2 to 16 kg). A full stack of 50 rocks would be 810 kg, over the pack's 500.
- **My pick for the hand rock: draw it smaller.** About 14 x 9 x 12 cm is 0.77 litres and 2 kg of real stone.
- **My pick for wood: one weight from the volume for pack, arms and sledge, and the fire keeps its own thickness and its own fuel mass until the director has chosen how long a stick should burn.** Otherwise the fire he has locked changes the same day.
- A trunk would go from 39 to 155 kg, which changes the drag and the sledge.

## How it was measured

`HudGate.Weights` (`Hud/Editor/HudWeights.cs`) loads the play world, adds up the volume of the drawn meshes, reads the masses and runs the burns. The drawn rods are not perfectly round, so they hold 1.6% less than a true round rod.
