"""ANIM-1 gate 3: retarget UAL (Quaternius, CC0) clips onto bodies A, B, C2 by bone mapping.

blender -b --python tools/art/anim_retarget.py -- out=<frames dir> [clips=Idle_Loop,...] [render=1]

Method (world-rotation transfer relative to rest):
  tgt_Q(f) = dW(f) * tgt_ref,  dW(f) = src_W(f) * src_W_rest^-1   (all in a shared world frame)
  tgt_ref  = the target posed so each mapped bone points like the source rest bone (T-pose, same facing).
  Unmapped bones keep their reference local turn. Hips translation = source pelvis offset * height ratio,
  with the forward drift of the loop removed (in place).
"""
import bpy, sys, os, math, json
from mathutils import Vector, Quaternion, Matrix
sys.path.insert(0, os.path.join(os.getcwd(), "tools", "art"))
import anim_lib as L

ARGS = dict(a.split("=", 1) for a in sys.argv[sys.argv.index("--") + 1:]) if "--" in sys.argv else {}
ROOT = os.path.join(os.getcwd(), "ArtSource/Characters/AnimCheck").replace("\\", "/")
REF = f"{ROOT}/_ref/UAL1_Standard_RM.fbx"
CLIPS = ARGS.get("clips", "Idle_Loop,Walk_Loop,Jog_Fwd_Loop,Sprint_Loop").split(",")
BODIES = [(t, f"{ROOT}/{t}/Body{t}_gate2.blend") for t in ARGS.get("bodies", "A,B,C2").split(",")]
SPREAD = math.radians(float(ARGS.get("spread", "0")))   # extra upper-arm spread (preview of a Unity-side arm spread)
SPACING = 1.25

MAP = {"pelvis": "Hips", "spine_01": "Spine", "spine_02": "Chest", "spine_03": "UpperChest", "neck_01": "Neck", "Head": "Head"}
for s, S in (("l", "Left_"), ("r", "Right_")):
    MAP.update({f"clavicle_{s}": S + "Shoulder", f"upperarm_{s}": S + "UpperArm", f"lowerarm_{s}": S + "LowerArm",
                f"hand_{s}": S + "Hand", f"thigh_{s}": S + "UpperLeg", f"calf_{s}": S + "LowerLeg",
                f"foot_{s}": S + "Foot", f"ball_{s}": S + "Toes"})
    for f_src, f_tgt in (("thumb", "Thumb"), ("index", "Index"), ("middle", "Middle"), ("ring", "Ring"), ("pinky", "Pinky")):
        for k, seg in ((1, "Proximal"), (2, "Intermediate"), (3, "Distal")):
            MAP[f"{f_src}_0{k}_{s}"] = S + f_tgt + seg

AIMED = ("Shoulder", "UpperArm", "LowerArm", "Hand", "UpperLeg", "LowerLeg", "Foot", "Toes")

def rotq(m): return m.to_3x3().normalized().to_quaternion()

# ---------------- scene ----------------
L.reset()
before = set(bpy.data.objects)
bpy.ops.import_scene.fbx(filepath=REF, automatic_bone_orientation=False)
ref_objs = [o for o in bpy.data.objects if o not in before]
src = next(o for o in ref_objs if o.type == "ARMATURE"); src.name = "UAL_mannequin"
src.rotation_euler.z += math.pi           # UAL imports facing +Y (object euler Z = pi); turn it to face -Y like our bodies
src.location = (0, 0, 0)
bpy.context.view_layer.update()

def load_body(tag, path):
    with bpy.data.libraries.load(path, link=False) as (src_d, dst):
        dst.objects = [n for n in src_d.objects]
    arm = mesh = None
    for o in dst.objects:
        if o is None or o.type not in ("ARMATURE", "MESH") or o.name.startswith("BoneViz"): continue
        bpy.context.scene.collection.objects.link(o)
        if o.type == "ARMATURE": arm = o
    for o in dst.objects:
        if o is not None and o.type == "MESH" and o.parent == arm and not o.name.startswith("BoneViz"): mesh = o
    for o in dst.objects:
        if o is not None and o.name.startswith("BoneViz"): bpy.data.objects.remove(o)
    arm.name = f"Arm_{tag}"; mesh.name = f"Body_{tag}"
    arm.animation_data_clear()
    return arm, mesh

bodies = {t: load_body(t, p) for t, p in BODIES}
for i, (t, (arm, mesh)) in enumerate(bodies.items()):
    arm.location = ((i + 1) * SPACING, 0, 0)
bpy.context.view_layer.update()

src_mw = src.matrix_world.copy(); src_rq = rotq(src_mw)

def src_world(frame):
    bpy.context.scene.frame_set(frame)
    out = {}
    for pb in src.pose.bones:
        out[pb.name] = (src_rq @ rotq(pb.matrix), src_mw @ pb.head)
    return out

src_rest = {b.name: (src_rq @ rotq(b.matrix_local), src_mw @ b.head_local, src_rq @ (b.tail_local - b.head_local).normalized())
            for b in src.data.bones}
pel_rest_z = src_rest["pelvis"][1].z
notes = {}

def reference(arm, tag):
    """Local turns that point each mapped target bone along the source rest direction (in armature space)."""
    tm = {v: k for k, v in MAP.items() if v in arm.data.bones}
    acc = {}; local = {}; dev = {}
    for b in arm.data.bones:
        par = acc[b.parent.name] if b.parent else Quaternion()
        own = Quaternion()
        # only limbs get an aim correction: spine/head/fingers are 'same neutral pose, different bone convention'
        if b.name in tm and tm[b.name] in src_rest and any(k in b.name for k in AIMED):
            cur = par @ (b.tail_local - b.head_local).normalized()
            want = src_rest[tm[b.name]][2]
            own = cur.rotation_difference(want)
            ang = math.degrees(own.angle)
            if ang > 8: dev[b.name] = round(ang, 1)
        acc[b.name] = own @ par
        R = b.matrix_local.to_quaternion()
        local[b.name] = R.inverted() @ (par.inverted() @ own @ par) @ R
    # world (armature space) reference orientation of each bone
    refQ = {}
    for b in arm.data.bones:
        R = b.matrix_local.to_quaternion()
        if b.parent:
            Rp = b.parent.matrix_local.to_quaternion()
            refQ[b.name] = refQ[b.parent.name] @ (Rp.inverted() @ R) @ local[b.name]
        else:
            refQ[b.name] = R @ local[b.name]
    notes.setdefault(tag, {})["rest_corrections_deg"] = dev
    notes[tag]["unmapped_target_bones"] = [b.name for b in arm.data.bones if b.name not in tm]
    return tm, local, refQ

def bake(clip):
    act_name = next(a.name for a in bpy.data.actions if a.name.endswith("|" + clip) or a.name == clip)
    src.animation_data.action = bpy.data.actions[act_name]
    f0, f1 = [int(round(v)) for v in bpy.data.actions[act_name].frame_range]
    frames = list(range(f0, f1 + 1))
    S = [src_world(f) for f in frames]
    # in-place: remove the straight-line drift of the pelvis over the loop (root motion)
    p0 = S[0]["pelvis"][1]; p1 = S[-1]["pelvis"][1]; n = max(1, len(frames) - 1)
    for tag, (arm, mesh) in bodies.items():
        tm, local, refQ = REFS[tag]
        k = arm.data.bones["Hips"].head_local.z / pel_rest_z
        act = bpy.data.actions.new(f"{tag}_{clip}"); act.use_fake_user = True; arm.animation_data_create(); arm.animation_data.action = act
        for p in arm.pose.bones: p.rotation_mode = "QUATERNION"
        for i, f in enumerate(frames):
            W = S[i]; Q = {}
            for b in arm.data.bones:
                R = b.matrix_local.to_quaternion()
                parQ = Q[b.parent.name] if b.parent else Quaternion()
                Rrel = (b.parent.matrix_local.to_quaternion().inverted() @ R) if b.parent else R
                if b.name in tm and tm[b.name] in W:
                    s = tm[b.name]
                    dW = W[s][0] @ src_rest[s][0].inverted()
                    Q[b.name] = dW @ refQ[b.name]
                    if SPREAD and any(k in b.name for k in ("UpperArm", "LowerArm", "Hand", "Thumb", "Index", "Middle", "Ring", "Pinky")):
                        Q[b.name] = Quaternion((0, 1, 0), -SPREAD if b.name.startswith("Left_") else SPREAD) @ Q[b.name]
                else:
                    Q[b.name] = parQ @ Rrel @ local[b.name]
                Lq = Rrel.inverted() @ parQ.inverted() @ Q[b.name]
                pb = arm.pose.bones[b.name]; pb.rotation_quaternion = Lq
                pb.keyframe_insert("rotation_quaternion", frame=f)
            off = W["pelvis"][1] - src_rest["pelvis"][1]
            drift = (p1 - p0) * (i / n); off = off - Vector((drift.x, drift.y, 0))
            off.x -= (S[0]["pelvis"][1] - src_rest["pelvis"][1]).x; off.y -= (S[0]["pelvis"][1] - src_rest["pelvis"][1]).y
            hb = arm.data.bones["Hips"]; pb = arm.pose.bones["Hips"]
            pb.location = hb.matrix_local.to_quaternion().inverted() @ (off * k)
            pb.keyframe_insert("location", frame=f)
    return frames, act_name

REFS = {t: reference(arm, t) for t, (arm, mesh) in bodies.items()}
baked = {}
for clip in CLIPS:
    baked[clip] = bake(clip)
    print("BAKED", clip, baked[clip][0][0], baked[clip][0][-1])

def set_clip(clip):
    src.animation_data.action = bpy.data.actions[baked[clip][1]]
    for t, (arm, mesh) in bodies.items(): arm.animation_data.action = bpy.data.actions[f"{t}_{clip}"]

OUT = ARGS.get("out", f"{ROOT}/_gates/g3")
os.makedirs(OUT, exist_ok=True)
json.dump(notes, open(f"{OUT}/notes.json", "w"), indent=1)

# ---------------- save one gate3 blend per body (body + mannequin, all four clips) ----------------
blend_tmp = f"{OUT}/_all.blend"
bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath(blend_tmp))

# ---------------- render ----------------
if ARGS.get("render", "1") == "1":
    # UAL clips also key the armature OBJECT (turn + root motion); strip those channels for display only
    dropped = set()
    for clip in CLIPS:
        act = bpy.data.actions[baked[clip][1]]
        for lay in act.layers:
            for st in lay.strips:
                for cb in st.channelbags:
                    for fc in list(cb.fcurves):
                        if not fc.data_path.startswith("pose."): dropped.add(fc.data_path); cb.fcurves.remove(fc)
    print("DROPPED", sorted(dropped))
    src.rotation_euler = (0, 0, math.pi + math.pi)   # face -Y (object euler pi = +Y as imported)
    cam = L.setup_render((1300, 520))
    sc = bpy.context.scene
    sc.render.resolution_percentage = 100
    figs = [src] + [bodies[t][0] for t in bodies]
    for clip in CLIPS:
        set_clip(clip); frames = baked[clip][0]
        for view in ("front", "side"):
            # side view: line the figures up along +Y and look from +X (figures keep their own turn)
            for i, o in enumerate(figs): o.location = (i * SPACING, 0, 0) if view == "front" else (0, i * SPACING, 0)
            mid = (len(figs) - 1) / 2 * SPACING
            tgt = (mid, 0, 0.92) if view == "front" else (0, mid, 0.92)
            L.aim(cam, view, tgt, 5.4)
            base = src.location.copy()
            for f in frames[::int(ARGS.get('every', '1'))]:
                src.location = base; sc.frame_set(f); bpy.context.view_layer.update()
                pw = src.matrix_world @ src.pose.bones["pelvis"].head      # cancel the mannequin's root motion for display
                src.location = base + Vector((base.x - pw.x, base.y - pw.y, 0)); bpy.context.view_layer.update()
                sc.render.filepath = os.path.abspath(f"{OUT}/{clip}_{view}_{f:03d}.png")
                bpy.ops.render.render(write_still=True)
            src.location = base
        for i, o in enumerate(figs): o.location = (i * SPACING, 0, 0)
    print("RENDERED")

# per-body blends: reopen the combined file and strip the other bodies
_sv = ARGS.get("save", "1")
for tag in ([t for t in bodies if _sv == "1" or t in _sv.split(",")] if _sv != "0" else []):
    bpy.ops.wm.open_mainfile(filepath=os.path.abspath(blend_tmp))
    for t in bodies:
        if t != tag:
            for n in (f"Arm_{t}", f"Body_{t}"):
                if n in bpy.data.objects: bpy.data.objects.remove(bpy.data.objects[n])
    for a in list(bpy.data.actions):
        if any(a.name.startswith(f"{t}_") for t in bodies if t != tag): bpy.data.actions.remove(a)
    arm = bpy.data.objects[f"Arm_{tag}"]; arm.location = (SPACING, 0, 0)
    arm.animation_data.action = bpy.data.actions[f"{tag}_{CLIPS[0]}"]
    bpy.ops.wm.save_as_mainfile(filepath=os.path.abspath(f"{ROOT}/{tag}/Body{tag}_gate3{ARGS.get('suffix', '')}.blend"))
os.remove(blend_tmp)
print("SAVED")
