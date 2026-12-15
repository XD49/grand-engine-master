# BACK-3 (14 Dec): director's pick = rotor behind a round grille (centre) + ring of 12 coil segments round it.
# The segment currently burning FADES smoothly amber -> dark before the next one starts (finer than 1/12).
# Alarm at low warmth (< 1 segment left): last segment + rotor go dull red (the game would pulse them).
# Sizes 22 cm and 28 cm housing. States full / 45 / 5 / 0 %, plus fade stages of one segment.
# Run: blender -b --python back_heater_v03.py   (env SAVE=1 saves the .blend)
import bpy, math, os
from mathutils import Vector
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "renders"); os.makedirs(OUT, exist_ok=True)
GREYL = (0.7, 0.72, 0.75)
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
SEG_OFF = mat("segoff", (0.03, 0.03, 0.03), 0.5, 0, GREYL, 0.07)
M_steam = mat("steam", (0.9, 0.92, 0.95), 1.0, 0, (0.9, 0.92, 0.95), 0.25, alpha=0.45)
AMB = (1.0, 0.36, 0.06); EMB = (1.0, 0.13, 0.02); RED = (0.85, 0.05, 0.03)
def seg_mat(name, f, alarm):   # f = 1 full burning segment ... 0 dark; fading = dims and reddens like a cooling coil
    if alarm: return mat(name, (0.05, 0.01, 0.01), 0.4, 0, RED, 0.3 + 0.6 * f)
    col = tuple(EMB[i] + (AMB[i] - EMB[i]) * f for i in range(3)); return mat(name, (0.05, 0.02, 0.01), 0.4, 0, col, 0.08 + 0.92 * f ** 1.2)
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
def breath(key, stam):
    if stam <= 0: return
    for r, dx, dz in [(0.05, -0.20, 1.66), (0.07, -0.27, 1.70)]:
        bpy.ops.mesh.primitive_uv_sphere_add(radius=r * (0.6 + stam), segments=16, ring_count=8, location=(1.27 + dx, -0.05, dz)); own(key, bpy.context.active_object, M_steam)
C0 = hit(1.27, 1.31)
def heater(key, W, s=1.0, stam=0.3):
    """W = warmth 0..1; s = size factor (1 = 22 cm, 1.27 = 28 cm)."""
    C = C0 + Vector((0, 0.032, 0)); RH = 0.11 * s
    disc(key, STEEL, RH, 0.05, C0); ring(key, STEEL, RH, 0.008 * s, C + Vector((0, 0.006, 0)))
    for sx in (-1, 1): box(key, STEEL, 0.025, 0.05, 0.03, C0 + Vector((sx * 0.10 * s, 0.0, -0.10 * s)))
    disc(key, DARK, 0.098 * s, 0.01, C + Vector((0, 0.002, 0)))
    f = W * 12; nfull = int(f + 1e-6); frac = f - nfull; alarm = 0 < W < 1 / 12 + 1e-6
    for i in range(12):   # segment 0 at the top, burning order: the highest-numbered lit segment fades first
        a = math.radians(15 + 30 * i)
        if i < nfull: m = seg_mat(f"s{key}{i}", 1.0, alarm)
        elif i == nfull and frac > 0.01: m = seg_mat(f"s{key}{i}", frac, alarm)
        else: m = SEG_OFF
        box(key, m, 0.036 * s, 0.026 * s, 0.016, C + Vector((-0.083 * s * math.sin(a), 0.007, 0.083 * s * math.cos(a))), -a)
        b = a + math.radians(15); box(key, STEEL, 0.006, 0.034 * s, 0.02, C + Vector((-0.083 * s * math.sin(b), 0.008, 0.083 * s * math.cos(b))), -b)
    ring(key, STEEL, 0.063 * s, 0.004 * s, C + Vector((0, 0.008, 0)))   # divider between rotor and coil ring
    # centre rotor behind a grille: glow = working, blurred blades = spinning; red + still at the alarm
    if W <= 0: rm = mat(f"rot{key}", (0.03, 0.02, 0.02), 0.5)
    elif alarm: rm = mat(f"rot{key}", (0.05, 0.01, 0.01), 0.4, 0, RED, 0.55)
    else: rm = mat(f"rot{key}", (0.05, 0.02, 0.01), 0.4, 0, AMB, 0.35 + 0.45 * min(1, W / 0.45))
    disc(key, rm, 0.056 * s, 0.006, C + Vector((0, 0.009, 0)))
    blade = mat(f"bl{key}", (0.02, 0.02, 0.02), 0.4, alpha=0.35 if W > 1 / 12 else 0.9)
    for i in range(5): box(key, blade, 0.02 * s, 0.10 * s, 0.004, C + Vector((0, 0.014, 0)), math.radians(36 * i + 10))
    disc(key, STEEL, 0.013 * s, 0.01, C + Vector((0, 0.017, 0)))
    for i in range(5): box(key, STEEL, 2 * 0.056 * s * math.sqrt(max(0.0, 1 - ((i - 2) / 2.6) ** 2)), 0.005, 0.005, C + Vector((0, 0.021, (i - 2) * 0.021 * s)))
    breath(key, stam)
STATES = {"full": (1.0, 0.6), "45": (0.45, 0.3), "5": (0.05, 0.0), "0": (0.0, 0.0)}
for sz, s in (("22", 1.0), ("28", 28 / 22)):
    for st, (w, stam) in STATES.items(): heater(f"{sz}_{st}", w, s, stam)
for k, fr in (("fadeA", 0.9), ("fadeB", 0.5), ("fadeC", 0.15)): heater(k, (5 + fr) / 12, 1.0, 0.3)   # segment 6 at three fade stages
G["bare"] = []; breath("bare", 0.3)
bpy.ops.mesh.primitive_plane_add(size=120, location=(1.27, -0.07, -0.04)); g = bpy.context.active_object; g.data.materials.append(mat("snow", (0.62, 0.64, 0.66), 0.95))
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN")); sc.collection.objects.link(sun); sun.rotation_euler = (math.radians(55), 0, math.radians(-40))
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32; sc.view_settings.view_transform = "Standard"; sc.view_settings.look = "None"
def light(day):
    sun.data.energy = 2.2 if day else 0.03; sun.data.color = (0.92, 0.95, 1.0) if day else (0.6, 0.7, 1.0)
    bg.inputs["Color"].default_value = (0.55, 0.58, 0.62, 1) if day else (0.006, 0.007, 0.010, 1)
def cam_game():   # FollowCamera + CameraSettings: back 1.85, right 0.4, up 1.8, fov 70 vertical, pitch 12
    feet = Vector((1.27, -0.07, 0.0)); right = Vector((-1, 0, 0)); pv = feet + Vector((0, 0, 1.8)) + right * 0.4; p = math.radians(12)
    look = Vector((0, -math.cos(p), -math.sin(p))); cam.location = pv - look * 1.85
    cam.rotation_euler = look.to_track_quat("-Z", "Y").to_euler(); cam.data.sensor_fit = "VERTICAL"; cam.data.angle_y = math.radians(70)
    sc.render.resolution_x, sc.render.resolution_y = 1600, 900
def cam_close():
    tgt = Vector((1.27, 0.2, 1.32)); cam.location = tgt + Vector((0.55, 2.3, 0.3)); cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
    cam.data.sensor_fit = "AUTO"; cam.data.lens = 50; sc.render.resolution_x, sc.render.resolution_y = 600, 700
def cam_macro():
    tgt = C0 + Vector((0, 0.03, 0)); cam.location = tgt + Vector((0.0, 0.75, 0.0)); cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
    cam.data.sensor_fit = "AUTO"; cam.data.lens = 85; sc.render.resolution_x, sc.render.resolution_y = 600, 600
def show(*keys):
    for kk, objs in G.items():
        for o in objs: o.hide_render = kk not in keys
def shot(name, view, day):
    {"game": cam_game, "close": cam_close, "macro": cam_macro}[view](); light(day)
    sc.render.filepath = os.path.join(OUT, f"{name}_{view}_{'day' if day else 'night'}.png"); bpy.ops.render.render(write_still=True)
for sz in ("22", "28"):
    for st in STATES:
        k = f"{sz}_{st}"; show(k); shot(k, "game", False)
        if sz == "22": shot(k, "close", False)
    show(f"{sz}_45"); shot(f"{sz}_45", "game", True)
for k in ("fadeA", "fadeB", "fadeC"): show(k); shot(k, "macro", False)
show("22_45"); shot("22_45", "macro", False)
show("bare"); shot("bare", "game", False); shot("bare", "game", True)
if os.environ.get("SAVE"): bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "back_heater_v03.blend"), copy=True)
print("done")
