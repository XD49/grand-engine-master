# PH_ShepherdCrane_s0_v07_mecha_8plates and _v07_knight_8plates: note

**REPLACED by v08 (`PH_ShepherdCrane_s0_v08_NOTE.md`): three different rhythms, shorter reach. Do not use v07.**

**v07 = v06 eight plates (see `PH_ShepherdCrane_s0_v06_NOTE.md`) + the close attack as a THREE-SWING COMBO.** Director, 2 Jan: "the attack should a slow and large swing. A lot of anticipation. And very fast swing. 3 combo."

Still two options for the director, not a delivery. Same 33 objects, names, tree, pivots, triangles (A 10,134, B 10,884). Old clips keep their v04 frames, 0 to 570.

## New clips (24 frames a second)

| Clip | Frames | Long | What |
|---|---|---|---|
| `Combo1_WindUp` | 571 to 643 | 3.0 s | From Stand. Staff over the top, laid out LOW on its right; body turned right and sunk. Held from 631 |
| `Combo1_Strike` | 644 to 672 | 1.2 s | STRIKE 644 to 650 (6 frames), sweep right to left. Then follow-through |
| `Combo2_WindUp` | 673 to 725 | 2.2 s | Body coils left and rears, the staff's far end lifted HIGH on its left. Held from 713 |
| `Combo2_Strike` | 726 to 754 | 1.2 s | STRIKE 726 to 732 (6 frames), sweep left to right. Then follow-through |
| `Combo3_WindUp` | 755 to 817 | 2.6 s | Body square to the front, risen; staff UPRIGHT overhead. Held from 805 |
| `Combo3_Strike` | 818 to 852 | 1.4 s | STRIKE 818 to 823 (5 frames), overhead slam straight ahead. Staff on the ground 823, weight lands 825, then it settles |
| `Combo_Recover` | 853 to 937 | 3.5 s | Heavy recovery, ends on Stand |
| `Combo1_WindUpAgain` | 938 to 1000 | 2.6 s | After the slam instead of the recovery: straight back to the last pose of `Combo1_WindUp` |

- Each clip ends on the pose the next one starts on: they chain without a blend. Loop while the player stays in range: 1 Strike, 2 WindUp, 2 Strike, 3 WindUp, 3 Strike, WindUpAgain, 1 Strike, and so on.
- `Combo_Recover` fits only after `Combo3_Strike`. Leaving the combo after swing 1 or 2 needs a blend to Stand in the game (about one second); no clip is made for it.
- Reach: the sweeps pass about 1 m above the ground, out to about 8 m from the root, through about 150 degrees in front. The slam is a line straight ahead out to about 8 m.
- The same numbers are in `reports/art/enemy-concept-1/work/crane_rig7A_8.json` (and `K_8`), key `combo`.

## New kind of key: the body turns

In the Combo clips only, the object `Body` also turns about its upright axis (rotation Z, up to 84 degrees each way). Every older clip keys X only. The feet stay planted through the whole combo.

## Faults

- **The turned body cuts into the hips.** The model has no turning ring at the waist. While the body is turned, `Cage`, `Plate_2_BodyFront`, the flank plates and `Rags` pass through the hip guards, the thigh tops, `HipShaft` and the walk drive (`work/range15_*.json`, `in_clips`). Mostly hidden between the two hip guards. A real fix is a turning ring and a shorter body bottom: a model change, not done unasked.
- The lamp passes through the arm drive on more frames than before (51, was 27).
- Old fault stays on A: forearm through `Plate_6_ShoulderGuard` on 47 frames.
- The staff and the weight touch nothing in any combo frame. The staff's end never goes under the ground.
- RIG CHECK 0.00000 m; FBX read back: 33 objects, frames 0 to 1000. Not opened in Unity.

Made by `reports/art/enemy-concept-1/tools/crane_rig7.py` (env `EIGHT=1`, `STYLE=A` or `K`, `PAINT`). Own work, keyed by hand in code; no AI, no motion capture, nothing downloaded, no existing game's animation copied.
