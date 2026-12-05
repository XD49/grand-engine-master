"""C4 mockup v05 (director 5 Dec 15:14): in iso, row 2 is a SECOND SHORTCUT ROW the player fills (not an auto list of
buildings). TAB open: drag any pack item onto a row-2 slot (shortcut; item stays in the pack; count = pack total).
TAB closed: click a row-2 slot = that item in your hand; row 1 is untouched. MAKE = v04 tabs.
Run: python c4_v05.py  ->  reports/board/img/UI Designer - C4 iso row2 <drag|in hand> v05.png"""
import c4_v04 as V4
from c4_v04 import *

ROW1_Y, ROW2_Y = 928, 1004
ROW1 = [("pistol", ""), ("clip", 9), ("Belt", 48), ("Inserter", 12), ("Drill", 4), ("Smelter", 2), ("Chest", 3), ("ore_iron", 50), ("Wall", 0), None]
# pre-filled with the starter buildings (my pick), the player adds the rest
ROW2 = [("Belt", 48), ("Inserter", 12), ("Drill", 4), ("Smelter", 2), ("Chest", 3), None, None, None, None, None]


def rows(img, sel1=None, sel2=None, row2=ROW2):
    d = ImageDraw.Draw(img, "RGBA")
    x0 = (W - (10 * SLOT + 9 * GAP)) // 2
    for i, it in enumerate(ROW1):
        k, c = it if it else (None, "")
        slot(img, x0 + i * (SLOT + GAP), ROW1_Y, k, c, str((i + 1) % 10), sel=(i == sel1), dim=(c == 0), empty=(it is None))
    worn_plate(img, (x0 - 12, ROW2_Y - 8, x0 + 10 * SLOT + 9 * GAP + 12, H - 2), 41, 2, rivets=True)
    for i, it in enumerate(row2):
        k, c = it if it else (None, "")
        slot(img, x0 + i * (SLOT + GAP), ROW2_Y, k, c, str((i + 1) % 10), sel=(i == sel2), dim=(c == 0), empty=(it is None))
    text(d, (x0 - 26, ROW2_Y + 22), "ROW 2", font("stencil", 16), col="bone_d", anchor="rm")
    text(d, (x0 - 26, ROW2_Y + 44), "Shift + 1-0", font("bcs", 15), col="bone_d", anchor="rm")
    return x0


def iso_scene(*a, **k):
    return scene("Art - bar piles colour C iso.png", dim=k.get("dim", 1.0))


def drag_picture():
    # reuse the v04 window, but on the iso scene with the two-row bottom
    V4.scene = lambda name, dim=1.0: scene("Art - bar piles colour C iso.png", dim=dim)
    V4.hotbar = lambda img, y, items, sel: rows(img, sel1=None)
    V4.verbs = lambda d, cx, y, name, pairs: verbs(d, cx, 886, name, pairs)
    groups = [[("Chest", 4, 1)], [("Belt", 20, 1), ("Splitter", 2, 1)], [("Inserter", 10, 1)]]
    img = V4.window4(TABS_NOW, 0, groups, None, None, "C4 v05  iso, TAB open: drag Splitter onto row 2 (slot 6)")
    d = ImageDraw.Draw(img, "RGBA")
    x0 = (W - (10 * SLOT + 9 * GAP)) // 2
    tx, ty = x0 + 5 * (SLOT + GAP), ROW2_Y
    d.rectangle([tx - 3, ty - 3, tx + SLOT + 2, ty + SLOT + 2], outline=PAL["brass"], width=3)       # drop target
    g = icon3("Splitter").resize((50, 50), Image.LANCZOS)
    img.paste(g, (tx + 9, ty + 6), g)
    cx, cy = tx + 40, ty + 34
    d.polygon([(cx, cy), (cx, cy + 24), (cx + 7, cy + 18), (cx + 14, cy + 30), (cx + 19, cy + 27), (cx + 12, cy + 16), (cx + 22, cy + 15)], fill=PAL["bone"], outline=PAL["ink"])
    px = x0 + 10 * SLOT + 9 * GAP + 24
    worn_plate(img, (px, ty + 4, px + 330, ty + 64), 9, 2, rivets=False)
    text(d, (px + 12, ty + 22), "Dragging Splitter x2 to row 2", font("bc", 19), anchor="lm")
    text(d, (px + 12, ty + 46), "a shortcut: it stays in the pack", font("bcs", 17), col="bone_d", anchor="lm")
    return img


def hand_picture():
    img = scene("Art - bar piles colour C iso.png")
    d = ImageDraw.Draw(img, "RGBA")
    corners(img)
    # smelter ghost under the cursor (bone outline, 2x2 tiles)
    gx, gy = 1120, 600
    top = [(gx, gy), (gx + 110, gy - 54), (gx + 220, gy), (gx + 110, gy + 54)]
    up = 70
    d.polygon(top, fill=(230, 221, 200, 50), outline=PAL["bone"])
    roof = [(x, y - up) for x, y in top]
    d.polygon(roof, fill=(230, 221, 200, 40), outline=PAL["bone"])
    for (x, y) in (top[0], top[2], top[3]):
        d.line([(x, y), (x, y - up)], fill=PAL["bone"], width=2)
    cx, cy = gx + 150, gy + 20
    d.polygon([(cx, cy), (cx, cy + 24), (cx + 7, cy + 18), (cx + 14, cy + 30), (cx + 19, cy + 27), (cx + 12, cy + 16), (cx + 22, cy + 15)], fill=PAL["bone"], outline=PAL["ink"])
    worn_plate(img, (cx + 30, cy + 22, cx + 250, cy + 56), 8, 2, rivets=False)
    text(d, (cx + 42, cy + 39), "Smelter x2", font("bc", 20), anchor="lm"); keycap(d, cx + 150, cy + 26, "R"); text(d, (cx + 184, cy + 39), "rotate", font("bcs", 18), anchor="lm")
    verbs(d, W // 2, 886, "Smelter", [("LMB", "Place"), ("RMB hold", "Remove"), ("R", "Rotate"), ("Esc", "Empty hand")])
    rows(img, sel1=None, sel2=3, row2=ROW2[:5] + [("Splitter", 2)] + [None] * 4)
    return tag(img, "C4 v05  iso, TAB closed: row-2 slot 4 clicked, Smelter in hand")


if __name__ == "__main__":
    hand_picture().save(os.path.join(OUT, "UI Designer - C4 iso row2 in hand v05.png"))
    drag_picture().save(os.path.join(OUT, "UI Designer - C4 iso row2 drag v05.png"))
    print("ok")
