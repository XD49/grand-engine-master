# pictures 10 and 11: how the pieces join (from above), and a 5 x 5 hut (side and rough 3D). Shapes only.
# python draw10.py <out folder>
import sys, os
from PIL import Image, ImageDraw, ImageFont
def F(n):
    for p in ("C:/Windows/Fonts/arial.ttf", "DejaVuSans.ttf"):
        try: return ImageFont.truetype(p, n)
        except Exception: pass
    return ImageFont.load_default()
f, fs, fb = F(16), F(13), F(24)
INK, WOOD, ROCK, OK, NO, GRID, DOOR, WIN, ROOF, STAIR = "#222", "#c9a56b", "#9a9a9a", "#2e9e4f", "#c8362e", "#b9c7d8", "#6fa8dc", "#e0b63a", "#b5623c", "#8d6e4a"
out = sys.argv[1]; os.makedirs(out, exist_ok=True)

# ---------- picture 10
W, H = 1400, 900; im = Image.new("RGB", (W, H), "white"); d = ImageDraw.Draw(im)
d.text((20, 12), "10. From above: how each family joins. Every piece sits in the middle of its 1 m square", fill=INK, font=fb)
C = 46
def panel(x, y, title, cells, n=(3, 3), note="", notecol=INK):
    """cells: dict (cx, cz) -> kind; kinds: w wall, c column, r rock, d door, n window, X refused door"""
    d.text((x, y - 22), title, fill=INK, font=f)
    for i in range(n[0] + 1): d.line((x + i * C, y, x + i * C, y + n[1] * C), fill=GRID)
    for j in range(n[1] + 1): d.line((x, y + j * C, x + n[0] * C, y + j * C), fill=GRID)
    fam = set(cells)
    for (cx, cz), k in cells.items():
        mx, my = x + cx * C + C / 2, y + cz * C + C / 2
        nb = [((cx + 1, cz) in fam), ((cx - 1, cz) in fam), ((cx, cz + 1) in fam), ((cx, cz - 1) in fam)]
        t = C * 0.375 / 2; p = C * 0.25
        col = {"w": WOOD, "c": WOOD, "r": ROCK}.get(k, WOOD)
        if k in ("w", "c", "r"):
            for a, (dx, dy) in zip(nb, ((1, 0), (-1, 0), (0, 1), (0, -1))):
                if a: d.rectangle((min(mx, mx + dx * C / 2) - (t if dx == 0 else 0), min(my, my + dy * C / 2) - (t if dy == 0 else 0), max(mx, mx + dx * C / 2) + (t if dx == 0 else 0), max(my, my + dy * C / 2) + (t if dy == 0 else 0)), fill=WOOD, outline=INK)
            straight = (nb[0] and nb[1] and not nb[2] and not nb[3]) or (nb[2] and nb[3] and not nb[0] and not nb[1])
            if k == "r": d.rectangle((mx - C / 2 + 2, my - C / 2 + 2, mx + C / 2 - 2, my + C / 2 - 2), fill=ROCK, outline=INK)
            elif k == "c": d.ellipse((mx - p, my - p, mx + p, my + p), fill=WOOD, outline=INK, width=2)
            elif not straight: d.rectangle((mx - p, my - p, mx + p, my + p), fill=WOOD, outline=INK)
        elif k in ("d", "n", "X"):
            horiz = nb[0] or nb[1]
            cc = DOOR if k == "d" else WIN if k == "n" else NO
            if k == "X":
                d.rectangle((mx - C / 2 + 3, my - C / 2 + 3, mx + C / 2 - 3, my + C / 2 - 3), outline=NO, width=3)
                d.line((mx - 12, my - 12, mx + 12, my + 12), fill=NO, width=3); d.line((mx - 12, my + 12, mx + 12, my - 12), fill=NO, width=3)
            elif horiz:
                d.line((mx - C / 2, my, mx + C / 2, my), fill=cc, width=5)
                if k == "d":  # two half leaves, open, inside the square
                    d.line((mx - C / 2 + 2, my, mx - C / 2 + 2, my + C * 0.45), fill=INK, width=2); d.line((mx + C / 2 - 2, my, mx + C / 2 - 2, my + C * 0.45), fill=INK, width=2)
            else:
                d.line((mx, my - C / 2, mx, my + C / 2), fill=cc, width=5)
                if k == "d":
                    d.line((mx, my - C / 2 + 2, mx + C * 0.45, my - C / 2 + 2), fill=INK, width=2); d.line((mx, my + C / 2 - 2, mx + C * 0.45, my + C / 2 - 2), fill=INK, width=2)
    if note: d.text((x, y + n[1] * C + 6), note, fill=notecol, font=fs)
y1 = 90
panel(30, y1, "alone: a pole", {(1, 1): "w"})
panel(200, y1, "straight: no pole", {(0, 1): "w", (1, 1): "w", (2, 1): "w"})
panel(370, y1, "corner: pole stays", {(0, 1): "w", (1, 1): "w", (1, 2): "w"})
panel(540, y1, "T", {(0, 1): "w", (1, 1): "w", (2, 1): "w", (1, 2): "w"})
panel(710, y1, "cross", {(0, 1): "w", (1, 1): "w", (2, 1): "w", (1, 2): "w", (1, 0): "w"})
panel(880, y1, "wall, column, wall", {(0, 1): "w", (1, 1): "c", (2, 1): "w"}, note="a column joins as a post")
panel(1050, y1, "wall, rock block, wall", {(0, 1): "w", (1, 1): "r", (2, 1): "w"}, note="walls reach to the block")
d.text((30, y1 + 3 * C + 30), "WALL FAMILY (post, wall, column, rock block, door, window): each reaches to its four neighbours of the family. READ: today's walls do the first five.", fill=INK, font=fs)
y2 = 340
panel(30, y2, "door in line", {(0, 1): "w", (1, 1): "d", (2, 1): "w"}, note="two half leaves of 0.45 m:\nopen, they stay in the square", notecol=OK)
panel(230, y2, "one leaf would not", {(0, 1): "w", (2, 1): "w"}, note="0.9 m leaf: 0.4 m into\nthe next square", notecol=NO)
mx, my = 230 + C * 1.5, y2 + C * 1.5; d.line((mx - C / 2, my, mx + C / 2, my), fill=DOOR, width=5); d.line((mx - C / 2 + 2, my, mx - C / 2 + 2, my + C * 0.9), fill=NO, width=3)
panel(430, y2, "window in line", {(0, 1): "w", (1, 1): "n", (2, 1): "w"}, note="on level 1; a wall under it", notecol=OK)
panel(630, y2, "door in a corner: refused", {(0, 1): "w", (1, 1): "X", (1, 2): "w"}, note="needs two neighbours in line", notecol=NO)
panel(880, y2, "door at an end: refused", {(0, 1): "w", (1, 1): "X"}, note="needs two neighbours in line", notecol=NO)
panel(1100, y2, "door, window, door", {(0, 0): "w", (1, 0): "d", (2, 0): "w", (3, 0): "n", (4, 0): "w", (4, 1): "w", (4, 2): "d", (4, 3): "w"}, n=(5, 4), note="a corner needs a wall piece", notecol=INK)
# stairs and roof
y3 = 620
def stair(x, y, cx, cz, face, wide_left=False):
    x0, y0 = x + cx * C, y + cz * C
    d.rectangle((x0 + 3, y0 + 3, x0 + C - 3, y0 + C - 3), fill=STAIR, outline=INK)
    for i in range(1, 4):
        if face in ("N", "S"): d.line((x0 + 3, y0 + i * C / 4, x0 + C - 3, y0 + i * C / 4), fill=INK)
        else: d.line((x0 + i * C / 4, y0 + 3, x0 + i * C / 4, y0 + C - 3), fill=INK)
    a = {"N": (0, -1), "S": (0, 1), "E": (1, 0), "W": (-1, 0)}[face]; mx, my = x0 + C / 2, y0 + C / 2
    d.line((mx - a[0] * 12, my - a[1] * 12, mx + a[0] * 12, my + a[1] * 12), fill="white", width=3); d.ellipse((mx + a[0] * 12 - 4, my + a[1] * 12 - 4, mx + a[0] * 12 + 4, my + a[1] * 12 + 4), fill="white")
panel(30, y3, "stairs side by side", {}, n=(3, 3), note="look only: the side between drops\n(white dot = the high end)")
stair(30, y3, 0, 1, "N"); stair(30, y3, 1, 1, "N")
panel(260, y3, "a turn: a floor square as landing", {}, n=(3, 3), note="no corner piece needed")
stair(260, y3, 0, 2, "N"); d.rectangle((260 + 3, y3 + C + 3, 260 + C - 3, y3 + 2 * C - 3), fill="#e3cfa0", outline=INK); d.text((260 + 6, y3 + C + 14), "floor", fill=INK, font=fs); stair(260, y3, 1, 1, "E")
# roof heights
rx = 520
d.text((rx, y3 - 22), "ROOF: one piece. Height of a square = squares to the nearest edge (x 1 m). The game shapes slope, ridge, corners.", fill=INK, font=f)
def roof(x, y, n, m, cut=None):
    for cz in range(m):
        for cx in range(n):
            if cut and cut(cx, cz): continue
            def inside(a, b): return 0 <= a < n and 0 <= b < m and not (cut and cut(a, b))
            k = 0
            while all(inside(cx + dx, cz + dz) for dx in range(-k - 1, k + 2) for dz in range(-k - 1, k + 2)): k += 1
            sh = [ROOF, "#cd8a63", "#e3b598", "#f3ddd0"][min(k, 3)]
            d.rectangle((x + cx * C, y + cz * C, x + cx * C + C, y + cz * C + C), fill=sh, outline=INK); d.text((x + cx * C + C / 2 - 4, y + cz * C + C / 2 - 8), str(k), fill=INK, font=fs)
roof(rx, y3, 5, 5); d.text((rx, y3 + 5 * C + 6), "5 x 5: eave 0, the peak square starts at 2", fill=INK, font=fs)
roof(rx + 6 * C, y3, 6, 4); d.text((rx + 6 * C, y3 + 4 * C + 6), "6 x 4: the ridge runs along the middle", fill=INK, font=fs)
roof(rx + 13 * C, y3, 5, 5, cut=lambda a, b: a >= 3 and b >= 3); d.text((rx + 13 * C, y3 + 5 * C + 6), "an L: the same sum; the inner corner dips to 0", fill=INK, font=fs)
d.text((rx, y3 + 5 * C + 30), "0 = on the wall squares, solid down to the wall top: nothing open between wall and roof.", fill=INK, font=fs)
im.save(os.path.join(out, "10_how_pieces_join.png"))

# ---------- picture 11
W, H = 1400, 820; im = Image.new("RGB", (W, H), "white"); d = ImageDraw.Draw(im)
d.text((20, 12), "11. A hut 5 by 5: door, window, sloped roof, stair, hatch and ladder (shapes only)", fill=INK, font=fb)
# side view (cut through the middle), 1 m = S px
S = 78; ox, gy = 70, 640
def X(m): return ox + m * S
def Y(m): return gy - m * S
d.text((ox, 70), "from the side, cut through the middle", fill=INK, font=f)
d.line((ox - 40, gy, ox + 5 * S + 250, gy), fill=INK, width=3)
for lv in range(0, 5): d.line((ox - 30, Y(lv), ox - 12, Y(lv)), fill=GRID, width=2); d.text((ox - 62, Y(lv) - 8), f"{lv} m", fill="#667", font=fs)
t = 0.375 / 2
def rect(x0, y0, x1, y1, fill, outline=INK, w=2): d.rectangle((X(x0), Y(y1), X(x1), Y(y0)), fill=fill, outline=outline, width=w)
# left wall (square 0, mid 0.5), with a window on level 1; right wall (square 4, mid 4.5) with the door
rect(0.5 - t, 0, 0.5 + t, 1, WOOD); rect(0.5 - t, 1, 0.5 + t, 2, "white", WIN, 4); d.text((X(0.5) + 16, Y(1.62)), "window:\nsill 1 m", fill="#9a7a10", font=fs)
rect(4.5 - t, 0, 4.5 + t, 2, "white", DOOR, 4); d.text((X(4.5) + 16, Y(1.2)), "door:\n1 wide, 2 high", fill="#356fa3", font=fs)
# back wall seen behind
d.rectangle((X(0.5 + t), Y(2), X(4.5 - t), Y(0)), fill="#f1e6cf", outline="#bba77c")
# him
d.rectangle((X(3.3), Y(1.8), X(4.0), Y(0)), outline=INK, width=2); d.ellipse((X(3.5), Y(1.78), X(3.8), Y(1.5)), outline=INK, width=2); d.text((X(3.25), Y(0) + 6), "him: 1.8 x 0.7 m", fill=INK, font=fs)
# tie beam and loft floor with hatch, ladder
rect(0, 2, 5, 2.08, "#e3cfa0"); d.text((X(1.7), Y(2.08) - 18), "loft floor on the beams", fill=INK, font=fs)
rect(2, 2, 3, 2.08, "white", OK, 4); d.text((X(2.02), Y(2.45)), "hatch", fill=OK, font=fs)
for r in (2.2, 2.8): d.line((X(r), Y(0), X(r), Y(2)), fill=STAIR, width=5)
for k in range(1, 8): d.line((X(2.2), Y(k * 0.25), X(2.8), Y(k * 0.25)), fill=STAIR, width=3)
d.text((X(1.35), Y(0.9)), "ladder:\n1 square", fill=INK, font=fs)
# roof 1 per 1: heights 0..2 at eave edge x=0 -> peak x=2.5 (2.5 m)
d.polygon([(X(0), Y(2.08)), (X(2.5), Y(4.58)), (X(5), Y(2.08))], outline=INK, fill=None)
d.line((X(0), Y(2.08), X(2.5), Y(4.58)), fill=ROOF, width=7); d.line((X(5), Y(2.08), X(2.5), Y(4.58)), fill=ROOF, width=7)
d.text((X(2.9), Y(4.5)), "1 up per 1 square: machines cannot walk it", fill=ROOF, font=fs)
d.line((X(-0.0), Y(2.08), X(0.5 - t), Y(2.08)), fill=INK, width=2); d.text((X(5.15), Y(2.75)), "eave: 0.31 m\npast the wall", fill=INK, font=fs)
# outside stair on the right going up to nothing here: a stair to the door? show a stair beside
for i in range(4): rect(5.6 + i * 0.25, 0, 5.85 + i * 0.25, 0.25 * (i + 1), STAIR)
d.text((X(5.6), Y(1.0) - 34), "stair: 1 m up\nin 1 square", fill=INK, font=fs)
# rough 3D (oblique), right half
bx, by, U = 800, 640, 62; kx, ky = 0.5, 0.32
def Q(x, y, z): return (bx + (x + z * kx) * U, by - (y + z * ky) * U)
d.text((800, 70), "rough 3D", fill=INK, font=f)
def face(pts, fill): d.polygon([Q(*p) for p in pts], fill=fill, outline=INK)
# floor outline
face([(0, 0, 0), (5, 0, 0), (5, 0, 5), (0, 0, 5)], "#eee9df")
# back and left walls first
face([(0, 0, 5), (5, 0, 5), (5, 2, 5), (0, 2, 5)], "#d9bf8c")
face([(0, 0, 0), (0, 0, 5), (0, 2, 5), (0, 2, 0)], "#c2a468")
# right wall with window
face([(5, 0, 0), (5, 0, 5), (5, 2, 5), (5, 2, 0)], WOOD)
face([(5, 1.1, 2.1), (5, 1.1, 2.9), (5, 1.9, 2.9), (5, 1.9, 2.1)], "white"); d.text((Q(5, 1.5, 3.0)[0] + 8, Q(5, 1.5, 3.0)[1] - 8), "window", fill="#9a7a10", font=fs)
# front wall with door
face([(0, 0, 0), (5, 0, 0), (5, 2, 0), (0, 2, 0)], WOOD)
face([(2.05, 0, 0), (2.95, 0, 0), (2.95, 2, 0), (2.05, 2, 0)], "white")
face([(2.05, 0, 0), (2.05, 0, -0.45), (2.05, 2, -0.45), (2.05, 2, 0)], DOOR); face([(2.95, 0, 0), (2.95, 0, -0.45), (2.95, 2, -0.45), (2.95, 2, 0)], DOOR)
d.text((Q(2.0, 0, -0.5)[0] - 30, Q(2.0, 0, -0.5)[1] + 6), "door, two half leaves", fill="#356fa3", font=fs)
for i in range(1, 5): d.line((Q(i, 0, 0), Q(i, 2, 0)), fill="#a98a55")
d.line((Q(0, 1, 0), Q(5, 1, 0)), fill="#a98a55")
# hip roof: eave square 0..5, peak at (2.5, 4.5, 2.5)
pk = (2.5, 4.5, 2.5); e = [(0, 2, 0), (5, 2, 0), (5, 2, 5), (0, 2, 5)]
face([e[3], e[2], pk], "#c97a55"); face([e[0], e[3], pk], "#a9563a")
face([e[1], e[2], pk], "#cd8a63"); face([e[0], e[1], pk], ROOF)
d.text((Q(2.5, 4.6, 2.5)[0] + 10, Q(2.5, 4.6, 2.5)[1] - 6), "slopes on all four sides: no triangle wall", fill=ROOF, font=fs)
# stair outside, right
for i in range(4): face([(5.6 + i * .25, 0, 0), (5.85 + i * .25, 0, 0), (5.85 + i * .25, .25 * (i + 1), 0), (5.6 + i * .25, .25 * (i + 1), 0)], STAIR)
d.text((Q(5.6, 0, 0)[0], Q(5.6, 0, 0)[1] + 6), "stair", fill=INK, font=fs)
d.text((800, 700), "Inside, not seen here: the ladder under the hatch, and two beams in one line on the wall tops.\nA 5 x 5 roof needs them (3 clear inside), flat or sloped.", fill=INK, font=fs)
im.save(os.path.join(out, "11_hut_5x5.png")); print("ok")
