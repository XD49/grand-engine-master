# PH_ShepherdCrane_s0_v14_play (.fbx, .blend): the Shepherd for play, lamp on a neck

v14 replaces v13c. ONE change: the work light no longer hangs from the hammer arm. It sits on a three-link neck rooted on the body at the machine's LEFT shoulder (director, 2 Jan: "i want to have it on left should instead. So it doesnt hit the staffs and the weight"). The lamp is the head and the eye. Everything else is v13c: same body, same plates, same flat materials, same body clips. Read `PH_ShepherdCrane_s0_v13c_play_NOTE.md` for all of that.

Art 2, 2 Jan 2027, SHEPHERD-30. Built by `reports/art/enemy-concept-1/tools/neck30.py` from `PH_ShepherdCrane_s0_v13c_play.blend`. Numbers: `reports/art/enemy-concept-1/work/PH_ShepherdCrane_s0_v14_play.json` (not in git; a rebuild writes it).

45 objects (38 meshes, 7 empties), 12,435 triangles (v13c: 12,223; +212). Forward is -Y, up is Z, metres. Objects in a tree, no bones. The machine's LEFT is +X.

## The neck: names, parents, axes
| Object | Parent | What it is | Turns about |
|---|---|---|---|
| `Neck_Mount` | `Body` | fixed foot on the frame, not keyed | nothing |
| `Neck_Root` | `Body` | the post, 0.70 m | its own Z (the body's up): heading of the whole neck |
| `Neck_1` | `Neck_Root` | first boom, 1.30 m, along its +Z | its X (bend). It also twists about its Z in a collar |
| `Neck_2` | `Neck_1` | second boom, 1.30 m, along its +Z | its X (bend), twist about Z |
| `Neck_3` | `Neck_2` | third link, 1.10 m, along its -Z (this is the old `Censer` mesh, renamed) | its X (bend), twist about Z |
| `Lamp_Yoke` | `Neck_3` | the fork | its Z: PAN |
| `Lamp_Head` | `Lamp_Yoke` | the lamp: the shot target, the eye | its X: TILT. 0 = looks square to the fork, plus = down toward the fork's line |
| `Lamp_Lens` | `Lamp_Head` | the lit face, material `M_Crane_Fire`; the light cone starts here and runs along the head's -Y | not keyed |

Gone: the hook bar on the `UpperArm` mesh. `Censer` is now `Neck_3`.
First joint to lamp: 4.4 m. Root place in `Body` space: see `root_body` in the json.
Keys: location and rotation on every frame, baked (rotation is written as quaternion in the .blend; the FBX carries Euler). Nothing is scaled.

## Joint ranges (used by the baked clips)
- `Neck_Root`: free all round. The hammer arm blocks the raised neck from 45 to 135 degrees to the machine's RIGHT. For a target there the neck only leans and the head pans.
- `Neck_1` bend: 15 back to 60 forward.
- `Neck_2` bend: 20 to 80.
- `Neck_3` bend: 40 to 140 (the stills sheet said 125; the swing-up and the pull-out go to 140 for a moment).
- `Lamp_Yoke` pan: 85 right to 62 left in the idle. `Lamp_Head` tilt: 0 to 86.

## Clips, 24 fps, one timeline
Body clips, untouched (v12): WalkHeavy 402-570. State1_PlantAttack 571-760, hit 711. State2_DropLoop 761-825, hit 811. State2_ChargeHaul 826-904. State2_ChargeHold 905-935. State2_ChargeDrop 936-1004, hit 956. State2_ChargeToLoop 1005-1049. PullOut 1050-1200.

What the neck does inside them:
- Walk: the two booms hold an arch, `Neck_3` is limp, the lamp hangs in front of the left chest 2.8 to 3.3 m up and swings by itself (simulated weight, about 8 degrees each way). The eye looks ahead at the ground.
- Plant attack: the eye wakes first (frame 573), then the root boom lifts (578), then the second (588), then the lamp is taken up (596 to 635). Raised by about frame 650.
- Fight: it watches a point 11 m ahead, lamp 5.1 to 5.7 m up. It cranes up during the charge haul and hold and comes back after the charged drop. Each hammer hit shakes it.
- Pull-out: the eye lets go first (1056). The neck stays up until the body is upright, then folds (1112 to 1165) and the lamp is let hang (1158 to 1188).
- Cut points match: 402 = 570 = 1200; 760 and 1049 lead into 761; 825 leads into 761; 904 leads into 905; 935 leads into 905.

Neck-only clips after frame 1200. The body stands still in its frame-1200 pose; only the six neck objects move. Mask them to the neck and play them over any body state.
| Clip | Frames | From, to | What |
|---|---|---|---|
| `Neck_SwingUp` | 1210-1300 | hang to watching | eye first, root boom, second boom, lamp last |
| `Neck_WatchIdle` | 1310-1501, loop | watching to watching | eye goes 38 degrees left, neck follows 12 frames later; then 30 degrees right (neck only leans, head pans); then back |
| `Neck_LookDown` | 1510-1700 | watching to watching | eye drops to a player 3 m from the feet, neck reaches forward and down (lamp 2.4 m up), holds, returns |
| `Neck_PullOut` | 1710-1840 | watching to hang | eye lets go, neck folds, lamp let hang |
The hang pose = frames 402, 570, 1200, 1210, 1840. The watching pose on a still body = 1300, 1310, 1501, 1510, 1700, 1710.

## For the game
- These clips are a default and a reference for weight. In play the eye should follow the player by code: aim `Lamp_Yoke` (pan) and `Lamp_Head` (tilt) at the target fast; turn `Neck_Root` and bend the booms after it, slowly. Eye leads, neck follows.
- Co-op: one eye, so it follows ONE player at a time. Which one is a rule for Systems; the model does not care.
- Feel numbers used in the bake (a spring chasing its target): root boom 2.6 rad/s, damping 0.9; second boom 3.2, 0.8; lamp link 4.5, 0.7; eye 7.0, 0.9. Bigger = quicker.
- The lamp link is a real hanging weight in the walk (length 1.25 m to its centre). A shot kick can be added on `Neck_3`.
- Checked: on every baked frame, 402 to 1840, no neck part crosses any other part.
- Not checked: any pose your code makes that is not in these clips. Known limits: raised neck turned 45 to 135 degrees to the right hits the hammer arm; lowering the neck while the body still leans in the pull-out puts the lamp through the head plate.

## Cover (held poses, 8 sides at 10 m)
Core: never hidden by the neck. Head plate: the post hides 7 to 11 percent from behind-left; looking down at a close player the lamp hides 5 to 8 percent from the front. Walking, the hanging lamp hides the 0.25 m head port from the front-left and 29 percent of the head plate from the front.
