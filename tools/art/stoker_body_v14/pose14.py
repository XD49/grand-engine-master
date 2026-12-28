# MOB-BODY-1: v13 poses + checks. Adds waist keys to the v12 poses (stand 1, mid_stride 21, crouch_pick 41, feed 61, sit 81),
# a new dead face-up pose (101, door open for feeding), door keys, re-aims the feed stick into the new basket,
# then checks every body joint for seating (mesh overlap = seated, else the gap in mm) and lists clashes, and finds the waist range.
# usage: blender -b v13a.blend --python pose13.py -- <out.blend> <out_dir>
import bpy, bmesh, math, sys, os, json
from mathutils import Vector, Quaternion, Matrix
from mathutils.bvhtree import BVHTree
A = sys.argv[sys.argv.index("--") + 1:]; OUTB, OD = A[0], A[1]; os.makedirs(OD, exist_ok=True)
OB = bpy.data.objects; sc = bpy.context.scene
def upd(): bpy.context.view_layer.update()
AX = {"X": Vector((1, 0, 0)), "Y": Vector((0, 1, 0)), "Z": Vector((0, 0, 1))}
PARTS = [o for o in OB if "rest_q" in o]
def q(o): return Quaternion(o["rest_q"])
def hinge(n, deg):
    o = OB[n]; a = o["joint_axis"]; v = AX[a[1]] * (1 if a[0] == "+" else -1); o.rotation_quaternion = q(o) @ Quaternion(v, math.radians(deg))
def waist(yaw=0, pitch=0, roll=0):
    o = OB["chest"]; o.rotation_quaternion = q(o) @ Quaternion(AX["Z"], math.radians(yaw)) @ Quaternion(AX["X"], math.radians(pitch)) @ Quaternion(AX["Y"], math.radians(roll))
def door(deg): o = OB["grille_door"]; o.rotation_quaternion = q(o) @ Quaternion(AX["Z"], math.radians(deg))
def key(objs, fr):
    for o in objs:
        o.keyframe_insert("rotation_quaternion", frame=fr)
        if o.name == "torso": o.keyframe_insert("location", frame=fr)
NEW = [OB[n] for n in ("chest", "grille_door")]
for o in NEW: o.rotation_mode = "QUATERNION"
# ---------------------------------------------------------------- which leg is forward at mid-stride
sc.frame_set(21); upd()
lf = OB["ankle_L"].matrix_world.translation.y < OB["ankle_R"].matrix_world.translation.y
WAIST = {1: (0, 0, 0), 21: ((8 if lf else -8), 4, 0), 41: (0, 15, 0), 61: (0, 8, 0), 81: (0, 10, 0)}
DOOR = {1: 0, 21: 0, 41: 0, 61: 120, 81: 0}
for fr in WAIST:
    sc.frame_set(fr); waist(*WAIST[fr]); door(DOOR[fr]); key(NEW, fr)
# ---------------------------------------------------------------- dead, face up (101)
sc.frame_set(1); upd()
for o in PARTS:
    o.rotation_mode = "QUATERNION"; o.rotation_quaternion = q(o)
    if o.name == "torso": o.location = Vector(o["rest_loc"])
T = OB["torso"]; T.rotation_quaternion = q(T) @ Quaternion(AX["X"], math.radians(-90))
waist(12, -6, 6); door(140)
for n, d in (("thigh_L", -12), ("shin_L", 22), ("thigh_R", -4), ("shin_R", 8), ("upper_arm_L", -25), ("forearm_L", 20),
             ("upper_arm_R", 15), ("forearm_R", -30), ("head", 35), ("ankle_L", 30), ("ankle_R", 20)):
    hinge(n, d)
upd()
lo = min((o.matrix_world @ v.co).z for o in OB if o.type == "MESH" and o.name not in ("stick",) for v in o.data.vertices)
T.location = Vector(T["rest_loc"]) + Vector((0, 0, -lo + 0.002)); upd()
key(PARTS, 101)
sc.frame_end = 101
for o in PARTS:
    ad = o.animation_data
    if ad and ad.action:
        try: fcs = ad.action.fcurves
        except AttributeError: fcs = [fc for l in ad.action.layers for s in l.strips for cb in s.channelbags for fc in cb.fcurves]
        for fc in fcs:
            for kp in fc.keyframe_points: kp.interpolation = "CONSTANT"
sc.timeline_markers.new("dead_face_up", frame=101)
# ---------------------------------------------------------------- feed: stick far end into the new basket (stick key only)
sc.frame_set(61); upd(); ST = OB["stick"]; BAS = OB["basket"]
ys = [v.co.y for v in ST.data.vertices]; y_lo, y_hi = min(ys), max(ys)
fa = OB["finger_a1_L"].matrix_world.translation; MW = ST.matrix_world
e_lo, e_hi = MW @ Vector((0, y_lo, 0)), MW @ Vector((0, y_hi, 0))
far_local = y_hi if (e_lo - fa).length < (e_hi - fa).length else y_lo
tgt = BAS.matrix_world @ Vector((0, -0.03, -0.045))
d = (tgt - fa).normalized(); ax = Vector((0, 1 if far_local > 0 else -1, 0)); qq = ax.rotation_difference(d)
Mn = qq.to_matrix().to_4x4(); Mn.translation = tgt - (qq @ Vector((0, far_local, 0)))
ST.rotation_mode = "QUATERNION"; ST.matrix_world = Mn; upd(); ST.keyframe_insert("rotation_quaternion", frame=61); ST.keyframe_insert("location", frame=61)
# ---------------------------------------------------------------- checks
def bvh(o, keep=None):
    bm = bmesh.new(); bm.from_mesh(o.data); bm.transform(o.matrix_world)
    if keep:
        for f in [f for f in bm.faces if not keep(f)]: bm.faces.remove(f)
    t = BVHTree.FromBMesh(bm); vs = [v.co.copy() for v in bm.verts if v.link_faces]; bm.free(); return t, vs
def gap(a, b):
    ta, va = bvh(a); tb, vb = bvh(b)
    if ta.overlap(tb): return 0.0
    return min(min((tb.find_nearest(p)[3] for p in va)), min((ta.find_nearest(p)[3] for p in vb)))
JOINTS = [("torso", "hip_L"), ("torso", "hip_R"), ("hip_L", "thigh_L"), ("hip_R", "thigh_R"), ("chest", "upper_arm_L"), ("chest", "upper_arm_R"),
          ("chest", "head"), ("chest", "torso")]
POSES = {"stand": 1, "mid_stride": 21, "crouch_pick": 41, "feed": 61, "sit_on_log": 81, "dead_face_up": 101}
SOLID = [o for o in OB if o.type == "MESH" and o.name not in ("embers", "fuel", "snow")]
JP = {tuple(sorted(j)) for j in JOINTS}
FAM = set()
for o in SOLID:
    if o.parent and o.parent.type == "MESH": FAM.add(tuple(sorted((o.name, o.parent.name))))
ALLOW = {("basket", "chest"), ("grille_door", "stick"), ("basket", "stick"), ("chest", "stick")}
REP = {}
for pn, fr in POSES.items():
    sc.frame_set(fr); upd(); r = {"joints_gap_mm": {}, "clashes": []}
    for a, b in JOINTS: r["joints_gap_mm"][f"{a}-{b}"] = round(gap(OB[a], OB[b]) * 1000, 1)
    TB = {o.name: bvh(o)[0] for o in SOLID}
    for i, a in enumerate(SOLID):
        for b in SOLID[i + 1:]:
            k = tuple(sorted((a.name, b.name)))
            if k in JP or k in FAM or k in ALLOW: continue
            if TB[a.name].overlap(TB[b.name]): r["clashes"].append("-".join(k))
    if pn == "dead_face_up": r["lowest_z_m"] = round(min((o.matrix_world @ v.co).z for o in SOLID if o.name != "stick" for v in o.data.vertices), 4)
    REP[pn] = r; print("POSE", pn, json.dumps(r))
# ---------------------------------------------------------------- waist range: chest (minus its ball) must not hit the lower body
sc.frame_set(1); upd(); CH = OB["chest"]; WP = CH.matrix_world.translation.copy()
def far_from_ball(f): return min((v.co - WP).length for v in f.verts) > 0.074
def clear(yaw, pitch, roll):
    waist(yaw, pitch, roll); upd()
    tc, _ = bvh(CH, far_from_ball); tt, _ = bvh(OB["torso"])
    hit = bool(tc.overlap(tt))
    ok_arms = not any(bvh(CH, far_from_ball)[0].overlap(bvh(OB[n])[0]) for n in ("hip_L", "hip_R", "thigh_L", "thigh_R"))
    return (not hit) and ok_arms
RNG = {}
for nm, f in (("yaw_pos", lambda d: (d, 0, 0)), ("yaw_neg", lambda d: (-d, 0, 0)), ("pitch_fwd", lambda d: (0, d, 0)), ("pitch_back", lambda d: (0, -d, 0)),
              ("roll_pos", lambda d: (0, 0, d)), ("roll_neg", lambda d: (0, 0, -d))):
    m = 0
    for dd in range(1, 61):
        if clear(*f(dd)): m = dd
        else: break
    RNG[nm] = m
waist(0, 0, 0); sc.frame_set(1); upd()
print("RANGE", RNG)
json.dump({"poses": REP, "pose_frames": POSES, "waist_keys_deg_yaw_pitch_roll": {str(k): v for k, v in WAIST.items()}, "left_leg_forward_at_21": lf,
           "waist_free_range_deg": RNG}, open(os.path.join(OD, "check_v14.json"), "w"), indent=1)
sc.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, compress=True); print("SAVED", OUTB)
