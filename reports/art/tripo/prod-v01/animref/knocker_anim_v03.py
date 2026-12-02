"""Animation reference workflow v01, step 4: re-key the Knocker A actions to the Wan reference clips (v03 actions on the unchanged 12-bone rig v02).
Opens prod-v01/PH_KnockerA_rig_v02.blend (never saved over). Rebuilds smash and death from the reference timing; idle, walk and hit_react are
kept exactly as v02 (their reference clips were static or melted; see the report).
  smash (ref smash2_threeqc_s109 + smash_threeqc_s103/s102): small forward dip 5, overhead top 18-22, the hammer goes OVER THE TOP (v02 swung
        back and under, because the quaternion keys took the short way from 125 to -22), hit 30, hold to 36, back to rest 52.
  death (ref death_threeqc_s108, 12-frame Wan lead-in dropped): stagger 5, slump 12-34 with the hammer hanging forward, fast topple 34-45 (v02: 22 frames),
        small bounce 49, still from 53, end 75.
pose() keeps each bone's quaternion on the same 4D side as its previous key, so every key-to-key arc is the short one we mean.
Renders every frame of every action at 480 px through a camera matching the cropped 3/4 start still (start_threeqc_v01.png) for the side-by-sides.
Run: blender.exe -b prod-v01/PH_KnockerA_rig_v02.blend --python prod-v01/animref/knocker_anim_v03.py
Writes (refuses to overwrite): prod-v01/PH_KnockerA_anim_v03.blend, export/KnockerA_anim_v03.fbx, animref/stats_anim_v03.json, animref/frames_v03/<action>/f###.png
The FBX still points at export/T_KnockerA_rig_v02.png (+ _emit); the mesh and texture did not change.
"""
import bpy, os, sys, json, math, time
from mathutils import Vector, Euler
T0 = time.time()
HERE = os.path.dirname(os.path.abspath(__file__)); PROD = os.path.dirname(HERE)
OUT_BLEND = os.path.join(PROD, "PH_KnockerA_anim_v03.blend"); OUT_FBX = os.path.join(PROD, "export", "KnockerA_anim_v03.fbx")
OUT_STATS = os.path.join(HERE, "stats_anim_v03.json"); FDIR = os.path.join(HERE, "frames_v03")
if any(os.path.exists(p) for p in (OUT_BLEND, OUT_FBX, OUT_STATS, FDIR)): sys.exit("exists: never overwrite, bump the version")
FPS = 30
sc = bpy.context.scene; sc.render.fps = FPS; sc.render.fps_base = 1
arm = [o for o in sc.objects if o.type == "ARMATURE"][0]; K = bpy.data.objects["KnockerA_mesh"]
arm.rotation_mode = "XYZ"; arm.rotation_euler = (0, 0, 0)
if arm.animation_data is None: arm.animation_data_create()
pbs = arm.pose.bones
for pb in pbs: pb.rotation_mode = "QUATERNION"

def chan(act):
    try: return act.fcurves
    except AttributeError:
        from bpy_extras import anim_utils
        return anim_utils.action_get_channelbag_for_slot(act, act.slots[0]).fcurves
PREV = {}
def pose(frame, spec, interp=None):
    """spec: bone -> dict(rx, ry, rz in degrees about world/rest axes; loc=(x, y, z) metres in world/rest axes).
    +rx tips an upright bone's top forward (-Y); for a hanging bone (+rx) swings its lower end back (+Y). Hammer 360 = rest, going over the top."""
    for pb in pbs:
        R3 = pb.bone.matrix_local.to_3x3(); s = spec.get(pb.name, {})
        Rw = (Euler((math.radians(s.get("rx", 0)), math.radians(s.get("ry", 0)), math.radians(s.get("rz", 0))), "XYZ")).to_matrix()
        q = (R3.inverted() @ Rw @ R3).to_quaternion()
        if pb.name in PREV and q.dot(PREV[pb.name]) < 0: q.negate()
        PREV[pb.name] = q.copy(); pb.rotation_quaternion = q
        pb.location = R3.inverted() @ Vector(s.get("loc", (0, 0, 0)))
        pb.keyframe_insert("rotation_quaternion", frame=frame); pb.keyframe_insert("location", frame=frame)
    if interp: KEYMODE[frame] = interp
ACTIONS = {}
def action(name, end, keys, loop, notes=""):
    global KEYMODE; KEYMODE = {}; PREV.clear()
    old = bpy.data.actions.get(name)
    if old: bpy.data.actions.remove(old)
    act = bpy.data.actions.new(name); act.use_fake_user = True
    arm.animation_data.action = act
    for k in keys: pose(*k)
    for fc in chan(act):
        for kp in fc.keyframe_points:
            m = KEYMODE.get(int(round(kp.co.x)))
            if m: kp.interpolation, kp.easing = m
        if loop: fc.modifiers.new("CYCLES")
    act.use_frame_range = True; act.frame_start, act.frame_end = 0, end; act.use_cyclic = loop
    ACTIONS[name] = dict(frames=[0, end], seconds=round(end / FPS, 2), loop=loop, notes=notes, keys=[k[0] for k in keys])
    return act
def merge(*ds):
    out = {}
    for d in ds:
        for k, v in d.items(): out.setdefault(k, {}).update(v)
    return out
REST = {}
CROUCH = {"thigh_R": {"rx": -28}, "thigh_L": {"rx": -28}, "shin_R": {"rx": 50}, "shin_L": {"rx": 50}}
HALF = {"thigh_R": {"rx": -12}, "thigh_L": {"rx": -12}, "shin_R": {"rx": 22}, "shin_L": {"rx": 22}}
DIP = {"thigh_R": {"rx": -6}, "thigh_L": {"rx": -6}, "shin_R": {"rx": 11}, "shin_L": {"rx": 11}}
HIT = 30
action("smash", 52, [
    (0, REST),
    (5, merge(DIP, {"hammer": {"rx": -18}, "spine": {"rx": 6}, "head": {"rx": 3}, "hips": {"loc": (0, -0.02, -0.08)}})),           # ref s109 f4
    (18, {"hammer": {"rx": 165}, "shoulder_R": {"rx": 12, "ry": -12}, "spine": {"rx": -12, "rz": 8}, "head": {"rx": -8},              # ref s109 f8-16
          "hips": {"loc": (0, 0.08, 0.02)}, "claw_upper": {"rx": 14}}),
    (22, {"hammer": {"rx": 172}, "shoulder_R": {"rx": 14, "ry": -12}, "spine": {"rx": -14, "rz": 8}, "head": {"rx": -9},
          "hips": {"loc": (0, 0.09, 0.02)}, "claw_upper": {"rx": 16}}, ("QUAD", "EASE_IN")),
    (26, merge(HALF, {"hammer": {"rx": 262}, "shoulder_R": {"rx": 2, "ry": -4}, "spine": {"rx": 4, "rz": 0}, "head": {"rx": 0},        # ref s109 f20
                      "hips": {"loc": (0, -0.03, -0.16)}, "claw_upper": {"rx": 0}}), ("LINEAR", "AUTO")),
    (HIT, merge(CROUCH, {"hammer": {"rx": 338}, "shoulder_R": {"rx": -6}, "spine": {"rx": 16, "rz": -6}, "head": {"rx": 6},            # ref s109 f24
                         "hips": {"loc": (0, -0.1, -0.38)}, "claw_upper": {"rx": -8}})),
    (36, merge(CROUCH, {"hammer": {"rx": 340}, "shoulder_R": {"rx": -6}, "spine": {"rx": 15, "rz": -6}, "head": {"rx": 4},
                        "hips": {"loc": (0, -0.1, -0.36)}, "claw_upper": {"rx": -8}})),
    (52, {"hammer": {"rx": 360}})], False,
    "hit frame %d (%.2f s), was 26 in v02: overhead top 18-22, hammer comes over the top and down in 8 frames; recovery 36-52 (no usable reference)" % (HIT, HIT / FPS))
FALL = {"root": {"rx": 84, "loc": (0, 0, 0.55)}, "hips": {"loc": (0, 0, -0.5)}, "spine": {"rx": 10}, "head": {"rx": -10},
        "thigh_R": {"rx": -20}, "thigh_L": {"rx": -10}, "shin_R": {"rx": 30}, "shin_L": {"rx": 20}, "hammer": {"rx": -70}, "claw_upper": {"rx": 40}, "claw_lower": {"rx": 30}}
SLUMP = merge(CROUCH, {"hips": {"loc": (0, 0, -0.5)}, "spine": {"rx": 28}, "head": {"rx": 14}, "hammer": {"rx": -18}, "claw_upper": {"rx": 12}, "claw_lower": {"rx": 8}})
action("death", 75, [
    (0, REST),
    (5, {"spine": {"rx": -8}, "head": {"rx": -18}, "hips": {"loc": (0, 0.1, 0)}, "hammer": {"rx": -28, "rz": 10}, "claw_upper": {"rx": 10}}),  # ref f16
    (12, SLUMP),                                                                                                                           # ref f20
    (34, merge(SLUMP, {"spine": {"rx": 32}, "head": {"rx": 18}, "hips": {"loc": (0, -0.05, -0.56)}, "hammer": {"rx": -22}}), ("QUAD", "EASE_IN")),  # ref f36
    (45, FALL),                                                                                                                            # ref f48
    (49, merge(FALL, {"root": {"rx": 80, "loc": (0, 0, 0.6)}})),
    (53, FALL), (75, FALL)], False,
    "staggers at 5, slumps 12-34 with the hammer hanging forward, topples fast 34-45 and lands face down at 45, small bounce 49, still from 53")
for n in ("idle", "walk", "hit_react"):
    a = bpy.data.actions[n]; ACTIONS[n] = dict(frames=[0, int(a.frame_range[1])], seconds=round(a.frame_range[1] / FPS, 2), loop=n != "hit_react",
                                               notes="unchanged from v02 (no usable reference)")
arm.animation_data.action = bpy.data.actions["idle"]; arm.animation_data.action_slot = bpy.data.actions["idle"].slots[0]; sc.frame_set(0)
bpy.ops.wm.save_as_mainfile(filepath=OUT_BLEND, copy=True); print("WROTE", OUT_BLEND)

# ---------------- FBX (same settings as rig v02) ----------------
bpy.ops.object.select_all(action="DESELECT"); arm.select_set(True); K.select_set(True); bpy.context.view_layer.objects.active = arm
bpy.ops.export_scene.fbx(filepath=OUT_FBX, use_selection=True, object_types={"ARMATURE", "MESH"}, apply_unit_scale=True,
                         apply_scale_options="FBX_SCALE_ALL", global_scale=1.0, axis_forward="-Z", axis_up="Y", bake_space_transform=False,
                         use_mesh_modifiers=False, mesh_smooth_type="FACE", add_leaf_bones=False, use_armature_deform_only=False,
                         primary_bone_axis="Y", secondary_bone_axis="X", armature_nodetype="NULL",
                         bake_anim=True, bake_anim_use_all_bones=True, bake_anim_use_nla_strips=False, bake_anim_use_all_actions=True,
                         bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=0.0,
                         path_mode="STRIP", embed_textures=False)
print("WROTE", OUT_FBX)

# ---------------- frames through the cropped 3/4 still camera ----------------
for o in sc.objects:
    if (o.type == "MESH" and o.name != "KnockerA_mesh") or o.type == "LIGHT": o.hide_render = True
w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes.get("Background"); bg.inputs["Color"].default_value = (0.32, 0.32, 0.32, 1); bg.inputs["Strength"].default_value = 1.0
sun = bpy.data.lights.new("RefSun", "SUN"); sun.energy = 3.0; so = bpy.data.objects.new("RefSun", sun); sc.collection.objects.link(so)
so.rotation_euler = (math.radians(50), 0, math.radians(-120))
sc.view_settings.view_transform = "Standard"
cd = bpy.data.cameras.new("Ref_threeqc"); cd.type = "ORTHO"; cd.ortho_scale = 8.6 * 740 / 960
cd.shift_x = -0.627 / cd.ortho_scale; cd.shift_y = -0.269 / cd.ortho_scale
co = bpy.data.objects.new("Ref_threeqc", cd); sc.collection.objects.link(co); co.location = (-9.0, -11.0, 3.4)
co.rotation_euler = (Vector((0, -0.6, 3.4)) - co.location).to_track_quat("-Z", "Y").to_euler()
sc.camera = co; sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 16
sc.render.resolution_x = sc.render.resolution_y = 480; sc.render.resolution_percentage = 100
sc.frame_set(0); sc.render.filepath = os.path.join(FDIR, "rest_check.png"); bpy.ops.render.render(write_still=True)
nfr = 0
for an in ("smash", "death", "walk", "idle", "hit_react"):
    a = bpy.data.actions[an]; arm.animation_data.action = a; arm.animation_data.action_slot = a.slots[0]
    for f in range(0, int(a.frame_range[1]) + 1):
        sc.frame_set(f); sc.render.filepath = os.path.join(FDIR, an, "f%03d.png" % f); bpy.ops.render.render(write_still=True); nfr += 1
    print("FRAMES", an, round(time.time() - T0, 1), flush=True)
stats = dict(fps=FPS, rig="unchanged rig v02 (12 bones)", actions=ACTIONS, hit_frame=dict(action="smash", frame=HIT, seconds=round(HIT / FPS, 3), v02_frame=26),
             frames_rendered=nfr, minutes=round((time.time() - T0) / 60, 2), fbx=os.path.basename(OUT_FBX), texture="export/T_KnockerA_rig_v02.png (+ _emit), unchanged")
json.dump(stats, open(OUT_STATS, "w"), indent=1); print("DONE", stats["minutes"], "min")
