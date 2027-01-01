# BODY-SUIT-2 step 3 (Blender, Eevee): v03 flat-shaded with the painted atlas (nearest filter, as the game draws it),
# in a white-day set (pale overcast sky, low sun, snow floor). Views: q34 front, q34 back.
# run: blender -b <work>/v03_suituv.blend --python suit2_look.py -- <work> <out dir> <res_x> <res_y> [views]
import bpy, sys, os, math
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]
W, OUT, RX, RY = a[0], a[1], int(a[2]), int(a[3]); VIEWS = a[4].split(",") if len(a) > 4 else ["front34", "back34"]
os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; ob = bpy.data.objects["v03_suit"]; me = ob.data
mat = bpy.data.materials.new("suit2"); mat.use_nodes = True; nt = mat.node_tree
bs = nt.nodes["Principled BSDF"]; bs.inputs["Roughness"].default_value = 0.92
im = nt.nodes.new("ShaderNodeTexImage"); im.image = bpy.data.images.load(os.path.join(W, "suit_1024.png")); im.interpolation = "Closest"
nt.links.new(im.outputs["Color"], bs.inputs["Base Color"])
me.materials.clear(); me.materials.append(mat)
for p in me.polygons: p.use_smooth = False; p.material_index = 0
# white day set
w = bpy.data.worlds.new("day"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.78, 0.84, 0.93, 1); bg.inputs[1].default_value = 1.1
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(58), 0, math.radians(-35))); s = bpy.context.object.data
s.energy = 2.6; s.color = (1.0, 0.97, 0.92); s.angle = math.radians(3)
bpy.ops.mesh.primitive_plane_add(size=40, location=(0, 0, 0)); fl = bpy.context.object
fm = bpy.data.materials.new("snow"); fm.use_nodes = True; fb = fm.node_tree.nodes["Principled BSDF"]
fb.inputs["Base Color"].default_value = (0.86, 0.89, 0.93, 1); fb.inputs["Roughness"].default_value = 0.8; fl.data.materials.append(fm)
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "AgX"; sc.view_settings.look = "AgX - Medium High Contrast"
sc.render.resolution_x, sc.render.resolution_y = RX, RY
try: sc.eevee.use_raytracing = True
except Exception: pass
cd = bpy.data.cameras.new("cam"); cd.lens = 85; cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
T = Vector((0, 0, 0.93))
def shot(name, az, el=6, dist=7.4, t=T, lens=85):
    r, e = math.radians(az), math.radians(el)
    d = Vector((math.sin(r) * math.cos(e), -math.cos(r) * math.cos(e), math.sin(e)))
    cd.lens = lens; cam.location = t + d * dist; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler()
    sc.render.filepath = os.path.join(OUT, name + ".png"); bpy.ops.render.render(write_still=True)
V = {"front34": dict(az=35, dist=6.3, t=Vector((0, 0, 0.98))), "back34": dict(az=215, dist=6.3, t=Vector((0, 0, 0.98))), "front": dict(az=0), "back": dict(az=180),
     "face": dict(az=25, el=3, dist=2.2, t=Vector((0, 0, 1.62))), "shoulder": dict(az=40, el=15, dist=3.2, t=Vector((0.1, 0, 1.35))),
     "hip": dict(az=-60, el=5, dist=3.2, t=Vector((-0.08, 0, 0.95)))}
for v in VIEWS: shot(v, **V[v])
print("DONE")
