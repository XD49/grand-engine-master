# Region strip grey boxes for the GM's environment set (work list #22). Art Director, 2026-12-01.
# One grey box per region, Home -> Outskirts -> Wilds -> Deep -> the edge, all from the SAME camera (z 6 m),
# so the SDXL paintings line up as a strip. Regions follow reports/Mechanist - World environment v0.md section 4.
# The smoke wall (the Last Exhaust) comes closer in each region.
# Run: blender -b --factory-startup --python tools/blender/make_regionstrip.py -- <region|all>
# Output: ArtSource/Concept/FirstLook/FL_strip<N>_<region>_{grey,depth}_v02.png + .blend (never overwritten)
import bpy, math, os, sys, random
sys.path.insert(0, os.path.dirname(__file__))
import make_firstlook_v02 as F2
FL, V, R = F2.FL, F2.V, F2.R

CAM, LOOK, LENS = (0.0, -14.0, 6.0), (0.0, 40.0, 3.0), 28

def rocks(n, mat="rock", keep=()):
    for _ in range(n):
        x, y = random.uniform(-60, 60), random.uniform(0, 120)
        if any((x - kx) ** 2 + (y - ky) ** 2 < kr ** 2 for kx, ky, kr in keep): continue
        s = random.uniform(0.3, 1.4)
        V.obj("Rock", [R.p_cyl((x, y, 0), (x, y, s * 0.8), s, 6, r2=s * 0.5)], mat)

def dead_tree(x, y, h=4.0):
    parts = [R.p_cyl((x, y, 0), (x, y, h), 0.18, 6)]
    for k in range(3):
        a = math.radians(random.uniform(0, 360)); z = h * random.uniform(0.5, 0.9); L = random.uniform(0.8, 1.6)
        parts.append(R.p_cyl((x, y, z), (x + L * math.cos(a), y + L * math.sin(a), z + L * 0.7), 0.08, 5))
    V.obj("DeadTree", parts, "scrap")

def gear(cx, cy, r, w, tilt_deg, teeth=16, mat="steel"):
    """a giant gear standing on edge, half buried (tilt about X)"""
    from mathutils import Matrix
    M = Matrix.Translation((cx, cy, r * 0.35)) @ Matrix.Rotation(math.radians(tilt_deg), 4, "X")
    parts = [V.xf(R.p_cyl((0, -w / 2, 0), (0, w / 2, 0), r, 24), M)]
    for k in range(teeth):
        t = 2 * math.pi * k / teeth; c, s = math.cos(t), math.sin(t)
        parts.append(V.xf(R.p_box((r * c - 0.6, -w / 2, r * s - 0.6), (r * c + 0.6, w / 2, r * s + 0.6)), M))
    V.obj("GiantGear", parts, mat)

def base(ground, smoke_y):
    sc = V.reset(); FL.Cr.MAT.clear()
    V.obj("Ground", [R.p_box((-600, -600, -0.1), (600, 900, 0))], ground)
    FL.smoke_wall(smoke_y, -500, 500, 14, 26)
    return sc

def finish(sc, name):
    cam = R.cam("C_" + name, CAM, look=LOOK, lens=LENS); cam.data.clip_end = 3000; sc.camera = cam
    FL.eevee_mats(); FL.cold_dusk(sc, ((-400, -30, -1), (400, 400, 90)), 0.004)
    F2.save(sc, name, 140.0)

def home():
    random.seed(1); sc = base("tan", 330.0)
    F2.engine(0, 70, 0.8, hot=True)
    FL.light("POINT", (0, 70, 6.0), 5000, (1.0, 0.55, 0.22), 2.0)
    for (x, y) in ((-16, 30), (18, 38)): F2.tower(x, y, r=1.2, h=3.2)
    V.obj("Paving", [R.p_cyl((0, 70, 0), (0, 70, 0.05), 34, 24)], "stone")
    rocks(20, keep=((0, 70, 36),))
    finish(sc, "strip1_home")

def outskirts():
    random.seed(2); sc = base("frost", 260.0)
    for row in range(5):                                           # dead orchard in straight rows
        for k in range(9): dead_tree(-30 + k * 3.4, 22 + row * 6.0, random.uniform(3.2, 4.4))
    V.obj("Plaza", [R.p_cyl((16, 26, 0), (16, 26, 0.12), 8, 20)], "stone")
    gear(16, 26, 4.5, 0.4, 90, teeth=14, mat="steel_lo")             # a gear plaza: gear laid flat
    for x in (-4.0, -2.2):                                         # frozen cart ruts
        V.obj("Rut", [R.p_box((x - 0.2, -5, 0.0), (x + 0.2, 80, 0.04))], "liner")
    V.obj("Canal", [R.p_box((-80, 60, -0.05), (80, 63, 0.06))], "liner")   # dry coolant canal
    rocks(14)
    finish(sc, "strip2_outskirts")

def wilds():
    random.seed(3); sc = base("dust", 190.0)
    cx, cy, rr = -6.0, 48.0, 12.0
    for i in range(8):
        a = math.radians(45 * i)
        F2.tower(cx + rr * math.cos(a), cy + rr * math.sin(a), h=random.choice((5.6, 6.0, 6.4)))
    F2.engine(cx, cy, s=0.3, hot=False)
    kx, ky = 18.0, 24.0                                            # warm crater with steam
    V.obj("CraterRim", [R.p_cyl((kx, ky, 0), (kx, ky, 0.9), 9, 16, r2=6.5)], "dust")
    V.obj("Pool", [R.p_cyl((kx, ky, 0), (kx, ky, 0.5), 6.2, 16)], "pool")
    rocks(40, keep=((cx, cy, 16), (kx, ky, 10)))
    finish(sc, "strip3_wilds")

def deep():
    random.seed(4); sc = base("steel_lo", 120.0)
    for i, (x0, y0, x1, y1, h) in enumerate(((-60, 30, -10, 90, 2.0), (12, 40, 60, 100, 3.5), (-20, 70, 30, 120, 5.0))):
        V.obj("Plateau%d" % i, [R.p_box((x0, y0, 0), (x1, y1, h))], "rock")
    for (x, y) in ((-8, 22), (10, 30)):                            # open shafts
        V.obj("ShaftLip", [R.p_cyl((x, y, 0), (x, y, 0.6), 3.4, 16)], "steel")
        V.obj("Shaft", [R.p_cyl((x, y, 0.55), (x, y, 0.62), 2.8, 16)], "liner")
    F2.tower(-4, 62, r=4.5, h=20.0)                                # a giant temple bore tower on the plateau
    rocks(18, keep=((-8, 22, 5), (10, 30, 5)))
    finish(sc, "strip4_deep")

def edge():
    random.seed(5); sc = base("frost", 60.0)
    gear(6, 34, 9.0, 1.6, 12)                                      # giant engine part, half buried
    V.obj("Rod", [R.p_cyl((-22, 26, 0.5), (-8, 44, 5.0), 1.2, 10)], "steel")
    for k in range(6):                                             # half-buried script walls
        x = -36 + k * 12; V.obj("ScriptWall", [R.p_box((x, 18 + k * 3, 0), (x + 8, 19 + k * 3, random.uniform(0.8, 2.2)))], "stone")
    rocks(22, "frost", keep=((6, 30, 10),))
    finish(sc, "strip5_edge")

if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "all"
    for k, fn in (("home", home), ("outskirts", outskirts), ("wilds", wilds), ("deep", deep), ("edge", edge)):
        if arg in (k, "all"): fn()
