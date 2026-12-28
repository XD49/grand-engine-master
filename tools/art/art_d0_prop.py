# D0 for a NEW prop with no old rig (ART-2, 9 Dec): keep Tripo mesh + UVs + texture, no re-bake, no recolour.
#   import -> join -> optional face cut (snow disc etc.) -> stand on z=0, centre XY -> scale to height -> pad islands
#   -> one multiply lift -> box downsize -> root empty + node empties -> FBX + PNG + json + 2 m / 10 m renders.
# Usage: blender -b --python tools/art/art_d0_prop.py -- src=<model.glb|fbx> out=<dir> name=DeadTreeA h=3.0
#        [size=256] [lift=1.25] [rotz=0] [cutz=0.05 cutr=0.6] (delete faces with every vert z<cutz*H and radius>cutr*H... see below)
#        [nodes=TREE_Chop@0,0,0.4;TREE_Fall@0,0.3,0] [render=1] [dist=4] [far=10]
import bpy, os, sys, json, math
import numpy as np
from mathutils import Vector, Matrix

KV = dict(x.split("=", 1) for x in sys.argv[sys.argv.index("--") + 1:] if "=" in x)
OUT = os.path.abspath(KV["out"]); os.makedirs(os.path.join(OUT, "turntable"), exist_ok=True)
NAME = KV["name"]; SIZE = int(KV.get("size", 256)); LIFT = float(KV.get("lift", 1.25)); H = float(KV["h"])
sc = bpy.context.scene
for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)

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
    P = P.copy(); cv = cov.copy(); n = 0
    while not cv.all() and n < passes:
        acc = np.zeros_like(P); cnt = np.zeros(cov.shape, np.float32)
        for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (-1, -1), (1, -1), (-1, 1)):
            acc += np.roll(np.roll(P * cv[..., None], dy, 0), dx, 1); cnt += np.roll(np.roll(cv, dy, 0), dx, 1)
        g = ~cv & (cnt > 0); P[g] = acc[g] / cnt[g, None]; cv |= g; n += 1
    P[~cv] = np.median(P[cov], axis=0); return P
def boxd(P, n):
    k = P.shape[0] // n; return P.reshape(n, k, n, k, -1).mean(axis=(1, 3)) if k > 1 else P

# ---- 1. import + join
src = os.path.abspath(KV["src"])
(bpy.ops.import_scene.gltf if src.lower().endswith(".glb") else bpy.ops.import_scene.fbx)(filepath=src)
ms = [o for o in bpy.data.objects if o.type == 'MESH']
bpy.ops.object.select_all(action='DESELECT')
for o in ms: o.select_set(True)
bpy.context.view_layer.objects.active = ms[0]
if len(ms) > 1: bpy.ops.object.join()
body = bpy.context.view_layer.objects.active
for o in [o for o in bpy.data.objects if o is not body]: bpy.data.objects.remove(o, do_unlink=True)
body.parent = None
me = body.data; me.transform(body.matrix_world); body.matrix_world = Matrix.Identity(4)
if KV.get("rotz"): me.transform(Matrix.Rotation(math.radians(float(KV["rotz"])), 4, 'Z'))
V = np.array([v.co[:] for v in me.vertices]); z0, z1 = V[:, 2].min(), V[:, 2].max(); s = H / (z1 - z0)
# optional cut: drop faces whose verts are ALL below cutz (fraction of height) and ALL outside cutr (fraction of height) from the XY centre of the top half
if KV.get("cutz"):
    import bmesh
    top = V[V[:, 2] > (z0 + z1) / 2]; cx, cy = top[:, 0].mean(), top[:, 1].mean()
    bm = bmesh.new(); bm.from_mesh(me); cz_ = z0 + float(KV["cutz"]) * (z1 - z0); cr = float(KV.get("cutr", 0)) * (z1 - z0)
    def _c(f): c = f.calc_center_median(); return c.z < cz_ and math.hypot(c.x - cx, c.y - cy) > cr   # face centre test
    if KV.get("cutwhite"):                                # snow test instead of radius: low face whose texels are bright (snow disc)
        _im = [n.image for m in me.materials if m and m.use_nodes for n in m.node_tree.nodes if n.type == 'TEX_IMAGE' and n.image][0]
        _P = px(_im)[..., :3]; _N = _P.shape[0]; _uv = bm.loops.layers.uv.active; _thr = float(KV["cutwhite"])
        def _c(f):
            if f.calc_center_median().z >= cz_: return False
            b = [ _P[min(int(l[_uv].uv[1] * _N) % _N, _N - 1), min(int(l[_uv].uv[0] * _N) % _N, _N - 1)].mean() for l in f.loops]
            return sum(b) / len(b) > _thr
    kill = [f for f in bm.faces if _c(f)]
    bmesh.ops.delete(bm, geom=kill, context='FACES'); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
    if KV.get("largest", "1") == "1":                     # drop loose leftovers (log slivers) smaller than 5% of the biggest piece
        seen = set(); isl = []
        for f0 in bm.faces:
            if f0.index in seen: continue
            st = [f0]; cur = []; seen.add(f0.index)
            while st:
                f = st.pop(); cur.append(f)
                for e in f.edges:
                    for g in e.link_faces:
                        if g.index not in seen: seen.add(g.index); st.append(g)
            isl.append(cur)
        big = max(len(i) for i in isl); small = [f for i in isl if len(i) < 0.05 * big for f in i]
        bmesh.ops.delete(bm, geom=small, context='FACES'); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
        print("ISLANDS", len(isl), "dropped faces", len(small))
    bm.to_mesh(me); bm.free(); print("CUT faces", len(kill))
    V = np.array([v.co[:] for v in me.vertices]); z0, z1 = V[:, 2].min(), V[:, 2].max(); s = H / (z1 - z0)
low = V[V[:, 2] < z0 + 0.15 * (z1 - z0)]; cx, cy = low[:, 0].mean(), low[:, 1].mean()   # pivot = centre of the foot
if KV.get("pivot") == "bbox": cx, cy = (V[:, 0].min() + V[:, 0].max()) / 2, (V[:, 1].min() + V[:, 1].max()) / 2   # buildings on a tile grid: footprint box centre
me.transform(Matrix.Scale(s, 4) @ Matrix.Translation((-cx, -cy, -z0)))
me.update(); me.calc_loop_triangles(); body.name = NAME + "_Body"; me.name = NAME + "_Body"

# ---- 2. texture: pad, lift, downsize
mat = me.materials[0]
for m in list(me.materials)[1:]: pass
simg = [n.image for m in me.materials if m and m.use_nodes for n in m.node_tree.nodes if n.type == 'TEX_IMAGE' and n.image][0]
S = px(simg)[..., :3]; N0 = S.shape[0]; suv = me.uv_layers.active.data
cov = raster([[suv[l].uv[:] for l in t.loops] for t in me.loop_triangles], N0)
lin = pad((S ** 2.2) * LIFT, cov); A = boxd(lin, SIZE) if SIZE < N0 else lin
atlas = save_img(np.clip(A, 0, 1) ** (1 / 2.2), f"{NAME}_d0_atlas_{SIZE}")
nm = bpy.data.materials.new(NAME + "_Mat"); nm.use_nodes = True; bs = nm.node_tree.nodes["Principled BSDF"]
tx = nm.node_tree.nodes.new("ShaderNodeTexImage"); tx.image = atlas; tx.interpolation = 'Linear'; nm.node_tree.links.new(tx.outputs[0], bs.inputs["Base Color"])
bs.inputs["Roughness"].default_value = 0.82; bs.inputs["Metallic"].default_value = 0.0; bs.inputs["Specular IOR Level"].default_value = 0.3
me.materials.clear(); me.materials.append(nm)

# ---- 3. root + nodes, export
root = bpy.data.objects.new(NAME, None); sc.collection.objects.link(root); body.parent = root
for spec in [x for x in KV.get("nodes", "").split(";") if x]:
    n_, p_ = spec.split("@"); e = bpy.data.objects.new(n_, None); sc.collection.objects.link(e); e.location = [float(c) for c in p_.split(",")]; e.parent = root
# optional hand cuts in final metres: del=x0,x1,y0,y1,z0,z1|...  (faces whose centre is inside go)
def _inbox(c, b): return b[0] <= c.x <= b[1] and b[2] <= c.y <= b[3] and b[4] <= c.z <= b[5]
for spec in [x for x in KV.get("del", "").split("|") if x]:
    b = [float(v) for v in spec.split(",")]; import bmesh
    bm = bmesh.new(); bm.from_mesh(me); k = [f for f in bm.faces if _inbox(f.calc_center_median(), b)]
    bmesh.ops.delete(bm, geom=k, context='FACES'); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
    bm.to_mesh(me); bm.free(); print("DEL faces", len(k))
# optional rigid parts: parts=NAME@x0,x1,y0,y1,z0,z1@px,py,pz|...  (faces inside move to their own object, origin at the pivot)
for spec in [x for x in KV.get("parts", "").split("|") if x]:
    pn, bb, pv = spec.split("@"); b = [float(v) for v in bb.split(",")]; pv = Vector([float(v) for v in pv.split(",")])
    for o in bpy.data.objects: o.select_set(False)
    bpy.context.view_layer.objects.active = body; body.select_set(True)
    sc.tool_settings.mesh_select_mode = (False, False, True)
    for v in me.vertices: v.select = False
    for e in me.edges: e.select = False
    for f in me.polygons: f.select = _inbox(f.center, b)
    n_sel = sum(f.select for f in me.polygons)
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.separate(type='SELECTED'); bpy.ops.object.mode_set(mode='OBJECT')
    po = [o for o in bpy.context.selected_objects if o is not body][0]; po.name = pn; po.data.name = pn
    po.data.transform(Matrix.Translation(-pv)); po.matrix_world = Matrix.Identity(4); po.parent = root; po.location = pv
    print("PART", pn, n_sel)
me.update(); me.calc_loop_triangles()
objs = [root] + list(root.children)
bpy.ops.object.select_all(action='DESELECT')
for o in objs: o.select_set(True)
fbx = os.path.join(OUT, f"{NAME}_d0_{SIZE}.fbx")
bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                         mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False, path_mode='STRIP')
open(os.path.join(OUT, "VERSION.txt"), "w").write(f"d0_{SIZE}")
A3 = sum(t.area for t in me.loop_triangles)
A2 = sum(abs((suv[t.loops[1]].uv[0] - suv[t.loops[0]].uv[0]) * (suv[t.loops[2]].uv[1] - suv[t.loops[0]].uv[1]) - (suv[t.loops[2]].uv[0] - suv[t.loops[0]].uv[0]) * (suv[t.loops[1]].uv[1] - suv[t.loops[0]].uv[1])) / 2 for t in me.loop_triangles)
Vf = np.array([v.co[:] for v in me.vertices])
info = dict(name=NAME, fbx=os.path.basename(fbx), objects=sorted(o.name for o in objs), tris=sum(len(o.data.polygons) and (o.data.calc_loop_triangles() or len(o.data.loop_triangles)) for o in objs if o.type == 'MESH'),
            size_m=[round(float(x), 2) for x in np.ptp(Vf, 0)], atlas=atlas.name + ".png", lift=LIFT, source_tex=N0,
            uv_covered_texels=round(float(cov.mean()), 3), surface_m2=round(A3, 2),
            texels_per_m={n: round(n * math.sqrt(A2 / max(A3, 1e-6)), 1) for n in (128, 256, 512)}, filter="Bilinear",
            pivot="foot centre, z=0", axes="Blender Z-up; export forward -Z up Y (Raider4 settings)", source=os.path.relpath(src))
json.dump(info, open(os.path.join(OUT, f"{NAME}_d0_export.json"), "w"), indent=1); print("D0EXPORT", json.dumps(info))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, f"{NAME}_d0_{SIZE}.blend"), copy=True)
if KV.get("render", "1") == "0": sys.exit(0)

# ---- 4. renders (same grey rig as art_d0.py), Eevee
sc.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
sc.view_settings.view_transform = 'Standard'; sc.render.film_transparent = False
w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.42, 0.43, 0.45, 1); bg.inputs[1].default_value = 0.9
def sun(nm_, e, rot):
    L = bpy.data.objects.new(nm_, bpy.data.lights.new(nm_, 'SUN')); L.data.energy = e; L.rotation_euler = rot; sc.collection.objects.link(L); return L
sun("TT_Sun", 3.2, (math.radians(50), 0, math.radians(35))); sun("TT_Fill", 1.1, (math.radians(65), 0, math.radians(-140)))
bpy.ops.mesh.primitive_plane_add(size=80); gp = bpy.context.active_object; gm = bpy.data.materials.new("Ground"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.55, 0.56, 0.58, 1); gp.data.materials.append(gm)
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 35
cz = Vector((0, 0, H * 0.48))
def shot(nm_, d, ang=205, el=14, res=640):
    r, e = math.radians(ang), math.radians(el); sc.render.resolution_x = sc.render.resolution_y = res
    cam.location = (cz.x - d * math.sin(r) * math.cos(e), cz.y - d * math.cos(r) * math.cos(e), cz.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = os.path.join(OUT, "turntable", f"{NAME}_d0_{nm_}.png"); bpy.ops.render.render(write_still=True)
shot("2m", float(KV.get("dist", 2.6))); shot("2m_b", float(KV.get("dist", 2.6)), ang=25); shot("10m", float(KV.get("far", 10)))
print("RENDERS done")
