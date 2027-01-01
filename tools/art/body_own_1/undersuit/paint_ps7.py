# UNDER-7: face 5 painted by hand-rules, no photo skin, no AI, two ways (director's PS1/PS2 method reference, method only):
#   A = PS2 way: 128 px head texture, smooth filtered; a few broad skin tones, shadows painted in under brow, nose, cheekbone
#       and lip (top-front light), no pores, small dark eyes.
#   B = PS1 way: 64 px head texture, point filtered; flat shapes: three skin tones, dark eye dashes in a dark socket band,
#       a brow line, a mouth line, two hair tones; no gradients.
# Method: bake world position, world normal and ambient occlusion of the face-5 head (shape key face_old) into its own UVs
# (Cycles for the bake only), then paint every texel by rules on those maps; then renders: head close-ups and the full body
# at the CAM-1 moving-camera distance (70 deg, body ~57% of the frame height), white day with fog.
#   blender -b <work>/UnderSuit_v06_faces.blend -P paint_ps7.py -- <work> <out>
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
for res, mg in ((128, 4), (64, 3)):
    B[res] = {k: bake(k, res, mg) for k in ("pos", "nor", "ao")}
    cov = bpy.data.images.new(f"cov{res}", res, res); tex.image = cov                                       # texels that belong to a face (no margin): for the report only
for o in hidden: o.hide_render = False
# ---- paint rules
def sm(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def paint(res, way):
    p, n, ao = B[res]["pos"], B[res]["nor"], B[res]["ao"][..., 0]
    n = n / np.maximum(np.linalg.norm(n, axis=-1, keepdims=True), 1e-6); x, y, z = p[..., 0], p[..., 1], p[..., 2]
    def blur(a, k=2):
        for _ in range(k): a = (a + np.roll(a, 1, 0) + np.roll(a, -1, 0) + np.roll(a, 1, 1) + np.roll(a, -1, 1)) / 5
        return a
    L = np.array([.15, -.75, 1.]); L /= np.linalg.norm(L); s = np.clip((n @ L + .35) / 1.1, 0, 1)             # painted-in top-front light
    ez = (EYES[0][2] + EYES[1][2]) / 2
    eye_d = np.minimum(*[np.linalg.norm(p - e, axis=-1) for e in EYES]); ex = np.abs(np.abs(x) - abs(EYES[0][0]))
    ball = eye_d < .0128
    front = n[..., 1] < -.25
    mzone = (np.abs(x) < .008) & (z > 1.600) & (z < 1.634) & front
    mz = z[mzone][np.argmin(ao[mzone])] if mzone.any() else 1.62
    print("MOUTH z", way, round(float(mz), 4))
    hair = (z > 1.762 - .055 * sm(-.09, .04, y)) & ~((np.abs(x) > .068) & (z < 1.73))
    bw = .008 if way == "A" else .013
    brow = front & (ex < .022) & (z > ez + .011 + .004 * (ex / .021) ** 2) & (z < ez + .011 + bw + .003 * (ex / .021) ** 2) & ~ball
    lip = front & (np.abs(x) < .025) & (np.abs(z - mz) < .0085 * (1 - (x / .027) ** 2).clip(.2, 1))
    mline = front & (np.abs(x) < .024) & (np.abs(z - mz) < (.0016 if way == "A" else .0035))
    SK = np.array([[.86, .67, .54], [.72, .53, .42], [.52, .37, .30], [.38, .26, .21]])                # light, mid, shadow, deep
    HR = np.array([[.48, .46, .44], [.33, .31, .30]])                                                    # face 5: short grey hair
    if way == "A":
        t = s * sm(.35, .85, ao) ** .6; q = np.floor(t * 4) / 3; t = .55 * t + .45 * np.clip(q, 0, 1)        # broad tones, soft edges
        t = np.clip(t * 1.05, 0, 1); k = (1 - t) * 2.2
        i0 = np.clip(np.floor(k).astype(int), 0, 2); f = (k - i0)[..., None]; col = SK[i0] * (1 - f) + SK[i0 + 1] * f
        sock = (eye_d < .024) & ~ball; col[sock] *= (.80 + .20 * sm(.014, .024, eye_d[sock]))[:, None]       # painted socket shadow
        col[hair] = col[hair] * .35 + (HR[0] * (.6 + .4 * s[hair, None])) * .65
        col[brow] = col[brow] * .45 + np.array([.30, .25, .22]) * .55
        col[lip] = col[lip] * np.array([.93, .80, .78])
        col[mline] = np.array([.30, .19, .17])
        lash = ~ball & (eye_d < .0150) & (z > ez - .001); col[lash] = col[lash] * .35 + np.array([.12, .09, .08]) * .65
        col[ball] = np.array([.24, .21, .19])
        iris = ball & (p[..., 1] < EYES[0][1] - .0105); col[iris] = np.array([.07, .06, .06])
    else:
        t = blur(s * (.75 + .25 * ao), 3); k = np.where(t > .50, 0, np.where(t > .28, 1, 2)); col = SK[k]
        col[hair] = HR[np.where(s[hair] > .5, 0, 1)]
        band = ~ball & front & (ex < .019) & (np.abs(z - ez) < .0085); col[band] = SK[2]
        col[hair | (front & (z > 1.748) & (np.abs(x) < .07))] = HR[1]
        col[brow] = np.array([.24, .19, .16]); col[lip] = SK[1] * np.array([.95, .80, .78]); col[mline] = np.array([.22, .14, .12])
        col[ball] = np.array([.10, .09, .09])
    return np.clip(col, 0, 1)
def save(col, res, way):
    d = f"{W}/tex_ps{way}"; os.makedirs(d, exist_ok=True)
    def wr(name, arr, ch):
        im = bpy.data.images.new(name, res, res, alpha=ch == 4); a = np.ones((res, res, 4), np.float32); a[..., :arr.shape[-1]] = arr
        im.pixels[:] = a.ravel(); im.filepath_raw = f"{d}/{name}.png"; im.file_format = "PNG"; im.save()
    wr("PL_UnderHead_A", col.astype(np.float32), 3)                                                     # byte image: pixels are sRGB as painted; wr("PL_UnderHead_N", np.tile([.5, .5, 1.], (res, res, 1)).astype(np.float32), 3)
    ms = np.zeros((res, res, 4), np.float32); ms[..., 3] = .35 if way == "2" else .25; wr("PL_UnderHead_MS", ms, 4); wr("PL_UnderHead_T", np.zeros((res, res, 3), np.float32), 3)
save(paint(128, "A"), 128, "2"); save(paint(64, "B"), 64, "1")
bpy.data.objects.remove(bk)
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
for way, td, interp in (("A", "tex_ps2", "Linear"), ("B", "tex_ps1", "Closest")):
    for im in IMG: im.filepath = im.filepath.replace("\\", "/").split("/tex")[0] + f"/{td}/" + os.path.basename(im.filepath.replace("\\", "/")); im.reload()
    for nd in NODES: nd.interpolation = interp
    shot(f"{way}_headf", (0, -.07, 1.655), 0, .32, 640, 640, .02); shot(f"{way}_headq", (0, -.07, 1.655), 35, .32, 640, 640, .05)
# white day + fog for the game-distance shots
w.node_tree.nodes["Background"].inputs[0].default_value = (.80, .83, .88, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 1.0
bpy.ops.mesh.primitive_cube_add(size=300, location=(0, 0, 0)); fb = bpy.context.active_object; fm = bpy.data.materials.new("fog"); fm.use_nodes = True; fn = fm.node_tree.nodes; fn.remove(fn["Principled BSDF"])
vol = fn.new("ShaderNodeVolumePrincipled"); vol.inputs["Density"].default_value = .02; vol.inputs["Color"].default_value = (.86, .89, .94, 1); vol.inputs["Absorption Color"].default_value = (1, 1, 1, 1); vol.inputs["Emission Color"].default_value = (.86, .89, .94, 1); vol.inputs["Emission Strength"].default_value = .008   # lit white fog
fm.node_tree.links.new(vol.outputs[0], fn["Material Output"].inputs["Volume"]); fb.data.materials.append(fm)   # fog in a box: a world volume absorbs all world light in Eevee
bpy.ops.mesh.primitive_plane_add(size=300, location=(0, 0, 0)); gp = bpy.context.active_object; gm = bpy.data.materials.new("snow"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.82, .85, .9, 1); gm.node_tree.nodes["Principled BSDF"].inputs["Roughness"].default_value = .9; gp.data.materials.append(gm)
l.data.energy = 2.2; sc.eevee.volumetric_end = 160
for way, td, interp in (("A", "tex_ps2", "Linear"), ("B", "tex_ps1", "Closest")):
    for im in IMG: im.filepath = im.filepath.replace("\\", "/").split("/tex")[0] + f"/{td}/" + os.path.basename(im.filepath.replace("\\", "/")); im.reload()
    for nd in NODES: nd.interpolation = interp
    game(f"{way}_game_front", 25); game(f"{way}_game_back", 180 + 20)
print("PS7 DONE")
