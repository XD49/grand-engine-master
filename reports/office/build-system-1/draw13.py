# picture 13: half steps upward (the director, 30 Dec). Shapes only.  python draw13.py <out folder>
import sys, os, math
from PIL import Image, ImageDraw, ImageFont
def F(n):
    for p in ("C:/Windows/Fonts/arial.ttf", "DejaVuSans.ttf"):
        try: return ImageFont.truetype(p, n)
        except Exception: pass
    return ImageFont.load_default()
f, fs, fb = F(15), F(13), F(24)
INK, WOOD, ARM, ROCK, FLOOR, GRID, OK, NO, GROUND, STAIR = "#222", "#c9a56b", "#dcc08f", "#9a9a9a", "#e3cfa0", "#c9d6e4", "#2e9e4f", "#c8362e", "#8a7f72", "#8d6e4a"
out = sys.argv[1]; W, H = 1400, 900; im = Image.new("RGB", (W, H), "white"); d = ImageDraw.Draw(im)
d.text((20, 12), "13. Half steps upward: everything snaps to 0.5 m in height; squares on the ground stay 1 m", fill=INK, font=fb)
S = 80
class V:
    def __init__(s, ox, gy, n, hmax, title):
        s.ox, s.gy = ox, gy; d.text((ox, gy - hmax * S - 46), title, fill=INK, font=f)
        for k in range(int(hmax * 2) + 1):
            y = gy - k * S / 2; d.line((ox, y, ox + n * S, y), fill=GRID); 
            if k % 2 == 0: d.text((ox - 34, y - 8), f"{k // 2} m", fill="#667", font=fs)
        for i in range(n + 1): d.line((ox + i * S, gy, ox + i * S, gy - hmax * S), fill=GRID)
        d.line((ox - 10, gy, ox + n * S + 10, gy), fill=GROUND, width=4)
    def X(s, m): return s.ox + m * S
    def Y(s, m): return s.gy - m * S
    def box(s, x0, y0, x1, y1, fill, w=2, outline=INK): d.rectangle((s.X(x0), s.Y(y1), s.X(x1), s.Y(y0)), fill=fill, outline=outline, width=w)
    def wall(s, sq, a, h, fill=WOOD): s.box(sq + 0.25, a, sq + 0.75, a + h, fill)          # the pole, 0.5 wide
    def arm(s, sq, a, b):  # between square sq and sq+1, from height a to b (0.125 under the top)
        s.box(sq + 0.75, a, sq + 1.25, b - 0.125, ARM, 1)
    def note(s, x, y, t, col=INK): d.text((s.X(x), s.Y(y)), t, fill=col, font=fs)
# A: joining over the shared height
v = V(60, 330, 7, 2.5, "A. Side by side, the family joins over the height two pieces share")
v.wall(0, 0, 1); v.wall(1, 0, 1); v.arm(0, 0, 1); v.note(0.2, -0.08, "wall + wall: as today")
v.wall(2, 0, 1); v.wall(3, 0, 0.5); v.arm(2, 0, 0.5); v.arm(1, 0, 1); v.note(2.2, -0.08, "half wall: its arm is half high")
v.box(4, 0, 5, 0.5, ROCK); v.wall(4, 0.5, 1); v.arm(3, 0, 0.5); v.note(4.3, 0.18, "half block", "#fff")
v.wall(5, 0, 1); v.arm(4, 0.5, 1); v.note(4.55, -0.08, "a wall a half step up:\njoins over 0.5 only")
v.wall(6, 1.5, 0.5, "#fff"); d.rectangle((v.X(6.25), v.Y(2.0), v.X(6.75), v.Y(1.5)), outline=NO, width=3); v.note(5.3, 2.45, "nothing shared: no arm,\nand nothing holds it", NO)
# B: a floor at 0.5, a half stair, him, the gap
v = V(760, 330, 7, 2.5, "B. A floor at 0.5, a half stair, a 0.5 gap")
for i in (2, 3, 4): v.box(i + 0.02, 0.42, i + 0.98, 0.5, FLOOR)
v.box(2, 0, 3, 0.5, ROCK); v.box(4, 0, 5, 0.5, ROCK); v.note(2.05, 0.18, "half block", "#fff")
for k in range(2): v.box(1 + k * 0.5, 0, 1.5 + k * 0.5, 0.25 * (k + 1), STAIR)
v.note(0.2, 0.75, "half stair: 0.5 up\nin one square"); v.note(0.2, -0.08, "0.5 is not walked: he steps 0.35 at most (READ)")
d.rectangle((v.X(3.15), v.Y(2.3), v.X(3.85), v.Y(0.5)), outline=INK, width=2); d.ellipse((v.X(3.35), v.Y(2.28), v.X(3.65), v.Y(2.0)), outline=INK, width=2); v.note(3.9, 2.3, "him, 1.8")
v.wall(5, 0, 1); v.wall(5, 1.5, 1, WOOD); v.wall(6, 0, 1); v.wall(6, 1, 1); v.wall(6, 2, 0.5); v.arm(5, 0, 1); v.arm(5, 1.5, 2.5)
d.rectangle((v.X(5.25), v.Y(1.5), v.X(5.75), v.Y(1.0)), outline=OK, width=3); v.note(5.05, -0.08, "a 0.5 gap: a slit.\nHe shoots through; no body fits", OK)
# C: the 20 degree hut, whole metres against half steps
def hut(ox, gy, level, cols, title, lines):
    s = 70; d.text((ox, gy - 320), title, fill=INK, font=f)
    def X(m): return ox + m * s
    def Y(m): return gy - m * s
    g = lambda x: -0.364 * (x - 0.5)
    for k in range(0, 8): y = Y(k / 2 - 1); d.line((X(-1), y, X(4.6), y), fill=GRID)
    d.polygon([(X(-1), Y(g(-1))), (X(4.6), Y(g(4.6))), (X(4.6), Y(-1.9)), (X(-1), Y(-1.9))], fill="#efe9e1", outline=None); d.line((X(-1), Y(g(-1)), X(4.6), Y(g(4.6))), fill=GROUND, width=4)
    for sq, ln in cols:
        top = level; foot = top - ln; gx = g(sq + 0.5)
        d.rectangle((X(sq + 0.25), Y(top), X(sq + 0.75), Y(max(foot, gx))), fill=WOOD, outline=INK, width=2)
        if foot < gx: d.rectangle((X(sq + 0.25), Y(gx), X(sq + 0.75), Y(foot)), fill="#d9ccb8", outline="#8a7f72")
        d.text((X(sq + 0.82), Y(top - 0.35)), f"{ln:g} m", fill=INK, font=fs)
    d.rectangle((X(0), Y(level + 0.22), X(3), Y(level)), fill=WOOD, outline=INK, width=2)             # beam line
    d.rectangle((X(0), Y(level + 0.30), X(3), Y(level + 0.22)), fill=FLOOR, outline=INK)
    for sq in (0, 2): d.rectangle((X(sq + 0.3), Y(level + 2.3), X(sq + 0.7), Y(level + 0.3)), fill=None, outline=INK, width=2)
    d.rectangle((X(0), Y(level + 2.38), X(3), Y(level + 2.3)), fill=FLOOR, outline=INK)
    up = level + 0.3 - g(0); d.line((X(-0.15), Y(g(0)), X(-0.15), Y(level + 0.3)), fill=NO if up > 0.35 else OK, width=3)
    d.text((X(-1.0), Y(level + 0.95)), f"{up:.2f} m up\nfrom uphill", fill=NO if up > 0.35 else OK, font=fs)
    for i, t in enumerate(lines): d.text((ox, gy + 140 + i * 18), t, fill=INK, font=fs)
hut(140, 720, 1.0, ((0, 1), (2, 2)), "C. The hut on 20 degrees, whole metres (before)", ("columns 1 and 2 m; the floor is 1.1 m over the uphill ground:", "a stair or a pull up (Space)"))
hut(830, 720, 0.5, ((0, 0.5), (2, 1.5)), "The same hut with half steps", ("columns 0.5 and 1.5 m; the floor is 0.6 m over the uphill ground:", "a half stair, or one pull up; the whole hut sits 0.5 lower"))
im.save(os.path.join(out, "13_half_steps.png")); print("ok")
