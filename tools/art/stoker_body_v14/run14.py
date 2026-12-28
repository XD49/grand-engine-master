# MOB-BODY-2 run14 = pack4 with two changes: straps/ties marked no_measure are not measured as pack, and the coat gap is read under the
# board's coat-side face (pk_board, local y < 0) instead of 'the lowest 1.2 cm of the pack'. Extra arg 5 = bones that take the twist cut.
# PACK-4: the game's run clip (UAL1 Jog_Fwd_Loop, raw, before the game's code-side calming) retargeted onto Body B v03
# with the PACK-3 option packs attached; measures the pack's outer face over one cycle as seen from the game camera.
# Two versions: RAW = the clip as it is; GAME = with the two run layers the game's code adds that move the back (AnimSettings:
# runBounceKeep 0.15 = the hips keep 15% of the clip's up-down bounce; the torso-twist low-pass keeps about half of the chest's
# turn over the hips at run cadence). The game's lean, lower hips and arm calming are not copied.
# blender -b --python tools/art/pack_v11/pack4.py -- <pack_option_X.blend> <outdir> <A|B|C> <UAL1_Standard_RM.fbx>
import bpy, sys, math, json
from mathutils import Vector, Quaternion, Matrix
A_ = sys.argv[sys.argv.index("--") + 1:]; BL, OUT, OPT, REF = A_[:4]
CUT = A_[4].split(",") if len(A_) > 4 else ["Spine", "Chest"]   # what-if: which bones take the twist cut (the game: Spine, Chest)
bpy.ops.wm.open_mainfile(filepath=BL)
sc = bpy.context.scene; OB = bpy.data.objects
def upd(): bpy.context.view_layer.update()
def rotq(m): return m.to_3x3().normalized().to_quaternion()
ARM = OB["Armature"]; ARM.animation_data_clear(); cam = OB["cam"]
for pb in ARM.pose.bones: pb.rotation_mode = "QUATERNION"; pb.rotation_quaternion = (1, 0, 0, 0); pb.location = (0, 0, 0)
upd()
PACK = []
def walk(o):
    PACK.append(o); [walk(c) for c in o.children]
for o in OB:
    if o.parent == ARM and o.parent_type == "BONE": walk(o)
PACK = [o for o in PACK if o.type == "MESH" and not o.get("no_measure")]
PLATE = [o for o in OB if o.get("skinned") and o.name.startswith("pk_board")]   # skinned scrap plate (follows the coat)
PACK += PLATE
# ---- source (same method as tools/art/anim_retarget.py)
MAP = {"pelvis": "Hips", "spine_01": "Spine", "spine_02": "Chest", "spine_03": "UpperChest", "neck_01": "Neck", "Head": "Head"}
for s, S in (("l", "Left_"), ("r", "Right_")):
    MAP.update({f"clavicle_{s}": S + "Shoulder", f"upperarm_{s}": S + "UpperArm", f"lowerarm_{s}": S + "LowerArm",
                f"hand_{s}": S + "Hand", f"thigh_{s}": S + "UpperLeg", f"calf_{s}": S + "LowerLeg", f"foot_{s}": S + "Foot", f"ball_{s}": S + "Toes"})
AIMED = ("Shoulder", "UpperArm", "LowerArm", "Hand", "UpperLeg", "LowerLeg", "Foot", "Toes")
before = set(OB); bpy.ops.import_scene.fbx(filepath=REF, automatic_bone_orientation=False)
new = [o for o in OB if o not in before]; src = next(o for o in new if o.type == "ARMATURE")
for o in new:
    if o.type == "MESH": o.hide_render = True
src.rotation_euler.z += math.pi; src.location = (0, 0, 0); upd()
AW = ARM.matrix_world.copy(); AWi = AW.inverted(); aq = rotq(AW).inverted()
src_mw = src.matrix_world.copy(); src_rq = aq @ rotq(src_mw)        # source turns expressed in the target armature's space
def src_world(f):
    sc.frame_set(f); return {pb.name: (src_rq @ rotq(pb.matrix), AWi @ (src_mw @ pb.head)) for pb in src.pose.bones}
src_rest = {b.name: (src_rq @ rotq(b.matrix_local), AWi @ (src_mw @ b.head_local), (src_rq @ (b.tail_local - b.head_local)).normalized()) for b in src.data.bones}
tm = {v: k for k, v in MAP.items() if v in ARM.data.bones}
acc = {}; local = {}
for b in ARM.data.bones:
    par = acc[b.parent.name] if b.parent else Quaternion(); own = Quaternion()
    if b.name in tm and tm[b.name] in src_rest and any(k in b.name for k in AIMED):
        own = (par @ (b.tail_local - b.head_local).normalized()).rotation_difference(src_rest[tm[b.name]][2])
    acc[b.name] = own @ par; R = b.matrix_local.to_quaternion(); local[b.name] = R.inverted() @ (par.inverted() @ own @ par) @ R
refQ = {}
for b in ARM.data.bones:
    R = b.matrix_local.to_quaternion()
    refQ[b.name] = (refQ[b.parent.name] @ (b.parent.matrix_local.to_quaternion().inverted() @ R) @ local[b.name]) if b.parent else R @ local[b.name]
act_name = next(a.name for a in bpy.data.actions if a.name.endswith("|Jog_Fwd_Loop"))
src.animation_data.action = bpy.data.actions[act_name]
f0, f1 = [int(round(v)) for v in bpy.data.actions[act_name].frame_range]; frames = list(range(f0, f1 + 1))
SW = [src_world(f) for f in frames]; p0 = SW[0]["pelvis"][1]; p1 = SW[-1]["pelvis"][1]; n = len(frames) - 1
k = ARM.data.bones["Hips"].head_local.z / src_rest["pelvis"][1].z
act = bpy.data.actions.new("B_Jog_Fwd_Loop"); ARM.animation_data_create(); ARM.animation_data.action = act
for i, f in enumerate(frames):
    W = SW[i]; Q = {}
    for b in ARM.data.bones:
        R = b.matrix_local.to_quaternion(); parQ = Q[b.parent.name] if b.parent else Quaternion()
        Rrel = (b.parent.matrix_local.to_quaternion().inverted() @ R) if b.parent else R
        Q[b.name] = (W[tm[b.name]][0] @ src_rest[tm[b.name]][0].inverted() @ refQ[b.name]) if (b.name in tm and tm[b.name] in W) else parQ @ Rrel @ local[b.name]
        pb = ARM.pose.bones[b.name]; pb.rotation_quaternion = Rrel.inverted() @ parQ.inverted() @ Q[b.name]; pb.keyframe_insert("rotation_quaternion", frame=f)
    off = W["pelvis"][1] - src_rest["pelvis"][1]; d = (p1 - p0) * (i / n); off = off - Vector((d.x, d.y, 0))
    s0 = SW[0]["pelvis"][1] - src_rest["pelvis"][1]; off.x -= s0.x; off.y -= s0.y
    hb = ARM.data.bones["Hips"]; pb = ARM.pose.bones["Hips"]; pb.location = hb.matrix_local.to_quaternion().inverted() @ (off * k); pb.keyframe_insert("location", frame=f)
src.animation_data.action = None
print("BAKED", f0, f1)
# ---- GAME version: bounce kept 15 %, shoulder turn over the hips kept half, cut put half on Spine, half on Chest as BodyRig.TorsoTwist does
cyc = frames[:-1]
def bw(bn): return ARM.matrix_world @ ARM.pose.bones[bn].head
def twist_now():   # as BodyRig.TorsoTwist: yaw of the shoulder line (upper arm heads) over the hip line (upper leg heads)
    l = bw("Right_UpperLeg") - bw("Left_UpperLeg"); r = bw("Right_UpperArm") - bw("Left_UpperArm")
    d = math.atan2(r.y, r.x) - math.atan2(l.y, l.x); return math.atan2(math.sin(d), math.cos(d))
RAWP = {}; Z = {}; TW = {}
for f in cyc:
    sc.frame_set(f); upd()
    RAWP[f] = {pb.name: (pb.rotation_quaternion.copy(), pb.location.copy()) for pb in ARM.pose.bones}
    Z[f] = (ARM.matrix_world @ ARM.pose.bones["Hips"].head).z; TW[f] = twist_now()
zm = sum(Z.values()) / len(Z); tm_ = sum(TW.values()) / len(TW)
raw_act = act; gact = bpy.data.actions.new("B_Jog_Fwd_Loop_game"); ARM.animation_data.action = gact
def wturn(bn, ang):   # Unity: bone.rotation = AngleAxis(ang, up) * bone.rotation (turns about the bone's own pivot)
    pb = ARM.pose.bones[bn]; hd = (ARM.matrix_world @ pb.head).copy(); Mw = ARM.matrix_world @ pb.matrix
    pb.matrix = ARM.matrix_world.inverted() @ (Matrix.Translation(hd) @ Matrix.Rotation(ang, 4, "Z") @ Matrix.Translation(-hd) @ Mw); upd()
SH = {}
for f in cyc + [frames[-1]]:
    g = cyc[0] if f == frames[-1] else f
    sc.frame_set(f)
    for pb in ARM.pose.bones: pb.rotation_quaternion, pb.location = RAWP[g][pb.name]
    upd()
    pb = ARM.pose.bones["Hips"]; Mw = ARM.matrix_world @ pb.matrix
    pb.matrix = ARM.matrix_world.inverted() @ (Matrix.Translation((0, 0, (0.15 - 1) * (Z[g] - zm))) @ Mw); upd()
    cut = (tm_ + 0.5 * (TW[g] - tm_)) - TW[g]          # shown = middle + half the swing (CALM, the default); the low-pass lag is not copied
    for bn in CUT: wturn(bn, cut / len(CUT))
    SH[g] = twist_now()
    for pb in ARM.pose.bones: pb.keyframe_insert("rotation_quaternion", frame=f); pb.keyframe_insert("location", frame=f)
print("TWIST shoulders over hips swing deg raw", round(math.degrees(max(TW.values()) - min(TW.values())), 1), "game", round(math.degrees(max(SH.values()) - min(SH.values())), 1),
      "hips bounce raw cm", round((max(Z.values()) - min(Z.values())) * 100, 1))
# ---- measure: outer face of the pack (verts within 1 cm of the farthest-back point, at rest), seen from the game camera
cam.location = (-0.45, 2.27, 1.95); cam.rotation_euler = (math.radians(79), 0, math.radians(180)); upd()
CR = cam.matrix_world.to_3x3() @ Vector((1, 0, 0)); CU = cam.matrix_world.to_3x3() @ Vector((0, 1, 0))
def pts():
    dg = bpy.context.evaluated_depsgraph_get(); P = []
    for o in PACK:
        e = o.evaluated_get(dg); me = e.to_mesh(); P += [o.matrix_world @ v.co for v in me.vertices]; e.to_mesh_clear()
    return P
def bpt(bn): return ARM.matrix_world @ ARM.pose.bones[bn].head
ARM.animation_data.action = None
for pb in ARM.pose.bones: pb.rotation_quaternion = (1, 0, 0, 0); pb.location = (0, 0, 0)
upd(); R0 = pts(); my = max(p.y for p in R0); FACE = [i for i, p in enumerate(R0) if p.y > my - 0.01]
from mathutils.bvhtree import BVHTree
BODY = OB["Body_B"]
inner = []; _k = 0
for o in PACK:
    if o.name.startswith("pk_board"):
        at = o.data.attributes.get("coat_side")
        inner += [_k + j for j, v in enumerate(o.data.vertices) if (at.data[j].value == 1 if at else v.co.y < 0)]
    _k += len(o.data.vertices)
def gap():
    dg = bpy.context.evaluated_depsgraph_get(); e = BODY.evaluated_get(dg); me = e.to_mesh()
    bv = BVHTree.FromPolygons([BODY.matrix_world @ v.co for v in me.vertices], [tuple(pl.vertices) for pl in me.polygons]); e.to_mesh_clear()
    P = pts(); D = []
    for i in inner:
        loc, nrm, _, dist = bv.find_nearest(P[i])
        if loc is None: continue
        D.append(dist if (P[i] - loc).dot(nrm) > 0 else -dist)
    return min(D), max(D)
def measure(action, tag):
    ARM.animation_data.action = action
    fx, fy, ax, nk, hp, gp, sg = [], [], [], [], [], [], []
    for f in cyc:
        sc.frame_set(f); upd(); P = pts(); c = sum((P[i] for i in FACE), Vector()) / len(FACE)
        fx.append(c.dot(CR)); fy.append(c.dot(CU)); ax.append([p.dot(CR) for p in P])
        nk.append((bpt("Neck").dot(CR), bpt("Neck").dot(CU))); hp.append((bpt("Hips").dot(CR), bpt("Hips").dot(CU))); gp.append(gap())
        if PLATE: sg.append(plate_gap())
    pp = lambda v: round((max(v) - min(v)) * 100, 1)
    edge = max(max(col) - min(col) for col in zip(*ax))
    return {"outer_face_side_to_side_cm": pp(fx), "outer_face_up_down_cm": pp(fy), "any_pack_point_side_to_side_cm": round(edge * 100, 1),
        "neck_side_to_side_cm": pp([a for a, b in nk]), "neck_up_down_cm": pp([b for a, b in nk]),
        "hips_side_to_side_cm": pp([a for a, b in hp]), "hips_up_down_cm": pp([b for a, b in hp]),
        "pack_back_to_coat_gap_cm_most": round(max(b for a, b in gp) * 100, 1), "pack_back_into_coat_cm_most": round(max(0, -min(a for a, b in gp)) * 100, 1),
        "salvage_to_plate_closest_cm_most": (round(max(sg) * 100, 1) if sg else None),
        "outer_face_track_cm": [[round((x - fx[0]) * 100, 1), round((y - fy[0]) * 100, 1)] for x, y in zip(fx, fy)]}
SAL_IDX = []; _k = 0
for o in PACK:
    if not o.name.startswith("pk_"): SAL_IDX += list(range(_k, _k + len(o.data.vertices)))
    _k += len(o.data.vertices)
_smin = min(R0[i].y for i in SAL_IDX); sal_inner = [i for i in SAL_IDX if R0[i].y < _smin + 0.015]
def plate_gap():   # salvage back vs the plate's outer face: + = air between salvage and plate
    dg = bpy.context.evaluated_depsgraph_get(); e = PLATE[0].evaluated_get(dg); me = e.to_mesh()
    bv = BVHTree.FromPolygons([PLATE[0].matrix_world @ v.co for v in me.vertices], [tuple(pl.vertices) for pl in me.polygons]); e.to_mesh_clear()
    P = pts(); return min(bv.find_nearest(P[i])[3] for i in sal_inner)
rest_gap = gap()
INFO = {"option": OPT, "frames": [cyc[0], cyc[-1]], "rest_gap_cm": [round(v * 100, 1) for v in rest_gap],
        "GAME": dict(note="clip + the game's bounce cut (15% kept) + torso-twist calming (half kept); lean, lower hips, arm calming not copied", **measure(gact, "GAME")),
        "RAW": dict(note="UAL1 Jog_Fwd_Loop as it is", **measure(raw_act, "RAW"))}
for k_ in ("GAME", "RAW"): print("INFO", OPT, k_, json.dumps({a: b for a, b in INFO[k_].items() if a != "outer_face_track_cm"}))
INFO["twist_cut_bones"] = CUT; json.dump(INFO, open(f"{OUT}/run_{OPT}.json", "w"), indent=1)
ARM.animation_data.action = gact
# ---- four frames across the cycle, game camera
cd = cam.data; cd.sensor_fit = "VERTICAL"; cd.lens_unit = "FOV"; cd.angle = math.radians(70)
sc.render.resolution_x, sc.render.resolution_y = 1280, 720
Q4 = [cyc[int(round(j * len(cyc) / 4))] for j in range(4)]
for f in Q4:
    sc.frame_set(f); sc.render.filepath = f"{OUT}/run_{OPT}_{f:02d}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", f)
if OPT == "C":   # one side check of the retarget (not for the page)
    sc.frame_set(Q4[1]); cd.sensor_fit = "AUTO"; cd.lens_unit = "MILLIMETERS"; cd.lens = 50; sc.render.resolution_x = sc.render.resolution_y = 900
    t = Vector((0, 0.05, 1.0)); cam.location = (2.6, 0.12, 1.05); cam.rotation_euler = (t - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = f"{OUT}/run_C_side_check.jpg"; bpy.ops.render.render(write_still=True)
bpy.ops.wm.save_as_mainfile(filepath=f"{OUT}/pack_run_{OPT}.blend", compress=True); print("DONE", Q4)
