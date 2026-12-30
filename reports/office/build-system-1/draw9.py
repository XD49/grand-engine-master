# picture 9: build mode with the menu open. Shapes only. python draw9.py <out folder>
import sys, os, math
from PIL import Image, ImageDraw, ImageFont
W, H = 1280, 760
im = Image.new("RGB", (W, H), "white"); d = ImageDraw.Draw(im)
def F(n):
    for p in ("C:/Windows/Fonts/arial.ttf", "DejaVuSans.ttf"):
        try: return ImageFont.truetype(p, n)
        except Exception: pass
    return ImageFont.load_default()
f, fs, fb = F(17), F(14), F(24)
INK, WOOD, LAND, OK, NO, BLUE = "#222", "#c9a56b", "#8c8074", "#2e9e4f", "#c8362e", "#5b82b5"
d.text((20, 14), "9. Build mode: the hammer is out, the menu is open (shapes only)", fill=INK, font=fb)
# the view
V = (20, 60, 1260, 640); d.rectangle(V, outline=INK, width=2)
hy = 300
d.rectangle((V[0]+2, hy, V[2]-2, V[3]-2), fill="#e9e6e1")
def P(x, z):  # ground point (x right, z away) -> screen, simple perspective
    k = 1.0 / (1.0 + z * 0.16); return (640 + x * 150 * k, hy + (V[3] - hy - 10) * k)
for i in range(-5, 6):
    d.line([P(i, 0.2), P(i, 9)], fill=BLUE, width=1)
for j in range(0, 10):
    d.line([P(-5, 0.2 + j), P(5, 0.2 + j)], fill=BLUE, width=1)
d.rectangle((0, hy, V[0]-1, H), fill="white"); d.rectangle((V[2]+1, hy, W, H), fill="white"); d.rectangle((0, V[3]+1, W, H), fill="white"); d.rectangle(V, outline=INK, width=2)
d.text((V[0]+12, hy+6), "the grid shows while the hammer is held", fill=BLUE, font=fs)
def box(x0, x1, z, h0, h1, fill, outline=INK, dash=False):
    a = P(x0, z); b = P(x1, z); k = 1.0 / (1.0 + z * 0.16); up = 150 * k
    r = (a[0], a[1] - h1 * up, b[0], b[1] - h0 * up)
    if dash:
        d.rectangle(r, fill=fill)
        x0p, y0p, x1p, y1p = r; n = 0
        for (sx, sy, ex, ey) in ((x0p, y0p, x1p, y0p), (x1p, y0p, x1p, y1p), (x1p, y1p, x0p, y1p), (x0p, y1p, x0p, y0p)):
            L = math.hypot(ex - sx, ey - sy); t = 0
            while t < L:
                u0, u1 = t / L, min(L, t + 9) / L
                d.line((sx + (ex - sx) * u0, sy + (ey - sy) * u0, sx + (ex - sx) * u1, sy + (ey - sy) * u1), fill=outline, width=3); t += 16
    else: d.rectangle(r, fill=fill, outline=outline, width=2)
    return r
# standing walls, one damaged
box(-3, -2, 4, 0, 1, WOOD); box(-2, -1, 4, 0, 1, WOOD)
r = box(-1, 0, 4, 0, 1, WOOD)
d.line((r[0]+10, r[1]+8, r[0]+34, r[3]-10), fill=INK, width=2); d.line((r[0]+34, r[1]+20, r[0]+52, r[3]-6), fill=INK, width=2)
bx = (r[0]-330, r[1]-34, r[0]-190, r[1]-20); d.rectangle(bx, outline=INK); d.rectangle((bx[0], bx[1], bx[0]+98, bx[3]), fill=NO)
d.text((bx[0], bx[1]-40), "wall, wood, 42 of 60", fill=INK, font=fs)
d.text((bx[0], bx[1]-22), "back: 2 of 3 sticks.  mend: 1 stick", fill=INK, font=fs)
d.line((bx[2]+4, bx[1]+7, r[0]+20, r[1]+30), fill=INK, width=1)
# the ghost beam
g = box(0, 2, 4, 0.9, 1.05, "#d9f0de", OK, dash=True)
d.text((g[0]+18, g[1]-46), "beam, wood: 2 past the wall (3 at most)", fill=OK, font=f)
d.text((g[0]+18, g[1]-24), "2 logs: 1 carried, 1 near (3 within crafting reach)", fill=OK, font=f)
# logs near him
def log(x, z, mark):
    a = P(x, z); b = P(x + 1.1, z + 0.3)
    d.line((a, b), fill="#7a5a34", width=14)
    if mark: d.line((a, b), fill=OK, width=3); d.ellipse((a[0]-12, a[1]-12, a[0]+12, a[1]+12), outline=OK, width=3)
log(-2.6, 1.2, True); log(-1.2, 2.0, False); log(1.6, 1.6, False)
d.text((P(-2.6, 1.2)[0]-20, P(-2.6, 1.2)[1]+16), "this log pays (outlined)", fill=OK, font=fs)
# the hammer in his hand
d.line((1004, 630, 930, 500), fill="#7a5a34", width=16); d.rectangle((880, 470, 990, 515), fill="#777", outline=INK, width=2)
d.text((1010, 520), "hammer in hand", fill=INK, font=fs)
# crosshair
d.line((630, 372, 650, 372), fill=INK, width=2); d.line((640, 362, 640, 382), fill=INK, width=2)
# the menu, left
M = (40, 80, 330, 290); d.rectangle(M, fill="white", outline=INK, width=2)
d.text((52, 86), "menu (hold a key)", fill=INK, font=fs)
groups = [("Frame", ["column 1", "column 2", "beam", "brace", "rock block"]), ("Walls", ["wall", "stair"]), ("Floors", ["floor"]), ("Camp", ["bench", "ammo box"])]
y = 110
for gi, (gname, items) in enumerate(groups):
    d.text((52, y), gname, fill=INK, font=f)
    x = 120
    for it in items:
        sel = it == "beam"; w = int(d.textlength(it, font=fs)) + 12
        if x + w > 322: x = 120; y += 24
        d.rectangle((x, y, x + w, y + 20), outline=OK if sel else "#999", width=3 if sel else 1, fill="#d9f0de" if sel else None)
        d.text((x + 6, y + 2), it, fill=INK, font=fs); x += w + 6
    y += 34
d.text((52, 262), "beam: 2 logs  (1 carried, 3 near)", fill=OK, font=fs)
# the bar
bw = 68; x0 = 500 - 5 * bw
for i in range(10):
    r = (x0 + i * bw, 660, x0 + i * bw + bw - 6, 718); sel = i == 2
    d.rectangle(r, outline=OK if sel else INK, width=4 if sel else 1)
    d.text((r[0] + 5, r[1] + 3), "1234567890"[i], fill="#777", font=fs)
    if i < 4: d.text((r[0] + 5, r[1] + 26), ["axe", "match", "hammer", "torch"][i], fill=INK, font=fs)
d.text((x0, 728), "the work bar, keys 1 to 0: the hammer is picked = build mode. Tab to fight mode ends it. No piece is ever on the bar or in the pack.", fill=INK, font=fs)
d.text((900, 668), "left: place    right: take down", fill=INK, font=fs); d.text((900, 690), "hold a key on a piece: mend", fill=INK, font=fs)
out = sys.argv[1]; os.makedirs(out, exist_ok=True); im.save(os.path.join(out, "9_build_mode_menu.png")); print("ok")
