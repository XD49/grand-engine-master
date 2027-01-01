# PH_ShepherdCrane_s0_v09_mecha_8plates: note

**v09 = v08 on A mecha only + a TURNING RING at the waist + the combo re-keyed as a WEIGHT pass + bone white plates on black steel. It replaces v08.** B knight is dropped (files kept, nothing new).

Director, 2 Jan: "The animation should show that the hammer is really heavy.. and it if need to be slow then slow. To show the weight and scale. Keep the staff long." Turning ring at the waist: "Yes". Paint: "I meant bone white at the armor".

## Every change for the game (Coder 3)

1. **New object `SlewRing`.** Child of `Hips`, parent of `Body`. Pivot = the Body pivot (0, 0, 1.826 at rest). 34 objects (was 33). 10,454 triangles (was 10,134).
2. **`Body` is now a child of `SlewRing`** (was `Hips`). Its location is zero; it keeps its pitch keys only.
3. **The combo turn moved from `Body` to `SlewRing`:** rotation about its upright axis (Z), Combo clips only, up to 94 degrees. In all old clips `SlewRing` stays at zero.
4. **Combo clips: same nine names, all new keys, new frames 571 to 1109** (v08: 571 to 875). Old clips keep frames 0 to 570 with the same motion.
5. **Feet now step in the combo** (`Thigh`, `Shin`, `Foot` keys): six steps a round. v08 stood still.
6. **Moved:** `Emit_WalkDrive` is 0.78 m lower (the walk drive exhaust is cut to a stub under the body). `Core` and `Emit_Core` are 0.07 m higher.
7. **Changed shape, same name and pivot:** `Cage`, `Plate_2_BodyFront`, `Plate_3_BodyBack`, `Plate_4_FlankRight`, `Plate_5_FlankLeft` (bottom pushed up), `Rags` (short, hung from the front edge), `Stack_WalkDrive` (stub).
8. **Paint in the file:** `M_Crane_Armour` = `T_Crane_Armour_5A_FW.png` (bone white, plates only), `M_Crane_DrivePaint` = `T_Crane_Yellow_FW.png` (black).
9. **New in the json** (`reports/art/enemy-concept-1/work/crane_rig9A_8.json`, key `combo`): `steps` (foot, lifts, lands; in combo frames), `thuds` (combo frames where the ground should answer), `catch_step_lands`, `stuck_to`. File frame = `combo_frame_of[clip]` + combo frame.

## Per swing

| | 1 Flat sweep | 2 Rebound back-hand | 3 Slam |
|---|---|---|---|
| Wind-up | 3.17 s | 1.33 s | 4.58 s (at the top after 3.4 s, held 1.2 s) |
| Strike | 0.75 s (18 frames, speeds up all the way) | 0.75 s | 0.50 s (12 frames, falling) |
| Arc | 178 degrees, its right (-84) to its left (+94) | 180 degrees, its left (+92) to its right (-88) | straight ahead, over the top |
| Height of the staff end | 0.4 m to 0.3 m, along the ground | 5.8 m down to 0.3 m | 9.5 m down to the ground |
| Reach on the ground, from the root | 6.0 m | 6.0 m | 6.4 m |
| Hit frame | 663 (passes straight ahead) | 735 (passes straight ahead) | 882 staff, 885 weight |
| After it | 0.8 s follow-through, catching step lands 680 | 0.8 s follow-through, catching step lands 752 | stuck to 902, settles to 922, then 1.5 s rest |

One round is 382 frames = 15.9 s (v08: 7.8 s). Hits land 3.8 s, 6.7 s and 12.8 s into the round.

## Clips (24 frames a second)

| Clip | Frames | Long | What |
|---|---|---|---|
| `Combo1_WindUp` | 571 to 647 | 3.17 s | from Stand; right foot braces back (lifts combo frame 2, lands 12); staff over the top, lands on its right at 60 |
| `Combo1_Strike` | 648 to 686 | 1.58 s | strike 648 to 666, hit 663; follow-through; right foot catches, lands 680 |
| `Combo2_WindUp` | 687 to 719 | 1.33 s | the swing carries the staff up on its left; left foot braces back |
| `Combo2_Strike` | 720 to 758 | 1.58 s | strike 720 to 738, hit 735; follow-through; left foot catches, lands 752 |
| `Combo3_WindUp` | 759 to 869 | 4.58 s | both feet square up; staff hauled upright, at the top from 841, held to 869 |
| `Combo3_Strike` | 870 to 922 | 2.17 s | strike 870 to 882, staff hits 882, weight lands 885, stuck to 902 (one tug), settles |
| `Combo_Rest` | 923 to 959 | 1.50 s | sagged on the stuck staff, open to attack |
| `Combo1_WindUpAgain` | 960 to 1036 | 3.17 s | after the rest, player in range: ends on the last pose of `Combo1_WindUp` |
| `Combo_Recover` | 1037 to 1109 | 3.00 s | after the rest, player gone: wrenched free, ends on Stand |

- Each clip ends on the pose the next one starts on; they chain without a blend. Leaving after swing 1 or 2 has no clip: blend to Stand in the game.
- The core glow curve (`core_glow_combo_time`) is an effect for the game, not in the FBX.
- The turn toward the player at 60 degrees a second is the game turning the root; it is not in the clips and will slide the feet.

## Checks

- RIG CHECK 0.00000 m. FBX read back: 34 objects, 10,454 triangles, frames 0 to 1109. On old frames every object is where v08 had it, except `Core`, `Emit_Core` (+0.07 m) and `Emit_WalkDrive` (-0.78 m).
- **Waist, parts cutting into each other in the clips: 32 pairs in v08, 1 now** (`Plate_2_BodyFront` / `Stack_WalkDrive`, 5 frames, 668 to 672). Numbers: `work/range17_mecha.json` (v08: `range16_mecha.json`).
- Still there: `Forearm` / `Plate_6_ShoulderGuard` 56 frames (v08 65); `Censer` / `Module_ArmDrive` 149 frames (v08 76; the clips are longer); `Censer_Fire` / `Module_ArmDrive` 87.
- The staff and the weight touch nothing; the staff end never goes under the ground.
- Joint ranges: the rags no longer stop the feet (steps 0.1 to 0.2 m higher; right foot toe-down 60 degrees, was 14). `Thigh_L` back swing 72 degrees, was 80.
- Not opened in Unity.

## Faults

- One round is 15.9 s. Slow on purpose; whether it is too slow to fight is for the game to show.
- The model has no snow: feet sinking, snow burst, the staff biting in are game effects on the frames in the json.
- Steps are short (0.3 to 0.45 m), fore and aft only; the feet cannot turn out.
- The staff is one rigid bar: no bend, no whip. One joint above the heavy end would buy the most weight.
- Reach grew to 6.0 / 6.4 m (the staff end passes out to 6.9 m).
- The waist reads thin from the side (a drum 0.7 m wide under the body).

Made by `reports/art/enemy-concept-1/tools/crane_rig9.py` (env `EIGHT=1 STYLE=A PAINT=W`). Own work, keyed by hand in code; no AI, no motion capture, nothing downloaded, no existing game's animation copied.
