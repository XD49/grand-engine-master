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
    ZC = float(os.environ.get("ZCUT", "1.50")); body_mh.cut_above(body, ZC, dom=body_mh.fit_body.dom, toe_w=body_mh.fit_body.toe_w)
    body_mh.toes_to_boot(body, [sc.objects["Body_Foot_L"], sc.objects["Body_Foot_R"]], body_mh.cut_above.toe_w)
    A = body_mh.decimate(sc.collection, body, BUDGET - body_mh.tris(h) - 70, "A_body")
    h, nb = body_mh.weld_neck(h, A, ZC); print("neck bridge faces", nb, "bounds", [tuple(round(c, 2) for c in Vector(b)) for b in (h.bound_box[0], h.bound_box[6])], h.matrix_world.translation, h.scale)
    if os.environ.get("HARD"):                                           # smooth shading, hard edge where two planes meet > HARD deg (face: smooth)
        bm = bmesh.new(); bm.from_mesh(h.data); ang = math.radians(float(os.environ["HARD"]))
        for e in bm.edges: e.smooth = not (len(e.link_faces) == 2 and e.calc_face_angle(0) > ang and min(v.co.z for v in e.verts) < 1.50)
        for f in bm.faces: f.smooth = True
        bm.to_mesh(h.data); bm.free()
    FIG["a"] = [h]; print("VARIANT a tris", body_mh.tris(h), "(head+body one mesh)")
if "b" in ONLY:
    import torso_2k
    h = head(); tv0 = sc.objects["Body_Torso"]
    tv = tv0.copy(); tv.data = tv0.data.copy(); tv.name = "B_torso_v03"; sc.collection.objects.link(tv)
    torso_2k.attach(h, tv); torso_2k.cut_v03_torso(tv)                  # our neck -> chest rings (pass E loops), v03 below
    parts = [tv] + [o for o in v03 if o.name not in ("Body_Head", "Body_Hand_L", "Body_Hand_R", "Body_Torso")]
    bm0 = bmesh.new(); bm0.from_mesh(mh.data); bvh = BVHTree.FromBMesh(bm0); bm0.free()
    def snap(ob, zmax=9.0, reach=0.06):
        n = 0
        for v in ob.data.vertices:
            p = ob.matrix_world @ v.co
            if p.z > zmax: continue
            hit = bvh.find_nearest(p)
            if hit[0] is not None and (hit[0] - p).length < reach: v.co = ob.matrix_world.inverted() @ hit[0]; n += 1
        ob.data.update(); return n
    print("head-torso verts snapped", snap(h, zmax=1.50))                # our rings below the neck base onto MakeHuman
    snapped = []
    for o in parts:
        c = o if o is tv else o.copy()
        if c is not o: c.data = o.data.copy(); c.name = "B_" + o.name; sc.collection.objects.link(c)
        c.modifiers.clear(); snap(c)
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
            m = w.modifiers.new("wf", "WIREFRAME"); m.use_replace = True; m.thickness = 0.0012; m.use_even_offset = False; w.modifiers.move(len(w.modifiers) - 1, 0); WF[k].append(w)
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x, sc.render.resolution_y = 700, 1000
sc.world = sc.world or bpy.data.worlds.new("w"); sc.world.use_nodes = True; sc.world.node_tree.nodes["Background"].inputs[0].default_value = (0.5, 0.52, 0.55, 1)
sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN")); sun.data.energy = 3; sun.data.angle = math.radians(4); sc.collection.objects.link(sun)
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
allobs = [o for obs in FIG.values() for o in obs] + [w for ws in WF.values() for w in ws]
for o in sc.objects:
    if o.type == "MESH" and o not in allobs: o.hide_render = True
def render(tag, loc, tgt, lens, sunz):
    if os.environ.get("DBGB"):
        for o in sc.objects:
            if o.type == "MESH" and not o.hide_render and o.data.vertices: ev = o.evaluated_get(bpy.context.evaluated_depsgraph_get()); print("VIS", o.name, [m.type for m in o.modifiers], round(max(max(abs(c) for c in (o.matrix_world @ v.co)) for v in ev.data.vertices), 2))
    cam.data.lens = lens; cam.location = loc; cam.rotation_euler = (tgt - loc).to_track_quat("-Z", "Y").to_euler()
    sun.rotation_euler = (math.radians(55), 0, math.radians(sunz))
    for k in FIG:
        for kk, obs in FIG.items():
            for o in obs: o.hide_render = kk != k
        for kk, ws in WF.items():
            for w in ws: w.hide_render = kk != k
        sc.render.filepath = os.path.join(OUT, "%s_%s.png" % (k, tag)); bpy.ops.render.render(write_still=True)
if os.environ.get("CLOSE"):
    for tag, c, d in (("neck", (0, -0.02, 1.45), (0.75, -0.75, 0.12)), ("foot", (0.15, -0.05, 0.1), (0.75, -0.75, 0.3)), ("hip", (0, -0.02, 0.95), (0.75, -0.75, 0.1))):
        sc.render.resolution_x = sc.render.resolution_y = 800; c = Vector(c); render(tag, c + Vector(d).normalized() * 1.6, c, 85, 55)
    raise SystemExit
T = Vector((0, 0, 0.93))
render("q34", T + Vector((0.75, -0.75, 0.12)).normalized() * 6.2, T, 85, 55)
G = Vector((0.0, 0.0, 1.50))
sc.render.resolution_x, sc.render.resolution_y = 1000, 1000
render("game", Vector((0.50, 2.30, 1.98)), G, 55, 200)
print("DONE")
