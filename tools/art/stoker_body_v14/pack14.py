# MOB-BODY-2 (v14 copy of pack13; only CUT is used now, Lead picked it): the first heater = the salvaged upper body of the v14 stoker carried on the back, rough (scrap board, rope, Body B's straps).
#  FULL: the whole upper body as it comes off at the waist (chest tube + grille door + basket + head; arms torn off, shoulder bosses left as stubs),
#        grille facing back/out, on the Chest bone.
#  CUT:  salvage cut down: chest cavity + basket only, head, shoulders, neck, waist ball and the back half of the tube torn off,
#        on the Spine bone at the same spot as old option C (centre 1.07 m), for a direct compare.
# Measures: out from the coat, width, top vs the shoulder joint, how far it rises above the shoulders. Renders game camera + side + back 3/4.
# Saves pack_option_<OPT>.blend in the same form as PACK-3 (pack meshes bone-parented, camera "cam") so tools/art/pack_v11/pack4.py can run it.
# usage: blender -b BodyB_v03.blend --python pack13.py -- <v13 rig.blend> <outdir> <FULL|CUT>
import bpy, bmesh, math, sys, json, os, random
from mathutils import Vector, Matrix, Euler
A_ = sys.argv[sys.argv.index("--") + 1:]; RIG, OUT, OPT = A_[0], A_[1], A_[2]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; OB = bpy.data.objects; random.seed(5)
def upd(): bpy.context.view_layer.update()
ARM = OB["Armature"]; BODY = OB["Body_B"]; STR = OB["Straps_B"]
if "Pack_A2b" in OB: bpy.data.objects.remove(OB["Pack_A2b"])
if ARM.animation_data: ARM.animation_data.action = None
for pb in ARM.pose.bones: pb.rotation_mode = "QUATERNION"; pb.rotation_quaternion = (1, 0, 0, 0); pb.location = (0, 0, 0)
upd()
def emat(n, c, r=0.7, metal=0.0):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r; b.inputs["Metallic"].default_value = metal; return m
def pts(objs):
    dg = bpy.context.evaluated_depsgraph_get(); P = []
    for o in objs:
        e = o.evaluated_get(dg); me = e.to_mesh(); P += [o.matrix_world @ v.co for v in me.vertices]; e.to_mesh_clear()
    return P
def back_y(x_, z_):
    dg = bpy.context.evaluated_depsgraph_get(); best = None
    for o in (BODY, STR):
        e = o.evaluated_get(dg); mi = o.matrix_world.inverted()
        ok, loc, nr, _ = e.ray_cast(mi @ Vector((x_, 1.5, z_)), (mi.to_3x3() @ Vector((0, -1, 0))).normalized())
        if ok:
            y = (o.matrix_world @ loc).y; best = y if best is None else max(best, y)
    return best
# HIGH (director 12-15 "stick on the upper body like a real backpack"): same cut-down salvage, between the shoulder blades on UpperChest, top 1 cm under the shoulder joint
CFG = {"FULL": dict(bone="Chest", ZB=0.93), "CUT": dict(bone="Spine", ZC=1.07), "HIGH": dict(bone="UpperChest", ZC=1.365 - 0.1875), "HIGHC": dict(bone="Chest", ZC=1.365 - 0.1875)}[OPT]
# ---------------------------------------------------------------- bring the salvage in from the v13 rig (rest pose as saved)
NAMES = ["chest", "grille_door", "basket", "embers", "fuel"] + (["head"] if OPT == "FULL" else [])
with bpy.data.libraries.load(RIG, link=False) as (src, dst): dst.objects = NAMES + ["root", "torso"]
ALL = {o.name.split(".")[0]: o for o in dst.objects}
for o in ALL.values(): sc.collection.objects.link(o)
sc.frame_set(1); upd()                                                   # evaluate the rig chain at rest (frame 1)
MW = {n: o.matrix_world.copy() for n, o in ALL.items()}
SAL = {n: ALL[n] for n in NAMES}
for n, o in SAL.items(): o.animation_data_clear(); o.parent = None; o.rotation_mode = "XYZ"; o.matrix_world = MW[n]
for n in ("torso", "root"): bpy.data.objects.remove(ALL[n], do_unlink=True)
upd()
for n in ("embers", "fuel"): SAL[n].parent = SAL["basket"]; SAL[n].matrix_parent_inverse = SAL["basket"].matrix_world.inverted()
for n in ("grille_door", "basket") + (("head",) if OPT == "FULL" else ()): SAL[n].parent = SAL["chest"]; SAL[n].matrix_parent_inverse = SAL["chest"].matrix_world.inverted()
upd()
CH = SAL["chest"]
# torn-off stubs: drop the parts the salvage lost (faces by rest-pose world position of the robot)
def cull(o, keep, cut_y=None):
    me = o.data; bm = bmesh.new(); bm.from_mesh(me); M = o.matrix_world
    if cut_y is not None:                                                # tear the tube across at robot y = cut_y (open torn edge, no cap)
        Mi = M.inverted(); co = Mi @ Vector((0, cut_y, 0)); no = (Mi.to_3x3().transposed().inverted() @ Vector((0, 1, 0))).normalized()
        bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=co, plane_no=no, clear_outer=True)
    dead = [f for f in bm.faces if not keep([M @ v.co for v in f.verts])]
    bmesh.ops.delete(bm, geom=dead, context="FACES"); bm.to_mesh(me); bm.free()
if OPT == "FULL":
    cull(CH, lambda P: all(p.z > 0.555 for p in P) and all(abs(p.x) < 0.172 for p in P))            # waist ball + funnel bottom torn; boss ends torn
else:
    YC = 0.0   # CUT and HIGH                                                                                             # back half of the tube torn off
    cull(CH, lambda P: all(0.57 < p.z < 0.842 for p in P) and all(abs(p.x) < 0.15 for p in P), cut_y=YC)
    for n in ("basket",):                                                                               # basket shortened to the cut (children follow)
        o = SAL[n]; o.matrix_world = Matrix.Translation(Vector((0, -0.042, 0))) @ Matrix.Translation(MW["basket"].translation) @ Matrix.Diagonal((1, 0.5, 1, 1)) @ Matrix.Translation(-MW["basket"].translation) @ o.matrix_world
upd()
# ---------------------------------------------------------------- turn: grille faces out (+Y in Body B space), then place on the back
PARTS = [o for o in SAL.values()]
TURN = Matrix.Rotation(math.pi, 4, "Z")
for o in PARTS:
    if o.parent is None: o.matrix_world = TURN @ o.matrix_world
upd()
P = pts(PARTS); lo = Vector([min(p[i] for p in P) for i in range(3)]); hi = Vector([max(p[i] for p in P) for i in range(3)])
dz = (CFG["ZB"] - lo.z) if OPT == "FULL" else (CFG["ZC"] - (lo.z + hi.z) / 2)
CH.matrix_world = Matrix.Translation(Vector((-(lo.x + hi.x) / 2, 0, dz))) @ CH.matrix_world; upd()
for o in PARTS:
    if o is not CH and o.parent is None: o.matrix_world = Matrix.Translation(Vector((-(lo.x + hi.x) / 2, 0, dz))) @ o.matrix_world
upd()
# scrap board between the salvage and the coat, rope lashings to the cheek plates, all bone-parented with it
steel = emat("pk_scrap", (0.07, 0.066, 0.062), 0.65, 0.5); rope = emat("pk_rope", (0.16, 0.13, 0.09), 0.95); strap = emat("pk_strap", (0.12, 0.115, 0.11), 0.9)
P = pts(PARTS); lo = Vector([min(p[i] for p in P) for i in range(3)]); hi = Vector([max(p[i] for p in P) for i in range(3)])
zc = (lo.z + hi.z) / 2 if OPT in ("CUT", "HIGH", "HIGHC") else lo.z + 0.27
BH = 0.36 if OPT in ("CUT", "HIGH", "HIGHC") else 0.40
def newbox(n, size, loc, m, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot); o = bpy.context.object; o.name = n; o.scale = size
    bpy.ops.object.transform_apply(scale=True); o.data.materials.append(m); return o
def ropeseg(n, a, b, r=0.007):
    a, b = Vector(a), Vector(b); d = b - a
    bpy.ops.mesh.primitive_cylinder_add(vertices=6, radius=r, depth=d.length, location=(a + b) / 2); o = bpy.context.object; o.name = n
    o.rotation_mode = "QUATERNION"; o.rotation_quaternion = Vector((0, 0, 1)).rotation_difference(d); o.data.materials.append(rope); return o
EXTRA = []
board = newbox("pk_board", (0.30, 0.016, BH), (0.006, lo.y - 0.008, zc), steel, rot=(0, math.radians(3), 0)); EXTRA.append(board)
for sx in (-1, 1):
    for dzr in (-0.09, 0.09):
        EXTRA.append(ropeseg("pk_rope", (sx * 0.15, lo.y - 0.004, zc + dzr * 1.4), (sx * 0.135, lo.y + 0.1, zc + dzr)))
    EXTRA.append(ropeseg("pk_rope", (sx * 0.145, lo.y - 0.006, zc - 0.14), (sx * 0.145, lo.y - 0.006, zc + 0.14), 0.008))
EXTRA.append(newbox("pk_belt", (0.30, 0.012, 0.045), (0, lo.y - 0.02, zc - BH / 2 + 0.03), strap))
NEW = PARTS + EXTRA
# push against the coat (rays at the board's area), then bone-parent
xs = (-0.12, -0.06, 0.0, 0.06, 0.12); zs = [zc + f * BH / 2 * 0.85 for f in (-1, -0.5, 0, 0.5, 1)]
BY = [y for y in (back_y(x_, z_) for x_ in xs for z_ in zs) if y is not None]
upd(); P = pts(NEW); DY = max(BY) + 0.003 - min(p.y for p in P)
for o in NEW:
    if o.parent is None: o.matrix_world = Matrix.Translation(Vector((0, DY, 0))) @ o.matrix_world
upd()
for o in NEW:
    if o.parent is None:
        mw = o.matrix_world.copy(); o.parent = ARM; o.parent_type = "BONE"; o.parent_bone = CFG["bone"]; upd(); o.matrix_world = mw
upd()
# ---------------------------------------------------------------- numbers (standing)
P0 = pts(NEW); ymax = max(p.y for p in P0); coat_c = back_y(0.0, zc)
sh = max((ARM.matrix_world @ ARM.pose.bones[b].head).z for b in ("Left_UpperArm", "Right_UpperArm"))
neck = (ARM.matrix_world @ ARM.pose.bones["Neck"].head).z; headb = (ARM.matrix_world @ ARM.pose.bones["Head"].head).z
top = max(p.z for p in P0)
INFO = {"option": OPT, "bone": CFG["bone"], "out_from_coat_cm": round((ymax - coat_c) * 100, 1),
        "width_cm": round((max(p.x for p in P0) - min(p.x for p in P0)) * 100, 1), "height_cm": round((top - min(p.z for p in P0)) * 100, 1),
        "top_m": round(top, 3), "bottom_m": round(min(p.z for p in P0), 3), "top_above_shoulder_joint_cm": round((top - sh) * 100, 1),
        "top_above_head_bone_cm": round((top - headb) * 100, 1), "shoulder_joint_m": round(sh, 3), "neck_m": round(neck, 3),
        "salvage_tris": sum(len(p.vertices) - 2 for o in PARTS for p in o.data.polygons)}
print("INFO", json.dumps(INFO)); json.dump(INFO, open(f"{OUT}/info_{OPT}.json", "w"), indent=1)
# ---------------------------------------------------------------- scene + shots
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (0.62, 0.65, 0.7, 1)
bpy.ops.mesh.primitive_plane_add(size=60); bpy.context.object.data.materials.append(emat("snow", (0.8, 0.82, 0.86), 0.9))
sd = bpy.data.lights.new("sun", "SUN"); sd.energy = 2.5; su = OB.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(55), 0, math.radians(200))
cd = bpy.data.cameras.new("cam"); cam = OB.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32; sc.view_settings.view_transform = "AgX"
sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 92
def game():
    cd.sensor_fit = "VERTICAL"; cd.lens_unit = "FOV"; cd.angle = math.radians(70)
    cam.location = (-0.45, 2.27, 1.95); cam.rotation_euler = (math.radians(90 - 11), 0, math.radians(180)); sc.render.resolution_x, sc.render.resolution_y = 1280, 720
game(); sc.render.filepath = f"{OUT}/{OPT}_game.jpg"; bpy.ops.render.render(write_still=True); print("SHOT game")
cd.sensor_fit = "AUTO"; cd.lens_unit = "MILLIMETERS"; cd.lens = 50; sc.render.resolution_x, sc.render.resolution_y = 1000, 1000
for n, loc, tgt in (("side", (2.6, 0.12, 1.1), (0, 0.05, 1.05)), ("back34", (1.2, 1.9, 1.55), (0, 0.15, 1.12))):
    cam.location = loc; cam.rotation_euler = (Vector(tgt) - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = f"{OUT}/{OPT}_{n}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", n)
bpy.ops.wm.save_as_mainfile(filepath=f"{OUT}/pack_option_{OPT}.blend", compress=True); print("DONE")
