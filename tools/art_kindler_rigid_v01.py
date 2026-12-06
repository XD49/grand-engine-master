# Kindler rigid rig v01: Tripo segment GLB -> named rigid parts (no skinning), knee cuts, one texture atlas, run / leap / cling on one timeline.
# blender -b --python this -- <seg glb> <out blend> <atlas png prefix> <frame prefix> [atlas size=256]
# Model: long axis Y, head at -Y, up Z. +x rotation swings a hanging part toward the tail.
import bpy, bmesh, sys, math, numpy as np
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]; glb, blend, atl, out = a[0], a[1], a[2], a[3]; N = int(a[4]) if len(a) > 4 else 256
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=glb)
sc = bpy.context.scene; R = math.radians
P = {int(o.name.rsplit("_", 1)[1]): o for o in bpy.data.objects if o.type == 'MESH'}
for o in list(bpy.data.objects):
    if o.type == 'MESH':
        mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = mw
for o in list(bpy.data.objects):
    if o.type != 'MESH': bpy.data.objects.remove(o)
bpy.ops.object.select_all(action='SELECT'); bpy.context.view_layer.objects.active = P[0]
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)

# ---- one atlas: power-of-two tiles, biggest first, placed along a Z-order curve (packs with no gaps)
def pixels(im):
    w, h = im.size; p = np.empty(w * h * 4, dtype=np.float32); im.pixels.foreach_get(p); return p.reshape(h, w, 4)
def resize(p, n):
    h = p.shape[0]; f = max(1, h // n)
    if f > 1: p = p[:h - h % f, :h - h % f].reshape(h // f, f, h // f, f, 4).mean((1, 3))
    h = p.shape[0]
    if h == n: return p
    x = (np.arange(n) + 0.5) * h / n - 0.5; x0 = np.clip(np.floor(x).astype(int), 0, h - 1); x1 = np.clip(x0 + 1, 0, h - 1); fx = np.clip(x - x0, 0, 1)
    r = p[x0] * (1 - fx)[:, None, None] + p[x1] * fx[:, None, None]
    return r[:, x0] * (1 - fx)[None, :, None] + r[:, x1] * fx[None, :, None]
def morton(i):
    x = y = 0
    for b in range(12): x |= ((i >> (2 * b)) & 1) << b; y |= ((i >> (2 * b + 1)) & 1) << b
    return x, y
imgs = {}
for i, o in P.items():
    imgs[i] = [n.image for n in o.data.materials[0].node_tree.nodes if n.type == 'TEX_IMAGE'][0]
size = {i: max(8, min(N // 2, im.size[0] * N // 2048)) for i, im in imgs.items()}
A = np.zeros((N, N, 4), dtype=np.float32); cur = 0; slot = {}
for i in sorted(size, key=lambda k: -size[k]):
    s = size[i]; cur = -(-cur // (s * s)) * (s * s); mx, my = morton(cur // (s * s)); x, y = mx * s, my * s; cur += s * s
    assert x + s <= N and y + s <= N, "atlas full"
    slot[i] = (x, y, s); A[y:y + s, x:x + s] = resize(pixels(imgs[i]), s)
A[..., 3] = 1; print("ATLAS", N, "used %.0f%%" % (100 * cur / (N * N)))
img = bpy.data.images.new("Kindler_atlas_%d" % N, N, N, alpha=False); img.pixels.foreach_set(A.ravel()); img.filepath_raw = f"{atl}_{N}.png"; img.file_format = 'PNG'; img.save()
M = bpy.data.materials.new("Kindler_M_s0"); M.use_nodes = True
bs = M.node_tree.nodes["Principled BSDF"]; tx = M.node_tree.nodes.new("ShaderNodeTexImage"); tx.image = img; tx.interpolation = 'Closest'
M.node_tree.links.new(tx.outputs[0], bs.inputs["Base Color"]); bs.inputs["Roughness"].default_value = 0.85; bs.inputs["Metallic"].default_value = 0.0
for i, o in P.items():
    x, y, s = slot[i]; uv = o.data.uv_layers[0].data; c = np.empty(len(uv) * 2, dtype=np.float32); uv.foreach_get("uv", c); c = np.clip(c.reshape(-1, 2), 0, 1)
    uv.foreach_set("uv", ((np.array([x, y]) + 0.5 + c * (s - 1)) / N).astype(np.float32).ravel()); o.data.materials.clear(); o.data.materials.append(M)

# ---- parts
def join(dst, *srcs):
    bpy.ops.object.select_all(action='DESELECT')
    for s in srcs: P[s].select_set(True)
    P[dst].select_set(True); bpy.context.view_layer.objects.active = P[dst]; bpy.ops.object.join()
    for s in srcs: del P[s]
join(0, 19, 20, 21, 22, 24); join(15, 23); join(12, 9); join(10, 8)
# Tripo copied the picture's pose: the two rear legs differ. A machine is symmetric, so the right rear leg = the left one mirrored.
for src, dst in ((1, 3), (7, 11)):
    bpy.data.objects.remove(P[dst]); n = P[src].copy(); n.data = P[src].data.copy(); sc.collection.objects.link(n); P[dst] = n
    bm = bmesh.new(); bm.from_mesh(n.data)
    for v in bm.verts: v.co.x = -v.co.x
    bmesh.ops.reverse_faces(bm, faces=bm.faces[:]); bm.to_mesh(n.data); bm.free()
def setup(i, name, pivot, parent=None):
    o = P[i]; o.name = "Kindler_" + name; o.data.name = o.name
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    sc.cursor.location = pivot; bpy.ops.object.origin_set(type='ORIGIN_CURSOR'); o.rotation_mode = 'XYZ'
    if parent:
        mw = o.matrix_world.copy(); o.parent = parent; o.matrix_parent_inverse = parent.matrix_world.inverted(); o.matrix_world = mw
    return o
def cx(i):
    v = [P[i].matrix_world @ x.co for x in P[i].data.vertices]; return (min(p.x for p in v) + max(p.x for p in v)) / 2
def base(i):   # fin pivot: bottom centre
    v = [x.co for x in P[i].data.vertices]; return Vector((0, (min(p.y for p in v) + max(p.y for p in v)) / 2, min(p.z for p in v)))
O = {}
O["Body"] = setup(0, "Body", Vector((0, -0.13, 0.03)))
O["Head"] = setup(6, "Head", Vector((0, -0.335, 0.02)), O["Body"])
O["Rear"] = setup(2, "Rear", Vector((0, 0.065, 0.06)), O["Body"])
for k, i in enumerate((16, 14, 15, 13, 17)):
    O["Fin%d" % (k + 1)] = setup(i, "Fin%d" % (k + 1), base(i), O["Rear"] if i == 17 else O["Body"])
def cut(o, co, no, name):
    n = o.copy(); n.data = o.data.copy(); n.name = "Kindler_" + name; n.data.name = n.name
    for c in o.users_collection: c.objects.link(n)
    for ob, inner, outer in ((o, False, True), (n, True, False)):
        mi = ob.matrix_world.inverted(); bm = bmesh.new(); bm.from_mesh(ob.data)
        r = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=mi @ co, plane_no=(mi.to_3x3() @ no).normalized(), clear_inner=inner, clear_outer=outer)
        ed = [e for e in r["geom_cut"] if isinstance(e, bmesh.types.BMEdge)]
        if ed: bmesh.ops.holes_fill(bm, edges=ed)
        bm.to_mesh(ob.data); bm.free()
    bpy.ops.object.select_all(action='DESELECT'); n.select_set(True); bpy.context.view_layer.objects.active = n
    sc.cursor.location = co; bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    mw = n.matrix_world.copy(); n.parent = o; n.matrix_parent_inverse = o.matrix_world.inverted(); n.matrix_world = mw; n.rotation_mode = 'XYZ'
    return n
SH, KN, AN = Vector((0, -0.262, 0.025)), Vector((0, -0.19, -0.095)), Vector((0, -0.305, -0.19))
HIP, HOCK = Vector((0, 0.15, 0.04)), Vector((0, 0.271, -0.125))
kn_n = ((AN - KN).normalized() - (SH - KN).normalized()).normalized()
for s, th, ft, rth, rft in (("L", 4, 12, 1, 7), ("R", 5, 10, 3, 11)):
    x = cx(th); X = Vector((x, 0, 0))
    O["Thigh_F" + s] = setup(th, "Thigh_F" + s, SH + X, O["Body"])
    O["Shin_F" + s] = cut(O["Thigh_F" + s], KN + X, kn_n, "Shin_F" + s)
    O["Foot_F" + s] = setup(ft, "Foot_F" + s, AN + Vector((cx(ft), 0, 0)), O["Shin_F" + s])
    O["Thigh_R" + s] = setup(rth, "Thigh_R" + s, HIP + Vector((cx(rth), 0, 0)), O["Rear"])
    O["Shin_R" + s] = setup(rft, "Shin_R" + s, HOCK + Vector((cx(rft), 0, 0)), O["Thigh_R" + s])
bpy.context.view_layer.update()
tris = 0
for o in O.values(): o.data.calc_loop_triangles(); tris += len(o.data.loop_triangles)
print("PARTS", len(O), "TRIS", tris, sorted(O))

# ---- animation. p: part -> x rotation in degrees (fins: y rotation = fan sideways). Body also gets dz and dy.
B = O["Body"]; bz, by = B.location.z, B.location.y
FINS = ["Fin%d" % k for k in range(1, 6)]
def pose(fr, p, dz=0.0, dy=0.0, fan=0.0, rattle=0.0):
    for k, o in O.items():
        o.rotation_euler = (R(p.get(k, 0)), 0, 0)
    for j, k in enumerate(FINS):
        O[k].rotation_euler = (R(p.get(k, 0)), R(fan * (1 if j % 2 else -1) + rattle * (1 if (fr + j) % 2 else -1)), 0)
    B.location.z = bz + dz; B.location.y = by + dy
    for o in O.values(): o.keyframe_insert("rotation_euler", frame=fr)
    B.keyframe_insert("location", frame=fr)
def both(d):   # {"Thigh_F": 10} -> L and R
    return {k + s: v for k, v in d.items() for s in ("L", "R")}
def run(f0, n=12):
    for i in range(n + 1):
        t = i / n * 2 * math.pi; s, c = math.sin(t), math.cos(t)
        f, r = 38 * s, 34 * math.sin(t + 2.4)                     # front pair, then the rear pair: a bound
        p = both({"Thigh_F": f, "Shin_F": -30 * max(0, c) - 8, "Foot_F": -f * 0.5 + 10 * max(0, c),
                  "Thigh_R": r, "Shin_R": -r * 0.6 - 18 * max(0, math.cos(t + 2.4))})
        p.update({"Body": 5 * math.sin(t + 0.6), "Head": -6 * math.sin(t + 0.6), "Rear": 7 * math.sin(t + 2.0)})
        pose(f0 + i, p, dz=0.025 * abs(math.sin(t + 0.3)))
run(1)                                                            # 1-13 run
STAND = {}
CROUCH = dict(both({"Thigh_F": 28, "Shin_F": -50, "Foot_F": 22, "Thigh_R": -30, "Shin_R": 48}), Body=7, Head=-10, Rear=-6)
AIR = dict(both({"Thigh_F": -62, "Shin_F": 28, "Foot_F": 20, "Thigh_R": 58, "Shin_R": -20}), Body=-22, Head=14, Rear=8)
REACH = dict(both({"Thigh_F": -80, "Shin_F": 50, "Foot_F": -35, "Thigh_R": -25, "Shin_R": 30}), Body=-34, Head=22, Rear=-10)
CLING = dict(both({"Thigh_F": -48, "Shin_F": -62, "Foot_F": -30, "Thigh_R": -55, "Shin_R": 62}), Body=-48, Head=30, Rear=-14)
pose(18, STAND)
pose(22, CROUCH, dz=-0.045); pose(26, CROUCH, dz=-0.045)          # held crouch: the tell
pose(28, AIR, dz=0.16, dy=-0.10); pose(31, AIR, dz=0.30, dy=-0.25); pose(34, AIR, dz=0.26, dy=-0.40)   # iron stays stretched in the air
pose(37, REACH, dz=0.20, dy=-0.50)
pose(39, CLING, dz=0.16, dy=-0.55)                                # slam on
pose(44, CLING, dz=0.16, dy=-0.55)
for fr in range(46, 71):                                          # 46-70 cling: fins fan open in two clicks, then rattle while it burns
    k = 0 if fr < 48 else (0.5 if fr < 54 else 1.0)
    pose(fr, CLING, dz=0.16, dy=-0.55, fan=26 * k, rattle=(4 if fr >= 56 else 0))
for o in O.values():
    for fc in getattr(o.animation_data.action, "fcurves", []):
        for kp in fc.keyframe_points: kp.interpolation = 'LINEAR'
sc.frame_start, sc.frame_end = 1, 70; sc.render.fps = 24

# ---- scene for the check renders
sc.render.engine = 'BLENDER_EEVEE'; sc.render.resolution_x = sc.render.resolution_y = 420
sc.world = bpy.data.worlds.new("w"); sc.world.use_nodes = True; bg = sc.world.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.45, 0.45, 0.47, 1); bg.inputs[1].default_value = 1.2
sun = bpy.data.objects.new("s", bpy.data.lights.new("s", 'SUN')); sun.data.energy = 3; sun.rotation_euler = (R(50), 0, R(-140)); sc.collection.objects.link(sun)
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = 'ORTHO'; cam.data.ortho_scale = 1.55
ang = R(-118); d = 6; ctr = Vector((0, -0.22, 0.08)); cam.location = (ctr.x + d * math.sin(ang), ctr.y - d * math.cos(ang), ctr.z + 1.2)
cam.rotation_euler = (ctr - cam.location).to_track_quat('-Z', 'Y').to_euler()
bpy.ops.wm.save_as_mainfile(filepath=blend)
import os
for fr in (range(1, 71, 2) if os.environ.get('KIN_ALL') else (1, 4, 7, 10, 22, 28, 31, 37, 39, 50, 60)):
    sc.frame_set(fr); sc.render.filepath = f"{out}_{fr:03d}.png"; bpy.ops.render.render(write_still=True)
