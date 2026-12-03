# Art - Raider rigs + anims, stage 0 (Siphon, Glowplug)

Office Art 3D, 2026-12-04 (road map M1, Art 3D NOW: "Siphon and Glowplug at the ladder sizes, pivots, run/attack/hit/death"). Hand-built and hand-keyed in Blender: no AI, no credits, no GPU. Nothing is in the game's `Assets/` yet. Not GM-reviewed (grey boxes go to home's Coder via the Lead).

## Files
| Asset | Files `ArtSource/Creatures/…` | Tris | Bones |
|---|---|---|---|
| **PH_Siphon** (1.3 m) | `Siphon/PH_Siphon_s0_v02.{blend,fbx}` | 280 | 8: Root, Body, Leg_FL/FR/BL/BR, Tube, Stalk |
| **PH_Glowplug** (~3.0 m long) | `Glowplug/PH_Glowplug_s0_v02.{blend,fbx}` | 400 | 15: Root, Body, Neck, Head, Tip, Tail1-2, Leg{FL,FR,BL,BR}_U/_L |

Checks in each `renders/`: `<Name>_anim_s0_v02_sheet.png` (a row per clip, 6 frames) and one `<Clip>_s0_v02.gif` per clip. v01 (static) is kept.
Generators: `tools/blender/make_raiders_anim_s0.py`, then `tools/blender/compose_raiders_anim_s0.py` (Pillow). They never overwrite.

## Clips (30 fps, in place, one FBX take per clip)
| Clip | Siphon | Glowplug |
|---|---|---|
| Run (loop) | 12 f / 0.4 s | 15 f / 0.5 s, rotary gallop |
| Attack | 24 f / 0.8 s: rears + tube up to f9 = **the tell**, lunge f13, bite f17, back off | 30 f / 1.0 s: crouch + Tip push f0-10 = **the tell**, pounce f16 (~1.3 m forward, returns), lance strike f20, recover |
| Hit | 9 f / 0.3 s flinch | 9 f / 0.3 s flinch |
| Death | 30 f / 1.0 s collapse, hold the last frame | 30 f / 1.0 s collapse, hold the last frame |

## How it plugs in (for the Coder)
- Import as a **Generic** rig, tick **Bake Axis Conversion**. Front = Unity +Z, origin = ground under the body centre (the code root). Takes are named `<Name>_<Clip>`.
- Rigid rig: one bone per part, meshes are bone-parented (no skinning), so it is cheap and LOD-safe.
- **Siphon `Sack`** sits under `Socket_Sack` and is **hidden by default**; the code shows it when the Siphon is carrying.
- **Glowplug Tip tell:** the clip only pushes the `Tip` bone. The glow (`M_PH_GpTip`, emissive) should be driven by code during the tell window.

## Found in code (Coder's call)
- The Glowplug code collider is a 0.8 × 0.9 × **1.8 m** box; the ladder says ~3.0 m long. The mesh is 3.0 m (lance tip to tail).
- The Siphon matches its code capsule (r 0.45, h 1.3).

**World rules check:** rule 4 (real raiders near a player only; rigid rig, 280 / 400 tris; far raids are a sim rule, no art), rule 1 (clips are view-only; attack timing comes from the sim, clips are stretched to fit), rule 6 (nothing assumes one player).
