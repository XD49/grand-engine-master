# Stoker G v15gtex: grille spokes aligned with the ring bars (saved at heat 0)

Director's note on v15e: "the grill should align with the bar behind".

v15g is v15f with two changes:
- the grille door's spoke dome is rebuilt to line up with the ring bars;
- the wrist turntables are smooth-shaded.

Everything else is as v15ftex:
- rig, pivots, take, six poses, grip;
- materials (3), heat numbers, glow map method;
- `RING_S` default 2.0.

Tris: 9,614 (v15f had 9,724; the grille lost 110).

## Grille door
The ring is unchanged:
- 12 proud bars (dividers) at 0, 30, 60 ... 330 degrees;
- 24 recessed glow spans between them.

The glow map needs no change, since the bar count is the same. It is rebaked as `stoker_v15g_glow`.

The dome before and now:

| Part | v15f | v15g |
|---|---|---|
| Spokes | 8, at 22.5 + 45k degrees (never on a bar) | 6, at 30 + 60k degrees: each spoke runs out onto every second ring bar |
| Mid ring | octagon | hexagon, corners on the spokes (corner radius 57.5-66.5 mm) |
| Boss | octagon | hexagon, corners on the spokes (corner radius 21 mm) |

- One spoke points straight up and one straight down, along the door's local z (the hinge axis).
- The dome is centred on the ring axis and square to it. The mid ring and the boss are on the same centre and axis.
- The spokes and the ring bars are both part of `grille_door`. So they stay aligned at any door angle; the board shows the door at 150, 75 and 0 degrees.
- The door opens outward with a negative turn about its local z: -150 is wide open and clear. At +150 it would swing into the right arm.
- Joint check: `grille_door` on `chest` has 0 mm gap and 0 mm cut-in in all six poses. No clashes anywhere.

## Bars behind the door (open question)
There is a second set of bars behind the door, on a 10-fold pattern:
- the chest's firebox opening is a decagon, with corners at 18 + 36k degrees (one up, one down);
- the fire basket ribs seen through the grille run on the same 36 degree steps (about 198, 234, 270, 306, 342).

The 6 spokes meet that pattern only at straight up and straight down.

To align the spokes with the basket and the opening instead, the door would need:
- 10 spokes at 18 + 36k;
- a 10- or 20-bar ring;
- a new glow map.

The board overlays both angle sets on the straight-on view, with the door hidden and closed.

## Wrist turntable
- v15f close_hand still showed a thin bright sliver below the collar, on the front.
- A ray-cast at those pixels hits `hand_L`, so it was a face, not snow through the gap. It was a flat side facet of the hand's 12-sided wrist turntable, polished (oil + wear) and turned to mirror the sun.
- Fix: the turntable's 12 sides and 2 chamfer rings are smooth-shaded, with a sharp edge at the flat cap, on both hands. The maps are unchanged.

## Numbers
- The atlas is 66% used.
- Mean linear albedo: A 0.125, B 0.092, C 0.073.

## Files
- `stoker_G_v15gtex.fbx` (1024 textures embedded).
- `../stoker_G_v15gtex_rig.blend` is the textured rig.
- `../stoker_G_v15g_rig.blend` is the untextured rig.
- `../tex_v15g/` has the maps.
- v15f and v15e files are kept.
- The grille is built by `tools/art/stoker_body_v15/body15.py` with env `V15G=1` (without it, the old 8-spoke grille). Only `grille_door` was swapped into v15f.
- `look15.py` takes three env options:
  - `ONLY` picks which shots to render;
  - `HIDE=grille_door` hides the door;
  - `DOOR=<deg>` swings the door.
