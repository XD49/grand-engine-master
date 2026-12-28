# Renders the D0 set on one grey-snow rig (Eevee): each model at 2 m and 10 m, then all together. Args: out=<dir> then name=blend:root pairs.
import bpy, os, sys, math
from mathutils import Vector
KV = [x for x in sys.argv[sys.argv.index("--") + 1:]]; OUT = os.path.abspath(KV[0]); os.makedirs(OUT, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
sc.render.engine = 'BLENDER_EEVEE'
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.view_settings.view_transform = 'Standard'
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.42, 0.44, 0.47, 1); bg.inputs[1].default_value = 0.9
def sun(nm, e, rot):
    L = bpy.data.objects.new(nm, bpy.data.lights.new(nm, 'SUN')); L.data.energy = e; L.rotation_euler = rot; sc.collection.objects.link(L)
sun("Sun", 3.2, (math.radians(50), 0, math.radians(35))); sun("Fill", 1.1, (math.radians(65), 0, math.radians(-140)))
bpy.ops.mesh.primitive_plane_add(size=200); gp = bpy.context.active_object; gm = bpy.data.materials.new("Snow"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.60, 0.62, 0.65, 1); gp.data.materials.append(gm)
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 35
SETS = {}
for arg in KV[1:]:
    nm, rest = arg.split("=", 1); path, rootn = rest.rsplit(":", 1)
    with bpy.data.libraries.load(path, link=False) as (s, d): d.objects = list(s.objects)
    root = [o for o in d.objects if o and o.name.startswith(rootn) and o.parent is None and o.type in ('EMPTY', 'MESH')][0]
    def under(o):
        while o:
            if o is root: return True
            o = o.parent
        return False
    keep = [o for o in d.objects if o and under(o) and o.type in ('EMPTY', 'MESH')]
    for o in keep: sc.collection.objects.link(o)
    SETS[nm] = (root, keep)
bpy.context.view_layer.update()
def ext(objs):
    v = [o.matrix_world @ p.co for o in objs if o.type == 'MESH' and not o.hide_render for p in o.data.vertices]
    return Vector([min(p[i] for p in v) for i in range(3)]), Vector([max(p[i] for p in v) for i in range(3)])
def shot(path, cz, d, ang=205, el=14, res=640, lens=35):
    r, e = math.radians(ang), math.radians(el); sc.render.resolution_x = sc.render.resolution_y = res; cam.data.lens = lens
    cam.location = (cz.x - d * math.sin(r) * math.cos(e), cz.y - d * math.cos(r) * math.cos(e), cz.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)
for nm, (root, objs) in SETS.items():
    for n2, (r2, o2) in SETS.items():
        for o in o2: o.hide_render = n2 != nm
    lo, hi = ext(objs); root.location -= Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z)); bpy.context.view_layer.update()
    lo, hi = ext(objs); cz = Vector((0, 0, hi.z * 0.48)); near = 2.0 if hi.z > 0.6 else 1.2
    shot(os.path.join(OUT, f"{nm}_2m.png"), cz, near); shot(os.path.join(OUT, f"{nm}_10m.png"), cz, 10.0)
# group: a row, as they would stand in the warm area
x = 0.0; order = list(SETS)
for nm in order:
    root, objs = SETS[nm]
    for o in objs: o.hide_render = False
    lo, hi = ext(objs); root.location.x += x - lo.x; x += (hi.x - lo.x) + 0.6
bpy.context.view_layer.update(); lo, hi = ext([o for n in SETS for o in SETS[n][1]])
sc.render.resolution_x, sc.render.resolution_y = 1280, 640
cz = Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, 0.8)); d = 9.0; r, e = math.radians(200), math.radians(16)
cam.location = (cz.x - d * math.sin(r) * math.cos(e), cz.y - d * math.cos(r) * math.cos(e), cz.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
sc.render.filepath = os.path.join(OUT, "group.png"); bpy.ops.render.render(write_still=True); print("RENDERS done")
