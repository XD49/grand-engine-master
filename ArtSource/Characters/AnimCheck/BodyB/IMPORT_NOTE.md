# Body B (no pack): import note for the Coder

Stand-in player body until the character redesign: A2b with the back pack, tanks and hip hose coils removed, and the coat back closed. Exported as is, with no polish.

## Files
- `BodyB.fbx`: armature `Armature` plus one skinned mesh `Body_B` (3,896 verts). It uses A2b's material and texture, embedded. No animation.
- `PackA.fbx`: the same armature plus the skinned mesh `Pack_A2b` (1,230 verts: pack, two tanks, top bar, hip hose coils) with its original A2b weights, plus an empty `PackSocket` parented to the `UpperChest` bone. This is for later, when the heater pack comes back as an unlock.
- `BodyB_v01.blend`: the source. The scripts are in `tools/art/bodyb_v01/`.

## Rig: identical to A2b
- The same 67 bones, names, parents, scale and origin as `A2b/BodyA2b.fbx`. No bone was added. Same export axes (forward -Z, up Y, FBX_SCALE_ALL, no leaf bones).
- Swap the A2b mesh for `Body_B`; the Humanoid avatar and all clips keep working.

## In Unity
1. Import `BodyB.fbx` as **Humanoid** (Create From This Model, or copy A2b's avatar; the hierarchy and rest pose are identical). Use the same material setup as A2b.
2. In the player prefab, swap the A2b body for `Body_B`. The Animator and clips are unchanged. Point `AnimSettings.defaultBody` at it the same way A2b is wired (your code).
3. The pack, later: import `PackA.fbx` with the same rig. Either bind its SkinnedMeshRenderer to the player's existing bones (the same bone names), or treat it as rigid and parent it to `UpperChest` at `PackSocket`. In Blender world terms (Z up, the back is +Y) the socket is at (0, 0.055, 1.341) m.

## What was rebuilt (honest)
- The pack was fused into the coat, and there was no coat under it. The back is a new fitted panel with soft quilt ribs, sunk under the old coat at its edges. It is a layered shell inside the same mesh, not welded.
- Panel weights: Hips→Spine→Chest→UpperChest→Neck height bands, blended into the neighbouring A2b weights at the rim. The A2b verts and weights are untouched.
- Panel UVs sit on a plain dark-coat patch of the A2b atlas, stretched.
- Front collar and chest hoses stay.

## Known flaws (accepted, no polish)
- Up close, the back panel is smoother than the Tripo coat around it.
- The shoulder edges are ragged; part of that was already in A2b.
- In a full run, a stepped panel edge can show over the left hip.
- None of these read at the game follow camera.
