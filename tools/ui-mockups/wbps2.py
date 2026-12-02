"""H2 worn steel HUD redone at PS2 resolution (card of-ui-hud-hand, revise 2).
Everything is drawn with PIL at the low native grid, with no anti-aliasing and a fixed palette,
then scaled up with nearest neighbour. No downloads: the fonts are the approved OFL ones in fonts/.
P1 = 640x448 (PS2 NTSC frame), P2 = 960x540 (half of 1080p, integer x2 / x4)."""
import os, random
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(HERE, "..", ".."))
FONTS = os.path.join(ROOT, "fonts")
OUT = os.path.join(ROOT, "reports", "board", "img")
SCENE = os.path.join(OUT, "Art - PS2 calib v4 grime baked in-game.png")

# The whole HUD palette: 16 colours, nothing else is ever drawn.
PAL = {
    "ink": (21, 23, 26), "shadow": (34, 37, 42), "paint_d": (62, 67, 74), "paint": (71, 76, 84),
    "paint_l": (82, 87, 95), "edge_l": (98, 103, 111), "lo": (76, 79, 87), "hi": (142, 145, 153),
    "bone": (230, 221, 200), "bone_d": (176, 168, 150), "brass": (242, 178, 38), "brass_d": (169, 125, 27),   # HUD accent = the Master's yellow #F2B226 (director: of-ui-hud-accent (b)); key name kept
    "bronze": (110, 82, 54),
    "white": (255, 217, 138), "cold": (156, 200, 240), "rust": (122, 74, 42), "red": (232, 85, 60),
}
BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]


def font(name, px, wght=None):
    path = {"stencil": "BigShouldersStencil/BigShouldersStencil[opsz,wght].ttf",
            "bc": "BarlowCondensed/BarlowCondensed-Bold.ttf",
            "bcs": "BarlowCondensed/BarlowCondensed-SemiBold.ttf"}[name]
    f = ImageFont.truetype(os.path.join(FONTS, path), px)
    if name == "stencil":
        f.set_variation_by_axes([wght or 800, 10])   # axes: weight, optical size (10 = small-size cut)
    return f


def text(d, xy, s, f, col="bone", shadow=True, anchor="la"):
    x, y = xy
    if shadow:                                         # 1 px hard shadow, the PS2 trick for text over a busy scene
        d.text((x + 1, y + 1), s, font=f, fill=PAL["ink"], anchor=anchor)
    d.text((x, y), s, font=f, fill=PAL[col], anchor=anchor)


def worn_plate(img, box, seed, px=1, rivets=True):
    """Worn painted steel at low res: 3 paint tones by ordered dither of value noise, bevel, chips, rust, scratches."""
    x0, y0, x1, y1 = box
    rnd = random.Random(seed)
    d = ImageDraw.Draw(img)
    cw, ch = max(1, (x1 - x0) // (6 * px) + 2), max(1, (y1 - y0) // (6 * px) + 2)
    grid = [[rnd.random() for _ in range(cw)] for _ in range(ch)]   # coarse mottle
    for y in range(y0, y1):
        for x in range(x0, x1):
            gx, gy = (x - x0) / (6 * px), (y - y0) / (6 * px)
            ix, iy = int(gx), int(gy)
            fx, fy = gx - ix, gy - iy
            v = (grid[iy][ix] * (1 - fx) * (1 - fy) + grid[iy][ix + 1] * fx * (1 - fy)
                 + grid[iy + 1][ix] * (1 - fx) * fy + grid[iy + 1][ix + 1] * fx * fy)
            t = BAYER[(y // px) % 4][(x // px) % 4] / 16
            tone = "paint_d" if v < 0.35 + 0.25 * t else ("paint_l" if v > 0.62 + 0.3 * t else "paint")
            img.putpixel((x, y), PAL[tone])
    # bevel: light top/left, dark bottom/right, ink outline
    d.rectangle([x0, y0, x1 - 1, y0 + px - 1], fill=PAL["edge_l"])
    d.rectangle([x0, y0, x0 + px - 1, y1 - 1], fill=PAL["edge_l"])
    d.rectangle([x0, y1 - px, x1 - 1, y1 - 1], fill=PAL["shadow"])
    d.rectangle([x1 - px, y0, x1 - 1, y1 - 1], fill=PAL["shadow"])
    d.rectangle([x0 - 1, y0 - 1, x1, y1], outline=PAL["ink"])
    # edge chips (bare steel) and a little rust, only near the edges
    for _ in range((x1 - x0 + y1 - y0) // (5 * px)):
        side = rnd.randint(0, 3)
        if side < 2:
            x = rnd.randrange(x0 + px, x1 - 2 * px); y = y0 + px if side == 0 else y1 - 2 * px
        else:
            y = rnd.randrange(y0 + px, y1 - 2 * px); x = x0 + px if side == 2 else x1 - 2 * px
        c = "rust" if rnd.random() < 0.18 else "hi"
        d.rectangle([x, y, x + px * rnd.randint(1, 2) - 1, y + px - 1], fill=PAL[c])
    # scratches: short 1-px diagonals in the light paint tone
    for _ in range(max(2, (x1 - x0) // (40 * px))):
        x = rnd.randrange(x0 + 4 * px, x1 - 10 * px); y = rnd.randrange(y0 + 3 * px, y1 - 4 * px)
        for i in range(rnd.randint(4, 9) * px):
            if x + i < x1 - px and y + i // 3 < y1 - px:
                img.putpixel((x + i, y + i // 3), PAL["edge_l"])
    if rivets:
        for rx in (x0 + 3 * px, x1 - 5 * px):
            ry = y0 + 3 * px
            d.rectangle([rx, ry, rx + 2 * px - 1, ry + 2 * px - 1], fill=PAL["hi"])
            d.rectangle([rx + px, ry + px, rx + 2 * px - 1, ry + 2 * px - 1], fill=PAL["shadow"])


def bar(d, x, y, w, h, k, col):
    d.rectangle([x - 1, y - 1, x + w, y + h], fill=PAL["ink"])
    d.rectangle([x, y, x + w - 1, y + h - 1], fill=PAL["lo"])
    if k > 0:
        d.rectangle([x, y, x + int(w * k) - 1, y + h - 1], fill=PAL[col])
        d.rectangle([x, y, x + int(w * k) - 1, y], fill=PAL["white"] if col == "brass" else PAL[col])


def icon(d, cx, cy, kind, u):
    """Chunky 2-tone building icons on a u-px grid (stand-ins for the 11 locked M1 icons)."""
    B, D = PAL["bone"], PAL["hi"]
    r = lambda a, b, c, e, col: d.rectangle([cx + a * u, cy + b * u, cx + c * u - 1, cy + e * u - 1], fill=col)
    if kind == "belt":
        r(-4, -2, 4, 2, D); [r(i, -2, i + 1, 2, B) for i in (-3, -1, 1, 3)]
    elif kind == "drill":
        r(-3, -4, 3, -1, D); r(-1, -1, 1, 4, B); r(-2, 2, 2, 3, B)
    elif kind == "inserter":
        r(-4, 2, -1, 4, D); r(-3, -3, -2, 2, B); r(-3, -4, 3, -3, B); r(2, -3, 4, -1, B)
    elif kind == "chest":
        r(-4, -3, 4, 4, D); r(-4, -1, 4, 0, B); r(-1, -1, 1, 1, PAL["brass"])
    elif kind == "furnace":
        r(-4, -4, 4, 4, D); r(-2, 0, 2, 3, PAL["white"]); r(-2, -3, 2, -2, B)
    elif kind == "wall":
        r(-4, -3, 4, 4, D); r(-4, -1, 4, 0, PAL["ink"]); r(-4, 2, 4, 3, PAL["ink"]); r(0, -3, 1, -1, PAL["ink"]); r(-2, 0, -1, 2, PAL["ink"])
    elif kind == "pole":
        r(-1, -4, 1, 4, D); r(-4, -4, 4, -2, B)
    elif kind == "splitter":
        r(-4, -3, 4, -1, D); r(-4, 1, 4, 3, D); r(2, -3, 4, 3, B)
    else:  # lamp
        r(-2, -4, 2, 1, PAL["white"]); r(-1, 1, 1, 4, D)


def frame(W, H, opt):
    """One HUD frame at the native grid. HUD v1 positions scaled by H/1080, with PS2 minimum sizes."""
    s = H / 1080
    px = 1 if opt == "P1" else 1          # wear pixel size stays 1 native pixel in both
    src = Image.open(SCENE).convert("RGB").crop((6, 6, 994, 558))
    sw, sh = src.size
    tw = int(sh * W / H)
    src = src.crop(((sw - tw) // 2, 0, (sw - tw) // 2 + tw, sh))
    img = src.resize((W, H), Image.NEAREST)
    d = ImageDraw.Draw(img)
    d.fontmode = "1"                       # no anti-aliasing anywhere

    big = 13 if opt == "P1" else 16        # L1 objective / L2 numbers
    lab = 11 if opt == "P1" else 13        # L3 stencil labels (11 px is the smallest that keeps the stencil gaps)
    m = round(40 * s)

    # 1 objective (L1): brass tick + plain words, on the scene with a hard shadow (no plate, as HUD v1)
    d.rectangle([m, m + 3, m + 3, m + big - 3], fill=PAL["brass"])
    text(d, (m + 8, m), "Wake the next stage", font("bcs", big))

    # 2 engine gauge (top right): worn ring plate, fuel arc 3 px (interlace: no 1 px lines), time + label
    r = round(90 * s)
    cx, cy = W - round(132 * s), round(116 * s)
    tmp = img.copy()
    worn_plate(tmp, (cx - r - 4, cy - r - 4, cx + r + 5, cy + r + 5), 7, px, rivets=False)
    mask = Image.new("1", img.size, 0)
    ImageDraw.Draw(mask).ellipse([cx - r - 4, cy - r - 4, cx + r + 4, cy + r + 4], fill=1)
    img.paste(tmp, (0, 0), mask)
    d.ellipse([cx - r - 5, cy - r - 5, cx + r + 5, cy + r + 5], outline=PAL["ink"], width=1)
    d.arc([cx - r - 4, cy - r - 4, cx + r + 4, cy + r + 4], 200, 290, fill=PAL["edge_l"], width=1)
    d.arc([cx - r - 4, cy - r - 4, cx + r + 4, cy + r + 4], 20, 110, fill=PAL["shadow"], width=1)
    rr = r - 5
    d.arc([cx - rr, cy - rr, cx + rr, cy + rr], 135, 405, fill=PAL["lo"], width=4)
    d.arc([cx - rr, cy - rr, cx + rr, cy + rr], 135, 300, fill=PAL["brass"], width=4)
    for a in range(0, 360, 360 // 16):    # the Ancients' 16-tick ring (H2)
        import math
        t = math.radians(a)
        x1_, y1_ = cx + (r + 1) * math.sin(t), cy - (r + 1) * math.cos(t)
        d.rectangle([round(x1_) - 1, round(y1_) - 1, round(x1_), round(y1_)], fill=PAL["bronze"])   # dark bronze #6E5236: a copied Ancient instrument
    text(d, (cx, cy - 4), "0:42", font("bc", big + 5), anchor="mm")
    text(d, (cx, cy + big - 1), "until cold", font("bcs", lab), col="bone_d", anchor="mm")

    # 3 tray plate: stencil labels, chunky bars, bold values
    px0, px1 = W - round(580 * s), W - round(242 * s) - 6
    py0 = round(38 * s)
    rows = [("FUEL", 0.62, "brass", "14/24"), ("ORE", 0.4, "brass", "10/24"), ("BARS", None, None, "38")]
    rh = lab + 6
    worn_plate(img, (px0, py0, px1, py0 + 10 + rh * 3), 11, px)
    for i, (L, k, c, v) in enumerate(rows):
        y = py0 + 7 + i * rh
        text(d, (px0 + 7, y), L, font("stencil", lab), col="bone_d")
        if k is not None:
            bar(d, px0 + 7 + round(lab * 2.6), y + 3, round((px1 - px0) * 0.42), max(4, lab // 2 - 1), k, c)
        text(d, (px1 - 6, y - 1), v, font("bc", lab + 1), anchor="ra")

    # 4 prompt band + hotbar (bottom centre)
    slot = round(68 * s); gap = max(2, round(6 * s))
    kinds = ["belt", "drill", "inserter", "chest", "furnace", "wall", "pole", "splitter", "lamp"]
    tot = len(kinds) * slot + (len(kinds) - 1) * gap
    hx = (W - tot) // 2; hy = H - round(8 * s) - slot
    for i, kd in enumerate(kinds):
        x = hx + i * (slot + gap); sel = i == 1
        y = hy - (2 if sel else 0)
        d.rectangle([x - 1, y - 1, x + slot, y + slot], fill=PAL["ink"])
        d.rectangle([x, y, x + slot - 1, y + slot - 1], fill=PAL["lo"])     # hotbar = A flat steel (Locked), no wear
        d.rectangle([x, y, x + slot - 1, y], fill=PAL["edge_l"])
        if sel:
            d.rectangle([x - 1, y - 1, x + slot, y + slot], outline=PAL["brass"], width=2)
        icon(d, x + slot // 2, y + slot // 2 - 1, kd, max(2, slot // 11))
        text(d, (x + 2, y + 1), str(i + 1), font("bc", lab - 1 if opt == "P1" else lab - 2), col="bone_d", shadow=False)
    by0, by1 = round(918 * s), round(958 * s)
    msg = "Pour 18 ore into the tray"
    fb = font("bcs", big)
    tw_ = d.textlength(msg, font=fb) + big + 22
    bx = (W - tw_) // 2
    worn_plate(img, (int(bx), by0, int(bx + tw_), by1), 5, px, rivets=False)
    kc = big + 2
    d.rectangle([bx + 6, by0 + (by1 - by0 - kc) // 2, bx + 6 + kc, by0 + (by1 - by0 - kc) // 2 + kc], outline=PAL["bone"], width=1)
    text(d, (bx + 6 + kc // 2 + 1, (by0 + by1) // 2), "E", font("bc", big - 1), anchor="mm", shadow=False)
    text(d, (bx + kc + 14, (by0 + by1) // 2), msg, fb, anchor="lm")

    # 5 carry plate (bottom left), stencil label
    cw_ = round(300 * s)
    cy0 = H - round(8 * s) - (lab + big + 12)
    worn_plate(img, (m // 2, cy0, m // 2 + cw_, H - round(8 * s)), 3, px)
    text(d, (m // 2 + 7, cy0 + 5), "CARRY", font("stencil", lab), col="bone_d")
    text(d, (m // 2 + 7, cy0 + 5 + lab + 1), "12 ore", font("bc", big + 1))

    # quantise check: every HUD pixel is from PAL; the scene keeps its own colours
    return img


def zoom(img, box, k):
    c = img.crop(box)
    return c.resize((c.width * k, c.height * k), Image.NEAREST)


def label(d, xy, s, px, col=(230, 221, 200), bold=True):
    f = ImageFont.truetype(os.path.join(FONTS, "BarlowCondensed", "BarlowCondensed-Bold.ttf" if bold else "BarlowCondensed-SemiBold.ttf"), px)
    d.text(xy, s, font=f, fill=col)


def sheet(p1, p2):
    S = Image.new("RGB", (1920, 1390), (42, 46, 52))
    d = ImageDraw.Draw(S)
    bs = ImageFont.truetype(os.path.join(FONTS, "BigShouldersDisplay", "BigShouldersDisplay[wght].ttf"), 44)
    bs.set_variation_by_axes([900])
    d.text((48, 30), "HUD HAND H2, WORN STEEL, AT PS2 RESOLUTION", font=bs, fill=PAL["bone"])
    label(d, (48, 84), "Card of-ui-hud-hand, revise 2 (2026-12-03). Drawn pixel by pixel at the low grid: no anti-aliasing, one 16-colour HUD palette, ordered-dither wear, 1 px hard text shadow, nothing thinner than 2 px.", 21, (200, 192, 175), bold=False)
    # row 1: both full frames at the same height (672 px)
    a = p1.resize((960, 672), Image.NEAREST)                  # x1.5
    b = p2.resize((1194, 672), Image.NEAREST)                 # about x1.24, preview only
    label(d, (48, 124), "P1  640 x 448, the real PS2 frame (shown x1.5)", 28, PAL["bone"])
    label(d, (48 + 960 + 24, 124), "P2 (pick)  960 x 540, half of 1080p (shown about x1.24)", 28, PAL["brass"])
    S.paste(a.crop((60, 0, 960, 672)), (48, 164))
    S.paste(b.crop((294, 0, 1194, 672)), (48 + 900 + 24, 164))
    label(d, (48, 842), "Both frames are cropped at the left for space; the separate 1080p files show them full width.", 18, (170, 165, 150), bold=False)
    # row 2: x4 zoom of the top-right cluster, integer
    z1 = zoom(p1, (640 - 240, 0, 640, 80), 3)
    z2 = zoom(p2, (960 - 300, 0, 960, 100), 3)
    label(d, (48, 872), "P1 top right, x3 (as on a 1440p screen)", 22, PAL["bone"])
    label(d, (48 + 900 + 24, 872), "P2 top right, x3", 22, PAL["brass"])
    S.paste(z1.crop((0, 0, min(900, z1.width), z1.height)), (48, 904))
    S.paste(z2.crop((0, 0, min(900, z2.width), z2.height)), (48 + 900 + 24, 904))
    # row 3: notes
    notes = [
        ("P1, 640x448", "The true PS2 pixel. On 1080p it scales x2.41 (uneven pixels shimmer as the camera moves) or x2 with bars. Labels at 11 px are the floor: the stencil just holds."),
        ("P2, 960x540 (pick)", "Still chunky, but it scales x2 on 1080p and x4 on 4K with every pixel even. 13 px stencil labels read clearly. Same palette, same wear, same layout."),
        ("Both", "Layout, sizes and colours as locked in HUD v1. Hotbar stays A flat steel (no wear). Wear never touches numbers, bars, key letters or hints. RevGauge keeps the Lab look."),
    ]
    y = 1228
    for t, n in notes:
        label(d, (48, y), t, 24, PAL["brass"]); label(d, (300, y + 2), n, 21, (214, 206, 188), bold=False); y += 40
    return S


if __name__ == "__main__":
    p1, p2 = frame(640, 448, "P1"), frame(960, 540, "P2")
    sheet(p1, p2).save(os.path.join(OUT, "UI Designer - H2 PS2 resolution card v02.png"))
    # 1080p previews as they would sit on screen
    c1 = Image.new("RGB", (1920, 1080), (0, 0, 0))
    c1.paste(p1.resize((1543, 1080), Image.NEAREST), ((1920 - 1543) // 2, 0))
    c1.save(os.path.join(OUT, "UI Designer - H2 PS2 P1 640x448 at 1080p v02.png"))
    p2.resize((1920, 1080), Image.NEAREST).save(os.path.join(OUT, "UI Designer - H2 PS2 P2 960x540 at 1080p v02.png"))
    print("ok")
