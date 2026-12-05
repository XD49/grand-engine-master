"""C4 mockup v03: MAKE side = big category tabs first (Factorio crafting groups / Minecraft recipe book), then the
selected tab's icon grid with one row per subgroup. The PACK stays one tab (4 Dec lock). Uses the 64 px item icons.
Run: python c4_v03.py  ->  reports/board/img/UI Designer - C4 make tabs <tab> v03.png"""
import c4_v01 as C
from c4_v01 import *
from c4_v02 import tooltip, T, TG

ITEMD = os.path.join(HERE, "export", "items-m1-64px")
IMAP = {"pistol": "pistol", "clip": "clips", "ore_iron": "ore_iron", "ore_copper": "ore_copper", "coal": "coal",
        "bar_iron": "bar_iron", "bar_copper": "bar_copper", "gear": "gears", "turret": "gun_turret"}


def icon3(kind):
    if kind in IMAP:
        return Image.open(os.path.join(ITEMD, f"ICON_item_{IMAP[kind]}_v01.png")).convert("RGBA")
    return bld(kind)


C.icon = icon3                                         # slot() and the tooltip draw with the new icons
import c4_v02; c4_v02.icon = icon3

LBL, COLS = 78, 7
# tabs (working names; the GM names them): label, tab icon, [(subgroup, [(kind, can or None=locked)])]
TABS = [("LOGISTICS", "Belt", [("STORE", [("Chest", 4)]),
                               ("BELTS", [("Belt", 20), ("Splitter", 2)]),
                               ("INSERTERS", [("Inserter", 10)])]),
        ("PRODUCTION", "Drill", [("MINING", [("Drill", 2), ("BigDrill", None)]),
                                 ("HEAT", [("Smelter", 0), ("Forge", None)]),
                                 ("MAKING", [("Assembler", 1)]),
                                 ("RESEARCH", [("Lab", 0)])]),
        ("PARTS", "gear", [("PARTS", [("gear", 18)])]),
        ("FIGHT", "turret", [("AMMO", [("clip", 9)]),
                             ("TURRETS", [("turret", None)]),
                             ("WALLS", [("Wall", 0)])])]


def tabs(img, x, y, w, sel):
    d = ImageDraw.Draw(img, "RGBA")
    tw, th = (w - 3 * 6) // 4, 78
    for i, (name, ik, _) in enumerate(TABS):
        tx = x + i * (tw + 6)
        on = i == sel
        d.rectangle([tx - 1, y - 1, tx + tw, y + th], fill=PAL["ink"])
        d.rectangle([tx, y, tx + tw - 1, y + th - 1], fill=(92, 95, 104, 245) if on else (58, 63, 70, 235))
        d.rectangle([tx, y, tx + tw - 1, y + 1], fill=PAL["edge_l"])
        ic = icon3(ik).resize((44, 44), Image.LANCZOS)
        if not on:
            ic.putalpha(ic.getchannel("A").point(lambda a: int(a * 0.7)))
        img.paste(ic, (tx + (tw - 44) // 2, y + 6), ic)
        text(d, (tx + tw // 2, y + 64), name, font("stencil", 14), col="bone" if on else "bone_d", anchor="mm", shadow=False)
        if on:
            d.rectangle([tx - 2, y - 2, tx + tw + 1, y + th + 1], outline=PAL["brass"], width=3)
    return th


def window(sel, hover_kind):
    img = scene("Art - bar piles colour C third.png", dim=0.45)
    d = ImageDraw.Draw(img, "RGBA")
    corners(img)
    ISZ, IG = 60, 6
    gw = 10 * ISZ + 9 * IG
    mw = LBL + COLS * (T + TG) - TG
    ww = 40 + gw + 30 + mw
    wx = (W - ww) // 2; wy = 214; wh = 60 + 92 + 4 * (T + TG) + 70
    worn_plate(img, (wx, wy, wx + ww, wy + wh), 31, 2)
    text(d, (wx + 20, wy + 16), "PACK", font("stencil", 26), col="bone")
    text(d, (wx + 104, wy + 20), "17 / 40 slots", font("bcs", 20), col="bone_d")
    gx, gy = wx + 20, wy + 60
    for i, it in enumerate(INV[:40]):
        x, y = gx + (i % 10) * (ISZ + IG), gy + (i // 10) * (ISZ + IG)
        slot(img, x, y, size=ISZ, empty=True) if it is None else slot(img, x, y, it[0], it[1], size=ISZ)
    text(d, (gx, gy + 4 * (ISZ + IG) + 6), "One tab: everything you carry. Drag a stack onto the hotbar = a shortcut.", font("bcs", 17), col="bone_d")
    text(d, (gx, gy + 4 * (ISZ + IG) + 28), "Click = take   Right click = half   Shift + click = into the open tray or chest", font("bcs", 17), col="bone_d")
    # ---- MAKE: category tabs, then the selected tab's grid
    mx = gx + gw + 30
    d.line([(mx - 15, gy), (mx - 15, wy + wh - 20)], fill=PAL["bronze"], width=2)
    text(d, (mx, wy + 16), "MAKE", font("stencil", 26))
    # Minecraft's "craftable only" toggle
    bx = mx + mw - 18
    d.rectangle([bx, wy + 20, bx + 18, wy + 38], fill=(42, 39, 35, 220), outline=PAL["brass"], width=2)
    text(d, (bx - 8, wy + 29), "Only what I can make  [C]", font("bcs", 17), col="bone_d", anchor="rm")
    th = tabs(img, mx, gy, mw, sel)
    ry0 = gy + th + 14
    hover = None
    for r, (sub, recs) in enumerate(TABS[sel][2]):
        y = ry0 + r * (T + TG)
        text(d, (mx, y + T // 2), sub, font("stencil", 14), col="bone_d", anchor="lm")
        for c in range(COLS):
            x = mx + LBL + c * (T + TG)
            if c >= len(recs):
                d.rectangle([x, y, x + T - 1, y + T - 1], fill=(40, 43, 48, 120))
                continue
            k, can = recs[c]
            locked = can is None
            slot(img, x, y, k, "" if locked else can, size=T, dim=locked or can == 0)
            if locked:
                text(d, (x + T - 5, y + 3), "?", font("bc", 16), col="hi", anchor="ra", shadow=False)
            if k == hover_kind:
                hover = (x, y)
    yb = ry0 + 4 * (T + TG) + 2
    text(d, (mx, yb), "Hover = recipe   Click = make 1   Shift = make 5", font("bcs", 17), col="bone_d")
    text(d, (mx, yb + 22), "Dim + ? = research first   0 = not enough", font("bcs", 17), col="bone_d")
    if hover:
        hx, hy = hover
        d.rectangle([hx - 2, hy - 2, hx + T + 1, hy + T + 1], outline=PAL["brass"], width=3)
        cx, cy = hx + 14, hy + 12
        d.polygon([(cx, cy), (cx, cy + 24), (cx + 7, cy + 18), (cx + 14, cy + 30), (cx + 19, cy + 27), (cx + 12, cy + 16), (cx + 22, cy + 15)], fill=PAL["bone"], outline=PAL["ink"])
    return img, d, hover, (wx, ww)


def belt_tip(img, x, y):
    d = ImageDraw.Draw(img, "RGBA")
    w, h = 330, 236
    worn_plate(img, (x, y, x + w, y + h), 52, 2)
    text(d, (x + 16, y + 12), "Belt", font("bc", 26), col="brass")
    text(d, (x + w - 16, y + 18), "0.5 s by hand", font("bcs", 18), col="bone_d", anchor="ra")
    text(d, (x + 16, y + 52), "NEEDS", font("stencil", 16), col="bone_d")
    for i, (k, s, c) in enumerate((("gear", "1  Gear", "20 carried"), ("bar_iron", "1  Iron bar", "36 carried"))):
        ic = icon3(k).resize((28, 28), Image.LANCZOS); img.paste(ic, (x + 16, y + 72 + i * 30), ic)
        text(d, (x + 56, y + 86 + i * 30), s, font("bc", 20), anchor="lm")
        text(d, (x + w - 16, y + 86 + i * 30), c, font("bcs", 18), col="bone_d", anchor="rm")
    text(d, (x + 16, y + 134), "MAKES", font("stencil", 16), col="bone_d")
    ic = icon3("Belt").resize((28, 28), Image.LANCZOS); img.paste(ic, (x + 16, y + 154), ic)
    text(d, (x + 56, y + 168), "2  Belts", font("bc", 20), anchor="lm")
    d.line([(x + 14, y + 194), (x + w - 14, y + 194)], fill=PAL["bronze"], width=2)
    text(d, (x + 16, y + 204), "Click  make 1    Shift  make 5    You can make 20", font("bcs", 17), col="bone_d")


def finish(img, d, hover, wwx, tipfn):
    wx, ww = wwx
    tipfn(img, wx + ww + 12, hover[1] - 10)
    qx, qy = W - 24 - 44, H - 8 - 44 - 80
    slot(img, qx, qy, "clip", "2", size=44)
    d.arc([qx - 4, qy - 4, qx + 48, qy + 48], -90, 130, fill=PAL["brass"], width=3)
    hotbar(img, 1004, HOT[:9] + [None], 1)
    verbs(d, W // 2, 967, "TAB", [("Esc", "Close")])
    return img


if __name__ == "__main__":
    img, d, h, w = window(3, "clip")
    tag(finish(img, d, h, w, tooltip), "C4 v03  MAKE: category tabs first, FIGHT tab open (clips hovered)").save(
        os.path.join(OUT, "UI Designer - C4 make tabs fight v03.png"))
    img, d, h, w = window(0, "Belt")
    tag(finish(img, d, h, w, belt_tip), "C4 v03  MAKE: category tabs first, LOGISTICS tab open (belt hovered)").save(
        os.path.join(OUT, "UI Designer - C4 make tabs logistics v03.png"))
    print("ok")
