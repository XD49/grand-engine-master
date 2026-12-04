# Art - Engine grey box v05 plan (Art, 2026-12-03)

The director's note on v04: "can the fly wheel at the front be a bit bigger?" SIGNED 12-03 at 1.25x (see the end).

## Outputs
- Sheet: `reports/art/engine_greybox/engine_greybox_v05_flywheel.png` shows the 3 sizes side by side, each from the ground (third person), from the Pulpit, and front-on.
- Model: `tools/blender/make_art_engine_greybox_v05.py`, built on v04.
  - Each flywheel grows in its own plane about the hub (4.5 m up). The hub, shaft and 0.8 m thickness stay the same.
  - The saved `.blend` has FLY_MAIN = 1.25x.
  - The renders are `ART_EngineGreyBox_fly<100|125|150>_<thirdp|pulpit|front>_v05.png`, and the sizes are in `labels_v05.json`.
- Sheet script: `tools/art2d/compose_engine_greybox_v05.py`.
- Everything else is as in v04: crown E, and the Lectern moved back.

## Sizes (m)

| Scale | Across | Top | Side reach |
|---|---|---|---|
| 1.0x (now) | 6.8 | 7.90 | +/-3.40 |
| **1.25x (Art pick)** | **8.5** | **8.75** | **+/-4.25** |
| 1.5x | 10.2 | 9.60 | +/-5.10 |

## Clearance (wheel plane y 15.6-16.4)
- **Stairs** (y 21.1-24.1) are 4.7 m in front of the wheel: clear at every size.
- **Trays and bar shelf** (y 23.5 and up): clear.
- **Casting Wheel** (y 17.55-21.05) is 1.15 m in front: clear.
- **Corner towers and plinths** (y up to 10.6): clear.
- **Pulpit's view:**
  - 1.25x cuts off only the feet of the two cylinders.
  - 1.5x hides the lower half of both cylinders and fills the middle of the view.

## Pick
**1.25x (8.5 m).** It reads clearly bigger from the ground and above the Pulpit rail, and the cylinders and crown stay in view from the deck. 1.5x makes the best ground shot but walls off the engine from the Pulpit.

## For LD
Only the wheel grows. If 1.25x or 1.5x is picked, widen the L12 flywheel pocket to the new side reach.

## SIGNED (2026-12-03)
The director, on the board via the Lead: **1.25x (8.5 m)**, and the engine shape is SIGNED. This is locked as L12 and L30 (`engine_concepts_locked_v03.md`). Crown E is signed too (approved on v04, kept by the v05 signing): L31 in `engine_concepts_locked_v04.md`. Only the corner towers and the exhaust stay DRAFT; the beam stays D4. Next: step 2, the silhouettes.
