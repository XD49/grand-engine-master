# ART-CRASH-2 renders, Eevee + ray tracing.  blender -b CrashField_v02_stage1.blend -P render_crashfield_s1.py -- <out folder> <name,name,...>
# Each prop beside its approved grey version: day close-up, and 15 m away at night with one fire to the left.
import bpy, sys, os, math
from mathutils import Vector as V
a = sys.argv[sys.argv.index("--")+1:]; OUT, NAMES = a[0], a[1].split(","); os.makedirs(OUT, exist_ok=True); HERE = os.path.dirname(os.path.abspath(__file__))
sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 32; sc.view_settings.view_transform = "Standard"
for o in bpy.data.objects: o.hide_render = True
with bpy.data.libraries.load(HERE+"/../v01_grey/CrashField_v01_grey.blend") as (s, d): d.objects = [n for n in s.objects if n.startswith("CF_")]
G = {}
for o in d.objects: sc.collection.objects.link(o); G[o.name.split(".")[0]] = o; o.hide_render = True
def mat(n, c, r=.95):
    m = bpy.data.materials.new(n); m.use_nodes = True; p = m.node_tree.nodes["Principled BSDF"]; p.inputs["Base Color"].default_value = (*c, 1); p.inputs["Roughness"].default_value = r; return m
bpy.ops.mesh.primitive_plane_add(size=400); bpy.context.object.data.materials.append(mat("snow", (.60, .63, .67)))
bpy.ops.mesh.primitive_cube_add(size=1); wall = bpy.context.object; wall.scale = (2.6, .12, 1.9); hull = mat("hull", (.075, .08, .085), .6); wall.data.materials.append(hull)
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]
sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN")); fire = bpy.data.objects.new("fire", bpy.data.lights.new("fire", "POINT")); cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
for o in (sun, fire, cam): sc.collection.objects.link(o)
sc.camera = cam; fire.data.color = (1, .47, .17); fire.data.shadow_soft_size = .35; cam.data.sensor_fit = "VERTICAL"
def look(p, t): cam.location = p; cam.rotation_euler = (V(t)-V(p)).to_track_quat("-Z", "Y").to_euler()
def shoot(n): sc.render.filepath = f"{OUT}/{n}.png"; bpy.ops.render.render(write_still=True)
AZ = {"KitBag": -32, "AmmoCase": 35, "Locker_St": -16, "Locker_Do": 42, "Slumped": 30, "Side": -28}
for n in NAMES:
    s1 = bpy.data.objects[n]; base = {"CF_Locker_Standing_Closed": "CF_Locker_Standing", "CF_Locker_Down_Closed": "CF_Locker_Down"}.get(n, n.replace("_NoCoat", "")); g = G[base]
    az = math.radians(next(v for k, v in AZ.items() if k in n)); slump = "Slumped" in n
    for tag, o in (("grey", g), ("s1", s1)):
        o.hide_render = False; o.location = (0, 0, 0); o.rotation_euler = (0, 0, 0); bpy.context.view_layer.update()
        c = [V(b) for b in s1.bound_box]; lo, hi = [V([f(p[i] for p in c) for i in range(3)]) for f in (min, max)]; mid = (lo+hi)/2
        wall.hide_render = not slump; wall.location = (0, .81, .95)
        # day, close
        bg.inputs[0].default_value = (.74, .78, .84, 1); bg.inputs[1].default_value = .55; sun.data.energy = 2.4; sun.data.angle = .15; sun.data.color = (1, 1, 1); sun.rotation_euler = (math.radians(48), 0, math.radians(-52)); fire.data.energy = 0
        sc.render.use_border = False; sc.render.resolution_x = sc.render.resolution_y = 480; cam.data.angle = math.radians(28); D = (hi-lo).length*(2.05 if "Standing" in n else 1.95)
        for v, da in (("front", 0), ("back", math.pi*.86)):
            if v == "back" and (tag == "grey" or slump): continue
            e = math.radians(20); look(mid+D*V((math.sin(az+da)*math.cos(e), -math.cos(az+da)*math.cos(e), math.sin(e))), mid); shoot(f"{n}_{tag}_{v}")
        if tag == "s1" and slump: wall.hide_render = True; e = math.radians(24); look(mid+D*V((math.sin(az+2.7)*math.cos(e), -math.cos(az+2.7)*math.cos(e), math.sin(e))), mid); shoot(f"{n}_{tag}_back"); wall.hide_render = False
        # night, 15 m, true pixels of a 1920x1080 picture, fire 3.5 m to the left and a little in front
        bg.inputs[0].default_value = (.115, .135, .17, 1); bg.inputs[1].default_value = .22; sun.data.energy = .10; sun.data.color = (.75, .84, 1); sun.rotation_euler = (math.radians(55), 0, math.radians(40)); fire.data.energy = 260
        right = V((math.cos(az), math.sin(az), 0)); fwd = V((-math.sin(az), math.cos(az), 0)); fire.location = -right*3.5-fwd*1.6+V((0, 0, .6))
        cam.data.angle = math.radians(42); look(V((0, 0, 2.0))-fwd*15, (0, 0, .9)); sc.render.resolution_x, sc.render.resolution_y = 1920, 1080
        sc.render.use_border = sc.render.use_crop_to_border = True; pw, ph = 230, 230; sc.render.border_min_x = .5-pw/2/1920; sc.render.border_max_x = .5+pw/2/1920; y0 = .5-(140/1080); sc.render.border_min_y = y0; sc.render.border_max_y = y0+ph/1080
        shoot(f"{n}_{tag}_night"); o.hide_render = True
