# Stage-0 grey box: the Gasket (old forecourt wall) with PORT B (director 2026-12-02: one wide port per face). Art, 2026-12-02.
# v03: locked at 24 m (-12..+12 m; Systems' Z2 basins moved in to +-10..11). Width is one knob: PORT (half width, m), set with -- --port 12.5 for 25 m.
# v04: belts, sill and demo walls snapped to the game grid (tiles centred on whole metres). Piers stand outside the port, +-12..13.6 m.
# v03 also adds the GM's port detail: the four stroke dots (1-3-4-2) on each pier's port face. v02 (25 m) renders and blend are kept.
# Numbers: Level Designer - Phase 1 yard symmetric + port B.md. Port over tiles -12..+12, centred on each face = 25 m (+-12.5 m),
# so Systems' outer basin lanes (to +-12.5) stay clear. Corner (exhaust) ports stay 6 m. The pieces run +-12.5..+-45.5 = 33 m each.
# Inside the port the old footing survives as a worn, flush SILL of 1 m tiles (0.06 m): you walk over it, and walls can be built on it
# at half price (not on belt tiles), so the player narrows the port into their own funnel (demo on the south port).
# Two old piers flank each port (lore: one port with two piers; ruined, 1.6 m square, 2.4-3.4 m tall).
# Run: blender -b --factory-startup --python tools/blender/make_gasket_portb_s0.py
import bpy, math, os, sys, random
sys.path.insert(0, os.path.dirname(__file__))
import make_forecourt_s0 as FC
R, P = FC.R, FC.P
argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
PORT = float(argv[argv.index("--port") + 1]) if "--port" in argv else 12.0
FC.VER = argv[argv.index("--ver") + 1] if "--ver" in argv else "v04"; FC.GATE = PORT
N = int(round(2 * PORT))                                                  # sill tiles
HALF, HT = FC.HALF, FC.HT
R.PAL.update(fc_sill="#9C958A", fc_sill2="#857E74", pier="#B0A89C", belt_g="#3A3A3E", belt_e="#F2B226")

def sill(k, rng):
    a, b = [], []
    m = int(PORT - 0.5)                                                     # game tiles are centred on whole metres (Grid.ToWorld)
    spans = [(xc - 0.485, xc + 0.485) for xc in range(-m, m + 1)] + [(-PORT + 0.015, -m - 0.515), (m + 0.515, PORT - 0.015)]
    for x0, x1 in spans:
        part = R.p_box((x0, -HALF - 0.48, 0), (x1, -HALF + 0.48, rng.uniform(0.04, 0.07)))
        (a if rng.random() < 0.7 else b).append(part)
    R.obj("Sill_%d" % k, FC.rot(a, k), "fc_sill"); R.obj("SillWorn_%d" % k, FC.rot(b, k), "fc_sill2")

def piers(k, rng):
    parts = []
    for sx in (-1, 1):
        cx = sx * (PORT + 0.8); h = [rng.uniform(2.4, 3.4) for _ in range(4)]
        v, f = FC.quad_block(cx - 0.8, cx + 0.8, -HALF - 0.8, -HALF + 0.8, h)
        parts.append((v, f))
        parts.append(R.p_box((cx - 0.95, -HALF - 0.95, 0), (cx + 0.95, -HALF + 0.95, 0.3)))     # plinth
    R.obj("Piers_%d" % k, FC.rot(parts, k), "pier")
    dots = []                                                              # GM: stroke dots 1-3-4-2 on the port face, top to bottom
    for sx in (-1, 1):
        fx = sx * (PORT + 0.8) - sx * 0.8
        for j, n in enumerate((1, 3, 4, 2)):
            z = 2.1 - j * 0.32; r = 0.07 + 0.025 * (n == 1)
            dots.append(R.p_cyl((fx, -HALF, z), (fx - sx * 0.04, -HALF, z), r, 10))
    R.obj("PierDots_%d" % k, FC.rot(dots, k), "brass")

def demo_south():
    """belts on the basin lanes through the port; the player's walls on the sill narrow the port to a funnel"""
    bl, be = [], []
    for x in (-11.0, -10.0, 10.0, 11.0):                                   # Z2 basin lanes: fuel +-10, ore +-11 (span +-9.5..11.5)
        bl.append(R.p_box((x - 0.45, -HALF - 14, 0), (x + 0.45, -HALF + 14, 0.12)))
        for y in range(-14, 14, 2): be.append(R.p_box((x - 0.45, -HALF + y, 0.12), (x + 0.45, -HALF + y + 0.15, 0.14)))
    R.obj("Belts", bl, "belt_g"); R.obj("BeltSlats", be, "belt_e")
    w, band = [], []
    for xc in list(range(-9, -2)) + list(range(3, 10)):                       # wall tiles 3..9 each side: tiles -2..2 open = 5 m funnel
        w.append(R.p_box((xc - 0.46, -HALF - 0.4, 0.06), (xc + 0.46, -HALF + 0.4, 4.06)))
        band.append(R.p_box((xc - 0.46, -HALF - 0.42, 3.66), (xc + 0.46, -HALF + 0.42, 3.86)))
    R.obj("PlayerWalls", w, "pl_wall"); R.obj("PlayerWallBand", band, "pl_band")

if __name__ == "__main__":
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    P.workbench(bg=(0.62, 0.66, 0.72)); bpy.context.scene.display.shading.show_cavity = True
    rng = random.Random(7)
    R.obj("Ground", [R.p_box((-90, -90, -0.2), (90, 90, 0))], "fc_ground")
    FC.engine_standin()
    for k in range(4):
        for side in (-1, 1): FC.piece(k, side, rng)
        sill(k, rng); piers(k, rng)
    demo_south()
    P.driver(-1.0, -HALF + 3.0)
    c = R.cam("C_plan", (0, 0, 300), look=(0, 0, 0), ortho=108); c.data.clip_end = 3000
    FC.shot("plan", c, 1200, 1200)
    FC.shot("overview_iso", FC.iso_cam("C_over", (0, 0, 4), 150))
    FC.shot("port_iso", FC.iso_cam("C_port", (0, -HALF + 1.0, 0.5), 40))
    FC.shot("port_east_iso", FC.iso_cam("C_porte", (HALF - 1.0, 0, 0.5), 40))
    c = R.cam("C_eye", (6.0, -HALF + 12.0, 1.7), look=(-2.0, -HALF, 1.0), lens=24); c.data.clip_end = 3000
    FC.shot("eye", c)
    c = R.cam("C_dots", (-6.5, -HALF - 3.0, 2.0), look=(-PORT, -HALF, 1.7), lens=35); c.data.clip_end = 3000
    FC.shot("dots", c, 800, 600)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(FC.OUT, "PH_Gasket_portB_s0_%s.blend" % FC.VER))
