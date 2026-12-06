"""Revving screen v03 + Map scope v01 (6 Dec, director: corner gauges + X1 flame rim + P1 shock ring approved;
bottom band redo in the new SCOPE STYLE: glowing lines/dots/sweeps on black glass in an iron bezel with rivets,
ONE glow colour (the UI's bluish white), no typed text, needles stay needles).
Run: python rev_screen_v03.py -> reports/explore/ui/UI - Revving screen v03 - *.png, UI - Map scope v01.png"""
import math, os, random
from PIL import Image, ImageDraw, ImageFilter
import rev_screen_v02 as V
from look_v04 import DST

W, H = V.W, V.H
PH = (185, 222, 255)            # the one glow colour: the UI's bluish white (fine-tune later)
GLASS = (6, 9, 12, 245)
IRON, IRON_HI, IRON_LO = (64, 66, 72), (120, 122, 128), (30, 31, 35)

# floor-only areas on the REV plate: a low strip under the housing, and a box beside the flywheel (under the Master)
STRIP = (262, 922, 1100, 960)
BOX = (1330, 770, 1574, 960)


def iron_frame(d, box, r=8, rivet=16):
    x0, y0, x1, y1 = box
    d.rounded_rectangle([x0 - 10, y0 - 10, x1 + 10, y1 + 10], r + 6, fill=IRON_LO)
    d.rounded_rectangle([x0 - 8, y0 - 8, x1 + 8, y1 + 8], r + 4, fill=IRON, outline=IRON_HI, width=2)
    d.rounded_rectangle([x0, y0, x1, y1], r, fill=GLASS, outline=(14, 16, 18), width=2)
    for x in range(int(x0 + 8), int(x1 - 4), 46):               # rivets along the top rail
        d.ellipse([x - 3, y0 - 7, x + 3, y0 - 1], fill=IRON_HI, outline=IRON_LO)
    for y in (y0 + 8, y1 - 8):
        for x in (x0 - 4, x1 + 4):
            d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=IRON_HI, outline=IRON_LO)


def glow(img, fn, blur=6, boost=2):
    g = Image.new("RGBA", img.size, (0, 0, 0, 0))
    fn(ImageDraw.Draw(g, "RGBA"))
    for _ in range(boost):
        img.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur)))
    img.alpha_composite(g)


def faint_grid(d, box, step=24):
    x0, y0, x1, y1 = box
    for x in range(int(x0) + step, int(x1), step):
        d.line([(x, y0 + 3), (x, y1 - 3)], fill=PH + (28,), width=1)
    for y in range(int(y0) + step // 2, int(y1), step // 2):
        d.line([(x0 + 3, y), (x1 - 3, y)], fill=PH + (22,), width=1)


def wave(d, box, fire_marks=False):
    """sound-wave trace; every chuff is a peak. fire_marks: a dot under each peak = which cylinder fired (1-3-4-2 as dot height)."""
    x0, y0, x1, y1 = box
    mid = (y0 + y1) / 2 - (5 if fire_marks else 0)
    pts = []
    for x in range(int(x0) + 6, int(x1) - 6, 2):
        t = (x - x0) / 30.0
        beat = math.exp(-((t % 4) - 0.3) ** 2 * 3)
        y = mid + (3 + 13 * beat) * math.sin(t * 5.1) * (0.5 + 0.5 * math.sin(t * 0.37))
        pts.append((x, y))
    d.line(pts, fill=PH + (255,), width=2)
    if fire_marks:
        k = 0
        for x in range(int(x0) + 6, int(x1) - 6):
            t = (x - x0) / 30.0
            if abs((t % 4) - 0.3) < 0.017:
                cyl = (1, 3, 4, 2)[k % 4]; k += 1
                yy = y1 - 5 - (cyl - 1) * 2.2
                d.ellipse([x - 2, yy - 2, x + 2, yy + 2], fill=PH + (255,))
    d.line([(x1 - 40, y0 + 4), (x1 - 40, y1 - 4)], fill=PH + (150,), width=1)    # "now"


def firing_lights(d, box, now=2):
    """1-3-4-2 as four lamps in engine order; the one that fires now is full, the last ones fade (no digits)."""
    x0, y0, x1, y1 = box
    order = [1, 3, 4, 2]
    for i in range(4):                                       # lamps sit in cylinder positions 1..4 along the strip
        cx = x0 + (x1 - x0) * (i + 0.5) / 4
        cy = (y0 + y1) / 2
        age = (order.index(now) - order.index(i + 1)) % 4    # 0 = firing now
        a = (255, 140, 70, 30)[age]
        d.ellipse([cx - 11, cy - 11, cx + 11, cy + 11], outline=PH + (120,), width=1)
        d.ellipse([cx - 8, cy - 8, cx + 8, cy + 8], fill=PH + (a,))


def radar(d, box, warm=True, sweep=200):
    """small radar: the Engine at the centre, the warm ring, a sweep; raid blips with a short tail = where they come from."""
    x0, y0, x1, y1 = box
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    R = min(x1 - x0, y1 - y0) / 2 - 8
    for f in (0.33, 0.66, 1.0):
        d.ellipse([cx - R * f, cy - R * f, cx + R * f, cy + R * f], outline=PH + (70,), width=1)
    d.line([(cx - R, cy), (cx + R, cy)], fill=PH + (40,), width=1)
    d.line([(cx, cy - R), (cx, cy + R)], fill=PH + (40,), width=1)
    if warm:                                                 # the warm ring, dashed
        for a in range(0, 360, 12):
            d.arc([cx - R * 0.45, cy - R * 0.45, cx + R * 0.45, cy + R * 0.45], a, a + 6, fill=PH + (200,), width=2)
    for k in range(28):                                      # sweep wedge with a fading tail
        a = sweep - k * 1.6
        d.pieslice([cx - R, cy - R, cx + R, cy + R], a, a + 1.6, fill=PH + (int(110 * (1 - k / 28)),))
    p = (cx + R * math.cos(math.radians(sweep)), cy + R * math.sin(math.radians(sweep)))
    d.line([(cx, cy), p], fill=PH + (255,), width=2)
    d.rectangle([cx - 4, cy - 4, cx + 4, cy + 4], fill=PH + (255,))   # the Engine
    for ang, dist in ((205, 0.82), (215, 0.9), (198, 0.95), (60, 0.88)):   # raid blips; the near pack sits in the sweep
        bx, by = cx + R * dist * math.cos(math.radians(ang)), cy + R * dist * math.sin(math.radians(ang))
        d.ellipse([bx - 4, by - 4, bx + 4, by + 4], fill=PH + (255 if 190 < ang < 220 else 120,))
    a = math.radians(207)                                    # raid direction tick on the rim
    d.line([(cx + R * math.cos(a), cy + R * math.sin(a)), (cx + (R + 7) * math.cos(a), cy + (R + 7) * math.sin(a))],
           fill=PH + (255,), width=4)


def base(rev=0.62, heat=0.55, gear=3, flames=True):
    img = Image.open(V.PLATE).convert("RGBA")
    V.heat_gauge(img, heat=heat)
    V.rev_gauge(img, rev=rev, gear=gear, lights=6)
    if flames:                                   # X1 flame rim on the two gauge rims only (no band flames now)
        col = V.flame_col(heat)
        V.glow_layer(img, lambda d: (V.flames_along(d, V.rim_points(W, H, 470, 182, 268, 40), 30 + 70 * rev, col, 1),
                                      V.flames_along(d, V.rim_points(0, H, 250, 272, 358, 22), 20 + 50 * rev, col, 2)), 8)
    return img


def layout_a(img):
    """(a) strip = sound wave + firing-order lights; box = small radar (raid direction)."""
    d = ImageDraw.Draw(img, "RGBA")
    iron_frame(d, STRIP); iron_frame(d, BOX)
    wbox = (STRIP[0], STRIP[1], 880, STRIP[3])
    fbox = (896, STRIP[1], STRIP[2], STRIP[3])
    def fn(dd):
        faint_grid(dd, wbox, 24); wave(dd, wbox)
        dd.line([(888, STRIP[1] + 6), (888, STRIP[3] - 6)], fill=PH + (60,), width=1)
        firing_lights(dd, fbox)
        faint_grid(dd, BOX, 30); radar(dd, BOX)
    glow(img, fn)


def layout_b(img):
    """(b) UI mix: one wide scope = the wave with the firing dots under each chuff (sound + order in one trace);
    the box = the radar as a small map: warm ring, the Engine, raid blips."""
    d = ImageDraw.Draw(img, "RGBA")
    iron_frame(d, STRIP); iron_frame(d, BOX)
    def fn(dd):
        faint_grid(dd, STRIP, 24); wave(dd, STRIP, fire_marks=True)
        faint_grid(dd, BOX, 30); radar(dd, BOX, sweep=215)
    glow(img, fn)


# ---------------- Map scope v01 ----------------
def map_scope():
    """the map as a glass scope: wireframe ground (tilted), the Engine at the centre, the warm ring, raid direction, sweep."""
    S = 960
    img = Image.new("RGBA", (S, S), (12, 13, 15, 255))
    d = ImageDraw.Draw(img, "RGBA")
    c, R = S / 2, 400
    d.ellipse([c - R - 40, c - R - 40, c + R + 40, c + R + 40], fill=IRON_LO)          # iron bezel + rivets
    d.ellipse([c - R - 34, c - R - 34, c + R + 34, c + R + 34], fill=IRON, outline=IRON_HI, width=3)
    for k in range(24):
        a = math.radians(k * 15)
        x, y = c + (R + 18) * math.cos(a), c + (R + 18) * math.sin(a)
        d.ellipse([x - 5, y - 5, x + 5, y + 5], fill=IRON_HI, outline=IRON_LO)
    d.ellipse([c - R, c - R, c + R, c + R], fill=(5, 8, 11, 255), outline=(14, 16, 18), width=3)

    rnd = random.Random(4)
    hills = [(rnd.uniform(-1, 1), rnd.uniform(-1, 1), rnd.uniform(0.15, 0.35), rnd.uniform(0.2, 0.6)) for _ in range(9)]
    def hgt(u, v):
        return sum(a * math.exp(-((u - x) ** 2 + (v - y) ** 2) / (2 * s * s)) for x, y, s, a in hills)
    def proj(u, v):                                            # tilted plan view: the ground leans away
        h = hgt(u, v)
        return c + u * R * 0.95, c + v * R * 0.62 + 60 - h * 170

    def inside(p):
        return (p[0] - c) ** 2 + (p[1] - c) ** 2 < (R - 6) ** 2

    def fn(dd):
        N = 30
        for i in range(N + 1):                                 # wireframe ground
            for line in ([(-1 + 2 * j / N, -1 + 2 * i / N) for j in range(N + 1)], [(-1 + 2 * i / N, -1 + 2 * j / N) for j in range(N + 1)]):
                pts = [proj(u, v) for u, v in line]
                for p, q in zip(pts, pts[1:]):
                    if inside(p) and inside(q):
                        dd.line([p, q], fill=PH + (95,), width=1)
        ex, ey = proj(0, 0)
        for f, a in ((0.42, 220),):                            # the warm ring round the Engine (dashed)
            pts = [proj(f * math.cos(t), f * math.sin(t)) for t in [k * math.pi / 60 for k in range(121)]]
            for k in range(0, 120, 2):
                dd.line([pts[k], pts[k + 1]], fill=PH + (a,), width=3)
        for k in range(4):                                     # the Engine: four cylinders in a plus, at the centre
            a = math.radians(k * 90)
            x, y = ex + 16 * math.cos(a), ey + 11 * math.sin(a)
            dd.rectangle([x - 5, y - 5, x + 5, y + 5], fill=PH + (255,))
        dd.ellipse([ex - 4, ey - 4, ex + 4, ey + 4], outline=PH + (255,), width=2)
        for t in range(40):                                    # sweep wedge
            a = 228 - t * 1.5
            dd.pieslice([c - R + 6, c - R + 6, c + R - 6, c + R - 6], a, a + 1.5, fill=PH + (int(26 * (1 - t / 40)),))
        a = math.radians(228)
        dd.line([(c, c), (c + (R - 6) * math.cos(a), c + (R - 6) * math.sin(a))], fill=PH + (220,), width=2)
        for u, v in ((-0.78, -0.55), (-0.7, -0.62), (-0.84, -0.47), (-0.62, -0.5)):   # raid pack, north-west
            x, y = proj(u, v)
            dd.ellipse([x - 5, y - 5, x + 5, y + 5], fill=PH + (255,))
        p0, p1 = proj(-0.62, -0.46), proj(-0.32, -0.22)        # their heading: a dotted path to the warm ring
        for k in range(8):
            t0, t1 = k / 8, (k + 0.5) / 8
            dd.line([(p0[0] + (p1[0] - p0[0]) * t0, p0[1] + (p1[1] - p0[1]) * t0),
                     (p0[0] + (p1[0] - p0[0]) * t1, p0[1] + (p1[1] - p0[1]) * t1)], fill=PH + (230,), width=2)
        a = math.radians(214)                                  # raid direction mark on the bezel edge
        dd.polygon([(c + (R - 2) * math.cos(a), c + (R - 2) * math.sin(a)),
                    (c + (R - 22) * math.cos(a - 0.03), c + (R - 22) * math.sin(a - 0.03)),
                    (c + (R - 22) * math.cos(a + 0.03), c + (R - 22) * math.sin(a + 0.03))], fill=PH + (255,))
        for x, y in (proj(0.55, 0.3), proj(0.3, -0.6), proj(-0.4, 0.55)):   # outposts / ore: small hollow squares
            dd.rectangle([x - 5, y - 5, x + 5, y + 5], outline=PH + (180,), width=2)
    glow(img, fn, blur=5)
    return img


if __name__ == "__main__":
    out = lambda s: os.path.join(DST, f"UI - Revving screen v03 - {s}.png")
    a = base(); layout_a(a); V.reward_ring(a) if False else None
    a.convert("RGB").save(out("a wave + firing lights + radar"))
    b = base(rev=0.80, heat=0.7); layout_b(b)
    b.convert("RGB").save(out("b UI mix wave-with-firing + map radar"))
    p = base(rev=0.40, heat=0.6, gear=4, flames=True); layout_b(p); V.reward_ring(p)
    p.convert("RGB").save(out("b at the perfect shift (P1)"))
    m = map_scope(); m.convert("RGB").save(os.path.join(DST, "UI - Map scope v01.png"))
    tw, th = 1000, int(H * 1000 / W)
    sh = Image.new("RGB", (2 * tw + 90, 2 * th + 200), (22, 24, 27))
    dd = ImageDraw.Draw(sh)
    F = V.F
    dd.text((30, 20), "Revving screen v03: approved gauges + flame rim + shock ring; bottom band redone in scope style", font=F(28), fill=(236, 236, 236))
    for i, (im, lab) in enumerate(((a, "(a) wave + firing-order lights + small radar"), (b, "(b) UI mix: wave with firing dots + map radar"),
                                   (p, "(b) at a perfect shift (P1 shock ring)"))):
        x, y = 30 + (i % 2) * (tw + 30), 70 + (i // 2) * (th + 60)
        sh.paste(im.convert("RGB").resize((tw, th), Image.LANCZOS), (x, y))
        dd.text((x, y + th + 8), lab, font=F(22), fill=(236, 236, 236))
    mm = m.convert("RGB").resize((th, th), Image.LANCZOS)
    sh.paste(mm, (30 + tw + 30, 70 + th + 60))
    dd.text((30 + tw + 30, 70 + 2 * th + 68), "Map scope v01 (first mock)", font=F(22), fill=(236, 236, 236))
    sh.save(out("sheet"))
    print("ok")
