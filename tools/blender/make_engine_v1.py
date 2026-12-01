# #31 Grand Engine design v1 (grey box): P1 stepped pyramid at 1.5x, ruin -> rebuilt stages, a flywheel bay and
# a Casting Wheel per side. Brief: reports/Mechanist - Grand Engine design v1.md section 5. Art, 2026-12-01.
# Opens a COPY of PH_RelicOpt2_PyramidP1_s0_v01.blend (never saved over); saves PH_GrandEngine_v1_s0_v01.blend.
# Grow rule: the temple (steps, towers, cap, flywheels, arms) scales with S; human parts (hopper, lever box, tray,
# Driver) and the 7 m Casting Wheel do not; they are rebuilt at their real size for each S.
# Run: blender -b --factory-startup ArtSource/Relic/Options/Pyramid/PH_RelicOpt2_PyramidP1_s0_v01.blend --python tools/blender/make_engine_v1.py
import bpy, math, os, sys, random
from mathutils import Vector, Matrix
sys.path.insert(0, os.path.dirname(__file__))
import make_relic_options as R
import make_throne_surround as TS

ROOT = R.ROOT
OUT = os.path.join(ROOT, "ArtSource", "Relic", "EngineV1")
RD = os.path.join(OUT, "renders")
os.makedirs(RD, exist_ok=True)
VER = "v01"
ROT, SUF = TS.ROT, TS.SUF                               # k: 0 south, 1 east, 2 north, 3 west
DECK, CH = 1.4, 2.0
TIERS = [(14.5, 4.0), (11.8, 6.6), (9.0, 9.2), (6.2, 11.8)]
BAYX, BAY_Y0, BAY_Y1 = 4.2, -15.2, -11.6                # 1x: flywheel 7 m wide (+-3.5) + 1 m real each side; back 1 m behind it
R.PAL.update(frost="#DCE4EC", script_lit="#F0C070", script_dark="#3A3A40", rubble="#7A7064", driver="#E8C860",
             mould="#4A4E56", ramp="#8A8478", glowbar="#FF9A3A", ore_cu="#D9733A", tank="#8A7A5A", crack="#2A2A2E")
STATE = {}
def reg(key, o):
    STATE.setdefault(key, []).append(o); return o
def rp(parts, k): return TS.rot_parts(parts, ROT[k])

def wedge(h, z0, z1):
    V = [(-h, -h, z0), (h, -h, z0), (0, 0, z0), (-h, -h, z1), (h, -h, z1), (0, 0, z1)]
    return (V, [(0, 2, 1), (3, 4, 5), (0, 1, 4, 3), (1, 2, 5, 4), (2, 0, 3, 5)])

def obox(c, hx, hy, hz, rx=0.0, ry=0.0, rz=0.0):
    M = Matrix.Translation(c) @ Matrix.Rotation(rz, 4, "Z") @ Matrix.Rotation(ry, 4, "Y") @ Matrix.Rotation(rx, 4, "X")
    v, f = R.p_box((-hx, -hy, -hz), (hx, hy, hz))
    return ([tuple(M @ Vector(p)) for p in v], f)

def frustum(h0, z0, h1, z1):
    V = [(-h0, -h0, z0), (h0, -h0, z0), (h0, h0, z0), (-h0, h0, z0), (-h1, -h1, z1), (h1, -h1, z1), (h1, h1, z1), (-h1, h1, z1)]
    return (V, [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)])

def south_cuts():
    """channel for the arm, the flywheel bay (open to the sky), an alcove for the drop gearbox"""
    return [R.p_box((-CH, -20, -1), (CH, 0.01, 30)), R.p_box((-BAYX, -20, -1), (BAYX, BAY_Y1, 30)),
            R.p_box((-6.7, -20, -1), (-BAYX + 0.01, -12.0, 5.0))]

# ---------------- temple (built at 1x, scaled by the Temple empty) ----------------
def clear_old():
    kill = ("Tier", "Hopper", "Chute", "Corner", "Tower", "Stack_", "FlameMesh", "Flame_", "PH_PlayerScale", "PH_BeltScale",
            "PitGlow", "_cut", "LeverBox", "LeverGear", "LeverThrottle", "Lamp", "ShiftLinkage", "BarringBar")
    for o in list(bpy.data.objects):
        if o.name.startswith(kill): bpy.data.objects.remove(o)

def build_temple(coll):
    # deck: flywheel bays cut through it
    deck = bpy.data.objects["Deck"]
    R.bake_bool(deck, [R.cutter(rp([R.p_box((-BAYX, -20, -1), (BAYX, BAY_Y1, 5))], k), "liner") for k in range(4)])
    for k in range(4):
        for i, (h, z1) in enumerate(TIERS):
            z0 = DECK if i == 0 else TIERS[i - 1][1]
            cl = R.obj("Step%d%s" % (i + 1, SUF[k]), rp([wedge(h, z0, z1)], k), "stone", coll=coll)
            R.bake_bool(cl, [R.cutter(rp([c], k), "liner") for c in south_cuts()])
            reg("clean%d" % k, cl)
            # step-edge script strips: faint glow when restored, dark in the ruin
            hn = TIERS[i + 1][0] if i < 3 else 0
            for key, st in (("script_lit", "lit"), ("script_dark", "sdark"))[:1 if i == 3 else 2]:   # the top step is gone in the ruin
                parts = [R.p_box((x0, -h - 0.05, z1 - 0.45), (x1, -h + 0.02, z1 - 0.3)) for x0, x1 in ((-h + 0.6, -BAYX - 0.3), (BAYX + 0.3, h - 0.6))
                         if (i > 1 or True) and x1 > x0]
                if i >= 2: parts = [R.p_box((x0, -h - 0.05, z1 - 0.45), (x1, -h + 0.02, z1 - 0.3)) for x0, x1 in ((-h + 0.6, -CH - 0.3), (CH + 0.3, h - 0.6))]
                reg("%s%d" % (st, k), R.obj("Script%d%s_%s" % (i + 1, SUF[k], st), rp(parts, k), key, coll=coll))
            # ruin: the same step, bitten by fallen chunks (upper steps worse); the top step is gone
            if i < 3:
                rnd = random.Random(31 + 7 * k + i)
                bites = []
                for b in range(1 + i * 2):
                    x = rnd.uniform(-h + 1, h - 1); y = -h + rnd.uniform(0, 1.6)
                    s = rnd.uniform(0.9, 1.6) + 0.4 * i
                    bites.append(obox((x, y, z1 + 0.2), s, s * 0.8, s * 0.7, rnd.uniform(-0.5, 0.5), rnd.uniform(-0.5, 0.5), rnd.uniform(0, 1)))
                ru = R.obj("Ruin%d%s" % (i + 1, SUF[k]), rp([wedge(h, z0, z1 - (0.6 if i == 2 else 0))], k), "stone", coll=coll)
                R.bake_bool(ru, [R.cutter(rp([c], k), "liner") for c in south_cuts() + bites])
                reg("ruin%d" % k, ru)
                if i < 2:                                   # frost on the treads
                    fr = R.obj("Frost%d%s" % (i + 1, SUF[k]), rp([wedge(h - 0.05, z1, z1 + 0.1)], k), "frost", coll=coll)
                    R.bake_bool(fr, [R.cutter(rp([c], k), "liner") for c in south_cuts() + bites])
                    reg("frost%d" % k, fr)
        # rubble on the treads and at the foot
        rnd = random.Random(100 + k); rub = []
        for n in range(26):
            i = rnd.choice((0, 0, 1, 1, 2, -1))
            if i >= 0: h, z = TIERS[i][0], TIERS[i][1]; hn = TIERS[i + 1][0]; y = rnd.uniform(-h + 0.2, -hn - 0.2)
            else: h, z, y = 14.5, 0.0, rnd.uniform(-17.5, -14.8)
            x = rnd.uniform(-abs(y) + 0.5, abs(y) - 0.5)
            if abs(x) < BAYX + 0.4 and y < BAY_Y1 + 0.5: continue
            s = rnd.uniform(0.25, 0.7)
            rub.append(obox((x, y, z + s * 0.6), s, s * rnd.uniform(0.6, 1), s * 0.6, rnd.uniform(-0.6, 0.6), rnd.uniform(-0.6, 0.6), rnd.uniform(0, 3)))
        reg("rubble%d" % k, R.obj("Rubble" + SUF[k], rp(rub, k), "rubble", coll=coll))
        # corner tower = this side's great exhaust (k=0: the SE tower belongs to the south arm)
        c, w, top = 12.9, 1.3, 10.0
        tw = [R.p_box((c - w, -c - w, DECK), (c + w, -c + w, top - 1.4)), R.p_box((c - w - 0.3, -c - w - 0.3, top - 1.4), (c + w + 0.3, -c + w + 0.3, top - 1.1))]
        reg("tall%d" % k, R.obj("CornerTower" + SUF[k], rp(tw, k), "stone", coll=coll))
        reg("tall%d" % k, R.obj("Exhaust" + SUF[k], rp([R.p_cyl((c, -c, top - 1.1), (c, -c, top + 2.2), 0.75, n=10)], k), "blued", coll=coll))
        reg("lit%d" % k, R.obj("TowerCapLit" + SUF[k], rp([R.p_box((c - w + 0.2, -c - w + 0.2, top - 1.1), (c + w - 0.2, -c + w - 0.2, top - 0.3)),
                                                            R.p_cyl((c, -c, top + 2.2), (c, -c, top + 4.2), 0.7, n=8, r2=0.1)], k), "ember", coll=coll))
        st = R.obj("TowerStub" + SUF[k], rp([R.p_box((c - w, -c - w, DECK), (c + w, -c + w, 5.2))], k), "stone", coll=coll)
        R.bake_bool(st, [R.cutter(rp([obox((c + 0.6, -c - 0.4, 5.4), 1.4, 1.6, 1.0, 0.5, 0.4, 0.3)], k), "liner")])
        reg("stub%d" % k, st)
        reg("stub%d" % k, R.obj("TowerFall" + SUF[k], rp([obox((c - 3.2, -c - 2.6, 0.7), 1.2, 2.2, 0.7, 0.1, 0.05, 0.7),
                                                           obox((c - 1.0, -c - 4.4, 0.6), 0.9, 0.9, 0.6, 0.3, 0.2, 0.3)], k), "rubble", coll=coll))
        if k == 0:                                           # the south tower stands, cracked, its cap dark
            cr = R.obj("TowerCracked", tw, "stone", coll=coll)
            R.bake_bool(cr, [R.cutter([obox((c + 1.2, -c - 1.0, top - 0.6), 1.3, 1.6, 1.2, 0.4, 0.3, 0.5)], "liner")])
            reg("cracked", cr)
            reg("cracked", R.obj("TowerCrack", [obox((c, -c - w - 0.02, 5.5), 0.12, 0.05, 2.6, 0, 0.35, 0)], "crack", coll=coll))
        # flywheel pit floor + crank extension and drive pulley to the bay mouth
        reg("always", R.obj("PitFloor" + SUF[k], rp([R.p_box((-BAYX, -15.2, -0.25), (BAYX, BAY_Y1, -0.17))], k), "steel_lo", coll=coll))
        reg("always", R.obj("PulleyShaft" + SUF[k], rp([R.p_cyl((0, -13.9, 4.0), (0, -15.0, 4.0), 0.3, n=10),
                                                       R.p_cyl((0, -14.6, 4.0), (0, -15.0, 4.0), 0.75, n=14)], k), "burnished", coll=coll))
    # the fallen apex cap: pieces at the foot of the north side
    pcs = []
    for j, (x, y, a) in enumerate(((-3.0, 17.6, 0.5), (1.5, 18.6, -0.3), (4.2, 16.9, 1.1))):
        v, f = frustum(2.2 - j * 0.4, 0, 1.2 - j * 0.3, 2.6 - j * 0.5)
        M = Matrix.Translation((x, y, 0.9)) @ Matrix.Rotation(a, 4, "Z") @ Matrix.Rotation(1.2 + 0.2 * j, 4, "X")
        pcs.append(([tuple(M @ Vector(p)) for p in v], f))
    reg("fallen", R.obj("ApexPieces", pcs, "stone", coll=coll))
    reg("fallen", R.obj("ApexTipFallen", [obox((-0.5, 20.2, 0.5), 0.6, 0.6, 0.5, 0.4, 0.2, 0.3)], "steel_lo", coll=coll))
    for n in ("ApexCap", "ApexPosts", "ApexLit", "Beam") + tuple(o.name for o in bpy.data.objects if o.name.startswith(("DialPlate", "DialNum"))):
        reg("whole", bpy.data.objects[n])
    bpy.data.objects.remove(bpy.data.objects["ApexDark"])

# ---------------- human-sized parts and the Casting Wheel (real size, rebuilt per scale) ----------------
def rot_y(v, a, c):
    x, z = v[0] - c[0], v[2] - c[2]
    return (c[0] + x * math.cos(a) - z * math.sin(a), v[1], c[2] + x * math.sin(a) + z * math.cos(a))

def side_parts(s):
    """south side at temple scale s, in real metres; returns {key: parts}"""
    P = {}
    def add(key, *parts): P.setdefault(key, []).extend(parts)
    face, bay = -14.5 * s, BAYX * s
    # hopper (left): fed by belts, chute into the step wall
    hx, hy = -bay - 4.6, face - 1.8
    add("steel", ([(hx - 0.5, hy - 0.5, 0.9), (hx + 0.5, hy - 0.5, 0.9), (hx + 0.5, hy + 0.5, 0.9), (hx - 0.5, hy + 0.5, 0.9),
                   (hx - 1.1, hy - 1.1, 2.4), (hx + 1.1, hy - 1.1, 2.4), (hx + 1.1, hy + 1.1, 2.4), (hx - 1.1, hy + 1.1, 2.4)],
                  [(0, 3, 2, 1), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]))
    add("blued", R.p_box((hx - 0.9, hy - 0.9, 0), (hx - 0.7, hy - 0.7, 1.0)), R.p_box((hx + 0.7, hy - 0.9, 0), (hx + 0.9, hy - 0.7, 1.0)),
        R.p_box((hx - 0.9, hy + 0.7, 0), (hx - 0.7, hy + 0.9, 1.0)), R.p_box((hx + 0.7, hy + 0.7, 0), (hx + 0.9, hy + 0.9, 1.0)))
    add("steel_lo", R.p_cyl((hx, hy + 0.3, 1.0), (hx + 0.4, face + 0.3, 1.6), 0.28, n=8))
    add("belt", R.p_box((hx - 0.5, hy - 9.0, 0), (hx + 0.5, hy - 1.0, 0.35)))
    # lever box at the bay mouth (outside the pit)
    lx, ly = 2.2, -15.2 * s - 1.0
    add("steel", R.p_box((lx - 0.5, ly - 0.3, 0), (lx + 0.5, ly + 0.3, 1.0)))
    add("burnished", R.p_box((lx - 0.3, ly - 0.1, 1.0), (lx - 0.15, ly + 0.05, 1.7)), R.p_box((lx + 0.15, ly - 0.1, 1.0), (lx + 0.3, ly + 0.05, 1.5)))
    add("ember", R.p_box((lx + 0.4, ly - 0.35, 0.95), (lx + 0.55, ly - 0.2, 1.1)))
    add("driver", R.p_box((lx + 0.95, ly - 0.75, 0), (lx + 1.45, ly - 0.45, 1.45)), R.p_cyl((lx + 1.2, ly - 0.6, 1.45), (lx + 1.2, ly - 0.6, 1.8), 0.14, n=8))
    # Casting Wheel (right): 7 m, axis along Y, belt-driven from the pulley at the bay mouth
    RW = 3.5; C = (bay + 1.6 + RW, face - 2.6, 4.0)
    add("steel", R.p_ring(C, "y", RW, RW - 0.35, 0.7, n=32))
    sp0 = R.p_box((C[0] - 0.12, C[1] - 0.15, C[2] - RW + 0.3), (C[0] + 0.12, C[1] + 0.15, C[2] + RW - 0.3))
    add("steel_lo", *[([rot_y(p, a, C) for p in sp0[0]], sp0[1]) for a in (0, math.pi / 4, math.pi / 2, 3 * math.pi / 4)])
    add("burnished", R.p_cyl((C[0], C[1] + 0.6, C[2]), (C[0], C[1] - 0.6, C[2]), 0.6, n=12))
    add("blued", R.p_box((C[0] - 0.4, C[1] + 0.45, 0), (C[0] + 0.4, C[1] + 0.75, C[2])), R.p_box((C[0] - 0.4, C[1] - 0.75, 0), (C[0] + 0.4, C[1] - 0.45, C[2])),
        R.p_box((C[0] - 1.6, C[1] - 1.0, 0), (C[0] + 1.6, C[1] + 1.0, 0.4)))
    pul = (0.0, -14.8 * s, 4.0 * s)
    for dz in (-0.55, 0.55):
        add("belt", R.p_cyl((pul[0], pul[1], pul[2] + dz * s), (C[0], C[1] + 0.7, C[2] + dz), 0.09, n=6))
    for i in range(10):
        a = 2 * math.pi * i / 10
        add("mould", obox(rot_y((C[0], C[1], C[2] + RW + 0.3), a, C), 0.55, 0.45, 0.28, 0, a, 0))
        if math.degrees(a) > 270: add("glowbar", obox(rot_y((C[0], C[1], C[2] + RW + 0.5), a, C), 0.4, 0.3, 0.06, 0, a, 0))
    sx, sz = C[0] - RW - 1.2, C[2] + 2.4                  # crucible + spout over the rising (left) side
    add("blued", R.p_box((sx - 0.2, C[1] - 1.2, 0), (sx + 0.2, C[1] - 0.8, sz + 1.2)), R.p_box((sx - 0.2, C[1] - 1.2, sz + 1.0), (sx + 1.4, C[1] - 0.8, sz + 1.3)))
    add("steel_lo", R.p_cyl((sx + 1.0, C[1] - 1.0, sz - 0.2), (sx + 1.0, C[1] - 1.0, sz + 0.8), 0.6, n=10, r2=0.45))
    rx0, rx1 = C[0] + 4.2, C[0] + 8.2
    add("ramp", ([(rx0, C[1] - 0.8, 2.9), (rx1, C[1] - 0.8, 0.9), (rx1, C[1] + 0.8, 0.9), (rx0, C[1] + 0.8, 2.9),
                  (rx0, C[1] - 0.8, 0), (rx1, C[1] - 0.8, 0), (rx1, C[1] + 0.8, 0), (rx0, C[1] + 0.8, 0)],
                 [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)]))
    tx = rx1 + 1.3
    add("steel", R.p_box((tx - 1.3, C[1] - 1.1, 0), (tx + 1.3, C[1] + 1.1, 0.15)), R.p_box((tx - 1.3, C[1] - 1.1, 0), (tx - 1.15, C[1] + 1.1, 0.8)),
        R.p_box((tx + 1.15, C[1] - 1.1, 0), (tx + 1.3, C[1] + 1.1, 0.8)), R.p_box((tx - 1.3, C[1] - 1.1, 0), (tx + 1.3, C[1] - 0.95, 0.8)),
        R.p_box((tx - 1.3, C[1] + 0.95, 0), (tx + 1.3, C[1] + 1.1, 0.8)))
    for j in range(4): add("ore_cu", obox((tx - 0.6 + 0.4 * j, C[1] - 0.2 + 0.2 * (j % 2), 0.3), 0.42, 0.18, 0.1, 0, 0.2 * (j - 1.5), 0))
    P["_pts"] = dict(hopper=(hx, hy, 2.4), lever=(lx, ly, 1.0), wheel=C, ramp=(rx0 + 2, C[1], 2.0), tray=(tx, C[1], 0.8),
                     driver=(lx + 1.2, ly - 0.6, 1.8), pulley=pul, RW=RW)
    return P

def build_props(s, coll):
    for o in list(coll.objects): bpy.data.objects.remove(o)
    P = side_parts(s); pts = P.pop("_pts")
    for k in range(4):
        for key, parts in P.items():
            if key == "driver" and k: continue
            R.obj("Prop_%s%s" % (key, SUF[k]), rp(parts, k), key, coll=coll)
    # ground with the four flywheel pits cut in
    g = R.obj("Ground2", [R.p_box((-220, -220, -2), (220, 220, 0))], "dust", coll=coll)
    R.bake_bool(g, [R.cutter(rp([R.p_box((-BAYX * s, -15.2 * s, -0.17 * s), (BAYX * s, BAY_Y1 * s, 1))], k), "liner") for k in range(4)])
    return pts

# ---------------- states, cameras, renders ----------------
def set_stage(n):
    restored = {0: set(), 1: {0}, 2: {0, 1}, 4: {0, 1, 2, 3}}[n]
    def show(key, on):
        for o in STATE.get(key, []): o.hide_render = not on
    for k in range(4):
        a = k in restored
        show("clean%d" % k, a); show("lit%d" % k, a); show("tall%d" % k, a)
        for key in ("ruin", "frost", "rubble", "sdark"): show("%s%d" % (key, k), not a)
        show("stub%d" % k, not a and k != 0)
    show("cracked", 0 not in restored)
    show("whole", n == 4); show("fallen", n < 3)
    # stage 1: frost gone from the south ruin steps is moot (south is restored); nothing else

def workbench(w, h):
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sc.render.resolution_x, sc.render.resolution_y = w, h
    wd = sc.world or bpy.data.worlds.new("W"); sc.world = wd; wd.color = (0.55, 0.62, 0.70)
    sh = sc.display.shading; sh.background_type = "WORLD"; sh.light = "STUDIO"; sh.color_type = "MATERIAL"; sh.show_shadows = True
    sh.show_cavity = True; sh.cavity_type = "WORLD"

def shot(cam, name):
    sc = bpy.context.scene; sc.camera = cam; cam.data.clip_end = 3000
    sc.render.filepath = os.path.join(RD, "EV1_%s_%s.png" % (name, VER)); bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)

def iso(name, tgt, ortho, yaw=-45):
    p, y = math.radians(35), math.radians(yaw)
    d = Vector((math.cos(p) * math.sin(y), math.cos(p) * math.cos(y), -math.sin(p)))
    return R.cam(name, tuple(Vector(tgt) - d * 400), look=tgt, ortho=ortho)

def pix(cam, p):
    from bpy_extras.object_utils import world_to_camera_view as w2c
    sc = bpy.context.scene; q = w2c(sc, cam, Vector(p))
    return round(q.x * sc.render.resolution_x), round((1 - q.y) * sc.render.resolution_y)

if __name__ == "__main__":
    for m in bpy.data.materials:
        if m.name.startswith("PH_"): R.MATS[m.name[3:]] = m
    clear_old()
    coll = bpy.data.collections.new("EngineV1"); bpy.context.scene.collection.children.link(coll)
    build_temple(coll)
    bpy.data.objects.remove(bpy.data.objects["Ground"])
    temple = bpy.data.objects.new("Temple", None); bpy.context.scene.collection.objects.link(temple)
    for o in bpy.data.objects:
        if o.type in ("MESH", "EMPTY") and o is not temple and o.parent is None:
            mw = o.matrix_world.copy(); o.parent = temple; o.matrix_world = mw
    props = bpy.data.collections.new("Props"); bpy.context.scene.collection.children.link(props)
    S = 1.5; temple.scale = (S, S, S); pts = build_props(S, props)
    bpy.context.view_layer.update()
    # 1. stage strip: iso from the south-east (sees the south and east faces) + far side view of the south face
    workbench(1200, 900)
    ci = iso("C_iso_15", (2.0, -6.0, 9.0), 74)
    cs = R.cam("C_side_15", (70.0, -235.0, 16.0), look=(3.0, 0.0, 17.0), lens=95)
    for n in (0, 1, 2, 4):
        set_stage(n); shot(ci, "stage%d_iso" % n); shot(cs, "stage%d_side" % n)
    # 2. south face at stage 1: front + top orthographic views, pixel points for the dimension lines
    workbench(1600, 900); set_stage(1)
    cf = R.cam("C_front", (5.0, -300.0, 8.0), fwd=(0, 1, 0), ortho=56)
    ct = R.cam("C_topS", (5.0, -24.0, 300.0), fwd=(0, 0, -1), ortho=56)
    shot(cf, "south_front_stage1"); shot(ct, "south_top_stage1")
    fy, fw = -13.1 * S, 3.5 * S                           # flywheel plane y, radius
    for cam, nm in ((cf, "front"), (ct, "top")):
        for lab, p in (("wheelL", (-fw, -14.0 * S, 4.0 * S)), ("wheelR", (fw, -14.0 * S, 4.0 * S)), ("bayL", (-BAYX * S, -14.0 * S, 4.0 * S)),
                       ("bayR", (BAYX * S, -14.0 * S, 4.0 * S)), ("wheelBack", (0, -12.3 * S, 0)), ("bayBack", (0, BAY_Y1 * S, 0)),
                       ("hopper", pts["hopper"]), ("lever", pts["lever"]), ("wheel", pts["wheel"]), ("ramp", pts["ramp"]), ("tray", pts["tray"]),
                       ("driver", pts["driver"]), ("pulley", pts["pulley"]), ("pit", (0, -14.0 * S, -0.2)), ("tower", (12.9 * S, -12.9 * S, 10 * S)),
                       ("flywheel", (0, fy, 4.0 * S))):
            print("PIX", nm, lab, *pix(cam, p))
    # 3. 2x check: stage 4, the temple at 2x, human parts at their real size next to the Driver
    S2 = 2.0; temple.scale = (S2, S2, S2); pts2 = build_props(S2, props); set_stage(4); bpy.context.view_layer.update()
    workbench(1600, 900)
    c2 = iso("C_iso_2x", (6.0, -30.0, 4.0), 46, yaw=-30)
    shot(c2, "stage4_2x_iso")
    for lab in ("hopper", "lever", "tray", "driver", "wheel"): print("PIX 2x", lab, *pix(c2, pts2[lab]))
    c3 = iso("C_iso_2x_full", (2.0, -5.0, 14.0), 120)
    shot(c3, "stage4_2x_full")
    temple.scale = (S, S, S); build_props(S, props); set_stage(4)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "PH_GrandEngine_v1_s0_%s.blend" % VER), copy=True)
    print("DONE", R.stats())
