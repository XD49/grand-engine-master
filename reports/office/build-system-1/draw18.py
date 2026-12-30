# BUILD-SYSTEM-1 picture 18: four columns, old against new (edge wear from each piece's grid place). A DRAWN SKETCH, not the game.
import random, sys
from PIL import Image, ImageDraw, ImageFont, ImageFilter
S = 2; W, H = 1600 * S, 2260 * S
img = Image.new("RGB", (W, H), (196, 202, 208)); d = ImageDraw.Draw(img, "RGBA")
def font(sz):
    for f in ("arialbd.ttf", "DejaVuSans-Bold.ttf"):
        try: return ImageFont.truetype(f, sz * S)
        except Exception: pass
    return ImageFont.load_default()
WOOD = (104, 74, 48); SIDE = (74, 52, 34); TOP = (128, 96, 66); SNOW = (240, 244, 248)
def column(x0, y0, w, h, seed):
    new = seed is not None; r = random.Random(seed if new else 0)
    dx, dy = int(w * 0.38), int(w * 0.22)                      # the side face and the top, a simple box seen from the front right
    lean = r.uniform(-0.012, 0.012) * h if new else 0          # mesh variant: a hair out of true
    taper = r.choice([0, 0, int(w * 0.05)]) if new else 0      # mesh variant: slightly thinner at the top
    fl = [(x0, y0 + h), (x0 + w, y0 + h), (x0 + w - taper + lean, y0), (x0 + taper + lean, y0)]
    sd = [(x0 + w, y0 + h), (x0 + w + dx, y0 + h - dy), (x0 + w + dx - taper + lean, y0 - dy), (x0 + w - taper + lean, y0)]
    tp = [(x0 + taper + lean, y0), (x0 + w - taper + lean, y0), (x0 + w + dx - taper + lean, y0 - dy), (x0 + dx + taper + lean, y0 - dy)]
    tone = r.uniform(-10, 10) if new else 0
    c = lambda col, k=0: tuple(max(0, min(255, int(v + tone + k))) for v in col)
    d.polygon(fl, fill=c(WOOD)); d.polygon(sd, fill=c(SIDE)); d.polygon(tp, fill=c(TOP))
    # grain: the same lines on every old column; shifted, bent and knotted by the seed on a new one
    n = 9; shift = r.uniform(0, 1) if new else 0.5
    for i in range(n):
        gx = x0 + (i + shift) / n * w
        if gx > x0 + w - 4 * S: continue
        pts = []; bend = r.uniform(-1, 1) * w * 0.05 if new else 0
        for t in range(0, 21):
            y = y0 + h * t / 20; k = t / 20
            pts.append((gx + lean * (1 - k) + bend * (k - 0.5) * (1 if i % 2 else -1), y))
        d.line(pts, fill=c(WOOD, -22) + (255,), width=3 * S)
    if new:
        for _ in range(r.randint(0, 2)):                       # a knot
            kx, ky = x0 + r.uniform(0.25, 0.75) * w, y0 + r.uniform(0.15, 0.85) * h; rr = w * r.uniform(0.06, 0.1)
            d.ellipse((kx - rr, ky - rr * 1.5, kx + rr, ky + rr * 1.5), fill=c(WOOD, -34), outline=c(WOOD, -50), width=2 * S)
        # edge wear: the long edges rubbed pale, in broken strokes
        for ex, face in ((x0 + lean * 0.5, 1), (x0 + w - taper * 0.5 + lean * 0.5, -1)):
            y = y0 + r.uniform(0, 0.1) * h
            while y < y0 + h:
                ln = r.uniform(0.04, 0.16) * h
                if r.random() < 0.6: d.line([(ex + face * 3 * S, y), (ex + face * 3 * S, min(y0 + h, y + ln))], fill=(176, 150, 116, 230), width=int(r.uniform(4, 9) * S))
                y += ln + r.uniform(0.02, 0.1) * h
        # chips: bites out of the edges, showing pale fresh wood
        for _ in range(r.randint(3, 6)):
            right = r.random() < 0.5; ex = x0 + w if right else x0; y = y0 + r.uniform(0.05, 0.95) * h; a = w * r.uniform(0.07, 0.16); b = h * r.uniform(0.012, 0.03)
            s = -1 if right else 1
            d.polygon([(ex, y - b), (ex + s * a, y), (ex, y + b * r.uniform(0.6, 1.6))], fill=(190, 160, 122, 255))
            d.polygon([(ex, y - b), (ex + s * a * 0.5, y - b * 0.2), (ex, y + b * 0.2)], fill=c(SIDE, -10) + (255,))
        # frost creeping in from the edges, more on one column than the next
        fr = r.uniform(0.15, 1.0)
        for _ in range(int(240 * fr)):
            e = r.choice((0, 1)); t = r.random() ** 2.2 * 0.3 * w; y = y0 + r.uniform(0, 1) * h
            x = x0 + t if e == 0 else x0 + w - t; q = r.uniform(2, 6) * S
            d.ellipse((x - q, y - q, x + q, y + q), fill=(232, 240, 248, int(150 * (1 - t / (0.3 * w)) + 40)))
        # snow: a cap of its own depth and overhang, and a drift at the foot
        cap = h * r.uniform(0.012, 0.045); ov = w * r.uniform(0.02, 0.09)
        d.polygon([(tp[0][0] - ov, tp[0][1] + cap * 0.6), (tp[1][0] + ov * 0.4, tp[1][1] + cap * 0.9), (tp[2][0] + ov * 0.3, tp[2][1] + cap * 0.3), (tp[2][0], tp[2][1] - cap), (tp[3][0] - ov * 0.3, tp[3][1] - cap * 1.2), (tp[0][0] - ov, tp[0][1] - cap * 0.5)], fill=SNOW + (255,))
        for _ in range(r.randint(2, 4)):
            sx = x0 + r.uniform(0.05, 0.8) * w; sw = w * r.uniform(0.12, 0.3); sl = h * r.uniform(0.01, 0.04)
            d.pieslice((sx, y0 + cap * 0.3 - sl, sx + sw, y0 + cap * 0.3 + sl), 0, 180, fill=SNOW + (255,))
        dr = h * r.uniform(0.015, 0.05)
        d.pieslice((x0 - w * 0.35, y0 + h - dr, x0 + w + dx + w * 0.2, y0 + h + dr * 1.4), 180, 360, fill=SNOW + (255,))
    else:
        d.polygon([tp[0], tp[1], tp[2], tp[3]], fill=c(TOP))
def row(y0, label, seeds):
    hh = 800 * S; ww = 170 * S
    d.rectangle((0, y0 + hh - 2, W, y0 + hh + 150 * S), fill=(226, 230, 234, 255))      # the ground
    d.text((60 * S, y0 - 150 * S), label, fill=(30, 34, 40), font=font(120))
    for i, sd in enumerate(seeds): column(330 * S + i * 310 * S, y0, ww, hh, sd)
row(240 * S, "old", [None] * 4)
row(1270 * S, "new", [11, 27, 43, 58])
img = img.resize((W // S, H // S), Image.LANCZOS)
img.save(sys.argv[1] if len(sys.argv) > 1 else "18_edge_wear_old_new.png")
