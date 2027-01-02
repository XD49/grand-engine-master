# ENEMY-CONCEPT-1: the Swarm Bell and the Shepherd

Art 2, 1 Jan 2027. Direction A (FAITH) with the hive rules. Concepts only, no game model.

## STATUS 2 Jan 2027, SHEPHERD-36: the real model v16: canister square to the head, new mount, short cowl (newest)

Director on 35: "Agree short". EXPORTED: `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v16_play.fbx`, `.blend` (git-ignored), `PH_ShepherdCrane_s0_v16_play_NOTE.md` (for Coder 3: what changed, the new hit place and facing, the cowl's hit box, the glow the Coder must add, checks).
v16 = v15 + canister at reading B + new mount + spread outer wires + cowl 2 SHORT as `Plate_1_Hood`. 52 objects, 13,255 triangles (+10). The old cowl's back roof and side skirts are gone. Built by `tools/head36.py` (`CHECK=1 EXPORT=1`; `WIN=0` gives the 35 cowl back).
Three changes against the 35 mockup: the cowl's sides run straight down to the mount with a low wide front window (less brim, more box; costs hint from the side and quarters); the five wires are spread; the cowl stands 2 mm off the foot plate (no shared faces).
Checks: FBX read back (`tools/fbxchk33.py`): all the same, error 0.0. Every frame 402 to 1840: nothing touches canister, wires, mount or cowl; lamp to cowl 5.3 cm (frame 676); cowl to glass 3.0 cm. Not checked in Unity. No glow light is in the model (director's rule).
Weak points `tools/weak36.txt`, numbers `tools/nums36.txt`. Stills by `tools/rend36.sh`. Sheets (git-ignored): `SHEPHERD36_model_a.jpg` (weak points, 6 and 10 m cowl on and off, standing and strike, side), `_b.jpg` (the edge change before and after, numbers). Built by `tools/shep36.py`. (`SHEPHERD36_model.jpg` is an older over-tall build of the same, not sent.)

## STATUS 2 Jan 2027, SHEPHERD-35: the head cowl as a designed plate, two designs, canister square to the head

Director picked reading B on 34 ("Square to the head"). A and C are dropped. MOCKUPS on copies of v15; nothing exported; waits for his yes on the shape, then v16.
Built by `tools/head35.py` (`DES=1|2 CHECK=1`; blends go to a scratch folder):
- 1 LONG: one bevelled slab running back into the old cowl, side skirts kept, closed all round, two vent slots show the cold light. Cowl 364 triangles, model 13,445. Lamp clears it by 3.1 cm (frame 676).
- 2 SHORT: covers the weak place only, the black head shows behind; the light shows under the front edge. Cowl 84 triangles, model 13,165. Lamp clears it by 5.3 cm.
Mount (same for both): collar, foot plate with four bolts on the nose barrel, two brackets to the head block, clamp bar on the head deck holding the five outer wires. Closed underneath by the foot plate.
Checks, every frame 402 to 1840: nothing touches the canister or the cowl; glass clearance 3.0 cm.
Weak points `tools/weak35.txt` (in the strike you see the roof, the hint is gone; 2 reads a little like a helmet visor; the night glow needs a real light in the game; the mount hardly reads in plain dark grey). Numbers and the weak place centre `tools/nums35.txt`. My pick: 2, else 1.
Stills by `tools/rend35.sh` with `tools/look35.py` (look26 + night + a glow light). Sheets (git-ignored): `SHEPHERD35_cowl_a.jpg` (weak points, the two compared), `_b.jpg` (the hint at 10 m day and night, underneath), `_c.jpg` (the mount, numbers). Built by `tools/shep35.py`.

## STATUS 2 Jan 2027, SHEPHERD-34: the canister's angle (three readings) and a head cowl made to fit

Director on 33: "Should the brain attach perpendicularly with the body? ... this also means we have to redesign the head armor to fit the brain weak point". Plate pause lifted for the head cowl (`Plate_1_Hood`) only. MOCKUPS on copies of v15; nothing exported; waits for his pick.
Three readings, built side by side by `tools/head34.py` (`OPT=A|B|C CHECK=1`, blends go to a scratch folder):
- A. upright jar, as now (0.5 degrees off straight up standing, 15 walking, 22 in the strike).
- B. square to the sloped top of the head, on the nose barrel (25 / 41 / 48 degrees). New foot and struts.
- C. along the head, plugged into the front of the head block. New socket and saddle. From the front it reads as a lens, not a brain.
Each has a cowl made to fit: the old cowl keeps its back and side skirts; the front is a hollow cap wrapped round the glass with one slit (A, B) or a small port (C). 4.1 cm clear of the glass, no cut-through. Cowl 272 -> 348 / 372 / 408 triangles; model 13,321 / 13,397 / 13,397.
Checks, every frame 402 to 1840: nothing touches the canister or the cowl. Tightest: the lamp passes 2 to 4 cm over the new cap in fight frame 676.
Weak points `tools/weak34.txt` (the cap is a rule-made lump and needs a design pass; the slit is under a pixel at 10 m; the cap is open underneath). Numbers `tools/nums34.txt`. My pick: B.
Sheets (git-ignored): `SHEPHERD34_head_a.jpg` (weak points, the three compared), `_b.jpg`, `_c.jpg`, `_d.jpg` (details of A, B, C; numbers on d). Built by `tools/shep34.py`.

## STATUS 2 Jan 2027, SHEPHERD-33: the brain canister in the real model, v15

Director on 31b: "Brain in glass is right". The approved canister is now in the play model: `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v15_play.fbx` (+ `.blend`, git-ignored) = v14b (jerk fix) + seven parts `Brain`, `Brain_Fluid`, `Brain_Base`, `Brain_Glass`, `Brain_Cradle`, `Brain_Wires`, `Brain_WiresIn`, children of `Body`. 52 objects, 13,245 triangles (+810).
Note for the Coder (shader recipe, cheap fallback, the one "alive" number, hit place centre and size, textures): `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v15_play_NOTE.md`. Textures beside the FBX: `T_Crane_Brain.png`, `T_Crane_Brain_N.png`, `T_Crane_BrainGlass.png` (git-ignored).
Tools: `tools/brain33.py` (build, clash check, export), `tools/fbxchk33.py` (read back), `tools/shep33.py` (sheets). Numbers `tools/nums33.txt`, weak points `tools/weak33.txt`.
Checks: FBX read back clean (error 0.0). No moving part touches the canister on any frame 402 to 1840; nearest is the lamp, 0.19 m.
OPEN, needs a decision: the cowl plate `Plate_1_Hood` cuts through the canister (they share the space on the nose). From 10 m nothing shows; close up two glass tips show in the cowl's slits and a cold glow under the visor. Not fixed: moving the canister buries it in the head block, changing the cowl is plate design (paused).
Only look change against 31b: calmer frost on the glass (before / after on sheet b).
Sheets (git-ignored): `SHEPHERD33_model_a.jpg` (weak points, model, cowl on, the clash), `_b.jpg` (frost before / after, hit, dead, real screen, numbers).

## STATUS 2 Jan 2027, SHEPHERD-32: three neck moods as held key poses

Director on the SHEPHERD-30 clips: "Neck motion can it feel more like ik mechanical joint ? ... the movement should state character or the shepherd emotion.. curious ? Searching ? Angry (been attacked). The head can do that. But dont need to be fast. Can be slow". Then: my baked clips "not right", Coder 3's runtime neck "looks right". So: NO clips from Art; the runtime neck is the motion; Art gives the pose targets.
Eleven held poses on v14, plain shapes: SEARCHING 3 (sweep left, stop and stare far off, move on right), CURIOUS 4 (starts to reach, cranes in with the head cocked, cocked the other way, closer and lower), ANGRY 4 (head knocked aside, rears up and back, head pushed low at him, hard stare).
Poses: `tools/moods32.py` (link directions + the point the eye looks at). Stills and checks: `tools/neck32s.py`. Joint angles per pose: `tools/nums32.txt`; full table with twists and exact local rotations: `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v14b_play_NOTE.md`.
Checks: every pose inside every joint stop on the standing body; no touch with any part on every frame of the fight (571 to 1170) and the walk.
Weak points: `tools/weak32.txt` (main ones: no head roll joint, the cocked head is the lamp link leaned sideways; the low angry stare is lost as a pure outline, the white lamp carries it; in the leaned fight body the world shape would pass the root stop, so use joint angles; searching is close to the watching pose without motion).
Sheets (git-ignored): `SHEPHERD32_moods_a.jpg` searching, `_b.jpg` curious, `_c.jpg` angry, `_d.jpg` the test without labels + numbers.
Also: `PH_ShepherdCrane_s0_v14b_play.fbx` (+ `.blend`, git-ignored) = v14 with the plant-hit jerk fixed (8.3 to 3.0 degrees a frame; charged drop 6.0 to 1.5), nothing else changed, FBX read back. The late quick fold in the pull-out is not fixed. `tools/neck32.py` built it; its mood-clip part is unused by order.

## STATUS 2 Jan 2027, SHEPHERD-31b: the brain canister with real texture and shader, a mockup

Director on SHEPHERD-31: "The brain need better texture and shader. Cant see the brain at all. Maybe it need to be up lighted (baked) like the brain been lighted from under". The texture pause is lifted for this one piece only.
Mockup only, on a COPY of v14: nothing exported. `tools/brain31b.py` (same use as `brain31.py`; `TEX=<dir>` says where the three textures go).

| Part (child of `Body`) | What | Tris |
|---|---|---|
| `Brain` | two folded lobes, small brain, stem; PROFILE-ON to the front. Unlit: `brain31b_brain.png` x vertex colour (the up-light is baked into the vertex colour) | 196 |
| `Brain_Fluid` | the far glass wall seen from inside, opaque, unlit: bright cold at the base, dark at the top (vertex colour) | 106 |
| `Brain_Base` | the emissive puck in the cradle base | 34 |
| `Brain_Glass` | the front glass, see-through: `brain31b_glass.png` (frost at the rims, dirt runs, scratches) + fresnel rim | 68 |
| `Brain_Cradle`, `Brain_Wires`, `Brain_WiresIn` | as in 31 | 406 |

Total +810 tris (12,435 to 13,245). Textures 128 x 128, made from seeded noise by the tool: `tex31b/brain31b_brain.png`, `brain31b_brain_n.png`, `brain31b_glass.png` (git-ignored, on disk; the tool makes them again).
Shader recipe and the cheaper fallback (glass as a cut-out, no see-through pass): `tools/nums31b.txt`. One number "alive" drives it: 1 alive, 1.5 + deep blue for a hit, 0 dead (brain then lit by the world with the normal map).
Cold light colour (0.10, 0.55, 0.95); hit (0.03, 0.22, 1.0). Never white: white is the lamp-eye.
Weak points: `tools/weak31b.txt` (main ones: not a brain at 20 m, only a blue square; pale in the fog at 10 m; end-on from the sides; the painted light does not move).
Sheets (git-ignored): `SHEPHERD31b_brain_a.jpg` (close alive, all plates off), `_b.jpg` (his view 10 and 20 m, hit), `_c.jpg` (states, dead, textures, shader).
Not done: not in the FBX (waits for his yes); no death pose; bubbles, haze and frost on the machine are the Coder's effects.

## STATUS 2 Jan 2027, SHEPHERD-31: the head weak place as a brain in a glass canister, a mockup

Director decision: the head weak place is a human brain in a glass canister (fluid, wires), for all higher-tier machines; not the roller, not the small ones. It replaces the orange port of SHEPHERD-28w. It is a crit place into the body's health: never a module, never breaks off. Hit size 0.25 m to try.
Mockup only, plain shapes and plain colours: nothing exported, v14 is unchanged. `tools/brain31.py` adds the parts to a COPY of the v14 blend.

| Part (child of `Body`) | What | Tris |
|---|---|---|
| `Brain_Glass` | twelve sides, 0.25 m across, 0.28 m tall, low dome; pale cold lit fluid | 68 |
| `Brain` | two lobes and a stem, inside | 176 |
| `Brain_Cradle` | two black hoops, two stays on the back quarters, a yoke into the nose of the head block | 250 |
| `Brain_Wires`, `Brain_WiresIn` | five sagging wires back into the head; three thin ones inside, down to the brain | 156 |

Place: upright on the nose of the head block, under the cowl; world place on frame 790 (0, -1.87, 3.81). Total +650 tris (12,435 to 13,085).
States: cowl on (hidden but for a thin sliver from the sides, 2 to 15 percent); cowl off alive (pale cold blue light, the brain does not show); hit (brighter cold flash, bubbles); dead (light out, fluid dark and see-through, the brain shows; frost on everything but the glass, faint haze).
Shows from (cowl off, 10 m, eye 1.65 m): front, both front quarters, left side 60 to 70 percent of the glass face; left-rear 23 to 38; right side 25 to 48 (hammer arm, staff); behind nothing. Walking, the hanging lamp hides it 15 to 30 degrees front-left.
On screen 1920 x 1080: 10 m 24 px (aimed 34); 20 m 12 px (aimed 16). Lamp-eye is white and 135 px (10 m) / 70 px (20 m) above it.
Weak points: `tools/weak31.txt`. Numbers: `tools/nums31.txt`. Sheets (git-ignored): `SHEPHERD31_brain_a.jpg` (close, all plates off), `_b.jpg` (fight range), `_c.jpg` (dead, states, numbers).
Not done: no death pose (not started, by order); no texture; not in the FBX.

## STATUS 2 Jan 2027, SHEPHERD-30: the lamp neck moved to the LEFT shoulder, real model v14 with clips

Director on SHEPHERD-29: "If the lamp neck is from the shoulder now.. i think i want to have it on left should instead. So it doesnt hit the staffs and the weight.. and other than that i agree." So the neck is approved with one change: the root. Three links, 4.4 m, unlocked, lamp as head and eye: unchanged.

**Model: `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v14_play.fbx` (+ `.blend`, git-ignored) and `PH_ShepherdCrane_s0_v14_play_NOTE.md` (tracked: names, parents, axes, ranges, clip frames).** 45 objects, 12,435 triangles (+212). Flat materials. Body clips untouched.
Names: `Neck_Mount`, `Neck_Root`, `Neck_1`, `Neck_2`, `Neck_3` (the old `Censer`), `Lamp_Yoke` (pan), `Lamp_Head` (tilt), `Lamp_Lens`.

Check (held poses, `tools/neck30s.py`, `tools/cover29.py`, `tools/port30.py`): sheet `SHEPHERD30_check.jpg` (git-ignored).
- Root: roomy. 10 cm from the back plate, 33 from the head plate, 39 from the left flank plate, 87 from the chimney (on the right it was 1 to 3 cm).
- Hammer, frames 571 to 1170: watching, craned up, looking down, left, behind, pulled back, right look: nothing crosses.
- Blind side: the raised neck still cannot swing to the machine's right (45 to 135 degrees: the hammer arm). The right FRONT is free now. To the right the neck leans and the head pans about 85 degrees.
- Cover: core never hidden. Head plate: post hides 7 to 11 percent from behind-left. 0.25 m head port from the front: never hidden. Walking, the hanging lamp hides the port from the front-left (all of it at 45 degrees) and 29 percent of the head plate from the front.

Motion (`tools/neck30.py`): a small simulation baked to keys. Booms = slow damped springs chasing a target shape. `Neck_3` and the lamp = a real hanging weight, with a motor that holds it when awake. The eye = a fast spring, so it arrives first.
- In the body clips: hang in the walk (swings about 8 degrees each way), swing up at the start of the plant attack (573 to 650), watching through the fight, cranes up in the charge, folds in the pull-out (1112 to 1188).
- Four neck-only clips after frame 1200, body still: `Neck_SwingUp` 1210-1300, `Neck_WatchIdle` 1310-1501 (loop), `Neck_LookDown` 1510-1700, `Neck_PullOut` 1710-1840.
- Checked on every baked frame 402 to 1840: no neck part crosses any other part. The FBX was read back and matches the .blend on 10 frames.

Weak points: `tools/weak30.txt`, and for the motion:
- In the first pull-out try the lamp went through the head plate (body still leaning). Fix: the neck stays up until the body is upright. So the fold is late and quick: 1112 to 1188, then 12 frames of settle bent to the walk pose.
- `Neck_3` bends to 140 degrees for a moment in the swing-up and the pull-out; the stills sheet said 125.
- Hits: the lamp link turns up to 8 degrees in one frame at the plant hit. It is the hit shaking it, but it may read as a snap.
- The neck clips are a default. In play the eye must follow the player by code; poses that code makes are not checked.
- No collision in the simulation itself: it was checked after, not solved. A shot kick or a different body blend can put the lamp into a part.

Clips (outside git): `D:/Game Dev/wind-clips/enemy/shepherd30_neck_act.mp4`, `shepherd30_neck_clips.mp4`. Tools: `tools/neck30s.py`, `tools/neck30.py`, `tools/port30.py`, `tools/shep30.py`, `tools/clip30.py`, `tools/weak30.txt`, `tools/nums30.txt`.

## STATUS 2 Jan 2027, SHEPHERD-28w: the head weak place at 0.25 m, a mockup for the director's decision (SHEPHERD-29 below is approved with the root moved left: see SHEPHERD-30)

Director: "Can i see 0.25 target mockup". Systems proposes the bare head's weak place shrinks to 0.25 m. Mockup only: nothing exported, the model is unchanged.
My proposal for what it is: a round open port on the nose of the head block, 0.25 m, black rim, a dull hot glow inside, looking forward and 10 degrees down. World place on frame 790: (0, -1.86, 3.66).

| Distance (player to the machine's middle) | 0.25 m target, pixels on 1920 x 1080: not aiming / aimed | Whole bare head 0.5 m wide | Systems' 0.4 m box |
|---|---|---|---|
| 10 m | 25 / 34 | 49 / 68 | 39 / 55 |
| 20 m | 12 / 17 | 24 / 34 | 19 / 27 |
| 30 m | 8 / 11 | 16 / 22 | 13 / 18 |

Crosshair (`HudFight.cs`): arms 8 px long, 2 thick; open gap 16 px not aiming, 8 px aimed. Camera (`Fight.cs`, `knobs.csv`): 1.2 m behind, 0.6 m right, 1.65 m up, 60 degrees; aimed 45.
Frank: not aiming, 0.25 m is smaller than the crosshair gap from about 15 m. Aimed it stays bigger. The starter gun's spread (0.8 degrees aimed, 2.5 not) is the harder limit: aimed, the cone is 0.27 m across at 10 m, 0.54 at 20, 0.82 at 30, so about 9 in 10 rounds can land at 10 m, 1 in 5 at 20 m, 1 in 11 at 30 m (even spread assumed).
The head is above the 2.6 m guard wall line at all three distances. Other weak points: `tools/weak28w.txt`.
Files: `tools/weak28w.py` (marker parts on a copy of the blend), `tools/shep28w.py`, `tools/weak28w.txt`, `tools/nums28w.txt`. Sheets (git-ignored): `SHEPHERD28w_targeta.jpg`, `SHEPHERD28w_targetb.jpg`.

## STATUS 2 Jan 2027, SHEPHERD-29: the work light on a jointed NECK rooted on the body, stills. APPROVED 2 Jan with one change (root to the LEFT shoulder): see SHEPHERD-30 above

Director on the locked lamp (SHEPHERD-28): "I think i want the joint arm to he longer. And i want when it is in raise position it is not lock. But it function as a robotoic neck. Where it turns realistically. Like a createure neck and the lamp is the head and the eye. I also want same as watcher / searcher light cone effect too. From the lamp"
So the lock is REPLACED: no brace, no shelf, no latch. Stills only, plain shape: no FBX, no clip, no texture.

**The root I picked: on the body frame, at the right shoulder, behind the head plate's back edge.** Not the forearm. Why: on the forearm the lamp stood 6 to 7.3 m up and rocked with every hammer stroke; from the body the neck is steady and can bring the lamp down to 2.5 m in front of a player 3 m from the feet, on screen in a close third-person view.

| | |
|---|---|
| Chain (names for the Coder) | `Neck_Mount` (fixed foot on the cage rail) > `Neck_Root` (post, turns about the body's up axis, local Z) > `Neck_1` > `Neck_2` (booms, local +Z along the boom, bend about local X at the base, twist about local Z) > `Neck_3` (the old lamp frame `Censer`, its length runs along local -Z, bends about local X) > `Lamp_Yoke` (pans, local Z) > `Lamp_Head` (tilts, local X) > `Lamp_Lens` |
| Lengths | post 0.70 m, Neck_1 1.30, Neck_2 1.30, Neck_3 1.10, fork 0.68: first joint to lamp pin 4.38 m (old stalk 1.78 m) |
| Ranges proposed (used in the poses) | Neck_1 50 back to 100 forward (43 back to 93 forward); Neck_2 0 to 95 (5 to 85); Neck_3 30 to 125 (40 to 120); twist collars on Neck_1 and Neck_2 90 either way; pan 170 either way; tilt 0 (square to the fork) to 90 (in line) (8 to 76) |
| Lamp pin height | walk 2.4 to 3.2 m; looking down 1.8 to 2.6; watching 4.6 to 5.4; craned up 5.5 to 6.3 |
| Clearance, frames 571 to 1170 (plant, drop, charged drop, pull-out) | watching, craned up, looking down, left, behind, right (head only): the neck and lamp cross NO other part. Walk hang 402 to 620: nothing. Pulled right back: the fork touches the passing upper arm on 13 frames (674 to 691, 1123) |
| Turning the whole neck | Free to the front and the left. To its right front (15 to 75 degrees) the hammer arm, staff, weight and hoist cables are in the way on most fight frames; behind-right some frames. For a player on the right the neck stays forward and the head pans (about 108 degrees) |
| Cover (8 sides at 10 m, plus the close player's eye), frames 790, 811, 904, 957 | Core: 0 percent hidden, every pose, every side. Head plate: the post hides 6 to 11 percent from behind-right in every pose; looking down, the lamp hides 5 to 8 percent from the front and 11 to 13 percent from the close player. Walk (402): 32 percent from the front, as v13c |
| Light cone | Starts at the lens (0.48 m wide), runs along `Lamp_Head` local -Y. Drawn 24 degrees wide, 14 m long: stand-ins, Coder 3 fits the Watcher's numbers |
| Cost | +212 triangles over v13c |
| Changed on the approved model | The hook bar on the elbow is taken off the upper arm (the neck carries the lamp). Nothing else |

Weak points: `tools/weak29.txt` (the neck is black between the black arm and staff and is hidden from the right side; blocked to the right front; the walk swing must be simulated again from the neck tip; held shapes only, no motion, waking and stowing not checked; the root is a tight fit between three plates, 1 to 3 cm).
In the stills the poses are fixed world directions from a root that moves with the body, so the lamp bobs about 0.8 m through the hammer strokes; in the game the neck should hold the eye steady on the ONE player it follows.

Files: `tools/neck29.py` (build, poses, `CHECK=1` clearance), `tools/cover29.py`, `tools/shep29.py`, `tools/weak29.txt`, `tools/joints29.txt`. Sheets (git-ignored, on disk): `SHEPHERD29_necka.jpg`, `SHEPHERD29_neckb.jpg`.
Build a pose: `POSE=watch|high|down3|left|right|behind|back|walk [FRAME=790] [CONE=1] blender -b <v13c play.blend> -P tools/neck29.py -- <out.blend>`.
After his yes: FBX, re-simulated walk swing, and the wake, track and stow clips (eye leads, neck follows with delay and overlap, heavy, nothing snaps).

## STATUS 2 Jan 2027, SHEPHERD-28: REPLACED by SHEPHERD-29 (the lock is gone). The work light LOCKED UPRIGHT in the attack, stills. Director picked reading A ("1 lamp own arm"); sheet A sent to the Lead, waits for his yes before FBX and clips

Director on v13c: "Doesnt work yet. Another idea. What if in attack mode the lamp swing up into upright position and the leg kinda lock the lamp in upright position. And the lamp head can rotate freely to lock on to us player. Indicate that it still agro to us."
So the lamp resting over the shoulder in the attacks is REJECTED. Walk = hangs and swings as v13c (kept). Attack = the stalk swings up, is locked rigid, and only the head turns (pan and tilt) to follow the player. Both readings of "the leg" were built; the director then picked A, the lamp's own arm with a visible latch. B is dropped (still buildable with `READ=B`, no sheet). Stills only: no FBX, no clip, no texture.

| | A: MAST (PICKED) | B: CATCH ARM (dropped) |
|---|---|---|
| What locks it | A 60 cm brace hinged on the stalk drops into a toothed shelf on the forearm | A bar from a pedestal on the arm drive, always parallel to the upper arm, ends in a fork that grips a collar on the stalk |
| The lamp is rigid with | the forearm: leans up to 20 degrees with the hammer strokes | the body: leans up to 12 degrees |
| Lamp head height when locked | 6.0 to 7.3 m | 6.0 to 7.3 m |
| Locked frames 743 to 1054, new parts against every other part | no crossing (the shelf grazes the elbow housing) | no crossing |
| Walk | the hanging stalk crosses the shelf on 115 of 310 frames | catch bar touches the upper arm on 6 frames, the yoke on 2 |
| Reads from 20 m | only the upright stalk | the long bar reads as a thin second arm |
| Changes the approved walk outline | a small bracket at the elbow | yes: a bar 0.8 m above the upper arm, fork above the elbow |
| Added | 132 triangles, 4 objects | 120 triangles, 4 objects |

Both: the yoke is split off the boom as `Lamp_Yoke` so the head can pan about the stalk; it tilts in the yoke as before. Pan: nothing crosses at any angle, all the way round (I would stop it at 170 each way for the cable). Tilt: nothing crosses from 90 down to 90 up (I would give 60 down, 30 up). Following a player at 11 m needs 8 to 35 degrees down; at 4 m about 55 down.
Timing used for the stills: swings up over 30 frames after the plant hit (712 to 742), unlocks over 30 frames in the pull-out (1055 to 1085).
Where it stands: above and behind the machine's head, because in the attack the elbow is up and back. It is not in front of the chest. It is clear of the hammer and the staff on every locked frame.

| File | What it is |
|---|---|
| `SHEPHERD28_lockA.jpg` | Reading A: weak points; walk, swing up, locked from the player's side; the lock close; head 90 left, on the player, 90 right; charged hit; from 20 m |
| `tools/lamp28.py` | Builds either reading on the v13c .blend (`READ=A` or `B`, `HEADPAN`, `HEADTILT`, `TARGET`) |
| `tools/check28.py` | The lamp and lock parts against every other part on every frame; the head's pan and tilt sweep |
| `tools/cover28.py` | Percent of the core and the head plate seen from 8 sides, with and without the lamp |
| `tools/shep28.py`, `tools/weak28A.txt`, `tools/weak28B.txt` | Sheet builder, weak points |

Open: the swing up and down are keyed, not simulated (on the way down the lamp passes through the forearm for 5 frames); the walk swing must be simulated again with the shelf in it (the stalk crosses it on 115 walk frames); the lock reads at about 10 m, not 20 m; the lamp is very high for a target. Measured: locked upright the lamp hides 0 percent of the core and of the head plate from all 8 sides (frames 790, 811, 904, 957); in the walk the hanging lamp hides 32 percent of the head plate from straight in front. Co-op (for the Coder later): the head follows ONE chosen player, the aggro target.

## STATUS 2 Jan 2027, SHEPHERD-27: PLAY MODEL v13c, the work light hangs in front again and its swing is a baked simulation. Attack pose REJECTED by the director (lamp over the shoulder), see SHEPHERD-28 above

Director on v13b (lamp on top of the arm): "No i like the old one more." He asked for a lamp that swings, collides with hand and body, simulated once and baked.
Model: `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v13c_play.fbx` (40 objects, 12,223 triangles, 6 flat materials, same names and parents). v13b is superseded.
What it does: walk = hangs in front of the chest at full size. Attacks = the elbow goes up and back over the body, so the lamp is carried up and rests leaning forward over the right shoulder, beside the head; thrown up at each hit. It crosses no other part on any frame.
Changed to make that possible: hook 25 cm nearer the centre line on a short bar on the upper arm; a second (sideways) pin, 18 degrees each way; the head hangs level in its yoke, up to 50 degrees.

| File | What it is |
|---|---|
| `SHEPHERD27_lampa.jpg`, `SHEPHERD27_lampb.jpg` | Weak points; walk front beside the approved 24h front; 5 moments walk to plant; attacks from the front |
| `D:/Game Dev/wind-clips/enemy/crane_v13c_lamp_swing.mp4` | The clip (outside git): the whole act at full speed, then walk-to-plant and the hits at half speed |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v13c_play_NOTE.md` | Names, the lamp hinges (axes, stops, rest pose) for the Coder, heights for Systems |
| `tools/lampmap27.py` | Collision map: every pair of hook angles on every frame, counted against every other part |
| `tools/lampsim27.py`, `tools/lamp_swing13c.json` | The simulation (weight on a boom, gravity, bounce, loops settled, clip ends pinned); the baked angles |
| `tools/height27.py` | Heights above ground (head, core, lamp, highest point) in walk and planted |
| `tools/crane_play13.py` | Now also takes `LAMPSIM` (bakes the swing, moves the hook, adds the hook bar) |
| `tools/shep27.py`, `tools/weak27.txt`, `tools/clip27.py` | Sheet, weak points, clip join |

Open: in the attacks the lamp is high (4 to 5 m), not in front of the chest; knocks are sudden; clip ends are bent to fixed poses; the walk sway may be too calm; not opened in Unity.

## STATUS 2 Jan 2027, SHEPHERD-26b: PLAY MODEL v13b (work light at full size, new swing) + the v12 moves as stills. Lamp position REJECTED by the director, replaced by v13c (above)

Lead's pick on 26: the work light goes back to the approved size (66 cm head) and its swing is changed instead; fix the forearm/shield crossing; recount the arm drive cover; one sheet of the v12 moves as stills for the gate.
Model: `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v13b_play.fbx` (40 objects, 12,211 triangles, 6 flat materials). v13 (half lamp) is superseded.
Finding: the full-size lamp is as wide as the arm it hangs from. It cannot get from hanging in front (walk) to hanging down (attacks) without passing through the upper arm or forearm. It now stays on the arm's back side: folded back over the arm in the walk, hanging behind the right shoulder in the attacks. 10 crossing pairs left, none new.

| File | What it is |
|---|---|
| `SHEPHERD26b_modela.jpg` | Weak points, the lamp in the walk and in the attacks |
| `SHEPHERD26b_movesa.jpg`, `SHEPHERD26b_movesb.jpg` | The v12 moves as stills: walk stride, plant, drop, charge haul at three heights (both charge variants), charged drop, pull-out |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v13b_play_NOTE.md` | Names for the Coder, what changed from v13, cover numbers |
| `tools/lampfree26.py` | Map of where the lamp can be: every boom angle on every frame, counted against every other part |
| `tools/lampplan26.py`, `tools/lamp_swing13b.json` | Picks the swing from that map (one side of the arm, loops closed); the curve used |
| `tools/cover26.py` | How much of each weak point shows from 8 sides, plates on |
| `tools/crane_play13.py` | Now also takes `LAMPCURVE`, `YOKE`, `SH_W`, `SH_TH` |
| `tools/shep26b.py`, `tools/weak26b.txt`, `tools/weak26m.txt` | Sheets, weak points |

Open: the lamp no longer hangs in front of the chest (changes the approved front view) and is poorly seen in the attacks; it is held still in the walk; weak points show more than on 24h (arm drive from behind 42%, walk drive from behind 52%); not opened in Unity.

## STATUS 2 Jan 2027, SHEPHERD-26: THE PLAY MODEL: 24h armour built into v12, plain colours. Replaced by v13b (above)

Director on 24h, 2 Jan: "I love it. The best one so far. ... Plainly as this is enough for me in play. So we can pause here too." Detail is PAUSED: no texture pass, no more plate design, no damage painting until he asks.
One model for play: `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v13_play.fbx` (40 objects, 12,211 triangles, 6 flat materials, v12 clips untouched, chest bars out).
The 24h parts were only ever shown standing still; the clash check over every frame found 42 crossing pairs. Six parts were cut (shoulder shield, back wing, hip walls, left hinge bar, walk drive pan, work light at half size); 12 pairs are left, 6 of them old joint overlaps.

| File | What it is |
|---|---|
| `SHEPHERD26_play_modela.jpg`, `SHEPHERD26_play_modelb.jpg` | Weak points, the model from six sides, in two moves, what was cut (as approved beside the play model), numbers |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v13_play_NOTE.md` | Names for the Coder, materials, clips, what the core shader needs, cuts, what still crosses |
| `tools/crane_play13.py` | Builds it from the v12 .blend: runs armour24h.py (and armour21.py) with the cuts, flat materials, export |
| `tools/clash26.py` | Triangle against triangle over frames 402 to 1200, every part against every part it moves against |
| `tools/sweep26.py` | What passes through each armour pan, in the pan's own coordinates (how the cuts were measured) |
| `tools/look26.py` | look25 + `CAM=free VIEW=az,dist,aim xyz,height,lens` |
| `tools/shep26.py`, `tools/weak26.txt` | Sheet, weak points |

Open: lamp head into the upper arm for 19 frames (needs a smaller swing = animation); charge spinner and light slots brush the shield (as in v12); back wing covers less, cover numbers not recounted; not opened in Unity.

## STATUS 2 Jan 2027, SHEPHERD-25: CRANE v12, ANIMATION ONLY: longer stride, weight, rubber-band charge (newest animation). Sent to the Lead

Director, 2 Jan: "let one stride of the robot cover more distance"; "the impact from a step should overlap with the follow through of the body"; "pushing the hammer against a rubber band"; "let the hammer follow through a lot to show the weight of the hammer".
v11b body, same clip names and frames. Walk 0.9 -> 1.6 m a step at the same 3.5 s (0.257 -> 0.457 m/s). Body sinks as the foot falls and the step runs up hips, lean, arm and staff, stack. Blows run through the body in offset waves. The heavy end of the staff lags behind every free swing (soft spring). Charged haul is one pull that slows; tremble and lean grow; quiver at the top. Charge shown two ways: `Weight_Spinner` (A) and `Weight_ChargeGlow` / `M_Crane_ChargeGlow` (B).

| File | What it is |
|---|---|
| `SHEPHERD25_v12_weighta.jpg`, `SHEPHERD25_v12_weightb.jpg` | Weak points, the two walks, measured curves (body vs footfall, staff lag, charge), A and B stills, numbers |
| `D:/Game Dev/wind-clips/enemy/crane_v12_weight.mp4` | The clip (outside git), 117 s: walks side by side, whole act full speed, half speed, A and B side by side |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v12_mecha_8plates.fbx` + `_NOTE.md` | The model, 39 objects, 10,338 triangles |
| `tools/crane_rig12.py`, `tools/crane_rig12_combo.json` | Build script (patches crane_rig11's chain) and the numbers (new key `v12`) |
| `tools/look25.py` | look20 + `WALK=` (the machine really travels, a post every metre) + `CAM=charge` + `HIDE` in combo mode |
| `tools/measure25.py` | Reads real object positions out of a Crane .blend (frames 402 to 1200) for the charts |
| `tools/clip25.py`, `tools/shep25.py`, `tools/weak25.txt` | Clip join, sheet, weak points |

Open: weight is a feel, judged from renders only; body lean against the hammer is small; spinner and slots are plain boxes; not opened in Unity; no clash check.

## STATUS 2 Jan 2027, SHEPHERD-24h GEOMETRY 2: hard flat plates over the dark frame, PLAIN COLOURS (newest). Sent to the Lead

24g (block below) was HELD by the Lead: soft rounded lumps. This pass: flat machined pans (front face, 7-8 cm chamfer, side walls, 5 cm rim), one belt line and one rake on every plate, upper plate over lower, fewer and bigger mounts, four open torso corners showing frame, shoulder back wing.
Stills only, built in memory on v11b. The model file is not changed. No texture work until the director approves the 3D.

| File | What it is |
|---|---|
| `SHEPHERD24h_geometrya.jpg` | Weak points; 3/4 front, front, side, back, 3/4 back, head close |
| `SHEPHERD24h_geometryb.jpg` | Core chamber closed and opened; at 20 m in fog; 8 directions; cover table against 24g; core shader proposal; what changed |
| `tools/armour24h.py` | The pass (plate builder `pan`, mounts, frame, cradle, head, flat colours, stills light, cover numbers) |
| `tools/shep24h.py`, `tools/weak24h.txt` | Sheet tool and the weak points |

Triangles 10,170 (v11b) -> 12,159. The stills add a low key light and a warm chamber light (stills only). Chest bars (`Rags`) still left out. No clash check of the back wing and hip walls against the clips.

## STATUS 2 Jan 2027, SHEPHERD-24g GEOMETRY (HELD, superseded by 24h): one-piece shells over the black frame, PLAIN COLOURS (newest). Sent to the Lead

This replaces the SHEPHERD-24 texture pass below (stopped by the Lead; that block is superseded).
Director, 2 Jan: "I like the armor. Before version more ... showing black body structure is cool design. Dont cover everything"; "Only the core and the module is glowing"; "It felt like pieces of mesh place together. Not one armor piece"; "plain shape and plain color first".
Stills only, built in memory on v11b. The model file is not changed. No texture work until he approves the 3D.

| File | What it is |
|---|---|
| `SHEPHERD24g_geometrya.jpg` | Weak points; 3/4 front, front, side, back, 3/4 back, head close |
| `SHEPHERD24g_geometryb.jpg` | Core chamber closed and opened; 8 directions at eye height; cover table; core shader proposal; what changed |
| `tools/armour24g.py` | The pass: every plate one lofted shell, black mounts, core cradle and cables, head structure, flat colours; also writes the cover numbers (`COVERJSON`) |
| `tools/shep24g.py`, `tools/weak24g.txt` | Sheet tool and the weak points |

Triangles 10,170 (v11b) -> 11,751. Chest bars (`Rags`, five steel bars meant as rags, on the model since v01) are left out of this pass.

## STATUS 2 Jan 2027, SHEPHERD-24: (SUPERSEDED texture pass) REAL DETAIL on the bone white plates, stills (newest). Sent to the Lead

Director, 2 Jan: the noise texture "make it look like camouflage ... We need real detailing"; the chest strip: "use real fabric texture and alpha edge like what we gave before".
Stills only, built in memory on v11b. The model file is not changed.

| File | What it is |
|---|---|
| `SHEPHERD24_real_detaila.jpg` | Weak points; before/after at 3/4 front, front, side, back; at 20 m in fog |
| `SHEPHERD24_real_detailb.jpg` | Close-ups: hip guard, back plate, head, the cloth; what changed |
| `tools/tex24.py` | Paints the new sheet `ArtSource/Creatures/Shepherd/textures/T_Crane_Armour_24.png` (15 tiles, plain white, chips on edges only) |
| `tools/armour24.py` | SHEPHERD-21's pass + lames + maps every flat plate face onto a tile + the cloth. Renders through `look21.py` |
| `tools/shep24.py`, `tools/weak24.txt` | Sheet, weak points |

The chest strip was the part `Rags` (steel bars meant as rags, since v01). Now torn cloth with the picture and cut-out of ART-CLOTH-2 (`ArtSource/Props/TornCloth/v02`).
Triangles 12,584 (v11b 10,170; with SHEPHERD-21 12,360).

## STATUS 2 Jan 2027, SHEPHERD-23b: CRANE v11b = v11 + HOIST CABLE (newest). Sent to the Lead

Ordered by the Lead after v11. Same clip names and frames as v11; use v11b, not v11.
New: the cable (`Cable_Hoist_Run`, `Cable_Hoist_Drop_A`, `Cable_Hoist_Drop_B`, scale is animated), the empty `FX_Staff_Ground` for the ground effects, a harder normal drop (staff driven in 14 cm), a pull-out that starts and stops slowly.

| File | What it is |
|---|---|
| `SHEPHERD23b_hammer_cable.jpg` | Weak points, key poses, staff foot, frame numbers, what changed |
| `D:/Game Dev/wind-clips/enemy/crane_v11b_hammer_cable.mp4` | The clip (outside git): full speed, then half speed |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v11b_mecha_8plates.fbx` + `_NOTE.md` | The model, 37 objects, 10,170 triangles |
| `tools/crane_rig11.py`, `tools/crane_rig11_combo.json` | Now build and describe v11b (key `combo.cable`, `combo.snow_contact`) |

Open: the cable is straight bars and its slack is small; not opened in Unity; no check for the cable passing through the arm.

## STATUS 2 Jan 2027, SHEPHERD-23: CRANE v11, the HAMMER strikes on the OLD clips, two states (newest). Sent to the Lead

Director, 2 Jan: "Not new attack animation. Use the old animation". v10's ground strikes (SHEPHERD-20) misread him and are dropped; files kept.
STATE 1 WALKING FORM (staff on the back): attack = the PLANT. STATE 2 WAKING FORM (staff planted): attack = the drop hammer, normal and charged from the top of the staff.
The pull-out brings it back to walking form when a seen player stays beyond its keep range.

| File | What it is |
|---|---|
| `SHEPHERD23_hammer_two_states.jpg` | Weak points, key poses, where the staff foot stands, the frame numbers |
| `D:/Game Dev/wind-clips/enemy/crane_v11_hammer_two_states.mp4` | The clip (outside git): full speed, then half speed |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v11_mecha_8plates.fbx` + `_NOTE.md` | The model (v06 / v10 body, 10,134 triangles) with the new clips on frames 571 to 1200 |
| `tools/crane_rig11.py` | Builds it. `tools/crane_rig11_combo.json` = the numbers for the game (key `combo`: states, hit frames, staff foot) |
| `tools/clip23.py`, `tools/shep23.py`, `tools/weak23.txt` | Clip join, sheet, weak points. Frames come from `look20.py` with `RIGJSON` = the v11 json |

Open: no cable from the winch to the weight (needs a new moving part). Not opened in Unity.

## STATUS 2 Jan 2027, SHEPHERD-22: DAMAGE STATES as stills. Sent to the Lead; waits for the director

Director, 2 Jan: "the look for mockup is still very rough. It should be more realistic. We also have many state we have to design. 2.1 Module broken. 2.2 Core health... 2.3 ... a bit of death animation. 1 explode, second is die from body damage."

| File | What it is |
|---|---|
| `SHEPHERD22a_module_broken.jpg` | Arm drive and walk drive broken: healthy / broken / how it stands after |
| `SHEPHERD22b_body_health.jpg` | Body at 100 / 75 / 50 / 25 %, plates on and plates off |
| `SHEPHERD22c_core_stages.jpg` | Core whole / cracked / badly cracked / about to go, plates on and core open |
| `tools/damage22.py` | Builds the states in memory on top of `armour21.py` and renders. `STATE=arm,walk,b75,b50,b25,c0,c1,c2,c3` (+ `FX=0`, `FRAME`, `VIEWS`, `HIDE`). Saves nothing |
| `tools/shep22.py`, `tools/weak22a/b/c.txt`, `tools/names22a/b/c.txt` | The sheets; weak points; the object and effect point names for the Coder |

Every state is its own object to switch on (`Dmg_ArmDrive`, `Dmg_WalkDrive`, `Dmg_Body_75/_50/_25`, `Core_Cracks_1/_2/_3`) plus empties `FX_...` for smoke, sparks, fire, oil. The smoke and flames in the pictures are render-only stand-ins.
Biggest open point: with all plates on, the body stages barely differ on the model; they are told by effects. Whether plates should take marks is a decision.
**Not done: the two death animations (core explosion, body death).** By the order they come after these stills are accepted.

## STATUS 2 Jan 2027, SHEPHERD-21: armour + head + lamp pass, STILLS FIRST. Sent to the Lead; waits for the director

Director, 2 Jan: the armour "doesnt cover the core that much on where the armor meet"; the head "looks like no detail at all"; plates "look like a flat plain only. It need to protect or fit together more"; the lamp "should also match design to mecha ... it would be cool if we shoot its lamp".

| File | What it is |
|---|---|
| `SHEPHERD21_armour_head_lamp.jpg` | Weak points, then before / after: core area, three-quarter, front, side, head, lamp; lamp shot out; three plates shot off |
| `tools/armour21.py` | Builds the new parts in memory on the v10 .blend and renders (`OPT=before/after/dead`, env `HIDE`, `VIEWS`). Saves nothing: **the model files are unchanged** |
| `tools/look21.py` | look10.py + a free camera (env `VIEWS`) |
| `tools/shep21.py`, `tools/weak21.txt` | The sheet; the weak points text |

What changed in the pictures: the front and back plates get side lips that wrap the corners in front of the flank plates, a stepped gorget under the hood and an apron; the flanks are longer with hinge barrels and a latch; a thin glowing seam is left at each corner (it belongs to `Cage`); the shoulder guard gets a second layer, hub and bolt ring; the hip guards a hinge; the hood is rebuilt (same outline) with a sensor slit, brow, jaw, cheek vents, bolted cover, hinge, dark rim. Still eight plates, same names and pivots; every new piece is in the mesh of its plate.
The lamp: `Censer` = drop boom + yoke + cable (stays), new `Lamp_Head` = the housing, the target, new `Lamp_Lens` = the light (lit = `M_Crane_Fire`, dead = dark). `Censer_Fire` is gone.
Triangles 10,134 > 12,324 (with 21b below). Not yet: in the model file, its own painted sheet, a clash check against the clips.

**SHEPHERD-21b, same day: cover from every side.** Director: "Some armor like the hips look from the front expose the whole weak point. The armor should protect weak point from many angle."

| File | What it is |
|---|---|
| `SHEPHERD21b_armour_cover.jpg` | Weak points, the table (weak point x 8 directions = hidden / seam only / exposed, before, after, plate off), the 8 views, each weak point before / after / plate shot off |
| `tools/cover21.py` | Measures it: rays from an eye at 1.65 m, 10 m away, 8 directions, to points over each weak point. `OPT=before/after blender -b <v10.blend> -P cover21.py -- <out.json>`. Results in `work/cover21_before.json`, `work/cover21_after.json` |
| `tools/shep21b.py`, `tools/weak21b.txt` | The sheet; the weak points text |

Added in `armour21.py` (env `WRAP=0` turns it off): hip guards get front, back and top walls (both hips); the shoulder guard gets a cowl round the arm drive, open 56 degrees where the arm leaves; a new fixed frame part `Drive_Pan` (child of `Hips`) behind the walk drive.
Left open: arm drive 15 % from the front-left, walk drive 22 % from behind (the thigh swings there). **The cowl needs plate 6 to turn with `UpperArm`** (today it is a child of `Body`): a rig change, to agree before the real build.

## STATUS 2 Jan 2027, SHEPHERD-20: Crane v10, GROUND STRIKES. Clip + sheet sent to the Lead; waits for the director

Director, 2 Jan: "So no swinging anymore." Call slam, pulse, charged slam (ring 5.7 m round where the hammer lands). Built on the v06 body, no waist turn, no cut. The v10 sweep poses and the staff joint are cancelled; on the waist: "Wait for animation".

| File | What it is |
|---|---|
| `SHEPHERD20_ground_strikes.jpg` | Weak points, key poses of the three strikes, what the player sees, where the hammer lands, the numbers |
| `D:/Game Dev/wind-clips/enemy/crane_v10_ground_strikes.mp4` | The clip (outside git): full speed, then half speed from 25 s. 53 s |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v10_mecha_8plates.fbx / .blend / _NOTE.md` | The model and the note for Coder 3 (33 objects, 10,134 tris, frames 0 to 1024) |
| `work/crane_rig10A_8.json` | Numbers for the game, key `combo` (hit frames, where the hammer lands, steps, thuds) |
| `tools/crane_rig10.py` | Builds v10: `EIGHT=1 STYLE=A PAINT=W blender -b -P crane_rig10.py -- <fbx_out_dir> <work_dir>` |
| `tools/look20.py` | look10.py combo mode + a ring on the snow at each hit (render only) |
| `tools/clip20.py`, `tools/shep20.py`, `tools/weak20.txt` | Join the clip; build the sheet; the weak points text |

Hit frames: call 660, pulse 718 (beat 1.67 s), charged 848 after a 4.5 s charge. Lands 6.1 m (call, pulse) and 3.8 m (charged) forward of the root, 1.56 m to its right.
Weak: the charged slam lands close by my choice; the hammer lands off the centre line; the lamp passes through the right thigh after the charged slam; no ground effect in the model; not opened in Unity.

## STATUS 2 Jan 2027, SHEPHERD-19: three waist options as stills. SUPERSEDED: the director dropped the swings; no pick needed

Director on v09, 2 Jan: "i also dont like the cut at the waist. Remove the cut. Lets think of something else"; swings should start with the hammer over the shoulder; "the animation time is almost ok tho". Paint is LOCKED (bone white on the eight plates only, black steel, the core the only red).

| File | What it is |
|---|---|
| `SHEPHERD19_waist_options.jpg` | A skirt + ring wall, B no waist turn (feet), C the shoulder turns. Same pose (frame 647, turned 84 degrees), side and three-quarter, what cuts and what it costs |
| `tools/waist19.py` | Builds each option in memory on a .blend and renders it through look10.py, or measures what passes through what (`OPT=A/B/C ACT=render/measure`). Saves nothing |
| `tools/crane_rig9.py` | New switch `WAIST=DEEP`: v06's deep body with v09's motion (for B and C). Give it a scratch output folder with a copy of `textures/`, or it overwrites v09 |

Measured (all combo frames 571 to 1109): A adds belly plate / flank plates / core into the ring wall in the slam only (frames 882 to 1059), free turn 180 degrees each way in the test pose; B adds nothing; C adds 18 pairs (lamp, raised arm, staff into body and hood), free turn 30 degrees out to 75 in. B's "about 50 degrees a swing from the feet" is my estimate, not a measurement.
Next, after the pick: v10 poses (each swing from the hammer high over the shoulder, a full swing), timing kept, no joint in the staff yet.

## STATUS 2 Jan 2027, SHEPHERD-18: Crane v09, the combo as a WEIGHT pass + turning ring at the waist, A mecha only. Shown to the Lead; STOPPED

The director, 2 Jan: "The animation should show that the hammer is really heavy.. and it if need to be slow then slow. To show the weight and scale. Keep the staff long." Also decided: "Mecha" (B knight dropped, files kept), turning ring "Yes", bone white on the armour.

| See | What |
|---|---|
| `D:/Game Dev/wind-clips/enemy/crane_v09_combo_weight.mp4` (outside git) | Full speed: one round and the recovery. Then one round at half speed. Then the rest into the next round. The bar at the bottom is the beat |
| `SHEPHERD18_combo_weight.jpg` | Weak points, the beat, where the weight shows, the waist before and now, numbers per swing, clip frames, changes for the game |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v09_mecha_8plates.fbx` / `.blend` / `_NOTE.md` | The model: 34 objects (new `SlewRing`), 10,454 triangles, frames 0 to 1109, bone white plates on black steel in the file. The note lists every change for Coder 3 |

One round is 15.9 s (v08: 7.8 s): wind-ups 3.2 / 1.3 / 4.6 s, strikes 0.75 / 0.75 / 0.5 s. Six foot steps a round. Waist clashes: 32 pairs in v08, 1 now.

Weak points: slow (by order); no snow effects in the model; short steps; the staff is one rigid bar (one joint above the heavy end would buy the most); reach grew to 6.0 / 6.4 m; the waist reads thin; arm and lamp still cut into the shoulder. Not opened in Unity.

Tools: `tools/crane_rig9.py` (`EIGHT=1 STYLE=A PAINT=W`), `tools/clip18.py`, `tools/shep18.py`; checks `tools/check10.py` (write its json to `work/check17_mecha.json`, NOT over the rig json), `tools/range10.py`.

## STATUS 2 Jan 2027, SHEPHERD-17: PAINT DECIDED, bone white armour on black steel. Shown to the Lead; STOPPED

The director, 2 Jan: "I meant bone white at the armor". Pale = the eight plates that can be shot off; everything else is black steel. This replaces the full-shroud picture of SHEPHERD-16.

| See | What |
|---|---|
| `SHEPHERD17_bone_armour.jpg` | A and B: whole machine, sides, back; three plates shot off; the game's fog at 12 m and 20 m (plain, dirty, all dark); two wind-up poses from 5 m |
| `ArtSource/Creatures/Shepherd/textures/T_Crane_Armour_5A_FW.png`, `_5K_FW.png` (plain), `_FD.png` (dirty), `T_Crane_Yellow_FW.png`, `_FD.png` (drives: black) | The paint. Made by `tools/tex17.py`. No words, no red |

Painted pale: the eight `Plate_*` objects only, through `M_Crane_Armour`. Black: all else; the drives' paint (`M_Crane_DrivePaint`) is black too. Base is the body's own forged steel (`T_Crane_Steel6`), no gold. The paint is a texture swap at render time (`look10.py`, env `ARMOUR_TEX` / `YELLOW_TEX`); **the v08 model files still carry the old paint** (poured gold on A, knight on B) until a paint is approved and the models are rebuilt.

Weak points:
1. At 20 m in the game's fog the pale plates are gone; the black frame, lamp and smoke carry the shape. Dirty plates do not fix it.
2. From the front the armour hardly shows: the plates sit on the sides, top and back.
3. At 12 m it works and is not a white machine. Shot-off plates show black steel and the core clearly.
4. B shows more white than A.

Tools: `tools/tex17.py`, `tools/look10.py` (env `HIDE` = plates shot off), `tools/shep17.py`.

## STATUS 2 Jan 2027, SHEPHERD-16: the combo in THREE RHYTHMS, and SHROUD on the whole machine (shroud picture replaced by SHEPHERD-17)

The director, 2 Jan: "It shouldnt be too rigid same rhythm or else it is too easy to dodge .. so the animation should consider the long wind up time and fast swing. And come up with 3 attack combo." And: "Can i see shroud too".

| See | What |
|---|---|
| `D:/Game Dev/wind-clips/enemy/crane_v08_combo_rhythm.mp4` (outside git) | 37 s. Full speed on A mecha (combo, rest, round again, rest, recovery), then from 20.8 s one round at half speed on B knight. The bar at the bottom is the beat |
| `SHEPHERD16_combo_rhythm.jpg` | The beat, the three wind-up poses, where each strike ends, the numbers per swing, clips and frames |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v08_mecha_8plates.fbx`, `_v08_knight_8plates.fbx`, `PH_ShepherdCrane_s0_v08_NOTE.md` | v06 eight plates + 9 clips (frames 571 to 875). Replaces v07 |
| `SHEPHERD16_shroud.jpg` | Shroud on A and B: whole machine, sides, back; in the game's fog at 12 m and 20 m beside the dark paint; the MIX on A |

Weak points, combo:
1. Reach is 5.7 to 5.9 m, not 5 m: the staff is 6.5 m and held at its top.
2. The turned body cuts into the hips (no turning ring). The forearm and the lamp pass through the shoulder parts on more frames than before.
3. The feet do not move; the turn toward the player is the game's and is not in the clips.
4. Wind-up 1 from the carry (1.5 s) is the least heavy moment.
5. The core glow is a render and a curve in the json, not in the model. Blender only.

Weak points, shroud:
1. At 20 m in the game's fog the pale armour is gone; the dark frame is what is left and the machine looks thinner.
2. At 12 m it reads as a pale machine, less heavy; the armour becomes the quiet part.
3. The MIX (dark plates, bone white blocks) reads as dark paint with chips from 12 m. It would need whole plates in white.
4. A and B differ least in this paint. My pick stays A, dark.

Tools: `tools/crane_rig8.py`, `tools/look10.py` (modes `combo`, `dist`), `tools/clip16.py`, `tools/shep16.py`, `tools/tex16.py` (the MIX paint), `tools/shep16b.py`.

## STATUS 2 Jan 2027, SHEPHERD-15: the close attack as a THREE-SWING COMBO. REPLACED by SHEPHERD-16 (v07 had one beat three times and 8 m reach)

The director, 2 Jan: "the attack should a slow and large swing. ( elden ring style ). Alot of anticipation. And very fast swing. 3 combo if we can doge it so it but still in the range it keep attacking unless we move away."

| See | What |
|---|---|
| `D:/Game Dev/wind-clips/enemy/crane_v07_combo.mp4` (outside git) | The combo from behind the player and from above. Part 1: three swings and the recovery. Part 2: the player stays, it goes round again |
| `SHEPHERD15_combo.jpg` | The three wind-up silhouettes, where each strike ends, the frames |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v07_mecha_8plates.fbx`, `_v07_knight_8plates.fbx`, `PH_ShepherdCrane_s0_v07_NOTE.md` | v06 eight plates + 8 clips (frames 571 to 1000). Old clips keep their frames |

Weak points:
1. The body now turns at the waist and cuts into the hips: the model has no turning ring. Mostly hidden between the hip guards. The fix is a model change, not done unasked.
2. The feet do not move in the whole combo.
3. Strikes are 5 and 6 frames: a blur. The player must read the wind-up.
4. Leaving the combo after swing 1 or 2 has no clip; the game must blend to Stand.
5. Blender only. Clip and sheet show A mecha; B has the same clips.

Tools: `tools/crane_rig7.py`, `tools/look10.py` (mode `combo`), `tools/clip15.py`, `tools/shep15.py`.

## STATUS 2 Jan 2027, SHEPHERD-14: TWO OPTIONS + the detailed body under the armour. Verdict on A or B still open

The director, 2 Jan: "So make it 2 options. And make the inner structure have alot of detials too ... All very detail showing how big this machine is. Through small details."

| See | What |
|---|---|
| `SHEPHERD14_two_options.jpg` | A mecha + poured gold against B knight + knight steel, 1.8 m figure, the other paints as a small strip under each |
| `SHEPHERD14_body_details.jpg` | The body details close up, what was added and its size, the triangle budget |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v06_mecha_8plates.fbx`, `_v06_knight_8plates.fbx`, `PH_ShepherdCrane_s0_v06_NOTE.md` | The two models, EIGHT plates (director, 2 Jan: a hip guard on both hips; the seven-plate variant is dropped). v04's pivots, names and clip frames, plus `Plate_8_HipGuardRight` |

Weak points:
1. From 12 m the two options still look alike; the small details are a texture of light lines at that range and work from about 8 m.
2. A first layer (about 55 parts), not yet "a lot". Shins and forearm got little: details there blocked the knee (step height fell from 1.2 m to 0.5 m) and hit the lamp chain, so they came off again.
3. The staff shaft stays bare (the weight sweeps it). The core's feed pipes to the drives are still the thin glowing lines.
4. Rivets and seams are texture only and read as grain.
5. Triangles with eight plates: A 10,134, B 10,884 (v05, seven plates: 7,780 and 8,394). With both hip guards on, the thigh ladders and pipes show only from behind and below. No far version built; v04 (6,368) would serve.
6. Old fault stays on A: forearm through the shoulder guard on 47 frames. Blender only, not Unity.
7. The paint strips are the SHEPHERD-13 renders (armour paint only, before the body details).

Tools: `tools/crane_rig6.py` (v05 + body details; run with env `EIGHT=1`), `tools/tex14.py` (steel tile with seams and rivets), `tools/look10.py` (mode `body`), `tools/shep14.py` (sheets).

## STATUS 2 Jan 2027, SHEPHERD-13: the armour MODELLED, A mecha hard surface against B knight trial. Superseded by SHEPHERD-14 (two options, detailed body)

The director, 2 Jan: "It still doesnt look technological design hard surface. It need more mecha hardsurface shape", and as a trial: model and texture the armour like knight armour.

| See | What |
|---|---|
| `SHEPHERD13_armour_A_vs_B.jpg` | A against B, same camera: left side, back, front, three-quarter. Weak points first, my view (A) |
| `SHEPHERD13_faith_paint_on_shapes.jpg` | The five faith paints on both shapes. This replaces SHEPHERD12's sheets as the paint picture |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v05_mecha.fbx`, `_v05_knight.fbx`, `PH_ShepherdCrane_s0_v05_NOTE.md` | The two trial models. v04's body, pivots, names and clip frames |
| `D:/Game Dev/wind-clips/enemy/crane_v04_half_speed.mp4` (outside git) | The half-speed motion, v03 left, v04 right (side by side, not above and below: the machine is tall). 26.5 s |

Weak points:
1. From 12 m and more A and B look almost the same. The plate outlines are the approved ones; the difference is inside the plates and shows from about 8 m.
2. A is stepped blocks (4 to 28 cm deep), not wild mecha. Fins or wings that break the outline would change the approved silhouette; not done unasked.
3. B reads as old boiler plate more than as a knight: keel, flutes and lames are shallow at this count and dark steel hides them. The helm pushes towards "a man in armour".
4. Dark paint hides the modelling; only the pale SHROUD shows it, and SHROUD melts in fog. A mix (dark plates, a few bone-white blocks) is offered, not made.
5. The chest faces the ground (the body leans), so it is the plate seen least.
6. Triangles: 6,368 before; A 7,780; B 8,394.
7. Checked in Blender only, not in Unity. FBX read-back of both: 32 objects, every object on every checked frame where v04 has it (difference 0.0).
8. KNOWN FAULT on A: the forearm passes through the new shoulder guard on 47 frames (v04 and B: 6 frames). Three tries at thinning it did not cure it; it needs a proper look before A is used.
9. The thicker chest pushes the rags 0.08 m forward, so a raised foot meets them sooner: shin fold 38 degrees (was 46), foot tilt on a 1 m step 52 and 14 degrees (were 60 and 26). The rags are cloth; the Coder may let the foot pass through them.
10. The pictures were rendered before the last small fix to A's shoulder guard and hood cheeks (a few cm); the views shown do not change in any way you can see.

My view: A for the shape; keep "knight" as paint and trim on A. Paint pick on A: c POURED GOLD.

Tools: `tools/armour5.py` (both styles as plate data), `tools/crane_rig5.py` (env `STYLE`, `PAINT`), `tools/tex13.py` (tex12's five schemes on armour5), `tools/look10.py` (mode `ab`), `tools/shep13.py` (sheets).

## STATUS 2 Jan 2027, SHEPHERD-12: faith colour ideas + the Crane v04 at half speed. Superseded in part: the paint sheets are redone on the new shapes (see above); the v04 motion stands

The director on v03: the kit armour stands; olive is "too military", he wants it to relate to faith (knight? gold?) and asks for ideas; the Shepherd moves too fast and feels weightless, about x0.5, hammer too; the walk is too fast just before the foot lands.

| See | What |
|---|---|
| `SHEPHERD12_faith_colours_1.jpg` | Five paint schemes on the same v03 model and camera: close, three-quarter, and 26 m off in the game's 19 m fog. Weak points first |
| `SHEPHERD12_faith_colours_2.jpg` | The five close on the chest, what each is, the liturgy words, my pick (c POURED GOLD), and why faith from far needs shape, not paint |
| `D:/Game Dev/wind-clips/enemy/crane_v04_half_speed.mp4` (outside git) | Left v03, right v04, in step: heavy walk, wind-up, swing, plant, hammer |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v04.fbx` + `_NOTE.md` | v03's model with the new motion; new clip frame table and impact frames for the Coder |

Weak points:
1. Paint alone reads only close up: at 26 m in real fog four of the five schemes look the same. Faith from far needs a shape (cloth, chains, a halo of spikes), which touches the approved outline.
2. Gold against the bronze drives (worst in b), yellow-black drive bands against gold (so a, b, c use bone white and black), a second red in d, pale plates melting in fog in d.
3. The KNIGHT cloth is a mock-up drawn only in the picture, not in the model.
4. The liturgy (HER HAND, HER ROAD, HEART) hides what a part does; the plain word could stay small under it.
5. v04 walks at 0.26 m/s: very slow for a fight. A design question for the Lead, not an art one.
6. Slowing by a time warp also slows the ring-out after each hit; I kept that part nearer the old speed, but it is a retime, not new animation.
7. v04 still wears the olive paint. Not opened in Unity. Fog in the clip is 42 m; smoke, sparks, red light and the camera shake are hand-drawn (the real shake is the Coder's).

Tools: `tools/tex12.py` (the five atlases, hooks into tex11.py), `tools/look10.py` (modes `faith` and `seq`, env `ARMOUR_TEX`, `YELLOW_TEX`, `FOG`, `CLOTH`, `RIGJSON`), `tools/shep12.py` (sheets), `tools/crane_rig4.py` (v04 = crane_rig3.py with the retime), `tools/clip12.py` (the clip).

## STATUS 2 Jan 2027, SHEPHERD-11: the Crane v03. Verdict: armour direction stands, colour and motion change (see above). Kit-style armour made old, wordless markings, drives that read as vital. Shown to the Lead; STOPPED, waiting for the verdict

The director on v02: armour shape and detail in a kit-mecha language with its decals, but old and worn; the drives must show they are important.

| See | What |
|---|---|
| `SHEPHERD11_crane_v03_front_right.jpg` | v02 left, v03 right: three-quarter front and right side, day look, player for scale; colour scheme A (pick) and B |
| `SHEPHERD11_crane_v03_armour_drives.jpg` | Armour close with markings; each drive with its plate on and off; drive ideas table; budget |
| `D:/Game Dev/wind-clips/enemy/crane_v03_walk_swing_plant_hammer.mp4` (outside git) | v01 walk above the heavy walk on v03, then heavy walk, wind-up, swing, plant, hammer; the staff drags |
| `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v03.fbx` (+ `_8plates`, `_schemeB`, `.blend`, `_NOTE.md`) | The model. v02 and v01 are untouched |

- Built by `tools/armour3.py` (the plates as data), `tools/tex11.py` (the painted atlas), `tools/crane_rig3.py` (the model), `tools/look10.py` modes `close`, `stills`, `cmp`, `clip`, `tools/shep11.py` (sheets + note).
- 6368 triangles (v02 5928); 6472 with the eighth plate. 32 objects, none added, renamed or moved. All clips, pivots and the frame table are v02's; FBX read-back differs from v02 by 0.
- Range test (`work/range11.json`): same as v02 or 2 to 4 degrees more; 1 m step and free staff hold; no new graze in any clip.
- Own design: general kit style only. Words and numbers (allowed by the director 2 Jan) are invented: unit 07 / CR-07 of FOUNDRY 3, and short crew stencils. No AI. No photo in the armour atlas.

Weak points, frank:
1. A first step to the kit look. Plates are still simple shapes at this budget; more cut edges and small parts would cost triangles.
2. Only the big 07 reads at play distance. Small words read at about 5 m. At 30 m in fog: colour blocks, hazard bands, red triangles, the 07.
3. The hood only got paint.
4. The walk drive is still half hidden by plate 7; only its yellow rim and smoke show until the plate is off.
5. Olive green is new in our world; scheme B (bone white) is the safer one.
6. Wear is painted, not modelled. Housings were not made bigger (that would change the approved outline); no cages.
7. Fog in stills and clip is 42 m, not 19 m. Emits are hand-drawn. Not opened in Unity.

## STATUS 2 Jan 2027, SHEPHERD-10 item 2, two more adds on the Crane v02: terrain + 1 m step, staff drags on any ground, heavier walk. Carried into v03 above

The director: "Make sure the shepherd can walk on terrain and walk up 1 meter step". "The staffs need to drag on every ground terrain". "Make the walk animation heavier too".

- Same files, rebuilt: `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v02.fbx` and `..._v02_8plates.fbx`. v01 untouched. The Coder's note `PH_ShepherdCrane_s0_v02_NOTE.md` has three new sections at its end: pivot names and free ranges, the staff, the `WalkHeavy` clip.
- Picture for the Lead: `SHEPHERD10_crane_v02_terrain_walk.jpg` (the two earlier pictures were re-rendered with the new legs). Clip (outside git): `D:/Game Dev/wind-clips/enemy/crane_v02_walk_swing_plant_hammer.mp4`, now v01 walk above v02 heavy walk, then heavy walk, wind-up, swing, plant, hammer.
- Found by test, then fixed in the mesh (pivots, names, outline unchanged): the shin went through the thigh at a 0.3 m step and the weight cut the shoulder guard at rest. Now the lower thigh and the heel are forks, the shoulder stack is slimmer, the weight is 0.32 m across.
- Result (`tools/range10.py`, mesh overlap test): one foot up 1.0 m is clean at every tested place with the hips at rest height (1.0 to 1.6 m by place); with the hips 0.25 m lower some places stop at 0.8 m. The staff's hand pivot `Staff` turns free all the way round; tip up 1 m = +10.5 degrees, tip down 1 m = -11.8 degrees. Rule for the arm: grip at least 0.9 m from the shoulder pivot.
- Drag shoe on the staff's dragged end: a wedge with a flat sole at the drag angle and worn bolted runners.
- Heavy walk = NEW clip `WalkHeavy`, frames 230 to 314 (loop 230 to 313), 0.514 m/s, 3.5 s a cycle, footfalls on 242 (left) and 284 (right). The old `Walk` and all frames 0 to 229 are exactly as in v01 (read back: 0.0 off), so the fight room does not break.
- 5928 triangles (8-plate file 5984). 32 objects as before.
- Tools added or changed: `tools/range10.py` (ranges, steps, and a scan of every clip frame for parts passing through each other), `tools/look10.py` (modes `fit`, `step`, `cmp` added), `tools/shep10c.py` (picture 3 + the note sections), `tools/clip10.py` (joins the clip), `tools/check10.py` (also reads the heavy walk frames). No AI.

Weak points:
- The step and the bump are poses made by hand. Nothing is tested in Unity; the Coder owns the motion.
- 1 m is the edge of the leg's reach, not the middle. Lowering the hips makes it worse.
- The walk now sinks the body 0.25 m, the hammer blow 0.26 m: close. The blow still pitches more. If the walk steals the drop's weight, lower the walk's sink in `crane_rig2.py` (`p_heavy`).
- 0.51 m/s is slow (old walk 0.75).
- Old clips keep two small faults I may not fix without changing v01's motion: the forearm grazes the shoulder guard on 5 frames of `Walk`, the lamp passes the arm drive on 11 frames of the swing. `WalkHeavy` is clean.
- `WindUp` starts from the old walk's end pose; from `WalkHeavy` it needs a cross-fade of about 8 frames.
- The rags and icicles are rigid and do not swing late; only the lamp does.
- The shoe's sole is cut for flat ground; on a bump it rides on toe or heel.
- Clip and stills still use 42 m fog, and the emits are hand-drawn balls.

NEXT: nothing until the Lead answers.

## STATUS 1 Jan 2027, SHEPHERD-10 item 2: the Crane v02, the look pass + the director's add. Superseded in part by the block above (triangle count, legs, clip)

The director: "Can we have art do the model better? One pass." Then: "Please have art make it looks cool and lonely dreadful old machine. And make the armor looks cool and very clear that these are armor. Seperately from the body and module ( emit something )".

- Model: `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v02.fbx` (+ `.blend`, `textures/T_Crane_*.png`, and `..._v02_8plates.fbx` with a right hip plate). v01 untouched. Note for the Coder: `PH_ShepherdCrane_s0_v02_NOTE.md` there (what changed, the three emitters alive / damaged / dead, sizes). All on disk; git holds only the notes.
- Pictures for the Lead: `SHEPHERD10_crane_v02_front.jpg`, `SHEPHERD10_crane_v02_right.jpg`. Clip (outside git): `D:/Game Dev/wind-clips/enemy/crane_v02_walk_swing_plant_hammer.mp4`.
- Tools: `tools/tex10.py` (textures from the studio's CC0 photo sets), `tools/crane_rig2.py` (the model; takes setup, pivots and clips straight from `crane_rig.py`; `EIGHT=1` adds the eighth plate), `tools/look10.py` (day-look stills, close checks, the clip, and the hand-drawn emits), `tools/check10.py` (reads an FBX back), `tools/shep10b.py` (sheets + note). No AI.
- Three kinds, on purpose: BODY = bare black pitted steel with rust runs (warm from its works, so no frost). ARMOUR = pale frozen plates with a dark rim and bolts, held OFF the body on posts with a gap (far from the heat, so rimed). MODULES = oily bronze, and they emit.
- Emits, my pick of three ideas: CORE = a red light that pulses and leaks through the armour gaps. WALK DRIVE = black smoke from a stack behind the hip guard, a puff per step. ARM DRIVE = sparks falling from under the shoulder guard when the arm works. Three empties mark the places: `Emit_Core`, `Emit_WalkDrive`, `Emit_ArmDrive`. The effects themselves are the Coder's to build.
- Old: pits, rust runs, a splint clamped on the right shin, hanging tatters, frost on what faces up.
- 5572 triangles (v01: 1200). The 28 old objects, names, tree, pivots unchanged; 4 new objects (`Stack_WalkDrive` + 3 empties). Same 230 frames, none moved, no retime.
- Checks: rig against the pose function 0.00000 m; v02 FBX read back against v01 FBX on 12 frames, every old object's place and turn identical.

Weak points:
- Still a low model from one pass. Whether it is "cool" is the director's call.
- The armour is pale, lighter than the studio's usual dark frosted steel. It separates well from the body; in heavy fog pale plates fade first.
- The emits in the pictures and clip are hand-placed balls, not real effects.
- The clip is shot from its right, so the walk drive's smoke (on its left) is half hidden behind the body.
- Day-look stills and clip use thinner fog (42 m) than the game (19 m).
- Textures are photo tiles by box projection; rust runs and pits repeat. No hand-painted wear at real edges.
- Not opened in Unity. Plates and modules carry bolts and teeth, so a convex collider wraps them.
- 5572 triangles; about 3500 is reachable.
- Plates still open between 7 and 8; both files exist.
- A Blender backup `PH_ShepherdCrane_s0_v02.blend1` sits in the Shepherd folder (git ignores it); a safety check stopped me deleting it.

NEXT: nothing until the Lead answers. Do not start another pass unasked.

## STATUS 1 Jan 2027, SHEPHERD-10 item 1: the Crane as a GAME MODEL for the fight room

The director: "I agree sheperd fight need playable first". Before that, on SHEPHERD-9: "I want to stay at 2 so maybe on the 2 hip for 2 legs. Only left leg has kinetic module. And right arm is the top kientic module ? And the 4 sides i think okay." = two kinetic modules only, walk drive at the LEFT hip, arm drive at the RIGHT shoulder, four body plates round the core approved.

Item 1 is done:
- Model: `ArtSource/Creatures/Shepherd/PH_ShepherdCrane_s0_v01.fbx` (+ `.blend`; both stay on disk, git ignores models). Note for the Coder beside it: `PH_ShepherdCrane_s0_v01_NOTE.md` (names, tree, pivots, sizes, which plate hides what, clip frames).
- Picture for the Lead: `SHEPHERD10_crane_game_model.jpg`.
- Hit shapes: the top section of `HIT_SHAPES.md`.
- 28 objects, 1200 triangles. 7 plates, 2 modules and the core are each their own object. Legs, arm, staff, weight and lamp hang on pivots in a plain tree (no bones). 7 clips on one timeline: Stand, Walk, WindUp, SwingPlant, HammerLoop, ArmDead, Crippled.
- Made by `tools/crane_rig.py` (takes its poses from `tools/cc7.py`, so it moves like the approved clip) and `tools/shep10.py` (sheet, note, hit shapes). No AI.

My pick for the right hip: NO guard, a bare bearing cap. So 7 plates, not 8. It opens the view to the right body plate.

Weak points:
- Not opened in Unity. The FBX was read back into Blender and matched on every checked frame.
- The clips are one take; the Coder cuts them by the frame table in the note.
- The hammer loop hauls the staff back up 0.16 m while the weight rises so it can loop; the film drove it deeper each blow.
- ArmDead and Crippled are my own poses, not seen by the director.
- Seen from its right in the carry pose, the arm and the staff cross the shoulder guard and the right body plate.
- Nothing plays the way back from planted to walking, and there is no "hammer while crippled" clip.
- Still plain blocks; the two drums still look alike.

NEXT (item 2, ordered, not started): own shapes for the two guards and two modules (gear ring and cable drum for the arm drive, spoked flywheel and crank for the walk drive), a faint seam glow for the core, then the heavy walk and heavier drop clip on this body. Legs stay as approved. Report after each item; tell Coder 3 nothing, the Lead passes it on. No AI tools on this model without asking the Lead.

## STATUS 1 Jan 2027, SHEPHERD-9: the core behind BODY PLATES; each weak point under its plate

The director on the SHEPHERD-8 plates: "I think we have to have armor protect its core too. It should be like a body plate. And shooting it open a core location facing the player so we can start shooting it. Also can i see how the module weak point will situation under the armor. That hides it ?"

- `SHEPHERD9_core_body_plates.jpg`: the whole body with plates ghosted (core, arm drive, walk drive inside), the core in three steps (plate on, plate cracking and falling, window open), the core from 15 m, and the count.
- `SHEPHERD9_modules_under_plates.jpg`: the arm drive under the shoulder guard and the walk drive under a hip guard, three steps each, and each from 15 m.

What changed in the body (my proposal):
- The torso is a CAGE: two blocks, a spine, four posts, two ribs. The core, a ball 0.54 m across, hangs in the middle.
- The fire slot that was always open is gone. Four BODY PLATES close the cage: front (breastplate), back, and one on each flank. Breaking one opens a window about 1.1 by 0.75 m on that side only.
- The count stays 8: hood, body front, body back, two flanks, shoulder guard, two hip guards. The SHEPHERD-8 table below (chest and back pairs) is replaced by this.

Weak points:
- On the arm side the flank plate is almost hidden behind the shoulder guard and the hip guard; the core window there is a narrow gap.
- From the front the planted staff and weight stand in front of the breastplate.
- The core is a small target. The 15 m pictures are zoomed in 3 times; without zoom it is a dot.
- No glow at the plate seams is drawn, so with all plates on nothing shows where the core is.
- Shoulder guard and hip guard are the same round disc; both machines are plain drums. They need their own shapes.
- I assume breaking either flywheel stops the walk. Systems must say.
- The plate falls in two clean halves, a stand-in for a real break.
- The SHEPHERD-8 clips were rendered before this change and still show the old body; in black they look almost the same.

Made with `tools/cc7.py` (set `armour`, variant B) and `tools/shep9.py`. No AI.

## STATUS 1 Jan 2027, SHEPHERD-8: the CRANE is chosen; armour on it, heavy walk, heavier drop

DECIDED by the director on SHEPHERD-7: "I like the crane. b where it stand up." Body B CRANE and swing B. Then on the clips: "I like this direction... i think the leg is okay now. But please see where you can add armor. Also i want the walk to feel heavy too. But the staffs dropping need to be mor heavy. So please balance that." So the legs stay as in the clip (0.42 m) and no proportion variants are wanted. A, C, D and the head-beats-ground swing are dropped.

- `SHEPHERD8_crane_armour.jpg`: the 8 plates in blue on the Crane as in the clip, side and three-quarter, the other side and behind, plates shot off (two modules in green, core slot in red), planted, and three more places for armour in orange.
- Clips, 24 fps, 14.3 s, OUTSIDE git in `D:/Game Dev/wind-clips/enemy/`: `cross_carrier_crane_heavy_side.mp4`, `cross_carrier_crane_heavy_threequarter.mp4`. Key-frame strips: `SHEPHERD8_crane_heavy_side_keyframes.jpg`, `SHEPHERD8_crane_heavy_threequarter_keyframes.jpg` (copies beside the clips).

The balance of weight, lightest to heaviest:

| Beat | What it does |
|---|---|
| Step | One step every 1.7 s. The foot is hauled up slowly and comes down hard. The body sinks 0.2 m and nods, stalls, then heaves on. A print, a small ring of shoved snow, a few clods. Camera shake 0.09. |
| Wind-up | 1.7 s (was 1.0 s). It sinks, pulls back 0.3 m and holds. |
| Blow of the weight | The fall speeds up to the end and stops dead. 0.1 s freeze. The staff is driven 0.16 m deeper each blow. The body sinks 0.26 m, the censer and chains jolt. 60 clods, two rings to 7.5 m. Shake 0.5. A roller bursts from flat snow. |
| Stab of the staff | The heaviest. The staff lags, whips over, goes 0.8 m into the ground. 0.17 s freeze. The body sinks 0.34 m. About 100 clods with big ice blocks, rings to 9.5 m, cracks. Shake 0.75. |

Plates and modules (my proposal, cover rules from the Systems page):

| No | Plate | Covers |
|---|---|---|
| 1 | Hood | nothing |
| 2, 3 | Chest, upper and lower | the core, from the front |
| 4, 5 | Back, upper and lower | the core, from behind |
| 6 | Shoulder guard, the thickest | the ARM DRIVE (module 1) |
| 7, 8 | Hip guards | the WALK DRIVE (module 2) |

More armour, in orange on the sheet, not in the 8: an arm guard on the upper arm and a thigh plate on each leg. To stay at 8: drop the hood, make chest one plate and back one plate, add those three.

Weak points:
- I read "the staffs dropping" as both the stab and the weight's blows, with the stab the heaviest. If he means the weight's blows should be the heaviest, the two swap.
- The freeze frames (hit stop) are a film trick. In the game they would be done with camera shake and sound, not by stopping time.
- The walk is slow: 0.5 m/s. That is heavy, but the Systems speed for it may differ.
- The three-quarter clip is now seen from behind the arm side. The staff stands clear of the body once planted; while it is dragged it still crosses the body. From the front three-quarter it merges.
- From the arm side the shoulder guard and hip guard hide the chest and back plates. Chest and back pairs read as one plate each at distance. The hood is hard to find.
- The cross is still small and hides in the body while the staff drags (body kept exactly as in the clip).
- Fog is still thinned (60 m, ours is 19 m). No hit boxes for this body yet; `HIT_SHAPES.md` is for the old no-arm body.
- Block animation: the body does not twist, snow is cubes, no sound.

Made with `tools/cc7.py` (sets `plates` with and without `EXTRA=1`, `anim_side`, `anim_tq`; variant B), `tools/shep8.py`, `tools/clip8.py`. No AI. Variants B1, B2, B3 in `cc7.py` were tried and are not used.

## STATUS 1 Jan 2027, SHEPHERD-7: the ONE-ARMED Cross Carrier and its staff swing

Director's verdict on the SHEPHERD-5 clips: the sleeve and piston mechanism is REJECTED. He wants one arm that swings a staff with a weight on top, a heavy swing that brings the tower from the back down to the ground, then the weight starts hitting; a stronger impact; rollers that come up out of plain ground (none lying in sight); thicker legs and a better silhouette. SHEPHERD-5 and SHEPHERD-6 below are out of date for the body and the mechanism.

- `REF_ONE_ARM_SWING.md`: the reference note (how a heavy staff is swung one-handed; games named as method; machines with one great arm). Words only, nothing downloaded.
- `SHEPHERD7_silhouettes.jpg`: four proportions, black on fog at 10 m, side and front, carrying and at the hit, beside the player and a roller.
- Clips of my best two, 24 fps, OUTSIDE git in `D:/Game Dev/wind-clips/enemy/`:

| Clip | What |
|---|---|
| `cross_carrier_onearm_A_side.mp4`, `..._A_threequarter.mp4` | A OX. The tower leans on the back, is thrown over the top, its heavy head beats the ground, then lifts and beats again every 2 s. |
| `cross_carrier_onearm_B_side.mp4`, `..._B_threequarter.mp4` | B CRANE. The staff drags behind, the wrist twirls it over the top, its foot stabs the ground, it stands upright and a weight drops down it every 2 s. |

Key-frame strips: `SHEPHERD7_A_side_keyframes.jpg`, `SHEPHERD7_A_threequarter_keyframes.jpg`, `SHEPHERD7_B_side_keyframes.jpg`, `SHEPHERD7_B_threequarter_keyframes.jpg` (copies beside the clips).

The design, all my proposal:
- ONE arm on one side: a drum shoulder, a high elbow, a ROTARY WRIST with a clamp. No hand, no fingers.
- Legs as thick as the arm, knees backward, wide feet. Leg lengths are now fixed (real two-bone solve), they no longer stretch.
- Wind-up is a crouch. The rear foot steps back to brace and the front foot steps out and lands with the hit.
- At every hit: camera shake, a ring of snow thrown out, clods in the air, the body sinks, the censer and chains swing.
- Each blow: one roller bursts up through flat snow, lights its eye and rolls at the player. No shells or mounds lie in sight.
- 1 core mid-body. Module 1 = the ARM DRIVE at the shoulder (swings the staff and lifts the weight; it replaces the hoist motor). Module 2 = the walk drive at the hip. 8 plates: hood 1, chest 2, back 2, shoulder guard 1, hip guards 2.

Weak points:
- I show TWO readings of his words because I could not tell which he means: the head beats the ground (A), or the foot stabs and a weight drops (B).
- The fog is thinned from our 19 m to 60 m on the near things so the black shape reads. In our real fog black turns mid grey at 10 m.
- From the front all four are a cluttered block; only the side view is strong.
- A and C may read as a crouching beast.
- In A the head lands about 5 m ahead of the body: it is also a weapon against the player. That is not designed or asked for.
- In B the staff tip passes about 10 m above the ground in the twirl and leaves the frame.
- Block animation: no twist of the body into the swing, the staff passes beside the body on one side, snow is cubes, no sound.
- The plates and modules are in words only; the SHEPHERD-6 plate sheet is not redone on this body.

Made with `tools/cc7.py` (Blender 5.1 headless, Eevee), `tools/shep7.py`, `tools/clip7.py`. No AI.

## STATUS 1 Jan 2027, SHEPHERD-6: CROSS CARRIER on 8 plates, 1 core, 2 kinetic modules

Director's decision: ONE core mid-body, TWO kinetic modules (hoist motor at the rail top, walk drive at the hip), EIGHT large plates. Which plate covers what and the plate health come from the Systems page `reports/lead/talk-pages-01-01/cross-carrier-req-1.html`. Shapes, sizes and places are my proposal.

Sheet: `SHEPHERD6_plates_modules.jpg` (plates numbered in side, front, back; plates on and off; each module working, burnt, taken out; fog at 15 and 30 m; 11 hit boxes walking and planted). The hit tables are also in `HIT_SHAPES.md` (the SHEPHERD-4 table of 14 is marked out of date).

| No | Plate | Covers |
|---|---|---|
| 1 | Hood | nothing (false face) |
| 2, 3 | Chest, upper and lower | the core, from the front |
| 4, 5 | Back, upper and lower | the core, from behind |
| 6 | Hoist guard, one cowl over the rail top | the hoist motor |
| 7, 8 | Hip guard, left and right, round cast shields | the walk drive |

Weak points:
- At 30 m in our fog he cannot count eight plates. The hoist guard and the hip guards read; chest, back and hood merge. Eight read inside about 15 m.
- The two chest plates and the two back plates lie in one line and look like one plate each.
- The hood hangs over the upper chest plate from the front.
- MY PROPOSAL, differs from Systems: the walk drive is one module with a flywheel on EACH side under each hip guard (Systems: between the legs, where it could not be recognised).
- Heights differ from the Systems page: hoist 4.6 m walking and 6.0 m planted (Systems 3.2 and 4.8); core 2.2 m (Systems about 2 m).
- "Taken out" is only an empty cradle. The cracked plate at half health is not drawn.
- The low-poly plan sheet of SHEPHERD-4 is not redone yet.

Made with `tools/carrier_anim.py` (sets `ids_plates`, `plates_look`, `plates_fog`) and `tools/shep6.py`. No AI.

## STATUS 1 Jan 2027, SHEPHERD-5: MOTION CLIPS, how it raises the rail with no hands

The director could not judge the Shepherd from stills. Three clips, 13 s each, 24 fps, written OUTSIDE git (no video in git):

| Clip | What |
|---|---|
| `D:/Game Dev/wind-clips/enemy/cross_carrier_side.mp4` | Side view, our fog, 11 m, player 1.8 m and rollers for scale |
| `D:/Game Dev/wind-clips/enemy/cross_carrier_threequarter.mp4` | Three-quarter view, same |
| `D:/Game Dev/wind-clips/enemy/cross_carrier_mechanism_flat.mp4` | Flat side view, no fog; orange = the parts that raise the rail |

Key-frame strips (6 frames each): `SHEPHERD5_side_keyframes.jpg`, `SHEPHERD5_threequarter_keyframes.jpg`, `SHEPHERD5_mechanism_flat_keyframes.jpg` (copies beside the clips).

Timeline: 0 walk, two steps of 0.9 m in 1.5 s each | 3.0 stop and brace | 3.7 the rail slides up through the sleeve | 4.6 the piston pulls the crank and the rail swings upright, 2 s | 6.6 the rail drops and the spike bites | 7.1 hoist 1.2 s | 8.3 drop 0.4 s | 8.7 BLOW 1, a shell lights and rolls out | 10.7 BLOW 2.

The mechanism (my design, new in this round):
- A SLEEVE swings on a pin on the back. The rail slides through the sleeve. Nothing holds the rail; there are no hands.
- A CRANK ARM on the sleeve and one PISTON from the frame. The piston pulls the crank down and the sleeve turns from 48 degrees to upright.
- COUNTERWEIGHT: the heavy cast foot of the rail, below the sleeve. The hammer rides low, just above the sleeve, over the legs.
- The rail is a fork 0.9 m wide that straddles the narrow body. The foot swings forward between the wide legs. This is why the legs are wide.
- FEET BRACE: the rear sled steps back 0.35 m and the knees settle 12 cm before the rail moves.
- The hammer lands on a collar on the rail. The rail is free in the sleeve, so the blow goes into the ground, not into the body.

Weak points:
- To make the mechanism work the design changed from SHEPHERD-4: the rail is now 6.4 m (was 5.1) and 0.9 m wide (was 0.34). Top is 4.8 m walking, 6.9 m at the peak of the swing, 6.1 m planted. The SHEPHERD-4 plate boxes and wall pictures are out of date for the rail parts.
- Hammer travel is only 1.3 m, so the drop is short. It may read as a small blow for so big a machine.
- Our fog at 11 m washes the machine to grey. The mechanism reads in the flat clip, only partly in the fog clips.
- Block animation: legs stretch, no weight shift, rags and chains do not swing, the censer barely sways.
- In the three-quarter clip the player block is close to the camera and large.
- The thump is a ring on the snow, a few snow clods and a small camera shake. No sound.
- Raise time (3.7 s from stop to planted) and all speeds are my guesses.

Made with `tools/carrier_anim.py` (Blender 5.1 headless, Eevee; rebuilds the block model each frame from a pose) and `tools/clip5.py` (captions, ffmpeg, strips). No AI.

ON HOLD by the Lead: the plates sheet and the low-poly sheet, until Systems writes the Cross Carrier requirement (cores, modules, armour).

## STATUS 1 Jan 2027, SHEPHERD-4: the CROSS CARRIER, real look, wall, plates, low-poly plan

The director chose the cross carrier. Four sheets, all 1920 wide:

| Picture | What it shows | Made by |
|---|---|---|
| `SHEPHERD4_look.jpg` | Walking look in three-quarter; what keeps it a machine (legs, hood, no arms, proportions); side, front and three-quarter in fog at 10 m and 30 m; two target-surface paint-overs | My 3D block model (no AI) + 2 Codex paint-overs, each labelled on the picture |
| `SHEPHERD4_guard_wall.jpg` | Planted pose; wall of 6 rollers seen from the shooter and from the flank, 10 m and 30 m | My 3D block model (no AI) |
| `SHEPHERD4_plates_boxes.jpg` | 14 plates, hit boxes, components, walking and planted | My block model, flat render + Pillow (no AI) |
| `SHEPHERD4_lowpoly_plan.jpg` | Bones (22), triangle budget (about 5,950 near / 2,200 / 600), textures, order of work | Pillow (no AI) |

Weak points, most important first:
- From the front it is a thin post on a wide trestle with one light. Not a man, but the cross and the stoop are lost head on.
- The painted three-quarter view reads more "cool robot" than "dreadful": too tidy, too new. It needs age (bent and missing plates, heavier snow, longer rags).
- Codex made the man too big and dropped most rags. The block model is the truth for size and shape.
- Planted, the upright rail hides the stoop; it reads more like a gallows post.
- The wall is 2.6 m high, 3 m wide at the foot, a triangle, 2.3 m from the machine (placed by eye).
- Hit boxes are upright boxes around tilted plates; two sets (walking, planted). Tables in `HIT_SHAPES.md`.
- Bones, triangles, texture sizes are estimates. The walk is two key poses only, not animated.

How it was made: `tools/carrier.py` builds the machine from boxes and rods in Blender 5.1, run headless as its own process (`blender -b -P carrier.py -- <set> <outdir>`; sets: look_walk, look_plant, fog_walk, wall_plant, ids_walk, ids_plant). Eevee. Fog is put in the materials with the same curve as the hand sheets (1 - exp(-d/19)). Snow load and frost come from the material on upward faces. `tools/shep4.py` builds the sheets.

Codex prompt log (Codex CLI `codex exec -i input.png -`, run in an empty scratch folder; input = my own render only, plus the prompt text; nothing downloaded went in):

| Result | Input picture | Prompt |
|---|---|---|
| `concept/carrier_tq_v01.jpg` | `work/c4_look_walk_tq.png` (first version, with the man block in front of the rail) | `prompts/carrier_tq_v01.txt` |
| `concept/carrier_front_v01.jpg` | `work/c4_look_walk_front.png` | `prompts/carrier_front_v01.txt` |

One run each, no picking between tries.

## STATUS 1 Jan 2027, SHEPHERD-3 addition: the GUARD WALL

DECIDED by the director: when he shoots the Shepherd, about 6 rollers pile beside it into a wall about 2.5 m high, only on the side the shots come from, one at a time, eyes turned out. The rest keep attacking; the Shepherd keeps hammering. Its fire must stay visible above the wall.

| Picture | What it shows |
|---|---|
| `SHEPHERD3_guard_wall.jpg` | The wall building (1, 3, 6 rollers), a side view with heights, and for 6 COMPASS and 2 CROSS CARRIER the wall at 30 m and 10 m in fog, front and flank. |

Changed because of the wall (the two earlier SHEPHERD-3 sheets are redrawn to match):

- COMPASS: the hanging body is 0.45 m higher. Furnace fire at 3.3 to 3.7 m; core at 2.6 m.
- CROSS CARRIER: a cage fire on the rail end, 5.3 m when planted. The censer under the chest stays, but the wall hides it.

Frank:

- 6 rollers stacked 3, 2, 1 are 2.9 m high, not 2.5 m, and 3 m wide at the foot.
- The wall is narrow: two steps to the side and he sees the Shepherd again.
- The Shepherd is drawn side-on in every view; there is still no front view.
- Behind the wall the cross carrier reads as a post with a light, not a creature.
- "About 1 s per roller, 6 s to build" is my estimate.

Tools: `tools/shep3.py [ref|sil|tone|wall|all]`.

## STATUS 1 Jan 2027, SHEPHERD-3: the pile driver as a lonely dreadful machine

Director: "I like B idea. However please make it look cool and lonely dreadful robot.. elden ring but machine. Looks." The IDEA is B (drop hammer wakes one shell per blow). The LOOK is this round.

All three pictures are hand drawn by Art 2 (Pillow). No Codex, no AI, nothing downloaded.

| Picture | What it shows |
|---|---|
| `SHEPHERD3_reference_board.jpg` | Six method points (height and thinness, stoop, one oversized tool, no face, hanging things, one vertical in fog) as my own weak/strong thumbnails, and six real machines as my own sketches. Works named in words. |
| `SHEPHERD3_silhouettes.jpg` | Six silhouettes: 1 standard, 2 cross carrier, 3 hunchback, 4 gallows, 5 one arm, 6 compass. Clear view with the player and a roller, all six at 30 m in fog among 20 rollers, and at 10 m in two rows. How each one fails. My top two: 6, then 2. |
| `SHEPHERD3_top_two_tone.jpg` | 6 COMPASS and 2 CROSS CARRIER in flat tone with plates, core, hoist motor, hammer, fire; walk in 3 key poses, blow in 3 key poses; 14 plates each. |
| `SHEPHERD3_REFERENCES.md` | Named works and machines with links. |

Frank:

- These are outlines and flat tone. "Cool" is not proven yet; that needs a painted or 3D pass.
- Every view is from the side. No front views.
- 2 cross carrier is the most human of my two picks: a bent porter with a beam. 6 compass is the least human but its walk is untested and carries the most animation risk.
- The links in the references file were written from memory and not opened.
- No hit boxes this round. They follow for the picked look.

Tools: `tools/shep3.py [ref|sil|tone|all]`.

## STATUS 1 Jan 2027, IRIS: the eye hole is decided (newest)

The director chose eye option 1, the IRIS OF CAST LEAVES (not the furnace door). Spike kind is DECIDED too: C, the short thick spikes (about 40 cast pyramids on the ball).

**The roller is settled:** 0.9 m mine, C spikes, iris of cast leaves, magnets, snaps onto metal.

| Picture | What it shows |
|---|---|
| `ROLLER2_iris_closeup.jpg` | The iris at shut, a third, two thirds, open; a cut through the port (shell 6 cm, leaf 4 cm, ring, core 20 cm back); one leaf; the 10 m fog inset. |

Redrawn with the iris: `SHEPHERD2_looks.jpg`, `SHEPHERD2_plates_boxes.jpg`, `ROLLER2_spiked_mine.jpg`, `ROLLER2_magnet_joining.jpg`, `ROLLER2_snap_onto_metal.jpg`, `SWARM_GROUP_fog_test.jpg` (row 4). `ROLLER2_eye_hole.jpg` keeps all six options and now carries a "decided: 1" line.

Frank:

- It is still the option closest to a pupil. The answers are on the sheet: six-sided and crooked, never sealed, a 4 cm dark step of leaf edge, opening in jerks, fire 20 cm back, and the eye cannot turn without the whole ball.
- At 10 m it is a small spot of fire. The leaf work only shows in the last 5 m.
- The jerky opening is a claim about motion. A still picture cannot prove it.
- 0.6 s to open and about 90 triangles are my estimates.

## STATUS 1 Jan 2027, SHEPHERD-2: three looks with the decided roller (newest)

| Picture | What it shows |
|---|---|
| `SHEPHERD2_looks.jpg` | A vested (the robe recut: straight coat, two legs, no bell), B pile driver (my pick), C lamp bearer. Each beside 5 awake rollers and dormant shells, its waking act in three steps (one shell every 2 s), and among 20 rollers at 30 m and 10 m in fog. Weak point first per look. My order: B, A, C. |
| `SHEPHERD2_plates_boxes.jpg` | Per look: the boxes drawn on the side view, a table of 6 hit boxes in metres (core, head, 3 parts, frame), and the 14 plates with what is under them. |

Frank:

- At 30 m the high lamp finds the Shepherd, not its shape. If he shoots the lamp off, the Shepherd is harder to find.
- One roller every 2 s is 30 a minute. That may be too hard; one every 3 s is the easy fix.
- A is still the most human. C's horn cannot ring a wreck and a beast does not fit iron balls.
- The 14 plate boxes are NOT written for these three. Only the 6 main boxes per look. I will write plate boxes for the picked look.
- The "order coil" in the plate tables depends on an open question (magnets only on a Shepherd's order).
- Widths to the side are estimates from flat outlines; no 3D blockout of these three exists.
- `SHEPHERD_looks.jpg` (older) and `SWARM_D_roller_play_sheet.jpg` still show the 0.7 m smooth roller. Record only; not redrawn.

Tools: `tools/shep_sheets.py [looks|boxes|all]`.

## STATUS 1 Jan 2027, ROLLER-2 additions: 0.9 m decided, they snap onto metal

Decided by the director: size 0.9 m; magnets: "Yes they can snap onto metal things."

| Picture | What changed |
|---|---|
| `ROLLER2_snap_onto_metal.jpg` | NEW. Rollers up the crash wreck (roll up slowly, or leap and stick up to 2.5 m), metal wall against wood wall, clamped on his machines, and the Shepherd hanging dormant shells under a wreck. Weak points. |
| `ROLLER2_spiked_mine.jpg` | Size section is 0.9 m only. |
| `SWARM_GROUP_fog_test.jpg` | Row 4 is now the 0.9 m spiked mine with the furnace door eye. |

Frank, new:

- At 0.9 m a loose pile of six reaches 2.9 m. The old "2 m wall" stops nothing. Wall heights in the building rules need a second look.
- With magnets, height on iron is no refuge. Wood, stone, snow and overhangs must stay real refuges.
- My proposals, not decided: hang but not move under overhangs; piles cap at 3 high; one wreck in three or four is a nest; a clamped unit jams a machine.
- Not redrawn: the three Shepherd looks and the first roller sheet still show the old 0.7 m smooth roller.

## STATUS 1 Jan 2027, ROLLER-2: spiked mine, eye hole, magnet (newest)

Decided by the director: shell A the MINE, spikes all round, units hold by MAGNET, the square barred port is rejected. Own outline drawings (Pillow), no AI, nothing downloaded.

| Picture | What it shows |
|---|---|
| `ROLLER2_eye_hole.jpg` | 6 eye holes on the spiked mine: iris, furnace door, parting seam, pierced grille, deep socket, ring of holes. Each shut, opening, open, and at 10 m in fog. **My pick: 2, the furnace door.** Second: 3, the seam. |
| `ROLLER2_spiked_mine.jpg` | 3 kinds of spike (horns, studs, short thick spikes = my pick). 0.7 m beside 0.9 m. Rolling on spikes in fresh snow and on a packed trail, the track. The kick ram = the fat spike opposite the eye. Leap hit, run over, crowded. Numbers. Weak points. |
| `ROLLER2_magnet_joining.jpg` | The hold (blue spark + hum), a killed unit goes dark and the form breaks there, climbing iron walls. Chain 12, wall 9, ram 4, tall one 15, all at 0.9 m. Magnet against hooks, frankly. |

Frank:

- At 10 m all six eye holes are a 2 cm spot of fire. He reads lit or dark, not the shape. The shape matters inside 5 m and on the boss forms.
- Spikes cost: about 420 triangles near, 110 far, about 16,800 for 96 (was 10,500). 3 moving parts. Estimates.
- With spikes, piles do not stack by themselves any more. They need the magnet to look right.
- The magnet hold is invisible. All reading hangs on the spark and the dark dead unit. In thick fog at 30 m he will not see sparks.
- My proposals, not decided: bleed from a spike wound; magnet only on by a Shepherd's order; metal walls climbable and wood or stone safe; 0.9 m shell.
- `SWARM_D_roller_*.jpg` and the roller row in the fog test still show the old smooth mine with hook and ring. Record only.

Tools: `tools/mine.py`, `tools/mine_sheets.py [eye|mine|magnet|all]`.

## STATUS 1 Jan 2027, latest: the ROLLER is the swarm body (director: "Yes", if the drawings hold up)

Hauler, hound and strider are dropped. Their pictures stay as a record. All pictures are my own outline drawings (Pillow). No AI, nothing downloaded.

| Picture | What it shows |
|---|---|
| `SWARM_D_roller_play_sheet.jpg` | **Show first.** 3 shells (A mine, B censer, C drum; my pick A). The eye on the rim as the shooting window. 3 hit boxes. Ploughing in 40 cm snow, the groove. Leap. Stacking over a 2 m wall. Asleep, waking, dead, carried home. Numbers for 96. Weak points. |
| `SWARM_D_roller_joining.jpg` | **Show second.** The lock (hook, ring, lugs). Chain of 12, wall of 9 and ram of 4, tall one of 15, each beside the man, with how to kill it. |
| `SWARM_GROUP_fog_test.jpg` | **Show third.** Row 4 = 12 rollers at 30 m and 10 m with the Shepherd. Rows 1 to 3 = the dropped bodies to compare. |
| `SHEPHERD_looks.jpg` | A robed, B pile driver (my pick), C lamp bearer, now with rollers at 40 m, plus a first idea of 4 stronger Shepherds, one per form. |

Frank, on the roller:

- **Hardest of the four to see.** Knee high and it sinks. At 30 m in fog the outline is almost nothing. It must be read by its signs: blink of fire, steam, thrown snow, the groove, the Shepherd's light. None of those are drawn.
- **My advice: 0.9 m, not 0.7.** Not decided.
- **Honest snow makes it slow** in fresh deep snow. Fast only in its own groove, on his packed trail, or downhill.
- **No head.** The decided "head elsewhere" box does not fit a ball. I made the third box the kick ram at the back (shoot it: no more leaping). My proposal.
- **Comic and familiar** are real risks. Weight, soot, a barred furnace port instead of a pupil, and stillness are what I lean on.
- **The tall figure** is the joined form most likely to look like a toy. Build the chain first.
- Numbers (estimates): about 220 triangles near, 80 far, 2 moving parts; about 10,500 triangles for 96.

Tools: `tools/bodies.py`, `tools/body_sheets.py [roller|group|shep|all]`.

## STATUS 1 Jan 2027, later: three bodies worked out, Shepherd looks, fog test

The director has not picked a swarm body yet. All pictures below are my own outline drawings (Pillow). No AI, nothing downloaded.

| Picture | What it shows |
|---|---|
| `SWARM_GROUP_fog_test.jpg` | **Show first.** 12 of each body in fog and dead trunks at 30 m and 10 m, the robed Shepherd behind. Three rows, frank verdict per row. |
| `SHEPHERD_looks.jpg` | **Show second.** A robed (as drawn so far), B pile driver (no robe, my pick), C lamp bearer (no robe, four legs). Side, front, and at 40 m in fog. |
| `SWARM_A_hauler_play_sheet.jpg` | **Show third.** Hauler: core, head, 3 hit boxes in metres, move cycle in 40 cm snow, attack, pile and 2 m wall, waking, dead and carried home, numbers for 96, weak points. |
| `SWARM_B_hound_play_sheet.jpg` | Same for the hound. |
| `SWARM_C_strider_play_sheet.jpg` | Same for the strider. |

What the fog test says, frankly:

- Reads best in fog: strider, then hauler, then hound. The hound loses clearly: head-on it is a narrow post.
- Most threat at 10 m: hauler (the raised arms).
- Hauler and hound show only a slit of fire from the front. Only the strider shows its core head-on.
- The strider cannot pile or climb (no arms). That breaks a hive rule.
- My pick stays the hauler, but made taller and with the nose opened so the fire shows from the front. That change is NOT drawn yet.
- Limits: flat outlines, no motion, no real light. Side views at 30 m, front views at 10 m.

Numbers for 96 at once (20 near + 76 far, estimates): hauler about 18,600 triangles and 5 moving parts each; hound about 24,100 and 10; strider about 19,800 and 6.

Tools: `tools/bodies.py` (the shapes), `tools/body_sheets.py [hauler|hound|strider|group|shep|all]`.

## STATUS 1 Jan 2027: the swarm's bell body is REJECTED

The director: "No i dont like body shape like a bell." So `SWARM_1_concept.jpg` and `SWARM_2_play_sheet.jpg` are kept only as a record. Do not build from them.
What still stands: the hive rules, the Shepherd as the patrol that wakes the swarm, core mid-body with the head elsewhere, swarm without plates, shells asleep in the snow.

- **`SWARM_BODY_alternatives.jpg`**: three quick outlines that are not a bell and not the spider pod, each awake and asleep in the snow, with the man. 1 HAULER (my pick: a sledge that drags itself with two hook arms), 2 HOUND (four thick legs), 3 STRIDER (upright, two legs, no arms). Made by `tools/alt_bodies.py`, own drawing, no AI.
- **`HIT_SHAPES.md`**: hit boxes in metres from the feet for the enemy coder. The Shepherd's table is also on its play sheet. The swarm table is on hold with the body.
- The Shepherd waits for the director's answer on whether the robed figure with staff and lamp stays.
- Correction: the Shepherd has 14 plates, not 13 (breast, back, 2 flank, 2 shoulder, 8 skirt).

## Weak points first

1. **The bell reads as a lantern, not yet as a threat.** I avoided the monk and the child. What I got instead is an object: standing still and clean it is a garden lamp. The dread has to come from weight, soot, number and the rocking walk. The concept picture shows the design; it does not prove the fear.
2. **Climbing is a cheat.** A 1.2 m rigid bell with 52 cm blades cannot truly grip a flat wall. In game the body will slide up while the blades scrabble. This needs a motion test before anyone models it.
3. **The Shepherd still reads as a priest at 30 m.** Robe, staff, halo, lamp. What says machine is the size (2.7 m), no face, one arm only, and fire behind slots. That may not be enough in fog.
4. **Breaking the striker motor may be too good.** It ends the waking without killing the Shepherd. That softens "fail to kill the Shepherd = dead". It follows the component rule, but the director should decide if it stays.
5. **The swarm core is big and open from every side.** Easy core shots mean fast kills and little loot. If it plays too easy, let the cage bars block part of the shots.
6. **In 40 cm of snow most of the bell's blade motion is hidden.** Only cage, shoulder and halo show. The rocking body must carry the walk.
7. **The Shepherd has four parts and a head.** At 20 to 40 m he may only read plate, glow and lamp. The walk drive is the first one I would cut.
8. **The concept pictures are AI pictures over my block drawing.** Details in them (bolt rows, the pattern in the glow, the man's clothes) are not design. Only the play sheets are measured.
9. **The bell's shoulder differs between the two pictures.** The concept has a rounded bell shoulder (better). My block drawing still has a flat-sided one. The concept leads; sizes and part positions are the same.
10. **Triangle and on-screen numbers are estimates.** Nothing was measured in the engine.

## The four pictures (1920 wide)

| Picture | What it shows |
|---|---|
| `SWARM_1_concept.jpg` | Three-quarter concept in fog with the man, then the plain front / side / back views. |
| `SWARM_2_play_sheet.jpg` | Core, hit shapes, how it moves, asleep / waking / dead, numbers. |
| `SHEPHERD_1_concept.jpg` | Three-quarter concept in fog with the man, then the plain front / side / back views. |
| `SHEPHERD_2_play_sheet.jpg` | Plates, the parts under them, the waking act, how it moves and dies, numbers. |

## The design in short

**Swarm Bell (worker caste).** A hollow cast-iron bell, 1.2 m, built as a lantern.
- Core: a 24 cm ball in an open cage in the middle of the body, 64 cm up. Seen and hit from every side. Hit shape 28 cm, x2.
- No plates. Nothing breaks off.
- Head: a slotted drum on top that sniffs heat. No face. Not a weak point.
- Under the robe there is nothing. The six robe blades are the legs, one hinge each.
- It opens wide to attack, and that is when the core is easiest to hit.

**Shepherd (soldier caste).** A 2.7 m walking frame in a robe of 14 iron plates.
- Core: 30 cm ball, mid-body, behind the breast plate or the back plate. Three slots leak the glow.
- Striker motor (shoulder plate): lifts and drives the staff. This wakes the shells.
- Heat lamp (own cage): the heat the bells follow. It swings to him to send them.
- Walk drive (two rear skirt plates): the two piston legs.
- Head: slot drum, not a weak point.
- It wakes shells in three readable beats: raise 1.2 s, strike and toll, shells rise 2 s. He can stop it in three ways.

**The hive in the look.** Two castes from one mould. Every one carries fire in its middle. The Shepherd's lamp is a small copy of a bell. No eyes anywhere: they hunt heat.

## What is decided and what is my proposal

Decided facts used: swarm has no plates; Shepherd plates break off and block fully; weak points are components; core mid-body, head separate; the Shepherd wakes buried shells; the swarm loses its way when it dies; hive rules; dead Shepherd hauled home whole.

My proposals, not decided: the bell walks on its robe; the Shepherd has two piston legs and one arm; the Shepherd does not fight and keeps 15 to 25 m back; breaking the striker motor stops waking for good; the lamp sends the swarm; bells drag their dead by the crown loop; all sizes, times and counts.

## Numbers

| | Swarm Bell | Shepherd |
|---|---|---|
| Height | 1.2 m | 2.7 m |
| Core hit shape | ball 28 cm at 0.64 m | ball 34 cm at 1.38 m |
| Hit shapes | 1 capsule + core | 1 capsule + 5 plate boxes + 4 part balls |
| Moving parts | 6 blades + body | about 14, all rigid |
| Triangles (estimate) | about 400 near, 150 far | 2,500 to 3,000 |
| On screen (estimate) | 80 to 100 | 1, a few at night |

## How the pictures were made

- **Front / side / back views and every pose:** my own block drawing, built from primitives in Blender (`tools/blockout.py`, Workbench, headless). It is a drawing instrument, not a game model. Labels and hit shapes are drawn with Pillow (`tools/sheets.py`) from the same numbers.
- **The two three-quarter concepts:** Codex (`codex exec -i`, built-in image tool). Input = my own block render of the scene + the text prompt in `prompts/`. Nothing downloaded went in. The Lead was told before the first run.
- The bell concept is the second try (`prompts/bell_concept_v02.txt`): the first read as a garden lantern. Both tries are kept in `concept/`. The Shepherd is the first try.
- See `SOURCES.md`.

## Does the concept agree with the play sheet?

Checked by eye on the final pictures. Where they differ, the play sheet wins.

| Part | Swarm Bell concept | Shepherd concept |
|---|---|---|
| Core | Agrees: mid-body, open cage, seen all round. | Agrees: mid-chest behind the breast plate, three glowing slots. |
| Plates | Agrees: none. | Agrees: breast plate, shoulder plates, skirt plates on a waist band, frame seen in the gaps. Back plate and rear skirt are not in view. |
| Components | None to show. | Agrees: striker motor at the staff shoulder, lamp on the fixed boom on the other side, one arm only. Walk drive is at the back, not in view. |
| Head and halo | Agrees: slot drum, loop, toothed ring behind. | Agrees: slot drum with a point, large toothed ring behind. |
| Differences | Blades are drawn wider and fewer than six; shoulder is rounded (kept, see weak point 9). | The staff carries a small hanging bell instead of a bell-shaped head; the staff top is cut by the frame. |

No difference moves the core, a plate or a component, so neither concept was redone for that reason.

## Prompt log

| Run | Prompt file | Input picture | Result | Used |
|---|---|---|---|---|
| 1 | `prompts/bell_concept_v01.txt` | `work/scene_bell_walk_tq.png` | `concept/bell_concept_v01.jpg` | No: read as a garden lantern |
| 2 | `prompts/shepherd_concept_v01.txt` | `work/scene_shep_raise_tq.png` | `concept/shepherd_concept_v01.jpg` | Yes |
| 3 | `prompts/bell_concept_v02.txt` | `work/scene_bell_walk_tq.png` | `concept/bell_concept_v02.jpg` | Yes |

The full prompt text is in those files, unchanged. Tool: Codex CLI, `codex exec -i <input> -`, prompt on stdin, run in an empty scratch folder.
The input pictures are three-quarter block renders of the same block drawing the front / side / back views come from (my notice to the Lead said "orthographic drawings"; it was the three-quarter view of the same drawing).

## Rebuild

From `tools/`: `bash render_all.sh`, then `python sheets.py`.

## Not in git

The repo ignores picture files, so the jpg pictures, `concept/` and `work/` are on disk only. Git holds this README, SOURCES, the prompts and the tools.
