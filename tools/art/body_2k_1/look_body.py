# BODY-2K-1 BODY-FROM-MH look: v03 as it is, (a) fitted MakeHuman body decimated + cleaned, (b) v03's own loops snapped
# onto the fitted MakeHuman body; each with the approved route C head. Static T-pose, nothing bound.
# args: outdir tooldir.  env: ONLY=v03,a,b  BUDGET=2200  WIRE=1
import bpy, bmesh, sys, os, math, importlib
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
a_ = sys.argv[sys.argv.index("--") + 1:]; OUT, HERE = a_[0], a_[1]; os.makedirs(OUT, exist_ok=True)
sys.path.insert(0, HERE); import body_mh, head_2k_c, hand_mh, hand_2k_d
sc = bpy.context.scene; arm = [o for o in sc.objects if o.type == "ARMATURE"][0]
ONLY = os.environ.get("ONLY", "v03,a,b").split(","); BUDGET = int(os.environ.get("BUDGET", "2200"))
v03 = [o for o in sc.objects if o.type == "MESH" and o.name.startswith("Body_")]
FIG = {"v03": list(v03)}
hc = bpy.data.collections.new("work"); sc.collection.children.link(hc)
mh = body_mh.fit_body(hc, arm); mh.hide_render = True
print("MH fitted tris", body_mh.tris(mh))
def head():
    h = head_2k_c.build_head(sc.collection); h.visible_shadow = False; return h
def mirror_copy(ob, name):
    c = ob.copy(); c.data = ob.data.copy(); c.name = name; sc.collection.objects.link(c)
    c.data.transform(Matrix.Scale(-1, 4, (1, 0, 0))); c.data.flip_normals(); c.modifiers.clear(); return c
if "a" in ONLY:
    h = head(); body = mh.copy(); body.data = mh.data.copy(); hc.objects.link(body)
    body_mh.cut_above(body, 1.528)
    A = body_mh.decimate(sc.collection, body, BUDGET - body_mh.tris(h) - 8, "A_body")
    FIG["a"] = [h, A]; print("VARIANT a tris", body_mh.tris(h) + body_mh.tris(A), "(head", body_mh.tris(h), ")")
if "b" in ONLY:
    h = head()
    parts = [o for o in v03 if o.name not in ("Body_Head", "Body_Hand_L", "Body_Hand_R")]
    bm0 = bmesh.new(); bm0.from_mesh(mh.data); bvh = BVHTree.FromBMesh(bm0); bm0.free()
    snapped = []
    for o in parts:
        c = o.copy(); c.data = o.data.copy(); c.name = "B_" + o.name; sc.collection.objects.link(c); c.modifiers.clear()
        for v in c.data.vertices:
            p = o.matrix_world @ v.co; hit = bvh.find_nearest(p)
            if hit[0] is not None and (hit[0] - p).length < 0.06: v.co = o.matrix_world.inverted() @ hit[0]
        for pl in c.data.polygons: pl.use_smooth = False
        snapped.append(c)
    # hands: (b) hand from HAND-FROM-MH, left built on the MakeHuman hand, right mirrored
    d2, fr = hand_2k_d.build_hand(hc, arm, "Left", forearm=sc.objects["Body_ForeArm_L"])
    mhh, L = hand_mh.mh_full(hc, arm); mhh.hide_render = True
    hb = hand_mh.loops_on_mh(sc.collection, mhh, L, fr, arm); hb.modifiers.clear()
    for pl in hb.data.polygons: pl.use_smooth = False
    hr = mirror_copy(hb, "B_hand_R")
    for o in hc.objects: o.hide_render = True
    FIG["b"] = [h] + snapped + [hb, hr]
    print("VARIANT b tris", sum(body_mh.tris(o) for o in FIG["b"]), "(head", body_mh.tris(h), "hands", body_mh.tris(hb) * 2, ")")
print("VARIANT v03 tris", sum(body_mh.tris(o) for o in v03))
grey = bpy.data.materials.new("grey"); grey.use_nodes = True; grey.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.6, 0.6, 0.6, 1)
ink = bpy.data.materials.new("ink"); ink.use_nodes = True; ink.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.02, 0.02, 0.03, 1)
WF = {}
for k, obs in FIG.items():
    WF[k] = []
    for o in obs:
        o.data.materials.clear(); o.data.materials.append(grey)
        if os.environ.get("WIRE"):
            w = o.copy(); w.data = o.data.copy(); sc.collection.objects.link(w); w.data.materials.clear(); w.data.materials.append(ink)
            m = w.modifiers.new("wf", "WIREFRAME"); m.use_replace = True; m.thickness = 0.0012; w.modifiers.move(len(w.modifiers) - 1, 0); WF[k].append(w)
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x, sc.render.resolution_y = 700, 1000
sc.world = sc.world or bpy.data.worlds.new("w"); sc.world.use_nodes = True; sc.world.node_tree.nodes["Background"].inputs[0].default_value = (0.5, 0.52, 0.55, 1)
sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN")); sun.data.energy = 3; sun.data.angle = math.radians(4); sc.collection.objects.link(sun)
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
allobs = [o for obs in FIG.values() for o in obs] + [w for ws in WF.values() for w in ws]
for o in sc.objects:
    if o.type == "MESH" and o not in allobs: o.hide_render = True
def render(tag, loc, tgt, lens, sunz):
    cam.data.lens = lens; cam.location = loc; cam.rotation_euler = (tgt - loc).to_track_quat("-Z", "Y").to_euler()
    sun.rotation_euler = (math.radians(55), 0, math.radians(sunz))
    for k in FIG:
        for kk, obs in FIG.items():
            for o in obs: o.hide_render = kk != k
        for kk, ws in WF.items():
            for w in ws: w.hide_render = kk != k
        sc.render.filepath = os.path.join(OUT, "%s_%s.png" % (k, tag)); bpy.ops.render.render(write_still=True)
T = Vector((0, 0, 0.93))
render("q34", T + Vector((0.75, -0.75, 0.12)).normalized() * 6.2, T, 85, 55)
G = Vector((0.0, 0.0, 1.50))
sc.render.resolution_x, sc.render.resolution_y = 1000, 1000
render("game", Vector((0.50, 2.30, 1.98)), G, 55, 200)
print("DONE")
