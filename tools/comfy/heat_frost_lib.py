# Shared helpers for the radial heat frost cards (copied from make_frost_heat_radial_v04.py; v04 itself is unchanged).
# Board card v04 for art-frozen-ground (director REVISE): "I think it should be representation of heat which is radial . Which at
#   first it from one side so the radial expand from the engine from south side only first".
# v04 = v03 reconciled with Systems' mechanic (reports/engine-brief/Systems - Radial heat (frost) mechanic.md) and the LD's read:
#   - heat is ONE circle from the engine CENTRE, R = heat_base_m 46 + 10 per stage (22.5 m out of the face at stage 0), cut to the
#     quarters of the open faces (split by the diagonals); the frost line IS the power line (Power.Covers, field_shape 2).
#   - into a sealed quarter the edge is the straight diagonal, blended 3 m (look only).
#   - the soft look stays INSIDE R: frost starts exactly at R; the damp ring is R-3..R; noise never pushes the thaw past R.
#   - first fire: the south front rolls out from the face to R in ~5 s. A newly opened face rolls its front out at 2 m/s.
# Schematic plan with the real v09 ore + frost decals, not a render. Art, 2026-12-02. (v03 = make_frost_heat_radial.py, kept)
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ORE = os.path.join(ROOT, "GrandEngine", "Assets", "_Game", "Art", "Ore"); IMG = os.path.join(ROOT, "reports", "board", "img")
OUTD = os.path.join(ROOT, "ArtSource", "Environment", "FrostCrust", "renders"); VER = "v04"; DEC = "v09"
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY, CY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150), (120, 210, 255)
GROUND, FROSTG, WET = np.array([122, 117, 108.]), np.array([186, 198, 206.]), np.array([92, 86, 78.])
ENG, GASK, HALF, WALL, PORT = (70, 66, 64), (96, 90, 84), 23.5, 72.0, 12.5
HEAT_BASE, HEAT_STAGE, WARM_MPS = 46.0, 10.0, 2.0                              # Systems' knobs
BLEND, WET_W, WOB = 1.8, 3.0, 2.0                                              # frost fade inside R (m), damp ring (m), inward wobble (m)
DIAG_BLEND = 3.0


def vnoise(h, w, cell, seed):
    r = np.random.default_rng(seed); g = r.random((h // cell + 3, w // cell + 3))
    im = Image.fromarray((g * 255).astype(np.uint8)).resize(((w // cell + 3) * cell, (h // cell + 3) * cell), Image.BICUBIC)
    return np.asarray(im, float)[:h, :w] / 255.0


def rot(x, y, k):
    for _ in range(k % 4): x, y = -y, x
    return x, y


PAIRS = [(-13.0, -39.0, "h", "Iron"), (2.0, -40.0, "v", "Coal"), (15.0, -38.0, "h", "Copper")]          # ring 0
RING1 = [(-22.0, -58.0, "h", "Iron"), (16.0, -60.0, "v", "Coal")]                                       # ring 1 (+-45 deg clamp)


def pairs():
    out = []
    for k in range(4):                                                         # 0 S, 1 E, 2 N, 3 W
        for lst, ring in ((PAIRS, 0), (RING1, 1)):
            for x, y, o, ore in lst:
                X, Y = rot(x, y, k); out.append((X, Y, (o == "v") != (k % 2 == 1), ore, k, ring))
    return out


_dec = {}


def decal(kind, ore, pxm, vert):
    key = (kind, ore, pxm, vert)
    if key not in _dec:
        im = Image.open(os.path.join(ORE, "%s_%s_%s.png" % (kind, ore, DEC))).convert("RGBA")
        im = im.resize((max(1, int(10 * pxm)), max(1, int(6 * pxm))), Image.LANCZOS)
        _dec[key] = im.rotate(90, expand=True) if vert else im
    return _dec[key]


class View:
    def __init__(s, cx, cy, half, size): s.cx, s.cy, s.half, s.size = cx, cy, half, size; s.pxm = size / (2 * half)
    def px(s, x, y): return ((x - s.cx + s.half) * s.pxm, (s.cy + s.half - y) * s.pxm)

    def grid(s):
        i = np.arange(s.size) + 0.5; X = s.cx - s.half + i / s.pxm; Y = s.cy + s.half - i / s.pxm
        return np.meshgrid(X, Y)


def warm_s(X, Y, radii):
    """signed metres inside the warm area (> 0 warm). radii: {open face k: its front radius from the engine centre}."""
    dist = np.hypot(X, Y)
    q = np.where(np.abs(Y) >= np.abs(X), np.where(Y < 0, 0, 2), np.where(X > 0, 1, 3))
    s = np.full(X.shape, -50.0)
    for k, Rk in radii.items():
        lx, ly = rot(X, Y, 4 - k)                                              # local frame: face k at local -y
        sk = Rk - dist
        if (k + 1) % 4 not in radii: sk = np.minimum(sk, (-ly - lx) / np.sqrt(2))   # sealed neighbour on local +x: diagonal edge
        if (k + 3) % 4 not in radii: sk = np.minimum(sk, (-ly + lx) / np.sqrt(2))
        s = np.where(q == k, sk, s)
    return s


def maps(v, radii):
    X, Y = v.grid(); h = w = v.size; s = warm_s(X, Y, radii)
    wob = vnoise(h, w, max(2, int(5 * v.pxm)), 31) * WOB + vnoise(h, w, max(2, int(1.5 * v.pxm)), 32) * 0.6   # >= 0: frost reaches IN
    frost = np.clip(1 - (s - wob) / BLEND, 0, 1)
    frost = np.where(s <= 0, 1.0, frost)                                       # nothing past R ever looks thawed
    wet = np.clip(1 - np.abs(s - WET_W * 0.5) / (WET_W * 0.5), 0, 1) * (s > 0) * 0.8 * (1 - frost)
    return s, frost, wet


def ground(v, frost, wet):
    h = w = v.size; pxm = v.pxm
    n = vnoise(h, w, max(2, int(3 * pxm)), 11) * 0.6 + vnoise(h, w, max(2, int(0.6 * pxm)), 12) * 0.4
    base = GROUND[None, None] * (0.95 + 0.10 * n[..., None])
    base = base * (1 - wet[..., None]) + WET[None, None] * (0.95 + 0.1 * n[..., None]) * wet[..., None]
    speck = (vnoise(h, w, max(1, int(0.25 * pxm)), 13) > 0.62)[..., None] * 18
    fr = FROSTG[None, None] * (0.96 + 0.07 * n[..., None]) + speck
    return Image.fromarray(np.clip(base * (1 - frost[..., None]) + fr * frost[..., None], 0, 255).astype(np.uint8))


def draw(v, radii, labels=True, line=True, shade_out=True, decals=True):
    s, frost, wet = maps(v, radii); im = ground(v, frost, wet).convert("RGBA")
    X, Y = v.grid(); out = ~((np.abs(X) <= WALL) & (np.abs(Y) <= WALL))
    if shade_out: im.paste((40, 38, 40, 255), (0, 0), Image.fromarray((out * 150).astype(np.uint8)))
    fim = Image.fromarray((frost * 255).astype(np.uint8))
    for x, y, vert, ore, k, ring in (pairs() if decals else []):
        px, py = v.px(x, y); o = decal("oredecal", ore, v.pxm, vert); pos = (int(px - o.width / 2), int(py - o.height / 2))
        im.alpha_composite(o, pos)
        if k != 0 and ring == 0:                                               # frozen vein crust = the frost under it
            c = decal("frostdecal", ore, v.pxm, vert).copy()
            m = fim.crop((pos[0], pos[1], pos[0] + c.width, pos[1] + c.height))
            a = np.asarray(c.getchannel("A"), float) * np.clip(np.asarray(m, float) / 255.0 * 1.4 - 0.2, 0, 1)
            c.putalpha(Image.fromarray(a.astype(np.uint8))); im.alpha_composite(c, pos)
    if line:                                                                   # the exact power line (s = 0), Power's field line
        e = (s > 0) & ~((np.abs(X) <= HALF) & (np.abs(Y) <= HALF))
        b = e & ~(np.roll(e, 1, 0) & np.roll(e, -1, 0) & np.roll(e, 1, 1) & np.roll(e, -1, 1))
        b &= (np.hypot(X, Y) > HALF * 1.02) & ~((np.abs(X) <= HALF + 0.6) & (np.abs(Y) <= HALF + 0.6))
        arr = np.asarray(im).copy(); arr[b] = (255, 150, 60, 255); im = Image.fromarray(arr)
    dr = ImageDraw.Draw(im); a, b2 = v.px(-HALF, HALF), v.px(HALF, -HALF); dr.rectangle([a, b2], fill=ENG)
    lw = max(2, int(0.9 * v.pxm))
    for k in range(4):
        for s0, s1 in ((-WALL, -PORT), (PORT, WALL)):
            p0, p1 = rot(s0, -WALL, k), rot(s1, -WALL, k); dr.line([v.px(*p0), v.px(*p1)], fill=GASK, width=lw)
        if k not in radii:
            p0, p1 = rot(-PORT, -WALL, k), rot(PORT, -WALL, k); dr.line([v.px(*p0), v.px(*p1)], fill=(120, 96, 80), width=lw)
        else:
            p0, p1 = rot(-HALF, -HALF, k), rot(HALF, -HALF, k); dr.line([v.px(*p0), v.px(*p1)], fill=(255, 140, 50), width=max(3, lw + 1))
    if labels and v.pxm < 6:
        for k, nm in enumerate(("S", "E", "N", "W")):
            x, y = rot(0, -(HALF + 4), k); px, py = v.px(x, y); t = nm + (" open" if k in radii else " sealed")
            col = (255, 214, 120) if k in radii else (40, 60, 80)
            dr.text((px - dr.textlength(t, font=F(12)) / 2, py - 7), t, font=F(12), fill=col)
    return im.convert("RGB")


def cap(d, xy, t, s=14, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)


def R(stage): return HEAT_BASE + HEAT_STAGE * stage


