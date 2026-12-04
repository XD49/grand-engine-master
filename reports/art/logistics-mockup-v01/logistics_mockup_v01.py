"""Logistics 3D mock-up v01: the picked set, Drag chain + Jib (GM - Logistics concepts v01, A + A; Art sheets 'Art - Logistics lines/arms v01').
Built to the game grid: 1 tile = 1 m, tile centres on whole metres, ground z = 0. Sizes from today's code (Art - Logistics grey boxes s0):
  chain trough 0.92 wide on its tile, items (0.3 m) ride at 0.28 m, scraper bars every 0.5 m; Jib: 180 deg swing, reach 1 tile, 0.9 s round trip (Systems 12-03).
Working as intended, as a seamless 5 s loop:
  ore rides drag chain A (+X, 1 tile/s, one item per 1.25 s) -> Jib 1 picks at tile (1,0), swings 180 deg, drops into the 2x2 machine's hopper (tile 1,2)
  -> the machine presses one bar per 2 ore (every 2.5 s) onto its out tray (tile 2,3) -> Jib 2 picks it and places it on drag chain B (tile 2,5) -> B carries it off (+X).
  Master figure (1.8 m) for scale. Iso camera as the game (yaw 45, pitch 35, ortho).
Run: blender.exe -b --factory-startup --python reports/art/logistics-mockup-v01/logistics_mockup_v01.py
Writes (refuses to overwrite): PH_Logistics_mockup_v01.blend, frames_v01/f###.png, logistics_mockup_v01.gif (640 wide, 15 fps, 5 s; iso on top, third person below), logistics_mockup_v01.png (frame 0, same layout)
"""
import bpy, bmesh, os, sys, math, subprocess, shutil, time
from mathutils import Vector
T0 = time.time()
HERE = os.path.dirname(os.path.abspath(__file__))
BLEND = os.path.join(HERE, "PH_Logistics_mockup_v01.blend"); FDIR = os.path.join(HERE, "frames_v01")
GIF = os.path.join(HERE, "logistics_mockup_v01.gif"); PNG = os.path.join(HERE, "logistics_mockup_v01.png")
if any(os.path.exists(p) for p in (BLEND, FDIR, GIF, PNG)): sys.exit("exists: never overwrite, bump the version")
V = 1.0; TA = 1.25; TB = 2.5; LOOP = 5.0; GFPS = 15; W, H = 640, 400
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene

MATS = {}
def mat(hexc, metal=0.4, rough=0.55, emit=0.0):
    if hexc in MATS: return MATS[hexc]
    m = bpy.data.materials.new("M_" + hexc.strip("#")); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    c = [int(hexc[i:i + 2], 16) / 255 for i in (1, 3, 5)]; c = [x ** 2.2 for x in c] + [1]
    b.inputs["Base Color"].default_value = c; b.inputs["Metallic"].default_value = metal; b.inputs["Roughness"].default_value = rough
    if emit: b.inputs["Emission Color"].default_value = c; b.inputs["Emission Strength"].default_value = emit
    MATS[hexc] = m; return m
STEEL, DARK, YEL, PALE, ORE, GROUND, LINE, CHAIN = "#6B6E78", "#3E4046", "#D9A21B", "#C9C3B6", "#8A4A3A", "#3A2E26", "#4B3E34", "#2A2B2F"
def box(name, lo, hi, col, parent=None, **k):
    me = bpy.data.meshes.new(name); bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    o.scale = [hi[i] - lo[i] for i in range(3)]; o.location = [(hi[i] + lo[i]) / 2 for i in range(3)]; o.data.materials.append(mat(col, **k))
    if parent: bpy.context.view_layer.update(); o.parent = parent; o.matrix_parent_inverse = parent.matrix_world.inverted()
    return o
def cyl(name, c, r, h, col, axis="Z", parent=None, n=16, **k):
    bpy.ops.mesh.primitive_cylinder_add(vertices=n, radius=r, depth=h, location=c); o = bpy.context.object; o.name = name
    if axis == "X": o.rotation_euler = (0, math.pi / 2, 0)
    if axis == "Y": o.rotation_euler = (math.pi / 2, 0, 0)
    o.data.materials.append(mat(col, **k))
    if parent: bpy.context.view_layer.update(); o.parent = parent; o.matrix_parent_inverse = parent.matrix_world.inverted()
    return o
def empty(name, loc):
    e = bpy.data.objects.new(name, None); sc.collection.objects.link(e); e.location = loc; bpy.context.view_layer.update(); return e

# ---------------- ground with the tile grid ----------------
box("Ground", (-4.5, -2.5, -0.05), (7.5, 7.5, 0), GROUND, metal=0, rough=0.95)
for x in range(-4, 8): box("GridX", (x - 0.5 - 0.01, -2.5, 0), (x - 0.5 + 0.01, 7.5, 0.002), LINE, metal=0, rough=1)
for y in range(-2, 8): box("GridY", (-4.5, y - 0.5 - 0.01, 0), (7.5, y - 0.5 + 0.01, 0.002), LINE, metal=0, rough=1)

# ---------------- drag chain: trough 0.92 wide, floor at 0.12, walls to 0.34, sprocket boxes at the ends ----------------
def drag_chain(name, x0, x1, y):
    box(name + "_Floor", (x0, y - 0.46, 0), (x1, y + 0.46, 0.12), DARK)
    box(name + "_Chain", (x0, y - 0.07, 0.12), (x1, y + 0.07, 0.145), CHAIN, metal=0.8, rough=0.4)
    for s in (-1, 1):
        box(name + "_Wall", (x0, y + s * 0.46 - 0.04, 0.12), (x1, y + s * 0.46 + 0.04, 0.34), STEEL)
        box(name + "_Rim", (x0, y + s * 0.46 - 0.05, 0.34), (x1, y + s * 0.46 + 0.05, 0.37), YEL, metal=0.2)
    for xe in (x0 - 0.25, x1 + 0.25):
        box(name + "_Box", (xe - 0.25, y - 0.5, 0), (xe + 0.25, y + 0.5, 0.62), STEEL)
        box(name + "_BoxCap", (xe - 0.27, y - 0.52, 0.62), (xe + 0.27, y + 0.52, 0.66), YEL, metal=0.2)
        cyl(name + "_Sprocket", (xe, y - 0.51, 0.33), 0.2, 0.04, DARK, axis="Y", n=12)
    return dict(x0=x0, x1=x1, y=y, bars=[box(name + "_Bar", (-0.03, -0.4, 0.145), (0.03, 0.4, 0.2), PALE, metal=0.6, rough=0.35) for _ in range(int((x1 - x0) / 0.5))])
CA = drag_chain("ChainA", -2.5, 1.5, 0.0)      # tiles x -2..1, flows +X; Jib 1 picks from tile (1, 0)
CB = drag_chain("ChainB", 1.5, 5.5, 5.0)       # tiles x 2..5; Jib 2 places on tile (2, 5)

# ---------------- machine, 2 x 2 tiles (x 1..2, y 2..3): body, hopper on (1,2), press on (1,3), out tray on (2,3) ----------------
box("Mach_Body", (0.55, 1.55, 0), (2.45, 3.45, 0.55), STEEL)
box("Mach_Trim", (0.53, 1.53, 0.55), (2.47, 3.47, 0.6), YEL, metal=0.2)
for (a, b) in (((0.68, 1.68), (1.32, 1.74)), ((0.68, 2.26), (1.32, 2.32)), ((0.68, 1.68), (0.74, 2.32)), ((1.26, 1.68), (1.32, 2.32))):
    box("Mach_Hopper", (a[0], a[1], 0.6), (b[0], b[1], 0.9), DARK)
box("Mach_Press", (0.65, 2.65, 0.6), (1.35, 3.35, 1.7), STEEL); box("Mach_PressCap", (0.62, 2.62, 1.7), (1.38, 3.38, 1.76), YEL, metal=0.2)
press = box("Mach_PressHead", (0.8, 2.5, 0.75), (1.2, 2.66, 1.05), DARK)     # slides down on the press's front face each cycle
cyl("Mach_Stack", (2.2, 2.2, 1.0), 0.12, 0.9, DARK)
box("Mach_Tray", (1.68, 2.68, 0.6), (2.32, 3.32, 0.64), DARK)
box("Mach_Window", (0.9, 1.54, 0.18), (1.4, 1.56, 0.42), "#FF7A2E", metal=0, rough=0.5, emit=2.0)   # furnace glow on the front

# ---------------- jibs: post, crank housing, 1.0 m boom at z 1.3, hook on a chain ----------------
def jib(name, x, y):
    box(name + "_Base", (x - 0.3, y - 0.3, 0), (x + 0.3, y + 0.3, 0.12), STEEL)
    box(name + "_BaseRim", (x - 0.31, y - 0.31, 0.12), (x + 0.31, y + 0.31, 0.15), YEL, metal=0.2)
    cyl(name + "_Post", (x, y, 0.7), 0.11, 1.1, STEEL)
    piv = empty(name + "_Pivot", (x, y, 0))
    box(name + "_Housing", (x - 0.17, y - 0.17, 1.15), (x + 0.17, y + 0.17, 1.42), YEL, parent=piv, metal=0.2)
    cyl(name + "_Crank", (x + 0.2, y, 1.28), 0.05, 0.08, DARK, axis="X", parent=piv)
    box(name + "_Boom", (x - 0.06, y - 1.06, 1.24), (x + 0.06, y + 0.12, 1.36), STEEL, parent=piv)
    rope = cyl(name + "_Rope", (0, 0, 0), 0.015, 1.0, CHAIN, metal=0.8)
    hook = box(name + "_Hook", (-0.12, -0.12, -0.05), (0.12, 0.12, 0.05), YEL, metal=0.3)
    for s in (-1, 1): box(name + "_Claw", (s * 0.11 - 0.02, -0.03, -0.17), (s * 0.11 + 0.02, 0.03, -0.05), DARK, parent=hook)
    return dict(x=x, y=y, piv=piv, rope=rope, hook=hook)
J1 = jib("Jib1", 1.0, 1.0); J2 = jib("Jib2", 2.0, 4.0)
# Master for scale (1.8 m)
box("Master_Legs", (-1.75, 2.85, 0), (-1.45, 3.05, 0.85), "#5A5F55"); box("Master_Body", (-1.82, 2.82, 0.85), (-1.38, 3.08, 1.5), "#6E7366")
cyl("Master_Head", (-1.6, 2.95, 1.64), 0.12, 0.28, "#4F534B"); box("Master_Band", (-1.83, 2.81, 1.2), (-1.37, 3.09, 1.26), YEL, metal=0.2)

ORES = [cyl("Ore", (0, 0, -5), 0.16, 0.26, ORE, n=6, metal=0.1, rough=0.8) for _ in range(10)]
BARS = [box("Bar", (-0.18, -0.09, -0.07), (0.18, 0.09, 0.07), PALE, metal=0.7, rough=0.3) for _ in range(6)]

# ---------------- motion ----------------
def ss(a, b, u): u = min(1, max(0, (u - a) / (b - a))); return u * u * (3 - 2 * u)
def jib_state(u, T, lo, hi, drop):
    """u = time since the cycle start (s); pick at u = 0.05. Returns swing angle (0 = boom toward -Y), item centre height under the hook, carrying flag."""
    if u < 0.10: a, h = 0.0, lo
    elif u < 0.50: a, h = 180 * ss(0.10, 0.50, u), lo + (hi - lo) * ss(0.10, 0.30, u)
    elif u < 0.60: a, h = 180.0, hi + (drop - hi) * ss(0.50, 0.58, u)
    elif u < 1.00: a, h = 180 * (1 - ss(0.60, 1.00, u)), drop + (hi - drop) * ss(0.60, 0.75, u)
    else: a, h = 0.0, hi + (lo - hi) * ss(T - 0.12, T - 0.02, u)
    return a, h, 0.05 <= u < 0.58
def place_jib(J, a, h):
    J["piv"].rotation_euler = (0, 0, math.radians(a))
    tip = Vector((J["x"], J["y"], 0)) + Vector((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0)) * 1.0
    hz = h + 0.17; J["hook"].location = (tip.x, tip.y, hz); J["hook"].rotation_euler = (0, 0, math.radians(a))
    J["rope"].location = (tip.x, tip.y, (1.24 + hz) / 2); J["rope"].scale = (1, 1, max(0.01, 1.24 - hz))
    return Vector((tip.x, tip.y, h))
def frame(t):
    vis_o, vis_b = [], []
    for C in (CA, CB):
        L = C["x1"] - C["x0"]
        for i, b in enumerate(C["bars"]): b.location = (C["x0"] + (i * 0.5 + V * t) % L, C["y"], 0)
    # jib 1: cycle TA, ore picked at u = 0.05 from tile (1, 0)
    u1 = t % TA; a1, h1, carry1 = jib_state(u1, TA, 0.28, 1.05, 0.8); p1 = place_jib(J1, a1, h1)
    for k in range(-6, 8):
        tk = k * TA + 0.05
        if t < tk:
            x = 1.0 - V * (tk - t)
            if x > -2.45: vis_o.append((x, 0.0, 0.28))
        elif t < tk + 0.53: vis_o.append(tuple(p1)) if carry1 else None
        elif t < tk + 0.63: vis_o.append((1.0, 2.0, 0.8 - (t - tk - 0.53) * 3.0))      # falls into the hopper
    # machine: one bar per 2 ore; press stroke, bar rises on the tray, jib 2 (cycle TB) picks at u = 0.05 + 0.6 offset
    off2 = 0.6; u2 = (t - off2) % TB; a2, h2, carry2 = jib_state(u2, TB, 0.72, 1.05, 0.30); p2 = place_jib(J2, a2, h2)
    press.location.z = 0.9 - 0.12 * math.sin(math.pi * ss(0.0, 1.0, (t - off2 + 1.4) % TB / 0.6)) if (t - off2 + 1.4) % TB < 0.6 else 0.9
    for j in range(-4, 5):
        tj = j * TB + off2 + 0.05
        if tj - 0.9 <= t < tj: vis_b.append((2.0, 3.0, 0.42 + 0.30 * ss(tj - 0.9, tj - 0.6, t)))          # pushed up onto the out tray
        elif tj <= t < tj + 0.53: vis_b.append(tuple(p2)) if carry2 else None
        elif t >= tj + 0.53:
            x = 2.0 + V * (t - tj - 0.53)
            if x < 5.45: vis_b.append((x, 5.0, 0.28 if t > tj + 0.6 else 0.30 - (t - tj - 0.53) * 0.3))
    for pool, vis in ((ORES, vis_o), (BARS, vis_b)):
        for i, o in enumerate(pool):
            if i < len(vis): o.location = vis[i]; o.hide_render = False
            else: o.location = (0, 0, -5); o.hide_render = True

# ---------------- light, camera, render ----------------
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs["Color"].default_value = (0.20, 0.21, 0.24, 1); w.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.8
sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.2; sun.color = (1.0, 0.93, 0.82); so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so)
so.rotation_euler = (math.radians(48), 0, math.radians(-35))
yaw, pitch = math.radians(45), math.radians(35)
dvec = Vector((math.sin(yaw) * math.cos(pitch), math.cos(yaw) * math.cos(pitch), -math.sin(pitch)))
look = Vector((1.4, 2.4, 0.4)); cd = bpy.data.cameras.new("C_iso"); cd.type = "ORTHO"
co = bpy.data.objects.new("C_iso", cd); sc.collection.objects.link(co); co.location = look - dvec * 40
co.rotation_euler = dvec.to_track_quat("-Z", "Y").to_euler(); sc.camera = co
right = Vector((math.cos(yaw), -math.sin(yaw), 0)); up = right.cross(dvec).normalized() * -1
pts = [Vector((x, y, z)) for x in (-3.0, 6.0) for y in (-0.6, 5.6) for z in (0, 1.8)]
rr = [(p - look).dot(right) for p in pts]; uu = [(p - look).dot(up) for p in pts]
cd.ortho_scale = 1.08 * max(max(rr) - min(rr), (max(uu) - min(uu)) * W / H)
cd.shift_x = (max(rr) + min(rr)) / 2 / cd.ortho_scale; cd.shift_y = (max(uu) + min(uu)) / 2 / cd.ortho_scale
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 16; sc.view_settings.view_transform = "Standard"
sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = W, H, 100
frame(0.0); bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("WROTE", BLEND)
N = int(LOOP * GFPS)
# third-person shot (Locked rule: third person is the main view, iso is build mode): eye height 1.7 m behind the Master, looking at the Jib and machine
td = bpy.data.cameras.new("C_thirdperson"); td.lens = 24; tc = bpy.data.objects.new("C_thirdperson", td); sc.collection.objects.link(tc)
tc.location = (-4.6, 1.5, 1.7); tc.rotation_euler = (Vector((1.6, 2.4, 0.5)) - tc.location).to_track_quat("-Z", "Y").to_euler()
TH = 360
for i in range(N):
    frame(i / GFPS)
    sc.camera = co; sc.render.resolution_y = H; sc.render.filepath = os.path.join(FDIR, "f%03d.png" % i); bpy.ops.render.render(write_still=True)
    sc.camera = tc; sc.render.resolution_y = TH; sc.render.filepath = os.path.join(FDIR, "tp", "f%03d.png" % i); bpy.ops.render.render(write_still=True)
print("FRAMES", N, round(time.time() - T0, 1), "s", flush=True)
FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
IN = [FF, "-loglevel", "error", "-framerate", str(GFPS), "-i", os.path.join(FDIR, "f%03d.png"), "-framerate", str(GFPS), "-i", os.path.join(FDIR, "tp", "f%03d.png")]
subprocess.run(IN + ["-filter_complex", "[0][1]vstack", "-frames:v", "1", PNG], check=True)   # iso (build mode) on top, third person below
subprocess.run(IN + ["-filter_complex", "[0][1]vstack,split[a][b];[a]palettegen=max_colors=128[p];[b][p]paletteuse=dither=bayer", "-loop", "0", GIF], check=True)
print("WROTE", GIF, "DONE", round(time.time() - T0, 1), "s")
