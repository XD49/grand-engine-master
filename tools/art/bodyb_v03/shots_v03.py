# CHAR-COAT-1 review shots: textured body, day light, back close-ups in poses + game follow camera + front (strap runs).
# usage: blender -b --python shots_v03.py -- <blend> <outdir> <tag> [pack]   (pack = v10b plate-size stand-in on the Chest bone)
import bpy, os, math, sys
from mathutils import Vector, Matrix
a = sys.argv[sys.argv.index("--") + 1:]; BL, OUT, TAG = a[:3]; PACK = "pack" in a[3:]
bpy.ops.wm.open_mainfile(filepath=BL)
sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "AgX"
arm = bpy.data.objects["Armature"]; arm.animation_data_clear() if arm.animation_data else None
for o in bpy.data.objects:
    if o.name.startswith("Pack_A2b"): o.hide_render = True
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]
bg.inputs["Color"].default_value = (0.62, 0.65, 0.7, 1); bg.inputs["Strength"].default_value = 0.9
sun = bpy.data.objects.new("S", bpy.data.lights.new("S", "SUN")); sc.collection.objects.link(sun); sun.data.energy = 2.0
sun.rotation_euler = (math.radians(55), 0, math.radians(150))
g = bpy.data.meshes.new("G"); g.from_pydata([(-20, -20, 0), (20, -20, 0), (20, 20, 0), (-20, 20, 0)], [], [(0, 1, 2, 3)]); go = bpy.data.objects.new("G", g); sc.collection.objects.link(go)
sm = bpy.data.materials.new("snow"); sm.use_nodes = True; sm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.75, 0.77, 0.8, 1); g.materials.append(sm)
cam = bpy.data.objects.new("C", bpy.data.cameras.new("C")); sc.collection.objects.link(cam); sc.camera = cam
if PACK:
    st = bpy.data.materials.new("pk"); st.use_nodes = True; b = st.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (0.06, 0.06, 0.062, 1); b.inputs["Metallic"].default_value = 0.6; b.inputs["Roughness"].default_value = 0.55
    bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0.135, 1.15)); pk = bpy.context.object; pk.scale = (0.28, 0.05, 0.36); pk.data.materials.append(st)
    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.11, depth=0.06, location=(0, 0.17, 1.15), rotation=(math.pi / 2, 0, 0)); ck = bpy.context.object; ck.data.materials.append(st)
    for o in (pk, ck):
        mw = o.matrix_world.copy(); o.parent = arm; o.parent_type = "BONE"; o.parent_bone = "Chest"; bpy.context.view_layer.update(); o.matrix_world = mw
def rest():
    for pb in arm.pose.bones: pb.matrix_basis = Matrix.Identity(4)
    bpy.context.view_layer.update()
def rot(n, axis, deg):
    pb = arm.pose.bones[n]; Mw = arm.matrix_world @ pb.matrix; h = Mw.translation
    R = Matrix.Translation(h) @ Matrix.Rotation(math.radians(deg), 4, axis) @ Matrix.Translation(-h)
    pb.matrix = arm.matrix_world.inverted() @ R @ Mw; bpy.context.view_layer.update()
X, Z = "X", "Z"
def pose(name):
    rest()
    if name == "walk":
        rot("Spine", Z, 6); rot("Left_UpperArm", X, -30); rot("Right_UpperArm", X, 30); rot("Left_LowerArm", X, -20)
        rot("Left_UpperLeg", X, -25); rot("Right_UpperLeg", X, 18); rot("Right_LowerLeg", X, 25)
    if name == "run":
        rot("Spine", X, 12); rot("Chest", Z, 10); rot("Left_UpperArm", X, -55); rot("Right_UpperArm", X, 50); rot("Left_LowerArm", X, -75); rot("Right_LowerArm", X, -60)
        rot("Left_UpperLeg", X, -45); rot("Left_LowerLeg", X, 40); rot("Right_UpperLeg", X, 30); rot("Right_LowerLeg", X, 60)
    if name == "arms_up":
        rot("Left_UpperArm", X, -85); rot("Right_UpperArm", X, -85); rot("Left_LowerArm", X, -30); rot("Right_LowerArm", X, -30)
    if name == "reach":
        rot("Chest", Z, -15); rot("Left_UpperArm", X, -60); rot("Left_UpperArm", Z, -45); rot("Left_LowerArm", X, -40); rot("Right_UpperArm", X, 35)
def shoot(fn, loc, tgt, lens, res):
    sc.render.resolution_x, sc.render.resolution_y = res; cam.location = loc; cam.data.sensor_fit = "VERTICAL"; cam.data.angle_y = math.radians(lens)
    cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = os.path.join(OUT, f"{TAG}_{fn}.png"); bpy.ops.render.render(write_still=True)
for p in ("rest", "walk", "run", "arms_up", "reach"):
    pose(p); shoot(f"close_{p}", (0.25, 1.45, 1.5), (0, 0, 1.22), 40, (420, 520))
pose("rest"); shoot("game", (0.35, 3.2, 2.1), (0.15, 0, 1.15), 32, (640, 360))
pose("run"); shoot("game_run", (0.35, 3.2, 2.1), (0.15, 0, 1.15), 32, (640, 360))
pose("rest"); shoot("front", (0.35, -1.6, 1.5), (0, 0, 1.3), 40, (420, 520))
shoot("side", (1.4, 0.6, 1.45), (0, 0, 1.25), 40, (420, 520))
print("SHOTS DONE")
