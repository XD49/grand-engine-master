# PACK-2: the small plate pack (MOB-LOOK-7b v10b shape: 28 x 36 cm plate, rails, housing ring, dark well, low belt) with the Stoker v12b core
# (22 cm drum, grille out) on the closed coat Body B v03 + Straps_B. Rigid on the Chest bone (as the v03 import note says).
# Shots: CAM-1 'moving' follow camera (pack10b framing) standing + three run frames (lean 10 deg, chest twist left / centre / right,
# 24 deg at the shoulders as in pack10b), plus a close 3/4 back shot. Prints the measurements.
# usage: blender -b BodyB_v03.blend --python pack2.py -- <v12b rig.blend> <outdir>
import bpy, math, sys, json, os
from mathutils import Vector, Matrix, Euler
A = sys.argv[sys.argv.index("--") + 1:]; RIG, OUT = A[0], A[1]; MODE = A[2] if len(A) > 2 else "full"; os.makedirs(OUT, exist_ok=True)
# MODE full = the v12b core as it is (basket + embers + fuel behind the grille); face = grille face only (basket faces removed, embers/fuel hidden), for comparison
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
def back_y(x_, z_):                                                   # coat (or strap) back surface y at (x, z), rest pose
    dg = bpy.context.evaluated_depsgraph_get(); best = None
    for o in (BODY, STR):
        e = o.evaluated_get(dg); mi = o.matrix_world.inverted()
        ok, loc, nr, _ = e.ray_cast(mi @ Vector((x_, 1.5, z_)), (mi.to_3x3() @ Vector((0, -1, 0))).normalized())
        if ok:
            y = (o.matrix_world @ loc).y; best = y if best is None else max(best, y)
    return best
# ---- pack (pack10b shape; the short strap stubs are dropped: Straps_B carries the straps now)
steel = emat("pk_steel", (0.075, 0.078, 0.082), 0.45, 0.6); dark = emat("pk_dark", (0.06, 0.06, 0.065), 0.8); strap = emat("pk_strap", (0.12, 0.115, 0.11), 0.9)
NEW = []
def box(n, size, loc, m):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc); o = bpy.context.object; o.name = n; o.scale = size
    bpy.ops.object.transform_apply(scale=True); o.data.materials.append(m); NEW.append(o); return o
def cyl(n, r, d, loc, m, v=16, fill="NGON"):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=d, location=loc, rotation=(math.pi / 2, 0, 0), end_fill_type=fill); o = bpy.context.object; o.name = n; o.data.materials.append(m); NEW.append(o); return o
ZC, W, H, T = 1.15, 0.28, 0.36, 0.018
box("pk_plate", (W, T, H), (0, 0, ZC), steel)                        # built at y = 0 (plate centre), moved onto the coat below
for sx in (-1, 1): box("pk_rail", (0.018, 0.03, H), (sx * (W / 2 - 0.009), 0.02, ZC), steel)
r_ = cyl("pk_ring", 0.128, 0.05, (0, 0.033, ZC), steel, 16, "NOTHING"); r_.modifiers.new("t", "SOLIDIFY").thickness = 0.008
cyl("pk_well", 0.124, 0.006, (0, 0.011, ZC), dark, 16)
box("pk_belt", (0.30, 0.012, 0.045), (0, -0.011, ZC - H / 2 + 0.01), strap)
# ---- the core: v12b core_drum with its embers + fuel, grille out (+Y), basket in, sunk in the ring
with bpy.data.libraries.load(RIG, link=False) as (src, dst): dst.objects = ["core_drum", "core_embers", "core_fuel"]
core, emb, fu = dst.objects
for o in (core, emb, fu): sc.collection.objects.link(o); o.animation_data_clear()
emb.parent = core; fu.parent = core
for o in list(core.children):
    if o not in (emb, fu): o.parent = None
core.parent = None; core.rotation_mode = "XYZ"
if MODE == "face":
    import bmesh
    bm = bmesh.new(); bm.from_mesh(core.data); KM = {i for i, m in enumerate(core.data.materials) if m.name.startswith("c12_basket")}
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index in KM], context="FACES"); bm.to_mesh(core.data); bm.free()
    for o in (emb, fu): bpy.data.objects.remove(o)
    emb = fu = None
core.matrix_world = Euler((0, 0, math.pi)).to_matrix().to_4x4(); upd()   # drum's grille faces -Y on the robot: turn it to face +Y (out of the player's back)
CP = [o for o in (core, emb, fu) if o]; P = pts(CP); cmin = Vector([min(p[i] for p in P) for i in range(3)]); cmax = Vector([max(p[i] for p in P) for i in range(3)])
print("CORE size cm", [round((cmax[i] - cmin[i]) * 100, 1) for i in range(3)])
core.location += Vector((-(cmin.x + cmax.x) / 2, 0.011 + 0.003 - cmin.y, ZC - (cmin.z + cmax.z) / 2)); upd()   # deepest part (basket, embers) on the well floor
P = pts(CP); print('CORE y span after seat', round(min(p.y for p in P), 3), round(max(p.y for p in P), 3))
NEW += [core]
# ---- seat on the coat: plate back face 3 mm off the highest coat/strap point under it
BY = [y for y in (back_y(x_, z_) for x_ in (-0.12, -0.06, 0.0, 0.06, 0.12) for z_ in (1.0, 1.08, 1.15, 1.22, 1.3)) if y is not None]
DY = max(BY) + 0.003 + T / 2
for o in NEW: o.location.y += DY
upd()
for o in NEW:                                                          # rigid on the Chest bone
    mw = o.matrix_world.copy(); o.parent = ARM; o.parent_type = "BONE"; o.parent_bone = "Chest"; upd(); o.matrix_world = mw
upd()
# ---- measurements (rest pose)
PK = pts(NEW + [o for o in (emb, fu) if o]); pmax_y = max(p.y for p in PK); ptop = max(p.z for p in PK); pbot = min(p.z for p in PK)
coat_c = back_y(0.0, ZC); coat_lo = min(BY)
dg = bpy.context.evaluated_depsgraph_get()
sh_j = max((ARM.matrix_world @ ARM.pose.bones[b].head).z for b in ("Left_UpperArm", "Right_UpperArm"))
sh_w = abs((ARM.matrix_world @ ARM.pose.bones["Left_UpperArm"].head).x - (ARM.matrix_world @ ARM.pose.bones["Right_UpperArm"].head).x)
hx = abs((ARM.matrix_world @ ARM.pose.bones["Left_UpperArm"].head).x)
BP = pts([BODY]); sh_top = max(p.z for p in BP if abs(abs(p.x) - hx) < 0.04)
bw = [p.x for p in BP if abs(p.z - ZC) < 0.05]
INFO = {"pack_w_cm": round((max(p.x for p in PK) - min(p.x for p in PK)) * 100, 1), "pack_top_m": round(ptop, 3), "pack_bottom_m": round(pbot, 3),
        "out_from_coat_at_core_centre_cm": round((pmax_y - coat_c) * 100, 1), "out_from_deepest_coat_under_pack_cm": round((pmax_y - coat_lo) * 100, 1),
        "out_from_highest_coat_under_pack_cm": round((pmax_y - max(BY)) * 100, 1),
        "shoulder_joint_z_m": round(sh_j, 3) if sh_j else None, "top_below_shoulder_joint_cm": round((sh_j - ptop) * 100, 1) if sh_j else None,
        "shoulder_top_z_m": round(sh_top, 3), "top_below_shoulder_top_cm": round((sh_top - ptop) * 100, 1),
        "shoulder_joint_spacing_cm": round(sh_w * 100, 1), "mode": MODE}
print("INFO", json.dumps(INFO)); json.dump(INFO, open(f"{OUT}/pack_on_coat_info_{MODE}.json", "w"), indent=1)
# ---- scene (pack10b game look)
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (0.62, 0.65, 0.7, 1)
bpy.ops.mesh.primitive_plane_add(size=60); bpy.context.object.data.materials.append(emat("snow", (0.8, 0.82, 0.86), 0.9))
sd = bpy.data.lights.new("sun", "SUN"); sd.energy = 2.5; su = OB.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(55), 0, math.radians(200))
cd = bpy.data.cameras.new("cam"); cam = OB.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32; sc.view_settings.view_transform = "AgX"
sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 92
def pose(lean, sign):
    for pb in ARM.pose.bones: pb.rotation_quaternion = (1, 0, 0, 0)
    upd()
    for bn, ld in (("Spine", lean), ("Chest", 0), ("UpperChest", 0)):
        pb = ARM.pose.bones[bn]; hd = (pb.head).copy()
        Rw = Matrix.Rotation(math.radians(-ld), 4, "X") @ Matrix.Rotation(math.radians(8 * sign), 4, "Z") @ Matrix.Rotation(math.radians(2 * sign), 4, "Y")
        pb.matrix = Matrix.Translation(hd) @ Rw @ Matrix.Translation(-hd) @ pb.matrix; upd()
def game():
    cd.sensor_fit = "VERTICAL"; cd.angle = math.radians(70); cd.lens_unit = "FOV"
    cam.location = (-0.45, 2.27, 1.95); cam.rotation_euler = (math.radians(90 - 11), 0, math.radians(180))
    sc.render.resolution_x, sc.render.resolution_y = 1280, 720
SH = (("game_stand", 0, 0), ("game_run_left", 10, 1), ("game_run_centre", 10, 0), ("game_run_right", 10, -1))
for n, ld, sg in SH:
    pose(ld, sg); game(); sc.render.filepath = f"{OUT}/{MODE}_{n}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", n)
pose(0, 0); cd.sensor_fit = "AUTO"; cd.lens = 50; sc.render.resolution_x, sc.render.resolution_y = 1000, 1000
tgt = Vector((0, 0.1, 1.17)); cam.location = (0.95, 1.25, 1.45); cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
sc.render.filepath = f"{OUT}/{MODE}_close.jpg"; bpy.ops.render.render(write_still=True); print("SHOT close")
tgt = Vector((0, 0.05, 1.15)); cam.location = (1.6, 0.12, 1.2); cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler(); cd.lens = 60
sc.render.filepath = f"{OUT}/{MODE}_side.jpg"; bpy.ops.render.render(write_still=True); print("SHOT side")
bpy.ops.wm.save_as_mainfile(filepath=f"{OUT}/pack_on_coat_v01_{MODE}.blend", compress=True); print("DONE")
