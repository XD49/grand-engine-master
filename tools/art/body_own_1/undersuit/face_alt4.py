# UNDER-4: the same head painted from another CC0 MakeHuman skin (paint_undersuit4.py with UNDER_SKIN / UNDER_TEXDIR), rendered at the face-sheet angles.
# blender -b <work>/UnderSuit_v04.blend -P face_alt4.py -- <work> <texdir name> <out folder>
import bpy, sys, os, math
from mathutils import Vector as V
W, TD, OUT = sys.argv[sys.argv.index("--") + 1:][:3]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; arm = next(o for o in bpy.data.objects if o.type == "ARMATURE")
# fit_undersuit4.py's render setup (it is added after the save, so the .blend has none): grey world, one soft sun, orthographic
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 48; sc.view_settings.view_transform = "Standard"; w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.36, .365, .38, 1)
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.6; l.data.angle = .5; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l); cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"
n = 0
for im in bpy.data.images:
    f = im.filepath.replace("\\", "/")
    if "/tex/PL_UnderHead_" in f: im.filepath = f.replace("/tex/", f"/{TD}/"); im.reload(); n += 1
print("SWAPPED", n)
def shot(name, t, az, osz, rx, ry, el=.18):
    a = math.radians(az); d = V((math.sin(a), -math.cos(a), el)).normalized(); cam.location = V(t) + d * 8; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cam.data.ortho_scale = osz
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
def turn(deg):
    for nm, k in (("mixamorig:Neck", .6), ("mixamorig:Head", .4)): pb = arm.pose.bones[nm]; pb.rotation_mode = "XYZ"; pb.rotation_euler = (0, math.radians(deg * k), 0)
    bpy.context.view_layer.update()
turn(0)
shot("close_headf", (0, -.07, 1.645), 0, .34, 700, 700, .02); shot("close_headq", (0, -.07, 1.645), 30, .34, 700, 700, .05); shot("close_heads", (0, -.03, 1.645), 90, .34, 700, 700, .02)
turn(60); shot("close_head_turn", (0, -.05, 1.645), 0, .34, 700, 700, .02); turn(0)
shot("far_head", (0, -.03, 1.40), 25, 1.0, 180, 180, .10)
print("ALT DONE")
