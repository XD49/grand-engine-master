# FINGERS-65, round 3: a body made for Mixamo's auto-rigger only. Round 2's body (make_upload_body.py) was refused, though its mesh was closed and clean.
# What differs here: the v03 arm keeps its full thickness to the wrist (no neck), plain straight fingers spread well apart (their places from
# Art's bare hand, PL_BareHands), one even skin over everything, and no turn left on the object, as in the file Mixamo took on 20 Dec.
#   blender -b --factory-startup -P make_upload_body2.py -- <Mannequin_v03.fbx> <out.fbx> [<picture folder>]
import bpy, bmesh, sys
from mathutils import Vector
BODY, OUT, *PIC = sys.argv[sys.argv.index("--") + 1:]
WRIST = 0.74                        # the arm is cut here, m from the middle
# left side: from, to, thickness (radius) at both ends; he looks along -y, so the first finger has the lowest y
FINGERS = {"index": ((.838, -.068, 1.363), (.927, -.088, 1.349), .0105, .0088), "middle": ((.842, -.039, 1.365), (.938, -.042, 1.350), .0108, .0088),
           "ring": ((.838, -.011, 1.363), (.926, .006, 1.348), .0102, .0086), "little": ((.828, .015, 1.358), (.896, .041, 1.346), .0095, .0082),
           "thumb": ((.775, -.066, 1.366), (.838, -.146, 1.336), .0150, .0108)}
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=BODY)
src = next(o for o in bpy.data.objects if o.type == "MESH"); b = bmesh.new(); b.from_mesh(src.data); b.transform(src.matrix_world)
def rod(a, z, ra, rz):
    a, z = Vector(a), Vector(z); q = (z - a).to_track_quat("Z", "Y"); pts = []
    for p, r in ((a, ra), (z, rz)):
        t = bmesh.new(); bmesh.ops.create_icosphere(t, subdivisions=3, radius=r); pts += [p + v.co for v in t.verts]; t.free()
    hull(pts)
def hull(pts):
    t = bmesh.new(); [t.verts.new(p) for p in pts]; r = bmesh.ops.convex_hull(t, input=t.verts[:])
    bmesh.ops.delete(t, geom=list({g for g in r["geom_interior"] + r["geom_unused"] if isinstance(g, bmesh.types.BMVert)}), context="VERTS")
    bmesh.ops.recalc_face_normals(t, faces=t.faces[:]); m = bpy.data.meshes.new("t"); t.to_mesh(m); b.from_mesh(m); t.free()
for s in (1, -1):
    g = bmesh.ops.bisect_plane(b, geom=b.verts[:] + b.edges[:] + b.faces[:], plane_co=(s * WRIST, 0, 0), plane_no=(s, 0, 0), clear_outer=True)["geom_cut"]
    ring = [v.co.copy() for v in g if isinstance(v, bmesh.types.BMVert)]; bmesh.ops.holes_fill(b, edges=[e for e in g if isinstance(e, bmesh.types.BMEdge)])
    f = lambda p: Vector((s * p[0], p[1], p[2])); palm = [p - Vector((s * .01, 0, 0)) for p in ring]
    for n, (a, z, ra, rz) in FINGERS.items():
        rod(f(a), f(z), ra, rz)
        if n != "thumb": palm += [f(a) + Vector(d) * .0125 for d in ((0, 0, 1), (0, 0, -1), (0, .8, 0), (0, -.8, 0))]
    hull(palm)
me = bpy.data.meshes.new("Mannequin_v03_fingers2"); b.to_mesh(me)
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
ob = bpy.data.objects.new(me.name, me); bpy.context.scene.collection.objects.link(ob); ob.select_set(True); bpy.context.view_layer.objects.active = ob
m = ob.modifiers.new("skin", "REMESH"); m.mode = "VOXEL"; m.voxel_size = .003; bpy.ops.object.modifier_apply(modifier=m.name); n = sum(len(p.vertices) - 2 for p in ob.data.polygons)
m = ob.modifiers.new("fewer", "DECIMATE"); m.ratio = 16000 / n; m.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier=m.name)
while ob.data.uv_layers: ob.data.uv_layers.remove(ob.data.uv_layers[0])
ob.data.materials.clear(); ob.data.materials.append(bpy.data.materials.new("Grey"))
for p in ob.data.polygons: p.use_smooth = True
print(f"BODY {n} tris before, {len(ob.data.polygons)} after")
bpy.ops.export_scene.fbx(filepath=OUT, use_selection=True, object_types={"MESH"}, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True, bake_anim=False, mesh_smooth_type="FACE")
if PIC:
    sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"; sc.display.shading.show_cavity = True; sc.render.resolution_x, sc.render.resolution_y = 1000, 1000
    cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"
    for k, at, way, size in (("front", (0, 0, .9), (0, -1, 0), 2.0), ("hand_top", (.84, -.04, 1.36), (0, 0, 1), .3), ("hand_front", (.84, -.04, 1.36), (0, -1, 0), .3)):
        cam.data.ortho_scale = size; d = Vector(way); cam.location = Vector(at) + d * 3; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); sc.render.filepath = f"{PIC[0]}/{k}.png"; bpy.ops.render.render(write_still=True)
