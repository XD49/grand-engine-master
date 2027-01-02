# PH_ShepherdCrane_s0_v15_play (.fbx, .blend): v14b + the brain canister (SHEPHERD-33)

Art 2, 2 Jan 2027. Director on the mockup: "Brain in glass is right". v15 = v14b (the plant-hit jerk fix) with the approved canister built in. Nothing else changed: same body, plates, neck, clips and frames. `PH_ShepherdCrane_s0_v14_play_NOTE.md` (names, axes, clips) and `PH_ShepherdCrane_s0_v14b_play_NOTE.md` (jerk fix, the three neck moods) still hold.

Built by `reports/art/enemy-concept-1/tools/brain33.py` from `PH_ShepherdCrane_s0_v14b_play.blend`. Read back by `tools/fbxchk33.py`. Sheets: `reports/art/enemy-concept-1/SHEPHERD33_model_a.jpg`, `_b.jpg`.

52 objects (45 meshes, 7 empties), 13,245 triangles (v14b: 12,435; +810). Forward is -Y, up is Z, metres (Blender axes).

## Known problem, open: the cowl plate cuts the canister
`Plate_1_Hood` does not clear the canister; its faces pass through the glass and the top of the brain. With the cowl on, nothing shows from 10 m; close up two glass tips show in the cowl's slits and a cold glow shows under the visor from the sides. Not fixed: moving the canister 10 cm clears the cowl but buries it in the head block; changing the cowl is plate design (paused). Waits for the director. For the game it does no harm: the cowl is a plate that is hidden when shot off.

## The seven new parts
All are children of `Body` (there is no separate head object; the head block is part of the body frame). Not keyed, nothing scaled. All seven share one origin: the middle of the glass. Local Z = the canister's axis (leaned 14 degrees about X).

| Object | Tris | Material | Needs | What it is |
|---|---|---|---|---|
| `Brain` | 196 | `M_Brain` | UV, vertex colour `Col` | the brain, side-on to the front |
| `Brain_Fluid` | 106 | `M_Brain_Fluid_Back` | vertex colour `Col` | the FAR wall of the glass, faces turned inward: the lit fluid behind the brain |
| `Brain_Base` | 34 | `M_Brain_Fluid_Base` | vertex colour `Col` | the light puck in the cradle base |
| `Brain_Glass` | 68 | `M_Brain_Fluid_Glass` | UV (u repeats twice around) | the glass, 0.25 m across, 0.28 m tall |
| `Brain_Cradle` | 250 | `M_Crane_Frame` | - | two hoops, two stays, the yoke into the head block |
| `Brain_Wires` | 120 | `M_Brain_Wire` | - | five wires back into the head |
| `Brain_WiresIn` | 36 | `M_Brain_Wire` | - | three thin wires inside, down to the brain |

## The hit place (for Coder 3)
- A ball 0.25 m across (to try; the director's number).
- Centre = the origin of `Brain_Glass` = **(0.0, -2.0586, 1.4721) m in `Body` local space** (Blender axes). In Unity simply use the local position of `Brain_Glass`; expected (0, 1.4721, 2.0586) with Unity's Y up, Z forward, please check once.
- On frame 790 (standing, leaning on the staff) that is world (0, -1.87, 3.81).
- Rule from the director: a crit place into BODY health, never a module, never breaks off. Behind the cowl (`Plate_1_Hood`) until that plate is shot off.

## Textures, beside the FBX (not inside it)
128 x 128, made from numbers in `brain33.py` (no outside picture, no AI tool):
- `T_Crane_Brain.png`: the folds, already shaded as lit from under. Point filter.
- `T_Crane_Brain_N.png`: normal map for the folds. Only used when dead.
- `T_Crane_BrainGlass.png`: RGBA. Frost near the two rims, dirt runs, scratches; alpha = how much it covers. Bilinear filter (smooth).
The materials inside the FBX are only names; they do not carry these textures. Build the four pieces below.

## The shader: four cheap pieces, no real-time light
One number drives everything: **alive**. 1 = alive. 1.5 = hit flash (short, then back to 1). 0 = dead.
1. `M_Brain`: UNLIT, opaque. colour = `T_Crane_Brain` x vertex colour x min(alive, 1.5). The up-light is painted in the vertex colour.
   Dead (alive = 0): switch to a normal LIT material: base colour `T_Crane_Brain`, normal `T_Crane_Brain_N`, no emission. So the brain is still seen by day.
2. `M_Brain_Fluid_Back` and `M_Brain_Fluid_Base`: UNLIT, opaque. colour = vertex colour x cold colour x strength x alive. Strength: wall 1.7, puck 3.2. Cold colour (0.10, 0.55, 0.95). The wall's faces look inward, so draw it with normal back-face culling.
   Dead: almost black (0.02, 0.03, 0.04).
3. `M_Brain_Fluid_Glass`: SEE-THROUGH (alpha blend, no depth write, drawn after the brain, back faces culled). alpha = max(texture alpha, 0.38 x fresnel rim) + 0.04. Colour = the texture's colour where its alpha is high, dark blue (0.10, 0.22, 0.30) where clean. Lit and smooth (roughness 0.18), so it catches the lamp.
   Dead: + 0.16 instead of + 0.04, clean colour (0.03, 0.045, 0.055).
4. The hit flash (alive = 1.5): cold colour changes to deep blue (0.03, 0.22, 1.0), never near white; a short burst of blue bubbles up the inside of the glass is an effect, not in the model.
`M_Brain_Wire`: plain near-black (0.015), roughness 0.5.

CHEAPER FALLBACK: no see-through pass. Keep 1 and 2. Draw the glass as a cut-out (alpha test at 0.5 on the texture alpha): frost, dirt and scratches stay, clean glass is simply not drawn. Loses the rim shine and the tint.

## Checks
- FBX read back in Blender: 52 of 52 objects, 13,245 triangles, every object's triangle count the same, parents right, place and angle error 0.0 on 12 frames, vertex colour `Col` and UVs present on the parts that need them.
- Clash, every frame 402 to 1840 (walk, all fight clips, neck clips): no moving part touches the canister. Nearest is the lamp: 0.19 m in the fight, 0.32 m hanging in the walk. The hammer arm stays 0.69 m away.
- Fixed parts: touches `Cage` (meant, it is mounted on the head block) and `Plate_1_Hood` (not meant, see above).
- Not checked: in Unity. Any neck pose the runtime neck makes that is not in the baked clips: keep the lamp more than 0.2 m from the `Brain_Glass` origin + 0.2 m.

## Changed against the approved mockup
Only the frost on the glass: softer, lower, nearer the rims, read smooth instead of blocky (`CALM=0` in `brain33.py` gives the old glass back). Before / after on sheet b.
