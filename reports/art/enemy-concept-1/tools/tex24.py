"""SHEPHERD-24: a NEW painted sheet for the eight bone white plates and the head. No noise, no blotches: plain bone white, then panel lines, bolts, chipped paint ONLY on edges and round fixings, frost ONLY on top edges.
It is a sheet of TILES (a trim sheet): armour24.py maps every flat face of a plate onto the tile that fits its size, so the chipped border of a tile lies on the real edge of the face.
Run: python tex24.py <out.png>      TILES is read by armour24.py"""
import sys, random
TILES = dict(BIG_A=(0, 0, 256, 256), BIG_B=(256, 0, 256, 256), MED_A=(0, 256, 128, 128), MED_B=(128, 256, 128, 128), SMALL_A=(256, 256, 64, 64), SMALL_B=(320, 256, 64, 64), SMALL_F=(256, 320, 64, 64), SMALL_C=(320, 320, 64, 64),
             FROST=(384, 256, 128, 128), STRIP_A=(0, 384, 256, 32), STRIP_B=(0, 416, 256, 32), STRIP_C=(0, 448, 256, 32), STRIP_F=(0, 480, 256, 32), WIDE_A=(256, 384, 256, 64), WIDE_B=(256, 448, 256, 64))
BONE, SHADE, LINE, HI, PRIMER, STEEL, RUST, FROSTC = (214, 207, 190), (196, 189, 172), (92, 88, 80), (232, 227, 212), (128, 118, 104), (40, 40, 44), (96, 62, 44), (228, 234, 242)
def paint(path):
    from PIL import Image, ImageDraw
    im = Image.new('RGB', (512, 512), STEEL); px = im.load(); d = ImageDraw.Draw(im)
    def base(t, R):
        x0, y0, w, h = t
        for y in range(h):
            for x in range(w): k = 1 - 0.05 * y / h; j = R.randint(-2, 2); px[x0 + x, y0 + y] = tuple(int(c * k) + j for c in BONE)       # plain; a little darker low down, where grime runs to
    def chips(t, R, deep, bites=0.10):
        """paint worn off along the four edges only: a ragged band, primer at its inner rim, bare steel outside, a few rust pixels"""
        x0, y0, w, h = t
        def edge(n, at):
            dep = 1.0; left = 0; big = 0.0
            for i in range(n):
                if left <= 0 and R.random() < bites * 0.22: left = R.randint(4, 11); big = R.uniform(deep * 0.8, deep * 2.2)          # a bite: several pixels wide, not a spike
                left -= 1; dep = max(0.0, min(deep * 1.6, dep + R.uniform(-0.7, 0.7))); dd = dep + (big * min(1.0, left / 2 + 0.5) if left > 0 else 0); k = int(round(dd))
                for q in range(k + 1):
                    p = at(i, q)
                    if 0 <= p[0] - x0 < w and 0 <= p[1] - y0 < h: px[p] = PRIMER if q == k else (RUST if R.random() < 0.07 else STEEL)
        edge(w, lambda i, q: (x0 + i, y0 + q)); edge(w, lambda i, q: (x0 + i, y0 + h - 1 - q)); edge(h, lambda i, q: (x0 + q, y0 + i)); edge(h, lambda i, q: (x0 + w - 1 - q, y0 + i))
    def line(a, b):
        d.line([a, b], fill=LINE, width=2); d.line([(a[0] + (1 if a[0] == b[0] else 0) * 2, a[1] + (1 if a[1] == b[1] else 0) * 2), (b[0] + (1 if a[0] == b[0] else 0) * 2, b[1] + (1 if a[1] == b[1] else 0) * 2)], fill=HI, width=1)
    def bolt(c, r, R):
        for _ in range(int(r * 5)):                                                                   # the paint is chipped round the fixing
            a = R.uniform(0, 6.283); q = r + R.uniform(0, r * 0.9); import math; p = (int(c[0] + q * math.cos(a)), int(c[1] + q * math.sin(a))); px[p] = PRIMER if R.random() < 0.4 else STEEL
        d.ellipse([c[0] - r, c[1] - r, c[0] + r, c[1] + r], fill=(58, 58, 62), outline=(24, 24, 26)); d.line([(c[0] - r + 2, c[1]), (c[0] + r - 2, c[1])], fill=(24, 24, 26)); px[c[0] - r // 2, c[1] - r // 2] = (150, 150, 154)
    def frost(t, R, reach):
        x0, y0, w, h = t
        for y in range(int(h * reach)):
            for x in range(w):
                if R.random() < (1 - y / (h * reach)) ** 2 * 0.85: px[x0 + x, y0 + y] = tuple(c + R.randint(-6, 4) for c in FROSTC)
    R = random.Random(24)
    # BIG_A: an inset access panel held by four bolts, a latch on its lower edge
    t = TILES['BIG_A']; base(t, R); chips(t, R, 3.0); x0, y0, w, h = t; a, b = 34, 222
    for p, q in (((a, a), (b, a)), ((b, a), (b, b)), ((a, b), (b, b)), ((a, a), (a, b))): line((x0 + p[0], y0 + p[1]), (x0 + q[0], y0 + q[1]))
    for c in ((a + 14, a + 14), (b - 14, a + 14), (a + 14, b - 14), (b - 14, b - 14)): bolt((x0 + c[0], y0 + c[1]), 6, R)
    d.rectangle([x0 + 112, y0 + b - 12, x0 + 144, y0 + b + 10], fill=(58, 58, 62), outline=(24, 24, 26)); d.line([(x0 + 116, y0 + b), (x0 + 140, y0 + b)], fill=(150, 150, 154))
    # BIG_B: two panels with a break between them, a row of slots, bolts down the break
    t = TILES['BIG_B']; base(t, R); chips(t, R, 3.0); x0, y0, w, h = t; line((x0 + 8, y0 + 150), (x0 + 247, y0 + 150)); line((x0 + 88, y0 + 8), (x0 + 88, y0 + 150))
    for i in range(5): d.rectangle([x0 + 112 + i * 26, y0 + 40, x0 + 124 + i * 26, y0 + 104], fill=(30, 30, 33), outline=LINE)
    for xx in (30, 128, 226): bolt((x0 + xx, y0 + 168), 6, R)
    for yy in (34, 116): bolt((x0 + 66, y0 + yy), 5, R)
    # MED: edge chips, one line, two bolts
    t = TILES['MED_A']; base(t, R); chips(t, R, 2.4); x0, y0, w, h = t; line((x0 + 6, y0 + 40), (x0 + 121, y0 + 40)); bolt((x0 + 22, y0 + 22), 5, R); bolt((x0 + 105, y0 + 22), 5, R)
    t = TILES['MED_B']; base(t, R); chips(t, R, 2.4); x0, y0, w, h = t; line((x0 + 84, y0 + 6), (x0 + 84, y0 + 121)); bolt((x0 + 104, y0 + 30), 5, R); bolt((x0 + 104, y0 + 98), 5, R)
    t = TILES['SMALL_A']; base(t, R); chips(t, R, 2.0)
    t = TILES['SMALL_B']; base(t, R); chips(t, R, 2.0); bolt((t[0] + 32, t[1] + 32), 5, R)
    t = TILES['SMALL_C']; base(t, R); chips(t, R, 2.0); line((t[0] + 5, t[1] + 44), (t[0] + 58, t[1] + 44))
    t = TILES['SMALL_F']; base(t, R); frost(t, R, 0.8); chips(t, R, 1.6)
    t = TILES['FROST']; base(t, R); frost(t, R, 0.55); chips(t, R, 2.0, 0.05)                                  # a face that looks up: frost lies on it, thickest at its upper edge
    for k in 'ABC': t = TILES['STRIP_' + k]; base(t, R); chips(t, R, 2.6 + 'ABC'.index(k) * 1.2, 0.16)       # chamfers and thin faces: the edges of a plate, where paint goes first
    t = TILES['STRIP_F']; base(t, R); frost(t, R, 1.0); chips(t, R, 2.0)
    t = TILES['WIDE_A']; base(t, R); chips(t, R, 2.4); [bolt((t[0] + xx, t[1] + 32), 5, R) for xx in (26, 128, 230)]
    t = TILES['WIDE_B']; base(t, R); chips(t, R, 2.4); line((t[0] + 6, t[1] + 20), (t[0] + 249, t[1] + 20))
    im.save(path)
if __name__ == '__main__': paint(sys.argv[1]); print('wrote', sys.argv[1])
