# PS2-STUDY-1 option B: today's v03 body with a proper head only (Rocketbox head, MIT, reduced to ~HEADTRIS).
# run: blender -b ps2_study_1b.blend --python ps2_headonly.py -- <outdir> [headtris=800] [save.blend]
import bpy, bmesh, sys, math, os
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]; OUT = a[0]; HT = int(a[1]) if len(a) > 1 else 800; SAVE = a[2] if len(a) > 2 else None
sc = bpy.context.scene
def tris(me): return sum(len(p.vertices) - 2 for p in me.polygons)
m870, rb = bpy.data.objects["M870"], bpy.data.objects["RB_full"]
# v03 head faces = above the neck cut; keep the rest of the body
CUT = 1.512
bm = bmesh.new(); bm.from_mesh(m870.data)
hv = [v.co.copy() for v in bm.verts if v.co.z > CUT + 0.005]
neck = [v.co.copy() for v in bm.verts if abs(v.co.z - CUT) < 0.01]
nc = sum(neck, Vector()) / len(neck)
bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.calc_center_median().z > CUT + 0.002], context="FACES")
body = bpy.data.meshes.new("body_nohead"); bm.to_mesh(body); bm.free()
# Rocketbox head: faces above its own neck cut and inside the neck radius (drops the hood collar)
bm = bmesh.new(); bm.from_mesh(rb.data)
hz = max(v.co.z for v in bm.verts)
keep = lambda c: c.z > 1.50 and (c.z > 1.62 or (abs(c.x) < 0.075 and -0.11 < c.y + 0.03 < 0.08))
bmesh.ops.delete(bm, geom=[f for f in bm.faces if not keep(f.calc_center_median())], context="FACES")
loose = [v for v in bm.verts if not v.link_faces]; bmesh.ops.delete(bm, geom=loose, context="VERTS")
rn = [v.co.copy() for v in bm.verts if v.co.z < 1.53]; rc = sum(rn, Vector()) / max(1, len(rn))
bmesh.ops.translate(bm, vec=(nc.x - rc.x, nc.y - rc.y, CUT - 1.50), verts=bm.verts)
hm = bpy.data.meshes.new("rbhead"); bm.to_mesh(hm); bm.free()
ho = bpy.data.objects.new("RBHEAD", hm); sc.collection.objects.link(ho)
print("rb head raw tris", tris(hm))
r = HT / tris(hm)
for it in range(6):
    ho.modifiers.clear(); d = ho.modifiers.new("d", "DECIMATE"); d.ratio = min(1, r); d.use_symmetry = True; d.symmetry_axis = "X"; d.use_collapse_triangulate = True
    t = tris(ho.evaluated_get(bpy.context.evaluated_depsgraph_get()).data)
    if abs(t - HT) / HT < 0.03: break
    r *= HT / t
hd = bpy.data.meshes.new_from_object(ho.evaluated_get(bpy.context.evaluated_depsgraph_get()))
bm = bmesh.new(); bm.from_mesh(body); bm.from_mesh(hd); me = bpy.data.meshes.new("MHEAD"); bm.to_mesh(me); bm.free()
mh = bpy.data.objects.new("MHEAD", me); sc.collection.objects.link(mh)
for p in me.polygons: p.use_smooth = True
print("HEAD tris", tris(hd), "TOTAL", tris(me))
bpy.data.objects.remove(ho)
with open(os.path.join(OUT, "count_head.txt"), "w") as f: f.write("%d %d" % (tris(me), tris(hd)))
# render like ps2_study.py
grey, ink = bpy.data.materials["grey"], bpy.data.materials["ink"]
me.materials.clear(); me.materials.append(grey)
w = mh.copy(); w.data = me.copy(); w.name = "WHEAD"; sc.collection.objects.link(w); w.data.materials.clear(); w.data.materials.append(ink)
wf = w.modifiers.new("wf", "WIREFRAME"); wf.use_replace = True; wf.use_even_offset = False
for o in sc.objects:
    if o.type == "MESH": o.hide_render = True
sun, cam = bpy.data.objects["sun"], bpy.data.objects["cam"]; sc.camera = cam
def shot(wire, loc, tgt, lens, res, thick, tag):
    mh.hide_render = False; w.hide_render = not wire; wf.thickness = thick
    sun.rotation_euler = (math.radians(50), 0, math.radians(215 if tag.startswith("back") else 35))
    cam.data.lens = lens; cam.location = Vector(loc); cam.rotation_euler = (Vector(tgt) - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.resolution_x, sc.render.resolution_y = res
    sc.render.filepath = os.path.join(OUT, "head_%s.png" % tag); bpy.ops.render.render(write_still=True)
shot(True, (0.62, -0.95, 1.66), (0.12, 0, 1.55), 55, (900, 900), 0.0016, "close_wire")
shot(False, (0.62, -0.95, 1.66), (0.12, 0, 1.55), 55, (900, 900), 0.0016, "close_smooth")
hv = [v.co for v in me.vertices]; mx = max(v.x for v in hv); hand = [v for v in hv if v.x > mx - 0.19]; c = sum(hand, Vector()) / len(hand)
shot(True, (c.x + 0.04, c.y - 0.30, c.z + 0.30), tuple(c), 50, (900, 600), 0.0010, "hand_wire")
shot(True, (0.55, 3.6, 2.05), (0.1, 0, 1.15), 40, (640, 1000), 0.0035, "back_wire")
shot(False, (0.55, 3.6, 2.05), (0.1, 0, 1.15), 40, (640, 1000), 0.0035, "back_smooth")
if SAVE: bpy.ops.wm.save_as_mainfile(filepath=SAVE, copy=True)
print("DONE")
