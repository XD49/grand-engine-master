"""Look pass v04 add-on (6 Dec): the revving gauge as the iconic centre of the screen.
Director: "reving UI need to be iconic. The gauge is the center point and fit with the camera angle."
Idea: at the lever the HUD does not draw a second dial. The lever box's own rev dial IS the hero gauge: the live state
(needle, lit red band, 8 shift lamps, the Turnover sight-glass, drum counters, the hold ring as the hub boss) is drawn ON
the box face, in the lever camera's perspective, with the painted v04 material. The top plate steps back to a slim strip.
  A: no camera change (the locked B framing).  B: option, the lever camera pushed in ~1.3x so the dial is the centre.
Run: python look_v04_rev.py  ->  reports/explore/ui/UI - Look v04 revving *.png"""
import math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageEnhance
import look_v04 as L
from look_v04 import (W, H, bg, LEVER, DST, tag, fd, fb, engr, glow, new_glow, lit, INK, BONE, BONE_D, ENG, AMB, LAMPS,
                      kit, raw, sprite, put_round, digits, roll_shade, verbs, hotbar, plate_mask)
import look_v04_kit as K

FW, FH = 1000, 700
F_RIV = [(30, 30), (970, 30), (970, 670), (30, 670)]
S_RIV = [(725, 425), (1252, 445), (1237, 830), (652, 775)]        # the box face rivets in the lever camera (1080p)
S_MARK = {"hub": (947, 670), "left": (755, 660), "right": (1150, 685), "top": (960, 492),
          "lamps": [(870, 462), (1045, 462)], "glass": [(700, 475), (750, 665)],
          "drumL": [(675, 695), (785, 750)], "drumR": [(1097, 725), (1228, 785)]}


def homog(src, dst):
    A = []
    for (x, y), (u, v) in zip(src, dst):
        A += [[x, y, 1, 0, 0, 0, -u * x, -u * y, -u], [0, 0, 0, x, y, 1, -v * x, -v * y, -v]]
    _, _, vt = np.linalg.svd(np.array(A, float))
    return (vt[-1] / vt[-1][-1]).reshape(3, 3)


def ap(Hm, p):
    x, y, w = Hm @ np.array([p[0], p[1], 1.0])
    return x / w, y / w


def face(state):
    """the box face drawn front-on (FW x FH) in the painted v04 material, live state on it."""
    new_glow()
    G0 = L.V3.G["layer"]
    L.V3.G["layer"] = Image.new("RGB", (FW, FH), 0)
    Hinv = homog(S_RIV, F_RIV)
    M = {k: (ap(Hinv, v) if isinstance(v, tuple) else [ap(Hinv, p) for p in v]) for k, v in S_MARK.items()}
    # material: painted forged steel from kit A (the stall plate body), stretched to the face
    st = raw("A").crop((480, 470, 1320, 540)).resize((FW, FH), Image.BICUBIC)
    st = ImageEnhance.Brightness(st).enhance(1.05)
    f = st.copy()
    d = ImageDraw.Draw(f, "RGBA")
    d.rectangle([0, 0, FW - 1, FH - 1], outline=(150, 154, 160), width=4)
    d.line([(4, FH - 4), (FW - 4, FH - 4), (FW - 4, 4)], fill=(30, 32, 36), width=6)
    for (x, y) in F_RIV:
        d.ellipse([x - 11, y - 11, x + 11, y + 11], fill=(28, 30, 34))
        d.ellipse([x - 9, y - 9, x + 9, y + 9], fill=(104, 106, 112))
        d.ellipse([x - 6, y - 6, x, y], fill=(190, 192, 196))
    # the rev dial: dark glass, bone ticks, the redline arc lit when the needle is in it
    hx, hy = M["hub"]
    r = (abs(M["right"][0] - M["left"][0]) / 2 + (hy - M["top"][1])) / 2
    d.pieslice([hx - r - 26, hy - r - 26, hx + r + 26, hy + r + 26], 180, 360, fill=(40, 42, 46))
    d.arc([hx - r - 24, hy - r - 24, hx + r + 24, hy + r + 24], 180, 360, fill=(150, 154, 160), width=3)
    d.pieslice([hx - r, hy - r, hx + r, hy + r], 180, 360, fill=(14, 15, 18))
    d.chord([hx - r, hy - r, hx + r, hy + r], 200, 250, fill=(255, 255, 255, 10))       # glass sheen
    red0 = 0.78
    rc = LAMPS["red"]
    hot = state["rev"] >= red0
    d.arc([hx - r + 6, hy - r + 6, hx + r - 6, hy + r - 6], 180 + 180 * red0, 360, fill=rc["mid"] if hot else (90, 26, 20), width=26)
    if hot:
        d.arc([hx - r + 14, hy - r + 14, hx + r - 14, hy + r - 14], 180 + 180 * red0, 360, fill=rc["hot"], width=6)
        for t in np.linspace(red0, 1, 6):
            a = math.radians(180 + 180 * t)
            glow(hx + (r - 18) * math.cos(a), hy + (r - 18) * math.sin(a), 30, rc["mid"], 0.7)
    for i in range(41):
        t = i / 40
        a = math.radians(180 + 180 * t)
        L1 = 34 if i % 5 == 0 else 16
        c = BONE if t < red0 else (255, 214, 196)
        d.line([(hx + (r - 34) * math.cos(a), hy + (r - 34) * math.sin(a)), (hx + (r - 34 - L1) * math.cos(a), hy + (r - 34 - L1) * math.sin(a))],
               fill=c, width=6 if i % 5 == 0 else 3)
    # timing-mark band (the Ancients' script) round the outside, one tall arrow at the redline
    for i in range(61):
        t = i / 60
        a = math.radians(180 + 180 * t)
        d.line([(hx + (r + 30) * math.cos(a), hy + (r + 30) * math.sin(a)), (hx + (r + 38) * math.cos(a), hy + (r + 38) * math.sin(a))], fill=(20, 21, 24), width=2)
    a = math.radians(180 + 180 * red0)
    d.polygon([(hx + (r + 30) * math.cos(a), hy + (r + 30) * math.sin(a)), (hx + (r + 52) * math.cos(a - 0.03), hy + (r + 52) * math.sin(a - 0.03)),
               (hx + (r + 52) * math.cos(a + 0.03), hy + (r + 52) * math.sin(a + 0.03))], fill=(20, 21, 24))
    # needle
    a = math.radians(180 + 180 * state["rev"])
    tip = (hx + (r - 20) * math.cos(a), hy + (r - 20) * math.sin(a))
    d.line([(hx + 6, hy + 8), (tip[0] + 6, tip[1] + 8)], fill=(0, 0, 0, 150), width=12)
    d.line([(hx, hy), tip], fill=(240, 232, 210), width=9)
    d.line([(hx, hy), (hx - 60 * math.cos(a), hy - 60 * math.sin(a))], fill=(200, 192, 170), width=12)
    # the hold ring = the hub boss (full while you rev)
    hr = 62
    put_round(f, sprite("B", *K.B["ring_amber"], 56).resize((2 * hr + 12, 2 * hr + 12), Image.LANCZOS), hx, hy, int(hr * 0.62),
              r_out=hr, frac=state["hold"])
    if state["hold"] > 0:
        glow(hx, hy - hr * 0.7, 36, AMB["mid"], 0.5)
    d = ImageDraw.Draw(f, "RGBA")
    d.ellipse([hx - 26, hy - 26, hx + 26, hy + 26], fill=(122, 94, 52), outline=INK, width=3)
    d.ellipse([hx - 14, hy - 18, hx + 2, hy - 4], fill=(214, 182, 120))
    # 8 shift lamps in an arc over the dial
    for i in range(8):
        t = (i + 0.5) / 8
        a = math.radians(180 + 44 + 92 * t)
        lx, ly = hx + (r + 92) * math.cos(a), hy + (r + 92) * math.sin(a)
        stt = ("amber" if i < 4 else "red") if i < state["step"] else None
        key = stt or ("dead_amber" if i < 4 else "dead_red")
        put_round(f, sprite("B", *dict(K.B["lamp13"])[key], 18).resize((64, 64), Image.LANCZOS), lx, ly, 29)
        if stt:
            glow(lx, ly, 40, LAMPS[stt]["mid"], 0.8)
    # Turnover sight-glass (upright) on the left
    (gx0, gy0), (gx1, gy1) = M["glass"]
    gx0, gx1 = min(gx0, gx1), max(gx0, gx1)
    gy0, gy1 = min(gy0, gy1), max(gy0, gy1)
    tb = kit("B").crop(K.B["tube"]).rotate(90, expand=True).resize((int(gx1 - gx0), int(gy1 - gy0)), Image.LANCZOS)
    empty = ImageEnhance.Brightness(tb).enhance(0.12)
    f.paste(empty, (int(gx0), int(gy0)))
    lv = int((gy1 - gy0 - 30) * state["fill"]) + 15
    f.paste(tb.crop((0, tb.height - lv, tb.width, tb.height)), (int(gx0), int(gy1) - lv))
    glow((gx0 + gx1) / 2, gy1 - lv / 2, 40, AMB["mid"], 0.4)
    d = ImageDraw.Draw(f, "RGBA")
    # drum counters: time to go (left), the multiplier (right)
    for key, s in (("drumL", state["est"]), ("drumR", state["mult"])):
        (x0, y0), (x1, y1) = M[key]
        x0, x1, y0, y1 = min(x0, x1), max(x0, x1), min(y0, y1), max(y0, y1)
        d.rectangle([x0 - 8, y0 - 8, x1 + 8, y1 + 8], fill=(128, 98, 50), outline=INK, width=3)
        d.rectangle([x0, y0, x1, y1], fill=(10, 10, 12))
        ch = int(y1 - y0 - 8)
        n = len(s)
        cw = int((x1 - x0 - 12) / max(1, sum(0.45 if c in ":." else 1 for c in s)))
        L.V3.drum(d, x0 + 3, y0 + 4, s, ch=ch, cw=cw)
    g = L.V3.G["layer"]
    L.V3.G["layer"] = G0
    return f, g


def warp(scr, f, g, riv):
    Hs = homog(riv, F_RIV)                          # screen -> face, what PIL wants
    co = (Hs / Hs[2, 2]).flatten()[:8]
    fw = f.transform((W, H), Image.PERSPECTIVE, tuple(co), Image.BICUBIC)
    gw = g.transform((W, H), Image.PERSPECTIVE, tuple(co), Image.BICUBIC)
    m = Image.new("L", (FW, FH), 255).transform((W, H), Image.PERSPECTIVE, tuple(co), Image.BICUBIC).filter(ImageFilter.GaussianBlur(0.8))
    scr.paste(fw, (0, 0), m)
    return gw


def slim_top(img, est, rate):
    """the top plate steps back while you rev: a slim painted strip, RATE only (the box carries the rest)."""
    p = kit("C").crop(K.C["toast"])
    p = L.nine(p, 360, 46, 30)
    x0 = W // 2 - 180
    img.paste(p, (x0, 12), plate_mask(p.size, (0, 0, p.width - 1, p.height - 1), 8))
    d = ImageDraw.Draw(img, "RGBA")
    engr(d, (x0 + 18, 35), "RATE", 17, col=BONE_D, anchor="lm")
    digits(d, x0 + 92, 20, f"{rate:03d}", ch=28, cw=19)
    engr(d, (x0 + 172, 35), "%", 18, col=BONE_D, anchor="lm")
    engr(d, (x0 + 342, 35), est + " to go", 18, anchor="rm")


STATE = dict(rev=0.86, step=4, hold=1.0, fill=0.31, est="4:08", mult="x1.4")


def frame(push_in=1.0):
    img = bg(*LEVER)
    riv = S_RIV
    if push_in != 1.0:                               # option B: the lever camera pushed in on the dial
        cx, cy = 950, 610
        cw, chh = W / push_in, H / push_in
        box = (int(cx - cw / 2), int(cy - chh / 2), int(cx + cw / 2), int(cy + chh / 2))
        img = img.crop(box).resize((W, H), Image.LANCZOS)
        riv = [((x - box[0]) * W / (box[2] - box[0]), (y - box[1]) * H / (box[3] - box[1])) for x, y in riv]
    f, g = face(STATE)
    gw = warp(img, f, g, riv)
    new_glow()
    L.V3.G["layer"] = gw
    slim_top(img, STATE["est"], 104)
    verbs(img, W // 2, 952, "Lever", [("LMB hold", "Rev"), ("E", "Shift up"), ("Esc", "Let go")])
    hotbar(img)
    return lit(img), riv


def sheet(cur, a, b, ca, cb):
    sh = Image.new("RGB", (2*960 + 120, 120 + 3 * 0 + 560 + 60 + 520 + 40), (22, 24, 27))
    d = ImageDraw.Draw(sh)
    d.text((40, 24), "Revving at the lever: the rev gauge is the hero. The HUD lives ON the lever box's own dial, in the camera's perspective.",
           font=fb(32), fill=BONE)
    for i, (im, lab) in enumerate(((a, "A. On the box, locked B framing (no camera change)  - my pick"), (b, "B. Option: lever camera pushed in ~1.3x on the dial"))):
        x = 40 + i * 1000
        sh.paste(im.resize((960, 540), Image.LANCZOS), (x, 110))
        d.text((x, 76), lab, font=fb(24), fill=(242, 178, 38) if i == 0 else BONE_D)
    y = 110 + 540 + 30
    d.text((40, y), "1:1 at 1080p, the gauge:", font=fb(24), fill=BONE)
    for i, cr in enumerate((ca, cb)):
        sh.paste(cr, (40 + i * 1000, y + 40))
    small = cur.resize((480, 270), Image.LANCZOS)
    return sh


if __name__ == "__main__":
    a, ra = frame(1.0)
    b, rb = frame(1.3)
    ca = a.crop((560, 360, 1520, 880))
    cb = b.crop((480, 300, 1440, 820))
    cur = L.moment("lever")
    sheet(cur, a, b, ca, cb).save(os.path.join(DST, "UI - Look v04 revving hero sheet.png"))
    tag(a, "Look v04  revving, at the lever  A: on the box, locked framing").save(os.path.join(DST, "UI - Look v04 revving A on the box.png"))
    tag(b, "Look v04  revving, at the lever  B: option, camera pushed in 1.3x").save(os.path.join(DST, "UI - Look v04 revving B push-in.png"))
    # the v04 comparison sheet gets the revving frame as its own row (only once: base sheet is 1306 px tall)
    cp = os.path.join(DST, "UI - Look v04 comparison sheet.png")
    cs = Image.open(cp).convert("RGB")
    if cs.height == 1306:
        row = 560
        ns = Image.new("RGB", (cs.width, cs.height + row), (22, 24, 27))
        ns.paste(cs, (0, 0))
        d = ImageDraw.Draw(ns)
        y = cs.height + 20
        d.text((40, y), "Revving, at the lever (director's note): the box's own dial is the hero gauge.", font=fb(26), fill=(242, 178, 38))
        d.text((40, y + 40), "A, locked framing. 1:1 gauge crop on the right. Option B (camera push-in) on the revving sheet.", font=fb(20), fill=BONE_D)
        ns.paste(a.resize((800, 450), Image.LANCZOS), (40, y + 80))
        ns.paste(ca.crop((0, 35, 960, 485)), (880, y + 80))          # 1:1
        ns.save(cp)
    print("ok")
