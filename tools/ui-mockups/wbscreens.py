"""PS2 pixel-art screens in the H2 worn-steel hand, 960x540 grid shown x2 (explore, PROPOSED).
1 codex / raider entry (Knocker, design A), 2 world map, 3 off-screen markers per raider type, 4 build menu.
Uses wbps2's palette and worn plate; fonts are the approved OFL TTFs (no pixel cut yet)."""
import os, math, random
from PIL import Image, ImageDraw, ImageFont
import wbps2
from wbps2 import PAL, font, text, worn_plate, bar, ROOT, OUT, SCENE

W, H = 960, 540
# shares wbps2.PAL so its text() knows the extra colours
PAL.update({"master": (242, 178, 38), "rust_r": (106, 46, 40), "frost": (196, 214, 230), "warm": (120, 96, 66),
            "ground": (58, 56, 54), "ground_d": (44, 44, 46), "fog": (30, 33, 38), "amber": (255, 176, 74)})
KNOCKER = os.path.normpath(os.path.join(ROOT, "..", "wt-art", "reports", "art", "codex", "codex_knocker_design3_artpass_v01.png"))
ICONS = os.path.join(ROOT, "tools", "ui-mockups", "export", "hotbar-m1-64px")
BAYER = wbps2.BAYER


def base_scene(dim=0.55):
    """Art's PS2 frame on the 960x540 grid, dimmed toward ink for full-screen menus."""
    src = Image.open(SCENE).convert("RGB").crop((6, 6, 994, 558))
    img = src.resize((W, H), Image.NEAREST)
    ink = Image.new("RGB", (W, H), PAL["ink"])
    return Image.blend(img, ink, dim)


def snap(im, size):
    """Downscale an image onto the pixel grid and map it to the HUD palette (+ creature colours)."""
    im = im.convert("RGBA").resize(size, Image.BOX)
    keys = list(PAL.values()) + [(255, 59, 46), (150, 70, 50), (190, 110, 70), (110, 100, 80)]
    out = Image.new("RGBA", size, (0, 0, 0, 0))
    for y in range(size[1]):
        for x in range(size[0]):
            r, g, b, a = im.getpixel((x, y))
            if a < 128:
                continue
            c = min(keys, key=lambda k: (k[0] - r) ** 2 + (k[1] - g) ** 2 + (k[2] - b) ** 2)
            out.putpixel((x, y), c + (255,))
    return out


def star(d, cx, cy, r, col="red"):
    """The locked spiked 4-point star, drawn hard-edged with a 1-px ink rim."""
    k = max(2, r // 3)
    pts = [(cx, cy - r), (cx + k, cy - k), (cx + r, cy), (cx + k, cy + k), (cx, cy + r), (cx - k, cy + k), (cx - r, cy), (cx - k, cy - k)]
    d.polygon([(x + (1 if x > cx else -1 if x < cx else 0), y + (1 if y > cy else -1 if y < cy else 0)) for x, y in pts], fill=PAL["ink"])
    d.polygon(pts, fill=PAL[col])


def keyhint(d, x, y, key, words):
    f = font("bcs", 13)
    w = d.textlength(key, font=f) + 8
    d.rectangle([x, y, x + w, y + 15], outline=PAL["bone"])
    text(d, (x + 4, y + 1), key, f, shadow=False)
    text(d, (x + w + 5, y + 1), words, f)
    return x + w + 5 + d.textlength(words, font=f) + 16


# ---------------------------------------------------------------- 1 codex
def codex():
    img = base_scene(0.7)
    d = ImageDraw.Draw(img); d.fontmode = "1"
    worn_plate(img, (24, 20, W - 24, H - 20), 21)
    # tabs (stencil labels)
    tabs = ["RAIDERS", "PLACES", "THE ENGINE", "GLYPHS"]
    x = 40
    for i, t in enumerate(tabs):
        f = font("stencil", 15)
        tw = int(d.textlength(t, font=f)) + 20
        sel = i == 0
        d.rectangle([x, 34, x + tw, 56], fill=PAL["lo"] if sel else PAL["paint_d"], outline=PAL["brass"] if sel else PAL["ink"], width=2 if sel else 1)
        text(d, (x + 10, 37), t, f, col="bone" if sel else "bone_d")
        x += tw + 8
    text(d, (W - 40, 38), "THE MASTER'S LOG", font("stencil", 15), col="bone_d", anchor="ra")
    # list column
    lx0, lx1 = 40, 250
    d.rectangle([lx0, 70, lx1, H - 60], fill=PAL["shadow"], outline=PAL["ink"])
    entries = [("Siphon", True), ("Glowplug", True), ("Knocker", True), ("? ? ?", False)]
    for i, (n, seen) in enumerate(entries):
        y = 80 + i * 34
        sel = n == "Knocker"
        if sel:
            d.rectangle([lx0 + 4, y - 3, lx1 - 4, y + 25], fill=PAL["lo"], outline=PAL["brass"], width=2)
        cx = lx0 + 22
        shape = ["hunch", "arrow", "block", "hump"][i]
        sil(d, cx, y + 11, shape, PAL["bone_d"] if seen else PAL["paint_l"])
        text(d, (lx0 + 44, y + 1), n, font("bc", 18), col="bone" if seen else "edge_l")
    text(d, (lx0 + 10, H - 86), "3 of 4 raiders seen", font("bcs", 13), col="bone_d")
    # portrait panel
    px0, py0, px1, py1 = 266, 70, 600, H - 60
    d.rectangle([px0, py0, px1, py1], fill=(26, 30, 44), outline=PAL["ink"])
    for yy in range(py0 + 1, py1):          # dithered floor glow under the figure
        if yy > py1 - 40:
            for xx in range(px0 + 1, px1):
                if BAYER[yy % 4][xx % 4] < (yy - (py1 - 40)) // 3:
                    img.putpixel((xx, yy), PAL["shadow"])
    k = Image.open(KNOCKER).convert("RGB").crop((0, 60, 770, 1000))
    kh = py1 - py0 - 24
    kw = int(k.width * kh / k.height)
    ks = k.resize((kw, kh), Image.NEAREST).convert("RGBA")   # Art's codex art is already pixel art: keep its colours
    px = ks.load()
    for yy in range(ks.height):                                 # knock out the navy backdrop
        for xx in range(ks.width):
            r, g, b, a = px[xx, yy]
            if b > r + 8 and r < 60 and g < 60:
                px[xx, yy] = (0, 0, 0, 0)
    img.paste(ks, (px0 + (px1 - px0 - kw) // 2, py0 + 14), ks)
    text(d, (px0 + 8, py1 - 18), "Master, 1.8 m, for size", font("bcs", 12), col="bone_d")
    # text column
    tx = 616
    fbig = ImageFont.truetype(os.path.join(wbps2.FONTS, "BigShouldersDisplay", "BigShouldersDisplay[wght].ttf"), 40)
    fbig.set_variation_by_axes([900])
    text(d, (tx, 70), "KNOCKER", fbig)
    text(d, (tx, 116), "The heavy one. About 5 m.", font("bcs", 16), col="bone_d")
    rows = [("WANTS", "The engine. It walks to the nearest open face."),
            ("TELL", "It stops, and you hear three knocks. Then it charges."),
            ("BREAKS", "Walls and anything in its way."),
            ("COMES", "With the first nest, then with the raids.")]
    y = 146
    for lab, val in rows:
        text(d, (tx, y), lab, font("stencil", 13), col="brass")
        y = wrap(d, tx + 62, y - 1, val, font("bcs", 15), W - 44 - (tx + 62)) + 8
    d.rectangle([tx, y + 2, W - 44, y + 3], fill=PAL["brass_d"])
    y = wrap(d, tx, y + 12, "The Siphons' big ones, built round stolen pistons. You hear them before you see them.",
             font("bcs", 15), W - 44 - tx, col="bone")
    # footer keys
    x = 40
    for k_, w_ in (("Esc", "Close"), ("Q E", "Tab"), ("W S", "Entry")):
        x = keyhint(d, x, H - 46, k_, w_)
    return img


def wrap(d, x, y, s, f, width, col="bone"):
    words, line = s.split(), ""
    for w in words:
        t = (line + " " + w).strip()
        if d.textlength(t, font=f) > width:
            text(d, (x, y), line, f, col=col); y += f.size + 3; line = w
        else:
            line = t
    if line:
        text(d, (x, y), line, f, col=col); y += f.size + 3
    return y


def sil(d, cx, cy, shape, col, u=2):
    """Tiny raider silhouettes from Art's three shapes (+ the Seizer's hump)."""
    r = lambda a, b, c, e: d.rectangle([cx + a * u, cy + b * u, cx + c * u - 1, cy + e * u - 1], fill=col)
    if shape == "hunch":
        r(-3, -2, 2, 4); r(-2, -4, 1, -2); r(2, -6, 3, -1); r(1, -7, 4, -6)
    elif shape == "arrow":
        r(-5, 0, 5, 2); r(-3, -1, 3, 0); r(3, -1, 6, 1); r(-5, 2, -4, 4); r(3, 2, 4, 4)
    elif shape == "block":
        r(-4, -5, 4, 3); r(-3, 3, -1, 6); r(1, 3, 3, 6); r(4, -3, 7, 2)
    else:
        r(-6, -2, 6, 4); r(-4, -5, 3, -2); r(-2, -7, 1, -5); r(-5, 4, -3, 6); r(3, 4, 5, 6)


# ---------------------------------------------------------------- 2 map
def worldmap():
    img = base_scene(0.75)
    d = ImageDraw.Draw(img); d.fontmode = "1"
    worn_plate(img, (24, 20, W - 24, H - 20), 33)
    mx0, my0, mx1, my1 = 40, 40, 700, H - 40
    cx, cy = 370, 290
    rnd = random.Random(4)
    # region bands: ground tones by distance, ordered dither between neighbours, fog past what was seen
    bands = [(70, PAL["warm"]), (130, PAL["ground"]), (190, (66, 62, 58)), (240, PAL["ground_d"]), (999, (36, 34, 36))]
    noise = [[rnd.random() for _ in range(80)] for _ in range(60)]
    for y in range(my0, my1):
        for x in range(mx0, mx1):
            dist = math.hypot(x - cx, (y - cy) * 1.15) + 18 * (noise[(y - my0) // 8][(x - mx0) // 9] - 0.5)
            col = bands[-1][1]
            for i, (rr, c) in enumerate(bands):
                if dist < rr:
                    nxt = bands[min(i + 1, len(bands) - 1)][1]
                    t = (rr - dist) / 10
                    col = nxt if t < 1 and BAYER[y % 4][x % 4] / 16 > t else c
                    break
            if dist > 215 and BAYER[y % 4][x % 4] < 9:           # unexplored: fog dither
                col = PAL["fog"]
            img.putpixel((x, y), col)
    # the court and the engine (4 faces, south open)
    d.rectangle([cx - 22, cy - 22, cx + 22, cy + 22], outline=PAL["edge_l"], width=2)
    d.rectangle([cx - 8, cy - 8, cx + 8, cy + 8], fill=PAL["bronze"])   # the engine is Ancient: dark bronze, never the Master's yellow
    for ox, oy in ((-8, -8), (6, -8), (-8, 6), (6, 6)):
        d.rectangle([cx + ox, cy + oy, cx + ox + 2, cy + oy + 2], fill=PAL["white"] if oy > 0 else PAL["bone_d"])
    # heat area = build area: one circle from the centre, south fan open; frost line in bone dashes (2 px)
    R = 46
    for a in range(0, 360, 6):
        if 30 <= a <= 150:          # south fan (screen down)
            t1, t2 = math.radians(a), math.radians(a + 3)
            d.line([(cx + R * math.cos(t1), cy + R * math.sin(t1)), (cx + R * math.cos(t2), cy + R * math.sin(t2))], fill=PAL["frost"], width=2)
    text(d, (cx + 34, cy + 44), "frost line", font("bcs", 12), col="frost")
    # nests: rust camp marks; active = red star, cleared = warm crater
    for nx, ny, state in ((560, 130, "active"), (190, 420, "active"), (600, 430, "cleared")):
        if state == "cleared":
            d.ellipse([nx - 7, ny - 5, nx + 7, ny + 5], fill=PAL["warm"], outline=PAL["white"])
        else:
            d.ellipse([nx - 7, ny - 5, nx + 7, ny + 5], fill=PAL["rust_r"], outline=PAL["ink"])
            star(d, nx, ny - 10, 6)
    # points of interest seen: shrine, dead small engine
    for px_, py_ in ((470, 200), (260, 170)):
        d.rectangle([px_ - 3, py_ - 3, px_ + 3, py_ + 3], outline=PAL["bone_d"], width=2)
    # the player (the Master's yellow, only ever on the Master)
    pxm, pym = cx + 6, cy + 70
    d.polygon([(pxm, pym - 6), (pxm + 5, pym + 5), (pxm, pym + 2), (pxm - 5, pym + 5)], fill=PAL["master"], outline=PAL["ink"])
    # region names, codex words, in stencil (PROPOSED: on the big map only)
    for nm, x, y in (("HOME", cx - 18, cy - 50), ("OUTSKIRTS", cx + 70, cy - 120), ("WILDS", cx - 230, cy - 200), ("DEEP", mx0 + 12, my1 - 26)):
        text(d, (x, y), nm, font("stencil", 15), col="bone_d")
    d.rectangle([mx0 - 1, my0 - 1, mx1, my1], outline=PAL["ink"], width=2)
    # legend
    lx = 716
    text(d, (lx, 44), "MAP", font("stencil", 22), col="bone")
    items = [("you", "player"), ("the engine", "engine"), ("frost line = build line", "frost"),
             ("nest", "nest"), ("cleared nest", "crater"), ("place seen", "poi"), ("not seen yet", "fog")]
    y = 84
    for lab, k in items:
        x0 = lx + 8
        if k == "player":
            d.polygon([(x0 + 6, y), (x0 + 11, y + 11), (x0 + 6, y + 8), (x0 + 1, y + 11)], fill=PAL["master"])
        elif k == "engine":
            d.rectangle([x0, y + 1, x0 + 11, y + 11], fill=PAL["bronze"])
        elif k == "frost":
            d.line([(x0, y + 6), (x0 + 4, y + 6)], fill=PAL["frost"], width=2); d.line([(x0 + 7, y + 6), (x0 + 11, y + 6)], fill=PAL["frost"], width=2)
        elif k == "nest":
            d.ellipse([x0, y + 4, x0 + 12, y + 12], fill=PAL["rust_r"]); star(d, x0 + 6, y + 1, 4)
        elif k == "crater":
            d.ellipse([x0, y + 3, x0 + 12, y + 11], fill=PAL["warm"], outline=PAL["white"])
        elif k == "poi":
            d.rectangle([x0 + 2, y + 2, x0 + 9, y + 9], outline=PAL["bone_d"], width=2)
        else:
            for yy in range(y, y + 12):
                for xx in range(x0, x0 + 12):
                    img.putpixel((xx, yy), PAL["fog"] if BAYER[yy % 4][xx % 4] < 9 else (36, 34, 36))
        text(d, (lx + 28, y - 1), lab, font("bcs", 15))
        y += 26
    y += 10
    text(d, (lx, y), "Stage 1. The engine:", font("bcs", 15), col="bone_d")
    text(d, (lx, y + 20), "2:10 until cold", font("bc", 18))
    x = 40
    for k_, w_ in (("M", "Close"), ("Wheel", "Zoom"), ("Drag", "Move")):
        x = keyhint(d, x, H - 34, k_, w_)
    return img


# ---------------------------------------------------------------- 3 off-screen markers
def markers():
    img = Image.open(SCENE).convert("RGB").crop((6, 6, 994, 558)).resize((W, H), Image.NEAREST)
    d = ImageDraw.Draw(img); d.fontmode = "1"
    # three ways to tell the types apart, all keeping the locked red spiked star
    worn_plate(img, (24, 300, W - 24, H - 24), 41)
    cols = [("M1  As locked", "One star for every raider.", None),
            ("M2  Size ladder (pick)", "Same star, sized by the creature:\nSiphon < Glowplug < Knocker < Seizer.", "size"),
            ("M3  Star + type mark", "Same star, plus a small bone\nshape of the raider beside it.", "badge")]
    sizes = {"Siphon": 5, "Glowplug": 6, "Knocker": 8, "Seizer": 11}
    shapes = {"Siphon": "hunch", "Glowplug": "arrow", "Knocker": "block", "Seizer": "hump"}
    for i, (t, note, mode) in enumerate(cols):
        x0 = 44 + i * 300
        text(d, (x0, 312), t, font("bc", 18), col="brass" if mode == "size" else "bone")
        y = 336
        for ln in note.split("\n"):
            text(d, (x0, y), ln, font("bcs", 13), col="bone_d"); y += 15
        for j, nm in enumerate(sizes):
            cx, cy = x0 + 26 + j * 66, 430
            r = sizes[nm] if mode == "size" else 7
            if mode == "size":
                r = int(r * 1.6)
            star(d, cx, cy, r)
            if mode == "badge":
                sil(d, cx + 14, cy - 2, shapes[nm], PAL["bone"], u=1)
            text(d, (cx, 470), nm, font("bcs", 13), col="bone_d", anchor="ma")
    # live example on the scene edge (M2): a Knocker off to the right, Siphons off to the left
    star(d, W - 18, 150, 13); star(d, 16, 120, 8); star(d, 16, 170, 8); star(d, 400, 14, 10)
    text(d, (W - 40, 140), "off-screen Knocker", font("bcs", 12), col="bone_d", anchor="ra")
    text(d, (36, 110), "Siphons", font("bcs", 12), col="bone_d")
    text(d, (412, 8), "Glowplug", font("bcs", 12), col="bone_d")
    return img


# ---------------------------------------------------------------- 4 build menu
def buildmenu():
    img = base_scene(0.45)
    d = ImageDraw.Draw(img); d.fontmode = "1"
    x0, y0, x1, y1 = 180, 110, 780, 400
    worn_plate(img, (x0, y0, x1, y1), 51)
    text(d, (x0 + 16, y0 + 12), "BUILD", font("stencil", 22))
    cats = ["MOVE", "MAKE", "DIG", "STORE", "GUARD"]
    x = x0 + 110
    for i, c in enumerate(cats):
        f = font("stencil", 14); tw = int(d.textlength(c, font=f)) + 16
        sel = i == 1
        d.rectangle([x, y0 + 14, x + tw, y0 + 34], fill=PAL["lo"] if sel else PAL["paint_d"], outline=PAL["brass"] if sel else PAL["ink"], width=2 if sel else 1)
        text(d, (x + 8, y0 + 17), c, f, col="bone" if sel else "bone_d")
        x += tw + 6
    names = ["Belt", "Splitter", "Inserter", "Drill", "BigDrill", "Smelter", "Forge", "Assembler", "Lab", "Chest", "Wall"]
    label = {"BigDrill": "Big drill"}
    t = 46; gx, gy = x0 + 16, y0 + 50
    for i, n in enumerate(names):
        cx = gx + (i % 6) * (t + 8); cy = gy + (i // 6) * (t + 22)
        sel = n == "Smelter"
        d.rectangle([cx - 1, cy - 1, cx + t, cy + t], fill=PAL["ink"])
        d.rectangle([cx, cy, cx + t - 1, cy + t - 1], fill=PAL["lo"])
        d.rectangle([cx, cy, cx + t - 1, cy], fill=PAL["edge_l"])
        if sel:
            d.rectangle([cx - 1, cy - 1, cx + t, cy + t], outline=PAL["brass"], width=2)
        ic = snap(Image.open(os.path.join(ICONS, f"ICON_hotbar_{n}_v01.png")), (36, 36))
        img.paste(ic, (cx + 5, cy + 5), ic)
        text(d, (cx + t // 2, cy + t + 3), label.get(n, n), font("bcs", 12), col="bone" if sel else "bone_d", anchor="ma")
    # details of the selected one
    dx = x0 + 16 + 6 * (t + 8) + 6
    d.rectangle([dx - 8, y0 + 46, dx - 7, y1 - 46], fill=PAL["ink"])
    text(d, (dx, y0 + 48), "Smelter", font("bc", 24))
    y = wrap(d, dx, y0 + 80, "Turns ore into bars. Needs fuel.", font("bcs", 15), x1 - 16 - dx)
    y += 8
    for lab, val, k in (("COST", "8 ore", 1.0), ("SIZE", "2 x 2", None), ("HEAT", "needs heat to place", None)):
        text(d, (dx, y), lab, font("stencil", 13), col="brass"); text(d, (dx + 52, y - 1), val, font("bcs", 15)); y += 22
    text(d, (dx, y + 4), "You carry 12 ore.", font("bcs", 14), col="bone_d")
    x = x0 + 16
    for k_, w_ in (("Click", "Pick"), ("1-9", "Put on the hotbar"), ("Tab", "Close")):
        x = keyhint(d, x, y1 - 30, k_, w_)
    # the hotbar stays visible under the menu (locked look, flat steel)
    slot = 34; gap = 3; kinds = ["belt", "drill", "inserter", "chest", "furnace", "wall", "pole", "splitter", "lamp"]
    tot = 9 * slot + 8 * gap; hx = (W - tot) // 2; hy = H - 4 - slot
    for i, kd in enumerate(kinds):
        x = hx + i * (slot + gap)
        d.rectangle([x - 1, hy - 1, x + slot, hy + slot], fill=PAL["ink"]); d.rectangle([x, hy, x + slot - 1, hy + slot - 1], fill=PAL["lo"])
        wbps2.icon(d, x + slot // 2, hy + slot // 2, kd, 3)
    return img


def card(frames):
    S = Image.new("RGB", (2020, 1250), (42, 46, 52))
    d = ImageDraw.Draw(S)
    bs = ImageFont.truetype(os.path.join(wbps2.FONTS, "BigShouldersDisplay", "BigShouldersDisplay[wght].ttf"), 40); bs.set_variation_by_axes([900])
    d.text((40, 24), "PS2 PIXEL SCREENS IN THE H2 WORN-STEEL HAND (EXPLORE)", font=bs, fill=PAL["bone"])
    f = ImageFont.truetype(os.path.join(wbps2.FONTS, "BarlowCondensed", "BarlowCondensed-SemiBold.ttf"), 20)
    d.text((40, 72), "960 x 540 grid shown x1 here (x2 in the 1080p files). Same 16-colour palette, dithered wear and hard pixels as the HUD card. Fonts: our OFL TTFs, no pixel cut yet.", font=f, fill=(200, 192, 175))
    fb = ImageFont.truetype(os.path.join(wbps2.FONTS, "BarlowCondensed", "BarlowCondensed-Bold.ttf"), 24)
    titles = ["1  Log: raider entry (Knocker, design A)", "2  World map", "3  Off-screen markers by type (pick M2)", "4  Build menu"]
    for i, (fr, t) in enumerate(zip(frames, titles)):
        x = 40 + (i % 2) * 980; y = 112 + (i // 2) * 570
        d.text((x, y), t, font=fb, fill=PAL["brass"])
        S.paste(fr, (x, y + 32))
    return S


if __name__ == "__main__":
    fr = [codex(), worldmap(), markers(), buildmenu()]
    names = ["Log raider entry", "World map", "Off-screen markers", "Build menu"]
    for im, n in zip(fr, names):
        im.resize((1920, 1080), Image.NEAREST).save(os.path.join(OUT, f"UI Designer - PS2 screens - {n} 1080p v02.png"))
    card(fr).save(os.path.join(OUT, "UI Designer - PS2 screens card v02.png"))
    print("ok")
