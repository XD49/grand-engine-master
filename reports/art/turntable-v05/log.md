# Turntable v05: calm drop, per-tier wait (log)

**Brief.** GM round 1 on v04: the 20° hold still reads as rushed. Make the wait per tier: 1–2 tongs about 60°, 3 tongs about 45° (window ≤ ~100°), 6 tongs 20°. Re-render the close and corner loops at 3 tongs / 45°, show v04 20° beside v05 45°, and re-run the corner-pair clash check. Label nit: the v04 strip's "r+30 bar falling" didn't match the table.

**Systems' caps (via GM).**
- The window must stay under 360° / tongs.
- The tong can hold over the station only while the hinge is within ±30° of it. So the wait is ≤ 60°, and a 60° wait is centred (−30 → +30).
- Don't lengthen the finger.

Eevee only, flat-shaded. The grey-box Master is a PLACEHOLDER. 2.5 s per turn, meshing A, as v04.

## What changed from v04
Only the drop timing changed. The grab, the sizes, the speed and the sim are as v04.

**Wait per tier** (knob `turntable_drop_wait_deg` per tier):

| Tongs | Hold | Ring angle | Notes |
|---|---|---|---|
| 1–2 | 60° | −30 → +30 | centred on the station; the hinge's full reach |
| 3 (rendered) | 45° | −30 → +15 | starts at the reach limit |
| 6 | 20° | −20 → 0 | v04 timing; the next tong is 60° behind |

**3 tongs, rendered** (ring degrees past the drop station):

| Phase | Ring angle | Time | What moves |
|---|---|---|---|
| Arrive | −45 → −30 | 0.10 s | The finger is fully out. The tong glides in and comes down to hover (target + 0.3 m). |
| Hold | −30 → +15 | 0.31 s | The tong holds still over the target while the ring turns. |
| Dip + drop | +15 → +23 | 0.06 s | The rod lowers 0.1 m, the jaws open at +20, and the ore falls the last 0.2 m (lands about +49). |
| Lift + fold | +23 → +30 | 0.05 s | The rod comes back up, then the finger folds along the rim. |
| **Window** | **75°** | **0.52 s** | Under GM's 100 and under Systems' 120 (360 / 3). |

**Jaws.** The jaws open at +20°, 0.14 s after the station (the sim's land moment). Systems may move the land moment to the jaw-open angle. This is a visual note only; the sim doesn't change.

**Strip labels.** The six frames are now at −40, −28, 0, +13, +24 and +52. Each label matches the table (GM's nit).

## Checks (`meta_v05*.json`)
- **Corner pair, meshing A.** Every frame is checked: the closest tong gap is 0.93 m and the closest finger gap is 0.23 m. No frame clashes (0 of 225), the same as v04.
- **Peak height:** 1.325 m (limit 1.6).

## Outputs
- **Sheet:** `turntable_v05_sheet.png`. It has:
  - the 6-frame phase strip of the corner drop;
  - the corner Turntable mid-hold;
  - the corner pair at its closest pass;
  - the phase table, with the per-tier row.
- **Loops** (7.5 s = 3 turns, 30 fps):
  - `turntable_close_v05.gif/.mp4`: the close-up. The in-Turntable drops into the machine hopper.
  - `turntable_corner_v05.gif/.mp4`: the 90° corner. The out-Turntable drops the bar onto the out-belt.
  - `turntable_corner_v04_v05.mp4`: the corner drop, v04 (20° hold) beside v05 (45° hold), same camera. mp4 only; the GIF is 14 MB.
  - `turntable_pair_{build,close}_v05.mp4`: the corner pair with the clash check. mp4 only.
- **Stills:** `close_v05.png`, `corner_v05.png` (mid-hold), `iso_v05.png`, `close_v05_pair_mesh.png`, `iso_v05_pair_mesh.png`.
- **Scripts:**
  - `turntable_v05.py`: v04 plus the per-tier wait. Run it with no arguments, then with `pair`.
  - `compose_v05.py`: add `sheet` to rebuild only the sheet.
- The .blend file, the frame folders, the render logs and the large GIF stay out of git.
