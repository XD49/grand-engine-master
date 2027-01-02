# PH_ShepherdCrane_s0_v16_play (.fbx, .blend): canister square to the head, new mount, new short cowl (SHEPHERD-36)

Art 2, 2 Jan 2027. Director on the mockups: "Square to the head" (34) and "Agree short" (35). v16 = v15 with three things changed on the head. Everything else is the same: body, the other seven plates, neck, clips, frames, textures. `PH_ShepherdCrane_s0_v14_play_NOTE.md` (names, axes, clips), `v14b` (jerk fix, neck moods) and `v15` (the canister's textures and shader) still hold, except where this note says otherwise.

Built by `reports/art/enemy-concept-1/tools/head36.py` from `PH_ShepherdCrane_s0_v15_play.blend`. Read back by `tools/fbxchk33.py`. Sheet: `reports/art/enemy-concept-1/SHEPHERD36_model.jpg`.

52 objects (45 meshes, 7 empties), 13,255 triangles (v15: 13,245; +10). Same object names as v15, same parents. Forward is -Y, up is Z, metres (Blender axes).

## What changed against v15
1. **The canister is turned and moved.** Its axis now stands square to the sloped top of the head (v15: upright). All seven `Brain*` parts moved together: 5 cm, and turned from 14 to 39.73 degrees about X.
2. **New mount** (in `Brain_Cradle`, 358 tris, was 250): collar under the base, a foot plate on the nose barrel with four bolts, two brackets back to the head block, a clamp bar on the head deck. The two hoops and stays are the old ones. The old yoke is gone.
3. **New outer wires** (`Brain_Wires`, 210 tris, was 120): five, from the top cap back out of the cowl, each in its own loop, into the clamp bar.
4. **New cowl** (`Plate_1_Hood`, 84 tris, was 272): a short bevelled box over the canister only, standing on the foot plate, open at the back, with a low wide window in the front face. **The old cowl's back roof and side skirts are gone**: the head block is bare behind the cap. Same object name, same parent (`Body`), same object origin as before, same material `M_Crane_Armour`.
The v15 problem "the cowl plate cuts the canister" is gone: the cowl clears the glass by 3.0 cm.

## The hit place (for Coder 3)
- A ball 0.25 m across (unchanged; the director's number).
- Centre = the origin of `Brain_Glass` = **(0.0, -2.1085, 1.4696) m in `Body` local space** (v15: 0.0, -2.0586, 1.4721). In Unity use the local position of `Brain_Glass`; expected (0, 1.4696, 2.1085) with Unity's Y up, Z forward, please check once.
- Facing (the side the player shoots, the canister's front) = **(0.0, -0.769, -0.639) in `Body` space**: forward and down. The canister's axis (local Z of the seven parts) = (0.0, -0.639, 0.769). Local rotation of the parts: 39.73 degrees about X (quaternion w 0.94049, x 0.33982, y 0, z 0).
- World place: frame 790 standing (0, -1.92, 3.82); frame 712 strike (0, -2.72, 2.62); frame 486 walk (0, -2.26, 3.35).
- Rule from the director, unchanged: a crit place into BODY health, never a module, never breaks off. Behind the cowl until the cowl is shot off.

## The cowl's hit shape (`Plate_1_Hood`, the shoot-off plate, 331 health)
- A box **0.42 wide (X) x 0.41 deep x 0.383 tall**, centre **(0.0, -2.1178, 1.4729) in `Body` space**, turned **39.73 degrees about X** (the same turn as the canister). Against the plate's own origin that centre is (0, -0.4008, -0.0905).
- A mesh collider on the plate works too (84 triangles), but it is hollow and open at the back and has the front window: shots through the window or from behind would pass. The box is the safer choice; with the box the weak place cannot be hit while the plate is on, from any side.
- When the plate is shot off: hide `Plate_1_Hood` as before. Mount, wires and canister stay.

## The night glow (not in the model: the Coder adds it)
The director wants a cold light hint under the cowl's front lip. Nothing is baked into the model for it. Please add one of these, as a child of `Body`:
- **A small point light** at **(0.0, -2.1286, 1.2904) in `Body` space** (inside the cowl, low at the front, just behind the window). Range about 0.6 m, weak, no shadows needed. Colour the canister's cold colour (0.10, 0.55, 0.95).
- **Or an emissive strip** under the front lip: 0.26 m wide, 0.02 m tall, at the same place, facing forward-down (0, -0.769, -0.639), same colour, unlit.
- Drive it with the same **alive** number as the canister (v15 note): off when dead (alive = 0); deep blue (0.03, 0.22, 1.0) on a hit (alive = 1.5), never near white.
- It should also go off, or stay, when the cowl is shot off: your call; the bare canister glows by itself.

## Checks
- FBX read back in Blender: 52 of 52 objects, 13,255 triangles, every object's triangle count the same, parents right, place and angle error 0.0 on 12 frames, vertex colour `Col` and UVs present on the canister parts that need them.
- Clash, every frame 402 to 1840 (walk, all fight clips, neck clips): no moving part touches the canister, the wires, the mount or the cowl.
- Lamp to cowl, nearest: 5.3 cm in the fight (frame 676), 6.8 cm in the neck clips (frame 1769), 17.3 cm in the walk (frame 430). Lamp to canister with the cowl off: 17.7 cm (frame 675).
- Cowl to glass 3.0 cm, to the brain 6.6 cm, to the outer wires 1.2 cm, to the foot plate 2 mm (it stands on it; no shared faces). The cowl cuts no part of the canister or mount.
- Fixed parts: the mount touches `Cage` (meant, it is bolted to the head block); the cowl's corners touch `Cage` at the head block (meant, as every plate).
- Not checked: in Unity. Any neck pose the runtime neck makes that is not in the baked clips: keep the lamp out of the cowl's box (above) grown by 5 cm on every side.

## Textures and shader
Unchanged. The three `T_Crane_Brain*.png` files beside the FBX and the shader recipe in the v15 note are still right.
