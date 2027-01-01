# PS2-STUDY-1: what more triangles buy. v03 (870 tris) beside the Microsoft Rocketbox Male_Adult_04 (MIT) mesh
# decimated to ~3,500 and ~1,800 whole-body tris. Same T-pose, height (1.8 m), cameras. Grey, Eevee.
# run: blender -b Mannequin_v03_zoned.blend --python ps2_study.py -- <rocketbox.fbx> <outdir> [save.blend]
import bpy, bmesh, sys, math, os
from mathutils import Vector, Matrix
a = sys.argv[sys.argv.index("--") + 1:]
FBX, OUT = a[0], a[1]; SAVE = a[2] if len(a) > 2 else None
os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; dg = bpy.context.evaluated_depsgraph_get()

def tris(me): return sum(len(p.vertices) - 2 for p in me.polygons)
def bake(objs, name):            # evaluated meshes -> one world-space mesh object
    bm = bmesh.new()
    for o in objs:
        e = o.evaluated_get(dg); m = e.to_mesh(); m.transform(o.matrix_world); bm.from_mesh(m); e.to_mesh_clear()
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob); return ob

# 1. v03 as it is (rest T-pose)
body = [o for o in sc.objects if o.type == "MESH" and o.name.startswith("Body_")]
m870 = bake(body, "M870")
for o in list(sc.objects):
    if o is not m870: o.hide_render = True; o.hide_viewport = True

# 2. Rocketbox: arms to a level T like v03, then bake
bpy.ops.import_scene.fbx(filepath=FBX)
rb_arm = [o for o in bpy.context.selected_objects if o.type == "ARMATURE"][0]
rb_mesh = [o for o in bpy.context.selected_objects if o.type == "MESH"][0]
inv = rb_arm.matrix_world.inverted().to_3x3()
def level(b_from, b_to):
    pb, pt = rb_arm.pose.bones[b_from], rb_arm.pose.bones[b_to]
    bpy.context.view_layer.update()
    h = pb.head.copy(); cur = (pt.head - pb.head).normalized()
    wx = (rb_arm.matrix_world @ pb.head).x
    want = (inv @ Vector((1 if wx > 0 else -1, 0, 0))).normalized()
    R = cur.rotation_difference(want).to_matrix().to_4x4()
    pb.matrix = Matrix.Translation(h) @ R @ Matrix.Translation(-h) @ pb.matrix
    bpy.context.view_layer.update()
for s in "LR":
    level("Bip01 %s UpperArm" % s, "Bip01 %s Hand" % s)
    level("Bip01 %s Forearm" % s, "Bip01 %s Hand" % s)
dg = bpy.context.evaluated_depsgraph_get()
rb = bake([rb_mesh], "RB_full")
rb_mesh.hide_render = rb_arm.hide_render = True
op = [i for i, s in enumerate(rb_mesh.material_slots) if s.material and "opacity" in s.material.name]
bm = bmesh.new(); bm.from_mesh(rb.data)
bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index in op], context="FACES")
bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0001)
vs = [v.co for v in bm.verts]
zmin, zmax = min(v.z for v in vs), max(v.z for v in vs)
foot = [v for v in vs if v.z < zmin + 0.04]; fy = sum(v.y for v in foot) / len(foot); by = sum(v.y for v in vs) / len(vs)
k = 1.8 / (zmax - zmin)
M = Matrix.Scale(k, 4) @ Matrix.Translation((0, 0, -zmin))
if fy > by: M = Matrix.Rotation(math.pi, 4, "Z") @ M        # toes must point -y like v03
bmesh.ops.transform(bm, matrix=M, verts=bm.verts)
cx = sum(v.co.x for v in bm.verts) / len(bm.verts); cy = sum(v.co.y for v in bm.verts) / len(bm.verts)
bmesh.ops.translate(bm, vec=(-cx, -cy - 0.03, 0), verts=bm.verts)
bm.to_mesh(rb.data); bm.free()
print("RB clean tris", tris(rb.data))

def decimate(src, target, name):
    ob = src.copy(); ob.data = src.data.copy(); ob.name = name; sc.collection.objects.link(ob)
    base = ob.data.copy(); r = target / tris(base)
    for it in range(6):
        ob.data = base.copy(); ob.modifiers.clear()
        d = ob.modifiers.new("d", "DECIMATE"); d.ratio = min(1, r); d.use_symmetry = True; d.symmetry_axis = "X"; d.use_collapse_triangulate = True
        dgx = bpy.context.evaluated_depsgraph_get(); e = ob.evaluated_get(dgx); t = tris(e.data)
        if abs(t - target) / target < 0.02: break
        r *= target / t
    me = bpy.data.meshes.new_from_object(ob.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    ob.modifiers.clear(); ob.data = me; print(name, "tris", tris(me)); return ob
m3500 = decimate(rb, 3500, "M3500"); m1800 = decimate(rb, 1800, "M1800")
rb.hide_render = True; rb.hide_viewport = True
models = [("870", m870), ("1800", m1800), ("3500", m3500)]

# 3. look
grey = bpy.data.materials.new("grey"); grey.use_nodes = True
pb_ = grey.node_tree.nodes["Principled BSDF"]; pb_.inputs["Base Color"].default_value = (0.6, 0.6, 0.6, 1); pb_.inputs["Roughness"].default_value = 0.6
ink = bpy.data.materials.new("ink"); ink.use_nodes = True; b = ink.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (0.02, 0.02, 0.03, 1); b.inputs["Roughness"].default_value = 1
wires = {}
for n, o in models:
    o.data.materials.clear(); o.data.materials.append(grey)
    for p in o.data.polygons: p.use_smooth = True
    w = o.copy(); w.data = o.data.copy(); w.name = "W" + n; sc.collection.objects.link(w); w.data.materials.clear(); w.data.materials.append(ink)
    m = w.modifiers.new("wf", "WIREFRAME"); m.use_replace = True; m.thickness = 0.0018; m.use_even_offset = False
    wires[n] = w
    with open(os.path.join(OUT, "count_%s.txt" % n), "w") as f: f.write(str(tris(o.data)))
sc.render.engine = "BLENDER_EEVEE"
sc.world = sc.world or bpy.data.worlds.new("w"); sc.world.use_nodes = True; sc.world.node_tree.nodes["Background"].inputs[0].default_value = (0.5, 0.52, 0.55, 1)
sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN")); sun.data.energy = 3.0; sun.rotation_euler = (math.radians(50), 0, math.radians(35)); sc.collection.objects.link(sun)
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
def shot(n, wire, loc, tgt, lens, res, thick, tag):
    for k2, o in models: o.hide_render = k2 != n; wires[k2].hide_render = not (k2 == n and wire)
    wires[n].modifiers["wf"].thickness = thick
    sun.rotation_euler = (math.radians(50), 0, math.radians(215 if tag.startswith("back") else 35))   # light the side we look at
    cam.data.lens = lens; cam.location = Vector(loc); cam.rotation_euler = (Vector(tgt) - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.resolution_x, sc.render.resolution_y = res
    sc.render.filepath = os.path.join(OUT, "%s_%s.png" % (n, tag)); bpy.ops.render.render(write_still=True)
for n, o in models:
    shot(n, True, (0.62, -0.95, 1.66), (0.12, 0, 1.55), 55, (900, 900), 0.0016, "close_wire")
    shot(n, False, (0.62, -0.95, 1.66), (0.12, 0, 1.55), 55, (900, 900), 0.0016, "close_smooth")
    hv = [o.matrix_world @ v.co for v in o.data.vertices]; mx = max(v.x for v in hv)
    hand = [v for v in hv if v.x > mx - 0.19]; c = sum(hand, Vector()) / len(hand)
    shot(n, True, (c.x + 0.04, c.y - 0.30, c.z + 0.30), tuple(c), 50, (900, 600), 0.0010, "hand_wire")
    shot(n, True, (0.55, 3.6, 2.05), (0.1, 0, 1.15), 40, (640, 1000), 0.0035, "back_wire")
    shot(n, False, (0.55, 3.6, 2.05), (0.1, 0, 1.15), 40, (640, 1000), 0.0035, "back_smooth")
if SAVE: bpy.ops.wm.save_as_mainfile(filepath=SAVE, copy=True)
print("DONE")
