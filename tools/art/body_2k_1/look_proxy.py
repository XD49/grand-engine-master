# BODY-2K-1 proxy test look: v03 | proxy741 as is | proxy741 fitted to v03 joints + route C head | male1591 as is.
# args: outdir tooldir.  env: WIRE=1  CLOSE=1 (hands + faces of the as-is proxies)
import bpy, bmesh, sys, os, math
from mathutils import Vector, Matrix
a_ = sys.argv[sys.argv.index("--") + 1:]; OUT, HERE = a_[0], a_[1]; os.makedirs(OUT, exist_ok=True)
sys.path.insert(0, HERE); import body_mh, head_2k_c, mh_base, proxy_mh
sc = bpy.context.scene; arm = [o for o in sc.objects if o.type == "ARMATURE"][0]
v03 = [o for o in sc.objects if o.type == "MESH" and o.name.startswith("Body_")]
FIG = {"v03": list(v03)}
hc = bpy.data.collections.new("work"); sc.collection.children.link(hc)
old = mh_base.TARGETS; mh_base.TARGETS = body_mh.BODY_TARGETS
raw = mh_base.load(hc, "MH_raw"); mh_base.TARGETS = old; raw.hide_render = True
p1 = proxy_mh.build(sc.collection, "proxy741", raw, mh_base.load.vs, mh_base.load.remap); proxy_mh.to_height(p1); p1.name = "P741_asis"
p2 = proxy_mh.build(sc.collection, "male1591", raw, mh_base.load.vs, mh_base.load.remap); proxy_mh.to_height(p2); p2.name = "M1591_asis"
mh = body_mh.fit_body(hc, arm); mh.hide_render = True
pf = proxy_mh.build(sc.collection, "proxy741", mh, mh_base.load.vs, mh_base.load.remap); pf.name = "P741_fit"
ZC = 1.50; proxy_mh.cut_head(pf, ZC, refs=proxy_mh.build.refs, dom=body_mh.fit_body.dom)
h = head_2k_c.build_head(sc.collection); h.visible_shadow = False
h, nb = body_mh.weld_neck(h, pf, ZC); h.name = "P741_fit_headC"
FIG["p741"] = [p1]; FIG["fit"] = [h]; FIG["m1591"] = [p2]
for k, obs in FIG.items(): print("VARIANT", k, "tris", sum(body_mh.tris(o) for o in obs))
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
    sc.render.resolution_x = sc.render.resolution_y = 800
    c = Vector((0, -0.03, 1.60)); render("face", c + Vector((0.6, -1, 0.05)).normalized() * 0.9, c, 85, 55)
    for k, obs in FIG.items():                                           # hand: aimed at each figure's own left hand
        o = obs[0]; tip = max((o.matrix_world @ v.co for v in o.data.vertices), key=lambda p: p.x)
        c = tip - (tip - Vector((0.2, 0, 1.4))).normalized() * 0.07
        cam.data.lens = 85; cam.location = c + Vector((0.3, -0.7, 0.6)).normalized() * 0.55; cam.rotation_euler = (c - cam.location).to_track_quat("-Z", "Y").to_euler()
        for kk, oo in FIG.items():
            for x in oo: x.hide_render = kk != k
        for kk, ws in WF.items():
            for w in ws: w.hide_render = kk != k
        sc.render.filepath = os.path.join(OUT, "%s_hand.png" % k); bpy.ops.render.render(write_still=True)
    raise SystemExit
T = Vector((0, 0, 0.93))
render("q34", T + Vector((0.75, -0.75, 0.12)).normalized() * 6.2, T, 85, 55)
G = Vector((0.0, 0.0, 1.50))
sc.render.resolution_x, sc.render.resolution_y = 1000, 1000
render("game", Vector((0.50, 2.30, 1.98)), G, 55, 200)
print("DONE")
