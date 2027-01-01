# UNDER-4 suit check: close-ups of navel, lower back, shoulder caps and collar front; textured, then plain grey (shape only).
# blender -b <work>/UnderSuit_v04.blend -P suit_look4.py -- <work> <unused> <out folder>
import bpy, sys, os, math
from mathutils import Vector as V
W, TD, OUT = sys.argv[sys.argv.index("--") + 1:][:3]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; arm = next(o for o in bpy.data.objects if o.type == "ARMATURE")
# fit_undersuit4.py's render setup (it is added after the save, so the .blend has none): grey world, one soft sun, orthographic
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 48; sc.view_settings.view_transform = "Standard"; w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.36, .365, .38, 1)
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.6; l.data.angle = .5; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l); cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"
def shot(name, t, az, osz, rx, ry, el=.18):
    a = math.radians(az); d = V((math.sin(a), -math.cos(a), el)).normalized(); cam.location = V(t) + d * 8; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cam.data.ortho_scale = osz
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
def all_shots(tag):
    shot(f"{tag}_navel", (0, -.10, 1.08), 15, .40, 500, 500, .05); shot(f"{tag}_back", (0, .10, 1.12), 180, .50, 500, 500, .10)
    shot(f"{tag}_capf", (.20, -.02, 1.44), 20, .30, 500, 500, .35); shot(f"{tag}_capt", (.20, 0, 1.44), 0, .30, 500, 500, 4.0)
    shot(f"{tag}_collar", (0, -.09, 1.50), 0, .22, 500, 500, .05)
all_shots("tex")
g = bpy.data.materials.new("grey"); g.use_nodes = True; g.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.5, .5, .5, 1)
su = bpy.data.objects["PL_UnderSuit"]; [su.data.materials.__setitem__(i, g) for i in range(len(su.data.materials))]
all_shots("grey"); print("SUIT LOOK DONE")
