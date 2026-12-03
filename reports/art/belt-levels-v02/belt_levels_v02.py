"""Belt levels v02 (Art) = GM round 1 on v01 (9769728b): the build-view fade is the engine's WallFade DITHER (Systems 51149aa), not alpha:
  the Gantry deck and both Hoists sit on the Wall layer (collection Wall_layer, object property layer="Wall") with WallFade-ready materials;
  the ore on the Gantry and in the buckets stays solid. Names on the sheet: the deck is the Gantry, the lift is the Hoist (GM PROPOSED, Systems OK).
  Run with `-- fadeonly` to render only the build view pair (solid | dither); the stills and loops of v01 are unchanged.
v01 header follows.
Belt levels v01 (Art): the director asked "Do we have options for belt to be place in different height?" (via the Lead).
Shows Systems' proposal (Belt levels v01, office/systems 40cf8048) and the height options around it, each with how ramps and the Turntable reach work.
MAIN (the proposal, loop): ground belt -> Turntable -> UP LIFT (1 tile, bucket lift) -> deck span 4 tiles at 2.2 m clear -> DOWN LIFT -> ground belt.
  Under the span (tiles stay buildable): a crossing ground belt, a walk lane with the grey-box Master (PLACEHOLDER, 1.8 m) walking under,
  a wall (height assumed 1.5 m), a Turntable (peak 1.33 m). The Turntable feeds the up lift's ground-side hopper; it never reaches the deck.
  The deck and lift heads use their own fade-ready materials (alpha), shown solid and faded in the 35 deg build view.
OPTIONS (stills): A ground 0.12 | B raised 0.62 on 2-tile ramps | C deck 2.2 on 3-tile ramps (37 deg, NOT proposed, red) | D deck 2.2 on lifts (Systems).
Reuses the Turntable rig and helpers from reports/art/turntable-v04/turntable_v04.py (read-only, sliced in by section markers).
Run: blender.exe -b --factory-startup --python reports/art/belt-levels-v01/belt_levels_v01.py -- [quick]
Writes (refuses to overwrite): PH_Belt_levels_v01.blend, frames_{third,feed}_v01/, {build_solid,build_fade,opt_a,opt_b,opt_c,opt_d,third,feed}_v01.png, meta_v01.json
Eevee only, flat-shaded blockout.
"""
import bpy, bmesh, os, sys, math, time, random, json
from mathutils import Vector, Matrix
T0 = time.time(); HERE = os.path.dirname(os.path.abspath(__file__))
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
QUICK = "quick" in ARGS; FADEONLY = "fadeonly" in ARGS; SUF = ("quick_" if QUICK else "") + "v02"
def OUT(pat): return os.path.join(HERE, pat % SUF)
if not QUICK and any(os.path.exists(OUT(p)) for p in ("meta_%s.json", "frames_third_%s", "build_solid_%s.png", "PH_Belt_levels_%s.blend")): sys.exit("exists: never overwrite, bump the version")
GFPS, W, H = 15, 960, 600
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
rnd = random.Random(11)
# ---- the shared rig (sliced by section markers from the Turntable v04 script) ----
TTS_SRC = os.path.join(HERE, "..", "turntable-v04", "turntable_v04.py"); _s = open(TTS_SRC, encoding="utf-8").read()
def sect(a, b): i = _s.index(a); return _s[i:_s.index(b, i)]
NT, SAME, LAY, SINGLE, ROW, PAIR = 3, False, "levels", False, False, False
exec(compile(sect("# ---------------- materials", "# ================= common"), TTS_SRC, "exec"), globals())
TURN = 2.5; P = TURN / NT; LOOP, BV = 7.5, 1.0; OMEGA = 360.0 / TURN; BZ = 0.12; NF = int(round(LOOP * GFPS))
SOCKS = (0, 2, 4); WEIGHT = (); JAW_HOLD, JAW_OPEN = 0.07, 0.10; HEADW = 2 * JAW_OPEN + 0.04
exec(compile(sect("SLATS = []", "# grey-box Master"), TTS_SRC, "exec"), globals())
exec(compile(sect("# grey-box Master", "NPOOL = "), TTS_SRC, "exec"), globals())
exec(compile(sect("# ================= the Turntable", "# ================= the layouts"), TTS_SRC, "exec"), globals())

# ---------------- ground ----------------
box("Ground", (-40, -40, -0.05), (40, 40, 0), GROUND)
for i in range(30):
    x, y = rnd.uniform(-25, 25), rnd.uniform(-25, 20); s = rnd.uniform(0.1, 0.4)
    if -9 < x < 11 and -7 < y < 7: continue
    if -24 < x < 24 and -20 < y < -8: continue
    bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=1, location=(x, y, 0)); o = bpy.context.object
    o.scale = (s * rnd.uniform(1.5, 3.0), s * rnd.uniform(1.0, 2.0), s * 0.45); o.data.materials.append(mat(rnd.choice(("#DCE2E8", "#C9D0D7", "#6E6A66")), metal=0, rough=0.9))
def grid(x0, x1, y0, y1):
    for k in range(int(math.floor(x0)), int(math.ceil(x1))): box("Grid_X", (k + 0.5 - 0.008, y0, 0), (k + 0.5 + 0.008, y1, 0.004), "#8C7A68", metal=0, rough=1)
    for k in range(int(math.floor(y0)), int(math.ceil(y1))): box("Grid_Y", (x0, k + 0.5 - 0.008, 0), (x1, k + 0.5 + 0.008, 0.004), "#8C7A68", metal=0, rough=1)
grid(-7.5, 9.5, -5.5, 5.5)

# ---------------- pieces ----------------
CLEAR, SLAT_TOP, TOPC = 2.2, 2.42, 2.66          # deck: underside (clear height, knob belt_bridge_deck_m), slat top, truss top chord
DSLATS = []                                       # (slat, a, b) on the decks
def deck(name, x0, x1, y, moving=True):
    """one tiling span module per tile: two Warren side trusses (open, so the fade reads), deck plate, slats; nothing below CLEAR"""
    pts = []
    for s in (-1, 1):
        yy = y + s * 0.45
        box(name + "_ChordLo", (x0, yy - 0.04, CLEAR), (x1, yy + 0.04, CLEAR + 0.08), STEEL_D)
        box(name + "_ChordHi", (x0, yy - 0.04, TOPC - 0.06), (x1, yy + 0.04, TOPC), STEEL_D)
        n = int(round(x1 - x0))
        for k in range(n + 1):
            x = x0 + k * (x1 - x0) / n
            box(name + "_Post", (x - 0.03, yy - 0.035, CLEAR + 0.08), (x + 0.03, yy + 0.035, TOPC - 0.06), STEEL)
            box(name + "_Joint", (x - 0.09, yy + s * 0.04, CLEAR + 0.02), (x + 0.09, yy + s * 0.055, TOPC - 0.02), STEEL_L)   # module joint plate (one per tile)
            pts += [(x + dx, yy + s * 0.06, z) for dx in (-0.05, 0.05) for z in (CLEAR + 0.1, TOPC - 0.08)]
            if k < n:
                xm = x + (x1 - x0) / n / 2
                strut(name + "_Diag", (x, yy, CLEAR + 0.08), (xm, yy, TOPC - 0.06), 0.045, STEEL)
                strut(name + "_Diag", (xm, yy, TOPC - 0.06), (x + (x1 - x0) / n, yy, CLEAR + 0.08), 0.045, STEEL)
        for k in range(int(round(x1 - x0)) * 2 + 1):
            x = x0 + k * 0.5; box(name + "_Cross", (x - 0.03, y - 0.45, CLEAR), (x + 0.03, y + 0.45, CLEAR + 0.06), STEEL_D)
    studs(name + "_Rivets", pts, 0.035)
    box(name + "_Plate", (x0, y - 0.41, SLAT_TOP - 0.1), (x1, y + 0.41, SLAT_TOP - 0.05), STEEL_D)
    if moving:
        L = (x1 - x0) - 0.25; n = int(round(L / 0.25))
        for i in range(n): DSLATS.append((box(name + "_Slat", (-0.1, y - 0.37, SLAT_TOP - 0.03), (0.1, y + 0.37, SLAT_TOP), STEEL_L), x0 + 0.125, x1 - 0.125))
    else:
        for x in run(x0 + 0.15, x1 - 0.15, 0.25): box(name + "_Slat", (x - 0.1, y - 0.37, SLAT_TOP - 0.03), (x + 0.1, y + 0.37, SLAT_TOP), STEEL_L)
def stadium(cx, zb, zt, r, u):
    """bucket chain path in the x-z plane: up leg at cx - r, over the head wheel (-x to +x), down leg at cx + r, round the boot wheel"""
    L1 = zt - zb; C = math.pi * r; u %= (2 * L1 + 2 * C)
    if u < L1: return (cx - r, zb + u), 0
    u -= L1
    if u < C: a = math.pi - u / r; return (cx + r * math.cos(a), zt + r * math.sin(a)), 1
    u -= C
    if u < L1: return (cx + r, zt - u), 2
    u -= L1; a = -u / r; return (cx + r * math.cos(a), zb + r * math.sin(a)), 3
LIFTS = []
NB_ = 16; ZB, ZT, RW = 0.3, 2.62, 0.09; CH_L = 2 * (ZT - ZB) + 2 * math.pi * RW; CH_SP = CH_L / NB_; VCH = 15 * CH_SP / LOOP   # seamless over the 7.5 s loop
def lift(name, lx, y, kind, hopper=False, chute=False):
    """1x1 bucket lift tile: lattice tower, boot, head housing at deck height (fade-ready), an open bucket chain; up: carries on the -x leg, down: on the +x leg"""
    sgn = 1 if kind == "up" else -1; cx = lx + sgn * 0.26
    armor(name + "_Base", (lx - 0.45, y - 0.45, 0), (lx + 0.45, y + 0.45, 0.08), STEEL_D, edges=False, patch=False, pitch=0.15)
    armor(name + "_Boot", (cx - 0.2, y - 0.3, 0.08), (cx + 0.2, y + 0.3, 0.42), STEEL, pitch=0.12, s=0.035, patch=False)
    lattice(name + "_Tower", lx - 0.4, y - 0.4, lx + 0.4, y + 0.4, 0.08, CLEAR, t=0.05, bay=0.53)
    armor(name + "_Head", (lx - 0.42, y - 0.42, CLEAR), (lx + 0.42, y + 0.42, TOPC + 0.22), STEEL, pitch=0.13, s=0.035, patch=False)
    box(name + "_HeadHood", (lx - 0.45, y - 0.45, TOPC + 0.22), (lx + 0.45, y + 0.45, TOPC + 0.28), STEEL_D)
    cyl(name + "_HeadAxle", (cx, y, ZT), 0.05, 0.98, STEEL_L, axis="Y", n=10)
    box(name + "_Lip", (lx + sgn * 0.42 - 0.03, y - 0.38, SLAT_TOP - 0.02), (lx + sgn * 0.42 + 0.03, y + 0.38, SLAT_TOP + 0.03), STRIPE)   # pinch point where the deck meets the head
    for s in (-1, 1): box(name + "_Guide", (cx - 0.13, y + s * 0.2 - 0.015, 0.42), (cx + 0.13, y + s * 0.2 + 0.015, CLEAR), STEEL_D)     # chain guides
    if hopper:   # ground-side intake on the -x half: the Turntable drops into it (tile centre)
        hp = empty(name + "_Hopper"); tub(name + "_Hopper", 0.2, 0.28, 0.5, 0.88, hp); hp.location = (lx - 0.1, y, 0)
        box(name + "_HopperFoot", (lx - 0.3, y - 0.28, 0.08), (lx + 0.1, y + 0.28, 0.46), STEEL_D)
    if chute:    # ground-side outlet onto the out belt
        box(name + "_Chute", (lx + 0.2, y - 0.3, 0.16), (lx + 0.5, y + 0.3, 0.24), STEEL_D); box(name + "_ChuteLip", (lx + 0.47, y - 0.3, 0.16), (lx + 0.5, y + 0.3, 0.3), STEEL_L)
    bk = []
    for i in range(NB_):
        e = empty(name + "_Bucket%d" % i)
        box(name + "_BucketPan", (-0.07, -0.16, -0.05), (0.07, 0.16, -0.035), STEEL_D, e)
        for s in (-1, 1): box(name + "_BucketWall", (s * 0.07 - 0.008, -0.16, -0.05), (s * 0.07 + 0.008, 0.16, 0.03), STEEL_D, e)
        ld = lumps(name + "_BucketOre%d" % i, [(0, -0.07, 0.0, 0.05), (0, 0.06, 0.0, 0.05), (0.02, 0, 0.03, 0.045)], ORE, e)
        bk.append((e, ld))
    L = dict(name=name, lx=lx, y=y, kind=kind, cx=cx, bk=bk); LIFTS.append(L); return L
def pose_lift(L, t):
    for i, (e, ld) in enumerate(L["bk"]):
        (x, z), seg = stadium(L["cx"] if L["kind"] == "up" else 2 * L["lx"] - L["cx"], ZB, ZT, RW, i * CH_SP + VCH * t)
        if L["kind"] == "down": x = 2 * L["lx"] - x          # mirrored: over the head +x to -x ... carries on the leg nearest the deck
        e.location = (x, L["y"], z)
        loaded = seg == 0 if L["kind"] == "up" else seg == 2
        ld.hide_render = not loaded
def ramp(name, x0, x1, y, z0, z1, legs=True):
    """a straight inclined slat belt (channel, rails, static slats) from (x0, z0) to (x1, z1) at slat top, on lattice-braced legs"""
    dx, dz = x1 - x0, z1 - z0; Lr = math.hypot(dx, dz); ang = math.atan2(dz, dx)
    e = empty(name)
    for s in (-1, 1):
        box(name + "_Channel", (0, s * 0.4 - 0.05 * (s > 0), -0.12), (Lr, s * 0.4 + 0.05 * (s < 0), -0.01), STEEL_D, e)
        box(name + "_Rail", (0, s * 0.42 - 0.02, 0), (Lr, s * 0.42 + 0.02, 0.09), STEEL, e)
    for x in run(0.15, Lr - 0.15, 0.25): box(name + "_Slat", (x - 0.1, -0.37, -0.025), (x + 0.1, 0.37, 0), STEEL_L, e)
    e.location = (x0, y, z0); e.rotation_euler = (0, -ang, 0)
    if legs:
        for k in range(1, int(abs(dx)) + 1):
            x = x0 + math.copysign(k - 0.5, dx); z = z0 + dz * (x - x0) / dx
            for s in (-1, 1): strut(name + "_Leg", (x, y + s * 0.36, 0), (x, y + s * 0.36, z - 0.12), 0.06, STEEL_D)
            strut(name + "_LegBrace", (x, y - 0.36, 0.05), (x, y + 0.36, max(0.1, z - 0.15)), 0.035, STEEL)
    return e
def raised(name, x0, x1, y, zt):
    """a raised straight run on legs (static slats), slat top zt"""
    for s in (-1, 1):
        box(name + "_Channel", (x0, y + s * 0.4 - 0.05 * (s > 0), zt - 0.12), (x1, y + s * 0.4 + 0.05 * (s < 0), zt - 0.01), STEEL_D)
        box(name + "_Rail", (x0, y + s * 0.42 - 0.02, zt), (x1, y + s * 0.42 + 0.02, zt + 0.09), STEEL)
        for x in run(x0 + 0.2, x1 - 0.2, 0.8): strut(name + "_Leg", (x, y + s * 0.36, 0), (x, y + s * 0.36, zt - 0.12), 0.06, STEEL_D)
    for x in run(x0 + 0.15, x1 - 0.15, 0.25): box(name + "_Slat", (x - 0.1, y - 0.37, zt - 0.025), (x + 0.1, y + 0.37, zt), STEEL_L)
def ore_at(name, x, y, z): return lumps(name, [(x, y, z + 0.07, 0.09), (x + 0.08, y + 0.05, z + 0.05, 0.07), (x - 0.07, y + 0.05, z + 0.05, 0.07), (x, y - 0.08, z + 0.05, 0.07)], ORE)

# ================= MAIN: Systems' lift-and-span bridge =================
LX, RX = -1, 4                                              # lift tiles; span over tiles 0..3 (4 tiles, knob belt_bridge_span_max 5)
belt("BeltIn", -6.6, -2.5, 0.0)
fb = empty("FeedBin"); tub("FeedBin", 0.45, 0.45, 0.55, 1.0, fb); mound("FeedBin_Ore", 0.45, 0.45, 1.02, fb, k=1.6)
lattice("FeedBin_Frame", -0.38, -0.38, 0.38, 0.38, 0, 0.5, t=0.045, bay=0.5, parent=fb); fb.location = (-6.9, 0, 0)
TTF = Turntable("TTF", -2, 0, 180.0, 0.0, BZ, 0.85)        # grabs off the in belt (back, -3,0), drops into the up lift's hopper (-1,0): 180 deg
LU = lift("LiftUp", LX, 0, "up", hopper=True)
deck("Deck", LX + 0.5, RX - 0.5, 0)
LD = lift("LiftDown", RX, 0, "down", chute=True)
belt("BeltOut", RX + 0.5, 8.6, 0.0)
cb = empty("CatchBin"); tub("CatchBin", 0.45, 0.5, 0.05, 0.5, cb); mound("CatchBin_Ore", 0.45, 0.5, 0.52, cb); cb.location = (9.05, 0, 0)
# under the span: tiles stay buildable
CX = empty("BeltCross"); belt("BeltCross", -4.375, 4.375, 0.0, par=CX); CX.location = (0, 0, 0); CX.rotation_euler = (0, 0, math.pi / 2)
armor("Wall", (1.75, -2.5, 0), (2.25, 2.5, 1.5), STEEL_D, pitch=0.2)                                     # wall (height assumed 1.5 m)
box("Wall_Cap", (1.72, -2.52, 1.5), (2.28, 2.52, 1.56), STEEL)
TTU = Turntable("TTU", 3, 0, -90.0, 90.0, BZ, BZ)          # a Turntable under the deck (turning; here only to show the clearance)
TTS = [TTF, TTU]
# ore pool
ORES = []
for i in range(60):
    e = empty("OreItem%d" % i); lumps("OreItem%d_L" % i, [(0, 0, 0.07, 0.09), (0.08, 0.05, 0.05, 0.07), (-0.07, 0.05, 0.05, 0.07), (0.0, -0.08, 0.05, 0.07)], ORE, e); ORES.append(e)
HOP = Vector((LX - 0.1, 0, 0.62)); TRANSIT = (ZT - ZB) / VCH + 0.2
def items(t):
    out = []
    for tk in TTF.grabs(t - 30.0, t + 9.0):
        dt = t - tk
        if dt < 0:
            x = TTF.S["g"].x - BV * (-dt)
            if x > -6.3: out.append(Vector((x, 0.0, BZ)))
            continue
        p = TTF.carry(dt)
        if p is not None: out.append(p); continue
        f = TTF.fall(dt - TTF.dur(), HOP)
        if f is not None: out.append(f); continue
        t_on = tk + TTF.dur() + TRANSIT; x = LX + 0.5 + BV * (t - t_on)
        if t >= t_on and x < RX - 0.45: out.append(Vector((x, 0.0, SLAT_TOP))); continue
        t_off = t_on + (RX - LX - 0.95) / BV + TRANSIT; x = RX + 0.55 + BV * (t - t_off)
        if t >= t_off and x < 8.6: out.append(Vector((x, 0.0, BZ)))
    for i in range(7):                                       # the crossing belt (seamless: 7.5 m shift = 6 spacings)
        y = -4.25 + ((i * 1.25 + BV * t) % 8.75)
        out.append(Vector((0.0, y, BZ)))
    return out
def master(t):
    u = (t % LOOP) / LOOP; tri = 2 * u if u < 0.5 else 2 - 2 * u; y = -3.2 + 6.4 * tri
    MST.location = (1.0, y, 0.02 * abs(math.sin(2 * math.pi * 4 * u)))
    MST.rotation_euler = (0, 0, math.radians(90 if u < 0.5 else -90))
def frame(t):
    slats(t)
    for i, (o, a, b) in enumerate(DSLATS): o.location.x = a + ((i * 0.25 + BV * t) % (b - a))
    for T in TTS: T.pose(t)
    for L in LIFTS: pose_lift(L, t)
    vis = items(t)
    for i, o in enumerate(ORES):
        hide = i >= len(vis); o.location = (0, 0, -5) if hide else vis[i]
        for c in o.children: c.hide_render = hide
    master(t)

# ================= OPTIONS strip (stills, away from the main scene) =================
VY = -14; OPT = {}
def opt_master(name, x, y, rz=0):
    m = empty(name); cyl(name + "_Body", (0, 0, 0.66), 0.34, 1.32, "#7A7A78", parent=m, n=10, r2=0.17, metal=0, rough=0.9)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=0.24, location=(0, 0, 1.38)); o = bpy.context.object; o.scale = (0.9, 1.25, 0.6); o.data.materials.append(mat("#7A7A78", metal=0, rough=0.9)); link(o, m)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=10, ring_count=6, radius=0.17, location=(0, 0, 1.62)); o = bpy.context.object; o.data.materials.append(mat("#7A7A78", metal=0, rough=0.9)); link(o, m)
    m.location = (x, y, 0); m.rotation_euler = (0, 0, rz); return m
grid(-24.5, 24.5, VY - 3.5, VY + 3.5)
# A: ground 0.12 (today)
X = -16; belt("OptA_Belt", X - 3.4, X + 3.4, VY)
for k, dx in enumerate((-2.2, -0.9, 1.1, 2.4)): ore_at("OptA_Ore%d" % k, X + dx, VY, BZ)
TA = Turntable("OptA_TT", X, VY + 1, -90.0, 90.0, BZ, 0.85); bn = empty("OptA_Bin"); tub("OptA_Bin", 0.4, 0.4, 0.05, 0.85, bn); mound("OptA_BinOre", 0.4, 0.4, 0.87, bn); bn.location = (X, VY + 2, 0)
opt_master("OptA_Master", X + 2.0, VY - 0.05, math.radians(90))
OPT["a"] = dict(x=X, tt=TA)
# B: raised 0.62 on 2-tile ramps (belt pieces v02)
X = -5; ramp("OptB_RampUp", X - 3.5, X - 1.5, VY, BZ, 0.62); raised("OptB_Run", X - 1.5, X + 1.5, VY, 0.62); ramp("OptB_RampDn", X + 1.5, X + 3.5, VY, 0.62, BZ)
for k, dx in enumerate((-1.1, 0.9)): ore_at("OptB_Ore%d" % k, X + dx, VY, 0.62)
TB_ = Turntable("OptB_TT", X, VY + 1, -90.0, 90.0, 0.62, 0.85); bn = empty("OptB_Bin"); tub("OptB_Bin", 0.4, 0.4, 0.05, 0.85, bn); mound("OptB_BinOre", 0.4, 0.4, 0.87, bn); bn.location = (X, VY + 2, 0)
opt_master("OptB_Master", X - 0.3, VY - 1.0, math.radians(90))
OPT["b"] = dict(x=X, tt=TB_)
# C: deck 2.2 on 3-tile ramps (37 deg): NOT proposed (shown red)
X = 6; ramp("OptC_RampUp", X - 4.5, X - 1.5, VY, BZ, SLAT_TOP); deck("OptC_Deck", X - 1.5, X + 1.5, VY, moving=False); ramp("OptC_RampDn", X + 1.5, X + 4.5, VY, SLAT_TOP, BZ)
opt_master("OptC_Master", X, VY - 0.05, math.radians(90))
OPT["c"] = dict(x=X)
# D: deck 2.2 on lifts (Systems' proposal)
X = 18; belt("OptD_BeltIn", X - 6.4, X - 3.5, VY)
for k, dx in enumerate((-5.6, -4.4)): ore_at("OptD_Ore%d" % k, X + dx, VY, BZ)
TD = Turntable("OptD_TT", X - 3, VY, 180.0, 0.0, BZ, 0.85)
lift("OptD_LiftUp", X - 2, VY, "up", hopper=True); deck("OptD_Deck", X - 1.5, X + 1.5, VY, moving=False); lift("OptD_LiftDn", X + 2, VY, "down", chute=True); belt("OptD_BeltOut", X + 2.5, X + 5.4, VY)
for k, dx in enumerate((-1.0, 0.2)): ore_at("OptD_DeckOre%d" % k, X + dx, VY, SLAT_TOP)
opt_master("OptD_Master", X, VY - 0.05, math.radians(90))
OPT["d"] = dict(x=X, tt=TD)
TTS += [TA, TB_, TD]
# option C in translucent red ("not proposed")
RED = bpy.data.materials.new("M_NotProposed"); RED.use_nodes = True; b = RED.node_tree.nodes["Principled BSDF"]
b.inputs["Base Color"].default_value = (0.75, 0.08, 0.05, 1); b.inputs["Alpha"].default_value = 0.55; b.inputs["Roughness"].default_value = 0.6
for o in bpy.data.objects:
    if o.name.startswith("OptC_") and o.type == "MESH" and "Master" not in o.name:
        for i in range(len(o.data.materials)): o.data.materials[i] = RED

# ---------------- fade-ready materials: the deck + lift heads (main scene) get their own copies ----------------
FADE = {}; WALL = []
def fcopy(m):
    if m.name not in FADE:
        c = m.copy(); c.name = "MF_" + m.name; FADE[m.name] = c
    return FADE[m.name]
for o in bpy.data.objects:
    if o.type == "MESH" and o.name.startswith(("Deck_", "LiftUp_", "LiftDown_")) and "Ore" not in o.name:
        for i in range(len(o.data.materials)): o.data.materials[i] = fcopy(o.data.materials[i])
        o["layer"] = "Wall"; WALL.append(o.name)
        if "Wall_layer" not in bpy.data.collections: sc.collection.children.link(bpy.data.collections.new("Wall_layer"))
        bpy.data.collections["Wall_layer"].objects.link(o)
def wallfade(m):
    """WallFade (PS2 screen-door dither): a 2 px checker in screen space cuts holes; factor 'WF' = 1 solid, 0 = dithered"""
    nt = m.node_tree; N = nt.nodes; L = nt.links
    if N.get("WF_mix"): return N.get("WF_fac")
    out = N.get("Material Output"); lk = out.inputs["Surface"].links[0]; srcsock = lk.from_socket; nt.links.remove(lk)
    tc = N.new("ShaderNodeTexCoord"); sx = N.new("ShaderNodeSeparateXYZ"); L.new(tc.outputs["Window"], sx.inputs[0])
    def mth(op, a, v=None, bb=None):
        n = N.new("ShaderNodeMath"); n.operation = op; L.new(a, n.inputs[0])
        if bb is not None: L.new(bb, n.inputs[1])
        elif v is not None: n.inputs[1].default_value = v
        return n.outputs[0]
    cx = mth("FLOOR", mth("MULTIPLY", sx.outputs["X"], W / 2.0)); cy = mth("FLOOR", mth("MULTIPLY", sx.outputs["Y"], H / 2.0))
    chk = mth("MODULO", mth("ADD", cx, bb=cy), 2.0)                       # 0 / 1 checker, 2 px cells
    fac = N.new("ShaderNodeValue"); fac.name = "WF_fac"; fac.outputs[0].default_value = 1.0
    keep = mth("MAXIMUM", chk, bb=fac.outputs[0])
    tr = N.new("ShaderNodeBsdfTransparent"); mx = N.new("ShaderNodeMixShader"); mx.name = "WF_mix"
    L.new(keep, mx.inputs[0]); L.new(tr.outputs[0], mx.inputs[1]); L.new(srcsock, mx.inputs[2]); L.new(mx.outputs[0], out.inputs["Surface"])
    try: m.surface_render_method = "DITHERED"
    except AttributeError: m.blend_method = "HASHED"
    return fac
def set_fade(a):
    for m in FADE.values():
        b = m.node_tree.nodes.get("Principled BSDF")
        if b: b.inputs["Alpha"].default_value = 1.0
        wallfade(m).outputs[0].default_value = 1.0 if a >= 1.0 else 0.0

# ================= light, cameras =================
exec(compile(sect("# ================= light, cameras", "GZ = 1.6"), TTS_SRC, "exec"), globals())
C_third = pcam("C_third", (-4.2, -6.4, 2.7), (1.4, 0.6, 1.3), 22)
C_feed = pcam("C_feed", (-4.6, -3.3, 2.6), (-1.5, 0.2, 1.1), 24)
C_build = ocam("C_build", (1.0, 1.0, 0.8), [Vector((x, y, z)) for x in (-5.0, 6.0) for y in (-1.5, 4.0) for z in (0, 2.9)], yaw=0, pitch=35)
OCAM = {k: pcam("C_opt_" + k, (OPT[k]["x"] + 2.6, VY - 5.6, 3.1), (OPT[k]["x"] + 0.1, VY + 0.4, 1.0), 26) for k in "abcd"}

# ================= checks =================
def zmin_under_span():
    dg = bpy.context.evaluated_depsgraph_get(); zm = 9
    for o in bpy.data.objects:
        if o.type == "MESH" and o.name.startswith("Deck_"):
            for v in o.evaluated_get(dg).data.vertices:
                p = o.matrix_world @ v.co
                if LX + 0.5 < p.x < RX - 0.5: zm = min(zm, p.z)
    return zm
def lift_foot(nm):
    dg = bpy.context.evaluated_depsgraph_get(); xs, ys = [], []
    for o in bpy.data.objects:
        if o.type == "MESH" and o.name.startswith(nm) and "Bucket" not in o.name:
            for v in o.evaluated_get(dg).data.vertices: p = o.matrix_world @ v.co; xs.append(p.x); ys.append(p.y)
    return [round(min(xs), 3), round(max(xs), 3), round(min(ys), 3), round(max(ys), 3)]
def peak(prefix):
    dg = bpy.context.evaluated_depsgraph_get(); zm = 0
    for o in bpy.data.objects:
        if o.type == "MESH" and o.name.startswith(prefix) and o.location.z > -1:
            zm = max(zm, max((o.matrix_world @ v.co).z for v in o.evaluated_get(dg).data.vertices))
    return zm
frame(0.0); bpy.context.view_layer.update()
pk = 0
for i in range(0, NF, 3 if not QUICK else 15):
    frame(i / GFPS); bpy.context.view_layer.update(); pk = max(pk, peak("TTU_"))
dz = zmin_under_span()
meta = dict(deck_underside_m=round(dz, 3), deck_clear_PASS=dz >= CLEAR - 1e-3, slat_top_m=SLAT_TOP, truss_top_m=TOPC, lift_top_m=round(TOPC + 0.28, 3),
            span_tiles=RX - LX - 1, span_max_knob=5, master_m=1.8, master_headroom_m=round(dz - 1.8, 3),
            turntable_under_deck_peak_m=round(pk, 3), turntable_headroom_m=round(dz - pk, 3),
            lift_up_footprint=lift_foot("LiftUp_"), lift_down_footprint=lift_foot("LiftDown_"),
            lift_chain_mps=round(VCH, 3), lift_transit_s=round(TRANSIT, 2), turntable_reach=dict(ground=BZ, raised=0.62, deck="no: tongs work at 0.12-0.93 m; grab or drop at a lift's ground side"),
            ramp_b_deg=round(math.degrees(math.atan2(0.5, 2)), 1), ramp_c_deg=round(math.degrees(math.atan2(SLAT_TOP - BZ, 3)), 1), gfps=GFPS, loop_s=LOOP)
print("META", json.dumps(meta), flush=True)

# ================= render =================
def still(cam, path, t, rx=1280, ry=720):
    sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y = rx, ry; frame(t); bpy.context.view_layer.update()
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)
def loop(cam, d, rx=960, ry=540):
    sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y = rx, ry
    for i in ([3, 30] if QUICK else range(NF)):
        frame(i / GFPS); sc.render.filepath = os.path.join(d, "f%03d.png" % i); bpy.ops.render.render(write_still=True)
set_fade(1.0)
TB_DROP = TTF.ph + (TTF.turn + 2 - 8) / OMEGA                 # the feeding Turntable holding its ore over the lift hopper
if not FADEONLY: still(C_third, OUT("third_%s.png"), 1.2); still(C_feed, OUT("feed_%s.png"), TB_DROP)
for k in ("" if FADEONLY else "abcd"):
    T = OPT[k].get("tt")
    t = (T.ph + 0.01) if (T is not None and k in "ab") else ((T.ph + (T.turn + 2 - 8) / OMEGA) if T is not None else 0.5)
    still(OCAM[k], os.path.join(HERE, "opt_%s_%s.png" % (k, SUF)), t)
# build view: solid vs faded, the Master behind the deck
def build_view(path, a):
    set_fade(a); sc.camera = C_build; sc.render.resolution_x, sc.render.resolution_y = W, H; frame(1.2)
    MST.location = (1.0, 1.6, 0); MST.rotation_euler = (0, 0, math.radians(90)); bpy.context.view_layer.update()
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)
build_view(OUT("build_solid_%s.png"), 1.0); build_view(OUT("build_fade_%s.png"), 0.0)
set_fade(1.0)
if not FADEONLY: loop(C_third, OUT("frames_third_%s")); loop(C_feed, OUT("frames_feed_%s"))
meta["wall_layer"] = sorted(WALL); meta["wall_layer_count"] = len(WALL); meta["fade"] = "WallFade dither, 2 px screen-door checker; ore solid"
json.dump(meta, open(OUT("meta_%s.json"), "w"), indent=1)
if not QUICK: bpy.ops.wm.save_as_mainfile(filepath=OUT("PH_Belt_levels_%s.blend"), copy=True)
print("DONE", round(time.time() - T0, 1), "s", flush=True)
