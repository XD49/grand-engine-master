# Watcher v02: clean line guides drawn from the director's sketch (ArtSource/Concepts/Watcher/v02/director_sketch.jpg)
# for the SDXL ControlNet (lineart). python watcher_v02_guides.py <outdir>
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

W, H = 1344, 768
out = sys.argv[1]; os.makedirs(out, exist_ok=True)
random.seed(4)

def jag(p0, p1, n=14, amp=10):
    pts = [p0]
    for i in range(1, n):
        t = i / n; x = p0[0] + (p1[0] - p0[0]) * t; y = p0[1] + (p1[1] - p0[1]) * t
        pts.append((x + random.uniform(-amp, amp), y + random.uniform(-amp * 0.4, amp * 0.4)))
    return pts + [p1]

def canvas():
    im = Image.new("L", (W, H), 0); return im, ImageDraw.Draw(im)

def finish(im, name):
    im.filter(ImageFilter.GaussianBlur(0.8)).save(os.path.join(out, name))

def seated_front(d, cx, top, s, lw=3):
    """seated colossus seen from the front; top = head top y, s = scale (head height px)"""
    h = s
    d.ellipse((cx - 1.25 * h, top - 0.15 * h, cx + 1.25 * h, top + 2.35 * h), outline=255, width=lw)        # halo
    d.rounded_rectangle((cx - 0.42 * h, top, cx + 0.42 * h, top + h), radius=0.3 * h, outline=255, width=lw)  # head
    d.line([(cx - 0.2 * h, top + h), (cx - 0.22 * h, top + 1.25 * h)], fill=255, width=lw)
    d.line([(cx + 0.2 * h, top + h), (cx + 0.22 * h, top + 1.25 * h)], fill=255, width=lw)
    sh = top + 1.3 * h; wa = top + 3.6 * h; kn = top + 4.3 * h; gr = top + 7.2 * h
    d.polygon([(cx - 1.15 * h, sh), (cx + 1.15 * h, sh), (cx + 0.75 * h, wa), (cx - 0.75 * h, wa)], outline=255, width=lw)  # torso
    for sg in (-1, 1):
        d.line([(cx + sg * 1.15 * h, sh), (cx + sg * 1.25 * h, top + 3.3 * h), (cx + sg * 0.95 * h, kn)], fill=255, width=lw)   # arm to knee
        d.line([(cx + sg * 0.98 * h, sh + 0.1 * h), (cx + sg * 1.05 * h, top + 3.2 * h), (cx + sg * 0.75 * h, kn - 0.1 * h)], fill=255, width=lw)
        d.rectangle((cx + sg * 0.95 * h - 0.25 * h, kn - 0.25 * h, cx + sg * 0.95 * h + 0.25 * h, kn + 0.2 * h), outline=255, width=lw)  # hand on knee
        x0, x1 = sorted((cx + sg * 0.15 * h, cx + sg * 1.05 * h))
        d.polygon([(x0, wa), (x1, wa), (x1, kn), (x0, kn)], outline=255, width=lw)                                  # thigh, foreshortened
        x0, x1 = sorted((cx + sg * 0.3 * h, cx + sg * 0.95 * h))
        d.polygon([(x0, kn + 0.2 * h), (x1, kn + 0.2 * h), (x1 + sg * 0.05 * h, gr - 0.3 * h), (x0, gr - 0.3 * h)], outline=255, width=lw)  # shin
        d.rectangle((min(cx + sg * 0.25 * h, cx + sg * 1.05 * h), gr - 0.3 * h, max(cx + sg * 0.25 * h, cx + sg * 1.05 * h), gr), outline=255, width=lw)  # foot

def peak(d, apex, left, right, lw=3):
    d.line(jag(left, apex, 18, 14), fill=255, width=lw); d.line(jag(apex, right, 18, 14), fill=255, width=lw)
    for _ in range(9):   # a few rock ribs
        t = random.uniform(0.15, 0.6); sgn = random.choice((-1, 1)); base = left if sgn < 0 else right
        p0 = (apex[0] + (base[0] - apex[0]) * t, apex[1] + (base[1] - apex[1]) * t)
        d.line(jag(p0, (p0[0] - sgn * random.uniform(20, 60), p0[1] + random.uniform(80, 200)), 5, 6), fill=170, width=2)

# 1: front view, day, from several km
im, d = canvas(); hz = 600
d.line([(0, hz), (W, hz + 6)], fill=200, width=2)
d.line(jag((0, hz - 120), (330, hz - 20), 8, 8), fill=150, width=2); d.line(jag((1010, hz - 20), (W, hz - 140), 8, 8), fill=150, width=2)
peak(d, (672, 70), (300, hz), (1044, hz))
seated_front(d, 672, 205, 38)
d.line(jag((672, hz + 8), (520, H), 8, 18), fill=160, width=3); d.line(jag((700, hz + 8), (640, H), 8, 18), fill=160, width=3)  # river
finish(im, "g1_front.png")

# 2: side view, day: seated on a ledge of the peak, back against the slope, legs down to the ground
im, d = canvas(); hz = 650
d.line([(0, hz), (W, hz)], fill=200, width=2)
apex = (860, 60); L = (300, hz); R = (1300, hz)
peak(d, apex, L, R)
h = 40; bx = 560; top = 190
d.rounded_rectangle((bx - 0.9 * h, top, bx + 0.1 * h, top + h * 1.1), radius=0.3 * h, outline=255, width=3)   # head, faces left
d.ellipse((bx - 0.55 * h - 0.6 * h, top - 0.2 * h, bx - 0.55 * h + 0.9 * h, top + 1.4 * h), outline=255, width=3)  # halo seen edge-on-ish
d.line([(bx - 0.4 * h, top + 1.1 * h), (bx - 0.45 * h, top + 1.5 * h)], fill=255, width=3)
seat = top + 6.2 * h
d.polygon([(bx - 1.2 * h, top + 1.5 * h), (bx + 0.5 * h, top + 1.5 * h), (bx + 0.6 * h, seat), (bx - 1.0 * h, seat)], outline=255, width=3)  # torso upright
d.line([(bx - 1.1 * h, top + 1.7 * h), (bx - 1.3 * h, top + 4.0 * h), (bx - 3.6 * h, seat - 0.4 * h)], fill=255, width=3)  # arm to knee
kn = (bx - 3.9 * h, seat - 0.2 * h)
d.polygon([(bx - 1.0 * h, seat), (bx + 0.6 * h, seat + 0.9 * h), kn[:1] + (seat + 0.9 * h,), kn], outline=255, width=3)  # thigh
d.polygon([(kn[0], kn[1]), (kn[0] + 1.0 * h, kn[1] + 0.2 * h), (kn[0] + 0.7 * h, hz - 0.4 * h), (kn[0] - 0.3 * h, hz - 0.4 * h)], outline=255, width=3)  # shin
d.polygon([(kn[0] - 1.0 * h, hz), (kn[0] + 0.8 * h, hz), (kn[0] + 0.7 * h, hz - 0.4 * h), (kn[0] - 0.3 * h, hz - 0.4 * h)], outline=255, width=3)  # foot
d.line(jag((bx + 0.6 * h, seat + 0.9 * h), (bx + 1.6 * h, seat + 0.9 * h), 3, 3), fill=255, width=3)   # the ledge it sits on
finish(im, "g2_side.png")

# 3: night, far away: small peak and figure on the horizon, campfire foreground right
im, d = canvas(); hz = 470
d.line([(0, hz), (W, hz + 4)], fill=200, width=2)
peak(d, (600, 250), (440, hz), (760, hz), lw=2)
seated_front(d, 600, 320, 9, lw=2)
fx, fy = 960, 690
for i in range(5):
    a = math.pi * i / 5; d.line([(fx - 50 * math.cos(a), fy + 12 * math.sin(a)), (fx + 50 * math.cos(a), fy - 12 * math.sin(a))], fill=255, width=4)
d.polygon([(fx - 30, fy - 4), (fx - 6, fy - 95), (fx + 4, fy - 40), (fx + 18, fy - 80), (fx + 32, fy - 4)], outline=255, width=3)
for i in range(8):
    a = 2 * math.pi * i / 8; d.ellipse((fx + 70 * math.cos(a) - 12, fy + 18 * math.sin(a) - 8, fx + 70 * math.cos(a) + 12, fy + 18 * math.sin(a) + 8), outline=255, width=2)
finish(im, "g3_night.png")

# ---- depth-style filled guides (nearer = brighter): hold the seated silhouette firmly ----
def dpeak(d, apex, left, right, v=95):
    pts = jag(left, apex, 18, 14) + jag(apex, right, 18, 14)[1:]
    d.polygon(pts, fill=v)

def dfront(d, cx, top, h, v=175, halo=140):
    d.ellipse((cx - 1.3 * h, top - 0.2 * h, cx + 1.3 * h, top + 2.4 * h), outline=halo, width=max(2, int(0.14 * h)))
    sh = top + 1.3 * h; wa = top + 3.6 * h; kn = top + 4.3 * h; gr = top + 7.4 * h
    d.rounded_rectangle((cx - 0.42 * h, top, cx + 0.42 * h, top + 1.05 * h), radius=0.3 * h, fill=v)
    d.rectangle((cx - 0.22 * h, top + h, cx + 0.22 * h, sh), fill=v)
    d.polygon([(cx - 1.2 * h, sh), (cx + 1.2 * h, sh), (cx + 0.8 * h, wa), (cx - 0.8 * h, wa)], fill=v)
    d.rectangle((cx - 1.15 * h, wa - 0.1 * h, cx + 1.15 * h, kn + 0.2 * h), fill=v + 15)      # thighs + knees, nearer
    for sg in (-1, 1):
        d.polygon([(cx + sg * 0.95 * h, sh), (cx + sg * 1.45 * h, sh + 0.2 * h), (cx + sg * 1.4 * h, top + 3.3 * h), (cx + sg * 1.2 * h, kn), (cx + sg * 0.85 * h, kn), (cx + sg * 0.95 * h, top + 3.2 * h)], fill=v + 10)
        x0, x1 = sorted((cx + sg * 0.25 * h, cx + sg * 1.0 * h))
        d.polygon([(x0, kn), (x1, kn), (x1, gr - 0.3 * h), (x0, gr - 0.3 * h)], fill=v + 5)
        x0, x1 = sorted((cx + sg * 0.15 * h, cx + sg * 1.15 * h))
        d.rectangle((x0, gr - 0.35 * h, x1, gr), fill=v + 20)

random.seed(4)
im = Image.new("L", (W, H), 0); d = ImageDraw.Draw(im); hz = 600
for y in range(hz, H): d.line([(0, y), (W, y)], fill=int(40 + 150 * (y - hz) / (H - hz)))
dpeak(d, (672, 60), (290, hz + 4), (1054, hz + 4))
dfront(d, 672, 175, 56)
im.filter(ImageFilter.GaussianBlur(2)).save(os.path.join(out, "d1_front.png"))

random.seed(4)
im = Image.new("L", (W, H), 0); d = ImageDraw.Draw(im); hz = 650
for y in range(hz, H): d.line([(0, y), (W, y)], fill=int(40 + 150 * (y - hz) / (H - hz)))
dpeak(d, (860, 60), (300, hz + 4), (1300, hz + 4))
h = 44; bx = 560; top = 175; seat = top + 6.0 * h; v = 180
d.rounded_rectangle((bx - 0.95 * h, top, bx + 0.15 * h, top + 1.15 * h), radius=0.3 * h, fill=v)
d.rectangle((bx - 0.6 * h, top + 1.1 * h, bx - 0.2 * h, top + 1.6 * h), fill=v)
d.polygon([(bx - 1.25 * h, top + 1.5 * h), (bx + 0.55 * h, top + 1.5 * h), (bx + 0.6 * h, seat), (bx - 1.05 * h, seat)], fill=v)
kn = (bx - 4.0 * h, seat)
d.polygon([(bx - 1.05 * h, seat - 0.5 * h), (bx + 0.6 * h, seat - 0.2 * h), (bx + 0.6 * h, seat + 0.9 * h), (kn[0], seat + 0.9 * h), (kn[0] - 0.2 * h, seat - 0.3 * h)], fill=v + 10)
d.polygon([(kn[0] - 0.2 * h, seat), (kn[0] + 0.9 * h, seat), (kn[0] + 0.7 * h, hz - 0.4 * h), (kn[0] - 0.3 * h, hz - 0.4 * h)], fill=v + 15)
d.rectangle((kn[0] - 1.2 * h, hz - 0.45 * h, kn[0] + 0.8 * h, hz + 2), fill=v + 25)
d.polygon([(bx - 1.0 * h, top + 1.8 * h), (bx - 0.4 * h, top + 1.8 * h), (bx - 0.9 * h, top + 4.2 * h), (kn[0] + 0.3 * h, seat - 0.3 * h), (kn[0] + 0.2 * h, seat - 0.8 * h), (bx - 1.5 * h, top + 3.9 * h)], fill=v + 22)
d.ellipse((bx - 0.45 * h - 0.25 * h, top - 0.5 * h, bx - 0.45 * h + 0.25 * h, top + 1.7 * h), outline=140, width=6)   # halo edge-on
im.filter(ImageFilter.GaussianBlur(2)).save(os.path.join(out, "d2_side.png"))

# ---- side v2: human-proportioned seated profile, facing left, back against the slope ----
random.seed(4)
im = Image.new("L", (W, H), 0); d = ImageDraw.Draw(im); hz = 660
for y in range(hz, H): d.line([(0, y), (W, y)], fill=int(40 + 150 * (y - hz) / (H - hz)))
dpeak(d, (800, 40), (380, hz + 4), (1320, hz + 4))
u = 50.0                      # head height; figure ~ 7.5 heads standing
hx, hy = 640, 150             # head centre
v = 185
def P(*pts): return [(hx + x * u, hy + y * u) for x, y in pts]
d.polygon(P((0.75, 3.3), (1.15, 0.9), (1.0, 0.55), (-0.2, 0.55), (-0.55, 1.0), (-0.6, 2.4), (-0.35, 3.3), (0.2, 3.9), (0.9, 3.9)), fill=v)   # chest + back torso
d.polygon(P((-0.15, 0.3), (0.3, 0.3), (0.35, 0.75), (-0.1, 0.75)), fill=v)                    # neck
d.ellipse((hx - 0.42 * u, hy - 0.55 * u, hx + 0.38 * u, hy + 0.5 * u), fill=v + 5)          # head
d.polygon(P((0.9, 3.5), (-0.4, 3.4), (-3.0, 3.55), (-3.2, 4.25), (0.8, 4.35)), fill=v + 12)  # thigh, horizontal, to the knee
d.polygon(P((-2.6, 4.0), (-3.25, 4.0), (-3.15, 9.2), (-2.55, 9.2)), fill=v + 18)            # shin straight down
d.polygon(P((-2.5, 9.0), (-3.9, 9.0), (-4.0, 9.6), (-2.45, 9.6)), fill=v + 24)              # foot
d.polygon(P((-0.45, 1.0), (0.05, 1.0), (-0.1, 2.6), (-0.4, 2.7)), fill=v + 20)              # upper arm hanging
d.polygon(P((-0.45, 2.45), (-0.15, 2.75), (-2.7, 3.45), (-2.9, 3.15)), fill=v + 22)         # forearm along the thigh
d.ellipse((hx + 0.15 * u - 0.18 * u, hy - 1.25 * u, hx + 0.15 * u + 0.18 * u, hy + 1.25 * u), outline=150, width=7)   # halo nearly edge-on
d.polygon(P((0.4, 4.3), (2.2, 4.3), (2.4, 5.0), (0.3, 5.0)), fill=110)                      # the ledge
im.filter(ImageFilter.GaussianBlur(2)).save(os.path.join(out, "d2b_side.png"))

# ---- night depth: far peak + seated figure small on the horizon, campfire foreground right ----
random.seed(4)
im = Image.new("L", (W, H), 0); d = ImageDraw.Draw(im); hz = 455
for y in range(hz, H): d.line([(0, y), (W, y)], fill=int(30 + 170 * ((y - hz) / (H - hz)) ** 1.3))
dpeak(d, (560, 150), (330, hz + 3), (790, hz + 3), v=70)
dfront(d, 560, 228, 17, v=95, halo=85)
fx, fy = 930, 650
d.ellipse((fx - 75, fy - 22, fx + 75, fy + 22), fill=215)                  # stone ring + logs
d.polygon([(fx - 28, fy), (fx - 8, fy - 85), (fx + 6, fy - 40), (fx + 20, fy - 70), (fx + 32, fy)], fill=235)  # flame
im.filter(ImageFilter.GaussianBlur(2)).save(os.path.join(out, "d3_night.png"))

# ---- face close-up: head, neck, shoulders, halo ring behind ----
im = Image.new("L", (W, H), 0); d = ImageDraw.Draw(im); cx = W // 2
d.ellipse((cx - 300, 30, cx + 300, 630), outline=110, width=22)                 # halo
d.polygon([(cx - 560, H), (cx - 470, 600), (cx - 150, 540), (cx + 150, 540), (cx + 470, 600), (cx + 560, H)], fill=150)   # shoulders
d.rectangle((cx - 85, 420, cx + 85, 580), fill=170)                             # neck
d.rounded_rectangle((cx - 150, 130, cx + 150, 480), radius=110, fill=210)       # head
im.filter(ImageFilter.GaussianBlur(3)).save(os.path.join(out, "d4_face.png"))
print("guides in", out)

