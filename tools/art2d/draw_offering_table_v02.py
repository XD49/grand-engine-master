"""Offering Table v02: 2D look sheet (v02: Inspection Port bronze from its game model; pillar lore) for GM's names batch 2 (DRAFT name; on screen "bar shelf").
Pure 2D (Pillow + numpy), no GPU. Office Art Director, 2026-12-02.
Run:  python tools/art2d/draw_offering_table_v01.py
Writes reports/board/img/Art - Offering Table v02.png (never overwrites: bump the version).
Numbers from: Systems - P2 shelf and the stair moved in (LOCKED), GM - Trays, forecourt and smoke fronts v0 §7,
Art - handover to office (bar ingot 0.35 x 0.30 x 0.70 m), Style Guide v0 palette.
"""
import math, os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, "reports", "board", "img", "Art - Offering Table v02.png")
if os.path.exists(OUT):
    sys.exit("exists, bump the version: " + OUT)

W, H = 2000, 1300
BG = (34, 34, 36)
img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
ORANGE = (242, 166, 70)
WHITE = (236, 236, 236)
GREY = (150, 150, 150)

def hx(h):
    h = h.lstrip("#"); return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))

def shade(c, k):
    return tuple(max(0, min(255, int(v * k))) for v in c)

# palette (Style Guide v0 + PROPOSED Ancient metals)
BRASS = hx("B08A48")        # PROPOSED: aged brass top, kept below "yours" yellow #F2B226
BRASS_HI = hx("D8A24A")     # Style Guide brass: burnished wear on the lip and rib tops only
BRASS_LO = hx("7A5E34")     # recess / underside
VERDI = hx("6F8A72")        # verdigris in brass recesses (thin)
IRON = hx("5C5852")         # cast iron pillars (above the 0.25 value floor)
IRON_HI = hx("7E7A72")
STONE = hx("8A8070")        # engine stone face
STONE_LO = hx("6E665A")
BAR_IRON = hx("B4B9C2")
BAR_CU = hx("D9773A")
YOURS = hx("F2B226")
GROUND = hx("7A6C5A")
DOT = hx("3E3A34")

def label(x, y, text, size=22, col=WHITE, bold=True, bg=(20, 20, 22)):
    f = F(size, bold)
    b = d.textbbox((x, y), text, font=f)
    d.rectangle((b[0] - 6, b[1] - 4, b[2] + 6, b[3] + 4), fill=bg)
    d.text((x, y), text, font=f, fill=col)

d.text((24, 16), "Offering Table v02: the bar shelf in its brass look (Ancient name DRAFT; on screen \"bar shelf\")",
       font=F(34, True), fill=ORANGE)

# ---------------- panel 1: front elevation ----------------
P1 = (20, 70, 1180, 600)
d.rectangle(P1, fill=(150, 156, 162))
label(P1[0] + 8, P1[1] + 8, "1  Front view from the factory side (1 m grid), south face", 22)
S = 92.0
ox, gy = (P1[0] + P1[2]) / 2, P1[3] - 48   # x=0, ground line

def fx(x): return ox + x * S
def fz(z): return gy - z * S

# ground
d.rectangle((P1[0], gy, P1[2], P1[3]), fill=GROUND)
for i in range(-6, 7):
    d.line((fx(i), gy, fx(i), gy + 6), fill=shade(GROUND, 0.7))
# stone face behind (step 1), up to 4.6 m in view
d.rectangle((fx(-6.2), fz(4.9), fx(6.2), gy), fill=STONE)
for z in np.arange(0.6, 4.9, 0.6):     # course lines
    d.line((fx(-6.2), fz(z), fx(6.2), fz(z)), fill=STONE_LO, width=2)
# stair slots x 4.6..6.2 (open to the sky), flights rising inward
for sgn in (-1, 1):
    a, b = sorted((fx(sgn * 4.6), fx(sgn * 6.2)))
    d.rectangle((a, fz(4.9), b, gy), fill=shade(STONE, 0.62))
    for k in range(9):
        zz = 0.2 + k * 0.42
        xx = sgn * (6.2 - k * 0.18)
        d.line((fx(xx), fz(zz), fx(sgn * 4.6), fz(zz)), fill=shade(STONE, 0.85), width=3)
# Pulpit deck edge (x +-2, top 3.9), set into the face, rail + Inspection Port hint
d.rectangle((fx(-2), fz(3.9), fx(2), fz(3.62)), fill=shade(STONE, 1.08), outline=STONE_LO)
d.rectangle((fx(-2.3), fz(4.9), fx(2.3), fz(3.9)), fill=shade(STONE, 0.55))
d.rectangle((fx(-1.2), fz(3.9), fx(1.2), fz(3.80)), fill=hx("A57A3E"))   # bronze grate edge: M_IP_Bronze (Inspection Port s0)
for x in np.arange(-2, 2.01, 0.5):
    d.line((fx(x), fz(3.9), fx(x), fz(4.9)), fill=IRON, width=3)
d.line((fx(-2), fz(4.9), fx(2), fz(4.9)), fill=IRON, width=5)
label(fx(-1.9), fz(4.75), "Pulpit deck (D-in) above", 16, WHITE, False, (60, 60, 60))
# gutter channel along the face, brass, with 3 spouts at x -3, 0, +3
gz = 1.45
d.rectangle((fx(-4.4), fz(gz + 0.16), fx(4.4), fz(gz)), fill=BRASS, outline=BRASS_LO)
d.line((fx(-4.4), fz(gz + 0.16), fx(4.4), fz(gz + 0.16)), fill=BRASS_HI, width=2)
for sx in (-3, 0, 3):
    d.polygon([(fx(sx - 0.22), fz(gz)), (fx(sx + 0.22), fz(gz)), (fx(sx + 0.12), fz(gz - 0.38)), (fx(sx - 0.12), fz(gz - 0.38))],
              fill=BRASS_LO, outline=shade(BRASS_LO, 0.7))
    # water-flow grime streak under each spout (dirt follows the architecture)
    for k in range(6):
        d.line((fx(sx - 0.1 + k * 0.04), fz(gz - 0.38), fx(sx - 0.12 + k * 0.05), fz(0.55)), fill=shade(STONE, 0.78 - k * 0.02), width=2)
# rocking gate hint at centre
d.ellipse((fx(-0.12), fz(gz + 0.36), fx(0.12), fz(gz + 0.12)), outline=BRASS_HI, width=3)
# table: top 0.5, slab 0.40..0.50, lip +0.08
d.rectangle((fx(-4.5), fz(0.50), fx(4.5), fz(0.38)), fill=BRASS, outline=BRASS_LO)
d.rectangle((fx(-4.5), fz(0.58), fx(4.5), fz(0.50)), fill=BRASS_HI)
d.line((fx(-4.5), fz(0.38), fx(4.5), fz(0.38)), fill=BRASS_LO, width=3)
# firing-order dot row 1-3-4-2 on the front edge (dots in groups)
groups = [1, 3, 4, 2]
gx0 = -1.55
for gi, n in enumerate(groups):
    cx = gx0 + gi * 1.05
    for k in range(n):
        x = cx + (k - (n - 1) / 2) * 0.17
        d.ellipse((fx(x) - 5, fz(0.44) - 5, fx(x) + 5, fz(0.44) + 5), fill=DOT)
# pillars: 4 round cast iron, tick-ring collars (PROPOSED spacing x -3.4, -1.15, 1.15, 3.4)
for px in (-3.4, -1.15, 1.15, 3.4):
    d.rectangle((fx(px - 0.22), fz(0.38), fx(px + 0.22), gy), fill=IRON)
    d.rectangle((fx(px - 0.22), fz(0.38), fx(px - 0.08), gy), fill=IRON_HI)
    for cz in (0.32, 0.06):
        d.rectangle((fx(px - 0.28), fz(cz + 0.06), fx(px + 0.28), fz(cz)), fill=IRON_HI, outline=shade(IRON, 0.8))
        for t in np.arange(-0.24, 0.25, 0.08):
            d.line((fx(px + t), fz(cz + 0.06), fx(px + t), fz(cz + 0.03)), fill=DOT)
# bars on the table (profile): any zone pile + a couple in iron/copper zones
def bar_front(x, z, col, long=False):
    w = 0.70 if long else 0.35
    d.rectangle((fx(x - w / 2), fz(z + 0.30), fx(x + w / 2), fz(z)), fill=col, outline=shade(col, 0.6))
    d.line((fx(x - w / 2), fz(z + 0.30), fx(x + w / 2), fz(z + 0.30)), fill=shade(col, 1.15))
for x in (-0.55, -0.15, 0.25, 0.65):
    bar_front(x, 0.5, BAR_IRON if x < 0.3 else BAR_CU)
for x in (-0.35, 0.05, 0.45):
    bar_front(x, 0.8, BAR_IRON if x < 0 else BAR_CU)
bar_front(-3.0, 0.5, BAR_IRON); bar_front(-2.6, 0.5, BAR_IRON); bar_front(3.0, 0.5, BAR_CU)
# dimensions
d.line((fx(-4.5), gy + 26, fx(4.5), gy + 26), fill=WHITE, width=2)
for x in (-4.5, 4.5):
    d.line((fx(x), gy + 18, fx(x), gy + 34), fill=WHITE, width=2)
label(fx(-0.5), gy + 12, "9 m", 18, WHITE, True, GROUND)
d.line((fx(4.9), fz(0.5), fx(4.9), gy), fill=WHITE, width=2)
label(fx(4.95) + 4, fz(0.42), "0.5 m top", 16, WHITE, True, (90, 90, 90))
label(fx(-5.9), fz(gz + 0.05), "brass gutter, 3 spouts", 16, WHITE, False, (90, 90, 90))
label(fx(-5.9), fz(0.95), "1-3-4-2 dot row", 16, WHITE, False, (90, 90, 90))
d.line((fx(-4.6), fz(0.85), fx(-1.7), fz(0.47)), fill=WHITE, width=1)

# ---------------- panel 2: three-quarter sketch ----------------
P2 = (1200, 70, 1980, 600)
_main_d = d
sub = Image.new("RGB", (P2[2] - P2[0], P2[3] - P2[1]), (150, 156, 162))
d = ImageDraw.Draw(sub)
S2 = 52.0
cx2, cy2 = 400, 300

def pj(x, o, z):
    # x along the face (right), o out of the face (toward the viewer), z up
    sx = cx2 + S2 * (x * 0.92 - o * 0.55)
    sy = cy2 + S2 * (x * 0.22 + o * 0.42) - S2 * z
    return (sx, sy)

def quad(pts, col, outline=None):
    d.polygon([pj(*p) for p in pts], fill=col, outline=outline)

def box(x0, x1, o0, o1, z0, z1, col, k_top=1.12, k_front=0.92, k_side=0.72, outline=None):
    # visible faces: top, front (o1), left side (x0) since the camera sits to the front-left
    quad([(x0, o0, z1), (x1, o0, z1), (x1, o1, z1), (x0, o1, z1)], shade(col, k_top), outline)
    quad([(x0, o1, z0), (x1, o1, z0), (x1, o1, z1), (x0, o1, z1)], shade(col, k_front), outline)
    quad([(x0, o0, z0), (x0, o1, z0), (x0, o1, z1), (x0, o0, z1)], shade(col, k_side), outline)

# ground plate
quad([(-7, -0.5, 0), (7, -0.5, 0), (7, 4.5, 0), (-7, 4.5, 0)], GROUND)
# face: stone wall o -1..0 up to 3.5 (cut low so the table reads)
box(-7, 7, -1.2, 0, 0, 3.3, STONE, k_top=1.0, k_front=0.95)
for z in np.arange(0.55, 3.3, 0.55):
    d.line((pj(-7, 0, z), pj(7, 0, z)), fill=STONE_LO, width=1)
# stair slot dark on the left
quad([(-6.2, 0, 0), (-4.6, 0, 0), (-4.6, 0, 3.3), (-6.2, 0, 3.3)], shade(STONE, 0.55))
# gutter + spouts on the face
box(-4.4, 4.4, 0, 0.22, 1.40, 1.56, BRASS)
for sx in (-3, 0, 3):
    quad([(sx - 0.15, 0.22, 1.42), (sx + 0.15, 0.22, 1.42), (sx + 0.1, 0.55, 1.12), (sx - 0.1, 0.55, 1.12)], BRASS_LO)
# pillars (octagonal hint as boxes) behind the top, under it
for px in (-3.4, -1.15, 1.15, 3.4):
    box(px - 0.2, px + 0.2, 0.8, 1.2, 0, 0.40, IRON)
    box(px - 0.26, px + 0.26, 0.74, 1.26, 0.04, 0.10, IRON_HI)
# table slab + lip
box(-4.5, 4.5, 0, 2, 0.40, 0.50, BRASS)
# inner field slightly darker (worn sheen in the middle, darker at the rims = grime follows use)
quad([(-4.38, 0.12, 0.505), (4.38, 0.12, 0.505), (4.38, 1.88, 0.505), (-4.38, 1.88, 0.505)], shade(BRASS, 1.0))
quad([(-1.4, 0.4, 0.507), (1.4, 0.4, 0.507), (1.4, 1.6, 0.507), (-1.4, 1.6, 0.507)], shade(BRASS, 1.16))
# lip (front + left)
box(-4.5, 4.5, 1.9, 2.0, 0.50, 0.58, BRASS_HI, k_top=1.0)
box(-4.5, -4.4, 0, 2, 0.50, 0.58, BRASS_HI, k_top=1.0)
# ribs at x +-1.5, plus-profile ends
for rx in (-1.5, 1.5):
    box(rx - 0.04, rx + 0.04, 0.1, 1.9, 0.50, 0.57, BRASS_HI, k_top=1.05)
    p = pj(rx, 1.9, 0.6)
    d.line((p[0] - 7, p[1], p[0] + 7, p[1]), fill=BRASS_HI, width=3)
    d.line((p[0], p[1] - 7, p[0], p[1] + 7), fill=BRASS_HI, width=3)
# zone marks: dot (iron), big plus (any), two dots (copper)
def mark_dot(x, o, n):
    for k in range(n):
        p = pj(x + (k - (n - 1) / 2) * 0.3, o, 0.51)
        d.ellipse((p[0] - 5, p[1] - 3, p[0] + 5, p[1] + 3), fill=DOT)
mark_dot(-3.0, 1.55, 1)
mark_dot(3.0, 1.55, 2)
p = pj(0, 1.55, 0.51)
d.line((p[0] - 14, p[1], p[0] + 14, p[1]), fill=DOT, width=4)
d.line((p[0] + 3, p[1] - 8, p[0] - 3, p[1] + 8), fill=DOT, width=4)
# bars (ingots 0.35 x 0.30 x 0.70, lying across the table)
def ingot(x, o, z, col):
    box(x - 0.175, x + 0.175, o - 0.35, o + 0.35, z, z + 0.28, col, k_top=1.1, k_front=0.85, k_side=0.7)
for (x, o, z, c) in [(-0.6, 0.6, 0.5, BAR_IRON), (-0.2, 0.6, 0.5, BAR_IRON), (0.2, 0.6, 0.5, BAR_CU), (0.6, 0.6, 0.5, BAR_CU),
                     (-0.4, 0.6, 0.78, BAR_IRON), (0.0, 0.6, 0.78, BAR_CU), (0.4, 0.6, 0.78, BAR_IRON),
                     (-3.2, 1.1, 0.5, BAR_IRON), (-2.8, 1.1, 0.5, BAR_IRON), (3.0, 1.1, 0.5, BAR_CU)]:
    ingot(x, o, z, c)
# front dot row on the lip
for gi, n in enumerate([1, 3, 4, 2]):
    cx = -1.55 + gi * 1.05
    for k in range(n):
        p = pj(cx + (k - (n - 1) / 2) * 0.17, 2.0, 0.45)
        d.ellipse((p[0] - 3, p[1] - 3, p[0] + 3, p[1] + 3), fill=DOT)
label(8, 8, "2  Three-quarter view (factory camera side)", 22)
label(12, P2[3] - P2[1] - 70, "Brass top on 4 low round cast-iron pillars; lip 8 cm; ribs no taller than the lip.", 17, WHITE, False)
label(12, P2[3] - P2[1] - 40, "Bars lie across the table and spread along it; the pile shows how many are there.", 17, WHITE, False)
img.paste(sub, (P2[0], P2[1]))
d = _main_d

# ---------------- panel 3: plan ----------------
P3 = (20, 620, 1180, 1010)
d.rectangle(P3, fill=(150, 156, 162))
label(P3[0] + 8, P3[1] + 8, "3  Plan from above (face at the top), zones and pick tiles (Systems, LOCKED)", 22)
S3 = 78.0
ox3, oy3 = (P3[0] + P3[2]) / 2, P3[1] + 105

def px3(x): return ox3 + x * S3
def po3(o): return oy3 + o * S3

d.rectangle((P3[0], P3[1] + 40, P3[2], po3(0)), fill=STONE)
label(P3[0] + 12, P3[1] + 52, "engine face", 15, WHITE, False, shade(STONE, 0.7))
# pick tiles: front row 2, x -4..+4 ; sides column +-5 rows 0-1
for x in range(-4, 5):
    d.rectangle((px3(x - 0.5) + 3, po3(2) + 3, px3(x + 0.5) - 3, po3(3) - 3), outline=YOURS, width=2)
for sx in (-5, 5):
    for r in (0, 1):
        d.rectangle((px3(sx - 0.5) + 3, po3(r) + 3, px3(sx + 0.5) - 3, po3(r + 1) - 3), outline=YOURS, width=2)
label(px3(5.6), po3(2.25), "13 pick tiles", 15, YOURS, True, (90, 90, 90))
# table
zone_cols = [shade(BRASS, 0.96), shade(BRASS, 1.1), shade(BRASS, 0.96)]
for zi, (a, b) in enumerate([(-4.5, -1.5), (-1.5, 1.5), (1.5, 4.5)]):
    d.rectangle((px3(a), po3(0), px3(b), po3(2)), fill=zone_cols[zi])
d.rectangle((px3(-4.5), po3(0), px3(4.5), po3(2)), outline=BRASS_HI, width=6)
for rx in (-1.5, 1.5):
    d.line((px3(rx), po3(0.08), px3(rx), po3(1.92)), fill=BRASS_HI, width=5)
    for o in (0.08, 1.92):
        d.line((px3(rx) - 8, po3(o), px3(rx) + 8, po3(o)), fill=BRASS_HI, width=4)
# spouts at back edge
for sx in (-3, 0, 3):
    d.polygon([(px3(sx - 0.2), po3(0)), (px3(sx + 0.2), po3(0)), (px3(sx + 0.1), po3(0.3)), (px3(sx - 0.1), po3(0.3))], fill=BRASS_LO)
# marks
d.ellipse((px3(-3) - 7, po3(1.3) - 7, px3(-3) + 7, po3(1.3) + 7), fill=DOT)
for k in (-1, 1):
    d.ellipse((px3(3 + k * 0.2) - 7, po3(1.3) - 7, px3(3 + k * 0.2) + 7, po3(1.3) + 7), fill=DOT)
d.line((px3(-0.35), po3(1.3), px3(0.35), po3(1.3)), fill=DOT, width=7)
d.line((px3(0), po3(1.0), px3(0), po3(1.6)), fill=DOT, width=7)
for (zx, name) in ((-3, "iron  (1 dot)"), (0, "any  (big plus)"), (3, "copper  (2 dots)")):
    f = F(18, True); w = d.textlength(name, font=f)
    d.text((px3(zx) - w / 2, po3(0.45)), name, font=f, fill=(40, 34, 26))
# pillars dashed under
for px in (-3.4, -1.15, 1.15, 3.4):
    d.ellipse((px3(px) - 17, po3(1) - 17, px3(px) + 17, po3(1) + 17), outline=IRON, width=3)
label(P3[0] + 12, P3[3] - 34, "Grid 1 m. Shelf x -4.5..+4.5, o 0..2. Spouts at x -3, 0, +3. Pillar circles dashed under the top (one row, GM ok).", 16, WHITE, False)

# ---------------- panel 4: materials + notes ----------------
P4 = (1200, 620, 1980, 1280)
d.rectangle(P4, fill=(44, 44, 48))
label(P4[0] + 8, P4[1] + 8, "4  Materials (PS2 level B, \"between\" grime)", 22)

def swatch(x, y, col, name, note):
    rng = np.random.default_rng(abs(hash(name)) % 2**32)
    a = np.ones((70, 110, 3)) * np.array(col)
    a += rng.normal(0, 7, (70, 110, 1))           # low-res photo grain, not noise over the base
    a[-10:] *= 0.85                               # grime gathers low
    tile = Image.fromarray(np.clip(a, 0, 255).astype("uint8")).resize((110, 70), Image.NEAREST)
    img.paste(tile, (x, y))
    d.rectangle((x, y, x + 110, y + 70), outline=(20, 20, 20))
    d.text((x + 122, y + 6), name, font=F(18, True), fill=WHITE)
    d.text((x + 122, y + 32), note, font=F(15), fill=GREY)

sx0, sy0 = P4[0] + 20, P4[1] + 50
rows = [
    (BRASS, "Aged brass #B08A48 (PROPOSED)", "table top, gutter; darker than \"yours\" #F2B226"),
    (BRASS_HI, "Burnished brass #D8A24A", "only where hands and bars rub: lip, rib tops"),
    (VERDI, "Verdigris #6F8A72", "thin, in the rib roots and under the spouts"),
    (IRON, "Cast iron #5C5852", "pillars and tick-ring collars (above the 0.25 floor)"),
    (STONE, "Engine stone #8A8070", "the face; water streaks run down from each spout"),
]
for i, (c, n, t) in enumerate(rows):
    swatch(sx0, sy0 + i * 84, c, n, t)
# yours-yellow check strip
yy = sy0 + 5 * 84 + 4
d.text((sx0, yy), "Check: brass must never read as \"yours\" yellow", font=F(18, True), fill=ORANGE)
for i, (c, n) in enumerate([(YOURS, "yours"), (BRASS_HI, "burnished"), (BRASS, "aged brass"), (BAR_IRON, "iron bar"), (BAR_CU, "copper bar")]):
    d.rectangle((sx0 + i * 148, yy + 30, sx0 + i * 148 + 132, yy + 72), fill=c)
    d.text((sx0 + i * 148, yy + 78), n, font=F(15), fill=GREY)

# notes along the bottom left
N = (20, 1030, 1180, 1280)
d.rectangle(N, fill=(44, 44, 48))
notes = [
    ("Lore (GM DRAFT):", "\"The god takes at the Intake Basins and lays its gift on the Table.\" Every bar passes under the Master's feet."),
    ("Game function (LOCKED):", "9x2 P2 shelf; bars drop here, pile shows the count (cap 14 per zone), picked by inserter or by hand."),
    ("Locked:", "the shelf, its size, zones iron / any / copper with low brass ribs, 13 picks. Name stays DRAFT until the card."),
    ("PROPOSED here:", "aged-brass value, verdigris, grime streaks. Pillars in one row = one arm's 4 inline cylinders (GM ok)."),
    ("GAP:", "sys-bar-landing says bars drop from a mouth on the factory side; outline v13 has mouth holes at x +-3;"),
    ("", "GM's gutter has 3 spouts (-3, 0, +3). The LD + Systems set the mouth; this sheet shows the look only."),
    ("Next:", "stage 0 model + Eevee sheet once the GPU is cleared (script first, not run)."),
]
y = N[1] + 14
for k, t in notes:
    if k:
        d.text((N[0] + 14, y), k, font=F(17, True), fill=ORANGE)
    d.text((N[0] + 240, y), t, font=F(17), fill=WHITE)
    y += 34

d.text((24, H - 0 - 26), "", font=F(12), fill=GREY)
img.save(OUT)
print("wrote", OUT)
