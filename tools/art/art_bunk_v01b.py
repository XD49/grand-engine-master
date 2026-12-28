# ART-1 batch 1 fix: bunk s1_v01b = s1_v01 with the cloth repainted flat by hand (Lead 9 Dec, no credits, no 16-colour step).
#   Per Tripo part (each kept its own atlas slot): hood = waxed canvas ochre-brown, blanket = dark red-brown wool, mattress = pale,
#   frame = steel grey. Light AO from the v01 bake + a soft low-frequency variation. Snow only as a soft cap on up-facing faces
#   of the hood top and the frame rails. Geometry, pivots and empties unchanged.
# blender -b <s1_v01 .blend> --python art_bunk_v01b.py -- <out dir> [V=s1_v01b] [render=1] [test=0]
import bpy, sys, os, math, json
import numpy as np
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import *
from mathutils import Vector

a = sys.argv[sys.argv.index("--") + 1:]; out = os.path.abspath(a[0])
KV = dict(x.split("=", 1) for x in a[1:]); V = KV.get("V", "s1_v01b"); RENDER = KV.get("render", "1") == "1"; TEST = KV.get("test", "0") == "1"
os.makedirs(out, exist_ok=True); R = math.radians
body = bpy.data.objects["BUNK_Body"]; M = body.active_material; nt = M.node_tree
tex = [n for n in nt.nodes if n.type == 'TEX_IMAGE'][0]
src = os.path.dirname(bpy.data.filepath)
def load(path):
    im = bpy.data.images.load(path, check_existing=False); n = im.size[0]; A = np.empty(n * n * 4, np.float32); im.pixels.foreach_get(A); return im, A.reshape(n, n, 4)
img, A = load(os.path.join(src, "Bunk_s1_v01_atlas_512.png")); _, AO = load(os.path.join(src, "Bunk_s1_v01_dbg_ao.png")); N = A.shape[0]
slots = json.load(open(os.path.join(src, "Bunk_s1_v01_numbers.json")))["atlas"]["part_slots"]
CANVAS = {"0", "1", "3", "9", "12", "18", "22", "24", "29"}; BLANKET = {"5", "7"}; MATTRESS = {"16", "23", "25", "26", "27", "31"}
def cls(pid): return "canvas" if pid in CANVAS else "blanket" if pid in BLANKET else "mattress" if pid in MATTRESS else "frame"
BASE = dict(canvas=(0.50, 0.37, 0.20), blanket=(0.34, 0.11, 0.07), mattress=(0.80, 0.76, 0.64), frame=(0.33, 0.34, 0.36))
if TEST: BASE = dict(canvas=(1, 0.8, 0), blanket=(0.8, 0, 0), mattress=(0, 0.8, 1), frame=(0.3, 0.3, 0.3))
SNOW = np.array((0.86, 0.89, 0.93), np.float32)

# soft variation: 8x8 random grid upsampled (smooth), +-7 %
rng = np.random.default_rng(3); g = rng.uniform(-1, 1, (9, 9))
yy, xx = np.mgrid[0:N, 0:N] / N * 8; i0 = xx.astype(int); j0 = yy.astype(int); fx = xx - i0; fy = yy - j0
var = (g[j0, i0] * (1 - fx) * (1 - fy) + g[j0, i0 + 1] * fx * (1 - fy) + g[j0 + 1, i0] * (1 - fx) * fy + g[j0 + 1, i0 + 1] * fx * fy)
ao = AO[..., 0]
# blur the AO a little (3x3 box twice) and keep it mild
for _ in range(2):
    p = np.pad(ao, 1, mode='edge'); ao = sum(p[1 + dy:1 + dy + N, 1 + dx:1 + dx + N] for dy in (-1, 0, 1) for dx in (-1, 0, 1)) / 9
shade = (0.72 + 0.28 * ao) * (1 + 0.07 * var)
CL = np.full((N, N), "", object)
for pid, (x, y, s) in slots.items():
    c = cls(pid); A[y:y + s, x:x + s, :3] = np.array(BASE[c], np.float32)[None, None] * (shade[y:y + s, x:x + s, None] if not TEST else 1)
    CL[y:y + s, x:x + s] = c

# snow caps: rasterize faces, snow by the face's up-ness, hood top + frame rails only
mw = body.matrix_world; n3 = mw.to_3x3(); me = body.data; me.calc_loop_triangles(); uvd = me.uv_layers.active.data
snowed = 0
if not TEST:
    for t in me.loop_triangles:
        nz = (n3 @ t.normal).normalized().z
        if nz < 0.45: continue
        U = np.array([uvd[l].uv[:] for l in t.loops]) * N; cu = U.mean(0).astype(int)
        c = CL[min(cu[1], N - 1), min(cu[0], N - 1)]
        W = np.array([mw @ me.vertices[i].co for i in t.vertices]); zc = W[:, 2].mean()
        if not ((c == "canvas" and zc > 1.15) or (c == "frame" and zc > 0.55)): continue
        amt = min(1.0, (nz - 0.45) / 0.35) * 0.9
        x0, y0 = np.floor(U.min(0)).astype(int); x1, y1 = np.ceil(U.max(0)).astype(int)
        xs, ys = np.meshgrid(np.arange(max(x0, 0), min(x1 + 1, N)), np.arange(max(y0, 0), min(y1 + 1, N)))
        Pp = np.stack([xs.ravel() + 0.5, ys.ravel() + 0.5], 1)
        T = np.array([[U[0, 0] - U[2, 0], U[1, 0] - U[2, 0]], [U[0, 1] - U[2, 1], U[1, 1] - U[2, 1]]])
        if abs(np.linalg.det(T)) < 1e-9: continue
        l12 = np.linalg.solve(T, (Pp - U[2]).T).T; bc = np.column_stack([l12, 1 - l12.sum(1)])
        ok = (bc > -1.0 / max(4.0, float(np.ptp(U, 0).max()))).all(1)
        X = xs.ravel()[ok]; Y = ys.ravel()[ok]
        A[Y, X, :3] = A[Y, X, :3] * (1 - amt) + SNOW[None] * amt * shade[Y, X, None]; snowed += 1
print("SNOW tris", snowed)
path = os.path.join(out, f"Bunk_{V}_atlas_512{'_test' if TEST else ''}.png"); img.pixels.foreach_set(A.ravel()); img.filepath_raw = path; img.file_format = 'PNG'; img.save()
tex.image = img
live = [body]; empties = [o for o in bpy.data.objects if o.type == 'EMPTY']
v, t = stats(live)
info = dict(version=V, from_="s1_v01", tris=t, snow_tris=snowed, classes={k: sorted(s) for k, s in (("canvas", CANVAS), ("blanket", BLANKET), ("mattress", MATTRESS))}, base_rgb=BASE)
print("INFO", json.dumps(info))
if not TEST:
    export_fbx(live + empties, os.path.join(out, f"Bunk_{V}.fbx"))
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(out, f"Bunk_{V}.blend"))
    json.dump(info, open(os.path.join(out, f"Bunk_{V}_numbers.json"), "w"), indent=1)
if not RENDER: sys.exit(0)
lo, hi = bbox(body); cz = Vector((0, 0, hi.z / 2))
pre = os.path.join(out, "turntable", f"Bunk_{V}{'_test' if TEST else ''}_tt")
turntable(live, pre, 2.4, cz, res=800, views=(("threeq", 215), ("foot", 0), ("side", 270), ("head", 160)), el=22, dist=1.9)
if not TEST:
    sc = bpy.context.scene; cam = sc.camera; cam.data.type = 'PERSP'; cam.data.lens = 35
    r = R(215); e = R(30); d = 8.0
    cam.location = (-d * math.sin(r) * math.cos(e), -d * math.cos(r) * math.cos(e), cz.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(out, "turntable", f"Bunk_{V}_8m.png"); bpy.ops.render.render(write_still=True)
