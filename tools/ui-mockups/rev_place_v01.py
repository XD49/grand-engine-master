"""Revving: where does the rev gauge go? Placement options A-E on the REAL REV view (6 Dec, director: "Design options!",
"The rev gauge should not block the engine. Now it's blocking the flywheel.")
Base = the clean plate from Coder 1: reports/playtest/2026-12-06_02-52_rev_view_clean.png (2048x960, no HUD).
The camera is the locked REV section view; nothing here moves or redraws it.
Only the Lead's 4 keeps are drawn: 1 rev gauge (needle, shift window, shift lights, gear inside), 2 heat (quiet until near red),
3 bars if shipped now (one number + an ingot icon), 4 fuel left (one thin tube, no number).
No gauge covers an engine part (engine block/pistons/crank, flywheel, the Master): see the zones sheet.
Run: python rev_place_v01.py -> reports/explore/ui/UI - Rev gauge placement v01 - *.png"""
import math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
import look_v04 as L
from look_v04 import DST, fd, fb, engr, INK, BONE, BONE_D, AMB, sprite, put_round, digits, raw
import look_v04_kit as K
import rev_real_v01 as R

ROOT = os.path.normpath(os.path.join(os.path.dirname(__file__), "..", ".."))
CLEAN = os.path.join(ROOT, "reports", "playtest", "2026-12-06_02-52_rev_view_clean.png")
HUD = os.path.join(ROOT, "reports", "playtest", "2026-12-06_02-52_rev_view_hud.png")
W, H = 2048, 960
R.CW, R.CH = W, H
G = L.V3.G

# keep-out (engine parts) and free areas, on the 2048x960 clean plate
ENGINE = [(250, 912), (322, 160), (410, 160), (414, 74), (1086, 74), (1100, 160), (1112, 912)]
FLY = [(1108, 960), (1116, 600), (1140, 515), (1180, 486), (1245, 488), (1290, 545), (1320, 690), (1322, 775), (1228, 960)]
MASTER = (1500, 636, 1602, 778)
FREE = {"top band": (0, 0, 2048, 70), "right sky": (1330, 0, 2048, 470), "left sky": (0, 0, 410, 318),
        "floor right": (1330, 800, 2048, 960), "beside the Master": (1610, 470, 2048, 690)}
SCENERY = {"buildings (not engine)": (0, 320, 300, 800), "rail (not engine)": (1480, 688, 2048, 822)}

ST = dict(rev=0.83, win=(0.78, 0.88), gear=3, lights=8, ship=0.0, heat=0.71, fuel=0.55, bars="3")
WARM = (240, 138, 62)


def steel_ring(img, cx, cy, r0, r1, a0, a1):
    """a forged steel band (ring segment) in the v04 painted steel, with a drop shadow and steel rivets."""
    tex = raw("A").crop((480, 470, 1320, 540)).resize((2 * r1 + 8, 2 * r1 + 8), Image.BICUBIC)
    m = Image.new("L", tex.size, 0)
    md = ImageDraw.Draw(m)
    md.pieslice([4, 4, 2 * r1 + 4, 2 * r1 + 4], a0, a1, fill=255)
    md.pieslice([4 + r1 - r0, 4 + r1 - r0, 4 + r1 + r0, 4 + r1 + r0], a0 - 1, a1 + 1, fill=0)
    sh = Image.new("L", (W, H), 0)
    sh.paste(m.point(lambda v: v * 150 // 255), (cx - r1 - 4 + 8, cy - r1 - 4 + 12))
    img.paste((0, 0, 0), (0, 0), sh.filter(ImageFilter.GaussianBlur(12)))
    img.paste(tex, (cx - r1 - 4, cy - r1 - 4), m.filter(ImageFilter.GaussianBlur(0.8)))
    d = ImageDraw.Draw(img, "RGBA")
    d.arc([cx - r1, cy - r1, cx + r1, cy + r1], a0, a1, fill=(190, 194, 200, 160), width=3)
    d.arc([cx - r0, cy - r0, cx + r0, cy + r0], a0, a1, fill=(10, 11, 13, 220), width=3)
    n = max(3, int((a1 - a0) / 22))
    for i in range(n + 1):
        a = math.radians(a0 + 4 + (a1 - a0 - 8) * i / n)
        rr = (r0 + r1) / 2 if r1 - r0 < 40 else r1 - 13
        x, y = cx + rr * math.cos(a), cy + rr * math.sin(a)
        d.ellipse([x - 5, y - 5, x + 5, y + 5], fill=(21, 23, 26))
        d.ellipse([x - 4, y - 4, x + 4, y + 4], fill=(142, 145, 153))


def lamps_arc(img, cx, cy, r, a0, a1, lights, size=40):
    kinds = ["green"] * 6 + ["amber"] + ["blue"] * 3
    for i in range(10):
        a = math.radians(a0 + (a1 - a0) * (i + 0.5) / 10)
        lamp(img, cx + r * math.cos(a), cy + r * math.sin(a), kinds[i], i < lights, size)


def lamp(img, x, y, kind, on, size=40):
    base = sprite("B", *dict(K.B["lamp13"])["amber" if on else "dead_amber"], 18)
    put_round(img, R.tint(base, kind).resize((size, size), Image.LANCZOS), x, y, size // 2 - 3)
    if on:
        L.glow(x, y, size * 0.6, {"green": (60, 200, 100), "amber": (240, 190, 40), "blue": (70, 140, 255)}[kind], 0.8)


def gear_drum(img, x, y, n, s=30):
    d = ImageDraw.Draw(img, "RGBA")
    d.rounded_rectangle([x - s, y - s, x + s, y + s], 4, fill=(110, 84, 46), outline=INK, width=3)
    d.rectangle([x - s + 8, y - s + 8, x + s - 8, y + s - 8], fill=(10, 10, 12))
    digits(d, x, y - s + 10, str(n), ch=int(s * 1.33), cw=int(s * 0.93), anchor="m")


def scale_arc(img, cx, cy, rr, A, st, w=14, numbers=True):
    """the tach scale on any arc: sunk track, green window + perfect core, red over-rev (danger only), ticks."""
    d = ImageDraw.Draw(img, "RGBA")
    arc = lambda t0, t1, col, ww: d.arc([cx - rr, cy - rr, cx + rr, cy + rr], min(A(t0), A(t1)), max(A(t0), A(t1)), fill=col, width=ww)
    arc(0, 1, (37, 42, 49), w)
    w0, w1 = st["win"]
    arc(w0, w1, (70, 150, 100), w)
    c = (w0 + w1) / 2
    arc(c - 0.012, c + 0.012, (150, 236, 170), w + 4)
    arc(0.95, 1.0, (200, 40, 30), w)
    for t in np.linspace(w0, w1, 4):
        a = math.radians(A(t))
        L.glow(cx + rr * math.cos(a), cy + rr * math.sin(a), 16, (60, 160, 90), 0.6)
    for i in range(41):
        t = i / 40
        a = math.radians(A(t))
        ln = 22 if i % 4 == 0 else 10
        r0 = rr - w
        d.line([(cx + r0 * math.cos(a), cy + r0 * math.sin(a)), (cx + (r0 - ln) * math.cos(a), cy + (r0 - ln) * math.sin(a))],
               fill=BONE if t < 0.95 else (255, 200, 186), width=4 if i % 4 == 0 else 2)
    if numbers:
        f = fd(24, 800)
        for n in range(0, 21, 4):
            a = math.radians(A(n / 20))
            rt = rr - w - 40
            d.text((cx + rt * math.cos(a), cy + rt * math.sin(a)), str(n), font=f, fill=R.ENGR, anchor="mm")


def heat_arc(img, cx, cy, rr, A, heat, w=9):
    """heat combined into the rev instrument: a thin arc; dim amber while safe, red zone from 0.80 lights only near it."""
    d = ImageDraw.Draw(img, "RGBA")
    arc = lambda t0, t1, col, ww: d.arc([cx - rr, cy - rr, cx + rr, cy + rr], min(A(t0), A(t1)), max(A(t0), A(t1)), fill=col, width=ww)
    arc(0, 1, (30, 31, 35), w)
    arc(0.80, 1.0, (110, 32, 26) if heat < 0.75 else (200, 40, 30), w)       # red zone: quiet until near it
    arc(0, heat, (150, 104, 40), w - 3)
    a = math.radians(A(heat))
    d.ellipse([cx + rr * math.cos(a) - 8, cy + rr * math.sin(a) - 8, cx + rr * math.cos(a) + 8, cy + rr * math.sin(a) + 8],
              fill=(236, 228, 206), outline=INK, width=2)


def needle(img, cx, cy, A, t, r_tip, r_tail=36):
    d = ImageDraw.Draw(img, "RGBA")
    a = math.radians(A(t))
    tip = (cx + r_tip * math.cos(a), cy + r_tip * math.sin(a))
    d.line([(cx + 5, cy + 7), (tip[0] + 5, tip[1] + 7)], fill=(0, 0, 0, 150), width=8)
    d.line([(cx, cy), tip], fill=WARM, width=6)
    d.line([(cx, cy), (cx - r_tail * math.cos(a), cy - r_tail * math.sin(a))], fill=(200, 120, 60), width=9)
    L.glow_line([(cx, cy), tip], 4, WARM, 0.35)


def hub(img, cx, cy):
    put_round(img, sprite("B", *K.B["ring_amber"], 56).resize((70, 70), Image.LANCZOS), cx, cy, 12, r_out=33, frac=ST["ship"])
    d = ImageDraw.Draw(img, "RGBA")
    d.ellipse([cx - 16, cy - 16, cx + 16, cy + 16], fill=(122, 94, 52), outline=INK, width=3)
    d.ellipse([cx - 9, cy - 11, cx + 1, cy - 3], fill=(214, 182, 120))


def ingots(d, x, y, s=1.0):
    """bar icon: three stacked ingots (trapezoids), bone on dark."""
    for (dx, dy) in ((0, 0), (22, 0), (11, -13)):
        x0, y0 = x + dx * s, y + dy * s
        d.polygon([(x0, y0), (x0 + 20 * s, y0), (x0 + 16 * s, y0 - 11 * s), (x0 + 4 * s, y0 - 11 * s)], fill=(214, 182, 120), outline=INK)


def bars_plate(img, x, y):
    """keep 3: bars if shipped now: one number + an ingot icon. No label."""
    d = ImageDraw.Draw(img, "RGBA")
    d.rounded_rectangle([x, y, x + 120, y + 52], 6, fill=(110, 84, 46), outline=INK, width=2)
    d.rectangle([x + 6, y + 6, x + 114, y + 46], fill=(14, 14, 16))
    ingots(d, x + 14, y + 38, 1.0)
    digits(d, x + 88, y + 8, ST["bars"], ch=34, cw=22, anchor="m")


def fuel_tube(img, x, y, w=200, vertical=False):
    """keep 4: fuel left: one thin sight-glass tube, amber fill, a coal lump at the end. No number (only under 10 s)."""
    d = ImageDraw.Draw(img, "RGBA")
    if vertical:
        d.rounded_rectangle([x - 2, y - 2, x + 18, y + w + 2], 8, fill=(46, 48, 52), outline=INK, width=2)
        d.rounded_rectangle([x + 3, y + 3, x + 13, y + w - 3], 5, fill=(13, 14, 17))
        top = y + 3 + (w - 6) * (1 - ST["fuel"])
        d.rounded_rectangle([x + 3, top, x + 13, y + w - 3], 5, fill=AMB["mid"])
        cx, cy = x + 8, y + w + 20
    else:
        d.rounded_rectangle([x - 2, y - 2, x + w + 2, y + 18], 8, fill=(46, 48, 52), outline=INK, width=2)
        d.rounded_rectangle([x + 3, y + 3, x + w - 3, y + 13], 5, fill=(13, 14, 17))
        d.rounded_rectangle([x + 3, y + 3, x + 3 + (w - 6) * ST["fuel"], y + 13], 5, fill=AMB["mid"])
        cx, cy = x - 20, y + 8
    d.polygon([(cx - 10, cy + 2), (cx - 5, cy - 8), (cx + 6, cy - 9), (cx + 10, cy + 1), (cx + 3, cy + 9), (cx - 7, cy + 8)],
              fill=(40, 40, 44), outline=(120, 124, 130))
    L.glow(x + (w * ST["fuel"] if not vertical else 8), y + (8 if not vertical else w * (1 - ST["fuel"])), 10, (240, 160, 50), 0.4)


def round_tach(img, cx, cy, Rg, heat_ring=False):
    """the hero, round (Lab 270 deg): housing, glass, scale, lights over the top, gear under the pivot, needle."""
    R.steel_disc(img, cx, cy, Rg + 34, rivets=14)
    R.glass(img, cx, cy, Rg)
    A = lambda t: 135 + 270 * t
    rr = Rg - 16
    scale_arc(img, cx, cy, rr, A, ST)
    if heat_ring:
        heat_arc(img, cx, cy, Rg + 18, A, ST["heat"], w=11)
    lamps_arc(img, cx, cy, Rg + 60, 225, 315, ST["lights"], 40)
    gear_drum(img, cx, int(cy + Rg * 0.32), ST["gear"], 28)
    needle(img, cx, cy, A, ST["rev"], rr - 4)
    hub(img, cx, cy)


def heat_dial(img, cx, cy, r):
    """keep 2, own dial: the lever box needle's reading (half-dial, red from 0.80), no word, no caption.
    Quiet (dim red zone) until the needle nears the red; then the red zone lights."""
    R.steel_disc(img, cx, cy, r + 26, rivets=8)
    R.glass(img, cx, cy, r)
    d = ImageDraw.Draw(img, "RGBA")
    A = lambda t: 180 + 180 * t
    rr = r - 10
    h = ST["heat"]
    d.arc([cx - rr, cy - rr, cx + rr, cy + rr], A(0), A(0.75), fill=(110, 80, 30), width=10)
    d.arc([cx - rr, cy - rr, cx + rr, cy + rr], A(0.80), A(1), fill=(200, 40, 30) if h >= 0.75 else (110, 32, 26), width=10)
    for i in range(21):
        t = i / 20
        a = math.radians(A(t))
        ln = 14 if i % 5 == 0 else 7
        d.line([(cx + (rr - 8) * math.cos(a), cy + (rr - 8) * math.sin(a)), (cx + (rr - 8 - ln) * math.cos(a), cy + (rr - 8 - ln) * math.sin(a))],
               fill=BONE if t < 0.8 else (255, 200, 186), width=3 if i % 5 == 0 else 2)
    a = math.radians(A(h))
    tip = (cx + (rr - 6) * math.cos(a), cy + (rr - 6) * math.sin(a))
    d.line([(cx + 3, cy + 4), (tip[0] + 3, tip[1] + 4)], fill=(0, 0, 0, 150), width=6)
    d.line([(cx, cy), tip], fill=(236, 228, 206), width=5)
    d.ellipse([cx - 10, cy - 10, cx + 10, cy + 10], fill=(122, 94, 52), outline=INK, width=2)
    # a small flame mark instead of a word
    fx, fy = cx, cy + r * 0.42
    d.polygon([(fx, fy - 14), (fx + 8, fy - 2), (fx + 6, fy + 8), (fx - 6, fy + 8), (fx - 8, fy - 2)], fill=(150, 104, 40), outline=INK)


# ---------------- the options ----------------
def opt_A(img):
    """beside the Master, right sky: round hero up-right of the Master; heat its own small dial to the left."""
    cx, cy, Rg = 1800, 330, 150
    round_tach(img, cx, cy, Rg)
    heat_dial(img, 1462, 250, 66)
    bars_plate(img, 1640, 560)
    fuel_tube(img, 1800, 578, 190)


def opt_B(img):
    """low arc along the bottom edge (floor right): a wide half tach rising from the frame edge, heat combined as an inner arc."""
    cx, cy, Rg = 1810, 1000, 230
    A = lambda t: 200 + 140 * t
    sh = Image.new("L", (W, H), 0)
    ImageDraw.Draw(sh).pieslice([cx - Rg - 26 + 8, cy - Rg - 26 + 12, cx + Rg + 26 + 8, cy + Rg + 26 + 12], 180, 360, fill=150)
    img.paste((0, 0, 0), (0, 0), sh.filter(ImageFilter.GaussianBlur(12)))
    ImageDraw.Draw(img).pieslice([cx - Rg + 20, cy - Rg + 20, cx + Rg - 20, cy + Rg - 20], 180, 360, fill=(13, 14, 17))
    steel_ring(img, cx, cy, Rg - 20, Rg + 26, 180, 360)
    scale_arc(img, cx, cy, Rg - 30, A, ST, w=16)
    heat_arc(img, cx, cy, Rg - 120, A, ST["heat"], w=10)
    lamps_arc(img, cx, cy, Rg + 52, 205, 335, ST["lights"], 38)
    needle(img, cx, cy, A, ST["rev"], Rg - 36, 0)
    gear_drum(img, cx, 880, ST["gear"], 26)
    bars_plate(img, 1360, 890)
    fuel_tube(img, 1390, 862, 90)


def opt_C(img):
    """top band above the engine: a straight tach strip at the top edge; heat its own small dial in the left sky."""
    x0, x1, y0, y1 = 430, 1520, 8, 66
    d = ImageDraw.Draw(img, "RGBA")
    tex = raw("A").crop((480, 470, 1320, 540)).resize((x1 - x0 + 40, y1 - y0 + 4), Image.BICUBIC)
    sh = Image.new("L", (W, H), 0)
    ImageDraw.Draw(sh).rounded_rectangle([x0 - 12, y0 + 2, x1 + 28, y1 + 6], 10, fill=120)
    img.paste((0, 0, 0), (0, 0), sh.filter(ImageFilter.GaussianBlur(10)))
    m = Image.new("L", tex.size, 0)
    ImageDraw.Draw(m).rounded_rectangle([0, 0, tex.width - 1, tex.height - 1], 10, fill=255)
    img.paste(tex, (x0 - 20, y0 - 4), m)
    d = ImageDraw.Draw(img, "RGBA")
    sx0, sx1 = x0 + 70, x1 - 90
    X = lambda t: sx0 + (sx1 - sx0) * t
    d.rectangle([sx0, 44, sx1, 58], fill=(37, 42, 49))
    w0, w1 = ST["win"]
    d.rectangle([X(w0), 44, X(w1), 58], fill=(70, 150, 100))
    c = (w0 + w1) / 2
    d.rectangle([X(c) - 4, 41, X(c) + 4, 61], fill=(150, 236, 170))
    d.rectangle([X(0.95), 44, sx1, 58], fill=(200, 40, 30))
    for i in range(41):
        t = i / 40
        d.line([(X(t), 44), (X(t), 44 - (8 if i % 4 == 0 else 4))], fill=BONE if t < 0.95 else (255, 200, 186), width=3 if i % 4 == 0 else 2)
    kinds = ["green"] * 6 + ["amber"] + ["blue"] * 3
    for i in range(10):
        lamp(img, X(0.02 + 0.035 * i), 22, kinds[i], i < ST["lights"], 22)
    d = ImageDraw.Draw(img, "RGBA")
    xn = X(ST["rev"])
    d.polygon([(xn - 9, 30), (xn + 9, 30), (xn + 3, 66), (xn - 3, 66)], fill=WARM, outline=INK)
    L.glow_line([(xn, 34), (xn, 62)], 6, WARM, 0.5)
    gear_drum(img, x1 - 40, 37, ST["gear"], 26)
    heat_dial(img, 200, 170, 70)
    bars_plate(img, 1560, 12)
    fuel_tube(img, 1720, 30, 150)


def opt_D(img):
    """top-right corner cluster: round hero in the corner, heat combined as an outer ring round it; bars + fuel under it."""
    cx, cy, Rg = 1830, 230, 150
    round_tach(img, cx, cy, Rg, heat_ring=True)
    bars_plate(img, 1690, 440)
    fuel_tube(img, 1830, 458, 170)


def opt_E(img):
    """wrapped round the Master: an open arc from above his head to the floor at his right; the needle is a bead on the arc
    (it never crosses him); heat combined as an inner arc; gear on a drum by his head."""
    cx, cy, Rg = 1552, 708, 262
    A = lambda t: 250 + 140 * t                    # from up-left of his head, clockwise, down to the floor on his right
    steel_ring(img, cx, cy, Rg - 58, Rg + 24, 246, 394)
    scale_arc(img, cx, cy, Rg, A, ST, w=16, numbers=False)
    heat_arc(img, cx, cy, Rg - 46, A, ST["heat"], w=9)
    lamps_arc(img, cx, cy, Rg + 48, 252, 388, ST["lights"], 36)
    d = ImageDraw.Draw(img, "RGBA")
    a = math.radians(A(ST["rev"]))
    for rr, col, wd in ((Rg + 6, (0, 0, 0, 150), 10), (Rg, WARM, 8)):
        d.line([(cx + (rr - 40) * math.cos(a), cy + (rr - 40) * math.sin(a)), (cx + (rr + 14) * math.cos(a), cy + (rr + 14) * math.sin(a))],
               fill=col, width=wd)
    L.glow(cx + Rg * math.cos(a), cy + Rg * math.sin(a), 20, WARM, 0.6)
    gear_drum(img, 1668, 560, ST["gear"], 28)
    bars_plate(img, 1890, 520)
    fuel_tube(img, 1900, 600, 120)


OPTS = [("A", "Beside the Master, right sky", opt_A, "heat: own small dial"),
        ("B", "Low arc along the bottom edge", opt_B, "heat: combined, inner arc"),
        ("C", "Top band above the engine", opt_C, "heat: own small dial, left sky"),
        ("D", "Top-right corner cluster", opt_D, "heat: combined, outer ring"),
        ("E", "Wrapped round the Master", opt_E, "heat: combined, inner arc")]


def render(fn, base):
    img = base.copy()
    G["layer"] = Image.new("RGB", (W, H), 0)
    fn(img)
    return R.lit(img)


def tag(img, s):
    d = ImageDraw.Draw(img, "RGBA")
    d.rectangle([0, H - 40, d.textlength(s, font=fb(24)) + 24, H], fill=(0, 0, 0, 190))
    d.text((12, H - 35), s, font=fb(24), fill=BONE)
    return img


def dashed_poly(d, pts, col, w=3, dash=16):
    pts = pts + [pts[0]]
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        n = max(1, int(math.hypot(x1 - x0, y1 - y0) / dash))
        for i in range(0, n, 2):
            d.line([(x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n), (x0 + (x1 - x0) * (i + 1) / n, y0 + (y1 - y0) * (i + 1) / n)], fill=col, width=w)


def zones(base, hud):
    img = base.copy()
    ov = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    o = ImageDraw.Draw(ov)
    for poly in (ENGINE, FLY):
        o.polygon(poly, fill=(0, 0, 0, 120))
    o.rectangle(MASTER, fill=(0, 0, 0, 120))
    for x in range(-H, W, 22):                                  # hatch the keep-out
        o.line([(x, H), (x + H, 0)], fill=(255, 255, 255, 40), width=2)
    km = Image.new("L", (W, H), 0)
    kd = ImageDraw.Draw(km)
    kd.polygon(ENGINE, fill=255); kd.polygon(FLY, fill=255); kd.rectangle(MASTER, fill=255)
    hatch = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    hatch.paste(ov, (0, 0), km)
    img = Image.alpha_composite(img.convert("RGBA"), hatch)
    d = ImageDraw.Draw(img, "RGBA")
    for poly in (ENGINE, FLY):
        dashed_poly(d, poly, (236, 228, 206, 230))
    dashed_poly(d, [(MASTER[0], MASTER[1]), (MASTER[2], MASTER[1]), (MASTER[2], MASTER[3]), (MASTER[0], MASTER[3])], (236, 228, 206, 230))
    for s, xy in (("KEEP OUT: engine block, pistons, crank", (520, 600)), ("KEEP OUT: flywheel", (1100, 450)), ("Master", (1500, 600))):
        d.rectangle([xy[0] - 6, xy[1] - 4, xy[0] + d.textlength(s, font=fb(24)) + 6, xy[1] + 30], fill=(0, 0, 0, 200))
        d.text(xy, s, font=fb(24), fill=BONE)
    for s, (x0, y0, x1, y1) in FREE.items():
        d.rectangle([x0 + 3, y0 + 3, x1 - 3, y1 - 3], outline=(242, 178, 38, 255), width=3)
        d.text((x0 + 12 + (440 if s == "top band" else 0), y0 + 10 if s != "floor right" else y1 - 40), "FREE: " + s, font=fb(24), fill=(242, 178, 38))
    for s, (x0, y0, x1, y1) in SCENERY.items():
        dashed_poly(d, [(x0, y0), (x1, y0), (x1, y1), (x0, y1)], (150, 160, 175, 200), 2, 10)
        d.text((x0 + 10, y1 - 34), s, font=fb(20), fill=(170, 180, 195))
    # today's gauge + band, from the HUD capture, as a ghost outline (they sit on the flywheel)
    for s, box in (("today's gauge (on the flywheel)", (1209, 541, 1506, 842)), ("today's text band", (650, 598, 1398, 646))):
        dashed_poly(d, [(box[0], box[1]), (box[2], box[1]), (box[2], box[3]), (box[0], box[3])], (255, 255, 255, 120), 2, 8)
        d.text((box[0] + 6, box[3] + 4), s, font=fb(18), fill=(255, 255, 255, 170))
    return tag(img.convert("RGB"), "Rev gauge placement v01: free areas (gold) and keep-out (hatched) on the real REV view, clean plate 6 Dec")


def sheet(frames):
    tw = 960
    th = int(H * tw / W)
    sh = Image.new("RGB", (40 + 2 * (tw + 40), 120 + 3 * (th + 80)), (22, 24, 27))
    d = ImageDraw.Draw(sh)
    d.text((40, 24), "Rev gauge placement v01: five options on the real REV view (clean plate 6 Dec, camera not moved). Keeps only: rev gauge, heat, bars if shipped, fuel left.",
           font=fb(26), fill=BONE)
    for i, (k, (img, title, heat)) in enumerate(frames.items()):
        x, y = 40 + (i % 2) * (tw + 40), 100 + (i // 2) * (th + 80)
        sh.paste(img.resize((tw, th), Image.LANCZOS), (x, y + 34))
        d.text((x, y), f"{k}. {title}   ({heat})" if heat else title, font=fb(24), fill=(242, 178, 38) if k == PICK else BONE)
    return sh


PICK = "A"

if __name__ == "__main__":
    base = Image.open(CLEAN).convert("RGB")
    hud = Image.open(HUD).convert("RGB")
    out = lambda s: os.path.join(DST, f"UI - Rev gauge placement v01 - {s}.png")
    zones(base, hud).save(out("0 zones"))
    frames = {}
    for k, title, fn, heat in OPTS:
        img = render(fn, base)
        frames[k] = (img, title, heat)
        tag(img.copy(), f"{k}. {title} ({heat}). Real REV view, clean plate 6 Dec").save(out(f"{k} {title.lower()}"))
    zs = zones(base, hud)
    frames["zones"] = (zs, "Free areas and keep-out", "")
    sheet(frames).save(out("sheet"))
    print("ok")
