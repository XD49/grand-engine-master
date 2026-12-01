# Lever box v02 decal textures (Art, 2026-12-02; Lead OK on the v02 decal pass). Out: tools/unity/LeverBox/ (the Coder places them).
#   T_LB_Glyphs_v02.png  256 x 128 atlas, 4 x 2 cells of 64: row 0 = fuel, ratio, bars, revs; row 1 = lever, plus (spare), blank brass x2.
#     Glyphs are stamped dark into brass, in the UI Designer's hotbar line style (bone line, no text, read at 32 px).
#   T_LB_Digits_v02.png  64 x 256 engraved-steel 0..9 strip for the drums. Digit d is centred at UV v = (0.75 + 0.1 d) mod 1; the drum's
#     front faces v = 0.75, so at rest it shows 0 and a UV v offset of +0.1 d shows d (or turn the node 36 deg a digit).
#     The image is drawn upside down on purpose: on the drum, v grows DOWN the visible front.
#   + a big preview sheet for the UI Designer.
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


def g_fuel(d, n):                                         # a drop with a flame inside
    pts = [P(n, 0.5, 0.17)]
    import math
    for i in range(0, 181, 10):
        a = math.radians(i); pts.append(P(n, 0.5 + 0.22 * math.cos(math.pi - a), 0.62 + 0.20 * math.sin(a)))
    pts.append(P(n, 0.5, 0.17)); d.line(pts, fill=255, width=W, joint="curve")
    d.polygon([P(n, 0.5, 0.40), P(n, 0.58, 0.58), P(n, 0.56, 0.70), P(n, 0.5, 0.74), P(n, 0.44, 0.70), P(n, 0.42, 0.58)], fill=255)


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


def g_bars(d, n):                                         # three stacked pressure bars, rising
    for i, (x1, y) in enumerate(((0.52, 0.70), (0.66, 0.50), (0.80, 0.30))):
        d.rounded_rectangle([*P(n, 0.20, y - 0.07), *P(n, x1, y + 0.07)], radius=S * 2, fill=255)


def g_revs(d, n):                                         # a dial arc with ticks and a needle
    import math
    d.arc([*P(n, 0.16, 0.24), *P(n, 0.84, 0.92)], 180, 360, fill=255, width=W)
    for i in range(5):
        a = math.pi * (1 + i / 4); d.line([P(n, 0.5 + 0.30 * math.cos(a), 0.58 + 0.30 * math.sin(a)), P(n, 0.5 + 0.22 * math.cos(a), 0.58 + 0.22 * math.sin(a))], fill=255, width=W - S)
    a = math.radians(300); d.line([P(n, 0.5, 0.58), P(n, 0.5 + 0.26 * math.cos(a), 0.58 + 0.26 * math.sin(a))], fill=255, width=W)
    d.ellipse([*P(n, 0.44, 0.52), *P(n, 0.56, 0.64)], fill=255)
    d.line([P(n, 0.16, 0.80), P(n, 0.84, 0.80)], fill=255, width=W - S)


def g_lever(d, n):                                        # a throw on its pivot + a curved pull arrow toward you (down)
    import math
    d.line([P(n, 0.36, 0.80), P(n, 0.52, 0.22)], fill=255, width=W); d.ellipse([*P(n, 0.29, 0.73), *P(n, 0.43, 0.87)], fill=255)
    d.line([P(n, 0.44, 0.20), P(n, 0.62, 0.25)], fill=255, width=W)
    d.arc([*P(n, 0.40, 0.24), *P(n, 0.92, 0.76)], 280, 30, fill=255, width=W - S)
    a = math.radians(30); tip = (0.66 + 0.26 * math.cos(a), 0.50 + 0.26 * math.sin(a))
    d.polygon([P(n, tip[0] + 0.02, tip[1] + 0.12), P(n, tip[0] + 0.11, tip[1] - 0.04), P(n, tip[0] - 0.09, tip[1] - 0.01)], fill=255)


def g_plus(d, n):                                         # the engine plus (the Lectern's mark), spare
    d.rectangle([*P(n, 0.43, 0.20), *P(n, 0.57, 0.80)], fill=255); d.rectangle([*P(n, 0.20, 0.43), *P(n, 0.80, 0.57)], fill=255)


CELLS = [("fuel", g_fuel), ("ratio", g_ratio), ("bars", g_bars), ("revs", g_revs), ("lever", g_lever), ("plus", g_plus), ("blank", None), ("blank", None)]
atlas = Image.new("RGB", (256 * S, 128 * S))
for i, (nm, fn) in enumerate(CELLS):
    c = plate(64)
    if fn: c = stamp(c, fn)
    atlas.paste(c, ((i % 4) * 64 * S, (i // 4) * 64 * S))
small = atlas.resize((256, 128), Image.LANCZOS)
save(small, "T_LB_Glyphs_v02.png")

# digits: 64 x 256, engraved dark steel figures on a pale enamel drum (matches M_LB_DrumDigits #E6DDC8)
H = 256; dig = Image.new("RGB", (64 * S, H * S), (230, 221, 200)); dd = ImageDraw.Draw(dig)
try: font = ImageFont.truetype("C:/Windows/Fonts/consolab.ttf", int(22 * S))
except OSError: font = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", int(22 * S))
for dgt in range(10):
    v = (0.75 + 0.1 * dgt) % 1.0; cy = (1 - v) * H * S                 # image y of the digit centre
    for wrap in (-H * S, 0, H * S):
        tile = Image.new("RGBA", (64 * S, int(25.6 * S)), (0, 0, 0, 0)); td = ImageDraw.Draw(tile)
        td.text((32 * S, 12.8 * S), str(dgt), font=font, fill=(40, 38, 36, 255), anchor="mm")
        tile = tile.transpose(Image.FLIP_TOP_BOTTOM)                     # v grows down the visible front of the drum
        dig.paste(tile, (0, int(cy - 12.8 * S + wrap)), tile)
for k in range(10):                                                       # thin separator lines between digits
    y = int(((1 - ((0.75 + 0.1 * k + 0.05) % 1.0)) * H) * S); dd.line([(6 * S, y), (58 * S, y)], fill=(200, 190, 170), width=S)
save(dig.resize((64, H), Image.LANCZOS), "T_LB_Digits_v02.png")

# preview for the UI Designer: the atlas at 4x (nearest) + each glyph at 64 / 44 / 32, plus the hotbar comparison note
pv = Image.new("RGB", (1200, 560), (30, 30, 34)); pd = ImageDraw.Draw(pv); F = lambda s: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", s)
pd.text((16, 12), "Lever box v02 glyph plates: stamped into brass, hotbar line style (4 px line at 64, no text)", font=F(20), fill=(255, 176, 74))
pv.paste(small.resize((1024, 512), Image.NEAREST).crop((0, 0, 1024, 256)), (16, 50))
pv.paste(small.resize((1024, 512), Image.NEAREST).crop((0, 256, 512, 512)), (16, 310))
for i, nm in enumerate(["fuel (by the fuel glass)", "ratio (ratio drum)", "bars (bars drum)", "revs (under the dial)"]): pd.text((16 + i * 256, 290), nm, font=F(13), fill=(230, 230, 230))
pd.text((16, 520), "lever (on the quadrant post)        plus (the box mark, spare)", font=F(13), fill=(230, 230, 230))
xs = 560
pd.text((xs, 300), "at 64 / 44 / 32 px:", font=F(13), fill=(200, 200, 200))
pv2 = pv
for i, (nm, _) in enumerate(CELLS[:6]):
    cell = small.crop(((i % 4) * 64, (i // 4) * 64, (i % 4) * 64 + 64, (i // 4) * 64 + 64))
    r, c = divmod(i, 2)
    for j, s in enumerate((64, 44, 32)): pv2.paste(cell.resize((s, s), Image.LANCZOS), (xs + c * 320 + j * 76 + (64 - s) // 2, 330 + r * 74 + (64 - s) // 2))
p = os.path.join(PREV, "LB_glyphs_preview_v02.png"); pv2.save(p); print("WROTE", p)
pd2 = Image.new("RGB", (64 * 4 + 40, 256 * 2)); pd2.paste(Image.open(os.path.join(OUT, "T_LB_Digits_v02.png")).resize((128, 512), Image.NEAREST), (0, 0))
pd2.paste(Image.open(os.path.join(OUT, "T_LB_Digits_v02.png")).transpose(Image.FLIP_TOP_BOTTOM).resize((128, 512), Image.NEAREST), (150, 0))
p = os.path.join(PREV, "LB_digits_preview_v02.png"); pd2.save(p); print("WROTE", p)
