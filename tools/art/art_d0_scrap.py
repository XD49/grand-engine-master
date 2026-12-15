# D0 for the scrap pile (a kit, not one Tripo model): keep our hand-built plates/gears/pipes (Scrap_atlas_256, bilinear now),
# swap the decimated + 16-colour anvil and stump/vice for the ORIGINAL Tripo meshes with their own textures
# (pad islands, lift, box downsize to 256 each, packed side by side in one 512x256 "Scrap_Tripo" texture). Same placement as s1_v02.
# blender -b ArtSource/Buildings/ScrapPile/s1_v02/ScrapPile_s1_v02.blend --python tools/art/art_d0_scrap.py -- <anvil fbx> <stumpvice fbx> <out> [lift=1.25] [n=256]
import bpy, bmesh, sys, os, math, json
import numpy as np
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector, Matrix, Euler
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


a = sys.argv[sys.argv.index("--") + 1:]; F_ANV, F_STV, OUT = os.path.abspath(a[0]), os.path.abspath(a[1]), os.path.abspath(a[2])
KV = dict(x.split("=", 1) for x in a[3:]); LIFT = float(KV.get("lift", 1.25)); NT = int(KV.get("n", 256)); R = math.radians
os.makedirs(os.path.join(OUT, "turntable"), exist_ok=True)
pile = bpy.data.objects["SCR_Pile"]; root = bpy.data.objects["Scrap"]; NAT = 256
# 1. cut the old anvil + stump out of the pile (their faces sit in the atlas slots anvil (0,0,128) and stump (128,0,128) = v < 0.5)
bm = bmesh.new(); bm.from_mesh(pile.data); uvl = bm.loops.layers.uv.active
kill = [f for f in bm.faces if all(l[uvl].uv.y < 128 / NAT for l in f.loops)]
bmesh.ops.delete(bm, geom=kill, context='FACES'); bm.to_mesh(pile.data); bm.free(); print("cut faces", len(kill))
for o in [o for o in bpy.data.objects if o.name.startswith("KIT_")]: bpy.data.objects.remove(o, do_unlink=True)
for m in pile.data.materials:
    for n in m.node_tree.nodes:
        if n.type == 'TEX_IMAGE': n.interpolation = 'Linear'
# 2. originals, same normalisation + placement as art_scrappile_v02 (load_tripo + place)
def bbox(o):
    v = [o.matrix_world @ x.co for x in o.data.vertices]; return Vector([min(p[i] for p in v) for i in range(3)]), Vector([max(p[i] for p in v) for i in range(3)])
def load(path, target, how, loc, rotz):
    before = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=path); new = [o for o in bpy.data.objects if o not in before]
    o = [x for x in new if x.type == 'MESH'][0]
    for x in new:
        if x is not o: bpy.data.objects.remove(x)
    mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = mw
    bpy.ops.object.select_all(action='DESELECT'); bpy.context.view_layer.objects.active = o; o.select_set(True)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    img = [n.image for n in o.data.materials[0].node_tree.nodes if n.type == 'TEX_IMAGE'][0]
    lo, hi = bbox(o); ext = hi - lo; k = target / (max(ext.x, ext.y) if how == 'long' else ext.z)
    M_ = Matrix.Scale(k, 4) @ Matrix.Translation(-Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z)))
    if ext.y > ext.x and how == 'long': M_ = Matrix.Rotation(R(90), 4, 'Z') @ M_
    o.matrix_world = Matrix.Translation(loc) @ Euler((0, 0, rotz), 'XYZ').to_matrix().to_4x4() @ M_
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    keep = next((u for u in o.data.uv_layers if u.active_render), o.data.uv_layers.active)
    for u in [u for u in o.data.uv_layers if u.name != keep.name]: o.data.uv_layers.remove(u)
    o.data.uv_layers[0].name = "UVMap"; o.data.calc_loop_triangles(); return o, img
anv, ai = load(F_ANV, 0.55, 'long', (0.38, 0.88, 0.0), R(-20))
stv, si = load(F_STV, 0.55, 'tall', (-0.38, 0.80, 0.0), R(200))
# 3. texture: per model pad + lift + downsize to NT, packed [anvil | stump] in 2NT x NT; UVs squeezed into their half
T = np.zeros((NT, 2 * NT, 3), np.float32); tinfo = {}
for k, (o, im) in enumerate(((anv, ai), (stv, si))):
    S = px(im)[..., :3]; N0 = S.shape[0]; uv = o.data.uv_layers[0].data
    cov = raster([[uv[l].uv[:] for l in t.loops] for t in o.data.loop_triangles], N0)
    T[:, k * NT:(k + 1) * NT] = boxd(pad((S ** 2.2) * LIFT, cov), NT); tinfo[o.name] = dict(src_px=N0, tris=len(o.data.loop_triangles), covered=round(float(cov.mean()), 3))
    for d in uv: u, v = d.uv; d.uv = ((k + min(max(u, 0), 1)) / 2, min(max(v, 0), 1))
timg = save_img(np.clip(T, 0, 1) ** (1 / 2.2), f"ScrapPile_d0_tripo_{2 * NT}x{NT}")
TM = bpy.data.materials.new(f"Scrap_Tripo_M_{2 * NT}"); TM.use_nodes = True; b_ = TM.node_tree.nodes["Principled BSDF"]
tx = TM.node_tree.nodes.new("ShaderNodeTexImage"); tx.image = timg; tx.interpolation = 'Linear'; TM.node_tree.links.new(tx.outputs[0], b_.inputs["Base Color"])
b_.inputs["Roughness"].default_value = 0.82; b_.inputs["Metallic"].default_value = 0.0; b_.inputs["Specular IOR Level"].default_value = 0.3
for o in (anv, stv): o.data.materials.clear(); o.data.materials.append(TM)
# 4. join into SCR_Pile (two materials), export
bpy.ops.object.select_all(action='DESELECT')
for o in (pile, anv, stv): o.select_set(True)
bpy.context.view_layer.objects.active = pile; bpy.ops.object.join()
pile.data.calc_loop_triangles()
objs = [root] + [o for o in bpy.data.objects if o.parent is root]
bpy.ops.object.select_all(action='DESELECT')
for o in objs: o.select_set(True)
fbx = os.path.join(OUT, f"ScrapPile_d0_{NT}.fbx")
bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                         mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False, path_mode='STRIP')
open(os.path.join(OUT, "VERSION.txt"), "w").write(f"d0_{NT}")
info = dict(name="ScrapPile", fbx=os.path.basename(fbx), objects=sorted(o.name for o in objs), tris=len(pile.data.loop_triangles), cut_old_faces=len(kill),
            tripo=tinfo, textures={"Scrap_M_256": "ScrapPile_s1_v02_atlas_256.png (our parts, unchanged)", TM.name: timg.name + ".png"}, lift=LIFT, filter="Bilinear")
json.dump(info, open(os.path.join(OUT, "ScrapPile_d0_export.json"), "w"), indent=1); print("D0EXPORT", json.dumps(info))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, f"ScrapPile_d0_{NT}.blend"), copy=True)
