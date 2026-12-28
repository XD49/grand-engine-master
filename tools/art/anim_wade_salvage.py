"""ANIM-1 r6: salvage the Rokoko 'Newton' legs-visible wade (w14c_wadelegs_s33) onto body A2b.

blender -b --factory-startup --python tools/art/anim_wade_salvage.py -- out=<frames dir> [render=1]

Position-based retarget (Newton bone axes differ from ours, so joints, not rotations, are transferred):
  * legs: source hip->knee->ankle->toe vectors, scaled to A2b leg length, then
      - hips pinned higher: the lowest foot is set to Ht = 0.93 x leg length below the hip joint
        (source crouches at ~0.65-0.75), keeping 30% of the source bob; the swing foot keeps its height above ground
      - trailing knee softened: a foot behind the hip is lowered toward the ground (drag, not a folded shin)
      - analytic two-bone IK with the source knee as pole
  * hips: source yaw/roll kept, 10 deg forward tilt added; spine chain lean keyed (total ~35 deg nominal), head counter-tilt
  * arms: keyed, reaching forward/out in counter-swing to the legs (as in the approved w14_snow_plain_s11)
  * one two-step loop picked where the pose repeats best, 12-frame crossfade, in place (no root motion)
  * two timings: the clip's own (about 1.5 s per step) and 1.0 s per step
"""
import bpy, sys, os, math, json
from mathutils import Vector, Quaternion, Matrix

ARGS = dict(a.split("=", 1) for a in sys.argv[sys.argv.index("--") + 1:]) if "--" in sys.argv else {}
ROOT = os.path.join(os.getcwd(), "ArtSource/Characters/AnimCheck").replace("\\", "/")
SRC = f"{ROOT}/_ref/gen/rokoko/w14c_wadelegs_s33_conv_full5s.fbx"
BODY = f"{ROOT}/A2b/BodyA2b_gate2.blend"
OUT = ARGS.get("out", f"{ROOT}/_gates/wade_salvage")
os.makedirs(OUT, exist_ok=True)
FPS = 30
note = {}

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
sc.render.fps = FPS

# ---------------- source joints ----------------
before = set(bpy.data.objects)
bpy.ops.import_scene.fbx(filepath=SRC, automatic_bone_orientation=False)
src_objs = [o for o in bpy.data.objects if o not in before]
src = next(o for o in src_objs if o.type == "ARMATURE")
JN = ["Hips", "Spine1", "LeftThigh", "LeftShin", "LeftFoot", "LeftToe", "RightThigh", "RightShin", "RightFoot", "RightToe"]
S = []
for f in range(1, 154):
    sc.frame_set(f)
    M = src.matrix_world
    S.append({j: M @ src.pose.bones[j].head for j in JN})
for o in src_objs: bpy.data.objects.remove(o)
for a in list(bpy.data.actions): bpy.data.actions.remove(a)
n_src = len(S)

# ---------------- target body ----------------
with bpy.data.libraries.load(BODY, link=False) as (sd, dd):
    dd.objects = list(sd.objects)
arm = mesh = None
for o in dd.objects:
    if o is None or o.name.startswith("BoneViz") or o.type not in ("ARMATURE", "MESH"): continue
    sc.collection.objects.link(o)
    if o.type == "ARMATURE": arm = o
for o in dd.objects:
    if o is not None and o.type == "MESH" and o.parent == arm and not o.name.startswith("BoneViz"): mesh = o
for o in dd.objects:
    if o is not None and o.name.startswith("BoneViz"): bpy.data.objects.remove(o)
arm.animation_data_clear(); arm.location = (0, 0, 0); arm.rotation_euler = (0, 0, 0)
arm.name = "Arm_A2b"; mesh.name = "Body_A2b"
bpy.context.view_layer.update()
B = arm.data.bones
R = {b.name: b.matrix_local.to_quaternion() for b in B}
H = {b.name: b.matrix_local.translation.copy() for b in B}
def seg(a, b): return (H[b] - H[a]).length
LA = {s: seg(s + "UpperLeg", s + "LowerLeg") for s in ("Left_", "Right_")}
LB = {s: seg(s + "LowerLeg", s + "Foot") for s in ("Left_", "Right_")}
LF = {s: seg(s + "Foot", s + "Toes") for s in ("Left_", "Right_")}
LEG = (LA["Left_"] + LB["Left_"])
ANKLE_Z = H["Left_Foot"].z
note["a2b_leg_m"] = round(LEG, 3); note["a2b_ankle_z"] = round(ANKLE_Z, 3)
order = []
def walk(b):
    order.append(b)
    for c in b.children: walk(c)
for b in B:
    if b.parent is None: walk(b)

# ---------------- source -> target leg positions (hip-joint relative) ----------------
src_leg = (S[0]["LeftShin"] - S[0]["LeftThigh"]).length + (S[0]["LeftFoot"] - S[0]["LeftShin"]).length
k = LEG / src_leg
def legvecs(i):
    out = {}
    for s, n in (("Left_", "Left"), ("Right_", "Right")):
        h = S[i][n + "Thigh"]
        out[s] = dict(knee=(S[i][n + "Shin"] - h) * k, foot=(S[i][n + "Foot"] - h) * k, toe=(S[i][n + "Toe"] - S[i][n + "Foot"]).normalized())
    lat = (S[i]["LeftThigh"] - S[i]["RightThigh"]).normalized()
    up = (S[i]["Spine1"] - S[i]["Hips"]).normalized()
    out["lat"] = lat; out["up"] = up
    return out
V = [legvecs(i) for i in range(n_src)]

# best loop window: two steps (same leg leading again), 75-110 frames long
def dist(i, j):
    return sum(((V[i][s][p] - V[j][s][p]).length for s in ("Left_", "Right_") for p in ("knee", "foot")))
best = min(((dist(i, j), i, j) for i in range(6, 36) for j in range(i + 75, min(i + 111, n_src - 6))), key=lambda t: t[0])
_, I0, I1 = best
N = I1 - I0
note["loop_src_frames"] = [I0 + 1, I1 + 1]; note["loop_err_m"] = round(best[0], 3); note["step_s_clip"] = round(N / 2 / FPS, 2)
XF = 12
def lerpv(a, b, t): return a * (1 - t) + b * t
def mix(a, b, t):
    out = {}
    for s in ("Left_", "Right_"):
        out[s] = {p: lerpv(a[s][p], b[s][p], t) for p in ("knee", "foot", "toe")}
        out[s]["toe"] = out[s]["toe"].normalized()
    out["lat"] = lerpv(a["lat"], b["lat"], t).normalized(); out["up"] = lerpv(a["up"], b["up"], t).normalized()
    return out
LOOP = []
for t in range(N):
    v = V[I0 + t]
    if t >= N - XF:  # fade the tail into the frames just before the loop start
        w = (t - (N - XF) + 1) / XF
        v = mix(v, V[I0 - (N - t)], w)
    LOOP.append(v)

def resample(seq, n):
    out = []
    for i in range(n):
        x = i * len(seq) / n; a = int(x) % len(seq); b = (a + 1) % len(seq)
        out.append(mix(seq[a], seq[b], x - int(x)))
    return out

# ---------------- pose solve ----------------
X = Vector((1, 0, 0)); Y = Vector((0, 1, 0)); Z = Vector((0, 0, 1))
def rx(deg): return Quaternion(X, math.radians(deg))
LEAN = {"Hips": 10, "Spine": 10, "Chest": 9, "UpperChest": 6, "Neck": -12, "Head": -10}
HT = 0.93 * LEG

def ik(hip, foot, pole, a, b):
    d = foot - hip; L = d.length
    L = min(max(L, abs(a - b) + 1e-3), a + b - 1e-4)
    u = d.normalized(); foot = hip + u * L
    v = (pole - hip); v = (v - u * v.dot(u))
    v = v.normalized() if v.length > 1e-6 else Y * -1
    ca = (a * a + L * L - b * b) / (2 * a * L); sa = math.sqrt(max(0, 1 - ca * ca))
    return hip + u * (a * ca) + v * (a * sa), foot

def solve(frames, act_name):
    act = bpy.data.actions.new(act_name); act.use_fake_user = True
    arm.animation_data_create(); arm.animation_data.action = act
    for pb in arm.pose.bones: pb.rotation_mode = "QUATERNION"
    n = len(frames)
    # stance depth (lowest foot below hip joint) for the bob
    D = [max(-fr["Left_"]["foot"].z, -fr["Right_"]["foot"].z) for fr in frames]
    Dm = sum(D) / n
    kmax = {"Left_": 0, "Right_": 0}
    for fi, fr in enumerate(frames):
        ph = fi / n
        Q = {}
        # hips: source yaw/roll from the thigh line, plus lean
        lat = fr["lat"]
        q_yr = X.rotation_difference(lat)
        Q["Hips"] = q_yr @ rx(LEAN["Hips"]) @ R["Hips"]
        dH = Q["Hips"] @ R["Hips"].inverted()
        ht = HT + 0.3 * (D[fi] - Dm)
        hipj = {s: dH @ (H[s + "UpperLeg"] - H["Hips"]) for s in ("Left_", "Right_")}
        hips_z = ANKLE_Z + ht - (hipj["Left_"].z + hipj["Right_"].z) / 2
        hips_pos = Vector((0, 0, hips_z))
        # legs: positions
        legs = {}
        for s in ("Left_", "Right_"):
            f = fr[s]["foot"].copy()
            shift = ht - D[fi]
            f.z -= shift
            hh = f.z + ht                     # height of this ankle above its plant level
            behind = f.y                      # forward is -Y
            if behind > 0.05 and hh > 0:
                hh *= max(0.3, 1 - (behind - 0.05) / 0.3)
            f.z = hh - ht
            hj = hips_pos + hipj[s]
            pole = hj + fr[s]["knee"] + (Vector((0, -0.3, 0)))
            kn, ft = ik(hj, hj + f, pole, LA[s], LB[s])
            toe = ft + fr[s]["toe"] * LF[s]
            legs[s] = (hj, kn, ft, toe)
            kang = math.degrees((kn - hj).angle(ft - kn)); kmax[s] = max(kmax[s], kang)
        # arms: counter-swing driven by which thigh is forward
        def fwd_of(s): return -(legs[s][1] - legs[s][0]).normalized().y
        sw = max(-1, min(1, (fwd_of("Right_") - fwd_of("Left_")) / 1.2))   # + = right leg forward -> left arm forward
        arm_dir = {}
        for s, side, swing in (("Left_", 1, sw), ("Right_", -1, -sw)):
            al = math.radians(20 + 45 * swing); be = math.radians(24)
            up = Vector((side * math.sin(be), -math.sin(al) * math.cos(be), -math.cos(al) * math.cos(be))).normalized()
            el = math.radians(28 + 22 * max(0, swing))
            fp = Vector((0, -1, 0.35)); fp = (fp - up * fp.dot(up)).normalized()
            lo = (up * math.cos(el) + fp * math.sin(el)).normalized()
            arm_dir[s] = (up, lo)
        # walk the hierarchy
        for b in order:
            nm = b.name
            if nm == "Hips":
                q = Q["Hips"]
            else:
                p = b.parent.name
                follow = Q[p] @ R[p].inverted() @ R[nm]
                dP = Q[p] @ R[p].inverted()
                if nm in LEAN:
                    q = dP @ rx(LEAN[nm]) @ R[nm]
                elif nm.endswith("UpperLeg") or nm.endswith("LowerLeg") or nm.endswith("_Foot"):
                    s = nm.split("_")[0] + "_"; hj, kn, ft, toe = legs[s]
                    tgt = {"UpperLeg": kn - hj, "LowerLeg": ft - kn, "Foot": toe - ft}[nm.split("_", 1)[1]]
                    cur = follow @ Y
                    q = cur.rotation_difference(tgt.normalized()) @ follow
                elif nm.endswith("UpperArm") or nm.endswith("LowerArm"):
                    s = nm.split("_")[0] + "_"
                    dC = Q["UpperChest"] @ R["UpperChest"].inverted()
                    tgt = dC @ arm_dir[s][0 if nm.endswith("UpperArm") else 1]
                    cur = follow @ Y
                    q = cur.rotation_difference(tgt) @ follow
                else:
                    q = follow
            Q[nm] = q
            pb = arm.pose.bones[nm]
            if b.parent:
                Rrel = R[b.parent.name].inverted() @ R[nm]
                pb.rotation_quaternion = Rrel.inverted() @ Q[b.parent.name].inverted() @ q
            else:
                pb.rotation_quaternion = R[nm].inverted() @ q
            pb.keyframe_insert("rotation_quaternion", frame=fi + 1)
        pbh = arm.pose.bones["Hips"]
        pbh.location = R["Hips"].inverted() @ (hips_pos - H["Hips"])
        pbh.keyframe_insert("location", frame=fi + 1)
    # cyclic: key frame n+1 = frame 1 by modifiers
    for lay in act.layers:
        for st in lay.strips:
            for cb in st.channelbags:
                for fc in cb.fcurves: fc.modifiers.new("CYCLES")
    return act, {s: round(v) for s, v in kmax.items()}

VERS = [("clip", LOOP), ("1s", resample(LOOP, int(round(2 * 1.0 * FPS))))]
acts = {}
for tag, seq in VERS:
    act, km = solve(seq, f"A2b_Wade_{tag}")
    acts[tag] = (act, len(seq))
    note[f"{tag}_frames"] = len(seq); note[f"{tag}_step_s"] = round(len(seq) / 2 / FPS, 2); note[f"{tag}_knee_max_deg"] = km
print("NOTE", json.dumps(note))
json.dump(note, open(f"{OUT}/notes.json", "w"), indent=1)

blend = f"{ROOT}/A2b/BodyA2b_wade_salvage_v01.blend"
bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath(blend))
print("SAVED", blend)

# ---------------- render (Workbench, side view, character faces right) ----------------
if ARGS.get("render", "1") == "1":
    sc.render.engine = "BLENDER_WORKBENCH"
    sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "SINGLE"; sh.single_color = (0.55, 0.56, 0.58); sh.show_shadows = True
    sc.render.resolution_x, sc.render.resolution_y = 600, 720
    sc.view_settings.view_transform = "Standard"
    w = bpy.data.worlds.new("w"); sc.world = w; w.color = (0.75, 0.77, 0.8)
    bpy.ops.mesh.primitive_plane_add(size=6, location=(0, 0, 0))
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.type = "ORTHO"; cam.data.ortho_scale = 2.45
    cam.location = (-6, 0, 1.0); cam.rotation_euler = (math.radians(90), 0, math.radians(-90))
    for tag, (act, n) in acts.items():
        arm.animation_data.action = act
        for f in range(1, n + 1, int(ARGS.get("every", "1"))):
            sc.frame_set(f)
            sc.render.filepath = os.path.abspath(f"{OUT}/{tag}_{f:03d}.png")
            bpy.ops.render.render(write_still=True)
    print("RENDERED")
