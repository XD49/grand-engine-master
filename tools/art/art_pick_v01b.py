# ART-1 batch 1 fix: pick s1_v01b = s1_v01 with brass + leather painted back by hand (Lead 9 Dec, no credits, no 16-colour step).
#   Zones by height along the handle (origin = grip, head up), measured from the v01 radius profile:
#     pommel z < -0.085 brass | gap steel | band -0.072..-0.045 brass | wrap -0.045..0.15 dark brown leather (spiral wraps)
#     shaft 0.15..0.235 steel | collar 0.235..0.29 brass | head >= 0.29 flat forged steel, spike end worn bright.
#   Light AO from the v01 bake. Geometry, pivot and empties unchanged.
# blender -b <s1_v01 .blend> --python art_pick_v01b.py -- <out dir> [V=s1_v01b] [render=1]
import bpy, sys, os, math, json
import numpy as np
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from mathutils import Vector

a = sys.argv[sys.argv.index("--") + 1:]; out = os.path.abspath(a[0])
KV = dict(x.split("=", 1) for x in a[1:]); V = KV.get("V", "s1_v01b"); RENDER = KV.get("render", "1") == "1"
os.makedirs(out, exist_ok=True); R = math.radians
pick = bpy.data.objects["PICK"]; M = pick.active_material; tex = [n for n in M.node_tree.nodes if n.type == 'TEX_IMAGE'][0]
src = os.path.dirname(bpy.data.filepath)
def load(path):
    im = bpy.data.images.load(path, check_existing=False); n = im.size[0]; A = np.empty(n * n * 4, np.float32); im.pixels.foreach_get(A); return im, A.reshape(n, n, 4)
img, A = load(os.path.join(src, "Pick_s1_v01_atlas_128.png")); _, AO = load(os.path.join(src, "Pick_s1_v01_dbg_ao.png")); N = A.shape[0]
ao = AO[..., 0]
p = np.pad(ao, 1, mode='edge'); ao = sum(p[1 + dy:1 + dy + N, 1 + dx:1 + dx + N] for dy in (-1, 0, 1) for dx in (-1, 0, 1)) / 9
ORIG = A.copy()
BRASS = np.array((0.80, 0.60, 0.26), np.float32); LEATHER = np.array((0.26, 0.15, 0.08), np.float32); STEEL = np.array((0.34, 0.35, 0.37), np.float32)
HEAD = np.array((0.36, 0.37, 0.39), np.float32); HEAD_TIP = np.array((0.62, 0.63, 0.64), np.float32)
def shade_zone(P, X, Y):
    z = P[:, 2]; ang = np.arctan2(P[:, 0], P[:, 1]); a_ = (0.70 + 0.30 * ao[Y, X])[:, None]
    tipw = np.clip((-P[:, 1] - 0.12) / 0.14, 0, 1)[:, None]                     # spike end worn bright
    rgb = (HEAD[None] * (1 - tipw) + HEAD_TIP[None] * tipw) * (0.50 + 0.50 * ao[Y, X])[:, None]                # head: flat forged steel (v01 texels carried snow camo)
    brass = (z < -0.085) | ((z >= -0.072) & (z < -0.045)) | ((z >= 0.235) & (z < 0.29))
    gap = (z >= -0.085) & (z < -0.072)
    wrap = (z >= -0.045) & (z < 0.15); shaft = (z >= 0.15) & (z < 0.235)
    rgb = np.where(brass[:, None], BRASS[None] * a_, rgb)
    stripe = 0.80 + 0.20 * (np.sin(z * 2 * math.pi / 0.028 + ang) > -0.3)        # spiral wraps, 2.8 cm pitch
    rgb = np.where(wrap[:, None], LEATHER[None] * a_ * stripe[:, None], rgb)
    rgb = np.where((shaft | gap)[:, None], STEEL[None] * a_, rgb)
    return np.clip(rgb, 0, 1)
mw = pick.matrix_world; me = pick.data; me.calc_loop_triangles(); uvd = me.uv_layers.active.data
done = np.zeros((N, N), bool); n_t = 0
for t in me.loop_triangles:
    W = np.array([mw @ me.vertices[i].co for i in t.vertices]); U = np.array([uvd[l].uv[:] for l in t.loops]) * N
    x0, y0 = np.floor(U.min(0)).astype(int); x1, y1 = np.ceil(U.max(0)).astype(int)
    xs, ys = np.meshgrid(np.arange(max(x0 - 1, 0), min(x1 + 2, N)), np.arange(max(y0 - 1, 0), min(y1 + 2, N)))
    Pp = np.stack([xs.ravel() + 0.5, ys.ravel() + 0.5], 1)
    T = np.array([[U[0, 0] - U[2, 0], U[1, 0] - U[2, 0]], [U[0, 1] - U[2, 1], U[1, 1] - U[2, 1]]])
    if abs(np.linalg.det(T)) < 1e-12: continue
    l12 = np.linalg.solve(T, (Pp - U[2]).T).T; bc = np.column_stack([l12, 1 - l12.sum(1)])
    inside = (bc > -1e-6).all(1); pad = (bc > -1.5 / max(2.0, float(np.ptp(U, 0).max()))).all(1)
    for msk, overwrite in ((pad & ~inside, False), (inside, True)):              # padding first, never over a texel already inside a face
        X = xs.ravel()[msk]; Y = ys.ravel()[msk]
        if not overwrite: keep = ~done[Y, X]; X, Y = X[keep], Y[keep]
        if len(X) == 0: continue
        bcm = np.clip(bc[msk] if overwrite else bc[msk][keep], -0.5, 1.5); Pw = bcm @ W
        A[Y, X, :3] = shade_zone(Pw, X, Y)
        if overwrite: done[Y, X] = True
    n_t += 1
print("PAINT tris", n_t, "texels", int(done.sum()))
path = os.path.join(out, f"Pick_{V}_atlas_128.png"); img.pixels.foreach_set(A.ravel()); img.filepath_raw = path; img.file_format = 'PNG'; img.save()
tex.image = img; tex.interpolation = 'Closest'
live = [pick]; empties = [o for o in bpy.data.objects if o.type == 'EMPTY']
v, t = stats(live); info = dict(version=V, from_="s1_v01", tris=t, zones="pommel<-0.085, band -0.085..-0.045, wrap -0.045..0.15, shaft ..0.235, collar ..0.29, head")
print("INFO", json.dumps(info))
export_fbx(live + empties, os.path.join(out, f"Pick_{V}.fbx"))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"Pick_{V}.blend"))
json.dump(info, open(os.path.join(out, f"Pick_{V}_numbers.json"), "w"), indent=1)
if not RENDER: sys.exit(0)
turntable(live, os.path.join(out, "turntable", f"Pick_{V}_tt"), 0.75, Vector((0, 0, 0.18)), res=700,
          views=(("threeq", 300), ("side", 270), ("hammer", 90), ("spike", 0)), el=18, dist=1.9, ground_z=-0.117)
