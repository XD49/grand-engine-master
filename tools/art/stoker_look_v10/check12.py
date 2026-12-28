# MOB-RIG-2 check sheet: the saved v12 rig as is (no picture-only parts), v11c day grade (albedo B, same sky/sun/snow, AgX).
# Shots: shut, open (embers + fuel), open with an empty basket (embers + fuel hidden), lifted off by pivot_core_lift and set on the snow.
# usage: blender -b stoker_G_v12_rig.blend --python check12.py -- <outdir>
import bpy, math, sys, os
from mathutils import Vector, Quaternion, Matrix
from bpy_extras.object_utils import world_to_camera_view
OUT = sys.argv[sys.argv.index("--") + 1]; os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene; OB = bpy.data.objects
def upd(): bpy.context.view_layer.update()
sc.frame_set(1)
for o in OB:
    if o.animation_data and o.name == "core_drum": o.animation_data.action = None
im = bpy.data.images.load("D:/Game Dev/Dopamine Factory/ArtSource/Characters/Stoker/G/tex_v11c/stoker_v11c_albedoB_1024.png", check_existing=True); im.colorspace_settings.name = "sRGB"
for m in bpy.data.materials:
    if m.name.startswith("m11c_atlas") and m.use_nodes and "T_albedo" in m.node_tree.nodes: m.node_tree.nodes["T_albedo"].image = im
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 48
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 92
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; BG = w.node_tree.nodes["Background"]; BG.inputs[0].default_value = (0.56, 0.59, 0.64, 1); BG.inputs[1].default_value = 1.0
m = bpy.data.materials.new("snow"); m.use_nodes = True; bb = m.node_tree.nodes["Principled BSDF"]; bb.inputs["Base Color"].default_value = (0.62, 0.64, 0.68, 1); bb.inputs["Roughness"].default_value = 0.9
bpy.ops.mesh.primitive_plane_add(size=120); bpy.context.object.data.materials.append(m)
sd = bpy.data.lights.new("sun", "SUN"); su = OB.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(52), 0, math.radians(30)); sd.energy = 2.2; sd.color = (1.0, 0.98, 0.95)
cd = bpy.data.cameras.new("cam"); cam = OB.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def wv(objs):
    dg = bpy.context.evaluated_depsgraph_get(); P = []
    for o in objs:
        e = o.evaluated_get(dg); me = e.to_mesh(); P += [o.matrix_world @ v.co for v in me.vertices]; e.to_mesh_clear()
    return P
def shot(name, loc, tgt, pts, res=(1000, 1000), fill=0.8):
    sc.render.resolution_x, sc.render.resolution_y = res; rx, ry = res
    cam.location = loc; cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); cd.lens = 50; cd.shift_x = cd.shift_y = 0; upd()
    for _ in range(4):
        V = [world_to_camera_view(sc, cam, p) for p in pts]; x0, x1 = min(v.x for v in V), max(v.x for v in V); y0, y1 = min(v.y for v in V), max(v.y for v in V)
        k = min(fill / (y1 - y0), 0.92 / (x1 - x0)); cd.lens *= k; big = max(rx, ry)
        cd.shift_x += ((x0 + x1) / 2 - 0.5) * k * rx / big; cd.shift_y += ((y0 + y1) / 2 - 0.5) * k * ry / big; upd()
    sc.render.filepath = f"{OUT}/{name}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", name)
D = OB["core_drum"]; TO = OB["torso"]; EM, FU = OB["core_embers"], OB["core_fuel"]; LP = OB["pivot_core_lift"]
D.rotation_mode = "QUATERNION"
def drum(deg): D.rotation_quaternion = Quaternion(D["rest_q"]) @ Quaternion(Vector((0, 0, 1)), math.radians(deg)); upd()
PARTS = [TO, D, EM, FU]
drum(0); shot("v12_shut", (-0.75, -1.45, 1.05), (0.0, -0.1, 0.72), wv([TO, D]))
drum(100); n = (D.matrix_world.to_3x3() @ Vector((0, 1, 0))).normalized(); c = D.matrix_world @ Vector((-0.124, 0.04, 0))
eye = c + n * 0.85 + Vector((0, -0.75, 0.42)); pts = [p for p in wv(PARTS) if p.z > 0.5]
shot("v12_open", eye, c, pts)
EM.hide_render = FU.hide_render = True; shot("v12_open_empty", eye, c, pts); EM.hide_render = FU.hide_render = False
drum(0); M0 = D.matrix_world.copy(); D.parent = None; D.matrix_world = M0; upd()
grip = LP.matrix_world.translation.copy()
D.matrix_world = Matrix.Translation((0.42, -0.38, 0.0)) @ Matrix.Translation(grip) @ Matrix.Rotation(math.radians(-40), 4, "Z") @ Matrix.Translation(-grip) @ M0; upd()
D.location.z -= min(p.z for p in wv([D])) - 0.005; upd()
shot("v12_lifted", (-0.9, -2.0, 1.25), (0.25, -0.3, 0.45), wv([TO, D] + [o for o in OB if o.type == "MESH" and o.name.startswith(("thigh", "shin", "foot", "ankle"))]))
print("CHECK DONE")
