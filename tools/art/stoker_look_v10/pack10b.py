# MOB-LOOK-7b v10b (Lead 12-15): Body B coat back filled where the A2b pack sat (render-time patch, source FBX untouched); pack in neutral dark steel.
# was MOB-LOOK-7b v10: small backpack for the 22 cm core, judged from the third-person follow camera (CAM-1 'moving' framing).
# Old = PackA.fbx (A2b pack, skinned). New = flat plate pack, core recessed, rigid on the Chest bone. Standing + both run twists.
# usage: blender -b --factory-startup --python pack10.py -- <rig_v10.blend> <outdir>
import bpy, bmesh, math, sys, json
from mathutils import Vector, Matrix, Euler
A = sys.argv[sys.argv.index("--") + 1:]; RIG, OUT = A[0], A[1]
R = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/BodyB/"
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
sc = bpy.context.scene
def emat(n, c, r=0.7, e=None, es=0.0):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r
    if e: b.inputs["Emission Color"].default_value = (*e, 1); b.inputs["Emission Strength"].default_value = es
    return m
bpy.ops.import_scene.fbx(filepath=R + "BodyB.fbx"); BB = list(bpy.context.selected_objects)
ARM = [o for o in BB if o.type == "ARMATURE"][0]; BODY = [o for o in BB if o.type == "MESH"][0]
# ---- fill the coat: the two big open loops on the back (outer coat + liner) get a patch that follows the liner, 1.2 cm proud
from mathutils.bvhtree import BVHTree
from mathutils.kdtree import KDTree
PATCH = []
def fill_back(o):
    me = o.data; bm = bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table()
    orig = list(bm.verts); bvh = BVHTree.FromBMesh(bm); kd = KDTree(len(orig))
    for v in orig: kd.insert(v.co, v.index)
    kd.balance(); dl = bm.verts.layers.deform.active
    WT = [dict(v[dl].items()) if dl is not None else {} for v in orig]; OIDX = {v: i for i, v in enumerate(orig)}
    seen, loops = set(), []
    for e in [e for e in bm.edges if e.is_boundary]:
        if e in seen: continue
        st, L = [e], []
        while st:
            x = st.pop()
            if x in seen: continue
            seen.add(x); L.append(x)
            for v in x.verts: st += [y for y in v.link_edges if y.is_boundary and y not in seen]
        if len(L) >= 50: loops.append(L)
    origf = set(bm.faces)
    for L in loops: bmesh.ops.holes_fill(bm, edges=L, sides=0)
    newf = lambda: [f for f in bm.faces if f not in origf]
    bmesh.ops.triangulate(bm, faces=newf(), quad_method="BEAUTY", ngon_method="BEAUTY")
    for _ in range(2):
        nfs = set(newf()); es = [e for f in nfs for e in f.edges if len(e.link_faces) == 2 and all(lf in nfs for lf in e.link_faces)]
        es = list(set(es))
        if not es: break
        bmesh.ops.subdivide_edges(bm, edges=es, cuts=1, use_grid_fill=False); bmesh.ops.triangulate(bm, faces=newf())
    nf = newf()
    nv = [v for v in bm.verts if v not in OIDX]
    for _ in range(60): bmesh.ops.smooth_vert(bm, verts=nv, factor=0.5, use_axis_x=True, use_axis_y=True, use_axis_z=True)
    moved = 0
    for v in nv:                                              # ride on the liner behind, 2.8 cm proud (level with the puffy coat)
        h = bvh.ray_cast(v.co + Vector((0, 0.3, 0)), Vector((0, -1, 0)), 0.6)
        if h[0] is not None and h[0].y > v.co.y - 0.06: v.co = h[0] + Vector((0, 0.028, 0)); moved += 1
        if dl is not None:
            _, idx, _ = kd.find(v.co); src = WT[idx]
            for g, wt in src.items(): v[dl][g] = wt
    # keep only the patch (Body B has shape keys: new verts must not go into its mesh) -> its own skinned object
    keepv = set(nv) | {v for f in nf for v in f.verts}
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if f not in set(nf)], context="FACES_ONLY")
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if v not in keepv], context="VERTS")
    pm = bpy.data.meshes.new("coat_patch"); bm.to_mesh(pm); bm.free()
    for p_ in pm.polygons: p_.use_smooth = True
    po = bpy.data.objects.new("coat_patch", pm); sc.collection.objects.link(po); po.matrix_world = o.matrix_world.copy()
    for g in o.vertex_groups: po.vertex_groups.new(name=g.name)
    pm.materials.append(COAT); po.parent = o.parent; po.matrix_parent_inverse = o.matrix_parent_inverse.copy()
    for md in o.modifiers:
        if md.type == "ARMATURE": nm = po.modifiers.new("arm", "ARMATURE"); nm.object = md.object
    PATCH.append(po)
    print("FILL loops", [len(L) for L in loops], "new faces", len(nf), "new verts", len(nv), "on liner", moved)
def coat_colour(o):
    for m in o.data.materials:
        for n in (m.node_tree.nodes if m and m.use_nodes else []):
            if n.type == "TEX_IMAGE" and n.image and n.image.size[0] > 0:
                px = list(n.image.pixels[:4 * 4096 * 4:4 * 37]) if False else None
                import array; a = array.array("f", [0.0]) * (len(n.image.pixels)); n.image.pixels.foreach_get(a)
                r = sum(a[0::16]) / len(a[0::16]); g = sum(a[1::16]) / len(a[1::16]); b = sum(a[2::16]) / len(a[2::16]); return (r, g, b)
    return (0.25, 0.27, 0.3)
COAT = emat("coat_patch", tuple(c * 0.72 for c in coat_colour(BODY)), 0.9); print("COAT", [round(c, 3) for c in COAT.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value[:3]])
fill_back(BODY)
bpy.ops.import_scene.fbx(filepath=R + "PackA.fbx"); PA = list(bpy.context.selected_objects)
OLD = [o for o in PA if o.type == "MESH"][0]
for o in PA:
    if o.type == "ARMATURE": arm2 = o
for md in OLD.modifiers:
    if md.type == "ARMATURE": md.object = ARM
OLD.parent = ARM; OLD.matrix_parent_inverse = ARM.matrix_world.inverted()
for o in PA:
    if o is not OLD: bpy.data.objects.remove(o)
# ---- new pack (metres, player faces -Y, back = +Y at about y 0.10)
steel = emat("pk_steel", (0.075, 0.078, 0.082), 0.45); steel.node_tree.nodes["Principled BSDF"].inputs["Metallic"].default_value = 0.6; dark = emat("pk_dark", (0.06, 0.06, 0.065), 0.8); strap = emat("pk_strap", (0.12, 0.115, 0.11), 0.9)
NEW = []
def box(n, size, loc, m, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot); o = bpy.context.object; o.name = n; o.scale = size
    bpy.ops.object.transform_apply(scale=True); o.data.materials.append(m); NEW.append(o); return o
def cyl(n, r, d, loc, m, v=16, rot=(math.pi / 2, 0, 0), fill="NGON"):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=d, location=loc, rotation=rot, end_fill_type=fill); o = bpy.context.object; o.name = n; o.data.materials.append(m); NEW.append(o); return o
ZC, W, H = 1.15, 0.28, 0.36                                     # plate centre height, width, height: top 1.33 (shoulders ~1.45), bottom 0.97
box("pk_plate", (W, 0.018, H), (0, 0.115, ZC), steel)
for sx in (-1, 1): box("pk_rail", (0.018, 0.03, H), (sx * (W / 2 - 0.009), 0.135, ZC), steel)
r_ = cyl("pk_ring", 0.128, 0.05, (0, 0.148, ZC), steel, 16, fill="NOTHING")   # housing ring round the core (open tube: the core sits sunk in it)
r_.modifiers.new("t", "SOLIDIFY").thickness = 0.008
cyl("pk_well", 0.124, 0.006, (0, 0.126, ZC), dark, 16)           # dark well floor behind the core
for sx in (-1, 1):                                               # straps: flat, tight on the coat, no buckles hanging
    box("pk_strap_up", (0.045, 0.012, 0.09), (sx * 0.085, 0.104, ZC + H / 2 + 0.035), strap, (math.radians(-8), 0, 0))   # short: runs into the coat
box("pk_belt", (0.30, 0.012, 0.045), (0, 0.104, ZC - H / 2 + 0.01), strap)
# the core: the stoker's own core_drum from the v10 rig, 22 cm, face outward (+Y), sunk in the well
with bpy.data.libraries.load(RIG, link=False) as (src, dst): dst.objects = ["core_drum"]
core = dst.objects[0]; sc.collection.objects.link(core); core.parent = None; core.constraints.clear()
core.animation_data_clear(); core.rotation_mode = "XYZ"
dims = core.dimensions.copy(); print("CORE dims", [round(v, 3) for v in dims])
core.matrix_world = Matrix.Translation((0, 0.15, ZC)) @ Euler((0, 0, math.pi)).to_matrix().to_4x4()
bpy.context.view_layer.update()
cb = [core.matrix_world @ Vector(c) for c in core.bound_box]; cc = sum(cb, Vector()) / 8
core.location += Vector((0, 0, ZC)) - Vector((0, 0, cc.z)) + Vector((-cc.x, 0, 0))
bpy.context.view_layer.update(); cb = [core.matrix_world @ Vector(c) for c in core.bound_box]
core.location.y += (0.17 - max(v.y for v in cb)); NEW.append(core)                 # outer face 7 cm off the back plate
# v10b: the filled coat back is 2.8 cm proud of the liner; seat the pack on it (shape unchanged, whole pack moved back)
bpy.context.view_layer.update(); dg_ = bpy.context.evaluated_depsgraph_get(); BACKY = []
for po in PATCH + [BODY]:
    pe = po.evaluated_get(dg_); mi_ = po.matrix_world.inverted()
    for x_ in (-0.12, 0.0, 0.12):
        for z_ in (1.0, 1.15, 1.3):
            ok, loc, nr, _ = pe.ray_cast(mi_ @ Vector((x_, 1.0, z_)), (mi_.to_3x3() @ Vector((0, -1, 0))).normalized())
            if ok: BACKY.append((po.matrix_world @ loc).y)
DY = max(0.0, max(BACKY) + 0.003 - (0.115 - 0.009)); print("PACK seat: coat back max y", round(max(BACKY), 3), "pack moved back", round(DY, 3))
for o in NEW: o.location.y += DY
bpy.context.view_layer.update()
for o in NEW:                                                                      # rigid on the Chest bone
    mw = o.matrix_world.copy(); o.parent = ARM; o.parent_type = "BONE"; o.parent_bone = "Chest"; bpy.context.view_layer.update()
    o.matrix_world = mw
bpy.context.view_layer.update()
def bbox(objs):
    dg = bpy.context.evaluated_depsgraph_get(); P = []
    for o in objs:
        me = o.evaluated_get(dg).to_mesh(); P += [o.matrix_world @ v.co for v in me.vertices]; o.evaluated_get(dg).to_mesh_clear()
    return [round(min(p[i] for p in P), 3) for i in range(3)], [round(max(p[i] for p in P), 3) for i in range(3)]
INFO = {"new_bbox": bbox(NEW), "old_bbox": bbox([OLD]), "body_bbox": bbox([BODY])}
print("INFO", INFO)
# ---- scene: snow ground, grey sky, sun; CAM-1 'moving' framing
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (0.62, 0.65, 0.7, 1)
bpy.ops.mesh.primitive_plane_add(size=60); g = bpy.context.object; g.data.materials.append(emat("snow", (0.8, 0.82, 0.86), 0.9))
sd = bpy.data.lights.new("sun", "SUN"); sd.energy = 2.5; su = bpy.data.objects.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(55), 0, math.radians(200))
cd = bpy.data.cameras.new("cam"); cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
cd.sensor_fit = "VERTICAL"; cd.angle = math.radians(70)
cam.location = (-0.45, 2.27, 1.95); cam.rotation_euler = (math.radians(90 - 11), 0, math.radians(180))
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x, sc.render.resolution_y = 1280, 720; sc.eevee.taa_render_samples = 32
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.file_format = "PNG"
# ---- run twist: extreme counter-rotation of the chest in a run (assumed +-24 deg at the shoulders: 8 each on Spine, Chest, UpperChest, plus 6 deg roll)
def twist(sign):
    bpy.context.view_layer.objects.active = ARM; bpy.ops.object.mode_set(mode="POSE")
    for pb in ARM.pose.bones: pb.rotation_mode = "QUATERNION"; pb.rotation_quaternion = (1, 0, 0, 0)
    bpy.context.view_layer.update()
    for bn in ("Spine", "Chest", "UpperChest"):
        pb = ARM.pose.bones[bn]; hd = pb.head.copy()
        Rw = (Matrix.Rotation(math.radians(8 * sign), 4, "Z") @ Matrix.Rotation(math.radians(2 * sign), 4, "Y"))
        pb.matrix = Matrix.Translation(hd) @ Rw @ Matrix.Translation(-hd) @ pb.matrix; bpy.context.view_layer.update()
    bpy.ops.object.mode_set(mode="OBJECT")
def show(which):
    OLD.hide_render = which != "old"
    for o in NEW: o.hide_render = which != "new"
mk = emat("mask", (0, 0, 0), 1, (1, 1, 1), 1.0); blk = emat("blk", (0, 0, 0), 1)
VIEW = A[2] if len(A) > 2 else ""
if VIEW == "side":                                                  # optional near-profile back view: pack depth shown, coat back seen edge-on
    tgt = Vector((0.0, 0.05, 1.12)); cam.location = (1.75, 0.75, 1.3); cd.angle = math.radians(32)
    cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
    for pose, sgn in (("stand", 0), ("twistL", 1)):
        twist(sgn); show("new"); sc.render.filepath = f"{OUT}/pack_side_{pose}.png"; bpy.ops.render.render(write_still=True)
    print("DONE side"); raise SystemExit
POSES = (("stand", 0), ("twistL", 1), ("twistR", -1))
for pose, sgn in POSES:                                            # beauty renders
    twist(sgn)
    for which in ("old", "new"): show(which); sc.render.filepath = f"{OUT}/pack_{which}_{pose}.png"; bpy.ops.render.render(write_still=True)
for o in [o for o in sc.objects if o.type == "MESH"]:              # mask renders: pack white, everything else black (materials replaced for good)
    o.data.materials.clear(); o.data.materials.append(mk if (o is OLD or o in NEW) else blk)
    for p_ in o.data.polygons: p_.material_index = 0
w.node_tree.nodes["Background"].inputs[0].default_value = (0, 0, 0, 1); sc.view_settings.view_transform = "Standard"; sc.eevee.taa_render_samples = 8
for pose, sgn in POSES:
    twist(sgn)
    for which in ("old", "new"): show(which); sc.render.filepath = f"{OUT}/mask_{which}_{pose}.png"; bpy.ops.render.render(write_still=True)
print("DONE")
json.dump(INFO, open(f"{OUT}/pack_info.json", "w"), indent=1)
