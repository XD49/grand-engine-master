# Watcher v02: paint a thin steel halo ring (an ellipse) behind a head, and optionally clone sky over a small patch.
# python halo_paint_v01.py in.png out.png cx cy rx ry width [--patch x0 y0 x1 y1 dx]
import argparse, os
from PIL import Image, ImageDraw
ap = argparse.ArgumentParser(); ap.add_argument("inp"); ap.add_argument("out")
for k in ("cx", "cy", "rx", "ry", "w"): ap.add_argument(k, type=float)
ap.add_argument("--patch", type=int, nargs=5); ap.add_argument("--behind", type=int, nargs=4, help="box where the ring passes behind the head (not drawn)")
a = ap.parse_args()
if os.path.exists(a.out): print("EXISTS", a.out); raise SystemExit
im = Image.open(a.inp).convert("RGB")
if a.patch:
    x0, y0, x1, y1, dx = a.patch                     # feathered: fill with the blurred surroundings
    from PIL import ImageFilter
    fill = im.filter(ImageFilter.GaussianBlur(max(x1 - x0, y1 - y0)))
    m = Image.new("L", im.size, 0); ImageDraw.Draw(m).rectangle((x0, y0, x1, y1), fill=255); m = m.filter(ImageFilter.GaussianBlur(4))
    im = Image.composite(fill, im, m)
S = 4; W, H = im.size
ring = Image.new("L", (W * S, H * S), 0); d = ImageDraw.Draw(ring)
d.ellipse(((a.cx - a.rx) * S, (a.cy - a.ry) * S, (a.cx + a.rx) * S, (a.cy + a.ry) * S), outline=255, width=int(a.w * S))
lit = Image.new("L", (W * S, H * S), 0); d2 = ImageDraw.Draw(lit)          # thin pale rim on the upper-left of the ring
d2.arc(((a.cx - a.rx) * S, (a.cy - a.ry) * S, (a.cx + a.rx) * S, (a.cy + a.ry) * S), 150, 300, fill=255, width=max(1, int(a.w * S * 0.35)))
if a.behind:
    bx0, by0, bx1, by1 = [v * S for v in a.behind]; d.rectangle((bx0, by0, bx1, by1), fill=0); d2.rectangle((bx0, by0, bx1, by1), fill=0)
ring = ring.resize((W, H), Image.LANCZOS); lit = lit.resize((W, H), Image.LANCZOS)
im = Image.composite(Image.new("RGB", (W, H), (58, 60, 64)), im, ring)
im = Image.composite(Image.new("RGB", (W, H), (150, 154, 160)), im, lit)
im.save(a.out); print("WROTE", a.out)
