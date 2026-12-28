# STAIR-ART-1: grey-box stair build block, 1 x 1 x 1 m cell, four 0.25 m steps (45 degrees).
# Open stringers + plank treads. Origin = centre of the cell's bottom face.
# Blender: Z up, high side at -Y  ->  FBX (forward -Z, up Y, baked) = Unity Y up, high side at +Z.
# blender -b --factory-startup --python stair_v01_greybox.py -- <out_dir>
import bpy, bmesh, sys, os, math
from mathutils import Vector

OUT = sys.argv[sys.argv.index("--") + 1:][0]
os.makedirs(OUT, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version = 0
sc = bpy.context.scene

def mat(name, col, rough=0.85):
    m = bpy.data.materials.new(name); m.use_nodes = True
    b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*col, 1); b.inputs["Roughness"].default_value = rough
    return m

FRAME = mat("Stair_Frame", (0.20, 0.19, 0.18))     # slot 0: stringers
TREAD = mat("Stair_Tread", (0.36, 0.35, 0.33))     # slot 1: plank treads
REF = mat("Ref_Grey", (0.5, 0.5, 0.5))

STEP, TH, W = 0.25, 0.05, 0.49      # rise = run, plank thickness, half width
SX, ST = 0.43, 0.06                  # stringer inner x, stringer thickness

bm = bmesh.new()
def box(x0, x1, y0, y1, z0, z1, slot):
    vs = [bm.verts.new((x, y, z)) for z in (z0, z1) for y in (y0, y1) for x in (x0, x1)]
    for f in ((0, 2, 3, 1), (4, 5, 7, 6), (0, 1, 5, 4), (1, 3, 7, 5), (3, 2, 6, 7), (2, 0, 4, 6)):
        bm.faces.new([vs[i] for i in f]).material_index = slot

# two saw-tooth stringers; the treads sit in the notches (profile in (y, z), low side at +Y)
d = TH
prof = [(0.5, 0), (0.5, STEP - d), (0.25, STEP - d), (0.25, 2 * STEP - d), (0, 2 * STEP - d), (0, 3 * STEP - d),
        (-0.25, 3 * STEP - d), (-0.25, 4 * STEP - d), (-0.5, 4 * STEP - d), (-0.5, 0.67), (0.17, 0)]
for s in (-1, 1):
    x0, x1 = s * SX, s * (SX + ST)
    a = [bm.verts.new((x0, y, z)) for y, z in prof]; b = [bm.verts.new((x1, y, z)) for y, z in prof]
    n = len(prof)
    f1 = bm.faces.new(a); f2 = bm.faces.new(list(reversed(b)))
    for f in (f1, f2): f.material_index = 0
    for i in range(n):
        bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i])).material_index = 0

# four treads, each two planks with a 1 cm gap; top of tread i at (i + 1) * 0.25
for i in range(4):
    y_hi = 0.5 - i * STEP; z1 = (i + 1) * STEP
    mid = y_hi - STEP / 2
    box(-W, W, mid + 0.005, y_hi, z1 - TH, z1, 1)
    box(-W, W, y_hi - STEP, mid - 0.005, z1 - TH, z1, 1)

bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4], quad_method="BEAUTY", ngon_method="EAR_CLIP")
me = bpy.data.meshes.new("Stair_v01"); bm.to_mesh(me); bm.free()
me.materials.append(FRAME); me.materials.append(TREAD)
st = bpy.data.objects.new("Stair_v01", me); sc.collection.objects.link(st)
tris = sum(len(p.vertices) - 2 for p in me.polygons)
print(f"Stair_v01 tris {tris}")
open(os.path.join(OUT, "tris.txt"), "w").write(f"Stair_v01: {tris} tris, 2 material slots (0 Stair_Frame, 1 Stair_Tread)\n")

bpy.ops.object.select_all(action="DESELECT"); st.select_set(True); bpy.context.view_layer.objects.active = st
bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, "Stair_v01.fbx"), use_selection=True, object_types={"MESH"},
                         apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True,
                         mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)

# scale refs (not exported): 1 m wall-piece box behind the high side, 1 x 1 x 0.08 m floor slab on it
def ref(name, loc, size):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc); o = bpy.context.object; o.name = name; o.scale = size
    o.data.materials.append(REF); return o
ref("Ref_WallPiece_1m", (0, -1.0, 0.5), (1, 1, 1))
ref("Ref_FloorSlab_008", (0, -1.0, 1.04), (1, 1, 0.08))
ref("Ref_WallPiece_side", (1.0, -1.0, 0.5), (1, 1, 1))
bpy.ops.mesh.primitive_plane_add(size=20); bpy.context.object.data.materials.append(mat("Ground", (0.7, 0.71, 0.73)))

w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.75, 0.77, 0.8, 1)
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(50), math.radians(15), math.radians(35)))
bpy.context.object.data.energy = 3.0; bpy.context.object.data.angle = math.radians(8)
cd = bpy.data.cameras.new("cam"); cd.lens = 40; cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam)
cam.location = (2.6, 2.9, 1.9)
cam.rotation_euler = (Vector((0.15, -0.45, 0.45)) - cam.location).to_track_quat("-Z", "Y").to_euler()
sc.camera = cam
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "AgX"
sc.render.resolution_x, sc.render.resolution_y = 1600, 1000
sc.render.filepath = os.path.join(OUT, "Stair_v01_scale.png"); bpy.ops.render.render(write_still=True)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "Stair_v01.blend"))
