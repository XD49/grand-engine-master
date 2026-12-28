# MOB-LOOK-6b: proof renders of the v08b rig file: every key pose (3/4 + side), joint map (parts coloured, pivots shown).
# usage: blender -b stoker_G_v08b_rig.blend --python shots8b.py -- <outdir>
import bpy, math, sys, json, colorsys
from mathutils import Vector
OUT = sys.argv[sys.argv.index("--") + 1]; sc = bpy.context.scene; OB = bpy.data.objects
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x, sc.render.resolution_y = 900, 1000; sc.eevee.taa_render_samples = 32
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 90
w = sc.world or bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (0.55, 0.58, 0.63, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.9
bpy.ops.mesh.primitive_plane_add(size=6, location=(0, 0, 0)); gp = bpy.context.object; gm = bpy.data.materials.new("ground"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.42, 0.43, 0.45, 1); gp.data.materials.append(gm)
sd = bpy.data.lights.new("sun", "SUN"); sd.energy = 3.0; su = bpy.data.objects.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(50), 0, math.radians(35))
cd = bpy.data.cameras.new("cam"); cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def aim(loc, tgt, lens=55, ortho=None):
    cam.location = loc; cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    if ortho: cd.type = "ORTHO"; cd.ortho_scale = ortho
    else: cd.type = "PERSP"; cd.lens = lens
def shot(name): sc.render.filepath = f"{OUT}/{name}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", name)
mk = sorted(sc.timeline_markers, key=lambda m: m.frame)
lm = bpy.data.materials.new("log"); lm.use_nodes = True; lm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.20, 0.13, 0.08, 1)
for m in mk:
    sc.frame_set(m.frame); log = None
    if m.name.startswith("sit"):                                     # the log it sits on (seat = its lowest torso/hip/thigh point)
        bpy.context.view_layer.update(); lo = min(((o.matrix_world @ v.co) for n in ("torso", "hip_L", "hip_R", "thigh_L", "thigh_R") for o in [OB[n]] for v in o.data.vertices), key=lambda w: w.z)
        r = lo.z / 2; bpy.ops.mesh.primitive_cylinder_add(vertices=10, radius=r, depth=0.6, location=(0, lo.y, r), rotation=(0, math.pi / 2, 0)); log = bpy.context.object; log.data.materials.append(lm)
    aim((1.45, -1.95, 0.95), (0, 0, 0.42)); shot(f"pose_{m.name}_34")
    aim((2.6, 0.0, 0.45), (0, 0, 0.45), ortho=1.25); shot(f"pose_{m.name}_side")
    if m.name == "feed": aim((1.6, -1.1, 1.35), (0.08, -0.1, 0.62)); shot("pose_feed_close")
    if log: bpy.data.objects.remove(log)
sc.frame_set(mk[0].frame)
# joint map: parts coloured, pivot balls
J = sorted([o for o in OB if o.type == "MESH" and "joint_kind" in o], key=lambda o: o.name)
for i, o in enumerate(J):
    r, g, b = colorsys.hsv_to_rgb((i * 0.618) % 1, 0.55, 0.85); m = bpy.data.materials.new("jm" + o.name); m.use_nodes = True
    m.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (r, g, b, 1)
    o.data = o.data.copy(); o.data.materials.clear(); o.data.materials.append(m)
    for p in o.data.polygons: p.material_index = 0
pm = bpy.data.materials.new("piv"); pm.use_nodes = True; bs = pm.node_tree.nodes["Principled BSDF"]; bs.inputs["Base Color"].default_value = (1, 0.1, 0.05, 1)
bs.inputs["Emission Color"].default_value = (1, 0.1, 0.05, 1); bs.inputs["Emission Strength"].default_value = 3
for o in J:
    if o.get("joint_kind") in ("hinge", "swivel"):
        bpy.ops.mesh.primitive_uv_sphere_add(radius=0.009, segments=10, ring_count=6, location=o.matrix_world.translation); s = bpy.context.object; s.data.materials.append(pm); s.show_in_front = True
gp.hide_render = False
aim((0, -3, 0.48), (0, 0, 0.48), ortho=1.1); shot("jointmap_front")
aim((3, 0, 0.48), (0, 0, 0.48), ortho=1.1); shot("jointmap_side")
aim((1.45, -1.95, 0.95), (0, 0, 0.42)); shot("jointmap_34")
