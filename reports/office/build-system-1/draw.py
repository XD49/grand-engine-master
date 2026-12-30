# BUILD-SYSTEM-1: rough pictures, shapes only. Each is written as SVG and PNG from the same list of shapes.
import math, os, sys
from PIL import Image, ImageDraw, ImageFont
OUT = sys.argv[1]; os.makedirs(OUT, exist_ok=True)
GROUND, WOOD, ROCK, GHOST, BAD, INK, SKY, FLOOR, SNOW = "#8a7f72", "#c9a36b", "#9aa0a6", "#3f9d5a", "#c8443a", "#222222", "#ffffff", "#e3c896", "#dfe8ee"
def font(sz):
    for f in ("arial.ttf", "segoeui.ttf"):
        try: return ImageFont.truetype(f, sz)
        except Exception: pass
    return ImageFont.load_default()
class Pic:
    def __init__(s, name, w, h, title): s.name, s.w, s.h, s.sh = name, w, h, []; s.text(14, 24, title, 19, bold=True)
    def rect(s, x, y, w, h, fill=None, line=INK, lw=1, dash=False): s.poly([(x, y), (x + w, y), (x + w, y + h), (x, y + h)], fill, line, lw, dash)
    def poly(s, pts, fill=None, line=INK, lw=1, dash=False): s.sh.append(("poly", pts, fill, line, lw, dash))
    def line(s, x0, y0, x1, y1, col=INK, lw=1, dash=False): s.sh.append(("line", (x0, y0, x1, y1), col, lw, dash))
    def text(s, x, y, t, sz=14, col=INK, bold=False, mid=False): s.sh.append(("text", (x, y), t, sz, col, bold, mid))
    def save(s):
        im = Image.new("RGB", (s.w * 2, s.h * 2), SKY); d = ImageDraw.Draw(im); k = 2
        svg = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{s.w}" height="{s.h}" viewBox="0 0 {s.w} {s.h}" font-family="Arial, sans-serif"><rect width="100%" height="100%" fill="{SKY}"/>']
        def dashed(x0, y0, x1, y1, col, lw):
            n = max(1, int(math.hypot(x1 - x0, y1 - y0) / 9))
            for i in range(0, n, 2): d.line([(k * (x0 + (x1 - x0) * i / n), k * (y0 + (y1 - y0) * i / n)), (k * (x0 + (x1 - x0) * (i + 1) / n), k * (y0 + (y1 - y0) * (i + 1) / n))], fill=col, width=lw * k)
        for sh in s.sh:
            if sh[0] == "poly":
                _, pts, fill, line, lw, dash = sh
                if fill: d.polygon([(k * x, k * y) for x, y in pts], fill=fill)
                if line:
                    for i in range(len(pts)):
                        a, b = pts[i], pts[(i + 1) % len(pts)]
                        if dash: dashed(a[0], a[1], b[0], b[1], line, lw)
                        else: d.line([(k * a[0], k * a[1]), (k * b[0], k * b[1])], fill=line, width=lw * k)
                svg.append(f'<polygon points="{" ".join(f"{x:.1f},{y:.1f}" for x, y in pts)}" fill="{fill or "none"}" stroke="{line or "none"}" stroke-width="{lw}"{" stroke-dasharray=\"5 4\"" if dash else ""}/>')
            elif sh[0] == "line":
                _, (x0, y0, x1, y1), col, lw, dash = sh
                if dash: dashed(x0, y0, x1, y1, col, lw)
                else: d.line([(k * x0, k * y0), (k * x1, k * y1)], fill=col, width=lw * k)
                svg.append(f'<line x1="{x0:.1f}" y1="{y0:.1f}" x2="{x1:.1f}" y2="{y1:.1f}" stroke="{col}" stroke-width="{lw}"{" stroke-dasharray=\"5 4\"" if dash else ""}/>')
            else:
                _, (x, y), t, sz, col, bold, mid = sh; f = font(sz * k)
                tx = k * x - (d.textlength(t, font=f) / 2 if mid else 0); d.text((tx, k * y - sz * k * 0.8), t, fill=col, font=f)
                if bold: d.text((tx + 1, k * y - sz * k * 0.8), t, fill=col, font=f)
                svg.append(f'<text x="{x:.1f}" y="{y:.1f}" font-size="{sz}" fill="{col}"{" font-weight=\"bold\"" if bold else ""}{" text-anchor=\"middle\"" if mid else ""}>{t.replace("&", "&amp;").replace("<", "&lt;")}</text>')
        svg.append("</svg>"); open(os.path.join(OUT, s.name + ".svg"), "w", encoding="utf-8").write("\n".join(svg))
        im.resize((s.w, s.h), Image.LANCZOS).save(os.path.join(OUT, s.name + ".png"), optimize=True)
M = 46  # pixels a metre
class Side:
    """a side view: x in squares to the right, y in metres up from the build's level 0"""
    def __init__(s, pic, ox, oy): s.p, s.ox, s.oy = pic, ox, oy
    def X(s, x): return s.ox + x * M
    def Y(s, y): return s.oy - y * M
    def ground(s, pts, fill=GROUND, bottom=None):
        b = bottom if bottom is not None else s.p.h - 38
        q = [(s.X(x), s.Y(y)) for x, y in pts]; out = [q[0]]
        for (x0, y0), (x1, y1) in zip(q, q[1:]):   # the land is cut where it meets the base line, never bent
            if y1 > b and y0 <= b: out.append((x0 + (x1 - x0) * (b - y0) / (y1 - y0), b)); break
            out.append((x1, y1))
        s.p.poly(out + [(out[-1][0], b), (q[0][0], b)], fill, INK, 1)
    def levels(s, x0, x1, ys, right=False):
        for y in ys: s.p.line(s.X(x0), s.Y(y), s.X(x1), s.Y(y), "#9bb7d4", 1, True); s.p.text(s.X(x1) + 6 if right else s.X(x0) - 46, s.Y(y) + 4, f"level {y}", 11, "#5c7fa3")
    def column(s, sq, top, length, g, col=WOOD, w=0.5):
        """a column in square sq, its top at 'top', 'length' whole metres; g(x) = ground height: what is under the ground is drawn pale"""
        x0 = sq + 0.5 - w / 2; foot = top - length; cut = min(g(x0), g(x0 + w))
        s.p.rect(s.X(x0), s.Y(top), w * M, (top - max(foot, cut)) * M, col)
        hi = max(g(x0), g(x0 + w))
        if foot < hi: s.p.poly([(s.X(x0), s.Y(g(x0))), (s.X(x0 + w), s.Y(g(x0 + w))), (s.X(x0 + w), s.Y(foot)), (s.X(x0), s.Y(foot))], "#b9aa97", INK, 1, True)
        for m in range(1, length): s.p.line(s.X(x0), s.Y(top - m), s.X(x0 + w), s.Y(top - m), INK, 1)
    def beam(s, sq, top, n=2, col=WOOD): s.p.rect(s.X(sq) + 1, s.Y(top), n * M - 2, 0.22 * M, col, INK, 1)
    def floor(s, sq, top, n=1, col=FLOOR):
        for i in range(n): s.p.rect(s.X(sq + i) + 1, s.Y(top), M - 2, 0.1 * M, col, INK, 1)
    def wall(s, sq, base, h=1, col=WOOD):
        for i in range(h): s.p.rect(s.X(sq + 0.25), s.Y(base + i + 1), 0.5 * M, M, col, INK, 1)
    def rock(s, sq, top, g):
        low = min(g(sq), g(sq + 1)); s.p.rect(s.X(sq), s.Y(top), M, (top - low) * M, ROCK, INK, 1)
    def note(s, x, y, t, col=INK, sz=13, mid=True): s.p.text(s.X(x), s.Y(y), t, sz, col, mid=mid)
    def squares(s, x0, x1, y):
        for x in range(x0, x1 + 1): s.p.line(s.X(x), s.Y(y) + 3, s.X(x), s.Y(y) - 3, "#9bb7d4", 1)
def legend(p, y, items):
    x = 14
    for col, t in items: p.rect(x, y - 11, 16, 12, col); p.text(x + 22, y, t, 12); x += 40 + len(t) * 6.0

# ---------- 1. a slope
p = Pic("1_slope_20", 900, 470, "1. A hut on a 20 degree slope: the land stays, the columns go down to it"); s = Side(p, 400, 240)
t = math.tan(math.radians(20)); g = lambda x: -(x) * t
s.ground([(-8, g(-8)), (10, g(10))]); s.levels(-0.6, 3.6, [0, 1, 2], right=True); s.squares(0, 3, 0)
s.column(0, 0, 1, g); s.column(2, 0, 2, g)
s.beam(0, 0, 2); s.floor(2, 0, 1); s.p.rect(s.X(2) + 1, s.Y(0), M - 2, 0.22 * M, WOOD)
s.wall(0, 0, 2); s.wall(2, 0, 2); s.beam(0, 2, 2); s.p.rect(s.X(2) + 1, s.Y(2), M - 2, 0.22 * M, WOOD)
s.note(-4.6, 2.4, "the first piece fixes level 0", sz=12); s.p.line(s.X(-3.4), s.Y(2.25), s.X(0.2), s.Y(0.05), INK, 1)
s.note(4.6, -0.6, "2 m column: its foot sinks 1.2 m at most", sz=12, mid=False); s.p.line(s.X(4.5), s.Y(-0.6), s.X(2.8), s.Y(-1.5), INK, 1)
s.note(-3.2, -2.6, "1 m column, almost all in the earth", "#ffffff", 12); s.p.line(s.X(-2.2), s.Y(-2.3), s.X(0.3), s.Y(-0.7), "#ffffff", 1)
s.note(4.9, 0.3, "open underneath: 1.1 m at this edge", sz=12, mid=False)
legend(p, 455, [(WOOD, "column, beam, wall"), (FLOOR, "floor"), ("#b9aa97", "a foot in the ground"), (GROUND, "the land, never changed")]); p.save()

# ---------- 2. a cliff   (30 Dec: the beam reach is 10 m from its column; pictures 2 to 4 drawn smaller)
M = 34
p = Pic("2_cliff_overhang", 900, 430, "2. Off a cliff: a beam goes 9 squares past the last column, a floor 1 more"); s = Side(p, 150, 190)
g = lambda x: 0.0 if x <= 1.2 else -9.0
s.ground([(-4, 0), (1.2, 0), (1.25, -5.4), (4, -5.6), (22, -5.6)]); s.levels(-3, 12.4, [1]); s.squares(-2, 12, 1)
s.column(-2, 1, 1, g); s.column(0, 1, 1, g)
for b in range(-2, 10, 2): s.beam(b, 1, 2)
s.floor(10, 1, 1); s.wall(9, 1, 1); s.wall(-2, 1, 1)
for i in range(9): s.note(1.5 + i, 1.45 if i < 8 else 2.25, str(i + 1), GHOST, 13)
s.note(10.5, 1.45, "1", "#5c7fa3", 13)
s.p.rect(s.X(11) + 1, s.Y(1), M - 2, 0.1 * M, None, BAD, 2, True); s.note(11.5, 1.45, "no", BAD, 13)
s.note(7.5, 3.0, "a wall may stand this far out: on a beam", sz=12); s.note(12.2, 0.45, "floor only: walk on it, no wall", sz=12, mid=False)
s.note(-0.9, -0.9, "last column", "#ffffff", 12)
legend(p, 415, [(WOOD, "beam, column, wall"), (FLOOR, "floor"), (BAD, "refused: too far")]); p.save()

# ---------- 3. a hollow
p = Pic("3_deck_over_hollow", 900, 430, "3. A deck over a hollow: 9 squares of beam from each column, 18 clear between them"); s = Side(p, 70, 170)
def g(x): return -4.6 * math.sin(math.pi * min(max((x - 2) / 18.0, 0), 1)) if 2 < x < 20 else 0.0
s.ground([(-1.5, 0)] + [(x / 4, g(x / 4)) for x in range(8, 81)] + [(23.5, 0)]); s.levels(0, 22.4, [1]); s.squares(0, 22, 1)
s.column(1, 1, 1, g); s.column(20, 1, 1, g)
for b in range(1, 21, 2): s.beam(b, 1, 2)
for i, lab in enumerate("123456789987654321"): s.note(2.5 + i, 1.45, lab, GHOST, 13)
s.wall(1, 1, 1); s.wall(20, 1, 1)
s.note(11, -1.6, "nothing touches the hollow", "#ffffff", 13)
s.note(11, 2.7, "walls may stand anywhere on the beams", sz=12)
s.note(11, -5.3, "Gnaw one column and its half falls: 9 squares.", "#ffffff", 12)
legend(p, 415, [(WOOD, "beam, column, wall"), (GROUND, "the land")]); p.save()

# ---------- 4. the rule
p = Pic("4_the_rule", 900, 560, "4. The rule: what holds, counted in squares")
rows = [("A floor alone: 1 square past what holds it.", "f"), ("Along a log beam: 9 squares past its column (10 m of beam).", "o"), ("Between two columns: 9 from each, so 18 clear.", "b"), ("A wall or a column stands on a beam, not on a floor. A floor beside a beam gets its 1.", "w")]
for r, (txt, kind) in enumerate(rows):
    s = Side(p, 70, 122 + r * 125); p.text(14, 62 + r * 125, txt, 14, bold=True); g = lambda x: -1.0
    s.p.line(s.X(-0.5), s.Y(-1), s.X(23), s.Y(-1), GROUND, 3)
    if kind == "f":
        s.column(1, 0, 1, g); s.floor(0, 0, 3); s.note(0.5, 0.3, "1", "#5c7fa3"); s.note(2.5, 0.3, "1", "#5c7fa3")
        s.p.rect(s.X(3) + 1, s.Y(0), M - 2, 0.1 * M, None, BAD, 2, True); s.note(3.5, 0.3, "no", BAD)
    if kind == "o":
        s.column(0, 0, 1, g)
        for b in range(0, 10, 2): s.beam(b, 0, 2)
        for i in range(9): s.note(1.5 + i, 0.3, str(i + 1), GHOST)
        s.p.rect(s.X(10) + 1, s.Y(0), 2 * M - 2, 0.22 * M, None, BAD, 2, True); s.note(11, 0.3, "no", BAD)
    if kind == "b":
        s.column(0, 0, 1, g); s.column(19, 0, 1, g)
        for b in range(0, 20, 2): s.beam(b, 0, 2)
        for i, lab in enumerate("123456789987654321"): s.note(1.5 + i, 0.3, lab, GHOST)
    if kind == "w":
        s.column(0, 0, 1, g); s.beam(0, 0, 2); s.beam(2, 0, 2); s.wall(3, 0, 1); s.floor(4, 0, 1); s.note(4.5, 0.3, "1", "#5c7fa3")
        s.column(8, 0, 1, g); s.floor(8, 0, 2); s.p.rect(s.X(9.25), s.Y(1), 0.5 * M, M, None, BAD, 2, True); s.note(10.3, 0.45, "no wall on a floor", BAD, mid=False)
p.save()
M = 46

# ---------- 5. two turned builds from above
p = Pic("5_two_builds_from_above", 900, 520, "5. Two builds from above, one turned 30 degrees, on the machines' map of 1 m squares")
ox, oy = 90, 70
for i in range(17): p.line(ox + i * M, oy, ox + i * M, oy + 9 * M, "#d5dbe1", 1)
for j in range(10): p.line(ox, oy + j * M, ox + 16 * M, oy + j * M, "#d5dbe1", 1)
def build(cx, cy, deg, n, cols):
    a = math.radians(deg); ca, sa = math.cos(a), math.sin(a)
    def W(u, v): return (ox + (cx + u * ca - v * sa) * M, oy + (cy + u * sa + v * ca) * M)
    marked = set()
    for (i, j) in cols:
        pts = [W(i + 0.25 + du, j + 0.25 + dv) for du, dv in ((0, 0), (0.5, 0), (0.5, 0.5), (0, 0.5))]
        xs = [(q[0] - ox) / M for q in pts]; ys = [(q[1] - oy) / M for q in pts]
        for mx in range(int(math.floor(min(xs))), int(math.floor(max(xs))) + 1):
            for my in range(int(math.floor(min(ys))), int(math.floor(max(ys))) + 1): marked.add((mx, my))
    for mx, my in marked: p.rect(ox + mx * M, oy + my * M, M, M, "#f1c9c5", None)
    p.poly([W(0, 0), W(n, 0), W(n, n), W(0, n)], None, INK, 2)
    for i in range(1, n): p.line(*W(i, 0), *W(i, n), "#888888", 1); p.line(*W(0, i), *W(n, i), "#888888", 1)
    for (i, j) in cols: p.poly([W(i + 0.25 + du, j + 0.25 + dv) for du, dv in ((0, 0), (0.5, 0), (0.5, 0.5), (0, 0.5))], WOOD, INK, 1)
    return len(marked)
n1 = build(1, 2, 0, 5, [(0, 0), (4, 0), (0, 4), (4, 4), (2, 2)]); n2 = build(10, 1.2, 30, 5, [(0, 0), (4, 0), (0, 4), (4, 4), (2, 2)])
p.text(ox + 3.5 * M, oy + 8.3 * M, f"straight: 5 columns close {n1} map squares", 13, mid=True)
p.text(ox + 11 * M, oy + 8.3 * M, f"turned 30: 5 columns close {n2} map squares", 13, mid=True)
p.text(ox + 7.1 * M, oy + 1.2 * M, "the gap between", 12, mid=True); p.text(ox + 7.1 * M, oy + 1.55 * M, "two builds is", 12, mid=True); p.text(ox + 7.1 * M, oy + 1.9 * M, "never square", 12, mid=True)
legend(p, 505, [(WOOD, "a column, in the middle of its square"), ("#f1c9c5", "closed on the machines' map; the rest under the floor is open to them")]); p.save()

# ---------- 6. the ghost   (30 Dec: beam reach 10 m; pictures 6 and 7 drawn smaller)
M = 34
p = Pic("6_ghost_before_placing", 900, 430, "6. What he is shown before he clicks"); s = Side(p, 110, 150)
t = math.tan(math.radians(20)); g = lambda x: -(x - 1) * t - 0.2
s.ground([(-2, g(-2)), (19, g(19))]); s.levels(0, 16.5, [1]); s.squares(0, 16, 1)
s.column(1, 1, 2, g)
for b in range(1, 11, 2): s.beam(b, 1, 2)
for i in range(9): s.note(2.5 + i, 1.45, str(i + 1), GHOST)
s.p.rect(s.X(11) + 1, s.Y(1), 2 * M - 2, 0.22 * M, "#f6d5d2", BAD, 2, True); s.note(9.0, 2.3, "beam: 11 past the column (9 at most): set a column", BAD, 13, mid=False)
x0 = 12.25; gb = g(x0 + 0.25) - 0.3; s.p.rect(s.X(x0), s.Y(0.78), 0.5 * M, (0.78 - gb) * M, "#cfe9d6", GHOST, 2, True)
s.p.poly([(s.X(x0), s.Y(g(x0))), (s.X(x0 + 0.5), s.Y(g(x0 + 0.5))), (s.X(x0 + 0.5), s.Y(gb)), (s.X(x0), s.Y(gb))], "#a9cdb3", GHOST, 1, True)
s.note(13.2, 0.2, "column: 5.5 m", GHOST, 13, mid=False); s.note(13.2, -0.3, "0.3 m of it in the ground", GHOST, 13, mid=False)
legend(p, 415, [("#cfe9d6", "it fits: length, how much sinks, how far from its support"), ("#f6d5d2", "it does not: why, in words")]); p.save()

# ---------- 7. what falls
p = Pic("7_what_falls", 900, 430, "7. A column is gnawed: a 20 m row on two end columns loses 10 m"); s = Side(p, 90, 250)
t = math.tan(math.radians(6)); g = lambda x: -(x) * t - 0.6
s.ground([(-2, g(-2)), (23, g(23))])
s.column(0, 0, 1, g); s.p.rect(s.X(19.25), s.Y(0), 0.5 * M, (-g(19.5)) * M, None, BAD, 2, True); s.note(19.5, -1.6, "X", BAD, 20)
for b in range(0, 20, 2): s.beam(b, 0, 2, WOOD if b < 10 else '#f6d5d2')
for i in range(20): s.wall(i, 0, 1, WOOD if i <= 9 else "#f6d5d2")
for k, lab in enumerate(("1st", "2nd", "3rd", "4th", "5th")): s.note(19 - 2 * k, 1.5, lab, BAD, 14)
s.note(5.0, 1.5, "holds: the column's square and 9 more", GHOST, 13)
for i in range(9): s.note(1.5 + i, -0.75, str(i + 1), GHOST, 12)
s.note(10.2, 3.6, "creaks 0.6 s, then falls, nearest the break first,", BAD, 13, mid=False); s.note(10.2, 3.1, "a beam every 0.3 s; walls and the floors beside go with it", BAD, 13, mid=False)
s.note(0, 3.6, "Columns 10 m apart or closer back each other up:", INK, 13, mid=False); s.note(0, 3.1, "then one gnawed column drops nothing.", INK, 13, mid=False)
legend(p, 415, [(WOOD, "holds"), ("#f6d5d2", "falls"), (BAD, "the gnawed column")]); p.save()
M = 46
# ---------- 8. roofs from above
p = Pic("8_roofs_from_above", 1260, 470, "8. Roofs from above: where a beam goes so the roof holds")
WALL = "#a98250"
def room(ox, oy, n, beams, title, note):
    for i in range(n):
        for j in range(n):
            edge = i in (0, n - 1) or j in (0, n - 1)
            p.rect(ox + i * M, oy + j * M, M, M, WALL if edge else FLOOR, INK, 1)
    for (i, j) in beams: p.rect(ox + i * M + 2, oy + j * M + M * 0.26, 2 * M - 4, M * 0.48, WOOD, INK, 2)
    p.text(ox + n * M / 2, oy - 12, title, 14, mid=True, bold=True); p.text(ox + n * M / 2, oy + n * M + 20, note, 12, mid=True)
ox = 40; room(ox, 90, 5, [], "5 x 5, no beam", "the middle square falls"); p.rect(ox + 2 * M, 90 + 2 * M, M, M, "#f6d5d2", BAD, 2, True); p.text(ox + 2.5 * M, 90 + 2.6 * M, "falls", 12, BAD, mid=True)
ox = 320; room(ox, 90, 5, [(0, 2)], "5 x 5, 1 beam", "1 beam from a wall top: all holds")
p.text(ox + 1.5 * M, 90 + 2.62 * M, "1", 13, GHOST, mid=True); p.text(ox + 2.5 * M, 90 + 2.62 * M, "floor: 1", 12, GHOST, mid=True)
ox = 600; room(ox, 68, 6, [(0, 2), (2, 2)], "6 x 6, 2 beams", "2 beams from one wall: all holds")
for k, lab in enumerate("123"): p.text(ox + (1.5 + k) * M, 68 + 2.62 * M, lab, 13, GHOST, mid=True)
p.text(14, 400, "The first beam lies on the wall top: the wall is its column. Every floor square is then 1 from a wall top or a beam, corners counted.", 13)
p.text(14, 420, "An 8 x 8 room (6 clear inside) takes two beam lines of 4 beams each. Bigger rooms: a line on every third row; no column inside up to 18 clear.", 13)
M = 26; ox = 915; room(ox, 68, 12, [(i, j) for j in (2, 5, 8) for i in range(0, 12, 2)], "12 x 12, 18 beams, no column inside", "3 lines wall to wall (a beam reaches 10 m from a wall): all holds"); M = 46
legend(p, 455, [(WALL, "wall top, with a floor unit on it"), (FLOOR, "floor unit over the room"), (WOOD, "beam, 2 long")]); p.save()
print(sorted(os.listdir(OUT)))
