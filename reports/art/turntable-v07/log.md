# Turntable v07: chain tong + visible drive (log)

**Brief.** This answers GM round 1 on v06 (NOT APPROVED). The three fixes:
1. Replace the telescoping ram with a short chain from a small winch drum, whose turning shows. Add guide prongs so the tong can't swing or spin.
2. Show what drives the arm: "every joint needs a visible reason to move".
3. Plan-view diagrams on the strip frames.

GM kept: the hold, jaws +20, the 2.5 s turn, rim 0.45, tong 0.24, and the 6 cm corner settle as a nit.

Eevee only, flat-shaded. The grey-box Master is a PLACEHOLDER. The arm kinematics are v06's, unchanged.

## What changed from v06
- **The tong.** The 4-stage ram is gone.
  - A ribbed winch drum hangs under the wrist, between two cheeks. It turns as the chain pays out and in, with rotation = chain paid out / drum radius.
  - The tong hangs on a short open-link chain. When riding (0.93 m, unchanged) it sits tight up under the drum, between two guide prongs fixed to the wrist frame. The prongs stop it swinging or spinning.
  - At the grab and the drop the chain runs out straight down.
- **The drive.** A FIXED crown is bolted on a mast that comes up through the hub; it does not turn.
  - Its rim carries two toothed tracks, only over the arc where the arm moves. That arc is found from the arm itself: on the 90° corner it is 20°–256°. Everywhere else a plain band locks the arm folded.
  - Each hinge pin rises through the rim and carries two pinions:
    - the upper pinion is fixed to link 1 and rolls on the upper teeth: it swings the shoulder;
    - the lower pinion turns a sprocket that drives a roller chain along link 1 to a sprocket fixed to the forearm (a parallel chain drive): it swings the elbow.
  - The chain links run along link 1 as the elbow turns.
- **The rotor.** The hub is at 1.40 m (v06 1.28), 12 cm higher, so the drum fits under the wrist with the tong still riding at 0.93 m. The forearm runs 7.5 cm under link 1 (v06 5 cm).

## For Systems
The jaws open at **+20° past the drop station (0.14 s after it)**, as in v05 and v06. The hub height is visual only. The drop timing and the sim are unchanged.

## Checks (`meta_v07*.json`)
- **Peak height:** 1.585 m, at the crown bolts (limit 1.6).
- **Rim and tong:** rim 0.45 m (limit 0.5); tong head 0.24 m (limit 0.25). The drum and prongs sit inside the tong head's footprint.
- **Corner pair, meshing A, re-run with the chain tong:** 0 of 225 frames clash. The closest tong gap is 0.37 m and the closest link gap is 0.18 m, the same as v06. The prongs keep the tong on the wrist line, so it can't swing into the neighbour.
- **Link lengths:** constant (the same arm code as v06).

## Outputs
- **Sheet:** `turntable_v07_sheet.png`. It has:
  - the 6-frame corner strip, each frame with a top-down plan view: the pins as dots, the links labelled 0.42, the crown teeth arc in yellow, and the grab and drop stations;
  - the v06 and v07 mid-hold;
  - the v07 drive detail at the grab;
  - the corner pair at its closest pass;
  - the parts table.
- **Loops** (7.5 s, 30 fps):
  - `turntable_{close,corner}_v07.gif/.mp4`;
  - `turntable_{close,corner}_v05_v06_v07.mp4`: v05, v06 and v07 side by side, same camera;
  - `turntable_pair_{build,close}_v07.mp4`.
- **Stills:** `close_v07.png`, `corner_v07.png`, `detail_v07.png`, `iso_v07.png`, `close_v07_pair_mesh.png`, `iso_v07_pair_mesh.png`.
- **Scripts:**
  - `turntable_v07.py`: run it with no arguments, then with `pair`;
  - `compose_v07.py`: add `sheet` to rebuild only the sheet.
- The .blend file, the frame folders and the render logs stay out of git.
