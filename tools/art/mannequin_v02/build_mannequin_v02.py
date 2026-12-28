# MANNEQUIN-2: player mannequin from the director's CGTrader low-poly male base mesh, for Mixamo's auto-rigger.
# Reads the untouched source .blend, writes ArtSource/Characters/BaseMesh/v01/.
# blender -b --factory-startup "<...>/Male/Male.blend" --python build_mannequin_v02.py -- <out_dir> <mannequin_v01.blend>
import bpy, bmesh, sys, os, math
from mathutils import Vector, Matrix

args = sys.argv[sys.argv.index("--") + 1:]
OUT, V01 = args[0], args[1]
os.makedirs(OUT, exist_ok=True)
bpy.context.preferences.filepaths.save_version = 0
HEIGHT = 1.80
sc = bpy.context.scene

src = bpy.data.objects["Torso"]
# 1. drop the rig: the mesh data is already the rest pose (posed offset measured < 0.002 mm)
mw = src.matrix_world.copy()
bm = bmesh.new(); bm.from_mesh(src.data); bm.transform(mw)
for ob in list(bpy.data.objects): bpy.data.objects.remove(ob)
for a in list(bpy.data.armatures): bpy.data.armatures.remove(a)

# 2. edge loops: one mid loop in each elbow and knee (each joint had only two rings)
def cut(co, no, keep):
    faces = [f for f in bm.faces if all(keep(v.co) for v in f.verts)]
    geom = faces + list({e for f in faces for e in f.edges}) + list({v for f in faces for v in f.verts})
    bmesh.ops.bisect_plane(bm, geom=geom, plane_co=co, plane_no=no)
for s in (-1, 1):
    cut((s * 1.26, 0, 0), (1, 0, 0), lambda c, s=s: 1.15 < s * c.x < 1.37 and c.z > 3.4)            # elbow
    cut((0, 0, 1.31), (0, 0, 1), lambda c, s=s: s * c.x > 0.0 and 1.15 < c.z < 1.48)               # knee
bm.verts.ensure_lookup_table()

# 3. split into its loose parts, cap the open ones (head bottom, nose back), union into one closed body
def islands():
    seen, out = set(), []
    for v in bm.verts:
        if v in seen: continue
        st, isl = [v], []
        seen.add(v)
        while st:
            x = st.pop(); isl.append(x)
            for e in x.link_edges:
                w = e.other_vert(x)
                if w not in seen: seen.add(w); st.append(w)
        out.append(isl)
    return out
parts = []
for i, isl in enumerate(islands()):
    b2 = bmesh.new(); m = {}
    for v in isl: m[v] = b2.verts.new(v.co)
    for f in {f for v in isl for f in v.link_faces}: b2.faces.new([m[v] for v in f.verts])
    edges = [e for e in b2.edges if e.is_boundary]
    if edges: bmesh.ops.holes_fill(b2, edges=edges, sides=0)
    bmesh.ops.recalc_face_normals(b2, faces=b2.faces)
    me = bpy.data.meshes.new(f"part{i}"); b2.to_mesh(me); b2.free()
    o = bpy.data.objects.new(f"part{i}", me); sc.collection.objects.link(o); parts.append((len(isl), o))
bm.free()
parts.sort(key=lambda t: -t[0]); base = parts[0][1]          # the torso + legs island is the largest
for _, o in parts[1:]:
    md = base.modifiers.new(o.name, "BOOLEAN"); md.operation = "UNION"; md.solver = "EXACT"; md.object = o
bpy.context.view_layer.objects.active = base
for md in list(base.modifiers): bpy.ops.object.modifier_apply(modifier=md.name)
for _, o in parts[1:]: bpy.data.objects.remove(o)
body = base; body.name = body.data.name = "Mannequin_v02"

# 4. clean: weld doubles, dissolve degenerate slivers, triangulate concave n-gons the boolean made
bm = bmesh.new(); bm.from_mesh(body.data)
bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.002)
bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=0.001)
bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4], quad_method="BEAUTY", ngon_method="BEAUTY")
bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
# 5. scale to 1.80 m, feet on the floor, centred between the feet at x = 0, hips over y = 0
zs = [v.co.z for v in bm.verts]; k = HEIGHT / (max(zs) - min(zs))
legs = [v.co.y for v in bm.verts if 1.0 < v.co.z < 2.2]
off = Vector((0, -sum(legs) / len(legs), -min(zs)))
bmesh.ops.translate(bm, verts=bm.verts, vec=off); bmesh.ops.scale(bm, verts=bm.verts, vec=(k, k, k))
bm.to_mesh(body.data)
body.data.polygons.foreach_set("use_smooth", [False] * len(body.data.polygons))
grey = bpy.data.materials.new("Mannequin_Grey"); grey.use_nodes = True
pb = grey.node_tree.nodes["Principled BSDF"]; pb.inputs["Base Color"].default_value = (0.42, 0.43, 0.45, 1)
pb.inputs["Roughness"].default_value = 0.8
body.data.materials.clear(); body.data.materials.append(grey)

# checks
bm.free(); bm = bmesh.new(); bm.from_mesh(body.data)
n_isl = len(islands())
nonman = sum(1 for e in bm.edges if not e.is_manifold); bnd = sum(1 for e in bm.edges if e.is_boundary)
tris = sum(len(f.verts) - 2 for f in bm.faces)
pts = [v.co for v in bm.verts]
dims = [max(p[i] for p in pts) - min(p[i] for p in pts) for i in range(3)]
report = (f"Mannequin_v02: verts {len(bm.verts)}, faces {len(bm.faces)}, tris {tris}, loose parts {n_isl}, "
          f"non-manifold edges {nonman}, open edges {bnd}, size x {dims[0]:.3f} y {dims[1]:.3f} z {dims[2]:.3f} m")
bm.free(); print(report)
open(os.path.join(OUT, "mesh_report.txt"), "w").write(report + "\n")

# 6. exports, mesh only (Blender -Y front -> FBX/OBJ +Z front, Y up, metres)
bpy.ops.object.select_all(action="DESELECT"); body.select_set(True)
bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, "Mannequin_v02.fbx"), use_selection=True, object_types={"MESH"},
                         apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True,
                         mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
bpy.ops.wm.obj_export(filepath=os.path.join(OUT, "Mannequin_v02.obj"), export_selected_objects=True,
                      forward_axis="NEGATIVE_Z", up_axis="Y", export_materials=True, export_uv=True, export_normals=True)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "Mannequin_v02.blend"))

# 7. review stills (Eevee), plain studio
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.62, 0.64, 0.67, 1)
bpy.ops.mesh.primitive_plane_add(size=30); fl = bpy.context.object; fl.name = "Review_Floor"
fm = bpy.data.materials.new("floor"); fm.use_nodes = True
fm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.55, 0.56, 0.58, 1); fl.data.materials.append(fm)
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(40), math.radians(10), math.radians(-30)))
bpy.context.object.data.energy = 3.0; bpy.context.object.data.angle = math.radians(10)
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "AgX"
sc.render.resolution_x, sc.render.resolution_y = 1200, 1200
cd = bpy.data.cameras.new("cam"); cd.type = "ORTHO"; cam = bpy.data.objects.new("cam", cd)
sc.collection.objects.link(cam); sc.camera = cam
def shot(name, az, scale=2.2, cx=0.0):
    a = math.radians(az); cam.location = (cx + 10 * math.sin(a), -10 * math.cos(a), 0.95)
    cam.rotation_euler = (math.radians(90), 0, a); cd.ortho_scale = scale
    sc.render.filepath = os.path.join(OUT, "review", name + ".png"); bpy.ops.render.render(write_still=True)
shot("front", 0); shot("side", 90); shot("back", 180)

# beside today's Mannequin_v01 (its own A-pose rest, same metres)
with bpy.data.libraries.load(V01, link=False) as (src_l, dst):
    dst.objects = [n for n in src_l.objects if n in ("Body_Mannequin", "Armature")]
for o in dst.objects:
    if o: sc.collection.objects.link(o)
for o in dst.objects:
    if o and o.type == "ARMATURE": o.data.pose_position = "REST"
    if o and o.parent is None: o.location.x += 1.6
sc.render.resolution_x = 1800
shot("beside_v01", 0, scale=3.6, cx=0.8)
