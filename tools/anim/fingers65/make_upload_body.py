# FINGERS-65: the body for Mixamo's auto-rigger with real fingers: our v03 T-pose body, its mitten hands cut off at the wrist, Art's bare
# hands sewn on. Same height, same pose, same place, no skeleton in the file.
#   blender -b --factory-startup -P make_upload_body.py -- <Mannequin_v03.fbx> <PL_BareHands.fbx> <out.fbx> [<picture folder>]
import bpy, bmesh, sys
from mathutils import Vector
BODY, HANDS, OUT, *PIC = sys.argv[sys.argv.index("--") + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=BODY); body = next(o for o in bpy.data.objects if o.type == "MESH")
bpy.ops.import_scene.fbx(filepath=HANDS); hands = next(o for o in bpy.data.objects if o.type == "MESH" and o != body)
def world(o):
    b = bmesh.new(); b.from_mesh(o.data); b.transform(o.matrix_world); return b
def rings(b):
    left = {e for e in b.edges if e.is_boundary}; out = []
    while left:
        st = [left.pop()]; ring = {st[0]}
        while st:
            for v in st.pop().verts:
                for e in v.link_edges:
                    if e in left: left.discard(e); ring.add(e); st.append(e)
        out.append(ring)
    return out
bh = world(hands); cut = {}
for r in rings(bh):
    xs = [v.co.x for e in r for v in e.verts]; s = 1 if xs[0] > 0 else -1; cut[s] = min(abs(x) for x in xs); print(f"hand side {s:+d}: open ring of {len(r)} edges, x {min(xs):.3f} to {max(xs):.3f}")
b = world(body)
for s, x in cut.items():     # the arm ends 4 mm short of the hand's ring
    p = Vector((s * (x - 0.004), 0, 0)); bmesh.ops.bisect_plane(b, geom=b.verts[:] + b.edges[:] + b.faces[:], plane_co=p, plane_no=(s, 0, 0), clear_outer=True)
m = bpy.data.meshes.new("h"); bh.to_mesh(m); b.from_mesh(m)
for s in cut:
    two = [r for r in rings(b) if all(v.co.x * s > 0 for e in r for v in e.verts)]; print(f"side {s:+d}: rings to sew {[len(r) for r in two]}")
    bmesh.ops.bridge_loops(b, edges=[e for r in two for e in r])
bmesh.ops.triangulate(b, faces=b.faces[:]); bmesh.ops.recalc_face_normals(b, faces=b.faces[:])
print(f"body: {len(b.verts)} verts, {len(b.faces)} tris, open edges {sum(e.is_boundary for e in b.edges)}, edges with 3+ faces {sum(len(e.link_faces) > 2 for e in b.edges)}, x {min(v.co.x for v in b.verts):.3f} to {max(v.co.x for v in b.verts):.3f}, height {min(v.co.z for v in b.verts):.3f} to {max(v.co.z for v in b.verts):.3f}")
for o in list(bpy.data.objects): bpy.data.objects.remove(o)
me = bpy.data.meshes.new("Mannequin_v03_fingers"); b.to_mesh(me); ob = bpy.data.objects.new(me.name, me); bpy.context.scene.collection.objects.link(ob); ob.select_set(True); bpy.context.view_layer.objects.active = ob
me.materials.append(bpy.data.materials.new("Grey"))
bpy.ops.export_scene.fbx(filepath=OUT, use_selection=True, object_types={"MESH"}, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_anim=False, mesh_smooth_type="FACE")
if PIC:
    sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"; sc.display.shading.show_cavity = True; sc.display.shading.show_object_outline = True; sc.render.resolution_x, sc.render.resolution_y = 1400, 900
    cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"
    for n, at, way, size in (("front", (0, 0, .9), (0, -1, 0), 2.1), ("hand_top", (.84, -.04, 1.36), (0, 0, 1), .3), ("hand_front", (.84, -.04, 1.36), (0, -1, 0), .3)):
        cam.data.ortho_scale = size; d = Vector(way); cam.location = Vector(at) + d * 3; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); sc.render.filepath = f"{PIC[0]}/upload_{n}.png"; bpy.ops.render.render(write_still=True)
