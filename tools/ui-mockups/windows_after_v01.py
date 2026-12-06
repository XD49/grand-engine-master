"""Windows after v01 (6 Dec, Lead queue): TAB (inventory + crafting), tech tree (T), engine window, before/after on the real
6 Dec captures, current FLAT look. Only what is needed at that moment, 3-4 things, no sentences.
Behind every window the Normal HUD after v01 rules apply (trays plate + hint hidden while a window is open, ring one word,
short quiet objective, hotbar kept as the drag target).
Old text is painted out with a smooth fill (mockup step; soft smears there are the fill, not the game).
Run: python windows_after_v01.py -> reports/explore/ui/UI - Windows after v01 - *.png"""
import math, os
import numpy as np
from PIL import Image, ImageDraw
import rev_real_v01 as RR
import audit_after_v01 as A
from audit_after_v01 import F, PANEL, TXT, DIM, AMBER, COLDC, W, H, CAP, OBJ, TRAYS, RING, HINT
from look_v04 import DST

CARRY = (18, 904, 292, 956)
CREAM = (250, 226, 170)
EMBERC = (240, 150, 50)


def vfill(img, boxes):
    """window text out: each column is blended top-to-bottom between the clean rows just above and below the box
    (keeps the window's own see-through tone; a smooth fill would pull in the bright world outside the window)."""
    a = np.asarray(img, np.float32).copy()
    for x0, y0, x1, y1 in boxes:
        top, bot = a[y0 - 1, x0:x1], a[y1, x0:x1]
        t = np.linspace(0, 1, y1 - y0)[:, None, None]
        a[y0:y1, x0:x1] = top[None] * (1 - t) + bot[None] * t
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))


def sky_out(img, boxes):
    """RR.paint_out, then the grain taken out where the fill is sky; the sky colour is read from the open sky only
    (top band), not from the dark window."""
    res = RR.paint_out(img, boxes)
    a, r = np.asarray(img, np.float32), np.asarray(res, np.float32)
    band = a[:120, 900:1500].reshape(-1, 3)
    sky = np.median(band[band.max(1) < 40], 0)
    m = np.zeros(a.shape[:2] + (1,), bool)
    for x0, y0, x1, y1 in boxes:
        m[y0:y1, x0:x1] = True
    out = np.where(m & (r.max(2, keepdims=True) < 34), sky, r)
    return Image.fromarray(np.clip(out, 0, 255).astype(np.uint8))


def behind(img, trays=TRAYS):
    """the HUD behind an open window: trays plate, hint and CARRY 0 gone; quiet objective; ring one word."""
    out = sky_out(img, [OBJ, trays, RING, HINT, CARRY])
    A.objective(out, frac=0.0, quiet=True)
    A.ring(out, word="COLD")
    return out


# ---------- small flat icons (no words) ----------
def ic_plug(d, x, y, s=1.0):
    d.rounded_rectangle([x - 6 * s, y - 4 * s, x + 6 * s, y + 7 * s], 2, fill=(200, 200, 206))
    d.rectangle([x - 4 * s, y - 9 * s, x - 2 * s, y - 4 * s], fill=(200, 200, 206))
    d.rectangle([x + 2 * s, y - 9 * s, x + 4 * s, y - 4 * s], fill=(200, 200, 206))


def ic_cam(d, x, y, s=1.0):
    d.ellipse([x - 7 * s, y - 5 * s, x + 5 * s, y + 7 * s], fill=(176, 180, 190))
    d.ellipse([x - 1 * s, y - 8 * s, x + 8 * s, y + 1 * s], fill=(176, 180, 190))
    d.ellipse([x - 3 * s, y - 1 * s, x + 1 * s, y + 3 * s], fill=(40, 42, 48))


def ic_ember(d, x, y, s=1.0):
    d.polygon([(x, y - 9 * s), (x + 6 * s, y + 1 * s), (x, y + 8 * s), (x - 6 * s, y + 1 * s)], fill=EMBERC)
    d.polygon([(x, y - 3 * s), (x + 3 * s, y + 2 * s), (x, y + 5 * s), (x - 3 * s, y + 2 * s)], fill=(255, 214, 120))


def ic_coal(d, x, y, s=1.0):
    A.icon(d, x, y, "coal")


def ic_ore(d, x, y, s=1.0):
    A.icon(d, x, y, "ore")


def ic_bar(d, x, y, s=1.0):
    d.polygon([(x - 13, y + 7), (x - 8, y - 6), (x + 8, y - 6), (x + 13, y + 7)], fill=(196, 170, 120), outline=(240, 214, 160))


def ic_lock(d, x, y, col=(200, 200, 206)):
    d.arc([x - 7, y - 15, x + 7, y - 1], 180, 360, fill=col, width=3)
    d.line([(x - 7, y - 8), (x - 7, y - 3)], fill=col, width=3)
    d.line([(x + 7, y - 8), (x + 7, y - 3)], fill=col, width=3)
    d.rounded_rectangle([x - 10, y - 4, x + 10, y + 11], 2, fill=col)
    d.ellipse([x - 2, y + 1, x + 2, y + 5], fill=(40, 42, 48))


def ic_lab(d, x, y, col=AMBER):
    d.polygon([(x - 5, y - 11), (x + 5, y - 11), (x + 5, y - 3), (x + 12, y + 10), (x - 12, y + 10), (x - 5, y - 3)], outline=col, width=3)
    d.line([(x - 7, y + 4), (x + 7, y + 4)], fill=col, width=3)


def ic_tree(d, x, y, col=DIM):
    for px, py in ((x - 9, y + 7), (x + 9, y + 7), (x, y - 7)):
        d.rectangle([px - 4, py - 4, px + 4, py + 4], fill=col)
    d.line([(x, y - 3), (x, y + 1), (x - 9, y + 1), (x - 9, y + 3)], fill=col, width=2)
    d.line([(x, y + 1), (x + 9, y + 1), (x + 9, y + 3)], fill=col, width=2)


def ic_clock(d, x, y, col=TXT):
    d.ellipse([x - 9, y - 9, x + 9, y + 9], outline=col, width=2)
    d.line([(x, y), (x, y - 6)], fill=col, width=2)
    d.line([(x, y), (x + 5, y)], fill=col, width=2)


def close_x(d, x, y):
    d.rounded_rectangle([x - 14, y - 14, x + 14, y + 14], 4, fill=(50, 54, 62), outline=(90, 94, 102))
    d.line([(x - 6, y - 6), (x + 6, y + 6)], fill=TXT, width=3)
    d.line([(x - 6, y + 6), (x + 6, y - 6)], fill=TXT, width=3)


ICON = {"plug": ic_plug, "cam": ic_cam, "ember": ic_ember}


# ---------- 1. TAB: inventory + crafting ----------
def s_tab():
    b = Image.open(CAP("2_tab")).convert("RGB")
    # window text that goes: "0 carried  embers 0", inventory footer, the need/locked labels, crafting footer
    a = vfill(b, [(582, 224, 840, 258), (412, 578, 1012, 626), (1040, 356, 1336, 375), (1040, 436, 1216, 455),
                   (1036, 552, 1512, 630)])
    a = behind(a)
    d = ImageDraw.Draw(a, "RGBA")
    # locked recipes: a darker tile + a padlock, no word; "need" tiles stay as the dim tile they already are
    for tx, ty in ((1278, 299), (1043, 379), (1160, 379)):
        d.rectangle([tx, ty, tx + 53, ty + 53], fill=(26, 28, 32, 200))
        ic_lock(d, tx + 27, ty + 24)
    # one hover example: the Gear tile shows what it needs (icons + numbers), only while the cursor is on it
    hx, hy = 1236, 262
    d.rounded_rectangle([hx, hy - 34, hx + 150, hy], 5, fill=(20, 22, 26, 240), outline=(90, 94, 102))
    ic_bar(d, hx + 20, hy - 17)
    d.text((hx + 40, hy - 17), "0/2", font=F(20), fill=DIM, anchor="lm")
    d.text((hx + 92, hy - 17), "(hover)", font=F(14, False), fill=(120, 124, 132), anchor="lm")
    return b, a, "1. TAB: inventory + crafting", [
        "KEEP: the inventory grid with its title; the crafting tabs + recipe tiles; the hotbar (drag target)",
        "Tiles: 'need' = the dim tile, 'locked' = dark tile + padlock (no words); what a tile needs shows on hover (one shown on Gear)",
        "CUT: '0 carried', 'embers 0' (comes back once you have any), the 2 footers (about 67 words); trays plate + hint hidden behind"]


# ---------- 2. tech tree ----------
NODES = [  # (x of the name, y of the name line, [(kind, n)...], shown in yellow on the capture)
    (335, 202, [("plug", 10)], 1), (335, 289, [("plug", 10)], 1), (335, 376, [("plug", 10)], 1), (335, 463, [("plug", 25)], 1),
    (568, 202, [("plug", 10)], 1), (568, 289, [("plug", 75), ("ember", 1)], 0), (568, 376, [("plug", 50), ("ember", 1)], 0),
    (568, 463, [("plug", 75), ("cam", 50), ("ember", 1)], 0), (568, 551, [("plug", 20)], 1),
    (801, 202, [("plug", 30), ("ember", 4)], 0), (801, 289, [("plug", 100), ("cam", 100), ("ember", 4)], 0),
    (801, 376, [("plug", 50), ("cam", 50), ("ember", 4)], 0), (801, 463, [("plug", 50), ("cam", 25), ("ember", 4)], 0),
    (801, 551, [("plug", 75), ("cam", 50), ("ember", 4)], 0),
    (1034, 289, [("plug", 100), ("cam", 100), ("ember", 6)], 0), (1034, 376, [("plug", 75), ("cam", 50), ("ember", 6)], 0),
    (1034, 463, [("plug", 150), ("cam", 150), ("ember", 6)], 0), (1034, 551, [("plug", 100), ("cam", 100), ("ember", 6)], 0),
    (1267, 202, [("plug", 150), ("cam", 150), ("ember", 8)], 0), (1267, 376, [("plug", 100), ("cam", 100), ("ember", 8)], 0),
    (1500, 551, [("plug", 150), ("cam", 150), ("ember", 15)], 0),
]


def s_tech():
    b = Image.open(CAP("3_tech")).convert("RGB")
    a = vfill(b, [(482, 142, 1362, 174), (316, 720, 1732, 748)])
    strip = b.crop((1380, 112, 1500, 178))             # a clean piece of the window's top edge, laid over the trays ghost
    for x in (1500, 1620):
        a.paste(strip.crop((0, 0, min(120, 1736 - x), 66)), (x, 112))
    a = behind(a, trays=(1528, 30, 1838, 112))
    sky = np.asarray(b, np.float32)[:110, 900:1500].reshape(-1, 3)
    sky = tuple(int(v) for v in np.median(sky[sky.max(1) < 40], 0))
    ImageDraw.Draw(a).rectangle([1736, 100, 1848, 178], fill=sky)
    ImageDraw.Draw(a).rectangle([1520, 24, 1848, 111], fill=sky)  # the trays plate sat on plain sky here
    A.ring(a, word="COLD")
    src = b.load()
    d = ImageDraw.Draw(a, "RGBA")
    for nx, ny, cost, hot in NODES:
        bg = src[nx + 188, ny - 8]                     # the node's own flat colour
        d.rectangle([nx - 4, ny + 11, nx + 194, ny + 50], fill=bg)
        x = nx + 6
        for kind, n in cost:                           # cost = icons + numbers; the time moves to hover
            ICON[kind](d, x, ny + 27)
            s = str(n)
            d.text((x + 12, ny + 27), s, font=F(17), fill=CREAM if hot else DIM, anchor="lm")
            x += 12 + d.textlength(s, font=F(17)) + 16
    # header: title stays; the count goes quiet on the right next to a close X
    d.text((1690, 158), "0/21", font=F(20), fill=DIM, anchor="rm")
    close_x(d, 1714, 158)
    # footer: one warning line, only while there is no powered lab
    ic_lab(d, 340, 735)
    d.text((362, 735), "BUILD A LAB", font=F(22), fill=AMBER, anchor="lm")
    # hover example on Better belts: the research time
    hx, hy = 470, 236
    d.rounded_rectangle([hx, hy, hx + 96, hy + 34], 5, fill=(20, 22, 26, 240), outline=(90, 94, 102))
    ic_clock(d, hx + 18, hy + 17)
    d.text((hx + 34, hy + 17), "50 s", font=F(18), fill=TXT, anchor="lm")
    d.text((hx + 102, hy + 17), "(hover)", font=F(14, False), fill=(150, 154, 160), anchor="lm")
    return b, a, "2. Tech tree (T)", [
        "KEEP: 'TECH TREE', the 21 node names, costs as icons + numbers (plug / cam / ember)",
        "QUIET: 0/21 on the right; the research time shows on hover (one shown on Better belts); 'BUILD A LAB' only while there is no lab",
        "CUT: 'paid from labs, then what you carry', 'speed x0.0', 'embers 0', the footer sentence; trays plate + hint hidden behind"]


# ---------- 3. engine window ----------
def bar_row(d, x, y, ic, frac, label, w=330):
    ic(d, x, y)
    d.rounded_rectangle([x + 26, y - 7, x + 26 + w, y + 7], 4, fill=(64, 68, 78))
    if frac > 0:
        d.rounded_rectangle([x + 26, y - 7, x + 26 + w * frac, y + 7], 4, fill=AMBER)
    d.text((x + 40 + w, y), label, font=F(22), fill=TXT, anchor="lm")


def s_engine():
    b = Image.open(CAP("4_engine_window")).convert("RGB")
    a = vfill(b, [(1410, 350, 2020, 708)])
    a = behind(a)
    d = ImageDraw.Draw(a, "RGBA")
    x0 = 1432
    bar_row(d, x0, 392, ic_coal, 0.0, "0/12")              # 1. fuel
    bar_row(d, x0, 436, ic_ore, 0.0, "0/50")               # 2. ore
    ic_bar(d, x0, 490)                                      # 3. bars on the shelf
    d.text((x0 + 26, 490), "0", font=F(30), fill=TXT, anchor="lm")
    d.line([(x0 - 10, 524), (2004, 524)], fill=(70, 74, 82), width=1)
    # 4. what you carry: tiles (nothing fits, so they are empty and dim; click a tile to load it)
    for i in range(6):
        tx = x0 - 6 + i * 62
        d.rounded_rectangle([tx, 544, tx + 52, 596], 4, fill=(40, 43, 50, 220), outline=(70, 74, 82))
    # quiet row: engine tree key + points, inserter coal limit stepper
    d.rounded_rectangle([x0 - 6, 632, x0 + 24, 662], 5, fill=(200, 200, 206))
    d.text((x0 + 9, 647), "G", font=F(18), fill=(30, 30, 34), anchor="mm")
    ic_tree(d, x0 + 48, 647)
    d.text((x0 + 66, 647), "0", font=F(20), fill=DIM, anchor="lm")
    sx = 1760
    A.icon(d, sx, 647, "coal")
    d.text((sx + 20, 647), "12", font=F(20), fill=DIM, anchor="lm")
    for k, s in enumerate(("-", "+")):
        bx = sx + 60 + k * 40
        d.rounded_rectangle([bx, 633, bx + 30, 661], 4, fill=(50, 54, 62), outline=(90, 94, 102))
        d.text((bx + 15, 646), s, font=F(22), fill=DIM, anchor="mm")
    return b, a, "3. Engine window", [
        "KEEP: title + X; coal and ore as two bars; bars on the shelf (one count); what you carry as tiles (click to load)",
        "QUIET: G engine tree + points; the inserter coal limit as a small - / + stepper",
        "CUT: 'Cold. Load coal + ore...' sentence, yield x0.3, the duplicate 'No bars waiting', 'Nothing you carry fits here', the footer",
        "GONE by lock no-tray-filter (12-05): the Fe / Cu / Au ore filter"]


if __name__ == "__main__":
    out = lambda s: os.path.join(DST, f"UI - Windows after v01 - {s}.png")
    pairs = []
    for key, fn in (("1 TAB", s_tab), ("2 tech", s_tech), ("3 engine window", s_engine)):
        b, a, title, notes = fn()
        A.tag(a.copy(), "AFTER " + title + " (6 Dec capture, flat)").save(out(f"{key} after"))
        pg = A.pair(b, a, title, notes)
        pg.save(out(f"{key} pair"))
        pairs.append(pg)
    sh = Image.new("RGB", (pairs[0].width, sum(p.height for p in pairs) + 100), (22, 24, 27))
    d = ImageDraw.Draw(sh)
    d.text((40, 30), "Windows after v01: before / after on the real 6 Dec captures. Flat look; only what is needed in that moment, no sentences.",
           font=F(30), fill=TXT)
    y = 100
    for p in pairs:
        sh.paste(p, (0, y)); y += p.height
    sh.save(out("sheet"))
    print("ok")
