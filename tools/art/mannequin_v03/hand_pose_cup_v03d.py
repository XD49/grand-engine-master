# MANNEQUIN-3d: Grip_L_cup - left support hand under the handguard, palm flat, fingers up the far side, thumb up the near side.
# One pose clip on the frozen Mixamo skeleton of Mannequin_v03_zoned (left finger + thumb bones only, wrist not keyed), same format
# as hand_poses_v03c.py. Places a 4.6 x 5 cm handguard box in the cup, measures fit, knuckle crush, renders four stills.
# blender -b <v03_zones>/Mannequin_v03_zoned.blend --python hand_pose_cup_v03d.py -- <out_dir>
import bpy, os, sys, math
from mathutils import Vector, Quaternion

OUT = sys.argv[sys.argv.index("--") + 1]
os.makedirs(os.path.join(OUT, "review"), exist_ok=True)
NAME = "Grip_L_cup"
# Index1/2/3 curl, Thumb1 down, Thumb1 forward (toward the fingers), Thumb2, Thumb3 (degrees)
I1, I2, I3, T1, T1F, T2, T3 = [float(x) for x in os.environ.get("CUP", "0,60,90,65,30,65,45").split(",")]
BOX_W, BOX_H, BOX_L = 0.046, 0.050, 0.40

sc = bpy.context.scene
arm = next(o for o in sc.objects if o.type == "ARMATURE"); AW = arm.matrix_world.to_3x3().normalized()
H = next(o for o in sc.objects if o.name == "Body_Hand_L")
bones_before = [(b.name, tuple(b.head_local), tuple(b.tail_local)) for b in arm.data.bones]
gi = {g.index: g.name for g in H.vertex_groups}
def grp(v): return gi[max(v.groups, key=lambda g: g.weight).group]
FV = [v.index for v in H.data.vertices if "Index" in grp(v)]
TV = [v.index for v in H.data.vertices if "Thumb" in grp(v)]
PV = [v.index for v in H.data.vertices if grp(v) == "mixamorig:LeftHand"]
DOWN, FWD = Vector((0, 0, -1)), Vector((1, 0, 0))          # T-pose: palm faces -Z, fingers point +X (left hand)

def q(bn, deg, toward):
    b = arm.data.bones[bn]; d = (AW @ (b.tail_local - b.head_local)).normalized()
    ax = d.cross(toward).normalized()
    return Quaternion(((AW @ b.matrix_local.to_3x3()).inverted() @ ax).normalized(), math.radians(deg))
def setq(n, qq):
    pb = arm.pose.bones["mixamorig:LeftHand" + n]; pb.rotation_mode = "QUATERNION"; pb.rotation_quaternion = qq
def mesh():
    dg = bpy.context.evaluated_depsgraph_get(); dg.update()
    m = H.evaluated_get(dg).to_mesh(); P = [H.matrix_world @ v.co for v in m.vertices]; H.evaluated_get(dg).to_mesh_clear(); return P
for pb in arm.pose.bones: pb.matrix_basis.identity()
P0 = mesh()
ztop = min(P0[i].z for i in PV)                             # palm surface (the handguard rests on it)
for n, dg in zip(("Index1", "Index2", "Index3"), (I1, I2, I3)): setq(n, q("mixamorig:LeftHand" + n, dg, DOWN))
setq("Thumb1", q("mixamorig:LeftHandThumb1", T1F, FWD) @ q("mixamorig:LeftHandThumb1", T1, DOWN))
for n, dg in zip(("Thumb2", "Thumb3"), (T2, T3)): setq(n, q("mixamorig:LeftHand" + n, dg, DOWN))
bpy.context.view_layer.update()
P = mesh()

# ---- place the box: best yaw th, far face on the fingers' inner face, top on the palm
best = None
for th in range(0, 61, 5):
    c = Vector((math.cos(math.radians(th)), math.sin(math.radians(th)), 0))
    fb = [c.dot(P[i]) for i in FV if ztop - BOX_H <= P[i].z <= ztop - 0.008]
    tb = [c.dot(P[i]) for i in TV if ztop - BOX_H <= P[i].z <= ztop - 0.008]
    if not fb or not tb: continue
    gap = min(fb) - max(tb)
    if best is None or abs(gap - 0.049) < abs(best[1] - 0.049): best = (th, gap, min(fb), max(tb), c)
th, gap, fmin, tmax, c = best
L = Vector((-c.y, c.x, 0))                                  # handguard length axis
mid = (fmin + tmax) / 2
centre_xy = Vector((P0[PV[0]].x, P0[PV[0]].y, 0))
pc = sum((P0[i] for i in PV), Vector()) / len(PV); along = L.dot(pc)
box_c = c * mid + L * along + Vector((0, 0, ztop - BOX_H / 2))

def depth(i): return ztop - P[i].z                          # how far below the palm surface (= up the handguard, palm up)
TIP_F = [i for i in FV if (P0[i] - P0[FV[0]]).length >= 0 and P0[i].x >= max(P0[j].x for j in FV) - 0.012]
th4 = arm.matrix_world @ arm.data.bones["mixamorig:LeftHandThumb4"].head_local
TIP_T = sorted(TV, key=lambda i: (P0[i] - th4).length)[:6]
inside = lambda p: abs(c.dot(p) - mid) < BOX_W / 2 and ztop - BOX_H < p.z < ztop
pen = [i for i in FV + TV if inside(P[i])]
pen_mm = max([min(BOX_W / 2 - abs(c.dot(P[i]) - mid), P[i].z - (ztop - BOX_H), ztop - P[i].z) for i in pen], default=0)
over_all = max(depth(i) for i in FV + TV) - BOX_H
over_tf = max(depth(i) for i in TIP_F) - BOX_H; over_tt = max(depth(i) for i in TIP_T) - BOX_H
fc = sum(1 for i in FV if ztop - BOX_H <= P[i].z <= ztop - 0.008 and c.dot(P[i]) < fmin + 0.010)
tc = sum(1 for i in TV if ztop - BOX_H <= P[i].z <= ztop - 0.008 and c.dot(P[i]) > tmax - 0.010)

# ---- knuckle crush: mean ring radius posed / rest for each joint loop
REPORT = [f"{NAME}: Index1/2/3 {I1:.0f}/{I2:.0f}/{I3:.0f} deg, Thumb1 down {T1:.0f} + toward fingers {T1F:.0f}, Thumb2/3 {T2:.0f}/{T3:.0f} deg"]
for bn, ids in (("Index2", FV), ("Index3", FV), ("Thumb2", TV), ("Thumb3", TV)):
    b = arm.data.bones["mixamorig:LeftHand" + bn]; j = arm.matrix_world @ b.head_local; d = (AW @ (b.tail_local - b.head_local)).normalized()
    ring = [i for i in ids if abs((P0[i] - j).dot(d)) < 0.007]
    if len(ring) < 4: REPORT.append(f"  {bn} joint: no loop found"); continue
    def r(Pp): cc = sum((Pp[i] for i in ring), Vector()) / len(ring); return sum((Pp[i] - cc).length for i in ring) / len(ring)
    REPORT.append(f"  {bn} joint loop ({len(ring)} verts): mean radius {r(P)/r(P0)*100:.0f}% of rest (100% = no crush)")
REPORT += [
    f"  handguard box {BOX_W*100:.1f} x {BOX_H*100:.0f} cm, turned {th} deg from the hand's cross axis, top on the palm",
    f"  clear gap between thumb and fingers across the box: {gap*1000:.0f} mm -> suits handguards about {(gap-0.010)*1000:.0f}-{gap*1000:.0f} mm wide",
    f"  finger verts within 10 mm of the far face: {fc}; thumb verts within 10 mm of the near face: {tc}",
    f"  fingertips {'stay ' + str(round(-over_tf*1000)) + ' mm below' if over_tf <= 0 else 'stand ' + str(round(over_tf*1000)) + ' mm above'} the top of the handguard; "
    f"thumb tip {'stays ' + str(round(-over_tt*1000)) + ' mm below' if over_tt <= 0 else 'stands ' + str(round(over_tt*1000)) + ' mm above'}; "
    f"highest point of the hand (knuckle hooked over the top) {over_all*1000:+.0f} mm",
    f"  mesh verts inside the box: {len(pen)} (deepest {pen_mm*1000:.0f} mm)"]

# ---- stills (camera rolled so the palm faces up, as in the rifle clips)
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.8, 0.82, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.7
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(150), math.radians(10), math.radians(-30))); bpy.context.object.data.energy = 1.5
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(30), math.radians(-10), math.radians(150))); bpy.context.object.data.energy = 0.6
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "Standard"; sc.render.resolution_x = sc.render.resolution_y = 1000
cd = bpy.data.cameras.new("cam"); cd.type = "ORTHO"; cd.ortho_scale = 0.26; cd.clip_start = 0.01; cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
bpy.ops.mesh.primitive_cube_add(size=1, location=box_c); box = bpy.context.object
box.scale = (BOX_W, BOX_L, BOX_H); box.rotation_euler = (0, 0, math.radians(th))
pm = bpy.data.materials.new("proxy"); pm.use_nodes = True
pm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.75, 0.35, 0.1, 1); box.data.materials.append(pm)
UP = Vector((0, 0, -1))                                     # palm-up view: screen up = world -Z
def shot(tag, view_dir, look=None):
    look = look or (box_c + Vector((0, 0, BOX_H * 0.3)))
    cam.location = look - view_dir.normalized() * 0.35
    cam.rotation_euler = (-view_dir).to_track_quat("Z", "Y").to_euler()
    cam.rotation_euler = cam.matrix_world.to_3x3().to_euler()
    m = (-view_dir.normalized()).to_track_quat("Z", "Y").to_matrix()
    # roll so world -Z reads as screen up (for the top-down view use the handguard axis as screen up)
    upw = UP if abs(view_dir.normalized().dot(UP)) < 0.9 else L
    zc = -view_dir.normalized(); xc = upw.cross(zc).normalized(); yc = zc.cross(xc)
    from mathutils import Matrix
    cam.matrix_world = Matrix.Translation(cam.location) @ Matrix((xc, yc, zc)).transposed().to_4x4()
    sc.render.filepath = os.path.join(OUT, "review", f"{NAME}_{tag}.png"); bpy.ops.render.render(write_still=True)
shot("near_side", c)                                        # from the thumb side, looking toward the fingers
shot("far_side", -c)                                        # from the finger side
shot("front", L)                                            # end-on along the handguard: the U profile
shot("below", Vector((0, 0, -1)), look=box_c)               # palm up -> "below" looks at the back of the hand
bpy.data.objects.remove(box)

# ---- clip (same format as hand_poses_v03c.py)
keyed = ["mixamorig:LeftHand" + n for n in ("Index1", "Index2", "Index3", "Thumb1", "Thumb2", "Thumb3")]
act = bpy.data.actions.new(NAME); arm.animation_data_create(); arm.animation_data.action = act
for n in keyed:                                             # frame 1 nudged 0.01 deg so the FBX exporter keeps the curves
    pb = arm.pose.bones[n]; qq = pb.rotation_quaternion.copy()
    pb.rotation_quaternion = qq @ Quaternion((1, 0, 0), math.radians(0.01)); pb.keyframe_insert("rotation_quaternion", frame=1, group=n)
    pb.rotation_quaternion = qq; pb.keyframe_insert("rotation_quaternion", frame=2, group=n)
sc.frame_start, sc.frame_end = 1, 2; sc.name = NAME
bpy.ops.object.select_all(action="DESELECT"); arm.select_set(True); bpy.context.view_layer.objects.active = arm
fp = os.path.join(OUT, NAME + ".fbx")
bpy.ops.export_scene.fbx(filepath=fp, use_selection=True, object_types={"ARMATURE"}, apply_scale_options="FBX_SCALE_ALL",
                         axis_forward="-Z", axis_up="Y", use_armature_deform_only=False, add_leaf_bones=False,
                         primary_bone_axis="Y", secondary_bone_axis="X", bake_anim=True, bake_anim_use_all_actions=False,
                         bake_anim_use_nla_strips=False, bake_anim_simplify_factor=0.0)
sc.frame_set(2); bpy.context.view_layer.update()
tips = ["mixamorig:LeftHandIndex4", "mixamorig:LeftHandThumb4"]; want = {t: arm.matrix_world @ arm.pose.bones[t].head for t in tips}
n0 = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=fp)
new = set(bpy.data.objects) - n0; a2 = next(o for o in new if o.type == "ARMATURE")
sc.frame_set(int(a2.animation_data.action.frame_range[1])); bpy.context.view_layer.update()
err = max((a2.matrix_world @ a2.pose.bones[t].head - want[t]).length for t in tips)
for o in new: bpy.data.objects.remove(o)
assert err < 0.002, err
REPORT.append(f"  FBX round trip: index + thumb tips within {err*1000:.1f} mm of the Blender pose; keyed bones: "
              + ", ".join(k.replace("mixamorig:", "") for k in keyed))
assert [(b.name, tuple(b.head_local), tuple(b.tail_local)) for b in arm.data.bones] == bones_before
print("\n".join(REPORT))
with open(os.path.join(OUT, NAME + "_report.txt"), "w") as fh: fh.write("\n".join(REPORT) + "\n")
print("DONE")
