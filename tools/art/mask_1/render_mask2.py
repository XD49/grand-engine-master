# MASK-2 renders: knit balaclava, collar joins a/b/c (suit tint, o) and a dark knit (d) for comparison: head close, join close rows,
# turned 60 + nod, looking up, game distance behind + 3/4 behind in the white day with fog.
# Was MASK-1 renders: per option close front / 3/4 / side / back / back 3/4, a turned + nodded head (collar check),
# and game distance from behind and 3/4 behind in the approved look (white day, fog). Eevee.
# Run: blender -b <work>/Mask1_options.blend -P render_mask1.py -- <work> [A,B,C]
import bpy, sys, os, math
from mathutils import Vector as V, Matrix
args = sys.argv[sys.argv.index("--") + 1:]; WK = args[0]; OPTS = (args[1] if len(args) > 1 else "ao,bo,co,ad,bd,cd").split(","); OUT = WK + "/r"; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE")
for m in bpy.data.materials:
    if m.node_tree:
        for nd in m.node_tree.nodes:
            if nd.type == "MIX" and nd.blend_type == "MULTIPLY": nd.inputs["B"].default_value = (.86 * 2, .30 * 2, .05 * 2, 1)   # orange suit
def turn(bone, axis, deg):
    pb = ARM.pose.bones[bone]; ax = (ARM.matrix_world.to_3x3().inverted() @ V(axis)).normalized(); h = pb.head.copy()
    pb.matrix = Matrix.Translation(h) @ Matrix.Rotation(math.radians(deg), 4, ax) @ Matrix.Translation(-h) @ pb.matrix; bpy.context.view_layer.update()
def rest():
    for pb in ARM.pose.bones: pb.matrix_basis = Matrix()
    bpy.context.view_layer.update()
def idle():
    for side, sg in (("Left", 1), ("Right", -1)):
        turn(f"mixamorig:{side}Arm", (0, 1, 0), 74 * sg); turn(f"mixamorig:{side}Arm", (1, 0, 0), -8); turn(f"mixamorig:{side}ForeArm", (1, 0, 0), -18)
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 48; sc.view_settings.view_transform = "Standard"
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; bgn = w.node_tree.nodes["Background"]; bgn.inputs[0].default_value = (.36, .365, .38, 1)
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.6; l.data.angle = .5; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l)
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
def shot(name, t, az, osz, rx, ry, el=.12):
    cam.data.type = "ORTHO"; a = math.radians(az); d = V((math.sin(a), -math.cos(a), el)).normalized(); cam.location = V(t) + d * 8; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cam.data.ortho_scale = osz
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
def game(name, az):
    cam.data.type = "PERSP"; cam.data.sensor_fit = "HORIZONTAL"; cam.data.angle = math.radians(70); a = math.radians(az)
    dist = 3.9; cam.location = V((math.sin(a) * dist, -math.cos(a) * dist, 1.95)); tgt = V((0, 0, 1.28)); cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.resolution_x, sc.render.resolution_y = 1920, 1080; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
cols = {k: bpy.data.collections.get(f"MASK_{k}") for k in "abc"}
HO = bpy.data.objects["PL_UnderHead"]; HO.hide_render = True          # knit covers everything: no skin drawn
TINT = {"o": (.86, .30, .05), "d": (.16, .165, .17)}
def only(var):
    k, tn = var[0], var[1]
    for kk, c in cols.items(): c.hide_render = kk != k
    m = bpy.data.objects[f"PL_Mask4{k}_Knit"].data.materials[0]
    for nd in m.node_tree.nodes:
        if nd.type == "MIX" and nd.blend_type == "MULTIPLY": nd.inputs["B"].default_value = (*[c * 2 for c in TINT[tn]], 1)
HEADC = (0, -.05, 1.67)
JC = (0, -.02, 1.625)
for k in OPTS:
    only(k); rest(); idle()
    if k[1] == "o":
        for nm, az, el in (("f", 0, .06), ("q", 35, .08), ("s", 90, .06), ("b", 180, .08)): shot(f"{k}_{nm}", HEADC, az, .40, 640, 640, el)
        for nm, az, el in (("jf", 0, .10), ("js", 90, .10), ("jb", 180, .14)): shot(f"{k}_{nm}", JC, az, .26, 640, 640, el)
        turn("mixamorig:Neck", (0, 0, 1), 25); turn("mixamorig:Head", (0, 0, 1), 35); turn("mixamorig:Head", (1, 0, 0), 15)
        shot(f"{k}_turn", (0, -.03, 1.63), 35, .36, 640, 640, .10); shot(f"{k}_turnb", (0, -.03, 1.63), 200, .36, 640, 640, .10)
        rest(); idle(); turn("mixamorig:Neck", (1, 0, 0), -12); turn("mixamorig:Head", (1, 0, 0), -30)
        shot(f"{k}_up", (0, -.03, 1.63), 60, .36, 640, 640, .02); shot(f"{k}_upb", (0, -.03, 1.63), 160, .36, 640, 640, .10)
        rest(); idle()
    else:
        shot(f"{k}_q", HEADC, 35, .40, 640, 640, .08); shot(f"{k}_b", HEADC, 180, .40, 640, 640, .08)
# game distance, white day + fog
bgn.inputs[0].default_value = (.80, .83, .88, 1); bgn.inputs[1].default_value = 1.0
bpy.ops.mesh.primitive_cube_add(size=300, location=(0, 0, 0)); fb = bpy.context.active_object; fm = bpy.data.materials.new("fog"); fm.use_nodes = True; fn = fm.node_tree.nodes; fn.remove(fn["Principled BSDF"])
vol = fn.new("ShaderNodeVolumePrincipled"); vol.inputs["Density"].default_value = .02; vol.inputs["Color"].default_value = (.86, .89, .94, 1); vol.inputs["Emission Color"].default_value = (.86, .89, .94, 1); vol.inputs["Emission Strength"].default_value = .008
fm.node_tree.links.new(vol.outputs[0], fn["Material Output"].inputs["Volume"]); fb.data.materials.append(fm)
bpy.ops.mesh.primitive_plane_add(size=300, location=(0, 0, 0)); gp = bpy.context.active_object; gm = bpy.data.materials.new("snow"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.82, .85, .9, 1); gm.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = .9; gp.data.materials.append(gm)
l.data.energy = 2.2; sc.eevee.volumetric_end = 160
for k in OPTS:
    only(k); game(f"{k}_game_b", 180); game(f"{k}_game_bq", 145)
print("RENDER DONE")
