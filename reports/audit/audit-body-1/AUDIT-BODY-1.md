# AUDIT-BODY-1: bringing the new body into the crash-site start

Read-only audit, 2026-12-23. Nothing under `GrandEngine/` was changed and Unity was not opened. Everything here comes from reading code; nothing was played.

**What was read**

| Branch | Tip |
|---|---|
| `origin/claude/coder6-freeclimb-0f9443` ("c6") | `e8de01020` |
| `origin/claude/coder5-anim-34c05c` ("c5") | `763c9e2b6` |
| `origin/claude/coder3-crash-watcher-460f05` ("c3") | `012166e29` |
| `origin/survival/siege-join` | `28b43617e` |

- All paths start at `GrandEngine/Assets/_Survival/`.
- Line numbers are from c6, except `CrashWatch/` lines, which are from c3.
- c6 moved from `48255a745` to `e8de01020` during the audit. In `GrandEngine/` that changed one default in `FreeClimbSettings.cs`.

---

## Summary (one screen)

**The gaps**

1. **Nothing in the one world creates the new body.** Only files in `Anim/Mix/` and `Playground/` use `MixBody`, `MixClimber` or `FreeClimber`. The code that builds and ticks them is inside the playground's own host (`Playground/PlaygroundHost.cs:78-86`, `:137-141`; `Playground/PlaygroundFreeClimb.cs:23-37`).
2. **The one world has no rifle and no enemies in its scene today.** `LoopGun` appears 0 times in `Survival_Loop.unity` on c6, c3 and siege-join. Only the test-scene makers add it (`Loop/Editor/BuildPlayTools.cs:62`, `Loop/Editor/SiegePlayTools.cs:64`, `Swarm/Editor/SwarmTools.cs:57`). This differs from the brief.
3. **An invisible capsule will get in the way of the climbs.** The wood-holding code keeps a "body keep-out" capsule on the player (`Hold/HoldRig.cs:170-175`, `:649`). The climb code does not ignore it (`Anim/Mix/LedgeFind.cs:40`, `Anim/Mix/MixClimberWorld.cs:47`). The playground has no such capsule, so no playground gate can show this.
4. **The new climbs do not tell the rest of the game that the hands are busy.** `MoveAct.Busy` stays false during them. The axe, the punch, F, Q and later the gun stay live on the wall.
5. **The new body has no carry, axe, search, feed, shiver or torch state,** and leaves no footprints.
6. **The crash start is switched off by default** (`CrashWatch/Resources/CrashWatch/CrashWatchSettings.asset`, `on: 0`).

**The good news**

- Merging is not the problem. c3 and c6 changed no file in common, and a trial merge shows no text conflict. The same is true of c5 and c6.
- siege-join is fully inside c6 (0 commits missing).
- The walker, move rules, stamina, camera class, jump and roll are already the same shared code in both scenes.
- The one world can already jump. It shows no jump because its old body has no jump clip.

**Smallest first step:** one new self-attaching component, off by default, that puts the new body and its climbs on the one world's player. The rifle is hidden. No scene is rebuilt and no other coder's scene file is edited. It must also deal with gap 3. Size: small in code, medium with its proof. See section 6.

---

## 1. How the player is built in each place

### Playground (c6)

- `PlaygroundHost.Awake` builds camera, player, input, ground and body in one method (`Playground/PlaygroundHost.cs:45-91`).
- `PlaygroundFreeClimb` attaches itself after the scene loads, only if a `PlaygroundHost` exists (`Playground/PlaygroundFreeClimb.cs:22-23`).
- `MoveRig` in the scene adds the move rules and `MoveAct` (`Move/MoveRig.cs:96`, `:99`).

### One world (c3 and siege-join)

- `TerrainOne.Awake` builds camera, player and input (`Terrain/TerrainOne.cs:54-86`).
- The scene is made only by an editor tool and is "never edited by hand" (`LoopScene/Editor/LoopSceneTools.cs:27`, `:59-92`).
- `ColdMannequin` adds the old visible body at `Start` (`FireScene/ColdMannequin.cs:37-44`).
- `CrashWatchRig` attaches itself when its switch is on (`CrashWatch/CrashWatchRig.cs:33-43`).
- `CrashWatchRig` does not build a player. It only moves the existing one to the wreck (`CrashWatch/CrashWatchRig.cs:317`).

### Component by component

| Part | Playground | One world | Difference |
|---|---|---|---|
| Walker | `PlaygroundHost.cs:57` | `TerrainOne.cs:70` | Same class. The playground uses the settings asset itself; the one world uses a copy (`TerrainOne.cs:66`). |
| Move rules, `MoveAct` | `MoveRig.cs:96-99` | `MoveRig.cs:96-99` | Same. |
| Visible body | `Mannequin_v03` + `MixBody` (`PlaygroundHost.cs:81-83`) | `ColdMannequin` → `AnimRig` → `BodyRig` + `HandAim` (`ColdMannequin.cs:41`; `Anim/AnimRig.cs:42-55`, `:64-85`) | **Different body and different code.** |
| Ledge climbs | `MixClimber`, `World = true` (`PlaygroundHost.cs:84`) | `MoveAct.Climb`, 0.35-1.1 m, no clip (`Move/MoveAct.cs:20-21`) | **Missing in the one world.** |
| Slope and gear climbs | `FreeClimber` (`PlaygroundFreeClimb.cs:30-33`) | none | **Missing in the one world.** |
| Jump | `MoveAct.Jump` plus a clip (`Anim/Mix/MixBody.cs:625-626`, `:649`) | `MoveAct.Jump`, no clip (`MoveAct.cs:26-27`) | Same jump, no picture. |
| Dodge | Roll clip (`MixBody.cs:535-539`, `:561-564`) | The body is tipped over (`MoveAct.cs:162`) | Same key, different look and timing. |
| Camera | `FollowCamera`, `new CamClip()` (`PlaygroundHost.cs:50`) | `FollowCamera`, clip from `LoopSettings` (`Loop/LoopRig.cs:62`) | Same class, two sources of values. |
| Camera follow point | `MixBody` sets `Follow` and `FallLeadOff` (`MixBody.cs:445`) | not set | New in the one world. |
| Which way he faces | Always the camera's way; he side-steps (`MixBody.cs:576-615`) | The way he walks, turned by `HandAim` (`ColdMannequin.cs:98-100`) | **Visible change.** |
| Ground | `PlaygroundCourse` through `GroundChunks` (`PlaygroundHost.cs:68-72`) | Generated land through `GroundChunks` (`Core/GroundChunks.cs:73`, `:119`) | Same class, so both count as terrain for climbing (`LedgeFind.cs:41`). |
| Cold, health, bars | none | `ColdBody`, night bars (`FireScene/Night/NightHealth.cs:116`) | One world only. |
| Fall damage | none | `FallHurt` (`Camp/LoopSfx.cs:53`; `Camp/FallHurt.cs:35`, `:44-59`) | **Climbs were never tested with it.** |
| Wood, axe, bag | none | `WoodFireRig`, `LoopCraft`, `LoopInventory` (`LoopSceneTools.cs:80-85`) | One world only. |

### Two wiring facts for whoever builds it

- `MixSettings.asset` is in `Anim/Mix/Settings/`, which is not a `Resources` folder. A self-attaching component cannot load it by name. It needs a small `Resources` asset that points to it, or a scene reference.
- `FreeClimbSettings.asset` is already in a `Resources` folder and loads by name (`PlaygroundFreeClimb.cs:30`).
- No assembly today refers to both `AnimMix` and the one world's `Terrain` and `FireScene`. A new assembly is needed, or `CrashWatch`'s must gain a reference.

---

## 2. What the one world's player does that the playground's does not

"Bones only" means the code finds the first active human-shaped Animator under the player and moves its arms. It should work on the new body if that is the only body there.

| Action | Where | New body | What is missing |
|---|---|---|---|
| Carrying wood | `FireScene/WoodFireHold.cs:42`, `:54`; arm pose `Loop/LoopGrip.cs:71-83` | **Partial** | The arm pose is bones only. The climbs never ask what he carries, so he would climb with full arms. |
| Dragging a log or sledge | `Loop/LoopHaul.cs:215` (load on the walker) | **Nothing** | The load still slows his walk. No climb refuses or lets go of the rope. |
| Axe | `Loop/LoopCraft.cs:190-191`; arm swing `Loop/LoopSwing.cs:47-58` | **Partial, conflict on the wall** | Bones only, but the swing would twist climbing arms. The proxy rifle must be hidden or he holds both. |
| Punch | `Loop/LoopRig.cs:292-321` | **Conflict** | No pose. Stays live during a climb. |
| Feeding fires | `WoodFireHold.cs:69` | **Nothing** | It works without the body. There is no pose. |
| Striking a match | `Loop/LoopInventory.cs:93` | **Nothing** | It works without the body. There is no pose. |
| Searching the dead | `Camp/FrozenDead.cs:95` | **Conflict** | No pose. The frozen dead are baked copies of the player's body (`FrozenDead.cs:135`, `:276-292`). They would become `Mannequin_v03`, possibly with the proxy rifle. |
| Bag and bar | `LoopInventory.cs:99-100` | **No conflict** | Does not use the body. |
| Rifle and aiming | `Loop/GunPlay/LoopGun.cs:421`, `:522-563` | **Conflict (later)** | Not in the scene yet. It looks for `ColdMannequin` (`:524`); without it the gun hangs at a fixed point (`:538-540`). `MixBody` also makes its own rifle (`MixBody.cs:476-500`), so there would be two. |
| Aim pose | none in the one world today | **Answer, not wired** | `MixBody.Aiming` exists (`MixBody.cs:21`, `:658`). Only the bench sets it (`Anim/Mix/MixPlayHost.cs:229`). The playground has no aim key either. |
| Stamina | `Move/MoveBody.cs:156-172` | **Mixed** | Slope and gear climbs drain it (`FreeClimber.cs:157-161`). Ledge climbs cost nothing; the old climb did (`MoveAct.cs:145`). |
| Cold on climbing | `FreeClimber.cs:159` | **Answer, off** | The multipliers exist but are 1 in the asset, so cold and wind change nothing. |
| Cold look (shiver, frost) | `FireScene/ColdBodyFrost.cs:44-73` | **Nothing** | It needs `AnimRig`. Frost would vanish from the player. |
| Death | `FireScene/ColdBody.cs:188-215` | **Answer, not wired** | `MixBody.Die` and `Revive` exist (`MixBody.cs:503-504`). Nothing in the one world calls them. He would stand while dying. |
| Falling damage | `MoveBody.cs:206-218`; `Camp/FallHurt.cs:44-59` | **Mixed** | Slope and gear climbs handle it: the fall counts from where he let go (`FreeClimberMore.cs:250-257`). Ledge climbs do not handle it. See below the table. |
| Deep snow | `MoveBody.cs:103-107` | **Partial** | Slowing works for any body. No wading clip was found. `FreeClimber` refuses loose snow over 0.2 m (`FreeClimber.cs:83-84`). |
| Footprints | `ColdMannequin.cs:88` | **Nothing** | Prints come only from the old body's feet. In the snow look where the drawn trench is off (`MoveBody.cs:14`, `:179`), he would leave **no tracks**. |
| Flashlight (J) | `FireScene/LookTest.cs:112`, `:406` | **Fallback** | Without the old body the light shines from the shoulder, not the hand. |
| Footstep sounds | `Camp/LoopSfx.cs:68-70` | **Works** | Counted by distance, not by the body. |
| Climb sounds | `MoveAct.cs:140`, `:147` | **Nothing** | The new climbs play no sound at all (no `Sfx.` call in `Anim/Mix/`). |
| Camera dip and shake | `Camp/FallHurt.cs:40`, `ColdBody.cs:151` | **No conflict found** | They act on the camera after it is placed. To be checked by eye together with the climb camera. |

**Fall damage on a ledge climb-down: cannot be settled by reading.**
- The move rules keep running during a ledge climb. `MixClimber` never pauses them; `FreeClimber` does (`FreeClimber.cs:201`).
- At the end of a climb-down the walker is moved from the top to the foot in one step (`Anim/Mix/MixClimber.cs:203`).
- A step of more than 3 m is forgiven (`MoveBody.cs:208-209`). A shorter one is not.
- If the walker reads as "not grounded" for one frame after that step, a safe 2 m climb-down costs 10 health and a 2.9 m one costs 19 (`Move/MoveSettings.cs:128-138`).
- The Coder must test drops of 1.5 to 3.0 m with health on.

**The keep-out capsule (gap 3) in detail.**
- It is a sibling object that follows the player, not a child of the player (`Hold/HoldRig.cs:168-170`, `:649`).
- It is 8 cm wider than the player and starts 0.5 m above the feet (`HoldRig.cs:172-173`, `:221`).
- The climb code ignores only children of the player and the body (`LedgeFind.cs:40`).
- After a climb, the "push him out of walls" step looks for overlaps and would find this capsule every time (`MixClimberWorld.cs:41-49`). A sideways push of 0.2 m or more moves him (`:58`).
- Rays that start outside the capsule and end at the player can also hit it.
- `CrashWatchRig` already had to skip it by name (`CrashWatchRig.cs:79`).
- Whether he is really pushed needs a run. The missing exclusion itself is certain.

---

## 3. Key conflicts

| Key | One world today | New body | Collision |
|---|---|---|---|
| **Space** | Climb up to 1.1 m, else jump (`MoveAct.cs:88`, `:92-101`) | Climb up to 3.2 m, climb down, catch in the air, else jump (`MixClimberWorld.cs:146-157`); lunge on the wall (`FreeClimber.cs:136`) | **No double action.** `MixClimber` switches off `MoveAct`'s own key reading (`MixClimberWorld.cs:110`). No other one-world system uses Space. |
| **Left Ctrl** | Dodge (`MoveAct.cs:87`) | Dodge (`MixClimberWorld.cs:145`); let go of the wall (`FreeClimber.cs:136`, `:140`); cut a ledge climb short (`MixClimber.cs:100`) | Meanings change on the wall, by design. No clash. |
| **F** | Take, hold to take more (`LoopInventory.cs:85-87`); hold to search (`FrozenDead.cs:95`); hold to open (`Camp/Expedition.cs:429`) | Not used | No key clash. **F still works while climbing**, because the new climbs do not set `Busy`. |
| **Q** | Drop or feed (`LoopInventory.cs:89-91`; `WoodFireHold.cs:53-55`) | Not used | Same as F. |
| **N** | Alt+N moves the clock (`One/OneRig.cs:183`) | N takes the climbing gear on or off, with no Alt check (`PlaygroundFreeClimb.cs:34`) | **Clash.** Alt+N would do both. Gear should be an item in the end, not a key. |
| **M** | Alt+M gives ammo, in gun scenes (`LoopGun.cs:414`) | M switches slope climbing, with no Alt check (`PlaygroundFreeClimb.cs:35`) | **Clash in gun scenes.** M is a test switch and should not be carried over bare. |
| **C** | Strikes a match (`LoopInventory.cs:93`) | Back to the start, in the playground (`PlaygroundHost.cs:148`; `PlaygroundFreeClimb.cs:37`) | **Clash if copied.** Leave the playground's C behind. |
| **1-0, Tab, G, [ ], Home** | Bar slots, bag, throw the wood on top (G), weather (`LoopInventory.cs:92`, `:99-100`; `OneRig.cs:177-188`) | Playground lanes, read-out, snowshoes (`PlaygroundHost.cs:145-152`) | **Clash if copied.** Leave them behind. |
| **W into a slope** | From 42° he goes on slowly "on his hands", with no pose; steeper is refused or slides (`MoveBody.cs:96-99`) | From 42° he takes hold after 0.15 s and climbs; bare hands to 60° (`FreeClimber.cs:165-170`; `FreeClimberSlope.cs:11-12`; `FreeClimbSettings.cs:72`) | **The meaning changes everywhere in the world.** Hillsides that were a slow walk become climbs. This is the biggest play change. |
| **S on a ledge climb** | nothing | Let go (`MixClimber.cs:99`) | No clash. |
| **Left mouse** | Axe (`LoopCraft.cs:190`), punch (`LoopRig.cs:292`), bag (`LoopInventory.cs:540`), haul (`LoopHaul.cs:160`), later fire (`LoopGun.cs:422`) | Not used | No key clash. **Live while climbing**, except the axe during an old-style climb (`LoopCraft.cs:191`). |
| **Right mouse** | Pokes with a held torch (`HoldRig.cs:588`); later aim (`LoopGun.cs:421`) | Aim, on the bench only (`MixPlayHost.cs:229`) | No clash today. Aim and torch must be settled when the gun arrives. |

---

## 4. Systems that assume the old body

### Game code

- **Knock-down by an enemy** cancels a `MoveAct` action only (`Swarm/SwarmBreaker.cs:356-361`). It does not end a ledge climb or a wall climb. A hit on the wall is unhandled: he keeps the climb pose (`MixBody.cs:744`).
- On flat ground the knock-down should look right. It tips the first Animator late in the frame (`SwarmBreaker.cs:379-385`), and `MixBody` stops turning him while `Busy` is true (`MixBody.cs:559`, `:576`). To be checked by eye.
- The rest of `Swarm/` reads the player's position, `MoveBody` and controller only (`Swarm/SwarmRig.cs:582`, `:594`, `:1023`). It does not care which body is shown.
- **The planned patrol** will be the first enemy in the one world, so the wall case above becomes real with it.
- **Crash-site jump tool:** `CrashWatchRig` clears two private fields of `MoveBody` by name (`CrashWatchRig.cs:72-73`, `:119-124`). They still exist on c6 (`Move/MoveBody.cs:36`). A teleport during a climb is not handled.
- **The wreck** has real mesh colliders on its hull, wing, engine and debris parts (`CrashWatchRig.cs:272`), so it can be climbed. The push-out step skips open mesh colliders (`MixClimberWorld.cs:48`), so he could end inside a hull part.
- **Trees** have colliders only with the size look on (`Terrain/TerrainTrees.cs:131`).

### Save data

- The save holds position, heading, weather, wind, time and fire (`One/OneRig.cs:194-207`). It holds nothing about the body, so the new body breaks no save.
- Gear on or off is not saved. A save made on a wall loads him on the ground (`OneRig.cs:222`, `:231`).

### Camera

- `MixBody` moves the camera's follow point (`MixBody.cs:445`). Nothing else in the one world sets it, so nothing collides.
- `LoopRig` checks and sets the camera clip values each frame (`Loop/LoopRig.cs:62`). The new component must not set its own.

### Gates and bots

These gates run in their own scenes. **They fail only where the new body is installed.** With the switch off they stay as they are.

| Gate step | Needs | Result |
|---|---|---|
| `Swarm/Editor/SwarmGate.cs:577` (M2 dodge) | Double-tap Space on half of 8 tries | **Should fail today, with any body.** The double-tap is gone (`MoveAct.cs:91`). |
| `SwarmGate.cs:655`, `:661` (M5 dodge the charge) | Double-tap Space on every second of 5 tries | **Those tries jump instead of dodging, today.** |
| `SwarmGate.cs:543-559` (M1, M1b climb) | `MoveAct.Climbs` goes up; a 2 m wall is refused | **Fails with the new body.** It counts climbs elsewhere and climbs to 3.2 m. |
| `SwarmGate.cs:560-564` (M1c) | No climb, no dive | Passes, but its text says "no jump" and he now jumps. |
| `SwarmGate.cs:597-623` (M3, M4) | Left Ctrl dodge | Should pass. The roll changes the dodge timing (`MixBody.cs:535-539`). |
| `Loop/Editor/FloorPlayTools.cs:229-237` | `MoveAct.Climbs` | **Fails with the new body.** |
| `Swarm/Editor/SwarmGateFirstRaid.cs:240`, `:370` | `ColdMannequin` and `AnimRig` | **Fails or reads nothing with the new body.** |
| `FireScene/Editor/Night1HardGate.cs:208`, `:242`; `Stam1Look.cs:124`; `TorchProbe.cs:25`; `HandAimFilm.cs:70` | The old body's parts | **Same.** |
| `Loop/Editor/Gun4PlayTools.cs:141-168` | Left Ctrl dodge | Should pass. |

- `Swarm/SwarmPlay.cs:95-102` still shows a slider for the removed double-tap. It does nothing.

---

## 5. Settings

### Shared by both scenes: a tuned value reaches both

| Asset | Used by |
|---|---|
| `MoveSettings.asset` (walk, slopes, stamina) | `Survival_Loop.unity:328`; `Survival_Playground.unity:152`, `:203` |
| `ValleySettings.asset` (walker, camera distance) | `Survival_Loop.unity:229`; `Survival_Playground.unity:151` |

- Fall damage and the 50° walk cap are not written in `MoveSettings.asset`. Both scenes use the code's own numbers (`Move/MoveSettings.cs:96`, `:128-138`).

### Playground only: a tuned value does not reach the one world

| Values | Why |
|---|---|
| `MixSettings.asset` (all body and ledge values) | The one world does not refer to it (only `Survival_Playground.unity:153`). |
| `FreeClimbSettings.asset` | Only the playground loads it (`PlaygroundFreeClimb.cs:30`). |
| Any value moved by a slider in Play | Both assets are copied at start (`PlaygroundHost.cs:80`; `PlaygroundFreeClimb.cs:31`). **A tuned value is lost when Play stops unless someone types it into the asset.** |
| Camera clip values | The playground makes fresh defaults (`PlaygroundHost.cs:50`). The one world reads `Loop/LoopSettings.cs:10-11`. They are equal today because neither is written in an asset. |

- The slope-climb values (switch, 60° limit, gear needed or not) are not written in `FreeClimbSettings.asset`. They come from the code (`FreeClimbSettings.cs:69-74`). Changing a code default is a code commit, not a tuning.

### One world only

- Cold, night, camp, loop and crash values: `NightDaySettings`, `LoopNight`, `CampSettings`, `LoopSettings`, `CrashWatchSettings`. None of them has a value for the new body.

**To make tuning carry over:** the one world must load the same two assets, and both scenes must take the camera clip values from one place.

---

## 6. Proposed order of work

Sizes are for the coder's work including its gate, not for reading. They are estimates.

### Step 0. Join the branches. Small, low risk.

- Merge c5's newest commit and c3 into c6's line. siege-join is already inside it.
- c5's missing commit touches `Anim/Mix/MixBody.cs`, `Anim/Mix/MixClimber.cs` and `Playground/Editor/PlaygroundClimb.cs`.
- Owner: whoever does the Lead's merges.
- Risk: no text conflict is expected. The result still has to compile and pass its gates.

### Step 1. Walk, jump and climb at the real crash site. Small in code, medium with its proof.

- **New files only:** one component, one small assembly file, and one `Resources` asset that points to `MixSettings.asset` and holds the switch. Suggested folder: `Anim/Mix/OneWorld/`.
- Owner: Coder 6, because the climb wiring is theirs. Coder 3 reads it.
- It attaches itself after the scene loads, the way `CrashWatchRig` does (`CrashWatchRig.cs:26-43`). The switch is off by default.
- It sets `ColdMannequin.On = false` before that script starts, so the old body never appears (`ColdMannequin.cs:16`, `:40`). It hides the capsule "Body".
- It creates `MixBody`, `MixClimber` and `FreeClimber` as `PlaygroundHost.cs:80-85` and `PlaygroundFreeClimb.cs:30-33` do, using `TerrainOne`'s player, camera, input and ground.
- It reads the ground through `TerrainOne` each time, because the land is rebuilt on a new seed.
- It sets `RifleOn = false` (`MixBody.cs:21`).
- It carries over **no** playground keys. If gear is wanted for a test, use a key with an Alt check that is free.
- **One small edit in Coder 6's own file:** `LedgeFind.Own` and `WorldPen` must ignore the keep-out capsule (`LedgeFind.cs:40`, `MixClimberWorld.cs:47`).
- **What he will see missing:** footprints, frost, a death pose, the hand torch, poses for wood and axe that have been checked, and climb sounds.
- Risk: medium. The main ones are the keep-out capsule, false fall damage on climb-downs, start order of the two bodies, and hull parts he can sink into.
- **Ask the director first?** Slope climbing from 42° changes how every hillside plays. The switch for it already exists (`FreeClimbSettings.cs:69`).

### Step 2. Make it safe to play. Medium, medium risk.

- One shared "hands are busy" answer that is true during ledge, slope and gear climbs. Files: `Move/MoveAct.cs` (Coder 5), read by `Loop/LoopRig.cs`, `Loop/LoopInventory.cs`, `FireScene/WoodFireHold.cs`, `Camp/FrozenDead.cs`, `Camp/Expedition.cs` (the loop's owner).
- Do not simply set `MoveAct.Busy` true. `MixClimber` and `FreeClimber` stand aside when it is true (`MixClimberWorld.cs:143`, `FreeClimber.cs:168`).
- A rule for full arms and a dragged log: refuse the climb, or drop the load. **This is a design choice for the Lead.**
- Fall damage for ledge climb-downs. `FreeClimber` already has a working way (`FreeClimberMore.cs:250-257`).
- Death: call `Die` and `Revive` from the cold death.

### Step 3. Give back what the old body gave. Medium, low to medium risk.

- Footprints from `MixBody`'s planted feet (`MixBody.cs:47`). Frost. The torch in the hand. Climb sounds. Stamina for ledge climbs.
- `FrozenDead` must copy a clean body without the rifle.
- Files: `Anim/Mix/` (Coder 5), `FireScene/ColdBodyFrost.cs`, `Camp/FrozenDead.cs`.
- Check wood and axe arms by eye on the new body (`LoopGrip`, `LoopSwing`).

### Step 4. Gates. Small to medium, low risk.

- Repair M2 and M5 in `SwarmGate.cs` **now**; they are wrong already and do not wait for the body.
- When the new body becomes the default: M1, M1b and M1c in `SwarmGate.cs`, `FloorPlayTools.cs`, `SwarmGateFirstRaid.cs`, and the night gates.
- Add one crash-site climb gate that runs with cold, wood and fall damage on.

### Step 5. One body, one source. Medium, low risk.

- The playground uses the same component as the one world, so the studio rule "playground = the one world minus the world" holds.
- One source for the camera clip values.

### Step 6. Rifle and the first patrol. Large, high risk.

- `LoopGun` has to come into the one world first; it is not there.
- Choose one rifle: `LoopGun`'s model in `MixBody`'s hands. `LoopGun.HoldPose` must stop needing `ColdMannequin` (`LoopGun.cs:522-563`).
- Feed `MixBody.Aiming` from the gun's aim.
- End a climb when an enemy knocks him down (`SwarmBreaker.cs:356`).
- Files: `Loop/GunPlay/`, `Swarm/`, `Anim/Mix/`. It crosses three owners, so it should not be mixed with step 1.

---

## What could not be determined by reading

- How any of it feels or looks, including a rifle-made walk with the rifle hidden.
- Whether the keep-out capsule really pushes him, and how far.
- Whether a ledge climb-down of 1.5 to 3.0 m hurts him.
- Whether the old body can always be stopped before it starts. The order looks right but Unity decides it.
- Which parts of the wreck can be climbed, and whether he can sink into them.
- Whether real snow on real hills refuses most slope climbs (loose snow over 0.2 m is refused).
- The cost in frame time of the climb rays in the full world.
- Whether the gates fail exactly as listed. None was run.
