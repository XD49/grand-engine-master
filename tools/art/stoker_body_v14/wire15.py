# MOB-MESH-1: grey + dark wireframe overlay renders of every joint (before/after). Same cameras for any version.
# usage: blender -b <rig.blend> --python wire15.py -- <outdir> [frame] [only=name,name]
import bpy, sys, os, math
from mathutils import Vector
A = sys.argv[sys.argv.index("--") + 1:]; OUT = A[0]; FR = int(A[1]) if len(A) > 1 else 1
ONLY = set(A[2][5:].split(",")) if len(A) > 2 and A[2].startswith("only=") else None
os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene; OB = bpy.data.objects; sc.frame_set(FR)
for o in list(OB):
    if o.type == "LIGHT" or o.type == "CAMERA": bpy.data.objects.remove(o)
    elif o.type == "MESH" and o.name in ("stick", "snow"): o.hide_render = True
def emat(n, c, r, e=0):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r
    return m
GREY = emat("wgrey", (0.42, 0.42, 0.42), 0.6); WIRE = emat("wwire", (0.012, 0.012, 0.014), 0.9)
for o in [o for o in OB if o.type == "MESH" and not o.hide_render]:
    me = o.data
    for i in range(len(me.materials)): me.materials[i] = GREY
    w = bpy.data.objects.new(o.name + "_wire", me); sc.collection.objects.link(w); w.parent = o; w.matrix_parent_inverse.identity(); w.matrix_basis.identity()
    m = w.modifiers.new("w", "WIREFRAME"); m.thickness = 0.0011; m.use_replace = True; m.use_even_offset = True; m.material_offset = 0
    w.data = me
    # wireframe object needs its own material slot override: use object-level material link
    w.material_slots and None
    for i, s in enumerate(w.material_slots): s.link = "OBJECT"; s.material = WIRE
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32
sc.view_settings.view_transform = "Standard"; sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 90
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (0.75, 0.76, 0.78, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.8
for rot, en in (((50, 0, 35), 2.6), ((60, 0, 200), 1.0)):
    d = bpy.data.lights.new("s", "SUN"); d.energy = en; s = bpy.data.objects.new("s", d); sc.collection.objects.link(s); s.rotation_euler = [math.radians(a) for a in rot]
cd = bpy.data.cameras.new("cam"); cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam; cd.clip_start = 0.01
def P(n): return OB[n].matrix_world.translation.copy()
def shot(n, tgt, dirv, dist, lens=50, rx=700, ry=700):
    if ONLY and n not in ONLY: return
    d = Vector(dirv).normalized(); cam.location = Vector(tgt) + d * dist; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler(); cd.lens = lens
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{n}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", n)
FR3 = (0.55, -1, 0.25); BK3 = (0.55, 1, 0.3)
# the four circled places (director's picture: 3/4 front from the robot's front-left)
shot("c1_elbow_L", P("forearm_L"), (0.9, -0.8, 0.15), 0.26)
shot("c2_wrist_L", P("hand_L") + Vector((0, 0, 0.01)), (0.7, -1, 0.1), 0.2)
shot("c3_wrist_R", P("hand_R") + Vector((0, 0, 0.01)), (-0.5, -1, 0.1), 0.2)
for _s, _sx in (("L", 1), ("R", -1)):                                              # MOB-MESH-1c: wrist straight on, front and side
    shot("w_wrist_%s_front" % _s, P("hand_" + _s) + Vector((0, 0, 0.02)), (0, -1, 0.05), 0.24)
    shot("w_wrist_%s_side" % _s, P("hand_" + _s) + Vector((0, 0, 0.02)), (_sx, 0, 0.05), 0.24)
shot("c4_waist", Vector((0, -0.02, 0.43)), (0.35, -1, 0.15), 0.42)
# every other joint
shot("j_shoulder_L", P("upper_arm_L"), (1, -0.5, 0.3), 0.3); shot("j_shoulder_R", P("upper_arm_R"), (-1, -0.5, 0.3), 0.3)
shot("j_elbow_R", P("forearm_R"), (-0.9, -0.8, 0.15), 0.26)
shot("j_neck", P("head") + Vector((0, 0, 0.03)), (0.6, -1, 0.5), 0.3)
shot("j_hips", Vector((0, 0, 0.35)), (0.5, -1, 0.05), 0.4)
shot("j_hip_back", Vector((0, 0, 0.36)), (0.4, 1, 0.2), 0.4)
shot("j_knee_L", P("shin_L"), (1, -0.6, 0.1), 0.25); shot("j_knee_R", P("shin_R"), (-1, -0.6, 0.1), 0.25)
shot("j_ankle_L", P("ankle_L"), (1, -0.7, 0.4), 0.24); shot("j_ankle_back", P("ankle_L"), (0.5, 1, 0.4), 0.24)
shot("j_fingers_L", P("hand_L") + Vector((0, 0, -0.04)), (0.9, -0.3, -0.3), 0.18); shot("j_fingers_R", P("hand_R") + Vector((0, 0, -0.04)), (-0.9, -0.3, -0.3), 0.18)
shot("j_grille_hinge", P("grille_door"), (1, -0.6, 0.2), 0.24)
shot("g_grille_front", OB["grille_door"].matrix_world @ Vector((-0.143, -0.03, 0)), (0.15, -1, 0.1), 0.48)
shot("j_stack", Vector((0.11, 0.05, 0.86)), (0.6, 0.7, 0.5), 0.3)
shot("j_back", Vector((0, 0.05, 0.7)), (0.3, 1, 0.25), 0.55)
# full body
shot("full_front", Vector((0, 0, 0.48)), (0, -1, 0.08), 1.9, 50, 700, 1000)
shot("full_back", Vector((0, 0, 0.48)), (0, 1, 0.08), 1.9, 50, 700, 1000)
shot("full_side", Vector((0, 0, 0.48)), (1, 0, 0.08), 1.9, 50, 700, 1000)
print("DONE")
