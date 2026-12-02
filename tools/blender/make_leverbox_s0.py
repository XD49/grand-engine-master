# Stage-0 GAME MODEL of the Pulpit lever box ("the Lectern"), from the UI Designer's layout
# (reports/UI Designer - Pulpit instruments.md, section 2; picture reports/board/img/UI Designer - Pulpit instruments.png). Art, 2026-12-02.
# GrandEngine/Assets/_Game/Art/Props/PH_LeverBox_s0_v01.fbx. Every moving part is its own node with its pivot where it turns:
#   Needle (rev dial), Lamp_Shift_0..6, Lamp_Fire_1/3/4/2, Dial_Ring (UV u = 0 at the left end of the arc .. 1 at the right end, for the
#   moving shift-window shader), Dial_Red, Drum_Ratio_0..2 + Drum_Bars_0..2 (UV v runs round the wheel, for a 10-digit strip),
#   FuelFill (pivot at the bottom: scale its local Z), Lever (a tall floor throw in a brass quadrant; pivot near the floor: turn about its
#   local X to pull it toward the player). Not a short side arm with a ball: that reads as a slot machine (hide-casino rule).
# The face is tilted 45 deg toward the player and up (the UI spec: the face tilts toward the F camera); the Coder yaws the whole box so the
# face looks at where the F camera ends. Dial about 0.66 m across (the spec: "about 0.6 m, Art's call"). Same order as the UI picture.
# Format = the Gasket's: 1 m, Y up, forward -Z / up Y, FBX_SCALE_ALL; pivot = floor centre of the box. Colours: sRGB hex in Base Color.
# Run: blender -b --factory-startup --python tools/blender/make_leverbox_s0.py [-- --ver v01]
# v02 (2026-12-02, the Lead's OK: "fits the locked v01 ... node names and pivots unchanged ... nothing goes into Assets"):
#   - Dial_Red is the FULL arc (UV u 0..1, the same u as Dial_Ring); the LB_DialBand shader (tools/unity/LeverBox/) shows only
#     u in [_RedStart, _RedEnd] (from e.RedStart / e.RedEnd), so the red zone moves with the engine, not with the mesh.
#   - Plates: square 0.05 m brass glyph plates with front UVs into T_LB_Glyphs_v02 (material M_LB_Glyphs; 4 x 2 cells: fuel, ratio,
#     bars, revs / lever, plus, blank, blank); the two v01 plate boxes with reversed z are gone. A lever plate sits on the quadrant post.
#   - Drums keep their UVs; M_LB_DrumDigits takes T_LB_Digits_v02. Exports to ArtSource/Props/LeverBox/ (the Coder places it).
import bpy, math, os, sys
from mathutils import Vector, Matrix, Euler
sys.path.insert(0, os.path.dirname(__file__))
import make_playtest1 as P
R = P.R
argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
def arg(k, d): return argv[argv.index(k) + 1] if k in argv else d
VER = arg("--ver", "v01")
V2 = VER >= "v02"
ROOT = R.ROOT
SRC = os.path.join(ROOT, "ArtSource", "Props", "LeverBox"); RD = os.path.join(SRC, "renders"); os.makedirs(RD, exist_ok=True)
OUTDIR = SRC if V2 else os.path.join(ROOT, "GrandEngine", "Assets", "_Game", "Art", "Props")     # v02+: never into Assets
TEX = os.path.join(ROOT, "tools", "unity", "LeverBox")

COL = dict(body="#5C6168", body_lo="#4A4F57", panel="#6B6E78", haze="#3A3F46", bezel="#2A2E34", ring="#555B64", red="#D04030",
           tick="#E6DDC8", brass="#C9973F", lamp_g="#6ACB5A", lamp_a="#F0A040", lamp_r="#D04030", lamp_off="#4C4F57",
           glass="#9CC8F0", fuel="#F08A30", drum="#E6DDC8", plate="#8E9199", driver="#EDEDED", floor="#8E877D", glyph="#C9973F")
EMIT = {"lamp_g", "lamp_a", "lamp_r", "fuel"}
NAMES = dict(body="M_LB_Body", body_lo="M_LB_BodyDark", panel="M_LB_Panel", haze="M_LB_DialFace", bezel="M_LB_Bezel", ring="M_LB_DialRing",
             red="M_LB_DialRed", tick="M_LB_Ticks", brass="M_LB_Brass", lamp_g="M_LB_LampGreen", lamp_a="M_LB_LampAmber", lamp_r="M_LB_LampRed",
             lamp_off="M_LB_LampOff", glass="M_LB_Glass", fuel="M_LB_FuelFill", drum="M_LB_DrumDigits", plate="M_LB_Plate",
             driver="M_Driver", floor="M_Floor", glyph="M_LB_Glyphs")
GLY = arg("--glyphs", "v02")                        # which glyph atlas the renders (and the blend) use; the FBX only names the material
RONLY = "--renders-only" in argv                      # re-render an existing version with new textures: no export, no blend save
TAG = VER + ("" if GLY == "v02" else "_g" + GLY[1:])  # render suffix, e.g. v02_g04
TEXMAP = dict(glyph="T_LB_Glyphs_%s.png" % GLY, drum="T_LB_Digits_v02.png")      # v02: image nodes (the FBX carries the names; renders use them)
def srgb2lin(h):
    c = [int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)]
    return [x / 12.92 if x <= 0.04045 else ((x + 0.055) / 1.055) ** 2.4 for x in c]
MATS = {}
def mat(k):
    if k not in MATS:
        m = bpy.data.materials.new(NAMES[k]); m.diffuse_color = srgb2lin(COL[k]) + [1]; m.use_nodes = True
        b = m.node_tree.nodes.get("Principled BSDF")
        if b:
            b.inputs["Base Color"].default_value = [int(COL[k][i:i + 2], 16) / 255 for i in (1, 3, 5)] + [1]   # sRGB hex (Unity reads FBX colours as sRGB)
            b.inputs["Roughness"].default_value = 0.55
            if k in EMIT and "Emission Color" in b.inputs:
                b.inputs["Emission Color"].default_value = [int(COL[k][i:i + 2], 16) / 255 for i in (1, 3, 5)] + [1]
                b.inputs["Emission Strength"].default_value = 1.0
        if V2 and k in TEXMAP and b:
            im = bpy.data.images.load(os.path.join(TEX, TEXMAP[k])); im.colorspace_settings.name = "sRGB"
            tn = m.node_tree.nodes.new("ShaderNodeTexImage"); tn.image = im; tn.interpolation = "Closest" if k == "drum" else "Linear"
            m.node_tree.links.new(tn.outputs["Color"], b.inputs["Base Color"])
        MATS[k] = m
    return MATS[k]

# ---------- mesh parts: (verts, faces, per-vertex uv or None) ----------
def box(mn, mx):
    v, f = R.p_box(mn, mx); return v, f, None
def cyl(a, b, r, n=16, cap=True):
    """cylinder from a to b with a UV seam: u along the axis, v round it"""
    a, b = Vector(a), Vector(b); d = (b - a).normalized()
    q = Vector((0, 0, 1)).rotation_difference(d)
    v, uv, f = [], [], []
    for end, p in ((0, a), (1, b)):
        for i in range(n + 1):
            t = 2 * math.pi * i / n; v.append(tuple(p + q @ Vector((r * math.cos(t), r * math.sin(t), 0)))); uv.append((end, i / n))
    for i in range(n): f.append((i, i + 1, n + 2 + i, n + 1 + i))
    if cap:
        ca = len(v); v.append(tuple(a)); uv.append((0, 0.5)); cb = len(v); v.append(tuple(b)); uv.append((1, 0.5))
        for i in range(n): f.append((ca, i + 1, i)); f.append((cb, n + 1 + i, n + 2 + i))
    return v, f, uv
def arc(r0, r1, t0, t1, y0, y1, n=40, cx=0.0, cz=0.0):
    """annulus sector in the face plane (x = u, z = w, y = depth: front y0 < back y1); angle 180 deg at t = 0 .. 0 deg at t = 1;
    UV u = t, v = radial"""
    v, uv, f = [], [], []
    for i in range(n + 1):
        t = t0 + (t1 - t0) * i / n; a = math.pi * (1 - t)
        for rr, vv in ((r0, 0), (r1, 1)):
            for yy in (y0, y1):
                v.append((cx + rr * math.cos(a), yy, cz + rr * math.sin(a))); uv.append((t, vv))
    def ix(i, k, j): return i * 4 + k * 2 + j          # k radial (0 in, 1 out), j depth (0 front, 1 back)
    for i in range(n):
        f += [(ix(i, 0, 0), ix(i, 1, 0), ix(i + 1, 1, 0), ix(i + 1, 0, 0)),   # front
              (ix(i, 0, 1), ix(i + 1, 0, 1), ix(i + 1, 1, 1), ix(i, 1, 1)),   # back
              (ix(i, 1, 0), ix(i, 1, 1), ix(i + 1, 1, 1), ix(i + 1, 1, 0)),   # outer
              (ix(i, 0, 0), ix(i + 1, 0, 0), ix(i + 1, 0, 1), ix(i, 0, 1))]   # inner
    for i in (0, n): f.append((ix(i, 0, 0), ix(i, 0, 1), ix(i, 1, 1), ix(i, 1, 0)) if i == 0 else (ix(i, 0, 0), ix(i, 1, 0), ix(i, 1, 1), ix(i, 0, 1)))
    return v, f, uv
def halfdisc(r, y0, y1, n=40, cx=0.0, cz=0.0):
    v, f = [], []
    for yy in (y0, y1):
        v.append((cx, yy, cz))
        for i in range(n + 1):
            a = math.pi * (1 - i / n); v.append((cx + r * math.cos(a), yy, cz + r * math.sin(a)))
    m = n + 2
    for i in range(n): f.append((0, i + 1, i + 2)); f.append((m, m + i + 2, m + i + 1))
    for i in range(n): f.append((i + 1, m + i + 1, m + i + 2, i + 2))
    f.append((0, m, m + 1, 1)); f.append((0, n + 1, m + n + 1, m))
    return v, f, None

CELL_BLANK = (0.625, 0.25)                          # UV of the middle of a blank brass cell (sides and backs of the plates)
def plate(cu, cw, col, row, hu=0.025, hw=0.025, y=0.0, t=0.004, inner=False):
    """a square glyph plate in the face frame (x = u, z = w, front at -y): the front quad maps one 64 px atlas cell (4 x 2 cells,
    row 0 on top of the image), the sides and back sit on blank brass; inner = only the middle of the cell (no rivets: the small lamp tag)"""
    u0, u1 = col * 0.25, (col + 1) * 0.25; v1, v0 = 1 - row * 0.5, 1 - (row + 1) * 0.5
    if inner: u0, u1, v0, v1 = u0 + 0.08, u1 - 0.08, v0 + 0.2, v1 - 0.2
    a, b = (cu - hu, cw - hw), (cu + hu, cw + hw); yf, yb = y - t, y
    v = [(a[0], yf, a[1]), (b[0], yf, a[1]), (b[0], yf, b[1]), (a[0], yf, b[1])]
    uv = [(u0, v0), (u1, v0), (u1, v1), (u0, v1)]
    f = [(0, 1, 2, 3)]                                                   # front faces -y
    v += [(a[0], yf, a[1]), (b[0], yf, a[1]), (b[0], yf, b[1]), (a[0], yf, b[1]),
          (a[0], yb, a[1]), (b[0], yb, a[1]), (b[0], yb, b[1]), (a[0], yb, b[1])]
    uv += [CELL_BLANK] * 8
    f += [(11, 10, 9, 8), (8, 9, 5, 4), (9, 10, 6, 5), (10, 11, 7, 6), (11, 8, 4, 7)]   # back +y, sides outward
    return v, f, uv

DIAL_FLIP = {"Dial_Bezel", "Dial_Face", "Dial_Ring", "Dial_Red", "Dial_Ticks"}
def obj(name, parts, key, parent=None, loc=(0, 0, 0), rot=None):
    """parts in the parent's frame; the object's origin goes to loc (its pivot), verts are stored relative to it"""
    V, F, UV, has_uv = [], [], [], any(p[2] is not None for p in parts)
    o = Vector(loc)
    for v, f, uv in parts:
        k = len(V); V += [tuple(Vector(p) - o) for p in v]; F += [tuple(i + k for i in fc) for fc in f]
        UV += (uv if uv is not None else [(0.0, 0.0)] * len(v))
    if VER >= "v04" and name in DIAL_FLIP: F = [tuple(reversed(fc)) for fc in F]   # v04+: the dial slabs were wound inward too
    me = bpy.data.meshes.new(name); me.from_pydata(V, [], F); me.update()
    if has_uv:
        lay = me.uv_layers.new(name="UVMap")
        for poly in me.polygons:
            for li in poly.loop_indices: lay.data[li].uv = UV[me.loops[li].vertex_index]
    me.materials.append(mat(key))
    ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob)
    if parent: ob.parent = parent
    ob.location = o
    if rot: ob.rotation_euler = rot
    return ob
def empty(name, parent=None, loc=(0, 0, 0), rot=(0, 0, 0)):
    e = bpy.data.objects.new(name, None); e.empty_display_size = 0.1; bpy.context.scene.collection.objects.link(e)
    if parent: e.parent = parent
    e.location = loc; e.rotation_euler = rot; return e

# ---------- sizes ----------
BW, BD, ZF, ZB = 0.58, 0.35, 0.60, 1.30            # half width, half depth, front and back top heights (45 deg slope over 0.7 m)
PU, PW = 0.50, 0.36                               # panel half width (u) and half height (w) on the slope
DC = -0.117                                        # dial centre w
RF, RI, RO, RB = 0.25, 0.25, 0.30, 0.33            # dial face radius, ring inner/outer, bezel outer
LAMPS = [("lamp_g", 0), ("lamp_g", 1), ("lamp_g", 2), ("lamp_a", 3), ("lamp_a", 4), ("lamp_r", 5), ("lamp_r", 6)]
FIRE = [1, 3, 4, 2]

def build():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    root = empty("LeverBox")
    # body: a lectern, 45 deg sloped top, plinth, a lip round the top, the plus plate on the front (the Lectern's glyph)
    prof = [(-BD, 0.0), (BD, 0.0), (BD, ZB), (-BD, ZF)]             # (y, z), front at -y
    v = [(x, y, z) for x in (-BW, BW) for y, z in prof]
    f = [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)]
    # v03+: all 6 prism faces reversed so they wind outward (v01-v02 had faces 1-5 inward: the box looked inside-out in Unity)
    body = [(v, [tuple(reversed(x)) if (i == 0 or VER >= "v03") else x for i, x in enumerate(f)], None)]
    body += [box((-BW - 0.04, -BD - 0.04, 0), (BW + 0.04, BD + 0.04, 0.08))]
    obj("Lectern", body, "body", root)
    obj("Lectern_Plus", [box((-0.03, -BD - 0.012, 0.22), (0.03, -BD, 0.40)), box((-0.09, -BD - 0.012, 0.28), (0.09, -BD, 0.34))], "brass", root)
    # the face frame: x = u (right), z = w (up the slope), y = depth (front = -y); tilted 45 deg toward the player and up
    n = Vector((0, -1, 1)).normalized(); mid = Vector((0, 0, (ZF + ZB) / 2))
    face = empty("Face", root, tuple(mid + n * 0.035), (math.radians(-45), 0, 0))
    obj("Panel", [box((-PU, 0.0, -PW), (PU, 0.035, PW))], "panel", face)
    bolts = []
    for su in (-1, 1):
        for sw in (-1, 1): bolts.append(cyl((su * (PU - 0.03), 0.0, sw * (PW - 0.03)), (su * (PU - 0.03), -0.008, sw * (PW - 0.03)), 0.012, 8))
    obj("Bolts", bolts, "plate", face)
    # rev dial: bezel, the moving-window ring (UVs for the shader), the haze face, the red melt zone, painted ticks, the needle
    obj("Dial_Bezel", [arc(RO, RB, 0, 1, -0.016, 0.0, cz=DC)], "bezel", face)
    obj("Dial_Ring", [arc(RI, RO, 0, 1, -0.010, 0.0, cz=DC)], "ring", face)
    obj("Dial_Face", [halfdisc(RF, -0.006, 0.0, cz=DC)], "haze", face)
    if V2: obj("Dial_Red", [arc(RO + 0.004, RB - 0.004, 0, 1, -0.021, -0.015, n=40, cz=DC)], "red", face)   # full arc; the shader cuts it
    else: obj("Dial_Red", [arc(RO + 0.004, RB - 0.004, 0.86, 1.0, -0.021, -0.015, n=8, cz=DC)], "red", face)
    ticks = []
    for i in range(21):
        a = math.pi * (1 - i / 20); r0 = RF - (0.045 if i % 5 == 0 else 0.025)
        c, s = math.cos(a), math.sin(a); w = 0.005 if i % 5 == 0 else 0.003
        p = [(r0 * c - w * s, r0 * s + w * c), (RF * c - w * s, RF * s + w * c), (RF * c + w * s, RF * s - w * c), (r0 * c + w * s, r0 * s - w * c)]
        vv = [(x, y, DC + z) for y in (-0.009, -0.006) for x, z in p]
        ticks.append((vv, [(0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], None))
    obj("Dial_Ticks", ticks, "tick", face)
    piv = (0.0, -0.02, DC)                                     # needle: pivot at the dial centre; at rest it points straight up (mid revs)
    obj("Needle", [box((-0.007, -0.03, DC - 0.04), (0.007, -0.022, DC + RI + 0.02)), cyl((0, -0.012, DC), (0, -0.034, DC), 0.026, 12)], "brass", face, piv)
    # lamps: 7 shift lamps (green x3, amber x2, red x2), the firing-order row 1-3-4-2 (lit by the code in the grade colour)
    for k, i in LAMPS:
        u = -0.123 + i * 0.041; obj("Lamp_Shift_%d" % i, [cyl((u, 0.0, 0.27), (u, -0.012, 0.27), 0.014, 12)], k, face, (u, 0.0, 0.27))
    for j, nf in enumerate(FIRE):
        u = -0.051 + j * 0.034; obj("Lamp_Fire_%d" % nf, [cyl((u, 0.0, 0.228), (u, -0.009, 0.228), 0.010, 10)], "lamp_off", face, (u, 0.0, 0.228))
    # fuel sight glass (left edge): a brass-capped tube; FuelFill pivots at the bottom, so the code scales its local Z (12 marks)
    fu, fw0, fw1 = -0.42, -0.12, 0.19
    obj("FuelGlass", [cyl((fu, -0.02, fw0), (fu, -0.02, fw1), 0.024, 12), cyl((fu, -0.02, fw0 - 0.02), (fu, -0.02, fw0), 0.03, 12),
                      cyl((fu, -0.02, fw1), (fu, -0.02, fw1 + 0.02), 0.03, 12)], "glass", face)
    obj("FuelGlass_Caps", [cyl((fu, -0.02, fw0 - 0.02), (fu, -0.02, fw0), 0.031, 12), cyl((fu, -0.02, fw1), (fu, -0.02, fw1 + 0.02), 0.031, 12)], "brass", face)
    obj("FuelFill", [box((fu - 0.016, -0.036, fw0 + 0.005), (fu + 0.016, -0.006, fw1 - 0.005))], "fuel", face, (fu, -0.02, fw0 + 0.005))
    marks = [box((fu + 0.028, -0.004, fw0 + 0.02 + i * 0.0235), (fu + 0.045, -0.001, fw0 + 0.024 + i * 0.0235)) for i in range(12)]
    obj("FuelMarks", marks, "tick", face)
    # drums: number wheels half sunk in a dark window with a brass frame; ratio (left, 3 wheels + the dot), bars if shipped (right, 3 wheels)
    def drum_window(u0, u1, nm):
        w0, w1 = -0.262, -0.19
        obj(nm + "_Window", [box((u0, -0.002, w0), (u1, 0.0, w1))], "bezel", face)
        t = 0.008
        obj(nm + "_Frame", [box((u0 - t, -0.012, w1), (u1 + t, 0.0, w1 + t)), box((u0 - t, -0.012, w0 - t), (u1 + t, 0.0, w0)),
                            box((u0 - t, -0.012, w0), (u0, 0.0, w1)), box((u1, -0.012, w0), (u1 + t, 0.0, w1))], "brass", face)
    wc, wr = -0.226, 0.03
    drum_window(-0.445, -0.265, "Drum_Ratio")
    for i, u in enumerate((-0.415, -0.345, -0.300)):
        obj("Drum_Ratio_%d" % i, [cyl((u - 0.017, 0.012, wc), (u + 0.017, 0.012, wc), wr, 20)], "drum", face, (u, 0.012, wc))
    obj("Drum_Ratio_Dot", [cyl((-0.378, -0.004, wc - 0.022), (-0.378, -0.008, wc - 0.022), 0.005, 8)], "drum", face)
    drum_window(0.255, 0.445, "Drum_Bars")
    for i, u in enumerate((0.29, 0.35, 0.41)):
        obj("Drum_Bars_%d" % i, [cyl((u - 0.022, 0.012, wc), (u + 0.022, 0.012, wc), wr, 20)], "drum", face, (u, 0.012, wc))
    # glyph plates (stage 0: blank bolted steel; the glyph or HUD word goes on a decal later): fuel, ratio, bars, the lamps
    if V2:   # fuel above the glass, ratio + bars under their drum windows, revs under the dial (clear of the needle tail), the lamp tag blank
        obj("Plates", [plate(-0.42, 0.25, 0, 0), plate(-0.355, -0.30, 1, 0), plate(0.35, -0.30, 2, 0), plate(0.0, -0.20, 3, 0),
                       plate(-0.1875, 0.27, 2, 1, hu=0.0275, hw=0.012, inner=True)], "glyph", face)
    else:
        obj("Plates", [box((-0.455, -0.004, -0.165), (-0.385, 0.0, -0.140)), box((-0.40, -0.004, -0.180), (-0.31, 0.0, -0.198)),
                       box((0.30, -0.004, -0.180), (0.40, 0.0, -0.198)), box((-0.215, -0.004, 0.258), (-0.16, 0.0, 0.282))], "plate", face)
    # the Throw: a tall floor lever beside the box (an engine-room / signal-box throw, NOT a short side arm), in a notched brass quadrant
    # (the tick-ring glyph). Pivot near the floor; at rest it leans 12 deg back (away from the player); the code turns it about its local X
    # toward the player (-y), about 50 deg, to pull it down and ship. Grip at about 1.25 m.
    px, py, pz = BW + 0.16, 0.10, 0.16
    obj("Lever_Base", [box((px - 0.09, py - 0.16, 0.0), (px + 0.09, py + 0.16, 0.10)),
                       cyl((px - 0.07, py, pz), (px + 0.07, py, pz), 0.07, 16)], "body_lo", root)
    qa = []                                                    # quadrant: one flat brass sector rail on the box side of the lever, 9 teeth
    QR, n = 0.95, 18
    for k in range(n):
        a0, a1 = math.radians(-20 + 70 * k / n), math.radians(-20 + 70 * (k + 1) / n)
        pts = []
        for a in (a0, a1):
            for rr in (QR - 0.05, QR + 0.01):
                for xx in (px - 0.065, px - 0.045): pts.append((xx, py - rr * math.sin(a), pz + rr * math.cos(a)))
        # pts index: a(0/1)*4 + r(0/1)*2 + x(0/1)
        qa.append((pts, [(0, 2, 3, 1), (4, 5, 7, 6), (0, 1, 5, 4), (2, 6, 7, 3), (0, 4, 6, 2), (1, 3, 7, 5)], None))
    for k in range(9):
        a = math.radians(-20 + 70 * k / 8); yy, zz = py - (QR + 0.025) * math.sin(a), pz + (QR + 0.025) * math.cos(a)
        qa.append(box((px - 0.065, yy - 0.012, zz - 0.012), (px - 0.045, yy + 0.012, zz + 0.012)))
    qa.append(box((px - 0.065, py - 0.02, 0.10), (px - 0.045, py + 0.02, pz + QR - 0.05)))   # quadrant post from the base
    obj("Lever_Quadrant", qa, "brass", root)
    if V2:   # the lever glyph on the box front (-y), right side next to the throw, where the player sees it (the quadrant post hides it)
        obj("Lever_Plate", [plate(BW - 0.09, 0.47, 0, 1, y=-BD)], "glyph", root)
    L = 1.10; ang = math.radians(12); tip = Vector((0, math.sin(ang) * L, math.cos(ang) * L))
    top = (px, py + tip.y, pz + tip.z)
    lev = obj("Lever", [cyl((px, py, pz), top, 0.022, 10), cyl((px - 0.035, py, pz), (px + 0.035, py, pz), 0.04, 12),
                        box((px - 0.012, py + tip.y * 0.86 - 0.02, pz + tip.z * 0.86 - 0.03), (px + 0.012, py + tip.y * 0.86 + 0.02, pz + tip.z * 0.86 + 0.03))],
              "body_lo", root, (px, py, pz))
    g = obj("Lever_Grip", [cyl((top[0] - 0.09, top[1], top[2]), (top[0] + 0.09, top[1], top[2]), 0.026, 12)], "brass", lev, (0, 0, 0))
    for v in g.data.vertices: v.co -= Vector((px, py, pz))
    return root

def tree(o):
    yield o
    for c in o.children: yield from tree(c)

if __name__ == "__main__":
    root = build()
    path = os.path.join(OUTDIR, "PH_LeverBox_s0_%s.fbx" % VER)
    if os.path.exists(path) and not RONLY: print("EXISTS, not overwriting:", path); sys.exit(0)
    if not RONLY:
        bpy.ops.object.select_all(action="DESELECT")
        for o in tree(root): o.select_set(True)
        bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                                 bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True,
                                 add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE")
        print("EXPORTED", path)
        ms = [o for o in tree(root) if o.type == "MESH"]
        print("STATS verts %d tris %d nodes %d" % (sum(len(o.data.vertices) for o in ms),
              sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in ms), len(list(tree(root)))))
        bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SRC, "PH_LeverBox_s0_%s.blend" % VER))
    # renders: the face straight on (to compare with the UI picture), the player's view, and the box beside a 1.8 m Driver
    P.workbench(bg=(0.30, 0.31, 0.34)); sc = bpy.context.scene; sc.display.shading.show_cavity = True
    obj("Floor", [box((-4, -4, -0.05), (4, 4, 0))], "floor")
    drv = P.driver(-1.15, 0.0); drv.data.materials.clear(); drv.data.materials.append(mat("driver"))
    bpy.context.view_layer.update()                            # world matrices are stale when the export step was skipped
    face = bpy.data.objects["Face"]; c = face.matrix_world.translation; nrm = face.matrix_world.to_3x3() @ Vector((0, -1, 0))
    shots = [("face", R.cam("C_face", tuple(c + nrm * 3), look=tuple(c), ortho=1.25), 1600, 1000),
             ("player", R.cam("C_pl", tuple(c + Vector((-0.5, -1.2, 0.9))), look=tuple(c), lens=35), 1600, 900),
             ("scale", R.cam("C_sc", (3.2, -4.0, 2.8), look=(0, 0, 0.8), lens=50), 1600, 900)]
    if V2:   # renders only (after the export + blend save): show the textures, and cut Dial_Red to a sample band as the shader would
        sc.display.shading.color_type = "TEXTURE"
        red = bpy.data.objects["Dial_Red"]; rs = float(arg("--red", "0.78"))
        vv, ff, uu = arc(RO + 0.004, RB - 0.004, rs, 1.0, -0.021, -0.015, n=10, cz=DC)
        me = bpy.data.meshes.new("Dial_Red_render"); me.from_pydata(vv, [], ff); me.materials.append(mat("red")); red.data = me
        shots += [("close", R.cam("C_cl", tuple(c + nrm * 0.95 + Vector((0, 0, 0.05))), look=tuple(c), lens=35), 1600, 1000),
                  ("lever", R.cam("C_lp", (0.15, -1.6, 1.35), look=(BW, -0.1, 0.65), lens=35), 1200, 1000)]
    for nm, cam, w, h in shots:
        sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y = w, h
        sc.render.filepath = os.path.join(RD, "LB_%s_%s.png" % (nm, TAG)); assert not os.path.exists(sc.render.filepath) or not RONLY, sc.render.filepath; bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
