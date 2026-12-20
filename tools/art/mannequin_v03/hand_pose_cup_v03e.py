# MANNEQUIN-3e: Grip_L_cup v2 - tight U after the director's drawing (12-20): palm flat on the bottom face of the handguard,
# fingers straight up the far face, thumb a short straight post on the near face. Left finger + thumb bones only, wrist not keyed,
# same clip format as hand_poses_v03c.py. Bones are posed by aiming each segment at a target direction (parents first).
# blender -b <v03_zones>/Mannequin_v03_zoned.blend --python hand_pose_cup_v03e.py -- <out_dir>
import bpy, os, sys, math
from mathutils import Vector, Quaternion, Matrix

OUT = sys.argv[sys.argv.index("--") + 1]
os.makedirs(os.path.join(OUT, "review"), exist_ok=True)
NAME = "Grip_L_cup"
BOX_W, BOX_H, BOX_L = 0.046, 0.050, 0.40
LEAN = float(os.environ.get("LEAN", "10"))      # Index3 lean in over the box (deg); more sinks the finger into the top corner
SINK = 0.003                                     # thumb pressed 3 mm into the near face (no air sliver from the front)

sc = bpy.context.scene
arm = next(o for o in sc.objects if o.type == "ARMATURE"); AW = arm.matrix_world.to_3x3().normalized()
H = next(o for o in sc.objects if o.name == "Body_Hand_L")
bones_before = [(b.name, tuple(b.head_local), tuple(b.tail_local)) for b in arm.data.bones]
gi = {g.index: g.name for g in H.vertex_groups}
def grp(v): return gi[max(v.groups, key=lambda g: g.weight).group]
FV = [v.index for v in H.data.vertices if "Index" in grp(v)]
TV = [v.index for v in H.data.vertices if "Thumb" in grp(v)]
PV = [v.index for v in H.data.vertices if grp(v) == "mixamorig:LeftHand"]
STAND = [v.index for v in H.data.vertices if grp(v) == "mixamorig:LeftHandIndex2"]
POST = [v.index for v in H.data.vertices if grp(v) in ("mixamorig:LeftHandThumb2", "mixamorig:LeftHandThumb3")]
A2, A3 = [math.radians(float(x)) for x in os.environ.get("THUMB", "20,40").split(",")]   # thumb segments rise from the handguard axis (deg)
PB = lambda n: arm.pose.bones["mixamorig:LeftHand" + n]

def aim(n, target):
    """Rotate bone n (after its parents are posed) so its head->tail points along world `target`."""
    pb = PB(n); pb.rotation_mode = "QUATERNION"; bpy.context.view_layer.update()
    M = (AW @ pb.matrix.to_3x3()).normalized()
    cur = (M @ Vector((0, 1, 0))).normalized()
    R = cur.rotation_difference(target.normalized()).to_matrix()
    Q = (M.inverted() @ R @ M).to_quaternion()
    pb.rotation_quaternion = pb.rotation_quaternion @ Q
    bpy.context.view_layer.update()
def mesh():
    dg = bpy.context.evaluated_depsgraph_get(); dg.update()
    m = H.evaluated_get(dg).to_mesh(); P = [H.matrix_world @ v.co for v in m.vertices]; H.evaluated_get(dg).to_mesh_clear(); return P
def reset():
    for pb in arm.pose.bones: pb.matrix_basis.identity()
    bpy.context.view_layer.update()
reset(); P0 = mesh()
ztop = min(P0[i].z for i in PV)                 # palm surface = bottom face of the handguard (palm down in T-pose)
UPB = Vector((0, 0, -1))                        # "up the handguard" in the T-pose frame (palm up in game)
lean = math.radians(LEAN)

def pose(phi):
    reset()
    aim("Index2", UPB)                                                     # fingers straight up the far face
    aim("Index3", Vector((-math.sin(lean), 0, -math.cos(lean))))           # tip leans in over the top
    aim("Thumb1", Vector((math.cos(math.radians(phi)), math.sin(math.radians(phi)), 0)))   # flat in the palm plane
    aim("Thumb2", Vector((0, -math.cos(A2), -math.sin(A2))))               # flat on the near face, toward the muzzle, rising
    aim("Thumb3", Vector((0, -math.cos(A3), -math.sin(A3))))               # tip turns up to about mid-height
    return mesh()
band = lambda P, ids: [P[i] for i in ids if ztop - BOX_H <= P[i].z <= ztop - 0.004]
# far face = inner face of the standing finger block (it does not move with the thumb)
P = pose(-60)
xf = min(p.x for p in band(P, STAND)); xn = xf - BOX_W
# solve the thumb swing so the post's inner face sits SINK mm into the near face
lo, hi = -120.0, 40.0
for _ in range(30):
    phi = (lo + hi) / 2; P = pose(phi)
    tmax = max(p.x for p in band(P, POST))
    if tmax > xn + SINK: hi = phi            # too far forward -> swing back (more negative angle moves it toward the wrist)
    else: lo = phi
P = pose(phi)
tmax = max(p.x for p in band(P, POST))
yc = sum(P0[i].y for i in PV) / len(PV)
box_c = Vector(((xf + xn) / 2, yc, ztop - BOX_H / 2))

def inside(p): return xn < p.x < xf and ztop - BOX_H < p.z < ztop
pen = [(i, min(p.x - xn, xf - p.x, p.z - (ztop - BOX_H), ztop - p.z)) for i, p in enumerate(P) if inside(p)]
pen_f = max([d for i, d in pen if i in FV], default=0); pen_t = max([d for i, d in pen if i in TV], default=0)
pen_p = max([d for i, d in pen if i in PV], default=0)
fing_top = max(ztop - P[i].z for i in FV) - BOX_H
post_h = max(ztop - P[i].z for i in POST)
thumb_h = max(ztop - P[i].z for i in TV)
j3 = arm.matrix_world @ PB("Index3").head; j3h = ztop - j3.z
# air gaps on the two faces, read along the box height (front view): per 5 mm slice, nearest mesh to the face
def face_gap(ids, face_x, sign):
    gaps = []
    for k in range(10):
        z0 = ztop - 0.005 * (k + 1)
        s = [sign * (P[i].x - face_x) for i in ids if z0 <= P[i].z < z0 + 0.005]
        if s: gaps.append(round(min(s) * 1000))
    return gaps
gf = face_gap(FV, xf, 1); gt = face_gap(TV, xn, -1)
# base width: outside of the U at the palm (thumb post outer face to finger block outer face)
base_out = max(P[i].x for i in FV if ztop - 0.02 < P[i].z < ztop) - min(P[i].x for i in TV if ztop - 0.02 < P[i].z < ztop)

REPORT = [f"{NAME} v2 (MANNEQUIN-3e): Index1 flat; Index2 straight up; Index3 leans in {LEAN:.0f} deg; Thumb1 flat in the palm plane "
          f"at {phi:.0f} deg; Thumb2 / Thumb3 lie on the near face pointing to the muzzle, rising {math.degrees(A2):.0f} / {math.degrees(A3):.0f} deg"]
for bn, ids in (("Index2", FV), ("Index3", FV), ("Thumb2", TV), ("Thumb3", TV)):
    b = arm.data.bones["mixamorig:LeftHand" + bn]; j = arm.matrix_world @ b.head_local; d = (AW @ (b.tail_local - b.head_local)).normalized()
    ring = [i for i in ids if abs((P0[i] - j).dot(d)) < 0.007]
    if len(ring) < 4: continue
    def r(Pp): cc = sum((Pp[i] for i in ring), Vector()) / len(ring); return sum((Pp[i] - cc).length for i in ring) / len(ring)
    REPORT.append(f"  {bn} joint loop ({len(ring)} verts): mean radius {r(P)/r(P0)*100:.0f}% of rest (100% = no crush)")
REPORT += [
    f"  box {BOX_W*100:.1f} x {BOX_H*100:.0f} cm resting on the palm, square to the hand (handguard runs across the palm)",
    f"  far face: finger block, mesh-to-face per 5 mm up the side (mm, negative = sinks in): {gf}",
    f"  near face: thumb, mesh-to-face per 5 mm up the side: {gt}",
    f"  thumb lies on the near face and its tip reaches {thumb_h*1000:.0f} mm up it ({thumb_h/BOX_H*100:.0f}% of the height)",
    f"  finger bend (Index3 joint) sits {j3h*1000:.0f} mm up the side; the finger block stands {fing_top*1000:+.0f} mm past the top",
    f"  deepest sink into the box: fingers {pen_f*1000:.0f} mm, thumb {pen_t*1000:.0f} mm, palm {pen_p*1000:.0f} mm",
    f"  outside width of the U at the base: {base_out*1000:.0f} mm (inside = the box, {BOX_W*1000:.0f} mm)"]

# ---- stills (camera rolled so the palm faces up, as in the rifle clips)
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.8, 0.82, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.7
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(150), math.radians(10), math.radians(-30))); bpy.context.object.data.energy = 1.5
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(30), math.radians(-10), math.radians(150))); bpy.context.object.data.energy = 0.6
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "Standard"; sc.render.resolution_x = sc.render.resolution_y = 1000
cd = bpy.data.cameras.new("cam"); cd.type = "ORTHO"; cd.ortho_scale = 0.26; cd.clip_start = 0.01
cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
bpy.ops.mesh.primitive_cube_add(size=1, location=box_c); box = bpy.context.object; box.scale = (BOX_W, BOX_L, BOX_H)
pm = bpy.data.materials.new("proxy"); pm.use_nodes = True
pm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.75, 0.35, 0.1, 1); box.data.materials.append(pm)
C, L, UP = Vector((1, 0, 0)), Vector((0, 1, 0)), Vector((0, 0, -1))
def shot(tag, view_dir, look=None):
    look = look or (box_c + Vector((0, 0, BOX_H * 0.3)))
    vd = view_dir.normalized(); upw = UP if abs(vd.dot(UP)) < 0.9 else L
    zc = -vd; xc = upw.cross(zc).normalized(); yc = zc.cross(xc)
    cam.matrix_world = Matrix.Translation(look - vd * 0.35) @ Matrix((xc, yc, zc)).transposed().to_4x4()
    sc.render.filepath = os.path.join(OUT, "review", f"{NAME}_{tag}.png"); bpy.ops.render.render(write_still=True)
shot("near_side", C)
shot("far_side", -C)
shot("front", L)                # end-on along the handguard, camera on the thumb-edge side like the v1 front still
shot("below", Vector((0, 0, -1)), look=box_c)
bpy.data.objects.remove(box)

# ---- clip (same format as hand_poses_v03c.py)
keyed = ["mixamorig:LeftHand" + n for n in ("Index1", "Index2", "Index3", "Thumb1", "Thumb2", "Thumb3")]
act = bpy.data.actions.new(NAME); arm.animation_data_create(); arm.animation_data.action = act
for n in keyed:                                 # frame 1 nudged 0.01 deg so the FBX exporter keeps the curves
    pb = arm.pose.bones[n]; pb.rotation_mode = "QUATERNION"; qq = pb.rotation_quaternion.copy()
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
