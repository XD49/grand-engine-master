# BODY-OWN-1 proof renders: same camera + light as the v03 review stills (build_mannequin_v03.py: grey, Standard,
# sun 40/10/-30 at 1.5, world 0.8 grey at 0.7, ortho 2.3 on z 0.95). Shape only, flat grey, no texture.
# Also writes the projected triangles of our body and of v03 (appended only now, for the comparison) per view.
# run: blender -b <BodyOwn.blend> --python look_own.py -- <v03_zoned.blend> <outdir> [res]
import bpy, sys, os, math
import numpy as np
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view
a = sys.argv[sys.argv.index("--") + 1:]; V03, OUT = a[0], a[1]; RES = int(a[2]) if len(a) > 2 else 1920
os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene
body = [o for o in sc.objects if o.type == "MESH"][0]
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.8, 0.82, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.7
sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN")); sc.collection.objects.link(sun)
sun.rotation_euler = (math.radians(40), math.radians(10), math.radians(-30)); sun.data.energy = 1.5
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "Standard"
sc.render.resolution_x = sc.render.resolution_y = RES
m = body.data.materials[0]; m.use_nodes = True
m.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.42, 0.43, 0.45, 1)
cd = bpy.data.cameras.new("cam"); cd.type = "ORTHO"; cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
C = Vector((0, 0, 0.95))
def place(az, el=0, scale=2.3):
    a_, e = math.radians(az), math.radians(el)
    d = Vector((math.sin(a_) * math.cos(e), -math.cos(a_) * math.cos(e), math.sin(e)))
    cam.location = C + d * 10; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cd.ortho_scale = scale
    bpy.context.view_layer.update()
def render(name):
    sc.render.filepath = os.path.join(OUT, name + ".png"); bpy.ops.render.render(write_still=True)
def proj(objs):
    dg = bpy.context.evaluated_depsgraph_get(); T = []; W_ = []
    for o in objs:
        me = o.evaluated_get(dg).to_mesh(); me.calc_loop_triangles(); M = o.matrix_world
        P = [world_to_camera_view(sc, cam, M @ v.co) for v in me.vertices]
        T += [[(P[i].x, 1 - P[i].y) for i in t.vertices] for t in me.loop_triangles]
        W_ += [list(sum((M @ me.vertices[i].co for i in t.vertices), Vector()) / 3) for t in me.loop_triangles]
        o.evaluated_get(dg).to_mesh_clear()
    return np.array(T, dtype=np.float32) * RES, np.array(W_, dtype=np.float32)
place(40); render("q34")
with bpy.data.libraries.load(V03) as (src, dst): dst.objects = [n for n in src.objects if n.startswith("Body_")]
v03 = []
for o in dst.objects:
    if o and o.type == "MESH": sc.collection.objects.link(o); o.hide_render = True; o.modifiers.clear(); v03.append(o)
print("V03 parts", len(v03))
data = {}
for name, az in (("front", 0), ("side", 90)):
    place(az); render(name)
    for k, objs in (("_own", [body]), ("_v03", v03)): data[name + k], data[name + k + "_w"] = proj(objs)
np.savez(os.path.join(OUT, "proj.npz"), px_per_m=RES / 2.3, **data); print("LOOK DONE")
