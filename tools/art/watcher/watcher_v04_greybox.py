# Watcher v04: grey-box of the seated colossus for the Unity playground (no textures).
# Metres, Blender Z up, the figure faces -Y (Unity +Z after the FBX export below).
# blender -b --factory-startup --python watcher_v04_greybox.py -- <out_dir> [head_pitch_deg]
import bpy, bmesh, sys, os, math
from mathutils import Vector, noise

args = sys.argv[sys.argv.index("--") + 1:]
OUT = args[0]
PITCH = float(args[1]) if len(args) > 1 else 0.0          # test pose only; the export is always neutral
os.makedirs(OUT, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version = 0           # no .blend1
sc = bpy.context.scene
sc.unit_settings.system = "METRIC"; sc.unit_settings.scale_length = 1.0

# ---- numbers (metres) -------------------------------------------------------
LEDGE = 110.0      # foot step on the mountain front, above the valley floor (z = 0)
SUMMIT = 400.0     # mountain top, just behind the neck
PEAK_Y = 95.0      # summit sits this far behind the figure's centre line
# figure body, measured from the foot soles (z = 0 here, LEDGE in the world):
# standing-height equivalent 390 m; seat 97 m; shoulders 230 m; head top 300 m

def mat(name, col, metal=0.0, rough=0.6, emit=None, strength=0.0):
    m = bpy.data.materials.new(name); m.use_nodes = True
    b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*col, 1); b.inputs["Metallic"].default_value = metal
    b.inputs["Roughness"].default_value = rough
    if emit:
        b.inputs["Emission Color"].default_value = (*emit, 1); b.inputs["Emission Strength"].default_value = strength
    return m

STEEL = mat("Watcher_Steel", (0.30, 0.31, 0.33), 0.6, 0.5)
ROCK = mat("Watcher_Rock", (0.16, 0.16, 0.17), 0.0, 0.9)
SNOW = mat("Watcher_Snow", (0.82, 0.83, 0.86), 0.0, 0.8)
EYE = mat("Watcher_Eye", (1.0, 0.55, 0.15), 0.0, 0.3, (1.0, 0.5, 0.12), 60.0)

parts = []

def finish(o, m=STEEL, smooth=True):
    o.data.materials.append(m)
    for p in o.data.polygons: p.use_smooth = smooth
    return o

def V(x, y, z): return Vector((x, y, z + LEDGE))

def limb(a, b, r1, r2=None, sides=10):
    """Tapered cylinder from a to b (body coords)."""
    a, b = V(*a), V(*b); d = b - a
    bpy.ops.mesh.primitive_cone_add(vertices=sides, radius1=r1, radius2=r2 or r1, depth=d.length, location=(a + b) / 2)
    o = bpy.context.object; o.rotation_mode = "QUATERNION"
    o.rotation_quaternion = Vector((0, 0, 1)).rotation_difference(d.normalized())
    parts.append(finish(o)); return o

def ball(c, r, s=(1, 1, 1), seg=12, rings=8):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=r, location=V(*c), segments=seg, ring_count=rings)
    o = bpy.context.object; o.scale = s; parts.append(finish(o)); return o

def slab(c, bot, top, h):
    """Frustum box: bottom (w, d) and top (w, d) rectangles, height h, centred at c (body coords)."""
    bm = bmesh.new(); vs = []
    for (w, dd), z in ((bot, -h / 2), (top, h / 2)):
        for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
            vs.append(bm.verts.new((sx * w / 2, sy * dd / 2, z)))
    for f in ((0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)):
        bm.faces.new([vs[i] for i in f])
    me = bpy.data.meshes.new("slab"); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new("slab", me); o.location = V(*c); sc.collection.objects.link(o)
    parts.append(finish(o, smooth=False)); return o

# ---- body (one mesh) --------------------------------------------------------
for s in (-1, 1):
    limb((s * 32, -96, 9), (s * 33, -152, 6), 11, 8, sides=8).scale = (1, 1, 0.75)  # foot
    limb((s * 32, -104, 12), (s * 30, -98, 100), 10, 13)                 # shin, long and thin
    ball((s * 30, -97, 104), 15.5, (1, 1, 0.95))                            # knee
    limb((s * 30, -95, 107), (s * 27, 4, 110), 15.5, 18)                   # thigh, near level
    ball((s * 49, 6, 226), 15, (1.25, 1.15, 0.8))                          # pauldron plate
    limb((s * 49, 6, 222), (s * 48, -24, 166), 8.5, 7.5)                   # upper arm
    ball((s * 48, -24, 166), 8.5)                                          # elbow
    limb((s * 48, -24, 166), (s * 35, -80, 126), 7.5, 5.5)                 # forearm to the knee
    limb((s * 35, -82, 124), (s * 32, -112, 106), 8, 5.5, sides=8).scale = (1.3, 1, 1)  # hand draped over the knee
limb((0, 10, 98), (0, 10, 130), 38, 34, sides=12).scale = (1, 0.62, 1)   # pelvis on the seat
limb((0, 9, 128), (0, 9, 158), 25, 23, sides=12).scale = (1, 0.7, 1)      # narrow waist
limb((0, 8, 155), (0, 8, 228), 26, 44, sides=12).scale = (1, 0.52, 1)     # chest, widening to the shoulders
ball((0, -6, 196), 24, (1.1, 0.55, 1.35))                                  # breast plate
limb((0, 7, 226), (0, 3, 252), 10, 7.5, sides=8)                           # neck

for o in parts: o.select_set(True)
bpy.context.view_layer.objects.active = parts[0]
bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
bpy.ops.object.join()
body = bpy.context.object; body.name = body.data.name = "Watcher_Body"
bpy.ops.object.origin_set(type="ORIGIN_CURSOR")                             # cursor is at the world origin

# ---- head: own object, pivot at the top of the neck -------------------------
NECK = V(0, 3, 250)
bpy.ops.mesh.primitive_uv_sphere_add(radius=1, segments=16, ring_count=10, location=V(0, -2, 276))
head = finish(bpy.context.object); head.name = head.data.name = "Watcher_Head"
head.scale = (16.5, 20, 26)                                                # tall smooth closed mask
bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
me = head.data                                                            # flatten the face a little, taper the chin
for v in me.vertices:
    if v.co.y < -12: v.co.y = -12 + (v.co.y + 12) * 0.55
    if v.co.z < -8: v.co.x *= 0.80 + 0.20 * (1 + (v.co.z + 8) / 18)
sc.cursor.location = NECK; bpy.ops.object.origin_set(type="ORIGIN_CURSOR"); sc.cursor.location = (0, 0, 0)

bpy.ops.mesh.primitive_uv_sphere_add(radius=2.6, segments=10, ring_count=6, location=V(0, -19.8, 279))
eye = finish(bpy.context.object, EYE); eye.name = eye.data.name = "Watcher_Eye"
eye.scale = (1, 0.55, 1); bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)

bpy.ops.mesh.primitive_torus_add(major_radius=40, minor_radius=1.3, major_segments=48, minor_segments=6,
                                 location=V(0, 26, 278), rotation=(math.radians(90), 0, 0))
halo = finish(bpy.context.object); halo.name = halo.data.name = "Watcher_Halo"
bpy.ops.object.transform_apply(location=False, rotation=True, scale=False)

root = bpy.data.objects.new("Watcher", None); sc.collection.objects.link(root)   # root at the world origin
for o, p in ((body, root), (head, body), (eye, head), (halo, body)):
    o.parent = p; o.matrix_parent_inverse = p.matrix_world.inverted()

# ---- the mountain: a carved height field ------------------------------------
N, SIZE = 64, 1400.0
def height(x, y):
    dx, dy = x / 1.35, (y - PEAK_Y)                                        # wider than deep
    r = math.hypot(dx, dy)
    h = SUMMIT * max(0.0, 1 - r / 380) ** 1.1
    h += 22 * noise.fractal(Vector((x / 160, y / 160, 3.1)), 0.6, 2.0, 4) * min(1, h / 60)
    # throne cut: the seat (pelvis, back) and the foot step in front
    for (x0, x1, y0, y1, floor) in ((-62, 62, -10, 38, 92 + LEDGE), (-95, 95, -400, -10, LEDGE)):
        ox = max(x0 - x, 0, x - x1); oy = max(y0 - y, 0, y - y1)
        h = min(h, floor + 3.5 * math.hypot(ox, oy))
    return max(h, 0.0)

bm = bmesh.new(); grid = []
for j in range(N + 1):
    row = []
    for i in range(N + 1):
        x = -SIZE / 2 + SIZE * i / N; y = -SIZE / 2 + PEAK_Y + SIZE * j / N
        row.append(bm.verts.new((x, y, height(x, y))))
    grid.append(row)
for j in range(N):
    for i in range(N):
        bm.faces.new((grid[j][i], grid[j][i + 1], grid[j + 1][i + 1], grid[j + 1][i]))
me = bpy.data.meshes.new("Watcher_Mountain"); bm.to_mesh(me); bm.free()
mtn = bpy.data.objects.new("Watcher_Mountain", me); sc.collection.objects.link(mtn); finish(mtn, ROCK)
dec = mtn.modifiers.new("dec", "DECIMATE"); dec.decimate_type = "DISSOLVE"; dec.angle_limit = math.radians(4)
bpy.context.view_layer.objects.active = mtn; bpy.ops.object.modifier_apply(modifier="dec")
bpy.ops.object.select_all(action="DESELECT"); mtn.select_set(True)
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.mesh.quads_convert_to_tris()
bpy.ops.object.mode_set(mode="OBJECT")

# ---- report -----------------------------------------------------------------
def tris(o):
    dg = bpy.context.evaluated_depsgraph_get(); m = o.evaluated_get(dg).to_mesh()
    t = sum(len(p.vertices) - 2 for p in m.polygons); o.evaluated_get(dg).to_mesh_clear(); return t
bb = lambda o: [o.matrix_world @ Vector(c) for c in o.bound_box]
lines = []
for o in (body, head, eye, halo, mtn):
    pts = bb(o); zs = [p.z for p in pts]
    lines.append(f"{o.name}: tris {tris(o)}, z {min(zs):.1f}..{max(zs):.1f} m, pivot {tuple(round(v, 1) for v in o.matrix_world.translation)}")
print("\n".join(lines))
with open(os.path.join(OUT, "numbers.txt"), "w") as f: f.write("\n".join(lines) + "\n")

# ---- export (neutral pose) --------------------------------------------------
bpy.ops.object.select_all(action="DESELECT")
for o in (root, body, head, eye, halo, mtn): o.select_set(True)
bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, "Watcher_v04_greybox.fbx"), use_selection=True,
                         object_types={"EMPTY", "MESH"}, apply_scale_options="FBX_SCALE_ALL",
                         axis_forward="-Z", axis_up="Y", bake_space_transform=True,
                         mesh_smooth_type="FACE", use_mesh_modifiers=True, add_leaf_bones=False, bake_anim=False)

# ---- look-dev scene: ground, fog, light --------------------------------------
bpy.ops.mesh.primitive_plane_add(size=12000, location=(0, 0, 0)); finish(bpy.context.object, SNOW)
bpy.context.object.name = "LookDev_Ground"
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.70, 0.72, 0.75, 1); bg.inputs[1].default_value = 1.1
def fogbox(name, loc, size, dens):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc); o = bpy.context.object; o.name = name; o.scale = size
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree
    nt.nodes.remove(nt.nodes["Principled BSDF"]); pv = nt.nodes.new("ShaderNodeVolumePrincipled")
    pv.inputs["Color"].default_value = (0.9, 0.91, 0.93, 1); pv.inputs["Density"].default_value = dens
    nt.links.new(pv.outputs[0], nt.nodes["Material Output"].inputs["Volume"]); o.data.materials.append(m)
fogbox("LookDev_Haze", (0, 0, 700), (14000, 14000, 1400), 0.00025)        # far haze, camera inside
fogbox("LookDev_FogBank", (0, -250, 85), (2400, 900, 190), 0.004)       # low fog round the feet and shins
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(55), math.radians(-20), math.radians(-25)))
bpy.context.object.data.energy = 1.6; bpy.context.object.data.angle = math.radians(25)

sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "AgX"; sc.view_settings.look = "AgX - Base Contrast"
ee = sc.eevee
for k, v in (("volumetric_start", 50.0), ("volumetric_end", 9000.0), ("volumetric_tile_size", "4"),
             ("volumetric_samples", 96), ("taa_render_samples", 64), ("use_raytracing", True)):
    if hasattr(ee, k): setattr(ee, k, v)
sc.render.resolution_x, sc.render.resolution_y = 1600, 900

if PITCH:  # pose test: head turns down to the viewer
    head.rotation_euler = (math.radians(PITCH), 0, 0)   # +X in Blender = chin down

def shoot(name, loc, target, lens):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_start = 5; cd.clip_end = 20000
    c = bpy.data.objects.new(name, cd); sc.collection.objects.link(c); c.location = loc
    c.rotation_euler = (Vector(target) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    sc.camera = c; sc.render.filepath = os.path.join(OUT, name + ".png"); bpy.ops.render.render(write_still=True)

tag = f"_pitch{int(PITCH)}" if PITCH else ""
shoot("front" + tag, (0, -2600, 2), (0, 0, 235), 85)
a = math.radians(38)
shoot("three_quarter" + tag, (1900 * math.sin(a), -1900 * math.cos(a), 30), (0, 0, 235), 80)
if not PITCH:
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "Watcher_v04_greybox.blend"))
