# SUIT-WRINKLE-2: grey clay look at the cloth-run result (posed high) beside the low suit, to judge the folds before baking.
# Run: blender -b <Suit_wr2_sim_L*.blend> -P wrinkle2_look.py -- <out folder>
import bpy, sys, os, math
from mathutils import Vector as V
OUT = sys.argv[sys.argv.index("--") + 1:][0]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE")
HP = bpy.data.objects["SuitHi_posed"]; su = bpy.data.objects["PL_UnderSuit"]
clay = bpy.data.materials.new("clay"); clay.use_nodes = True; b = clay.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (.55, .53, .5, 1); b.inputs["Roughness"].default_value = .8
for o in sc.objects:
    if o.type == "MESH": o.hide_render = o.name not in ("SuitHi_posed", "PL_UnderSuit", "PL_Balaclava_01", "PL_UnderHands", "PL_BareFeet")
for o in (HP, su):
    o.data.materials.clear(); o.data.materials.append(clay)
for p in HP.data.polygons: p.use_smooth = True
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 32; sc.view_settings.view_transform = "Standard"
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.30, .31, .33, 1)
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 2.2; l.data.angle = .3; l.rotation_euler = (.9, 0, -.6); sc.collection.objects.link(l)
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
def jp(n): return ARM.matrix_world @ ARM.pose.bones["mixamorig:" + n].head
def shot(name, t, az, osz, rx, ry, el=.08):
    cam.data.type = "ORTHO"; a = math.radians(az); d = V((math.sin(a), -math.cos(a), el)).normalized(); cam.location = V(t) + d * 8; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cam.data.ortho_scale = osz
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
for k, show in (("hi", "SuitHi_posed"), ("lo", "PL_UnderSuit")):
    HP.hide_render = show != "SuitHi_posed"; su.hide_render = show != "PL_UnderSuit"
    h = jp("Hips"); c = (h.x, h.y, .92)
    for n, az in (("f", 0), ("b", 180), ("s", 90), ("q", 35)): shot(f"{k}_{n}", c, az, 1.95, 540, 960)
    shot(f"{k}_elbowL", jp("LeftForeArm"), 20, .36, 480, 480, .25); shot(f"{k}_elbowR", jp("RightForeArm"), -30, .36, 480, 480, .25)
    shot(f"{k}_kneepit", jp("LeftLeg"), 165, .42, 480, 480); shot(f"{k}_waist", jp("Spine"), 20, .55, 480, 480); shot(f"{k}_blades", jp("Spine2"), 180, .6, 480, 480)
    shot(f"{k}_ankle", jp("RightFoot") + V((0, 0, .08)), 160, .36, 480, 480)
print("LOOK DONE")
