# Watcher v01 block-out mood render (Eevee). Concept only, not a game asset.
# blender -b --factory-startup --python watcher_v01.py -- <out.png> <A|B>
import bpy, bmesh, math, sys, random
from mathutils import Vector, noise

argv = sys.argv[sys.argv.index("--") + 1:]
OUT, FR = argv[0], argv[1]
NIGHT = FR == "B"
random.seed(7)

for o in list(bpy.data.objects): bpy.data.objects.remove(o)
sc = bpy.context.scene

# ---------- fog (in every material: distance x height, patchy) ----------
FOGCOL = (0.006, 0.007, 0.010) if NIGHT else (0.80, 0.82, 0.85)
K0, K1, H = (0.4e-4, 2.0e-4, 110.0) if NIGHT else (0.55e-4, 6.0e-4, 60.0)

def M(nt, op, a, b=None, clamp=False):
    n = nt.nodes.new("ShaderNodeMath"); n.operation = op; n.use_clamp = clamp
    for i, v in enumerate((a, b)):
        if v is None: continue
        if isinstance(v, (int, float)): n.inputs[i].default_value = v
        else: nt.links.new(v, n.inputs[i])
    return n.outputs[0]

def fogify(mat, amount=1.0):
    nt = mat.node_tree; out = nt.nodes["Material Output"]
    surf = out.inputs["Surface"].links[0].from_socket
    cam = nt.nodes.new("ShaderNodeCameraData"); geo = nt.nodes.new("ShaderNodeNewGeometry")
    sep = nt.nodes.new("ShaderNodeSeparateXYZ"); nt.links.new(geo.outputs["Position"], sep.inputs[0])
    tx = nt.nodes.new("ShaderNodeTexNoise"); tx.inputs["Scale"].default_value = 0.0011
    tx.inputs["Detail"].default_value = 3; nt.links.new(geo.outputs["Position"], tx.inputs["Vector"])
    e = M(nt, "EXPONENT", M(nt, "MULTIPLY", sep.outputs[2], -1.0 / H))
    nz = M(nt, "MULTIPLY", M(nt, "SUBTRACT", tx.outputs["Fac"], 0.25, ), 2.6, True) if False else M(nt, "MULTIPLY", tx.outputs["Fac"], 2.0)
    k = M(nt, "ADD", K0, M(nt, "MULTIPLY", M(nt, "MULTIPLY", e, nz), K1))
    f = M(nt, "MULTIPLY", M(nt, "SUBTRACT", 1.0, M(nt, "EXPONENT", M(nt, "MULTIPLY", M(nt, "MULTIPLY", cam.outputs["View Distance"], k), -1.0))), amount)
    em = nt.nodes.new("ShaderNodeEmission"); em.inputs["Color"].default_value = (*FOGCOL, 1)
    mx = nt.nodes.new("ShaderNodeMixShader"); nt.links.new(f, mx.inputs[0])
    nt.links.new(surf, mx.inputs[1]); nt.links.new(em.outputs[0], mx.inputs[2])
    nt.links.new(mx.outputs[0], out.inputs["Surface"])

def pbr(name, col, rough, metal=0.0, snow=None, emit=None, fog=1.0):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree
    b = nt.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*col, 1); b.inputs["Roughness"].default_value = rough
    b.inputs["Metallic"].default_value = metal
    if snow is not None:   # snow on up-facing surfaces
        geo = nt.nodes.new("ShaderNodeNewGeometry"); sep = nt.nodes.new("ShaderNodeSeparateXYZ")
        nt.links.new(geo.outputs["Normal"], sep.inputs[0])
        mr = nt.nodes.new("ShaderNodeMapRange"); mr.inputs[1].default_value = snow[0]; mr.inputs[2].default_value = snow[1]
        nt.links.new(sep.outputs[2], mr.inputs[0])
        mc = nt.nodes.new("ShaderNodeMix"); mc.data_type = "RGBA"
        mc.inputs[6].default_value = (*col, 1); mc.inputs[7].default_value = (0.70, 0.72, 0.75, 1)
        nt.links.new(mr.outputs[0], mc.inputs[0]); nt.links.new(mc.outputs[2], b.inputs["Base Color"])
    if emit:
        b.inputs["Emission Color"].default_value = (*emit[0], 1); b.inputs["Emission Strength"].default_value = emit[1]
    if fog: fogify(m, fog)
    return m

MAT = dict(
    snow=pbr("snow", (0.10, 0.10, 0.105), 0.85, snow=(0.7, 0.9)),
    rock=pbr("rock", (0.085, 0.085, 0.09), 0.9, snow=(0.55, 0.75)),
    cut=pbr("cutstone", (0.15, 0.15, 0.155), 0.8, snow=(0.8, 0.95)),
    steel=pbr("steel", (0.24, 0.24, 0.25), 0.72, 0.5),
    face=pbr("face", (0.34, 0.34, 0.35), 0.6, 0.4),
    river=pbr("river", (0.025, 0.03, 0.035), 0.3),
    eye=pbr("eye", (1, 0.85, 0.6), 0.5, emit=((1.0, 0.82, 0.55), 2500 if NIGHT else 120), fog=0.35 if not NIGHT else 0.15),
)

def link(ob, mat):
    ob.data.materials.append(MAT[mat]); bpy.context.collection.objects.link(ob); return ob

def mesh_ob(name, verts, faces, mat, smooth=False):
    me = bpy.data.meshes.new(name); me.from_pydata(verts, [], faces); me.update()
    if smooth: me.shade_smooth()
    return link(bpy.data.objects.new(name, me), mat)

def box(name, c, s, mat, top=(1, 1), bevel=0.0, rot=None):
    x, y, z = c; sx, sy, sz = s[0] / 2, s[1] / 2, s[2] / 2; tx, ty = top
    v = [(x - sx, y - sy, z - sz), (x + sx, y - sy, z - sz), (x + sx, y + sy, z - sz), (x - sx, y + sy, z - sz),
         (x - sx * tx, y - sy * ty, z + sz), (x + sx * tx, y - sy * ty, z + sz), (x + sx * tx, y + sy * ty, z + sz), (x - sx * tx, y + sy * ty, z + sz)]
    f = [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
    ob = mesh_ob(name, v, f, mat)
    if bevel:
        bm = ob.modifiers.new("b", "BEVEL"); bm.width = bevel; bm.segments = 2
    return ob

# ---------- terrain ----------
def sstep(a, b, x):
    t = min(max((x - a) / (b - a), 0), 1); return t * t * (3 - 2 * t)

def ground_h(x, y):
    ax = abs(x)
    n1 = noise.noise(Vector((x / 2600, y / 2600, 0.3)))
    n2 = noise.noise(Vector((x / 900, y / 900, 4.1)))
    side = sstep(900, 5200, ax + 300 * n1) * (900 + 500 * n1) + sstep(1500, 3000, ax) * 90 * n2
    back = sstep(500, 6500, y) * (1300 + 700 * n1) + sstep(600, 1800, y) * 120 * n2
    return max(side, back, 0.0)

N, X0, X1, Y0, Y1 = 260, -14000, 14000, -15000, 13000
V = [(X0 + (X1 - X0) * i / N, Y0 + (Y1 - Y0) * j / N, 0) for j in range(N + 1) for i in range(N + 1)]
V = [(x, y, ground_h(x, y)) for x, y, _ in V]
F = [(j * (N + 1) + i, j * (N + 1) + i + 1, (j + 1) * (N + 1) + i + 1, (j + 1) * (N + 1) + i) for j in range(N) for i in range(N)]
mesh_ob("ground", V, F, "snow", smooth=True)

# river ribbon from the throne's feet out across the valley
L, R = [], []
for k in range(0, 260):
    y = -380 - k * 55; x = 280 * math.sin(y / 900) + 120 * math.sin(y / 310)
    dx = 280 / 900 * math.cos(y / 900) + 120 / 310 * math.cos(y / 310)
    nrm = Vector((1, -dx, 0)).normalized(); w = 22 + 18 * (0.5 + 0.5 * math.sin(y / 400))
    L.append((x - nrm.x * w, y - nrm.y * w, 0.2)); R.append((x + nrm.x * w, y + nrm.y * w, 0.2))
rv = L + R; n = len(L)
mesh_ob("river", rv, [(k, k + 1, n + k + 1, n + k) for k in range(n - 1)], "river")

# ---------- the End mountain: rock towers + base massif ----------
TAPER, PW = 0.62, 1.6
def tower(name, cx, cy, h, r0, sides=11, rings=20, seed=0, top=0.1, ry=1.0):
    vs, fs = [], []
    jit = [0.72 + 0.5 * random.random() for _ in range(sides)]
    for i in range(rings + 1):
        t = i / rings; z = h * t * (1 - top) if i < rings else h
        r = r0 * (1 - TAPER * t ** PW) if i < rings else r0 * 0.03
        rot = 0.15 * noise.noise(Vector((seed, t * 3, 0)))
        for s in range(sides):
            a = 2 * math.pi * s / sides + rot
            rr = r * jit[s] * (1 + 0.18 * noise.noise(Vector((seed + s, t * 5, 1))))
            vs.append((cx + rr * math.cos(a), cy + ry * rr * math.sin(a), z))
    for i in range(rings):
        for s in range(sides):
            a, b = i * sides + s, i * sides + (s + 1) % sides
            fs.append((a, b, b + sides, a + sides))
    fs.append(tuple(reversed(range(sides)))); fs.append(tuple(range(rings * sides, rings * sides + sides)))
    return mesh_ob(name, vs, fs, "rock")

random.seed(3)
TAPER = 0.85
tower("massif", 0, 2500, 520, 3000, sides=18, rings=6, seed=10, top=0.0, ry=0.55)
TAPER = 0.55
TAPER, PW = 0.8, 0.9
mt = tower("main_tower", 0, 400, 1130, 560, seed=1, ry=0.6, sides=15, top=0.04)
TAPER, PW = 0.88, 1.0
tower("needle_L", -560, 800, 1000, 150, seed=2, top=0.03)
tower("spire_L", -1000, 1100, 900, 250, seed=3, top=0.03)
tower("spire_R", 1000, 1250, 860, 260, seed=4, top=0.03)
tower("needle_R", 560, 900, 960, 140, seed=5, top=0.03)
tower("needle_far", -1500, 1700, 700, 200, seed=6, top=0.03)
tower("needle_far2", 1550, 1900, 650, 210, seed=7, top=0.03)

# ---------- the throne, cut into the mountain ----------
FIG0 = set(bpy.data.objects)
MAT["niche"] = pbr("niche", (0.035, 0.035, 0.04), 0.95)
box("seat", (0, 20, 130), (560, 420, 260), "cut")
cutter = box("niche_cut", (0, -260, 430), (600, 1060, 860), "rock"); cutter.hide_render = True
bo = mt.modifiers.new("niche", "BOOLEAN"); bo.object = cutter; bo.operation = "DIFFERENCE"; bo.solver = "EXACT"
for s in (-1, 1):
    box(f"arm{s}", (s * 255, -20, 215), (60, 380, 430), "cut")

# ---------- the seated Watcher (block-out, about 750 m) ----------
box("pelvis", (0, -10, 300), (270, 210, 100), "steel", bevel=6)
box("torso", (0, -10, 470), (210, 150, 260), "steel", top=(1.45, 1.15), bevel=6)
box("neck", (0, -10, 625), (70, 70, 60), "steel")
box("head", (0, -20, 695), (105, 105, 125), "steel", bevel=5)
box("faceplate", (0, -74, 690), (86, 6, 100), "face")
for s in (-1, 1):
    box(f"shoulder{s}", (s * 175, -10, 585), (95, 120, 80), "steel", bevel=5)
    box(f"uparm{s}", (s * 175, -20, 470), (62, 72, 200), "steel", top=(0.9, 0.9))
    box(f"forearm{s}", (s * 160, -140, 375), (60, 250, 55), "steel")
    box(f"hand{s}", (s * 150, -285, 368), (62, 70, 50), "steel")
    box(f"thigh{s}", (s * 85, -140, 295), (120, 300, 105), "steel", bevel=5)
    box(f"shin{s}", (s * 88, -280, 140), (105, 105, 280), "steel", top=(1.1, 1.1))
    box(f"foot{s}", (s * 92, -320, 22), (120, 180, 44), "steel")
bpy.ops.mesh.primitive_uv_sphere_add(radius=9, location=(0, -78, 702), segments=24, ring_count=12)
link_eye = bpy.context.active_object; link_eye.data.materials.append(MAT["eye"])
bpy.ops.mesh.primitive_torus_add(major_radius=135, minor_radius=6, location=(0, 50, 700), rotation=(math.pi / 2, 0, 0), major_segments=96)
bpy.context.active_object.data.materials.append(MAT["steel"])
for o in set(bpy.data.objects) - FIG0:
    o.scale = (0.82,) * 3; o.location = o.location * 0.82

# ---------- world, lights, camera ----------
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes["Background"]
bg.inputs[0].default_value = (*FOGCOL, 1); bg.inputs[1].default_value = 1.0

def light(kind, loc, rot, energy, col=(1, 1, 1), **kw):
    ld = bpy.data.lights.new(kind, kind); ld.energy = energy; ld.color = col
    for k, v in kw.items(): setattr(ld, k, v)
    ob = bpy.data.objects.new(kind, ld); ob.location = loc; ob.rotation_euler = rot
    bpy.context.collection.objects.link(ob); return ob

cam = bpy.data.cameras.new("cam"); cam.clip_start = 0.1; cam.clip_end = 60000; cam.sensor_width = 36
co = bpy.data.objects.new("cam", cam); bpy.context.collection.objects.link(co); sc.camera = co

def aim(ob, tgt):
    d = Vector(tgt) - ob.location; ob.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()

if not NIGHT:
    light("SUN", (0, 0, 0), (math.radians(62), 0, math.radians(-48)), 2.0, (1, 1, 1), angle=math.radians(25))
    cam.lens = 55; co.location = (60, -5600, 50); aim(co, (0, 0, 520))
else:
    bg.inputs[1].default_value = 1.0
    P = Vector((0, -64, 576)); T = Vector((-760, -6600, 0)); d = T - P; Lb = d.length
    sp = light("SPOT", P, (0, 0, 0), 1.6e9, (1.0, 0.86, 0.62), spot_size=2 * math.atan(260 / Lb), spot_blend=1.0, shadow_soft_size=2)
    sp.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()
    # visible beam: additive cone, brightest at the eye
    bpy.ops.mesh.primitive_cone_add(vertices=64, radius1=260, radius2=4, depth=Lb, location=(P + T) / 2, end_fill_type="NOTHING")
    cone = bpy.context.active_object; cone.rotation_euler = (-d).to_track_quat("Z", "Y").to_euler()
    bm = bpy.data.materials.new("beam"); bm.use_nodes = True; bm.use_backface_culling = False
    nt = bm.node_tree; nt.nodes.remove(nt.nodes["Principled BSDF"]); out = nt.nodes["Material Output"]
    tc = nt.nodes.new("ShaderNodeTexCoord"); sep = nt.nodes.new("ShaderNodeSeparateXYZ"); nt.links.new(tc.outputs["Generated"], sep.inputs[0])
    lw = nt.nodes.new("ShaderNodeLayerWeight"); lw.inputs[0].default_value = 0.5
    edge = M(nt, "POWER", M(nt, "SUBTRACT", 1.0, lw.outputs["Facing"]), 1.6)
    along = M(nt, "ADD", 0.25, M(nt, "MULTIPLY", M(nt, "POWER", sep.outputs[2], 3.0), 0.75))
    em = nt.nodes.new("ShaderNodeEmission"); em.inputs[0].default_value = (1.0, 0.84, 0.6, 1)
    nt.links.new(M(nt, "MULTIPLY", M(nt, "MULTIPLY", edge, along), 0.8), em.inputs[1])
    tr = nt.nodes.new("ShaderNodeBsdfTransparent"); ad = nt.nodes.new("ShaderNodeAddShader")
    nt.links.new(tr.outputs[0], ad.inputs[0]); nt.links.new(em.outputs[0], ad.inputs[1]); nt.links.new(ad.outputs[0], out.inputs[0])
    cone.data.materials.append(bm); cone.hide_render = True   # shaft is painted in post (see post_v01.py)
    BEAM = (P, T, d)
    # start camp, far away: campfire in the foreground
    C = Vector((-220, -9600, 150)); co.location = C + Vector((0, 0, 1.6)); cam.lens = 45
    bpy.ops.mesh.primitive_uv_sphere_add(radius=420, location=(C.x, C.y, 0), segments=96, ring_count=48)
    hill = bpy.context.active_object; hill.scale.z = 150 / 420; hill.data.materials.append(MAT["snow"]); hill.data.shade_smooth()
    aim(co, (-200, -2000, 150))
    F0 = C + Vector((1.6, 9.0, -0.1))
    log = pbr("log", (0.05, 0.04, 0.035), 0.9, fog=0)
    stone = pbr("stone", (0.12, 0.12, 0.12), 0.9, snow=(0.6, 0.8), fog=0)
    MAT.update(log=log, stone=stone, flame=pbr("flame", (1, 0.4, 0.1), 0.5, emit=((1.0, 0.30, 0.06), 1.3), fog=0))
    for i in range(9):
        a = 2 * math.pi * i / 9
        bpy.ops.mesh.primitive_ico_sphere_add(radius=0.16, subdivisions=2, location=F0 + Vector((0.55 * math.cos(a), 0.55 * math.sin(a), 0.05)))
        bpy.context.active_object.data.materials.append(stone); bpy.context.active_object.scale.z = 0.7
    for i in range(4):
        a = math.pi * i / 4
        bpy.ops.mesh.primitive_cylinder_add(radius=0.06, depth=0.9, location=F0 + Vector((0, 0, 0.16)), rotation=(math.radians(70), 0, a))
        bpy.context.active_object.data.materials.append(log)
    for i, (dx, dy, hgt, r) in enumerate(((0, 0, 0.55, 0.16), (0.1, 0.05, 0.38, 0.11), (-0.09, -0.04, 0.42, 0.1))):
        bpy.ops.mesh.primitive_cone_add(vertices=12, radius1=r, radius2=0.0, depth=hgt, location=F0 + Vector((dx, dy, 0.12 + hgt / 2)))
        bpy.context.active_object.data.materials.append(MAT["flame"])
    light("POINT", F0 + Vector((0, 0, 0.45)), (0, 0, 0), 220, (1.0, 0.5, 0.2), shadow_soft_size=0.25)
    # a little snow ground detail by the fire (a few drift humps)
    for i in range(14):
        p = C + Vector((random.uniform(-8, 9), random.uniform(4, 18), -0.4))
        bpy.ops.mesh.primitive_uv_sphere_add(radius=random.uniform(0.4, 1.4), location=p)
        o = bpy.context.active_object; o.scale.z = 0.25; o.data.materials.append(MAT["snow"])

# ---------- render ----------
sc.render.engine = "BLENDER_EEVEE"
ee = sc.eevee; ee.taa_render_samples = 64
try: ee.use_raytracing = True
except Exception: pass
sc.render.resolution_x, sc.render.resolution_y = 1920, 1080
sc.view_settings.view_transform = "Standard"
sc.view_settings.exposure = 0.0
sc.render.filepath = OUT; sc.render.image_settings.file_format = "PNG"
if NIGHT:
    import json
    from bpy_extras.object_utils import world_to_camera_view
    P, T, d = BEAM; side = d.cross(Vector((0, 0, 1))).normalized() * 260
    pr = lambda v: (lambda q: [q.x, 1 - q.y])(world_to_camera_view(sc, co, v))
    json.dump({"eye": pr(P), "end_l": pr(T - side), "end_r": pr(T + side), "mid": pr((P + T) / 2)}, open(OUT[:-4] + "_beam.json", "w"))
bpy.ops.render.render(write_still=True)
print("WROTE", OUT)
