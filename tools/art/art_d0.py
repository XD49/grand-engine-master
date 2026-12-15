# D0 workflow (Lead call 2026-12-09): keep Tripo's own mesh, UVs and texture. No re-bake, no recolour.
#   generate (Tripo, smart low-poly on) -> align onto the existing v01b rig -> pad islands -> one multiply lift -> box downsize -> export.
#   Our separate parts that used the old atlas get their own small texture (crop of the old atlas, UVs remapped).
# Usage: blender -b <ref v01b .blend> --python tools/art/art_d0.py -- src=<tripo model.fbx> body=<body object> out=<dir>
#        [name=Hopper] [size=512] [lift=1.25] [parts=HOP_Fill,HOP_LevelMark] [partsize=128] [render=1] [dist=2.6] [far=10]
# Output: <name>_d0_<size>.fbx, <name>_d0_atlas_<size>.png, <name>_d0_parts_<partsize>.png, <name>_d0_export.json, VERSION.txt, turntable/*.png
import bpy, bmesh, os, sys, json, math
import numpy as np
from mathutils import Vector, Matrix
from mathutils.kdtree import KDTree

KV = dict(x.split("=", 1) for x in sys.argv[sys.argv.index("--") + 1:] if "=" in x)
OUT = os.path.abspath(KV["out"]); os.makedirs(os.path.join(OUT, "turntable"), exist_ok=True)
SIZE = int(KV.get("size", 512)); LIFT = float(KV.get("lift", 1.25)); PSZ = int(KV.get("partsize", 128))
body = bpy.data.objects[KV["body"]]; NAME = KV.get("name", (body.parent or body).name)
sc = bpy.context.scene

def px(im):
    w, h = im.size; a = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(a); return a.reshape(h, w, 4)
def save_img(P, name):
    h, w = P.shape[:2]; im = bpy.data.images.new(name, w, h, alpha=False); q = np.ones((h, w, 4), np.float32); q[..., :3] = np.clip(P[..., :3], 0, 1)
    im.pixels.foreach_set(q.ravel()); im.filepath_raw = os.path.join(OUT, name + ".png"); im.file_format = 'PNG'; im.save(); return im
def raster(tris_uv, N, grow=0.05):
    cov = np.zeros((N, N), bool)
    for P_ in tris_uv:
        P_ = np.asarray(P_) * N; x0, y0 = np.floor(P_.min(0)).astype(int); x1, y1 = np.ceil(P_.max(0)).astype(int)
        x0, y0 = max(x0, 0), max(y0, 0); x1, y1 = min(x1, N - 1), min(y1, N - 1)
        if x1 < x0 or y1 < y0: continue
        yy, xx = np.mgrid[y0:y1 + 1, x0:x1 + 1] + 0.5; (ax, ay), (bx, by), (cx, cy) = P_
        den = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
        if abs(den) < 1e-12: continue
        w1 = ((by - cy) * (xx - cx) + (cx - bx) * (yy - cy)) / den; w2 = ((cy - ay) * (xx - cx) + (ax - cx) * (yy - cy)) / den
        cov[y0:y1 + 1, x0:x1 + 1] |= (w1 >= -grow) & (w2 >= -grow) & (1 - w1 - w2 >= -grow)
    return cov
def pad(P, cov, passes=64):
    P = P.copy(); cv = cov.copy(); N = cov.shape[0]; n = 0
    while not cv.all() and n < passes:
        acc = np.zeros_like(P); cnt = np.zeros(cov.shape, np.float32)
        for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (-1, -1), (1, -1), (-1, 1)):
            acc += np.roll(np.roll(P * cv[..., None], dy, 0), dx, 1); cnt += np.roll(np.roll(cv, dy, 0), dx, 1)
        g = ~cv & (cnt > 0); P[g] = acc[g] / cnt[g, None]; cv |= g; n += 1
    P[~cv] = np.median(P[cov], axis=0); return P
def boxd(P, n):
    k = P.shape[0] // n; return P.reshape(n, k, n, k, -1).mean(axis=(1, 3)) if k > 1 else P

# ---- 1. import the original Tripo model and fit it onto the v01b body (rot k*90 about Z, scale by height, bbox centre)
before = set(bpy.data.objects)
src = os.path.abspath(KV["src"])
(bpy.ops.import_scene.gltf if src.lower().endswith(".glb") else bpy.ops.import_scene.fbx)(filepath=src)
new = [o for o in bpy.data.objects if o not in before]; SRC = [o for o in new if o.type == 'MESH'][0]
SV = np.array([SRC.matrix_world @ v.co for v in SRC.data.vertices]); BV = np.array([body.matrix_world @ v.co for v in body.data.vertices])
kd = KDTree(len(BV))
for i, q in enumerate(BV): kd.insert(q, i)
kd.balance(); best = None
import itertools
ROTS = []
for perm in itertools.permutations(range(3)):                              # all 24 axis-aligned rotations
    for sg in itertools.product((1, -1), repeat=3):
        M_ = np.zeros((3, 3))
        for i_, j_ in enumerate(perm): M_[i_, j_] = sg[i_]
        if np.linalg.det(M_) > 0: ROTS.append(M_)
for k, Rm in enumerate(ROTS):
    S_ = SV @ Rm.T; S_ = S_ * (np.linalg.norm(np.ptp(BV, 0)) / np.linalg.norm(np.ptp(S_, 0))); S_ += (BV.min(0) + BV.max(0)) / 2 - (S_.min(0) + S_.max(0)) / 2
    d_ = float(np.mean([kd.find(q)[2] for q in S_[::3]]))
    if best is None or d_ < best[0]: best = (d_, k, S_)
print("FIT rot#", best[1], "mean dist m", round(best[0], 4))
simg = [n.image for m in SRC.data.materials if m and m.use_nodes for n in m.node_tree.nodes if n.type == 'TEX_IMAGE' and n.image][0]
inv = body.matrix_world.inverted(); me = SRC.data.copy(); me.name = body.data.name + "_d0"
for v, q in zip(me.vertices, best[2]): v.co = inv @ Vector(q)
me.update(); me.calc_loop_triangles()
old_me = body.data; old_mat = old_me.materials[0]
old_img = [n for n in old_mat.node_tree.nodes if n.type == 'TEX_IMAGE' and n.image][0].image
OLD = px(old_img)

# ---- 2. our separate parts that used the old atlas: own small texture (crop of their UV box), UVs remapped
PARTS = [bpy.data.objects[n] for n in KV.get("parts", "").split(",") if n]
PT = None
if PARTS:
    PT = np.zeros((PSZ, PSZ, 4), np.float32); PT[..., 3] = 1; cols = math.ceil(math.sqrt(len(PARTS))); cell = PSZ // cols
    pm = bpy.data.materials.new(f"{NAME}_Parts"); pm.use_nodes = True; pbs = pm.node_tree.nodes["Principled BSDF"]
    ptx = pm.node_tree.nodes.new("ShaderNodeTexImage"); ptx.interpolation = 'Linear'; pm.node_tree.links.new(ptx.outputs[0], pbs.inputs["Base Color"])
    pbs.inputs["Roughness"].default_value = 0.82; pbs.inputs["Metallic"].default_value = 0.0; pbs.inputs["Specular IOR Level"].default_value = 0.3
    NO = OLD.shape[0]
    for i, o in enumerate(PARTS):
        uvd = o.data.uv_layers.active.data; U = np.array([d.uv[:] for d in uvd]); lo, hi = U.min(0), U.max(0); hi = np.maximum(hi, lo + 1e-3)
        x0, y0 = (lo * NO).astype(int); x1, y1 = np.ceil(hi * NO).astype(int); crop = OLD[y0:max(y1, y0 + 1), x0:max(x1, x0 + 1)]
        ky = np.linspace(0, crop.shape[0] - 1, cell).astype(int); kx = np.linspace(0, crop.shape[1] - 1, cell).astype(int)
        cx, cy = (i % cols) * cell, (i // cols) * cell; PT[cy:cy + cell, cx:cx + cell] = crop[ky][:, kx]
        for d in uvd:
            u, v = (np.array(d.uv[:]) - lo) / (hi - lo); d.uv = ((cx + 1 + u * (cell - 2)) / PSZ, (cy + 1 + v * (cell - 2)) / PSZ)
        o.data.materials.clear(); o.data.materials.append(pm)
    pim = save_img(PT, f"{NAME}_d0_parts_{PSZ}"); ptx.image = pim

# ---- 3. body texture: pad islands at full size, one multiply lift (linear), box downsize
S = px(simg)[..., :3]; N0 = S.shape[0]; suv = me.uv_layers.active.data
cov = raster([[suv[l].uv[:] for l in t.loops] for t in me.loop_triangles], N0)
lin = pad((S ** 2.2) * LIFT, cov); A = boxd(lin, SIZE) if SIZE < N0 else lin
atlas = save_img(np.clip(A, 0, 1) ** (1 / 2.2), f"{NAME}_d0_atlas_{SIZE}")
for nt in [n for n in old_mat.node_tree.nodes if n.type == 'TEX_IMAGE']: nt.image = atlas; nt.interpolation = 'Linear'
bs = old_mat.node_tree.nodes.get("Principled BSDF")
if bs: bs.inputs["Roughness"].default_value = 0.82; bs.inputs["Metallic"].default_value = 0.0; bs.inputs["Specular IOR Level"].default_value = 0.3
me.materials.clear(); me.materials.append(old_mat); body.data = me
for o in new: bpy.data.objects.remove(o, do_unlink=True)
me.calc_loop_triangles(); A3 = sum(t.area for t in me.loop_triangles) * (body.matrix_world.to_scale().x ** 2)
A2 = sum(abs((suv[t.loops[1]].uv[0] - suv[t.loops[0]].uv[0]) * (suv[t.loops[2]].uv[1] - suv[t.loops[0]].uv[1]) - (suv[t.loops[2]].uv[0] - suv[t.loops[0]].uv[0]) * (suv[t.loops[1]].uv[1] - suv[t.loops[0]].uv[1])) / 2 for t in me.loop_triangles)

# ---- 4. export: the whole hierarchy under the root, same object names as v01b
root = body
while root.parent: root = root.parent
def under(o):
    while o.parent:
        if o.parent is root: return True
        o = o.parent
    return False
objs = [root] + [o for o in bpy.data.objects if under(o)]
bpy.ops.object.select_all(action='DESELECT')
for o in objs: o.hide_set(False); o.select_set(True)
fbx = os.path.join(OUT, f"{NAME}_d0_{SIZE}.fbx")
bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                         mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False, path_mode='STRIP')
open(os.path.join(OUT, "VERSION.txt"), "w").write(f"d0_{SIZE}")
tris = sum(len(o.data.loop_triangles) for o in objs if o.type == 'MESH' and (o.data.calc_loop_triangles() or True))
info = dict(name=NAME, fbx=os.path.basename(fbx), objects=sorted(o.name for o in objs), tris=tris, body_tris=len(me.loop_triangles),
            atlas=f"{NAME}_d0_atlas_{SIZE}.png", parts=(f"{NAME}_d0_parts_{PSZ}.png" if PARTS else None), lift=LIFT, fit_rot=int(best[1]),
            fit_mean_m=round(best[0], 4), uv_cover=round(A2, 3), uv_covered_texels=round(float(cov.mean()), 3), surface_m2=round(A3, 2),
            texels_per_m={n: round(n * math.sqrt(A2 / max(A3, 1e-6)), 1) for n in (128, 256, 512, 1024)}, filter="Bilinear",
            materials=sorted({m.name for o in objs if o.type == 'MESH' for m in o.data.materials if m}), source=os.path.relpath(src))
json.dump(info, open(os.path.join(OUT, f"{NAME}_d0_export.json"), "w"), indent=1); print("D0EXPORT", json.dumps(info))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, f"{NAME}_d0_{SIZE}.blend"), copy=True)
if KV.get("render", "1") == "0": sys.exit(0)

# ---- 5. renders: same grey rig as the turntables, Eevee, bilinear
sc.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
sc.view_settings.view_transform = 'Standard'; sc.render.film_transparent = False
w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.42, 0.43, 0.45, 1); bg.inputs[1].default_value = 0.9
for o in [o for o in bpy.data.objects if o.type in ('LIGHT', 'CAMERA')]: bpy.data.objects.remove(o, do_unlink=True)
def sun(nm, e, rot):
    L = bpy.data.objects.new(nm, bpy.data.lights.new(nm, 'SUN')); L.data.energy = e; L.rotation_euler = rot; sc.collection.objects.link(L); return L
sun("TT_Sun", 3.2, (math.radians(50), 0, math.radians(35))); sun("TT_Fill", 1.1, (math.radians(65), 0, math.radians(-140)))
bpy.ops.mesh.primitive_plane_add(size=80); gp = bpy.context.active_object; gm = bpy.data.materials.new("Ground"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.55, 0.56, 0.58, 1); gp.data.materials.append(gm)
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 35
ms = [o for o in objs if o.type == 'MESH']; zs = [(o.matrix_world @ v.co).z for o in ms for v in o.data.vertices]
cz = Vector((0, 0, (max(zs)) * 0.48)); gp.location.z = min(zs)
def shot(nm, d, ang=205, el=14, res=640):
    r, e = math.radians(ang), math.radians(el); sc.render.resolution_x = sc.render.resolution_y = res
    cam.location = (cz.x - d * math.sin(r) * math.cos(e), cz.y - d * math.cos(r) * math.cos(e), cz.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(OUT, "turntable", f"{NAME}_d0_{nm}.png"); bpy.ops.render.render(write_still=True)
shot("2m", float(KV.get("dist", 2.6))); shot("10m", float(KV.get("far", 10)))
print("RENDERS done")
