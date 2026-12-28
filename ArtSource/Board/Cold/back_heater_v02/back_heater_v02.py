# BACK-2 v02 (14 Dec): Lead note: the radial reads (1 coil ring, 3 burn-away dial) must be the strongest drawn.
# 1: bigger, thicker segments with a steel divider web; 3: thicker arc, a hot ember tip at the burning end, bolted bezel.
# v01 header: BACK-2 (14 Dec): the back carries WARMTH ONLY, as a round heater fixed to the pack. 4 designs + bare pack + broken first
# version + a life lamp for the life-off-the-back mockup. Grey Body A (read only), Eevee, game follow camera.
# Designs: 1 coil ring (12 segments), 2 rotor behind a grille, 3 burn-away dial on a lit track, 4 furnace window (ember level).
# Normal warmth 45 %, bad 5 %. Renders: renders/{key}_{view}_{day|night}[_bad].png
# Run: blender -b --python back_heater_v02.py   (env OPTS=1,2,3,4,bare,broken,lamp)
import bpy, bmesh, math, os
from mathutils import Vector
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "renders"); os.makedirs(OUT, exist_ok=True)
AMBER = (1.0, 0.36, 0.06); WHITE = (0.85, 0.92, 1.0); GREYL = (0.7, 0.72, 0.75)
bpy.ops.wm.open_mainfile(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/A/BodyA_gate3.blend")
sc = bpy.context.scene
for o in list(bpy.data.objects):
    if o.name == "Mannequin" or o.type in {"CAMERA", "LIGHT"}: o.hide_render = True; o.hide_viewport = True
dg = bpy.context.evaluated_depsgraph_get()
def hit(x, z):
    ok, loc, n, *_ = sc.ray_cast(dg, Vector((x, 3, z)), Vector((0, -1, 0)))
    return loc if ok else Vector((x, 0.3, z))
def mat(name, col=(0.2, 0.2, 0.2), rough=0.5, metal=0.0, emit=None, es=0.0, alpha=1.0):
    m = bpy.data.materials.new(name); m.use_nodes = True; p = m.node_tree.nodes["Principled BSDF"]
    p.inputs["Base Color"].default_value = (*col, 1); p.inputs["Roughness"].default_value = rough; p.inputs["Metallic"].default_value = metal
    if emit: p.inputs["Emission Color"].default_value = (*emit, 1); p.inputs["Emission Strength"].default_value = es
    if alpha < 1: p.inputs["Alpha"].default_value = alpha; m.surface_render_method = "BLENDED"
    return m
STEEL = mat("steel", (0.16, 0.17, 0.18), 0.45, 0.9); DARK = mat("dark", (0.03, 0.03, 0.035), 0.3)
def warm_mat(w, name="warm"):   # dims and reddens like an ember as w falls
    return mat(name, (0.05, 0.02, 0.01), 0.4, 0, (1.0, 0.12 + 0.24 * min(1, w / 0.45), 0.02), 0.85 * min(1, (w / 0.45)) ** 0.8 + 0.10)
TRACK_SEG = mat("trackseg", (0.03, 0.03, 0.03), 0.5, 0, GREYL, 0.07)
TRACK = mat("track", (0.03, 0.03, 0.03), 0.5, 0, GREYL, 0.16)          # faint neutral: shows the full length in the dark
M_steam = mat("steam", (0.9, 0.92, 0.95), 1.0, 0, (0.9, 0.92, 0.95), 0.25, alpha=0.45)
G = {}
def own(key, o, m=None):
    if m is not None: o.data.materials.clear(); o.data.materials.append(m)
    G.setdefault(key, []).append(o); return o
def box(key, m, sx, sz, d, at, rotY=0.0):
    bpy.ops.mesh.primitive_cube_add(size=1); o = bpy.context.active_object; o.scale = (sx, d, sz); bpy.ops.object.transform_apply(scale=True)
    o.location = at; o.rotation_euler = (0, rotY, 0); return own(key, o, m)
def disc(key, m, r, d, at, v=40):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=d, location=at, rotation=(math.pi / 2, 0, 0)); return own(key, bpy.context.active_object, m)
def ring(key, m, R, t, at):
    bpy.ops.mesh.primitive_torus_add(major_radius=R, minor_radius=t, major_segments=64, minor_segments=8, location=at, rotation=(math.pi / 2, 0, 0)); return own(key, bpy.context.active_object, m)
def arc(key, m, cen, R, t, frac, start=0.0):   # angle 0 = top, going clockwise as seen from behind (+Y)
    seg = max(3, int(72 * frac)); pts = []
    for i in range(seg + 1):
        a = math.radians(start) + 2 * math.pi * frac * i / seg
        pts.append((cen.x - R * math.sin(a), cen.y, cen.z + R * math.cos(a)))
    cd = bpy.data.curves.new("arc", "CURVE"); cd.dimensions = "3D"; cd.bevel_depth = t; cd.bevel_resolution = 2
    sp = cd.splines.new("POLY"); sp.points.add(len(pts) - 1)
    for p, q in zip(sp.points, pts): p.co = (*q, 1)
    o = bpy.data.objects.new("arc", cd); sc.collection.objects.link(o); o.data.materials.append(m); G.setdefault(key, []).append(o); return o

C0 = hit(1.27, 1.31); C = C0 + Vector((0, 0.032, 0)); RH = 0.11      # device centre on the pack panel, 22 cm housing
def housing(key):
    disc(key, STEEL, RH, 0.05, C0)   # front face at C0 + 0.025, parts sit in front of it; ring(key, STEEL, RH, 0.008, C + Vector((0, 0.006, 0)))
    for sx in (-1, 1): box(key, STEEL, 0.025, 0.05, 0.03, C0 + Vector((sx * 0.10, 0.0, -0.10)))   # two mounting lugs
def breath(key, stam):
    for k, (r, dx, dz) in enumerate([(0.05, -0.20, 1.66), (0.07, -0.27, 1.70)][: 0 if stam <= 0 else 2]):
        bpy.ops.mesh.primitive_uv_sphere_add(radius=r * (0.6 + stam), segments=16, ring_count=8, location=(1.27 + dx, -0.05, dz)); own(key, bpy.context.active_object, M_steam)

def build(state):
    W = 0.45 if state == "n" else 0.05; S = 0.30 if state == "n" else 0.0; t = state
    # 1: twelve coil segments in a ring; lit ones count the warmth; unlit ones keep a faint neutral glow (countable)
    k = f"1{t}"; housing(k); disc(k, DARK, 0.095, 0.01, C + Vector((0, 0.002, 0)))
    nlit = max(1, math.ceil(W * 12 - 1e-6)) if W > 0 else 0; mw = warm_mat(W, "w1" + t)
    for i in range(12):
        a = math.radians(15 + 30 * i)
        box(k, mw if i < nlit else TRACK_SEG, 0.040, 0.034, 0.016, C + Vector((-0.072 * math.sin(a), 0.007, 0.072 * math.cos(a))), -a)
        box(k, STEEL, 0.006, 0.05, 0.02, C + Vector((-0.072 * math.sin(a + math.radians(15)), 0.008, 0.072 * math.cos(a + math.radians(15)))), -a - math.radians(15))   # divider web
    breath(k, S)
    # 2: rotor behind a round grille; glow = warmth left, blade blur = how hard it works
    k = f"2{t}"; housing(k); disc(k, warm_mat(W, "w2" + t), 0.092, 0.008, C + Vector((0, 0.0, 0)))
    blade = mat("blade" + t, (0.02, 0.02, 0.02), 0.4, alpha=0.35 if S > 0 else 0.9)   # blurred when spinning
    for i in range(5): box(k, blade, 0.03, 0.17, 0.006, C + Vector((0, 0.008, 0)), math.radians(36 * i + 10))
    disc(k, STEEL, 0.02, 0.02, C + Vector((0, 0.012, 0)))
    for i in range(7): box(k, STEEL, 0.19 * math.sqrt(max(0.0, 1 - ((i - 3) / 3.6) ** 2)), 0.006, 0.006, C + Vector((0, 0.02, (i - 3) * 0.024)))
    breath(k, S)
    # 3: burn-away dial: continuous amber arc on a faintly lit full track
    k = f"3{t}"; housing(k); disc(k, DARK, 0.095, 0.01, C + Vector((0, 0.002, 0)))
    ring(k, TRACK, 0.072, 0.009, C + Vector((0, 0.006, 0)))
    if W > 0:
        arc(k, warm_mat(W, "w3" + t), C + Vector((0, 0.014, 0)), 0.072, 0.017, W)
        e = math.radians(360 * W); tip = C + Vector((-0.072 * math.sin(e), 0.02, 0.072 * math.cos(e)))   # hot ember tip where it burns away
        bpy.ops.mesh.primitive_uv_sphere_add(radius=0.013, segments=16, ring_count=8, location=tip); own(k, bpy.context.active_object, mat('tip' + t, (0.05, 0.03, 0.01), 0.4, 0, (1.0, 0.45, 0.10), 1.0 if W > 0.2 else 0.6))
    for i in range(8): disc(k, STEEL, 0.006, 0.01, C + Vector((-0.098 * math.sin(i * math.pi / 4), 0.004, 0.098 * math.cos(i * math.pi / 4))), 12)   # bezel bolts
    breath(k, S)
    # 4: furnace window: ember bed levels down inside a round glass with a faint rim
    k = f"4{t}"; housing(k); disc(k, DARK, 0.085, 0.01, C + Vector((0, 0.002, 0)))
    ring(k, TRACK, 0.087, 0.005, C + Vector((0, 0.010, 0)))
    R = 0.083; lo, hi = -R, R
    for _ in range(40):   # level z with filled share W of the circle
        z = (lo + hi) / 2; f = (math.acos(-z / R) * R * R - (-z) * math.sqrt(max(0, R * R - z * z))) / (math.pi * R * R) if False else None
        a = math.acos(max(-1, min(1, z / R))); share = (R * R * (a - math.sin(a) * math.cos(a))) / (math.pi * R * R); share = 1 - share
        lo, hi = (z, hi) if share < W else (lo, z)
    zl = (lo + hi) / 2; bm = bmesh.new(); vs = []
    for i in range(73):
        ang = 2 * math.pi * i / 72; x, z = R * math.sin(ang), -R * math.cos(ang)
        if z <= zl: vs.append(bm.verts.new((C.x + x, C.y + 0.009, C.z + z)))
    if len(vs) >= 3:
        bm.faces.new(vs); me = bpy.data.meshes.new("ember"); bm.to_mesh(me); o = bpy.data.objects.new("ember", me); sc.collection.objects.link(o)
        own(k, o, warm_mat(W, "w4" + t))
        hw = math.sqrt(max(0, R * R - zl * zl)); box(k, mat("emtop" + t, (0.05, 0.03, 0.01), 0.4, 0, (1.0, 0.55, 0.15), 2.2 if W > 0.2 else 0.8), 2 * hw * 0.96, 0.004, 0.004, C + Vector((0, 0.012, zl)))
    breath(k, S)
for st in ("n", "b"): build(st)
# broken first version: housing, dim glow behind the grille, no amount
k = "broken"; housing(k); disc(k, mat("wbroken", (0.05, 0.02, 0.01), 0.4, 0, (1.0, 0.25, 0.04), 0.45), 0.092, 0.008, C)
for i in range(7): box(k, STEEL, 0.19 * math.sqrt(max(0.0, 1 - ((i - 3) / 3.6) ** 2)), 0.006, 0.006, C + Vector((0, 0.02, (i - 3) * 0.024)))
breath(k, 0.3)
G["bare"] = []; breath("bare", 0.3)
# life lamp (option c): a white lamp on the right collar / strap front edge, seen past the shoulder
bpy.ops.mesh.primitive_uv_sphere_add(radius=0.024, segments=16, ring_count=8, location=(1.02, 0.0, 1.52)); own("lamp", bpy.context.active_object, mat("lifelamp", (0.7, 0.75, 0.8), 0.4, 0, WHITE, 2.4))

# ---------- scene ----------
bpy.ops.mesh.primitive_plane_add(size=120, location=(1.27, -0.07, -0.04)); g = bpy.context.active_object
g.data.materials.append(mat("snow", (0.62, 0.64, 0.66), 0.95))
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN")); sc.collection.objects.link(sun); sun.rotation_euler = (math.radians(55), 0, math.radians(-40))
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32
sc.view_settings.view_transform = "Standard"; sc.view_settings.look = "None"
def light(day):
    sun.data.energy = 2.2 if day else 0.03; sun.data.color = (0.92, 0.95, 1.0) if day else (0.6, 0.7, 1.0)
    bg.inputs["Color"].default_value = (0.55, 0.58, 0.62, 1) if day else (0.006, 0.007, 0.010, 1)
def cam_game():   # FollowCamera + CameraSettings: back 1.85, right 0.4, up 1.8, fov 70 vertical, pitch 12
    feet = Vector((1.27, -0.07, 0.0)); fwd = Vector((0, -1, 0)); right = Vector((-1, 0, 0))
    pv = feet + Vector((0, 0, 1.8)) + right * 0.4; p = math.radians(12)
    look = Vector((0, -math.cos(p), -math.sin(p))); cam.location = pv - look * 1.85
    cam.rotation_euler = look.to_track_quat("-Z", "Y").to_euler(); cam.data.sensor_fit = "VERTICAL"; cam.data.angle_y = math.radians(70)
    sc.render.resolution_x, sc.render.resolution_y = 1600, 900
def cam_close():
    tgt = Vector((1.27, 0.2, 1.32)); cam.location = tgt + Vector((0.55, 2.3, 0.3)); cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
    cam.data.sensor_fit = "AUTO"; cam.data.lens = 50; sc.render.resolution_x, sc.render.resolution_y = 600, 700
def show(*keys):
    for kk, objs in G.items():
        for o in objs: o.hide_render = kk not in keys
def shot(name, view, day):
    (cam_game if view == "game" else cam_close)(); light(day)
    sc.render.filepath = os.path.join(OUT, f"{name}_{view}_{'day' if day else 'night'}.png"); bpy.ops.render.render(write_still=True)
OPTS = os.environ.get("OPTS", "1,2,3,4,bare,broken,lamp").split(",")
for o in OPTS:
    if o in "1234":
        show(o + "n"); shot(o, "game", True); shot(o, "game", False); shot(o, "close", True); shot(o, "close", False)
        show(o + "b"); shot(o + "_bad", "game", False); shot(o + "_bad", "close", False)
    elif o == "bare": show("bare"); shot("bare", "game", True); shot("bare", "game", False); shot("bare", "close", True)
    elif o == "broken": show("broken"); shot("broken", "game", False); shot("broken", "close", False)
    elif o == "lamp": show("3n", "lamp"); shot("lamp", "game", False)
if os.environ.get("SAVE"): bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "back_heater_v02.blend"), copy=True)
print("done")
