# Mannequin_v03 rigged in Mixamo (12-20, Lead)

- Source upload: ../Mannequin_v03.fbx (Art 4757a751, 870 tris, fist-capable mitten, zone slots).
- Auto-rigger: symmetry on, Skeleton LOD "2 Chain Fingers (41)" - same bone set and names as the v02 rig.
- `Mannequin_v03_rigged_tpose.fbx` = the rigged body in T-pose (copy of the character file in the pack).
- `Rifle_Pack_49/` = Mixamo "Pro Rifle Pack", 49 clips re-fetched on this rig (FBX binary, 30 fps, no keyframe reduction).
- This replaces v01/mixamo (v02 body, open paddle hands). Nothing in the game uses either yet.
- NOT checked by the Lead: where the finger joints landed against the knuckle/middle/tip loops, the shoulder and hip in motion. Art judges these with a rifle proxy.
- Not fetched yet: reload, fire, hits, climb, fall/land, dive, melee, carry, drag, build.

## Added 12-20 (after the bench verdict) — all on Mannequin_v03, FBX binary, 30 fps, no keyframe reduction
- `Action_Adventure_22/` — unarmed idle/walk/run, turns, jump up, falling idle, falling to roll, hard landing, cover, crouched sneak.
- `Farming_25/` — carry: box idle/walk/turn, holding idle/walk/turn; kneel, dig, pull, pick fruit (ground/low/eye), wheelbarrow.
- `Male_Locomotion_10/` — bare-hand idle, walk, run, strafes, 90 turns, jump.
- `Melee_Axe_47/` — axe: idle, walk/run 4-way, 5 attacks, 3 combos, block, reacts, equip/unequip; plus an unarmed set.
- `Singles_14/roll/` — Dive Roll (holding rifle), Running Dive Roll (rifle), Roll Left (aiming rifle), Stand To Roll, Sprinting Forward Roll.
- `Singles_14/climb/` — Climbing Up Wall, Climbing Down Wall, Freehang Climb (to standing), Climbing (onto a box/short fence), Climbing Down (to standing). All bare-hand; Mixamo has no climb with a rifle in hand.
- `Singles_14/pickup/` — Picking Up (two hands), Picking Up Object (one hand), Lifting Object (heavy, both hands), Throw Object (pick up and throw).
Singles carry the skin (With Skin); use the animation only.
