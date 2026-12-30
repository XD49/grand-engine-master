# Pictures 2, 3, 4, 6, 7, 8, 12 drawn again for the DECIDED rule with braces (30 Dec): bare beam 4 m, lone column 8 m, braces, walls as braces, both ends.
# Shapes and counts only; the numbers are from rules_brace.txt (the count) and frame2d*.txt (the calculation).   python draw17.py <out folder>
import sys, os
from PIL import Image, ImageDraw, ImageFont
def F(n):
    for p in ("C:/Windows/Fonts/arial.ttf", "DejaVuSans.ttf"):
        try: return ImageFont.truetype(p, n)
        except Exception: pass
    return ImageFont.load_default()
f, fs, fb = F(15), F(13), F(22)
INK, WOOD, COL, BR, GRID, OK, NO, GROUND, WALL, ROCK, GHOST = "#222", "#c9a56b", "#a98250", "#7a4f2a", "#d5dde6", "#2e9e4f", "#c8362e", "#8a7f72", "#dcc7a0", "#b9b2a8", "#5b8fd9"
out = sys.argv[1]
class V:                                   # a side view: x in squares, y in metres
    def __init__(s, d, ox, gy, S=30): s.d, s.ox, s.gy, s.S = d, ox, gy, S
    def X(s, x): return s.ox + x * s.S
    def Y(s, y): return s.gy - y * s.S
    def ground(s, x0, x1, y=0): s.d.line((s.X(x0), s.Y(y), s.X(x1), s.Y(y)), fill=GROUND, width=4)
    def rock(s, x0, x1, y0, y1): s.d.rectangle((s.X(x0), s.Y(y1), s.X(x1), s.Y(y0)), fill=ROCK, outline=GROUND)
    def col(s, x, y0, y1, fill=COL, out=INK): s.d.rectangle((s.X(x + 0.32), s.Y(y1), s.X(x + 0.68), s.Y(y0)), fill=fill, outline=out)
    def wall(s, x, y0, y1, fill=WALL, out=INK): s.d.rectangle((s.X(x + 0.04), s.Y(y1), s.X(x + 0.96), s.Y(y0)), fill=fill, outline=out)
    def beam(s, x0, x1, y, fill=WOOD, out=INK):
        for i in range(x0, x1 + 1): s.d.rectangle((s.X(i), s.Y(y) - 4, s.X(i + 1), s.Y(y) + 4), fill=fill, outline=out)
    def brace(s, x, y, up=True, fill=BR, w=4):  # in the bay from square x to x+1, from y to y+1
        a, b = ((x + 0.5, y), (x + 1.5, y + 1)) if up else ((x + 0.5, y + 1), (x + 1.5, y))
        s.d.line((s.X(a[0]), s.Y(a[1]), s.X(b[0]), s.Y(b[1])), fill=fill, width=w)
    def t(s, x, y, text, fill=INK, font=None): s.d.text((s.X(x), s.Y(y)), text, fill=fill, font=font or fs)
def page(w, h, title, sub=""):
    im = Image.new("RGB", (w, h), "white"); d = ImageDraw.Draw(im); d.text((20, 12), title, fill=INK, font=fb)
    if sub: d.text((20, 42), sub, fill=INK, font=fs)
    return im, d
# ---------- 2: off a cliff
im, d = page(1180, 560, "2. Off a cliff (wood)", "The same counts, with the last column on the last square of rock. Floor squares go 1 past a beam.")
for i, (ttl, n, knee, note) in enumerate((("Bare beam", 4, 0, "3 m past the column, a floor 1 more"), ("A knee brace from the column", 5, 1, "4 m past the column. Two in a line: 5 m"), ("A truss 2 m deep on three braced columns", 12, 2, "three rows, a brace in every bay: 11 m past the last column"))):
    v = V(d, (130, 690, 190)[i], (230, 230, 520)[i], 30)
    v.rock(-3 if i < 2 else -5, 1, -0.8, 0); v.ground(-3 if i < 2 else -5, 1, 0)
    if i < 2:
        v.col(0, 0, 2); v.beam(0, n - 1, 2)
        if knee: v.brace(0, 1, True)
        v.d.rectangle((v.X(n), v.Y(2) - 3, v.X(n + 1), v.Y(2) + 3), fill="#e9e2d0", outline=INK); v.t(n + 1.15, 2.3, "floor", font=fs)
        v.t(n - 1.6, 1.6, f"{n - 1} m out", OK, f); v.t(-3, 3.9, ttl, font=f); v.t(-3, 3.35, note)
    else:
        for c in (-2, -1, 0): v.col(c, 0, 4)
        for c in (-2, -1):
            for y in range(4): v.brace(c, y, (y + c) % 2 == 0, w=3)
        for r in (2, 3, 4): v.beam(-2, 11, r)
        for r in (2, 3):
            for x in range(0, 11): v.brace(x, r, (x + r) % 2 == 0, w=3)
        v.t(9.4, 1.6, "11 m out", OK, f); v.t(-5, 5.9, ttl, font=f); v.t(-5, 5.35, note)
im.save(os.path.join(out, "2_cliff_overhang.png"))
# ---------- 3: over a hollow
im, d = page(1180, 650, "3. A deck over a hollow (wood)", "A whole row between two supports gets ONE square more, where the two counts meet. Metres from column to column.")
for i, (ttl, D, deep, ncol, note, calc) in enumerate((("Bare beam", 8, 0, 1, "4 from each end, and the one square more", 10), ("Trussed 1 m deep, each end on two braced columns", 16, 1, 2, "8 from each end. On lone columns a truss earns nothing: 8 m", 24), ("Trussed 2 m deep, each end on three braced columns", 24, 2, 3, "12 from each end", 26))):
    v = V(d, 150, 190 + i * 200, 30); top = 2 + deep
    v.ground(-4, 0.2, 0); v.ground(D + 0.8, D + 5, 0); v.d.line((v.X(0.2), v.Y(0), v.X(2), v.Y(-0.6), v.X(D - 1), v.Y(-0.6), v.X(D + 0.8), v.Y(0)), fill=GROUND, width=3)
    for c in range(ncol):
        for x in (-c, D + c): v.col(x, 0, top)
        if c:
            for y in range(top): v.brace(-c, y, (y + c) % 2 == 0, w=3); v.brace(D + c - 1, y, (y + c) % 2 == 1, w=3)
    for r in range(deep + 1): v.beam(-(ncol - 1), D + ncol - 1, 2 + r)
    for r in range(deep):
        for x in range(D): v.brace(x, 2 + r, (x + r) % 2 == 0, w=3)
    v.t(-4.4, top + 1.55, ttl, font=f); v.t(-4.4, top + 0.95, note)
    v.t(D + ncol + 0.3, top + 0.3, f"{D} m", OK, f); v.t(D + ncol + 0.3, top - 0.4, f"calculated: {calc} m", "#666")
im.save(os.path.join(out, "3_deck_over_hollow.png"))
# ---------- 4: the rule
im, d = page(1280, 760, "4. The rule (decided 30 Dec; wood)", "A piece holds if what it stands on holds. What a count gives is on the ghost before placing.")
def panel(i, ttl, note):
    px, py = 20 + (i % 4) * 315, 80 + (i // 4) * 340; d.rectangle((px, py, px + 300, py + 320), outline=GRID)
    d.text((px + 10, py + 8), ttl, fill=INK, font=f)
    for j, ln in enumerate(note.split("\n")): d.text((px + 10, py + 258 + j * 17), ln, fill=INK, font=fs)
    return px, py
px, py = panel(0, "1. A floor alone: 1 square", "1 past what holds it, corners too.\nOne column holds 3 by 3. (from above)")
for i in range(5):
    for j in range(5):
        okc = 1 <= i <= 3 and 1 <= j <= 3; d.rectangle((px + 60 + i * 36, py + 50 + j * 36, px + 96 + i * 36, py + 86 + j * 36), fill="#e9e2d0" if okc else "#f6d9d6", outline=INK)
d.ellipse((px + 60 + 2 * 36 + 9, py + 50 + 2 * 36 + 9, px + 60 + 3 * 36 - 9, py + 50 + 3 * 36 - 9), fill=COL, outline=INK)
px, py = panel(1, "2. A bare beam: 4 m", "The column's square and 3 more,\nonly along its own straight row.")
v = V(d, px + 40, py + 200, 36); v.ground(-0.5, 6); v.col(0, 0, 2); v.beam(0, 3, 2); v.beam(4, 4, 2, "#f6d9d6", NO); v.t(1, 3, "4 m", OK, f)
px, py = panel(2, "3. A knee brace: 5 m, 6 m", "The beam counts from where a brace\nmeets it. Two in a line at most.\nIts foot on a column, wall or rock.")
v = V(d, px + 30, py + 200, 36); v.ground(-0.5, 7); v.col(0, 0, 2); v.beam(0, 5, 2); v.brace(0, 0, True); v.brace(1, 1, True); v.t(2.6, 3, "6 m", OK, f)
px, py = panel(3, "4. Braced together counts as one", "Rows with a brace in every bay:\n2 rows 8 m, 3 rows 12 m. No more\nthan the columns braced under them.")
v = V(d, px + 50, py + 200, 26); v.ground(-1.5, 9); v.col(0, 0, 3); v.col(-1, 0, 3)
for y in range(3): v.brace(-1, y, y % 2 == 0, w=3)
for r in (2, 3): v.beam(-1, 7, r)
for x in range(7): v.brace(x, 2, x % 2 == 0, w=3)
v.t(3, 4.3, "8 m", OK, f)
px, py = panel(4, "5. Up: 8 m, 16 m, 24 m", "A lone column 8 m. Two with a brace\nin every metre 16 m, three 24 m.\nA tie beam with no brace: nothing.")
v = V(d, px + 30, py + 240, 7.6)
for k, (n, h) in enumerate(((1, 8), (2, 16), (3, 24))):
    x0 = 2 + k * 11
    for c in range(n): v.d.rectangle((v.X(x0 + c * 2.4), v.Y(h), v.X(x0 + c * 2.4 + 0.8), v.Y(0)), fill=COL, outline=INK)
    for c in range(n - 1):
        for y in range(0, h, 2): v.d.line((v.X(x0 + c * 2.4 + 0.8), v.Y(y if (y // 2) % 2 == 0 else y + 2), v.X(x0 + (c + 1) * 2.4), v.Y(y + 2 if (y // 2) % 2 == 0 else y)), fill=BR, width=2)
    v.t(x0 - 1, h + 3.3, f"{h} m", OK, f)
v.ground(0, 36)
px, py = panel(5, "6. Held at both ends: 1 more", "A whole row between two supports\ngets one square more: 8 m bare.\nA gnawed end: back to 4 m.")
v = V(d, px + 22, py + 200, 28); v.ground(-0.5, 9.5); v.col(0, 0, 2); v.col(8, 0, 2); v.beam(0, 3, 2); v.beam(5, 8, 2); v.beam(4, 4, 2, "#bfe3c8", OK); v.t(3.7, 3, "8 m", OK, f)
px, py = panel(6, "7. A wall is a brace, and heavy", "A wall fills its bay as a brace does.\nA square then costs half as much\nagain. A door or window does not fill.")
v = V(d, px + 50, py + 200, 26); v.ground(-1.5, 9); v.col(0, 0, 3); v.col(-1, 0, 3)
for y in range(3): v.brace(-1, y, y % 2 == 0, w=3)
for x in range(0, 5): v.wall(x, 2, 3)
for r in (2, 3): v.beam(-1, 4, r)
v.t(2, 4.3, "5 m", OK, f)
px, py = panel(7, "8. What stands on a beam", "It takes its height off the reach:\na 2 m wall stands 2 m out on a bare\nbeam. Never on a plain floor.")
v = V(d, px + 40, py + 200, 36); v.ground(-0.5, 6); v.col(0, 0, 2); v.beam(0, 3, 2); v.wall(1, 2, 4); v.wall(3, 2, 4, "#f6d9d6", NO); v.t(1, 4.6, "holds", OK); v.t(3, 4.6, "falls", NO)
im.save(os.path.join(out, "4_the_rule.png"))
# ---------- 6: the ghost
im, d = page(1240, 430, "6. The ghost before placing (wood)", "Blue = the piece being aimed. It says what the count gives, or why not.")
def gpanel(i, ttl):
    px = 20 + i * 305; d.rectangle((px, 75, px + 292, 415), outline=GRID); d.text((px + 10, 83), ttl, fill=INK, font=f); return px
px = gpanel(0, "A beam square"); v = V(d, px + 40, 300, 36); v.ground(-0.5, 6); v.col(0, 0, 2); v.beam(0, 1, 2); v.beam(2, 2, 2, "#cfe0f7", GHOST)
d.text((px + 14, 330), "\"beam: 1 m more after this\"", fill=GHOST, font=f); d.text((px + 14, 356), "Past the count: \"too far: 5 of 4 m.\nA brace here would hold it\"", fill=NO, font=fs)
px = gpanel(1, "A brace"); v = V(d, px + 40, 300, 36); v.ground(-0.5, 6); v.col(0, 0, 2); v.beam(0, 3, 2); v.brace(0, 1, True, GHOST)
d.text((px + 14, 330), "\"knee brace: this beam 5 m\"", fill=GHOST, font=f); d.text((px + 14, 356), "In a truss: \"braced: 8 m\" or\n\"one brace missing 2 squares back\"", fill=INK, font=fs)
px = gpanel(2, "A column"); v = V(d, px + 60, 310, 22); v.ground(-0.5, 6); v.col(0, 0, 7); v.col(0, 7, 8, "#cfe0f7", GHOST); v.col(2, 0, 8); v.col(2, 8, 9, "#f6d9d6", NO)
d.text((px + 14, 330), "\"column: 8 m, the most alone\"", fill=GHOST, font=f); d.text((px + 14, 356), "Higher: \"too high for one column.\nBrace it to a second: 16 m\"", fill=NO, font=fs)
px = gpanel(3, "A wall on a beam"); v = V(d, px + 40, 300, 36); v.ground(-0.5, 6); v.col(0, 0, 2); v.beam(0, 3, 2); v.wall(1, 2, 3); v.wall(1, 3, 4, "#cfe0f7", GHOST)
d.text((px + 14, 330), "\"wall: 0.5 m more up here\"", fill=GHOST, font=f); d.text((px + 14, 356), "On a plain floor: \"a wall needs a\nbeam, a wall, a column or rock\"", fill=NO, font=fs)
im.save(os.path.join(out, "6_ghost_before_placing.png"))
# ---------- 7: what falls
im, d = page(1240, 640, "7. What falls when a machine gnaws one piece (wood; the count, rules_brace.txt)", "Red = falls. The gnawed piece is marked with a cross.")
def cross(v, x, y): v.d.line((v.X(x) - 8, v.Y(y) - 8, v.X(x) + 8, v.Y(y) + 8), fill=NO, width=4); v.d.line((v.X(x) - 8, v.Y(y) + 8, v.X(x) + 8, v.Y(y) - 8), fill=NO, width=4)
v = V(d, 110, 270, 34); v.t(-2.6, 5.3, "A truss 8 m, the first bay's brace gnawed: 4 m stays, 8 beam squares and 3 braces fall", font=f)
v.ground(-2.5, 9); v.col(0, 0, 3); v.col(-1, 0, 3)
for y in range(3): v.brace(-1, y, y % 2 == 0, w=3)
for r in (2, 3): v.beam(-1, 3, r); v.beam(4, 7, r, "#f6d9d6", NO)
for x in range(1, 7): v.brace(x, 2, x % 2 == 0, NO if x >= 4 else BR, 3)
cross(v, 1, 2.5)
v = V(d, 620, 270, 34); v.ground(-0.5, 9.5); v.col(0, 0, 2); v.col(8, 0, 2, "#f6d9d6", NO); v.beam(0, 3, 2); v.beam(4, 8, 2, "#f6d9d6", NO); cross(v, 8.5, 1)
v.t(-0.3, 5.3, "A bridge 8 m, one end column gnawed: 4 m stays, 5 fall", font=f)
v = V(d, 110, 600, 15)
for k, (ttl, redfrom, cx, cy, note) in enumerate((("the lowest brace", 15, 1.6, 1, "the top 1 m falls"), ("one foot", -1, 0.5, 0.4, "that column, the other's top 8 m\nand the braces above 8 m fall"))):
    x0 = k * 22
    for c in (0, 2.2):
        gone = (k == 1 and c == 0)
        v.d.rectangle((v.X(x0 + c), v.Y(16), v.X(x0 + c + 0.8), v.Y(0)), fill="#f6d9d6" if gone else COL, outline=NO if gone else INK)
        if k == 0: v.d.rectangle((v.X(x0 + c), v.Y(16), v.X(x0 + c + 0.8), v.Y(15)), fill="#f6d9d6", outline=NO)
        if k == 1 and c: v.d.rectangle((v.X(x0 + c), v.Y(16), v.X(x0 + c + 0.8), v.Y(8)), fill="#f6d9d6", outline=NO)
    for y in range(0, 16):
        if k == 0 and y == 0: continue
        v.d.line((v.X(x0 + 0.8), v.Y(y if y % 2 == 0 else y + 1), v.X(x0 + 2.2), v.Y(y + 1 if y % 2 == 0 else y)), fill=NO if (k == 1 and y >= 8) else BR, width=2)
    cross(v, x0 + cx, cy); v.t(x0 + 4.5, 12, "A braced pair 16 m,\n" + ttl + " gnawed:", font=f); v.t(x0 + 4.5, 8.6, note)
v.ground(-2, 44)
v = V(d, 800, 600, 22); v.ground(-1, 8)
for x in range(5):
    for fl in range(2): v.wall(x, 2.5 + fl * 2, 4.5 + fl * 2)
for fl in range(3): v.beam(0, 4, 2.5 + fl * 2)
v.col(0, 0, 2.5, "#f6d9d6", NO); v.col(4, 2, 2.5); v.d.line((v.X(-1), v.Y(0), v.X(8), v.Y(0)), fill="white", width=6); v.d.line((v.X(-1), v.Y(-0.4), v.X(8), v.Y(2.3)), fill=GROUND, width=4); cross(v, 0.5, 1)
v.t(-1, 9.6, "A two-floor hut on a slope, a corner column gnawed:", font=f); v.t(-1, 8.7, "3 beam squares and 2 wall pieces of 291 fall (walls hang 1 sideways)")
im.save(os.path.join(out, "7_what_falls.png"))
# ---------- 8: roofs from above
im, d = page(1240, 520, "8. Flat roofs from above (wood, 4 m beam)", "Grey = wall. Brown = a beam line from wall to wall. Dot = a column inside. Roof squares hold 1 beside a wall top or a beam.")
def room(ox, n, lines, cols, ttl, note, S):
    for x in range(n):
        for y in range(n):
            edge = x in (0, n - 1) or y in (0, n - 1); d.rectangle((ox + x * S, 110 + y * S, ox + (x + 1) * S, 110 + (y + 1) * S), fill="#b8b8b8" if edge else "#f1ecdf", outline="#888")
    for y in lines: d.rectangle((ox, 110 + y * S + S * 0.3, ox + n * S, 110 + y * S + S * 0.7), fill=WOOD, outline=INK)
    for (x, y) in cols: d.ellipse((ox + x * S + 3, 110 + y * S + 3, ox + (x + 1) * S - 3, 110 + (y + 1) * S - 3), fill=COL, outline=INK)
    d.text((ox, 80), ttl, fill=INK, font=f)
    for j, ln in enumerate(note.split("\n")): d.text((ox, 120 + n * S + j * 17), ln, fill=INK, font=fs)
room(20, 4, [], [], "4 by 4", "no beam", 26); room(160, 5, [2], [], "5 by 5 to 7 by 7", "one beam line", 26); room(330, 8, [2, 5], [], "8 by 8 and 9 by 9", "two beam lines (8 m from\nwall to wall is the most)", 26)
room(580, 10, [2, 5, 7], [(5, 2), (5, 5), (5, 7)], "10 by 10", "three lines, each with one column\nunder its middle", 26); room(880, 12, [2, 5, 7, 9], [(6, 2), (6, 5), (6, 7), (6, 9)], "12 by 12", "four lines, four columns", 26)
im.save(os.path.join(out, "8_roofs_from_above.png"))
# ---------- 12: Valheim beside ours
im, d = page(1240, 560, "12. Ours beside Valheim, to one scale (wood)", "Ours bare, ours with braces, and Valheim on both readings (S the likelier). Metres.")
rows = [("Ours, bare", OK, (8, 3, 7)), ("Ours, braced (3 rows, 3 columns)", "#1d6b36", (24, 11, 23)), ("Valheim wood, reading S", "#8a8f98", (16, 6, 12)), ("Valheim core wood, S", "#6e737c", (20, 8, 16)), ("Valheim wood, reading M", "#b9bdc4", (36, 18, 36)), ("Valheim core wood, M", "#a2a6ad", (52, 26, 52))]
for g, gt in enumerate(("A column, how high", "A beam out past its column", "A bridge, clear between two columns")):
    oy = 95 + g * 152; d.text((20, oy), gt, fill=INK, font=f)
    for r, (nm, colr, vals) in enumerate(rows):
        y = oy + 26 + r * 20; d.text((40, y), nm, fill=INK, font=fs); d.rectangle((300, y + 2, 300 + vals[g] * 16, y + 15), fill=colr); d.text((306 + vals[g] * 16, y), str(vals[g]), fill=INK, font=fs)
im.save(os.path.join(out, "12_valheim_beside_ours.png")); print("ok")
