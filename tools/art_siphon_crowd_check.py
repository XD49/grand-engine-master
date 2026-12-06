# Crowd + game-camera check: N posed copies of the rigid Siphon on a snow floor, seen from a third-person camera.
# blender -b <rigid blend> --python this -- <out png> [count=24] [height m=1.7]
import bpy, sys, math, random
from mathutils import Vector, Matrix
a = sys.argv[sys.argv.index("--") + 1:]; out = a[0]; CNT = int(a[1]) if len(a) > 1 else 24; H = float(a[2]) if len(a) > 2 else 1.7
sc = bpy.context.scene; src = [o for o in bpy.data.objects if o.type == 'MESH']
sc.frame_set(1); bpy.context.view_layer.update()
pts = [o.matrix_world @ Vector(c) for o in src for c in o.bound_box]
z0 = min(p.z for p in pts); k = H / (max(p.z for p in pts) - z0)
col = bpy.data.collections.new("crowd"); sc.collection.children.link(col)
random.seed(4); tris = 0
# two groups rushing toward the camera side (model faces +x), carriers going back the other way
spots = []
for i in range(CNT):
    g = i % 2; carry = i >= CNT - 6
    x = random.uniform(6, 26) if not carry else random.uniform(10, 24); y = random.uniform(-7, -1) if g == 0 else random.uniform(1.5, 8)
    spots.append((x, y, carry))
for x, y, carry in spots:
    fr = random.randint(76, 99) if carry else random.randint(1, 24)
    sc.frame_set(fr); bpy.context.view_layer.update()
    yaw = (0 if carry else math.pi) + random.uniform(-0.25, 0.25)        # raiders run at -x (toward the camera), carriers flee
    T = Matrix.Translation((x, y, 0)) @ Matrix.Rotation(yaw, 4, 'Z') @ Matrix.Scale(k, 4) @ Matrix.Translation((0, 0, -z0))
    for o in src:
        c = bpy.data.objects.new("c", o.data); col.objects.link(c); c.matrix_world = T @ o.matrix_world
        tris += sum(len(p.vertices) - 2 for p in o.data.polygons)
for o in src: o.hide_render = True
print("CROWD", CNT, "tris", tris)
def mat(n, c, r=0.8):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r; return m
bpy.ops.mesh.primitive_plane_add(size=400); bpy.context.object.data.materials.append(mat("snow", (0.55, 0.58, 0.62)))
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 0.9)); m = bpy.context.object; m.scale = (0.35, 0.5, 1.8); m.data.materials.append(mat("master", (0.5, 0.3, 0.12)))   # the Master, 1.8 m stand-in
w = sc.world or bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.42, 0.46, 0.52, 1); bg.inputs[1].default_value = 0.9
for o in [o for o in bpy.data.objects if o.type == 'LIGHT']: o.data.energy = 2.2
cam = bpy.data.objects.new("gamecam", bpy.data.cameras.new("gamecam")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.lens_unit = 'FOV'; cam.data.angle = math.radians(60); cam.location = (-5.5, 0.9, 3.2)
d = Vector((6, 0, 1.0)) - cam.location; cam.rotation_euler = d.to_track_quat('-Z', 'Y').to_euler()
sc.render.resolution_x, sc.render.resolution_y = 1280, 720; sc.render.filepath = out
bpy.ops.render.render(write_still=True)
