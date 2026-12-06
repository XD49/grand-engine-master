# True-scale shot set-up, AD v01 (2026-12-06). Builds the scene only; it does not render.
# Run in Blender (Scripting tab, Run Script) in an EMPTY scene, check the view, then render.
# Untested (written while the home PC was on the quiet rule): check the yaw of each unit by eye.
# Units: metres. The Master stands at the origin facing +Y; Blender is Z-up.
import bpy, glob, math, os
from mathutils import Vector

ROOT = r"D:/Game Dev/Dopamine Factory/"

# name, file (glob ok), size in m, measured as 'z' (height) or 'xy' (longest horizontal), (x, y), yaw deg (first guess)
UNITS = [
    ("Master",   "ArtSource/Creatures/Master/tripo_v01/seg/tripo-out/master1-seg-eca69238/model.glb", 1.8, "z",  (0.0, 0.0), 0),
    ("Siphon",   "ArtSource/Creatures/Siphon/tripo_v02/rigid_v03/Siphon_rigid_s0_v03.fbx",            1.3, "z",  (-1.2, 4.5), 180),
    ("Kindler",  "ArtSource/Creatures/Kindler/tripo_v01/rigid_v01/Kindler_rigid_s0_v01.blend",        3.0, "xy", (2.2, 7.0), 225),
]
SWARF = "ArtSource/Creatures/Swarf/tripo_v03/A_plain300/tripo-out/swarf-v03-a-aff64720/model.glb"   # Lead v03 run, 288 tris; falls back to v02 if missing
SWARF_V02 = "ArtSource/Creatures/Swarf/tripo_v02/tripo-out/swarf2-a-d3a685f6/model.fbx"
SWARF_SPOTS = [(0.2, 3.0, 10), (0.8, 3.4, 70), (1.2, 2.8, 140), (-0.4, 3.6, 200), (1.0, 4.1, 290)]  # x, y, spin
SWARF_SIZE = 0.3   # across (dinner plate)

def load(path):
    before = set(bpy.data.objects)
    ext = os.path.splitext(path)[1].lower()
    if ext == ".glb" or ext == ".gltf":
        bpy.ops.import_scene.gltf(filepath=path)
    elif ext == ".fbx":
        bpy.ops.import_scene.fbx(filepath=path)
    elif ext == ".blend":
        with bpy.data.libraries.load(path, link=False) as (src, dst):
            dst.objects = list(src.objects)
        for o in dst.objects:
            if o and o.type in {"MESH", "EMPTY", "ARMATURE"}:
                bpy.context.scene.collection.objects.link(o)
    bpy.context.view_layer.update()
    return [o for o in bpy.data.objects if o not in before and o.type in {"MESH", "EMPTY", "ARMATURE"} and o.users_scene]

def place(name, objs, size, mode, xy, yaw):
    pts = [o.matrix_world @ Vector(c) for o in objs if o.type == "MESH" for c in o.bound_box]
    lo = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
    hi = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
    d = hi - lo
    s = size / (d.z if mode == "z" else max(d.x, d.y))
    off = bpy.data.objects.new(name + "_offset", None)
    off.location = (-(lo.x + hi.x) / 2, -(lo.y + hi.y) / 2, -lo.z)   # base centre to the origin, feet on z = 0
    bpy.context.scene.collection.objects.link(off)
    for o in objs:
        if o.parent is None:
            o.parent = off
    root = bpy.data.objects.new(name, None)
    bpy.context.scene.collection.objects.link(root)
    off.parent = root
    root.scale = (s, s, s)
    root.rotation_euler = (0, 0, math.radians(yaw))
    root.location = (xy[0], xy[1], 0)
    print(f"{name}: scale x{s:.3f}, raw size {d.x:.2f} x {d.y:.2f} x {d.z:.2f}")

def box(name, size, loc, mat):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    o = bpy.context.active_object
    o.name = name
    o.scale = size
    o.data.materials.append(mat)
    return o

def flat(name, rgb):
    m = bpy.data.materials.new(name)
    m.diffuse_color = (*rgb, 1)
    m.use_nodes = True
    m.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (*rgb, 1)
    m.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = 0.9
    return m

# units
for name, rel, size, mode, xy, yaw in UNITS:
    place(name, load(ROOT + rel), size, mode, xy, yaw)
sw = glob.glob(ROOT + SWARF)
sw_path = sw[0] if sw else ROOT + SWARF_V02
for i, (x, y, spin) in enumerate(SWARF_SPOTS):
    place(f"Swarf_{i}", load(sw_path), SWARF_SIZE, "xy", (x, y), spin)

# ground: 1 m checker tiles (counts metres in the picture), x -8..8, y -3..13
g1, g2 = flat("Ground_A", (0.30, 0.30, 0.31)), flat("Ground_B", (0.22, 0.22, 0.23))
for ix in range(-8, 8):
    for iy in range(-3, 13):
        bpy.ops.mesh.primitive_plane_add(size=1, location=(ix + 0.5, iy + 0.5, 0))
        bpy.context.active_object.data.materials.append(g1 if (ix + iy) % 2 == 0 else g2)

# 2.1 m door frame (top of the lintel at 2.1 m), facing the camera
wood = flat("Door_frame", (0.55, 0.45, 0.30))
dx, dy = -2.6, 6.5
box("Door_post_L", (0.1, 0.1, 2.1), (dx - 0.55, dy, 1.05), wood)
box("Door_post_R", (0.1, 0.1, 2.1), (dx + 0.55, dy, 1.05), wood)
box("Door_lintel", (1.2, 0.1, 0.1), (dx, dy, 2.05), wood)

# shot A: the game's third-person camera (knobs.csv fight_cam_*: back 1.2, right 0.6, up 1.65, vFOV 60; pitch 15 down)
cam = bpy.data.cameras.new("GameCam3P")
cam.sensor_fit = "VERTICAL"
cam.angle_y = math.radians(60)
cam.clip_start = 0.05
ca = bpy.data.objects.new("GameCam3P", cam)
ca.location = (0.6, -1.16, 1.96)            # pivot (0.6, 0, 1.65) minus 1.2 m along the view
ca.rotation_euler = (math.radians(75), 0, 0)
bpy.context.scene.collection.objects.link(ca)
bpy.context.scene.camera = ca

# shot B (optional, same scene): orthographic side line-up, looking +X from the left
cb = bpy.data.cameras.new("LineupOrtho")
cb.type = "ORTHO"
cb.ortho_scale = 10
cbo = bpy.data.objects.new("LineupOrtho", cb)
cbo.location = (-20, 4.0, 2.0)
cbo.rotation_euler = (math.radians(90), 0, math.radians(-90))
bpy.context.scene.collection.objects.link(cbo)

# light: one cold sun from front-left, 40 deg up, soft grey-blue world
sun = bpy.data.lights.new("Sun", "SUN")
sun.energy = 3.0
sun.angle = math.radians(3)
so = bpy.data.objects.new("Sun", sun)
so.rotation_euler = (math.radians(50), 0, math.radians(-35))
bpy.context.scene.collection.objects.link(so)
w = bpy.context.scene.world or bpy.data.worlds.new("World")
bpy.context.scene.world = w
w.use_nodes = True
w.node_tree.nodes["Background"].inputs["Color"].default_value = (0.32, 0.34, 0.38, 1)

# render: Eevee, game aspect
sc = bpy.context.scene
for eng in ("BLENDER_EEVEE_NEXT", "BLENDER_EEVEE"):
    try:
        sc.render.engine = eng
        break
    except TypeError:
        pass
sc.render.resolution_x, sc.render.resolution_y = 1920, 1080
print("Scene ready: GameCam3P is active. Set LineupOrtho active for shot B.")
