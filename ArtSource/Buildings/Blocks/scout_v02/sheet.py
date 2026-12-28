# the block-kit sheet: python -B sheet.py <render dir> <out.jpg>
import sys, json; from PIL import Image, ImageDraw, ImageFont, ImageEnhance
src, out = sys.argv[1:3]; F = lambda n, b=True: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", n); K = (22, 22, 25); BLUE, RED = (20, 100, 200), (200, 80, 10)
def load(n): im = ImageEnhance.Contrast(Image.open(f"{src}/{n}.png").convert("RGB")).enhance(1.15); return im, {k: (x*im.width, y*im.height) for k, x, y in json.load(open(f"{src}/{n}.json"))}
a, A = load("modules"); b, B = load("states"); W = 2400; H0 = 110; S = Image.new("RGB", (W, H0+2*(1080+170)), (238, 238, 238)); S.paste(a, (0, H0)); S.paste(b, (0, H0+1250)); d = ImageDraw.Draw(S)
d.text((40, 28), "SCOUT TOWER: five modules of the 1 m block kit", font=F(52), fill=K)
def two(p, t, u, dy, c=K): x, y = p; y += dy; d.text((x, y), t, font=F(34), fill=c, anchor="mt"); [d.text((x, y+42+30*i), l, font=F(25, False), fill=c, anchor="mt") for i, l in enumerate(u.split("\n"))]
for k, t, u in (("FOOT", "FOOT", "once, 8 m high\nspreads 4 m on each side"), ("SHAFT", "SHAFT", "4 m, repeat\ntwo slabs, 2 x 7 m"), ("TURN", "STAIR TURN", "4 m, repeat\n2 m wide, two landings"), ("HEAD", "HEAD", "platform, lookout,\nlamp on an arm"), ("CROWN", "CROWN", "5 m, tall slab only\nthe lookout's back"), ("TOWER", "THE TOWER", "1 foot, 4 shafts, 6 turns, head, crown\none shaft and one turn more or less = 4 m")): two((A[k][0], H0+1090), t, u, 0)
x = A["h0"][0]+20; y0, y1, y2 = (A[k][1]+H0 for k in ("h0", "h1", "h2")); d.line((x, y0, x, y2), fill=K, width=4)
for y, t in ((y0, "0"), (y1, "24 m"), (y2, "29 m")): d.line((x-12, y, x+12, y), fill=K, width=4); d.text((x+20, y), t, font=F(28), fill=K, anchor="lm")
x, y = A["MAN"]; d.text((x, y+H0+8), "1.8 m", font=F(24), fill=K, anchor="mt")
o = H0+1250
for s_, c in (("RUNNING", BLUE), ("DEAD", RED)):
    n = 0; P = []
    while f"{s_}_{n}" in B: P.append((B[f"{s_}_{n}"][0], B[f"{s_}_{n}"][1]+o)); n += 1
    P = P[12:] if s_ == "RUNNING" else P; d.line(P, fill=c, width=7, joint="curve"); x, y = P[-1]; d.ellipse((x-11, y-11, x+11, y+11), fill=c)
for k, t, u, c in (("run", "RUNNING", "the light sweeps\nblue: up the stair, no climbing", BLUE), ("cri", "CRIPPLED", "stands, light dead or flickering\nthe same stair", K), ("dead", "DEAD", "low slab broken at 12 m, lookout gone\norange: 1 m steps up the fallen blocks, across,\nup the hanging stair, one pull to the platform", RED)): two((B[k][0], o+1090), t, u, 0, c)
S.save(out, quality=90)
