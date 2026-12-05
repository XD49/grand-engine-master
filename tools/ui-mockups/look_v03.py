"""UI look pass v03 (6 Dec): the push HUD + map + compass in two looks that belong to the world.
Layout and information = v02 (accepted). Only the look changes.
  Direction 1 "Instruments": every readout is a gauge from the lever-box family (sight-glass tube, needle dial,
    lamp row, drum counters) on forged, riveted steel plates.
  Direction 2 "Carved": almost no plates; thin engraved bone lines laid on the picture, glyphs for words,
    lamps for state, and less on screen at rest.
Light language: amber = alive/running, cold white = the Hands, dark = dead/stalled, red = danger only.
Hazard yellow only for the Master's own things (the player arrow, the BODY stripe).
Run: python look_v03.py  ->  reports/explore/ui/UI - Look v03 *.png (comparison sheet first)"""
import math, os, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops, ImageFont
import push_nav_v01 as V1
from push_nav_v01 import bg, LEVER, WALL, swarm, tag, world_map, DST
from wbps2 import PAL, FONTS
import c4_v01 as C
from c4_v01 import HOT, SLOT, GAP, W, H

INK = (14, 15, 17)
BONE = (226, 216, 192)
BONE_D = (172, 163, 144)
ENG = (200, 190, 166)                                   # paint-filled engraving
AMB = dict(rim=(140, 70, 8), mid=(240, 152, 42), hot=(255, 232, 172))
REDL = dict(rim=(96, 16, 10), mid=(206, 46, 28), hot=(255, 168, 136))
COLD = dict(rim=(84, 104, 124), mid=(188, 212, 232), hot=(246, 250, 255))
LAMPS = {"amber": AMB, "red": REDL, "cold": COLD}
HAZ = PAL["brass"]                                      # the Master's coat yellow, only for his own things

_fc = {}


def fd(px, w=760):
    """Big Shoulders Display (not the stencil): reads as stamped/engraved capitals."""
    k = (px, w)
    if k not in _fc:
        f = ImageFont.truetype(os.path.join(FONTS, "BigShouldersDisplay/BigShouldersDisplay[wght].ttf"), px)
        f.set_variation_by_axes([w])
        _fc[k] = f
    return _fc[k]


def fb(px):
    return ImageFont.truetype(os.path.join(FONTS, "BarlowCondensed/BarlowCondensed-SemiBold.ttf"), px)


# ---------------- light ----------------
G = {"layer": None}


def new_glow():
    G["layer"] = Image.new("RGB", (W, H), 0)


def glow(cx, cy, r, col, k=1.0):
    gd = ImageDraw.Draw(G["layer"])
    gd.ellipse([cx - r, cy - r, cx + r, cy + r], fill=tuple(int(c * k) for c in col))


def glow_line(pts, width, col, k=1.0):
    ImageDraw.Draw(G["layer"]).line(pts, fill=tuple(int(c * k) for c in col), width=width)


def lit(img):
    g = G["layer"]
    a = g.filter(ImageFilter.GaussianBlur(18))
    b = g.filter(ImageFilter.GaussianBlur(5))
    return ImageChops.add(ImageChops.add(img, a.point(lambda v: int(v * 0.55))), b.point(lambda v: int(v * 0.35)))


def lamp(d, cx, cy, r, state, bezel=True, dark_tint="amber"):
    """a glass lamp: lit (amber/red/cold) with a hot spot and glow, or dead dark glass."""
    if bezel:
        d.ellipse([cx - r - 4, cy - r - 4, cx + r + 4, cy + r + 4], fill=(44, 46, 50), outline=INK)
        d.arc([cx - r - 3, cy - r - 3, cx + r + 3, cy + r + 3], 140, 320, fill=(128, 132, 138), width=2)
    if state in LAMPS:
        c = LAMPS[state]
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=c["rim"])
        d.ellipse([cx - r * 0.8, cy - r * 0.85, cx + r * 0.75, cy + r * 0.7], fill=c["mid"])
        d.ellipse([cx - r * 0.45, cy - r * 0.55, cx + r * 0.2, cy + r * 0.1], fill=c["hot"])
        glow(cx, cy, r * 1.4, c["mid"], 0.9)
    else:
        t = LAMPS[dark_tint]["rim"]
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=tuple(int(18 + v * 0.22) for v in t))
        d.ellipse([cx - r * 0.55, cy - r * 0.6, cx - r * 0.15, cy - r * 0.25], fill=(255, 255, 255, 46))


# ---------------- metal ----------------
def forged(img, box, seed, chamfer=10, rivet_step=110, rivets=True):
    """forged steel: soft hammered unevenness, chamfered corners, worn bright edges, domed rivets, rust bleed."""
    x0, y0, x1, y1 = [int(v) for v in box]
    w, h = x1 - x0, y1 - y0
    R = np.random.RandomState(seed)
    yy = np.linspace(0, 1, h)[:, None]
    base = np.array([88, 92, 99])[None, None, :] * (1.02 - 0.28 * yy[..., None])
    lo = R.rand(max(2, h // 22), max(2, w // 22))
    lo = np.asarray(Image.fromarray((lo * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC), float) / 255 - 0.5
    a = np.clip(base + lo[..., None] * 16, 0, 255)
    pl = Image.fromarray(a.astype(np.uint8), "RGB")
    d = ImageDraw.Draw(pl, "RGBA")
    rnd = random.Random(seed)
    for _ in range(w * h // 2600):                                  # hammer marks
        cx, cy, r = rnd.uniform(0, w), rnd.uniform(0, h), rnd.uniform(5, 14)
        d.ellipse([cx - r, cy - r * 0.7, cx + r, cy + r * 0.7], fill=(0, 0, 0, 22) if rnd.random() < 0.5 else (255, 255, 255, 14))
    for _ in range(w // 40):                                        # scratches
        sx, sy = rnd.uniform(8, w - 40), rnd.uniform(6, h - 6)
        L, an = rnd.uniform(12, 40), rnd.uniform(-0.4, 0.4)
        d.line([(sx, sy), (sx + L * math.cos(an), sy + L * math.sin(an))], fill=(190, 194, 200, 60), width=1)
    c = chamfer
    poly = [(c, 0), (w - c - 1, 0), (w - 1, c), (w - 1, h - c - 1), (w - c - 1, h - 1), (c, h - 1), (0, h - c - 1), (0, c)]
    d.line(poly[7:] + poly[:3], fill=(150, 154, 160), width=3)       # bevel: lit top-left
    d.line(poly[2:7], fill=(34, 36, 40), width=3)                    # dark bottom-right
    for _ in range((w + h) // 9):                                   # worn bright edge
        if rnd.random() < 0.5:
            ex, ey = rnd.uniform(c, w - c), rnd.choice((2, h - 3))
        else:
            ex, ey = rnd.choice((2, w - 3)), rnd.uniform(c, h - c)
        d.line([(ex, ey), (ex + rnd.uniform(2, 9), ey)], fill=(176, 178, 182, 170), width=1)
    if rivets:
        pts = []
        n = max(2, w // rivet_step)
        for i in range(n + 1):
            px = 16 + (w - 32) * i / n
            pts += [(px, 9), (px, h - 10)]
        if h > 90:
            pts += [(9, h / 2), (w - 10, h / 2)]
        for (rx, ry) in pts:
            if rnd.random() < 0.35:
                d.line([(rx, ry + 4), (rx + rnd.uniform(-1, 1), ry + rnd.uniform(8, 18))], fill=(122, 70, 36, 70), width=3)
            d.ellipse([rx - 5, ry - 5, rx + 5, ry + 5], fill=(30, 32, 36))
            d.ellipse([rx - 4, ry - 4, rx + 4, ry + 4], fill=(104, 106, 112))
            d.ellipse([rx - 3, ry - 3, rx, ry], fill=(186, 188, 192))
    m = Image.new("L", (w, h), 0)
    ImageDraw.Draw(m).polygon(poly, fill=255)
    img.paste(pl, (x0, y0), m)
    ImageDraw.Draw(img).line([(x0 + p[0], y0 + p[1]) for p in poly + [poly[0]]], fill=INK, width=2)


def inset(d, box, fill=(20, 21, 24)):
    """a recessed window cut into the plate."""
    x0, y0, x1, y1 = box
    d.rectangle(box, fill=fill)
    d.line([(x0, y1), (x0, y0), (x1, y0)], fill=(8, 8, 10), width=2)
    d.line([(x0 + 1, y1 + 1), (x1 + 1, y1 + 1), (x1 + 1, y0 + 1)], fill=(140, 144, 150), width=1)


def engr(d, xy, s, px, col=ENG, anchor="la", w=760):
    """letters stamped into metal and paint-filled: dark cut above-left, lit lip below-right."""
    x, y = xy
    f = fd(px, w)
    d.text((x - 1, y - 1), s, font=f, fill=INK, anchor=anchor)
    d.text((x + 1, y + 1), s, font=f, fill=(132, 136, 142), anchor=anchor)
    d.text((x, y), s, font=f, fill=col, anchor=anchor)


def carve(d, xy, s, px, col=BONE, anchor="la", w=640):
    """letters cut into the picture: bone, with a soft dark cut shadow."""
    x, y = xy
    f = fd(px, w)
    for dx, dy in ((0, 2), (1, 2), (-1, 1), (1, 1)):
        d.text((x + dx, y + dy), s, font=f, fill=(0, 0, 0, 150), anchor=anchor)
    d.text((x, y), s, font=f, fill=col, anchor=anchor)


def cline(d, pts, col=BONE, width=2):
    """an engraved line on the picture."""
    d.line([(x + 1, y + 2) for x, y in pts], fill=(0, 0, 0, 150), width=width + 1)
    d.line(pts, fill=col, width=width)


def drum(d, x, y, s, ch=30, cw=21, anchor="l"):
    """drum counter: one rolled cylinder per digit in a recessed window."""
    n = sum(1 for c in s if c not in ":.")
    tw = n * cw + sum(8 for c in s if c in ":.")
    if anchor == "r":
        x -= tw + 6
    elif anchor == "m":
        x -= (tw + 6) // 2
    inset(d, (x, y, x + tw + 6, y + ch), fill=(12, 12, 14))
    cx = x + 3
    f = fd(int(ch * 0.82), 800)
    for c in s:
        if c in ":.":
            for dy in ((ch * 0.35, ch * 0.65) if c == ":" else (ch * 0.78,)):
                d.rectangle([cx + 2, y + dy - 2, cx + 5, y + dy + 1], fill=BONE)
            cx += 8
            continue
        for k in range(ch - 4):                                     # cylinder shading
            t = abs(k - (ch - 4) / 2) / ((ch - 4) / 2)
            v = int(58 - 40 * t * t)
            d.line([(cx + 1, y + 2 + k), (cx + cw - 2, y + 2 + k)], fill=(v, v - 2, v - 6))
        d.text((cx + cw / 2, y + ch / 2 + 1), c, font=f, fill=BONE, anchor="mm")
        cx += cw
    return x


def tube(img, d, box, frac, dead=False, marks=6):
    """horizontal sight-glass: brass end caps, amber liquid with a meniscus, a glass highlight, engraved marks."""
    x0, y0, x1, y1 = box
    inset(d, (x0 - 2, y0 - 2, x1 + 2, y1 + 2), fill=(16, 18, 20))
    hh = y1 - y0
    fx = x0 + 12 + (x1 - x0 - 24) * frac
    if frac > 0:
        for k in range(hh - 6):
            t = abs(k - (hh - 6) / 2) / ((hh - 6) / 2)
            base = (120, 70, 20) if dead else (236, 146, 38)
            col = tuple(int(v * (1.05 - 0.45 * t * t)) for v in base)
            d.line([(x0 + 12, y0 + 3 + k), (fx, y0 + 3 + k)], fill=col)
        d.line([(fx, y0 + 4), (fx, y1 - 4)], fill=(255, 226, 160) if not dead else (150, 100, 50), width=2)
        if not dead:
            glow_line([(x0 + 12, (y0 + y1) / 2), (fx, (y0 + y1) / 2)], hh, AMB["mid"], 0.55)
    d.line([(x0 + 14, y0 + 6), (x1 - 14, y0 + 6)], fill=(255, 255, 255, 60), width=3)     # glass highlight
    for xe in (x0, x1 - 12):                                                              # brass caps
        d.rectangle([xe, y0 - 4, xe + 12, y1 + 4], fill=(132, 100, 52), outline=INK)
        d.line([(xe + 2, y0 - 2), (xe + 2, y1 + 2)], fill=(206, 170, 104), width=2)
    for i in range(1, marks):
        mx = x0 + 12 + (x1 - x0 - 24) * i / marks
        d.line([(mx, y1 + 5), (mx, y1 + 11)], fill=INK, width=2)
        d.line([(mx + 1, y1 + 5), (mx + 1, y1 + 11)], fill=(132, 136, 142), width=1)


def needle_dial(d, cx, cy, r, val, vmax=125, mark=100, dead=False):
    """half-dial, dark face, bone ticks, the 100 cut deep and engraved; bone needle."""
    d.pieslice([cx - r - 6, cy - r - 6, cx + r + 6, cy + r + 6], 180, 360, fill=(40, 42, 46), outline=INK)
    d.pieslice([cx - r, cy - r, cx + r, cy + r], 180, 360, fill=(18, 19, 22))
    for i in range(0, vmax + 1, 25 // 2 + 0):
        pass
    for v in range(0, vmax + 1, 5):
        a = math.radians(180 + 180 * v / vmax)
        L = 9 if v % 25 == 0 else 4
        d.line([(cx + (r - 2) * math.cos(a), cy + (r - 2) * math.sin(a)), (cx + (r - 2 - L) * math.cos(a), cy + (r - 2 - L) * math.sin(a))],
               fill=BONE_D, width=2 if v % 25 == 0 else 1)
    a = math.radians(180 + 180 * mark / vmax)
    d.line([(cx + (r + 5) * math.cos(a), cy + (r + 5) * math.sin(a)), (cx + (r - 16) * math.cos(a), cy + (r - 16) * math.sin(a))], fill=BONE, width=4)
    d.text((cx + (r + 16) * math.cos(a), cy + (r + 16) * math.sin(a)), "100", font=fd(14, 800), fill=BONE, anchor="mm")
    if val is not None:
        a = math.radians(180 + 180 * min(val, vmax) / vmax)
        d.line([(cx, cy), (cx + (r - 6) * math.cos(a), cy + (r - 6) * math.sin(a))], fill=(120, 116, 108) if dead else BONE, width=3)
    d.ellipse([cx - 6, cy - 6, cx + 6, cy + 6], fill=(132, 100, 52), outline=INK)
    d.line([(cx - r - 6, cy), (cx + r + 6, cy)], fill=INK, width=2)


def step_state(i, step):
    if i >= step:
        return None
    return "amber" if i < 4 else "red"


def step_tint(i):
    return "amber" if i < 4 else "red"


def lever_glyph(d, cx, cy, col, s=1.0):
    d.line([(cx - 10 * s, cy + 14 * s), (cx + 8 * s, cy - 14 * s)], fill=col, width=int(5 * s))
    d.ellipse([cx + 3 * s, cy - 21 * s, cx + 15 * s, cy - 9 * s], fill=col)
    d.rectangle([cx - 16 * s, cy + 12 * s, cx + 6 * s, cy + 18 * s], fill=col)


# ================= Direction 1: INSTRUMENTS =================
def i_push(img, fill, est, rate, step, strain, dead=False):
    d = ImageDraw.Draw(img, "RGBA")
    x0, x1, y0, y1 = 596, 1324, 10, 168
    forged(img, (x0, y0, x1, y1), 61)
    d = ImageDraw.Draw(img, "RGBA")
    engr(d, (x0 + 22, y0 + 20), "TURNOVER", 22)
    tube(img, d, (x0 + 140, y0 + 18, x1 - 132, y0 + 46), fill, dead=dead)
    drum(d, x1 - 22, y0 + 16, est, anchor="r")
    # rate dial + drum
    needle_dial(d, x0 + 84, y0 + 140, 54, rate, dead=dead)
    engr(d, (x0 + 84, y0 + 150), "RATE", 15, anchor="mm")
    drum(d, x0 + 150, y0 + 108, f"{rate:03d}", ch=26, cw=18)
    # shift lamps
    sx = x0 + 250
    engr(d, (sx, y0 + 70), "SHIFT", 17)
    for i in range(8):
        lamp(d, sx + 14 + i * 38, y0 + 120, 13, None if dead else step_state(i, step), dark_tint=step_tint(i))
    d.line([(sx + 14 + 3.5 * 38 + 19, y0 + 96), (sx + 14 + 3.5 * 38 + 19, y0 + 144)], fill=INK, width=2)   # cut between safe and deep
    engr(d, (sx + 324, y0 + 102), "x", 18, col=BONE_D)
    drum(d, sx + 340, y0 + 104, f"{1 + step / 10:.1f}", ch=28, cw=19)
    # strain: small upright sight-glass with the knock line
    if strain is not None:
        tx = x1 - 48
        inset(d, (tx - 9, y0 + 62, tx + 9, y0 + 146), fill=(16, 18, 20))
        k = strain / 30
        if k > 0:
            d.rectangle([tx - 6, y0 + 143 - 78 * k, tx + 6, y0 + 143], fill=(206, 128, 36))
            glow(tx, y0 + 143 - 39 * k, 12, AMB["mid"], 0.4)
        d.line([(tx - 14, y0 + 64), (tx + 14, y0 + 64)], fill=REDL["mid"], width=3)   # knock at 30: danger
        engr(d, (tx - 18, y0 + 66), "STRAIN", 13, col=BONE_D, anchor="rm")
        engr(d, (tx - 18, y0 + 84), "knock", 13, col=BONE_D, anchor="rm", w=500)


def i_hold(img, frac, secs, low=False, cx=W // 2, cy=246, r=50):
    """the hold dial: a wound clock-spring sector in lit glass, red under 10 s; drum counter below."""
    d = ImageDraw.Draw(img, "RGBA")
    forged(img, (cx - r - 22, cy - r - 24, cx + r + 22, cy + r + 56), 77, chamfer=16, rivet_step=200)
    d = ImageDraw.Draw(img, "RGBA")
    d.ellipse([cx - r - 6, cy - r - 6, cx + r + 6, cy + r + 6], fill=(40, 42, 46), outline=INK, width=2)
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(16, 17, 20))
    st = "red" if low else "amber"
    if frac > 0:
        c = LAMPS[st]
        d.pieslice([cx - r + 3, cy - r + 3, cx + r - 3, cy + r - 3], -90, -90 + 360 * frac, fill=c["rim"])
        d.pieslice([cx - r + 7, cy - r + 7, cx + r - 7, cy + r - 7], -90, -90 + 360 * frac, fill=c["mid"])
        d.ellipse([cx - r + 18, cy - r + 18, cx + r - 18, cy + r - 18], fill=(16, 17, 20))
        a = math.radians(-90 + 180 * frac)
        glow(cx + (r - 12) * math.cos(a), cy + (r - 12) * math.sin(a), 26, c["mid"], 0.8)
    for i in range(10):
        a = math.radians(-90 + 36 * i)
        d.line([(cx + (r - 1) * math.cos(a), cy + (r - 1) * math.sin(a)), (cx + (r - 9) * math.cos(a), cy + (r - 9) * math.sin(a))], fill=BONE_D, width=2)
    lever_glyph(d, cx, cy, ENG, 0.8)
    drum(d, cx, cy + r + 14, secs, ch=28, cw=19, anchor="m")
    engr(d, (cx, cy - r - 13), "HOLD", 14, col=BONE_D, anchor="mm")


def i_tagkey(d, x, y, k):
    """a stamped brass tag for a key."""
    f = fd(19, 800)
    w = max(30, int(d.textlength(k, font=f)) + 16)
    d.rectangle([x, y, x + w, y + 28], fill=(128, 98, 50), outline=INK, width=2)
    d.line([(x + 2, y + 2), (x + w - 2, y + 2)], fill=(206, 172, 108), width=2)
    d.ellipse([x + 3, y + 11, x + 7, y + 15], fill=(52, 40, 22))
    d.text((x + w / 2 + 2, y + 15), k, font=f, fill=(40, 30, 14), anchor="mm")
    d.text((x + w / 2 + 3, y + 16), k, font=f, fill=(170, 136, 80), anchor="mm")
    d.text((x + w / 2 + 2, y + 15), k, font=f, fill=(36, 26, 12), anchor="mm")
    return w


def i_verbs(img, cx, y, name, pairs):
    d = ImageDraw.Draw(img, "RGBA")
    fN, fV = fd(24, 760), fb(21)
    tw = d.textlength(name, font=fN) + 30 + sum(d.textlength(v, font=fV) + max(30, d.textlength(k, font=fd(19, 800)) + 16) + 26 for k, v in pairs)
    x = cx - tw / 2
    forged(img, (x - 18, y - 8, x + tw + 10, y + 36), 13, chamfer=8, rivets=False)
    d = ImageDraw.Draw(img, "RGBA")
    engr(d, (x, y + 14), name, 24, anchor="lm")
    x += d.textlength(name, font=fN) + 30
    for k, v in pairs:
        x += i_tagkey(d, x, y, k) + 8
        d.text((x, y + 15), v, font=fV, fill=BONE, anchor="lm")
        x += d.textlength(v, font=fV) + 18


def i_hotbar(img, sel=None, y=1006):
    x0 = (W - (10 * SLOT + 9 * GAP)) // 2
    forged(img, (x0 - 16, y - 12, x0 + 10 * SLOT + 9 * GAP + 16, H - 2), 41, chamfer=10, rivet_step=130)
    d = ImageDraw.Draw(img, "RGBA")
    for i, it in enumerate(HOT):
        x = x0 + i * (SLOT + GAP)
        inset(d, (x, y, x + SLOT - 1, y + SLOT - 8), fill=(30, 32, 36))
        k, c = it if it else (None, "")
        if k:
            ic = C.icon(k).resize((42, 42), Image.LANCZOS)
            if c == 0:
                ic.putalpha(ic.getchannel("A").point(lambda a: int(a * 0.35)))
            img.paste(ic, (x + 13, y + 6), ic)
        d.text((x + 5, y + 3), str((i + 1) % 10), font=fd(14, 700), fill=BONE_D)
        if c != "":
            d.text((x + SLOT - 5, y + SLOT - 10), str(c), font=fd(19, 800), fill=BONE, anchor="rs")
        if i == sel:
            lamp(d, x + SLOT // 2, y - 6, 5, "amber", bezel=False)
    return d


def i_body(img, frac):
    d = ImageDraw.Draw(img, "RGBA")
    forged(img, (24, H - 80, 344, H - 8), 23, chamfer=8, rivets=False)
    d = ImageDraw.Draw(img, "RGBA")
    for k in range(6):                                                  # the coat's hazard stripe: his own thing
        d.polygon([(34 + k * 12, H - 72), (42 + k * 12, H - 72), (36 + k * 12, H - 60), (28 + k * 12, H - 60)], fill=HAZ if k % 2 == 0 else INK)
    engr(d, (112, H - 74), "BODY", 16, col=BONE_D)
    tube(img, d, (40, H - 48, 330, H - 26), frac, marks=4)


def i_rounds(img, n=7, tot=93):
    d = ImageDraw.Draw(img, "RGBA")
    x0, y0 = W - 304, H - 80
    forged(img, (x0, y0, W - 24, H - 8), 21, chamfer=8, rivets=False)
    d = ImageDraw.Draw(img, "RGBA")
    engr(d, (x0 + 16, y0 + 8), "ROUNDS", 16, col=BONE_D)
    drum(d, x0 + 16, y0 + 32, f"{n:02d}", ch=30, cw=21)
    engr(d, (x0 + 70, y0 + 36), f"/ {tot}", 22)
    for i in range(10):
        lamp(d, x0 + 150 + i * 12, y0 + 48, 4, "amber" if i < n else None, bezel=False)


def i_cross(d, cx=W // 2, cy=H // 2 - 40):
    for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)):
        x1, y1, x2, y2 = cx + dx * 8, cy + dy * 8, cx + dx * 20, cy + dy * 20
        d.line([(x1 + 1, y1 + 1), (x2 + 1, y2 + 1)], fill=(0, 0, 0, 160), width=3)
        d.line([(x1, y1), (x2, y2)], fill=BONE, width=2)


# ================= Direction 2: CARVED =================
def c_glyph(d, kind, cx, cy, col=BONE):
    sh = (0, 0, 0, 150)
    for off, c in (((1, 2), sh), ((0, 0), col)):
        ox, oy = off
        if kind == "turn":                     # turnover: a circle that turns
            d.arc([cx - 10 + ox, cy - 10 + oy, cx + 10 + ox, cy + 10 + oy], 40, 330, fill=c, width=3)
            d.polygon([(cx + 9 + ox, cy - 12 + oy), (cx + 15 + ox, cy - 1 + oy), (cx + 3 + ox, cy - 2 + oy)], fill=c)
        elif kind == "rate":                   # a needle on an arc
            d.arc([cx - 12 + ox, cy - 8 + oy, cx + 12 + ox, cy + 16 + oy], 190, 350, fill=c, width=2)
            d.line([(cx + ox, cy + 4 + oy), (cx + 8 + ox, cy - 6 + oy)], fill=c, width=3)
        elif kind == "strain":                 # a cracked bolt
            d.line([(cx - 2 + ox, cy - 11 + oy), (cx + 4 + ox, cy - 2 + oy), (cx - 3 + ox, cy + 2 + oy), (cx + 3 + ox, cy + 11 + oy)], fill=c, width=3)


def c_push(img, fill, est, rate, step, strain, dead=False, rest=False):
    d = ImageDraw.Draw(img, "RGBA")
    x0, x1, y = 700, 1220, 40
    c_glyph(d, "turn", x0 - 28, y)
    cline(d, [(x0, y), (x1, y)], BONE_D, 2)
    for i in range(7):
        mx = x0 + (x1 - x0) * i / 6
        cline(d, [(mx, y - 8), (mx, y + 8)], BONE_D, 2)
    fx = x0 + (x1 - x0) * fill
    if fill > 0:
        d.line([(x0, y), (fx, y)], fill=(120, 70, 20) if dead else AMB["mid"], width=5)
        if not dead:
            glow_line([(x0, y), (fx, y)], 6, AMB["mid"], 0.8)
            lamp(d, fx, y, 6, "amber", bezel=False)
    carve(d, (x1 + 16, y), est.replace(" to go", ""), 24, anchor="lm")
    if rest:
        return
    # shift lamps, centred, small and bezel-less: light on the picture
    ly = 78
    for i in range(8):
        lx = W // 2 - 3.5 * 30 + i * 30
        lamp(d, lx, ly, 8, None if dead else step_state(i, step), bezel=False, dark_tint=step_tint(i))
        d.ellipse([lx - 10, ly - 10, lx + 10, ly + 10], outline=(0, 0, 0, 120), width=1)
    cline(d, [(W // 2 + 15, ly - 12), (W // 2 + 15, ly + 12)], BONE_D, 1)
    if rate is not None:                                    # rate: a short carved scale left, notch at 100
        sx0, sx1 = x0, x0 + 125
        c_glyph(d, "rate", sx0 - 28, ly)
        cline(d, [(sx0, ly), (sx1, ly)], BONE_D, 2)
        m = sx0 + (sx1 - sx0) * 100 / 125
        cline(d, [(m, ly - 11), (m, ly + 11)], BONE, 4)
        nx = sx0 + (sx1 - sx0) * min(rate, 125) / 125
        d.polygon([(nx, ly - 3), (nx - 7, ly - 15), (nx + 7, ly - 15)], fill=BONE if rate >= 100 else BONE_D, outline=(0, 0, 0, 150))
    if strain is not None:                                  # strain: a short carved scale right, red notch = knock
        sx0, sx1 = x1 - 125, x1
        cline(d, [(sx0, ly), (sx1, ly)], BONE_D, 2)
        d.line([(sx1, ly - 11), (sx1, ly + 11)], fill=REDL["mid"], width=4)
        k = strain / 30
        if k > 0:
            d.line([(sx0, ly), (sx0 + (sx1 - sx0) * k, ly)], fill=AMB["mid"], width=4)
            glow_line([(sx0, ly), (sx0 + (sx1 - sx0) * k, ly)], 4, AMB["mid"], 0.5)
        c_glyph(d, "strain", sx1 + 22, ly)


def c_hold(img, frac, secs, low=False, cx=W // 2, cy=168, r=44, n=20):
    """the hold: a carved rosette of 20 notches round the lever; the lit ones are the time left."""
    d = ImageDraw.Draw(img, "RGBA")
    d.ellipse([cx - r - 18, cy - r - 18, cx + r + 18, cy + r + 18], fill=(0, 0, 0, 70))    # a little shade, not a plate
    on = round(n * frac)
    st = "red" if low else "amber"
    for i in range(n):
        a = math.radians(-90 + 360 * (i + 0.5) / n)
        p1 = (cx + (r - 8) * math.cos(a), cy + (r - 8) * math.sin(a))
        p2 = (cx + (r + 8) * math.cos(a), cy + (r + 8) * math.sin(a))
        if i < on:
            d.line([p1, p2], fill=LAMPS[st]["rim"], width=8)
            d.line([p1, p2], fill=LAMPS[st]["mid"], width=5)
            glow((p1[0] + p2[0]) / 2, (p1[1] + p2[1]) / 2, 8, LAMPS[st]["mid"], 0.9)
        else:
            cline(d, [p1, p2], (80, 76, 70), 3)
    for off, c in (((1, 2), (0, 0, 0, 150)), ((0, 0), BONE)):
        lever_glyph(d, cx + off[0], cy - 4 + off[1], c, 0.75)
    carve(d, (cx, cy + r + 26), secs, 22, col=BONE if not low else LAMPS["red"]["hot"], anchor="mm")


def c_key(d, x, y, k):
    """a key as letters cut between two carved brackets."""
    f = fd(20, 760)
    w = int(d.textlength(k, font=f)) + 18
    for xx, s in ((x, 1), (x + w, -1)):
        cline(d, [(xx + 6 * s, y + 2), (xx, y + 2), (xx, y + 26), (xx + 6 * s, y + 26)], BONE_D, 2)
    carve(d, (x + w / 2, y + 14), k, 20, anchor="mm", w=760)
    return w


def c_verbs(img, cx, y, name, pairs):
    d = ImageDraw.Draw(img, "RGBA")
    fN, fV = fd(24, 640), fb(21)
    tw = d.textlength(name, font=fN) + 30 + sum(d.textlength(v, font=fV) + d.textlength(k, font=fd(20, 760)) + 18 + 26 for k, v in pairs)
    x = cx - tw / 2
    carve(d, (x, y + 14), name, 24, anchor="lm")
    x += d.textlength(name, font=fN) + 30
    for k, v in pairs:
        x += c_key(d, x, y, k) + 8
        for dx, dy in ((1, 2),):
            d.text((x + dx, y + 15 + dy), v, font=fV, fill=(0, 0, 0, 150), anchor="lm")
        d.text((x, y + 15), v, font=fV, fill=BONE_D, anchor="lm")
        x += d.textlength(v, font=fV) + 18


def c_hotbar(img, sel=None, y=1010):
    d = ImageDraw.Draw(img, "RGBA")
    x0 = (W - (10 * SLOT + 9 * GAP)) // 2
    d.rectangle([x0 - 10, y - 8, x0 + 10 * SLOT + 9 * GAP + 10, H], fill=(0, 0, 0, 60))
    for i, it in enumerate(HOT):
        x = x0 + i * (SLOT + GAP)
        cline(d, [(x, y + 6), (x, y), (x + 8, y)], BONE_D, 2)
        cline(d, [(x + SLOT - 8, y + SLOT - 8), (x + SLOT, y + SLOT - 8), (x + SLOT, y + SLOT - 14)], BONE_D, 2)
        k, c = it if it else (None, "")
        if k:
            ic = C.icon(k).resize((42, 42), Image.LANCZOS)
            if c == 0:
                ic.putalpha(ic.getchannel("A").point(lambda a: int(a * 0.35)))
            img.paste(ic, (x + 13, y + 6), ic)
        if c != "":
            carve(d, (x + SLOT - 6, y + SLOT - 10), str(c), 18, anchor="rs", w=760)
        if i == sel:
            lamp(d, x + SLOT // 2, y - 10, 5, "amber", bezel=False)


def c_body(img, frac):
    d = ImageDraw.Draw(img, "RGBA")
    x0, x1, y = 40, 300, H - 34
    for k in range(4):
        d.polygon([(x0 + k * 10, y - 8), (x0 + 6 + k * 10, y - 8), (x0 + 2 + k * 10, y + 8), (x0 - 4 + k * 10, y + 8)], fill=HAZ if k % 2 == 0 else INK)
    cline(d, [(x0 + 50, y), (x1, y)], BONE_D, 2)
    d.line([(x0 + 50, y), (x0 + 50 + (x1 - x0 - 50) * frac, y)], fill=BONE, width=6)


def c_rounds(img, n=7, tot=93):
    d = ImageDraw.Draw(img, "RGBA")
    x, y = W - 60, H - 34
    carve(d, (x, y), f"{n}", 40, anchor="rm", w=760)
    carve(d, (x + 4, y + 6), f"/{tot}", 20, col=BONE_D, anchor="lm")
    for i in range(10):
        xx = x - 70 - i * 10
        cline(d, [(xx, y - 10), (xx, y + 10)], BONE if (9 - i) < n else (80, 76, 70), 3)


def faces_glyph(d, cx, cy, scar="W"):
    """the four faces of the relic, a plus of squares; a scarred face gets a cut across it."""
    for nm, (dx, dy) in {"N": (0, -1), "S": (0, 1), "E": (1, 0), "W": (-1, 0)}.items():
        x, y = cx + dx * 16, cy + dy * 16
        cline(d, [(x - 6, y - 6), (x + 6, y - 6), (x + 6, y + 6), (x - 6, y + 6), (x - 6, y - 6)], BONE_D, 2)
        if nm == scar:
            d.line([(x - 9, y + 9), (x + 9, y - 9)], fill=BONE, width=3)
    lamp(d, cx, cy, 4, None, bezel=False)


# ================= the moments =================
def moment(direction, which):
    new_glow()
    I = direction == "I"
    if which == "lever":
        img = bg(*LEVER)
        if I:
            i_push(img, 0.31, "4:08", 104, 4, 12); i_hold(img, 1.0, "0:50")
            i_verbs(img, W // 2, 952, "Lever", [("LMB hold", "Rev"), ("E", "Shift up"), ("Esc", "Let go")]); i_hotbar(img)
        else:
            c_push(img, 0.31, "4:08", 104, 4, 12); c_hold(img, 1.0, "0:50")
            c_verbs(img, W // 2, 952, "Lever", [("LMB hold", "Rev"), ("E", "Shift up"), ("Esc", "Let go")]); c_hotbar(img)
    elif which == "wall":
        img = bg(*WALL, tint=(60, 40, 30))
        swarm(ImageDraw.Draw(img, "RGBA"), 60, 3, (560, 470, 1500, 640))
        d = ImageDraw.Draw(img, "RGBA")
        if I:
            i_push(img, 0.58, "2:47", 101, 4, None); i_hold(img, 0.16, "0:07", low=True)
            i_cross(d); i_rounds(img); i_body(img, 0.7)
            i_verbs(img, W // 2, 952, "Pistol", [("LMB", "Shoot"), ("RMB", "Aim"), ("R", "Reload")]); i_hotbar(img, 0)
        else:
            c_push(img, 0.58, "2:47", None, 4, None); c_hold(img, 0.16, "0:07", low=True)
            i_cross(d); c_rounds(img); c_body(img, 0.7)
            c_verbs(img, W // 2, 952, "Pistol", [("LMB", "Shoot"), ("RMB", "Aim"), ("R", "Reload")]); c_hotbar(img, 0)
    else:  # stall: the lamps die; one amber lamp comes back per beat landed
        img = bg(*LEVER, tint=(40, 60, 80), dim=0.7)
        d = ImageDraw.Draw(img, "RGBA")
        need, landed = 10, 3
        if I:
            i_push(img, 0.44, "3:40", 61, 0, 0, dead=True); i_hold(img, 0.0, "0:00")
            y = 470
            forged(img, (W // 2 - 290, y, W // 2 + 290, y + 120), 71)
            d = ImageDraw.Draw(img, "RGBA")
            engr(d, (W // 2, y + 30), "STALL", 40, anchor="mm", w=860)
            engr(d, (W // 2, y + 60), "crank it back on the beat", 18, col=BONE_D, anchor="mm", w=560)
            for i in range(need):
                lamp(d, W // 2 - 4.5 * 40 + i * 40, y + 92, 11, "amber" if i < landed else None)
            forged(img, (24, H - 146, 430, H - 96), 24, chamfer=8, rivets=False)
            d = ImageDraw.Draw(img, "RGBA")
            engr(d, (44, H - 121), "WEST FACE SCARRED  -5%", 20, anchor="lm")
            i_body(img, 0.9)
            i_verbs(img, W // 2, 952, "Crank", [("E", "Crank on the beat"), ("Esc", "Let go")]); i_hotbar(img)
        else:
            c_push(img, 0.44, "3:40", 61, 0, 0, dead=True); c_hold(img, 0.0, "0:00")
            y = 520
            for off, c in (((1, 2), (0, 0, 0, 150)), ((0, 0), BONE)):      # crank glyph
                cx, cy = W // 2 + off[0], y - 40 + off[1]
                d.arc([cx - 16, cy - 16, cx + 16, cy + 16], 200, 520, fill=c, width=3)
                d.line([(cx, cy), (cx + 22, cy - 14)], fill=c, width=4)
            for i in range(need):
                lx = W // 2 - 4.5 * 34 + i * 34
                lamp(d, lx, y + 10, 9, "amber" if i < landed else None, bezel=False)
                d.ellipse([lx - 11, y - 1, lx + 11, y + 21], outline=(0, 0, 0, 120))
            faces_glyph(d, 70, H - 150)
            carve(d, (104, H - 150), "-5%", 24, anchor="lm")
            c_body(img, 0.9)
            c_verbs(img, W // 2, 952, "Crank", [("E", "Crank on the beat"), ("Esc", "Let go")]); c_hotbar(img)
    return lit(img)


def find_home(m):
    a = np.asarray(m)[:, :, :3].astype(int)
    k = (np.abs(a - np.array(PAL["brass"])).sum(2) < 6).astype(np.int32)
    s = k.cumsum(0).cumsum(1)
    r = 16
    best = (0, 0, 0)
    ys, xs = np.nonzero(k)
    for y, x in zip(ys[::7], xs[::7]):
        y0, y1, x0, x1 = max(0, y - r), min(k.shape[0] - 1, y + r), max(0, x - r), min(k.shape[1] - 1, x + r)
        v = s[y1, x1] - s[y0, x1] - s[y1, x0] + s[y0, x0]
        if v > best[0]:
            best = (v, x, y)
    return best[1], best[2]


def map_frame(direction):
    new_glow()
    I = direction == "I"
    img = bg(*WALL, dim=0.3, blur=4)
    m = world_map("C")
    mx, my = 160, 70
    hx, hy = find_home(m)
    md = ImageDraw.Draw(m, "RGBA")
    md.rectangle([hx - 20, hy - 20, hx + 20, hy + 20], fill=(192, 191, 185))          # repaint Home as the Engine's lamp
    md.ellipse([hx - 16, hy - 16, hx + 16, hy + 16], outline=(46, 48, 52), width=3)
    if I:
        forged(img, (mx - 34, my - 34, mx + 1440 + 34, my + 860 + 34), 81, chamfer=20, rivet_step=90)
    img.paste(m, (mx, my))
    d = ImageDraw.Draw(img, "RGBA")
    lamp(d, mx + hx, my + hy, 10, "amber", bezel=False)
    if not I:                                                    # carved: no plate; a double engraved border + corner marks
        for o in (8, 16):
            cline(d, [(mx - o, my - o), (mx + 1440 + o, my - o), (mx + 1440 + o, my + 860 + o), (mx - o, my + 860 + o), (mx - o, my - o)], BONE_D if o == 8 else (120, 114, 100), 2 if o == 8 else 1)
        for (cx, cy) in ((mx - 16, my - 16), (mx + 1456, my - 16), (mx - 16, my + 876), (mx + 1456, my + 876)):
            d.polygon([(cx, cy - 9), (cx + 9, cy), (cx, cy + 9), (cx - 9, cy)], fill=BONE, outline=(0, 0, 0, 150))
    # north
    nx, ny = mx + 1400, my + 50
    d.polygon([(nx, ny - 16), (nx - 9, ny + 12), (nx + 9, ny + 12)], fill=(46, 48, 52))
    d.text((nx, ny + 28), "N", font=fd(22, 800), fill=(46, 48, 52), anchor="mm")
    # pin bar + help
    y = my + 860 + 50
    glyphs = ("dot", "cross", "pick", "mark")
    if I:
        forged(img, (mx, y - 10, mx + 330, y + 46), 9, chamfer=8, rivets=False)
        d = ImageDraw.Draw(img, "RGBA")
        engr(d, (mx + 16, y + 18), "PINS", 20, anchor="lm")
    else:
        carve(d, (mx, y + 18), "PINS", 20, anchor="lm")
    for i, k in enumerate(glyphs):
        cx, cy = mx + 110 + i * 54, y + 18
        if I:
            inset(d, (cx - 20, cy - 20, cx + 20, cy + 20), fill=(30, 32, 36))
        c = BONE
        if k == "dot":
            d.ellipse([cx - 6, cy - 6, cx + 6, cy + 6], fill=c)
        elif k == "cross":
            d.line([(cx - 7, cy - 7), (cx + 7, cy + 7)], fill=c, width=3); d.line([(cx - 7, cy + 7), (cx + 7, cy - 7)], fill=c, width=3)
        elif k == "pick":
            d.line([(cx - 8, cy + 8), (cx + 5, cy - 5)], fill=c, width=3); d.arc([cx - 2, cy - 12, cx + 14, cy + 4], 180, 360, fill=c, width=3)
        else:
            d.polygon([(cx, cy - 10), (cx + 9, cy + 7), (cx - 9, cy + 7)], outline=c, width=3)
        if i == 2:
            lamp(d, cx, cy - 30, 4, "amber", bezel=False)
    hx0 = mx + 360
    if I:
        for k, v in (("RMB", "pin + name"), ("LMB", "rename / remove"), ("Wheel", "zoom"), ("M", "close")):
            hx0 += i_tagkey(d, hx0, y + 4, k) + 8
            d.text((hx0, y + 19), v, font=fb(20), fill=BONE_D, anchor="lm"); hx0 += d.textlength(v, font=fb(20)) + 22
    else:
        for k, v in (("RMB", "pin + name"), ("LMB", "rename / remove"), ("Wheel", "zoom"), ("M", "close")):
            hx0 += c_key(d, hx0, y + 4, k) + 8
            d.text((hx0, y + 19), v, font=fb(20), fill=BONE_D, anchor="lm"); hx0 += d.textlength(v, font=fb(20)) + 22
    return lit(img)


def compass_frame(direction, heading=20, home=330):
    new_glow()
    I = direction == "I"
    img = bg(*WALL)
    d = ImageDraw.Draw(img, "RGBA")
    w, cx, y = 640, W // 2, 18
    if I:
        forged(img, (cx - w // 2 - 22, y - 6, cx + w // 2 + 22, y + 52), 91, chamfer=10, rivet_step=700)
        d = ImageDraw.Draw(img, "RGBA")
        inset(d, (cx - w // 2, y + 4, cx + w // 2, y + 42), fill=(20, 21, 24))
    span = 160

    def X(b):
        dd = (b - heading + 540) % 360 - 180
        return cx + dd / span * w if abs(dd) < span / 2 - 3 else None
    for b in range(0, 360, 15):
        x = X(b)
        if x is None:
            continue
        lab = {0: "N", 90: "E", 180: "S", 270: "W"}.get(b)
        if lab:
            (engr if I else carve)(d, (x, y + 23), lab, 24, col=BONE, anchor="mm", **({"w": 800} if I else {"w": 700}))
        elif I:
            d.line([(x, y + 14 + (0 if b % 45 else -4)), (x, y + 32)], fill=BONE_D, width=2)
        else:
            cline(d, [(x, y + 16 + (0 if b % 45 else -5)), (x, y + 30)], BONE_D, 2)
    if not I:
        cline(d, [(cx - w // 2, y + 38), (cx + w // 2, y + 38)], BONE_D, 1)
    hx = X(home)
    if hx is not None:
        lamp(d, hx, y + 23 if I else y + 10, 7 if I else 6, "amber", bezel=I)
    d.polygon([(cx, y + 44), (cx - 7, y + 56), (cx + 7, y + 56)], fill=HAZ, outline=INK)          # you: the Master's own yellow
    i_cross(d)
    if I:
        i_body(img, 1.0); i_verbs(img, W // 2, 952, "Pry bar", [("LMB", "Pry"), ("RMB", "Brace")]); i_hotbar(img)
    else:
        c_body(img, 1.0); c_verbs(img, W // 2, 952, "Pry bar", [("LMB", "Pry"), ("RMB", "Brace")]); c_hotbar(img)
    return lit(img)


# ================= v02 reference + the sheet =================
def v02_set():
    P = lambda n: Image.open(os.path.join(DST, n)).convert("RGB")
    comp = V1.compass_frame("A")
    return [P("UI - Final push HUD 1 lever v01.png"), P("UI - Final push HUD 2 wall v02.png"), P("UI - Final push HUD 3 stall v02.png"),
            P("UI - Navigation map A v02.png"), comp]


def sheet(rows):
    tw, th, gx = 600, 338, 16
    zw, zh = 760, 330                                               # 1:1 crop of the top centre (lever)
    left = 330
    Wd = left + 5 * tw + 4 * gx + 40
    Hd = 110 + 3 * (th + 30) + 70 + zh + 60
    sh = Image.new("RGB", (Wd, Hd), (22, 24, 27))
    d = ImageDraw.Draw(sh)
    d.text((40, 28), "UI look pass v03: v02 vs two looks from the world. Same layout, same information; only the look changes.", font=fb(36), fill=BONE)
    for j, c in enumerate(("1  At the lever", "2  On the wall, hold low", "3  A stall", "Map", "Compass")):
        d.text((left + j * (tw + gx), 80), c, font=fb(24), fill=BONE_D)
    names = [("v02 (accepted)", "flat yellow, stencil, camo plates"), ("D1  INSTRUMENTS", "gauges from the lever box (my pick)"),
             ("D2  CARVED", "engraved lines, lamps, glyphs")]
    for i, (imgs, (n, sub)) in enumerate(zip(rows, names)):
        y = 110 + i * (th + 30)
        d.text((40, y + 120), n, font=fb(30), fill=PAL["brass"] if i == 1 else BONE)
        d.text((40, y + 160), sub, font=fb(20), fill=BONE_D)
        for j, im in enumerate(imgs):
            sh.paste(im.resize((tw, th), Image.LANCZOS), (left + j * (tw + gx), y))
    y = 110 + 3 * (th + 30) + 20
    d.text((40, y), "1:1 at 1080p, the top centre at the lever (what you read from the walls):", font=fb(26), fill=BONE)
    for i, imgs in enumerate(rows):
        cr = imgs[0].crop((W // 2 - zw // 2, 0, W // 2 + zw // 2, zh))
        x = 40 + i * (zw + 40)
        sh.paste(cr, (x, y + 44))
        d.text((x, y + 48 + zh), names[i][0], font=fb(22), fill=BONE_D)
    return sh


if __name__ == "__main__":
    ref = v02_set()
    D = {k: [moment(k, w) for w in ("lever", "wall", "stall")] + [map_frame(k), compass_frame(k)] for k in ("I", "C")}
    sheet([ref, D["I"], D["C"]]).save(os.path.join(DST, "UI - Look v03 comparison sheet.png"))
    print("sheet ok")
    lab = {"I": "Instruments", "C": "Carved"}
    for k in ("I", "C"):
        for im, n in zip(D[k], ("1 lever", "2 wall", "3 stall", "4 map", "5 compass")):
            tag(im, f"Look v03  D{1 if k == 'I' else 2} {lab[k]}  {n}").save(os.path.join(DST, f"UI - Look v03 D{1 if k == 'I' else 2} {lab[k]} {n}.png"))
    print("ok")
