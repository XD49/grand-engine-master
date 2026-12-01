# Stage-0 grey box: the old forecourt wall (Level Designer, ld-start-area locked 2026-12-02, symmetric on every face).
# Art, 2026-12-02. A square court centred on the Grand Engine: wall centre line 25 m out from each 1.5x face (faces at +-23.5 m),
# so the square is 97 x 97 m (+-48.5 m). Gaps: a centre gate 8 m wide on each face, a 6 m opening at each corner (the last 3 m
# of each side). 8 straight pieces of 41.5 m. Section: ruined foundation 0.6 m high, 1 m thick, on a low footing.
# Modular: 1 m tiles (one block per tile, a 3 cm joint between them) so the player's 4 m wall reads as sitting on a tile.
# Ruin: uneven sloped tops (0.42-0.6 m), some broken low (0.2-0.35 m stubs, "fallen out", no new gaps), fallen blocks
# outside the court (never inside: nothing within 1 m of the foundation on the court side).
# Run: blender -b --factory-startup --python tools/blender/make_forecourt_s0.py
import bpy, math, os, sys, random
from mathutils import Vector
sys.path.insert(0, os.path.dirname(__file__))
import make_playtest1 as P
R = P.R
VER = "v01"
OUT = os.path.join(R.ROOT, "ArtSource", "Environment", "Forecourt")
RD = os.path.join(OUT, "renders"); os.makedirs(RD, exist_ok=True)
R.PAL.update(fc_stone="#C4BCB0", fc_broken="#A8A096", fc_foot="#8E877D", fc_fallen="#9A9288", fc_ground="#6F6A62",
             eng="#B8B0A4", eng2="#A0988C", pl_wall="#6B6E78", pl_band="#F2B226", court="#5A5856", mark="#E8D070")
HALF, FACE, GATE, CORNER, TH, HT = 48.5, 23.5, 4.0, 3.0, 1.0, 0.6

def quad_block(x0, x1, y0, y1, zt):
    """box whose four top corners have their own heights (a broken, sloped top)"""
    v = [(x0, y0, 0), (x1, y0, 0), (x1, y1, 0), (x0, y1, 0), (x0, y0, zt[0]), (x1, y0, zt[1]), (x1, y1, zt[2]), (x0, y1, zt[3])]
    return v, [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]

def rot(parts, k):
    """rotate parts by k x 90 degrees about Z (k=0 south face, 1 east, 2 north, 3 west)"""
    c, s = [(1, 0), (0, 1), (-1, 0), (0, -1)][k]
    return [([(x * c - y * s, x * s + y * c, z) for x, y, z in v], f) for v, f in parts]

def piece(k, side, rng):
    """one straight piece on face k; side -1 = west half of the south face (before rotation), +1 = east half"""
    a0, a1 = (-HALF + CORNER, -GATE) if side < 0 else (GATE, HALF - CORNER)
    y0, y1 = -HALF - TH / 2, -HALF + TH / 2
    J = 0.015
    good, broke, low, foot, fallen = [], [], [], [], []
    foot.append(R.p_box((a0 - 0.05, y0 - 0.12, -0.02), (a1 + 0.05, y1 + 0.12, 0.1)))
    n = int(round(a1 - a0))
    for i in range(n):
        x0, x1 = a0 + i + J, a0 + i + 1 - J
        r = rng.random()
        if r < 0.1:                                                     # fallen out: a low stub stays, the block lies outside
            h = rng.uniform(0.18, 0.32); low.append(quad_block(x0, x1, y0 + J, y1 - J, [h + rng.uniform(-0.05, 0.05) for _ in range(4)]))
            fx, fy = (x0 + x1) / 2 + rng.uniform(-0.6, 0.6), y0 - rng.uniform(1.4, 2.6)
            a = rng.uniform(0, math.pi)
            fallen.append(([(fx + dx * math.cos(a) - dy * math.sin(a), fy + dx * math.sin(a) + dy * math.cos(a), z)
                            for dx, dy, z in [(-0.5, -0.3, 0), (0.5, -0.3, 0), (0.5, 0.3, 0), (-0.5, 0.3, 0),
                                              (-0.5, -0.3, 0.45), (0.5, -0.3, 0.45), (0.5, 0.3, 0.45), (-0.5, 0.3, 0.45)]],
                           [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]))
        elif r < 0.35:                                                  # broken top: sloped, chipped
            zt = [rng.uniform(0.38, 0.58) for _ in range(4)]; broke.append(quad_block(x0, x1, y0 + J, y1 - J, zt))
        else:                                                           # whole: flat bed a wall can sit on
            zt = [HT + rng.uniform(-0.02, 0.0)] * 4; good.append(quad_block(x0, x1, y0 + J, y1 - J, zt))
    for _ in range(int(n * 0.12)):                                      # rubble chips, outside only
        cx, cy = rng.uniform(a0, a1), y0 - rng.uniform(1.2, 3.5); s = rng.uniform(0.12, 0.3)
        fallen.append(R.p_box((cx - s, cy - s, 0), (cx + s, cy + s, s * 1.2)))
    out = []
    for nm, parts, key in (("Whole", good, "fc_stone"), ("Broken", broke, "fc_broken"), ("Stub", low, "fc_broken"),
                           ("Footing", foot, "fc_foot"), ("Fallen", fallen, "fc_fallen")):
        if parts: out.append(R.obj("FC_%s_%d%s" % (nm, k, "W" if side < 0 else "E"), rot(parts, k), key))
    return out

def engine_standin():
    """stepped 1.5x engine footprint (47 m) as a plain grey stand-in; only to show the court's scale"""
    parts = []
    for i, w in enumerate((23.5, 19.5, 15.5, 11.5)):
        parts.append(R.p_box((-w, -w, i * 3.9), (w, w, (i + 1) * 3.9)))
    R.obj("EngineStandIn", parts, "eng")
    R.obj("EngineTip", [R.p_cyl((0, 0, 15.6), (0, 0, 24), 6, 4, r2=0.5)], "eng2")

def player_walls(n=5):
    """demo: the player's 4 m wall built tile by tile on the foundation (south face, east of the gate)"""
    parts, band = [], []
    for i in range(n):
        x0 = GATE + 2 + i
        parts.append(R.p_box((x0 + 0.04, -HALF - 0.4, HT), (x0 + 0.96, -HALF + 0.4, HT + 4.0)))
        band.append(R.p_box((x0 + 0.04, -HALF - 0.42, HT + 3.6), (x0 + 0.96, -HALF + 0.42, HT + 3.8)))
    R.obj("PlayerWallDemo", parts, "pl_wall"); R.obj("PlayerWallBand", band, "pl_band")

def iso_cam(name, tgt, ortho, yaw=45):
    p, yw = math.radians(35), math.radians(yaw)
    d = Vector((math.cos(p) * math.sin(yw), math.cos(p) * math.cos(yw), -math.sin(p)))
    c = R.cam(name, tuple(Vector(tgt) - d * 400), look=tgt, ortho=ortho); c.data.clip_end = 3000; return c

def shot(name, cam, w=1600, h=900):
    sc = bpy.context.scene; sc.camera = cam; sc.render.resolution_x, sc.render.resolution_y = w, h
    sc.render.filepath = os.path.join(RD, "FC_%s_%s.png" % (name, VER)); bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)

if __name__ == "__main__":
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    P.workbench(bg=(0.62, 0.66, 0.72)); bpy.context.scene.display.shading.show_cavity = True
    rng = random.Random(7)
    R.obj("Ground", [R.p_box((-90, -90, -0.2), (90, 90, 0))], "fc_ground")
    engine_standin()
    for k in range(4):
        for side in (-1, 1): piece(k, side, rng)
    player_walls()
    P.driver(GATE + 0.5, -HALF + 3.0)
    # renders
    c = R.cam("C_plan", (0, 0, 300), look=(0, 0, 0), ortho=108); c.data.clip_end = 3000
    shot("plan", c, 1200, 1200)
    shot("overview_iso", iso_cam("C_over", (0, 0, 4), 150))
    shot("gate_iso", iso_cam("C_gate", (3.0, -HALF + 2.0, 0.5), 26))
    shot("corner_iso", iso_cam("C_corner", (HALF - 4.0, -HALF + 2.0, 0.5), 26))
    c = R.cam("C_eye", (GATE + 9.0, -HALF + 7.5, 1.7), look=(GATE + 3.5, -HALF, 0.9), lens=28); c.data.clip_end = 3000
    shot("eye", c)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "PH_Forecourt_s0_%s.blend" % VER))
