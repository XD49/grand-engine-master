# Turntable v06: rigid arm (log)

**Brief.** Director on v05: "make the arm stay the same length .. it looks not mechanical when the arm is stretching in and out .. make it realistically mechanical." The Lead and GM asked for a rigid mechanism, with no hold needed, and v05 shown beside v06.

Eevee only, flat-shaded. The grey-box Master is a PLACEHOLDER. 2.5 s per turn, meshing A, 3 tongs, as v05.

## What changed from v05
Nothing changes length any more.
- **The arm.** The single stretching finger is now two forged links on pins:
  - a shoulder hinge at the rim socket, an elbow pin, and a wrist collar;
  - link lengths 0.42 + 0.42 m, fixed in every frame (checked: 0 errors).
  - Folded, the shoulder link lies along a rim chord and the forearm folds back under it, inside the rim.
  - Going out, the wrist runs in a straight line to the station, as v05's tip did, and the elbow follows. It bends one way only and never flips.
- **The ram.** The stretching drop rod is now a 4-stage sliding ram of fixed-length 0.34 m tubes that slide inside each other through the wrist collar. When the tong rides, the ram stands above the wrist; it runs out down to the grab and the drop.
- **The rotor.** It is 6 cm higher (hub 1.28 m) so the forearm passes under the shoulder link. The tong still rides at 0.93 m, so the item clears the 0.92 m hopper rim.
- **The hold.** The hold is kept: with a rigid elbow the wrist sits still over the target while the ring turns, at 0.000 m drift, checked. No timing changed:
  - hold −30 → +15 (0.31 s);
  - dip 0.1 m;
  - jaws open at +20;
  - lift by +30.
  - On the 90° corner the first 5° of the hold settle in from 6 cm, because there the grab and drop reaches overlap.

## For Systems
The jaws open at **+20° past the drop station (0.14 s after it)**, the same as v05. The drop timing and the sim are unchanged.

## Checks (`meta_v06*.json`)
- **Peak height:** 1.46 m, from the ram top when riding (limit 1.6).
- **Rim and tong:** rim 0.45 m (limit 0.5); tong head 0.24 m (limit 0.25).
- **Corner pair, meshing A:** every frame is checked, and no frame clashes (0 of 225). The closest tong gap is 0.37 m and the closest link gap is 0.18 m (v05: 0.93 / 0.23).
  - The first two-link try folded the forearm outside the rim and blended the joint angles. That clashed in 18 frames, so it was replaced by the inside fold and the straight wrist path.

## Outputs
- **Sheet:** `turntable_v06_sheet.png`. It has:
  - the 6-frame corner strip;
  - v05 and v06 mid-hold side by side;
  - the v06 grab;
  - the corner pair at its closest pass;
  - the parts table.
- **Loops** (7.5 s = 3 turns, 30 fps):
  - `turntable_close_v06.gif/.mp4` and `turntable_corner_v06.gif/.mp4`;
  - `turntable_close_v05_v06.mp4` and `turntable_corner_v05_v06.mp4`: v05 beside v06, same camera (mp4 only in git, because the GIFs are 11–15 MB);
  - `turntable_pair_{build,close}_v06.mp4`.
- **Stills:** `close_v06.png`, `corner_v06.png`, `iso_v06.png`, `close_v06_pair_mesh.png`, `iso_v06_pair_mesh.png`.
- **Scripts:**
  - `turntable_v06.py`: run it with no arguments, then with `pair`;
  - `compose_v06.py`: add `sheet` to rebuild only the sheet.
- The .blend file, the frame folders, the render logs and the side-by-side GIFs stay out of git.
