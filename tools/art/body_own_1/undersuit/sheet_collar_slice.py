# SUIT COLLAR-BACK: top-down ring cross view from collar_slice.py json (before | after), neck grey, collar black, gaps in mm
# measured on rays from the neck axis at front (0), side (90), back-corner (135) and back (180).
# Run: python -I sheet_collar_slice.py <before.json> <after.json> <out.png>
import sys, json, math
from PIL import Image, ImageDraw, ImageFont
B0, B1, OUT = sys.argv[1:4]; F = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 17); FB = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 19)
S = 2400; CN = (0., -.030); W = 540
def ray(pts, a):                                           # farthest point of a slice near the ray direction a (deg from front)
    best = None
    for x, y in pts:
        dx, dy = x - CN[0], y - CN[1]; r = math.hypot(dx, dy); aa = math.degrees(math.atan2(dx, -dy))
        if abs((aa - a + 180) % 360 - 180) < 7 and (best is None or r > best): best = r
    return best
def panel(js, title):
    d = json.load(open(js)); cols = []
    for z, s in d.items():
        im = Image.new("RGB", (W, W + 150), (235, 236, 238)); g = ImageDraw.Draw(im)
        to = lambda x, y: (W / 2 + (x - CN[0]) * S, W / 2 + (y - CN[1]) * S)         # front (-y) at the top of the picture
        for x, y in s["neck"]: g.ellipse([*(v - 2 for v in to(x, y)), *(v + 2 for v in to(x, y))], fill=(150, 150, 150))
        for x, y in s["collar"]: g.ellipse([*(v - 3 for v in to(x, y)), *(v + 3 for v in to(x, y))], fill=(10, 10, 10))
        g.text((8, 6), f"{title}  z {z} m   front at top", fill=(0, 0, 0), font=FB)
        y0 = W + 6
        for a, nm in ((0, "front"), (90, "side"), (135, "back corner"), (180, "back")):
            rc, rn = ray(s["collar"], a), ray(s["neck"], a)
            txt = f"{nm:>11}: gap collar-to-neck {((rc - rn) * 1000):5.1f} mm" if rc and rn else f"{nm:>11}: -"
            g.text((10, y0), txt, fill=(0, 0, 0), font=F); y0 += 24
        cols.append(im)
    return cols
c0, c1 = panel(B0, "BEFORE"), panel(B1, "AFTER")
o = Image.new("RGB", (W * 2, (W + 150) * len(c0)), (255, 255, 255))
for r, (a, b) in enumerate(zip(c0, c1)): o.paste(a, (0, r * (W + 150))); o.paste(b, (W, r * (W + 150)))
o.save(OUT); print("SLICE SHEET", OUT)
