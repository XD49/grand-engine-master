# MANNEQUIN-3c: one-frame hand-pose clips on the frozen Mixamo skeleton of Mannequin_v03_zoned (finger + thumb bones only,
# wrist not keyed): Grip_R_pistolgrip, Grip_L_foreend, Hand_relaxed_L, Hand_relaxed_R. FBX clips + close stills with proxies.
# blender -b <v03_zones>/Mannequin_v03_zoned.blend --python hand_poses_v03c.py -- <out_dir>
import bpy, os, sys, math
from mathutils import Vector, Quaternion, Matrix

OUT = sys.argv[sys.argv.index("--") + 1]
os.makedirs(os.path.join(OUT, "review"), exist_ok=True)
bpy.context.preferences.filepaths.save_version = 0
sc = bpy.context.scene
arm = next(o for o in sc.objects if o.type == "ARMATURE")
zobj = {o.name[5:]: o for o in sc.objects if o.type == "MESH" and o.name.startswith("Body_")}
bones_before = [(b.name, tuple(b.head_local), tuple(b.tail_local)) for b in arm.data.bones]
AW = arm.matrix_world.to_3x3().normalized()
PALM = Vector((0, 0, -1))          # T-pose palms face down: curling moves the tips toward -Z

def curl_q(bn, deg, toward=PALM, twist_axis=None):
    """Pose-basis quaternion that swings bone bn's tip toward `toward` (world) by deg."""
    b = arm.data.bones[bn]
    d = (AW @ (b.tail_local - b.head_local)).normalized()
    ax = d.cross(toward).normalized()
    local = (AW @ b.matrix_local.to_3x3()).inverted() @ ax
    return Quaternion(local.normalized(), math.radians(deg))

FING = ["HandIndex1", "HandIndex2", "HandIndex3"]
THUMB = ["HandThumb1", "HandThumb2", "HandThumb3"]
POSES = {
    # name: (side, finger degrees Index1..3, thumb degrees Thumb1..3, thumb target)
    "Grip_R_pistolgrip": ("Right", (62, 88, 62), (25, 35, 35), "palm"),
    "Grip_L_foreend":    ("Left",  (70, 70, 35), (-10, 5, 5), "palm"),
    "Hand_relaxed_L":    ("Left",  (14, 20, 14), (8, 10, 10), "palm"),
    "Hand_relaxed_R":    ("Right", (14, 20, 14), (8, 10, 10), "palm"),
}
def clear():
    for pb in arm.pose.bones: pb.matrix_basis.identity()
def apply(name):
    side, f, t, _ = POSES[name]
    clear()
    keyed = []
    for bn, deg in zip(FING, f):
        n = "mixamorig:" + side + bn; arm.pose.bones[n].rotation_mode = "QUATERNION"; arm.pose.bones[n].rotation_quaternion = curl_q(n, deg); keyed.append(n)
    for bn, deg in zip(THUMB, t):
        n = "mixamorig:" + side + bn; arm.pose.bones[n].rotation_mode = "QUATERNION"; arm.pose.bones[n].rotation_quaternion = curl_q(n, deg); keyed.append(n)
    bpy.context.view_layer.update()
    return keyed

dg = bpy.context.evaluated_depsgraph_get()
def evald(z):
    o = zobj[z]; m = o.evaluated_get(dg).to_mesh(); P = [o.matrix_world @ v.co for v in m.vertices]; o.evaluated_get(dg).to_mesh_clear(); return P
def rest(z): return [zobj[z].matrix_world @ v.co for v in zobj[z].data.vertices]

# ---------------------------------------------------------------- scene for stills
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.8, 0.82, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.7
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(40), math.radians(10), math.radians(-30))); bpy.context.object.data.energy = 1.5
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "Standard"; sc.render.resolution_x = sc.render.resolution_y = 1000
cd = bpy.data.cameras.new("cam"); cd.type = "ORTHO"; cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def shot(name, az, t, scale, el=0):
    a, e = math.radians(az), math.radians(el)
    dv = Vector((math.sin(a) * math.cos(e), -math.cos(a) * math.cos(e), math.sin(e)))
    cam.location = t + dv * 10; cam.rotation_euler = dv.to_track_quat("Z", "Y").to_euler(); cd.ortho_scale = scale
    sc.render.filepath = os.path.join(OUT, "review", name + ".png"); bpy.ops.render.render(write_still=True)
pm = bpy.data.materials.new("proxy"); pm.use_nodes = True
pm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.75, 0.35, 0.1, 1)

REPORT = []
def hand_frame(side):
    hb = arm.data.bones["mixamorig:" + side + "Hand"]; ib = arm.data.bones["mixamorig:" + side + "HandIndex4"]
    h = arm.matrix_world @ hb.head_local; tip = arm.matrix_world @ ib.head_local
    a = (tip - h); a.z = 0; a.normalize()
    return h, a
for name, (side, f, t, _) in POSES.items():
    keyed = apply(name); dg.update()
    zs = "Hand_" + side[0]
    R0, P = rest(zs), evald(zs)
    h, a = hand_frame(side)
    def d(p): return (p - h).dot(a)
    prox = None
    if name == "Grip_R_pistolgrip":
        palm = [P[i] for i, p in enumerate(R0) if 0.02 < d(p) < 0.05]
        palm_under = Vector((sum(p.x for p in palm) / len(palm), sum(p.y for p in palm) / len(palm), min(p.z for p in palm)))
        mid = [P[i] for i, p in enumerate(R0) if 0.10 < d(p) < 0.17 and abs((p - h).y) < 0.06]
        mc = sum(mid, Vector()) / len(mid)
        c = (palm_under + mc) / 2
        bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.02, depth=0.14, location=c, rotation=(math.radians(90), 0, 0))
        prox = bpy.context.object
        fin = [P[i] for i, p in enumerate(R0) if d(p) > 0.06 and abs((p - h).y) < 0.06]
        gaps = [math.hypot(p.x - c.x, p.z - c.z) - 0.02 for p in fin]
        REPORT.append(f"{name}: 4 cm grip proxy at the centre of the curl; finger surface from the grip: closest {min(gaps)*1000:.0f} mm (negative = sinks in), "
                      f"{sum(1 for g in gaps if g < 0.012)}/{len(gaps)} finger verts within 12 mm")
    elif name == "Grip_L_foreend":
        palm = [P[i] for i, p in enumerate(R0) if 0.02 < d(p) < 0.05]
        palm_under = Vector((sum(p.x for p in palm) / len(palm), sum(p.y for p in palm) / len(palm), min(p.z for p in palm)))
        mid = [P[i] for i, p in enumerate(R0) if 0.10 < d(p) < 0.17 and abs((p - h).y) < 0.06]
        mc = sum(mid, Vector()) / len(mid)
        c = (palm_under + mc) / 2
        bpy.ops.mesh.primitive_cube_add(size=1, location=c); prox = bpy.context.object; prox.scale = (0.05, 0.40, 0.05)
        fin = [P[i] for i, p in enumerate(R0) if d(p) > 0.06 and abs((p - h).y) < 0.06]
        gaps = [max(abs(p.x - c.x) - 0.025, abs(p.z - c.z) - 0.025) for p in fin]
        REPORT.append(f"{name}: 5 x 5 cm fore-end proxy at the centre of the curl; finger surface from the box: closest {min(gaps)*1000:.0f} mm (negative = sinks in), "
                      f"{sum(1 for g in gaps if g < 0.012)}/{len(gaps)} finger verts within 12 mm")
    else:
        REPORT.append(f"{name}: no proxy")
    if prox: prox.data.materials.append(pm)
    hc = sum(P, Vector()) / len(P)
    sgn = 1 if side == "Left" else -1
    shot(name + "_front", 0, hc, 0.32)                                  # from the front: the curl in profile
    shot(name + "_34", 0 + sgn * 40, hc, 0.32, el=25)
    shot(name + "_below", 0, hc, 0.32, el=-60)
    if prox: bpy.data.objects.remove(prox)
    # one-frame clip (frames 1 and 2 hold the same pose), only the finger + thumb bones keyed
    act = bpy.data.actions.new(name); arm.animation_data_create(); arm.animation_data.action = act
    # Blender's FBX exporter drops curves that never change and then writes the rest pose, so frame 1 carries the pose
    # nudged by 0.01 deg and frame 2 the exact pose (invisible, but the curves survive the export)
    for n in keyed:
        pb = arm.pose.bones[n]; q = pb.rotation_quaternion.copy()
        pb.rotation_quaternion = q @ Quaternion((1, 0, 0), math.radians(0.01)); pb.keyframe_insert("rotation_quaternion", frame=1, group=n)
        pb.rotation_quaternion = q; pb.keyframe_insert("rotation_quaternion", frame=2, group=n)
    sc.frame_start, sc.frame_end = 1, 2
    sc.name = name                             # FBX take name = scene name -> Unity clip name
    bpy.ops.object.select_all(action="DESELECT"); arm.select_set(True); bpy.context.view_layer.objects.active = arm
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, name + ".fbx"), use_selection=True, object_types={"ARMATURE"},
                             apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", use_armature_deform_only=False,
                             add_leaf_bones=False, primary_bone_axis="Y", secondary_bone_axis="X",
                             bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False,
                             bake_anim_simplify_factor=0.0)
    # round trip: the clip file's fingertips must land where the Blender pose puts them
    sc.frame_set(2); bpy.context.view_layer.update()
    tips = ["mixamorig:" + side + "HandIndex4", "mixamorig:" + side + "HandThumb4"]
    want = {t: arm.matrix_world @ arm.pose.bones[t].head for t in tips}
    n0 = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=os.path.join(OUT, name + ".fbx"))
    new = set(bpy.data.objects) - n0; a2 = next(o for o in new if o.type == "ARMATURE")
    if a2.animation_data and a2.animation_data.action: sc.frame_set(int(a2.animation_data.action.frame_range[1]))
    bpy.context.view_layer.update()
    err = max((a2.matrix_world @ a2.pose.bones[t].head - want[t]).length for t in tips)
    for o in new: bpy.data.objects.remove(o)
    REPORT.append(f"  FBX round trip: index + thumb tips within {err*1000:.1f} mm of the Blender pose")
    assert err < 0.002, err
    arm.animation_data.action = None; act.use_fake_user = True
    REPORT.append(f"  keyed bones: {', '.join(k.replace('mixamorig:', '') for k in keyed)}")
clear(); bpy.context.view_layer.update()
assert [(b.name, tuple(b.head_local), tuple(b.tail_local)) for b in arm.data.bones] == bones_before
print("\n".join(REPORT))
with open(os.path.join(OUT, "pose_report.txt"), "w") as fh: fh.write("\n".join(REPORT) + "\n")
print("DONE")
