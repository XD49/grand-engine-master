# SUIT-WRINKLE-2 / ZIP: the collar zip leaned 1-2 cm with a 60-degree head turn, because the collar top is ~.6 Head. Lead: lower the Head
# weight on the collar's FRONT CENTRE strip only (the zip and a finger's width each side) so the zip stays near the body midline.
# The Head share taken off goes to Neck (or CW_DEST); weights stay normalised; the shape (rest pose) is not touched.
# Full cut (x KEEP) inside |x| < 1.9 cm, fading back to the old weights by 3.2 cm; front only (y < -.07), collar only (z > 1.43).
# Run: blender -b <suit blend> -P collar_zip_weights.py -- <keep 0..1> <out .blend>
import bpy, sys
KEEP, OUTB = sys.argv[sys.argv.index("--") + 1:][:2]; KEEP = float(KEEP)
su = bpy.data.objects["PL_UnderSuit"]; mw = su.matrix_world; G = su.vertex_groups
import os
H = G["mixamorig:Head"].index; N = G[os.environ.get("CW_DEST", "mixamorig:Neck")].index    # CW_DEST=mixamorig:Spine2: stays with the chest
def sm(v, lo, hi): return min(1., max(0., (v - lo) / (hi - lo)))
n = 0; moved = 0.
for v in su.data.vertices:
    p = mw @ v.co
    if p.y > -.07 or p.z < 1.43: continue
    f = 1 - sm(abs(p.x), .019, .032)                     # 1 on the strip, 0 outside
    if f <= 0: continue
    w = {g.group: g.weight for g in v.groups}
    h = w.get(H, 0.)
    if h <= 0: continue
    cut = h * (1 - KEEP) * f
    G[H].add([v.index], h - cut, "REPLACE"); G[N].add([v.index], w.get(N, 0.) + cut, "REPLACE"); n += 1; moved += cut
print("COLLAR WEIGHTS verts %d, mean Head taken %.3f" % (n, moved / max(n, 1)))
bpy.ops.wm.save_as_mainfile(filepath=OUTB, copy=True); print("COLLAR DONE", OUTB)
