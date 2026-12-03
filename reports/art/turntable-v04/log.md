# Turntable v04: calm drop (log)

**Brief.** The director picked A (meshing) from v03 and asked, via the Lead: "Doesnt need to rush .. can wait for the ore to rotate over the destination first and extend the arm out abit so it feels like a drop more." Keep 2.5 s per turn.

Systems wrote the motion in Turntable rules v03 (office/systems 40cf8048). Meshing A only. Show it in the close-up loop and the corner pair.

Eevee only, flat-shaded. The grey-box Master is a PLACEHOLDER.

## What changed from v03
Only the drop station changed. The grab, the sizes, the speed and the sim are the same as v03.

**v03.** The tong came down to the target as it arrived, then opened 2° before the station. It read as a sweep that let go on arrival.

**v04.** In v04 the tong hovers 0.3 m above the target and holds still. Then the rod dips 0.1 m, the jaws open, and the ore falls the last ~0.2 m. The phases below are in ring degrees past the drop station:

| Phase | Ring angle | Time | What moves |
|---|---|---|---|
| Arrive | −35 → −20 | 0.10 s | The finger is fully out. The tong glides onto the drop point and comes down to hover height (target + 0.3 m, never above riding height). |
| Wait | −20 → 0 | 0.14 s | The tong holds still over the target while the finger swings under it. |
| Extend + drop | 0 → +10 | 0.07 s | The rod lowers 0.1 m and the jaws open at +5. The ore falls freely. |
| Lift + fold | +10 → +20 | 0.07 s | The rod comes back up, then the finger folds. |
| **Window** | **55°** | **0.38 s** | Within Systems' ≤ 55 (the cap is 60). |

**Wait length.** The wait is 20°, not Systems' default 10°. 10° is 0.07 s, about one frame at 15 fps, and does not read. 20° is within the knob range (max ~35). The knob is `turntable_drop_wait_deg`.

**Frame rate.** The loops render at 30 fps (v03: 15) so that the wait reads.

**Jaws.** The jaws open at +5°, not 0°. That makes the visual release 0.03 s later than the sim's land moment at 0°. The sim doesn't change.

**The grab** is unchanged. Mirroring it was optional, and it is not done here.

## Checks (`meta_v04*.json`)
- **Corner pair, meshing A.** Every frame is checked: the closest tong gap is 0.93 m and the closest finger gap is 0.23 m. No frame clashes (0 of 225), the same result as v03.
- **Peak height:** 1.325 m (limit 1.6). Tong head 0.24 m. Rim r 0.45 m.

## Outputs
- **Sheet:** `turntable_v04_sheet.png`. It has:
  - a 6-frame phase strip of the corner drop: arrive, settle, hold, dip and open, fall, fold;
  - the hero close-up;
  - the corner pair at its closest pass;
  - the phase table.
- **Loops** (7.5 s = 3 turns, 30 fps):
  - `turntable_close_v04.gif/.mp4`: the close-up. The in-Turntable drops into the machine hopper.
  - `turntable_corner_v04.gif/.mp4`: the 90° corner. The out-Turntable drops the bar onto the out-belt.
  - `turntable_close_v03_v04.gif/.mp4`: the same close-up, v03 and v04 side by side.
  - `turntable_pair_{build,close}_v04.mp4`: the corner pair, meshing A, with the clash check. These are mp4 only, because the 30 fps GIFs are 11–24 MB.
- **Stills:** `close_v04.png`, `corner_v04.png` (held still over the out-belt), `iso_v04.png`, `close_v04_pair_mesh.png`, `iso_v04_pair_mesh.png`.
- **Scripts:**
  - `turntable_v04.py`: v03 plus the calm drop. Run it with no arguments, then with `pair`.
  - `compose_v04.py`: add `sheet` to rebuild only the sheet.
- The .blend file, the frame folders, the render logs and the pair GIFs stay out of git.
