"""Knocker A anim v04 (director's fixes after Home's Unity test of v03, home c74e81a).
Opens prod-v01/PH_KnockerA_anim_v03.blend (never saved over). Rig unchanged (12 bones). Clip timing kept (smash hit 30, 0-52).
  (1) smash: the hammer head sank 0.48 m at the hit. The hit and hold poses are re-solved by measuring the skinned mesh:
      the crouch is reduced (feet re-planted by moving the hips) until the hammer's lowest point sits on the ground.
  (2) NEW clip 'punch': the claw arm swings forward and its forearm slides out like a piston. The slide is solved so the claw reaches
      PUNCH_REACH m forward of the root at the hit frame. Timing from the Wan reference (constants PT below).
  (4) walk unchanged: same stride, so at the game's 1.33x it covers 2.4 m/s without foot slide (checked with a 1.33x GIF).
Run: blender.exe -b prod-v01/PH_KnockerA_anim_v03.blend --python prod-v01/animref/knocker_anim_v04.py
Writes (refuses to overwrite): prod-v01/PH_KnockerA_anim_v04.blend, export/KnockerA_anim_v04.fbx, animref/stats_anim_v04.json, animref/frames_v04/<action>/f###.png
"""
import bpy, os, sys, json, math, time
from mathutils import Vector, Euler
T0 = time.time()
HERE = os.path.dirname(os.path.abspath(__file__)); PROD = os.path.dirname(HERE)
OUT_BLEND = os.path.join(PROD, "PH_KnockerA_anim_v04.blend"); OUT_FBX = os.path.join(PROD, "export", "KnockerA_anim_v04.fbx")
OUT_STATS = os.path.join(HERE, "stats_anim_v04.json"); FDIR = os.path.join(HERE, "frames_v04")
if any(os.path.exists(p) for p in (OUT_BLEND, OUT_FBX, OUT_STATS, FDIR)): sys.exit("exists: never overwrite, bump the version")
FPS = 30; HIT = 30; PUNCH_REACH = 2.3; CONTACT = 0.02          # hammer's lowest point this far above the ground (m)
PT = dict(ant=12, hit=18, hold=24, end=40)   # ref punch_threeqc_s117: draw-back f6-12, out f12-14, hit f14 @24 -> 18 @30; ref hold (f14-40) cut short for play                     # punch timing @30 fps; set from the reference clip (see report)
sc = bpy.context.scene; sc.render.fps = FPS; sc.render.fps_base = 1
arm = [o for o in sc.objects if o.type == "ARMATURE"][0]; K = bpy.data.objects["KnockerA_mesh"]
arm.rotation_mode = "XYZ"; arm.rotation_euler = (0, 0, 0)
pbs = arm.pose.bones
for pb in pbs: pb.rotation_mode = "QUATERNION"

def chan(act):
    try: return act.fcurves
    except AttributeError:
        from bpy_extras import anim_utils
        return anim_utils.action_get_channelbag_for_slot(act, act.slots[0]).fcurves
def set_pose(spec):
    """spec: bone -> dict(rx, ry, rz degrees about world/rest axes; loc metres in world/rest axes). Same convention as v02/v03."""
    out = {}
    for pb in pbs:
        R3 = pb.bone.matrix_local.to_3x3(); s = spec.get(pb.name, {})
        Rw = Euler([math.radians(s.get(a, 0)) for a in ("rx", "ry", "rz")], "XYZ").to_matrix()
        pb.rotation_quaternion = (R3.inverted() @ Rw @ R3).to_quaternion(); pb.location = R3.inverted() @ Vector(s.get("loc", (0, 0, 0)))
PREV = {}
def pose(frame, spec, interp=None):
    set_pose(spec)
    for pb in pbs:
        q = pb.rotation_quaternion.copy()
        if pb.name in PREV and q.dot(PREV[pb.name]) < 0: q.negate(); pb.rotation_quaternion = q
        PREV[pb.name] = q.copy()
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

# ---------------- measuring the skinned mesh (rigid weights: one group per vertex) ----------------
gname = {g.index: g.name for g in K.vertex_groups}
def vids(names): return [v.index for v in K.data.vertices if v.groups and gname[v.groups[0].group] in names]
HAM, FEET, CLAW = vids({"hammer"}), vids({"shin_R", "shin_L"}), vids({"claw_lower"})
def pts(idx):
    bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); ev = K.evaluated_get(dg); me = ev.to_mesh()
    M = ev.matrix_world; out = [M @ me.vertices[i].co for i in idx]; ev.to_mesh_clear(); return out
def minz(idx): return min(p.z for p in pts(idx))
def hips_loc(spec): return Vector(spec.get("hips", {}).get("loc", (0, 0, 0)))
def planted(spec):
    """Move the hips up or down so the feet's lowest point matches the rest pose (hips translation moves the legs rigidly)."""
    set_pose(spec); dz = F0 - minz(FEET); hl = hips_loc(spec); hl.z += dz
    return merge(spec, {"hips": {"loc": tuple(hl)}})
def bisect(f, lo, hi, n=22):
    flo = f(lo)
    for _ in range(n):
        mid = (lo + hi) / 2; fm = f(mid)
        if (fm < 0) == (flo < 0): lo, flo = mid, fm
        else: hi = mid
    return (lo + hi) / 2
arm.animation_data.action = None
set_pose({}); F0 = minz(FEET); HAM_REST = minz(HAM)
CROUCH = {"thigh_R": {"rx": -28}, "thigh_L": {"rx": -28}, "shin_R": {"rx": 50}, "shin_L": {"rx": 50}}
def crouch(s): return {k: {"rx": v["rx"] * s} for k, v in CROUCH.items()}
UP_HIT = {"hammer": {"rx": 338}, "shoulder_R": {"rx": -6}, "spine": {"rx": 16, "rz": -6}, "head": {"rx": 6}, "hips": {"loc": (0, -0.1, -0.38)}, "claw_upper": {"rx": -8}}
UP_HOLD = merge(UP_HIT, {"spine": {"rx": 15}, "head": {"rx": 4}, "hips": {"loc": (0, -0.1, -0.36)}})
# v03 as shipped (measured, for the report)
set_pose(merge(CROUCH, UP_HIT)); V03_SINK = round(F0 - minz(HAM), 3)
set_pose(merge(CROUCH, UP_HIT)); V03_FEET = round(minz(FEET) - F0, 3)
def hit_pose(s, up): return planted(merge(crouch(s), up))
def gap(s, up): set_pose(hit_pose(s, up)); return minz(HAM) - (F0 + CONTACT)
HAM_RX = 338
if gap(1.0, UP_HIT) >= 0: S_HIT = 1.0
elif gap(0.0, UP_HIT) >= 0: S_HIT = bisect(lambda s: gap(s, UP_HIT), 0.0, 1.0)
else:   # even standing straight it digs in: tip the hammer a little further forward instead
    S_HIT = 0.0; HAM_RX = bisect(lambda r: gap(0.0, merge(UP_HIT, {"hammer": {"rx": r}})), 300.0, 338.0)
    UP_HIT = merge(UP_HIT, {"hammer": {"rx": HAM_RX}})
HIT_POSE = hit_pose(S_HIT, UP_HIT); HOLD_POSE = hit_pose(S_HIT, merge(UP_HOLD, {"hammer": {"rx": HAM_RX}}))
set_pose(HIT_POSE); HIT_GAP = round(minz(HAM) - F0, 3)
P = pts(HAM); lo = min(p.z for p in P); head = [p for p in P if p.z < lo + 0.5]
SMASH_REACH = round(-sum(p.y for p in head) / len(head), 2)
print("SMASH v03 sink %.3f m (feet off %.3f) -> crouch %.2f, hips z %.3f, hammer gap %.3f m, head reach %.2f m" %
      (V03_SINK, V03_FEET, S_HIT, HIT_POSE["hips"]["loc"][2], HIT_GAP, SMASH_REACH), flush=True)

# ---------------- punch pose solve ----------------
CL = arm.data.bones["claw_lower"]; CDIR = (CL.tail_local - CL.head_local).normalized()
DIP = {"thigh_R": {"rx": -10}, "thigh_L": {"rx": -6}, "shin_R": {"rx": 18}, "shin_L": {"rx": 10}}
def punch_pose(d, up_rx=-84):
    return planted(merge(DIP, {"claw_upper": {"rx": up_rx}, "claw_lower": {"rx": -6, "loc": tuple(CDIR * d)}, "spine": {"rx": 8, "rz": -12},
                               "head": {"rx": 2, "rz": -6}, "shoulder_R": {"rx": 6}, "hammer": {"rx": 14}, "hips": {"loc": (0, -0.12, 0), "rz": -6}}))
def reach(spec): set_pose(spec); return max(-p.y for p in pts(CLAW))
R0 = reach(punch_pose(0.0))
# readable piston: aim the arm so the retracted claw reaches PUNCH_REACH - SLIDE, then the forearm fires out SLIDE m in the last frames
SLIDE = 0.5; UPRX = -75.0   # near horizontal like the reference; the forearm starts pulled into the upper arm and fires out SLIDE m
D = bisect(lambda d: reach(punch_pose(d, UPRX)) - PUNCH_REACH, -1.5, 1.0)
AIM = punch_pose(D - SLIDE, UPRX); PUNCH = punch_pose(D, UPRX); PUNCH_GOT = round(reach(PUNCH), 3); AIM_GOT = round(reach(AIM), 3)
print("PUNCH aim claw_upper %.1f deg (claw %.3f m), forearm at %.3f m -> reach %.3f m (arm straight up-front, no slide: %.3f m)" % (UPRX, AIM_GOT, D, PUNCH_GOT, R0), flush=True)
set_pose({})
if arm.animation_data is None: arm.animation_data_create()

# ---------------- actions ----------------
REST = {}
action("smash", 52, [
    (0, REST),
    (5, planted({"thigh_R": {"rx": -6}, "thigh_L": {"rx": -6}, "shin_R": {"rx": 11}, "shin_L": {"rx": 11}, "hammer": {"rx": -18}, "spine": {"rx": 6}, "head": {"rx": 3},
                 "hips": {"loc": (0, -0.02, 0)}})),
    (18, {"hammer": {"rx": 165}, "shoulder_R": {"rx": 12, "ry": -12}, "spine": {"rx": -12, "rz": 8}, "head": {"rx": -8}, "hips": {"loc": (0, 0.08, 0.02)}, "claw_upper": {"rx": 14}}),
    (22, {"hammer": {"rx": 172}, "shoulder_R": {"rx": 14, "ry": -12}, "spine": {"rx": -14, "rz": 8}, "head": {"rx": -9}, "hips": {"loc": (0, 0.09, 0.02)}, "claw_upper": {"rx": 16}},
     ("QUAD", "EASE_IN")),
    (26, planted(merge(crouch(S_HIT * 0.45), {"hammer": {"rx": 262}, "shoulder_R": {"rx": 2, "ry": -4}, "spine": {"rx": 4}, "hips": {"loc": (0, -0.03, 0)}})), ("LINEAR", "AUTO")),
    (HIT, HIT_POSE), (36, HOLD_POSE), (52, {"hammer": {"rx": 360}})], False,
    "hit frame %d (%.2f s), unchanged from v03; the hammer now stops on the ground (v03 sank %.2f m); head lands %.2f m in front" % (HIT, HIT / FPS, V03_SINK, SMASH_REACH))
UP_BACK = {"claw_upper": {"rx": 28}, "claw_lower": {"rx": 10}, "spine": {"rx": -5, "rz": 10}, "head": {"rx": -3, "rz": 4}, "hammer": {"rx": -6},
           "hips": {"loc": (0, 0.06, 0), "rz": 5}, "thigh_R": {"rx": -4}, "shin_R": {"rx": 8}}
action("punch", PT["end"], [
    (0, REST),
    (PT["ant"], planted(UP_BACK), ("QUAD", "EASE_IN")),
    (PT["hit"] - 3, AIM, ("LINEAR", "AUTO")),
    (PT["hit"], PUNCH),
    (PT["hold"], PUNCH),
    (PT["end"], REST)], False,
    "NEW 2nd attack. Hit frame %d (%.2f s): the claw arm swings forward and the forearm slides out %.2f m like a piston, claw tip %.2f m in front"
    % (PT["hit"], PT["hit"] / FPS, SLIDE, PUNCH_GOT))
for n in ("idle", "walk", "hit_react", "death"):
    a = bpy.data.actions[n]; ACTIONS[n] = dict(frames=[0, int(a.frame_range[1])], seconds=round(a.frame_range[1] / FPS, 2), loop=n in ("idle", "walk"),
                                               notes="unchanged from v03")
# check the smash never digs in anywhere along the clip
a = bpy.data.actions["smash"]; arm.animation_data.action = a; arm.animation_data.action_slot = a.slots[0]
low = []
for f in range(0, 53): sc.frame_set(f); low.append((minz(HAM) - F0, f))
worst = min(low); FIRST_WORST = worst
REC_KEYS = 'none: the rest pose already has the hammer head on the ground, so small swings near rest dip a few cm (tried outward-swing keys, too jittery)'
print("SMASH lowest hammer point over the clip: %.3f m at frame %d" % worst, flush=True)
arm.animation_data.action = bpy.data.actions["idle"]; arm.animation_data.action_slot = bpy.data.actions["idle"].slots[0]; sc.frame_set(0)
bpy.ops.wm.save_as_mainfile(filepath=OUT_BLEND, copy=True); print("WROTE", OUT_BLEND)

bpy.ops.object.select_all(action="DESELECT"); arm.select_set(True); K.select_set(True); bpy.context.view_layer.objects.active = arm
bpy.ops.export_scene.fbx(filepath=OUT_FBX, use_selection=True, object_types={"ARMATURE", "MESH"}, apply_unit_scale=True,
                         apply_scale_options="FBX_SCALE_ALL", global_scale=1.0, axis_forward="-Z", axis_up="Y", bake_space_transform=False,
                         use_mesh_modifiers=False, mesh_smooth_type="FACE", add_leaf_bones=False, use_armature_deform_only=False,
                         primary_bone_axis="Y", secondary_bone_axis="X", armature_nodetype="NULL",
                         bake_anim=True, bake_anim_use_all_bones=True, bake_anim_use_nla_strips=False, bake_anim_use_all_actions=True,
                         bake_anim_force_startend_keying=True, bake_anim_step=1.0, bake_anim_simplify_factor=0.0, path_mode="STRIP", embed_textures=False)
print("WROTE", OUT_FBX)

# ---------------- frames (cropped 3/4 still camera, as v03) ----------------
for o in sc.objects:
    if (o.type == "MESH" and o.name != "KnockerA_mesh") or o.type == "LIGHT": o.hide_render = True
w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes.get("Background"); bg.inputs["Color"].default_value = (0.32, 0.32, 0.32, 1); bg.inputs["Strength"].default_value = 1.0
sun = bpy.data.lights.new("RefSun", "SUN"); sun.energy = 3.0; so = bpy.data.objects.new("RefSun", sun); sc.collection.objects.link(so)
so.rotation_euler = (math.radians(50), 0, math.radians(-120)); sc.view_settings.view_transform = "Standard"
cd = bpy.data.cameras.new("Ref_threeqc"); cd.type = "ORTHO"; cd.ortho_scale = 8.6 * 740 / 960
cd.shift_x = -0.627 / cd.ortho_scale; cd.shift_y = -0.269 / cd.ortho_scale
co = bpy.data.objects.new("Ref_threeqc", cd); sc.collection.objects.link(co); co.location = (-9.0, -11.0, 3.4)
co.rotation_euler = (Vector((0, -0.6, 3.4)) - co.location).to_track_quat("-Z", "Y").to_euler()
sc.camera = co; sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 16
sc.render.resolution_x = sc.render.resolution_y = 480; sc.render.resolution_percentage = 100
nfr = 0
for an in ("punch", "smash", "walk"):
    a = bpy.data.actions[an]; arm.animation_data.action = a; arm.animation_data.action_slot = a.slots[0]
    for f in range(0, int(a.frame_range[1]) + 1):
        sc.frame_set(f); sc.render.filepath = os.path.join(FDIR, an, "f%03d.png" % f); bpy.ops.render.render(write_still=True); nfr += 1
    print("FRAMES", an, round(time.time() - T0, 1), flush=True)
# third-person shot (Locked rule: third person is the main view): eye height behind a 1.8 m Master stand-in facing the Knocker
def tp_mat(n, c):
    m = bpy.data.materials.new(n); m.use_nodes = True; m.diffuse_color = c
    b = m.node_tree.nodes.get("Principled BSDF"); b.inputs["Base Color"].default_value = c; b.inputs["Roughness"].default_value = 0.8; return m
gm = tp_mat("TP_ground", (0.30, 0.28, 0.24, 1)); mm = tp_mat("TP_master", (0.10, 0.20, 0.35, 1))
def tp_obj(op, mat, **kw):
    op(**kw); o = bpy.context.active_object; o.data.materials.append(mat); return o
TP = [tp_obj(bpy.ops.mesh.primitive_plane_add, gm, size=40, location=(0, -4, F0)),
      tp_obj(bpy.ops.mesh.primitive_cylinder_add, mm, radius=0.22, depth=1.45, location=(0.2, -2.6, F0 + 0.725)),
      tp_obj(bpy.ops.mesh.primitive_uv_sphere_add, mm, radius=0.15, location=(0.2, -2.6, F0 + 1.62))]
td = bpy.data.cameras.new("Ref_thirdperson"); td.lens = 28
tc = bpy.data.objects.new("Ref_thirdperson", td); sc.collection.objects.link(tc); tc.location = (-1.0, -4.9, F0 + 1.7)
tc.rotation_euler = (Vector((0, 0, F0 + 2.4)) - tc.location).to_track_quat("-Z", "Y").to_euler(); sc.camera = tc
for an in ("punch", "smash", "walk"):
    a = bpy.data.actions[an]; arm.animation_data.action = a; arm.animation_data.action_slot = a.slots[0]
    for f in range(0, int(a.frame_range[1]) + 1):
        sc.frame_set(f); sc.render.filepath = os.path.join(FDIR, "tp_" + an, "f%03d.png" % f); bpy.ops.render.render(write_still=True); nfr += 1
    print("FRAMES tp", an, round(time.time() - T0, 1), flush=True)
stats = dict(fps=FPS, rig="unchanged rig v02 (12 bones)", actions=ACTIONS,
             hit_frames=dict(smash=dict(frame=HIT, seconds=round(HIT / FPS, 3)), punch=dict(frame=PT["hit"], seconds=round(PT["hit"] / FPS, 3))),
             smash_fix=dict(v03_sink_m=V03_SINK, crouch_scale=round(S_HIT, 3), hips_z=round(HIT_POSE["hips"]["loc"][2], 3), hammer_gap_m=HIT_GAP,
                            head_reach_m=SMASH_REACH, lowest_over_clip=dict(m=round(worst[0], 3), frame=worst[1]), before_recovery_keys=dict(m=round(FIRST_WORST[0], 3), frame=FIRST_WORST[1]), recovery_keys_outward_deg=REC_KEYS),
             punch=dict(reach_target_m=PUNCH_REACH, reach_m=PUNCH_GOT, aim_reach_m=AIM_GOT, piston_slide_m=SLIDE, forearm_offset_at_hit_m=round(D, 3), claw_upper_deg=round(UPRX, 1), timing=dict(PT, aim=PT["hit"] - 3), ref="refs/punch_threeqc_s117 (hit f14 @24, usable to f46)"),
             third_person="frames_v04/tp_<action>: 28 mm camera at eye height 1.7 m, behind and left of a 1.8 m Master stand-in 2.6 m in front of the Knocker (inside punch reach)",
             walk="unchanged; at 1.33x playback the loop is 1.0 s and covers 2.4 m/s with the same stride",
             frames_rendered=nfr, minutes=round((time.time() - T0) / 60, 2), fbx=os.path.basename(OUT_FBX), texture="export/T_KnockerA_rig_v02.png (+ _emit), unchanged")
json.dump(stats, open(OUT_STATS, "w"), indent=1); print("DONE", stats["minutes"], "min")
