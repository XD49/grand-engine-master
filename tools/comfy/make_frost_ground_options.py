# Board card: frozen ground around frozen veins, 3 options (Art, with Systems + LD), for the director's art-frost-s5 note:
# "If the vein is frozen, the ground is probably frozen too. How do we transition? Is it procedural, based on engine activity
#  and day/night?"  Top row = the whole court seen from above; bottom row = a close-up of one frozen pair and the frost edge.
# Uses the real v09 ore + frost decals (GrandEngine/Assets/_Game/Art/Ore/). Schematic plan, not a render. Art, 2026-12-02.
#   A  Frost skirt: each frozen patch brings its own ~3 m frozen ground, fading into dust. Static; thaws with the patch.
#   B  Sleeping quarter: the whole court quarter of a sealed face is frozen ground; opening the face melts it from the port.
#   C  B + a breathing warm ring: frost also creeps in on open quarters when the engine stalls, and after dark (sky parked).
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
ORE = os.path.join(ROOT, "GrandEngine", "Assets", "_Game", "Art", "Ore"); IMG = os.path.join(ROOT, "reports", "board", "img")
OUTD = os.path.join(ROOT, "ArtSource", "Environment", "FrostCrust", "renders"); VER = "v02"; DEC = "v09"
# v02 (Systems + LD reads): B becomes "frost = the power field" (ld-buildline A: the square ring lit by quarter, Power.Covers).
#   Outside the lit field is frosted; sealed quarters are fully frosted; opening a face melts its quarter FROM THE FACE OUTWARD as it
#   lights (LD: the player works at the face first); each stage (+8 m) pushes the frost back. C = B x EngineCore.Warmth (Systems, 0..1).
FIELD, STAGE = 46.0, 8.0                                                       # field_base_m 46 from the centre (layout 4), +8 m per stage
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY, CY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150), (120, 210, 255)
GROUND, FROSTG = np.array([122, 117, 108.]), np.array([186, 198, 206.])       # court dust (#7A756C) / frozen ground
ENG, GASK, HALF, WALL, PORT = (70, 66, 64), (96, 90, 84), 23.5, 72.0, 12.0     # engine half 23.5 m; Gasket ~72 m out, port 24 m
rng = np.random.default_rng(7)

def vnoise(h, w, cell, seed):                                                  # smooth value noise 0..1
    r = np.random.default_rng(seed); g = r.random((h // cell + 3, w // cell + 3))
    im = Image.fromarray((g * 255).astype(np.uint8)).resize(((w // cell + 3) * cell, (h // cell + 3) * cell), Image.BICUBIC)
    return np.asarray(im, float)[:h, :w] / 255.0

def ground(h, w, pxm, frost):                                                  # frost: 0..1 map -> RGB
    n = vnoise(h, w, max(2, int(3 * pxm)), 11) * 0.6 + vnoise(h, w, max(2, int(0.6 * pxm)), 12) * 0.4
    base = GROUND[None, None] * (0.95 + 0.10 * n[..., None])
    speck = (vnoise(h, w, max(1, int(0.25 * pxm)), 13) > 0.62)[..., None] * 18      # hoarfrost sparkle
    fr = FROSTG[None, None] * (0.96 + 0.07 * n[..., None]) + speck
    f = np.clip(frost, 0, 1)[..., None]
    return Image.fromarray(np.clip(base * (1 - f) + fr * f, 0, 255).astype(np.uint8))

def edge(mask, h, w, pxm, soft_m, seed):                                       # noisy, feathered edge for a 0/1 mask
    n = vnoise(h, w, max(2, int(4 * pxm)), seed) - 0.5
    m = Image.fromarray((np.clip(mask + n * 0.9, 0, 1) * 255).astype(np.uint8))
    m = m.filter(ImageFilter.GaussianBlur(max(1, soft_m * pxm)))
    return np.asarray(m, float) / 255.0

# ring-0 pairs on the open (south) face, world metres (x east, y north), "h" = runs along x. Copies on E, N, W are frozen.
PAIRS = [(-13.0, -39.0, "h", "Iron"), (2.0, -40.0, "v", "Coal"), (15.0, -38.0, "h", "Copper")]          # ring 0, 14.5-16.5 m out
RING1 = [(-22.0, -58.0, "h", "Iron"), (16.0, -60.0, "v", "Coal")]                                       # ring 1 (never frozen), 32-38 m out
def rot(x, y, k):
    for _ in range(k): x, y = -y, x
    return x, y
def all_pairs():
    out = []
    for k in range(4):                                                         # 0 = S (open), 1 = E, 2 = N, 3 = W (sealed)
        for x, y, o, ore in PAIRS:
            X, Y = rot(x, y, k); vert = (o == "v") != (k % 2 == 1); out.append((X, Y, vert, ore, k))
    return out
def ring1():
    out = []
    for k in range(4):
        for x, y, o, ore in RING1:
            X, Y = rot(x, y, k); vert = (o == "v") != (k % 2 == 1); out.append((X, Y, vert, ore, -1))
    return out
_dec = {}
def decal(kind, ore, pxm, vert):
    key = (kind, ore, pxm, vert)
    if key not in _dec:
        im = Image.open(os.path.join(ORE, "%s_%s_%s.png" % (kind, ore, DEC))).convert("RGBA")
        im = im.resize((max(1, int(10 * pxm)), max(1, int(6 * pxm))), Image.LANCZOS)
        _dec[key] = im.rotate(90, expand=True) if vert else im
    return _dec[key]

class View:                                                                    # world metres -> pixels
    def __init__(s, cx, cy, half, size): s.cx, s.cy, s.half, s.size = cx, cy, half, size; s.pxm = size / (2 * half)
    def px(s, x, y): return ((x - s.cx + s.half) * s.pxm, (s.cy + s.half - y) * s.pxm)
    def grid(s):
        i = np.arange(s.size) + 0.5; X = s.cx - s.half + i / s.pxm; Y = s.cy + s.half - i / s.pxm
        return np.meshgrid(X, Y)

def quarter_of(X, Y):                                                          # which face's court quarter a point is in
    return np.where(np.abs(Y) >= np.abs(X), np.where(Y < 0, 0, 2), np.where(X > 0, 1, 3))

def frost_map(v, opt, sealed, ring=None, melt=None):
    X, Y = v.grid(); h = w = v.size; q = quarter_of(X, Y)
    inside = (np.abs(X) <= WALL) & (np.abs(Y) <= WALL); eng = (np.abs(X) <= HALF) & (np.abs(Y) <= HALF)
    f = np.zeros((h, w))
    if opt == "A":                                                             # skirt round each frozen patch
        pm = np.zeros((h, w), np.uint8); pim = Image.fromarray(pm)
        for x, y, vert, ore, k in all_pairs():
            if k not in sealed: continue
            a = decal("oredecal", ore, v.pxm, vert).getchannel("A"); px, py = v.px(x, y)
            pim.paste(a, (int(px - a.width / 2), int(py - a.height / 2)), a)
        m = np.asarray(pim, float) / 255.0
        grow = Image.fromarray((m > 0.3).astype(np.uint8) * 255).filter(ImageFilter.MaxFilter(2 * max(1, int(1.6 * v.pxm)) + 1))
        f = edge(np.asarray(grow, float) / 255.0, h, w, v.pxm, 1.2, 21) * 1.1
    else:
        r = np.maximum(np.abs(X), np.abs(Y)); fr = field_r(ring)
        lit = (r <= fr) & ~np.isin(q, list(sealed))
        if melt is not None:                                                   # opening face k: its quarter lights from the face outward
            k, t = melt; lit = lit | ((q == k) & (r <= HALF + t * (fr - HALF)))
        f = edge((inside & ~eng & ~lit).astype(float), h, w, v.pxm, 1.0, 22)
    return np.clip(f, 0, 1)

def field_r(warm=None): return HALF + (FIELD - HALF) * (1.0 if warm is None else warm)

def draw_map(v, opt, sealed, ring=None, melt=None, labels=True):
    f = frost_map(v, opt, sealed, ring, melt); im = ground(v.size, v.size, v.pxm, f).convert("RGBA")
    X, Y = v.grid(); out = ~((np.abs(X) <= WALL) & (np.abs(Y) <= WALL))
    shade = Image.fromarray((out * 150).astype(np.uint8)); im.paste((40, 38, 40, 255), (0, 0), shade)
    for x, y, vert, ore, k in all_pairs() + ring1():
        px, py = v.px(x, y)
        for kind in ("oredecal",) + (("frostdecal",) if (k in sealed and not (melt and melt[0] == k and melt[1] > 0.68)) else ()):
            d = decal(kind, ore, v.pxm, vert); im.alpha_composite(d, (int(px - d.width / 2), int(py - d.height / 2)))
    dr = ImageDraw.Draw(im); a, b = v.px(-HALF, HALF), v.px(HALF, -HALF); dr.rectangle([a, b], fill=ENG)
    lw = max(2, int(0.9 * v.pxm))
    for k in range(4):                                                         # Gasket wall with the 24 m port
        for s0, s1 in ((-WALL, -PORT), (PORT, WALL)):
            p0, p1 = rot(s0, -WALL, k), rot(s1, -WALL, k); dr.line([v.px(*p0), v.px(*p1)], fill=GASK, width=lw)
        if k in sealed:                                                        # rubble seal in the port
            p0, p1 = rot(-PORT, -WALL, k), rot(PORT, -WALL, k); dr.line([v.px(*p0), v.px(*p1)], fill=(120, 96, 80), width=lw)
    if opt != "A":                                                             # the lit field edge (Power's blue line) on lit quarters
        fr = field_r(ring)
        for k in range(4):
            if k in sealed and not (melt and melt[0] == k): continue
            e = fr if k not in sealed else HALF + melt[1] * (fr - HALF)
            if e <= HALF + 0.5: continue
            p0, p1 = rot(-e, -e, k), rot(e, -e, k); dr.line([v.px(*p0), v.px(*p1)], fill=(77, 190, 255), width=2)
    if labels and v.pxm < 6:
        for k, nm in enumerate(("S open", "E sealed", "N sealed", "W sealed")):
            x, y = rot(0, -(HALF + 6), k); px, py = v.px(x, y); t = nm
            col = (255, 214, 120) if k not in sealed else (40, 60, 80)
            dr.text((px - dr.textlength(t, font=F(13)) / 2, py - 8), t, font=F(13), fill=col)
    return im.convert("RGB")

def cap(d, xy, t, s=14, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)

SEALED = {1, 2, 3}
card = Image.new("RGB", (1600, 975), BG); d = ImageDraw.Draw(card)
d.text((16, 10), "Frozen ground around frozen veins: 3 ways (Art + Systems + LD). Top: the whole court. Bottom: one frozen pair close up.", font=F(22), fill=ORANGE)
TW = 516; tops = {}
titles = {"A": "A. Frost skirt: ~3 m round each frozen patch (fallback)",
          "B": "B. Frost = the power field: thawed where you can build (team pick)",
          "C": "C. B x engine warmth: a stall shrinks it (later; night parked)"}
for i, opt in enumerate("ABC"):
    v = View(0, 0, 78, TW); im = draw_map(v, opt, SEALED, ring=0.55 if opt == "C" else None); x = 8 + i * (TW + 8)
    card.paste(im, (x, 48)); cap(d, (x + 8, 54), titles[opt], 13, ORANGE if opt != "B" else CY)
    if opt == "C": cap(d, (x + 8, 76), "shown: stalled, warmth 0.55", 12, GREY); tops[opt] = im
    im.save(os.path.join(OUTD, "frostground_%s_map_%s.png" % (opt, VER)))
# bottom row: close-ups of the east face's Iron pair (sealed), 28 x 18 m
y0 = 48 + TW + 10; CW, CH = 340, 250
ex, ey = rot(-13.0, -39.0, 1)
for i, opt in enumerate("AB"):
    v = View(ex + 2, ey, 14, CW); im = draw_map(v, opt, SEALED, labels=False).crop((0, (CW - CH) // 2, CW, (CW + CH) // 2))
    x = 8 + i * (CW + 8); card.paste(im, (x, y0)); cap(d, (x + 8, y0 + 6), "%s close up: frozen iron pair, east face" % opt, 13, ORANGE)
    im.save(os.path.join(OUTD, "frostground_%s_close_%s.png" % (opt, VER)))
# B opening: the east port melts inward
mx = 8 + 2 * (CW + 8)
for j, t in enumerate((0.0, 0.35, 0.7, 1.0)):
    v = View(44, 0, 34, 240); s = draw_map(v, "B", SEALED, melt=(1, t), labels=False).resize((120, 120), Image.LANCZOS)
    card.paste(s, (mx + j * 124, y0)); cap(d, (mx + j * 124 + 4, y0 + 4), ("sealed", "open +3 s", "+7 s", "+10 s")[j], 11)
d.text((mx, y0 + 130), "B: opening the east face lights its quarter", font=F(13), fill=TXT)
d.text((mx, y0 + 148), "from the face outward (~10 s); the frost", font=F(13), fill=TXT)
d.text((mx, y0 + 166), "edge follows the blue field line, and the", font=F(13), fill=TXT)
d.text((mx, y0 + 184), "vein frost goes when it reaches the vein.", font=F(13), fill=TXT)
# C breathing strip
cx0 = mx + 4 * 124 + 12
for j, (r, lab) in enumerate(((1.0, "running"), (0.4, "stalled 20 s"), (0.7, "night (parked)"))):
    v = View(0, 0, 78, 126); im = draw_map(v, "C", SEALED, ring=r, labels=False); card.paste(im, (cx0 + j * 132, y0)); cap(d, (cx0 + j * 132 + 4, y0 + 4), lab, 11)
d.text((cx0, y0 + 148), "C only: field x EngineCore.Warmth (0..1,", font=F(13), fill=TXT)
d.text((cx0, y0 + 166), "smoothed: up in 5 s, down in 20 s cold).", font=F(13), fill=TXT)
d.text((cx0, y0 + 184), "Night needs the sky cycle (parked).", font=F(13), fill=GREY)
notes = ("Is it procedural? Yes (B, C): the frozen ground is a mask in the ground shader from the power field the code already has (Power.Covers: lit quarters, +8 m per stage) plus a seed noise edge. Not painted per map.",
         "Engine activity and day/night: B follows the engine's reach (which faces are open, which stage). C later multiplies it by a smoothed engine warmth, so a stall lets the frost creep in. Night waits for the parked sky cycle.",
         "Frost does nothing new to play (Systems): it is look only, but it shows the build line: thawed = powered = buildable. Frozen veins keep their locked rule; their own crust (v09) stays inside the 1 m pad.",
         "Team pick (Art + Systems + LD): B. LD: it is exactly the locked build-line quarter, and it melts from the face, where the player works first. A is the fallback if a ground mask has to wait (Systems: cheapest now).",
         "Open: ring 1 fans past the diagonals, so some ring-1 patches sit in a sealed quarter's frost (they are outside power there anyway). Clamp ring 1 to 90 deg, or keep them as sealed-side reward? (GM / Systems).")
for j, s in enumerate(notes):
    d.text((16, y0 + CH + 12 + j * 25), s, font=F(15, False), fill=(TXT, TXT, TXT, CY, GREY)[j])
p = os.path.join(IMG, "Art - Frozen ground options %s.png" % VER); card.save(p); print("WROTE", p)
