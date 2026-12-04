"""Logistics 3D mock-up v02: three options that do not read as Factorio (director on v01: "very nice but it looks just like factorio").
Kept from v01: the loop (ore in -> Jib 1 -> 2x2 machine -> Jib 2 -> out), the Jib, the 5 s seamless loop, 1 tile = 1 m, the third-person view.
Dropped: flat belts in grey lanes, the drawn tile grid, items riding in a row on a floor-level belt.
  A  buckets : ore rides in buckets hanging from an overhead cable (towers + sheaves, empties return on a second cable); out the same way.
  B  carts   : ore rides in small tipping carts on rails, coming out of and going into tunnel portals; out the same way.
  C  chutes  : ore pours from a bin on stilts down an iron chute onto a pick tray; bars slide down an out-chute into a wagon; a yard crane swings behind.
Hooded Master (1.8 m) for scale. Warm dusk light, rusted iron + brass, engine tower in the distance. Eevee.
Run: blender.exe -b --factory-startup --python reports/art/logistics-mockup-v02/logistics_mockup_v02.py -- <A|B|C> [quick]
Writes (refuses to overwrite): PH_Logistics_mockup_v02_<opt>.blend, frames_v02_<opt>/f###.png (third person 640x360),
  iso_v02_<opt>.png (frame 0, build-mode iso 640x400), logistics_mockup_v02_<opt>.gif (third person, 15 fps, 5 s)
"""
import bpy, bmesh, os, sys, math, subprocess, shutil, time
from mathutils import Vector
T0 = time.time(); HERE = os.path.dirname(os.path.abspath(__file__))
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
OPT = ARGS[0].upper() if ARGS else "A"; QUICK = "quick" in ARGS
assert OPT in "ABC"
SUF = ("quick_" if QUICK else "") + "v02_" + OPT
BLEND = os.path.join(HERE, "PH_Logistics_mockup_%s.blend" % SUF); FDIR = os.path.join(HERE, "frames_%s" % SUF)
GIF = os.path.join(HERE, "logistics_mockup_%s.gif" % SUF); ISO = os.path.join(HERE, "iso_%s.png" % SUF)
if not QUICK and any(os.path.exists(p) for p in (BLEND, FDIR, GIF, ISO)): sys.exit("exists: never overwrite, bump the version")
V = 1.0; TA = 1.25; TB = 2.5; LOOP = 5.0; GFPS = 15; W, H, TH = 640, 400, 360
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene

MATS = {}
def mat(hexc, metal=0.4, rough=0.6, emit=0.0):
    key = (hexc, metal, rough, emit)
    if key in MATS: return MATS[key]
    m = bpy.data.materials.new("M_" + hexc.strip("#")); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    c = [int(hexc[i:i + 2], 16) / 255 for i in (1, 3, 5)]; c = [x ** 2.2 for x in c] + [1]
    b.inputs["Base Color"].default_value = c; b.inputs["Metallic"].default_value = metal; b.inputs["Roughness"].default_value = rough
    if emit: b.inputs["Emission Color"].default_value = c; b.inputs["Emission Strength"].default_value = emit
    m.diffuse_color = c; MATS[key] = m; return m
RUST, IRON, BRASS, WOOD, ORE, EARTH, STONE, CABLE, PALE, GLOW, CLOTH, CLOTH2 = (
    "#7A4A35", "#3B3634", "#B08A3E", "#5A4030", "#9C5B3A", "#3D3027", "#5E564C", "#26211F", "#C9C3B6", "#FF7A2E", "#3A2F35", "#2A2228")
def link(o, parent):
    if parent: bpy.context.view_layer.update(); o.parent = parent; o.matrix_parent_inverse = parent.matrix_world.inverted()
    return o
def box(name, lo, hi, col, parent=None, **k):
    me = bpy.data.meshes.new(name); bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    o.scale = [hi[i] - lo[i] for i in range(3)]; o.location = [(hi[i] + lo[i]) / 2 for i in range(3)]; o.data.materials.append(mat(col, **k))
    return link(o, parent)
def cyl(name, c, r, h, col, axis="Z", parent=None, n=16, r2=None, **k):
    if r2 is None: bpy.ops.mesh.primitive_cylinder_add(vertices=n, radius=r, depth=h, location=c)
    else: bpy.ops.mesh.primitive_cone_add(vertices=n, radius1=r, radius2=r2, depth=h, location=c)
    o = bpy.context.object; o.name = name
    if axis == "X": o.rotation_euler = (0, math.pi / 2, 0)
    if axis == "Y": o.rotation_euler = (math.pi / 2, 0, 0)
    o.data.materials.append(mat(col, **k)); return link(o, parent)
def empty(name, loc=(0, 0, 0)):
    e = bpy.data.objects.new(name, None); sc.collection.objects.link(e); e.location = loc; bpy.context.view_layer.update(); return e
def tub(name, sx, sy, z0, z1, col, parent, wall=0.04):
    """open-top container around the local origin: floor at z0, walls up to z1 (built at the world origin, then parented)"""
    box(name + "_Floor", (-sx, -sy, z0 - wall), (sx, sy, z0), col, parent)
    for s in (-1, 1):
        box(name + "_WX", (s * sx - wall, -sy, z0), (s * sx + wall, sy, z1), col, parent)
        box(name + "_WY", (-sx, s * sy - wall, z0), (sx, s * sy + wall, z1), col, parent)
    box(name + "_Rim", (-sx - 0.05, -sy - 0.05, z1), (sx + 0.05, sy + 0.05, z1 + 0.03), BRASS, parent, metal=0.7, rough=0.35)

# ---------------- ground: earth, stone paving under the works (no tile grid) ----------------
box("Ground", (-30, -30, -0.05), (30, 30, 0), EARTH, metal=0, rough=0.95)
for (a, b) in (((-0.1, 1.2), (3.1, 3.9)), ((1.4, 3.6), (2.6, 4.5)), ((0.4, 0.5), (1.6, 1.5))):
    box("Paving", (a[0], a[1], 0), (b[0], b[1], 0.03), STONE, metal=0, rough=0.9)
import random; rnd = random.Random(7)
for i in range(18):   # loose stones
    x, y = rnd.uniform(-5, 8), rnd.uniform(-3, 8); s = rnd.uniform(0.08, 0.22)
    if -3.6 < x < 6.6 and -1.4 < y < 6.2: continue
    box("Stone", (x - s, y - s * 0.8, 0), (x + s, y + s * 0.8, s * 0.7), STONE, metal=0, rough=0.9)
# distant engine tower + rock spires (world look: engine worship, not a flat factory floor)
cyl("Engine_Tower", (13, 9, 7), 2.6, 14, IRON, n=12, r2=1.8); cyl("Engine_Ring", (13, 9, 9), 2.45, 0.35, GLOW, n=12, metal=0, emit=3.0)
cyl("Engine_Cap", (13, 9, 14.3), 2.0, 0.8, RUST, n=12)
for (x, y, h, r) in ((24, -6, 9, 2.4), (28, 2, 13, 3.0), (20, 22, 11, 2.6), (-6, 24, 9, 2.4), (30, 16, 12, 3.2), (6, 26, 10, 2.6)):
    cyl("Spire", (x, y, h / 2), r, h, "#3A332E", n=7, r2=0.25, metal=0, rough=0.95)

# ---------------- machine, 2 x 2 tiles (x 1..2, y 2..3): hopper on (1,2), press on (1,3), out tray on (2,3) ----------------
box("Mach_Body", (0.55, 1.55, 0), (2.45, 3.45, 0.55), RUST)
box("Mach_Trim", (0.53, 1.53, 0.55), (2.47, 3.47, 0.6), BRASS, metal=0.7, rough=0.35)
for (a, b) in (((0.68, 1.68), (1.32, 1.74)), ((0.68, 2.26), (1.32, 2.32)), ((0.68, 1.68), (0.74, 2.32)), ((1.26, 1.68), (1.32, 2.32))):
    box("Mach_Hopper", (a[0], a[1], 0.6), (b[0], b[1], 0.9), IRON)
box("Mach_Press", (0.65, 2.65, 0.6), (1.35, 3.35, 1.7), RUST); box("Mach_PressCap", (0.62, 2.62, 1.7), (1.38, 3.38, 1.76), BRASS, metal=0.7, rough=0.35)
press = box("Mach_PressHead", (0.8, 2.5, 0.75), (1.2, 2.66, 1.05), IRON)
cyl("Mach_Stack", (2.2, 2.2, 1.0), 0.12, 0.9, IRON); cyl("Mach_StackCap", (2.2, 2.2, 1.48), 0.17, 0.08, BRASS, metal=0.7)
box("Mach_Tray", (1.68, 2.68, 0.6), (2.32, 3.32, 0.64), IRON)
box("Mach_Window", (0.9, 1.54, 0.18), (1.4, 1.56, 0.42), GLOW, metal=0, rough=0.5, emit=2.5)

# ---------------- jibs (kept from v01, re-coloured) ----------------
def jib(name, x, y):
    box(name + "_Base", (x - 0.3, y - 0.3, 0), (x + 0.3, y + 0.3, 0.12), IRON)
    box(name + "_BaseRim", (x - 0.31, y - 0.31, 0.12), (x + 0.31, y + 0.31, 0.15), BRASS, metal=0.7, rough=0.35)
    cyl(name + "_Post", (x, y, 0.7), 0.11, 1.1, RUST)
    piv = empty(name + "_Pivot", (x, y, 0))
    box(name + "_Housing", (x - 0.17, y - 0.17, 1.15), (x + 0.17, y + 0.17, 1.42), BRASS, parent=piv, metal=0.7, rough=0.35)
    cyl(name + "_Crank", (x + 0.2, y, 1.28), 0.05, 0.08, IRON, axis="X", parent=piv)
    box(name + "_Boom", (x - 0.06, y - 1.06, 1.24), (x + 0.06, y + 0.12, 1.36), RUST, parent=piv)
    rope = cyl(name + "_Rope", (0, 0, 0), 0.015, 1.0, CABLE, metal=0.8)
    hook = box(name + "_Hook", (-0.12, -0.12, -0.05), (0.12, 0.12, 0.05), BRASS, metal=0.7)
    for s in (-1, 1): box(name + "_Claw", (s * 0.11 - 0.02, -0.03, -0.17), (s * 0.11 + 0.02, 0.03, -0.05), IRON, parent=hook)
    return dict(x=x, y=y, piv=piv, rope=rope, hook=hook)
J1 = jib("Jib1", 1.0, 1.0); J2 = jib("Jib2", 2.0, 4.0)

# ---------------- hooded Master (1.8 m), facing the works (+X) ----------------
MX, MY = -2.6, 4.4
cyl("Master_Robe", (MX, MY, 0.66), 0.34, 1.32, CLOTH, n=10, r2=0.17, metal=0, rough=0.9)
cyl("Master_Cape", (MX - 0.05, MY, 0.95), 0.30, 0.9, CLOTH2, n=10, r2=0.22, metal=0, rough=0.9)
bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=0.24, location=(MX, MY, 1.38)); o = bpy.context.object
o.scale = (0.9, 1.25, 0.6); o.data.materials.append(mat(CLOTH, metal=0, rough=0.9))
bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=0.17, location=(MX, MY, 1.62)); o = bpy.context.object
o.data.materials.append(mat(CLOTH, metal=0, rough=0.9))
hood = cyl("Master_HoodTip", (MX - 0.16, MY, 1.7), 0.15, 0.32, CLOTH, n=8, r2=0.0, metal=0, rough=0.9); hood.rotation_euler = (0, math.radians(-62), 0)
box("Master_Face", (MX + 0.12, MY - 0.09, 1.55), (MX + 0.175, MY + 0.09, 1.7), "#0E0B0C", metal=0, rough=1)
box("Master_Belt", (MX - 0.27, MY - 0.27, 0.98), (MX + 0.27, MY + 0.27, 1.03), BRASS, metal=0.7)
cyl("Master_Staff", (MX + 0.32, MY - 0.28, 0.95), 0.025, 1.9, WOOD, metal=0, rough=0.8)

ORES = [cyl("Ore", (0, 0, -5), 0.16, 0.24, "#C2683A", n=6, metal=0.1, rough=0.7, emit=0.35) for _ in range(12)]
BARS = [box("Bar", (-0.18, -0.09, -0.07), (0.18, 0.09, 0.07), PALE, metal=0.7, rough=0.3) for _ in range(8)]
def ss(a, b, u): u = min(1, max(0, (u - a) / (b - a))); return u * u * (3 - 2 * u)

# ---------------- option transport ----------------
OUT_Z = 0.6    # ore / bar centre height in a bucket or cart
def carriers(t, n, S, L, tref, sref):
    return [(V * (t - tref) + sref + i * S) % L for i in range(n)]
if OPT == "A":
    CZ = OUT_Z + 2.0
    def bucket(name):
        e = empty(name)
        tub(name, 0.27, 0.27, -0.2, 0.14, RUST, e)
        box(name + "_Rod", (-0.34, -0.025, 0.1), (-0.29, 0.025, 2.0), IRON, e)
        box(name + "_Arm", (-0.34, -0.025, 0.06), (-0.26, 0.025, 0.12), IRON, e)
        cyl(name + "_Trolley", (-0.315, 0, 2.0), 0.08, 0.06, BRASS, axis="Y", parent=e, metal=0.7)
        return e
    def ropeway(name, xa, xb, y, yret):
        for yy in (y, yret): cyl(name + "_Cable", ((xa + xb) / 2, yy, CZ + 0.02), 0.022, xb - xa, CABLE, axis="X", n=8, metal=0.8)
        for xe in (xa, xb):
            for yy in (y + 0.45, yret - 0.45):
                box(name + "_Leg", (xe - 0.08, yy - 0.08, 0), (xe + 0.08, yy + 0.08, CZ + 0.35), WOOD, metal=0, rough=0.8)
            box(name + "_Beam", (xe - 0.1, min(y, yret) - 0.55, CZ + 0.35), (xe + 0.1, max(y, yret) + 0.55, CZ + 0.5), RUST)
            cyl(name + "_Sheave", (xe, (y + yret) / 2, CZ + 0.02), abs(y - yret) / 2 + 0.03, 0.08, BRASS, n=20, metal=0.7)
        return dict(xa=xa, xb=xb, y=y, yret=yret, L=2 * (xb - xa), B=[bucket(name + "_Bkt%d" % i) for i in range(8)])
    RA = ropeway("RopeIn", -3.0, 2.0, 0.0, -0.75)
    RB = ropeway("RopeOut", 1.0, 6.0, 5.0, 5.75)
    # loading bin on the first tower
    tub("FeedBin", 0.45, 0.45, CZ + 0.55, CZ + 1.0, RUST, empty("FeedBinE", (-3.0, -0.38, 0)))
    def runpos(R, s):
        half = R["xb"] - R["xa"]
        return (R["xa"] + s, R["y"]) if s < half else (R["xb"] - (s - half), R["yret"])
    def transport(t):
        ores, bars = [], []
        for i, s in enumerate(carriers(t, 8, 1.25, RA["L"], 0.05, 4.0)):
            x, y = runpos(RA, s); RA["B"][i].location = (x, y, OUT_Z)
            if s < 4.0: ores.append((x, y, OUT_Z))
        for i, s in enumerate(carriers(t, 8, 1.25, RB["L"], 1.18, 1.0)):
            x, y = runpos(RB, s); RB["B"][i].location = (x, y, OUT_Z)
            if i % 2 == 0 and 1.0 <= s < 5.0: bars.append((x, y, OUT_Z - 0.08))
        return ores, bars
    J1_LO, J2_DROP = OUT_Z, OUT_Z
elif OPT == "B":
    def cart(name):
        e = empty(name)
        tub(name, 0.34, 0.27, -0.22, 0.1, RUST, e)
        box(name + "_Chassis", (-0.3, -0.2, -0.38), (0.3, 0.2, -0.26), IRON, e)
        for sx in (-0.2, 0.2):
            for sy in (-0.22, 0.22): cyl(name + "_Wheel", (sx, sy, -0.47), 0.13, 0.05, IRON, axis="Y", parent=e, n=12, metal=0.6)
        box(name + "_Band", (-0.36, -0.29, -0.05), (0.36, 0.29, -0.01), BRASS, e, metal=0.7)
        return e
    def railway(name, xa, xb, y, pa, pb):
        for s in (-1, 1): box(name + "_Rail", (xa - 1, y + s * 0.22 - 0.025, 0.06), (xb + 1, y + s * 0.22 + 0.025, 0.12), IRON, metal=0.8, rough=0.35)
        x = xa - 0.8
        while x < xb + 1: box(name + "_Sleeper", (x - 0.07, y - 0.36, 0), (x + 0.07, y + 0.36, 0.06), WOOD, metal=0, rough=0.85); x += 0.45
        for (a, b, face) in ((pa, pa + 0.9, pa + 0.9), (pb - 0.9, pb, pb - 0.9)):   # tunnel portals in rock
            bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=1.0, location=((a + b) / 2 + (0.35 if face == a + 0.9 else -0.35) * -1, y, 0.2))
            rk = bpy.context.object; rk.name = name + "_Rock"; rk.scale = (0.9, 1.25, 1.25); rk.rotation_euler = (0.3, 0.2, 0.5)
            rk.data.materials.append(mat("#4A423B", metal=0, rough=0.95))
            box(name + "_Arch", (face - 0.02, y - 0.5, 0), (face + 0.02, y + 0.5, 1.05), "#0B0908", metal=0, rough=1)
            box(name + "_Lintel", (face - 0.06, y - 0.6, 1.05), (face + 0.06, y + 0.6, 1.2), WOOD, metal=0, rough=0.8)
            for s in (-1, 1): box(name + "_Post", (face - 0.06, y + s * 0.55 - 0.06, 0), (face + 0.06, y + s * 0.55 + 0.06, 1.05), WOOD, metal=0, rough=0.8)
        return dict(xa=xa, y=y, C=[cart(name + "_Cart%d" % i) for i in range(4)])
    RA = railway("RailIn", -3.0, 2.0, 0.0, -3.5, 2.5)     # visible between the portal faces x -2.6 .. 1.6
    RB = railway("RailOut", 1.0, 6.0, 5.0, 0.5, 6.5)      # visible x 1.4 .. 5.6
    def transport(t):
        ores, bars = [], []
        for i, s in enumerate(carriers(t, 4, 1.25, 5.0, 0.05, 4.0)):
            x = RA["xa"] + s; RA["C"][i].location = (x, 0.0, OUT_Z); ores.append((x, 0.0, OUT_Z)) if s < 4.0 else None
        for i, s in enumerate(carriers(t, 4, 1.25, 5.0, 1.18, 1.0)):
            x = RB["xa"] + s; RB["C"][i].location = (x, 5.0, OUT_Z); bars.append((x, 5.0, OUT_Z - 0.08)) if (i % 2 == 0 and s >= 1.0) else None
        return ores, bars
    J1_LO, J2_DROP = OUT_Z, OUT_Z
else:
    # ore bin on stilts, pour chute down to a pick tray at (1, 0); out-chute from a cradle at (2, 5) down into a wagon; yard crane behind
    box("Bin_Body", (-2.95, -0.5, 1.95), (-1.95, 0.5, 2.75), RUST)
    box("Bin_Rim", (-3.0, -0.55, 2.75), (-1.9, 0.55, 2.8), BRASS, metal=0.7, rough=0.35)
    for (x, y) in ((-2.85, -0.4), (-2.85, 0.4), (-2.05, -0.4), (-2.05, 0.4)): box("Bin_Leg", (x - 0.07, y - 0.07, 0), (x + 0.07, y + 0.07, 1.95), WOOD, metal=0, rough=0.8)
    for i in range(7): cyl("Bin_Ore", (-2.8 + 0.13 * i, rnd.uniform(-0.3, 0.3), 2.82), 0.15, 0.2, ORE, n=6, metal=0.1, rough=0.8)
    box("Bin_Gate", (-1.97, -0.22, 1.98), (-1.9, 0.22, 2.3), IRON)
    def chute(name, p0, p1, w):
        d = Vector(p1) - Vector(p0); L = d.length; e = empty(name, (0, 0, 0))
        box(name + "_Floor", (0, -w, -0.03), (L, w, 0), IRON, e)
        for s in (-1, 1): box(name + "_Side", (0, s * w - 0.03, 0), (L, s * w + 0.03, 0.16), RUST, e)
        for s in (-1, 1): box(name + "_Lip", (0, s * w - 0.04, 0.16), (L, s * w + 0.04, 0.19), BRASS, e, metal=0.7)
        e.location = p0; e.rotation_euler = (0, math.atan2(-d.z, math.hypot(d.x, d.y)), math.atan2(d.y, d.x)); return e
    P0, P1 = Vector((-1.9, 0, 2.0)), Vector((0.72, 0, 0.5))
    chute("ChuteIn", P0, P1, 0.2)
    for x in (-1.0, 0.0): box("Chute_Prop", (x - 0.05, -0.05, 0), (x + 0.05, 0.05, P0.z + (P1.z - P0.z) * (x - P0.x) / (P1.x - P0.x) - 0.03), WOOD, metal=0, rough=0.8)
    tub("PickTray", 0.25, 0.25, 0.33, 0.45, IRON, empty("PickTrayE", (1.0, 0, 0)))
    box("PickTray_Leg", (0.9, -0.1, 0), (1.1, 0.1, 0.29), IRON)
    Q0, Q1 = Vector((2.25, 5, 0.85)), Vector((4.5, 5, 0.45))
    tub("Cradle", 0.25, 0.22, 0.78, 0.9, IRON, empty("CradleE", (2.0, 5, 0))); box("Cradle_Leg", (1.92, 4.92, 0), (2.08, 5.08, 0.74), WOOD, metal=0, rough=0.8)
    chute("ChuteOut", Q0, Q1, 0.17)
    box("ChuteOut_Prop", (3.3, 4.95, 0), (3.4, 5.05, 0.6), WOOD, metal=0, rough=0.8)
    wag = empty("Wagon", (5.0, 5.0, 0)); tub("Wagon", 0.5, 0.4, 0.25, 0.7, RUST, wag)
    for sx in (-0.32, 0.32):
        for sy in (-0.42, 0.42): cyl("Wagon_Wheel", (sx, sy, 0.17), 0.17, 0.06, IRON, axis="Y", parent=wag, n=12, metal=0.6)
    for i in range(4): box("Wagon_Bar", (-0.3 + 0.18 * i, -0.25, 0.25), (-0.15 + 0.18 * i, 0.25, 0.37), PALE, wag, metal=0.7, rough=0.3)
    # yard crane: lattice-look mast, slewing boom with counterweight, hanging load
    CXY = (5.2, 1.0)
    box("Crane_Base", (CXY[0] - 0.6, CXY[1] - 0.6, 0), (CXY[0] + 0.6, CXY[1] + 0.6, 0.3), STONE, metal=0, rough=0.9)
    for (dx, dy) in ((-0.22, -0.22), (-0.22, 0.22), (0.22, -0.22), (0.22, 0.22)):
        box("Crane_Mast", (CXY[0] + dx - 0.05, CXY[1] + dy - 0.05, 0.3), (CXY[0] + dx + 0.05, CXY[1] + dy + 0.05, 4.6), RUST)
    for z in (1.0, 1.9, 2.8, 3.7): box("Crane_Ring", (CXY[0] - 0.28, CXY[1] - 0.28, z), (CXY[0] + 0.28, CXY[1] + 0.28, z + 0.06), BRASS, metal=0.7)
    slew = empty("Crane_Slew", (CXY[0], CXY[1], 0))
    box("Crane_Cab", (CXY[0] - 0.35, CXY[1] - 0.35, 4.6), (CXY[0] + 0.35, CXY[1] + 0.35, 5.1), RUST, slew)
    box("Crane_Boom", (CXY[0] - 0.08, CXY[1] - 0.12, 4.95), (CXY[0] + 3.4, CXY[1] + 0.12, 5.15), RUST, slew)
    box("Crane_Tail", (CXY[0] - 1.4, CXY[1] - 0.1, 4.95), (CXY[0], CXY[1] + 0.1, 5.1), RUST, slew)
    box("Crane_Weight", (CXY[0] - 1.5, CXY[1] - 0.3, 4.6), (CXY[0] - 0.9, CXY[1] + 0.3, 5.0), IRON, slew)
    cyl("Crane_Line", (CXY[0] + 3.2, CXY[1], 3.8), 0.015, 2.3, CABLE, parent=slew, metal=0.8)
    box("Crane_Load", (CXY[0] + 2.95, CXY[1] - 0.25, 2.3), (CXY[0] + 3.45, CXY[1] + 0.25, 2.65), WOOD, slew, metal=0, rough=0.8)
    box("Crane_LoadBand", (CXY[0] + 2.94, CXY[1] - 0.26, 2.45), (CXY[0] + 3.46, CXY[1] + 0.26, 2.5), BRASS, slew, metal=0.7)
    SLIDE = 1.3
    def transport(t):
        ores, bars = [], []
        slew.rotation_euler = (0, 0, math.radians(150 + 35 * math.sin(2 * math.pi * t / LOOP)))
        for k in range(-6, 8):
            tk = k * TA + 0.05; t0 = tk - 1.85
            if t0 <= t < t0 + SLIDE:
                u = (t - t0) / SLIDE; p = P0 + (P1 - P0) * (u * u) + Vector((0, 0, 0.14)); ores.append(tuple(p))
            elif t0 + SLIDE <= t < t0 + SLIDE + 0.2:
                u = (t - t0 - SLIDE) / 0.2; p = (P1 + Vector((0, 0, 0.14))).lerp(Vector((1.0, 0, 0.47)), u); p.z += 0.12 * math.sin(math.pi * u); ores.append(tuple(p))
            elif t0 + SLIDE + 0.2 <= t < tk: ores.append((1.0, 0.0, 0.47))
        for j in range(-4, 5):
            tj = j * TB + 0.65; ta = tj + 0.53
            if ta <= t < ta + 0.15: bars.append((2.0, 5.0, 0.97))
            elif ta + 0.15 <= t < ta + 1.45:
                u = (t - ta - 0.15) / 1.3; bars.append(tuple(Q0.lerp(Q1, u * u) + Vector((0, 0, 0.1))))
            elif ta + 1.45 <= t < ta + 1.75:
                u = (t - ta - 1.45) / 0.3; bars.append(tuple((Q1 + Vector((0, 0, 0.1))).lerp(Vector((4.9, 5.0, 0.35)), u)))
        return ores, bars
    J1_LO, J2_DROP = 0.47, 0.97

# ---------------- motion (Jib timing from v01) ----------------
def jib_state(u, T, lo, hi, drop):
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
    ores, bars = transport(t)
    u1 = t % TA; a1, h1, carry1 = jib_state(u1, TA, J1_LO, 1.05, 0.8); p1 = place_jib(J1, a1, h1)
    for k in range(-6, 8):
        tk = k * TA + 0.05
        if tk <= t < tk + 0.53 and carry1: ores.append(tuple(p1))
        elif tk + 0.53 <= t < tk + 0.63: ores.append((1.0, 2.0, 0.8 - (t - tk - 0.53) * 3.0))
    off2 = 0.6; u2 = (t - off2) % TB; a2, h2, carry2 = jib_state(u2, TB, 0.72, 1.05, J2_DROP); p2 = place_jib(J2, a2, h2)
    ph = (t - off2 + 1.4) % TB; press.location.z = 0.9 - 0.12 * math.sin(math.pi * ss(0.0, 1.0, ph / 0.6)) if ph < 0.6 else 0.9
    for j in range(-4, 5):
        tj = j * TB + off2 + 0.05
        if tj - 0.9 <= t < tj: bars.append((2.0, 3.0, 0.42 + 0.30 * ss(tj - 0.9, tj - 0.6, t)))
        elif tj <= t < tj + 0.53 and carry2: bars.append(tuple(p2))
    for pool, vis in ((ORES, ores), (BARS, bars)):
        assert len(vis) <= len(pool), (len(vis), len(pool))
        for i, o in enumerate(pool):
            if i < len(vis): o.location = vis[i]; o.hide_render = False
            else: o.location = (0, 0, -5); o.hide_render = True

# ---------------- light, cameras, render ----------------
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs["Color"].default_value = (0.26, 0.18, 0.13, 1); w.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.7
sun = bpy.data.lights.new("Sun", "SUN"); sun.energy = 3.6; sun.color = (1.0, 0.82, 0.62); sun.angle = math.radians(3)
so = bpy.data.objects.new("Sun", sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(58), 0, math.radians(-50))
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 8 if QUICK else 24; sc.view_settings.view_transform = "AgX"
try: sc.eevee.use_raytracing = True
except AttributeError: pass
sc.render.resolution_x, sc.render.resolution_percentage = W, 100
yaw, pitch = math.radians(45), math.radians(35)
dvec = Vector((math.sin(yaw) * math.cos(pitch), math.cos(yaw) * math.cos(pitch), -math.sin(pitch)))
look = Vector((1.4, 2.4, 0.4)); cd = bpy.data.cameras.new("C_iso"); cd.type = "ORTHO"; cd.clip_end = 200
co = bpy.data.objects.new("C_iso", cd); sc.collection.objects.link(co); co.location = look - dvec * 40
co.rotation_euler = dvec.to_track_quat("-Z", "Y").to_euler()
right = Vector((math.cos(yaw), -math.sin(yaw), 0)); up = right.cross(dvec).normalized() * -1
pts = [Vector((x, y, z)) for x in (-3.2, 6.2) for y in (-1.0, 6.0) for z in (0, 3.0)]
rr = [(p - look).dot(right) for p in pts]; uu = [(p - look).dot(up) for p in pts]
cd.ortho_scale = 0.9 * max(max(rr) - min(rr), (max(uu) - min(uu)) * W / H)
cd.shift_x = (max(rr) + min(rr)) / 2 / cd.ortho_scale; cd.shift_y = (max(uu) + min(uu)) / 2 / cd.ortho_scale
td = bpy.data.cameras.new("C_thirdperson"); td.lens = 24; td.clip_end = 200; tc = bpy.data.objects.new("C_thirdperson", td); sc.collection.objects.link(tc)
tc.location = (-5.4, 4.3, 2.5); td.lens = 22; tc.rotation_euler = (Vector((1.2, 1.9, 0.7)) - tc.location).to_track_quat("-Z", "Y").to_euler()
[frame(i / GFPS) for i in range(int(LOOP * GFPS))]; frame(0.0)   # dry run: every frame solves
if not QUICK: bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("WROTE", BLEND)
sc.camera = co; sc.render.resolution_y = H; sc.render.filepath = ISO; bpy.ops.render.render(write_still=True)
N = 1 if QUICK else int(LOOP * GFPS)
sc.camera = tc; sc.render.resolution_y = TH
for i in range(N):
    frame(i / GFPS); sc.render.filepath = os.path.join(FDIR, "f%03d.png" % i); bpy.ops.render.render(write_still=True)
print("FRAMES", N, round(time.time() - T0, 1), "s", flush=True)
if not QUICK:
    FF = shutil.which("ffmpeg") or "C:/ffmpeg/bin/ffmpeg.exe"
    subprocess.run([FF, "-loglevel", "error", "-framerate", str(GFPS), "-i", os.path.join(FDIR, "f%03d.png"), "-filter_complex",
                    "split[a][b];[a]palettegen=max_colors=160[p];[b][p]paletteuse=dither=bayer", "-loop", "0", GIF], check=True)
    print("WROTE", GIF, "DONE", round(time.time() - T0, 1), "s")
