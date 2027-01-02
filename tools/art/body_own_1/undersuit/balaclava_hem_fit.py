# SUIT COLLAR-HEIGHT companion: with the collar lowered at the back, the balaclava hem (1.59-1.594 at the back) ended at the new collar
# lip, so a gap into the collar showed from behind/above (in game PL_UnderHead is hidden while the balaclava is worn -> a hole).
# The hem (open bottom boundary loop) is moved DOWN to (collar top at that angle - TUCK), the shift fading out over 45 mm above it;
# faded in from 60 to 80 deg off the front (the front hem is already low), so the knit stretches evenly. Verts are kept >= 4 mm outside PL_UnderHead. Never moves up.
# Run: blender -b <suit blend with the lowered collar> -P balaclava_hem_fit.py -- <out .blend>   env: BH_TUCK (mm, default 28)
import bpy, bmesh, math, sys, os
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
OUT = sys.argv[sys.argv.index("--") + 1]; TUCK = float(os.environ.get("BH_TUCK", "28")) / 1000; CN = V((0, -.030, 0))
su = bpy.data.objects["PL_UnderSuit"]; bal = bpy.data.objects["PL_Balaclava_01"]; hd = bpy.data.objects["PL_UnderHead"]
ang = lambda p: math.degrees(math.atan2(p.x - CN.x, -(p.y - CN.y)))
top = sorted((ang(su.matrix_world @ su.data.vertices[728 + 5 * 16 + k].co), (su.matrix_world @ su.data.vertices[728 + 5 * 16 + k].co).z) for k in range(16))
def ctop(a):                                                   # collar top z at angle a (linear, wraps)
    t = top + [(top[0][0] + 360, top[0][1])]; t = [(top[-1][0] - 360, top[-1][1])] + t
    for (a0, z0), (a1, z1) in zip(t, t[1:]):
        if a0 <= a <= a1: return z0 + (z1 - z0) * (a - a0) / (a1 - a0)
hb = bmesh.new(); hb.from_mesh(hd.data); hb.transform(hd.matrix_world); th = BVHTree.FromBMesh(hb)
mw = bal.matrix_world; mi = mw.inverted(); P = [mw @ v.co for v in bal.data.vertices]
bb = bmesh.new(); bb.from_mesh(bal.data); bb.verts.ensure_lookup_table()          # hem = the open bottom boundary loop
hem = sorted((ang(P[v.index]), P[v.index].z) for v in bb.verts if v.is_boundary and P[v.index].z < 1.62)
def lerp_a(tab, a):
    t = [(tab[-1][0] - 360, tab[-1][1])] + tab + [(tab[0][0] + 360, tab[0][1])]
    for (a0, z0), (a1, z1) in zip(t, t[1:]):
        if a0 <= a <= a1: return z0 + (z1 - z0) * (a - a0) / max(1e-6, a1 - a0)
FALL = .045                                                    # the shift fades out over 45 mm above the hem
moved = 0; worst = 0
for i, p in enumerate(P):
    a = ang(p); hz = lerp_a(hem, a); dz = min(0., ctop(a) - TUCK - hz) * min(1., max(0., (abs(a) - 60) / 20))
    f = 1. - (p.z - hz) / FALL
    if dz > -1e-4 or f <= 0: continue
    p.z += dz * min(1., f)
    c0 = V((CN.x, CN.y, p.z)); d = p - c0; d.z = 0; d.normalize(); h = th.ray_cast(c0, d, .2); rn = 0
    while h[0] is not None: rn = max(rn, (h[0] - c0).length); h = th.ray_cast(h[0] + d * 1e-4, d, .2)
    r = (p - c0).length
    if r < rn + .004 and rn - r < .010: P[i] = c0 + d * (rn + .004)      # small push only (a far hit = jaw/shoulder, ignore)
    moved += 1; worst = min(worst, dz)
for i, p in enumerate(P): bal.data.vertices[i].co = mi @ p
bal.data.update(); print("HEM moved verts", moved, "max drop mm", round(-worst * 1000, 1))
bpy.ops.wm.save_as_mainfile(filepath=OUT, copy=True); print("HEM SAVED", OUT)
