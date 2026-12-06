"""M1 lean windows build sheet v01 (6 Dec, Lead job): engine window (fuel, trays, integrity, shelf), TAB = pack + craft
(clips from bars on the Fight tab), research (T); plus a going-dark lamp mark proposal. Real 6 Dec captures, flat look.
Builds on windows_after_v01 (same fills). Writes reports/explore/ui/UI - Windows build sheet v01*.png, textures ArtSource/UI/Windows.
Run: python windows_build_v01.py"""
import os
from PIL import Image, ImageDraw, ImageFilter
import audit_after_v01 as A
import windows_after_v01 as WA
import hud_build_v01 as HB
from audit_after_v01 import F, PANEL, TXT, DIM, AMBER, W, H, CAP
from windows_after_v01 import vfill, behind, ic_coal, ic_bar, close_x
from look_v04 import DST

TEX = os.path.join(A.ROOT, "ArtSource", "UI", "Windows")
BONE = (236, 228, 206)
SLOT, SLOT_LINE = (40, 43, 50, 220), (70, 74, 82)
ORES = (("Fe", (150, 156, 168)), ("Cu", (196, 112, 60)), ("Au", (222, 186, 70)))


def ic_crack(d, x, y, col=BONE):
    """integrity: an iron plate with a crack."""
    d.rounded_rectangle([x - 11, y - 10, x + 11, y + 10], 3, outline=col, width=3)
    d.line([(x - 3, y - 10), (x + 1, y - 2), (x - 2, y + 3), (x + 3, y + 10)], fill=col, width=2)


def bar(d, x, y, w, frac, col):
    d.rounded_rectangle([x, y - 7, x + w, y + 7], 4, fill=(64, 68, 78))
    if frac > 0:
        d.rounded_rectangle([x, y - 7, x + max(8, w * frac), y + 7], 4, fill=col)


def ore_tile(d, x, y, name, col, n, s=48):
    lit = n > 0
    d.rounded_rectangle([x, y, x + s, y + s], 4, fill=SLOT, outline=col if lit else SLOT_LINE, width=2)
    d.rectangle([x + 10, y + 10, x + s - 10, y + s - 18], fill=col if lit else (70, 74, 82))
    d.text((x + s - 4, y + s - 4), str(n), font=F(15), fill=TXT if lit else DIM, anchor="rd")


# ---------- 1. engine window ----------
EW = (1404, 298, 2026, 716)


def s_engine(integ=0.82, fuel=0.5, ores=(6, 3, 0), shelf=14):
    b = Image.open(CAP("4_engine_window")).convert("RGB")
    a = vfill(b, [(1410, 350, 2020, 708)])
    a = behind(a)
    d = ImageDraw.Draw(a, "RGBA")
    x0 = 1432
    ic_coal(d, x0, 392); bar(d, x0 + 26, 392, 330, fuel, AMBER); d.text((x0 + 370, 392), f"{int(12 * fuel)}/12", font=F(22), fill=TXT, anchor="lm")
    A.icon(d, x0, 446, "ore")                                                   # trays: one tile per ore, + hopper fill
    for i, (nm, col) in enumerate(ORES):
        ore_tile(d, x0 + 26 + i * 56, 422, nm, col, ores[i])
    d.text((x0 + 370, 446), f"{sum(ores)}/50", font=F(22), fill=TXT, anchor="lm")
    ic_crack(d, x0, 500); bar(d, x0 + 26, 500, 330, integ, BONE if integ > 0.25 else HB.RED)
    d.text((x0 + 370, 500), f"{int(integ * 100)}%", font=F(22), fill=TXT, anchor="lm")
    ic_bar(d, x0, 548); d.text((x0 + 26, 548), str(shelf), font=F(30), fill=TXT, anchor="lm")
    d.line([(x0 - 10, 580), (2004, 580)], fill=SLOT_LINE, width=1)
    for i in range(6):                                                          # what you carry: click a tile to load it
        tx = x0 - 6 + i * 62
        d.rounded_rectangle([tx, 596, tx + 52, 648], 4, fill=SLOT, outline=SLOT_LINE)
    A.icon(d, x0 - 6 + 26, 622, "coal"); d.text((x0 + 44, 644), "8", font=F(15), fill=TXT, anchor="rd")
    sx = 1760                                                                   # quiet: inserter coal limit - / +
    A.icon(d, sx, 680, "coal"); d.text((sx + 20, 680), "12", font=F(20), fill=DIM, anchor="lm")
    for k, s in enumerate(("-", "+")):
        bx = sx + 60 + k * 40
        d.rounded_rectangle([bx, 666, bx + 30, 694], 4, fill=(50, 54, 62), outline=(90, 94, 102))
        d.text((bx + 15, 679), s, font=F(22), fill=DIM, anchor="mm")
    return a


AN_ENGINE_SHEET = [(EW, "ENGINE WINDOW 1404,298-2026,716 (68.6-98.9% x, 31.0-74.6% y)", "above")]
AN_ENGINE = [
    ((1418, 378, 1830, 406), "1 FUEL coal in chamber / capacity", "above"),
    ((1418, 418, 1830, 474), "2 TRAYS Fe/Cu/Au tiles 48px (click = take back) + hopper / 50", "below"),
    ((1418, 486, 1830, 514), "3 INTEGRITY 0-100% (red under 25%)", "below"),
    ((1418, 530, 1500, 566), "4 SHELF bars", "below"),
    ((1420, 590, 1804, 654), "CARRY tiles: coal/ore you hold, click = load", "below"),
]


# ---------- 2. TAB: pack + craft (Fight tab: clip) ----------
TABS = ("Logistics", "Production", "Parts", "Fight")


def s_tab():
    b, a, _, _ = WA.s_tab()
    a.paste(b.crop((1230, 222, 1400, 256)), (1230, 222))                       # drop the v01 hover note above the tabs
    a = vfill(a, [(1038, 254, 1514, 450)])                                      # the craft half's tabs + tiles, redrawn
    d = ImageDraw.Draw(a, "RGBA")
    tw = (1504 - 1040) / 4
    for i, t in enumerate(TABS):
        x = 1040 + i * tw
        on = t == "Fight"
        d.rectangle([x + 2, 258, x + tw - 2, 286], fill=(196, 120, 40) if on else (40, 43, 50))
        d.text((x + tw / 2, 272), t, font=F(16), fill=BONE if on else (150, 154, 160), anchor="mm")
    cx, cy = 1044, 300                                                         # the Clip tile (lit: you carry a bar)
    d.rounded_rectangle([cx, cy, cx + 54, cy + 54], 4, fill=(110, 96, 70), outline=AMBER, width=2)
    d.rectangle([cx + 12, cy + 14, cx + 42, cy + 30], fill=(200, 196, 186))
    for k in range(4):
        d.rectangle([cx + 14 + k * 7, cy + 10, cx + 18 + k * 7, cy + 14], fill=(220, 180, 90))
    d.text((cx + 50, cy + 50), "3", font=F(15), fill=TXT, anchor="rd")
    hx, hy = cx + 64, cy + 6                                                   # hover: 1 bar -> 10 rounds
    d.rounded_rectangle([hx, hy, hx + 170, hy + 40], 5, fill=(20, 22, 26, 240), outline=(90, 94, 102))
    ic_bar(d, hx + 20, hy + 20); d.text((hx + 38, hy + 20), "1", font=F(20), fill=TXT, anchor="lm")
    d.text((hx + 58, hy + 20), "→ 10", font=F(20), fill=TXT, anchor="lm")
    d.text((hx + 118, hy + 20), "(hover)", font=F(13, False), fill=(120, 124, 132), anchor="lm")
    return a


AN_TAB = [
    ((404, 218, 1018, 638), "PACK 404,218-1018,638 (19.7-49.7% x, 22.7-66.5% y): title + grid 8x6 of 58px", "below"),
    ((1030, 218, 1520, 638), "CRAFT 1030,218-1520,638 (50.3-74.2% x)", "below"),
    ((1040, 256, 1504, 288), "4 tabs, Fight = clips", "above"),
    ((1040, 296, 1102, 358), "CLIP tile: count = clips you can make", "below"),
]


# ---------- 3. research (T) ----------
TW = (300, 128, 1750, 760)


def s_tech():
    _, a, _, _ = WA.s_tech()
    return a


AN_TECH = [
    (TW, "RESEARCH (T) 300,128-1750,760 (14.6-85.4% x, 13.3-79.2% y)", "below"),
    ((330, 190, 530, 246), "NODE 198x56 every 233x87: name 18px + cost icons", "below"),
    ((1640, 142, 1732, 174), "done / total + X", "below"),
    ((330, 720, 520, 750), "BUILD A LAB (no powered lab only)", "above"),
]


# ---------- 4. going-dark lamp mark (proposal) ----------
LAMP = (356, 899)


def lamp(d, x, y, lit):
    col = AMBER if lit else (110, 116, 126)
    d.line([(x, y - 22), (x, y - 14)], fill=col, width=3)                      # the stalk hook
    d.rounded_rectangle([x - 11, y - 14, x + 11, y + 14], 4, outline=col, width=3)   # the cage
    for k in (-4, 4):
        d.line([(x + k, y - 14), (x + k, y + 14)], fill=col, width=2)
    if lit:
        d.ellipse([x - 6, y - 6, x + 6, y + 6], fill=(255, 220, 140))


def lamp_glow(img, x, y):
    g = Image.new("RGBA", img.size, (0, 0, 0, 0))
    ImageDraw.Draw(g).ellipse([x - 30, y - 30, x + 30, y + 30], fill=AMBER + (110,))
    img.alpha_composite(g.filter(ImageFilter.GaussianBlur(10)))


def s_lamp(lit):
    a = HB.f_raid().convert("RGBA")
    d = ImageDraw.Draw(a, "RGBA")
    d.rounded_rectangle([LAMP[0] - 26, 868, LAMP[0] + 26, 930], 6, fill=PANEL)
    if lit:
        lamp_glow(a, *LAMP); d = ImageDraw.Draw(a, "RGBA")
    lamp(d, *LAMP, lit)
    return a


AN_LAMP = [((LAMP[0] - 26, 868, LAMP[0] + 26, 930), "LAMP 52x62 right of the fight plate (16.1-18.7% x): lit amber / dark grey", "above")]


def zoom(img, box, rows, k=1.5, margin=640, title=""):
    """the window cropped at k x with its rows labelled in a left margin (leader lines)."""
    x0, y0, x1, y1 = box
    c = img.convert("RGB").crop(box).resize((int((x1 - x0) * k), int((y1 - y0) * k)), Image.LANCZOS)
    out = Image.new("RGB", (c.width + margin + 40, c.height + 90), (22, 24, 27))
    out.paste(c, (margin, 60))
    d = ImageDraw.Draw(out, "RGBA")
    d.text((20, 18), title, font=F(26), fill=TXT)
    for i, (r, lab, _) in enumerate(rows):
        rx0, ry0, rx1, ry1 = [(v - o) * k for v, o in zip(r, (x0, y0, x0, y0))]
        rx0, rx1, ry0, ry1 = rx0 + margin, rx1 + margin, ry0 + 60, ry1 + 60
        d.rectangle([rx0, ry0, rx1, ry1], outline=(255, 230, 60), width=2)
        ty = (ry0 + ry1) / 2
        d.line([(margin - 12, ty), (rx0, ty)], fill=(255, 230, 60), width=1)
        d.text((margin - 16, ty), lab, font=F(19), fill=(255, 230, 60), anchor="rm")
    return out


def export_textures():
    os.makedirs(TEX, exist_ok=True)
    def one(fn, n, size=64):
        im = Image.new("RGBA", (size, size), (0, 0, 0, 0)); fn(ImageDraw.Draw(im, "RGBA")); im.save(os.path.join(TEX, n))
    one(lambda d: ic_crack(d, 32, 32, (255, 255, 255)), "win_icon_integrity_64.png")
    one(lambda d: ic_bar(d, 32, 32), "win_icon_bar_64.png")
    one(lambda d: lamp(d, 32, 36, True), "hud_lamp_lit_64.png")
    one(lambda d: lamp(d, 32, 36, False), "hud_lamp_dark_64.png")
    one(lambda d: (d.rectangle([14, 22, 50, 40], fill=(200, 196, 186)), [d.rectangle([17 + k * 8, 17, 22 + k * 8, 22], fill=(220, 180, 90)) for k in range(4)]), "win_icon_clip_64.png")
    one(lambda d: d.rounded_rectangle([2, 2, 61, 61], 4, fill=SLOT, outline=SLOT_LINE, width=2), "win_slot_64.png")
    im = Image.new("RGBA", (32, 32), (0, 0, 0, 0)); ImageDraw.Draw(im).rectangle([0, 0, 31, 31], fill=(18, 20, 24, 225))
    im.save(os.path.join(TEX, "win_panel_9slice_b4.png"))
    im = Image.new("RGBA", (64, 16), (0, 0, 0, 0)); ImageDraw.Draw(im).rounded_rectangle([0, 1, 63, 14], 4, fill=(255, 255, 255))
    im.save(os.path.join(TEX, "win_bar_9slice_b6.png"))


if __name__ == "__main__":
    out = lambda s: os.path.join(DST, f"UI - Windows build sheet v01{s}.png")
    e, t, r, dk, lt = s_engine(), s_tab(), s_tech(), s_lamp(False), s_lamp(True)
    zoom(e, (EW[0], EW[1], EW[2], EW[3]), AN_ENGINE, title="Engine window rows (px at 2048x960, shown 1.5x)").save(out(" - engine window rows"))
    zoom(t, (1030, 218, 1520, 460), AN_TAB[2:], title="Craft: Fight tab + Clip tile (shown 1.5x)").save(out(" - craft clip rows"))
    frames = [(HB.annotate(e, AN_ENGINE_SHEET), "A. Engine window: fuel, trays, integrity, shelf (+ carry to load)"),
              (HB.annotate(t, AN_TAB), "B. TAB: pack + craft (Fight tab: clip from a bar)"),
              (HB.annotate(r, AN_TECH), "C. Research (T)"),
              (HB.annotate(dk, AN_LAMP), "D. Proposal: going-dark lamp mark (dark shown; lit = amber + glow)")]
    HB.sheet(frames, "M1 lean windows build sheet v01: positions at 2048x960").save(out(""))
    for im, s in ((e, "engine window"), (t, "TAB pack + craft"), (r, "research"), (lt, "lamp lit"), (dk, "lamp dark")):
        im.convert("RGB").save(out(f" - {s}"))
    export_textures()
    print("ok")
