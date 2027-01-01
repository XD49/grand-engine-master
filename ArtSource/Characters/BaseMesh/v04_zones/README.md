**1 Jan 2027: NOT APPROVED.** The director prefers v03 ("I like the old version of base model more"). v03 stays the game body; this version is kept for the record only.
# Mannequin_v04 zoned (MANNEQUIN-4, 1 Jan 2027, Art)
Director's ask: "adjust the model at the sharp edge at how the leg connect to body. And at the shoulder."
- `Mannequin_v04_zoned.fbx` / `.blend` beside this file (both kept out of git; rebuild with the script). v03 untouched.
- Script: `tools/art/mannequin_v04/soften_joints_v04.py`, run on `../v03_zones/Mannequin_v03_zoned.blend`.
- What changed: the 15 zones were joined and welded at the seams. Steep edges (over 32 degrees) in the hip band (0.84-1.11 m, front crotch left as it was) and round each armhole were bevelled with 1 segment, then those verts were relaxed. Weights were copied back from the v03 surface, the parts split by zone material again, flat faces as before.
- 870 -> 1084 tris (Hips 22->43, Torso 145->about 245, UpperArms 33/34->about 62/73, UpperLegs 26->about 36). Exact numbers in `mesh_report.txt`.
- Skeleton: the script asserts bone names, heads and tails are unchanged. Seams: same weights on both sides (max difference 0.00000), no cracks walking or with the arm raised.
- Garment rule unchanged: the shoulder and hip cuts moved a little with the bevel; a garment still reaches 1-2 cm past each cut.
- Picture: `reports/art/base-body-1/15_joints_v03_v04.jpg` (on disk only).
