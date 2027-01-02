# SUIT COLLAR-HEIGHT (director 2 Jan: "I meant the height"): lower the collar at the back and sides so its VISIBLE height (where it
# leaves the suit's shoulders up to the lip) matches the front. Works on the zj2 suit (width/depth as before COLLAR-BACK).
# Per angular column k of the 7x16 collar (verts 728-839): target top = visible base(a) + H_FRONT; rings 4-6 are rescaled in z between
# ring 3 and the new top, ring 7 (rolled lip) keeps its drop under ring 6. Only lowers, never raises, so the front stays as it is.
# Run: blender -b <zj2 suit blend> -P collar_height_fit.py -- <out .blend>   env: CH_H (front visible height mm, default 54)
import bpy, bmesh, math, sys, os
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
OUT = sys.argv[sys.argv.index("--") + 1]; H = float(os.environ.get("CH_H", "54")) / 1000
R0, NS = 728, 16; CN = V((0, -.030, 0))
su = bpy.data.objects["PL_UnderSuit"]; me = su.data; mw = su.matrix_world; mi = mw.inverted()
b = bmesh.new(); b.from_mesh(me); b.transform(mw); b.faces.ensure_lookup_table()
col = {f.index for f in b.faces if all(R0 <= v.index < R0 + 7 * NS for v in f.verts)}; t = BVHTree.FromBMesh(b)
def base(a):                                     # lowest z where the collar is the first suit face seen from outside
    d = V((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0))
    for i in range(0, 110):
        z = 1.45 + i * .002; h = t.ray_cast(V((CN.x, CN.y, z)) + d * .4, -d, .4)
        if h[0] is not None and h[2] in col: return z
    return None
P = [mw @ me.vertices[i].co for i in range(R0, R0 + 7 * NS)]
log = []
for k in range(NS):
    p6 = P[5 * NS + k]; a = math.degrees(math.atan2(p6.x, -(p6.y - CN.y)))
    bz = base(a)
    if bz is None: continue
    z3, z6 = P[2 * NS + k].z, p6.z; zt = min(z6, bz + H)
    if z6 - zt < 1e-4: continue
    s = (zt - z3) / (z6 - z3)
    for r in (3, 4, 5):
        q = P[r * NS + k]; q.z = z3 + (q.z - z3) * s
    q7 = P[6 * NS + k]; q7.z = zt - (z6 - q7.z)
    log.append((round(a), round(bz, 3), round(z6, 3), round(zt, 3)))
for j, p in enumerate(P): me.vertices[R0 + j].co = mi @ p
me.update(); print("COLUMNS (angle, base, old top, new top):", sorted(log))
bpy.ops.wm.save_as_mainfile(filepath=OUT, copy=True); print("HEIGHT FIT SAVED", OUT)
