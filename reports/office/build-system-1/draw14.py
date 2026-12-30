# picture 14: PROPOSAL, how far up (30 Dec). Shapes only; numbers from rules_up.txt.  python draw14.py <out folder>
import sys, os
from PIL import Image, ImageDraw, ImageFont
def F(n):
    for p in ("C:/Windows/Fonts/arial.ttf", "DejaVuSans.ttf"):
        try: return ImageFont.truetype(p, n)
        except Exception: pass
    return ImageFont.load_default()
f, fs, fb = F(15), F(13), F(24)
INK, WOOD, HANG, GRID, OK, NO, GROUND = "#222", "#c9a56b", "#e6d3ac", "#d5dde6", "#2e9e4f", "#c8362e", "#8a7f72"
W, H = 1640, 640; im = Image.new("RGB", (W, H), "white"); d = ImageDraw.Draw(im)
d.text((20, 12), "14. PROPOSAL (not decided): how far up. Wood; every number a value per material", fill=INK, font=fb)
S = 16; GY = 450
def base(ox, w, title, lines):
    d.text((ox, 62), title, fill=INK, font=f)
    for k in range(0, 25, 5):
        y = GY - k * S; d.line((ox, y, ox + w * S, y), fill=GRID); d.text((ox - 30, y - 8), f"{k} m", fill="#667", font=fs)
    d.line((ox - 8, GY, ox + w * S + 8, GY), fill=GROUND, width=4)
    for i, t in enumerate(lines): d.text((ox, GY + 22 + i * 19), t, fill=NO if t.startswith("Gnaw") else INK, font=fs)
def colm(ox, x, z0, z1, fill=WOOD): d.rectangle((ox + x * S + 3, GY - z1 * S, ox + (x + 1) * S - 3, GY - z0 * S), fill=fill, outline=INK)
def beam(ox, x0, x1, z, fill=WOOD): d.rectangle((ox + x0 * S, GY - z * S - 4, ox + (x1 + 1) * S, GY - z * S), fill=fill, outline=INK)
def lab(ox, x, z, t, col=OK): d.text((ox + x * S, GY - z * S - 18), t, fill=col, font=fs)
def limit(ox, x0, x1, z, t): 
    y = GY - z * S
    for k in range(int(ox + x0 * S), int(ox + x1 * S), 10): d.line((k, y, k + 5, y), fill=NO, width=2)
    d.text((ox + x1 * S + 4, y - 8), t, fill=NO, font=fs)
# 1 the tip
ox = 60; base(ox, 13, "1. On a beam held from one side", ("Out + up is 12 at most: 3 m up on the tip,", "7 m up at 5 out. The count never starts again:", "a beam on the tip column goes 2 more, not 9.", "Gnaw the foot: all of it falls."))
colm(ox, 0, 0, 2); beam(ox, 0, 9, 2); colm(ox, 9, 2, 5, HANG); colm(ox, 5, 2, 9, HANG); lab(ox, 8.6, 5, "3 m"); lab(ox, 4.6, 9, "7 m"); lab(ox, 0.5, 2.3, "1 . . . 9 out", "#667")
# 2 the bridge
ox = 370; base(ox, 21, "2. On a beam held from both sides", ("Out + up is 18 at most: 9 m up in the middle", "of an 18 clear bridge, 13 m up at 5 from a column.", "Gnaw one foot: its half falls (10 squares);", "the middle column keeps 3 m of its 9."))
colm(ox, 0, 0, 2); colm(ox, 19, 0, 2); beam(ox, 0, 19, 2); colm(ox, 9, 2, 11, HANG); colm(ox, 5, 2, 15, HANG); lab(ox, 8.6, 11, "9 m"); lab(ox, 4.4, 15, "13 m")
# 3 lone tower
ox = 800; base(ox, 9, "3. A lone column", ("10 m. Nothing held by one foot", "stands higher than this over", "that foot (my addition: the draft", "let 21 m stand beside it)."))
colm(ox, 3, 0, 10); lab(ox, 2.6, 10, "10 m"); limit(ox, 1, 6, 10, "lone limit")
# 4 the frame
ox = 1050; base(ox, 10, "4. Columns tied by a beam line", ("A column rises 10 m above its highest tie,", "20 m at most. Tie at 10: 20 m. Tie at 5: 15 m.", "Gnaw one foot: that column falls, and the", "other drops back to 10 m (30 of 40 m fall)."))
colm(ox, 1, 0, 10); colm(ox, 4, 0, 10); beam(ox, 1, 4, 10); colm(ox, 1, 10, 20); colm(ox, 4, 10, 20); lab(ox, 5.3, 10.2, "the tie", "#667"); lab(ox, 2.0, 20, "20 m"); limit(ox, 0, 6, 10, "")
ox = 1410; base(ox, 9, "Four columns, crossed ties", ("Ties both ways (one level apart).", "Gnaw one foot: only that column", "falls; the other three keep 20 m."))
for x in (1, 5): colm(ox, x, 0, 9); colm(ox, x, 9, 10); colm(ox, x, 10, 20)
beam(ox, 1, 5, 10); beam(ox, 1, 5, 9, HANG); lab(ox, 2.2, 20, "20 m")
d.text((20, 575), "Dark: stands on the ground. Light: stands on a beam, counted out + up.   A normal hut of two or three floors on a slope never meets a limit (least count left: 7).", fill=INK, font=fs)
d.text((20, 595), "Worked out on paper in rules_up.py (whole metres, no floors); nothing was played.", fill=INK, font=fs)
im.save(os.path.join(sys.argv[1], "14_how_far_up_proposal.png")); print("ok")
