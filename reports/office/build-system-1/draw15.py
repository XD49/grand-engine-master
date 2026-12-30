# pictures 15 and 16: PROPOSAL "real structure" (30 Dec): braces. Shapes only; numbers from frame2d.txt (W2) and the count rule (W1).  python draw15.py <out folder>
import sys, os
from PIL import Image, ImageDraw, ImageFont
def F(n):
    for p in ("C:/Windows/Fonts/arial.ttf", "DejaVuSans.ttf"):
        try: return ImageFont.truetype(p, n)
        except Exception: pass
    return ImageFont.load_default()
f, fs, fb = F(15), F(13), F(23)
INK, WOOD, COL, BR, GRID, OK, NO, GROUND = "#222", "#c9a56b", "#a98250", "#7a4f2a", "#d5dde6", "#2e9e4f", "#c8362e", "#8a7f72"
out = sys.argv[1]
# ---------- 15: reach
W, H = 1250, 900; im = Image.new("RGB", (W, H), "white"); d = ImageDraw.Draw(im); S = 44
d.text((20, 12), "15. PROPOSAL: a low reach for a bare beam, more earned with braces (wood)", fill=INK, font=fb)
d.text((20, 44), "Count rule (W1) in green; the frame calculation (W2) in grey. Lengths in metres of beam from the column.", fill=INK, font=fs)
def row(gy, title, L, deep, braces, w1, w2, note="", nb=0):
    ox = 330; X = lambda x: ox + x * S; Y = lambda y: gy - y * S * 0.62
    d.text((20, Y(2 + deep) - 4), title, fill=INK, font=f); d.text((20, Y(2 + deep) + 18), note, fill="#555", font=fs)
    d.line((X(-nb - 0.8), gy, X(L + 1.5), gy), fill=GROUND, width=4)
    for k in range(nb + 1): d.rectangle((X(-k) - 7, Y(2 + deep), X(-k) + 7, gy), fill=COL, outline=INK)
    for dd in range(deep + 1): d.rectangle((X(-nb) - 7, Y(2 + dd) - 5, X(L), Y(2 + dd) + 5), fill=WOOD, outline=INK)
    for (a, b) in braces: d.line((X(a[0]), Y(a[1]), X(b[0]), Y(b[1])), fill=BR, width=5)
    for i in range(1, L + 1): d.line((X(i), Y(2 + deep) - 9, X(i), Y(2 + deep) - 5), fill=INK)
    d.text((X(L) + 12, Y(2 + deep) - 20), f"{w1} m", fill=OK, font=f); d.text((X(L) + 12, Y(2 + deep) + 2), f"calculated: {w2} m", fill="#666", font=fs)
alt = lambda L, lo: [((i, lo), (i + 1, lo + 1)) if i % 2 == 0 else ((i, lo + 1), (i + 1, lo)) for i in range(L)]
back = lambda n, top: [((-k, y), (-k + 1, y + 1)) if (y + k) % 2 == 0 else ((-k, y + 1), (-k + 1, y)) for k in range(1, n + 1) for y in range(top)]
row(170, "A bare beam", 4, 0, [], 4, 4, "the column's square and 3 more")
row(310, "A knee brace, 1 by 1", 5, 0, [((0, 1), (1, 2))], 5, 5, "the count starts where the brace meets the beam")
row(450, "A brace two long", 6, 0, [((0, 0), (2, 2))], 6, 6, "two braces in one line")
row(610, "A truss 1 m deep", 8, 1, alt(8, 2) + back(1, 3), 8, 8, "two beam rows, a brace in every bay,\non a braced base (two columns)", nb=1)
row(800, "A truss 2 m deep", 12, 2, alt(12, 2) + [((i, 3), (i + 1, 4)) if i % 2 else ((i, 4), (i + 1, 3)) for i in range(12)] + back(2, 4), 12, 13, "three rows on three columns;\na fourth row adds nothing", nb=2)
d.text((20, 835), "One brace missing in the first bay: back to the bare beam (4 m, both ways). Missing in the last bay: no loss. On ONE column a truss reaches no further than", fill=NO, font=fs)
d.text((20, 853), "a bare beam: the column breaks first (calculated: 3 m). A long reach needs a strong base.", fill=NO, font=fs)
im.save(os.path.join(out, "15_braces_reach.png"))
# ---------- 16: towers
W, H = 1250, 640; im = Image.new("RGB", (W, H), "white"); d = ImageDraw.Draw(im); S = 16; GY = 520
d.text((20, 12), "16. PROPOSAL: how high. A lone column, tied, braced, and a wider base (wood)", fill=INK, font=fb)
d.text((20, 44), "Count rule (W1) in green; the frame calculation with a sideways push (W2) in grey.", fill=INK, font=fs)
def tw(ox, title, cols, h, ties, braced, w1, w2, lines):
    d.text((ox, 78), title, fill=INK, font=f)
    for k in range(0, 30, 5):
        y = GY - k * S; d.line((ox, y, ox + 150, y), fill=GRID); d.text((ox - 30, y - 8), f"{k} m", fill="#667", font=fs)
    d.line((ox - 8, GY, ox + 170, GY), fill=GROUND, width=4)
    X = lambda c: ox + 50 + c * 22
    for c in cols: d.rectangle((X(c) - 4, GY - h * S, X(c) + 4, GY), fill=COL, outline=INK)
    for a, b in zip(cols, cols[1:]):
        for y in ties: d.rectangle((X(a), GY - y * S - 3, X(b), GY - y * S + 3), fill=WOOD, outline=INK)
        if braced:
            for y in range(h): d.line((X(a), GY - (y + (0 if y % 2 == 0 else 1)) * S, X(b), GY - (y + (1 if y % 2 == 0 else 0)) * S), fill=BR, width=2)
    d.text((X(cols[-1]) + 14, GY - h * S - 6), f"{w1} m", fill=OK, font=f); d.text((X(cols[-1]) + 14, GY - h * S + 14), f"calc. {w2} m", fill="#666", font=fs)
    for i, t in enumerate(lines): d.text((ox, GY + 20 + i * 18), t, fill=NO if t.startswith("Gnaw") else INK, font=fs)
tw(60, "A lone column", (0,), 8, [], False, 8, 9, ("Gnaw the foot: all falls.",))
tw(350, "Two columns tied by beams", (0, 1), 8, [2, 4, 6, 8], False, 8, "8 to 12", ("A tie alone adds little:", "nothing in the count rule."))
tw(650, "Two columns, a brace every metre", (0, 1), 16, [], True, 16, 24, ("Gnaw the lowest brace or a foot:", "all of it comes down (calculated).", "A brace half way up: nothing falls."))
tw(950, "Three columns, braced", (0, 1, 2), 24, [], True, 24, 25, ("A wider base stands higher.", "(The calculation holds its feet in the", "ground, so it undervalues the base.)"))
im.save(os.path.join(out, "16_braces_towers.png")); print("ok")
