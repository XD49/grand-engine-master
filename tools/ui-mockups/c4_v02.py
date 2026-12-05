"""C4 mockup v02: the TAB window with the MAKE part as a packed icon grid (director 5 Dec: grid like the in-game
craft window, Factorio-style, grouped by family, because the recipe count will grow). Everything else is v01.
Recipe numbers are Factorio's (director's pick 8): clips = 4 iron bars -> 1 clip. Systems re-prices later.
Run: python c4_v02.py  ->  reports/board/img/UI Designer - C4 inventory make grid v02.png"""
from c4_v01 import *

T, TG = 50, 4                     # make tile, gap
LBL = 58                          # family label column
COLS = 7
# family rows: (label, [(kind, can_make or None=locked)])
FAMS = [("PARTS", [("gear", 18)]),
        ("FIGHT", [("clip", 9), ("turret", None), ("Wall", 0)]),
        ("MOVE", [("Belt", 20), ("Splitter", 2), ("Inserter", 10)]),
        ("STORE", [("Chest", 4)]),
        ("MINE", [("Drill", 2), ("BigDrill", None)]),
        ("HEAT", [("Smelter", 0), ("Forge", None)]),
        ("MAKE", [("Assembler", 1), ("Lab", 0)])]


def tooltip(img, x, y):
    d = ImageDraw.Draw(img, "RGBA")
    w, h = 330, 236
    worn_plate(img, (x, y, x + w, y + h), 51, 2)
    text(d, (x + 16, y + 12), "Clips", font("bc", 26), col="brass")
    text(d, (x + w - 16, y + 18), "1 s by hand", font("bcs", 18), col="bone_d", anchor="ra")
    text(d, (x + 16, y + 52), "NEEDS", font("stencil", 16), col="bone_d")
    ic = icon("bar_iron").resize((32, 32), Image.LANCZOS); img.paste(ic, (x + 16, y + 74), ic)
    text(d, (x + 56, y + 90), "4  Iron bars", font("bc", 21), anchor="lm")
    text(d, (x + w - 16, y + 90), "36 carried", font("bcs", 18), col="bone_d", anchor="rm")
    text(d, (x + 16, y + 118), "MAKES", font("stencil", 16), col="bone_d")
    ic = icon("clip").resize((32, 32), Image.LANCZOS); img.paste(ic, (x + 16, y + 140), ic)
    text(d, (x + 56, y + 156), "1  Clip  (10 rounds)", font("bc", 21), anchor="lm")
    d.line([(x + 14, y + 186), (x + w - 14, y + 186)], fill=PAL["bronze"], width=2)
    text(d, (x + 16, y + 196), "Click  make 1    Shift  make 5    You can make 9", font("bcs", 17), col="bone_d")


def inventory_grid():
    img = scene("Art - bar piles colour C third.png", dim=0.45)
    d = ImageDraw.Draw(img, "RGBA")
    corners(img)
    ISZ, IG = 60, 6
    gw = 10 * ISZ + 9 * IG
    mw = LBL + COLS * (T + TG) - TG
    ww = 40 + gw + 30 + mw
    rows_h = len(FAMS) * (T + TG) - TG
    wx = (W - ww) // 2; wy = 214; wh = 60 + rows_h + 72
    worn_plate(img, (wx, wy, wx + ww, wy + wh), 31, 2)
    text(d, (wx + 20, wy + 16), "PACK", font("stencil", 26), col="bone")
    text(d, (wx + 104, wy + 20), "17 / 40 slots", font("bcs", 20), col="bone_d")
    gx, gy = wx + 20, wy + 60
    for i, it in enumerate(INV[:40]):
        x, y = gx + (i % 10) * (ISZ + IG), gy + (i // 10) * (ISZ + IG)
        if it is None:
            slot(img, x, y, size=ISZ, empty=True)
        else:
            slot(img, x, y, it[0], it[1], size=ISZ)
    text(d, (gx, gy + 4 * (ISZ + IG) + 6), "Drag a stack onto the hotbar = a shortcut (the stack stays here).", font("bcs", 17), col="bone_d")
    text(d, (gx, gy + 4 * (ISZ + IG) + 28), "Click = take   Right click = half   Shift + click = into the open tray or chest", font("bcs", 17), col="bone_d")
    # ---- MAKE: packed icon grid, one row per family (rows fill to 7 wide, then wrap; new families add rows)
    mx = gx + gw + 30
    d.line([(mx - 15, gy), (mx - 15, gy + rows_h)], fill=PAL["bronze"], width=2)
    text(d, (mx, wy + 16), "MAKE", font("stencil", 26))
    text(d, (mx + 86, wy + 20), "by hand, into the craft queue", font("bcs", 18), col="bone_d")
    hover = None
    for r, (fam, recs) in enumerate(FAMS):
        y = gy + r * (T + TG)
        text(d, (mx, y + T // 2), fam, font("stencil", 14), col="bone_d", anchor="lm")
        for c in range(COLS):
            x = mx + LBL + c * (T + TG)
            if c >= len(recs):
                d.rectangle([x, y, x + T - 1, y + T - 1], fill=(40, 43, 48, 120))     # room to grow
                continue
            k, can = recs[c]
            locked = can is None
            slot(img, x, y, k, "" if locked else can, size=T, dim=locked or can == 0)
            if locked:
                text(d, (x + T - 5, y + 3), "?", font("bc", 16), col="hi", anchor="ra", shadow=False)
            if k == "clip":
                hover = (x, y)
    hx, hy = hover
    d.rectangle([hx - 2, hy - 2, hx + T + 1, hy + T + 1], outline=PAL["brass"], width=3)
    cx, cy = hx + 30, hy + 30                                                      # mouse on the Clips tile
    d.polygon([(cx, cy), (cx, cy + 24), (cx + 7, cy + 18), (cx + 14, cy + 30), (cx + 19, cy + 27), (cx + 12, cy + 16), (cx + 22, cy + 15)], fill=PAL["bone"], outline=PAL["ink"])
    tooltip(img, wx + ww + 12, hy - 10)
    text(d, (mx, gy + rows_h + 12), "Hover = recipe   Click = make 1   Shift = make 5", font("bcs", 17), col="bone_d")
    text(d, (mx, gy + rows_h + 34), "Dim + ? = research first   0 = not enough", font("bcs", 17), col="bone_d")
    # craft queue (bottom right, HUD v1): clips being made
    qx, qy = W - 24 - 44, H - 8 - 44 - 80
    slot(img, qx, qy, "clip", "2", size=44)
    d.arc([qx - 4, qy - 4, qx + 48, qy + 48], -90, 130, fill=PAL["brass"], width=3)
    hotbar(img, 1004, HOT[:9] + [None], 1)
    verbs(d, W // 2, 967, "TAB", [("Esc", "Close")])
    return img


if __name__ == "__main__":
    tag(inventory_grid(), "C4 v02  TAB: pack (40) + MAKE icon grid by family (director 5 Dec)").save(
        os.path.join(OUT, "UI Designer - C4 inventory make grid v02.png"))
    print("ok")
