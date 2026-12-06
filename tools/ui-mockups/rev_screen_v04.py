"""Revving screen v04 (6 Dec, director on ui-rev-screen-v03: "taller band", one height, split in 3, camera may move a little).
Camera mock: the clean REV plate shifted UP by LIFT px (= the camera pitched down ~8 deg at an assumed 60 deg vertical FOV),
so the band (BAND_H tall) sits under the engine's moving parts. Band: left = wave with firing dots, middle = map radar
(tilted wireframe, as Map scope v01), right = T1 rev trace or T2 shift timing.
Run: python rev_screen_v04.py -> reports/explore/ui/UI - Revving screen v04 - *.png"""
import math, os, random
from PIL import Image, ImageDraw
import rev_screen_v02 as V
import rev_screen_v03 as S3
from rev_screen_v03 import PH, iron_frame, glow, faint_grid, wave
from look_v04 import DST

W, H = V.W, V.H
LIFT = 140                       # px the picture moves up (14.6 % of the frame height)
BAND_H = 124                     # about 3x the v03 strip (38 px)
BY0 = H - BAND_H - 4
BX0, BX1 = 262, 1560
GAP = 22
SEC = [(BX0 + i * ((BX1 - BX0 + GAP) / 3), BY0, BX0 + i * ((BX1 - BX0 + GAP) / 3) + (BX1 - BX0 - 2 * GAP) / 3, H - 6) for i in range(3)]


def lifted_plate():
    src = Image.open(V.PLATE).convert("RGBA")
    out = Image.new("RGBA", (W, H))
    out.paste(src.crop((0, 0, W, 1)).resize((W, LIFT)), (0, 0))           # new sky at the top: the plate's own top row
    out.paste(src, (0, -LIFT))
    out.paste(src.crop((0, H - 1, W, H)).resize((W, LIFT)), (0, H - LIFT))  # below the old frame: the floor row stretched
    return out


def map_radar(d, box, sweep=0.6):
    """the map radar in a wide section: tilted wireframe ground, the Engine in a plus, dashed warm ring, raid pack + heading."""
    x0, y0, x1, y1 = box
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2 + 4
    rx, ry = (x1 - x0) / 2 - 10, (y1 - y0) / 2 - 8
    rnd = random.Random(4)
    hills = [(rnd.uniform(-1, 1), rnd.uniform(-1, 1), rnd.uniform(0.15, 0.35), rnd.uniform(0.2, 0.6)) for _ in range(9)]
    hgt = lambda u, v: sum(a * math.exp(-((u - x) ** 2 + (v - y) ** 2) / (2 * s * s)) for x, y, s, a in hills)
    proj = lambda u, v: (cx + u * rx, cy + v * ry - hgt(u, v) * 26)
    inside = lambda p: x0 + 4 < p[0] < x1 - 4 and y0 + 4 < p[1] < y1 - 4
    N = 22
    for i in range(N + 1):
        for line in ([(-1 + 2 * j / N, -1 + 2 * i / N) for j in range(N + 1)], [(-1 + 2 * i / N, -1 + 2 * j / N) for j in range(N + 1)]):
            pts = [proj(u, v) for u, v in line]
            for p, q in zip(pts, pts[1:]):
                if inside(p) and inside(q):
                    d.line([p, q], fill=PH + (80,), width=1)
    pts = [proj(0.4 * math.cos(t), 0.4 * math.sin(t)) for t in [k * math.pi / 40 for k in range(81)]]
    for k in range(0, 80, 2):
        d.line([pts[k], pts[k + 1]], fill=PH + (220,), width=2)
    ex, ey = proj(0, 0)
    for k in range(4):
        a = math.radians(k * 90)
        x, y = ex + 9 * math.cos(a), ey + 6 * math.sin(a)
        d.rectangle([x - 3, y - 3, x + 3, y + 3], fill=PH + (255,))
    for t in range(30):                                       # sweep: a line turning on the ground ellipse, fading tail
        a = (sweep * 2 * math.pi) - t * 0.03
        p = proj(math.cos(a) * 0.98, math.sin(a) * 0.98)
        d.line([(ex, ey), p], fill=PH + (int(120 * (1 - t / 30)),), width=2)
    for u, v in ((-0.78, -0.55), (-0.7, -0.68), (-0.86, -0.45), (-0.64, -0.5)):
        x, y = proj(u, v)
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=PH + (255,))
    p0, p1 = proj(-0.6, -0.45), proj(-0.34, -0.24)
    for k in range(6):
        t0, t1 = k / 6, (k + 0.5) / 6
        d.line([(p0[0] + (p1[0] - p0[0]) * t0, p0[1] + (p1[1] - p0[1]) * t0), (p0[0] + (p1[0] - p0[0]) * t1, p0[1] + (p1[1] - p0[1]) * t1)],
               fill=PH + (230,), width=2)
    d.polygon([(x0 + 6, y0 + 6), (x0 + 22, y0 + 10), (x0 + 10, y0 + 22)], fill=PH + (255,))   # raid side mark (north-west corner)


def rev_trace(d, box):
    """T1: the last 20 s of revs like a chart recorder; the green window as a faint lane; a tall mark per shift, bright = good."""
    x0, y0, x1, y1 = box
    lane0, lane1 = y0 + 20, y0 + 34
    d.rectangle([x0 + 4, lane0, x1 - 4, lane1], fill=PH + (40,))
    pts, x, rev, shifts = [], x0 + 6, 0.25, []
    while x < x1 - 6:
        rev += 0.011
        if rev > 0.80 + 0.08 * math.sin(x * 0.07):
            shifts.append((x, rev)); rev = 0.35
        pts.append((x, y1 - 8 - (y1 - y0 - 16) * rev)); x += 3
    d.line(pts, fill=PH + (255,), width=2)
    for sx, r in shifts:
        good = 0.76 <= r <= 0.84
        d.line([(sx, y0 + 6), (sx, y1 - 6)], fill=PH + (255 if good else 70,), width=3 if good else 1)
        if good:
            d.ellipse([sx - 4, y0 + 4, sx + 4, y0 + 12], fill=PH + (255,))


def shift_timing(d, box):
    """T2: where each shift landed against the beat: a centre window, early to the left, late to the right;
    the last 8 shifts as dots stacked by age (newest at the bottom, brightest)."""
    x0, y0, x1, y1 = box
    cx = (x0 + x1) / 2
    d.rectangle([cx - 26, y0 + 6, cx + 26, y1 - 6], fill=PH + (45,))
    d.line([(cx, y0 + 6), (cx, y1 - 6)], fill=PH + (200,), width=2)
    for k in range(-4, 5):
        x = cx + k * (x1 - x0 - 40) / 8
        d.line([(x, y1 - 14), (x, y1 - 6)], fill=PH + (120,), width=1)
    offs = [-0.9, 0.5, -0.2, 0.1, 0.35, -0.05, 0.02, 0.0]
    for i, o in enumerate(offs):
        y = y0 + 14 + i * (y1 - y0 - 34) / 7
        x = cx + o * (x1 - x0 - 40) / 2
        a = int(60 + 195 * i / 7)
        r = 4 if i < 7 else 7
        d.ellipse([x - r, y - r, x + r, y + r], fill=PH + (a,))


def frame(third, rev=0.80, heat=0.7, gear=3, perfect=False):
    img = lifted_plate()
    V.heat_gauge(img, heat=heat)
    V.rev_gauge(img, rev=rev, gear=gear, lights=8)
    col = V.flame_col(heat)
    V.glow_layer(img, lambda d: (V.flames_along(d, V.rim_points(W, H, 470, 182, 268, 40), 30 + 70 * rev, col, 1),
                                  V.flames_along(d, V.rim_points(0, H, 250, 272, 358, 22), 20 + 50 * rev, col, 2)), 8, clip=False)
    d = ImageDraw.Draw(img, "RGBA")
    iron_frame(d, (BX0, BY0, BX1, H - 6))                      # ONE iron frame, one height
    for (a0, _, a1, _), (b0, _, b1, _) in zip(SEC, SEC[1:]):   # iron dividers between the 3 glass sections
        mx = (a1 + b0) / 2
        d.rectangle([a1 + 2, BY0 - 2, b0 - 2, H - 4], fill=S3.IRON, outline=S3.IRON_HI)
        for y in (BY0 + 12, H - 18):
            d.ellipse([mx - 3, y - 3, mx + 3, y + 3], fill=S3.IRON_HI, outline=S3.IRON_LO)
    def fn(dd):
        faint_grid(dd, SEC[0], 24); wave(dd, SEC[0], fire_marks=True)
        map_radar(dd, SEC[1])
        faint_grid(dd, SEC[2], 24); third(dd, SEC[2])
    glow(img, fn)
    if perfect:
        V.reward_ring(img)
    return img


if __name__ == "__main__":
    out = lambda s: os.path.join(DST, f"UI - Revving screen v04 - {s}.png")
    t1 = frame(rev_trace); t1.convert("RGB").save(out("T1 rev trace"))
    t2 = frame(shift_timing); t2.convert("RGB").save(out("T2 shift timing"))
    p = frame(rev_trace, rev=0.40, gear=4, perfect=True); p.convert("RGB").save(out("T1 at the perfect shift (P1)"))
    cam = Image.open(V.PLATE).convert("RGB"); lp = lifted_plate().convert("RGB")
    tw, th = 1000, int(H * 1000 / W)
    sh = Image.new("RGB", (2 * tw + 90, 2 * th + 190), (22, 24, 27))
    dd = ImageDraw.Draw(sh)
    dd.text((30, 20), f"Revving screen v04: one band, 3x taller, 3 scopes; camera pitched down ~8 deg (picture up {LIFT} px)",
            font=V.F(28), fill=(236, 236, 236))
    for i, (im, lab) in enumerate(((t1, "T1: wave + map radar + rev trace (Lead's lean)"), (t2, "T2: wave + map radar + shift timing (UI alternative)"),
                                   (p, "T1 at a perfect shift (P1 shock ring)"), (lp, "the camera move assumed (plate lifted, no UI)"))):
        x, y = 30 + (i % 2) * (tw + 30), 70 + (i // 2) * (th + 55)
        sh.paste(im.convert("RGB").resize((tw, th)), (x, y))
        dd.text((x, y + th + 8), lab, font=V.F(22), fill=(236, 236, 236))
    sh.save(out("sheet"))
    print("ok")
