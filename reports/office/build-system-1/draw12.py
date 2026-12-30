# picture 12: Valheim's support beside ours, the same five builds, to one scale. Shapes only.
# The Valheim lengths are a MODEL (rules.py part V) from the numbers in BUILD-RESEARCH-1; the sources disagree on the sum, so both readings are drawn.
# python draw12.py <out folder>
import sys, os
from PIL import Image, ImageDraw, ImageFont
def F(n):
    for p in ("C:/Windows/Fonts/arial.ttf", "DejaVuSans.ttf"):
        try: return ImageFont.truetype(p, n)
        except Exception: pass
    return ImageFont.load_default()
f, fs, fb = F(15), F(13), F(24)
INK, OURS, VS, VM, CS, CM, GRID = "#222", "#2e9e4f", "#c9a56b", "#e6d3ac", "#8d6e4a", "#c4b09a", "#d5dde6"
VAL = {"wood": (100, 10, 1 / 8, 1 / 5), "core wood": (140, 10, 1 / 10, 1 / 6)}
def links(mx, mn, start, share, mode):
    k = 0; s = start
    while True:
        s = s - mx * share if mode == "S" else s * (1 - share)
        if s <= mn: return k
        k += 1
def val(mat, mode):
    mx, mn, up, side = VAL[mat]; first = mx - mx * up if mode == "S" else mx * (1 - up)
    return 2 * (1 + links(mx, mn, mx, up, mode)), 2 * links(mx, mn, first, side, mode)
V = {(m, r): val(m, r) for m in VAL for r in "SM"}
out = sys.argv[1]; W, H = 1400, 980; im = Image.new("RGB", (W, H), "white"); d = ImageDraw.Draw(im)
d.text((20, 12), "12. Valheim's support beside ours: the same five builds, one scale", fill=INK, font=fb)
X0, PX = 330, 19      # 1 m = 19 px; 52 m fits
for m in range(0, 54, 2):
    d.line((X0 + m * PX, 92, X0 + m * PX, 880), fill=GRID)
    if m % 4 == 0: d.text((X0 + m * PX - 8, 72), f"{m}", fill="#667", font=fs)
d.text((X0 + 53 * PX - 6, 72), "m", fill="#667", font=fs)
LEG = (("ours (1 m squares, wood)", OURS), ("Valheim wood, loss subtracted", VS), ("Valheim wood, loss multiplied", VM), ("Valheim core wood, subtracted", CS), ("Valheim core wood, multiplied", CM))
x = 20
for t, c in LEG: d.rectangle((x, 46, x + 18, 60), fill=c, outline=INK); d.text((x + 24, 44), t, fill=INK, font=fs); x += 46 + int(d.textlength(t, font=fs))
def row(y, title, sub, vals, step_ours=1):
    d.text((20, y + 4), title, fill=INK, font=f)
    for i, line in enumerate(sub): d.text((20, y + 28 + 17 * i), line, fill="#555", font=fs)
    for i, ((t, c), v) in enumerate(zip(LEG, vals)):
        yy = y + i * 26
        if v is None: d.text((X0 + 6, yy + 3), "no such piece", fill="#888", font=fs); continue
        m, lab = v
        d.rectangle((X0, yy, X0 + m * PX, yy + 20), fill=c, outline=INK)
        st = step_ours if i == 0 else 2
        k = st
        while k < m: d.line((X0 + k * PX, yy, X0 + k * PX, yy + 20), fill=INK); k += st
        d.text((X0 + m * PX + 8, yy + 2), lab, fill=INK, font=fs)
    d.line((20, y + 142, W - 20, y + 142), fill=GRID)
c = {k: v[0] for k, v in V.items()}; o = {k: v[1] for k, v in V.items()}
def vv(dic, fmt="{} m", mul=1, floor_only=False):
    r = []
    for mat in VAL:
        for rd in "SM":
            r.append(None if (floor_only and mat == "core wood") else (dic[(mat, rd)] * mul, fmt.format(dic[(mat, rd)] * mul)))
    return r
row(100, "A tall column", ("how high a stack of posts stands", "ours: no limit, the logs are the limit"), [(46, "and on: any height")] + vv(c))
row(255, "A floor out from a wall", ("no beam under it", "how far past a 2 m wall"), [(1, "1 m")] + vv(o, floor_only=True))
row(410, "A beam out from a column", ("how far past a 2 m column", "ours: a floor square may follow: 10 m"), [(9, "9 m")] + vv(o))
row(565, "A bridge between two columns", ("clear gap, beams from both sides",), [(18, "18 m")] + vv(o, mul=2))
row(720, "A flat roof with nothing under it", ("clear width inside the walls", "ours with beams from the walls: 18 m"), [(2, "2 m")] + vv(o, mul=2, floor_only=True))
d.text((20, 880), "Valheim's bars are a model, not their code: 2 m pieces; a piece on the ground has 100 (wood) or 140 (core wood) and each piece further on loses 1/8 or 1/10 going up, 1/5 or 1/6 sideways;", fill=INK, font=fs)
d.text((20, 898), "it holds above 10. Two guides disagree whether the loss is subtracted or multiplied, so both are drawn. One guide's column heights (16 m wood) fit 'subtracted'.", fill=INK, font=fs)
d.text((20, 922), "Theirs: height uses up reach, so a tall build is earned with better wood, and a floor reaches as far as a beam. Ours: a count you can say, the same at any height; only a beam reaches far (10 m, a stand-in).", fill=INK, font=fs)
im.save(os.path.join(out, "12_valheim_beside_ours.png")); print("ok", V)
