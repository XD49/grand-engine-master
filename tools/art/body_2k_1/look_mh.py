# BODY-2K-1 HAND-FROM-MH: render the MakeHuman hand (target), (a) decimated, (b) our loops on MH, and D2, open + grip.
# args: outdir tooldir.  env: ONLY=mh,a,b,d2  TARGET=300
import bpy, bmesh, sys, os, math, importlib
from mathutils import Vector
a_ = sys.argv[sys.argv.index("--") + 1:]; OUT, HERE = a_[0], a_[1]; os.makedirs(OUT, exist_ok=True)
sys.path.insert(0, HERE); import hand_mh, hand_2k_d
sc = bpy.context.scene; arm = [o for o in sc.objects if o.type == "ARMATURE"][0]
for n in ("Body_Hand_L", "Body_ForeArm_L"): sc.objects[n].hide_render = True
d2, fr = hand_2k_d.build_hand(sc.collection, arm, "Left", forearm=sc.objects["Body_ForeArm_L"])
if os.environ.get("FITBONES"):
    _c = bpy.data.collections.new("tmp"); _m, L0 = hand_mh.mh_full(_c, arm); hand_mh.fit_bones(arm, L0)
mh, L = hand_mh.mh_full(sc.collection, arm)
V = {"d2": d2, "mh": mh}
ONLY = os.environ.get("ONLY", "mh,d2").split(",")
if "a" in ONLY: V["a"] = hand_mh.reduce_tool(sc.collection, mh, int(os.environ.get("TARGET", "300")))
if "b" in ONLY: V["b"] = hand_mh.loops_on_mh(sc.collection, mh, L, fr, arm)
for k, o in V.items():
    bm = bmesh.new(); bm.from_mesh(o.data)
    print("VARIANT", k, "tris", hand_mh.tris(o), "open edges", sum(1 for e in bm.edges if len(e.link_faces) != 2)); bm.free()
    o.visible_shadow = False
grey = bpy.data.materials.new("grey"); grey.use_nodes = True; grey.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.6, 0.6, 0.6, 1)
ink = bpy.data.materials.new("ink"); ink.use_nodes = True; ink.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.02, 0.02, 0.03, 1)
dark = bpy.data.materials.new("bar"); dark.use_nodes = True; dark.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.2, 0.2, 0.22, 1)
for o in [o for o in sc.objects if o.type == "MESH"]: o.data.materials.clear(); o.data.materials.append(grey)
WF = {}
for k, o in V.items():
    if k == "mh": continue
    w = o.copy(); w.data = o.data.copy(); sc.collection.objects.link(w); w.data.materials.clear(); w.data.materials.append(ink)
    m = w.modifiers.new("wf", "WIREFRAME"); m.use_replace = True; m.thickness = 0.0006; w.modifiers.move(len(w.modifiers) - 1, 0); WF[k] = w
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x = sc.render.resolution_y = 900
sc.world = sc.world or bpy.data.worlds.new("w"); sc.world.use_nodes = True; sc.world.node_tree.nodes["Background"].inputs[0].default_value = (0.5, 0.52, 0.55, 1)
sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN")); sun.data.energy = 3; sc.collection.objects.link(sun)
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); cam.data.lens = 85; sc.collection.objects.link(cam); sc.camera = cam
for o in sc.objects:
    if o.type == "MESH" and o not in V.values() and o not in WF.values(): o.hide_render = True   # hand alone on grey
def shot(tag, d, dist, tgt, light):
    sun.rotation_euler = (-Vector(light)).to_track_quat("-Z", "Y").to_euler()
    cam.location = tgt + Vector(d).normalized() * dist; cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
    for k in V:
        for kk, o in V.items(): o.hide_render = kk != k
        for kk, w in WF.items(): w.hide_render = kk != k
        sc.render.filepath = os.path.join(OUT, "%s_%s.png" % (k, tag)); bpy.ops.render.render(write_still=True)
u, v, bk, K = fr["u"], fr["v"], fr["back"], fr["knuckle"]
C = K - u * 0.02
pv = lambda *ws: tuple(sum((x * y for x, y in zip(ws, (u, v, bk))), Vector()))
if not os.environ.get("GRIPONLY"): shot("open_back", pv(0.1, 0.35, 1.0), 0.5, C, pv(0.3, 0.4, 1.0))
if not os.environ.get("GRIPONLY"): shot("open_palm", pv(0.1, 0.35, -1.0), 0.5, C, pv(0.3, 0.4, -1.0))
if not os.environ.get("GRIPONLY"): shot("open_side", pv(0.05, 1.0, 0.15), 0.5, C, pv(0.2, 1.0, 0.5))
hand_mh.grip(arm, "Left", tuple(float(x) for x in os.environ.get("CURL", "0,70,80,40").split(",")), tuple(float(x) for x in os.environ.get("THUMB", "60,25,25").split(",")))
bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.016, depth=0.16)
bar = bpy.context.active_object; bar.data.materials.append(dark)
bar.rotation_euler = v.to_track_quat("Z", "Y").to_euler()
bar.location = K + u * float(os.environ.get("BARU", "-0.012")) - bk * float(os.environ.get("BARB", "0.027")) - v * 0.075   # bar ends at the index edge so the side view sees the wrap
shot("grip_side", pv(0.35, 1.0, -0.2), 0.45, K - bk * 0.02, pv(0.2, 1.0, 0.5))
shot("grip_q", pv(0.6, 0.5, -0.6), 0.45, K - bk * 0.02, pv(0.6, 0.5, -0.4))
print("DONE")
