# Watcher v02: grey Eevee block-out of the side view (seated figure, back against the peak) as the SDXL start image.
# blender -b --factory-startup --python watcher_v02_side_blockout.py -- <out.png>
import bpy, sys, math
from mathutils import Vector

out = sys.argv[sys.argv.index("--") + 1]
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene

def mat(name, col, metal=0.0, rough=0.6):
    m = bpy.data.materials.new(name); m.use_nodes = True
    b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*col, 1); b.inputs["Metallic"].default_value = metal; b.inputs["Roughness"].default_value = rough
    return m

STEEL = mat("steel", (0.22, 0.23, 0.25), 0.7, 0.45)
ROCK = mat("rock", (0.12, 0.12, 0.13), 0.0, 0.9)
SNOW = mat("snow", (0.85, 0.86, 0.88), 0.0, 0.8)

def put(o, m):
    o.data.materials.append(m)
    for p in o.data.polygons: p.use_smooth = True
    return o

def limb(a, b, r, m=STEEL):
    a, b = Vector(a), Vector(b); d = b - a
    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=r, depth=d.length, location=(a + b) / 2)
    o = bpy.context.object; o.rotation_mode = "QUATERNION"; o.rotation_quaternion = Vector((0, 0, 1)).rotation_difference(d.normalized())
    return put(o, m)

def ball(c, r, s=(1, 1, 1), m=STEEL):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=r, location=c, segments=24, ring_count=12)
    o = bpy.context.object; o.scale = s; return put(o, m)

def box(c, s, m=STEEL, bev=0.12):
    bpy.ops.mesh.primitive_cube_add(location=c); o = bpy.context.object; o.scale = [v / 2 for v in s]
    bpy.ops.object.transform_apply(scale=True)
    md = o.modifiers.new("b", "BEVEL"); md.width = bev; md.segments = 3
    return put(o, m)

# figure: faces -x, seated, back to +x; y < 0 is the near side (camera at -y)
for y in (-0.62, 0.62):
    box((-3.35, y, 0.3), (1.7, 0.75, 0.6))                        # foot
    limb((-2.9, y, 0.6), (-2.9, y, 4.55), 0.4)                    # shin
    ball((-2.9, y, 4.75), 0.5)                                    # knee
    limb((-2.9, y, 4.85), (0.4, y, 5.0), 0.55)                    # thigh
box((0.55, 0, 5.05), (1.6, 2.1, 1.0))                             # hips
box((0.55, 0, 6.8), (1.7, 2.2, 2.6), bev=0.35)                    # chest
box((0.5, 0, 8.15), (1.4, 2.6, 0.5), bev=0.2)                     # shoulder yoke
limb((0.35, 0, 8.3), (0.25, 0, 8.85), 0.28)                       # neck
ball((0.2, 0, 9.35), 0.55, (0.9, 0.8, 1.05))                      # head
for y in (-1.25, 1.25):
    ball((0.45, y, 7.95), 0.5)                                    # shoulder
    limb((0.45, y, 7.9), (0.15, y, 5.95), 0.33)                   # upper arm
    limb((0.15, y, 5.95), (-2.45, y * 0.75, 5.55), 0.3)           # forearm on the thigh
    box((-2.85, y * 0.72, 5.45), (0.8, 0.45, 0.35))               # hand on the knee
bpy.ops.mesh.primitive_torus_add(major_radius=1.25, minor_radius=0.07, location=(0.85, 0, 9.35), rotation=(0, math.radians(90), math.radians(28)))
put(bpy.context.object, STEEL)                                    # halo behind the head
box((1.2, 0, 4.15), (3.2, 3.6, 1.0), ROCK, 0.3)                   # the ledge it sits on

# the peak: a displaced cone, its left slope touching the back
bpy.ops.mesh.primitive_cone_add(vertices=96, radius1=11.5, depth=13.5, location=(7.3, 4.0, 6.75))
pk = bpy.context.object
sub = pk.modifiers.new("s", "SUBSURF"); sub.levels = 4; sub.subdivision_type = "SIMPLE"
tx = bpy.data.textures.new("rk", "VORONOI"); tx.noise_scale = 1.6
dp = pk.modifiers.new("d", "DISPLACE"); dp.texture = tx; dp.strength = 0.9
put(pk, ROCK)
bpy.ops.mesh.primitive_plane_add(size=400, location=(0, 0, 0)); put(bpy.context.object, SNOW)

w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.62, 0.64, 0.68, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 1.0
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(50), math.radians(-25), math.radians(-30)))
bpy.context.object.data.energy = 2.0; bpy.context.object.data.angle = math.radians(20)

bpy.ops.object.camera_add(location=(4.0, -85, 2.0), rotation=(math.radians(93.6), 0, 0))
cam = bpy.context.object; cam.data.lens = 88; sc.camera = cam
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "Standard"
sc.render.resolution_x, sc.render.resolution_y = 1344, 768
sc.render.filepath = out; bpy.ops.render.render(write_still=True)
