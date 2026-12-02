"""Animation reference workflow v01, step 1: clean start stills of the Knocker rig v02 for Wan 2.2 image-to-video.
Opens prod-v01/PH_KnockerA_rig_v02.blend (never saved). Rest pose (frame 0 of idle), flat grey background, no floor, no Master.
Cameras (ortho, locked): 'side' looks from the creature's right (hammer side, from -X), 'threeq' from front-right. Headroom for the wind-up.
Run: blender.exe -b prod-v01/PH_KnockerA_rig_v02.blend --python prod-v01/animref/knocker_animref_stills_v01.py
Writes (refuses to overwrite): animref/start_side_v01.png, animref/start_threeq_v01.png (960 x 960), animref/cams_v01.json
"""
import bpy, os, sys, json, math
from mathutils import Vector
HERE = os.path.dirname(os.path.abspath(__file__))
OUTS = {k: os.path.join(HERE, "start_%s_v01.png" % k) for k in ("side", "threeq")}
CJ = os.path.join(HERE, "cams_v01.json")
if any(os.path.exists(p) for p in list(OUTS.values()) + [CJ]): sys.exit("exists: never overwrite, bump the version")
sc = bpy.context.scene
for o in sc.objects:
    if o.type == "MESH" and o.name != "KnockerA_mesh": o.hide_render = True
    if o.type == "LIGHT": o.hide_render = True
arm = bpy.data.objects["KnockerA"]
if arm.animation_data is None: arm.animation_data_create()
arm.rotation_mode = "XYZ"; arm.rotation_euler = (0, 0, 0)
act = bpy.data.actions["idle"]; arm.animation_data.action = act; arm.animation_data.action_slot = act.slots[0]; sc.frame_set(0)
w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes.get("Background"); bg.inputs["Color"].default_value = (0.32, 0.32, 0.32, 1); bg.inputs["Strength"].default_value = 1.0
sun = bpy.data.lights.new("RefSun", "SUN"); sun.energy = 3.0; so = bpy.data.objects.new("RefSun", sun); sc.collection.objects.link(so)
so.rotation_euler = (math.radians(50), 0, math.radians(-120))
sc.view_settings.view_transform = "Standard"
CAMS = {"side": dict(loc=(-14.0, -0.6, 3.4), scale=8.6), "threeq": dict(loc=(-9.0, -11.0, 3.4), scale=8.6)}
info = {}
for k, c in CAMS.items():
    cd = bpy.data.cameras.new("Ref_" + k); cd.type = "ORTHO"; cd.ortho_scale = c["scale"]
    co = bpy.data.objects.new("Ref_" + k, cd); sc.collection.objects.link(co); co.location = c["loc"]
    tgt = Vector((0, -0.6, 3.4)); co.rotation_euler = (tgt - co.location).to_track_quat("-Z", "Y").to_euler()
    sc.camera = co; sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32
    sc.render.resolution_x = sc.render.resolution_y = 960; sc.render.resolution_percentage = 100
    sc.render.filepath = OUTS[k]; bpy.ops.render.render(write_still=True); print("WROTE", OUTS[k])
    info[k] = dict(location=list(c["loc"]), target=list(tgt), ortho_scale=c["scale"])
json.dump(info, open(CJ, "w"), indent=1)
