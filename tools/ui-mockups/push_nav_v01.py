"""Final push HUD + Valheim-style navigation, mockups v01 (roadmap job, 6 Dec).
Push: Turnover bar (6 min), rate needle with the 100% mark, shift steps into the red, strain, the hold ring
(bonus timer) readable from the walls. Three moments: at the lever revving / on the wall, ring low / a stall.
Nav: map shows explored ground only, player pins, Home always; compass with a Home tick only (no metres).
No objective markers anywhere. Engine words only. Backgrounds = grey-box renders, upscaled.
Run: python push_nav_v01.py  ->  reports/explore/ui/*.png"""
import math, os, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from wbps2 import PAL, font, text, worn_plate, bar, OUT
from c4_v01 import slot, keycap, verbs, hotbar, ammo, crosshair, HOT, SLOT, GAP, W, H

DST = os.path.join(os.path.dirname(os.path.dirname(OUT)), "explore", "ui")
os.makedirs(DST, exist_ok=True)
GREEN, AMBER, ORANGE, RED = (126, 196, 110), PAL["brass"], (232, 132, 44), PAL["red"]


def bg(name, box, dim=1.0, tint=None, blur=1.2):
    im = Image.open(os.path.join(OUT, name)).convert("RGB").crop(box).resize((W, H), Image.LANCZOS)
    im = im.filter(ImageFilter.GaussianBlur(blur))
    if tint:
        im = Image.blend(im, Image.new("RGB", im.size, tint), 0.25)
    if dim < 1:
        im = Image.blend(Image.new("RGB", im.size, (18, 20, 23)), im, dim)
    return im


LEVER = ("Level Designer - Lever box placement v01.png", (752, 92, 1472, 497))
WALL = ("Art - Forecourt wall v0.png", (60, 712, 437, 924))


def tag(img, s):
    d = ImageDraw.Draw(img, "RGBA")
    w = d.textlength(s, font=font("bcs", 18)) + 24
    d.rectangle([0, 0, w, 30], fill=(18, 20, 23, 210))
    text(d, (10, 4), s, font("bcs", 18), col="bone_d", shadow=False)
    return img


# ---------------- final push ----------------
def step_col(i):
    return AMBER if i < 2 else ORANGE if i < 4 else RED


def push_plate(img, fill, est, rate, step, strain, knock=False):
    """top centre: TURNOVER bar, RATE needle with the 100% mark, 8 shift steps, strain."""
    d = ImageDraw.Draw(img, "RGBA")
    x0, x1, y0 = 640, 1280, 16
    worn_plate(img, (x0, y0, x1, y0 + 132), 61, 2)
    text(d, (x0 + 18, y0 + 12), "TURNOVER", font("stencil", 20), col="bone")
    bx0, bx1 = x0 + 140, x1 - 110
    bar(d, bx0, y0 + 18, bx1 - bx0, 14, fill, "brass")
    text(d, (x1 - 18, y0 + 10), est, font("bc", 22), col="white", anchor="ra")
    # rate scale 0..125 %, mark at 100
    ry = y0 + 58
    text(d, (x0 + 18, ry - 6), "RATE", font("stencil", 18), col="bone_d")
    d.rectangle([bx0, ry, bx1, ry + 8], fill=PAL["lo"], outline=PAL["ink"])
    m = bx0 + (bx1 - bx0) * 100 / 125
    d.rectangle([m - 1, ry - 8, m + 1, ry + 16], fill=PAL["bone"])
    text(d, (m, ry + 18), "100", font("bcs", 14), col="bone_d", anchor="ma", shadow=False)
    nx = bx0 + (bx1 - bx0) * min(rate, 125) / 125
    c = GREEN if rate >= 100 else AMBER
    d.polygon([(nx, ry + 10), (nx - 8, ry - 6), (nx + 8, ry - 6)], fill=c, outline=PAL["ink"])
    text(d, (x1 - 18, ry - 8), f"{rate}%", font("bc", 22), col="white" if rate >= 100 else "brass", anchor="ra")
    # shift steps (x1.1 .. x1.8) + strain
    sy = y0 + 98
    text(d, (x0 + 18, sy - 2), "SHIFT", font("stencil", 18), col="bone_d")
    pw = 34
    for i in range(8):
        px = bx0 + i * (pw + 6)
        on = i < step
        d.rectangle([px, sy, px + pw, sy + 16], fill=step_col(i) if on else (52, 55, 61), outline=PAL["ink"])
        if not on:
            d.rectangle([px + 2, sy + 12, px + pw - 2, sy + 14], fill=step_col(i) + (90,))
    text(d, (bx0 + 8 * (pw + 6) + 6, sy - 4), f"x{1 + step / 10:.1f}", font("bc", 24), col="white", anchor="la")
    if strain is not None:
        sx = bx0 + 8 * (pw + 6) + 64
        text(d, (sx, sy - 2), "STRAIN", font("stencil", 15), col="bone_d")
        bar(d, sx + 64, sy + 3, x1 - 18 - sx - 64, 10, strain / 30, "brass")
        if knock:
            text(d, (x1 - 18, sy + 18), "a face knocks at 30", font("bcs", 15), col="bone_d", anchor="ra", shadow=False)


def lever_glyph(d, cx, cy, col):
    d.line([(cx - 10, cy + 14), (cx + 8, cy - 14)], fill=col, width=5)
    d.ellipse([cx + 3, cy - 21, cx + 15, cy - 9], fill=col)
    d.rectangle([cx - 16, cy + 12, cx + 6, cy + 18], fill=col)


def hold_ring(img, frac, secs, cx=W // 2, cy=206, r=50, low=False, w=10, plate=200):
    """the hold ring (the bonus timer) round the lever glyph: big, centre top, readable from the walls."""
    d = ImageDraw.Draw(img, "RGBA")
    d.ellipse([cx - r - 10, cy - r - 10, cx + r + 10, cy + r + 10], fill=(28, 30, 34, plate), outline=PAL["ink"], width=2)
    d.arc([cx - r, cy - r, cx + r, cy + r], 0, 360, fill=(70, 73, 80), width=w)
    if frac > 0:
        d.arc([cx - r, cy - r, cx + r, cy + r], -90, -90 + 360 * frac, fill=RED if low else AMBER, width=w)
    lever_glyph(d, cx, cy - 6, PAL["bone"])
    text(d, (cx, cy + 26), secs, font("bc", 22), col="white" if not low else "bone", anchor="mm")
    text(d, (cx, cy + r + 24), "HOLD", font("stencil", 15), col="bone_d", anchor="mm")


def health(img, frac):
    d = ImageDraw.Draw(img, "RGBA")
    worn_plate(img, (24, H - 76, 344, H - 8), 23, 2)
    text(d, (40, H - 66), "BODY", font("stencil", 17), col="bone_d")
    bar(d, 40, H - 38, 288, 14, frac, "brass")


def moment_lever():
    img = bg(*LEVER)
    d = ImageDraw.Draw(img, "RGBA")
    push_plate(img, 0.31, "4:08 to go", 104, 4, 12)
    hold_ring(img, 1.0, "0:50")
    verbs(d, W // 2, 967, "Lever", [("LMB hold", "Rev"), ("E", "Shift up"), ("Esc", "Let go")])
    hotbar(img, 1004, HOT, None)
    return tag(img, "Final push v01  1. at the lever, revving: step 4 (x1.4), strain climbing, hold ring full")


def swarm(d, n, seed, area):
    R = random.Random(seed)
    x0, y0, x1, y1 = area
    for _ in range(n):
        x, y = R.uniform(x0, x1), R.uniform(y0, y1)
        s = 6 + (y - y0) / (y1 - y0) * 14
        d.ellipse([x - s, y - s * 0.6, x + s, y + s * 0.6], fill=(30, 28, 26, 230))
        d.line([(x - s, y), (x - s * 1.6, y + s * 0.5)], fill=(30, 28, 26, 230), width=2)


def moment_wall(ring_style="A"):
    img = bg(*WALL, tint=(60, 40, 30))
    d = ImageDraw.Draw(img, "RGBA")
    swarm(d, 60, 3, (560, 470, 1500, 640))
    push_plate(img, 0.58, "2:47 to go", 101, 4, None)
    if ring_style == "A":
        hold_ring(img, 0.16, "0:07", low=True)
    crosshair(d, W // 2, H // 2 - 40)
    if ring_style == "B":                                   # option B: a thin arc round the crosshair
        cx, cy, r = W // 2, H // 2 - 40, 56
        d.arc([cx - r, cy - r, cx + r, cy + r], 0, 360, fill=(70, 73, 80, 160), width=5)
        d.arc([cx - r, cy - r, cx + r, cy + r], -90, -90 + 360 * 0.16, fill=RED, width=5)
        text(d, (cx + r + 10, cy - r + 4), "0:07", font("bc", 20), col="bone")
    ammo(img); health(img, 0.7)
    verbs(d, W // 2, 967, "Pistol", [("LMB", "Shoot"), ("RMB", "Aim"), ("R", "Reload")])
    hotbar(img, 1004, HOT, 0)
    return tag(img, "Final push v01  2. out on the wall, hold ring low (0:07): red + the rising whistle-tone; step 4 still held")


def moment_stall():
    img = bg(*LEVER, tint=(40, 60, 80), dim=0.8)
    d = ImageDraw.Draw(img, "RGBA")
    push_plate(img, 0.44, "3:40 to go", 61, 0, 0)
    hold_ring(img, 0.0, "0:00")
    # STALL band + crank rhythm (S1.3)
    y = 470
    worn_plate(img, (W // 2 - 300, y, W // 2 + 300, y + 128), 71, 2)
    text(d, (W // 2, y + 30), "STALL", font("stencil", 44), col="white", anchor="mm")
    text(d, (W // 2, y + 66), "The engine coasts down. Crank it back in rhythm.", font("bcs", 20), anchor="mm")
    bar(d, W // 2 - 220, y + 92, 440, 14, 0.3, "brass")
    for i in range(1, 10):
        tx = W // 2 - 220 + i * 44
        d.line([(tx, y + 90), (tx, y + 108)], fill=PAL["ink"], width=2)
    text(d, (W // 2 + 232, y + 99), "3 / 10 s", font("bc", 18), anchor="lm")
    # scar toast (bottom left above body)
    worn_plate(img, (24, H - 140, 420, H - 92), 24, 2, rivets=False)
    text(d, (40, H - 116), "West face scarred: -5% for this push", font("bcs", 19), anchor="lm")
    health(img, 0.9)
    verbs(d, W // 2, 967, "Crank", [("E", "Crank on the beat"), ("Esc", "Let go")])
    hotbar(img, 1004, HOT, None)
    return tag(img, "Final push v01  3. a stall: shift steps gone (x1.0), hold ring empty, crank restart 8-12 s")


def options_sheet(a, b, la, lb, title, pick_a=True):
    sh = Image.new("RGB", (W, 700), (24, 26, 30))
    d = ImageDraw.Draw(sh, "RGBA")
    text(d, (40, 22), title, font("bc", 34), col="bone")
    for i, (im, lab) in enumerate(((a, la), (b, lb))):
        x = 40 + i * 940
        sh.paste(im.resize((900, 506), Image.LANCZOS), (x, 120))
        pk = (i == 0) == pick_a
        text(d, (x, 80), lab + ("   (pick)" if pk else ""), font("bc", 26), col="brass" if pk else "bone_d")
    return sh


# ---------------- navigation ----------------
def noise(w, h, seed, octaves=5):
    rng = np.random.default_rng(seed)
    out = np.zeros((h, w))
    for o in range(octaves):
        s = 2 ** (o + 2)
        g = rng.random((s + 1, s + 1))
        im = Image.fromarray((g * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC)
        out += np.asarray(im, float) / 255 / (2 ** o)
    return out / out.max()


def world_map(style="A"):
    mw, mh = 1440, 860
    hgt = noise(mw, mh, 7)
    if style == "A":     # ink on bone paper
        water, land, hill, ink, fog = (150, 168, 172), (214, 202, 172), (190, 176, 140), (64, 52, 40), (38, 36, 34)
    elif style == "C":   # v02: cold survey sheet - grey paper, frozen lakes
        water, land, hill, ink, fog = (222, 228, 230), (192, 191, 185), (172, 172, 168), (46, 48, 52), (26, 28, 31)
    else:                # etched cast-steel plate
        water, land, hill, ink, fog = (44, 52, 60), (88, 92, 100), (104, 108, 116), (220, 212, 192), (22, 24, 27)
    a = np.zeros((mh, mw, 3), np.uint8)
    a[:] = land
    a[hgt < 0.42] = water
    a[hgt > 0.62] = hill
    m = Image.fromarray(a)
    d = ImageDraw.Draw(m, "RGBA")
    edge = (np.abs(hgt - 0.42) < 0.004) | (np.abs(hgt - 0.62) < 0.003) | (np.abs(hgt - 0.72) < 0.003)
    ys, xs = np.nonzero(edge)
    for x, y in zip(xs[::2], ys[::2]):
        d.point((int(x), int(y)), fill=ink)
    R = random.Random(5)
    if style == "C":
        for _ in range(90):                                 # ice cracks on the frozen lakes
            x, y = R.randrange(mw), R.randrange(mh)
            if hgt[y, x] < 0.4:
                for _ in range(3):
                    a2 = R.uniform(0, 6.28); L = R.uniform(10, 34)
                    d.line([(x, y), (x + L * math.cos(a2), y + L * math.sin(a2))], fill=(120, 130, 138, 200), width=1)
    for _ in range(140):                                    # trees (A/B) or Stems: thin rods (C)
        x, y = R.randrange(mw), R.randrange(mh)
        if 0.45 < hgt[y, x] < 0.6:
            if style == "C":
                d.line([(x, y), (x, y - 9)], fill=ink + (170,), width=1)
            else:
                d.line([(x, y), (x, y - 6)], fill=ink + (160,), width=1); d.line([(x - 3, y - 2), (x, y - 7), (x + 3, y - 2)], fill=ink + (160,))
    # explored mask: Home and the walked trails
    mask = Image.new("L", (mw, mh), 0)
    md = ImageDraw.Draw(mask)
    cand = [(x, y) for y in range(380, 620, 6) for x in range(520, 820, 6) if 0.5 < hgt[y, x] < 0.58]
    home = min(cand, key=lambda p: (p[0] - 660) ** 2 + (p[1] - 500) ** 2)
    md.ellipse([home[0] - 150, home[1] - 130, home[0] + 150, home[1] + 130], fill=255)
    for seed, n in ((1, 40), (2, 30), (4, 26)):
        Rw = random.Random(seed); x, y = home; ang = Rw.uniform(0, 6.28)
        for _ in range(n):
            ang += Rw.uniform(-0.5, 0.5); x += 16 * math.cos(ang); y += 16 * math.sin(ang)
            md.ellipse([x - 70, y - 70, x + 70, y + 70], fill=255)
    mask = mask.filter(ImageFilter.GaussianBlur(14))
    fogim = Image.new("RGB", (mw, mh), fog)
    m = Image.composite(m, fogim, mask)
    d = ImageDraw.Draw(m, "RGBA")
    # Home: always shown (the Engine glyph)
    hx, hy = home
    d.rectangle([hx - 16, hy - 16, hx + 16, hy + 16], fill=PAL["brass"], outline=ink, width=3)
    d.rectangle([hx - 6, hy - 6, hx + 6, hy + 6], fill=ink)
    text(d, (hx, hy + 30), "HOME", font("stencil", 18), col="bone" if style == "B" else "ink", anchor="mm", shadow=False)
    # player pins (placed + named by the player)
    mk = np.asarray(mask)
    Rp = random.Random(11)
    spots = [(x, y) for y in range(40, mh - 40, 10) for x in range(40, mw - 200, 10) if mk[y, x] > 230 and hgt[y, x] > 0.45
             and (x - hx) ** 2 + (y - hy) ** 2 > 120 ** 2]
    Rp.shuffle(spots); used = []
    for s in spots:
        if all((s[0] - u[0]) ** 2 + (s[1] - u[1]) ** 2 > 160 ** 2 for u in used):
            used.append(s)
    pins = list(zip(used, ("pick", "pick", "mark", "dot", "cross"), ("iron here", "copper hill", "nest, big", "old wall", "")))
    for (x, y), k, lab in pins:
        c = ink
        if k == "dot":
            d.ellipse([x - 7, y - 7, x + 7, y + 7], fill=c)
        elif k == "cross":
            d.line([(x - 8, y - 8), (x + 8, y + 8)], fill=c, width=4); d.line([(x - 8, y + 8), (x + 8, y - 8)], fill=c, width=4)
        elif k == "pick":
            d.line([(x - 9, y + 9), (x + 6, y - 6)], fill=c, width=4); d.arc([x - 2, y - 14, x + 16, y + 4], 180, 360, fill=c, width=4)
        elif k == "mark":
            d.polygon([(x, y - 11), (x + 10, y + 8), (x - 10, y + 8)], outline=c, width=3)
        if lab:
            text(d, (x + 14, y - 2), lab, font("bcs", 18), col="bone" if style == "B" else "ink", anchor="lm", shadow=False)
    # the player (arrow), facing NE
    px, py = hx + 130, hy + 60
    d.polygon([(px + 14, py - 14), (px - 10, py - 2), (px - 2, py + 2), (px + 2, py + 10)], fill=PAL["brass"], outline=ink)
    return m


def map_screen(style="A"):
    img = bg(*WALL, dim=0.35, blur=4)
    d = ImageDraw.Draw(img, "RGBA")
    mx, my = 160, 70
    worn_plate(img, (mx - 24, my - 24, mx + 1440 + 24, my + 860 + 24), 81, 2)
    img.paste(world_map(style), (mx, my))
    # compass rose N
    d.polygon([(mx + 1400, my + 40), (mx + 1390, my + 70), (mx + 1410, my + 70)], fill=PAL["bone"])
    text(d, (mx + 1400, my + 84), "N", font("stencil", 20), col="bone", anchor="mm", shadow=False)
    # pin bar + help (bottom)
    y = my + 860 + 34
    text(d, (mx, y + 14), "PINS", font("stencil", 20), col="bone")
    for i, k in enumerate(("dot", "cross", "pick", "mark")):
        x = mx + 90 + i * 64
        slot(img, x, y - 6, size=44, empty=True, sel=(i == 2))
    gl = ImageDraw.Draw(img, "RGBA")
    for i, k in enumerate(("dot", "cross", "pick", "mark")):
        cx, cy = mx + 112 + i * 64, y + 16
        c = PAL["bone"]
        if k == "dot":
            gl.ellipse([cx - 6, cy - 6, cx + 6, cy + 6], fill=c)
        elif k == "cross":
            gl.line([(cx - 7, cy - 7), (cx + 7, cy + 7)], fill=c, width=3); gl.line([(cx - 7, cy + 7), (cx + 7, cy - 7)], fill=c, width=3)
        elif k == "pick":
            gl.line([(cx - 8, cy + 8), (cx + 5, cy - 5)], fill=c, width=3); gl.arc([cx - 2, cy - 12, cx + 14, cy + 4], 180, 360, fill=c, width=3)
        elif k == "mark":
            gl.polygon([(cx, cy - 10), (cx + 9, cy + 7), (cx - 9, cy + 7)], outline=c, width=3)
        else:
            gl.line([(cx - 8, cy), (cx + 8, cy)], fill=c, width=3)
    text(d, (mx + 380, y + 14), "Right click: place a pin and name it   Click a pin: rename / remove   Wheel: zoom   Drag: pan   M / Esc: close",
         font("bcs", 19), col="bone_d", anchor="lm")
    lab = "ink on bone paper" if style == "A" else "etched cast-steel plate"
    return tag(img, f"Navigation v01  map {style}: {lab}. Explored ground only, your pins, Home always. No markers.")


def strip_compass(img, heading, home_bearing):
    d = ImageDraw.Draw(img, "RGBA")
    w, cx, y = 640, W // 2, 18
    worn_plate(img, (cx - w // 2 - 10, y, cx + w // 2 + 10, y + 44), 91, 2, rivets=False)
    span = 160                                                   # degrees shown
    def X(b):
        dd = (b - heading + 540) % 360 - 180
        return cx + dd / span * w if abs(dd) < span / 2 else None
    for b in range(0, 360, 15):
        x = X(b)
        if x is None:
            continue
        lab = {0: "N", 90: "E", 180: "S", 270: "W"}.get(b)
        if lab:
            text(d, (x, y + 22), lab, font("stencil", 22), col="bone", anchor="mm", shadow=False)
        else:
            d.line([(x, y + 14 + (0 if b % 45 else -4)), (x, y + 30)], fill=PAL["bone_d"], width=2)
    hx = X(home_bearing)
    if hx is not None:
        d.rectangle([hx - 8, y + 4, hx + 8, y + 20], fill=PAL["brass"], outline=PAL["ink"], width=2)
        d.rectangle([hx - 2, y + 10, hx + 2, y + 14], fill=PAL["ink"])
    d.polygon([(cx, y + 44), (cx - 7, y + 54), (cx + 7, y + 54)], fill=PAL["bone"])


def dial_compass(img, heading, home_bearing):
    d = ImageDraw.Draw(img, "RGBA")
    cx, cy, r = 110, H - 200, 70
    d.ellipse([cx - r - 6, cy - r - 6, cx + r + 6, cy + r + 6], fill=(40, 43, 48, 230), outline=PAL["ink"], width=3)
    for lab, b in (("N", 0), ("E", 90), ("S", 180), ("W", 270)):
        a = math.radians(b - heading - 90)
        text(d, (cx + (r - 14) * math.cos(a), cy + (r - 14) * math.sin(a)), lab, font("stencil", 18), col="bone", anchor="mm", shadow=False)
    a = math.radians(home_bearing - heading - 90)
    hx, hy = cx + (r + 2) * math.cos(a), cy + (r + 2) * math.sin(a)
    d.rectangle([hx - 7, hy - 7, hx + 7, hy + 7], fill=PAL["brass"], outline=PAL["ink"], width=2)
    d.polygon([(cx, cy - 22), (cx - 6, cy + 4), (cx + 6, cy + 4)], fill=PAL["bone"])


def compass_frame(style):
    img = bg(*WALL)
    d = ImageDraw.Draw(img, "RGBA")
    if style == "A":
        strip_compass(img, 20, 330)
    else:
        dial_compass(img, 20, 330)
    crosshair(d); health(img, 1.0)
    verbs(d, W // 2, 967, "Pry bar", [("LMB", "Pry"), ("RMB", "Brace")])
    hotbar(img, 1004, HOT, None)
    return img


if __name__ == "__main__":
    moment_lever().save(os.path.join(DST, "UI - Final push HUD 1 lever v01.png"))
    moment_wall("A").save(os.path.join(DST, "UI - Final push HUD 2 wall v01.png"))
    moment_stall().save(os.path.join(DST, "UI - Final push HUD 3 stall v01.png"))
    options_sheet(moment_wall("A"), moment_wall("B"), "A. Hold ring centre top, under the Turnover plate",
                  "B. Thin hold arc round the crosshair", "Final push: where the hold ring lives (both on the wall, 0:07 left)").save(
        os.path.join(DST, "UI - Final push hold ring options v01.png"))
    map_screen("A").save(os.path.join(DST, "UI - Navigation map A v01.png"))
    map_screen("B").save(os.path.join(DST, "UI - Navigation map B v01.png"))
    options_sheet(tag(compass_frame("A"), "A strip"), tag(compass_frame("B"), "B dial"), "A. Strip, top centre (Home tick only)",
                  "B. Small dial, bottom left above BODY", "Navigation: the compass (Home is the yellow square; no metres, no markers)").save(
        os.path.join(DST, "UI - Navigation compass options v01.png"))
    print("ok")
