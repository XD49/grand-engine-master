# ONE-1 sha 2: PlayerRig in the Playground

## What exists now
- `Assets/_Survival/Rig/PlayerRig.cs`: the one builder. `Build` makes the camera, the walker and the keys. `World` gives the ground. `Enter` stands him at a place and, the first time, makes the body, its climbs and the free climb. `Ride(seat, pose)` / `EndRide(place, yaw)` / `Riding` are there for the vehicle.
- `Assets/_Survival/Rig/Resources/PlayerRigSettings.asset`: the one settings asset. Walk and camera numbers by value (copied once from Settings/ValleySettings.asset; the gate checks they are equal). It names MoveSettings, MixSettings and FreeClimbSettings.
- `Assets/_Survival/Rig/PlayerCount.cs`: the one-player one-HUD count, callable from any gate in any scene.
- `Playground/Editor/PlayerRigGate.cs`: the gate (result: reports/one1/player_rig_gate.txt).
- `PlaygroundHost` builds no player of its own; its Player, Camera, Input, Mix, Climber read from the rig. `PlaygroundFreeClimb` reads the rig's free climb. The M key is removed (the toggle stays in the panel).

## Gates (same PC, after the change)
| Gate | sha 1 | sha 2 |
|---|---|---|
| Compile | 0 errors | 0 errors |
| Walker gate, free climb off | 55 red | 55 red, the same 55 lines |
| Walker gate, free climb on | 67 red | 67 red, the same 67 lines |
| Climb gate | 20 red | 20 red, the same 20 lines |
| Two Plays (Twice) | pass | pass |
| Pack | pass | pass |
| Food | pass | pass |
| Player rig gate (new) | - | pass: every player line green, 10 waiting lines |

Every red line above is named in ONE-1_sha1_red_lines.md; none is new.

## Not run in sha 2
- Anim bench gate: it uses its own host (MixPlayHost), which this sha does not touch. Its 21 red lines stand as listed.
- Siege, raid, life, floor, stair, gun and crash gates: their scenes are not on the rig yet (shas 4, 6, 7).
- EditMode tests: not rerun.

## Waiting lines (red on purpose, each named)
Waiting for sha 5 (HUD):
1. 0 GameHud, must be 1.
2. Canvas "Inventory (PLAY-INV-1)".
3. OnGUI FreeClimbLine (stamina line).
4. OnGUI PlaygroundFood (food row, injector, sliders).
5. OnGUI PlaygroundPack.
6. OnGUI PlaygroundFreeClimb (gear line, key help, health, sliders).
7. OnGUI PlaygroundHost (readout).
8. OnGUI MoveRig (help text).
9. OnGUI FloorTune (tuning panel).
Waiting for sha 4:
10. The count after death and respawn: the Playground has no death yet.

## Gaps
- The vehicle count uses the rig's own Ride / EndRide with a test seat. Coder 4's real vehicle is not on this branch until sha 7.
- No sitting clips exist: riding, he is carried as he stands. "straddle" and "sit" are stored, not animated.
- `IRideBody` lives in Coder 4's Vehicle assembly; the rig has the same three members but cannot name the interface until the join.
- The count finds drawers by "has OnGUI and is enabled". A script that returns early inside OnGUI is still listed; the mark for allowed debug drawing comes with sha 5 (asked Coder 6 for OldHud's name).
- ValleySettings.walker and .camera still exist and other scenes still read them. From now the Playground reads only PlayerRigSettings; a change in ValleySettings no longer reaches the Playground, and the gate goes red if the two differ.
- PlaygroundHost's `camClip` field is gone (it is on the settings asset now); nothing else read it.
