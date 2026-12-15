# BACK-1 v04 (14 Dec): option F = E + a faint lit rim round each glass and a brighter tick at the top, so the full
# length shows in the dark (neutral grey light, no colour). Only F is new; run with OPTS=F VIEWS=game.
# v03 header: v02 + option E (Lead's candidate: A's warmth + life glasses, no stamina glass; stamina = D's lit
# pack fan + breath) and the bad state for every option (STATE=bad).
# v02 header: Lead notes: game follow camera (FollowCamera CameraSettings: boom 1.85 m, pivot 1.8 m up + 0.4 m right,
# vertical FOV 70, pitch 12 down), night lit only by the lights themselves (no camera spot), a second stamina cue for B and D,
# and a bad-moment state (env STATE=bad).
# v01 header: 4 options for the back read-out (life, warmth, stamina) on grey Body A, Eevee only.
# Same state in every shot: life 70 % with food refilling (+15 % shown as the refill), warmth 45 %, stamina 30 %.
# Opens BodyA_gate3.blend read only, saves nothing over it. Renders: back_readout_v01/renders/{opt}_{play|close}_{day|night}.png
# Run: blender -b --python back_readout_v04.py   (env OPTS=A,B,C,D to limit)
import bpy, math, os
from mathutils import Vector, Matrix
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "renders"); os.makedirs(OUT, exist_ok=True)
BAD = os.environ.get("STATE") == "bad"
LIFE, FOOD, WARM, STAM = (0.20, 0.0, 0.05, 0.0) if BAD else (0.70, 0.15, 0.45, 0.30)
BEAT = 2.6 if BAD else 1.0   # B: below 25 % life the heartbeat races; the shot is taken on a beat
AMBER = (1.0, 0.36, 0.06); WHITE = (0.85, 0.92, 1.0)

bpy.ops.wm.open_mainfile(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/A/BodyA_gate3.blend")
sc = bpy.context.scene
for o in list(bpy.data.objects):
    if o.name == "Mannequin" or o.type in {"CAMERA", "LIGHT"}: o.hide_render = True; o.hide_viewport = True
dg = bpy.context.evaluated_depsgraph_get()
def hit(x, z):
    ok, loc, n, *_ = sc.ray_cast(dg, Vector((x, 3, z)), Vector((0, -1, 0)))
    return (loc, n) if ok else (Vector((x, 0.3, z)), Vector((0, 1, 0)))

def mat(name, col=(0.2, 0.2, 0.2), rough=0.5, metal=0.0, emit=None, es=0.0, alpha=1.0):
    m = bpy.data.materials.new(name); m.use_nodes = True; p = m.node_tree.nodes["Principled BSDF"]
    p.inputs["Base Color"].default_value = (*col, 1); p.inputs["Roughness"].default_value = rough; p.inputs["Metallic"].default_value = metal
    if emit: p.inputs["Emission Color"].default_value = (*emit, 1); p.inputs["Emission Strength"].default_value = es
    if alpha < 1: p.inputs["Alpha"].default_value = alpha; m.surface_render_method = "BLENDED"
    return m
STEEL = mat("steel", (0.16, 0.17, 0.18), 0.45, 0.9)
GLASS = mat("glass_empty", (0.035, 0.04, 0.045), 0.15)
def M_warm(k=1.0): return mat("warm", (0.08, 0.03, 0.01), 0.4, 0, AMBER, 1.5 * k)
def M_life(k=1.0): return mat("life", (0.7, 0.75, 0.8), 0.4, 0, WHITE, 1.3 * k)
M_food = mat("food", (0.12, 0.13, 0.14), 0.4, 0, WHITE, 0.35)
M_stam = mat("stam", (0.55, 0.56, 0.57), 0.6)                       # no colour, no light: a plain pale fill
M_steam = mat("steam", (0.9, 0.92, 0.95), 1.0, 0, (0.9, 0.92, 0.95), 0.25, alpha=0.45)

GROUPS = {}
def add(opt, o, m):
    o.data.materials.clear(); o.data.materials.append(m); GROUPS.setdefault(opt, []).append(o); return o
def place(o, loc, n, push):   # parts are built in world axes; the back faces +Y, so push = out of the back
    o.location = loc + n * push
def box(opt, m, size, at, n, push):
    bpy.ops.mesh.primitive_cube_add(size=1); o = bpy.context.active_object; o.scale = (size[0], size[2], size[1]); bpy.ops.object.transform_apply(scale=True)
    place(o, at, n, push); return add(opt, o, m)
def cyl(opt, m, r, h, at, n, push, axis="Y", v=16):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=h); o = bpy.context.active_object
    if axis == "Y": o.rotation_euler = (math.pi / 2, 0, 0); bpy.ops.object.transform_apply(rotation=True)
    place(o, at, n, push); return add(opt, o, m)
def sph(opt, m, r, at, n, push):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=r, segments=16, ring_count=8); o = bpy.context.active_object; place(o, at, n, push); return add(opt, o, m)

# ---------- A: three sight glasses in one steel plate on the pack panel ----------
loc, n = hit(1.27, 1.30); n = Vector((0, 1, 0))
box("A", STEEL, (0.22, 0.31, 0.10), loc, n, 0.0)
def glass(x, w, frac, m, extra=0.0, mextra=None):
    H = 0.26; b = loc + Vector((x, 0, -H / 2))
    box("A", GLASS, (w, H, 0.012), loc + Vector((x, 0, 0)), n, 0.052)
    box("A", m, (w * 0.8, H * frac, 0.014), b + Vector((0, 0, H * frac / 2)), n, 0.055)
    if extra: box("A", mextra, (w * 0.8, H * extra, 0.013), b + Vector((0, 0, H * frac + H * extra / 2)), n, 0.055)
glass(0.065, 0.03, LIFE, M_life(), FOOD, M_food)    # life: thin, white; food = faint white above it, creeping up
glass(0.0, 0.07, WARM, M_warm())                      # warmth: wide, amber, centre
glass(-0.065, 0.03, STAM, M_stam)                      # stamina: thin, plain pale, no light

# ---------- B: machine signs: heater porthole, heartbeat lamp, exhaust steam ----------
loc, n = hit(1.27, 1.22); n = Vector((0, 1, 0))
cyl("B", STEEL, 0.085, 0.03, loc, n, 0.012, "Y", 24)
mw = mat("warmport", (0.05, 0.02, 0.01), 0.4, 0, (1.0, 0.12 + 0.24 * min(1, WARM / 0.45), 0.02), 1.5 * (WARM * 1.6) ** 1.5)   # dims and reddens like a dying ember
cyl("B", mw, 0.066, 0.02, loc, n, 0.022, "Y", 24)                       # glow strength = warmth
for k in range(5): box("B", STEEL, (0.14, 0.008, 0.01), loc + Vector((0, 0, -0.05 + k * 0.025)), n, 0.034)  # grille bars
loc2, n2 = hit(1.27, 1.585)
cyl("B", STEEL, 0.03, 0.03, loc2, Vector((0, 1, 0)), 0.01, "Y")
sph("B", M_life(max(LIFE, 0.25) * 1.3 * BEAT), 0.022 * (1.25 if BAD else 1), loc2, Vector((0, 1, 0)), 0.03)                        # heartbeat lamp at the collar
cyl("B", M_food, 0.034, 0.006, loc2, Vector((0, 1, 0)), 0.028, "Y", 24)                   # food: soft halo ring round it
M_ring = mat('stamring', (0.05, 0.05, 0.05), 0.5, 0, (0.75, 0.75, 0.75), 1.2 * STAM)    # no colour; dark when empty
for sx in (1.085, 1.455):   # second stamina cue, survives the blizzard: a lit pressure ring round each tank valve
    bpy.ops.mesh.primitive_torus_add(major_radius=0.034, minor_radius=0.007, location=(sx, 0.165, 1.635)); add('B', bpy.context.active_object, M_ring)
for sx in (1.085, 1.455):                                                                 # exhaust: tops of the side tanks
    tl, tn = Vector((sx, 0.16, 1.66)), Vector((0, 0, 1))
    for k, (r, dz, dx) in enumerate([(0.03, 0.05, 0), (0.042, 0.11, 0.02), (0.05, 0.18, 0.05)][: 0 if STAM <= 0 else (2 if STAM < 0.5 else 3)]):
        sph("B", M_steam, r * (0.6 + STAM), tl + Vector((dx * (1 if sx > 1.27 else -1), 0, dz)), tn, 0)

# ---------- C: a halo ring behind the shoulders, three arcs ----------
cen = Vector((1.27, 0.40, 1.47)); RX = math.pi / 2
def arc(opt, m, R, t, frac, start=90.0):
    a0 = math.radians(start); a1 = a0 - 2 * math.pi * frac; seg = max(3, int(64 * frac))
    bpy.ops.curve.primitive_bezier_circle_add(radius=R); c = bpy.context.active_object
    pts = [(cen.x + R * math.cos(a0 + (a1 - a0) * i / seg), cen.y, cen.z + R * math.sin(a0 + (a1 - a0) * i / seg)) for i in range(seg + 1)]
    cd = bpy.data.curves.new("arc", "CURVE"); cd.dimensions = "3D"; cd.bevel_depth = t; cd.bevel_resolution = 2
    sp = cd.splines.new("POLY"); sp.points.add(len(pts) - 1)
    for p, q in zip(sp.points, pts): p.co = (*q, 1)
    o = bpy.data.objects.new("arc", cd); sc.collection.objects.link(o); bpy.data.objects.remove(c)
    o.data.materials.append(m); GROUPS.setdefault(opt, []).append(o); return o
arc("C", STEEL, 0.26, 0.007, 1.0)
arc("C", M_warm(), 0.26, 0.011, WARM)                             # outer: warmth, amber
arc("C", STEEL, 0.215, 0.006, 1.0)
arc("C", M_life(), 0.215, 0.009, LIFE)                             # middle: life, white
arc("C", M_food, 0.215, 0.009, FOOD, 90 - 360 * LIFE)              # food refill: dim white ahead of it
arc("C", STEEL, 0.18, 0.005, 1.0)
arc("C", M_stam, 0.18, 0.008, STAM)                               # inner: stamina, plain
for sx in (-1, 1):  # two struts from the pack
    s = arc("C", STEEL, 0.0, 0.0, 0.0); bpy.data.objects.remove(s); GROUPS["C"].pop()
    bpy.ops.mesh.primitive_cylinder_add(radius=0.008, depth=0.2, location=(1.27 + sx * 0.12, 0.31, 1.40)); o = bpy.context.active_object
    o.rotation_euler = (math.radians(70), 0, 0); add("C", o, STEEL)

# ---------- D: the gear itself: heater coils round the side tanks, strap lamps, breath ----------
for sx in (1.085, 1.455):
    zb, zt = 1.12, 1.58
    for k in range(10):
        z = zb + (zt - zb) * (k + 0.5) / 10
        lit = (k + 0.5) / 10 <= WARM
        bpy.ops.mesh.primitive_torus_add(major_radius=0.05, minor_radius=0.010, location=(sx, 0.175, z)); o = bpy.context.active_object
        add("D", o, M_warm(1.3) if lit else STEEL)
for sx in (1.17, 1.37):                                           # life: two lamps on the shoulder straps
    l, nn = hit(sx, 1.56)
    sph("D", M_life(LIFE * 1.4), 0.018, l, Vector((0, 1, 0)), 0.02)
    cyl("D", M_food, 0.028, 0.005, l, Vector((0, 1, 0)), 0.018, "Y", 20)
lf, nf = hit(1.27, 1.06)   # second stamina cue: the pack fan behind a round grille, lit grey, spins and glows with stamina
cyl('D', STEEL, 0.06, 0.03, lf, Vector((0, 1, 0)), 0.03, 'Y', 24)
cyl('D', mat('fan', (0.05, 0.05, 0.05), 0.5, 0, (0.75, 0.75, 0.75), 1.3 * STAM), 0.048, 0.02, lf, Vector((0, 1, 0)), 0.04, 'Y', 24)
for k in range(3): box('D', STEEL, (0.004, 0.10, 0.01), lf + Vector((0, 0, 0)), Vector((0, 1, 0)), 0.052).rotation_euler = (0, k * 1.047, 0)
for k, (r, dx, dz) in enumerate([(0.05, -0.20, 1.66), (0.07, -0.27, 1.70)][: 0 if STAM <= 0 else 2]):   # stamina: short fast breath clouds beside the hood
    sph("D", M_steam, r * (0.6 + STAM), Vector((1.27 + dx, -0.05, dz)), Vector((0, 0, 1)), 0)

# ---------- E (Lead's candidate): A's two lit glasses, no stamina glass; stamina = lit pack fan + breath ----------
loc, n = hit(1.27, 1.30); n = Vector((0, 1, 0))
box("E", STEEL, (0.15, 0.31, 0.10), loc + Vector((0.012, 0, 0)), n, 0.0)
def glassE(x, w, frac, m, extra=0.0, mextra=None):
    H = 0.26; b = loc + Vector((x, 0, -H / 2))
    box("E", GLASS, (w, H, 0.012), loc + Vector((x, 0, 0)), n, 0.052)
    box("E", m, (w * 0.8, H * frac, 0.014), b + Vector((0, 0, H * frac / 2)), n, 0.055)
    if extra: box("E", mextra, (w * 0.8, H * extra, 0.013), b + Vector((0, 0, H * frac + H * extra / 2)), n, 0.055)
glassE(0.05, 0.03, LIFE, M_life(), FOOD, M_food)      # life: thin, white (screen left)
glassE(-0.015, 0.07, WARM, M_warm())                  # warmth: wide, amber
cyl('E', STEEL, 0.06, 0.03, lf, Vector((0, 1, 0)), 0.03, 'Y', 24)
cyl('E', mat('fanE', (0.05, 0.05, 0.05), 0.5, 0, (0.75, 0.75, 0.75), 1.3 * STAM), 0.048, 0.02, lf, Vector((0, 1, 0)), 0.04, 'Y', 24)
for k in range(3): box('E', STEEL, (0.004, 0.10, 0.01), lf, Vector((0, 1, 0)), 0.052).rotation_euler = (0, k * 1.047, 0)
for k, (r, dx, dz) in enumerate([(0.05, -0.20, 1.66), (0.07, -0.27, 1.70)][: 0 if STAM <= 0 else 2]):
    sph("E", M_steam, r * (0.6 + STAM), Vector((1.27 + dx, -0.05, dz)), Vector((0, 0, 1)), 0)

# ---------- F: E + lit rim and top tick ----------
M_rim = mat("rim", (0.03, 0.03, 0.03), 0.5, 0, (0.7, 0.72, 0.75), 0.22)    # faint neutral rim: the glass's full length
M_tick = mat("tick", (0.05, 0.05, 0.05), 0.5, 0, (0.8, 0.82, 0.85), 0.9)   # brighter tick: the top (= full)
loc, n = hit(1.27, 1.30); n = Vector((0, 1, 0))
box("F", STEEL, (0.15, 0.31, 0.10), loc + Vector((0.012, 0, 0)), n, 0.0)
def glassF(x, w, frac, m, extra=0.0, mextra=None):
    H = 0.26; b = loc + Vector((x, 0, -H / 2)); t = 0.004
    box("F", GLASS, (w, H, 0.012), loc + Vector((x, 0, 0)), n, 0.052)
    for sx in (-1, 1): box("F", M_rim, (t, H, 0.006), loc + Vector((x + sx * (w / 2 + t / 2), 0, 0)), n, 0.058)
    box("F", M_rim, (w + 2 * t, t, 0.006), b + Vector((0, 0, -t / 2)), n, 0.058)
    box("F", M_tick, (w + 0.014, 0.007, 0.007), b + Vector((0, 0, H + 0.0035)), n, 0.058)
    box("F", m, (w * 0.8, H * frac, 0.014), b + Vector((0, 0, H * frac / 2)), n, 0.055)
    if extra: box("F", mextra, (w * 0.8, H * extra, 0.013), b + Vector((0, 0, H * frac + H * extra / 2)), n, 0.055)
glassF(0.05, 0.03, LIFE, M_life(), FOOD, M_food)
glassF(-0.015, 0.07, WARM, M_warm())
cyl('F', STEEL, 0.06, 0.03, lf, Vector((0, 1, 0)), 0.03, 'Y', 24)
cyl('F', mat('fanF', (0.05, 0.05, 0.05), 0.5, 0, (0.75, 0.75, 0.75), 1.3 * STAM), 0.048, 0.02, lf, Vector((0, 1, 0)), 0.04, 'Y', 24)
for k in range(3): box('F', STEEL, (0.004, 0.10, 0.01), lf, Vector((0, 1, 0)), 0.052).rotation_euler = (0, k * 1.047, 0)
for k, (r, dx, dz) in enumerate([(0.05, -0.20, 1.66), (0.07, -0.27, 1.70)][: 0 if STAM <= 0 else 2]):
    sph("F", M_steam, r * (0.6 + STAM), Vector((1.27 + dx, -0.05, dz)), Vector((0, 0, 1)), 0)

# ---------- scene ----------
bpy.ops.mesh.primitive_plane_add(size=120, location=(1.27, -0.07, -0.04)); g = bpy.context.active_object
g.data.materials.append(mat("snow", (0.62, 0.64, 0.66), 0.95))
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 50
sun = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN")); sc.collection.objects.link(sun)
sun.data.energy = 2.2; sun.data.color = (0.92, 0.95, 1.0); sun.rotation_euler = (math.radians(55), 0, math.radians(-40))
spot = bpy.data.objects.new("Flashlight", bpy.data.lights.new("Flashlight", "SPOT")); sc.collection.objects.link(spot)
spot.data.spot_blend = 0.4; spot.data.color = (1.0, 0.97, 0.9)
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32
sc.view_settings.view_transform = "Standard"; sc.view_settings.look = "None"
def shot(tag, day):
    sun.hide_render = False; spot.hide_render = True
    sun.data.energy = 2.2 if day else 0.03; sun.data.color = (0.92, 0.95, 1.0) if day else (0.6, 0.7, 1.0)
    bg.inputs["Color"].default_value = (0.55, 0.58, 0.62, 1) if day else (0.006, 0.007, 0.010, 1)
    sc.render.filepath = os.path.join(OUT, f"{tag}_{'day' if day else 'night'}.png"); bpy.ops.render.render(write_still=True)
def show(opt):
    for k, objs in GROUPS.items():
        for o in objs: o.hide_render = (k != opt)
def cam_play():   # the 14.5 m follow camera of the frost play shots, rendered at 2x so the board can crop
    tgt = Vector((1.27, -0.07, 0.9)); cam.location = tgt + Vector((1.2, 14.5, 2.6))
    cam.rotation_euler = (Vector((1.27, -0.07, 1.3)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    spot.location = cam.location + Vector((0.2, 0, -0.3)); spot.rotation_euler = (tgt - spot.location).to_track_quat("-Z", "Y").to_euler()
    spot.data.energy = 140 * (14.8 / 3.2) ** 2; spot.data.spot_size = math.radians(12)
    sc.render.resolution_x, sc.render.resolution_y = 1040, 1400
def cam_game():   # GrandEngine FollowCamera + CameraSettings (back 1.85, right 0.4, up 1.8, fov 70 vertical, start pitch 12)
    feet = Vector((1.27, -0.07, 0.0)); fwd = Vector((0, -1, 0)); right = Vector((-1, 0, 0))   # Body A faces -Y
    pv = feet + Vector((0, 0, 1.8)) + right * 0.4; pitch = math.radians(12)
    look = Vector((fwd.x * math.cos(pitch), fwd.y * math.cos(pitch), -math.sin(pitch)))
    cam.location = pv - look * 1.85; cam.rotation_euler = look.to_track_quat('-Z', 'Y').to_euler()
    cam.data.sensor_fit = 'VERTICAL'; cam.data.angle_y = math.radians(70)
    sc.render.resolution_x, sc.render.resolution_y = 1600, 900
def cam_close():
    cam.data.sensor_fit = 'AUTO'; cam.data.lens = 50
    tgt = Vector((1.27, 0.2, 1.32)); cam.location = tgt + Vector((0.55, 2.3, 0.3))
    cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
    spot.location = cam.location + Vector((0.1, 0, -0.1)); spot.rotation_euler = cam.rotation_euler; spot.data.energy = 60; spot.data.spot_size = math.radians(40)
    sc.render.resolution_x, sc.render.resolution_y = 600, 700
OPTS = os.environ.get("OPTS", "F").split(",")
VIEWS = os.environ.get("VIEWS", "game,close").split(",")
for opt in OPTS:
    show(opt)
    for v in VIEWS:
        {'close': cam_close, 'play': cam_play, 'game': cam_game}[v]()
        for day in ((False,) if BAD else (True, False)): shot(f"{opt}_{v}{'_bad' if BAD else ''}", day)
if os.environ.get("SAVE"): bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "back_readout_v04.blend"), copy=True)
print("done")
