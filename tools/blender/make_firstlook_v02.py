# Universe first look v02 (work list #18/#22). Art Director with the Grand Mechanist, 2026-12-01.
# The v01 grey boxes (make_firstlook.py) with the GM's 8 lore fixes, plus a DEPTH render of each view so the SDXL
# ControlNet locks our shapes (v01 paint-overs drifted: Siphons became other animals, the engine read as a fortress).
#   Home:  the engine as an ENGINE: a plus of 4 long straight blocks, a row of 4 cylinder heads along each top, glowing
#          mouths along the sides, spoked flywheels with barring holes; round domed shrines; the smoke wall, no mountains;
#          tan-grey ground (rust-red enemies must stand out). A lit dot row over one shrine door.
#   Wilds: camera raised so the ring and its empty centre show; a dead small engine in the centre; flat piston-crown
#          domes with groove bands (no finials); the nest on a crater rim over a burst cylinder, dark pool.
# Names: the base machine is the Grand Engine (rename pending the director). Test scenes only, not culture designs.
# Run: blender -b --factory-startup --python tools/blender/make_firstlook_v02.py -- <wilds|home|night|all>
# Output: ArtSource/Concept/FirstLook/FL_<scene>_{grey,depth}_v02.png + .blend (never overwritten)
import bpy, math, os, sys, random
from mathutils import Vector, Matrix
sys.path.insert(0, os.path.dirname(__file__))
import make_firstlook as FL
V, R, Cr, P = FL.V, FL.R, FL.Cr, FL.P

VER = "v02"
OUT = FL.OUT
V.PAL.update(tan="#9A9283", heat="#FF7A2E")

def new_objs(fn, *a, **k):
    before = set(bpy.context.scene.objects); fn(*a, **k)
    return [o for o in bpy.context.scene.objects if o not in before]

def tower(x, y, r=1.3, h=6.0, lit=False):
    """bore tower: temple_A body, but a flat piston-crown cap (no finial) over 3 groove bands"""
    FL.LIT[0] = lit
    objs = new_objs(V.temple_A, x, y, r=r, h=h, marks=True, throws=False)
    FL.LIT[0] = False
    for o in objs:
        if o.name.startswith("Crown"): bpy.data.objects.remove(o, do_unlink=True)
    V.obj("Crown", [R.p_cyl((x, y, h), (x, y, h + 0.35), r + 0.2, 12),
                    R.p_cyl((x, y, h + 0.35), (x, y, h + 0.6), r + 0.2, 12, r2=r * 0.85)], "steel")

def big_dots(x, y, face_deg, z, s=1.8):
    FL.LIT[0] = True
    M = V.m_surface((x, y, z), face_deg + 90); V.place(V.sym_dots(s), M)
    FL.LIT[0] = False

def engine(cx, cy, s=1.0, hot=True):
    """the Grand Engine stand-in: 4 straight-4 blocks in a plus, heads on top, mouths on the sides, flywheels outside"""
    for a in (0, 90, 180, 270):
        M = Matrix.Translation((cx, cy, 0)) @ Matrix.Rotation(math.radians(a), 4, "Z") @ Matrix.Scale(s, 4)
        V.obj("Block", [V.xf(R.p_box((3.0, -2.2, 0), (17.0, 2.2, 4.6)), M),
                        V.xf(R.p_box((2.6, -2.6, 0), (17.4, 2.6, 0.8)), M)], "steel")              # block on its sump rail
        for i in range(4):                                                                      # a row of 4 heads
            px = 5.0 + i * 3.4
            V.obj("Head", [V.xf(R.p_box((px - 1.3, -1.6, 4.6), (px + 1.3, 1.6, 5.8)), M),
                           V.xf(R.p_cyl((px, 0, 5.8), (px, 0, 6.3), 1.0, 10, r2=0.8), M)], "steel_lo")
            for sd in (-1, 1):                                                                  # glowing mouths
                V.obj("Mouth", [V.xf(R.p_box((px - 0.7, sd * 2.2 - 0.12, 1.6), (px + 0.7, sd * 2.2 + 0.12, 2.6)), M)],
                      "glow" if hot else "liner")
        fx = 18.6                                                                               # spoked flywheel
        V.obj("FlyRim", [V.xf(R.p_cyl((fx, 0, 4.2), (fx + 0.8, 0, 4.2), 4.0, 24), M)], "steel")
        V.obj("FlyHub", [V.xf(R.p_cyl((fx - 0.2, 0, 4.2), (fx + 1.0, 0, 4.2), 0.8, 10), M)], "steel_lo")
        sp = []
        for k in range(6):
            t = math.radians(30 + 60 * k)
            sp.append(V.xf(R.p_cyl((fx + 0.4, 0, 4.2), (fx + 0.4, 3.4 * math.cos(t), 4.2 + 3.4 * math.sin(t)), 0.28, 6), M))
        V.obj("Spokes", sp, "steel")
        holes = []
        for k in range(16):                                                                     # barring holes in the rim
            t = 2 * math.pi * k / 16; yy, zz = 3.75 * math.cos(t), 4.2 + 3.75 * math.sin(t)
            holes.append(V.xf(R.p_box((fx + 0.78, yy - 0.14, zz - 0.14), (fx + 0.86, yy + 0.14, zz + 0.14)), M))
        V.obj("BarHoles", holes, "liner")
        Mt = Matrix.Translation((cx, cy, 0)) @ Matrix.Rotation(math.radians(a + 45), 4, "Z") @ Matrix.Scale(s, 4)
        V.obj("Stack", [V.xf(R.p_cyl((7.0, 0, 0), (7.0, 0, 13.0), 1.0, 10), Mt)], "steel_lo")      # exhaust stack
        V.obj("FlameLip", [V.xf(R.p_cyl((7.0, 0, 13.0), (7.0, 0, 13.6), 1.2, 10), Mt)], "glow" if hot else "steel")
    V.obj("Hub", [R.p_cyl((cx, cy, 0), (cx, cy, 5.0 * s), 3.2 * s, 16)], "steel")
    V.obj("Pit", [R.p_cyl((cx, cy, 5.0 * s), (cx, cy, 5.3 * s), 2.2 * s, 16)], "glow" if hot else "liner")

def depth(sc, far):
    """mist pass, inverted: near = white, far = black, for the depth ControlNet"""
    sc.view_layers[0].use_pass_mist = True
    w = sc.world; w.mist_settings.start = 0.5; w.mist_settings.depth = far; w.mist_settings.falloff = "LINEAR"
    tree = bpy.data.node_groups.new("Depth", "CompositorNodeTree"); sc.compositing_node_group = tree
    N, L = tree.nodes, tree.links
    rl = N.new("CompositorNodeRLayers"); inv = N.new("CompositorNodeInvert")
    L.new(rl.outputs["Mist"], inv.inputs["Color"])
    tree.interface.new_socket("Image", in_out="OUTPUT", socket_type="NodeSocketColor")
    out = N.new("NodeGroupOutput"); L.new(inv.outputs[0], out.inputs[0])
    sc.render.use_compositing = True

def save(sc, name, far):
    p = os.path.join(OUT, "FL_%s_grey_%s.png" % (name, VER))
    if os.path.exists(p): print("EXISTS", p)
    else: sc.render.filepath = p; bpy.ops.render.render(write_still=True); print("WROTE", p)
    V.save_blend(os.path.join(OUT, "FL_%s_%s.blend" % (name, VER)))
    d = os.path.join(OUT, "FL_%s_depth_%s.png" % (name, VER))
    if os.path.exists(d): print("EXISTS", d); return
    depth(sc, far); sc.render.filepath = d; bpy.ops.render.render(write_still=True); print("WROTE", d)

# =====================================================================
def wilds():
    sc = V.reset(); Cr.MAT.clear(); random.seed(81)
    V.obj("Ground", [R.p_box((-600, -600, -0.1), (600, 900, 0))], "frost")
    cx, cy, rr = 2.0, 36.0, 14.0
    for i in range(8):
        a = math.radians(100 + 45 * i)
        x, y = cx + rr * math.cos(a), cy + rr * math.sin(a)
        if i == 5:                                            # the broken tower: stump, top lying beside it
            V.obj("Stump", [R.p_cyl((x, y, 0), (x, y, 0.5), 2.7, 12), R.p_cyl((x, y, 0.5), (x, y, 2.6), 1.3, 12)], "stone")
            bx, by = x + 3.5, y - 2.0
            V.obj("FallenTop", [R.p_cyl((bx, by, 1.3), (bx + 3.6, by - 1.5, 1.3), 1.3, 12)], "stone")
            continue
        tower(x, y, h=random.choice((5.6, 6.0, 6.4)), lit=(i == 2))
    big_dots(cx + rr * math.cos(math.radians(280)), cy + rr * math.sin(math.radians(280)) - 1.32, 270, 4.6)
    engine(cx, cy, s=0.32, hot=False)                         # the dead small engine in the empty centre
    kx, ky, kr = 24.0, 22.0, 8.0                              # crater, dark pool, a burst cylinder in it
    V.obj("CraterRim", [R.p_cyl((kx, ky, 0), (kx, ky, 0.9), kr + 3.0, 16, r2=kr)], "dust")
    V.obj("Pool", [R.p_cyl((kx, ky, 0.0), (kx, ky, 0.5), kr - 0.3, 16)], "pool")
    burst = []
    for k in range(12):
        if k in (3, 4, 5): continue                            # the burst gap
        t = 2 * math.pi * k / 12
        burst.append(R.p_box((kx + 3.0 * math.cos(t) - 0.4, ky + 3.0 * math.sin(t) - 0.4, 0), (kx + 3.0 * math.cos(t) + 0.4, ky + 3.0 * math.sin(t) + 0.4, random.uniform(1.2, 3.0))))
    V.obj("BurstCyl", burst, "steel_lo")
    nx, ny = kx - 7.2, ky - 6.8                               # the nest on the rim
    FL.scrap_heap(nx, ny, 70, 3.2, 2.6)
    V.obj("NestGlow", [R.p_cyl((nx, ny, 0.6), (nx, ny, 1.8), 1.2, 8, r2=0.6)], "glow")
    FL.light("POINT", (nx, ny, 2.2), 900, (1.0, 0.5, 0.2), 1.0)
    for (x, y, yaw) in ((12.0, 12.0, 120), (9.0, 16.5, 150), (14.5, 9.0, 100)):
        FL.siphon(x, y, yaw, s=1.6)                           # a little bigger so they hold their shape
    for i in range(36):
        x, y = random.uniform(-45, 50), random.uniform(3, 80)
        if (x - cx) ** 2 + (y - cy) ** 2 < 18 ** 2 or (x - kx) ** 2 + (y - ky) ** 2 < 12 ** 2: continue
        s = random.uniform(0.3, 1.3)
        V.obj("Rock", [R.p_cyl((x, y, 0), (x, y, s * 0.8), s, 6, r2=s * 0.5)], "rock")
    FL.smoke_wall(190.0, -400, 400, 12, 22)
    cam = R.cam("C_wilds", (-6.0, -10.0, 10.0), look=(4.0, 34.0, 0.0), lens=24); cam.data.clip_end = 3000
    sc.camera = cam
    FL.eevee_mats(); FL.cold_dusk(sc, ((-400, -30, -1), (400, 400, 90)), 0.0045)
    save(sc, "wilds", 70.0)

def home(name="home", hot=True):
    sc = V.reset(); Cr.MAT.clear(); random.seed(18)
    V.obj("Ground", [R.p_box((-600, -600, -0.2), (600, 900, 0))], "tan")
    engine(0, 0, 1.0, hot)
    P.C.clear(); P.C.update(P.DRAFT)
    def at(r, x, y, yaw=0.0, z=0.0): r.location = (x, y, z); r.rotation_euler = (0, 0, math.radians(yaw))
    d, _ = FL.B.drill(2); at(d, 30, -30, 0, 0.5)
    for k in range(8):
        V.obj("Belt", [R.p_box((31.5 + k - 0.5, -30.46, 0), (31.5 + k + 0.5, -29.54, 0.12))], "steel_lo")
    for x in (36.0, 38.2):
        s, _ = FL.B.smelter(); at(s, x, -28.0, 180)
    V.obj("Chest", [R.p_box((33.0, -33.0, 0), (34.0, -32.2, 0.7))], "scrap")
    if hot: FL.light("POINT", (37, -27, 1.2), 120, (1.0, 0.5, 0.2), 0.3)
    for (x, y) in ((-30, -22), (32, 12), (-24, 30)):          # round domed shrines (style A)
        tower(x, y, r=1.2, h=3.2)
    if hot: big_dots(32, 12 - 1.18, 270, 2.6, 1.4)              # one large lit dot row over a shrine door
    V.obj("CraterRim", [R.p_cyl((-50, 80, 0), (-50, 80, 1.2), 16, 16, r2=12)], "dust")
    V.obj("Pool", [R.p_cyl((-50, 80, 0), (-50, 80, 0.7), 11.7, 16)], "pool")
    FL.smoke_wall(330.0, -600, 600, 18, 34)                  # the Last Exhaust, no mountains
    P.player(2.0, -20.5, face=0)
    if hot:
        FL.light("POINT", (0, 0, 7.0), 6000, (1.0, 0.55, 0.22), 2.0)
        for dg in (0, 90, 180, 270):
            Rz = Matrix.Rotation(math.radians(dg), 4, "Z")
            FL.light("POINT", tuple(Rz @ Vector((10.0, -3.5, 2.2))), 500, (1.0, 0.5, 0.2), 1.0)
            FL.light("POINT", tuple(Rz @ Vector((10.0, 3.5, 2.2))), 500, (1.0, 0.5, 0.2), 1.0)
    cam = R.cam("C_home", (44.0, -56.0, 16.0), look=(-2.0, 4.0, 3.0), lens=28); cam.data.clip_end = 3000
    sc.camera = cam
    FL.eevee_mats(); FL.cold_dusk(sc, ((-500, -200, -1), (500, 500, 120)), 0.0035)
    save(sc, name, 160.0)

if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "all"
    if arg in ("wilds", "all"): wilds()
    if arg in ("home", "all"): home()
    if arg in ("night", "all"): home("home_stalled", hot=False)
