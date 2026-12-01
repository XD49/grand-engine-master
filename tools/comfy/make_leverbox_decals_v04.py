# Lever box glyph atlas v04 (Art, 2026-12-02). v04 = v03 with the GM's fix: the four-stroke glyph reads CLOCKWISE, a cycle like the crank
# (intake top left, squeeze top right, POWER bottom right, breathe bottom left). Use the same order everywhere. v03 is kept.
# Same cells as v02 (the v02 FBX UVs still fit; only the texture changes).
# The UI check: the style is right, but 3 glyphs broke the GM's locked Lexicon (reports/Mechanist - Lexicon v0.md, rows 5-7):
# the Ancients write in timing marks, not pictures. Redrawn:
#   fuel  -> the Thirst Glass:   the open-valve mark (a dot over an open notch)
#   bars  -> the Offering Tally: the plus inside a ring
#   lever -> the Throw:          the four-stroke glyph (2 x 2 panels: intake down-chevron, squeeze two bars, fire, breathe up-chevron;
#                                the same layout as make_board_visuals.sym_glyph) with the power (fire) panel filled
# Ratio (gears), revs (dial) and plus are kept as in v02. The digits stay T_LB_Digits_v02.
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "tools", "unity", "LeverBox"); os.makedirs(OUT, exist_ok=True)
PREV = os.path.join(ROOT, "ArtSource", "Props", "LeverBox", "renders"); os.makedirs(PREV, exist_ok=True)
S = 8                                                    # supersample
BRASS, BRASS_HI, BRASS_LO, STAMP = (201, 151, 63), (232, 196, 118), (150, 104, 40), (66, 44, 18)
W = 4 * S                                                 # stamp line width at 64 px = 4 px (hotbar rule: 4 px at 64)


def save(im, name):
    p = os.path.join(OUT, name); assert not os.path.exists(p), "refusing to overwrite " + p
    im.save(p); print("WROTE", p)


def plate(size):
    """brass plate: grain, a bevelled edge, 4 tiny rivets"""
    n = size * S; rng = np.random.default_rng(7)
    g = rng.normal(0, 1, (n // S, n // S)); g = np.array(Image.fromarray(((g - g.min()) / np.ptp(g) * 255).astype(np.uint8)).resize((n, n), Image.BICUBIC)) / 255
    a = np.array(BRASS, float)[None, None, :] * (0.92 + 0.12 * g[..., None])
    im = Image.fromarray(a.clip(0, 255).astype(np.uint8)); d = ImageDraw.Draw(im)
    b = 3 * S
    d.rectangle([0, 0, n - 1, b], fill=BRASS_HI); d.rectangle([0, 0, b, n - 1], fill=BRASS_HI)
    d.rectangle([0, n - 1 - b, n - 1, n - 1], fill=BRASS_LO); d.rectangle([n - 1 - b, 0, n - 1, n - 1], fill=BRASS_LO)
    for cx in (7 * S, n - 7 * S):
        for cy in (7 * S, n - 7 * S):
            r = int(2.2 * S); d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=BRASS_LO); d.ellipse([cx - r + S, cy - r + S, cx + r - S // 2, cy + r - S // 2], fill=BRASS_HI)
    return im


def stamp(base, draw_fn):
    """draw the glyph as a mask, then press it in: dark fill + a 1 px light lip below-right (light from top-left)"""
    n = base.size[0]; m = Image.new("L", (n, n), 0); draw_fn(ImageDraw.Draw(m), n)
    lip = Image.new("L", (n, n), 0); lip.paste(m, (S, S)); lip = Image.fromarray(np.clip(np.array(lip, int) - np.array(m, int), 0, 255).astype(np.uint8))
    base.paste(Image.new("RGB", (n, n), BRASS_HI), (0, 0), lip)
    base.paste(Image.new("RGB", (n, n), STAMP), (0, 0), m)
    return base


def P(n, x, y): return (x * n, y * n)                     # 0..1 cell coords -> px


def gear(d, n, cx, cy, r, teeth, rot):
    import math
    pts = []
    for i in range(teeth * 4):
        a = rot + 2 * math.pi * i / (teeth * 4); rr = r if (i % 4) in (0, 1) else r * 0.78
        pts.append(P(n, cx + rr * math.cos(a), cy + rr * math.sin(a)))
    pts.append(pts[0]); d.line(pts, fill=255, width=W - S)
    h = r * 0.28; d.ellipse([*P(n, cx - h, cy - h), *P(n, cx + h, cy + h)], fill=255)


def g_ratio(d, n):                                        # two meshing gears, big and small
    gear(d, n, 0.40, 0.56, 0.25, 8, 0.0); gear(d, n, 0.70, 0.32, 0.16, 6, 0.3)


def g_revs(d, n):                                         # a dial arc with ticks and a needle
    import math
    d.arc([*P(n, 0.16, 0.24), *P(n, 0.84, 0.92)], 180, 360, fill=255, width=W)
    for i in range(5):
        a = math.pi * (1 + i / 4); d.line([P(n, 0.5 + 0.30 * math.cos(a), 0.58 + 0.30 * math.sin(a)), P(n, 0.5 + 0.22 * math.cos(a), 0.58 + 0.22 * math.sin(a))], fill=255, width=W - S)
    a = math.radians(300); d.line([P(n, 0.5, 0.58), P(n, 0.5 + 0.26 * math.cos(a), 0.58 + 0.26 * math.sin(a))], fill=255, width=W)
    d.ellipse([*P(n, 0.44, 0.52), *P(n, 0.56, 0.64)], fill=255)
    d.line([P(n, 0.16, 0.80), P(n, 0.84, 0.80)], fill=255, width=W - S)


def g_plus(d, n):                                         # the engine plus (the Lectern's mark), spare
    d.rectangle([*P(n, 0.43, 0.20), *P(n, 0.57, 0.80)], fill=255); d.rectangle([*P(n, 0.20, 0.43), *P(n, 0.80, 0.57)], fill=255)


def g_valve(d, n):                                        # the open-valve mark: a dot over an open notch cut in a baseline
    d.line([P(n, 0.16, 0.50), P(n, 0.34, 0.50), P(n, 0.42, 0.78), P(n, 0.58, 0.78), P(n, 0.66, 0.50), P(n, 0.84, 0.50)],
           fill=255, width=W, joint="curve")
    d.ellipse([*P(n, 0.39, 0.19), *P(n, 0.61, 0.41)], fill=255)


def g_tally(d, n):                                        # the plus inside a ring
    d.ellipse([*P(n, 0.17, 0.17), *P(n, 0.83, 0.83)], outline=255, width=W)
    d.rectangle([*P(n, 0.445, 0.30), *P(n, 0.555, 0.70)], fill=255); d.rectangle([*P(n, 0.30, 0.445), *P(n, 0.70, 0.555)], fill=255)


def g_throw(d, n):                                        # the four-stroke glyph, the power panel filled
    a, m, b = 0.17, 0.50, 0.83
    d.rectangle([*P(n, a, a), *P(n, b, b)], outline=255, width=W - S); d.line([P(n, m, a), P(n, m, b)], fill=255, width=W - 2 * S)
    d.line([P(n, a, m), P(n, b, m)], fill=255, width=W - 2 * S)
    w = W - S
    d.line([P(n, 0.25, 0.28), P(n, 0.335, 0.39), P(n, 0.42, 0.28)], fill=255, width=w)           # intake: down chevron (top left)
    d.line([P(n, 0.58, 0.29), P(n, 0.75, 0.29)], fill=255, width=w); d.line([P(n, 0.58, 0.39), P(n, 0.75, 0.39)], fill=255, width=w)  # squeeze
    d.rectangle([*P(n, m, m), *P(n, b, b)], fill=255)                                              # power: filled (bottom right, clockwise)
    d.line([P(n, 0.25, 0.72), P(n, 0.335, 0.61), P(n, 0.42, 0.72)], fill=255, width=w)           # breathe: up chevron (bottom left)


CELLS = [("fuel", g_valve), ("ratio", g_ratio), ("bars", g_tally), ("revs", g_revs), ("lever", g_throw), ("plus", g_plus), ("blank", None), ("blank", None)]
atlas = Image.new("RGB", (256 * S, 128 * S))
for i, (nm, fn) in enumerate(CELLS):
    c = plate(64)
    if fn: c = stamp(c, fn)
    atlas.paste(c, ((i % 4) * 64 * S, (i // 4) * 64 * S))
small = atlas.resize((256, 128), Image.LANCZOS)
save(small, "T_LB_Glyphs_v04.png")

pv = Image.new("RGB", (1200, 560), (30, 30, 34)); pd = ImageDraw.Draw(pv); F = lambda s: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", s)
pd.text((16, 12), "Lever box glyphs v04: the GM's Lexicon marks, stamped into brass, hotbar line style (4 px line at 64, no text)", font=F(20), fill=(255, 176, 74))
pv.paste(small.resize((1024, 512), Image.NEAREST).crop((0, 0, 1024, 256)), (16, 50))
pv.paste(small.resize((1024, 512), Image.NEAREST).crop((0, 256, 512, 512)), (16, 310))
for i, nm in enumerate(["Thirst Glass: open-valve mark", "ratio (kept)", "Offering Tally: plus in a ring", "revs (kept)"]): pd.text((16 + i * 256, 290), nm, font=F(13), fill=(230, 230, 230))
pd.text((16, 520), "the Throw: four-stroke, clockwise, power filled     plus (kept)", font=F(13), fill=(230, 230, 230))
xs = 560
pd.text((xs, 300), "at 64 / 44 / 32 px:", font=F(13), fill=(200, 200, 200))
for i, (nm, _) in enumerate(CELLS[:6]):
    cell = small.crop(((i % 4) * 64, (i // 4) * 64, (i % 4) * 64 + 64, (i // 4) * 64 + 64))
    r, c = divmod(i, 2)
    for j, s in enumerate((64, 44, 32)): pv.paste(cell.resize((s, s), Image.LANCZOS), (xs + c * 320 + j * 76 + (64 - s) // 2, 330 + r * 74 + (64 - s) // 2))
p = os.path.join(PREV, "LB_glyphs_preview_v04.png"); assert not os.path.exists(p); pv.save(p); print("WROTE", p)
