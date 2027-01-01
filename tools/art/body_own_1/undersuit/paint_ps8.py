# UNDER-8 (2027-01-01): face 5 the PS2 way at 256 px (~475 px/m), smooth filter, director picked the PS2 smooth gradient (UNDER-7 A).
# Own rules, no photo skin, no AI: smooth light gradient (no AO, so the old-face wrinkles do not print), DESIGNED shadow shapes placed
# from face landmarks (brow, nose, cheekbone, upper lip, under the lower lip, jaw), real small eyes (sclera, dark iris, lid line),
# dark hair, calm neutral mouth. Renders: close-ups, and the full body in an idle pose (arms down) at the CAM-1 distance in fog,
# beside UNDER-7's 128 px (tex_ps2) for comparison.
#   blender -b <work>/UnderSuit_v06_faces.blend -P paint_ps8.py -- <work> <out>
import bpy, sys, os, json, math
import numpy as np
from mathutils import Vector as V
W, OUT = sys.argv[sys.argv.index("--") + 1:][:2]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; dg = bpy.context.evaluated_depsgraph_get()
ho = bpy.data.objects["PL_UnderHead"]
for kb in ho.data.shape_keys.key_blocks[1:]: kb.value = 1. if kb.name == "face_old" else 0.
dg.update()
me_b = bpy.data.meshes.new_from_object(ho.evaluated_get(dg)); bk = bpy.data.objects.new("bk", me_b); bk.matrix_world = ho.matrix_world.copy(); sc.collection.objects.link(bk)
INFO = json.load(open(W + "/head_info.json"))["eyes"]; P = np.array([bk.matrix_world @ v.co for v in me_b.vertices])
EYES = []
for g in ("joint-l-eye", "joint-r-eye"):
    c = np.array(INFO[g])
    for _ in range(3): c = P[np.linalg.norm(P - c, axis=1) < .016].mean(0)
    EYES.append(c)
print("EYES", [e.round(4) for e in EYES])
# ---- bake
hidden = [o for o in sc.objects if o is not bk and not o.hide_render]
for o in hidden: o.hide_render = True
sc.render.engine = "CYCLES"; sc.cycles.samples = 64; sc.cycles.device = "CPU"
mat = bpy.data.materials.new("bake"); mat.use_nodes = True; nt = mat.node_tree; nt.nodes.clear()
geo = nt.nodes.new("ShaderNodeNewGeometry"); em = nt.nodes.new("ShaderNodeEmission"); out = nt.nodes.new("ShaderNodeOutputMaterial"); tex = nt.nodes.new("ShaderNodeTexImage")
nt.links.new(em.outputs[0], out.inputs[0]); me_b.materials.clear(); me_b.materials.append(mat); nt.nodes.active = tex
bpy.ops.object.select_all(action="DESELECT"); bk.select_set(True); bpy.context.view_layer.objects.active = bk
def bake(kind, res, margin):
    im = bpy.data.images.new(f"b_{kind}_{res}", res, res, float_buffer=True); tex.image = im
    if kind in ("pos", "nor"):
        nt.links.new(geo.outputs["Position" if kind == "pos" else "Normal"], em.inputs[0]); bpy.ops.object.bake(type="EMIT", margin=margin, margin_type="EXTEND")
    else: bpy.ops.object.bake(type="AO", margin=margin, margin_type="EXTEND")
    a = np.array(im.pixels[:], np.float32).reshape(res, res, 4)[..., :3]; return a
B = {}
for res, mg in ((256, 6),):
    B[res] = {k: bake(k, res, mg) for k in ("pos", "nor", "ao")}
    cov = bpy.data.images.new(f"cov{res}", res, res); tex.image = cov                                       # texels that belong to a face (no margin): for the report only
for o in hidden: o.hide_render = False
# ---- paint rules
def sm(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def blob(dx, dz, rx, rz, soft=.5):                                       # soft ellipse, 1 inside
    r = np.sqrt((dx / rx) ** 2 + (dz / rz) ** 2); return 1 - sm(1 - soft, 1, r)
def seg(px, pz, a, b):                                                   # distance to segment a-b in (x, z)
    ax, az = a; bx, bz = b; vx, vz = bx - ax, bz - az; t = np.clip(((px - ax) * vx + (pz - az) * vz) / (vx * vx + vz * vz), 0, 1)
    return np.hypot(px - ax - t * vx, pz - az - t * vz)
def paint(res):
    p, n = B[res]["pos"], B[res]["nor"]
    n = n / np.maximum(np.linalg.norm(n, axis=-1, keepdims=True), 1e-6); x, y, z = p[..., 0], p[..., 1], p[..., 2]; ax_ = np.abs(x)
    EX = abs(EYES[0][0]); EZ = (EYES[0][2] + EYES[1][2]) / 2; EY = EYES[0][1]
    front = sm(-.05, .35, -n[..., 1])                                    # 1 on the face front
    # landmarks from our own head
    Pv = P[np.abs(P[:, 0]) < .006]
    nose = Pv[(Pv[:, 2] < EZ - .01) & (Pv[:, 2] > EZ - .07)]; NT = nose[np.argmin(nose[:, 1])]; NZ = NT[2]
    lipv = Pv[(Pv[:, 2] < NZ - .012) & (Pv[:, 2] > NZ - .05)]; MZ = lipv[np.argmax(lipv[:, 1])][2]   # deepest point between the lips = the mouth line
    chin = Pv[(Pv[:, 2] < MZ - .01) & (Pv[:, 2] > MZ - .06)]; CZ = chin[np.argmin(chin[:, 1])][2]
    print("LANDMARKS eye z", round(EZ, 4), "nose tip z", round(NZ, 4), "mouth z", round(MZ, 4), "chin z", round(CZ, 4))
    # smooth light: soft top-front key, broad 3-tone ramp with soft steps (PS2 painted light, no AO)
    L = np.array([.2, -.8, .9]); L /= np.linalg.norm(L); d = np.clip((n @ L + .4) / 1.4, 0, 1)
    q = np.clip(np.floor(d * 3) / 2, 0, 1); d = .6 * d + .4 * (q + (d * 3 % 1 > .85) * (.5 * sm(.85, 1, d * 3 % 1)))
    shade = 1 - d                                                        # 0 lit .. 1 dark
    # designed shadow shapes (strength 0..1 added to shade)
    sh = np.zeros_like(x)
    sh += .35 * blob(ax_ - EX, z - (EZ + .007), .026, .006) * front                                          # under the brow ridge, over the eye
    sh += .30 * blob(ax_ - (EX - .016), z - (EZ + .001), .006, .010) * front                                  # inner eye corner by the nose bridge
    sh += .45 * blob(x, z - (NZ - .012), .013, .004) * front                                                   # under the nose
    sh += .22 * blob(x + .010, z - (NZ + .010), .005, .020) * front                                             # nose side away from the light
    sh += .16 * (1 - sm(.0, .016, seg(ax_, z, (EX + .028, EZ - .030), (EX - .002, EZ - .048)))) * front * (ax_ > .018)   # under the cheekbone
    sh += .20 * blob(x, z - (MZ + .0045), .020, .0035) * front                                                  # upper lip faces down
    sh += .38 * blob(x, z - (MZ - .016), .016, .004) * front                                                    # under the lower lip
    sh += .35 * sm(-.15, -.55, n[..., 2]) * (z < CZ + .01)                                                       # under the jaw
    sh += .15 * sm(.06, .085, ax_) * (z < EZ + .02)                                                              # side of the face turns away
    shade = np.clip(shade * .75 + sh, 0, 1)
    SK = np.array([[.90, .72, .60], [.80, .60, .49], [.62, .44, .36], [.44, .30, .26]])       # lit, mid, shadow, deep (warm, younger)
    k = shade * 3; i0 = np.clip(np.floor(k).astype(int), 0, 2); f = (k - i0)[..., None]; col = SK[i0] * (1 - f) + SK[i0 + 1] * f
    col += (np.array([.02, -.005, -.008]) * (blob(ax_ - .045, z - (NZ - .002), .018, .014) * front)[..., None])  # faint warm cheek
    # hair: dark, soft 3 mm hairline, a touch lighter on top
    hz = 1.760 - .050 * sm(-.09, .04, y) + .012 * sm(.04, .075, ax_) * (y < -.02)
    hair = sm(hz - .003, hz + .003, z) * (1 - sm(.066, .074, ax_) * (z < 1.735))
    HR = np.array([.19, .17, .16]) + np.array([.07, .065, .06]) * (d ** 2)[..., None]
    col = col * (1 - hair[..., None] * .92) + HR * (hair[..., None] * .92)
    # brows: short clean strokes, not bars
    ex = np.abs(ax_ - EX); bz = EZ + .0135 + .003 * (1 - (np.clip((ax_ - EX + .022) / .044, 0, 1) - .45) ** 2 * 4)
    bw = .0032 * (1 - .4 * np.clip((ax_ - EX) / .02, 0, 1))
    brow = (1 - sm(bw * .5, bw * 1.3, np.abs(z - bz))) * sm(EX - .023, EX - .019, ax_) * (1 - sm(EX + .017, EX + .022, ax_)) * (front > .3)   # soft edges, no stair steps
    col = col * (1 - .6 * brow[..., None]) + np.array([.20, .16, .14]) * (.6 * brow[..., None])
    # eyes: sclera, dark iris, lid line above, faint lower lid
    eye_d = np.minimum(*[np.linalg.norm(p - e, axis=-1) for e in EYES]); ball = eye_d < .0128
    near = np.where((np.linalg.norm(p - EYES[0], axis=-1) < np.linalg.norm(p - EYES[1], axis=-1))[..., None], EYES[0], EYES[1])
    rel = p - near; ir = np.hypot(rel[..., 0], rel[..., 2])
    col[ball] = np.array([.30, .23, .20]); col[ball & (rel[..., 1] < -.006) & (ir < .0095)] = np.array([.60, .56, .53])   # ball: shadowed, white only in the opening
    iris = ball & (rel[..., 1] < 0) & (ir < .0058); col[iris] = np.array([.16, .11, .09]); col[ball & (rel[..., 1] < 0) & (ir < .0025)] = np.array([.04, .035, .035])
    lid = ~ball & (eye_d < .0150) & (rel[..., 2] > -.002) & (front > .3); col[lid] = np.array([.16, .11, .10])
    low = ~ball & (eye_d < .0150) & (rel[..., 2] < -.003) & (front > .3); col[low] = col[low] * .88
    # mouth: calm, level, no down-turned corners
    lipU = (np.abs(x) < .021) & (z > MZ) & (z < MZ + .006 * (1 - (x / .022) ** 2).clip(0, 1)) & (front > .3)
    lipL = (np.abs(x) < .019) & (z < MZ) & (z > MZ - .008 * (1 - (x / .02) ** 2).clip(0, 1)) & (front > .3)
    col[lipU] = col[lipU] * np.array([.93, .82, .80]); col[lipL] = col[lipL] * np.array([1.0, .90, .87]) + .02
    up = blob(ax_ - .024, z - (MZ - .002), .006, .006) * (front > .3); col = col * (1 - .5 * up[..., None]) + col * 1.12 * (.5 * up[..., None])   # lift the mouth corners
    ml = (np.abs(x) < .018) & (np.abs(z - MZ) < .0010) & (front > .3); col[ml] = np.array([.36, .22, .20])
    return np.clip(col, 0, 1)
def save(col, res):
    d = f"{W}/tex_ps2h"; os.makedirs(d, exist_ok=True)
    def wr(name, arr, ch):
        im = bpy.data.images.new(name, res, res, alpha=ch == 4); a = np.ones((res, res, 4), np.float32); a[..., :arr.shape[-1]] = arr
        im.pixels[:] = a.ravel(); im.filepath_raw = f"{d}/{name}.png"; im.file_format = "PNG"; im.save()
    wr("PL_UnderHead_A", col.astype(np.float32), 3); wr("PL_UnderHead_N", np.tile([.5, .5, 1.], (res, res, 1)).astype(np.float32), 3)
    ms = np.zeros((res, res, 4), np.float32); ms[..., 3] = .35; wr("PL_UnderHead_MS", ms, 4); wr("PL_UnderHead_T", np.zeros((res, res, 3), np.float32), 3)
save(paint(256), 256)
bpy.data.objects.remove(bk)
# ---- idle pose: upper arms down ~75 deg, a little forward, elbows bent a little (pose only, skeleton untouched)
from mathutils import Matrix
ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE")
def turn(bone, axis, deg):
    pb = ARM.pose.bones[bone]; ax = (ARM.matrix_world.to_3x3().inverted() @ V(axis)).normalized(); h = pb.head.copy()
    pb.matrix = Matrix.Translation(h) @ Matrix.Rotation(math.radians(deg), 4, ax) @ Matrix.Translation(-h) @ pb.matrix; bpy.context.view_layer.update()
def idle():
    for side, sg in (("Left", 1), ("Right", -1)):
        turn(f"mixamorig:{side}Arm", (0, 1, 0), 74 * sg); turn(f"mixamorig:{side}Arm", (1, 0, 0), -8)
        turn(f"mixamorig:{side}ForeArm", (1, 0, 0), -18)
# ---- renders
IMG = [im for im in bpy.data.images if "/tex/PL_UnderHead_" in im.filepath.replace("\\", "/")]
NODES = [nd for m in bpy.data.materials if m.node_tree for nd in m.node_tree.nodes if nd.type == "TEX_IMAGE" and nd.image in IMG]
TN = [nd for m in bpy.data.materials if m.node_tree for nd in m.node_tree.nodes if nd.type == "MIX" and nd.blend_type == "MULTIPLY"]
for nd in TN: nd.inputs["B"].default_value = (.86 * 2, .30 * 2, .05 * 2, 1)                            # orange suit
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 48; sc.view_settings.view_transform = "Standard"
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.36, .365, .38, 1)
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.6; l.data.angle = .5; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l)
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
def shot(name, t, az, osz, rx, ry, el=.18):
    cam.data.type = "ORTHO"; a = math.radians(az); d = V((math.sin(a), -math.cos(a), el)).normalized(); cam.location = V(t) + d * 8; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cam.data.ortho_scale = osz
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
def game(name, az):                                     # CAM-1 moving: 70 deg horizontal, body ~57% of the frame height, camera a little above head height, pitched ~11 deg down
    cam.data.type = "PERSP"; cam.data.sensor_fit = "HORIZONTAL"; cam.data.angle = math.radians(70); a = math.radians(az)
    dist = 3.9; cam.location = V((math.sin(a) * dist, -math.cos(a) * dist, 1.95)); tgt = V((0, 0, 1.28)); cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.resolution_x, sc.render.resolution_y = 1920, 1080; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
for way, td, interp in (("A128", "tex_ps2", "Linear"), ("H256", "tex_ps2h", "Linear")):
    for im in IMG: im.filepath = im.filepath.replace("\\", "/").split("/tex")[0] + f"/{td}/" + os.path.basename(im.filepath.replace("\\", "/")); im.reload()
    for nd in NODES: nd.interpolation = interp
    shot(f"{way}_headf", (0, -.07, 1.655), 0, .32, 640, 640, .02); shot(f"{way}_headq", (0, -.07, 1.655), 35, .32, 640, 640, .05)
idle()
# white day + fog for the game-distance shots
w.node_tree.nodes["Background"].inputs[0].default_value = (.80, .83, .88, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 1.0
bpy.ops.mesh.primitive_cube_add(size=300, location=(0, 0, 0)); fb = bpy.context.active_object; fm = bpy.data.materials.new("fog"); fm.use_nodes = True; fn = fm.node_tree.nodes; fn.remove(fn["Principled BSDF"])
vol = fn.new("ShaderNodeVolumePrincipled"); vol.inputs["Density"].default_value = .02; vol.inputs["Color"].default_value = (.86, .89, .94, 1); vol.inputs["Absorption Color"].default_value = (1, 1, 1, 1); vol.inputs["Emission Color"].default_value = (.86, .89, .94, 1); vol.inputs["Emission Strength"].default_value = .008   # lit white fog
fm.node_tree.links.new(vol.outputs[0], fn["Material Output"].inputs["Volume"]); fb.data.materials.append(fm)   # fog in a box: a world volume absorbs all world light in Eevee
bpy.ops.mesh.primitive_plane_add(size=300, location=(0, 0, 0)); gp = bpy.context.active_object; gm = bpy.data.materials.new("snow"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.82, .85, .9, 1); gm.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = .9; gp.data.materials.append(gm)
l.data.energy = 2.2; sc.eevee.volumetric_end = 160
for way, td, interp in (("A128", "tex_ps2", "Linear"), ("H256", "tex_ps2h", "Linear")):
    for im in IMG: im.filepath = im.filepath.replace("\\", "/").split("/tex")[0] + f"/{td}/" + os.path.basename(im.filepath.replace("\\", "/")); im.reload()
    for nd in NODES: nd.interpolation = interp
    game(f"{way}_game_front", 25)
print("PS8 DONE")
