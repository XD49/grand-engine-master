# SUIT-WRINKLE-1 renders, second round: as render_wrinkle1.py on the suit with the full-length zip (paint_undersuit8.py textures +
# zip_tab_wr1.py slider/tab), plus zipper close-ups (front and 3/4, chin to belt; collar front) and the collar checks with the
# balaclava tucked: head turned 60 with a nod, and looking up.
# Run: blender -b art-out/body-own-1/wr1/Suit_wr1_zip.blend -P render_wrinkle2.py -- <wr1 work folder>
import bpy, sys, os, math
from mathutils import Vector as V, Matrix
WK = sys.argv[sys.argv.index("--") + 1:][0]; OUT = WK + "/" + os.environ.get("WR_OUT", "r3"); os.makedirs(OUT, exist_ok=True)
HERE = os.path.dirname(os.path.abspath(__file__)); CH = os.path.abspath(HERE + "/../../../..") + "/ArtSource/Characters/BaseMesh/v03/mixamo/Rifle_Pack_49"
US6 = "D:/Game Dev/art-out/body-own-1/us6"
VARS = {"before": (US6 + "/tex", 0.), "a256": (US6 + "/tex_wr1c_256", 1.), "a512": (US6 + "/tex_wr1c_512", 1.)}
TILE = 24.6; WEAVE = .5
sc = bpy.context.scene; ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE")
bpy.data.objects["PL_UnderHead"].hide_render = True
# ---- suit material: main normal + tiling weave detail normal (whiteout blend: xy add, z multiply)
m = bpy.data.materials["PL_UnderSuit"]; nt = m.node_tree; N = nt.nodes; L = nt.links
tA, tN, tMS, tT = N["Image Texture"], N["Image Texture.001"], N["Image Texture.002"], N["Image Texture.003"]; nm = N["Normal Map"]
uv = N.new("ShaderNodeUVMap"); mp = N.new("ShaderNodeMapping"); mp.inputs["Scale"].default_value = (TILE, TILE, 1)
td = N.new("ShaderNodeTexImage"); td.image = bpy.data.images.load(WK + "/tex/PL_SuitWeave_DN.png"); td.image.colorspace_settings.name = "Non-Color"
L.new(uv.outputs["UV"], mp.inputs["Vector"]); L.new(mp.outputs["Vector"], td.inputs["Vector"])
def vm(op, a, b=None, s=None):
    n = N.new("ShaderNodeVectorMath"); n.operation = op; L.new(a, n.inputs[0])
    if b is not None:
        if isinstance(b, tuple): n.inputs[1].default_value = b
        else: L.new(b, n.inputs[1])
    if s is not None: n.inputs[3].default_value = s
    return n.outputs[0]
a = vm("MULTIPLY_ADD", tN.outputs["Color"], (2, 2, 2)); N[a.node.name].inputs[2].default_value = (-1, -1, -1)
b = vm("MULTIPLY_ADD", td.outputs["Color"], (2, 2, 2)); N[b.node.name].inputs[2].default_value = (-1, -1, -1)
wk = N.new("ShaderNodeCombineXYZ"); wk.inputs[0].default_value = wk.inputs[1].default_value = 0; wk.inputs[2].default_value = 1   # weave weight as a vector (x, y scaled; z = 1)
sA = N.new("ShaderNodeSeparateXYZ"); sB = N.new("ShaderNodeSeparateXYZ"); L.new(a, sA.inputs[0]); L.new(b, sB.inputs[0])
def mathn(op, x, y):
    n = N.new("ShaderNodeMath"); n.operation = op
    for i, v in enumerate((x, y)):
        if isinstance(v, float): n.inputs[i].default_value = v
        else: L.new(v, n.inputs[i])
    return n
kx = mathn("MULTIPLY", sB.outputs[0], WEAVE); ky = mathn("MULTIPLY", sB.outputs[1], WEAVE)
cx = mathn("ADD", sA.outputs[0], kx.outputs[0]); cy = mathn("ADD", sA.outputs[1], ky.outputs[0])
cmb = N.new("ShaderNodeCombineXYZ"); L.new(cx.outputs[0], cmb.inputs[0]); L.new(cy.outputs[0], cmb.inputs[1]); L.new(sA.outputs[2], cmb.inputs[2])
nrm = vm("NORMALIZE", cmb.outputs[0]); col = vm("MULTIPLY_ADD", nrm, (.5, .5, .5)); N[col.node.name].inputs[2].default_value = (.5, .5, .5)
L.new(col, nm.inputs["Color"])
def variant(k):
    d, w = VARS[k]
    for node, s, cs in ((tA, "A", "sRGB"), (tN, "N", "Non-Color"), (tMS, "MS", "Non-Color"), (tT, "T", "Non-Color")):
        node.image = bpy.data.images.load(f"{d}/PL_UnderSuit_{s}.png", check_existing=True); node.image.colorspace_settings.name = cs
    kx.inputs[1].default_value = ky.inputs[1].default_value = WEAVE * w
ORANGE = (.86, .30, .05); SLATE = (.22, .27, .33)
def tint(suit):
    for mm in bpy.data.materials:
        if mm.node_tree:
            for nd in mm.node_tree.nodes:
                if nd.type == "MIX" and nd.blend_type == "MULTIPLY": nd.inputs["B"].default_value = (*[c * 2 for c in suit], 1)
# ---- poses from the real clips
def clip(f):
    old = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f"{CH}/{f}.fbx"); new = [o for o in bpy.data.objects if o not in old]
    act = next(o for o in new if o.type == "ARMATURE").animation_data.action
    for o in new: bpy.data.objects.remove(o)
    for ly in getattr(act, "layers", []):
        for st in ly.strips:
            for cb in st.channelbags:
                for fc in [fc for fc in cb.fcurves if fc.data_path.endswith(".scale")]: cb.fcurves.remove(fc)
    return act
CLIPS = {"idle": clip("idle"), "crouch": clip("idle crouching aiming"), "run": clip("run forward")}
def pose(k, t=.1):
    act = CLIPS[k]; ARM.animation_data_create(); ARM.animation_data.action = act; ARM.animation_data.action_slot = act.slots[0]
    r0, r1 = act.frame_range; sc.frame_set(int(r0 + (r1 - r0) * t)); bpy.context.view_layer.update()
    h = ARM.matrix_world @ ARM.pose.bones["mixamorig:Hips"].head; return h
def jp(b): return ARM.matrix_world @ ARM.pose.bones["mixamorig:" + b].head
from mathutils import Vector as V, Matrix
def turn(bone, axis, deg):
    if ARM.animation_data: ARM.animation_data.action = None
    pb = ARM.pose.bones[bone]; ax = (ARM.matrix_world.to_3x3().inverted() @ V(axis)).normalized(); h = pb.head.copy()
    pb.matrix = Matrix.Translation(h) @ Matrix.Rotation(math.radians(deg), 4, ax) @ Matrix.Translation(-h) @ pb.matrix; bpy.context.view_layer.update()
def rest():
    if ARM.animation_data: ARM.animation_data.action = None
    for pb in ARM.pose.bones: pb.matrix_basis = Matrix()
    bpy.context.view_layer.update()
def idle():
    for side, sg in (("Left", 1), ("Right", -1)):
        turn(f"mixamorig:{side}Arm", (0, 1, 0), 74 * sg); turn(f"mixamorig:{side}Arm", (1, 0, 0), -8); turn(f"mixamorig:{side}ForeArm", (1, 0, 0), -18)
# ---- studio
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 48; sc.view_settings.view_transform = "Standard"
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; bgn = w.node_tree.nodes["Background"]; bgn.inputs[0].default_value = (.36, .365, .38, 1)
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.6; l.data.angle = .5; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l)
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
def shot(name, t, az, osz, rx, ry, el=.10):
    cam.data.type = "ORTHO"; a = math.radians(az); d = V((math.sin(a), -math.cos(a), el)).normalized(); cam.location = V(t) + d * 8; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cam.data.ortho_scale = osz
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
tint(ORANGE)
for k in VARS:
    variant(k)
    h = pose("idle"); c = (h.x, h.y, .90)
    for nm_, az in (("f", 0), ("b", 180), ("q", 35)): shot(f"{k}_{nm_}", c, az, 1.95, 560, 1000, .05)
    h = pose("crouch", .3); shot(f"{k}_crouch", (h.x, h.y, h.z - .1), 35, 1.6, 800, 900, .05)
    e = jp("LeftForeArm"); shot(f"{k}_elbow", e, 20, .34, 560, 560, .25); e = jp("RightForeArm"); shot(f"{k}_elbowR", e, -30, .34, 560, 560, .25)
    kn = jp("LeftLeg"); shot(f"{k}_kneepit", kn, 165, .40, 560, 560, .05); kn = jp("RightLeg"); shot(f"{k}_knee", kn, 10, .40, 560, 560, .10)
    wa = jp("Spine"); shot(f"{k}_waist", (wa.x, wa.y, wa.z - .05), 20, .50, 560, 560, .05); shot(f"{k}_back", (jp("Spine2").x, jp("Spine2").y, jp("Spine2").z), 180, .55, 560, 560, .05)
    h = pose("run", .25); shot(f"{k}_run", (h.x, h.y, .92), 90, 1.95, 700, 1000, .05)
    rest(); idle(); shot(f"{k}_zipf", (0, -.1, 1.25), 0, .72, 540, 800, .05); shot(f"{k}_zipq", (0, -.1, 1.25), 35, .72, 540, 800, .08)
    shot(f"{k}_collar", (0, -.09, 1.53), 0, .16, 600, 600, .05); shot(f"{k}_collarq", (0, -.09, 1.53), 30, .17, 600, 600, .10)
    turn("mixamorig:Neck", (0, 0, 1), 25); turn("mixamorig:Head", (0, 0, 1), 35); turn("mixamorig:Head", (1, 0, 0), 15)
    shot(f"{k}_turn", (0, -.05, 1.56), 20, .30, 600, 600, .10); shot(f"{k}_turnq", (0, -.05, 1.56), 60, .30, 600, 600, .10)
    rest(); idle(); turn("mixamorig:Neck", (1, 0, 0), -12); turn("mixamorig:Head", (1, 0, 0), -30)
    shot(f"{k}_up", (0, -.05, 1.56), 15, .30, 600, 600, .02); rest()
# ---- game distance, white day + fog (as MASK-3d)
bgn.inputs[0].default_value = (.80, .83, .88, 1); bgn.inputs[1].default_value = 1.0
bpy.ops.mesh.primitive_cube_add(size=300, location=(0, 0, 0)); fb = bpy.context.active_object; fm = bpy.data.materials.new("fog"); fm.use_nodes = True; fn = fm.node_tree.nodes; fn.remove(fn["Principled BSDF"])
vol = fn.new("ShaderNodeVolumePrincipled"); vol.inputs["Density"].default_value = .02; vol.inputs["Color"].default_value = (.86, .89, .94, 1); vol.inputs["Emission Color"].default_value = (.86, .89, .94, 1); vol.inputs["Emission Strength"].default_value = .008
fm.node_tree.links.new(vol.outputs[0], fn["Material Output"].inputs["Volume"]); fb.data.materials.append(fm)
bpy.ops.mesh.primitive_plane_add(size=300, location=(0, 0, 0)); gp = bpy.context.active_object; gm = bpy.data.materials.new("snow"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.82, .85, .9, 1); gm.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = .9; gp.data.materials.append(gm)
l.data.energy = 2.2; sc.eevee.volumetric_end = 160
def game(name, az, tgt=(0, 0, 1.28), dist=3.9):
    cam.data.type = "PERSP"; cam.data.sensor_fit = "HORIZONTAL"; cam.data.angle = math.radians(70); a = math.radians(az)
    cam.location = V((math.sin(a) * dist, -math.cos(a) * dist, 1.95)); cam.rotation_euler = (V(tgt) - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.resolution_x, sc.render.resolution_y = 1920, 1080; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
for cn, cc in (("or", ORANGE), ("sl", SLATE)):
    tint(cc)
    for k in VARS:
        variant(k); pose("run", .25); game(f"{k}_game_{cn}", 180); pose("idle"); game(f"{k}_gameq_{cn}", 150)
print("WRINKLE RENDER DONE")
