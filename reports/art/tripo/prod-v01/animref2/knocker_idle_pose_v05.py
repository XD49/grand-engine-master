"""Animation reference v05: the Knocker IDLE with BOTH FEET PLANTED (director's fix to idle v04, 2026-12-04:
"an idle pose can't have a foot off the ground"). v03/v04 planted only the LOWER foot (one min over both feet), so the right foot floated.
v05:
  - each foot is solved on its own: the higher-reaching leg bends its knee forward until BOTH soles sit on the ground (gap <= 1 cm each)
  - no ankle bone on rig v04, so each shin is held level to the ground (its world tilt is cancelled) -> the whole sole is flat on the floor
  - same director's idle otherwise (design3 artpass LEFT front figure): body leans to its own left, hammer block resting on the floor, claw loose
  - a 3 s breathing idle loop (90 frames @ 30 fps): only the upper body breathes and sways; legs and hips are locked, the hammer shoulder
    is re-solved every frame so the hammer block stays resting on the floor. Feet are measured on EVERY frame (feet_check_v05.json).
Opens prod-v01/PH_KnockerA_anim_v04.blend (never saved). Eevee only.
Run: blender.exe -b prod-v01/PH_KnockerA_anim_v04.blend --python prod-v01/animref2/knocker_idle_pose_v05.py -- [quick]
Writes (refuses to overwrite) in animref2/idle_v05/: idle_pose_{side,front,threeq,tp}_v05.png (960), idle_pose_v05.json,
  frames_loop_v05/{front,threeq}/f###.png (640), feet_check_v05.json
"""
import bpy, os, sys, json, math
from mathutils import Vector, Euler, Matrix
HERE = os.path.dirname(os.path.abspath(__file__)); QUICK = "quick" in sys.argv
OUT = os.path.join(HERE, "idle_v05"); os.makedirs(OUT, exist_ok=True)
VIEWS = ("side", "front", "threeq", "tp")
OUTS = {k: os.path.join(OUT, ("quick_%s_v05.png" if QUICK else "idle_pose_%s_v05.png") % k) for k in VIEWS}
PJ, FJ = os.path.join(OUT, "idle_pose_v05.json"), os.path.join(OUT, "feet_check_v05.json")
LOOPD = os.path.join(OUT, "frames_loop_v05")
if not QUICK and any(os.path.exists(p) for p in list(OUTS.values()) + [PJ, FJ, LOOPD]): sys.exit("exists: never overwrite, bump the version")
sc = bpy.context.scene
arm = [o for o in sc.objects if o.type == "ARMATURE"][0]; K = bpy.data.objects["KnockerA_mesh"]
arm.rotation_mode = "XYZ"; arm.rotation_euler = (0, 0, 0)
if arm.animation_data: arm.animation_data.action = None
pbs = arm.pose.bones
for pb in pbs: pb.rotation_mode = "QUATERNION"
gname = {g.index: g.name for g in K.vertex_groups}
def vids(names): return [v.index for v in K.data.vertices if v.groups and gname[v.groups[0].group] in names]
FOOT = {"R": vids({"shin_R"}), "L": vids({"shin_L"})}; HAM = vids({"hammer"})
def zs(idx):
    bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); e = K.evaluated_get(dg); m = e.to_mesh()
    r = [(e.matrix_world @ m.vertices[i].co).z for i in idx]; e.to_mesh_clear(); return r
def minz(idx): return min(zs(idx))
def rw(s): return s["M"] if "M" in s else Euler([math.radians(s.get(a, 0)) for a in ("rx", "ry", "rz")], "XYZ").to_matrix()
def set_pose(spec):
    """spec: bone -> dict(rx, ry, rz degrees about world/rest axes, or M = 3x3 world-axis matrix; loc metres). Same convention as anim v02-v04:
    each bone's world delta = parent's delta @ its own Rw, so a shin with Rw = (Rw_hips Rw_thigh)^-1 keeps its rest (level-sole) orientation."""
    for pb in pbs:
        R3 = pb.bone.matrix_local.to_3x3(); s = spec.get(pb.name, {})
        pb.rotation_quaternion = (R3.inverted() @ rw(s) @ R3).to_quaternion(); pb.location = R3.inverted() @ Vector(s.get("loc", (0, 0, 0)))
set_pose({})
F0 = minz(FOOT["R"] + FOOT["L"])
REST = {k: zs(v) for k, v in FOOT.items()}
SOLE = {k: [i for i, z in zip(FOOT[k], REST[k]) if z < F0 + 0.05] for k in FOOT}          # the sole: rest vertices within 5 cm of the floor
SOLE_REST = {k: round(max(z for z in REST[k] if z < F0 + 0.05) - F0, 3) for k in FOOT}       # how uneven the sole already is at rest
print("F0 %.3f, sole verts R %d L %d, rest sole spread R %.3f L %.3f" % (F0, len(SOLE["R"]), len(SOLE["L"]), SOLE_REST["R"], SOLE_REST["L"]), flush=True)
LEAN, OUT_ = 14.0, 30.0
SPLAY = {"R": 14.0, "L": -16.0}; K0 = 4.0                     # v03's wide stance splay (thigh ry); K0 = base knee-forward bend (deg)
POSE = {
    "hips": {"loc": (0, 0, 0), "ry": 4},
    "spine": {"ry": LEAN, "rx": 8}, "head": {"ry": -LEAN * 0.5, "rx": -4},
    "shoulder_R": {"ry": 0}, "hammer": {"ry": OUT_, "rx": 6},
    "claw_upper": {"ry": -10, "rx": -6}, "claw_lower": {"ry": 6, "rx": -14},
}
KNEE = {"R": K0, "L": K0}
def legs():
    Rh = rw(POSE["hips"])
    for k in ("R", "L"):
        POSE["thigh_" + k] = {"ry": SPLAY[k], "rx": -KNEE[k]}                        # knee forward (-rx) bends the leg, shortening its reach
        POSE["shin_" + k] = {"M": (Rh @ rw(POSE["thigh_" + k])).inverted()}           # shin world tilt cancelled: sole flat on the floor
def apply(): legs(); set_pose(POSE)
def plant():
    """both soles on the floor: hips height puts the higher-reaching... foot on the floor, then the other leg bends its knee until it is up too"""
    KNEE["R"] = KNEE["L"] = K0; POSE["hips"]["loc"] = (0, 0, 0); apply()
    z = {k: minz(FOOT[k]) for k in FOOT}; hi = max(z, key=z.get); lo = "L" if hi == "R" else "R"
    dz = F0 - z[hi]; POSE["hips"]["loc"] = (0, 0, dz); apply()
    a, b = K0, 45.0
    for _ in range(24):
        KNEE[lo] = (a + b) / 2; apply()
        if minz(FOOT[lo]) < F0: a = KNEE[lo]
        else: b = KNEE[lo]
    KNEE[lo] = (a + b) / 2; apply(); return dz, lo
def rest_hammer():
    """droop the hammer shoulder (shoulder_R ry -) until the hammer block rests on the floor (2 cm sink), feet untouched"""
    lo, hi = -45.0, 15.0
    for _ in range(20):
        mid = (lo + hi) / 2; POSE["shoulder_R"]["ry"] = mid; apply()
        if minz(HAM) - F0 > -0.02: hi = mid
        else: lo = mid
    POSE["shoulder_R"]["ry"] = (lo + hi) / 2; apply()
def feet():
    r = {}
    for k in FOOT:
        r["gap_" + k] = round(minz(FOOT[k]) - F0, 4)                          # lowest point of the foot above the floor (0 = touching)
        r["sole_lift_" + k] = round(max(zs(SOLE[k])) - F0, 4)                 # highest sole vertex above the floor (rest spread = flat)
    r["hammer_low"] = round(minz(HAM) - F0, 4); return r
dz, bent = plant(); rest_hammer(); STILL = feet()
OK_GAP, OK_LIFT = 0.01, 0.02
def ok(r): return all(abs(r["gap_" + k]) <= OK_GAP and r["sole_lift_" + k] - SOLE_REST[k] <= OK_LIFT for k in FOOT)
print("STILL hips dz %.3f, knee R %.1f L %.1f (bent %s), shoulder_R %.1f ->" % (dz, KNEE["R"], KNEE["L"], bent, POSE["shoulder_R"]["ry"]), STILL, "OK" if ok(STILL) else "FAIL", flush=True)
BASE = json.loads(json.dumps({k: v for k, v in POSE.items() if not k.startswith("shin_")}))
# ---- look: flat grey as v03 (same cameras), ground + Master for the third-person view ----
for o in sc.objects:
    if (o.type == "MESH" and o.name != "KnockerA_mesh") or o.type == "LIGHT": o.hide_render = True
w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes.get("Background"); bg.inputs["Color"].default_value = (0.32, 0.32, 0.32, 1); bg.inputs["Strength"].default_value = 1.0
sun = bpy.data.lights.new("RefSun", "SUN"); sun.energy = 3.0; so = bpy.data.objects.new("RefSun", sun); sc.collection.objects.link(so)
so.rotation_euler = (math.radians(50), 0, math.radians(-120)); sc.view_settings.view_transform = "Standard"
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 8 if QUICK else 32
try: sc.eevee.use_raytracing = True
except AttributeError: pass
def tp_mat(n, c):
    m = bpy.data.materials.new(n); m.use_nodes = True; m.diffuse_color = c
    b = m.node_tree.nodes.get("Principled BSDF"); b.inputs["Base Color"].default_value = c; b.inputs["Roughness"].default_value = 0.8; return m
gm = tp_mat("TP_ground", (0.30, 0.28, 0.24, 1)); mm = tp_mat("TP_master", (0.10, 0.20, 0.35, 1))
def tp_obj(op, mat, **kw):
    op(**kw); o = bpy.context.active_object; o.data.materials.append(mat); o.hide_render = True; return o
TP = [tp_obj(bpy.ops.mesh.primitive_plane_add, gm, size=60, location=(0, -4, F0)),
      tp_obj(bpy.ops.mesh.primitive_cylinder_add, mm, radius=0.22, depth=1.45, location=(-2.2, -5.3, F0 + 0.725)),
      tp_obj(bpy.ops.mesh.primitive_uv_sphere_add, mm, radius=0.15, location=(-2.2, -5.3, F0 + 1.62))]
CAMS = {"side": dict(loc=(-14.0, -0.6, 3.4), ortho=8.6), "front": dict(loc=(-1.2, -14.0, 3.6), ortho=9.8, tgt=(-1.2, -0.6, 3.6)),
        "threeq": dict(loc=(-9.8, -11.0, 3.6), ortho=9.8, tgt=(-0.8, -0.6, 3.6)), "tp": dict(loc=(-2.4, -8.6, F0 + 1.9), lens=24, tgt=(0.0, 0, F0 + 3.0))}
CO = {}
for k in VIEWS:
    c = CAMS[k]; cd = bpy.data.cameras.new("Ref_" + k)
    if "ortho" in c: cd.type = "ORTHO"; cd.ortho_scale = c["ortho"]
    else: cd.lens = c["lens"]
    co = bpy.data.objects.new("Ref_" + k, cd); sc.collection.objects.link(co); co.location = c["loc"]
    tgt = Vector(c.get("tgt", (0, -0.6, 3.4))); co.rotation_euler = (tgt - co.location).to_track_quat("-Z", "Y").to_euler(); CO[k] = co
def ground_px(k, R):  # level ortho cameras: the floor line's pixel row, so the sheet can draw it
    c = CAMS[k]; return None if "ortho" not in c else round(R / 2 + (c["loc"][2] - F0) / c["ortho"] * R, 1)
def shoot(k, path, R, samples):
    sc.render.resolution_x = sc.render.resolution_y = R; sc.render.resolution_percentage = 100; sc.eevee.taa_render_samples = samples
    for o in TP: o.hide_render = (k != "tp")
    sc.camera = CO[k]; sc.render.filepath = path; bpy.ops.render.render(write_still=True)
R = 480 if QUICK else 960
for k in VIEWS: shoot(k, OUTS[k], R, 8 if QUICK else 32); print("WROTE", OUTS[k], flush=True)
info = dict(concept="reports/art/codex/codex_knocker_design3_artpass_v01.png (left, front)", fix="both feet planted: per-foot solve + level soles",
            pose={k: ({kk: (list(vv) if isinstance(vv, tuple) else vv) for kk, vv in v.items()}) for k, v in BASE.items()},
            shins="world tilt cancelled (level soles)", knee_forward_deg=dict(KNEE), hips_dz_m=round(dz, 4), floor_z=round(F0, 4),
            still=STILL, sole_rest_spread_m=SOLE_REST, tolerance=dict(gap_m=OK_GAP, sole_lift_over_rest_m=OK_LIFT), still_ok=ok(STILL),
            ground_px={k: ground_px(k, 960) for k in VIEWS}, cams={k: {kk: (list(v) if isinstance(v, tuple) else v) for kk, v in c.items()} for k, c in CAMS.items()})
if not QUICK: json.dump(info, open(PJ, "w"), indent=1)
# ---- breathing idle loop: upper body only, legs + hips locked, hammer re-rested every frame, feet measured every frame ----
NF = 12 if QUICK else 90; LR = 320 if QUICK else 640
rows = []
for f in range(NF):
    ph = 2 * math.pi * f / NF
    POSE.update(json.loads(json.dumps(BASE))); POSE["hips"]["loc"] = tuple(BASE["hips"]["loc"])
    POSE["spine"] = {"ry": LEAN + 1.0 * math.sin(ph + 0.6), "rx": 8 + 1.6 * math.sin(ph)}                          # chest heave + small sway
    POSE["head"] = {"ry": -LEAN * 0.5 + 1.2 * math.sin(ph + 1.4), "rx": -4 - 1.4 * math.sin(ph - 0.5)}
    POSE["claw_upper"] = {"ry": -10 + 3.0 * math.sin(ph - 1.0), "rx": -6 + 2.0 * math.sin(ph - 1.2)}               # loose claw swings late
    POSE["claw_lower"] = {"ry": 6 + 2.0 * math.sin(ph - 1.5), "rx": -14 + 4.0 * math.sin(ph - 1.7)}
    rest_hammer(); r = feet(); r["frame"] = f; r["shoulder_R_ry"] = round(POSE["shoulder_R"]["ry"], 2); r["ok"] = ok(r); rows.append(r)
    for k in ("front", "threeq"):
        d = os.path.join(LOOPD if not QUICK else os.path.join(OUT, "quick_loop"), k); os.makedirs(d, exist_ok=True)
        shoot(k, os.path.join(d, "f%03d.png" % f), LR, 6 if QUICK else 16)
    if f % 10 == 0: print("LOOP f%d" % f, r, flush=True)
summ = {"frames": NF, "fps": 30, "all_ok": all(r["ok"] for r in rows),
        "max_abs_gap_m": {k: max(abs(r["gap_" + k]) for r in rows) for k in FOOT},
        "max_sole_lift_m": {k: max(r["sole_lift_" + k] for r in rows) for k in FOOT}, "sole_rest_spread_m": SOLE_REST,
        "hammer_low_range_m": [min(r["hammer_low"] for r in rows), max(r["hammer_low"] for r in rows)],
        "ground_px_640": {k: ground_px(k, 640) for k in ("front", "threeq")}}
print("FEET SUMMARY", summ, flush=True)
if not QUICK: json.dump({"summary": summ, "still": STILL, "frames": rows}, open(FJ, "w"), indent=1)
print("DONE", flush=True)
