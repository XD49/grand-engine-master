"""Animation reference v03, step 1: the director's IDLE pose (2026-12-04): the LEFT front-view figure of reports/art/codex/codex_knocker_design3_artpass_v01.png.
"The body is leaning to the left a bit because it's like trying to carry the heavy right arm." Hammer block resting on the floor, torso + head lean
to its own left, claw hangs loose, wide stance, no arm raised. Feet planted and hammer contact solved on the skinned mesh.
Opens prod-v01/PH_KnockerA_anim_v04.blend (never saved). Eevee.
Run: blender.exe -b prod-v01/PH_KnockerA_anim_v04.blend --python prod-v01/animref2/knocker_concept_pose_v01.py [quick]
Writes (refuses to overwrite): animref2/idle_pose_{side,front,threeq,tp}_v03.png (960 x 960), animref2/idle_pose_v03.json
"""
import bpy, os, sys, json, math
from mathutils import Vector, Euler
HERE = os.path.dirname(os.path.abspath(__file__)); QUICK = "quick" in sys.argv
VIEWS = ("side", "front", "threeq", "tp")
OUTS = {k: os.path.join(HERE, ("quick_%s.png" if QUICK else "idle_pose_%s_v03.png") % k) for k in VIEWS}
PJ = os.path.join(HERE, "idle_pose_v03.json")
if not QUICK and any(os.path.exists(p) for p in list(OUTS.values()) + [PJ]): sys.exit("exists: never overwrite, bump the version")
sc = bpy.context.scene
arm = [o for o in sc.objects if o.type == "ARMATURE"][0]; K = bpy.data.objects["KnockerA_mesh"]
arm.rotation_mode = "XYZ"; arm.rotation_euler = (0, 0, 0)
if arm.animation_data: arm.animation_data.action = None
pbs = arm.pose.bones
for pb in pbs: pb.rotation_mode = "QUATERNION"
gname = {g.index: g.name for g in K.vertex_groups}
def vids(names): return [v.index for v in K.data.vertices if v.groups and gname[v.groups[0].group] in names]
FEET = vids({"shin_R", "shin_L"}); HAM = vids({"hammer"})
def minz(idx):
    bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); e = K.evaluated_get(dg); m = e.to_mesh()
    r = min((e.matrix_world @ m.vertices[i].co).z for i in idx); e.to_mesh_clear(); return r
def set_pose(spec):
    """spec: bone -> dict(rx, ry, rz degrees about world/rest axes; loc metres in world/rest axes). Same convention as anim v02-v04."""
    for pb in pbs:
        R3 = pb.bone.matrix_local.to_3x3(); s = spec.get(pb.name, {})
        Rw = Euler([math.radians(s.get(a, 0)) for a in ("rx", "ry", "rz")], "XYZ").to_matrix()
        pb.rotation_quaternion = (R3.inverted() @ Rw @ R3).to_quaternion(); pb.location = R3.inverted() @ Vector(s.get("loc", (0, 0, 0)))
set_pose({}); F0 = minz(FEET)
LEAN, OUT = 14.0, 30.0
POSE = {
    # director's idle (codex_knocker_design3_artpass_v01, LEFT front figure): heavy hammer arm hangs down, hammer block resting on the floor
    # out to its right side; torso + head lean a little to its own left (+X) to counter the weight; claw hangs loose; wide stance, nothing raised
    "thigh_R": {"ry": 14, "rx": -4}, "shin_R": {"ry": -6, "rx": 6},
    "thigh_L": {"ry": -16, "rx": 4}, "shin_L": {"ry": 8, "rx": 4},
    "hips": {"loc": (0, 0, 0), "ry": 4},
    "spine": {"ry": LEAN, "rx": 8}, "head": {"ry": -LEAN * 0.5, "rx": -4},
    "shoulder_R": {"ry": 0}, "hammer": {"ry": OUT, "rx": 6},
    "claw_upper": {"ry": -10, "rx": -6}, "claw_lower": {"ry": 6, "rx": -14},
}
def solve():
    """feet planted, then droop the hammer shoulder (shoulder_R ry -) until the hammer block rests on the floor (2 cm sink)"""
    lo, hi = -45.0, 15.0
    for _ in range(22):
        mid = (lo + hi) / 2; POSE["shoulder_R"]["ry"] = mid; POSE["hips"]["loc"] = (0, 0, 0); set_pose(POSE)
        dz = F0 - minz(FEET); POSE["hips"]["loc"] = (0, 0, dz); set_pose(POSE)
        if minz(HAM) - F0 > -0.02: hi = mid
        else: lo = mid
    return dz
dz = solve()
FEET_GAP = round(minz(FEET) - F0, 3); HAM_LOW = round(minz(HAM) - F0, 3)
print("POSE hips dz %.3f m, shoulder_R ry %.1f, feet %.3f, hammer lowest %.3f m above ground" % (dz, POSE["shoulder_R"]["ry"], FEET_GAP, HAM_LOW), flush=True)
# ---- look: flat grey, as the v01 stills, plus ground + Master for the third-person view ----
for o in sc.objects:
    if (o.type == "MESH" and o.name != "KnockerA_mesh") or o.type == "LIGHT": o.hide_render = True
w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes.get("Background"); bg.inputs["Color"].default_value = (0.32, 0.32, 0.32, 1); bg.inputs["Strength"].default_value = 1.0
sun = bpy.data.lights.new("RefSun", "SUN"); sun.energy = 3.0; so = bpy.data.objects.new("RefSun", sun); sc.collection.objects.link(so)
so.rotation_euler = (math.radians(50), 0, math.radians(-120)); sc.view_settings.view_transform = "Standard"
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 8 if QUICK else 32
try: sc.eevee.use_raytracing = True
except AttributeError: pass
R = 480 if QUICK else 960; sc.render.resolution_x = sc.render.resolution_y = R; sc.render.resolution_percentage = 100
def tp_mat(n, c):
    m = bpy.data.materials.new(n); m.use_nodes = True; m.diffuse_color = c
    b = m.node_tree.nodes.get("Principled BSDF"); b.inputs["Base Color"].default_value = c; b.inputs["Roughness"].default_value = 0.8; return m
gm = tp_mat("TP_ground", (0.30, 0.28, 0.24, 1)); mm = tp_mat("TP_master", (0.10, 0.20, 0.35, 1))
def tp_obj(op, mat, **kw):
    op(**kw); o = bpy.context.active_object; o.data.materials.append(mat); o.hide_render = True; return o
TP = [tp_obj(bpy.ops.mesh.primitive_plane_add, gm, size=60, location=(0, -4, F0)),
      tp_obj(bpy.ops.mesh.primitive_cylinder_add, mm, radius=0.22, depth=1.45, location=(-2.2, -5.3, F0 + 0.725)),
      tp_obj(bpy.ops.mesh.primitive_uv_sphere_add, mm, radius=0.15, location=(-2.2, -5.3, F0 + 1.62))]
CAMS = {"side": dict(loc=(-14.0, -0.6, 3.4), ortho=8.6), "front": dict(loc=(-1.2, -14.0, 3.6), ortho=9.8, tgt=(-1.2, -0.6, 3.6)), "threeq": dict(loc=(-9.8, -11.0, 3.6), ortho=9.8, tgt=(-0.8, -0.6, 3.6)),
        "tp": dict(loc=(-2.4, -8.6, F0 + 1.9), lens=24, tgt=(0.0, 0, F0 + 3.0))}
info = dict(concept="reports/art/codex/codex_knocker_design3_artpass_v01.png (left, front)", pose=POSE, feet_gap_m=FEET_GAP, hammer_lowest_m=HAM_LOW, cams={})
for k in VIEWS:
    c = CAMS[k]; cd = bpy.data.cameras.new("Ref_" + k)
    if "ortho" in c: cd.type = "ORTHO"; cd.ortho_scale = c["ortho"]
    else: cd.lens = c["lens"]
    co = bpy.data.objects.new("Ref_" + k, cd); sc.collection.objects.link(co); co.location = c["loc"]
    tgt = Vector(c.get("tgt", (0, -0.6, 3.4))); co.rotation_euler = (tgt - co.location).to_track_quat("-Z", "Y").to_euler()
    for o in TP: o.hide_render = (k != "tp")
    sc.camera = co; sc.render.filepath = OUTS[k]; bpy.ops.render.render(write_still=True); print("WROTE", OUTS[k])
    info["cams"][k] = {kk: (list(v) if isinstance(v, tuple) else v) for kk, v in c.items()}
if not QUICK: json.dump(info, open(PJ, "w"), indent=1)
