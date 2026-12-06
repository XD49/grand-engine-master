"""Revving screen v02 (6 Dec, director REVISE on lead-rev-gauge-place): the screen is the dial.
Two big quarter gauges poke in from the bottom corners (racing console), a band of instruments along the bottom edge
(floor only there), never over the engine; the UI may cover the Master. Real clean REV plate 6 Dec, flat look.
Step 1 (before the 14:30 park): the base frame with the two corner gauges + a placeholder band.
Next: 3-4 band options, 3 rev/heat reaction options, 3 perfect-shift reward options.
Run: python rev_screen_v02.py -> reports/explore/ui/UI - Revving screen v02 - *.png"""
import math, os
from PIL import Image, ImageDraw, ImageFilter
from audit_after_v01 import F, TXT, DIM, AMBER, COLDC, RED
from look_v04 import DST

ROOT = os.path.normpath(os.path.join(os.path.dirname(__file__), "..", ".."))
PLATE = os.path.join(ROOT, "reports", "playtest", "2026-12-06_02-52_rev_view_clean.png")
W, H = 2048, 960
FACE = (18, 20, 24, 225)
GREEN = (90, 200, 110)
ICE = (240, 246, 255)


def pt(cx, cy, r, a):
    return cx + r * math.cos(math.radians(a)), cy + r * math.sin(math.radians(a))


def rev_gauge(img, rev=0.62, gear=3, shift=(0.70, 0.80), red=0.88, lights=6):
    """right corner: rev scale 0-8 along a quarter arc, green shift window, red zone, needle, gear, 10 shift lights."""
    cx, cy, R = W, H, 470
    d = ImageDraw.Draw(img, "RGBA")
    d.pieslice([cx - R, cy - R, cx + R, cy + R], 180, 270, fill=FACE)
    a0, a1 = 180, 270
    ang = lambda v: a0 + (a1 - a0) * v
    d.arc([cx - R + 18, cy - R + 18, cx + R - 18, cy + R - 18], ang(shift[0]), ang(shift[1]), fill=GREEN, width=22)
    d.arc([cx - R + 18, cy - R + 18, cx + R - 18, cy + R - 18], ang(red), a1, fill=RED, width=22)
    for i in range(41):                                     # ticks: 0-8 x1000, 5 per thousand
        v = i / 40
        big = i % 5 == 0
        p0, p1 = pt(cx, cy, R - 34, ang(v)), pt(cx, cy, R - (70 if big else 50), ang(v))
        d.line([p0, p1], fill=TXT if big else DIM, width=5 if big else 2)
        if big:
            d.text(pt(cx, cy, R - 98, ang(v)), str(i // 5), font=F(30), fill=TXT, anchor="mm")
    for k in range(10):                                     # shift lights, outside the face edge
        x, y = pt(cx, cy, R + 26, ang(0.05 + 0.9 * k / 9))
        on = k < lights
        col = GREEN if k < 4 else (AMBER if k < 7 else RED)
        if on:
            glow = Image.new("RGBA", img.size, (0, 0, 0, 0))
            ImageDraw.Draw(glow).ellipse([x - 22, y - 22, x + 22, y + 22], fill=col + (110,))
            img.alpha_composite(glow.filter(ImageFilter.GaussianBlur(9)))
            d = ImageDraw.Draw(img, "RGBA")
        d.ellipse([x - 13, y - 13, x + 13, y + 13], fill=col if on else (50, 54, 60), outline=(12, 12, 14), width=2)
    tip = pt(cx, cy, R - 40, ang(rev))
    d.line([pt(cx, cy, 110, ang(rev)), tip], fill=(255, 236, 200), width=8)
    d.ellipse([cx - 120, cy - 120, cx + 120, cy + 120], fill=(30, 33, 38, 255), outline=(90, 94, 102), width=3)
    d.text((cx - 58, cy - 54), str(gear), font=F(92), fill=AMBER, anchor="mm")


def heat_gauge(img, heat=0.55):
    """left corner: heat only, ice blue -> yellow -> red along a quarter arc, flame mark, needle."""
    cx, cy, R = 0, H, 250
    d = ImageDraw.Draw(img, "RGBA")
    d.pieslice([cx - R, cy - R, cx + R, cy + R], 270, 360, fill=FACE)
    ang = lambda v: 270 + 90 * v
    steps = 45
    for i in range(steps):                                  # colour band: ice -> blue -> yellow -> red
        v = i / steps
        if v < 0.25:
            c = tuple(int(ICE[j] + (COLDC[j] - ICE[j]) * v / 0.25) for j in range(3))
        elif v < 0.7:
            t = (v - 0.25) / 0.45
            c = tuple(int(COLDC[j] + (AMBER[j] - COLDC[j]) * t) for j in range(3))
        else:
            t = (v - 0.7) / 0.3
            c = tuple(int(AMBER[j] + (RED[j] - AMBER[j]) * t) for j in range(3))
        d.arc([cx - R + 16, cy - R + 16, cx + R - 16, cy + R - 16], ang(v), ang(v + 1 / steps) + 0.6, fill=c, width=20)
    for i in range(11):
        p0, p1 = pt(cx, cy, R - 30, ang(i / 10)), pt(cx, cy, R - 48, ang(i / 10))
        d.line([p0, p1], fill=DIM, width=3)
    fx, fy = 70, H - 72                                     # flame mark, no word
    d.polygon([(fx, fy - 30), (fx + 18, fy), (fx + 12, fy + 20), (fx - 12, fy + 20), (fx - 18, fy)], fill=AMBER)
    d.polygon([(fx, fy - 8), (fx + 8, fy + 6), (fx, fy + 18), (fx - 8, fy + 6)], fill=(255, 230, 160))
    d.line([pt(cx, cy, 60, ang(heat)), pt(cx, cy, R - 30, ang(heat))], fill=(255, 236, 200), width=7)


def band_placeholder(img):
    """bottom band, floor only: x between the two gauges, a thin strip (options come next)."""
    d = ImageDraw.Draw(img, "RGBA")
    d.rectangle([262, 918, 1572, 960], fill=(18, 20, 24, 200))
    d.text((917, 939), "bottom band: options next", font=F(18, False), fill=DIM, anchor="mm")


if __name__ == "__main__":
    img = Image.open(PLATE).convert("RGBA")
    heat_gauge(img)
    rev_gauge(img)
    band_placeholder(img)
    img.convert("RGB").save(os.path.join(DST, "UI - Revving screen v02 - base (step 1).png"))
    print("ok")


# ---------------- bottom band options (x 262-1572, y 900-960, floor only) ----------------
BX0, BX1, BY0, BY1 = 262, 1572, 902, 960


def band_bg(d):
    d.rectangle([BX0, BY0, BX1, BY1], fill=(14, 16, 20, 215))
    d.line([(BX0, BY0), (BX1, BY0)], fill=(90, 94, 102), width=2)


def band_wave(img, col=AMBER):
    """B1 sound wave: the engine's own sound, scrolling; each firing is a peak."""
    d = ImageDraw.Draw(img, "RGBA"); band_bg(d)
    mid = (BY0 + BY1) / 2
    pts = []
    for x in range(BX0 + 6, BX1 - 6, 3):
        t = (x - BX0) / 38.0
        beat = math.exp(-((t % 4) - 0.3) ** 2 * 3)           # one chuff every 4 units
        y = mid + (6 + 20 * beat) * math.sin(t * 5.1) * (0.5 + 0.5 * math.sin(t * 0.37))
        pts.append((x, y))
    d.line(pts, fill=col, width=2)
    d.line([(BX1 - 60, BY0 + 6), (BX1 - 60, BY1 - 6)], fill=(255, 236, 200, 180), width=2)  # "now" line


def band_firing(img):
    """B2 firing order: 1-3-4-2 as a running light; the lamp of the cylinder that fires now flares."""
    d = ImageDraw.Draw(img, "RGBA"); band_bg(d)
    n = 32
    for i in range(n):
        x = BX0 + 30 + i * (BX1 - BX0 - 60) / (n - 1)
        cyl = (1, 3, 4, 2)[i % 4]
        hot = i in (n - 1, n - 5)
        age = (n - 1 - i) / n
        col = AMBER if hot else tuple(int(c * (0.25 + 0.5 * (1 - age))) for c in AMBER)
        d.rounded_rectangle([x - 14, BY0 + 10, x + 14, BY1 - 10], 4, fill=col)
        d.text((x, (BY0 + BY1) / 2), str(cyl), font=F(18), fill=(20, 20, 24), anchor="mm")


def band_trace(img):
    """B3 rev trace: the last 20 s of revs like a chart recorder; a mark where each shift landed (green = in the window)."""
    d = ImageDraw.Draw(img, "RGBA"); band_bg(d)
    win0, win1 = BY0 + 14, BY0 + 24
    d.rectangle([BX0 + 4, win0, BX1 - 4, win1], fill=(90, 200, 110, 50))
    pts, x, rev = [], BX0 + 6, 0.2
    shifts = []
    while x < BX1 - 6:
        rev += 0.012
        if rev > 0.78 + 0.09 * math.sin(x * 0.7):
            shifts.append((x, rev)); rev = 0.35
        pts.append((x, BY1 - 6 - (BY1 - BY0 - 12) * rev)); x += 4
    d.line(pts, fill=(255, 236, 200), width=2)
    for k, (sx, r) in enumerate(shifts):
        good = 0.74 <= r <= 0.82
        d.line([(sx, BY0 + 4), (sx, BY1 - 4)], fill=(GREEN if good else AMBER) + (220,), width=3)


def band_cylinders(img):
    """B4 cylinder pressure: 4 columns per cylinder like a level meter, glowing with each stroke; heat tints them."""
    d = ImageDraw.Draw(img, "RGBA"); band_bg(d)
    groups = 4
    gw = (BX1 - BX0 - 40) / groups
    for g in range(groups):
        x0 = BX0 + 20 + g * gw
        lvl = (0.9, 0.4, 0.65, 0.2)[g]
        segs = 22
        for s in range(segs):
            on = s / segs < lvl
            col = GREEN if s < 12 else (AMBER if s < 18 else RED)
            sx = x0 + 10 + s * (gw - 40) / segs
            d.rectangle([sx, BY0 + 14, sx + (gw - 40) / segs - 4, BY1 - 14], fill=col if on else (40, 44, 50))
        d.text((x0 + gw - 22, (BY0 + BY1) / 2), str(g + 1), font=F(18), fill=DIM, anchor="mm")


BANDS = [("B1 sound wave", band_wave, "You see what you hear: every chuff is a peak, so the beat you shift to is on screen."),
         ("B2 firing order", band_firing, "The 1-3-4-2 firing runs along the floor like a drum machine: the engine's own rhythm."),
         ("B3 rev trace", band_trace, "A chart recorder of your last 20 s: every shift leaves a mark, green when it hit the window."),
         ("B4 cylinder meters", band_cylinders, "Four level meters, one per cylinder, kicking with each stroke: the console of a race car.")]


def band_sheet():
    sh = Image.new("RGB", (W, 80 + len(BANDS) * 330), (22, 24, 27))
    d = ImageDraw.Draw(sh)
    d.text((40, 24), "Revving screen v02: bottom band options (floor only; between the two corner gauges)", font=F(30), fill=TXT)
    for i, (name, fn, why) in enumerate(BANDS):
        img = Image.open(PLATE).convert("RGBA")
        heat_gauge(img); rev_gauge(img); fn(img)
        img.convert("RGB").save(os.path.join(DST, f"UI - Revving screen v02 - {name}.png"))
        sh.paste(img.convert("RGB").crop((0, 700, W, 960)), (0, 80 + i * 330))
        d.text((40, 80 + i * 330 + 266), f"{name}: {why}", font=F(22, False), fill=AMBER)
    sh.save(os.path.join(DST, "UI - Revving screen v02 - band options sheet.png"))




# ---------------- rev / heat reaction options + perfect-shift reward options ----------------
import random
BLUEF = (120, 190, 255)


def flame_col(heat):
    """yellow -> orange at mid heat -> blue-white near the top (the director's 'fire turning blue')."""
    if heat < 0.75:
        return (255, int(200 - 90 * heat / 0.75), 40)
    t = (heat - 0.75) / 0.25
    return tuple(int(a + (b - a) * t) for a, b in zip((255, 110, 40), BLUEF))


ENGINE_BOX = (236, 56, 1328, 898)   # housing + flywheel on the clean plate: effects never land here


def clip_engine(layer):
    m = Image.new("L", layer.size, 255)
    ImageDraw.Draw(m).rectangle(ENGINE_BOX, fill=0)
    m = m.filter(ImageFilter.GaussianBlur(4))
    r, g, b, a = layer.split()
    from PIL import ImageChops
    return Image.merge("RGBA", (r, g, b, ImageChops.multiply(a, m)))


def glow_layer(img, draw_fn, blur=10, clip=True):
    g = Image.new("RGBA", img.size, (0, 0, 0, 0))
    draw_fn(ImageDraw.Draw(g, "RGBA"))
    lay = g.filter(ImageFilter.GaussianBlur(blur))
    lay.alpha_composite(g)
    img.alpha_composite(clip_engine(lay) if clip else lay)


def flames_along(d, pts, size, col, seed=1):
    rnd = random.Random(seed)
    for x, y, nx, ny in pts:
        h = size * (0.5 + rnd.random())
        w = size * 0.28
        tip = (x + nx * h, y + ny * h)
        d.polygon([(x - ny * w, y + nx * w), tip, (x + ny * w, y - nx * w)], fill=col + (200,))


def rim_points(cx, cy, R, a0, a1, n):
    out = []
    for i in range(n):
        a = math.radians(a0 + (a1 - a0) * i / (n - 1))
        out.append((cx + R * math.cos(a), cy + R * math.sin(a), math.cos(a), math.sin(a)))
    return out


def react_flame(img, rev, heat):
    """X1 flame rim: flames lick off the gauge rims and the band edge; height = rev, colour = heat."""
    col = flame_col(heat)
    def fn(d):
        flames_along(d, rim_points(W, H, 470, 182, 268, 40), 30 + 70 * rev, col, 1)
        flames_along(d, rim_points(0, H, 250, 272, 358, 22), 20 + 50 * rev, col, 2)
        flames_along(d, [(x, BY0, 0, -1) for x in range(BX0 + 10, BX1, 26)], 10 + 40 * rev, col, 3)
    glow_layer(img, fn, 8)


def react_glow(img, rev, heat):
    """X2 heat glow: the screen edge and the gauge faces glow from within, warm, then blue at the top."""
    col = flame_col(heat)
    g = Image.new("RGBA", img.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(g, "RGBA")
    a = int(60 + 140 * rev)
    d.rectangle([0, 0, W, 60], fill=col + (a // 2,)); d.rectangle([0, 0, 50, H], fill=col + (a // 2,))
    d.rectangle([W - 50, 0, W, H], fill=col + (a // 2,))
    d.ellipse([W - 520, H - 520, W + 520, H + 520], outline=col + (a,), width=40)
    d.ellipse([-290, H - 290, 290, H + 290], outline=col + (a,), width=30)
    d.rectangle([BX0, BY0 - 20, BX1, BY0 + 6], fill=col + (a,))
    img.alpha_composite(clip_engine(g.filter(ImageFilter.GaussianBlur(30))))


def react_embers(img, rev, heat):
    """X3 embers: sparks stream up from the band and the gauges; more with rev, blue sparks at the top heat."""
    col = flame_col(heat)
    rnd = random.Random(7)
    def fn(d):
        for _ in range(int(60 + 260 * rev)):
            src = rnd.random()
            if src < 0.5:
                x, y = rnd.uniform(BX0, BX1), BY0 - rnd.uniform(0, 260) * rnd.random()
            elif src < 0.8:
                a = math.radians(rnd.uniform(182, 268)); r = 470 + rnd.uniform(0, 220) * rnd.random()
                x, y = W + r * math.cos(a), H + r * math.sin(a)
            else:
                a = math.radians(rnd.uniform(272, 358)); r = 250 + rnd.uniform(0, 160) * rnd.random()
                x, y = r * math.cos(a), H + r * math.sin(a)
            if 300 < x < 1320 and y < BY0 - 4:
                continue                                   # never over the engine
            s = rnd.uniform(1.5, 4)
            d.line([(x, y), (x + rnd.uniform(-3, 3), y + 10 * s)], fill=col + (220,), width=int(s))
    glow_layer(img, fn, 5)


def reward_ring(img):
    """P1 shock ring: a white-blue ring bursts from the rev hub, the gear number flashes white."""
    def fn(d):
        for r, a in ((260, 220), (330, 150), (400, 90)):
            d.ellipse([W - r, H - r, W + r, H + r], outline=(220, 240, 255, a), width=10)
    glow_layer(img, fn, 14)
    d = ImageDraw.Draw(img, "RGBA")
    d.ellipse([W - 120, H - 120, W + 120, H + 120], fill=(240, 248, 255, 255))
    d.text((W - 58, H - 54), "4", font=F(92), fill=(30, 60, 110), anchor="mm")


def reward_blue(img):
    """P2 blue breath: every flame and the band flash blue-white for 0.4 s (the clean burn), the shift lights go blue."""
    react_flame(img, 0.9, 1.0)
    def fn(d):
        for k in range(10):
            x, y = pt(W, H, 470 + 26, 180 + 90 * (0.05 + 0.9 * k / 9))
            d.ellipse([x - 15, y - 15, x + 15, y + 15], fill=BLUEF + (255,))
    glow_layer(img, fn, 10)


def reward_stamp(img):
    """P3 stamp + streak: the new gear slams in big over the Master, brass chime ring, a streak pip is added."""
    d = ImageDraw.Draw(img, "RGBA")
    def fn(dd):
        dd.text((1660, 560), "4", font=F(260), fill=AMBER + (255,), anchor="mm")
    glow_layer(img, fn, 16)
    d = ImageDraw.Draw(img, "RGBA")
    for k in range(8):                                     # streak pips: perfect shifts in a row
        x = 1560 + k * 34
        d.ellipse([x - 11, 720 - 11, x + 11, 720 + 11], fill=AMBER if k < 5 else (50, 54, 60), outline=(12, 12, 14), width=2)
    d.ellipse([1660 - 150, 560 - 150, 1660 + 150, 560 + 150], outline=AMBER + (160,), width=6)


REACT = [("X1 flame rim", react_flame, "Flames lick off the gauge rims and the band: taller with rev, yellow to orange to blue with heat."),
         ("X2 heat glow", react_glow, "The screen edge and the gauge faces glow from within: warm, then blue at the top. Calm, big."),
         ("X3 embers", react_embers, "Sparks stream up from the console: more with rev, blue sparks at the top heat. Never over the engine.")]
REWARD = [("P1 shock ring", reward_ring, "A white-blue ring bursts out of the rev hub and the new gear flashes: a clean hit you feel."),
          ("P2 blue breath", reward_blue, "Every flame breathes blue-white for 0.4 s and the shift lights turn blue: the engine burns clean."),
          ("P3 stamp + streak", reward_stamp, "The new gear slams in big with a brass ring; a streak pip counts perfect shifts in a row.")]


def option_sheet(title, opts, states, fname):
    tw, th = 980, int(H * 980 / W)
    rows = len(opts)
    cols = len(states)
    sh = Image.new("RGB", (max(1500, 40 + cols * (tw + 30)), 90 + rows * (th + 90)), (22, 24, 27))
    d = ImageDraw.Draw(sh)
    d.text((40, 24), title, font=F(30), fill=TXT)
    for i, (name, fn, why) in enumerate(opts):
        for j, (lab, args) in enumerate(states):
            img = Image.open(PLATE).convert("RGBA")
            heat_gauge(img, heat=args[1] if args else 0.9); rev_gauge(img, rev=args[0] if args else 0.40, lights=8 if args else 3, gear=3 if args else 4)
            band_wave(img)
            fn(img, *args) if args else fn(img)
            if j == cols - 1 or not args:
                img.convert("RGB").save(os.path.join(DST, f"UI - Revving screen v02 - {name}.png"))
            y = 90 + i * (th + 90)
            sh.paste(img.convert("RGB").resize((tw, th), Image.LANCZOS), (40 + j * (tw + 30), y))
            d.text((40 + j * (tw + 30), y + th + 8), f"{name} ({lab})" if lab else name, font=F(22), fill=TXT)
        d.text((40, y + th + 40), why, font=F(22, False), fill=AMBER)
    sh.save(os.path.join(DST, f"UI - Revving screen v02 - {fname}.png"))


def bonus_phase(img, left=0.62):
    """bonus phase (final push, revved into the red for the multiplier): the console goes red, same as the HUD ring.
    The bonus time left is a red arc round the gear hub; the band wave turns red. No words."""
    def fn(d):
        d.arc([W - 478, H - 478, W + 478, H + 478], 180, 270, fill=RED + (255,), width=10)
        d.arc([-258, H - 258, 258, H + 258], 270, 360, fill=RED + (255,), width=8)
        d.line([(BX0, BY0), (BX1, BY0)], fill=RED + (255,), width=4)
    glow_layer(img, fn, 12)
    d = ImageDraw.Draw(img, "RGBA")
    d.arc([W - 140, H - 140, W + 140, H + 140], 180, 270, fill=(60, 30, 28, 255), width=14)
    d.arc([W - 140, H - 140, W + 140, H + 140], 180, 180 + 90 * left, fill=RED + (255,), width=14)


if __name__ == "__main__":
    img = Image.open(PLATE).convert("RGBA")
    heat_gauge(img, heat=0.8); rev_gauge(img, rev=0.9, gear=5, lights=10); band_wave(img, RED)
    react_flame(img, 0.9, 0.72); bonus_phase(img)
    img.convert("RGB").save(os.path.join(DST, "UI - Revving screen v02 - bonus phase.png"))
    band_sheet()
    option_sheet("Revving screen v02: the UI reacts to rev and heat (left: low rev, mid heat / right: high rev, top heat)", REACT,
                 [("low rev, mid heat", (0.35, 0.5)), ("high rev, top heat", (0.85, 0.97))], "reaction options sheet")
    option_sheet("Revving screen v02: the perfect-shift reward (the 0.4 s after a shift lands in the green window)", REWARD,
                 [("", ())], "perfect reward options sheet")
    print("options ok")
