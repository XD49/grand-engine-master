# #29 God Engine board sheets from the Blender renders (tools/blender/make_godengine.py). Art, 2026-12-01.
import os
from PIL import Image, ImageDraw, ImageFont, ImageFilter
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Concept", "GodEngine", "renders")
OUT = os.path.join(ROOT, "reports", "board", "img")
F = lambda s: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", s)
FR = lambda s: ImageFont.truetype("C:/Windows/Fonts/arial.ttf", s)
def ld(n): return Image.open(os.path.join(RD, n + ("" if n.endswith(("_v01", "_v02")) else "_v01") + ".png")).convert("RGBA")
def hexc(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))

def smoky(w, h):
    top, mid, hor = hexc("#7A7068"), hexc("#8E857C"), hexc("#9C948F")
    im = Image.new("RGB", (w, h)); d = ImageDraw.Draw(im)
    for y in range(h):
        t = y / h
        c = [int(top[i] + (mid[i] - top[i]) * min(t / 0.6, 1) + (hor[i] - mid[i]) * max((t - 0.6) / 0.4, 0)) for i in range(3)]
        d.line([(0, y), (w, y)], fill=tuple(c))
    return im

def sil(name, ground_row, scale, col):
    """crop a black alpha silhouette above its ground row, scale it, tint it"""
    im = ld(name); a = im.split()[3].crop((0, 0, im.width, ground_row))
    bb = a.getbbox(); a = a.crop(bb)
    if scale != 1: a = a.resize((max(1, round(a.width * scale)), max(1, round(a.height * scale))), Image.LANCZOS)
    t = Image.new("RGBA", a.size, col + (255,)); t.putalpha(a); return t

def label(d, xy, text, size=22, fill=(240, 236, 228), bold=True, anchor="la"):
    d.text(xy, text, font=(F if bold else FR)(size), fill=fill, anchor=anchor, stroke_width=2, stroke_fill=(40, 36, 34))

def ge_marker(img, d, x, ground, ge_px_per_m, text):
    """Grand Engine (30 m) + Driver (1.8 m) at true scale, with a pointer"""
    g = sil("GE_sil_GrandEngine", 750, ge_px_per_m / 40.0, (30, 28, 30))
    if g.width >= 2: img.paste(g, (x, ground - g.height), g)
    else: d.rectangle([x, ground - 1, x + 1, ground], fill=(30, 28, 30))
    label(d, (x + 4, ground - 70), text, 18, anchor="ls"); d.line([(x + 2, ground - 64), (x + 2, ground - max(g.height, 2) - 3)], fill=(255, 176, 74), width=2)

GOD = (46, 44, 50)
# 1. three looks
W, H = 1600, 900; img = smoky(W, H); d = ImageDraw.Draw(img)
ground = 700
d.rectangle([0, ground, W, H], fill=hexc("#5A504A"))
names = [("GE_sil_L1", "L1  Standing Wheel", "flywheel on edge, cylinder ridge, exhaust towers", "GM pick: the far gods"),
         ("GE_sil_L2", "L2  Crown", "flat radial engine, bore temple on its hub", "later temples"),
         ("GE_sil_L3", "L3  Buried God", "cylinder heads as hills, one arc of rim", "GM pick: the god under Home")]
PPM = 0.16                    # px per metre on this sheet: a 3 km god = ~475 px, three fit across
s = PPM / 0.5
for i, (n, t1, t2, t3) in enumerate(names):
    g = sil(n, 600, s, GOD); cx = 270 + i * 530
    img.paste(g, (cx - g.width // 2, ground - g.height), g)
    label(d, (cx, 90), t1, 30, anchor="ma"); label(d, (cx, 130), t2, 18, bold=False, anchor="ma"); label(d, (cx, 156), t3, 18, fill=(255, 176, 74), anchor="ma")
ge_marker(img, d, 520, ground, PPM, "Grand Engine + Driver (true scale, 5 px)")
label(d, (20, H - 40), "Same scale for all three (0.16 px per metre). Ground cuts L3; the rim and heads go on down.", 18, bold=False)
img.save(os.path.join(OUT, "Art - God Engine three looks.png"))

# 2. size strip
img = smoky(W, H); d = ImageDraw.Draw(img); ground = 760
d.rectangle([0, ground, W, H], fill=hexc("#5A504A"))
L1w = 2970.0
for i, (mult, note) in enumerate([(20, "x20: 600 m long, 140 m wheel. A big building."), (100, "x100: 3 km long, 700 m wheel. GM pick."), (1000, "x1000: 30 km long, 7 km wheel. A mountain range.")]):
    x0 = 30 + i * 530; pw = 440
    god_len = L1w * mult / 100.0; ppm = pw / god_len
    g = sil("GE_sil_L1", 600, ppm * (mult / 100.0) / 0.5, GOD)
    img.paste(g, (x0, ground - g.height), g)
    label(d, (x0, 60), note, 20)
    ge_marker(img, d, x0 + pw + 12, ground, ppm, "GE" + ("" if ppm * 30 >= 2 else " <1px"))
    d.line([(x0, ground + 30), (x0 + pw, ground + 30)], fill=(240, 236, 228), width=2)
    label(d, (x0 + pw // 2, ground + 40), "%.1f km" % (god_len / 1000), 18, anchor="ma")
label(d, (20, H - 40), "Each panel is fitted to its god, so the Grand Engine (30 m) shrinks: 22 px, 4 px, under 1 px.", 18, bold=False)
img.save(os.path.join(OUT, "Art - God Engine size strip.png"))

# 3. R1 strip 2x2
caps = [("GE_R1_0_0h", "0 h: a shadow in the smoke"), ("GE_R1_1_side1", "Side 1 (~2 h): tops sharpen, a wheel edge"),
        ("GE_R1_2_side3", "Side 3: the ridge shows, base still in smoke"), ("GE_R1_3_awakening", "Awakening: smoke gone, L1 whole and cold")]
img = Image.new("RGB", (W, H)); d = ImageDraw.Draw(img)
for i, (n, c) in enumerate(caps):
    x, y = (i % 2) * 800, (i // 2) * 450
    img.paste(ld(n).convert("RGB").resize((800, 450), Image.LANCZOS), (x, y)); label(d, (x + 16, y + 14), c, 24)
d.line([(800, 0), (800, H)], fill=(20, 20, 20), width=3); d.line([(0, 450), (W, 450)], fill=(20, 20, 20), width=3)
label(d, (16, H - 34), "Same camera, edge of Home, 11 km out. The Driver at 26 m stands as tall as the god.", 18, bold=False)
img.save(os.path.join(OUT, "Art - God Engine R1 horizon strip.png"))

# 4. R2
img = Image.new("RGB", (W, H), (34, 32, 34)); d = ImageDraw.Draw(img)
for i, (n, c) in enumerate([("GE_R2_0_grate_glow", "0 h: the Deep Grate glows under Home"), ("GE_R2_1_rim_awakening", "Awakening: the rim breaks the ground beside the base")]):
    img.paste(ld(n).convert("RGB").resize((790, 444), Image.LANCZOS), (5 + i * 800, 228)); label(d, (5 + i * 800 + 395, 190), c, 24, anchor="ma")
label(d, (W // 2, 720), "Grate = surround option D. Rim = a 720 m flywheel, 150 m showing, 400 m from the base.", 18, bold=False, anchor="ma")
img.save(os.path.join(OUT, "Art - God Engine R2 under Home.png"))

# 5. R3 + extra
for n, out, c in [("GE_R3_temples", "Art - God Engine R3 temples.png", "R3: bore-temple towers on the horizon from Home (6 km)"),
                  ("GE_X_lightning", "Art - God Engine extra lightning.png", "Art extra: at night, lightning behind the smoke shows the god whole for one frame")]:
    img = ld(n).convert("RGB"); d = ImageDraw.Draw(img); label(d, (24, 20), c, 28); img.save(os.path.join(OUT, out))
print("sheets done")

# ---------------- v02 sheets (GM final picks, section 7) ----------------
def ld2(n): return Image.open(os.path.join(RD, n + ".png")).convert("RGBA")

def grid4(cells, text_cell, out, foot):
    """cells: list of (render, caption) for up to 3 frames; 4th cell = text block"""
    img = Image.new("RGB", (W, H), (34, 32, 34)); d = ImageDraw.Draw(img)
    for i, (n, c) in enumerate(cells):
        x, y = (i % 2) * 800, (i // 2) * 450
        img.paste(ld2(n).convert("RGB").resize((800, 450), Image.LANCZOS), (x, y)); label(d, (x + 16, y + 14), c, 24)
    x, y = 800 + 30, 450 + 30
    for j, line in enumerate(text_cell):
        label(d, (x, y + j * 34), line, 22 if j else 28, bold=(j == 0), fill=(240, 236, 228) if j else (255, 176, 74))
    d.line([(800, 0), (800, H)], fill=(20, 20, 20), width=3); d.line([(0, 450), (W, 450)], fill=(20, 20, 20), width=3)
    label(d, (16, H - 30), foot, 18, bold=False)
    img.save(os.path.join(OUT, out))

grid4([("GE_S_ring_v02", "Ring: a half-sunk flywheel, the rim a broken arch"),
       ("GE_S_cathedral_v02", "Cathedral: a too-regular row of cylinders and stacks"),
       ("GE_S_sleeper_v02", "Sleeper: a low crank-case ridge, one con-rod standing")],
      ["Three silhouettes in fog", "Same Home camera, same fog: tops show,", "the base stays in ground mist.",
       "Size ~40x the Grand Engine:", "about 1.2 km wide, 400-800 m tall,", "3.5 km out across the barrier.",
       "Pale, cold, never lit while asleep."],
      "Art - God Engine v2 silhouettes in fog.png", "Home camera: on the plateau edge, 62 m up, with the Driver and a Home lantern in front.")

grid4([("GE_V_0_fog_v02", "Fog: a pale shape, one dust puff a day"),
       ("GE_V_1_halflift_v02", "Half-lift: the fog lifts top first"),
       ("GE_V_2_clear_v02", "Clear: whole, rim-lit by a low sun. The barrier shows")],
      ["Reveal strip (the Ring)", "1. The dust puff off its top is its", "   only sign of life: its heartbeat.",
       "2. Bands lift from the top: rim first,", "   then spokes; the base stays in mist.",
       "3. The barrier: Home ends at a cliff,", "   then a frozen sea, then the god.", "   Seen all game, reached after the end."],
      "Art - God Engine v2 reveal strip.png", "Same camera in all three frames. The frozen sea is the white band below the god in the clear frame.")
img = Image.open(os.path.join(OUT, "Art - God Engine v2 reveal strip.png")); d = ImageDraw.Draw(img)
label(d, (400, 450 + 300), "frozen sea: the barrier", 22, fill=(255, 176, 74), anchor="ma")
d.line([(400, 450 + 306), (400, 450 + 330)], fill=(255, 176, 74), width=3); img.save(os.path.join(OUT, "Art - God Engine v2 reveal strip.png"))

# size line-up: Ring at 0.55 px/m with the Grand Engine and the player, plus a x12 inset
img = smoky(W, H); d = ImageDraw.Draw(img); ground = 760; PPM2 = 0.55
d.rectangle([0, ground, W, H], fill=hexc("#5A504A"))
g = sil("GE_sil_ring_v02", 600, PPM2 / 0.5, GOD); gx = 60
img.paste(g, (gx, ground - g.height), g)
ge = sil("GE_sil_GrandEngine", 750, PPM2 / 40.0, (30, 28, 30)); ex = gx + g.width + 40
img.paste(ge, (ex, ground - ge.height), ge)
label(d, (gx + g.width // 2, 70), "God Engine (Ring): ~1.15 km across, ~480 m tall", 26, anchor="ma")
label(d, (ex, ground - 60), "Grand Engine: 30 m", 18, anchor="ls")
d.line([(ex + 8, ground - 54), (ex + 8, ground - ge.height - 4)], fill=(255, 176, 74), width=2)
# inset x12 (Grand Engine + player)
Z = 12; ix0, iy0, iw, ih = 1080, 300, 480, 400
d.rectangle([ix0, iy0, ix0 + iw, iy0 + ih], fill=hexc("#8E857C"), outline=(255, 176, 74), width=3)
gz = sil("GE_sil_GrandEngine", 750, PPM2 * Z / 40.0, (30, 28, 30)); gy = iy0 + ih - 40
d.rectangle([ix0 + 3, gy, ix0 + iw - 3, iy0 + ih - 3], fill=hexc("#5A504A"))
img.paste(gz, (ix0 + 60, gy - gz.height), gz)
ph = max(2, round(1.8 * PPM2 * Z)); pw_ = max(1, round(0.5 * PPM2 * Z)); px = ix0 + 60 + gz.width + 40
d.rectangle([px, gy - ph, px + pw_, gy], fill=(30, 28, 30))
label(d, (ix0 + 14, iy0 + 12), "x12 zoom: Grand Engine and player", 20)
label(d, (px - 6, gy - ph - 10), "player 1.8 m", 16, anchor="ls")
d.line([(ex - 4, ground - 40), (ix0, iy0 + ih)], fill=(255, 176, 74), width=2)
label(d, (20, H - 40), "True scale on the main strip (0.55 px per metre): the Grand Engine is 16 px, the player is 1 px.", 18, bold=False)
img.save(os.path.join(OUT, "Art - God Engine v2 size line-up.png"))

# under Home (R2) with the Sleeper
img = Image.new("RGB", (W, H), (34, 32, 34)); d = ImageDraw.Draw(img)
for i, (n, c) in enumerate([("GE_R2_0_grate_glow_v01", "0 h: the Deep Grate glows under Home"), ("GE_R2_1_sleeper_awakening_v02", "Awakening: the Sleeper breaks the ground beside the base")]):
    img.paste(ld2(n).convert("RGB").resize((790, 444), Image.LANCZOS), (5 + i * 800, 228)); label(d, (5 + i * 800 + 395, 190), c, 24, anchor="ma")
label(d, (W // 2, 720), "Sleeper = 1.2 km crank-case ridge (the 'hills' round Home) + one 560 m con-rod, 300 m from the base.", 18, bold=False, anchor="ma")
img.save(os.path.join(OUT, "Art - God Engine v2 under Home.png"))
print("v2 sheets done")
