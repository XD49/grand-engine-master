# Board card v03 for art-frozen-ground (director REVISE, 2026-12-02): "I think it should be representation of heat which is radial.
#   Which at first it from one side so the radial expand from the engine from south side only first".
# Frost = no heat. Heat is a radial field from the engine: at first only from the SOUTH face (the open one); its radius grows as the
# engine runs and grows; opening a second face starts a second radial field from that face. Where the two meet they merge.
# Top row: the whole court at 4 moments. Bottom row: a frozen vein as the heat front crosses it + the heat curve + notes.
# Uses the real v09 ore + frost decals. Schematic plan, not a render. Art, 2026-12-02. (Options v01/v02 = make_frost_ground_options.py)
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ORE = os.path.join(ROOT, "GrandEngine", "Assets", "_Game", "Art", "Ore"); IMG = os.path.join(ROOT, "reports", "board", "img")
OUTD = os.path.join(ROOT, "ArtSource", "Environment", "FrostCrust", "renders"); VER = "v03"; DEC = "v09"
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY, CY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150), (120, 210, 255)
GROUND, FROSTG, WET = np.array([122, 117, 108.]), np.array([186, 198, 206.]), np.array([92, 86, 78.])   # dust / frozen / thaw-wet
ENG, GASK, HALF, WALL, PORT = (70, 66, 64), (96, 90, 84), 23.5, 72.0, 12.5
FIELD = 46.0                                                                   # today's square build field (Power.Covers), for comparison
EDGE_N, WET_W = 2.5, 3.0                                                       # front wobble (m), damp band just inside the front (m)


def vnoise(h, w, cell, seed):
    r = np.random.default_rng(seed); g = r.random((h // cell + 3, w // cell + 3))
    im = Image.fromarray((g * 255).astype(np.uint8)).resize(((w // cell + 3) * cell, (h // cell + 3) * cell), Image.BICUBIC)
    return np.asarray(im, float)[:h, :w] / 255.0


def rot(x, y, k):
    for _ in range(k): x, y = -y, x
    return x, y


PAIRS = [(-13.0, -39.0, "h", "Iron"), (2.0, -40.0, "v", "Coal"), (15.0, -38.0, "h", "Copper")]          # ring 0, 14.5-16.5 m out
RING1 = [(-22.0, -58.0, "h", "Iron"), (16.0, -60.0, "v", "Coal")]                                       # ring 1, 32-38 m out (+-45 deg)


def pairs():
    out = []
    for k in range(4):                                                         # 0 S (open), 1 E, 2 N, 3 W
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


def heat_maps(v, radii):
    """radii: {face k: R metres from that face's centre}. Returns frost 0..1 and wet 0..1."""
    X, Y = v.grid(); h = w = v.size
    wob = (vnoise(h, w, max(2, int(5 * v.pxm)), 31) - 0.5) * 2 * EDGE_N + (vnoise(h, w, max(2, int(1.5 * v.pxm)), 32) - 0.5) * 0.8
    s = np.full((h, w), -1e9)                                                  # s > 0 = metres inside some heat ring's front
    for k, R in radii.items():
        cx, cy = rot(0.0, -HALF, k); s = np.maximum(s, R - np.hypot(X - cx, Y - cy) + wob)
    frost = np.clip(0.5 - s / 1.6, 0, 1)                                       # ~1.6 m soft edge
    wet = np.clip(1 - np.abs(s - WET_W * 0.5) / (WET_W * 0.5), 0, 1) * (s > 0) * 0.85
    return frost, wet


def ground(v, frost, wet):
    h = w = v.size; pxm = v.pxm
    n = vnoise(h, w, max(2, int(3 * pxm)), 11) * 0.6 + vnoise(h, w, max(2, int(0.6 * pxm)), 12) * 0.4
    base = GROUND[None, None] * (0.95 + 0.10 * n[..., None])
    base = base * (1 - wet[..., None]) + WET[None, None] * (0.95 + 0.1 * n[..., None]) * wet[..., None]
    speck = (vnoise(h, w, max(1, int(0.25 * pxm)), 13) > 0.62)[..., None] * 18
    fr = FROSTG[None, None] * (0.96 + 0.07 * n[..., None]) + speck
    f = frost[..., None]
    return Image.fromarray(np.clip(base * (1 - f) + fr * f, 0, 255).astype(np.uint8))


def draw(v, radii, labels=True, field=False, fronts=True):
    frost, wet = heat_maps(v, radii); im = ground(v, frost, wet).convert("RGBA")
    X, Y = v.grid(); out = ~((np.abs(X) <= WALL) & (np.abs(Y) <= WALL))
    im.paste((40, 38, 40, 255), (0, 0), Image.fromarray((out * 150).astype(np.uint8)))
    fim = Image.fromarray((frost * 255).astype(np.uint8))
    for x, y, vert, ore, k, ring in pairs():
        px, py = v.px(x, y); o = decal("oredecal", ore, v.pxm, vert); pos = (int(px - o.width / 2), int(py - o.height / 2))
        im.alpha_composite(o, pos)
        if k != 0 and ring == 0:                                               # frozen vein (sealed-face ring-0 copy): crust = frost under it
            c = decal("frostdecal", ore, v.pxm, vert).copy()
            m = fim.crop((pos[0], pos[1], pos[0] + c.width, pos[1] + c.height))
            a = np.asarray(c.getchannel("A"), float) * np.clip(np.asarray(m, float) / 255.0 * 1.4 - 0.2, 0, 1)
            c.putalpha(Image.fromarray(a.astype(np.uint8))); im.alpha_composite(c, pos)
    dr = ImageDraw.Draw(im); a, b = v.px(-HALF, HALF), v.px(HALF, -HALF); dr.rectangle([a, b], fill=ENG)
    lw = max(2, int(0.9 * v.pxm))
    for k in range(4):
        for s0, s1 in ((-WALL, -PORT), (PORT, WALL)):
            p0, p1 = rot(s0, -WALL, k), rot(s1, -WALL, k); dr.line([v.px(*p0), v.px(*p1)], fill=GASK, width=lw)
        if k not in radii:
            p0, p1 = rot(-PORT, -WALL, k), rot(PORT, -WALL, k); dr.line([v.px(*p0), v.px(*p1)], fill=(120, 96, 80), width=lw)
    for k in radii:                                                            # the glowing face (heat source)
        p0, p1 = rot(-HALF, -HALF, k), rot(HALF, -HALF, k); dr.line([v.px(*p0), v.px(*p1)], fill=(255, 140, 50), width=max(3, lw + 1))
    if fronts:
        for k, R in radii.items():
            cx, cy = rot(0.0, -HALF, k); a, b = v.px(cx - R, cy + R), v.px(cx + R, cy - R)
            dr.ellipse([a, b], outline=(255, 150, 60), width=1)
    if field:                                                                  # today's square build field edge on the S quarter, dashed blue
        for t in np.arange(-FIELD, FIELD, 3.0):
            p0, p1 = v.px(t, -FIELD), v.px(min(t + 1.6, FIELD), -FIELD); dr.line([p0, p1], fill=(77, 190, 255), width=2)
    if labels and v.pxm < 6:
        for k, nm in enumerate(("S", "E", "N", "W")):
            x, y = rot(0, -(HALF + 5), k); px, py = v.px(x, y); t = nm + (" open" if k in radii else " sealed")
            col = (255, 214, 120) if k in radii else (40, 60, 80)
            dr.text((px - dr.textlength(t, font=F(12)) / 2, py - 7), t, font=F(12), fill=col)
    return im.convert("RGB")


def cap(d, xy, t, s=14, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)


MOMENTS = [("1. First light: only the south face is warm", {0: 9.0}, "heat 9 m: the ring-0 veins are still in frost"),
           ("2. Warming: the ring reaches the first veins", {0: 22.0}, "heat 22 m: ring 0 (15 m out) thawed"),
           ("3. Later (stage 2): the south side is wide", {0: 44.0}, "heat 44 m: ring 1 thawed, wraps the corners"),
           ("4. East face opened (~2 h): a 2nd radial", {0: 44.0, 1: 18.0}, "east heat 18 m, growing: E frozen veins next")]
card = Image.new("RGB", (1600, 820), BG); d = ImageDraw.Draw(card)
d.text((16, 10), "Frozen ground v03 = the engine's heat: radial, from the south face first, then from each face you open", font=F(22), fill=ORANGE)
TW = 390
for i, (title, radii, sub) in enumerate(MOMENTS):
    v = View(0, 0, 78, TW); im = draw(v, radii, field=(i == 2)); x = 8 + i * (TW + 8)
    card.paste(im, (x, 48)); cap(d, (x + 6, 52), title, 12, ORANGE); cap(d, (x + 6, 48 + TW - 22), sub, 11, TXT)
    if i == 2: cap(d, (x + 6, 74), "blue dashes = today's square build line", 11, CY)
    im.save(os.path.join(OUTD, "frostheat_moment%d_%s.png" % (i + 1, VER)))
# bottom: the east face's frozen copper pair (far from the south ring) as the east heat front crosses it
y0 = 48 + TW + 12; CW, CH = 300, 230
ex, ey = rot(15.0, -38.0, 1); fx, fy = rot(0.0, -HALF, 1)
dist = float(np.hypot(ex - fx, ey - fy))                                       # ~21 m from the east face centre
for j, (R, lab) in enumerate(((dist - 8, "front 8 m away: crust + frozen ground"), (dist + 0.5, "front on the vein: crust melts, wet rim"),
                              (dist + 9, "front past: thawed, the damp ring moves on"))):
    v = View(ex + 1, ey, 13, CW); im = draw(v, {0: 44.0, 1: R}, labels=False, fronts=False).crop((0, (CW - CH) // 2, CW, (CW + CH) // 2))
    x = 8 + j * (CW + 6); card.paste(im, (x, y0)); cap(d, (x + 6, y0 + 4), lab, 11, ORANGE)
    im.save(os.path.join(OUTD, "frostheat_vein%d_%s.png" % (j + 1, VER)))
# heat curve: distance from a warm face -> frost, at the 3 moments
gx, gw, gh = 8 + 3 * (CW + 6) + 6, 360, CH
g = Image.new("RGB", (gw, gh), (26, 25, 27)); gd = ImageDraw.Draw(g)
gd.text((10, 6), "Along one line out from a warm face", font=F(12), fill=TXT)
X0, X1, Y0, Y1 = 38, gw - 12, 40, gh - 36
for xm in range(0, 61, 10):
    xx = X0 + (X1 - X0) * xm / 60; gd.line([(xx, Y1), (xx, Y1 + 4)], fill=GREY); gd.text((xx - 6, Y1 + 6), "%d" % xm, font=F(10, False), fill=GREY)
gd.text((X1 - 110, Y1 + 20), "metres from the face", font=F(10, False), fill=GREY)
for xm, lab in ((15.5, "ring 0"), (35, "ring 1")):
    xx = X0 + (X1 - X0) * xm / 60; gd.line([(xx, Y0 + 26), (xx, Y1)], fill=(90, 86, 82)); gd.text((xx + 3, Y1 - 14), lab, font=F(10, False), fill=GREY)
for R, col, lab, ly in ((9, (255, 210, 140), "first light", 0), (22, (255, 160, 70), "warming", 26), (44, (240, 110, 40), "stage 2", 0)):
    pts = []
    for xm in np.linspace(0, 60, 160):
        f = np.clip(0.5 - (R - xm) / 1.6, 0, 1); pts.append((X0 + (X1 - X0) * xm / 60, Y0 + (Y1 - Y0) * f))
    gd.line(pts, fill=col, width=2); xx = X0 + (X1 - X0) * R / 60; gd.text((xx - 22, Y0 - 14 + ly), lab, font=F(10), fill=col)
gd.text((4, Y0 - 4), "warm", font=F(10, False), fill=GREY); gd.text((4, Y1 - 10), "frost", font=F(10, False), fill=GREY)
card.paste(g, (gx, y0))
tx = gx + gw + 12
for j, s in enumerate(("How it meets a frozen vein:", "the vein's crust is the frost", "under it, so the same front", "melts both. Just inside the", "front a 3 m damp ring (darker", "dust) trails the edge, so the", "thaw reads as moving heat.")):
    d.text((tx, y0 + 4 + j * 19), s, font=F(13, j == 0), fill=ORANGE if j == 0 else TXT)
notes = ("Director: \"heat which is radial... from the south side only first\". Frost = no heat. The heat is circles from each warm face's centre, not the square quarter. One number per face: its heat radius.",
         "The south face is warm from first light; its ring grows as the engine runs and grows (proposal: with stage and Warmth). Each face you open starts its own ring; rings merge where they meet and wrap the corners.",
         "Procedural: a ground-shader mask (distance to each warm face minus its radius, plus a seed noise wobble). Nothing painted per map. A stall can shrink the rings later (Warmth); night stays parked.",
         "Frozen veins: the crust thaws when its own face's ring reaches it (east veins after the east face opens). South veins have no crust, only frosty ground until the ring arrives.",
         "Open for Systems + LD: does the build area follow the heat circles (thawed = buildable, so the square line in 3 goes), or stay the square quarter? What grows the radius (stage, time running, Warmth)?")
for j, s in enumerate(notes):
    d.text((16, y0 + CH + 10 + j * 24), s, font=F(15, False), fill=(CY, TXT, TXT, TXT, ORANGE)[j])
p = os.path.join(IMG, "Art - Frozen ground heat %s.png" % VER); card.save(p); print("WROTE", p)
