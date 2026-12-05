"""C4 item icons, 64 px masters (pistol, clips, ores, bars, gears, gun turret). Same voice as the 11 building icons:
bone line art, 3 px outlines, one accent (HUD yellow #F2B226) per icon, material colour only where it tells the item
apart (iron, copper, coal). No red. Drawn at 4x and downsampled.
Run: python items64.py  ->  export/items-m1-64px/ICON_item_<name>_v01.png + a check sheet in the scratch folder."""
import math, os, sys
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
OUTD = os.path.join(HERE, "export", "items-m1-64px")
S = 4                                    # supersample
BONE, Y = (230, 221, 200, 255), (242, 178, 38, 255)
STEEL, STEEL_L, DARK = (107, 110, 120, 255), (142, 145, 153, 255), (60, 62, 66, 255)
IRON, IRON_L = (150, 160, 172, 255), (190, 198, 208, 255)
COP, COP_L = (196, 112, 64, 255), (226, 150, 96, 255)
LW = 3 * S


def P(pts):
    return [(x * S, y * S) for x, y in pts]


def poly(d, pts, fill):
    d.polygon(P(pts), fill=fill)
    d.line(P(pts + [pts[0]]), fill=BONE, width=LW, joint="curve")


def pistol(d):
    poly(d, [(6, 18), (54, 18), (58, 22), (58, 29), (6, 29)], STEEL)           # slide
    poly(d, [(14, 29), (30, 29), (27, 54), (13, 54), (11, 50)], STEEL)        # grip
    d.arc(P([(28, 26), (42, 42)])[0] + P([(28, 26), (42, 42)])[1], 0, 180, fill=BONE, width=LW)   # trigger guard
    d.rectangle(P([(10, 21), (48, 23)])[0] + P([(10, 21), (48, 23)])[1], fill=DARK)               # slide groove
    d.rectangle(P([(4, 14), (10, 18)])[0] + P([(4, 14), (10, 18)])[1], fill=Y)                     # rear sight


def clip(d):
    poly(d, [(18, 16), (44, 16), (48, 58), (22, 58)], STEEL)                   # one box magazine, slight rake
    d.line(P([(21, 30), (45, 30)]), fill=DARK, width=2 * S)
    d.line(P([(22, 42), (46, 42)]), fill=DARK, width=2 * S)
    for x in (22, 31, 40):                                                    # rounds on top
        d.rounded_rectangle(P([(x, 4), (x + 7, 16)])[0] + P([(x, 4), (x + 7, 16)])[1], radius=3 * S, fill=Y, outline=BONE, width=2 * S)


def rock(d, cx, cy, r, fill, light, seed):
    pts = []
    for i in range(7):
        a = i * 2 * math.pi / 7 + seed
        rr = r * (0.82 + 0.18 * ((i * 37 + seed * 11) % 5) / 4)
        pts.append((cx + rr * math.cos(a), cy + rr * math.sin(a)))
    poly(d, pts, fill)
    lit = [(cx + (x - cx) * 0.5 - r * 0.2, cy + (y - cy) * 0.5 - r * 0.25) for x, y in pts[3:7]] + [(cx - r * 0.15, cy - r * 0.1)]
    d.polygon(P(lit), fill=light)                                             # a lit top-left face


def ore(fill, light):
    def f(d):
        rock(d, 24, 38, 15, fill, light, 0.3)
        rock(d, 42, 28, 14, fill, light, 1.1)
        rock(d, 40, 48, 11, fill, light, 2.0)
    return f


def bars(fill, light):
    def f(d):
        for y in (36, 16):                                                    # two ingots stacked
            poly(d, [(6, y + 18), (14, y), (50, y), (58, y + 18)], fill)
            d.polygon(P([(14, y), (50, y), (46, y + 7), (18, y + 7)]), fill=light)
            d.line(P([(18, y + 7), (46, y + 7)]), fill=BONE, width=2 * S)
    return f


def gear(d):
    pts, n = [], 10
    for i in range(n * 4):
        a = i * 2 * math.pi / (n * 4)
        r = 28 if (i % 4) in (1, 2) else 21
        pts.append((32 + r * math.cos(a), 32 + r * math.sin(a)))
    poly(d, pts, STEEL)
    d.ellipse(P([(23, 23), (41, 41)])[0] + P([(23, 23), (41, 41)])[1], fill=Y, outline=BONE, width=2 * S)
    d.ellipse(P([(29, 29), (35, 35)])[0] + P([(29, 29), (35, 35)])[1], fill=DARK)


def turret(d):
    d.line(P([(32, 46), (14, 60)]), fill=BONE, width=LW)                      # tripod
    d.line(P([(32, 46), (50, 60)]), fill=BONE, width=LW)
    d.line(P([(32, 40), (32, 60)]), fill=BONE, width=LW)
    poly(d, [(14, 22), (40, 22), (44, 28), (44, 42), (14, 42)], STEEL)        # body
    poly(d, [(44, 28), (60, 28), (60, 34), (44, 34)], STEEL_L)                # barrel
    d.rectangle(P([(4, 26), (14, 38)])[0] + P([(4, 26), (14, 38)])[1], fill=Y)   # ammo box (accent)
    d.line(P([(4, 26), (14, 26), (14, 38), (4, 38), (4, 26)]), fill=BONE, width=2 * S)


ITEMS = {"pistol": pistol, "clips": clip, "ore_iron": ore(IRON, IRON_L), "ore_copper": ore(COP, COP_L),
         "coal": ore(DARK, (88, 90, 96, 255)), "bar_iron": bars(IRON, IRON_L), "bar_copper": bars(COP, COP_L),
         "gears": gear, "gun_turret": turret}


def make(name):
    im = Image.new("RGBA", (64 * S, 64 * S), (0, 0, 0, 0))
    ITEMS[name](ImageDraw.Draw(im))
    return im.resize((64, 64), Image.LANCZOS)


if __name__ == "__main__":
    os.makedirs(OUTD, exist_ok=True)
    bld = [os.path.join(HERE, "export", "hotbar-m1-64px", f"ICON_hotbar_{k}_v01.png") for k in ("Belt", "Chest", "Drill")]
    icons = [Image.open(p).convert("RGBA") for p in bld]
    for n in ITEMS:
        im = make(n); im.save(os.path.join(OUTD, f"ICON_item_{n}_v01.png")); icons.append(im)
    sheet = Image.new("RGBA", (len(icons) * 80 + 10, 210), (76, 79, 87, 255))
    for i, ic in enumerate(icons):                                            # 64, 44 (hotbar), 32 (check)
        sheet.paste(ic, (10 + i * 80, 8), ic)
        for sz, y in ((44, 92), (32, 160)):
            s = ic.resize((sz, sz), Image.LANCZOS); sheet.paste(s, (10 + i * 80 + (64 - sz) // 2, y), s)
    sheet.save(sys.argv[1] if len(sys.argv) > 1 else os.path.join(OUTD, "_check.png"))
    print("ok", len(ITEMS))
