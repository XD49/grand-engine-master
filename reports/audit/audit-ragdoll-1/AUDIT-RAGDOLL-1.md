# AUDIT-RAGDOLL-1: what a ragdoll for the new body would take

Read only. Audited: `origin/claude/coder6-freeclimb-0f9443` at `484b29d33` (CLIMB-2 B13), read on 2026-12-23.
Nothing was run: no Unity, no test, no physics trial.
Paths are under `GrandEngine/Assets/_Survival/` unless they start with another folder.
**[J]** marks my judgement or my own arithmetic. Everything else was read in the file named.

---

## Summary (one page)

**There is no ragdoll today.** No file on the branch adds one, and the only joints in code belong to carried wood (`Hold/HoldRig.cs:402`, `Hold/HoldMovers.cs:142`).

### Gaps and risks, worst first

1. **On a 42-60 degree slope he will mostly slide, not roll.** [J] The ground has default friction, which stops holding at about 31 degrees. He will not stop dead, but he may go down like a sack. This is the case the director cares about, and it is the ragdoll's weakest one.
2. **Physics gravity is half the walker's.** The walker falls at 20 m/s² (`Core/ValleySettings.cs:54`), Unity physics at 9.81 (`ProjectSettings/DynamicsManager.asset`, `m_Gravity`). Without a fix he turns floaty the moment he goes limp.
3. **Three scripts write the body every frame, and none has an "off" for this.** They are `Walker`, `MixBody` and `FreeClimber` (section 2).
4. **Fall damage stops working while he is limp.** Both damage rules read the walker (`Move/MoveBody.cs:206-218`, `Anim/Mix/FreeClimb/FreeClimberSlope.cs:162-186`). The ragdoll must hand over the height lost itself.
5. **The two get-up clips are named the wrong way round for us.** "Getting Up Prone" starts lying on his BACK. "Getting Up B" starts lying on his FACE. Picking by file name flips him over in one frame.
6. **The get-ups are long and made for flat ground.** They run 8.3 and 8.6 s as delivered. About 3.5 and 4.5 s of that is the rise. There is none for a slope or for lying on his side.
7. **The camera follows the walker, not the hips**, except in a climb (`Anim/Mix/MixBody.cs:257-268`). The fix is small.
8. **In deep loose snow he would lie under the drawn surface**, because the ground collider is the firm layer below it (`Move/MoveRig.cs:88`).

### What is already in our favour

- The skeleton is ready: all 11 bodies a ragdoll needs can be found by name, and the import settings need no change.
- Climbing already carries the walker with other code, then blends back to the fall. That pattern can be reused.
- The playground has the test ground: a 12 m wall, rock lanes at 40-70 degrees, a health number and a gate for tired falls.
- Cost in frame time should not matter for one body. [J]

### Price [J]

| Step | Days, one coder |
|---|---|
| A. He goes limp in the playground, no getting up | 1 |
| B. Getting up, camera, damage, rifle | 1.5-2 |
| C. Gate and tuning | 0.5-1 |
| **Playground test, total** | **3-4** |
| Later: the one world (deep snow, enemies, death, loose wood) | 2-3 more |
| Later: co-op | not priced, there is no network code yet |

### Worth trying or not

**Yes, but only step A first, and only after the director has seen the clips.**
Step A costs a day and answers the one open question: does he look good going down a slope?
I expect it to be good for **wall falls, deaths and being thrown by a blast**.
I expect it to be weaker than a clip for the **slope tumble**, because sliding is what the physics wants to do there.
I would **not** use it for the flashbang stun: a stunned man sways or drops to a knee, and a clip does that better.
If step A looks like a sack on the 50 and 55 lanes, stop there and keep clips for slopes.

---

## 1. The skeleton

**Bones**
- The body has 41 rig bones, and 34 of them are mapped as Humanoid (`reports/anim/anim1/anim1_import.txt`, "body:" and "bone map:" lines).
- It is drawn as 15 skinned zone meshes, 870 triangles in all (same file).
- `MixBody` already finds its bones by Humanoid name (`Anim/Mix/MixBody.cs:447-472`), so a ragdoll can do the same.

**The 11 bodies needed** (the usual Unity set) [J on shapes and masses, for an 80 kg man]

| Body | Bone (after `mixamorig:`) | Collider | Mass, kg |
|---|---|---|---|
| Pelvis | Hips | box | 14 |
| Chest | Spine1 | box | 22 |
| Head | Head | sphere | 6 |
| Upper arms, 2 | LeftArm, RightArm | capsule | 2.5 each |
| Forearms with hands, 2 | LeftForeArm, RightForeArm | capsule | 2 each |
| Thighs, 2 | LeftUpLeg, RightUpLeg | capsule | 9 each |
| Shins with feet, 2 | LeftLeg, RightLeg | capsule | 5.5 each |

- Each body needs a Rigidbody and a collider.
- Every body except the pelvis needs a CharacterJoint to its parent, so there are 10 joints.
- Each joint needs a twist axis and swing limits. Knees and elbows must bend one way only.
- Spine, neck, shoulders, hands, feet and fingers can stay in the pose they had.

**Do the import settings allow it?** Yes, as they are.
- The rig is Humanoid (`animationType: 3`) and the bones are kept as real objects (`optimizeGameObjects: 0`), in `Art/Characters/Mannequin_v03/Mannequin_v03_zoned.fbx.meta:17,669`. The importer sets both (`Anim/Mix/Editor/MixImport.cs:213-214`).
- The scale is 1 (`.meta:37`).
- The mesh is not readable from code (`isReadable: 0`, `.meta:34`), so collider sizes must come from bone lengths, not from the mesh.
- The meshes keep drawing when the body is far from its root (`updateWhenOffscreen`, `MixImport.cs:522`), so he will not vanish.

**Trap:** do not put the ragdoll in the prefab with Unity's wizard. The import rebuilds and overwrites that prefab each time (`MixImport.cs:514-524`). Build it in code when Play begins.

**Layers:** the project has no layers of its own, and every layer collides with every other (`ProjectSettings/TagManager.asset`, `DynamicsManager.asset` `m_LayerCollisionMatrix`). One new layer is needed, so that the ragdoll ignores the walker's capsule.

---

## 2. Switching to ragdoll and back

**Who owns the body today**

| Owner | What it writes | Where |
|---|---|---|
| `Walker` | the root, every frame, with its own gravity | `Core/Walker.cs:125-181` |
| `Walker` | puts him back on top of the ground if 0.3 m under | `Core/Walker.cs:175-180` |
| `MixBody.Update` | the body's height, and its turn unless `MoveAct.Busy` | `Anim/Mix/MixBody.cs:680`; turn `:570`, `:615` |
| `MixBody.LateUpdate` | feet, torso, thumbs, left hand, rifle | `Anim/Mix/MixBody.cs:683-838` |
| `FreeClimber` | the last word on bones, on the wall and for 1.5 s after it | `Anim/Mix/FreeClimb/FreeClimber.cs:467-482` |

- Root motion is off (`MixBody.cs:446`), so it plays no part.
- `MixBody` holds the body within 0.3 m of the walker's height (`:679`). A limp body under it would be pulled back every frame.

**The design I would use** [J]
1. Keep the 11 physics bodies in a **separate object at the scene root**, not on the real bones.
2. At the switch, copy each bone's place, turn and speed to its physics body.
3. While he is limp, copy the physics pose onto the drawn bones, after every other script has written. `MixBody` has an event for that moment, `AfterPose` (`Anim/Mix/MixBody.cs:251`, `:837`). `FreeClimber` uses it too, so the ragdoll must come after it.
4. Move the walker along with the hips.

Why separate: if the physics bodies hung under the walker, moving the walker would drag them too. The walker has to move, because enemies and the ground code look for the player there (`Swarm/SwarmLife.cs:97`, `Core/GroundChunks.cs:413-417`).

**How to carry the walker.** The climb already does this. It takes the move rules away (`FreeClimber.cs:224`), teleports the walker each frame (`:455`) and gives the rules back (`:368`).
- Do not simply switch the walker off in the one world. That takes him off the list that cold and wind use (`Core/Walker.cs:122-128`), and off the list that keeps ground colliders fresh under him (`GroundChunks.cs:413`).
- `Teleport` turns the capsule off and on each time (`Walker.cs:101-104`). To my knowledge Unity then forgets a pair-by-pair "ignore collision". Use the layer instead. [J]

**What must be frozen meanwhile**

| Thing | How | Ready today? |
|---|---|---|
| Gun, dive, jump | `MoveAct.KnockedUntil` (`Move/MoveAct.cs:37-38`, `:53`; `Loop/GunPlay/LoopGun.cs:448`) | yes |
| Taking a new climbing hold | refused while `MoveAct.Busy` (`FreeClimber.cs:183`) | yes |
| Catching a face in the air | refused only when tired or too fast (`FreeClimberMore.cs:54`) | check for the other cases |
| Ledge climbs (`MixClimber`) | needs a guard | no |
| Walking and turning | rules off, as the climb does | pattern exists |
| Torso, feet and hand writers | `MixBody` stands down only for dead, busy or study (`:687`), and even then still sets the body's height (`:680`) | partly |
| Stamina | stops when the move rules are off, so he would not recover while limp | decide |
| Slope tumble damage | `TumbleStep` must not run (`FreeClimberSlope.cs:162`) | no |
| Carried wood | must be let go (`Hold/HoldRig.cs:418`) | call exists |

**Damage**
- `FallStep` runs only from the walker's step, and forgets the fall if he moves over 3 m in a frame or is `Busy` (`MoveBody.cs:208-209`).
- `TumbleStep` ends when the walker is `Grounded` (`FreeClimberSlope.cs:173`), which means nothing while he is carried.
- So: note the height at the switch, and at rest charge `fall.Hurt(height lost, loose snow)` once (`Move/MoveSettings.cs:132-138`).
- Keep the height rule. Damage from physics hits would differ on every fall and could not be tuned. [J]
- Hold `KnockedUntil` until the walker has taken one step after the return. Otherwise the old rule may count the same fall again. [J]

**Existing knock-down:** the breaker already throws and downs the player with `KnockDown` (`Swarm/SwarmBreaker.cs:338-386`). It tips the whole body by 80 degrees (`:384`). It has the right rules to copy: a fixed down time and a second of protection after (`:340-342`). A ragdoll should replace its look and keep its rules.

---

## 3. Getting up

**The clips.** All five are in Coder 6's worktree only. They were **uncommitted** when I read them, so this may change.
Raw files: `ArtSource/Characters/BaseMesh/v03/mixamo/Singles_14/fall1/`.
Converted: `Anim/Mix/FreeClimb/Clips/*.anim`.
I read facing from the body's turn stored in each converted clip.

| Clip | Length | Starts | Ends | Note |
|---|---|---|---|---|
| Falling Flat Impact | 1.57 s | face down, in the air | face down, flat | still from about 0.7 s |
| Falling To Roll | 2.13 s | upright, in the air | standing | travels about 3.7 m forward |
| **Getting Up B** | 8.60 s | **face DOWN** | standing | lies still to about 1.4 s, up by about 6.0 s |
| **Getting Up Prone** | 8.33 s | **face UP** | standing | lies still to about 2.3 s, up by about 5.7 s |
| Prone Roll | 3.27 s | face down | face down | one sideways turn over 1.1 m |

- The names mislead, so choose by the measured start pose.
- Coder 6 had to convert these files with a special step, because a plain import left the limbs wrong (`Playground/Editor/FreeClimbImport.cs`, `Falls()`, uncommitted). A new clip from the same source will probably need it too. [J]
- Both get-ups need the still start and end cut off. Played 1.3 to 1.5 times faster, the rise is about 2.5-3.5 s. [J]

**Matching the end pose** [J on method]
1. Wait until he is at rest: hips under about 0.3 m/s for 0.4 s, with a time limit.
2. Find the ground under his hips.
3. Read which way his chest points. Up means "Getting Up Prone". Down means "Getting Up B".
4. Turn the root so that the clip's hips-to-head line matches his.
5. Put the walker under the clip's hips with `Teleport`.
6. Start the clip, and blend each bone from its limp turn to the clip over about 0.3-0.4 s.

- `ReleaseClimb` already does the root part: it moves the walker, then eases the body onto it (`MixBody.cs:274-281`, `:721`).
- `FreeClimber` already does the bone part: it stores every joint and blends to the clip (`FreeClimber.cs:487`).
- Both would need a version for a lying body.

**What is missing**
- A get-up from lying on his side. Without it, a side pose must roll to front or back during the blend, and this will show.
- A get-up on a slope. The clips assume flat ground, so on 30 degrees hands and feet will float or sink.
- A rule for coming to rest where he cannot stand. Rock slides him from 42 degrees and snow from 33 (`Move/Settings/MoveSettings.asset:60,62`; the walk cap can stretch these, `MoveBody.cs:123-126`).
- A quick get-up of 1-1.5 s, for use in a fight.
- A landing on his back. We have only the face-down one.

---

## 4. Pack, rifle and the keep-out capsule

**Pack**
- The new body has **no pack**. The search found none under `Anim/Mix/` or `Playground/`, so nothing breaks today.
- When it comes, it should be a box added to the chest body, not a separate loose body. [J]
- It will also change how he lies: with a pack he cannot rest flat on his back, so the face-up get-up will not match. [J]

**Rifle**
- It is a stand-in made of cubes with no colliders (`MixBody.cs:484-500`).
- It is placed each frame at the right hand (`:759`), or on his back by `StowStep` (`:376-388`) and, in a climb, `RifleOnBack` (`FreeClimberRifle.cs:51-82`).
- Both back versions follow the chest and hips, so on his back it will follow a limp body. It will pass through the ground when he lies on it.
- In his hand it will wave about with a limp wrist.
- After a climb it comes back from his back to his hand (`FreeClimberMore.cs:305`). That must be held off while he is limp.
- Cheapest choice: keep it on his back if it was there. If it was in his hand, use the existing drop (`MixBody.cs:508-514`) for death only, and put it on his back otherwise. [J]

**The keep-out capsule**
- `HoldRig` makes a solid capsule on the player, from 0.5 m up to his full height (`Hold/HoldRig.cs:128-135`, `:170-174`, `:221`).
- It ignores the walker's capsule only (`:135`, `:174`). It would **hit the ragdoll's bodies**.
- It is moved to the walker each physics step (`:649`). The walker follows the hips, so the capsule would sit inside the limp body and push it away without end.
- Fix: put it on a layer that the ragdoll ignores, or turn it off while he is limp.
- The playground has no such capsule, so **the test will not show this fault**. It appears only in the one world.

---

## 5. Camera

- `MixBody` gives the camera its follow point (`MixBody.cs:445`). It is the walker, plus an offset that rides the hips only during a climb or its release (`:257-268`).
- **Fix:** add "is limp" to the `ride` test at `:260`. It then follows the hips with the climb's own softness.
- The hips of a lying man are about 0.1 m up, and the formula takes the standing hip height away (`:264`). The follow point would go about 0.9 m into the ground. Clamp it to the ground. [J]
- The clip-safe camera (`Clip`, on in the playground, `Playground/PlaygroundHost.cs:50`) looks through moving physics bodies (`Core/FollowCameraClip.cs:76`). The ragdoll will not block it.
- The plain camera looks through only the walker itself, plus what a scene names (`Core/FollowCamera.cs:76`, `:82`). There the ragdoll **would** pull it in.
- When he falls, the camera looks ahead downward (`FollowCameraClip.cs:183`). A bouncing body may switch this on and off. Turn it off while limp through `FallLeadOff` (`:123`).
- The camera assumes an upright head (`:137`). Over a lying man it will look slightly high, which is acceptable.
- Never tie the camera's turn to the limp body. Follow a smoothed position only. [J]

---

## 6. Co-op

- There is no network package in the project (`GrandEngine/Packages/manifest.json`), so this is a plan, not a finding.
- `MoveAct.Busy` and `KnockedUntil` are **shared by all players** (`MoveAct.cs:37-38`). In co-op, one player falling would lock every player's gun. This is true today for the breaker's knock-down too.

**Two honest options** [J]

| | Host simulates, clients play the pose | Each machine runs its own, end is snapped |
|---|---|---|
| Sent while limp | hips position and 11 turns, about 60 bytes, 15 times a second: about 1 KB/s | start: pose and speed. End: hips place, facing, front or back, damage |
| Everyone sees the same fall | yes | no, only the same end |
| Feels right to the player who falls | late by the connection delay | at once |
| Main fault | a delay at the start | a visible slide into the true end place |

**My pick:** local ragdolls with a snapped end.
- The host decides the start, the damage and the end place.
- The other machines pull their hips gently toward the host's hips, so that the snap stays small.
- Nothing in the rules may depend on a limb. Only the hips count.
- For the playground test: keep start, end and damage in one small class with no key reading in it. That is all the co-op work worth doing now.

---

## 7. Performance and the world

**Frame time** [J, not measured]
- Eleven bodies and ten joints for one man should cost well under 0.2 ms.
- For scale: our own notes give 0.1-0.2 ms for 542 *sleeping* bodies on the laptop (Lead's memory, `physics-limits-benchmark`). Moving bodies cost more each.
- Limp enemies in a raid are another matter and need their own measurement.

**Physics settings that matter**
- The physics step is 0.02 s (`ProjectSettings/TimeManager.asset`). The bodies need interpolation, or he will stutter at 60 frames.
- The solver runs 6 position and 1 velocity rounds (`DynamicsManager.asset`). Raise this on the ragdoll's own bodies to about 12 and 4, or the joints will stretch on a hard landing. [J]
- From 12 m he lands at 22 m/s with the walker's gravity, which is 0.44 m in one step. Pelvis, chest and head need continuous collision, or they may go through the ground. [J]

**Ground collider**
- The ground is a mesh collider per chunk, 32 by the setting, on a 0.5 m grid (`Core/GroundChunks.cs:73`; `cellSize` and `chunkSize` in the valley settings assets).
- No physics material is set on it, so Unity's default applies: friction 0.6, no bounce. A 0.5 m grid also has edges that can catch a limb.
- Baking one chunk takes 4-5 ms (`GroundChunks.cs:379`), and near chunks are baked for whoever is on the walker list (`:408-420`). The walker must therefore travel with him.

**Snow**
- The collider is the firm layer when `sinkIntoLooseSnow` is on (`Move/MoveRig.cs:80-88`).
- In 0.5 m of loose snow a lying man would be hidden completely.
- Fixes: lift the drawn body by part of the loose depth, or give the bodies drag and lift inside the snow. The rock lanes do not need this.
- Loose snow should also slow him. Physics knows nothing of it today.

**Loose wood** lives in a physics scene of its own (`FireScene/WoodBodies.cs:86-87`). A limp body will pass straight through it.

**Does he roll down 42-60 degrees, or stop dead?** [J, arithmetic only]
- He will **not stop dead**. With friction 0.6 a body slides on anything over 31 degrees.
- He will **mostly slide**. A lying man tips over sideways only past about 58-65 degrees, unless something starts him turning.
- Bumps, a trailing arm and the speed he starts with will turn him at times. That part cannot be predicted from reading.

| Slope, 10 m of height | Speed at the foot, gravity 9.81 | Gravity 20 |
|---|---|---|
| 42° | 8 m/s | 12 m/s |
| 50° | 10 m/s | 14 m/s |
| 60° | 11 m/s | 16 m/s |

- The walker's own slide stops at 9 m/s (`Move/Settings/MoveSettings.asset:66`). The ragdoll would beat it, so it needs a speed limit.
- To make him tumble: give a push and a spin at the switch, lower the friction of his limbs, and keep adding a little spin while he moves. This is a cheat, and it is normal.
- The Prone Roll clip has the opposite problem. It rolls 1.1 m in 3.3 s, about 0.3 m/s, so at slide speed it must be played many times faster or it will skate.

---

## 8. The smallest playground test

**Step A, 1 day: he goes limp.** Stop here and show it.
- Key: go limp now, wherever he is.
- Switch: "out of stamina = ragdoll", beside the existing `tiredTumbles` toggle (`Playground/PlaygroundFreeClimb.cs:199`).
- A lane key puts him back. No getting up.
- Sliders: gravity, friction, start spin, joint stiffness, top speed.
- Show: the 12 m wall (`PlaygroundFreeClimb.cs:70`) and the 45, 50, 55 and 60 rock lanes (`PlaygroundHost.cs:165`).

**Step B, 1.5-2 days: he comes back.** Rest test, front or back, get-up, camera, damage once, rifle.

**Step C, 0.5-1 day: the gate.** Extend the `tired` part (`Playground/Editor/FreeClimbGateMore.cs:79-157`):
- always up again within a time limit,
- never under the ground,
- damage charged once and equal to the height rule,
- no bone jumping more than a set distance in a frame at either switch.

**Files**

| File | Change | Shared with the game? |
|---|---|---|
| new `Anim/Mix/Ragdoll/MixRagdoll.cs` | builds the bodies, switches, copies the pose, gets up | new |
| new `Playground/PlaygroundRagdoll.cs` | key, switch, sliders, health hook | playground only |
| `Anim/Mix/MixBody.cs` | an "is limp" flag at `:260`, `:646`, `:680`, `:687` | yes |
| `Anim/Mix/FreeClimb/FreeClimber.cs`, `FreeClimberSlope.cs` | call it at `:148` and `:153`, stand down while limp | yes |
| `Anim/Mix/Editor/MixImport.cs` | add the two get-up states to the controller | editor |
| `Playground/Editor/FreeClimbGateMore.cs` | gate | editor |

- `Walker.cs`, `FollowCamera.cs` and `MoveBody.cs` can stay untouched for the test.
- **Coder 6 is working in these climb files now.** Start after their fall clips are committed, and preferably give it to them.

**The three most likely ways it looks bad** [J]
1. **The sack.** He slides down the slope in one stiff or floppy lump. Causes: friction, no spin, half gravity.
2. **The snap.** He jerks at the moment he starts to get up, because he lies on his side, on a slope, or twisted.
3. **The rag.** Arms and legs flap and joints stretch, and he seems to weigh nothing. That fights the heavy, loaded movement the director asked for. The cure is stiff joints that keep part of the pose, not a fully loose body.

---

## Follow-ups seen on the way (not fixed)

1. **The tired slope tumble does no damage outside the playground.** The game's health listens to `MoveBody.Fell` (`Camp/FallHurt.cs:35`). The new `Tumbled` event has only the playground as a listener (`PlaygroundFreeClimb.cs:44`). Wire it when the climb goes into the one world.
2. **`MoveAct.Busy` is shared by all players.** See section 6.

## What I did not check

- Nothing was run, so every physics statement is arithmetic or experience.
- I did not watch the clips. Facing and timing come from the numbers in the converted files.
- I read the branch at `484b29d33` and the uncommitted clip files as they were on 2026-12-23.
