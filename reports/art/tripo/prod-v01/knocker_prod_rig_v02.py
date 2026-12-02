"""Knocker A production route v01, steps 2-4 (v02 = v01 + hammer-zone rule for tiny parts: two hammer-head rivets had gone to the right foot): rig, 5 actions, FBX export for Unity, key-pose renders.
Input: prod-v01/PH_KnockerA_prod_clean_v01.blend (step 1, never saved over). Front = Blender -Y throughout.
  feet midpoint moved to the origin (x shift only), slit-red texels on the hammer head painted out,
  12 bones, rigid weights: every part goes whole to one bone (big parts by body region, the 228 tiny ones to the bone of the nearest big part),
  actions at 30 fps: idle, walk (in place), smash (hit frame noted), hit_react, death,
  FBX: armature + mesh, -Z forward / Y up, FBX_SCALE_ALL, scale 1, no leaf bones, all actions baked -> Unity faces +Z, feet at the root.
Renders (Eevee): bone-colour check (front, 3/4), key poses per action (3/4 camera), a walk GIF frame set.
Run: blender.exe -b prod-v01/PH_KnockerA_prod_clean_v01.blend --python prod-v01/knocker_prod_rig_v02.py [-- dryrun]
Writes (refuses to overwrite): prod-v01/PH_KnockerA_rig_v02.blend, export/KnockerA_rig_v02.fbx, export/T_KnockerA_rig_v02.png,
  export/T_KnockerA_rig_v02_emit.png, stats_rig_v02.json, renders/KnA_rig_v02_*.png, renders/gif_walk_v02/*.png
"""
import bpy, bmesh, os, sys, json, math, time
import numpy as np
from mathutils import Vector, Matrix, Quaternion, Euler

T0 = time.time()
HERE = os.path.dirname(os.path.abspath(__file__))
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
DRY = "dryrun" in ARGS
EXP = os.path.join(HERE, "export"); RDIR = os.path.join(HERE, "renders"); GDIR = os.path.join(RDIR, "gif_walk_v02")
OUT_BLEND = os.path.join(HERE, "PH_KnockerA_rig_v02.blend"); OUT_FBX = os.path.join(EXP, "KnockerA_rig_v02.fbx")
OUT_TEX = os.path.join(EXP, "T_KnockerA_rig_v02.png"); OUT_EMIT = os.path.join(EXP, "T_KnockerA_rig_v02_emit.png")
OUT_STATS = os.path.join(HERE, "stats_rig_v02.json")
if not DRY and any(os.path.exists(p) for p in (OUT_BLEND, OUT_FBX, OUT_TEX, OUT_EMIT, OUT_STATS, GDIR)): sys.exit("exists: never overwrite, bump the version")
FPS = 30
SLIT = (1.0, 0x3B / 255, 0x2E / 255); HIDE_WORN = (0x8A / 255, 0x4A / 255, 0x3A / 255)

sc = bpy.context.scene; sc.render.fps = FPS; sc.render.fps_base = 1
K = bpy.data.objects["KnockerA_prod"]; me = K.data
K.rotation_mode = "XYZ"; K.rotation_euler = (0, 0, 0)

# ---------------- parts: centroid, size, vertex lists ----------------
pv = {}
for v in me.vertices:
    for e in v.groups: pv.setdefault(K.vertex_groups[e.group].name, []).append(v.index)
def box(ids):
    cs = [me.vertices[i].co for i in ids]
    mn = Vector((min(c.x for c in cs), min(c.y for c in cs), min(c.z for c in cs))); mx = Vector((max(c.x for c in cs), max(c.y for c in cs), max(c.z for c in cs)))
    return (mn + mx) / 2, mx - mn
info = {n: box(ids) for n, ids in pv.items()}
feet = [c for n, (c, s) in info.items() if c.z < 0.5 and s.length > 0.8 and abs(c.x) < 1.4]   # the two feet (not the hammer-head spikes)
BX = sum(c.x for c in feet) / len(feet)

def region(c, s):   # big parts, in step-1 coordinates (front -Y, hammer on -X, claw on +X)
    if c.x < -0.85 or (c.x < -0.5 and c.z < 1.3): return "hammer"
    if c.x < -0.4 and 2.9 < c.z < 3.8 and s.length < 2.0: return "shoulder_R"
    if c.x > 1.3 and c.z < 3.0 and c.y < 0.2: return "claw_lower" if c.z < 2.05 else "claw_upper"
    if c.z < 1.0: return "shin_R" if c.x < BX else "shin_L"
    if c.z < 1.8 and abs(c.x - BX) > 0.3: return "thigh_R" if c.x < BX else "thigh_L"
    if c.z < 2.25: return "hips"
    if 0.0 < c.x < 1.0 and c.z > 3.0 and c.y < -0.5: return "head"
    if -0.1 < c.x < 1.0 and c.z > 3.9 and c.y < 0.45 and s.length < 1.0: return "head"
    return "spine"
big = {n for n, (c, s) in info.items() if s.length > 0.3}
bone_of = {n: region(*info[n]) for n in big}
bigpts = {n: [me.vertices[i].co.copy() for i in pv[n]] for n in big}
for n in pv:
    if n in big: continue
    c = info[n][0]
    if c.x < -0.85 or (c.x < -0.5 and c.z < 1.3): bone_of[n] = "hammer"; continue   # hammer zone wins over nearest part
    best = min(big, key=lambda b: min((p - c).length_squared for p in bigpts[b]))
    bone_of[n] = bone_of[best]
count = {}
for n, b in bone_of.items(): count[b] = count.get(b, 0) + 1

# ---------------- move the feet midpoint to the origin (x only) ----------------
me.transform(Matrix.Translation((-BX, 0, 0))); me.update()
O = lambda x, y, z: Vector((x - BX, y, z))   # bone positions written in step-1 coordinates

# ---------------- hammer-head slit texels -> hide_worn ----------------
img = next(i for i in bpy.data.images if i.name.startswith("T_KnockerA_prod_v01"))
TEX = img.size[0]
px = np.array(img.pixels[:], dtype=np.float32).reshape(TEX, TEX, 4)
is_slit = (np.abs(px[..., 0] - SLIT[0]) < 0.02) & (np.abs(px[..., 1] - SLIT[1]) < 0.02) & (np.abs(px[..., 2] - SLIT[2]) < 0.02)
slit_before = int(is_slit.sum())
ham_v = set(i for n, ids in pv.items() if bone_of[n] == "hammer" for i in ids)
me.calc_loop_triangles(); uv = me.uv_layers.active.data
fixed = np.zeros_like(is_slit)
for t in me.loop_triangles:
    if t.vertices[0] not in ham_v: continue
    P = np.array([uv[l].uv[:] for l in t.loops]) * TEX
    x0, y0 = np.floor(P.min(0)).astype(int); x1, y1 = np.ceil(P.max(0)).astype(int)
    xs, ys = np.meshgrid(np.arange(max(0, x0), min(TEX, x1 + 1)) + 0.5, np.arange(max(0, y0), min(TEX, y1 + 1)) + 0.5)
    if xs.size == 0: continue
    a, b, c = P; v0, v1 = b - a, c - a; den = v0[0] * v1[1] - v1[0] * v0[1]
    if abs(den) < 1e-9: continue
    wx, wy = xs - a[0], ys - a[1]
    u_ = (wx * v1[1] - v1[0] * wy) / den; v_ = (v0[0] * wy - wx * v0[1]) / den
    m = (u_ >= -0.06) & (v_ >= -0.06) & (u_ + v_ <= 1.06)   # small grow so edge texels go too
    yi, xi = ys[m].astype(int), xs[m].astype(int)
    fixed[yi, xi] |= is_slit[yi, xi]
px[fixed, 0], px[fixed, 1], px[fixed, 2] = HIDE_WORN
slit_fixed = int(fixed.sum())
img.pixels[:] = px.ravel().tolist()
img.name = "T_KnockerA_rig_v02"; img.filepath_raw = OUT_TEX; img.file_format = "PNG"
emit = bpy.data.images.new("T_KnockerA_rig_v02_emit", TEX, TEX, alpha=False)
ep = np.zeros_like(px); ep[..., 3] = 1.0; keep = is_slit & ~fixed
ep[keep, 0], ep[keep, 1], ep[keep, 2] = SLIT
emit.pixels[:] = ep.ravel().tolist(); emit.filepath_raw = OUT_EMIT; emit.file_format = "PNG"
if not DRY:
    os.makedirs(EXP, exist_ok=True); img.save(); emit.save()

# ---------------- armature ----------------
BONES = [  # name, head, tail, parent   (step-1 coords; front -Y)
    ("root", O(BX, 0, 0), O(BX, 0.8, 0), None),
    ("hips", O(0.53, -0.2, 1.95), O(0.53, -0.2, 2.35), "root"),
    ("spine", O(0.53, -0.2, 2.35), O(0.53, -0.2, 3.45), "hips"),
    ("head", O(0.53, -0.55, 3.45), O(0.53, -0.55, 4.2), "spine"),
    ("shoulder_R", O(-0.2, -0.3, 3.3), O(-1.25, -0.33, 3.3), "spine"),
    ("hammer", O(-1.25, -0.33, 3.3), O(-1.25, -0.33, 0.35), "shoulder_R"),
    ("claw_upper", O(1.22, -0.28, 2.95), O(1.5, -0.28, 2.05), "spine"),
    ("claw_lower", O(1.5, -0.28, 2.05), O(1.65, -0.28, 1.1), "claw_upper"),
    ("thigh_R", O(-0.05, -0.25, 1.9), O(-0.08, -0.27, 1.0), "hips"),
    ("shin_R", O(-0.08, -0.27, 1.0), O(-0.15, -0.3, 0.15), "thigh_R"),
    ("thigh_L", O(1.05, -0.25, 1.9), O(1.1, -0.27, 1.0), "hips"),
    ("shin_L", O(1.1, -0.27, 1.0), O(1.17, -0.3, 0.15), "thigh_L"),
]
ad = bpy.data.armatures.new("KnockerA_rig"); arm = bpy.data.objects.new("KnockerA", ad); sc.collection.objects.link(arm)
ad.display_type = "STICK"; arm.show_in_front = True
bpy.ops.object.select_all(action="DESELECT"); arm.select_set(True); bpy.context.view_layer.objects.active = arm
bpy.ops.object.mode_set(mode="EDIT")
for nm, h, t, par in BONES:
    eb = ad.edit_bones.new(nm); eb.head = h; eb.tail = t; eb.roll = 0.0; eb.use_connect = False
    if par: eb.parent = ad.edit_bones[par]
    eb.use_deform = nm != "root"
bpy.ops.object.mode_set(mode="OBJECT")

# rigid weights: one bone group per vertex, weight 1; drop the part groups
part_groups = list(K.vertex_groups)
bg = {nm: K.vertex_groups.new(name=nm) for nm, *_ in BONES if nm != "root"}
for n, ids in pv.items(): bg[bone_of[n]].add(ids, 1.0, "REPLACE")
for g in part_groups: K.vertex_groups.remove(g)
K.parent = arm; K.name = "KnockerA_mesh"
md = K.modifiers.new("Armature", "ARMATURE"); md.object = arm
unweighted = sum(1 for v in me.vertices if not v.groups)

# ---------------- actions ----------------
pbs = arm.pose.bones
for pb in pbs: pb.rotation_mode = "QUATERNION"
def chan(act):
    try: return act.fcurves
    except AttributeError:
        from bpy_extras import anim_utils
        return anim_utils.action_get_channelbag_for_slot(act, act.slots[0]).fcurves
def pose(frame, spec, interp=None):
    """spec: bone -> dict(rx, ry, rz in degrees about world/rest axes; loc=(x, y, z) metres in world/rest axes).
    +rx tips an upright bone's top forward (-Y); for a hanging bone (+rx) swings its lower end back (+Y)."""
    for pb in pbs:
        R3 = pb.bone.matrix_local.to_3x3(); s = spec.get(pb.name, {})
        Rw = (Euler((math.radians(s.get("rx", 0)), math.radians(s.get("ry", 0)), math.radians(s.get("rz", 0))), "XYZ")).to_matrix()
        pb.rotation_quaternion = (R3.inverted() @ Rw @ R3).to_quaternion()
        pb.location = R3.inverted() @ Vector(s.get("loc", (0, 0, 0)))
        pb.keyframe_insert("rotation_quaternion", frame=frame); pb.keyframe_insert("location", frame=frame)
    if interp: KEYMODE[frame] = interp
ACTIONS = {}
def action(name, end, keys, loop, notes=""):
    global KEYMODE; KEYMODE = {}
    act = bpy.data.actions.new(name); act.use_fake_user = True
    if arm.animation_data is None: arm.animation_data_create()
    arm.animation_data.action = act
    for k in keys: pose(*k)
    for fc in chan(act):
        for kp in fc.keyframe_points:
            m = KEYMODE.get(int(round(kp.co.x)))
            if m: kp.interpolation, kp.easing = m
        if loop: fc.modifiers.new("CYCLES")
    act.use_frame_range = True; act.frame_start, act.frame_end = 0, end; act.use_cyclic = loop
    ACTIONS[name] = dict(frames=[0, end], seconds=round(end / FPS, 2), loop=loop, notes=notes)
    return act

REST = {}
action("idle", 60, [(0, REST),
                    (30, {"hips": {"loc": (0, 0, -0.03)}, "spine": {"rx": 2}, "head": {"rx": -3, "rz": 3}, "hammer": {"rx": 3}, "claw_upper": {"rx": -4}, "claw_lower": {"rx": -6}}),
                    (60, REST)], True, "breathing sway, loop")
def walk(side):   # side = +1: right leg forward
    r, l = ("thigh_R", "thigh_L") if side > 0 else ("thigh_L", "thigh_R")
    sr, sl = ("shin_R", "shin_L") if side > 0 else ("shin_L", "shin_R")
    return {r: {"rx": -20}, l: {"rx": 18}, sl: {"rx": 12}, sr: {"rx": 3}, "hips": {"loc": (0, 0, -0.10), "rz": 5 * side, "ry": 0},
            "spine": {"rz": -4 * side, "rx": 3}, "head": {"rz": 2 * side}, "hammer": {"rx": 9 * side}, "claw_upper": {"rx": -10 * side}}
def passing(side):  # side = +1: left leg swinging through
    sw, st_ = ("L", "R") if side > 0 else ("R", "L")
    return {"thigh_" + sw: {"rx": -4}, "shin_" + sw: {"rx": 38}, "thigh_" + st_: {"rx": 2}, "hips": {"loc": (0, 0, 0.05), "ry": -3 * side},
            "spine": {"rx": 3}, "hammer": {"rx": 0}, "claw_upper": {"rx": 0}}
action("walk", 40, [(0, walk(1)), (10, passing(1)), (20, walk(-1)), (30, passing(-1)), (40, walk(1))], True,
       "in place, 2 steps per loop, about 1.6 m stride at game scale; feet contact at 0 (right fwd) and 20 (left fwd)")
CROUCH = {"thigh_R": {"rx": -28}, "thigh_L": {"rx": -28}, "shin_R": {"rx": 50}, "shin_L": {"rx": 50}}
def merge(*ds):
    out = {}
    for d in ds:
        for k, v in d.items(): out.setdefault(k, {}).update(v)
    return out
HIT = 26
action("smash", 48, [(0, REST),
                     (16, {"hammer": {"rx": 125}, "shoulder_R": {"rx": 10, "ry": -12}, "spine": {"rx": -10, "rz": 8}, "head": {"rx": -6},
                           "hips": {"loc": (0, 0.05, 0)}, "claw_upper": {"rx": 12}}, ("QUAD", "EASE_IN")),
                     (HIT, merge(CROUCH, {"hammer": {"rx": -22}, "shoulder_R": {"rx": -6}, "spine": {"rx": 16, "rz": -6}, "head": {"rx": 6},
                                          "hips": {"loc": (0, -0.1, -0.38)}, "claw_upper": {"rx": -8}})),
                     (32, merge(CROUCH, {"hammer": {"rx": -20}, "shoulder_R": {"rx": -6}, "spine": {"rx": 15, "rz": -6}, "head": {"rx": 4},
                                         "hips": {"loc": (0, -0.1, -0.36)}, "claw_upper": {"rx": -8}})),
                     (48, REST)], False, "hit frame %d (%.2f s): hammer head on the ground in front of the right foot; wind-up top at 16" % (HIT, HIT / FPS))
action("hit_react", 20, [(0, REST),
                         (4, {"spine": {"rx": -12, "rz": 5}, "head": {"rx": -16}, "hips": {"loc": (0, 0.15, -0.05)}, "hammer": {"rx": 12}, "claw_upper": {"rx": 15}, "claw_lower": {"rx": 10}}, ("QUAD", "EASE_OUT")),
                         (20, REST)], False, "hit from the front; peak at 4")
FALL = {"root": {"rx": 84, "loc": (0, 0, 0.55)}, "hips": {"loc": (0, 0, -0.5)}, "spine": {"rx": 10}, "head": {"rx": -10},
        "thigh_R": {"rx": -20}, "thigh_L": {"rx": -10}, "shin_R": {"rx": 30}, "shin_L": {"rx": 20}, "hammer": {"rx": -70}, "claw_upper": {"rx": 40}, "claw_lower": {"rx": 30}}
action("death", 70, [(0, REST),
                     (8, {"spine": {"rx": -10}, "head": {"rx": -20}, "hips": {"loc": (0, 0.1, 0)}, "hammer": {"rx": 15}}),
                     (24, merge(CROUCH, {"hips": {"loc": (0, 0, -0.5)}, "spine": {"rx": 22}, "head": {"rx": 10}, "hammer": {"rx": -10}, "claw_upper": {"rx": 10}}), ("QUAD", "EASE_IN")),
                     (46, FALL),
                     (52, merge(FALL, {"root": {"rx": 80, "loc": (0, 0, 0.6)}})),
                     (58, FALL), (70, FALL)], False, "staggers back, knees buckle at 24, falls forward on its face at 46, small bounce, still from 58")
arm.animation_data.action = bpy.data.actions["idle"]; sc.frame_set(0)

# ---------------- stats ----------------
tris = sum(len(p.vertices) - 2 for p in me.polygons)
stats = dict(tris=tris, verts=len(me.vertices), bones=[b[0] for b in BONES], deform_bones=len(BONES) - 1, parts_per_bone=count,
             unweighted_verts=unweighted, weights="rigid: each part whole on one bone, weight 1.0", feet_shift_x=round(-BX, 3),
             front="Blender -Y; FBX -Z forward / Y up, FBX_SCALE_ALL, scale 1 -> Unity +Z forward, feet at the root",
             size_m=[round(x, 2) for x in K.dimensions], texture=[TEX, TEX], slit_texels_before=slit_before, slit_texels_cleaned_on_hammer=slit_fixed,
             fps=FPS, actions=ACTIONS, hit_frame=dict(action="smash", frame=HIT, seconds=round(HIT / FPS, 3)))
print("STATS", json.dumps(stats))
if DRY: print("DRYRUN: nothing saved, exported or rendered"); sys.exit(0)

# ---------------- FBX ----------------
bpy.ops.object.select_all(action="DESELECT"); arm.select_set(True); K.select_set(True); bpy.context.view_layer.objects.active = arm
for m in me.materials:
    for n in m.node_tree.nodes:
        if n.type == "TEX_IMAGE": n.image = img
bpy.ops.export_scene.fbx(filepath=OUT_FBX, use_selection=True, object_types={"ARMATURE", "MESH"}, apply_unit_scale=True,
                         apply_scale_options="FBX_SCALE_ALL", global_scale=1.0, axis_forward="-Z", axis_up="Y", bake_space_transform=False,
                         use_mesh_modifiers=False, mesh_smooth_type="FACE", add_leaf_bones=False, use_armature_deform_only=False,
                         primary_bone_axis="Y", secondary_bone_axis="X", armature_nodetype="NULL",
                         bake_anim=True, bake_anim_use_all_bones=True, bake_anim_use_nla_strips=False, bake_anim_use_all_actions=True,
                         bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=0.0,
                         path_mode="STRIP", embed_textures=False)
print("WROTE", OUT_FBX)

# ---------------- renders (object turned +90 for the s1 cameras, which look at a +X front) ----------------
os.makedirs(RDIR, exist_ok=True); os.makedirs(GDIR, exist_ok=True)
arm.rotation_mode = "XYZ"; arm.rotation_euler = (0, 0, math.radians(90))
for o in sc.objects:
    if o.name.startswith("SlitLight"): o.hide_render = True   # the baked slit + emission carry the glow; a fixed light would not follow the poses
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32
Ms = bpy.data.objects.get("Master")
MASTER_AT = {"front": (0.0, 2.9, 0), "threeq": (1.6, 2.6, 0)}
def shot(cam, path, pct=50):
    if Ms: Ms.location = MASTER_AT.get(cam, (1.6, 2.6, 0))
    sc.camera = bpy.data.objects["C_" + cam]; sc.render.resolution_x = sc.render.resolution_y = 1200
    sc.render.resolution_percentage = pct; sc.render.filepath = path; bpy.ops.render.render(write_still=True)
# bone-colour check
COL = {"hips": "#E0C040", "spine": "#3070D0", "head": "#E04040", "shoulder_R": "#40C0C0", "hammer": "#40C040", "claw_upper": "#C040C0",
       "claw_lower": "#F080F0", "thigh_R": "#F09030", "shin_R": "#A05010", "thigh_L": "#90A0FF", "shin_L": "#304080"}
keep_mats = list(me.materials); keep_idx = [p.material_index for p in me.polygons]
for nm, hx_ in COL.items():
    m = bpy.data.materials.new("chk_" + nm); m.use_nodes = True
    m.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = [int(hx_[i:i + 2], 16) / 255 for i in (1, 3, 5)] + [1]
    me.materials.append(m)
names = [g.name for g in K.vertex_groups]; mi = {nm: len(keep_mats) + i for i, nm in enumerate(COL)}
for p in me.polygons: p.material_index = mi[names[me.vertices[p.vertices[0]].groups[0].group]]
sc.frame_set(0)
for cam in ("front", "threeq"): shot(cam, os.path.join(RDIR, "KnA_rig_v02_bones_%s.png" % cam))
for p, i in zip(me.polygons, keep_idx): p.material_index = i
while len(me.materials) > len(keep_mats): me.materials.pop()
for m in [m for m in bpy.data.materials if m.name.startswith("chk_")]: bpy.data.materials.remove(m)
# key poses
KEYS = {"idle": [0, 30], "walk": [0, 10, 20, 30], "smash": [0, 16, 22, HIT, 40], "hit_react": [0, 4, 12], "death": [8, 24, 36, 46, 70]}
for an, frames in KEYS.items():
    arm.animation_data.action = bpy.data.actions[an]
    for f in frames:
        sc.frame_set(f); shot("threeq", os.path.join(RDIR, "KnA_rig_v02_%s_f%02d.png" % (an, f)))
arm.animation_data.action = bpy.data.actions["walk"]
for f in range(0, 40, 2):
    sc.frame_set(f); shot("threeq", os.path.join(GDIR, "walk_%02d.png" % f), pct=34)
arm.rotation_euler = (0, 0, 0); arm.animation_data.action = bpy.data.actions["idle"]; sc.frame_set(0)
stats["minutes"] = round((time.time() - T0) / 60, 2)
json.dump(stats, open(OUT_STATS, "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=OUT_BLEND, copy=True)
print("DONE", stats["minutes"], "min")
