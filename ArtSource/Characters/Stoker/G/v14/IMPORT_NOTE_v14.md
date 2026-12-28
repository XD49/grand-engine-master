# Stoker v14 body: import note for the Coder (MOB-BODY-2, 2026-12-15)

Not for import yet: the director judges the shape first. This note is for when he says yes.

- The rig is `ArtSource/Characters/Stoker/G/stoker_G_v14_body_rig.blend`.
- The FBX is `G/v14/stoker_G_v14.fbx`.
- v13, v12b and older versions are kept.

## What changed from v13
- `grille_door` is the v12b grille design again: rim, a 12-segment glow ring, 8 spokes over a low dome, mid ring, top boss, latch. There is no fan, so you can still see in.
  - The glow segments use `m14_grille_glow`. Drive its emission from heat, like the embers; 0 = cold.
  - Hinge pin +Z now at world (0.143, -0.091, 0.705) in rest. Still 0 = shut, 150 max.
- Fire tube wall 23 -> 14 mm; flanges thinner; chest 17 cm deep (v13: 22 cm).
- Lower body bevels are softer and it is a little shallower.
- Joints, pivots, waist and keys are the same as v13.

## What changed from v12b (as in v13)
- The body is new, modelled from scratch; the director's torso mesh is gone. His limbs, his head and the 0.97 m height are kept. No limb end had to be reshaped.
- The body is now in two parts:
  - `torso` is the lower body. It keeps its name, pivot and keys, so code that places the robot still works. It holds:
    - a hip beam;
    - two hip housings: bearing cups the hip races sit 7 mm into;
    - a gearbox;
    - the waist cup.
  - `chest` is the new upper body, a child of `torso` whose origin is the waist ball. It holds:
    - the waist ball;
    - an open fire tube running front to back, sooted inside, with bars across the back;
    - shoulder bosses that run into the arm knuckles;
    - the neck collar the head ring sits on;
    - a chimney.
- `head`, `upper_arm_L` and `upper_arm_R` are now children of `chest`. Their own keys are unchanged.
- `grille_door` (new) is a child of `chest`:
  - hinge pin +Z (see above);
  - 0 = shut, positive opens outward, 150 max.
- `basket` (new) is a child of `chest`, fixed inside the tube. `embers` and `fuel` are its children; hide them for a cold, empty basket.
- `emberL` is the point light in the basket, child of `basket`, 2.5 W.
- Deleted:
  - `core_drum`, `core_embers`, `core_fuel`, `emberL_G`;
  - `hatch_ash`, `hatch_fan`, `vent`, `vent_tip`;
  - `pivot_core_hinge`, `pivot_core_lift`.

## Coder job: the waist joint
- `chest` is a ball joint on the waist ball. Pose = `rest_q @ yaw(Z) @ pitch(X) @ roll(Y)`.
- Positive pitch leans forward.
- Positive yaw turns the left (+X) shoulder back.
- Designed range in degrees:

  | Axis | Range | Free before contact |
  |---|---|---|
  | yaw | ±25 | ±60 |
  | pitch | 18 forward, 15 back | 18 forward, 20 back |
  | roll | ±12 | ±36 |

- My baked poses use it (yaw, pitch, roll in degrees):
  - stand 1: 0, 0, 0;
  - mid-stride 21: 8, 4, 0 (counter-turn, left leg forward);
  - crouch-pick 41: 0, 15, 0;
  - feed 61: 0, 8, 0;
  - sit 81: 0, 10, 0;
  - dead 101: 12, -6, 6.
- The game's procedural walk does not know this joint yet. It needs a small add:
  - counter-turn the chest against the leading leg, about 8°;
  - lean about 4° forward with speed;
  - both limited to the range above.
- The whole upper body comes off at the waist as one piece. That piece is the first heater the player carries. Unparent `chest` from `torso` to detach it.

## Poses in the baked take (frames 1..101)
- stand 1, mid_stride 21, crouch_pick 41, feed 61 (door open 120, stick into the basket), sit_on_log 81, dead_face_up 101 (door open 140).

## Triangles
- 6,308 without the held stick; the player budget is 7,452. v13 was 5,280, v12b 7,374.
- New parts:

  | Part | Triangles |
  |---|---|
  | `torso` | 636 |
  | `chest` | 896 |
  | `grille_door` | 1172 |
  | `basket` | 276 |
  | `embers` | 84 |
  | `fuel` | 24 |

## Materials
- `m14_body` and `m14_iron` are procedural, a rough stand-in for the v11c look. The new parts have no UVs yet; texturing comes after the shape is approved.
- `m12_soot` is used inside the tube.
- `c12_basket_iron` is used for the bars.
- `m14_embers` emits orange, strength 6. Drive it from heat in code, as before.

## Checks
- These are in `check_v14.json`.
- Every body joint overlaps its part, with no air gap, in all six poses:
  - torso to hip races;
  - chest to both arm knuckles;
  - chest to head;
  - chest to torso (ball in cup).
- The only clashes left were already there in v12b: the heel springs and the held stick in the fingers.
