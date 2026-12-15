# BACK-1 (14 Dec): 4 options for the back read-out (life, warmth, stamina) on grey Body A, Eevee only.
# Same state in every shot: life 70 % with food refilling (+15 % shown as the refill), warmth 45 %, stamina 30 %.
# Opens BodyA_gate3.blend read only, saves nothing over it. Renders: back_readout_v01/renders/{opt}_{play|close}_{day|night}.png
# Run: blender -b --python back_readout_v01.py   (env OPTS=A,B,C,D to limit)
import bpy, math, os
from mathutils import Vector, Matrix
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "renders"); os.makedirs(OUT, exist_ok=True)
LIFE, FOOD, WARM, STAM = 0.70, 0.15, 0.45, 0.30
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
cyl("B", M_warm(WARM * 1.6), 0.066, 0.02, loc, n, 0.022, "Y", 24)                       # glow strength = warmth
for k in range(5): box("B", STEEL, (0.14, 0.008, 0.01), loc + Vector((0, 0, -0.05 + k * 0.025)), n, 0.034)  # grille bars
loc2, n2 = hit(1.27, 1.585)
cyl("B", STEEL, 0.03, 0.03, loc2, Vector((0, 1, 0)), 0.01, "Y")
sph("B", M_life(LIFE * 1.3), 0.022, loc2, Vector((0, 1, 0)), 0.03)                        # heartbeat lamp at the collar
cyl("B", M_food, 0.034, 0.006, loc2, Vector((0, 1, 0)), 0.028, "Y", 24)                   # food: soft halo ring round it
for sx in (1.085, 1.455):                                                                 # exhaust: tops of the side tanks
    tl, tn = Vector((sx, 0.16, 1.66)), Vector((0, 0, 1))
    for k, (r, dz, dx) in enumerate([(0.03, 0.05, 0), (0.042, 0.11, 0.02), (0.05, 0.18, 0.05)][: 2 if STAM < 0.5 else 3]):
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
for k, (r, dx, dz) in enumerate([(0.05, -0.20, 1.66), (0.07, -0.27, 1.70)]):   # stamina: short fast breath clouds beside the hood
    sph("D", M_steam, r * (0.6 + STAM), Vector((1.27 + dx, -0.05, dz)), Vector((0, 0, 1)), 0)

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
    sun.hide_render = not day; spot.hide_render = day
    bg.inputs["Color"].default_value = (0.55, 0.58, 0.62, 1) if day else (0.004, 0.005, 0.007, 1)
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
def cam_close():
    tgt = Vector((1.27, 0.2, 1.32)); cam.location = tgt + Vector((0.55, 2.3, 0.3))
    cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
    spot.location = cam.location + Vector((0.1, 0, -0.1)); spot.rotation_euler = cam.rotation_euler; spot.data.energy = 60; spot.data.spot_size = math.radians(40)
    sc.render.resolution_x, sc.render.resolution_y = 600, 700
OPTS = os.environ.get("OPTS", "A,B,C,D").split(",")
VIEWS = os.environ.get("VIEWS", "close,play").split(",")
for opt in OPTS:
    show(opt)
    for v in VIEWS:
        (cam_close if v == "close" else cam_play)()
        for day in (True, False): shot(f"{opt}_{v}", day)
if os.environ.get("SAVE"): bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "back_readout_v01.blend"), copy=True)
print("done")
