# PH_ShepherdCrane_s0_v08_mecha_8plates and _v08_knight_8plates: note

**REPLACED by v09 (`PH_ShepherdCrane_s0_v09_mecha_8plates_NOTE.md`): weight pass, turning ring, A mecha only. Do not use v08.**

**v08 = v06 eight plates + the close attack as a THREE-SWING COMBO IN THREE RHYTHMS. It replaces v07** (same beat three times, 8 m reach; do not use v07).

Director, 2 Jan: "It shouldnt be too rigid same rhythm or else it is too easy to dodge .. so the animation should consider the long wind up time and fast swing." The game reads each swing's timing from these clips.

Still two options for the director, not a delivery. Same 33 objects, names, tree, pivots, triangles (A 10,134, B 10,884). Old clips keep their v04 frames, 0 to 570.

## Per swing

| | 1 Flat sweep | 2 Back-hand | 3 Slam |
|---|---|---|---|
| Wind-up | 1.50 s | 0.92 s | 2.21 s (at the top after 1.25 s, held 0.96 s) |
| Strike | 0.21 s (5 frames) | 0.21 s | 0.21 s |
| Arc | 144 degrees, its right (-84) to its left (+60) | 137 degrees, its left (+82) to its right (-55) | straight ahead, over the top |
| Height of the staff end | 0.4 m to 0.3 m, along the ground | 5.5 m down to 0.3 m | 9.5 m down to the ground |
| Reach on the ground, from the root | 5.7 m | 5.7 m | 5.9 m |
| Hit frame | 612 (passes straight ahead) | 648 (passes straight ahead) | 716 staff, 718 weight |
| After it | 0.29 s follow-through | 0.29 s follow-through | 0.5 s settle, then 1.5 s rest |

One round is 7.8 s. Wind-up pose of each: 1 staff end in the snow on its right, body turned right and sunk; 2 staff end high on its left, body reared; 3 staff upright overhead, body square and risen.

## Clips (24 frames a second)

| Clip | Frames | Long | What |
|---|---|---|---|
| `Combo1_WindUp` | 571 to 607 | 1.50 s | from Stand |
| `Combo1_Strike` | 608 to 620 | 0.50 s | strike 608 to 613, then follow-through |
| `Combo2_WindUp` | 621 to 643 | 0.92 s | |
| `Combo2_Strike` | 644 to 656 | 0.50 s | strike 644 to 649, then follow-through |
| `Combo3_WindUp` | 657 to 710 | 2.21 s | at the top from 687, held to 710 |
| `Combo3_Strike` | 711 to 728 | 0.71 s | strike 711 to 716, weight lands 718, then settles |
| `Combo_Rest` | 729 to 765 | 1.50 s | sagged on the staff, open to attack |
| `Combo1_WindUpAgain` | 766 to 802 | 1.50 s | after the rest, player in range: ends on the last pose of `Combo1_WindUp` |
| `Combo_Recover` | 803 to 875 | 3.00 s | after the rest, player gone: ends on Stand |

- Each clip ends on the pose the next one starts on; they chain without a blend. Leaving after swing 1 or 2 has no clip: blend to Stand in the game.
- The numbers, and a core glow curve (`core_glow_combo_time`: builds in each wind-up, flashes on the strike, dim in the rest; an effect for the game, not in the FBX), are in `reports/art/enemy-concept-1/work/crane_rig8A_8.json` and `K_8`, key `combo`.
- In the Combo clips only, the object `Body` also turns about its upright axis (rotation Z, up to 84 degrees). The turn toward the player at 60 degrees a second is the game turning the root; it is not in the clips and the feet do not step.

## Faults

- **Reach is 5.7 to 5.9 m, not the 5 m asked.** The staff is 6.5 m and held at its top; held high and steep is the shortest it gets. In passing the end is out to 6.6 m. The game can count only the inner 5 m, or the staff must change.
- **The turned body cuts into the hips** (no turning ring at the waist): 32 part pairs in `work/range16_*.json`, mostly hidden between the hip guards. A model change, not done unasked.
- Forearm through `Plate_6_ShoulderGuard` on 65 frames on A (was 47), 19 on B (was 6). Lamp through the arm drive on 76 frames (was 27), and it brushes the right hip guard on 4.
- The staff and the weight touch nothing in any combo frame; the staff end never goes under the ground.
- RIG CHECK 0.00000 m; FBX read back: 33 objects, frames 0 to 875, old frames unchanged. Not opened in Unity.

Made by `reports/art/enemy-concept-1/tools/crane_rig8.py` (env `EIGHT=1`, `STYLE=A` or `K`, `PAINT`). Own work, keyed by hand in code; no AI, no motion capture, nothing downloaded, no existing game's animation copied.
