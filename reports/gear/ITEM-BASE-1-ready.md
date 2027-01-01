# ITEM-BASE-1: ready to land (prepared before the joint-17 tip)

Coder 6, 1 Jan 2027. Branch `survival/item-base-1`, from 34bb042aa (joint-16 final + co-op step 1, already taken). Landing 1 is the first commit, alone. The item base is the three after it.
**Not run in Unity.** Compiled with Unity's own compiler. The new tests ran outside the editor.

## Weak points first
1. Nothing in play reads the new tables yet. The gun still fires the old numbers. That is the work after the tip.
2. The item base adds 10 tables and 15 rows in `things.csv`. They load at every start, also with the switch off. Nothing gives or lays the new things.
3. Stand-in numbers, mine: spread 0.5 / 4 / 0.1 degrees, the long rifle's full damage to 60 m, the burst 30% tighter and its rounds twice as close together, half damage at 60 m (rifle) and 120 m (long rifle), 30% tighter and 50% farther with the long barrel, the weights and stacks of the 15 new things, the four tint colours, every slider range and its bones.
4. Hair 1 and 2 and face 1 and 2 are placeholders. Art's pick has not come. The model names in `looks.csv` point at nothing yet.
5. **Corrected:** my first report asked how damage falls past the full distance. The first weapon page already says it for the shotgun: full to 8 m, a quarter at 20 m. The table follows that. Only the far ends of the rifle and the long rifle are mine.
6. A slider names bones to scale. Whether the children of a bone must be scaled back is for the rig (Coder 5) and is not in the code.
7. The firing rules are written and tested as plain code (`Trigger.cs`), but the gun does not call them yet. Sounds, kick, bloom and the hand moves of pump and bolt are not in it.
8. `LoopGun.Land` is private, so "the gun doubles only for a target that does not do its own sums" is not proved by a pure test. It needs the gun in Unity.

9. **A fault of mine, found and mended before the push:** the four machine rows in `materials.csv` had a comma in their note. The game would have refused the whole table. Landing 1 now has them right, and the new tests read that table.
10. The damage model (below) is not in the game. No machine reads it. The office's enemy coder builds the same thing in `Swarm/`: one of the two must go, or theirs reads this.

## The damage model (added 1 January, evening)
Two tables and one small class in `_Survival/Machines`. No file of `Swarm/` is touched.
- **`machines.csv`:** one row a machine: health, the stop, the rest after it, the push, its bite, what a kill through the core does.
- **`machine_parts.csv`:** one row for each component and plate: health, what it is made of, what lies behind a plate, what a saved one gives.
- **`Machine`:** takes a hit (damage, kind of harm, place, player, time) and says what it did. It knows no weapon and no number of rounds.
- A hit is damage against health. The core takes double. Nothing passes a whole plate.
- A body hit stops a roller for a moment, then it has a rest in which nothing stops it. Steady fire holds it half of the time. Two players do not hold it longer.
- A core hit also pushes it back, with the same rest.
- A kill through the core loses the core and ruins each other component 1 time in 2. Any other kill ruins nothing. A component he shot off is lost in both.
- The roll at the death comes from one seed of the world, so every player's PC sees the same loot.
- Which place was hit, the blast in the world and the loot on the ground are the caller's work. The class does not do them.

Result with the starting rifle (14 a round): a roller falls to 8 body rounds or 4 core rounds, the Shepherd's body to 24, its chest plate to 21, a charger's plate to 31. These come out of the sum. No row holds them.

## The three guns, near the same
| Damage a second on paper | Rifle | Shotgun | Long rifle |
|---|---|---|---|
| Start, normal magazine | 140 | 139 | 139 |
| Hard magazine | 180 | 178 | 178 |
| Finished build for the first raid, hard magazine | 216 to 243 | 231 | 214 to 232 |
| The two uneven ones | | Double 254 | Plate breaker 182 |

The Double and the Plate breaker are uneven on purpose, as the page says. Level II guns are rows too, all three near 215 with a hard magazine.

## Magazines in the pack
Each kind is a thing with its own stack (`things.csv`) and no cap but the room. `PackMags` loads from the one pack it is given: the kind he chose, else the kind that is in, else the first he has. The big magazine takes two, or one when he has one. The smallest stack goes first.

## Stand-in numbers of the damage model, for the director
| Number | Now | From |
|---|---|---|
| Stop of a roller or patrol machine, and its rest | 0.35 s, 0.35 s | Systems' page |
| Stop of the Shepherd, and its rest | 0.15 s, 0.5 s | Systems' page |
| Push of a core hit (roller, patrol machine) | 0.5 m | Systems' page |
| Shepherd halts when a plate breaks | 0.4 s | Systems' page |
| A component takes | 1.5 times | Systems' page |
| A bullet on a plate does | 0.35 of its damage | Systems' page |
| Plate cracker on a plate, on a component | 1.5 times, 2 times | Systems' page |
| Health of a head or leg motor | 30 | Systems' page |
| Health of the Shepherd's parts | 40, walk drive 60 | Systems' page |
| Shepherd's plates | 40 to 100 each | Systems' page |
| A core kill ruins each component | 1 in 2 | Systems' page |
| Blast of a core kill | 20 within 2 m | Systems' page |
| A saved component works: core, lens, leg motor of a roller | 1 in 10, 1 in 12, 1 in 3 | Systems' page |
| Shepherd: power cell, chip, moving part | 1 in 4, 1 in 3, 3 in 5 | older page; I matched them to its new parts |
| Each whole plate of a dead Shepherd gives | 1 metal | mine |
| Patrol machine: same stop, push and loot as a roller | | mine |
| Charger's core kill | as the others | mine |
| Base damage of Shotgun II and Long rifle II | 109 to 117, 135 to 162 | mine: 1.35 times level one |

## What is in it
- **Weapons, magazines, mods, bonuses:** one row each. `weapons.csv` has the three guns, the Rifle II of the ladder and the other two at level II. `mods.csv` has the nine mods in one pool. `bonuses.csv` is empty.
- **No mod needs its own code word any more.** All nine are numbers, plus one cell for the kind of harm (plate cracker: blast). The plan said four would need a word. "The core takes no double" comes by itself, as the core's blast share is 1.
- **`gun_builds.csv`:** the nine builds with the numbers of the page. Only the tests read it.
- **Ids:** a weapon row keeps the id its thing has today (`rifle`, `shotgun`, `sniper`), as the magazine does. So the code and saves that say "rifle" stay true. The spec wrote `rifle_1`.
- **`ThingId`:** the store's own number (`KeptId`: grown from the seed, or made by the world or by a player) and the world's number, as text.
- **`Weapon`:** row, id, rarity, bonuses, mods by slot, loaded kind, rounds left, wanted kind, dropped for. Its save is one line of text. What this build does not know in it is kept.
- **`Trigger` and `Shot`:** when a gun fires and what each pellet does. It knows no weapon type: burst, two shells, pellets, piercing and the fall over distance all come from the rows.
  - Held, every gun goes on firing at its own rate. Pressing faster gains nothing. That is my pick for the shotgun and the long rifle.
  - A burst once begun fires all three. A reload or a swap ends it.
  - One seed from the world makes one shot, so every player's PC gets the same pellets and damage.
- **`Looks`:** suit, body, hair, face, five sliders, one for each player (`Players.PartsOf(n).Of<Looks>()`). Looks only.

| The world's | One player's |
|---|---|
| the rows | the weapons, mods and magazines he carries |
| the making of ids | which magazine he wants next |
| the draw of each hit's damage | his looks |
| a weapon on the ground or in a box | |

## The tests (80 new for the item base, 2 for landing 1: all pass, outside the editor)
Rows load and name only what is there. Ids are unique over all tables. Every mod is tried in every weapon. All nine builds reach the page's shot, shots a second, percent and damage in one magazine. The ladder gives 14, 18, 22.5, 26.9, 34.9 and 8 a second. A pack with three modded guns, magazines and a loose mod is saved and loaded place by place. Two wrong cells and three wrong lines in the firing code, put in on purpose, each turned tests red.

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
| `Tables/things.csv` | office | 15 rows | none |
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
