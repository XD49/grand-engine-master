# OWNERS: who holds which code folder

Ruled by the home Lead, 29 Dec 2026 (reversible). Paths are under `GrandEngine/Assets/_Survival/`.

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
| Fire | Coder 2 | `WoodFire.cs`, `Cold.cs` |
| FireScene | Coder 2 | `WoodFireRig.cs`, `WoodAxe.cs`, `ColdBody.cs`, `NightScene.cs` |
| Haul | Coder 2 | `TrunkRig.cs` |
| Hold | Coder 2 | `HoldPiece.cs` |
| Items | Coder 2 | `ItemsRig.cs` |
| WatchBeam | Coder 2 | |
| CrashWatch, without the sheet reader | Coder 3 | `CrashWatchRig.cs` |
| WatchGaze | Coder 3 | `GazeRig.cs` |
| Anim, Anim/Mix | Coder 5 | `MixBody.cs` |
| Anim/Mix/FreeClimb | Coder 6 | `FreeClimber.cs` |
| Rig | Coder 5 | `PlayerRig.cs` |
| Move | Coder 6 | `MoveAct.cs`, `MoveBody.cs` |
| Inventory | Coder 6 | `Inventory.cs`, `InventoryView.cs` |
| Hud | Coder 6 | `OldHud.cs` |
| Playground | Coder 6 | |
| Swarm | office Coder until about 7 Jan, then Coder 4 | `SwarmRig.cs`, `SwarmLife.cs`, `SwarmSleeper.cs` |
| The sheet reader (`CrashWatch/CrashWatchSheet.cs` until SHEET-READER-1 moves it) | office Coder until about 7 Jan, then a home coder | |
| Loop: Grid, BuildPlay | Coder 2 | `GridBuild.cs` |
| Loop: LoopWood, LoopHaul, LoopGrip, LoopRig, LoopSettings, LoopFeedback | Coder 2 | |
| Loop: GunPlay | Coder 5 | `LoopGun.cs` |
| Loop: LoopCraft, LoopSwing | Coder 5 | `LoopCraft.cs` |
| Loop: LoopInventory | Coder 6 | `LoopInventory.cs` |
| Loop: WorldPlayer, WorldFeet | Coder 5 | |
| Loop: Siege | office Coder until about 7 Jan, then with Swarm | |
| Loop: IcePlay (parked) | office Coder | |
| Loop: Editor | each file with its part; `GateInput.cs` office Coder | `GateInput.cs` |

**One holder each**
- ProjectSettings and `Survival_Playground.unity`: Coder 3 until the crash rebuild is in.
- `Mannequin_v03.controller`, `MixSettings.asset`: Coder 5. `FreeClimbSettings.asset`, `MoveSettings.asset`: Coder 6. `ItemTable.asset`: Coder 2.
- The full list and the ten worst tangles: `reports/office/own-map-1/README.md`.

Coder 4's list is long. The home Lead splits it after 1 January.
