# BASE-BODY-REF-1 B2: wireframe close-up of the shoulder (grey body + dark edges), Eevee. args: out.png
import bpy, sys, math
from mathutils import Vector
out = sys.argv[sys.argv.index("--") + 1]
sc = bpy.context.scene
for o in sc.objects: o.hide_render = not (o.type == "MESH" and o.name.startswith("Body_")) and o.type != "ARMATURE"
grey = bpy.data.materials.new("grey"); grey.use_nodes = True; grey.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.62, 0.62, 0.62, 1)
ink = bpy.data.materials.new("ink"); ink.use_nodes = True; b = ink.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (0.02, 0.02, 0.03, 1); b.inputs["Roughness"].default_value = 1
for o in [o for o in sc.objects if o.type == "MESH" and o.name.startswith("Body_")]:
    for i in range(len(o.data.materials)): o.data.materials[i] = grey
    w = o.copy(); w.data = o.data.copy(); sc.collection.objects.link(w); w.data.materials.clear(); w.data.materials.append(ink)
    m = w.modifiers.new("wf", "WIREFRAME"); m.thickness = 0.0022; m.use_replace = True
    w.modifiers.move(len(w.modifiers) - 1, 0)   # wire before armature keeps it on the surface
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x, sc.render.resolution_y = 1600, 1100
sc.world = sc.world or bpy.data.worlds.new("w"); sc.world.use_nodes = True; sc.world.node_tree.nodes["Background"].inputs[0].default_value = (0.55, 0.57, 0.6, 1)
sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN")); sun.data.energy = 3.2; sun.rotation_euler = (math.radians(50), 0, math.radians(30)); sc.collection.objects.link(sun)
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); cam.data.lens = 50; sc.collection.objects.link(cam); sc.camera = cam
def shot(loc, tgt, path):
    cam.location = Vector(loc); cam.rotation_euler = (Vector(tgt) - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)
# Blender world: z up, character faces -y after FBX axis conversion
shot((0.85, -1.15, 1.55), (0.12, 0, 1.38), out.replace(".png", "_front.png"))
shot((-0.85, 1.15, 1.55), (-0.12, 0, 1.38), out.replace(".png", "_back.png"))
shot((0.55, -1.35, 1.0), (0.08, 0, 0.98), out.replace(".png", "_hip.png"))
print("DONE")
