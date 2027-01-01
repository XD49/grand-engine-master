# UNDER-4 head check: grey Eevee renders of the CC0 hm08 source head, UNDER-3's head and the new head at the same angles.
#   blender -b --factory-startup -P look_head4.py -- <us4 work> <us3 work> <out png prefix>
import bpy, sys, math
from mathutils import Vector as V
W4, W3, OUT = sys.argv[sys.argv.index("--") + 1:][:3]
sc = bpy.context.scene
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
def grab(path, name, new):
    with bpy.data.libraries.load(path) as (a, b): b.objects = [n for n in a.objects if n == name]
    o = b.objects[0]; o.name = new; sc.collection.objects.link(o); o.modifiers.clear(); o.parent = None; return o
obs = [grab(W4 + "/head_ref.blend", "MHref", "src"), grab(W3 + "/stage.blend", "PL_UnderHead", "u3"), grab(W4 + "/stage.blend", "PL_UnderHead", "u4")]
g = bpy.data.materials.new("g"); g.use_nodes = True; bs = g.node_tree.nodes["Principled BSDF"]; bs.inputs["Base Color"].default_value = (.55, .55, .55, 1); bs.inputs["Roughness"].default_value = .6
for o in obs:
    o.data.materials.clear(); o.data.materials.append(g)
    for p in o.data.polygons: p.use_smooth = True
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x = sc.render.resolution_y = 420
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.35, .36, .38, 1); w.node_tree.nodes["Background"].inputs[1].default_value = .6
sd = bpy.data.lights.new("s", "SUN"); sd.energy = 3.5; so = bpy.data.objects.new("s", sd); sc.collection.objects.link(so); so.rotation_euler = (math.radians(55), 0, math.radians(-35))
cd = bpy.data.cameras.new("c"); cd.type = "ORTHO"; cd.ortho_scale = .30; cam = bpy.data.objects.new("c", cd); sc.collection.objects.link(cam); sc.camera = cam
C = V((0, -.03, 1.66))
for az in (0, 35, 90, 150):
    a = math.radians(az); d = V((math.sin(a), -math.cos(a), .05)).normalized()
    cam.location = C + d * 2; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler()
    so.rotation_euler = (math.radians(55), 0, a - math.radians(35))
    for o in obs:
        for q in obs: q.hide_render = q is not o
        sc.render.filepath = f"{OUT}_{o.name}_{az}.png"; bpy.ops.render.render(write_still=True)
print("LOOK DONE")
