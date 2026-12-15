# Raider5 model_v01 (R3 waist ring), D0 workflow: Tripo mesh + UVs + texture kept (pad, lift x1.25, box downsize 512, bilinear).
# Cut into rigid parts for Coder 3's procedural rig, pivots at the joints; ring rebuilt as our own clean part (own 128 texture);
# one eye only (the hub glow is filled from its neighbours); eye = own emissive material slot.
# Orientation: eye faces Blender -Y (= Unity +Z forward after the FBX axis conversion); feet on z = 0.
# blender -b --python tools/art/art_raider5_d0.py -- <tripo model.fbx> <out dir> [size=512] [lift=1.25] [ring_r=0.95] [render=1]
import bpy, bmesh, sys, os, math, json
import numpy as np
from mathutils import Vector, Matrix

a = sys.argv[sys.argv.index("--") + 1:]; SRC, OUT = os.path.abspath(a[0]), os.path.abspath(a[1])
KV = dict(x.split("=", 1) for x in a[2:]); SIZE = int(KV.get("size", 512)); LIFT = float(KV.get("lift", 1.25)); RING_R = float(KV.get("ring_r", 0.95))
os.makedirs(os.path.join(OUT, "renders"), exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene

def px(im):
    w, h = im.size; q = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(q); return q.reshape(h, w, 4)
def save_img(P, name):
    h, w = P.shape[:2]; im = bpy.data.images.new(name, w, h, alpha=False); q = np.ones((h, w, 4), np.float32); q[..., :3] = np.clip(P[..., :3], 0, 1)
    im.pixels.foreach_set(q.ravel()); im.filepath_raw = os.path.join(OUT, name + ".png"); im.file_format = 'PNG'; im.save(); return im
def raster(tris_uv, N, grow=0.05):
    cov = np.zeros((N, N), bool)
    for P_ in tris_uv:
        P_ = np.asarray(P_) * N; x0, y0 = np.floor(P_.min(0)).astype(int); x1, y1 = np.ceil(P_.max(0)).astype(int)
        x0, y0 = max(x0, 0), max(y0, 0); x1, y1 = min(x1, N - 1), min(y1, N - 1)
        if x1 < x0 or y1 < y0: continue
        yy, xx = np.mgrid[y0:y1 + 1, x0:x1 + 1] + 0.5; (ax, ay), (bx, by), (cx, cy) = P_
        den = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
        if abs(den) < 1e-12: continue
        w1 = ((by - cy) * (xx - cx) + (cx - bx) * (yy - cy)) / den; w2 = ((cy - ay) * (xx - cx) + (ax - cx) * (yy - cy)) / den
        cov[y0:y1 + 1, x0:x1 + 1] |= (w1 >= -grow) & (w2 >= -grow) & (1 - w1 - w2 >= -grow)
    return cov
def pad(P, cov, passes=64):
    P = P.copy(); cv = cov.copy(); n = 0
    while not cv.all() and n < passes:
        acc = np.zeros_like(P); cnt = np.zeros(cov.shape, np.float32)
        for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (-1, -1), (1, -1), (-1, 1)):
            acc += np.roll(np.roll(P * cv[..., None], dy, 0), dx, 1); cnt += np.roll(np.roll(cv, dy, 0), dx, 1)
        g = ~cv & (cnt > 0); P[g] = acc[g] / cnt[g, None]; cv |= g; n += 1
    P[~cv] = np.median(P[cov], axis=0); return P
def boxd(P, n):
    k = P.shape[0] // n; return P.reshape(n, k, n, k, -1).mean(axis=(1, 3)) if k > 1 else P
def fire(P): return (P[..., 0] > 0.30) & (P[..., 0] > 1.45 * P[..., 1]) & (P[..., 0] > 1.8 * P[..., 2])

# ---- 1. import, orient (eye +X -> -Y), measure in model units, scale so the Tripo ring radius -> RING_R, feet on z = 0
bpy.ops.import_scene.fbx(filepath=SRC); src = [o for o in bpy.data.objects if o.type == 'MESH'][0]
for o in [o for o in bpy.data.objects if o is not src]: bpy.data.objects.remove(o)
mw = src.matrix_world.copy(); src.parent = None; src.matrix_world = mw
bpy.context.view_layer.objects.active = src; src.select_set(True); bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
me = src.data; img = [n.image for n in me.materials[0].node_tree.nodes if n.type == 'TEX_IMAGE'][0]; S = px(img)[..., :3]; N0 = S.shape[0]
uvl = me.uv_layers.active.data
V = np.array([v.co[:] for v in me.vertices])
ring_band = (V[:, 2] > 0.19) & (V[:, 2] < 0.29); r_ = np.hypot(V[:, 0], V[:, 1])
ring_r_model = float(np.percentile(r_[ring_band & (r_ > 0.3)], 95)) if (ring_band & (r_ > 0.3)).any() else 0.5
SC = RING_R / ring_r_model
M = Matrix.Translation((0, 0, -V[:, 2].min() * SC)) @ Matrix.Scale(SC, 4) @ Matrix.Rotation(math.radians(-90), 4, 'Z')
me.transform(M); me.update()
Z = lambda zm: (zm - V[:, 2].min()) * SC                                  # model z -> world z
Z_RING0, Z_RING1, Z_HEAD = Z(0.175), Z(0.29), Z(0.29)
R_HUB = 0.215 * SC; R_COLLAR = 0.21 * SC
print("SCALE", round(SC, 3), "ring_r_model", round(ring_r_model, 3), "height", round(np.ptp(V[:, 2]) * SC, 3))

# ---- 2. label faces
fireP = fire(S)
lab = []
for p in me.polygons:
    c = p.center; r = math.hypot(c.x, c.y); u = np.mean([uvl[l].uv[:] for l in p.loop_indices], 0)
    isfire = fireP[min(int(u[1] * N0), N0 - 1), min(int(u[0] * N0), N0 - 1)]
    if c.z >= Z_HEAD and r < R_COLLAR * 1.1: lab.append("Eye" if isfire else "Head")
    elif Z_RING0 <= c.z < Z_RING1: lab.append("RingMount" if r < R_COLLAR else "RING_OLD")
    elif r < R_HUB and c.z < Z_RING0: lab.append("Body")
    elif c.z < Z_RING0: lab.append("LEG")
    else: lab.append("Head")
lab = np.array(lab, object)
C = np.array([p.center[:] for p in me.polygons])
# legs: quadrant by azimuth (front = -Y, left = +X when facing -Y)
legn = {}
for i in np.where(lab == "LEG")[0]:
    x, y = C[i, 0], C[i, 1]; lab[i] = "Leg_" + ("F" if y < 0 else "B") + ("L" if x > 0 else "R")
PIV = {}; FOOT = {}; LEN = {}
for L in ("FL", "FR", "BL", "BR"):
    ids = np.where(lab == "Leg_" + L)[0]; P_ = C[ids]; rr = np.hypot(P_[:, 0], P_[:, 1])
    far = rr > np.percentile(rr, 35); knee = P_[far][np.argmax(P_[far][:, 2])]           # highest point of the outer part = knee
    tip_i = np.argmin(P_[:, 2]); tip = P_[tip_i]
    near = rr < np.percentile(rr, 8); hip = P_[near].mean(0)
    rk = math.hypot(knee[0], knee[1])
    for i, p_ in zip(ids, P_): lab[i] = f"Leg_{L}_" + ("Upper" if math.hypot(p_[0], p_[1]) < rk else "Lower")
    PIV[f"Leg_{L}_Upper"] = Vector(hip); PIV[f"Leg_{L}_Lower"] = Vector(knee); FOOT[L] = Vector(tip)
    LEN[L] = dict(upper=round((Vector(knee) - Vector(hip)).length, 3), lower=round((Vector(tip) - Vector(knee)).length, 3), hip_height=round(hip[2], 3))
# vertices actually (not face centres) give the true foot tip
for L in FOOT:
    vs = [me.vertices[v].co for i in np.where(lab == f"Leg_{L}_Lower")[0] for v in me.polygons[i].vertices]; FOOT[L] = min(vs, key=lambda q: q.z).copy()
    LEN[L]["lower"] = round((FOOT[L] - PIV[f"Leg_{L}_Lower"]).length, 3)
hub = C[lab == "Body"]; PIV["Body"] = Vector((0, 0, float(hub[:, 2].mean()))); PIV["Head"] = Vector((0, 0, Z_HEAD)); PIV["RingMount"] = Vector((0, 0, (Z_RING0 + Z_RING1) / 2))
ey = C[lab == "Eye"]; PIV["Eye"] = Vector(ey.mean(0)) if len(ey) else Vector((0, -0.3, Z_HEAD + 0.15))
print("COUNTS", {k: int((lab == k).sum()) for k in sorted(set(lab))})

# ---- 3. texture: hub glow filled from neighbours, pad, lift, downsize
hub_fire = np.zeros((N0, N0), bool)
tri_body = []
me.calc_loop_triangles()
for t in me.loop_triangles:
    if lab[t.polygon_index] == "Body": tri_body.append([uvl[l].uv[:] for l in t.loops])
bodycov = raster(tri_body, N0, 0.0); hub_fire = fireP & bodycov
hub_fire = np.roll(hub_fire, 1, 0) | np.roll(hub_fire, -1, 0) | np.roll(hub_fire, 1, 1) | np.roll(hub_fire, -1, 1) | hub_fire
cov = raster([[uvl[l].uv[:] for l in t.loops] for t in me.loop_triangles], N0)
lin = (S ** 2.2) * LIFT
lin = pad(lin, cov & ~hub_fire)
print("hub glow texels filled", int(hub_fire.sum()))
A = boxd(lin, SIZE); atlas = save_img(np.clip(A, 0, 1) ** (1 / 2.2), f"Raider5_atlas_{SIZE}")
emit = np.zeros_like(lin); fe = fireP & ~hub_fire; emit[fe] = (S[fe] ** 2.2)
E = boxd(emit, SIZE // 2); eimg = save_img(np.clip(E, 0, 1) ** (1 / 2.2), f"Raider5_eye_emit_{SIZE // 2}")
def mat(name, im, em=None, strength=0.0, interp='Linear'):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = im; t.interpolation = interp; m.node_tree.links.new(t.outputs[0], b.inputs["Base Color"])
    b.inputs["Roughness"].default_value = 0.82; b.inputs["Metallic"].default_value = 0.0; b.inputs["Specular IOR Level"].default_value = 0.3
    if em is not None:
        te = m.node_tree.nodes.new("ShaderNodeTexImage"); te.image = em; m.node_tree.links.new(te.outputs[0], b.inputs["Emission Color"]); b.inputs["Emission Strength"].default_value = strength
    return m
M_BODY = mat(f"Raider5_M_{SIZE}", atlas); M_EYE = mat("Raider5_Eye", atlas, eimg, 8.0)
# ring steel: a patch of Tripo's own ring texture (biggest old ring face), lifted, + its own 128 tile
ringpx = []                                                               # ring steel = the old ring's own texels (median + its spread), lifted
for p in me.polygons:
    if lab[p.index] == "RING_OLD":
        for l in p.loop_indices: u = uvl[l].uv; ringpx.append(S[min(int(u[1] * N0), N0 - 1), min(int(u[0] * N0), N0 - 1)])
ringpx = np.array(ringpx); med = np.median(ringpx, 0); rng = np.random.default_rng(5)
pick = ringpx[rng.integers(0, len(ringpx), (32, 32))]; pick = med + 0.5 * (pick - med)          # 32x32 real samples, softened, upscaled x4 = grain
RT = np.kron(pick, np.ones((4, 4, 1))); RT = np.clip((RT ** 2.2) * LIFT, 0, 1) ** (1 / 2.2)
RT[100:128] = np.clip(RT[100:128] * 1.25 + 0.04, 0, 1)                      # bright worn strip for the tooth edges
rimg = save_img(RT, "Raider5_ring_128"); M_RING = mat("Raider5_Ring_M_128", rimg)
print("RING patch mean", RT.mean(axis=(0, 1)).round(3))

# ---- 4. split into objects with pivots
me.materials.clear(); me.materials.append(M_BODY); me.materials.append(M_EYE)
for p in me.polygons: p.material_index = 1 if lab[p.index] == "Eye" else 0
root = bpy.data.objects.new("Raider5", None); sc.collection.objects.link(root)
OBJ = {}
names = ["Body", "Head", "Eye", "RingMount"] + [f"Leg_{L}_{s}" for L in ("FL", "FR", "BL", "BR") for s in ("Upper", "Lower")]
for nm in names:
    bm = bmesh.new(); bm.from_mesh(me)
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if lab[f.index] != nm], context='FACES')
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
    m2 = bpy.data.meshes.new(nm); bm.to_mesh(m2); bm.free()
    piv = PIV[nm]; m2.transform(Matrix.Translation(-piv))
    o = bpy.data.objects.new(nm, m2); sc.collection.objects.link(o); o.location = piv; OBJ[nm] = o
    if nm == "Eye":
        m2.materials.clear(); m2.materials.append(M_EYE)
    else:
        m2.materials.clear(); m2.materials.append(M_BODY)
        for p in m2.polygons: p.material_index = 0

# ---- 5. ring: level, true circle, hooked saw teeth, 4 spokes to the collar; pivot at the ring centre, spin axis +Z
zr = PIV["RingMount"].z; RI, RB, RT_ = RING_R - 0.07, RING_R, RING_R + 0.085; TH = 0.035; NT = 44
bm = bmesh.new(); outer = []
for i in range(NT):
    a0 = 2 * math.pi * i / NT; st = 2 * math.pi / NT
    for f_, rad in ((0.0, RB), (0.62, RB + 0.012), (0.80, RT_), (0.84, RB)):  # root, slope up, hooked tip leaning forward, drop back
        outer.append((rad * math.cos(a0 + f_ * st), rad * math.sin(a0 + f_ * st)))
inner = [(RI * math.cos(2 * math.pi * k / len(outer)), RI * math.sin(2 * math.pi * k / len(outer))) for k in range(len(outer))]
def ring_layer(z):
    return [bm.verts.new((x, y, z)) for x, y in outer], [bm.verts.new((x, y, z)) for x, y in inner]
ot, it_ = ring_layer(TH / 2); ob, ib = ring_layer(-TH / 2); n_ = len(outer)
for k in range(n_):
    j = (k + 1) % n_
    bm.faces.new((it_[k], it_[j], ot[j], ot[k])); bm.faces.new((ob[k], ob[j], ib[j], ib[k]))
    bm.faces.new((ot[k], ot[j], ob[j], ob[k])); bm.faces.new((ib[k], ib[j], it_[j], it_[k]))
for s in range(4):                                                         # spokes (boxes) from the collar to the band
    a0 = math.radians(45 + 90 * s); d = Vector((math.cos(a0), math.sin(a0), 0)); n2 = Vector((-d.y, d.x, 0))
    r0, r1, w, h = R_COLLAR * 0.95, RI + 0.02, 0.028, 0.026
    cs = [bm.verts.new(d * r + n2 * sw * w + Vector((0, 0, sh * h))) for r in (r0, r1) for sw in (-1, 1) for sh in (-1, 1)]
    for q in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm.faces.new([cs[i] for i in q])
bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
uvr = bm.loops.layers.uv.new("UVMap")
for f in bm.faces:
    nz = abs(f.normal.z) > 0.5
    for l in f.loops:
        co = l.vert.co
        if nz: l[uvr].uv = (0.02 + 0.96 * (co.x / (2 * RT_) + 0.5), 0.02 + 0.74 * (co.y / (2 * RT_) + 0.5))   # flat faces: plate steel
        else:
            ang = (math.atan2(co.y, co.x) / (2 * math.pi)) % 1.0; l[uvr].uv = (ang, 0.80 + 0.18 * (co.z / TH + 0.5))  # edges: worn strip
rme = bpy.data.meshes.new("Ring"); bm.to_mesh(rme); bm.free(); rme.materials.append(M_RING)
ring = bpy.data.objects.new("Ring", rme); sc.collection.objects.link(ring); ring.location = (0, 0, zr); OBJ["Ring"] = ring

# ---- 6. hierarchy (keep world transforms) + foot empties
def parent(c, p):
    w_ = c.matrix_world.copy(); c.parent = p; c.matrix_world = w_
bpy.context.view_layer.update()
parent(OBJ["Body"], root); parent(OBJ["Head"], OBJ["Body"]); parent(OBJ["Eye"], OBJ["Head"]); parent(OBJ["RingMount"], OBJ["Body"]); parent(OBJ["Ring"], OBJ["RingMount"])
for L in ("FL", "FR", "BL", "BR"):
    parent(OBJ[f"Leg_{L}_Upper"], OBJ["Body"]); parent(OBJ[f"Leg_{L}_Lower"], OBJ[f"Leg_{L}_Upper"])
    e = bpy.data.objects.new(f"Leg_{L}_Foot", None); sc.collection.objects.link(e); e.location = FOOT[L]; e.empty_display_size = 0.05
    bpy.context.view_layer.update(); parent(e, OBJ[f"Leg_{L}_Lower"])
bpy.data.objects.remove(src, do_unlink=True)

# ---- 7. export
bpy.context.view_layer.update()
allo = [root] + [o for o in bpy.data.objects if o is not root]
bpy.ops.object.select_all(action='DESELECT')
for o in allo: o.select_set(True)
fbx = os.path.join(OUT, "Raider5_model_v01.fbx")
bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                         mesh_smooth_type='FACE', add_leaf_bones=False, bake_anim=False, path_mode='STRIP')
def tris(o): o.data.calc_loop_triangles(); return len(o.data.loop_triangles)
lo = Vector([min((o.matrix_world @ v.co)[i] for o in allo if o.type == 'MESH' for v in o.data.vertices) for i in range(3)])
hi = Vector([max((o.matrix_world @ v.co)[i] for o in allo if o.type == 'MESH' for v in o.data.vertices) for i in range(3)])
info = dict(fbx=os.path.basename(fbx), version="model_v01 (D0)", tripo_task=os.path.basename(os.path.dirname(SRC)), scale_from_tripo=round(SC, 3),
            forward="Blender -Y = Unity +Z (eye side)", up="Blender +Z = Unity +Y", left_legs="Blender +X",
            size_m=[round(x, 3) for x in hi - lo],
            parts={o.name: dict(parent=o.parent.name if o.parent else None, pivot_world=[round(x, 3) for x in o.matrix_world.translation], tris=(tris(o) if o.type == 'MESH' else 0),
                                materials=[m.name for m in o.data.materials] if o.type == 'MESH' else []) for o in allo},
            tris_total=sum(tris(o) for o in allo if o.type == 'MESH'), legs_m=LEN, ring=dict(radius_band_outer=RING_R, tooth_tip=round(RT_, 3), inner=round(RI, 3), teeth=NT, height=round(zr, 3), spin_axis="local +Z (Unity +Y)"),
            textures={"Raider5_M_512": f"Raider5_atlas_{SIZE}.png", "Raider5_Eye": f"atlas + Raider5_eye_emit_{SIZE // 2}.png (emission, pulse it)", "Raider5_Ring_M_128": "Raider5_ring_128.png"},
            lift=LIFT, filter="Bilinear", rig_target=dict(hip=0.6, upper=0.9, lower=1.0))
json.dump(info, open(os.path.join(OUT, "Raider5_model_v01_numbers.json"), "w"), indent=1); print("EXPORT", json.dumps(info)[:3000])
open(os.path.join(OUT, "VERSION.txt"), "w").write("model_v01_d0_512")
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "Raider5_model_v01.blend"))
if KV.get("render", "1") == "0": sys.exit(0)

# ---- 8. renders (Eevee)
sc.render.engine = 'BLENDER_EEVEE'
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.view_settings.view_transform = 'Standard'
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.42, 0.44, 0.47, 1); bg.inputs[1].default_value = 0.9
for nm, e, rot in (("Sun", 3.2, (50, 0, 35)), ("Fill", 1.1, (65, 0, -140))):
    Lg = bpy.data.objects.new(nm, bpy.data.lights.new(nm, 'SUN')); Lg.data.energy = e; Lg.rotation_euler = [math.radians(x) for x in rot]; sc.collection.objects.link(Lg)
bpy.ops.mesh.primitive_plane_add(size=200); gp = bpy.context.active_object; gm = bpy.data.materials.new("Snow"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.60, 0.62, 0.65, 1); gp.data.materials.append(gm)
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
def shot(nm, tgt, d, az, el, lens=35, res=640, ortho=None):
    r, e = math.radians(az), math.radians(el); sc.render.resolution_x = sc.render.resolution_y = res; cam.data.lens = lens
    cam.data.type = 'ORTHO' if ortho else 'PERSP'
    if ortho: cam.data.ortho_scale = ortho
    cam.location = (tgt.x - d * math.sin(r) * math.cos(e), tgt.y - d * math.cos(r) * math.cos(e), tgt.z + d * math.sin(e))
    cam.rotation_euler = (math.pi / 2 - e, 0, -r); sc.render.filepath = os.path.join(OUT, "renders", f"Raider5_{nm}.png"); bpy.ops.render.render(write_still=True)
cz = Vector((0, 0, hi.z * 0.45))
# camera az: 0 = looking along +Y from -Y side (sees the front / eye)
shot("34", cz, 5.2, 35, 16); shot("side", cz, 5.0, 90, 4, ortho=3.2); shot("top", Vector((0, 0, 0)), 6.0, 0, 89, ortho=2.8)
shot("ring_close", Vector((RING_R * 0.7, -RING_R * 0.7, zr)), 1.2, 20, 22); shot("10m", cz, 10.0, 35, 12)
print("RENDERS done")
