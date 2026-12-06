"""Revving on the REAL REV view (6 Dec, after the Lead's correction).
Base = the game capture reports/playtest/2026-12-04_08-03_third_8_rev_view.png (1920x888, game view of the editor).
The camera is the locked REV section view (gm-rev-camera-v2, f-cam-any-view); nothing here moves or redraws it.
The old HUD on the capture (top burn block, trays plate, LIT ring, the square rev panel) is painted out with a smooth fill
(a mockup step only; a HUD-off capture from the Coder would replace it).
Locks kept: rev gauge = big Lab-style gauge drawn ON SCREEN near the player (rev-gauge-hud): 270 deg, green shift window,
red over-rev band, 10 shift lights, gear number. Lever box needle stays HEAT (and is not visible in this view).
  A: two dials, rev (hero, above-right of the Master) + a small heat dial beside it.
  B: one combined instrument: the heat sub-dial sits in the rev gauge's open bottom quarter.
Run: python rev_real_v01.py -> reports/explore/ui/UI - Information audit v01 - revving *.png"""
import math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageEnhance, ImageChops
import look_v04 as L
from look_v04 import (DST, fd, fb, engr, INK, BONE, BONE_D, AMB, LAMPS, kit, raw, sprite, put_round, digits, verbs, nine,
                      plate_mask, stamp)
import look_v04_kit as K

ROOT = os.path.normpath(os.path.join(os.path.dirname(__file__), "..", ".."))
CAP = os.path.join(ROOT, "reports", "playtest", "2026-12-04_08-03_third_8_rev_view.png")
CW, CH = 1920, 888
OLD_HUD = [(660, 6, 1262, 238), (1438, 26, 1726, 148), (1726, 8, 1900, 184), (1132, 498, 1418, 788)]
MASTER = (1458, 660)                               # the Master on the capture (right edge, as the lock says)
G = L.V3.G


def paint_out(img, boxes, k=4, iters=1500):
    """smooth membrane fill of the old HUD boxes from their borders (Jacobi diffusion at 1/k size), plus a little grain."""
    a = np.asarray(img, np.float32)
    m = np.zeros(a.shape[:2], bool)
    for x0, y0, x1, y1 in boxes:
        m[y0:y1, x0:x1] = True
    h, w = a.shape[0] // k, a.shape[1] // k
    sm = np.asarray(img.resize((w, h), Image.BOX), np.float32).copy()
    mm = np.asarray(Image.fromarray(m.astype(np.uint8) * 255).resize((w, h), Image.NEAREST)) > 0
    mm = np.asarray(Image.fromarray(mm.astype(np.uint8) * 255).filter(ImageFilter.MaxFilter(3))) > 0
    sm[mm] = sm[~mm].mean(0)
    for _ in range(iters):
        p = np.pad(sm, ((1, 1), (1, 1), (0, 0)), mode="edge")
        avg = (p[:-2, 1:-1] + p[2:, 1:-1] + p[1:-1, :-2] + p[1:-1, 2:]) / 4
        sm[mm] = avg[mm]
    up = np.asarray(Image.fromarray(np.clip(sm, 0, 255).astype(np.uint8)).resize((a.shape[1], a.shape[0]), Image.BICUBIC), np.float32)
    out = a.copy()
    out[m] = up[m]
    rng = np.random.default_rng(3)
    out[m] += rng.normal(0, 2.0, (m.sum(), 3))
    res = Image.fromarray(np.clip(out, 0, 255).astype(np.uint8))
    soft = Image.fromarray(m.astype(np.uint8) * 255).filter(ImageFilter.GaussianBlur(3))
    return Image.composite(res, img, soft)


def tint(spr, kind):
    r, g, b = spr.split()
    if kind == "green":
        return Image.merge("RGB", (ImageEnhance.Brightness(g).enhance(0.55), r, ImageEnhance.Brightness(b).enhance(0.8)))
    if kind == "blue":
        return Image.merge("RGB", (b, ImageEnhance.Brightness(g).enhance(0.8), r))
    return spr


def steel_disc(img, cx, cy, r, rivets=12):
    """a forged round housing in the v04 painted steel, bevelled, steel rivets (R1)."""
    st = raw("A").crop((480, 470, 1320, 540)).resize((2 * r + 8, 2 * r + 8), Image.BICUBIC)
    st = ImageEnhance.Brightness(st).enhance(1.0)
    m = Image.new("L", st.size, 0)
    ImageDraw.Draw(m).ellipse([4, 4, 2 * r + 4, 2 * r + 4], fill=255)
    sh = Image.new("L", (CW, CH), 0)
    ImageDraw.Draw(sh).ellipse([cx - r + 8, cy - r + 12, cx + r + 8, cy + r + 12], fill=150)
    img.paste((0, 0, 0), (0, 0), sh.filter(ImageFilter.GaussianBlur(14)))
    img.paste(st, (cx - r - 4, cy - r - 4), m.filter(ImageFilter.GaussianBlur(0.8)))
    d = ImageDraw.Draw(img, "RGBA")
    d.arc([cx - r, cy - r, cx + r, cy + r], 180, 300, fill=(190, 194, 200, 200), width=3)
    d.arc([cx - r, cy - r, cx + r, cy + r], 0, 120, fill=(10, 11, 13, 220), width=4)
    for i in range(rivets):
        a = math.radians(i * 360 / rivets + 15)
        x, y = cx + (r - 15) * math.cos(a), cy + (r - 15) * math.sin(a)
        d.ellipse([x - 6, y - 6, x + 6, y + 6], fill=(21, 23, 26))
        d.ellipse([x - 5, y - 5, x + 5, y + 5], fill=(142, 145, 153))
        d.ellipse([x - 3, y - 4, x, y - 1], fill=(180, 183, 190))


def glass(img, cx, cy, r, a0=None, a1=None):
    d = ImageDraw.Draw(img, "RGBA")
    d.ellipse([cx - r - 5, cy - r - 5, cx + r + 5, cy + r + 5], fill=(46, 48, 52), outline=(120, 124, 130), width=2)
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=(13, 14, 17))
    d.chord([cx - r, cy - r, cx + r, cy + r], 200, 265, fill=(255, 255, 255, 12))


def arc(d, cx, cy, r, t0, t1, col, w, A):
    d.arc([cx - r, cy - r, cx + r, cy + r], A(t0), A(t1), fill=col, width=w)


def rev_gauge(img, cx, cy, R, st, combined=False):
    """the hero: Lab-style 270 deg tach in the painted D1 material. st: rev, win, gear, lights, ship."""
    A = lambda t: 135 + 270 * t                           # PIL degrees, clockwise from 3 o'clock (= the Lab's 0.75 pi..2.25 pi)
    steel_disc(img, cx, cy, R + 34, rivets=14)
    glass(img, cx, cy, R)
    d = ImageDraw.Draw(img, "RGBA")
    rr = R - 16
    arc(d, cx, cy, rr, 0, 1, (37, 42, 49), 14, A)                                          # the sunk track
    w0, w1 = st["win"]
    arc(d, cx, cy, rr, w0, w1, (70, 150, 100), 14, A)                                      # green shift window (lock)
    c = (w0 + w1) / 2
    arc(d, cx, cy, rr, c - 0.012, c + 0.012, (150, 236, 170), 18, A)                       # perfect core
    arc(d, cx, cy, rr, 0.95, 1.0, (200, 40, 30), 14, A)                                    # over-rev: danger red only
    for t in np.linspace(w0, w1, 4):
        a = math.radians(A(t))
        L.glow(cx + rr * math.cos(a), cy + rr * math.sin(a), 18, (60, 160, 90), 0.6)
    for i in range(41):
        t = i / 40
        a = math.radians(A(t))
        ln = 24 if i % 4 == 0 else 11
        col = BONE if t < 0.95 else (255, 200, 186)
        r0 = rr - 14
        d.line([(cx + r0 * math.cos(a), cy + r0 * math.sin(a)), (cx + (r0 - ln) * math.cos(a), cy + (r0 - ln) * math.sin(a))],
               fill=col, width=4 if i % 4 == 0 else 2)
    f = fd(int(R * 0.15), 800)
    for i, n in enumerate(range(0, 21, 4)):
        t = n / 20
        a = math.radians(A(t))
        rt = rr - 58
        d.text((cx + rt * math.cos(a), cy + rt * math.sin(a)), str(n), font=f, fill=ENGR, anchor="mm")
    # shift lights: 10 lamps in an arc over the top of the dial (lock: green x6, yellow, blue in the window)
    kinds = ["green"] * 6 + ["amber"] + ["blue"] * 3
    for i in range(10):
        t = (i + 0.5) / 10
        a = math.radians(225 + 90 * t)
        lx, ly = cx + (R + 64) * math.cos(a), cy + (R + 64) * math.sin(a)
        on = i < st["lights"]
        base = sprite("B", *dict(K.B["lamp13"])["amber" if on else "dead_amber"], 18)
        spr = tint(base, kinds[i]).resize((44, 44), Image.LANCZOS)
        put_round(img, spr, lx, ly, 19)
        if on:
            gc = {"green": (60, 200, 100), "amber": (240, 190, 40), "blue": (70, 140, 255)}[kinds[i]]
            L.glow(lx, ly, 26, gc, 0.8)
    d = ImageDraw.Draw(img, "RGBA")
    # gear number on a drum under the pivot (lock: the big gear number)
    gy = cy + (R * 0.30 if not combined else -R * 0.40)
    d.rounded_rectangle([cx - 30, gy - 30, cx + 30, gy + 30], 4, fill=(110, 84, 46), outline=INK, width=3)
    d.rectangle([cx - 22, gy - 22, cx + 22, gy + 22], fill=(10, 10, 12))
    digits(d, cx, gy - 20, str(st["gear"]), ch=40, cw=28, anchor="m")
    # needle (no smoothing in game), shadow first
    a = math.radians(A(st["rev"]))
    tip = (cx + (rr - 4) * math.cos(a), cy + (rr - 4) * math.sin(a))
    d.line([(cx + 5, cy + 7), (tip[0] + 5, tip[1] + 7)], fill=(0, 0, 0, 150), width=8)
    d.line([(cx, cy), tip], fill=(240, 138, 62), width=6)                                    # the Lab's accent needle
    d.line([(cx, cy), (cx - 40 * math.cos(a), cy - 40 * math.sin(a))], fill=(200, 120, 60), width=9)
    L.glow_line([(cx, cy), tip], 4, (240, 138, 62), 0.35)
    put_round(img, sprite("B", *K.B["ring_amber"], 56).resize((70, 70), Image.LANCZOS), cx, cy, 12, r_out=33, frac=st["ship"])
    d = ImageDraw.Draw(img, "RGBA")
    d.ellipse([cx - 16, cy - 16, cx + 16, cy + 16], fill=(122, 94, 52), outline=INK, width=3)
    d.ellipse([cx - 9, cy - 11, cx + 1, cy - 3], fill=(214, 182, 120))
    return A


ENGR = (214, 206, 186)


def heat_dial(img, cx, cy, r, heat, red0=0.80, safe=0.75, coal=0.55, sub=False):
    """heat, the same reading as the lever box needle: bone scale, amber to safe, red (danger) from red0 to the wall."""
    d = ImageDraw.Draw(img, "RGBA")
    if not sub:
        steel_disc(img, cx, cy, r + 26, rivets=8)
        glass(img, cx, cy, r)
        d = ImageDraw.Draw(img, "RGBA")
    A = lambda t: 180 + 180 * t
    rr = r - 10
    d.arc([cx - rr, cy - rr, cx + rr, cy + rr], A(0), A(safe), fill=(110, 80, 30), width=10)
    d.arc([cx - rr, cy - rr, cx + rr, cy + rr], A(red0), A(1), fill=(200, 40, 30), width=10)
    for i in range(21):
        t = i / 20
        a = math.radians(A(t))
        ln = 14 if i % 5 == 0 else 7
        d.line([(cx + (rr - 8) * math.cos(a), cy + (rr - 8) * math.sin(a)), (cx + (rr - 8 - ln) * math.cos(a), cy + (rr - 8 - ln) * math.sin(a))],
               fill=BONE if t < red0 else (255, 200, 186), width=3 if i % 5 == 0 else 2)
    if heat >= red0:
        L.glow(cx + rr * math.cos(math.radians(A(0.9))), cy + rr * math.sin(math.radians(A(0.9))), 24, (230, 60, 40), 0.7)
    a = math.radians(A(heat))
    tip = (cx + (rr - 6) * math.cos(a), cy + (rr - 6) * math.sin(a))
    d.line([(cx + 3, cy + 4), (tip[0] + 3, tip[1] + 4)], fill=(0, 0, 0, 150), width=6)
    d.line([(cx, cy), tip], fill=(236, 228, 206), width=5)
    d.ellipse([cx - 10, cy - 10, cx + 10, cy + 10], fill=(122, 94, 52), outline=INK, width=2)
    engr(d, (cx, cy + r * 0.34), "HEAT", int(r * 0.2), anchor="mm")
    # coal: a short sight-glass arc under the scale (how long the burn lasts)
    cr = r * 0.52
    d.arc([cx - cr, cy - cr, cx + cr, cy + cr], 200, 340, fill=(30, 31, 35), width=7)
    d.arc([cx - cr, cy - cr, cx + cr, cy + cr], 200, 200 + 140 * coal, fill=AMB["mid"], width=5)


def keys_line(img, y):
    verbs(img, 960, y, "Lever", [("Q hold", "Rev"), ("E", "Shift"), ("F hold", "Ship"), ("V", "Vent")])


def bars_drum(img, x, y, n, hot):
    """B items under the gauge: bars if shipped now, and the hot time left. Small, quiet."""
    d = ImageDraw.Draw(img, "RGBA")
    for i, (lab, s, w) in enumerate((("BARS", n, 70), ("HOT", hot, 98))):
        xx = x + i * 128
        d.rounded_rectangle([xx - 6, y - 6, xx + w + 6, y + 44], 4, fill=(110, 84, 46), outline=INK, width=2)
        d.rectangle([xx, y, xx + w, y + 38], fill=(10, 10, 12))
        digits(d, xx + w // 2, y + 4, s, ch=30, cw=20, anchor="m")
        engr(d, (xx + w / 2, y + 62), lab, 17, anchor="mm")


def lit(img):
    g = G["layer"]
    a = g.filter(ImageFilter.GaussianBlur(18))
    b = g.filter(ImageFilter.GaussianBlur(5))
    return ImageChops.add(ImageChops.add(img, a.point(lambda v: int(v * 0.55))), b.point(lambda v: int(v * 0.35)))


ST = dict(rev=0.83, win=(0.78, 0.88), gear=3, lights=8, ship=0.0, heat=0.71, coal=0.55, bars="3", hot="2:10")
REV_C, REV_R = (1650, 318), 168                     # above-right of the Master, on the dark sky; clear of pistons + flywheel


def frame(opt, clean):
    img = clean.copy()
    G["layer"] = Image.new("RGB", (CW, CH), 0)
    cx, cy = REV_C
    rev_gauge(img, cx, cy, REV_R, ST, combined=(opt == "B"))
    if opt == "A":
        heat_dial(img, 1330, 196, 92, ST["heat"], coal=ST["coal"])
        bars_drum(img, cx - 113, cy + REV_R + 58, ST["bars"], ST["hot"])
    else:
        hx, hy = cx, int(cy + REV_R * 0.76)
        d = ImageDraw.Draw(img, "RGBA")
        d.ellipse([hx - 60, hy - 60, hx + 60, hy + 60], fill=(46, 48, 52), outline=(120, 124, 130), width=2)
        d.ellipse([hx - 55, hy - 55, hx + 55, hy + 55], fill=(13, 14, 17))
        heat_dial(img, hx, hy + 12, 52, ST["heat"], coal=ST["coal"], sub=True)
        bars_drum(img, cx - 113, cy + REV_R + 58, ST["bars"], ST["hot"])
    keys_line(img, CH - 58)
    return lit(img)


def label(img, s):
    d = ImageDraw.Draw(img, "RGBA")
    d.rectangle([0, 0, d.textlength(s, font=fb(18)) + 20, 30], fill=(0, 0, 0, 180))
    d.text((10, 5), s, font=fb(18), fill=BONE)
    return img


def marks(img):
    """show what the gauges must stay clear of: the pistons and the Master (dashed boxes)."""
    d = ImageDraw.Draw(img, "RGBA")
    for box, s in (((230, 150, 1080, 860), "pistons + crank: keep clear"), ((1400, 590, 1520, 730), "Master")):
        x0, y0, x1, y1 = box
        for x in range(x0, x1, 24):
            d.line([(x, y0), (x + 12, y0)], fill=(255, 255, 255, 150), width=2)
            d.line([(x, y1), (x + 12, y1)], fill=(255, 255, 255, 150), width=2)
        for y in range(y0, y1, 24):
            d.line([(x0, y), (x0, y + 12)], fill=(255, 255, 255, 150), width=2)
            d.line([(x1, y), (x1, y + 12)], fill=(255, 255, 255, 150), width=2)
        d.text((x0 + 8, y1 - 26), s, font=fb(18), fill=(255, 255, 255, 200))
    return img


def sheet(now, a, b, ca, cb):
    sh = Image.new("RGB", (3 * 620 + 160, 1170), (22, 24, 27))
    d = ImageDraw.Draw(sh)
    d.text((40, 20), "Revving, on the real REV view (locked camera, game capture 4 Dec). The rev gauge is the hero; heat: two dials (A) or one combined (B).",
           font=fb(26), fill=BONE)
    tw = 620
    th = int(CH * tw / CW)
    for i, (im, lab, col) in enumerate(((now, "NOW (game capture)", BONE_D), (a, "A. Two dials: rev hero + heat beside it", (242, 178, 38)),
                                        (b, "B. One gauge: heat sub-dial in the rev gauge's open quarter", BONE_D))):
        x = 40 + i * (tw + 40)
        sh.paste(im.resize((tw, th), Image.LANCZOS), (x, 100))
        d.text((x, 68), lab, font=fb(21), fill=col)
    y = 100 + th + 40
    d.text((40, y), "1:1 at the capture's size (1920x888), the gauge area:", font=fb(21), fill=BONE)
    for i, cr in enumerate((ca, cb)):
        sh.paste(cr, (40 + i * (cr.width + 40), y + 36))
        d.text((40 + i * (cr.width + 40), y + 40 + cr.height), ("A two dials" if i == 0 else "B combined"), font=fb(20), fill=BONE_D)
    return sh


if __name__ == "__main__":
    now = Image.open(CAP).convert("RGB")
    clean = paint_out(now, OLD_HUD)
    a = frame("A", clean)
    b = frame("B", clean)
    ca = a.crop((1140, 0, 1920, 640))
    cb = b.crop((1140, 0, 1920, 640))
    out = lambda s: os.path.join(DST, f"UI - Information audit v01 - revving {s}.png")
    sheet(now, a, b, ca, cb).save(out("sheet"))
    label(a.copy(), "Revving LEAN A: two dials (rev hero + heat). Real REV view, old HUD painted out").save(out("A two dials"))
    label(b.copy(), "Revving LEAN B: one combined gauge. Real REV view, old HUD painted out").save(out("B combined"))
    label(marks(clean.copy()), "The real REV view with the old HUD painted out: what the gauges must not cover").save(out("clear zones"))
    print("ok")
