# PACK-3 options mock-up (robot rig untouched; the core is copied from the v12b rig into this scene only).
#  A: as PACK-2: plate pack, full v12b core standing on the plate, Chest bone, centre 1.15 m.
#  B: full core sunk in a tray (tray walls hide the basket), Spine bone (lower spine), centre 1.07 m (bottom 0.92, above the seat).
#  C: shallow core mock-up: the same drum squashed front-to-back to ~11 cm (basket inside the shell), thin tray rim, Spine bone, centre 1.07 m.
# Twist = the PACK-2 posed run (8 deg on Spine, Chest, UpperChest each = 24 deg at the shoulders, 10 deg lean). Side view in a stride (thigh back 25 / forward 45).
# usage: blender -b BodyB_v03.blend --python pack3.py -- <v12b rig.blend> <outdir> <A|B|C>
import bpy, math, sys, json, os
from mathutils import Vector, Matrix, Euler
A_ = sys.argv[sys.argv.index("--") + 1:]; RIG, OUT, OPT = A_[0], A_[1], A_[2]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; OB = bpy.data.objects
def upd(): bpy.context.view_layer.update()
ARM = OB["Armature"]; BODY = OB["Body_B"]; STR = OB["Straps_B"]
bpy.data.objects.remove(OB["Pack_A2b"])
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
CFG = {"A": dict(ZC=1.15, H=0.36, bone="Chest", tray=False, squash=1.0),
       "B": dict(ZC=1.07, H=0.30, bone="Spine", tray=True, squash=1.0),
       "C": dict(ZC=1.07, H=0.30, bone="Spine", tray=True, squash=0.48)}[OPT]
ZC, H, W, T = CFG["ZC"], CFG["H"], 0.28, 0.018
steel = emat("pk_steel", (0.075, 0.078, 0.082), 0.45, 0.6); dark = emat("pk_dark", (0.06, 0.06, 0.065), 0.8); strap = emat("pk_strap", (0.12, 0.115, 0.11), 0.9)
NEW = []
def box(n, size, loc, m):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc); o = bpy.context.object; o.name = n; o.scale = size
    bpy.ops.object.transform_apply(scale=True); o.data.materials.append(m); NEW.append(o); return o
def cyl(n, r, d, loc, m, v=16, fill="NGON"):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=d, location=loc, rotation=(math.pi / 2, 0, 0), end_fill_type=fill); o = bpy.context.object; o.name = n; o.data.materials.append(m); NEW.append(o); return o
# ---- core (copied from the v12b rig), grille out (+Y)
with bpy.data.libraries.load(RIG, link=False) as (src, dst): dst.objects = ["core_drum", "core_embers", "core_fuel"]
core, emb, fu = dst.objects
for o in (core, emb, fu): sc.collection.objects.link(o); o.animation_data_clear()
emb.parent = core; fu.parent = core
for o in list(core.children):
    if o not in (emb, fu): o.parent = None
core.parent = None; core.rotation_mode = "XYZ"
core.matrix_world = Euler((0, 0, math.pi)).to_matrix().to_4x4() @ Matrix.Diagonal((1, CFG["squash"], 1, 1)); upd()
CP = [core, emb, fu]; P = pts(CP)
cmin = Vector([min(p[i] for p in P) for i in range(3)]); cmax = Vector([max(p[i] for p in P) for i in range(3)]); DEP = cmax.y - cmin.y
print("CORE size cm", [round((cmax[i] - cmin[i]) * 100, 1) for i in range(3)])
# ---- pack, built with the plate centre at y = 0
box("pk_plate", (W, T, H), (0, 0, ZC), steel)
if CFG["tray"]:
    TD = DEP * (0.62 if OPT == "B" else 0.45)                          # tray depth: B hides the basket, C a low rim
    for sx in (-1, 1): box("pk_wall", (0.016, TD, H), (sx * (W / 2 - 0.008), T / 2 + TD / 2, ZC), steel)
    for sz in (-1, 1): box("pk_wall", (W, TD, 0.016), (0, T / 2 + TD / 2, ZC + sz * (H / 2 - 0.008)), steel)
    cyl("pk_well", 0.124, 0.006, (0, T / 2 + 0.003, ZC), dark, 16)
else:
    for sx in (-1, 1): box("pk_rail", (0.018, 0.03, H), (sx * (W / 2 - 0.009), 0.02, ZC), steel)
    r_ = cyl("pk_ring", 0.128, 0.05, (0, 0.033, ZC), steel, 16, "NOTHING"); r_.modifiers.new("t", "SOLIDIFY").thickness = 0.008
    cyl("pk_well", 0.124, 0.006, (0, 0.011, ZC), dark, 16)
box("pk_belt", (0.30, 0.012, 0.045), (0, -0.011, ZC - H / 2 + 0.01), strap)
core.location += Vector((-(cmin.x + cmax.x) / 2, T / 2 + 0.006 - cmin.y, ZC - (cmin.z + cmax.z) / 2)); upd()
NEW += [core]
xs = (-0.12, -0.06, 0.0, 0.06, 0.12); zs = [ZC + f * H / 2 * 0.85 for f in (-1, -0.5, 0, 0.5, 1)]
BY = [y for y in (back_y(x_, z_) for x_ in xs for z_ in zs) if y is not None]
DY = max(BY) + 0.003 + T / 2
for o in NEW: o.location.y += DY
upd()
for o in NEW:
    mw = o.matrix_world.copy(); o.parent = ARM; o.parent_type = "BONE"; o.parent_bone = CFG["bone"]; upd(); o.matrix_world = mw
upd()
PACK = NEW + [emb, fu]
# ---- poses
def reset():
    for pb in ARM.pose.bones: pb.rotation_quaternion = (1, 0, 0, 0)
    upd()
def rot_bone(bn, Rw):
    pb = ARM.pose.bones[bn]; hd = (ARM.matrix_world @ pb.head).copy(); Mi = ARM.matrix_world.inverted()
    Mw = ARM.matrix_world @ pb.matrix; Mw = Matrix.Translation(hd) @ Rw @ Matrix.Translation(-hd) @ Mw; pb.matrix = Mi @ Mw; upd()
def run(sign, lean=10):
    reset()
    for bn, ld in (("Spine", lean), ("Chest", 0), ("UpperChest", 0)):
        rot_bone(bn, Matrix.Rotation(math.radians(-ld), 4, "X") @ Matrix.Rotation(math.radians(8 * sign), 4, "Z") @ Matrix.Rotation(math.radians(2 * sign), 4, "Y"))
def stride():
    reset(); rot_bone("Left_UpperLeg", Matrix.Rotation(math.radians(25), 4, "X")); rot_bone("Right_UpperLeg", Matrix.Rotation(math.radians(-45), 4, "X"))
    rot_bone("Spine", Matrix.Rotation(math.radians(-10), 4, "X"))
# ---- numbers
reset(); P0 = pts(PACK); coat_c = back_y(0.0, ZC)
out_c = max(p.y for p in P0) - coat_c
run(1); P1 = pts(PACK); run(-1); P2 = pts(PACK)
trav = max(max(abs(a.x - b.x), abs(a.x - c.x)) for a, b, c in zip(P0, P1, P2))
tip = max(range(len(P0)), key=lambda i: P0[i].y); trav_tip = max(abs(P1[tip].x - P0[tip].x), abs(P2[tip].x - P0[tip].x))
sh = max((ARM.matrix_world @ ARM.pose.bones[b].head).z for b in ("Left_UpperArm", "Right_UpperArm")); reset()
INFO = {"option": OPT, "bone": CFG["bone"], "core_depth_cm": round(DEP * 100, 1), "out_from_coat_cm": round(out_c * 100, 1),
        "edge_travel_sideways_cm": round(trav * 100, 1), "outer_face_travel_sideways_cm": round(trav_tip * 100, 1),
        "top_m": round(max(p.z for p in P0), 3), "bottom_m": round(min(p.z for p in P0), 3), "top_below_shoulder_joint_cm": round((sh - max(p.z for p in P0)) * 100, 1)}
print("INFO", json.dumps(INFO)); json.dump(INFO, open(f"{OUT}/info_{OPT}.json", "w"), indent=1)
# ---- scene + shots
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (0.62, 0.65, 0.7, 1)
bpy.ops.mesh.primitive_plane_add(size=60); bpy.context.object.data.materials.append(emat("snow", (0.8, 0.82, 0.86), 0.9))
sd = bpy.data.lights.new("sun", "SUN"); sd.energy = 2.5; su = OB.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(55), 0, math.radians(200))
cd = bpy.data.cameras.new("cam"); cam = OB.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32; sc.view_settings.view_transform = "AgX"
sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 92
def game():
    cd.sensor_fit = "VERTICAL"; cd.lens_unit = "FOV"; cd.angle = math.radians(70)
    cam.location = (-0.45, 2.27, 1.95); cam.rotation_euler = (math.radians(90 - 11), 0, math.radians(180)); sc.render.resolution_x, sc.render.resolution_y = 1280, 720
for n, f in (("stand", reset), ("twistR", lambda: run(-1))):
    f(); game(); sc.render.filepath = f"{OUT}/{OPT}_{n}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", n)
stride(); cd.sensor_fit = "AUTO"; cd.lens_unit = "MILLIMETERS"; cd.lens = 50; sc.render.resolution_x, sc.render.resolution_y = 1000, 1000
tgt = Vector((0, 0.05, 1.0)); cam.location = (2.6, 0.12, 1.05); cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
sc.render.filepath = f"{OUT}/{OPT}_side.jpg"; bpy.ops.render.render(write_still=True); print("SHOT side")
reset(); bpy.ops.wm.save_as_mainfile(filepath=f"{OUT}/pack_option_{OPT}.blend", compress=True); print("DONE")
