# Inserter options mock-up v02 (GM round 1 fixes on v01; designs unchanged)

GM round 1 (on f978c95): the build was right, but the inserters were too small and half-hidden on the sheet. Fixes:

1. **Close-up per option, as the TOP ROW of the sheet.** The inserter fills about a third of the frame and is shown at mid-transfer:
   - Jib: load swinging (t 0.33 s)
   - Ram: rod fully out (t 0.25 s)
   - Wheel: bucket tipping (t 0.525 s)
   - Nodder: top of the rock (t 0.33 s)

   Files: `close_v02_<opt>.png` (1280×720).
2. **Scale.** In every close-up the grey-box Master (about 1.8 m, PLACEHOLDER) stands beside the inserter, with a thin pale line at 1.6 m through the inserter's plane.
   - Peak heights are measured from the mesh vertices over the whole 5.4 s loop and printed on the sheet and GIFs. They are in `meta_v02_<opt>.json`.
   - The Wheel really was over the limit in v01: the in-wheel peaked at 1.64 m and its ore at 1.66 m. In v02 the in-wheel is trimmed (axle 0.87 → 0.83 m, radius 0.65 → 0.61 m), so it peaks at 1.56 m and its ore at 1.58 m. The scoop height is unchanged.

   | Option | Peak height |
   |---|---|
   | A Jib | 1.40 m |
   | B Ram | 0.41 m |
   | C Wheel | 1.59 m (out-wheel; in-wheel 1.56 m) |
   | D Nodder | 1.59 m |

3. **The Ram reads as a pusher.**
   - The box housing is gone. The hooped cylinder now sits exposed on a bolted bed with saddles, straps and anchor bolts.
   - A riveted tie plate runs under the belt frame (in-ram) and beside the machine (out-ram).
   - A gland collar marks where the rod exits, and the rod is visible across the open rail gap.
4. **GIFs.** The main set uses the close-up camera: `inserter_close_v02_<opt>.gif` and `.mp4`, as 5.4 s loops. The wide loops are kept as a second set: `inserter_wide_v02_<opt>.gif` and `.mp4`.

Sheet: `inserter_options_v02_sheet.png`. Row 1 is the hero close-up (the frame to judge), row 2 the wide third person at 2.7 s, row 3 the build view.

Scripts:
- `inserter_options_v02.py -- <A|B|C|D> [quick]`: Eevee only, about 45 s per option. Never overwrites.
- `compose_v02.py`.

The .blend files and frame folders stay out of git.
