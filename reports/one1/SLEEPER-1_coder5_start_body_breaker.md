# SLEEPER-1, Coder 5: the one start, the new body in the crash world, Life gate F

Branch `survival/one-1`. To the Checker and the Lead together. Gaps first.

## The start line (item 1)

- In Unity: menu **GE > Play the sleeper world**.
- From a command line: `Unity.exe -projectPath GrandEngine -executeMethod GE.Survival.Loop.EditorTools.SleeperStart.Play`

It opens `Survival_Loop` and starts Play with the switches on for that Play only. No asset is changed. The switches go off again when Play stops.

## Gaps and cons

1. **The light and the gaze do not come on yet on this branch.** The start line throws 2 of 4 switches here: the one player and the crash world. The other two (`WatchBeamRig.ForceOn`, `GazeRig.ForceOn`) live on Coder 3's branch. The start line finds them by name, so they come on by themselves once that code is merged. I have not run it with them. The log says `NOT ON THIS BRANCH` for each missing one.
2. **No sleeper stands in the crash world yet.** This start gives the crash, the one player, the new body and the rifle. The sleeper itself is Coder 3's piece.
3. **The new body does less than the old one in five places.** See the five lines below.
4. **The screen is not one HUD yet.** 17 things draw outside the one HUD in this world (the bar, the snow HUD, the fire HUD, the cold read-out, the test panels). That is sha 5 (Coder 6). The gate lists them as waiting.
5. **The crouch key is my pick: Left Ctrl with no direction held.** Left Ctrl with a direction held is still the dive. C is the match in this world, so C was not free. The key is the director's to change.
6. **I edited `Terrain/TerrainOne.cs`, which is not my file.** One hook, `TerrainOne.PlayerMaker`. With the switch off it builds its own player and camera as before. The old crash gate (switch off) is run again below to show that.
7. **`LoopGun` looks for the old body every frame when there is none.** A small cost. Not fixed (not my file); named for the gun's owner.
8. **The window pauses when it loses focus** ("paused, P to go on"). That is the play log's own rule for human play, not new. The gate runs with `GE_PLAYLOG_TEST=1`, which is the play log's own switch for a test.
9. **The gate turns him to an open way before it walks him.** He wakes facing the crash fire and its boulders. My open-way search found no way that is clear for 12 m, so it used the way behind him, which was clear enough. A better search is owed.
10. **The aim fix is in the body itself, so every scene gets it.** The Playground walker gates are not run again yet with it. That is the next job (the walker reds).
11. **Rifle out of the hands = on his back, always.** With an axe, wood or a bar item in his hands the rifle hangs on his back and is seen there. The old body made the rifle vanish instead.

## What was red and why

| Line | Cause | Now |
|---|---|---|
| Walking and aiming, rifle 73 to 78 deg off the view | The gate walked him into a boulder of the crash fire. At a rock the body turns the rifle away: its own rule. A fault of my gate, not of the body. | Gate walks an open way. |
| Walking and aiming, rifle 24 to 25 deg off, once a step | REAL, mine. The same fault as the Playground line "rifle 24.3 degrees off" of sha 1. The walk clips swing his hips, and the chest, arms and rifle go with them. | FIXED: 0 to 4 deg. While he aims and walks the chest is turned back, so the rifle keeps its standing line. `MixSettings.aimKeep` (1 = on, 0 = as before). |
| Crouch walk 0.4 m in 2 s | The same boulder. | 2.3 m in 2 s on open ground. |
| The gate stood still for ever, clock at 0 | The play log paused the game because the window had no focus. | Gate runs with the play log's test switch. |

## The gate (item 2)

`GE.Survival.Loop.EditorTools.LoopTools.SleeperWorldGate`, windowed, by real keys where a key exists. Last run: PASSED, 0 errors logged.

- One player, one rig, one new body, no old body, one camera, one listener. The free climb is on him.
- The rifle from the crash world is in his hands. The world's rifle model lies where the body holds its rifle (0.0 cm off). Right hand 9 cm from its middle.
- Aiming by the gun's own rule: the body aims, the rifle is 5 deg off the view.
- Left mouse fires: 43 to 36 in the magazine.
- W while aiming: 4.0 m. Rifle off the view every 0.25 s: 5 0 0 2 4 1 0 1 3 4 deg.
- A bar place picked: rifle on his back and seen. Same key again: back in his hands.
- Left Ctrl: crouched, head 1.51 to 0.98 m. W crouched: 2.3 m in 2 s. Left Ctrl again: he stands.
- Stills: `reports/loop/sleeper_1_rifle_in_hands.png`, `sleeper_2_aiming.png`, `sleeper_3_rifle_on_back.png`, `sleeper_4_crouched.png`.

Not gated: reload on the new body, the rifle in the climb, death and waking with the rifle, the axe swing, wood carried, the cases opened by F. Those ran only on the old body's gates.

## The old body still does, the new one does not (five lines)

1. **Frost on the body.** The old body whitens as he gets cold, and the small body figure at the screen edge shows it. The new body has no frost.
2. **Foot prints and the drag groove in the snow.** The old body's feet press the snow and a dragged log leaves a groove from his feet. The new body leaves none in this world.
3. **The flashlight in his hand.** The old body holds the lamp along the crosshair and turns in place to follow it. The new body does not hold the lamp.
4. **The swing shown on the body.** The fist punch and the axe swing turn the old body's arms and chest. Not checked on the new body; I expect it does nothing there.
5. **The gun's own hold poses.** Shouldering, the reload tilt and the pistol and launcher holds were posed on the old body's hand. On the new body only the rifle is carried, by the body's own rifle clips. The pistol and the launcher fall back to a point beside him, with no hand on them. The crash world gives him the rifle only, so he will not see that yet.

## Life gate F (item 3): the cause, and it is older than the join

**The cause:** in round 3 the breaker crashes into the ground itself, at 0 m, again and again. The log line is `BREAKER crashed into a rock (Chunk 2,3 ground) after a 0.0 m charge: stunned 2.5 s`, with Unity's error `Physics.ClosestPoint can only be used with a ... convex MeshCollider` each time. It stands stunned in a loop, so it never runs him down. Then either the swarm kills him in its place ("the machines tore you down") or the breaker winds up at the wrong time.

**The proof from the five runs on the join:**

| Run | F | Breaker crashes into the ground during F |
|---|---|---|
| a | clean, 3 of 3 | 0 |
| xa | clean, 3 of 3 | 0 |
| w | red, round 3 | 5 |
| r | red, round 3 | 8 |
| xb | red, round 3 | 8 |

Every red run has the crash loop. No clean run has it. Always the same ground chunk, always round 3.

**Join or older: older.** `Swarm/SwarmBreaker.cs` and `Core/GroundChunks.cs` are the same on the join as on the raid branch before it (no difference against 14ab78a70). The fault is the one Coder 4 fixed on 12-23 in `37a1c3e91` ("the ground is no longer a rock (it crashed at 0 m on slopes)"): the breaker's box skipped the terrain collider but not the ground chunks' meshes, so on a side slope the hill reaches into the box. That commit is on `survival/env-1` (755fee438). It is not on `survival/one-1`.

**Why 8 of 8 were clean before the join:** not known. The breaker's place in round 3 depends on where the first two rounds leave it, so a small change in timing puts it on the side slope or not. I did not prove that part.

**What the director will meet in the raid without the fix:** a breaker that stands on a side slope, whines, crashes into nothing and stands stunned, over and over.

**What to do:** merge `37a1c3e91` (two lines in `SwarmBreaker.cs`, plus its gate) into `survival/sleeper-1`. It comes with env-1 if Coder 3 merges that. I did not take it into one-1 myself: it is the raid coder's file and the Lead has not settled the env-1 join.
