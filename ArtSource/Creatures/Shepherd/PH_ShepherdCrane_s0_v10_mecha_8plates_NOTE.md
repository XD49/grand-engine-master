# PH_ShepherdCrane_s0_v10_mecha_8plates: note

**v10 = the approved v06 body (no turning ring, no waist cut) + three GROUND STRIKES. It replaces v09.** The v09 swings are dropped.

Director, 2 Jan: "So no swinging anymore." The hammer drops on the ground: a call slam, a pulse on a beat, a charged slam when a player stays close ("AOE damage around 5.7 radius", "Center on shepherd hammer").

## Every change for the game (Coder 3)

1. **Body = v06.** 33 objects, 10,134 triangles, same names, same pivots. There is NO `SlewRing` (v09 had one). `Body` is a child of `Hips` again.
2. **Old clips keep frames 0 to 570, same motion as v06.** `WindUp`, `SwingPlant`, `HammerLoop` (the old swing and the old pulse) are still in the file; use the `Ground_` clips instead.
3. **The nine `Combo` clips are gone.** Eight `Ground_` clips take frames 571 to 1024.
4. **Nothing turns.** Every strike is a raise and a drop in the upright plane through the right shoulder, 1.56 m to the right of the root. The game turns the root to face the player before a strike starts.
5. **Json:** `reports/art/enemy-concept-1/work/crane_rig10A_8.json`, key `combo`, same field names as v09 (`swings`, `steps`, `thuds`, `core_glow_combo_time`, `combo_frame_of`). **All frames in it are FBX file frames.** New per strike: `lands` (`forward_of_root_m`, `right_of_root_m`, `forward_of_front_toe_m`), `top_of_hammer_m`; the pulse has `loop` and `beat_s`; the charged slam has `ring_radius_m` 5.7. `combo_frame_of[clip]` + ground time = file frame (only the glow curve is in ground time).
6. **Paint in the file:** bone white plates, black steel (as v09).

## Per strike

| | Call slam | Pulse (loops) | Charged slam |
|---|---|---|---|
| Raise | 571 to 647, 3.17 s (at the top from 637) | 685 to 714, 1.21 s | 726 to 834, 4.50 s (at the top from 822, held 0.5 s) |
| Drop | 648 to 660, 0.50 s | 714 to 718, 0.17 s | 835 to 848, 0.54 s |
| Hammer end at the top | 8.7 m up | 1.1 m up | 10.7 m up |
| **Hit frame** | **660** (weight arrives 663) | **718** (weight 720) | **848** (weight 851) |
| Lands, forward of the root | 6.10 m | 6.10 m | 3.84 m |
| Lands, ahead of the front toe | 4.53 m | 4.53 m | 2.27 m |
| Lands, to the right of the root | 1.56 m | 1.56 m | 1.56 m |
| Ring | game's pick | game's pick | 5.7 m round the landing point |
| After it | settles to 684, staff stays in the ground | settles to 725 | stuck to 877 (one tug), then rest |

## Clips (24 frames a second)

| Clip | Frames | Long | What |
|---|---|---|---|
| `Ground_CallWindUp` | 571 to 647 | 3.17 s | from Stand; right foot braces back (lifts 573, lands 584); staff hauled up over the shoulder, held from 637 |
| `Ground_CallStrike` | 648 to 684 | 1.50 s | drop, hit 660, weight 663; left foot catches (664 to 674); ends planted in front |
| `Ground_PulseLoop` | 685 to 725 | 1.67 s | loops (last frame = first pose). Lift, hang, drop, hit 718 |
| `Ground_ChargeWindUp` | 726 to 834 | 4.50 s | from the planted pose; one tug, wrenched out, hauled over the top; left foot braces back (760 to 772); the weight slides to the hand and clacks at 794; held 822 to 834 |
| `Ground_ChargeStrike` | 835 to 877 | 1.75 s | drop, hit 848, weight 851; left foot catches (848 to 858); stuck, one tug |
| `Ground_ChargeRest` | 878 to 914 | 1.50 s | sagged on the stuck staff, open to attack |
| `Ground_ChargeToPulse` | 915 to 951 | 1.50 s | wrenched out, set down in front again (knock at 945); ends on the pulse pose |
| `Ground_Recover` | 952 to 1024 | 3.00 s | from the pulse pose: staff back over the top, feet square up, ends on Stand |

- Chains without a blend: CallWindUp > CallStrike > PulseLoop (any number) > ChargeWindUp > ChargeStrike > ChargeRest > ChargeToPulse > PulseLoop, or PulseLoop > Recover > Stand.
- The charge can only start from the planted pose (after a call or a pulse). A charge straight from the walk has no clip.
- The call starts from Stand; the game blends Walk into it.
- `thuds` = frames where the ground should answer (dust, shake, sound): 584, 660, 663, 674, 718, 720, 772, 794, 848, 851, 858, 945, 990, 1004, 1020, 1024.
- The core glow curve and the ground ring are effects for the game, not in the FBX.

## Checks

- RIG CHECK 0.00001 m. FBX read back: 33 objects, 10,134 triangles, frames 0 to 1024 (`work/check20_mecha.json`).
- Arm reach in the Ground clips: 0.80 to 2.88 m (allowed 0.80 to 4.25). The staff end never goes more than 1 cm under the ground.
- Parts cutting into each other in the clips (`work/range20_mecha.json`): `Censer` / `Thigh_R` 28 frames (848 to 916, NEW: the lamp swings into the right thigh after the charged slam); `Forearm` / `Plate_6_ShoulderGuard` 56 frames (v06: 47); `Censer` / `Module_ArmDrive` 160 frames (v06: 27) and `Censer_Fire` / `Module_ArmDrive` 93 (v06: 8): the lamp hangs close to the arm drive when the arm is up.
- Not opened in Unity.

Built by `reports/art/enemy-concept-1/tools/crane_rig10.py`. No AI, nothing downloaded.
