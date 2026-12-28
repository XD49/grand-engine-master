# CRASH-1: grey-box of the new start (rebel transport plane shot down), Level Designer 2026-12-20.
# Brief: Lead CRASH-1 (story-v5-build-plan.md piece 1). Grey boxes only, real metres.
# Run (headless):
#   "C:/Program Files/Blender Foundation/Blender 5.1/blender.exe" -b --factory-startup --python tools/blender/make_ld_crashsite_v02.py -- [all|export|plan|stills]
# Frame: origin = the player's spawn (wake point) on the ground. Blender X = east, +Y = north (= Unity +Z after export,
# axis_forward -Z, up Y), Z up. The plane flew north: impact at the south end, the nose came to rest at the north end.
# v02 (Lead CRASH-1 v02): night start 20:00, fires as stepping stones (hop line-of-sight check), fallen logs,
#   tail locker = ammo + one weapon part (the first weapon is made at the bench), night stills.
# Out: ArtSource/Levels/CrashSite/v02/ (CrashSite_v01.fbx, .blend, points.json, raw renders).
import bpy, bmesh, os, sys, json, math, random
from mathutils import Vector, Matrix

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OD = os.path.join(ROOT, "ArtSource", "Levels", "CrashSite", "v02")
os.makedirs(OD, exist_ok=True)
MODE = (sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv and len(sys.argv) > sys.argv.index("--") + 1 else "all")
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
RNG = random.Random(11)

# ---------------------------------------------------------------- colours (Workbench object colour + Eevee base colour)
HULL, HULL_IN, BURNT, SCORCH, GOUGE, SNOW, BERM, CRATE, BODY, AXE, FIRE, TREE, BENCH = (
    "#7d7f80", "#5f6163", "#3e3f40", "#4a4846", "#2c2b2a", "#eceeef", "#dfe3e6", "#8c8a84", "#3a3d44", "#9a3a2a",
    "#ff7a1a", "#55524e", "#a09a8c")


def lin(h):
    h = h.lstrip("#"); return [(int(h[i:i + 2], 16) / 255) ** 2.2 for i in (0, 2, 4)] + [1.0]


COLLS = {}


def coll(name, parent=None):
    if name in COLLS: return COLLS[name]
    c = bpy.data.collections.new(name); (parent if parent is not None else sc.collection).children.link(c)
    COLLS[name] = c; return c


MATS = {}


def mat(col, emit=0.0, rough=0.7):
    key = (col, emit)
    if key in MATS: return MATS[key]
    m = bpy.data.materials.new("M_" + col.lstrip("#") + ("_E" if emit else ""))
    m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = lin(col); b.inputs["Roughness"].default_value = rough
    if emit:
        b.inputs["Emission Color"].default_value = lin(col); b.inputs["Emission Strength"].default_value = emit
    m.diffuse_color = lin(col); MATS[key] = m; return m


def mk(name, verts, faces, c, col, M=None, emit=0.0):
    me = bpy.data.meshes.new(name); me.from_pydata([tuple(v) for v in verts], [], faces); me.update()
    ob = bpy.data.objects.new(name, me); c.objects.link(ob)
    ob.color = lin(col); me.materials.append(mat(col, emit))
    if M is not None: ob.matrix_world = M
    return ob


def box_v(lo, hi):
    (x0, y0, z0), (x1, y1, z1) = lo, hi
    v = [(x0, y0, z0), (x1, y0, z0), (x1, y1, z0), (x0, y1, z0), (x0, y0, z1), (x1, y0, z1), (x1, y1, z1), (x0, y1, z1)]
    f = [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
    return v, f


def box(name, lo, hi, c, col, M=None, emit=0.0):
    v, f = box_v(lo, hi); return mk(name, v, f, c, col, M, emit)


def frame(x, y, z=0.0, yaw=0.0, pitch=0.0, roll=0.0):
    return (Matrix.Translation((x, y, z)) @ Matrix.Rotation(math.radians(yaw), 4, "Z")
            @ Matrix.Rotation(math.radians(pitch), 4, "Y") @ Matrix.Rotation(math.radians(roll), 4, "X"))


def octa(w, h, c, z0, cb=0.25):
    # top corners chamfered by c, bottom corners only by cb: a cargo hull has a flat, wide floor
    return [(-w / 2, z0 + cb), (-w / 2, z0 + h - c), (-w / 2 + c, z0 + h), (w / 2 - c, z0 + h),
            (w / 2, z0 + h - c), (w / 2, z0 + cb), (w / 2 - cb, z0), (-w / 2 + cb, z0)]


def fuselage(name, stations, c, M, cap_end=False, tear=0.5, t=0.18):
    """Hollow hull shell lofted along local +X. stations = [(x, w, h, z0)], octagon section.
    Both ends open (torn), unless cap_end closes the far end. The near (x = first) end is torn: ring jittered."""
    verts, faces = [], []
    n = 8; S = len(stations)
    jit = [RNG.uniform(-tear, tear) for _ in range(n)]
    jit2 = [RNG.uniform(-tear, tear) for _ in range(n)]
    for si, (x, w, h, z0) in enumerate(stations):
        cc = min(c, w * 0.3, h * 0.3)
        out = octa(w, h, cc, z0); inn = octa(w - 2 * t, h - 2 * t, max(cc - t * 0.4, 0.05), z0 + t, 0.12)
        for k in range(n):
            dx = jit[k] if si == 0 else (jit2[k] if (si == S - 1 and not cap_end) else 0.0)
            verts.append((x + dx, out[k][0], out[k][1]))
        for k in range(n):
            dx = jit[k] if si == 0 else (jit2[k] if (si == S - 1 and not cap_end) else 0.0)
            verts.append((x + dx, inn[k][0], inn[k][1]))
    O = lambda s, k: s * 2 * n + (k % n)
    I = lambda s, k: s * 2 * n + n + (k % n)
    for s in range(S - 1):
        for k in range(n):
            faces.append((O(s, k), O(s, k + 1), O(s + 1, k + 1), O(s + 1, k)))
            faces.append((I(s, k), I(s + 1, k), I(s + 1, k + 1), I(s, k + 1)))
    for k in range(n):  # torn rim at the near end
        faces.append((O(0, k), I(0, k), I(0, k + 1), O(0, k + 1)))
    if cap_end:
        faces.append(tuple(O(S - 1, k) for k in range(n)))
        faces.append(tuple(I(S - 1, k) for k in reversed(range(n))))
    else:
        for k in range(n):
            faces.append((O(S - 1, k), O(S - 1, k + 1), I(S - 1, k + 1), I(S - 1, k)))
    return mk(name, verts, faces, GEO, HULL, M)


def strip(name, pts, width, z, c, col, jag=0.0):
    """Flat ribbon along a polyline (scorch / gouge), z above ground."""
    verts, faces = [], []
    for i, p in enumerate(pts):
        a = Vector(pts[max(i - 1, 0)]); b = Vector(pts[min(i + 1, len(pts) - 1)])
        d = (b - a).normalized(); nrm = Vector((-d.y, d.x))
        wl = width / 2 + RNG.uniform(-jag, jag); wr = width / 2 + RNG.uniform(-jag, jag)
        verts += [(p[0] + nrm.x * wl, p[1] + nrm.y * wl, z), (p[0] - nrm.x * wr, p[1] - nrm.y * wr, z)]
    for i in range(len(pts) - 1):
        faces.append((2 * i, 2 * i + 1, 2 * i + 3, 2 * i + 2))
    return mk(name, verts, faces, c, col)


def ridge(name, pts, width, height, c, col):
    """Snow berm: triangular ridge along a polyline."""
    verts, faces = [], []
    for i, p in enumerate(pts):
        a = Vector(pts[max(i - 1, 0)]); b = Vector(pts[min(i + 1, len(pts) - 1)])
        d = (b - a).normalized(); nrm = Vector((-d.y, d.x))
        hh = height * (0.55 + 0.45 * math.sin(math.pi * i / max(len(pts) - 1, 1)))
        verts += [(p[0] + nrm.x * width / 2, p[1] + nrm.y * width / 2, -0.05), (p[0], p[1], hh),
                  (p[0] - nrm.x * width / 2, p[1] - nrm.y * width / 2, -0.05)]
    for i in range(len(pts) - 1):
        a = 3 * i; b = 3 * (i + 1)
        faces += [(a, b, b + 1, a + 1), (a + 1, b + 1, b + 2, a + 2)]
    faces += [(0, 1, 2), (3 * (len(pts) - 1) + 2, 3 * (len(pts) - 1) + 1, 3 * (len(pts) - 1))]
    return mk(name, verts, faces, c, col)


def cyl_v(r, h, seg=10, z0=0.0):
    v = [(r * math.cos(2 * math.pi * i / seg), r * math.sin(2 * math.pi * i / seg), z0) for i in range(seg)]
    v += [(x, y, z0 + h) for x, y, _ in v]
    f = [tuple(reversed(range(seg))), tuple(range(seg, 2 * seg))]
    f += [(i, (i + 1) % seg, seg + (i + 1) % seg, seg + i) for i in range(seg)]
    return v, f


def cone_v(r, h, seg=8):
    v = [(r * math.cos(2 * math.pi * i / seg), r * math.sin(2 * math.pi * i / seg), 0) for i in range(seg)] + [(0, 0, h)]
    f = [tuple(reversed(range(seg)))] + [(i, (i + 1) % seg, seg) for i in range(seg)]
    return v, f


def pt(name, M_or_xyz, label, kind, yaw=0.0):
    """Marked point = empty (exported). Also stored for the plan sheet."""
    if isinstance(M_or_xyz, Matrix):
        loc = M_or_xyz.to_translation()
    else:
        loc = Vector(M_or_xyz)
    e = bpy.data.objects.new(name, None); PTS_C.objects.link(e)
    e.empty_display_type = "ARROWS" if kind == "spawn" else "PLAIN_AXES"; e.empty_display_size = 0.6
    e.location = loc; e.rotation_euler = (0, 0, math.radians(yaw))
    POINTS.append(dict(name=name, kind=kind, label=label, x=round(loc.x, 2), y=round(loc.y, 2), z=round(loc.z, 2), yaw=yaw))
    return loc


# ---------------------------------------------------------------- collections
ROOTC = coll("CrashSite_v02")
GEO = coll("Geo", ROOTC)          # exported: hull shells, wing, debris, berms, scorch
PTS_C = coll("Points", ROOTC)     # exported: PT_ empties for the Coder
MRK = coll("Markers", ROOTC)      # exported: MRK_ stand-ins (bodies, axe, bench, loot) - the Coder may swap them
CTX = coll("Context_noexport")    # not exported: snow ground, stand-in trees, fire flames + lights
POINTS = []
HULLS = []

# ---------------------------------------------------------------- the skid trail (impact south -> nose north)
TRAIL = [(17.0, -78.0), (17.5, -66.0), (18.0, -54.0), (18.0, -42.0), (17.5, -30.0), (17.0, -18.0), (17.5, -6.0),
         (19.0, 6.0), (21.0, 18.0), (22.5, 30.0), (24.0, 42.0)]
trail_len = sum((Vector(TRAIL[i + 1]) - Vector(TRAIL[i])).length for i in range(len(TRAIL) - 1))
dense = []
for i in range(len(TRAIL) - 1):
    a, b = Vector(TRAIL[i]), Vector(TRAIL[i + 1])
    for k in range(4): dense.append(tuple(a.lerp(b, k / 4)))
dense.append(TRAIL[-1])
strip("SCORCH_Strip", dense, 10.0, 0.03, GEO, SCORCH, jag=1.6)
strip("SCORCH_Gouge", dense[2:], 3.2, 0.05, GEO, GOUGE, jag=0.5)
# ---------------------------------------------------------------- HULL 1: TAIL section (broke off first, south)
# local +X = from its torn front end back toward the tail. It lies with the torn end facing north (where the rest went).
TAIL_M = frame(16.5, -33.0, 0.05, yaw=-95.0, roll=6.0)
fuselage("HULL_Tail", [(0, 4.4, 4.0, 0.0), (5.0, 4.4, 4.0, 0.0), (8.0, 3.4, 3.4, 0.35), (11.0, 2.2, 2.8, 0.8)], 0.9,
         TAIL_M, cap_end=True)
HULLS.append(("Tail", TAIL_M, 11.0, 4.4))
box("HULL_Tail_Fin", (6.5, -0.15, 3.0), (11.2, 0.15, 8.2), GEO, HULL, TAIL_M)
box("HULL_Tail_StabL", (8.6, 1.0, 2.6), (11.0, 5.6, 2.8), GEO, HULL, TAIL_M)
box("HULL_Tail_StabR", (8.6, -4.2, 2.6), (11.0, -1.0, 2.8), GEO, BURNT, TAIL_M)   # right stab torn short
# inside: cargo straps, a fallen crate halfway that leaves a 1.5 m gap, the ammo locker at the dark far end
box("DEB_Tail_Crate", (4.0, -1.95, 0.18), (5.3, 0.3, 1.5), GEO, CRATE, TAIL_M)        # gap about 1.5 m on the +y side
box("DEB_Tail_Shelf", (1.0, 1.55, 0.18), (3.6, 2.0, 1.9), GEO, HULL_IN, TAIL_M)
box("MRK_Tail_AmmoLocker", (10.0, -0.55, 0.85), (10.45, 0.55, 2.5), MRK, CRATE, TAIL_M)
pt("PT_Loot_Tail", TAIL_M @ Matrix.Translation((9.6, 0, 1.0)), "far end: ammo + one weapon part (no gun)", "loot")

# ---------------------------------------------------------------- debris between tail and middle
NAC_M = frame(9.0, -22.0, 0.0, yaw=40.0, roll=25.0)        # a torn-off engine nacelle
mk("ENG_Nacelle", *cyl_v(1.0, 4.2, 10, 0.0), GEO, BURNT, NAC_M @ Matrix.Rotation(math.radians(90), 4, "Y") @ Matrix.Translation((-1.0, 0, -2.1)))
WING_M = frame(27.0, -12.0, 0.0, yaw=72.0, roll=-8.0)       # the left outer wing, flat on the snow
mk("WING_Piece", [(0, -1.8, 0.1), (14.0, -1.0, 0.1), (14.0, 0.9, 0.1), (0, 2.0, 0.1),
                  (0, -1.8, 0.6), (14.0, -1.0, 0.35), (14.0, 0.9, 0.35), (0, 2.0, 0.6)],
   [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)], GEO, HULL, WING_M)

# ---------------------------------------------------------------- HULL 2: MIDDLE section (cargo hold, slewed round)
# It spun as it slid: its rear torn mouth now faces the spawn. Local +X runs from the mouth into the hold.
MOUTH = Vector((8.5, -0.5)); AXD = Vector((0.82, 0.57)).normalized()
MID_YAW = math.degrees(math.atan2(AXD.y, AXD.x))
MID_M = frame(MOUTH.x, MOUTH.y, -0.15, yaw=MID_YAW, roll=-4.0)
fuselage("HULL_Mid", [(0, 4.4, 4.2, 0.0), (15.0, 4.4, 4.2, 0.0)], 0.9, MID_M, cap_end=False, tear=0.6)
HULLS.append(("Mid", MID_M, 15.0, 4.4))
# wing stub on the roof (high wing), right side (-y), with its engine still burning
box("WING_Stub", (5.0, -7.5, 4.1), (8.6, -1.5, 4.5), GEO, HULL, MID_M)
mk("ENG_Stub", *cyl_v(0.9, 3.8, 10, 0.0), GEO, BURNT,
   MID_M @ Matrix.Translation((4.6, -5.4, 3.3)) @ Matrix.Rotation(math.radians(90), 4, "Y"))
# inside: fold-down crew seats along both walls, crates, a jam of cargo at the front end with a 1.4 m way out
for sgn, nm in ((1, "L"), (-1, "R")):
    y0, y1 = (1.45, 2.0) if sgn > 0 else (-2.0, -1.45)
    box("DEB_Mid_Seats" + nm, (1.5, y0, 0.18), (11.0, y1, 0.65), GEO, HULL_IN, MID_M)
box("DEB_Mid_Crate1", (6.0, -0.9, 0.18), (7.4, 0.5, 1.4), GEO, CRATE, MID_M)
box("DEB_Mid_Jam1", (12.4, -2.0, 0.18), (14.6, 0.3, 2.4), GEO, CRATE, MID_M)     # leaves y 0.3..1.9 = 1.6 m way out
box("DEB_Mid_Jam2", (13.0, -1.6, 2.4), (14.4, 0.4, 3.4), GEO, CRATE, MID_M)
box("MRK_Mid_SupplyLocker", (11.4, 1.6, 0.18), (12.2, 2.05, 2.0), MRK, CRATE, MID_M)
pt("PT_Loot_Mid", MID_M @ Matrix.Translation((11.5, 1.0, 0.2)), "far end: supply locker", "loot")

# ---------------------------------------------------------------- HULL 3: NOSE section (went furthest, dug into a bank)
NOSE_M = frame(22.0, 30.0, 0.0, yaw=80.0, pitch=3.0, roll=5.0)   # pitch +: nose (local +X) dips down
fuselage("HULL_Nose", [(0, 4.4, 4.2, 0.0), (5.5, 4.4, 4.2, 0.0), (8.0, 3.8, 3.6, 0.25), (9.6, 3.0, 2.9, 0.55),
                       (10.6, 1.4, 1.6, 1.0)], 0.9, NOSE_M, cap_end=True)
HULLS.append(("Nose", NOSE_M, 10.6, 4.4))
# bulkhead at x = 4.2 with a 1.4 x 2.1 door, a short corridor to the flight deck
box("HULL_Nose_BulkL", (4.2, 0.7, 0.18), (4.45, 2.05, 3.9), GEO, HULL_IN, NOSE_M)
box("HULL_Nose_BulkR", (4.2, -2.05, 0.18), (4.45, -0.7, 3.9), GEO, HULL_IN, NOSE_M)
box("HULL_Nose_BulkTop", (4.2, -0.7, 2.3), (4.45, 0.7, 3.9), GEO, HULL_IN, NOSE_M)
box("HULL_Nose_Bunk", (4.45, 0.7, 0.18), (6.6, 1.9, 0.9), GEO, HULL_IN, NOSE_M)          # crew rest bunk
box("HULL_Nose_Rack", (4.45, -1.9, 0.18), (6.0, -0.7, 2.2), GEO, HULL_IN, NOSE_M)        # radio rack
box("HULL_Nose_SeatL", (7.6, 0.35, 0.4), (8.3, 1.05, 1.5), GEO, HULL_IN, NOSE_M)
box("HULL_Nose_SeatR", (7.6, -1.05, 0.4), (8.3, -0.35, 1.5), GEO, HULL_IN, NOSE_M)
box("HULL_Nose_Console", (9.0, -1.2, 0.6), (9.6, 1.2, 1.4), GEO, HULL_IN, NOSE_M)
pt("PT_Loot_Nose", NOSE_M @ Matrix.Translation((8.6, 0, 0.7)), "far end: flight deck", "loot")
# snow bank the nose dug into
mk("BERM_NoseBank", *cone_v(5.5, 2.2, 10), GEO, BERM, frame(33.0, 32.0, -0.3) @ Matrix.Scale(1.0, 4, (1, 0.8, 0)))

# berms of pushed snow both sides, broken into pieces so the player can step through the gaps; none under a hull
def in_hull(p, pad=1.6):
    for _, M, L, W in HULLS:
        q = M.inverted() @ Vector((p[0], p[1], 0.0))
        if -pad < q.x < L + pad and abs(q.y) < W / 2 + pad: return True
    return False


for side in (1, -1):
    run = []
    for i, p in enumerate(dense):
        a = Vector(dense[max(i - 1, 0)]); b = Vector(dense[min(i + 1, len(dense) - 1)])
        d = (b - a).normalized(); nrm = Vector((-d.y, d.x)) * side
        run.append((p[0] + nrm.x * 6.2, p[1] + nrm.y * 6.2))
    seg, k = [], 0
    for i, p in enumerate(run):
        if in_hull(p):
            if len(seg) >= 2: ridge("BERM_%s_%02d" % ("W" if side == 1 else "E", k), seg, 2.4, RNG.uniform(0.7, 1.1), GEO, BERM); k += 1
            seg = []; continue
        seg.append(p)
        if len(seg) >= RNG.randint(4, 6) or i == len(run) - 1:
            if len(seg) >= 2:
                ridge("BERM_%s_%02d" % ("W" if side == 1 else "E", k), seg, 2.4, RNG.uniform(0.7, 1.1), GEO, BERM); k += 1
            seg = []          # leave a ~3 m gap to step through

# ---------------------------------------------------------------- loose debris along the trail (kept off hulls + points)
KEEP_OUT = [((0.0, 0.0), 5.0), ((8.5, -0.5), 4.0), ((10.5, 5.5), 3.0), ((3.5, -1.8), 2.5)]
for name, M, L, W in HULLS:
    for s in (0.0, 0.5, 1.0):
        p = M @ Vector((L * s, 0, 0)); KEEP_OUT.append(((p.x, p.y), W * 0.9 + (2.5 if s == 0 else 0)))
KEEP_OUT += [((9.0, -22.0), 3.5), ((27.0 + 4 * math.cos(math.radians(72)), -12 + 4 * math.sin(math.radians(72))), 8.0)]


def free(x, y, r=1.0):
    return all((Vector((x, y)) - Vector(c)).length > rr + r for c, rr in KEEP_OUT)


kinds = ["panel"] * 12 + ["crate"] * 8 + ["seat"] * 5 + ["wheel"] * 2 + ["blade"] * 4 + ["drum"] * 5
RNG.shuffle(kinds)
DEB = []
n = 0
while kinds and n < 4000:
    n += 1
    t = RNG.uniform(0.04, 0.97); i = int(t * (len(dense) - 1)); f = t * (len(dense) - 1) - i
    a, b = Vector(dense[i]), Vector(dense[min(i + 1, len(dense) - 1)])
    p = a.lerp(b, f); d = (b - a).normalized(); nrm = Vector((-d.y, d.x))
    off = RNG.gauss(0, 4.5); x, y = p.x + nrm.x * off, p.y + nrm.y * off
    if not free(x, y, 1.2) or any((Vector((x, y)) - q).length < 3.0 for q in DEB): continue
    k = kinds.pop(); DEB.append(Vector((x, y))); yaw = RNG.uniform(0, 360); idx = len(DEB)
    if k == "panel":
        box("DEB_Panel_%02d" % idx, (-1.1, -0.8, 0), (1.1, 0.8, 0.08), GEO, HULL, frame(x, y, 0.1, yaw, RNG.uniform(-25, 25), RNG.uniform(5, 35)))
    elif k == "crate":
        s = RNG.uniform(0.7, 1.2); box("DEB_Crate_%02d" % idx, (-s / 2, -s / 2, -0.1), (s / 2, s / 2, s * 0.9), GEO, CRATE, frame(x, y, 0, yaw, 0, RNG.uniform(-8, 8)))
    elif k == "seat":
        box("DEB_Seat_%02d" % idx, (-0.3, -0.3, 0), (0.3, 0.3, 0.5), GEO, HULL_IN, frame(x, y, 0, yaw, 0, 70))
    elif k == "wheel":
        mk("DEB_Wheel_%02d" % idx, *cyl_v(0.65, 0.45, 12, -0.22), GEO, BURNT, frame(x, y, 0.55, yaw, 0, 80))
    elif k == "blade":
        box("DEB_PropBlade_%02d" % idx, (-0.15, -0.04, -0.6), (0.15, 0.04, 2.0), GEO, BURNT, frame(x, y, 0, yaw, RNG.uniform(15, 35), 0))
    else:
        mk("DEB_Drum_%02d" % idx, *cyl_v(0.3, 0.9, 10), GEO, CRATE, frame(x, y, 0.3, yaw, 0, 90 if RNG.random() < 0.6 else 0))
# snapped trees at the impact end (it came in low through the dead forest)
for i, (x, y) in enumerate([(12, -76), (22.5, -72), (11.5, -66), (24, -61), (13, -55)]):
    mk("DEB_Snapped_%02d" % i, *cyl_v(0.22, RNG.uniform(1.0, 2.4), 7), GEO, TREE, frame(x, y))

# ---------------------------------------------------------------- the marked points
SPAWN_YAW = 0.0     # facing +X = east, at the middle hull's mouth
pt("PT_Spawn", (0.0, 0.0, 0.0), "SPAWN (wake, facing east)", "spawn", yaw=SPAWN_YAW)
pt("PT_Axe", (3.6, -1.9, 0.0), "axe", "axe", yaw=30)
pt("PT_Bench", (10.6, 6.0, 0.0), "bench: first craft = the first weapon", "bench", yaw=MID_YAW)

FIRES = [("PT_Fire_01", (7.2, -2.4), 1.0, "F1 mouth of the hold (biggest)"),
         ("PT_Fire_02", tuple((MID_M @ Vector((5.0, -7.5, 0))).xy), 0.8, "F2 under the wing stub"),
         ("PT_Fire_03", (10.8, -20.0), 0.8, "F3 torn engine"),
         ("PT_Fire_04", (25.0, -16.5), 0.9, "F4 wing fuel"),
         ("PT_Fire_05", tuple((TAIL_M @ Vector((-1.6, 2.4, 0))).xy), 0.7, "F5 tail break"),
         ("PT_Fire_06", (27.0, 10.0), 0.6, "F6 fuel pool east of the hold"),
         ("PT_Fire_07", tuple((NOSE_M @ Vector((-1.8, -2.6, 0))).xy), 0.7, "F7 nose break"),
         ("PT_Fire_08", (17.0, -60.0), 0.5, "F8 impact scar")]
for nm, (x, y), size, lab in FIRES:
    pt(nm, (x, y, 0.0), lab, "fire")
    for j, (dx, dy, hs, rs) in enumerate(((0, 0, 1.0, 0.55), (0.45, 0.25, 0.65, 0.4), (-0.35, 0.35, 0.75, 0.4), (0.1, -0.45, 0.55, 0.35))):
        mk("FX_Flame_%s_%d" % (nm[-2:], j), *cone_v(rs * size, 2.4 * hs * size, 6), CTX, FIRE,
           frame(x + dx * size, y + dy * size, 0, RNG.uniform(0, 60), RNG.uniform(-8, 8), RNG.uniform(-8, 8)), emit=12.0)
    mk("FX_FireBed_" + nm[-2:], *cyl_v(1.4 * size, 0.15, 10), CTX, BURNT, frame(x, y))
    ld = bpy.data.lights.new("L_" + nm, "POINT"); ld.color = (1.0, 0.45, 0.12); ld.energy = 2500 * size; ld.shadow_soft_size = 0.6
    lo = bpy.data.objects.new("L_" + nm, ld); CTX.objects.link(lo); lo.location = (x, y, 1.4 * size)

BODY_DIM = (1.75, 0.5, 0.3)


def body(nm, M, lab):
    box("MRK_" + nm, (-0.88, -0.25, 0), (0.88, 0.25, 0.3), MRK, BODY, M)
    pt("PT_" + nm, M, lab, "crew")


body("Crew_01", frame(5.6, -4.2, 0.0, 20), "C1 thrown clear, by the axe")
body("Crew_02", MID_M @ Matrix.Translation((4.0, 1.72, 0.66)), "C2 strapped in, hold")
body("Crew_03", MID_M @ Matrix.Translation((8.5, -1.72, 0.66)), "C3 strapped in, hold")
body("Crew_04", frame(13.0, -18.5, 0.0, 110), "C4 by the torn engine")
body("Crew_05", frame(23.0, -9.5, 0.0, 60), "C5 under the wing edge")
body("Crew_06", NOSE_M @ Matrix.Translation((8.0, 0.7, 1.5)), "C6 pilot (flight deck)")
body("Crew_07", NOSE_M @ Matrix.Translation((6.2, -0.2, 0.2)) @ Matrix.Rotation(math.radians(90), 4, "Z"), "C7 radio op. (corridor)")

box("MRK_Axe_Head", (-0.12, -0.04, 0.0), (0.12, 0.04, 0.05), MRK, AXE, frame(3.6, -1.9, 0.0, 30) @ Matrix.Translation((0.42, 0, 0)))
box("MRK_Axe_Haft", (-0.45, -0.02, 0.0), (0.45, 0.02, 0.04), MRK, BODY, frame(3.6, -1.9, 0.0, 30))
BENCH_M = frame(10.6, 6.0, 0.0, MID_YAW)
box("MRK_Bench_Pallet", (-1.1, -0.6, 0.78), (1.1, 0.6, 0.9), MRK, BENCH, BENCH_M)
box("MRK_Bench_CrateA", (-1.0, -0.5, 0.0), (-0.3, 0.5, 0.78), MRK, CRATE, BENCH_M)
box("MRK_Bench_CrateB", (0.3, -0.5, 0.0), (1.0, 0.5, 0.78), MRK, CRATE, BENCH_M)

# ---------------------------------------------------------------- fallen dead logs to drag to a fire (v02)
# (x, y, yaw, length m, note). One within 10 m of F1 so the first drag is obvious; most at the impact end where
# the plane snapped trees (they fell the way it flew, north-ish).
LOGS = [((1.5, -9.5), 75, 4.0, "first drag: 9 m from F1"),
        ((4.0, -27.0), 105, 5.5, "west of the torn engine F3"),
        ((9.5, -71.0), 80, 7.0, "snapped at the impact"),
        ((25.5, -68.0), 100, 6.0, "snapped at the impact"),
        ((9.0, -61.5), 70, 8.0, "snapped at the impact"),
        ((26.5, -57.0), 115, 5.0, "snapped at the impact")]
for i, ((x, y), yaw, L, note) in enumerate(LOGS, 1):
    r = 0.16 + 0.012 * L
    M = frame(x, y, r, yaw) @ Matrix.Rotation(math.radians(90), 4, "Y") @ Matrix.Translation((0, 0, -L / 2))
    mk("MRK_Log_%02d" % i, *cyl_v(r, L, 8), MRK, TREE, M)
    pt("PT_Log_%02d" % i, (x, y, 0.0), "log %.1f m, %s" % (L, note), "log", yaw=yaw)
    POINTS[-1]["length"] = L

# ---------------------------------------------------------------- context (not exported): snow ground + thin dead trees
gv, gf = box_v((-200, -200, -0.5), (200, 200, 0.0)); g = mk("CTX_Snow", gv, gf, CTX, SNOW)
TREES = []
tries = 0
while len(TREES) < 260 and tries < 20000:
    tries += 1
    x, y = RNG.uniform(-60, 80), RNG.uniform(-110, 80)
    v = Vector((x, y))
    # distance to the trail centre line
    dmin = min((v - Vector(q)).length for q in dense)
    if dmin < 9.0 or v.length < 8.0 or not free(x, y, 1.5): continue
    if any((v - q).length < RNG.uniform(6, 14) for q in TREES): continue
    TREES.append(v)
    h = RNG.uniform(8, 15) if RNG.random() < 0.85 else RNG.uniform(3, 5)
    mk("CTX_Tree_%03d" % len(TREES), *cyl_v(RNG.uniform(0.12, 0.22), h, 6), CTX, TREE, frame(x, y))

# ---------------------------------------------------------------- fire stepping stones: line of sight per hop (v02)
# Standing 1.5 m from fire A towards B, eye at 1.7 m, looking at B's flames (0.9 m and 1.8 m). Hulls, berms, debris and
# stand-ins block; trees and the fire cones do not (thin trunks; the cones are not geometry).
HOPS = [("PT_Spawn", "PT_Fire_01"), ("PT_Fire_01", "PT_Fire_02"), ("PT_Fire_02", "PT_Fire_06"), ("PT_Fire_06", "PT_Fire_07"),
        ("PT_Fire_01", "PT_Fire_03"), ("PT_Fire_03", "PT_Fire_04"), ("PT_Fire_03", "PT_Fire_05"), ("PT_Fire_05", "PT_Fire_08")]
CTX.hide_viewport = True
bpy.context.view_layer.update()
dg = bpy.context.evaluated_depsgraph_get()
PP = {p["name"]: p for p in POINTS}
HOP_OUT = []
for a, b in HOPS:
    A = Vector((PP[a]["x"], PP[a]["y"], 0)); B = Vector((PP[b]["x"], PP[b]["y"], 0))
    d = (B - A).length; u = (B - A).normalized()
    o = A + u * (0.0 if a == "PT_Spawn" else 1.5) + Vector((0, 0, 1.7))
    seen = []
    for hz in (0.9, 1.8):
        t = B + Vector((0, 0, hz)); dv = t - o
        hit, loc, nrm, idx, ob, _ = sc.ray_cast(dg, o, dv.normalized(), distance=dv.length - 0.8)
        seen.append(None if hit else "clear")
        if hit: seen[-1] = ob.name
    vis = "clear" in seen
    HOP_OUT.append(dict(a=a, b=b, dist=round(d, 1), visible=vis, blocked_by=[x for x in seen if x != "clear"]))
    print("HOP %s -> %s %.1f m %s %s" % (a, b, d, "SEEN" if vis else "BLOCKED", seen))
CTX.hide_viewport = False

# ---------------------------------------------------------------- data out
with open(os.path.join(OD, "points.json"), "w") as fh:
    json.dump(dict(points=POINTS, trail=TRAIL, trail_len=round(trail_len, 1),
                   hulls=[dict(name=n_, length=L, width=W,
                               outline=[tuple(round(c, 2) for c in (M @ Vector(p)).xy) for p in
                                        ((0, -W / 2, 0), (L, -W / 2, 0), (L, W / 2, 0), (0, W / 2, 0))])
                          for n_, M, L, W in HULLS],
                   trees=[(round(t.x, 1), round(t.y, 1)) for t in TREES], hops=HOP_OUT), fh, indent=1)
print("trail length %.1f m, debris %d, trees %d, points %d" % (trail_len, len(DEB), len(TREES), len(POINTS)))


def export():
    bpy.ops.object.select_all(action="DESELECT")
    for c in (GEO, PTS_C, MRK):
        for o in c.objects: o.select_set(True)
    bpy.context.view_layer.objects.active = GEO.objects[0]
    bpy.ops.export_scene.fbx(filepath=os.path.join(OD, "CrashSite_v02.fbx"), use_selection=True,
                             apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True,
                             add_leaf_bones=False, bake_anim=False)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OD, "CrashSite_v02.blend"))


def cam(name, loc, look, lens=None, ortho=None):
    cd = bpy.data.cameras.new(name); co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co)
    co.location = loc
    co.rotation_euler = (Vector(look) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    if ortho: cd.type = "ORTHO"; cd.ortho_scale = ortho
    if lens: cd.lens = lens; cd.sensor_width = 36
    sc.camera = co; return co


def render_plan():
    sc.render.engine = "BLENDER_WORKBENCH"
    sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "OBJECT"; sh.show_cavity = False
    sh.show_shadows = False; sh.show_backface_culling = False
    w = bpy.data.worlds.new("W"); w.color = (0.9, 0.9, 0.9); sc.world = w
    for o in CTX.objects:
        if o.name.startswith(("L_", "CTX_Snow", "FX_FireBed")): o.hide_render = True
    # cutaway: the camera sees only what is below 2.3 m above the ground, so the hull interiors show from above
    tail_c = TAIL_M @ Vector((5.5, 0, 0)); nose_c = NOSE_M @ Vector((5.3, 0, 0))
    views = [("full", 16.0, -18.0, 140.0, 700, 1400), ("spawn", 9.5, 1.5, 34.0, 900, 900),
             ("tail", tail_c.x, tail_c.y, 15.0, 450, 450), ("nose", nose_c.x, nose_c.y, 15.0, 450, 450)]
    meta = {}
    for nm, cx, cy, ortho, W, H in views:
        c = cam("CamPlan_" + nm, (cx, cy, 60.0), (cx, cy, 0.0), ortho=ortho)
        c.rotation_euler = (0, 0, 0); c.data.clip_start = 60.0 - 2.3; c.data.clip_end = 70.0
        sc.render.resolution_x, sc.render.resolution_y = W, H; sc.render.film_transparent = True
        sc.render.filepath = os.path.join(OD, "_raw_plan_%s.png" % nm); bpy.ops.render.render(write_still=True)
        meta[nm] = dict(cx=cx, cy=cy, ortho=ortho, W=W, H=H)
    with open(os.path.join(OD, "_raw_plan.json"), "w") as fh:
        json.dump(meta, fh)
    for o in CTX.objects: o.hide_render = False


FOG_D, FOG_L = 0.075, 0.55    # density 0.075 = about 5 % seen through at 40 m (the game fog reads to ~38 m)


def render_stills():
    sc.render.engine = "BLENDER_EEVEE"
    ee = sc.eevee
    for attr, val in (("use_raytracing", True), ("volumetric_end", 160.0), ("volumetric_tile_size", "4"),
                      ("volumetric_samples", 96), ("taa_render_samples", 64), ("use_shadows", True)):
        if hasattr(ee, attr): setattr(ee, attr, val)
    sc.view_settings.view_transform = "AgX"; sc.view_settings.look = "AgX - Base Contrast"
    sc.view_settings.exposure = 0.0
    # NIGHT 20:00, fully dark, no moon: black sky, fog that only shows where the fires light it
    w = bpy.data.worlds.new("Night"); w.use_nodes = True; sc.world = w
    bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.004, 0.005, 0.007, 1); bg.inputs[1].default_value = 1.0
    if hasattr(ee, "use_volumetric_shadows"): ee.use_volumetric_shadows = True
    fv, ff = box_v((-200, -200, -1.0), (200, 200, 45.0)); fog = mk("CTX_FogBox", fv, ff, CTX, SNOW)
    fm = bpy.data.materials.new("M_Fog"); fm.use_nodes = True; nt = fm.node_tree
    nt.nodes.remove(nt.nodes["Principled BSDF"])
    vs = nt.nodes.new("ShaderNodeVolumePrincipled")
    vs.inputs["Color"].default_value = (0.9, 0.92, 0.95, 1); vs.inputs["Density"].default_value = FOG_D
    vs.inputs["Anisotropy"].default_value = 0.3
    nt.links.new(vs.outputs[0], nt.nodes["Material Output"].inputs["Volume"])
    fog.data.materials.clear(); fog.data.materials.append(fm)
    sc.render.resolution_x, sc.render.resolution_y = 1600, 900; sc.render.film_transparent = False
    shots = [("_raw_still_A.png", (0.0, 0.0, 1.7), (10.0, -1.6, 1.0)),     # wake: east, the hold's burning mouth, the axe
             ("_raw_still_C.png", (17.0, -7.0, 1.7), (17.5, -40.0, 1.2))]   # in the trail by the hold, looking south down it
    for fn, eye, look in shots:
        c = cam("Cam_" + fn, eye, look, lens=22.0); c.data.clip_end = 400
        sc.render.filepath = os.path.join(OD, fn); bpy.ops.render.render(write_still=True)


if MODE in ("all", "export"): export()
if MODE in ("all", "plan"): render_plan()
if MODE in ("all", "stills"): render_stills()
print("done", MODE)
