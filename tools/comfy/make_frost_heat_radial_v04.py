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


def draw(v, radii, labels=True, line=True):
    s, frost, wet = maps(v, radii); im = ground(v, frost, wet).convert("RGBA")
    X, Y = v.grid(); out = ~((np.abs(X) <= WALL) & (np.abs(Y) <= WALL))
    im.paste((40, 38, 40, 255), (0, 0), Image.fromarray((out * 150).astype(np.uint8)))
    fim = Image.fromarray((frost * 255).astype(np.uint8))
    for x, y, vert, ore, k, ring in pairs():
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


MOMENTS = [("1. First fire: the south front rolls out (~5 s)", {0: HALF + 0.5 * (R(0) - HALF)}, "half way: 11 m out of the face, then 22.5"),
           ("2. Stage 0: south quarter only (from minute 1)", {0: R(0)}, "R 46: 22.5 m out; trays, stairs, ring 0 warm"),
           ("3. Stage 2: the fan is wider", {0: R(2)}, "R 66: 42.5 m out; ring 1 (+-45 deg) warm"),
           ("4. East face opened (stage 3): 2nd front", {0: R(3), 1: 45.0}, "east front at 2 m/s (~11 s in), joins R 76")]
card = Image.new("RGB", (1600, 830), BG); d = ImageDraw.Draw(card)
d.text((16, 10), "Frozen ground v04 = the engine's heat: radial from the engine, south face first; the frost line is the power line", font=F(22), fill=ORANGE)
TW = 390
for i, (title, radii, sub) in enumerate(MOMENTS):
    v = View(0, 0, 78, TW); im = draw(v, radii); x = 8 + i * (TW + 8)
    card.paste(im, (x, 48)); cap(d, (x + 6, 52), title, 12, ORANGE); cap(d, (x + 6, 48 + TW - 22), sub, 11, TXT)
    im.save(os.path.join(OUTD, "frostheat_moment%d_%s.png" % (i + 1, VER)))
# bottom: the east face's frozen copper pair as the east front rolls over it
y0 = 48 + TW + 12; CW, CH = 300, 230
ex, ey = rot(15.0, -38.0, 1); dist = float(np.hypot(ex, ey))                 # ~40.9 m from the centre
for j, (Rk, lab) in enumerate(((dist - 8, "front 8 m away: crust + frozen ground"), (dist + 0.6, "front on the vein: crust melts, damp rim"),
                               (dist + 9, "front past: thawed and powered"))):
    v = View(ex + 1, ey, 13, CW); im = draw(v, {0: R(3), 1: Rk}, labels=False).crop((0, (CW - CH) // 2, CW, (CW + CH) // 2))
    x = 8 + j * (CW + 6); card.paste(im, (x, y0)); cap(d, (x + 6, y0 + 4), lab, 11, ORANGE)
    im.save(os.path.join(OUTD, "frostheat_vein%d_%s.png" % (j + 1, VER)))
# heat reach by stage, metres out of the face on the axis, against the ore rings
gx, gw, gh = 8 + 3 * (CW + 6) + 6, 360, CH
g = Image.new("RGB", (gw, gh), (26, 25, 27)); gd = ImageDraw.Draw(g)
gd.text((10, 6), "Reach out of the face (axis) by stage", font=F(12), fill=TXT)
X0, X1, Y0 = 40, gw - 14, 34
def xm(m): return X0 + (X1 - X0) * m / 70.0
for m in range(0, 71, 10):
    gd.line([(xm(m), gh - 30), (xm(m), gh - 26)], fill=GREY); gd.text((xm(m) - 6, gh - 24), "%d" % m, font=F(10, False), fill=GREY)
for lo, hi, lab in ((14.5, 16.5, "ring 0"), (32.0, 38.0, "ring 1"), (56.0, 62.0, "ring 2")):
    gd.rectangle([xm(lo), Y0, xm(hi), gh - 32], fill=(60, 52, 44)); gd.text((xm(lo) + 2, gh - 46), lab, font=F(10, False), fill=GREY)
for st in range(5):
    y = Y0 + 6 + st * 26; r = R(st) - HALF
    gd.rectangle([X0, y, xm(min(r, 70)), y + 14], fill=(240 - st * 12, 150 - st * 10, 60))
    gd.text((4, y), "st %d" % st, font=F(10), fill=TXT); gd.text((xm(min(r, 70)) - 30, y + 1), "%.1f" % r, font=F(10), fill=(20, 18, 20))
card.paste(g, (gx, y0))
tx = gx + gw + 12
for j, s in enumerate(("How it meets a frozen vein:", "the vein's crust is the frost", "under it, so the same front", "melts both. The damp ring", "(darker dust, R-3..R) trails", "the front; frost starts", "exactly at R.")):
    d.text((tx, y0 + 4 + j * 19), s, font=F(13, j == 0), fill=ORANGE if j == 0 else TXT)
notes = ("Director: \"radial... from south side only first\". Heat is one circle from the engine centre, lit only in the quarters of open faces. At the start that is the south quarter: a fan with a round front.",
         "Grows by stage: R = 46 + 10 per stage (22.5 m out of the face at stage 0, then 32.5, 42.5...). Each burn makes the edge breathe out a little. A blackout lets frost creep back for its 25 s.",
         "Thawed = powered (Systems): the frost line is the power line, so the square build line goes. Belts, chests and walls still go anywhere. The look stays inside the rule: nothing past R ever looks thawed.",
         "Into a sealed quarter the edge is the straight diagonal, blended 3 m. A face you open rolls its own front out at 2 m/s until it meets the circle (the ice breaking away); its frozen veins thaw as it passes.",
         "Procedural: a ground-shader mask from the engine centre, R and the open faces, plus seed noise inward only. Engine warmth only tints the inside. Night stays parked.")
for j, s in enumerate(notes):
    d.text((16, y0 + CH + 10 + j * 24), s, font=F(15, False), fill=(CY, TXT, TXT, TXT, GREY)[j])
p = os.path.join(IMG, "Art - Frozen ground heat %s.png" % VER); card.save(p); print("WROTE", p)
