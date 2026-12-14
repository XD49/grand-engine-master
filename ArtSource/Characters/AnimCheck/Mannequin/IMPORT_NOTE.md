# Mannequin v01: import note for the Coder

A plain grey placeholder body with no pack, mask or costume. It is the free Quaternius UAL1 mannequin (CC0, licence file in this folder), moved onto the A2b rig. Swap it for A2b; all animation keeps working.

## File
- `Mannequin_v01.fbx`: armature `Armature` plus one skinned mesh `Body_Mannequin`. The FBX holds no animation and no texture.
- `Mannequin_v01.blend`: the source. The build script is `tools/art/mannequin_v01/build_manq.py`.

## Rig: identical to A2b
- The same 67 bones, names and parents as `A2b/BodyA2b.fbx`. A re-import check measured every joint within 0.002 mm of A2b.
- Same scale (metres), same origin (between the feet on the floor), same export axes as A2b (forward -Z, up Y, FBX_SCALE_ALL, no leaf bones).
- No bone was added or removed. The Eye bones, the `*DistalEnd` / `ToesEnd` bones and `Neck_Twist_A` are kept, but nothing is weighted to them. The mesh uses 52 of the 67 bones.

## Mesh
- 6,994 verts, 7,218 faces, about 13.9k tris after triangulation.
- Height 1.85 m, the same as A2b's hood top. Width with the arms in the A-pose is 1.40 m; depth 0.37 m.
- One material slot, `Mannequin_Grey`: base colour about (0.42, 0.43, 0.45), roughness 0.8. Use your own grey or the old body's grey; there is no texture.
- The UVs are the mannequin's own and unused for now.

## In Unity
1. Import `Mannequin_v01.fbx`. Set Rig to **Humanoid** with Avatar "Create From This Model". The bone names match A2b, so auto-mapping should find the same bones. Or copy A2b's avatar; the hierarchy and rest pose are identical.
2. Materials: no textures. Remap to a plain grey URP Lit material.
3. In the player prefab, swap the A2b body for this one. The same Animator controller and clips play, because the clips are Humanoid and the rig is the same.
4. `AnimSettings.defaultBody`: add a "Mannequin" entry the same way A2b is wired. That code is yours; I have not touched Unity.

## Known limits
- The shoulder pivots of the rig sit about 6 cm lower and 4 cm further back than the mannequin's own shoulder. With the arms raised high (aiming over the head), the shoulder ball bulges. Walk, run and normal arm swing look clean.
- It is a jointed art-class mannequin, with visible segment gaps at the waist, knees and elbows. That is by design.
- The hands have the mannequin's fingers. They are weighted to the A2b finger bones but were placed with the hand, not joint by joint, so a full fist will look a little off.
