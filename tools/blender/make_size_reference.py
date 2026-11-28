# Builds ArtSource/_SizeReference/GrandEngine_SizeReference.blend
# Run: blender --background --factory-startup --python tools/blender/make_size_reference.py
# Every Tier 1 asset from the art spec as a size envelope: wire box = max size,
# coloured plate = footprint, cone = output side, label = name and size.
import bpy, bmesh, math, os

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT_DIR = os.path.join(ROOT, "ArtSource", "_SizeReference")
os.makedirs(OUT_DIR, exist_ok=True)

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.unit_settings.system = "METRIC"
scene.unit_settings.scale_length = 1.0

COL = {
    "engine": (1.0, 0.42, 0.10, 1),     # ignition orange
    "production": (0.35, 0.38, 0.42, 1),
    "logistics": (0.25, 0.55, 0.60, 1),
    "prop": (0.91, 0.87, 0.78, 1),
    "terrain": (0.45, 0.40, 0.35, 1),
    "ref": (0.85, 0.25, 0.55, 1),
    "wire": (0.10, 0.10, 0.12, 1),
    "grid": (0.70, 0.72, 0.75, 1),
}

def collection(name):
    c = bpy.data.collections.new(name)
    scene.collection.children.link(c)
    return c

def box_mesh(name, w, d, h, z0=0.0):
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts:
        v.co.x *= w; v.co.y *= d; v.co.z = (v.co.z + 0.5) * h + z0
    bm.to_mesh(me); bm.free()
    return me

def obj(name, me, coll, color, loc):
    o = bpy.data.objects.new(name, me)
    o.location = loc
    o.color = color
    coll.objects.link(o)
    return o

def wire(o, t=0.025):
    m = o.modifiers.new("Wire", "WIREFRAME")
    m.thickness = t
    m.use_replace = True

def label(text, coll, loc, size=0.32):
    cu = bpy.data.curves.new(text, "FONT")
    cu.body = text
    cu.size = size
    cu.align_x = "CENTER"
    o = bpy.data.objects.new("Label_" + text.split("\n")[0], cu)
    o.location = loc
    o.rotation_euler = (0, 0, math.radians(-45))  # reads left-to-right from the game camera
    o.color = COL["wire"]
    coll.objects.link(o)
    return o

def arrow(coll, loc, size):
    me = bpy.data.meshes.new("Output")
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=12, radius1=size * 0.5, radius2=0, depth=size)
    bm.to_mesh(me); bm.free()
    o = obj("Output_arrow", me, coll, COL["engine"], loc)
    o.rotation_euler = (math.radians(90), 0, 0)  # tip points -Y = output side (Unity +Z)
    return o

def asset(name, w, d, h, x, y, kind, note=""):
    c = collection(name)
    env = obj(name + "_Envelope", box_mesh(name + "_Envelope", w, d, h), c, COL["wire"], (x, y, 0))
    wire(env, 0.02 if max(w, d) < 1 else 0.03)
    obj(name + "_Footprint", box_mesh(name + "_Footprint", w, d, 0.02), c, COL[kind], (x, y, 0))
    if kind not in ("prop", "terrain", "ref"):
        arrow(c, (x, y - d / 2 - 0.15, 0.15), 0.3)
    txt = f"{name}\n{w:g} x {d:g} x {h:g} m" + (f"\n{note}" if note else "")
    label(txt, c, (x + max(w, d) * 0.15, y - d / 2 - (1.4 if w >= 7 else 0.9), 0.03), 0.42 if w >= 7 else 0.26)
    return c

# Grid: 1 m tiles
gx0, gx1, gy0, gy1 = -13, 15, -6, 13
gc = collection("Grid_1m")
me = bpy.data.meshes.new("Grid")
bm = bmesh.new()
def bar(cx, cy, sx, sy):
    r = bmesh.ops.create_cube(bm, size=1.0)
    for v in r["verts"]:
        v.co.x = v.co.x * sx + cx; v.co.y = v.co.y * sy + cy; v.co.z = (v.co.z + 0.5) * 0.004
for x in range(gx0, gx1 + 1):
    bar(x, (gy0 + gy1) / 2, 0.025, gy1 - gy0)
for y in range(gy0, gy1 + 1):
    bar((gx0 + gx1) / 2, y, gx1 - gx0, 0.025)
bm.to_mesh(me); bm.free()
g = obj("Grid_1m", me, gc, (0.62, 0.64, 0.67, 1), (0, 0, 0))
floor = obj("Floor", box_mesh("Floor", gx1 - gx0, gy1 - gy0, 0.01, -0.012), gc, (0.93, 0.93, 0.92, 1),
            ((gx0 + gx1) / 2, (gy0 + gy1) / 2, 0))

# Tier 1 assets (sizes from art spec v1). Footprint centres sit on tile centres.
asset("GrandEngine_Core", 7, 7, 8, -8.5, 7.5, "engine", "4 intakes, 6 module sockets")
asset("ShipLauncher", 3, 3, 4, -1.5, 9.5, "production")
asset("Drill", 2, 2, 2.5, 3, 10, "production", "style-test asset")
asset("Hopper", 2, 2, 2.5, 6, 10, "logistics")
asset("OreDeposit", 2, 2, 0.6, 9, 10, "terrain", "drill sits on top")
asset("Module", 1.5, 1.5, 1.5, 12.25, 10.25, "engine", "fits an engine socket")

asset("Belt_Straight", 1, 1, 0.25, -0.5, 3.5, "logistics")
asset("Belt_Corner", 1, 1, 0.25, 1.5, 3.5, "logistics")
asset("Belt_Splitter", 1, 1, 0.25, 3.5, 3.5, "logistics")
asset("Belt_Underground", 1, 1, 0.6, 5.5, 3.5, "logistics", "entry/exit")
asset("SorterArm", 1, 1, 1.2, 7.5, 3.5, "logistics")
asset("PaylineReader", 1, 3, 1.2, 10.5, 4.5, "logistics", "belt runs through")

asset("OreChunk", 0.3, 0.3, 0.3, 0.5, -2.5, "prop", "<=150 tris")
asset("CargoPod", 1, 1, 1.5, 3.5, -2.5, "prop")
asset("SlagChunk", 0.5, 0.5, 0.5, 6.5, -2.5, "prop")
asset("Rock_Small", 0.6, 0.6, 0.5, 8.5, -2.5, "terrain")
asset("Rock_Large", 1.5, 1.5, 1.2, 10.75, -2.25, "terrain")
asset("GroundTile", 1, 1, 0.2, 13.5, -2.5, "terrain")

# Human for scale (no characters in game; just a ruler)
hc = collection("Scale_Human_1.8m")
me = bpy.data.meshes.new("Human")
bm = bmesh.new()
bmesh.ops.create_cone(bm, cap_ends=True, segments=16, radius1=0.22, radius2=0.22, depth=1.8)
bmesh.ops.translate(bm, verts=bm.verts, vec=(0, 0, 0.9))
bm.to_mesh(me); bm.free()
obj("Human_1.8m", me, hc, COL["ref"], (-3.5, -2.5, 0))
label("Human 1.8 m\n(scale only)", hc, (-3.2, -3.6, 0.01), 0.26)

# Game camera: orthographic, 35° down, 45° yaw, looking at the layout centre
cam_data = bpy.data.cameras.new("GameCamera")
cam_data.type = "ORTHO"
cam_data.ortho_scale = 34
cam = bpy.data.objects.new("GameCamera_Iso", cam_data)
scene.collection.objects.link(cam)
target = (-0.5, 4.5, 0.0)
pitch, yaw, dist = math.radians(35), math.radians(45), 60
# Camera behind (south-west of) target, looking north-east and down.
cam.location = (target[0] - dist * math.cos(pitch) * math.sin(yaw),
                target[1] - dist * math.cos(pitch) * math.cos(yaw),
                target[2] + dist * math.sin(pitch))
cam.rotation_euler = (math.radians(90) - pitch, 0, -yaw)
scene.camera = cam

sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
sun.rotation_euler = (math.radians(50), 0, math.radians(30))
scene.collection.objects.link(sun)

# Render + viewport look: Workbench, object colours
scene.render.engine = "BLENDER_WORKBENCH"
scene.display.shading.color_type = "OBJECT"
scene.display.shading.light = "STUDIO"
scene.display.shading.show_shadows = False
scene.display.shading.show_cavity = True
scene.render.resolution_x, scene.render.resolution_y = 1800, 1100
scene.render.film_transparent = False
scene.world = bpy.data.worlds.new("World")
scene.world.color = (0.97, 0.97, 0.96)

for area in []:
    pass

blend = os.path.join(OUT_DIR, "GrandEngine_SizeReference.blend")
bpy.ops.wm.save_as_mainfile(filepath=blend)
scene.render.filepath = os.path.join(OUT_DIR, "GrandEngine_SizeReference_preview.png")
bpy.ops.render.render(write_still=True)
print("WROTE", blend)
