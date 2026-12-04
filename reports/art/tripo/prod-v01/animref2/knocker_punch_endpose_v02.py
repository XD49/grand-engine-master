"""Animation reference v02, step 1b: END frame for the punch clip (models that take a last frame). Same concept pose, but the claw arm has punched
straight forward and the piston forearm is fired out (v04 values: arm aimed -75 deg, forearm slid +0.244 m along the bone = 0.5 m stroke).
Based on: pose the rigged Knocker A like the first approved concept (codex_knocker_a_pose_artpass_v02.png):
wide lunge (hammer-side leg forward and bent, other leg back), body leaning forward, hammer arm raised up and back over the shoulder,
claw arm reaching forward and down. Feet re-planted on the ground (measured on the skinned mesh). The piston forearm stays retracted, ready to fire.
Opens prod-v01/PH_KnockerA_anim_v04.blend (never saved). Eevee.
Run: blender.exe -b prod-v01/PH_KnockerA_anim_v04.blend --python prod-v01/animref2/knocker_concept_pose_v01.py [quick]
Writes (refuses to overwrite): animref2/end_punch_{side,front,threeq,tp}_v02.png (960 x 960), animref2/end_punch_v02.json; v02 aims the arm forward-out so the punch reads in 3/4
"""
import bpy, os, sys, json, math
from mathutils import Vector, Euler
HERE = os.path.dirname(os.path.abspath(__file__)); QUICK = "quick" in sys.argv
VIEWS = ("side", "front", "threeq", "tp")
OUTS = {k: os.path.join(HERE, ("quick_end_%s.png" if QUICK else "end_punch_%s_v02.png") % k) for k in VIEWS}
PJ = os.path.join(HERE, "end_punch_v02.json")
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
CL = arm.data.bones["claw_lower"]; CDIR = (CL.tail_local - CL.head_local).normalized()
POSE = {
    # wide straddle: legs spread sideways, knees a little bent (ry + swings a hanging bone's lower end to -X, the hammer side)
    "thigh_R": {"ry": 40, "rx": -10}, "shin_R": {"ry": -24, "rx": 14},
    "thigh_L": {"ry": -40, "rx": 8}, "shin_L": {"ry": 24, "rx": 8},
    "hips": {"loc": (0, 0, 0)},
    "spine": {"rx": 24, "ry": 6}, "head": {"rx": -10},
    # hammer arm held out and up to the hammer side, head far out (hanging + ry 125 = 35 deg above horizontal), a little forward
    "shoulder_R": {"ry": 0}, "hammer": {"ry": 116, "rx": 4},
    # claw reaching forward, down and out on the other side, piston forearm retracted
    "claw_upper": {"rx": -84, "ry": -38}, "claw_lower": {"rx": -6, "loc": tuple(CDIR * 0.244)},
}
set_pose(POSE); dz = F0 - minz(FEET); POSE["hips"]["loc"] = (0, 0, dz); set_pose(POSE)
FEET_GAP = round(minz(FEET) - F0, 3); HAM_LOW = round(minz(HAM) - F0, 3)
print("POSE hips dz %.3f m, feet %.3f, hammer lowest %.3f m above ground" % (dz, FEET_GAP, HAM_LOW), flush=True)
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
info = dict(concept="reports/art/codex/codex_knocker_a_pose_artpass_v02.png", pose=POSE, feet_gap_m=FEET_GAP, hammer_lowest_m=HAM_LOW, cams={})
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
