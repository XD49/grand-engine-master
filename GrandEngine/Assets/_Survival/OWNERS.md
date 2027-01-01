# OWNERS: who holds which code folder

Ruled by the home Lead, 29 Dec 2026 (reversible). Later on 29 Dec (home order REWORK-1, director): Items, Inventory, LoopInventory, LoopCraft and `ItemTable.asset` moved to the office Coder; LoopSwing and the Core camera stay with Coder 5. Coder 2 takes no more work (the laptop is away): its folders moved the same day. Paths are under `GrandEngine/Assets/_Survival/`.

**Rules**
- Only the owner changes a folder. Someone else who needs a change there asks the owner for a call.
- Use a folder through the files in "Ask here". They are the files others use most today, not a finished contract: do not reach deeper, and do not write another folder's fields.
- Anything the director has played and liked does not change through a merge. Such a change lands behind a switch that is OFF.
- `numbers.csv`: everyone may ADD rows for their own folder. Changing an existing row needs that row's owner.

| Folder | Owner | Ask here |
|---|---|---|
| Core | Coder 4 as gatekeeper | `IGroundHost.cs`, `GroundData.cs`, `Walker.cs`, `FKey.cs` |
| Core, camera files | Coder 5 | `FollowCamera.cs` |
| Terrain | Coder 4 | `TerrainOne.cs` |
| World | Coder 4 | `Noise.cs`, `WorldSave.cs` |
| Snow | Coder 4 | `SnowRig.cs`, `Felt.cs` |
| Weather | Coder 4 | `SnowIntensity.cs` |
| One | Coder 4 | `OneRig.cs`, `DayClock.cs` |
| Dig, Dig2 | Coder 4 | `Dig2Rig.cs` |
| Smooth, LoopScene | Coder 4 | |
| Camp | Coder 4 | `FrozenDead.cs` |
| Food | Coder 4 | `FoodRules.cs` |
| Fire | Lead holds, owner named after 1 Jan | `WoodFire.cs`, `Cold.cs` |
| FireScene | Lead holds, owner named after 1 Jan | `WoodFireRig.cs`, `WoodAxe.cs`, `ColdBody.cs`, `NightScene.cs` |
| Haul | Coder 6 | `TrunkRig.cs` |
| Hold | Coder 6 | `HoldPiece.cs` |
| Items | office Coder (REWORK-1, from Coder 6, 29 Dec) | `ItemsRig.cs` |
| Kept | office (KEPT-1, 30 Dec: the one store of kept changes; switch `kept.store`) | `KeptStore.cs`, `KeptSave.cs` |
| WatchBeam | Lead holds, owner named after 1 Jan | |
| CrashWatch, without the sheet reader | Coder 3 | `CrashWatchRig.cs` |
| Thaw (sites in ice and the one thaw rule) | Coder 3 | `ThawWorld.cs` |
| Shepherd (rules only: enemy stats and parts, the patrol's waking, pile, guard wall) | Coder 3 | `PatrolSquad.cs` |
| WatchGaze | Coder 3 | `GazeRig.cs` |
| Anim, Anim/Mix | Coder 5 | `MixBody.cs` |
| Anim/Mix/FreeClimb | Coder 6 | `FreeClimber.cs` |
| Rig | Coder 5 | `PlayerRig.cs` |
| Move | Coder 6 | `MoveAct.cs`, `MoveBody.cs` |
| Inventory | office Coder (REWORK-1, from Coder 6, 29 Dec) | `Inventory.cs`, `InventoryView.cs` |
| Hud | Coder 6 | `OldHud.cs` |
| Playground | Coder 6 | |
| Signals | Enemy Coder (office) until about 7 Jan, then Coder 4 | `Signals.cs` |
| Swarm | office Coder until about 7 Jan, then Coder 4 | `SwarmRig.cs`, `SwarmLife.cs`, `SwarmSleeper.cs` |
| The sheet reader (`CrashWatch/CrashWatchSheet.cs` until SHEET-READER-1 moves it) | office Coder until about 7 Jan, then a home coder | |
| Loop: Grid, BuildPlay | the office (home's mail of 30 Dec: the build system, BUILD-1) | `GridBuild.cs` |
| Loop: LoopWood, LoopHaul, LoopGrip | Coder 6 | |
| Loop: LoopRig, LoopSettings, LoopFeedback | Lead holds, owner named after 1 Jan | |
| Loop: GunPlay | Coder 5 | `LoopGun.cs` |
| Loop: LoopCraft | office Coder (REWORK-1, from Coder 5, 29 Dec) | `LoopCraft.cs` |
| Loop: LoopSwing | Coder 5 | |
| Loop: LoopInventory | office Coder (REWORK-1, from Coder 6, 29 Dec) | `LoopInventory.cs` |
| Loop: WorldPlayer, WorldFeet | Coder 5 | |
| Loop: Siege | office Coder until about 7 Jan, then with Swarm | |
| Loop: IcePlay (parked) | office Coder | |
| Loop: Editor | each file with its part; `GateInput.cs` office Coder | `GateInput.cs` |

**One holder each**
- ProjectSettings and `Survival_Playground.unity`: Coder 3 until the crash rebuild is in.
- `Mannequin_v03.controller`, `MixSettings.asset`: Coder 5. `FreeClimbSettings.asset`, `MoveSettings.asset`: Coder 6. `ItemTable.asset`: office Coder (goes with Items; REWORK-1, 29 Dec).
- The full list and the ten worst tangles: `reports/office/own-map-1/README.md`.

Coder 4's list is long. The home Lead splits it after 1 January.
