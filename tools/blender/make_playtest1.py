# Playtest 1 pictures (GM brief: reports/Mechanist - Playtest 1 engine and rewards v0.md section 4). Art, 2026-12-01.
#   scale : the P2 iron-frame pyramid at 1x / 1.5x / 2x next to the Driver, a 2x2 drill and a 10 m belt line,
#           from the factory camera (IsoCamera.cs: ortho, pitch 35, yaw 45) and one 3rd-person shot at 1.5x
#           (Fight: perspective 60 deg, 3.8 m behind, pivot 1.6 m).  Run on PH_RelicOpt2_PyramidP2_s0_v01.blend.
#   wheel : M1 casting wheel grey box (manual and automatic frames) + M2 kicker press / M3 bar cannon thumbnails.
#   burst : K1 tank burst on the Siphon grey box: burst, flame pillar, nugget spray; Gusher; Knocker burst.
# Run: blender -b [blend] --python tools/blender/make_playtest1.py -- <scale|wheel|burst>
import bpy, math, os, sys, random
from mathutils import Vector
sys.path.insert(0, os.path.dirname(__file__))
import make_relic_options as R

ROOT = R.ROOT
OUT = os.path.join(ROOT, "ArtSource", "Concept", "Playtest1")
RD = os.path.join(OUT, "renders")
os.makedirs(RD, exist_ok=True)
VER = "v01"
R.PAL.update(driver="#E8C860", drill="#6B6E78", drilldark="#55575C", band="#F2B226", belt2="#3E3A36",
             hide="#6A2E28", hidedark="#4A221E", lantern="#FF7040", tank="#8A7A5A", fire="#FFB040", fire2="#FF5A1A",
             ore_cu="#D9733A", ore_fe="#B8BCC4", ore_au="#F2C640", ore_gn="#5ED18A", knock="#7A3A2E", glowbar="#FF9A3A",
             mould="#4A4E56", ramp="#8A8478")

def shot(name):
    sc = bpy.context.scene; sc.render.filepath = os.path.join(RD, "PT1_%s_%s.png" % (name, VER))
    bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)

def workbench(bg=(0.55, 0.62, 0.70)):
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sc.render.resolution_x, sc.render.resolution_y = 1600, 900
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.color = bg
    sc.display.shading.background_type = "WORLD"
    sc.display.shading.light = "STUDIO"; sc.display.shading.color_type = "MATERIAL"
    sc.display.shading.show_shadows = True

def driver(x, y, coll=None):
    return R.obj("Driver", [R.p_box((x - 0.25, y - 0.15, 0), (x + 0.25, y + 0.15, 1.45)),
                            R.p_cyl((x, y, 1.45), (x, y, 1.8), 0.14, n=8)], "driver", coll=coll)

def drill(x, y, coll=None):                          # 2x2 drill, sized like make_buildings_s0 (top 1.8 m)
    return [R.obj("Drill", [R.p_box((x - 0.9, y - 0.9, 0), (x + 0.9, y + 0.9, 0.4))], "drilldark", coll=coll),
            R.obj("DrillTower", [R.p_box((x - 0.45, y - 0.45, 0.4), (x + 0.45, y + 0.45, 1.8)),
                                 R.p_cyl((x, y, 1.8), (x, y, 2.1), 0.3, n=8)], "drill", coll=coll),
            R.obj("DrillBand", [R.p_box((x - 0.47, y - 0.47, 1.5), (x + 0.47, y + 0.47, 1.62))], "band", coll=coll)]

def belt(x0, y, L, coll=None):
    parts = [R.p_box((x0, y - 0.5, 0), (x0 + L, y + 0.5, 0.35))]
    for i in range(int(L)):                          # 1 m tile marks so the 10 m reads
        parts.append(R.p_box((x0 + i + 0.02, y - 0.45, 0.35), (x0 + i + 0.12, y + 0.45, 0.37)))
    return R.obj("Belt10m", parts, "belt", coll=coll)

# ---------------- scale ----------------
def mode_scale():
    workbench()
    keep = {"Ground"}
    eng = [o for o in bpy.data.objects if o.type == "MESH" and o.name not in keep
           and not o.name.startswith(("PH_PlayerScale", "PH_BeltScale"))]
    for n in ("PH_PlayerScale", "PH_BeltScale"):
        if n in bpy.data.objects: bpy.data.objects[n].hide_render = True
    piv = bpy.data.objects.new("EngineScale", None); bpy.context.scene.collection.objects.link(piv)
    for o in eng:
        mw = o.matrix_world.copy(); o.parent = piv; o.matrix_world = mw
    g = bpy.data.objects["Ground"]; g.scale = (5, 5, 1)
    props = bpy.data.collections.new("Props"); bpy.context.scene.collection.children.link(props)
    def place(s):
        edge = -14.5 * s
        for o in list(props.objects): bpy.data.objects.remove(o)
        driver(4.0, edge - 4.0, props); drill(7.0, edge - 4.5, props); belt(-6.0, edge - 8.0, 10.0, props)
        return edge
    p, yw = math.radians(35), math.radians(45)
    d = Vector((math.cos(p) * math.sin(yw), math.cos(p) * math.cos(yw), -math.sin(p)))
    for s, tag in ((1.0, "1x"), (1.5, "1_5x"), (2.0, "2x")):
        piv.scale = (s, s, s); edge = place(s)
        tgt = Vector((0, -14.0, 16.0))
        c = R.cam("C_factory_" + tag, tuple(tgt - d * 300), look=tuple(tgt), ortho=150)
        c.data.clip_end = 2000; bpy.context.scene.camera = c; shot("scale_factory_" + tag)
        if s == 1.5:
            # in-game zoom (IsoCamera size 10 -> 20 m tall view), centred on the Driver
            dv = Vector((4.0, edge - 4.0, 1.0))
            c = R.cam("C_factory_game", tuple(dv - d * 300), look=tuple(dv), ortho=20 * 16 / 9)
            c.data.clip_end = 2000; bpy.context.scene.camera = c; shot("scale_factory_gamezoom_1_5x")
            # 3rd person: 3.8 m behind the Driver, pivot 1.6 m, looking at the engine, 60 deg vertical FOV
            for o in list(props.objects): bpy.data.objects.remove(o)
            driver(4.0, edge - 16.0, props); drill(8.0, edge - 12.0, props); belt(-6.0, edge - 9.0, 10.0, props)
            hd = Vector((4.0, edge - 16.0, 1.6)); look = Vector((0, 0, 12.0))
            fw = (look - hd).normalized(); fl = Vector((fw.x, fw.y, 0)).normalized()
            pos = hd - fl * 3.8 + Vector((0.6, 0, 0.6)) - Vector((0, 0, 0))
            c = R.cam("C_third_1_5x", tuple(pos), look=tuple(look), vfov=60); c.data.clip_end = 2000
            bpy.context.scene.camera = c; shot("scale_third_1_5x")
    piv.scale = (1, 1, 1)

# ---------------- wheel (M1 casting wheel, M2 kicker press, M3 bar cannon) ----------------
def rot_y(v, a, c):
    """rotate point v about the axis through c parallel to Y by angle a (in the XZ plane)"""
    x, z = v[0] - c[0], v[2] - c[2]
    return (c[0] + x * math.cos(a) - z * math.sin(a), v[1], c[2] + x * math.sin(a) + z * math.cos(a))

def obox(c, hx, hy, hz, a, key, name, coll=None):
    """box centred at c, half sizes, rotated by a about Y through its centre"""
    v = [(c[0] + sx * hx, c[1] + sy * hy, c[2] + sz * hz) for sz in (-1, 1) for sy in (-1, 1) for sx in (-1, 1)]
    v = [rot_y(p, a, c) for p in v]
    f = [(0, 2, 3, 1), (4, 5, 7, 6), (0, 1, 5, 4), (2, 6, 7, 3), (0, 4, 6, 2), (1, 3, 7, 5)]
    return R.obj(name, [(v, f)], key, coll=coll)

def arc_pts(p0, p1, h, n):
    return [tuple(Vector(p0).lerp(Vector(p1), t) + Vector((0, 0, 4 * h * t * (1 - t)))) for t in [i / (n - 1) for i in range(n)]]

def dots(pts, key="fire"):
    for j, p in enumerate(pts[1:-1]):
        if j % 2 == 0: R.obj("ArcDot", [R.p_box((p[0] - 0.14, p[1] - 0.14, p[2] - 0.14), (p[0] + 0.14, p[1] + 0.14, p[2] + 0.14))], key)

def mode_wheel():
    workbench()
    bpy.data.objects["Ground"].scale = (5, 5, 1)
    C = (8.0, -20.5, 4.4); RW = 3.5                   # wheel centre, radius (7 m wheel), axis along Y
    R.obj("CastWheelRim", [R.p_ring(C, "y", RW, RW - 0.35, 0.7, n=32)], "steel")
    sp0 = R.p_box((C[0] - 0.12, C[1] - 0.15, C[2] - RW + 0.3), (C[0] + 0.12, C[1] + 0.15, C[2] + RW - 0.3))
    R.obj("CastWheelSpokes", [([rot_y(p, a, C) for p in sp0[0]], sp0[1]) for a in (0, math.pi / 4, math.pi / 2, 3 * math.pi / 4)], "steel_lo")
    R.obj("CastWheelHub", [R.p_cyl((C[0], C[1] + 0.6, C[2]), (C[0], C[1] - 0.6, C[2]), 0.6, n=12)], "burnished")
    R.obj("CastWheelStand", [R.p_box((C[0] - 0.4, C[1] + 0.45, 0), (C[0] + 0.4, C[1] + 0.75, C[2])),
                             R.p_box((C[0] - 0.4, C[1] - 0.75, 0), (C[0] + 0.4, C[1] - 0.45, C[2])),
                             R.p_box((C[0] - 1.6, C[1] - 1.0, 0), (C[0] + 1.6, C[1] + 1.0, 0.4))], "blued")
    fh = (0.0, -13.1, 4.0)                              # drive belt from the flywheel hub
    for dz in (-0.55, 0.55):
        R.obj("DriveBelt", [R.p_cyl((fh[0], fh[1] - 0.9, fh[2] + dz), (C[0], C[1] + 0.7, C[2] + dz), 0.09, n=6)], "belt")
    n = 10
    for i in range(n):
        a = 2 * math.pi * i / n                         # 0 = top, angle grows toward +X side going down
        deg = math.degrees(a) % 360
        if deg < 1 or deg > 359:                        # the top mould tips outward and lets go
            obox(rot_y((C[0], C[1], C[2] + RW + 0.45), 0.25, C), 0.55, 0.45, 0.32, 1.3, "mould", "MouldTip")
            continue
        obox(rot_y((C[0], C[1], C[2] + RW + 0.3), a, C), 0.55, 0.45, 0.28, a, "mould", "Mould_%d" % i)
        # the wheel turns so moulds rise on the -X side: spout at about -60 deg (left), filled from there up to the top
        if deg > 270:
            fill = "glowbar" if deg < 320 else "ore_cu"
            obox(rot_y((C[0], C[1], C[2] + RW + 0.5), a, C), 0.4, 0.3, 0.06, a, fill, "MouldFill_%d" % i)
    sx, sz = C[0] - RW - 2.2, C[2] + 2.0                 # pour spout: crucible on a frame left of the wheel
    R.obj("SpoutFrame", [R.p_box((sx - 0.2, C[1] - 0.2, 0), (sx + 0.2, C[1] + 0.2, sz + 1.2)),
                         R.p_box((sx - 0.2, C[1] - 0.2, sz + 1.0), (sx + 1.6, C[1] + 0.2, sz + 1.3))], "blued")
    R.obj("Crucible", [R.p_cyl((sx + 1.2, C[1], sz - 0.3), (sx + 1.2, C[1], sz + 0.8), 0.75, n=10, r2=0.55)], "steel_lo")
    R.obj("SpoutLip", [R.p_cyl((sx + 1.7, C[1], sz), (sx + 2.3, C[1], sz - 0.3), 0.15, n=6)], "glowbar")
    tgt = rot_y((C[0], C[1], C[2] + RW + 0.5), math.radians(-72), C)
    R.obj("PourStream", [R.p_cyl((sx + 2.3, C[1], sz - 0.3), tgt, 0.09, n=6)], "fire")
    top = rot_y((C[0], C[1], C[2] + RW + 0.9), 0.35, C)  # the bar's flight: off the top, arc right, onto the ramp
    land = (C[0] + 7.0, C[1], 2.6)
    path = arc_pts(top, land, 2.4, 11); dots(path)
    obox(path[4], 0.5, 0.22, 0.13, -0.9, "fire", "BarInFlight")
    rx0, rx1 = C[0] + 5.6, C[0] + 9.6
    ramp = ([(rx0, C[1] - 0.8, 2.9), (rx1, C[1] - 0.8, 0.9), (rx1, C[1] + 0.8, 0.9), (rx0, C[1] + 0.8, 2.9),
             (rx0, C[1] - 0.8, 0), (rx1, C[1] - 0.8, 0), (rx1, C[1] + 0.8, 0), (rx0, C[1] + 0.8, 0)],
            [(0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)])
    R.obj("StoneRamp", [ramp], "ramp")
    R.obj("RampLips", [R.p_cyl((rx0, C[1] + sy * 0.85, 3.15), (rx1, C[1] + sy * 0.85, 1.15), 0.1, n=6) for sy in (-1, 1)], "stone")
    tx = rx1 + 1.3
    R.obj("Tray", [R.p_box((tx - 1.3, C[1] - 1.1, 0), (tx + 1.3, C[1] + 1.1, 0.15)),
                   R.p_box((tx - 1.3, C[1] - 1.1, 0), (tx - 1.15, C[1] + 1.1, 0.8)), R.p_box((tx + 1.15, C[1] - 1.1, 0), (tx + 1.3, C[1] + 1.1, 0.8)),
                   R.p_box((tx - 1.3, C[1] - 1.1, 0), (tx + 1.3, C[1] - 0.95, 0.8)), R.p_box((tx - 1.3, C[1] + 0.95, 0), (tx + 1.3, C[1] + 1.1, 0.8))], "steel")
    for k in range(5):
        obox((tx - 0.7 + 0.35 * k, C[1] - 0.3 + 0.15 * (k % 2), 0.28 + 0.1 * (k % 2)), 0.42, 0.18, 0.1, 0.2 * (k - 2), "ore_cu", "TrayBar")
    obox((rx0 + 2.0, C[1], 1.98), 0.42, 0.18, 0.1, math.atan2(2.0, 4.0), "glowbar", "BarOnRamp")
    driver(C[0] + 3.0, C[1] - 4.0)
    cam = R.cam("C_wheel", (C[0] + 6.0, C[1] - 15.0, 5.5), look=(C[0] + 3.2, C[1], 4.6), lens=24); cam.data.clip_end = 2000
    bpy.context.scene.camera = cam; shot("wheel_M1_manual")
    from bpy_extras.object_utils import world_to_camera_view as w2c
    for nm, p in (("spout", (sx + 2.0, C[1], sz - 0.3)), ("tip", top), ("bar", path[4]), ("ramp", (rx0 + 2.0, C[1], 2.0)), ("tray", (tx, C[1], 0.8)), ("flywheel", fh), ("driver", (C[0] + 3.0, C[1] - 4.0, 1.8))):
        q = w2c(bpy.context.scene, cam, Vector(p)); print("PIX", nm, round(q.x * 1600), round((1 - q.y) * 900))
    # automatic: the tray empties into a chute, an inserter lifts bars onto a belt line
    R.obj("TrayChute", [R.p_box((tx + 1.3, C[1] - 0.5, 0.0), (tx + 2.4, C[1] + 0.5, 0.5))], "steel_lo")
    ix = tx + 3.2
    R.obj("InserterBase", [R.p_cyl((ix, C[1], 0), (ix, C[1], 0.6), 0.45, n=8)], "drilldark")
    R.obj("InserterArm", [R.p_cyl((ix, C[1], 0.6), (ix, C[1], 1.8), 0.12, n=6), R.p_cyl((ix, C[1], 1.8), (ix + 1.2, C[1] - 0.9, 1.4), 0.1, n=6)], "band")
    obox((ix + 1.25, C[1] - 0.95, 1.25), 0.42, 0.18, 0.1, 0.0, "ore_cu", "BarInClaw")
    R.obj("AutoBelt", [R.p_box((ix + 0.6, C[1] - 1.7, 0), (ix + 12.0, C[1] - 0.7, 0.35))], "belt")
    for k in range(5):
        obox((ix + 2.5 + 2.0 * k, C[1] - 1.2, 0.45), 0.42, 0.18, 0.1, 0.0, "ore_cu", "BeltBar")
    cam2 = R.cam("C_wheel_auto", (C[0] + 12.0, C[1] - 17.0, 6.0), look=(C[0] + 8.0, C[1] - 0.5, 3.4), lens=24); cam2.data.clip_end = 2000
    bpy.context.scene.camera = cam2; shot("wheel_M1_auto")
    # M2 kicker press: drop hammer over an anvil, a kicker arm flicks the bar out
    X = 80.0
    R.obj("PressFrame", [R.p_box((X - 1.6, -0.4, 0), (X - 1.2, 0.4, 6.0)), R.p_box((X + 1.2, -0.4, 0), (X + 1.6, 0.4, 6.0)),
                         R.p_box((X - 1.6, -0.4, 6.0), (X + 1.6, 0.4, 6.6))], "blued")
    R.obj("PressHammer", [R.p_box((X - 1.0, -0.6, 3.6), (X + 1.0, 0.6, 5.0)), R.p_cyl((X, 0, 5.0), (X, 0, 6.0), 0.2, n=6)], "steel_hi")
    R.obj("Anvil", [R.p_box((X - 1.0, -0.8, 0), (X + 1.0, 0.8, 1.2))], "steel_lo")
    obox((X + 0.2, 0, 1.32), 0.42, 0.18, 0.1, 0.0, "glowbar", "PressBar")
    R.obj("KickerArm", [R.p_cyl((X - 2.4, 0, 0.6), (X - 0.6, 0, 1.3), 0.18, n=6)], "band")
    path = arc_pts((X + 0.5, 0, 1.5), (X + 6.0, 0, 0.3), 1.8, 9); dots(path)
    obox(path[4], 0.42, 0.18, 0.1, -0.6, "glowbar", "KickedBar")
    driver(X + 3.0, -3.0)
    c3 = R.cam("C_M2", (X + 11.0, -17.0, 5.0), look=(X + 2.5, 0, 3.0), lens=35); c3.data.clip_end = 2000
    bpy.context.scene.camera = c3; shot("wheel_M2_kicker")
    # M3 bar cannon: a short barrel lobs bars onto a heap
    X = 130.0
    R.obj("CannonMount", [R.p_box((X - 1.2, -1.0, 0), (X + 1.2, 1.0, 1.4))], "blued")
    R.obj("CannonBarrel", [R.p_cyl((X - 0.6, 0, 1.2), (X + 1.8, 0, 3.6), 0.55, n=10)], "steel_hi")
    path = arc_pts((X + 2.0, 0, 3.8), (X + 12.0, 0, 0.8), 4.0, 13); dots(path)
    obox(path[5], 0.42, 0.18, 0.1, -0.3, "glowbar", "ShotBar")
    random.seed(3)
    for k in range(14):
        obox((X + 12.0 + random.uniform(-1, 1), random.uniform(-1, 1), 0.15 + 0.2 * (k // 5)), 0.42, 0.18, 0.1, random.uniform(-0.6, 0.6), "ore_cu", "HeapBar")
    driver(X - 3.0, -2.5)
    c4 = R.cam("C_M3", (X + 6.0, -18.0, 7.0), look=(X + 5.0, 0, 2.2), lens=35); c4.data.clip_end = 2000
    bpy.context.scene.camera = c4; shot("wheel_M3_cannon")
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "PT1_casting_wheel_s0_%s.blend" % VER), copy=True)

# ---------------- burst (K1 tank burst on the Siphon; Gusher; Knocker) ----------------
ORES = ("ore_cu", "ore_fe", "ore_au", "ore_gn")

def tank(c, r, L, key="tank"):
    """fuel tank lying along Y with two hoops"""
    return [R.obj("Tank", [R.p_cyl((c[0], c[1] - L / 2, c[2]), (c[0], c[1] + L / 2, c[2]), r, n=10)], key),
            R.obj("TankHoops", [R.p_ring((c[0], c[1] + dy, c[2]), "y", r + 0.04, r - 0.01, 0.08, n=10) for dy in (-L / 3, L / 3)], "steel_lo")]

def creature(kind, x, keep_sack=False):
    import make_creatures_s0 as Cr
    root, _ = Cr.siphon() if kind == "siphon" else Cr.knocker()
    for o in [o for o in bpy.data.objects if o.name.startswith(("Sack", "Marker_Ring"))]: bpy.data.objects.remove(o)
    root.location.x = x
    return root

def ball(p, rr, key):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=rr, location=p)
    o = bpy.context.object; o.name = "Fireball"; o.data.materials.append(R.mat(key)); return o

def fireball(c, r, n=5, seed=1):
    random.seed(seed)
    for i in range(n):
        p = (c[0] + random.uniform(-r, r) * 0.6, c[1] + random.uniform(-r, r) * 0.6, c[2] + random.uniform(-r, r) * 0.5)
        ball(p, r * random.uniform(0.45, 0.8), "fire" if i % 2 else "fire2")

def pillar(c, r, h, seed=2):
    """flame pillar: stacked tapering cones, hot core and orange skin"""
    random.seed(seed); z = c[2]; k = 0
    while z < c[2] + h:
        seg = h * random.uniform(0.14, 0.22); rr = r * (1 - (z - c[2]) / h * 0.75)
        ox, oy = random.uniform(-0.1, 0.1) * r, random.uniform(-0.1, 0.1) * r
        R.obj("PillarSkin", [R.p_cyl((c[0] + ox, c[1] + oy, z), (c[0] + ox, c[1] + oy, z + seg * 1.2), rr, n=8, r2=rr * 1.08)], "fire2")
        ball((c[0] - ox, c[1] - oy, z + seg * 0.6), rr * 0.75, "fire")
        z += seg; k += 1
    for j in range(5):                                   # a plume of balls on top
        ball((c[0] + random.uniform(-0.6, 0.6) * r, c[1] + random.uniform(-0.6, 0.6) * r, z + random.uniform(-0.1, 0.4) * r), r * random.uniform(0.35, 0.6), "fire2" if j % 2 else "fire")

def spray(c, n, reach, height, size, seed=3, ground=0):
    """ore nuggets on arcs out of the burst, plus some already on the ground"""
    random.seed(seed)
    for i in range(n):
        a = random.uniform(0, 2 * math.pi); d = reach * random.uniform(0.35, 1.0); t = random.uniform(0.15, 0.85)
        end = (c[0] + d * math.cos(a), c[1] + d * math.sin(a), 0.1)
        p = Vector(c).lerp(Vector(end), t) + Vector((0, 0, 4 * height * random.uniform(0.6, 1.0) * t * (1 - t)))
        import make_creatures_s0 as Cr
        R.obj("Nugget", [Cr.gem(tuple(p), size * random.uniform(0.8, 1.3), 5, size)], ORES[i % 4])
    for i in range(ground):
        a = random.uniform(0, 2 * math.pi); d = reach * random.uniform(0.3, 1.0)
        import make_creatures_s0 as Cr
        R.obj("NuggetDown", [Cr.gem((c[0] + d * math.cos(a), c[1] + d * math.sin(a), size * 0.9), size, 5, size)], ORES[i % 4])

def bcam(name, x, back, h, look_z, lens=28):
    c = R.cam(name, (x + back * 0.55, -back, h), look=(x, 0, look_z), lens=lens); c.data.clip_end = 2000
    bpy.context.scene.camera = c

def mode_burst():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    workbench(bg=(0.30, 0.32, 0.38))
    R.obj("Ground", [R.p_box((-50, -60, -0.2), (200, 60, 0))], "dust")
    T = (0, 0.3, 1.02)                                    # tank on the Siphon's back (where the sack was)
    # 0. before: the Siphon with its tank
    x = 0.0; creature("siphon", x); tank((x + T[0], T[1], T[2]), 0.26, 0.75)
    bcam("C_b0", x, 4.5, 2.0, 0.9, 35); shot("burst_0_tank")
    # 1. the tank bursts: split shell, fireball, shards
    x = 20.0; r = creature("siphon", x); r.rotation_euler = (0.25, 0, 0.2)
    R.obj("TankShellA", [R.p_cyl((x - 0.25, 0.1, 1.25), (x - 0.5, 0.45, 1.6), 0.26, n=10)], "tank")
    R.obj("TankShellB", [R.p_cyl((x + 0.25, 0.55, 1.2), (x + 0.6, 0.8, 1.5), 0.26, n=10)], "tank")
    fireball((x, 0.35, 1.5), 0.9, 6, 11)
    random.seed(5)
    for i in range(8):
        a = random.uniform(0, 2 * math.pi); p = (x + 1.6 * math.cos(a), 0.35 + 1.6 * math.sin(a), 1.4 + random.uniform(-0.4, 0.9))
        R.obj("Shard", [R.p_box((p[0] - 0.08, p[1] - 0.02, p[2] - 0.05), (p[0] + 0.08, p[1] + 0.02, p[2] + 0.05))], "steel_lo")
    bcam("C_b1", x, 5.0, 2.2, 1.3, 35); shot("burst_1_bursts")
    # 2. flame pillar: the body slumps, a column of fire stands where the tank was
    x = 40.0; r = creature("siphon", x); r.rotation_euler = (0.0, 0.55, 0.4); r.location.z = -0.2
    pillar((x, 0.3, 0.6), 0.7, 6.5, 21); fireball((x, 0.3, 0.7), 0.8, 4, 22)
    bcam("C_b2", x, 13.0, 3.0, 3.6, 28); shot("burst_2_pillar")
    # 3. nugget spray: the pillar dies down, ore nuggets fly out in ore colours
    x = 60.0; r = creature("siphon", x); r.rotation_euler = (0.0, 0.55, 0.4); r.location.z = -0.2
    pillar((x, 0.3, 0.4), 0.45, 2.6, 31)
    spray((x, 0.3, 1.6), 22, 4.0, 2.4, 0.26, 32, ground=10)
    bcam("C_b3", x, 9.0, 3.0, 1.6, 28); shot("burst_3_spray")
    # Gusher (rare): a much taller pillar and a fountain of nuggets
    x = 100.0; r = creature("siphon", x); r.rotation_euler = (0.0, 0.55, 0.4); r.location.z = -0.2
    pillar((x, 0.3, 0.6), 1.1, 15.0, 41); fireball((x, 0.3, 0.8), 1.2, 5, 42)
    spray((x, 0.3, 10.0), 50, 8.0, 4.0, 0.34, 43, ground=24)
    bcam("C_gush", x, 30.0, 5.0, 8.5, 28); shot("burst_4_gusher")
    # Knocker burst: a bigger tank on the Knocker's back, a wider pillar and more nuggets
    x = 150.0; creature("knocker", x); r = bpy.data.objects["PH_Knocker"]; r.rotation_euler = (0.3, 0, 0.3)
    R.obj("BigShellA", [R.p_cyl((x - 0.7, 0.4, 2.3), (x - 1.2, 0.9, 2.9), 0.5, n=10)], "tank")
    R.obj("BigShellB", [R.p_cyl((x + 0.7, 0.8, 2.2), (x + 1.3, 1.2, 2.7), 0.5, n=10)], "tank")
    pillar((x, 0.6, 1.8), 1.3, 9.0, 51); fireball((x, 0.6, 2.2), 1.6, 7, 52)
    spray((x, 0.6, 3.0), 34, 6.0, 3.0, 0.3, 53, ground=14)
    bcam("C_knock", x, 19.0, 4.0, 5.2, 28); shot("burst_5_knocker")
    # the Knocker before, with its tank, for scale on the sheet
    x = 180.0; creature("knocker", x); bpy.data.objects[[o.name for o in bpy.data.objects if o.name.startswith("PH_Knocker")][-1]]
    tank((x, 0.45, 2.15), 0.5, 1.3)
    bcam("C_knock0", x, 7.0, 2.6, 1.4, 35); shot("burst_5b_knocker_tank")
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "PT1_tank_burst_s0_%s.blend" % VER), copy=True)

if __name__ == "__main__":
    which = sys.argv[sys.argv.index("--") + 1]
    for m in bpy.data.materials:
        if m.name.startswith("PH_"): R.MATS[m.name[3:]] = m
    globals()["mode_" + which]()
