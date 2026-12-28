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
- Panel UVs (v01) sat on a plain dark-coat patch of the A2b atlas; see the v02 fix below.
- Front collar and chest hoses stay.

## Known flaws (accepted, no polish)
- Up close, the back panel is smoother than the Tripo coat around it.
- The shoulder edges are ragged; part of that was already in A2b.
- In a full run, a stepped panel edge can show over the left hip.
- None of these read at the game follow camera.

## v02 fix (2026-12-14): back panel textured
- Cause: in v01 the back panel sat on a second, empty material slot. Unity gave it a blank material, so in game it showed as a dark smooth slab that read as a backpack.
- Fix: the panel now uses the single body material. Its UVs moved to a quilted-coat patch painted into a free corner of a copy of the atlas: frosted at the shoulders, darker toward the belt, with soft quilt rows.
- `BodyB.fbx` is re-exported to the same path. It has the same 67 bones, names and parents (round-trip checked) and the same 3,896 verts.
- What changed for you: the body now has **one** material, `BodyB_Coat`, with its own texture `BodyB_Color.png` (2048, embedded, also next to the FBX). The pack keeps the original A2b material and `Color.jpg`. If the A2b material was assigned by hand, assign `BodyB_Color.png` as the body's albedo. The normal and roughness setup stays the same as A2b's: the panel uses the same material, so value and roughness match.
- Source: `BodyB_v02.blend`. Scripts are in `tools/art/bodyb_v02/`. Before/after: `review_v02/BodyB_v02_before_after.png`.

## v03 (2026-12-15, CHAR-COAT-1): coat back closed, two strap runs
- New file `BodyB_v03.fbx`. `BodyB.fbx` (v02) is kept unchanged.
- Same 67 bones, names and parents as v02/A2b (round-trip checked); same axes and export settings.
- Two skinned meshes:
  - `Body_B` (4,451 verts, material `BodyB_Coat`, same texture `BodyB_Color.png`). The ragged coat hole on the back is now capped. The cap is welded to the coat rim and sits on the quilted patch 2.6 cm proud of the old panel. The old panel stays underneath, because it still covers the dark under-vest outside the hole.
  - `Straps_B` (568 verts, material `Strap_B`, plain dark). Two shoulder straps, 4.5 cm wide, run from the pack top over each shoulder and down to the chest rig. Weights are copied from the nearest coat verts.
- In Unity:
  - Swap `Body_B` the same way as v02.
  - Enable the `Straps_B` renderer only while the small pack is worn; it belongs with the pack.
  - The pack itself still goes on the `Chest` bone (MOB-LOOK-7b v10b plate pack, top about 1.33 m, bottom 0.97 m). The straps meet its top edge.
- Known flaws (accepted):
  - From behind it looks close to v02; the gain is a closed surface for the pack to sit on, not a new look.
  - The coat rim stays ragged at the shoulders and over the hips (Tripo source).
  - The straps kink where they climb over the hood collar.
  - The low strap return is left to the pack's own belt; runs under the arm blobbed on the ragged armpit.
- Source: `BodyB_v03.blend`. Scripts are in `tools/art/bodyb_v03/`. Review sheets are in `review_v03/` (poses and game camera, v02 / v03 / v03 with a pack stand-in).
