# BAKE-1: plain grey clay renders (no texture) of a Stoker object rig, low or high, same cameras. Eevee.
# usage: blender -b <rig.blend> --python clay16c.py -- <outdir>
import bpy, math, sys, os
from mathutils import Vector
OUT = sys.argv[sys.argv.index("--") + 1]; os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene; OB = bpy.data.objects
sc.frame_set(1); sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 48
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 92
clay = bpy.data.materials.new("clay"); clay.use_nodes = True; b = clay.node_tree.nodes["Principled BSDF"]
b.inputs["Base Color"].default_value = (0.36, 0.36, 0.36, 1); b.inputs["Roughness"].default_value = 0.55
sc.view_layers[0].material_override = clay
for l in [o for o in OB if o.type == "LIGHT"]: l.hide_render = True
MESH = [o for o in OB if o.type == "MESH" and not o.hide_render]
P = [o.matrix_world @ Vector(c) for o in MESH for c in o.bound_box]
LO = Vector([min(p[i] for p in P) for i in range(3)]); HI = Vector([max(p[i] for p in P) for i in range(3)]); C = (LO + HI) / 2; H = HI.z - LO.z
def cen(n): o = OB[n]; return sum((o.matrix_world @ Vector(c) for c in o.bound_box), Vector()) / 8
TC = cen("chest"); HC = cen("hand_L"); FC = cen("foot_L")
bpy.ops.mesh.primitive_plane_add(size=60, location=(0, 0, LO.z)); fl = bpy.context.object
w = sc.world or bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; BG = w.node_tree.nodes["Background"]
BG.inputs[0].default_value = (0.55, 0.57, 0.6, 1); BG.inputs[1].default_value = 0.9
for rot, e in (((52, 0, 30), 3.0), ((60, 0, 200), 0.8)):
    sd = bpy.data.lights.new("sun", "SUN"); su = bpy.data.objects.new("sun", sd); sc.collection.objects.link(su)
    su.rotation_euler = [math.radians(a) for a in rot]; sd.energy = e; sd.angle = math.radians(3)
cd = bpy.data.cameras.new("cam"); cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def aim(loc, tgt, lens): cam.location = loc; cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); cd.lens = lens
ONLY = [x for x in os.environ.get("ONLY", "").split(",") if x and x != "1"]
def shot(name, rx=900, ry=1000):
    if ONLY and name not in ONLY: return
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{name}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", name)
aim((C.x + 0.9, C.y - 2.6, LO.z + 0.95), (C.x, C.y, LO.z + H * 0.5), 80); shot("front")
aim((C.x + 2.0, C.y - 1.9, LO.z + 1.1), (C.x, C.y, LO.z + H * 0.5), 80); shot("threequarter")
aim((C.x - 1.0, C.y + 2.6, LO.z + 1.0), (C.x, C.y, LO.z + H * 0.5), 80); shot("back")
aim((TC.x + 0.45, TC.y - 0.75, TC.z + 0.12), TC, 55); shot("close_core", 900, 900)
aim((TC.x - 0.45, TC.y + 0.75, TC.z + 0.2), TC, 55); shot("close_back", 900, 900)
aim((HC.x + 0.25, HC.y - 0.42, HC.z + 0.1), HC, 55); shot("close_hand", 900, 900)
aim((FC.x + 0.35, FC.y - 0.5, FC.z + 0.3), FC + Vector((0, 0, 0.03)), 55); shot("close_foot", 900, 900)
# zoom checks (only when asked with ONLY=...): the close_core view at double focal length on the head/shoulder and on the waist
aim((TC.x + 0.45, TC.y - 0.75, TC.z + 0.12), TC + Vector((0.03, 0, 0.14)), 120); shot("zoom_head", 900, 900)
aim((TC.x + 0.45, TC.y - 0.75, TC.z + 0.12), TC + Vector((0.0, 0, -0.14)), 120); shot("zoom_waist", 900, 900)
aim((TC.x + 0.75, TC.y - 0.35, TC.z + 0.1), TC + Vector((0.12, 0, 0.08)), 120); shot("zoom_side", 900, 900)
