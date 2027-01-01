# ITEM-BASE-1: ready to land (prepared before the joint-17 tip)

Coder 6, 1 Jan 2027. Local branch `survival/item-base-1`, from 34bb042aa (joint-16 final + co-op step 1, already taken). Two commits: landing 1, then the item base.
**Not run in Unity.** Compiled with Unity's own compiler. The new tests ran outside the editor.

## Weak points first
1. Nothing in play reads the new tables yet. The gun still fires the old numbers. That is the work after the tip.
2. The item base adds 8 tables and 13 rows in `things.csv`. They load at every start, also with the switch off. Nothing gives or lays the new things.
3. Stand-in numbers, mine: full damage to 30 / 8 / 60 m, spread 0.5 / 4 / 0.1 degrees, 30% tighter and 50% farther with the long barrel, the weights and stacks of the 13 new things, the four tint colours, every slider range and its bones.
4. Hair 1 and 2 and face 1 and 2 are placeholders. Art's pick has not come. The model names in `looks.csv` point at nothing yet.
5. What happens past the full-damage distance is not decided anywhere I read. The table has only the distance.
6. A slider names bones to scale. Whether the children of a bone must be scaled back is for the rig (Coder 5) and is not in the code.
7. Three things a shot needs are numbers in the tables but have no firing code yet: three rounds a pull, two shells a pull, and going on through a body. Pellets and the long rifle's bolt need it too.
8. `LoopGun.Land` is private, so "the gun doubles only for a target that does not do its own sums" is not proved by a pure test. It needs the gun in Unity.

## What is in it
- **Weapons, magazines, mods, bonuses:** one row each. `weapons.csv` has the three guns and the Rifle II of the ladder. `mods.csv` has the nine mods in one pool. `bonuses.csv` is empty.
- **No mod needs its own code word any more.** All nine are numbers, plus one cell for the kind of harm (plate cracker: blast). The plan said four would need a word. "The core takes no double" comes by itself, as the core's blast share is 1.
- **`gun_builds.csv`:** the nine builds with the numbers of the page. Only the tests read it.
- **Ids:** a weapon row keeps the id its thing has today (`rifle`, `shotgun`, `sniper`), as the magazine does. So the code and saves that say "rifle" stay true. The spec wrote `rifle_1`.
- **`ThingId`:** the store's own number (`KeptId`: grown from the seed, or made by the world or by a player) and the world's number, as text.
- **`Weapon`:** row, id, rarity, bonuses, mods by slot, loaded kind, rounds left, wanted kind, dropped for. Its save is one line of text. What this build does not know in it is kept.
- **`Looks`:** suit, body, hair, face, five sliders, one for each player (`Players.PartsOf(n).Of<Looks>()`). Looks only.

| The world's | One player's |
|---|---|
| the rows | the weapons, mods and magazines he carries |
| the making of ids | which magazine he wants next |
| the draw of each hit's damage | his looks |
| a weapon on the ground or in a box | |

## The tests (38 new for the item base, 2 for landing 1: all pass, outside the editor)
Rows load and name only what is there. Ids are unique over all tables. Every mod is tried in every weapon. All nine builds reach the page's shot, shots a second, percent and damage in one magazine. The ladder gives 14, 18, 22.5, 26.9, 34.9 and 8 a second. A pack with three modded guns, magazines and a loose mod is saved and loaded place by place. Two wrong cells, put in on purpose, each turned tests red.

"Damage in one magazine" on the page counts one magazine out of the pack. A gun with the big magazine loads two, so it holds twice that.

## Every existing file the landing touches

"Waiting" = a branch on the server, not in joint-16, that changes the same file (looked at 1 Jan, about 20:00).

| File | Owner | What | Waiting |
|---|---|---|---|
| **Landing 1 (written)** | | | |
| `Core/IHit.cs` | Coder 4, gatekeeper | the hit that names the player; `OwnSums` | none |
| `Loop/GunPlay/LoopGun.cs` | Coder 5 | four places: the doubling, the player at three calls | tree-health-1 (two lines near by, not the same ones) |
| `CrashWatch/CrashWatchPatrol.cs` | Coder 3 | one line: the axe names "cut" and the player | enemy-17, patrol-player-3, patrol-map-1, map-read-1, trunk-map-1, sleeper-map-1 (other lines in enemy-17; the rest not read) |
| `Tables/materials.csv` | office | four rows at the end | **tree-health-1 adds a row at the same place: a sure clash, keep both** |
| **Item base (written)** | | | |
| `Tables/things.csv` | office | 13 rows at the end | none |
| **Still to write on the tip** | | | |
| `Loop/GunPlay/LoopGun.cs` | Coder 5 | numbers, damage, rounds and reload from the `Weapon`; no own count of magazines | tree-health-1 |
| `Loop/GunPlay/LoopSheetRows.cs` | Coder 5 | the four `rifle.*` rows are not read with the switch on | none |
| `Loop/Wear/ThingState.cs`, `WornGear.cs`, `Tables/wear.csv` | Coder 5 | a `Weapon` on the `GearThing`, its save words, all weapon rows in both weapon places | joint-17-coder5, worn-by-hand-17, wake-ground-1, **death-body-1 (has its own, older copy)** |
| `CrashWatch/CrashWatchWornRifle.cs` | Coder 3, written by Coder 5 | rounds from the `Weapon` instead of `Frames[3].Mag` | joint-17-coder5, worn-by-hand-17, wake-ground-1 |
| `CrashWatch/CrashWatchMags.cs` | Coder 3 | no mirror between pack and gun; the stack from `things.csv` (today `magStack` in the settings overrules it) | the same three |
| `CrashWatch/CrashWatchSearch.cs` | Coder 3 | the top-up of 6 | the same three |
| `Hud/World/WorldHud.cs` | Coder 6 | rounds and magazines on the right | the same three, tree-health-1 |
| `Hud/World/CarriedSave.cs` | Coder 6 | one player block more: his looks | none |
| `Loop/StorageBox.cs` | Coder 5 | only if `ThingState` is not enough | the same three, death-body-1 |
| `Loop/Grid/GridBuild.cs` | office | the ammo box keeps which kind, not a count (before the hard magazine is in the world) | none |
| `Rig/PlayerRig.cs`, `Anim/Mix/MixBody.cs` | Coder 5 | show the looks: tint, hair, face, bones | joint-17-coder5, wake-ground-1 (`PlayerRig.cs`; `MixBody.cs` not looked at) |
| `Balance/numbers.csv`, `reports/gate/SWITCHES.md` | everyone adds | the switch `gear.items`, OFF | many branches add rows |
| `Core/Tests/player_debt.csv` | Coder 6 | counted again after the merge | none |

`LoopInventory.cs` is not on the list: a weapon goes through the calls it has after WORN-BY-HAND-1. I check that on the tip.

## For the Lead to settle
- Past the full-damage distance: my pick is half damage at twice the distance, in a straight line, and never less than half.
