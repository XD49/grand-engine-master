# Siphon rigid rig v03: the sack becomes its own swaying part, and the 11 Tripo textures are packed into ONE atlas (no bake: tiles + UV remap).
# blender -b <rigid_v02 blend> --python this -- <out blend> <atlas png prefix> <frame prefix> [atlas size, default 256]
import bpy, bmesh, sys, math, numpy as np
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]; blend, atl, out = a[0], a[1], a[2]; N = int(a[3]) if len(a) > 3 else 256
O = {o.name.replace("Siphon_", ""): o for o in bpy.data.objects if o.type == 'MESH'}
sc = bpy.context.scene; sc.frame_set(1); R = math.radians
B = O["Body_Sack"]

# ---- 1. sack: everything behind the spine plane (sack + its straps), pivot at the top so the lantern post does not slide
def cut(o, co_w, no_w, name, pivot):
    n = o.copy(); n.data = o.data.copy(); n.name = "Siphon_" + name; n.animation_data_clear()
    for c in o.users_collection: c.objects.link(n)
    for ob, inner, outer in ((o, False, True), (n, True, False)):
        mi = ob.matrix_world.inverted()
        bm = bmesh.new(); bm.from_mesh(ob.data)
        r = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=mi @ co_w,
                                   plane_no=(mi.to_3x3() @ no_w).normalized(), clear_inner=inner, clear_outer=outer)
        ed = [e for e in r["geom_cut"] if isinstance(e, bmesh.types.BMEdge)]
        if ed: bmesh.ops.holes_fill(bm, edges=ed)
        bm.to_mesh(ob.data); bm.free()
    bpy.ops.object.select_all(action='DESELECT'); n.select_set(True); bpy.context.view_layer.objects.active = n
    sc.cursor.location = pivot; bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    mw = n.matrix_world.copy(); n.parent = o; n.matrix_parent_inverse = o.matrix_world.inverted(); n.matrix_world = mw
    n.rotation_mode = 'XYZ'; n.rotation_euler = (0, 0, 0)
    return n
mw = B.matrix_world
S = cut(B, mw @ Vector((-0.045, 0, 0)) if False else Vector((-0.045, 0, B.matrix_world.translation.z)), Vector((-1, 0, 0)), "Sack", Vector((-0.10, 0.0, 0.30)))
B.name = "Siphon_Body"; O["Sack"] = S
print("PART body", len(B.data.polygons), "sack", len(S.data.polygons))
def key(fr, deg): S.rotation_euler = (0, R(deg), 0); S.keyframe_insert("rotation_euler", frame=fr)
for i in range(25):   # walk: the load lags the step
    t = i / 24 * 2 * math.pi; key(1 + i, 3.0 * math.sin(2 * t - 1.2)); key(76 + i, 4.5 * math.sin(2 * t - 1.2) + 2)
for fr, d in ((30, 0), (36, 5), (40, -2), (46, 6), (50, -2), (56, -7), (62, 2), (66, -1), (70, 0)): key(fr, d)
for fc in getattr(S.animation_data.action, "fcurves", []):
    for kp in fc.keyframe_points: kp.interpolation = 'LINEAR'

# ---- 2. one atlas. Layout for size N (unit u = N/4): body 3u x 3u top-left; 6 limb tiles u x u; one u tile split in 4 for the small parts.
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
u = N // 4
slot = {0: (0, u, 3 * u)}                                   # material index -> (x, y, size), y from the bottom
limbs = [1, 3, 2, 4, 7, 5]                                  # arm L/R, leg L/R, claw L/R
cells = [(3 * u, 3 * u), (3 * u, 2 * u), (3 * u, u), (3 * u, 0), (0, 0), (u, 0)]
for m, (x, y) in zip(limbs, cells): slot[m] = (x, y, u)
for m, (x, y) in zip([6, 9, 8, 10], [(2 * u, 0), (2 * u + u // 2, 0), (2 * u, u // 2), (2 * u + u // 2, u // 2)]): slot[m] = (x, y, u // 2)
A = np.zeros((N, N, 4), dtype=np.float32); A[..., 3] = 1
mats = {}
for o in O.values():
    for m in o.data.materials: mats[int(m.name.rsplit("_", 1)[1])] = m
for i, m in mats.items():
    im = [n.image for n in m.node_tree.nodes if n.type == 'TEX_IMAGE'][0]
    x, y, s = slot[i]; A[y:y + s, x:x + s] = resize(pixels(im), s)
A[..., 3] = 1
img = bpy.data.images.new("Siphon_atlas_%d" % N, N, N, alpha=False); img.pixels.foreach_set(A.ravel()); img.filepath_raw = f"{atl}_{N}.png"; img.file_format = 'PNG'; img.save()
M = bpy.data.materials.new("Siphon_M_s0"); M.use_nodes = True
bs = M.node_tree.nodes["Principled BSDF"]; tx = M.node_tree.nodes.new("ShaderNodeTexImage"); tx.image = img; tx.interpolation = 'Closest'
M.node_tree.links.new(tx.outputs[0], bs.inputs["Base Color"]); bs.inputs["Roughness"].default_value = 0.9; bs.inputs["Metallic"].default_value = 0.0
for o in O.values():
    i = int(o.data.materials[0].name.rsplit("_", 1)[1]); x, y, s = slot[i]
    uv = o.data.uv_layers[0].data; c = np.empty(len(uv) * 2, dtype=np.float32); uv.foreach_get("uv", c); c = np.clip(c.reshape(-1, 2), 0, 1)
    c = (np.array([x, y]) + 0.5 + c * (s - 1)) / N           # half-texel inset so tiles do not bleed
    uv.foreach_set("uv", c.astype(np.float32).ravel()); o.data.materials.clear(); o.data.materials.append(M)
for im in list(bpy.data.images):
    if im.name.startswith("tripo_image"): bpy.data.images.remove(im)
for m in list(bpy.data.materials):
    if m.users == 0: bpy.data.materials.remove(m)
print("TRIS", sum(len(p.vertices) - 2 for o in bpy.data.objects if o.type == 'MESH' for p in o.data.polygons), "PARTS", len(O), "ATLAS", N)
bpy.ops.wm.save_as_mainfile(filepath=blend)
sc.render.resolution_x = sc.render.resolution_y = 420
for fr in (1, 7, 13, 19, 36, 46, 60, 76, 82, 88, 94):
    sc.frame_set(fr); sc.render.filepath = f"{out}_{fr:03d}.png"; bpy.ops.render.render(write_still=True)
