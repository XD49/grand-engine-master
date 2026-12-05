"""Look pass v04 (6 Dec): D1 Instruments as a PAINTED kit. The director liked the concept but said v03 "looks like web flash
game UI... make it more realistic... real material, real ornament" (Diablo as the quality bar, not the style).
Codex repainted the D1 pieces as real materials (4 runs, look_v04_kit.py); this script cuts the painted kit apart by the
same boxes and rebuilds the same moments, putting only the live parts on top (lit lamps, liquid level, needle, digits, labels).
Labelled "Codex base (painted kit)".
Run: python look_v04.py  ->  reports/explore/ui/UI - Look v04 *.png"""
import math, os
from PIL import Image, ImageDraw, ImageFilter, ImageChops, ImageEnhance
import look_v03 as V3
from look_v03 import (W, H, bg, LEVER, WALL, swarm, tag, world_map, DST, fd, fb, engr, lamp, glow, glow_line, new_glow, lit,
                      lever_glyph, i_cross, find_home, INK, BONE, BONE_D, ENG, AMB, REDL, LAMPS, HAZ, HOT, SLOT, GAP)
import look_v04_kit as K
import c4_v01 as C
from push_nav_v02 import snow_bg

RAW = {}


def raw(k):
    if k not in RAW:
        RAW[k] = Image.open(os.path.join(K.CX, f"ui_v04_{k}.png")).convert("RGB").resize((1536, 1024), Image.LANCZOS)
    return RAW[k]


def kit(k):
    """the painted sheet brought back to its 1x canvas."""
    s = {"B": K.B_SCALE, "C": K.C_SCALE, "D": 1}[k]
    return raw(k).resize((round(1536 / s), round(1024 / s)), Image.LANCZOS)


def piece_a(name):
    box, org, s = K.A[name]
    w, h = box[2] - box[0], box[3] - box[1]
    cr = raw("A").crop((org[0], org[1], org[0] + round(w * s), org[1] + round(h * s)))
    return cr.resize((w, h), Image.LANCZOS), box


def plate_mask(size, box_in, chamfer, off=(0, 0)):
    """the chamfered plate outline (same as forged), on a canvas of `size`, at box_in, feathered 1 px."""
    m = Image.new("L", size, 0)
    x0, y0, x1, y1 = [v - o for v, o in zip(box_in, off + off)]
    c = chamfer
    ImageDraw.Draw(m).polygon([(x0 + c, y0 - 1), (x1 - c, y0 - 1), (x1 + 1, y0 + c), (x1 + 1, y1 - c), (x1 - c, y1 + 1), (x0 + c, y1 + 1),
                               (x0 - 1, y1 - c), (x0 - 1, y0 + c)], fill=255)
    return m.filter(ImageFilter.GaussianBlur(0.8))


def put_plate(img, piece, box, plate_box, chamfer):
    m = plate_mask(piece.size, plate_box, chamfer, off=box[:2])
    img.paste(piece, box[:2], m)


def sprite(k, cx, cy, r):
    return kit(k).crop((cx - r, cy - r, cx + r, cy + r))


def put_round(img, spr, cx, cy, r_in, r_out=None, start=None, frac=None):
    r = spr.width // 2
    m = Image.new("L", spr.size, 0)
    md = ImageDraw.Draw(m)
    if frac is None:
        md.ellipse([r - r_in, r - r_in, r + r_in, r + r_in], fill=255)
    else:
        md.pieslice([r - r_out, r - r_out, r + r_out, r + r_out], -90, -90 + 360 * frac, fill=255)
        md.ellipse([r - r_in, r - r_in, r + r_in, r + r_in], fill=0)
    img.paste(spr, (int(cx - r), int(cy - r)), m.filter(ImageFilter.GaussianBlur(0.7)))


def digits(d, x, y, s, ch=30, cw=21, anchor="l", col=BONE):
    """digits on the painted drum rollers (same cell maths as V3.drum)."""
    n = sum(1 for c in s if c not in ":.")
    tw = n * cw + sum(8 for c in s if c in ":.")
    if anchor == "r":
        x -= tw + 6
    elif anchor == "m":
        x -= (tw + 6) // 2
    cx = x + 3
    f = fd(int(ch * 0.82), 800)
    for c in s:
        if c in ":.":
            for dy in ((ch * 0.35, ch * 0.65) if c == ":" else (ch * 0.78,)):
                d.rectangle([cx + 2, y + dy - 2, cx + 5, y + dy + 1], fill=col)
            cx += 8
            continue
        d.text((cx + cw / 2 + 1, y + ch / 2 + 2), c, font=f, fill=(0, 0, 0, 170), anchor="mm")
        d.text((cx + cw / 2, y + ch / 2 + 1), c, font=f, fill=col, anchor="mm")
        cx += cw


def roll_shade(img, box):
    """re-darken the top and bottom of the drum windows so painted digits sit on a curved roller."""
    x0, y0, x1, y1 = box
    o = Image.new("RGBA", (x1 - x0, y1 - y0), (0, 0, 0, 0))
    od = ImageDraw.Draw(o)
    h = y1 - y0
    for k in range(h):
        t = abs(k - h / 2) / (h / 2)
        od.line([(0, k), (x1 - x0, k)], fill=(0, 0, 0, int(150 * t ** 2.2)))
    img.paste(o, (x0, y0), o)


def stamp(d, xy, s, px, anchor="la"):
    """letters stamped into a bronze tag: dark cut, lit lip."""
    x, y = xy
    f = fd(px, 800)
    d.text((x + 1, y + 1), s, font=f, fill=(236, 206, 150), anchor=anchor)
    d.text((x, y), s, font=f, fill=(22, 15, 6), anchor=anchor)


# ---------------- the top: push panel + hold dial ----------------
X0, X1, Y0 = 596, 1324, 10


def push(img, fill, est, rate, step, strain, dead=False):
    pc, box = piece_a("push")
    put_plate(img, pc, box, (X0, Y0, X1, 168), 10)
    d = ImageDraw.Draw(img, "RGBA")
    # molten level in the sight-glass
    tb = (X0 + 140, Y0 + 18, X1 - 132, Y0 + 46)
    if fill > 0:
        tk = kit("B").crop(K.B["tube"])
        if dead:
            tk = ImageEnhance.Brightness(tk).enhance(0.38)
        wv = int(12 + (tb[2] - tb[0] - 24) * fill)
        img.paste(tk.crop((0, 3, wv, tk.height - 3)), (tb[0], tb[1] + 3))
        if not dead:
            glow_line([(tb[0] + 12, (tb[1] + tb[3]) / 2), (tb[0] + wv, (tb[1] + tb[3]) / 2)], 20, AMB["mid"], 0.35)
    engr(d, (X0 + 22, Y0 + 20), "TURNOVER", 22)
    roll_shade(img, (1302 - 4 * 21 - 8 - 6, Y0 + 16, 1302, Y0 + 46))
    digits(d, X1 - 22, Y0 + 16, est, anchor="r")
    # rate needle
    cx, cy, r = X0 + 84, Y0 + 140, 54
    a = math.radians(180 + 180 * min(rate, 125) / 125)
    tip = (cx + (r - 6) * math.cos(a), cy + (r - 6) * math.sin(a))
    d.line([(cx + 2, cy + 2), (tip[0] + 2, tip[1] + 2)], fill=(0, 0, 0, 140), width=4)
    d.line([(cx, cy), tip], fill=(150, 144, 132) if dead else (236, 228, 208), width=3)
    d.ellipse([cx - 6, cy - 6, cx + 6, cy + 6], fill=(120, 92, 50), outline=INK)
    d.ellipse([cx - 3, cy - 4, cx, cy - 1], fill=(210, 176, 112))
    engr(d, (cx, Y0 + 150), "RATE", 15, anchor="mm")
    digits(d, X0 + 150, Y0 + 108, f"{rate:03d}", ch=26, cw=18)
    # shift lamps (lit ones from the painted light kit)
    sx = X0 + 250
    engr(d, (sx, Y0 + 70), "SHIFT", 17)
    for i in range(min(step, 8)):
        st = "amber" if i < 4 else "red"
        put_round(img, sprite("B", *dict(K.B["lamp13"])[st], 18), sx + 14 + i * 38, Y0 + 120, 15)
        glow(sx + 14 + i * 38, Y0 + 120, 20, LAMPS[st]["mid"], 0.5)
    engr(d, (sx + 324, Y0 + 102), "x", 18, col=BONE_D)
    digits(d, sx + 340, Y0 + 104, f"{1 + step / 10:.1f}", ch=28, cw=19)
    tx = X1 - 48
    if strain:
        k = strain / 30
        d.rectangle([tx - 5, Y0 + 143 - 78 * k, tx + 5, Y0 + 143], fill=(196, 118, 30, 230))
        d.line([(tx - 3, Y0 + 143 - 78 * k), (tx - 3, Y0 + 142)], fill=(255, 214, 150, 150), width=2)
        glow(tx, Y0 + 143 - 39 * k, 12, AMB["mid"], 0.4)
    if strain is not None:
        engr(d, (tx - 18, Y0 + 66), "STRAIN", 13, col=BONE_D, anchor="rm")
        engr(d, (tx - 18, Y0 + 84), "knock", 13, col=BONE_D, anchor="rm", w=500)


def hold(img, frac, secs, low=False):
    pc, box = piece_a("hold")
    put_plate(img, pc, box, (888, 172, 1032, 352), 16)
    d = ImageDraw.Draw(img, "RGBA")
    cx, cy, r = W // 2, 246, 50
    if frac > 0:
        k = "ring_red" if low else "ring_amber"
        put_round(img, sprite("B", *K.B[k], 56), cx, cy, 31, r_out=50, frac=frac)
        a = math.radians(-90 + 180 * frac)
        glow(cx + (r - 12) * math.cos(a), cy + (r - 12) * math.sin(a), 24, LAMPS["red" if low else "amber"]["mid"], 0.55)
    for off, c in (((-1, -1), INK), ((1, 1), (132, 136, 142)), ((0, 0), ENG)):
        lever_glyph(d, cx + off[0], cy + off[1], c, 0.8)
    engr(d, (cx, cy - r - 13), "HOLD", 14, col=BONE_D, anchor="mm")
    digits(d, cx, cy + r + 14, secs, ch=28, cw=19, anchor="m", col=(255, 190, 170) if low else BONE)


# ---------------- the bottom ----------------
def nine(src, w, h, edge):
    """stretch a painted plate to w x h: keep the ends, tile the middle."""
    sw, sh = src.size
    src = src.resize((sw, h), Image.LANCZOS) if sh != h else src
    out = Image.new("RGB", (w, h))
    out.paste(src.crop((0, 0, edge, h)), (0, 0))
    out.paste(src.crop((sw - edge, 0, sw, h)), (w - edge, 0))
    mid = src.crop((edge, 0, sw - edge, h))
    x = edge
    while x < w - edge:
        out.paste(mid.crop((0, 0, min(mid.width, w - edge - x), h)), (x, 0))
        x += mid.width
    return out


def tagkey(img, x, y, k):
    f = fd(19, 800)
    d = ImageDraw.Draw(img, "RGBA")
    w = max(30, int(d.textlength(k, font=f)) + 18)
    tags = K.C["tags"]
    src = kit("C").crop(min(tags, key=lambda t: abs((t[2] - t[0]) - w)))
    t = ImageEnhance.Brightness(nine(src, w, 28, 8)).enhance(1.45)
    img.paste(t, (int(x), int(y)), plate_mask(t.size, (0, 0, w - 1, 27), 2))
    stamp(ImageDraw.Draw(img, "RGBA"), (x + w / 2 + 2, y + 15), k, 19, anchor="mm")
    return w


def verbs(img, cx, y, name, pairs):
    d = ImageDraw.Draw(img, "RGBA")
    fN, fV = fd(24, 760), fb(21)
    tw = d.textlength(name, font=fN) + 30 + sum(d.textlength(v, font=fV) + max(30, d.textlength(k, font=fd(19, 800)) + 18) + 26 for k, v in pairs)
    x = cx - tw / 2
    pw, ph = int(tw + 28), 44
    p = nine(kit("C").crop(K.C["bar"]), pw, ph, 40)
    img.paste(p, (int(x - 18), y - 8), plate_mask(p.size, (0, 0, pw - 1, ph - 1), 8))
    d = ImageDraw.Draw(img, "RGBA")
    engr(d, (x, y + 14), name, 24, anchor="lm")
    x += d.textlength(name, font=fN) + 30
    for k, v in pairs:
        x += tagkey(img, x, y, k) + 8
        d = ImageDraw.Draw(img, "RGBA")
        d.text((x + 1, y + 16), v, font=fV, fill=(0, 0, 0, 160), anchor="lm")
        d.text((x, y + 15), v, font=fV, fill=BONE, anchor="lm")
        x += d.textlength(v, font=fV) + 18


def hotbar(img, sel=None, y=1006):
    x0 = (W - (10 * SLOT + 9 * GAP)) // 2
    a, b, e, f = K.C["hotbar"]
    p = kit("C").crop((a, b, e, b + 84))
    img.paste(p, (x0 - 16, y - 12), plate_mask(p.size, (0, 0, p.width - 1, 83), 10))
    d = ImageDraw.Draw(img, "RGBA")
    for i, it in enumerate(HOT):
        x = x0 + i * (SLOT + GAP)
        k, c = it if it else (None, "")
        if k:
            ic = C.icon(k).resize((42, 42), Image.LANCZOS)
            if c == 0:
                ic.putalpha(ic.getchannel("A").point(lambda v: int(v * 0.35)))
            img.paste(ic, (x + 13, y + 6), ic)
        d.text((x + 5, y + 3), str((i + 1) % 10), font=fd(14, 700), fill=BONE_D)
        if c != "":
            d.text((x + SLOT - 4, y + SLOT - 9), str(c), font=fd(19, 800), fill=(0, 0, 0, 180), anchor="rs")
            d.text((x + SLOT - 5, y + SLOT - 10), str(c), font=fd(19, 800), fill=BONE, anchor="rs")
        if i == sel:
            put_round(img, sprite("B", *dict(K.B["lamp11"])["amber"], 14), x + SLOT // 2, y - 4, 7)
            glow(x + SLOT // 2, y - 4, 10, AMB["mid"], 0.6)


def body(img, frac):
    p = kit("C").crop(K.C["body"])
    img.paste(p, (24, H - 80), plate_mask(p.size, (0, 0, p.width - 1, p.height - 1), 8))
    d = ImageDraw.Draw(img, "RGBA")
    engr(d, (112, H - 74), "BODY", 16, col=BONE_D)
    tk = kit("B").crop(K.B["body_tube"])
    wv = int(12 + (290 - 24) * frac)
    img.paste(tk.crop((0, 3, wv, tk.height - 3)), (40, H - 48 + 3))


def rounds(img, n=7, tot=93):
    x0, y0 = W - 304, H - 80
    p = kit("C").crop(K.C["rounds"])
    img.paste(p, (x0, y0), plate_mask(p.size, (0, 0, p.width - 1, p.height - 1), 8))
    d = ImageDraw.Draw(img, "RGBA")
    engr(d, (x0 + 16, y0 + 8), "ROUNDS", 16, col=BONE_D)
    digits(d, x0 + 16, y0 + 32, f"{n:02d}", ch=30, cw=21)
    engr(d, (x0 + 70, y0 + 36), f"/ {tot}", 22)
    for i in range(min(n, 10)):
        put_round(img, sprite("B", *dict(K.B["lamp11"])["amber"], 14).resize((10, 10), Image.LANCZOS), x0 + 150 + i * 12, y0 + 48, 5)


def toast(img, s):
    p = kit("C").crop(K.C["toast"])
    img.paste(p, (24, H - 146), plate_mask(p.size, (0, 0, p.width - 1, p.height - 1), 8))
    engr(ImageDraw.Draw(img, "RGBA"), (44, H - 121), s, 20, anchor="lm")


# ---------------- moments ----------------
def moment(which, base=None):
    new_glow()
    if which == "lever":
        img = bg(*LEVER)
        push(img, 0.31, "4:08", 104, 4, 12); hold(img, 1.0, "0:50")
        verbs(img, W // 2, 952, "Lever", [("LMB hold", "Rev"), ("E", "Shift up"), ("Esc", "Let go")]); hotbar(img)
    elif which == "wall":
        img = base.copy() if base else bg(*WALL, tint=(60, 40, 30))
        swarm(ImageDraw.Draw(img, "RGBA"), 60, 3, (560, 470, 1500, 640))
        push(img, 0.58, "2:47", 101, 4, None); hold(img, 0.16, "0:07", low=True)
        i_cross(ImageDraw.Draw(img, "RGBA")); rounds(img); body(img, 0.7)
        verbs(img, W // 2, 952, "Pistol", [("LMB", "Shoot"), ("RMB", "Aim"), ("R", "Reload")]); hotbar(img, 0)
    else:
        img = bg(*LEVER, tint=(40, 60, 80), dim=0.7)
        push(img, 0.44, "3:40", 61, 0, 0, dead=True); hold(img, 0.0, "0:00")
        pc, box = piece_a("stall")
        put_plate(img, pc, box, (670, 470, 1250, 590), 10)
        d = ImageDraw.Draw(img, "RGBA")
        engr(d, (W // 2, 500), "STALL", 40, anchor="mm", w=860)
        engr(d, (W // 2, 530), "crank it back on the beat", 18, col=BONE_D, anchor="mm", w=560)
        for i in range(3):
            put_round(img, sprite("B", *dict(K.B["lamp11"])["amber"], 16), W // 2 - 180 + i * 40, 562, 13)
            glow(W // 2 - 180 + i * 40, 562, 18, AMB["mid"], 0.6)
        toast(img, "WEST FACE SCARRED  -5%")
        body(img, 0.9)
        verbs(img, W // 2, 952, "Crank", [("E", "Crank on the beat"), ("Esc", "Let go")]); hotbar(img)
    return lit(img)


def map_frame():
    new_glow()
    img = bg(*WALL, dim=0.3, blur=4)
    mx, my = 160, 70
    fx0, fy0, fx1, fy1 = K.D["frame"]
    fr = kit("D").crop(K.D["frame"])
    m = plate_mask(fr.size, (0, 0, fr.width - 1, fr.height - 1), 20)
    img.paste(fr, (mx - 34, my - 34), m)
    mp = world_map("C")
    hx, hy = find_home(mp)
    md = ImageDraw.Draw(mp, "RGBA")
    md.rectangle([hx - 20, hy - 20, hx + 20, hy + 20], fill=(192, 191, 185))
    md.ellipse([hx - 16, hy - 16, hx + 16, hy + 16], outline=(46, 48, 52), width=3)
    img.paste(mp, (mx, my))
    d = ImageDraw.Draw(img, "RGBA")
    d.rectangle([mx - 1, my - 1, mx + 1440, my + 860], outline=(0, 0, 0, 200), width=3)        # the sheet sits under the frame lip
    put_round(img, sprite("B", *dict(K.B["lamp13"])["amber"], 18), mx + hx, my + hy, 14)
    glow(mx + hx, my + hy, 18, AMB["mid"], 0.8)
    nx, ny = mx + 1400, my + 50
    d.polygon([(nx, ny - 16), (nx - 9, ny + 12), (nx + 9, ny + 12)], fill=(46, 48, 52))
    d.text((nx, ny + 28), "N", font=fd(22, 800), fill=(46, 48, 52), anchor="mm")
    y = my + 860 + 50
    p = kit("C").crop(K.C["pins"])
    img.paste(p, (mx, y - 10), plate_mask(p.size, (0, 0, p.width - 1, p.height - 1), 8))
    d = ImageDraw.Draw(img, "RGBA")
    engr(d, (mx + 16, y + 20), "PINS", 20, anchor="lm")
    for i, k in enumerate(("dot", "cross", "pick", "mark")):
        cx, cy = mx + 110 + i * 54, y + 20
        c = BONE
        if k == "dot":
            d.ellipse([cx - 6, cy - 6, cx + 6, cy + 6], fill=c)
        elif k == "cross":
            d.line([(cx - 7, cy - 7), (cx + 7, cy + 7)], fill=c, width=3); d.line([(cx - 7, cy + 7), (cx + 7, cy - 7)], fill=c, width=3)
        elif k == "pick":
            d.line([(cx - 8, cy + 8), (cx + 5, cy - 5)], fill=c, width=3); d.arc([cx - 2, cy - 12, cx + 14, cy + 4], 180, 360, fill=c, width=3)
        else:
            d.polygon([(cx, cy - 10), (cx + 9, cy + 7), (cx - 9, cy + 7)], outline=c, width=3)
    hx0 = mx + 360
    for k, v in (("RMB", "pin + name"), ("LMB", "rename / remove"), ("Wheel", "zoom"), ("M", "close")):
        hx0 += tagkey(img, hx0, y + 6, k) + 8
        d = ImageDraw.Draw(img, "RGBA")
        d.text((hx0, y + 21), v, font=fb(20), fill=BONE_D, anchor="lm"); hx0 += d.textlength(v, font=fb(20)) + 22
    return lit(img)


def compass_frame(heading=20, home=330):
    new_glow()
    img = bg(*WALL)
    w, cx, y = 640, W // 2, 18
    p = kit("D").crop(K.D["compass"])
    img.paste(p, (cx - p.width // 2, y - 6), plate_mask(p.size, (0, 0, p.width - 1, p.height - 1), 10))
    d = ImageDraw.Draw(img, "RGBA")
    span = 160

    def X(b):
        dd = (b - heading + 540) % 360 - 180
        return cx + dd / span * w if abs(dd) < span / 2 - 3 else None
    for b in range(0, 360, 15):
        x = X(b)
        if x is None:
            continue
        lab = {0: "N", 90: "E", 180: "S", 270: "W"}.get(b)
        if lab:
            engr(d, (x, y + 23), lab, 24, col=BONE, anchor="mm", w=800)
        else:
            d.line([(x, y + 14 + (0 if b % 45 else -4)), (x, y + 32)], fill=BONE_D, width=2)
    hx = X(home)
    if hx is not None:
        put_round(img, sprite("B", *dict(K.B["lamp11"])["amber"], 16), hx, y + 23, 12)
        glow(hx, y + 23, 14, AMB["mid"], 0.7)
    d = ImageDraw.Draw(img, "RGBA")
    d.polygon([(cx, y + 46), (cx - 7, y + 58), (cx + 7, y + 58)], fill=HAZ, outline=INK)
    i_cross(d)
    body(img, 1.0); verbs(img, W // 2, 952, "Pry bar", [("LMB", "Pry"), ("RMB", "Brace")]); hotbar(img)
    return lit(img)


# ---------------- sheets ----------------
def sheet(rows, names, title, crop_y=330):
    tw, th, gx, left = 600, 338, 16, 330
    zw, zh = 760, crop_y
    Wd = left + 5 * tw + 4 * gx + 40
    Hd = 110 + len(rows) * (th + 30) + 70 + zh + 60
    sh = Image.new("RGB", (Wd, Hd), (22, 24, 27))
    d = ImageDraw.Draw(sh)
    d.text((40, 28), title, font=fb(36), fill=BONE)
    for j, c in enumerate(("1  At the lever", "2  On the wall, hold low", "3  A stall", "Map", "Compass")):
        d.text((left + j * (tw + gx), 80), c, font=fb(24), fill=BONE_D)
    for i, (imgs, (n, sub)) in enumerate(zip(rows, names)):
        y = 110 + i * (th + 30)
        d.text((40, y + 120), n, font=fb(30), fill=BONE)
        d.text((40, y + 160), sub, font=fb(20), fill=BONE_D)
        for j, im in enumerate(imgs):
            sh.paste(im.resize((tw, th), Image.LANCZOS), (left + j * (tw + gx), y))
    y = 110 + len(rows) * (th + 30) + 20
    d.text((40, y), "1:1 at 1080p, the top centre at the lever (what you read from the walls):", font=fb(26), fill=BONE)
    for i, imgs in enumerate(rows):
        cr = imgs[0].crop((W // 2 - zw // 2, 0, W // 2 + zw // 2, zh))
        x = 40 + i * (zw + 40)
        sh.paste(cr, (x, y + 44))
        d.text((x, y + 48 + zh), names[i][0], font=fb(22), fill=BONE_D)
    return sh


def ornament_closeup():
    a = raw("A")
    box, org, s = K.A["push"]
    pc = a.crop((org[0], org[1], org[0] + 1480, org[1] + 334))
    fr = raw("D").crop((14, 14, 14 + 740, 14 + 270))
    hd = a.crop((60, 420, 380, 794))
    out = Image.new("RGB", (1560, 820), (22, 24, 27))
    d = ImageDraw.Draw(out)
    d.text((40, 20), "Ornament close-up (2x): the Ancients' marks only, cut into forged steel: four-bore rows, plus marks, timing ticks. No gothic, no gold.",
           font=fb(26), fill=BONE)
    out.paste(pc, (40, 70))
    out.paste(hd, (40, 430))
    out.paste(fr, (400, 450))
    d.text((400, 760), "above: push panel (dead state)   left: hold dial   here: map frame corner", font=fb(20), fill=BONE_D)
    return out


def snow_check(v3img_fn, v4img_fn):
    a, b = v3img_fn(), v4img_fn()
    sh = Image.new("RGB", (1920, 640), (22, 24, 27))
    d = ImageDraw.Draw(sh)
    d.text((40, 20), "Bright snow check, wall moment, hold at 0:07 (same frame, the scene lightened to a snow field)", font=fb(30), fill=BONE)
    for i, (im, lab) in enumerate(((a, "v03 D1 (flat)"), (b, "v04 painted kit"))):
        sh.paste(im.resize((900, 506), Image.LANCZOS), (40 + i * 940, 110))
        d.text((40 + i * 940, 70), lab, font=fb(26), fill=BONE_D)
    return sh


def _v3snow():
    img = snow_bg()
    d = ImageDraw.Draw(img, "RGBA")
    swarm(d, 60, 3, (560, 470, 1500, 640))
    V3.i_push(img, 0.58, "2:47", 101, 4, None); V3.i_hold(img, 0.16, "0:07", low=True)
    i_cross(d); V3.i_rounds(img); V3.i_body(img, 0.7)
    V3.i_verbs(img, W // 2, 952, "Pistol", [("LMB", "Shoot"), ("RMB", "Aim"), ("R", "Reload")]); V3.i_hotbar(img, 0)
    return img


if __name__ == "__main__":
    lab = ("1 lever", "2 wall", "3 stall", "4 map", "5 compass")
    v4 = [moment("lever"), moment("wall"), moment("stall"), map_frame(), compass_frame()]
    v3 = [V3.moment("I", w) for w in ("lever", "wall", "stall")] + [V3.map_frame("I"), V3.compass_frame("I")]
    sheet([v3, v4], [("v03 D1", "flat vector (sent back)"), ("v04 D1 painted", "Codex base, painted kit")],
          "UI look pass v04: D1 Instruments as a painted kit. Same layout and information as v03.").save(os.path.join(DST, "UI - Look v04 comparison sheet.png"))
    print("sheet ok")
    for im, n in zip(v4, lab):
        tag(im, f"Look v04  D1 painted kit (Codex base)  {n}").save(os.path.join(DST, f"UI - Look v04 D1 painted {n}.png"))
    ornament_closeup().save(os.path.join(DST, "UI - Look v04 ornament close-up.png"))
    snow_check(lambda: (new_glow(), V3.lit(_v3snow()))[1], lambda: moment("wall", base=snow_bg())).save(os.path.join(DST, "UI - Look v04 snow check.png"))
    print("ok")

