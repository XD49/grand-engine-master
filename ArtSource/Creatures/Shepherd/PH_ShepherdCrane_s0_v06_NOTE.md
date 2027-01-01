# PH_ShepherdCrane_s0_v06_mecha and _v06_knight: note

**Two options for the director, not a delivery.** Do not put them in the game yet.

v06 = v05 (see `PH_ShepherdCrane_s0_v05_NOTE.md`) with small systems added to the BODY: ladders, pipes with clamps, cable bundles, a small ram, hose loops, grab rails, hand wheels, junction boxes, a hatch, bolt heads, warning plates. All sized to a person. Same object names, tree, pivots, clip frame table and impact frames as v04.

| | v05 | v06 |
|---|---|---|
| Triangles, mecha (A) | 7,780 | 9,816 |
| Triangles, knight (B) | 8,394 | 10,430 |

- The new parts are inside the existing objects (`Thigh_*`, `Shin_L`, `Foot_*`, `UpperArm`, `Forearm`, `Staff`, `Weight`, `Cage`). No new object.
- Frame steel now uses `textures/T_Crane_Steel6.png` (the old tile plus seams, rivets and rust runs). Pipes and ladders use `M_Crane_Frost`.
- Saved paint: mecha with poured gold (`_5A_FP`), knight with knight steel (`_5K_FK`).
- Ranges (`reports/art/enemy-concept-1/work/range14_*.json`): step heights and slopes as v05. Left thigh swings back 80 degrees (was 92, stops on the walk drive's stack). Other joints within 6 degrees of v05.
- No new clipping in any clip frame. **Old fault stays, mecha:** the forearm passes through `Plate_6_ShoulderGuard` on 47 frames.
- The shin's sides and the forearm's inner face must stay bare: the shin folds into the thigh's slot with 1 cm to spare, and the lamp chain hangs beside the forearm.
- No far (LOD) version is built. v04 would serve: same outline and pivots, 6,368 triangles.

Made by `reports/art/enemy-concept-1/tools/crane_rig6.py` (env `STYLE=A` or `K`, `PAINT`), texture by `tools/tex14.py`. Own work, no AI, no downloaded model.
