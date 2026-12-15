# Stoker v13 body: import note for the Coder (MOB-BODY-1, 2026-12-15)

Not for import yet: the director judges the shape first. This note is for when he says yes.

- The rig is `ArtSource/Characters/Stoker/G/stoker_G_v13_body_rig.blend`.
- The FBX is `G/v13/stoker_G_v13.fbx`.
- v12b and older versions are kept.

## What changed from v12b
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
  - hinge pin +Z at world (0.152, -0.122, 0.705) in rest;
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
  | pitch | 18 forward, 15 back | 19 |
  | roll | ±12 | ±35 |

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
- 5,280 without the held stick; the player budget is 7,452. v12b was 7,374.
- New parts:

  | Part | Triangles |
  |---|---|
  | `torso` | 492 |
  | `chest` | 896 |
  | `grille_door` | 288 |
  | `basket` | 276 |
  | `embers` | 84 |
  | `fuel` | 24 |

## Materials
- `m13_body` and `m13_iron` are procedural, a rough stand-in for the v11c look. The new parts have no UVs yet; texturing comes after the shape is approved.
- `m12_soot` is used inside the tube.
- `c12_basket_iron` is used for the bars.
- `m13_embers` emits orange, strength 6. Drive it from heat in code, as before.

## Checks
- These are in `check_v13.json`.
- Every body joint overlaps its part, with no air gap, in all six poses:
  - torso to hip races;
  - chest to both arm knuckles;
  - chest to head;
  - chest to torso (ball in cup).
- The only clashes left were already there in v12b: the heel springs and the held stick in the fingers.
