# BODY-2K-1: quick look at the left hand, open and gripping. args: outprefix tooldir [curl a,b,c] [thumb a,b,c]
import bpy, bmesh, sys, os, math, importlib
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]; OUT, HERE = a[0], a[1]
sys.path.insert(0, HERE); hand_2k = importlib.import_module(os.environ.get('HANDMOD', 'hand_2k'))
curl = tuple(float(x) for x in a[2].split(",")) if len(a) > 2 else tuple(hand_2k.grip.__defaults__[1])
thumb = tuple(float(x) for x in a[3].split(",")) if len(a) > 3 else tuple(hand_2k.grip.__defaults__[2])
sc = bpy.context.scene; arm = [o for o in sc.objects if o.type == "ARMATURE"][0]
for o in sc.objects:
    if o.type == "MESH" and o.name in ("Body_Hand_L",): o.hide_render = True
if "forearm" in hand_2k.build_hand.__code__.co_varnames:
    fa = sc.objects["Body_ForeArm_L"]; fa.hide_render = True
    h, fr = hand_2k.build_hand(sc.collection, arm, "Left", forearm=fa); h.visible_shadow = bool(os.environ.get("SELFSHADOW"))   # Eevee shadow acne on low poly, as for the head
else:
    h, fr = hand_2k.build_hand(sc.collection, arm, "Left")
import bmesh as _bm; _b = _bm.new(); _b.from_mesh(h.data)
print("CLOSED", all(len(e.link_faces) == 2 for e in _b.edges), "nonmanifold", sum(1 for e in _b.edges if len(e.link_faces) != 2), "verts", len(_b.verts))
for e in _b.edges:
    if len(e.link_faces) != 2: print("  NM", len(e.link_faces), [tuple(round(c, 3) for c in v.co) for v in e.verts])
_b.free()
print("HAND TRIS", sum(len(p.vertices) - 2 for p in h.data.polygons))
bm = bmesh.new(); bm.from_mesh(h.data)
SH = float(os.environ.get('SHARPDEG', '42'))
for e in bm.edges: e.smooth = not (len(e.link_faces) == 2 and e.calc_face_angle(0) > math.radians(SH))
for f in bm.faces: f.smooth = True
bm.to_mesh(h.data); bm.free()
grey = bpy.data.materials.new("grey"); grey.use_nodes = True; grey.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.6, 0.6, 0.6, 1)
ink = bpy.data.materials.new("ink"); ink.use_nodes = True; ink.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.02, 0.02, 0.03, 1)
dark = bpy.data.materials.new("bar"); dark.use_nodes = True; dark.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.2, 0.2, 0.22, 1)
for o in [o for o in sc.objects if o.type == "MESH"]: o.data.materials.clear(); o.data.materials.append(grey)
w = h.copy(); w.data = h.data.copy(); sc.collection.objects.link(w); w.data.materials.clear(); w.data.materials.append(ink)
m = w.modifiers.new("wf", "WIREFRAME"); m.use_replace = True; m.thickness = 0.0006; w.modifiers.move(1, 0)
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x, sc.render.resolution_y = (940, 940) if os.environ.get('FINAL') else (900, 700)
sc.world = sc.world or bpy.data.worlds.new("w"); sc.world.use_nodes = True; sc.world.node_tree.nodes["Background"].inputs[0].default_value = (0.5, 0.52, 0.55, 1)
sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN")); sun.data.energy = 3; sun.rotation_euler = (math.radians(40), 0, math.radians(30)); sc.collection.objects.link(sun)
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); cam.data.lens = 85; sc.collection.objects.link(cam); sc.camera = cam
C = fr["knuckle"] + fr["u"] * 0.0
def shot(tag, d, dist=0.58, tgt=None):
    t = tgt or C
    cam.location = t + Vector(d).normalized() * dist; cam.rotation_euler = (t - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = OUT + "_" + tag + ".png"; w.hide_render = False; bpy.ops.render.render(write_still=True)
    if os.environ.get("FINAL"):
        w.hide_render = True; sc.render.filepath = OUT + "_" + tag + "_smooth.png"; bpy.ops.render.render(write_still=True)
shot("open_back", (0.15, -0.35, 0.9))
sun.rotation_euler = (math.radians(150), 0, math.radians(30)); shot("open_palm", (0.2, -0.5, -0.8))   # light from below for the palm
sun.rotation_euler = (math.radians(40), 0, math.radians(30))
if os.environ.get("ROOTS"):                               # close-up of the finger roots + webbing, wire on, from the fingertips
    rd = fr["u"] * 0.8 + fr["back"] * 0.55 - fr["v"] * 0.15
    sun.rotation_euler = (-rd).to_track_quat("-Z", "Y").to_euler(); shot("roots", tuple(rd), 0.32, fr["knuckle"] + fr["u"] * 0.012)
    rd = fr["u"] * 0.8 - fr["back"] * 0.55 - fr["v"] * 0.15
    sun.rotation_euler = (-rd).to_track_quat("-Z", "Y").to_euler(); shot("roots_palm", tuple(rd), 0.32, fr["knuckle"] + fr["u"] * 0.012)
    sun.rotation_euler = (math.radians(40), 0, math.radians(30))
hand_2k.grip(arm, "Left", curl, thumb)
# rifle-sized bar (32 mm) across the palm, under the curled fingers
bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=0.016, depth=0.16)
bar = bpy.context.active_object; bar.data.materials.append(dark)
bar.rotation_euler = fr["v"].to_track_quat("Z", "Y").to_euler()
bar.location = fr["knuckle"] + fr["u"] * float(os.environ.get("BARU", "0.020")) - fr["back"] * float(os.environ.get("BARB", "0.024"))   # BARPALM=1: this fixed spot, pressed into the palm   # under the first finger segment
if "rings" in fr and not os.environ.get("BARPALM"):     # bar centre = centre of the circle the curled middle finger wraps
    dg = bpy.context.evaluated_depsgraph_get(); ev = h.evaluated_get(dg); em = ev.to_mesh()
    cs = [h.matrix_world @ (sum((em.vertices[i].co for i in r), Vector()) / len(r)) for r in fr["rings"]["middle"]]
    ev.to_mesh_clear()
    pl = lambda p: Vector(((p - fr["knuckle"]).dot(fr["u"]), (p - fr["knuckle"]).dot(fr["back"])))
    P2 = [pl(c) for c in cs]
    (ax_, ay_), (bx_, by_), (cx_, cy_) = P2[1], P2[2], P2[3]          # circle through pip, dip and tip ring centres
    dd = 2 * (ax_ * (by_ - cy_) + bx_ * (cy_ - ay_) + cx_ * (ay_ - by_))
    ux_ = ((ax_**2 + ay_**2) * (by_ - cy_) + (bx_**2 + by_**2) * (cy_ - ay_) + (cx_**2 + cy_**2) * (ay_ - by_)) / dd
    uy_ = ((ax_**2 + ay_**2) * (cx_ - bx_) + (bx_**2 + by_**2) * (ax_ - cx_) + (cx_**2 + cy_**2) * (bx_ - ax_)) / dd
    c = Vector((ux_, uy_)); best = ((c - P2[1]).length, c)
    c2 = best[1]
    if not (0.008 < best[0] < 0.03):                     # loose curl: put the bar where it best touches the finger (bar r 16 mm + finger 8 mm)
        cand = [Vector((x * 0.001, -y * 0.001)) for x in range(-10, 40) for y in range(10, 70)]
        c2 = min(cand, key=lambda q: sum(((q - p).length - 0.024) ** 2 for p in P2[1:]) + 4 * max(0, 0.024 - (q - P2[0]).length) ** 2)
        print("BAR fitted to the finger at r 24 mm")
    bar.location = fr["knuckle"] + fr["u"] * c2.x + fr["back"] * c2.y
    print("BAR centre (u, back)", tuple(round(x, 4) for x in c2), "curl radius (ring centres)", round(best[0], 4), "rings", [tuple(round(x, 3) for x in p) for p in P2])
shot("grip_side", (0.05, -1.0, 0.1), 0.55, fr["knuckle"] - fr["back"] * 0.02)
sun.rotation_euler = (-Vector((0.85, -0.45, 0.35))).to_track_quat("-Z", "Y").to_euler()   # light the finger side
shot("grip_q", (0.85, -0.45, -0.15), 0.55, fr["knuckle"] - fr["back"] * 0.02)
print("DONE")
