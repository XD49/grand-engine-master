# MOB-LOOK-7 v10: leg-length choice for the director. v10 base (v08b legs) | player stand-in (Body B, 1.81 m) | long-shin +30% variant.
# Side view and 3/4, standing (frame 1) and mid-stride (frame 21), 1.0 m waist line. usage: blender -b --factory-startup --python legs10.py -- <base.blend> <long.blend> <outdir>
import bpy, math, sys, json
from mathutils import Vector
A = sys.argv[sys.argv.index("--") + 1:]; BASE, LONG, OUT = A
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
sc = bpy.context.scene
def emat(n, c, r=0.7, e=None, es=0.0):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r
    if e: b.inputs["Emission Color"].default_value = (*e, 1); b.inputs["Emission Strength"].default_value = es
    return m
def load(path, dy):
    with bpy.data.libraries.load(path, link=False) as (src, dst): dst.objects = [n for n in src.objects]
    objs = [o for o in dst.objects if o]
    for o in objs: sc.collection.objects.link(o)
    dead = [o for o in objs if o.type in ("LIGHT", "CAMERA")]; objs = [o for o in objs if o not in dead]
    for o in dead: bpy.data.objects.remove(o)
    for o in [o for o in objs if o.parent is None]: o.location.y += dy
    return objs
B_ = load(BASE, -0.85); L_ = load(LONG, 0.85)
bpy.ops.import_scene.fbx(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/BodyB/BodyB.fbx")
grey = emat("player", (0.30, 0.31, 0.33), 0.8)
for o in bpy.context.selected_objects:
    if o.type == "MESH": o.data.materials.clear(); o.data.materials.append(grey)
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 1.0)); ln = bpy.context.object; ln.scale = (0.02, 3.2, 0.006); ln.data.materials.append(emat("mark", (0.6, 0.12, 0.08), 0.6, (0.7, 0.15, 0.1), 1.0))
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (0.6, 0.63, 0.68, 1)
bpy.ops.mesh.primitive_plane_add(size=30); bpy.context.object.data.materials.append(emat("snow", (0.78, 0.8, 0.84), 0.9))
sd = bpy.data.lights.new("sun", "SUN"); sd.energy = 2.8; su = bpy.data.objects.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(50), 0, math.radians(120))
cd = bpy.data.cameras.new("c"); cam = bpy.data.objects.new("c", cd); sc.collection.objects.link(cam); sc.camera = cam
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x, sc.render.resolution_y = 1600, 900; sc.eevee.taa_render_samples = 32
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 90
def top(objs):
    return max((o.matrix_world @ Vector(c)).z for o in objs if o.type == "MESH" and not o.name.startswith("stick") for c in o.bound_box)
INFO = {}
for fr, nm in ((1, "stand"), (21, "stride")):
    sc.frame_set(fr); bpy.context.view_layer.update(); INFO[nm] = {"base_top": round(top(B_), 3), "long_top": round(top(L_), 3)}
    for vw, loc, lens in (("side", (6.2, 0, 0.95), 50),):
        cam.location = loc; tgt = Vector((0, 0, 0.92)); cam.rotation_euler = (tgt - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); cd.lens = lens
        sc.render.filepath = f"{OUT}/legs_{nm}_{vw}.jpg"; bpy.ops.render.render(write_still=True)
json.dump(INFO, open(OUT + "/legs_info.json", "w"), indent=1); print("INFO", INFO)
