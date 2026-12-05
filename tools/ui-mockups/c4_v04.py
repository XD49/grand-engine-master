"""C4 mockup v04 (director's pick, Factorio's way): MAKE = big category tabs on top; under a tab a PACKED grid
10 icons wide with no row labels. Each subgroup starts a new line and wraps when long; the tab scrolls if it
overflows. More items later = more tabs. "Only what I can make [C]" kept; room left for a search box.
Clips: 1 iron bar -> 1 clip. Picture 1 = a full late-game tab (future items are placeholders), 2 = early game.
Run: python c4_v04.py  ->  reports/board/img/UI Designer - C4 make <full|early> v04.png"""
from c4_v03 import *

COLS, VIS = 10, 6                      # 10 wide, 6 lines visible before the tab scrolls


def tier(d, x, y, n):
    if n > 1:
        text(d, (x + 4, y + 2), "I" * n if n < 4 else "IV", font("bc", 15), col="brass", shadow=False)


def placeholder(img, x, y, n):
    d = ImageDraw.Draw(img, "RGBA")
    slot(img, x, y, size=T)
    c = x + T // 2; m = y + T // 2
    d.polygon([(c, m - 13), (c + 13, m), (c, m + 13), (c - 13, m)], outline=PAL["hi"], width=2)
    text(d, (x + T - 5, y + T - 3), str(n), font("bc", 18), anchor="rs")


def tabs6(img, x, y, w, sel, names):
    d = ImageDraw.Draw(img, "RGBA")
    n = len(names); tw = (w - (n - 1) * 6) // n; th = 78
    for i, (name, ik) in enumerate(names):
        tx = x + i * (tw + 6); on = i == sel; later = ik is None
        d.rectangle([tx - 1, y - 1, tx + tw, y + th], fill=PAL["ink"])
        d.rectangle([tx, y, tx + tw - 1, y + th - 1], fill=(92, 95, 104, 245) if on else (58, 63, 70, 235))
        d.rectangle([tx, y, tx + tw - 1, y + 1], fill=PAL["edge_l"])
        if later:
            c, m = tx + tw // 2, y + 28
            d.polygon([(c, m - 16), (c + 16, m), (c, m + 16), (c - 16, m)], outline=PAL["hi"], width=2)
        else:
            ic = icon3(ik).resize((44, 44), Image.LANCZOS)
            if not on:
                ic.putalpha(ic.getchannel("A").point(lambda a: int(a * 0.7)))
            img.paste(ic, (tx + (tw - 44) // 2, y + 6), ic)
        f = font("stencil", 14 if n <= 4 else 12)
        text(d, (tx + tw // 2, y + 64), name, f, col="bone" if on else ("hi" if later else "bone_d"), anchor="mm", shadow=False)
        if on:
            d.rectangle([tx - 2, y - 2, tx + tw + 1, y + th + 1], outline=PAL["brass"], width=3)
    return th


def clip_tip(img, x, y):
    d = ImageDraw.Draw(img, "RGBA")
    w, h = 330, 236
    worn_plate(img, (x, y, x + w, y + h), 51, 2)
    text(d, (x + 16, y + 12), "Clips", font("bc", 26), col="brass")
    text(d, (x + w - 16, y + 18), "1 s by hand", font("bcs", 18), col="bone_d", anchor="ra")
    text(d, (x + 16, y + 52), "NEEDS", font("stencil", 16), col="bone_d")
    ic = icon3("bar_iron").resize((32, 32), Image.LANCZOS); img.paste(ic, (x + 16, y + 74), ic)
    text(d, (x + 56, y + 90), "1  Iron bar", font("bc", 21), anchor="lm")
    text(d, (x + w - 16, y + 90), "36 carried", font("bcs", 18), col="bone_d", anchor="rm")
    text(d, (x + 16, y + 118), "MAKES", font("stencil", 16), col="bone_d")
    ic = icon3("clip").resize((32, 32), Image.LANCZOS); img.paste(ic, (x + 16, y + 140), ic)
    text(d, (x + 56, y + 156), "1  Clip  (10 rounds)", font("bc", 21), anchor="lm")
    d.line([(x + 14, y + 186), (x + w - 14, y + 186)], fill=PAL["bronze"], width=2)
    text(d, (x + 16, y + 196), "Click  make 1    Shift  make 5    You can make 36", font("bcs", 17), col="bone_d")


def window4(tabnames, sel, groups, hover_kind, tipfn, label):
    """groups: list of subgroups; each a list of (kind, count or None=locked, tier) or ("?", n) placeholder."""
    img = scene("Art - bar piles colour C third.png", dim=0.45)
    d = ImageDraw.Draw(img, "RGBA")
    corners(img)
    ISZ, IG = 60, 6
    gw = 10 * ISZ + 9 * IG
    mw = COLS * (T + TG) - TG
    ww = 40 + gw + 30 + mw
    wx = (W - ww) // 2; wy = 190; wh = 60 + 92 + VIS * (T + TG) + 62
    worn_plate(img, (wx, wy, wx + ww, wy + wh), 31, 2)
    text(d, (wx + 20, wy + 16), "PACK", font("stencil", 26), col="bone")
    text(d, (wx + 104, wy + 20), "17 / 40 slots", font("bcs", 20), col="bone_d")
    gx, gy = wx + 20, wy + 60
    for i, it in enumerate(INV[:40]):
        x, y = gx + (i % 10) * (ISZ + IG), gy + (i // 10) * (ISZ + IG)
        slot(img, x, y, size=ISZ, empty=True) if it is None else slot(img, x, y, it[0], it[1], size=ISZ)
    text(d, (gx, gy + 4 * (ISZ + IG) + 6), "One tab: everything you carry. Drag a stack onto the hotbar = a shortcut.", font("bcs", 17), col="bone_d")
    text(d, (gx, gy + 4 * (ISZ + IG) + 28), "Click = take   Right click = half   Shift + click = into the open tray or chest", font("bcs", 17), col="bone_d")
    mx = gx + gw + 30
    d.line([(mx - 15, gy), (mx - 15, wy + wh - 20)], fill=PAL["bronze"], width=2)
    text(d, (mx, wy + 16), "MAKE", font("stencil", 26))
    # room for a search box later (dashed, empty) + the toggle
    sx0, sx1 = mx + 96, mx + 250
    for xx in range(sx0, sx1, 10):
        d.line([(xx, wy + 18), (xx + 5, wy + 18)], fill=PAL["hi"]); d.line([(xx, wy + 40), (xx + 5, wy + 40)], fill=PAL["hi"])
    text(d, ((sx0 + sx1) // 2, wy + 29), "search (later)", font("bcs", 15), col="hi", anchor="mm", shadow=False)
    bx = mx + mw - 18
    d.rectangle([bx, wy + 20, bx + 18, wy + 38], fill=(42, 39, 35, 220), outline=PAL["brass"], width=2)
    text(d, (bx - 8, wy + 29), "Only what I can make  [C]", font("bcs", 17), col="bone_d", anchor="rm")
    th = tabs6(img, mx, gy, mw, sel, tabnames)
    ry0 = gy + th + 14
    # packed grid: a subgroup starts a new line, wraps at 10
    line, hover, cells = 0, None, []
    for g in groups:
        for i, it in enumerate(g):
            cells.append((line + i // COLS, i % COLS, it))
        line += (len(g) + COLS - 1) // COLS
    total = line
    for ln, c, it in cells:
        if ln >= VIS:
            continue
        x, y = mx + c * (T + TG), ry0 + ln * (T + TG)
        if it[0] == "?":
            placeholder(img, x, y, it[1]); continue
        k, can, tr = it
        locked = can is None
        slot(img, x, y, k, "" if locked else can, size=T, dim=locked or can == 0)
        tier(d, x, y, tr)
        if locked:
            text(d, (x + T - 5, y + 3), "?", font("bc", 16), col="hi", anchor="ra", shadow=False)
        if k == hover_kind and tr == 1 and hover is None:
            hover = (x, y)
    for ln in range(min(total, VIS), VIS):                 # empty lines below: plain plate, no ghost cells
        pass
    if total > VIS:                                        # scroll bar: the tab overflows
        bh = VIS * (T + TG) - TG; sx = mx + mw + 6
        d.rectangle([sx, ry0, sx + 5, ry0 + bh], fill=(40, 43, 48, 200))
        d.rectangle([sx, ry0, sx + 5, ry0 + int(bh * VIS / total)], fill=PAL["hi"])
    yb = ry0 + VIS * (T + TG) + 2
    text(d, (mx, yb), "Hover = recipe   Click = make 1   Shift = make 5   Wheel = scroll", font("bcs", 17), col="bone_d")
    text(d, (mx, yb + 22), "Dim + ? = research first   0 = not enough", font("bcs", 17), col="bone_d")
    if hover:
        hx, hy = hover
        d.rectangle([hx - 2, hy - 2, hx + T + 1, hy + T + 1], outline=PAL["brass"], width=3)
        cx, cy = hx + 14, hy + 12
        d.polygon([(cx, cy), (cx, cy + 24), (cx + 7, cy + 18), (cx + 14, cy + 30), (cx + 19, cy + 27), (cx + 12, cy + 16), (cx + 22, cy + 15)], fill=PAL["bone"], outline=PAL["ink"])
        if tipfn:
            tipfn(img, min(wx + ww + 12, W - 340), hy - 10)
    qx, qy = W - 24 - 44, H - 8 - 44 - 80
    slot(img, qx, qy, "clip", "2", size=44)
    d.arc([qx - 4, qy - 4, qx + 48, qy + 48], -90, 130, fill=PAL["brass"], width=3)
    hotbar(img, 1004, HOT[:9] + [None], 1)
    verbs(d, W // 2, 967, "TAB", [("Esc", "Close")])
    return tag(img, label)


TABS_NOW = [("LOGISTICS", "Belt"), ("PRODUCTION", "Drill"), ("PARTS", "gear"), ("FIGHT", "turret")]
TABS_LATE = TABS_NOW + [("LATER", None), ("LATER", None)]

EARLY_FIGHT = [[("clip", 36, 1)], [("turret", None, 1)], [("Wall", 0, 1)]]

R = random.Random(4)
LATE_LOGI = [
    [("Chest", 14, 1), ("Chest", 6, 2), ("Chest", 0, 3), ("?", 3), ("?", 0)],                                  # storage
    [("Belt", 240, 1), ("Belt", 120, 2), ("Belt", 40, 3), ("?", 22), ("?", 10), ("?", 4),                       # belts: 12, wraps
     ("Splitter", 12, 1), ("Splitter", 6, 2), ("Splitter", None, 3), ("?", 8), ("?", 2), ("?", 0)],
    [("Inserter", 60, 1), ("Inserter", 24, 2), ("Inserter", 8, 3), ("?", 12), ("?", 5), ("?", 0), ("?", 0)],     # inserters
    [("?", 30), ("?", 12), ("?", 6), ("?", 2)],                                                                 # future: pipes
    [("?", 4), ("?", 2), ("?", 1), ("?", 0), ("?", 0), ("?", 0), ("?", 0), ("?", 0), ("?", 0)],                  # future: rails
    [("?", 1), ("?", 0), ("?", 0)],                                                                             # future: lifts (scrolls)
]


if __name__ == "__main__":
    window4(TABS_LATE, 0, LATE_LOGI, "Belt", None,
            "C4 v04  late game, LOGISTICS full (diamonds, tiers = future)").save(
        os.path.join(OUT, "UI Designer - C4 make full v04.png"))
    window4(TABS_NOW, 3, EARLY_FIGHT, "clip", clip_tip,
            "C4 v04  early game, FIGHT tab nearly empty (clips hovered)").save(
        os.path.join(OUT, "UI Designer - C4 make early v04.png"))
    print("ok")
