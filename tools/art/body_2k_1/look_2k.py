# BODY-2K-1 look: build parts on the v03 body, render quick grey views (wire over smooth). args: outprefix [mode]
import bpy, bmesh, sys, os, math, importlib
from mathutils import Vector
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)) if "__file__" in dir() else "")
a = sys.argv[sys.argv.index("--") + 1:]; OUT = a[0]; HERE = a[1]
sys.path.insert(0, HERE); head_2k = importlib.import_module(os.environ.get('HEADMOD', 'head_2k'))
sc = bpy.context.scene
for o in sc.objects:
    if o.type == "MESH" and o.name in ("Body_Head",): o.hide_render = True
h = head_2k.build_head(sc.collection)
if os.environ.get("TORSO"):
    torso_2k = importlib.import_module("torso_2k"); tv = sc.objects["Body_Torso"]
    torso_2k.attach(h, tv); torso_2k.cut_v03_torso(tv)
h.visible_shadow = os.environ.get("SELFSHADOW") == "1"   # off: Eevee shadow-map acne draws false lines across low-poly smooth faces (they cross faces; Unity uses its own bias)
def sharpen(me, deg=42):
    bm = bmesh.new(); bm.from_mesh(me)
    for e in bm.edges:
        e.smooth = not (len(e.link_faces) == 2 and e.calc_face_angle(0) > math.radians(deg))
    for f in bm.faces: f.smooth = True
    bm.to_mesh(me); bm.free()
(None if os.environ.get('HEADMOD') else sharpen(h.data, 80))
tris = sum(len(p.vertices) - 2 for p in h.data.polygons); print("HEAD TRIS", tris, "(quads shown, counted as tris)")
grey = bpy.data.materials.new("grey"); grey.use_nodes = True; grey.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.6, 0.6, 0.6, 1)
ink = bpy.data.materials.new("ink"); ink.use_nodes = True; ink.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.02, 0.02, 0.03, 1)
for o in [o for o in sc.objects if o.type == "MESH"]:
    o.data.materials.clear(); o.data.materials.append(grey)
w = h.copy(); w.data = h.data.copy(); sc.collection.objects.link(w); w.data.materials.clear(); w.data.materials.append(ink)
m = w.modifiers.new("wf", "WIREFRAME"); m.use_replace = True; m.thickness = 0.0009
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x = sc.render.resolution_y = (940 if len(a) > 2 and a[2] == 'final' else 700)
sc.world = sc.world or bpy.data.worlds.new("w"); sc.world.use_nodes = True; sc.world.node_tree.nodes["Background"].inputs[0].default_value = (0.5, 0.52, 0.55, 1)
sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN")); sun.data.energy = 3; sun.data.angle = math.radians(4); sun.data.shadow_filter_radius = 3.0; sun.data.shadow_maximum_resolution = 0.0004; sc.collection.objects.link(sun)
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); cam.data.lens = 85; sc.collection.objects.link(cam); sc.camera = cam
T = Vector((0, -0.02, 1.67))
for tag, d, sz in (("front", (0, -1, 0.05), 0), ("q34", (0.75, -0.75, 0.1), 35), ("side", (1, 0, 0.03), 90), ("back", (-0.6, 0.8, 0.15), 215)):
    sun.rotation_euler = (math.radians(55), 0, math.radians(sz + 20))
    cam.location = T + Vector(d).normalized() * 0.85; cam.rotation_euler = (T - cam.location).to_track_quat("-Z", "Y").to_euler()
    for o in sc.objects:                                  # profile: hide the near arm, the camera sits inside it (clipped stub)
        if o.name.startswith(("Body_UpperArm", "Body_ForeArm", "Body_Hand")): o.hide_render = (tag == "side")
    sc.render.filepath = OUT + "_" + tag + ".png"; w.hide_render = False; bpy.ops.render.render(write_still=True)
    if len(a) > 2 and a[2] == "final":
        w.hide_render = True; sc.render.filepath = OUT + "_" + tag + "_smooth.png"; bpy.ops.render.render(write_still=True)
if os.environ.get("TORSO"):                              # neck-to-chest views
    T2 = Vector((0, -0.01, 1.45))
    for tag, d, sz in (("tq34", (0.75, -0.75, 0.15), 35), ("tside", (1, 0, 0.05), 90), ("tfront", (0, -1, 0.1), 0), ("tback", (-0.5, 0.8, 0.35), 215)):
        sun.rotation_euler = (math.radians(55), 0, math.radians(sz + 20))
        for o in sc.objects:
            if o.name.startswith(("Body_UpperArm", "Body_ForeArm", "Body_Hand")): o.hide_render = (tag == "tside")
        cam.location = T2 + Vector(d).normalized() * 1.9; cam.rotation_euler = (T2 - cam.location).to_track_quat("-Z", "Y").to_euler()
        sc.render.filepath = OUT + "_" + tag + ".png"; w.hide_render = False; bpy.ops.render.render(write_still=True)
        w.hide_render = True; sc.render.filepath = OUT + "_" + tag + "_smooth.png"; bpy.ops.render.render(write_still=True)
    cam.data.lens = 85
if len(a) > 2 and a[2] == "final":                       # game camera: third person, behind and above the shoulder
    sun.rotation_euler = (math.radians(55), 0, math.radians(200)); w.hide_render = True
    for o in sc.objects:
        if o.name.startswith(("Body_UpperArm", "Body_ForeArm", "Body_Hand")): o.hide_render = False
    G = Vector((0.0, 0.0, 1.50)); cam.data.lens = 55
    cam.location = Vector((0.50, 2.30, 1.98)); cam.rotation_euler = (G - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = OUT + "_game.png"; bpy.ops.render.render(write_still=True)
print("DONE")
