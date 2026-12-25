# ONE-1 sha 3: pick up, haul, sledge, bench, fire and building pieces on the rig, in the Playground

## Gaps and cons first
1. **The walker gate with the world's rigs in is not clean: 453 red against 55.** 377 of the new lines are one kind, "ends inside the shape". The same gate without the world's rigs gives the same 55 lines as before. So the body did not change; something of the world is met by the gate's own end check. Not traced yet. It is the first item of the walker-red sorting job. List: `sha3/world_on_walker_free_climb_off_red.txt`.
2. **The other body gates were not run with the world in** (walker with free climb on, climb gate, Two Plays, Pack, Food, rig gate). I stopped that run when the sleeper job came first.
3. **The body gates are run on the Playground without the world's rigs** (`PG_BARE=1` when the scene is made). That is how 55 / 67 / 20 hold. It is a second way to build the scene, so it is a gap until the world-on numbers match.
4. **The last bare run is older than two late changes** (the climb rays skip the hold's keep-out capsule; the 2.2 m ledge step in the new gate). The skip does nothing when no world rig is in the scene, but that is my reading, not a run. A bare rerun goes with the next gate run.
5. **Two packs in the Playground** (the world's inventory and PlaygroundPack both read F, Q, Tab, 1-0). Coder 6 joins them on top of this sha.
6. **WorldHud and PlaygroundHud both fill the same HudState in the Playground.** Coder 6's job as well.
7. **Keys that clash with the world in:** C (back to start) and the digit lanes are off when the world is in. N, [ ], Home and backquote are not checked.
8. **The rig gate still drives the walker, not real keys** (Checker note 1). The new world gate does use real keys; the rig gate does not.
9. **PlayerCount misses a vehicle's own camera and a body drawn another way** (Checker note 2). To close before sha 7.
10. **The breaker fix 37a1c3e91 is not on this branch** (Checker note 4). It arrives with Coder 3's work on survival/sleeper-1.
11. **Shared files I touched** (not mine alone): `Core/FollowCamera.cs` (one switch, off by default), `Anim/Mix/LedgeFind.cs` (a skip list, empty by default), `Loop/LoopRig.cs` (camera clip left alone under a PlayerRig), `Loop/BuildPlay/BuildPlayRules.cs` and `Loop/Editor/BuildPlayTools.cs` (the piles behind an interface), `Loop/Editor/GateInput.cs` (test helper), `Playground/PlaygroundHost.cs`.
12. **Overlap with Coder 6** is expected in both Playground asmdefs. I did not touch `PlaygroundFreeClimb.cs`.
13. **Thrown flare and flashbang: no code exists.** Not built.
14. **Gate runs stalled twice on Unity start-up dialogs** ("Scene Backup Detected", "Corrupted Library Detected") after a killed run. My runs now answer their own dialogs. One asset worker of my project (PID 6124) could not be stopped.

## What exists now
- `Playground/PlaygroundWorld.cs`: the world's rigs in the Playground on the one player: wood, hold, haul, sledge, bench, fire, grid building. Day held at noon, cold held, axe and 5 matches, piles refilled.
- `Rig/PlayerRig.cs`: the hands-full rule. With wood in his arms or a log on the rope a climb is refused with one short line ("put the wood down to climb" / "let go of the rope to climb"). It reads the 42 deg limit; the value is not changed.
- `Rig/PlayerRig.NotTheWorld(collider)`: a collider that follows him without being his child is not taken for the world by the climbs. Found because the hold's "body keep-out" capsule made the walker gate read about 1 m "inside the shape" (971 red before the fix).
- `Core/FollowCamera.AimFromView`: the aim ray starts at the camera under the rig (it was 1.3 m off).
- `Loop/Editor/PlaygroundWorldGate.cs` (new, by real keys, windowed), `Loop/Editor/PlaygroundCarryGate.cs` (new).
- `PG_BARE=1`: the Playground without the world's rigs, for the body gates.

## Gates
| Gate | sha 2 | sha 3 |
|---|---|---|
| Compile | 0 errors | 0 errors |
| Playground world gate (new, real keys) | - | pass: log taken and hauled, climb refused with wood, climb with free hands, 2.2 m ledge, sledge made, roped, loaded, pulled, match, fire fed, slab, wall set and taken back, one player counted before and after |
| Playground carry gate (new) | - | pass |
| Pad carry gate (build pad, shared pile code) | pass | pass |
| Walker gate, free climb off, bare | 55 red | 55 red, the same lines |
| Walker gate, free climb on, bare | 67 red | 67 red, the same lines |
| Climb gate, bare | 20 red | 20 red, the same lines |
| Two Plays, Pack, Food, bare | pass | pass |
| Player rig gate, bare | pass | pass, 10 waiting lines |
| Walker gate, free climb off, world in | - | **453 red** (gap 1) |

Outputs are saved in `reports/one1/sha3/` (Checker note 3). Stills: `reports/loop/pgw_1_log_taken.png`, `pgw_3_sledge_on_the_rope.png`, `pgw_4_fire_fed.png`, `pgw_5_wall_piece.png`.

## Not run in sha 3
- Walker (free climb on), climb, Two Plays, Pack, Food, rig gate with the world in (gap 2).
- Anim bench gate, siege, raid, life, floor, stair, gun and crash gates: untouched scenes.
- EditMode tests.

## Waiting lines
The same as sha 2: the HUD lines stay red on purpose until sha 5; the drawer count (20) is information only.
