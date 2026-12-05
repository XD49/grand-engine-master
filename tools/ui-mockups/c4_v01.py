"""C4 mockup v01: the held item is the action. Third person HUD, the one-tab inventory (40 slots) with the
optional hand "make" list, and the iso view with the 2-row bottom (hotbar + building palette). True 1080p.
Look: D1 cast plate / H2 worn steel plates, hotbar = A flat steel (locked), accent #F2B226, R1 steel rivets.
Run: python c4_v01.py  ->  reports/board/img/UI Designer - C4 ... v01.png"""
import os, random
from PIL import Image, ImageDraw
from wbps2 import PAL, font, text, worn_plate, bar, OUT

HERE = os.path.dirname(os.path.abspath(__file__))
ICONS = os.path.join(HERE, "export", "hotbar-m1-64px")
IMG = os.path.join(os.path.dirname(OUT), "img")
W, H = 1920, 1080
SLOT, GAP = 68, 8


def scene(name, dim=1.0):
    src = Image.open(os.path.join(OUT, name)).convert("RGB")
    src = src.crop((80, 92, 920, 563))                     # drop Art's caption, keep 16:9
    im = src.resize((W, H), Image.LANCZOS)
    if dim < 1:
        im = Image.blend(Image.new("RGB", im.size, (18, 20, 23)), im, dim)
    return im


# ---------- icons (64 px masters, shown at 44) ----------
def bld(kind):
    return Image.open(os.path.join(ICONS, f"ICON_hotbar_{kind}_v01.png")).convert("RGBA")


def drawn(kind):
    im = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    B, S, SH, Y = PAL["bone"], PAL["hi"], (107, 110, 120), PAL["brass"]
    if kind == "pistol":
        d.polygon([(8, 20), (52, 20), (56, 24), (56, 30), (30, 30), (26, 50), (14, 50), (16, 30), (8, 30)], fill=SH, outline=B)
        d.line([(10, 25), (50, 25)], fill=B, width=2); d.rectangle([22, 32, 26, 38], outline=Y, width=2)
    elif kind == "clip":
        for i, x in enumerate((14, 26, 38)):
            d.rectangle([x, 12, x + 10, 52], fill=SH, outline=B, width=2); d.rectangle([x + 2, 12, x + 8, 18], fill=Y)
    elif kind in ("ore_iron", "ore_copper", "coal"):
        col = {"ore_iron": (150, 160, 172), "ore_copper": (196, 112, 64), "coal": (60, 62, 66)}[kind]
        for (x, y, r) in ((22, 36, 13), (40, 30, 12), (34, 46, 11)):
            d.polygon([(x - r, y), (x - r // 2, y - r), (x + r // 2, y - r), (x + r, y), (x + r // 2, y + r), (x - r // 2, y + r)], fill=col, outline=B)
    elif kind in ("bar_iron", "bar_copper"):
        col = (170, 182, 196) if kind == "bar_iron" else (214, 120, 60)
        for y in (38, 22):
            d.polygon([(10, y + 8), (18, y), (50, y), (56, y + 8), (50, y + 16), (16, y + 16)], fill=col, outline=B)
    elif kind == "gear":
        d.ellipse([12, 12, 52, 52], fill=SH, outline=B, width=3)
        for i in range(8):
            import math
            a = i * math.pi / 4; cx, cy = 32 + 22 * math.cos(a), 32 + 22 * math.sin(a)
            d.rectangle([cx - 4, cy - 4, cx + 4, cy + 4], fill=B)
        d.ellipse([26, 26, 38, 38], fill=Y)
    elif kind == "turret":
        d.rectangle([14, 40, 50, 54], fill=SH, outline=B, width=2); d.rectangle([20, 24, 44, 40], fill=SH, outline=B, width=2)
        d.rectangle([44, 28, 60, 34], fill=B)
    return im


def icon(kind):
    return bld(kind) if kind[0].isupper() else drawn(kind)


NAMES = {"pistol": "Pistol", "clip": "Clips", "ore_iron": "Iron ore", "ore_copper": "Copper ore", "coal": "Coal",
         "bar_iron": "Iron bars", "bar_copper": "Copper bars", "gear": "Gears", "turret": "Gun turret", "BigDrill": "Big drill"}


def nm(k):
    return NAMES.get(k, k)


# ---------- pieces ----------
def slot(img, x, y, kind=None, count="", key="", sel=False, dim=False, locked=False, size=SLOT, empty=False):
    d = ImageDraw.Draw(img, "RGBA")
    if sel:
        y -= 6
    d.rectangle([x - 1, y - 1, x + size, y + size], fill=PAL["ink"])
    d.rectangle([x, y, x + size - 1, y + size - 1], fill=(58, 63, 70, 235) if locked or empty else (76, 79, 87, 235))
    d.rectangle([x, y, x + size - 1, y + 1], fill=PAL["edge_l"])
    if sel:
        d.rectangle([x - 2, y - 2, x + size + 1, y + size + 1], outline=PAL["brass"], width=3)
    if kind and not locked:
        isz = round(size * 0.65)
        ic = icon(kind).resize((isz, isz), Image.LANCZOS)
        if dim:
            ic.putalpha(ic.getchannel("A").point(lambda a: int(a * 0.35)))
        img.paste(ic, (x + (size - isz) // 2, y + (size - isz) // 2 - 1), ic)
    if key:
        text(d, (x + 5, y + 2), key, font("bcs", 15), col="hi", shadow=False)
    if count != "":
        text(d, (x + size - 5, y + size - 3), str(count), font("bc", 20), col="hi" if dim else "bone", anchor="rs")
    if locked:
        text(d, (x + size // 2, y + size // 2), "?", font("bc", 22), col="paint_l", anchor="mm", shadow=False)


def keycap(d, x, y, k, h=26):
    f = font("bc", 18)
    w = max(h, int(d.textlength(k, font=f)) + 12)
    d.rectangle([x, y, x + w, y + h], fill=(42, 39, 35, 220), outline=PAL["brass"], width=2)
    text(d, (x + w // 2, y + h // 2 + 1), k, f, col="white", anchor="mm", shadow=False)
    return w


def verbs(d, cx, y, name, pairs):
    """The held-item line (replaces the plain item name): NAME  [LMB] verb  [RMB] verb ..."""
    fN, fV = font("bc", 22), font("bcs", 20)
    parts = d.textlength(name, font=fN) + 24 + sum(d.textlength(v, font=fV) + d.textlength(k, font=font("bc", 18)) + 34 for k, v in pairs)
    x = cx - parts / 2
    text(d, (x, y + 13), name, fN, col="brass", anchor="lm"); x += d.textlength(name, font=fN) + 24
    for k, v in pairs:
        x += keycap(d, x, y, k) + 6
        text(d, (x, y + 14), v, fV, anchor="lm"); x += d.textlength(v, font=fV) + 16


def hotbar(img, y, items, sel):
    x0 = (W - (10 * SLOT + 9 * GAP)) // 2
    for i, it in enumerate(items):
        k, c = it if it else (None, "")
        slot(img, x0 + i * (SLOT + GAP), y, k, c, str((i + 1) % 10), sel=(i == sel), dim=(c == 0), empty=(it is None))
    return x0


def prompt(img, y, key, msg):
    d = ImageDraw.Draw(img, "RGBA")
    f = font("bcs", 26)
    tw = d.textlength(msg, font=f) + 70
    bx = int((W - tw) // 2)
    worn_plate(img, (bx, y, int(bx + tw), y + 40), 5, 2, rivets=False)
    w = keycap(d, bx + 10, y + 7, key)
    text(d, (bx + w + 20, y + 20), msg, f, anchor="lm")


def corners(img, fight=False):
    d = ImageDraw.Draw(img, "RGBA")
    d.rectangle([40, 42, 45, 66], fill=PAL["brass"])
    text(d, (54, 36), "Make 10 clips before the Blow-by", font("bcs", 30))
    text(d, (56, 76), "4 / 10", font("bc", 22), col="white")
    # engine gauge + tray plate (HUD v1 corner 2+3, D1 plates)
    cx, cy, r = W - 132, 116, 90
    tmp = img.copy(); worn_plate(tmp, (cx - r - 4, cy - r - 4, cx + r + 5, cy + r + 5), 7, 2, rivets=False)
    m = Image.new("1", img.size, 0); ImageDraw.Draw(m).ellipse([cx - r - 4, cy - r - 4, cx + r + 4, cy + r + 4], fill=1)
    img.paste(tmp, (0, 0), m)
    d.ellipse([cx - r - 5, cy - r - 5, cx + r + 5, cy + r + 5], outline=PAL["ink"], width=2)
    d.arc([cx - r + 8, cy - r + 8, cx + r - 8, cy + r - 8], 135, 405, fill=PAL["lo"], width=8)
    d.arc([cx - r + 8, cy - r + 8, cx + r - 8, cy + r - 8], 135, 300, fill=PAL["brass"], width=8)
    text(d, (cx, cy - 8), "0:42", font("bc", 40), anchor="mm"); text(d, (cx, cy + 26), "until cold", font("bcs", 17), col="bone_d", anchor="mm")
    px0, px1, py0 = W - 580, W - 248, 38
    worn_plate(img, (px0, py0, px1, py0 + 104), 11, 2)
    for i, (L, k, v) in enumerate([("FUEL", 0.62, "14/24"), ("ORE", 0.4, "10/24"), ("BARS", None, "38")]):
        yy = py0 + 12 + i * 30
        text(d, (px0 + 14, yy), L, font("stencil", 18), col="bone_d")
        if k is not None:
            bar(d, px0 + 80, yy + 6, 150, 10, k, "brass")
        text(d, (px1 - 12, yy - 2), v, font("bc", 22), anchor="ra")


def ammo(img):
    d = ImageDraw.Draw(img, "RGBA")
    x0, y0 = W - 304, H - 8 - 68
    worn_plate(img, (x0, y0, W - 24, H - 8), 21, 2)
    text(d, (x0 + 16, y0 + 10), "ROUNDS", font("stencil", 17), col="bone_d")
    text(d, (x0 + 16, y0 + 30), "7", font("bc", 36), col="white"); text(d, (x0 + 46, y0 + 40), "/ 93", font("bc", 24))
    for i in range(10):
        d.rectangle([x0 + 130 + i * 13, y0 + 40, x0 + 139 + i * 13, y0 + 56], fill=PAL["brass"] if i < 7 else PAL["lo"], outline=PAL["ink"])


def crosshair(d, cx=W // 2, cy=H // 2 - 40):
    for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)):
        d.rectangle([cx + dx * 10 - (2 if dy else 0) + min(0, dx * 10), cy + dy * 10 + min(0, dy * 10) - (2 if dx else 0),
                     cx + dx * 10 + (1 if dy else 0) + max(0, dx * 10), cy + dy * 10 + max(0, dy * 10) + (1 if dx else 0)], fill=PAL["bone"])
    d.rectangle([cx - 1, cy - 1, cx + 1, cy + 1], fill=PAL["brass"])


HOT = [("pistol", ""), ("clip", 9), ("Belt", 48), ("Inserter", 12), ("Drill", 4), ("Smelter", 2), ("Chest", 3), ("ore_iron", 50), ("Wall", 0), None]


def third_person():
    img = scene("Art - bar piles colour C third.png")
    d = ImageDraw.Draw(img, "RGBA")
    corners(img); crosshair(d); ammo(img)
    prompt(img, 918, "E", "Open the tray")
    verbs(d, W // 2, 967, "Pistol", [("LMB", "Shoot"), ("RMB", "Aim"), ("R", "Reload"), ("V", "Bash")])
    hotbar(img, 1004, HOT, 0)
    return img


INV = [("ore_iron", 50), ("ore_iron", 50), ("ore_iron", 23), ("ore_copper", 50), ("ore_copper", 18), ("coal", 41), ("bar_iron", 36), ("bar_copper", 12), ("gear", 20), ("clip", 9),
       ("Belt", 48), ("Inserter", 12), ("Drill", 4), ("Smelter", 2), ("Chest", 3), ("Splitter", 2), ("pistol", "")] + [None] * 23


def inventory(make=True):
    img = scene("Art - bar piles colour C third.png", dim=0.45)
    d = ImageDraw.Draw(img, "RGBA")
    corners(img)
    ISZ, IG = 60, 6
    gw = 10 * ISZ + 9 * IG
    mw = 420 if make else 0
    ww = 40 + gw + (30 + mw if make else 0)
    wx = (W - ww) // 2; wy = 250; wh = 4 * ISZ + 3 * IG + 118
    worn_plate(img, (wx, wy, wx + ww, wy + wh), 31, 2)
    text(d, (wx + 20, wy + 16), "PACK", font("stencil", 26), col="bone")
    text(d, (wx + 104, wy + 20), "17 / 40 slots", font("bcs", 20), col="bone_d")
    text(d, (wx + 20 + gw, wy + 20), "one tab: everything you carry", font("bcs", 18), col="bone_d", anchor="ra")
    gx, gy = wx + 20, wy + 60
    items = [it for it in INV if it is None or it[1] != 0] + [None]
    items = INV
    for i, it in enumerate(items[:40]):
        x, y = gx + (i % 10) * (ISZ + IG), gy + (i // 10) * (ISZ + IG)
        if it is None:
            slot(img, x, y, size=ISZ, empty=True)
        else:
            slot(img, x, y, it[0], it[1], size=ISZ, dim=(it[1] == 0))
    text(d, (gx, gy + 4 * (ISZ + IG) + 6), "Drag a stack onto the hotbar = a shortcut (the stack stays here).", font("bcs", 17), col="bone_d")
    text(d, (gx, gy + 4 * (ISZ + IG) + 28), "Click = take   Right click = half   Shift + click = into the open tray or chest", font("bcs", 17), col="bone_d")
    # drag in progress: iron bars -> hotbar slot 10
    hx0 = (W - (10 * SLOT + 9 * GAP)) // 2
    tx, ty = hx0 + 9 * (SLOT + GAP) + SLOT // 2, 1004 + SLOT // 2
    sx, sy = gx + 6 * (ISZ + IG) + ISZ // 2, gy + ISZ // 2
    ghost = icon("bar_iron").resize((50, 50), Image.LANCZOS)
    img.paste(ghost, (tx - 10, ty - 50), ghost)
    d.polygon([(tx + 22, ty - 20), (tx + 22, ty + 4), (tx + 29, ty - 2), (tx + 36, ty + 10), (tx + 41, ty + 7), (tx + 35, ty - 4), (tx + 44, ty - 5)], fill=PAL["bone"], outline=PAL["ink"])
    text(d, (tx + 50, ty - 40), "dragging Iron bars to slot 0", font("bcs", 18), col="white")
    if make:
        mx = gx + gw + 30
        d.line([(mx - 15, gy), (mx - 15, gy + 4 * (ISZ + IG) - IG)], fill=PAL["bronze"], width=2)
        text(d, (mx, wy + 16), "MAKE", font("stencil", 26))
        text(d, (mx + 86, wy + 20), "by hand, 1 s each", font("bcs", 18), col="bone_d")
        rows = [("clip", "Clips x2", "1 iron bar", "18", True), ("Belt", "Belt x10", "5 iron bars", "7", True),
                ("Inserter", "Inserter", "2 iron + 1 gear", "10", True), ("Chest", "Chest", "8 iron bars", "4", True),
                ("turret", "Gun turret", "research Gun turrets", "", False)]
        for i, (k, n_, cost, can, ok) in enumerate(rows):
            y = gy + i * 52
            hl = i == 0
            if hl:
                d.rectangle([mx - 6, y - 4, mx + mw - 10, y + 46], outline=PAL["brass"], width=2)
            ic = icon(k).resize((40, 40), Image.LANCZOS)
            if not ok:
                ic.putalpha(ic.getchannel("A").point(lambda a: int(a * 0.35)))
            img.paste(ic, (mx, y), ic)
            text(d, (mx + 52, y + 1), n_, font("bc", 21), col="bone" if ok else "hi")
            text(d, (mx + 52, y + 24), cost, font("bcs", 17), col="bone_d" if ok else "hi")
            if can:
                text(d, (mx + mw - 20, y + 10), "x" + can, font("bc", 20), col="white", anchor="ra")
        y = gy + 5 * 52 + 2
        text(d, (mx, y), "Click = make 1   Shift = make 5", font("bcs", 17), col="bone_d")
        # craft queue (bottom right, HUD v1 section 1): one clip being made
        qx, qy = W - 24 - 44, H - 8 - 44 - 80
        slot(img, qx, qy, "clip", "2", size=44)
        d.arc([qx - 4, qy - 4, qx + 48, qy + 48], -90, 130, fill=PAL["brass"], width=3)
    hotbar(img, 1004, HOT[:9] + [None], 9)
    verbs(d, W // 2, 967, "TAB", [("Esc", "Close")])
    return img


PAL_ROW = ["Belt", "Splitter", "Inserter", "Chest", "Drill", "BigDrill", "Smelter", "Forge", "Assembler", "Lab", "Wall", "turret"]
PAL_CNT = [48, 2, 12, 3, 4, 0, 2, 0, 1, 1, 0, None]
FAM_GAP = {3: 14, 5: 14, 7: 14, 9: 14, 10: 14}       # gaps between families: move | store | mine | heat | make/learn | guard


def iso():
    img = scene("Art - bar piles colour C iso.png")
    d = ImageDraw.Draw(img, "RGBA")
    corners(img)
    # ghost belt under the cursor + cursor label (HUD v1: build line at the cursor)
    gx, gy = 1180, 640
    d.polygon([(gx, gy), (gx + 70, gy - 34), (gx + 140, gy), (gx + 70, gy + 34)], fill=(230, 221, 200, 60), outline=PAL["bone"])
    for i in range(3):
        a = gx + 30 + i * 28
        d.line([(a, gy + 6 - i * 0), (a + 14, gy - 2), (a + 28, gy + 6)], fill=PAL["bone"], width=3)
    d.polygon([(gx + 96, gy + 18), (gx + 96, gy + 40), (gx + 104, gy + 34), (gx + 112, gy + 48), (gx + 117, gy + 45), (gx + 110, gy + 32), (gx + 120, gy + 31)], fill=PAL["bone"], outline=PAL["ink"])
    worn_plate(img, (gx + 126, gy + 40, gx + 326, gy + 74), 8, 2, rivets=False)
    text(d, (gx + 138, gy + 57), "Belt x48", font("bc", 20), anchor="lm"); keycap(d, gx + 228, gy + 44, "R"); text(d, (gx + 262, gy + 57), "rotate", font("bcs", 18), anchor="lm")
    # remove: hold right click on a building
    # bottom stack for iso: prompt 856-896, held line 904-930, hotbar 936-1004, palette 1020-1072 (52 px)
    verbs(d, W // 2, 886, "Belt", [("LMB", "Place"), ("RMB hold", "Remove"), ("R", "Rotate"), ("MMB", "Pick type")])
    hot = [("Belt", 48), ("clip", 9), ("pistol", ""), ("Inserter", 12), ("Drill", 4), ("Smelter", 2), ("Chest", 3), ("ore_iron", 50), ("Wall", 0), None]
    hotbar(img, 930, hot, 0)
    P = 50; tot = len(PAL_ROW) * P + (len(PAL_ROW) - 1) * 6 + sum(FAM_GAP.values())
    x = (W - tot) // 2; y = 1022
    worn_plate(img, (x - 14, y - 8, x + tot + 14, H - 2), 41, 2, rivets=True)
    for i, k in enumerate(PAL_ROW):
        c = PAL_CNT[i]
        slot(img, x, y, k, "" if c is None else c, size=P, dim=(c == 0), locked=(c is None))
        x += P + 6 + FAM_GAP.get(i, 0)
    text(d, ((W - tot) // 2 - 30, y + 26), "BUILD", font("stencil", 18), col="bone_d", anchor="rm")
    return img


def tag(img, s):
    d = ImageDraw.Draw(img, "RGBA")
    d.rectangle([0, 0, 520, 30], fill=(18, 20, 23, 200))
    text(d, (10, 4), s, font("bcs", 18), col="bone_d", shadow=False)
    return img


if __name__ == "__main__":
    tag(third_person(), "C4 v01  third person, the pistol held (no inventory open)").save(os.path.join(OUT, "UI Designer - C4 hotbar inventory v01.png"))
    tag(inventory(True), "C4 v01  TAB: one-tab pack (40) + MAKE list (K1, Systems' pick)").save(os.path.join(OUT, "UI Designer - C4 inventory make list v01.png"))
    tag(inventory(False), "C4 v01  TAB: one-tab pack (40), no make list (K2)").save(os.path.join(OUT, "UI Designer - C4 inventory no make list v01.png"))
    tag(iso(), "C4 v01  iso: hotbar + building palette (2 rows), a belt held").save(os.path.join(OUT, "UI Designer - C4 hotbar inventory iso v01.png"))
    print("ok")
