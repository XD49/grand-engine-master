"""Render a way-home map txt (from CwProbeWayHome60) to a PNG: north up, scale bar, coordinates, legend."""
import sys, math
from PIL import Image, ImageDraw, ImageFont

src, out = sys.argv[1], sys.argv[2]
lines = open(src, encoding="utf-8").read().splitlines()
meta, rows = {}, []
camp, dead, ways = [], [], []
x0 = z0 = None
for ln in lines:
    if ln.startswith("#"):
        if "x0" in ln:
            p = ln.split(";")
            for q in p:
                q = q.strip()
                if q.startswith("x0"):
                    parts = q.split()
                    x0, z0 = float(parts[1]), float(parts[3])
            seed = ln.split("seed")[1].split(";")[0].strip()
        continue
    k = ln.split(" ", 1)[0]
    if k in ("hull", "wake", "tree", "still", "pinch"):
        a = ln.split(); meta[k] = (float(a[1]), float(a[2])); continue
    if k == "deadtree":
        a = ln.split(); dead.append((float(a[1]), float(a[2]))); continue
    if k == "camptree":
        a = ln.split(); camp.append((float(a[1]), float(a[2]))); continue
    if k == "line":
        a = ln.split(); pts = [tuple(map(float, s.split(","))) for s in a[2:]]; ways.append((a[1], pts)); continue
    rows.append(ln)

M = len(rows); C = 0.5; S = 2  # 2 px per 0.5 m cell -> 4 px per metre
H = len(rows); W = len(rows[0])
heights = [list(map(float, r.split())) for r in open(src.replace(".txt", "_heights.txt")).read().splitlines() if r.strip()]
# heights: 1 m grid, row 0 = south
hmin = min(min(r) for r in heights); hmax = max(max(r) for r in heights)
pad_l, pad_t, pad_r, pad_b = 70, 50, 260, 60
img = Image.new("RGB", (pad_l + W * S + pad_r, pad_t + H * S + pad_b), (255, 255, 255))
px = img.load()
col = {"W": (90, 90, 90), "R": (140, 100, 60), "F": (220, 40, 40)}
for j in range(H):
    r = rows[j]
    for i in range(W):
        ch = r[i]
        if ch == ".":
            hj, hi = min(len(heights) - 1, j // 2), min(len(heights[0]) - 1, i // 2)
            t = (heights[hj][hi] - hmin) / max(0.01, hmax - hmin)
            g = int(235 - 70 * t); c = (g, g, min(255, g + 15))
        else:
            c = col[ch]
        y = pad_t + (H - 1 - j) * S; x = pad_l + i * S
        for dy in range(S):
            for dx in range(S):
                px[x + dx, y + dy] = c
d = ImageDraw.Draw(img)
try:
    f = ImageFont.truetype("arial.ttf", 13); fb = ImageFont.truetype("arialbd.ttf", 15)
except Exception:
    f = fb = ImageFont.load_default()
def P(x, z):
    return (pad_l + (x - x0) / C * S, pad_t + (H - (z - z0) / C) * S)
# ways home
pal = {"N": (0, 90, 200), "NE": (0, 150, 150), "E": (0, 150, 0), "SE": (120, 150, 0), "S": (200, 120, 0), "SW": (170, 0, 170), "W": (90, 0, 200), "NW": (0, 0, 120)}
for name, pts in ways:
    dirn, kind = name.split("_", 1)
    c = pal.get(dirn, (0, 0, 0))
    q = [P(*p) for p in pts]
    if kind == "out":
        d.line(q, fill=c, width=2)
    else:  # the grid's way home where the way out cannot be walked back: dashed, thicker
        for k in range(0, len(q) - 1, 2):
            d.line([q[k], q[k + 1]], fill=c, width=4)
    if kind == "out" and q:
        d.text((q[-1][0] + 4, q[-1][1] - 7), dirn, fill=c, font=fb)
for (x, z) in dead:
    a, b = P(x, z); d.ellipse([a - 3, b - 3, a + 3, b + 3], fill=(150, 150, 150), outline=(80, 80, 80))
def inside(x, z):
    return x0 <= x <= x0 + W * C and z0 <= z <= z0 + H * C
for a_ in sys.argv[3:]:  # extra marks: still=x,z  pinch=x,z
    k, v = a_.split("="); meta[k] = tuple(map(float, v.split(",")))
off = [(x, z) for (x, z) in camp if not inside(x, z)]; offnote = []
for (x, z) in camp:
    if inside(x, z):
        a, b = P(x, z); d.ellipse([a - 4, b - 4, a + 4, b + 4], fill=(0, 120, 0), outline=(0, 60, 0))
if "tree" in meta and inside(*meta["tree"]):
    a, b = P(*meta["tree"]); d.ellipse([a - 7, b - 7, a + 7, b + 7], outline=(0, 90, 0), width=3)
if off:  # live trees beyond the map: an arrow at the edge, pointing to them
    zs = [z for _, z in off]; xs = [x for x, _ in off]; zm = sum(zs) / len(zs)
    xm = sum(xs) / len(xs); hx, hz = meta["hull"]; west = xm < x0; east = xm > x0 + W * C
    dm = [math.hypot(x - hx, z - hz) for x, z in off]
    if west or east:
        a, b = P(x0 if west else x0 + W * C, max(z0, min(z0 + H * C, zm))); s_ = 1 if west else -1
        d.polygon([(a + 2 * s_, b), (a + 14 * s_, b - 7), (a + 14 * s_, b + 7)], fill=(0, 120, 0)); tx = a + 18 if west else a - 200
    else:  # north or south of the square
        north = zm > z0 + H * C; a, b = P(max(x0, min(x0 + W * C, xm)), z0 + H * C if north else z0); s_ = 1 if north else -1
        d.polygon([(a, b + 2 * s_), (a - 7, b + 14 * s_), (a + 7, b + 14 * s_)], fill=(0, 120, 0)); tx = a - 90
    b = b if (west or east) else (b + 18 if b < pad_t + 10 else b - 75); a = tx - 18 if (west or east) else tx
    lines_ = [f"{len(off)} camp tree{'s' if len(off) > 1 else ''} off the map", f"x {min(xs):.0f} to {max(xs):.0f}, z {min(zs):.0f} to {max(zs):.0f}", f"{min(dm):.0f} to {max(dm):.0f} m from the hull place", "(the still rule's tree among them)" if "tree" in meta and not inside(*meta["tree"]) else ""]
    offnote = [t_ for t_ in lines_ if t_]
if "pinch" in meta:
    a, b = P(*meta["pinch"]); d.line([(a - 6, b - 6), (a + 6, b + 6)], fill=(0, 0, 0), width=3); d.line([(a - 6, b + 6), (a + 6, b - 6)], fill=(0, 0, 0), width=3)
if "still" in meta:
    a, b = P(*meta["still"]); d.rectangle([a - 7, b - 5, a + 7, b + 5], fill=(255, 255, 255), outline=(0, 0, 0), width=2); d.ellipse([a - 3, b - 3, a + 3, b + 3], fill=(0, 0, 0))
a, b = P(*meta["hull"]); d.rectangle([a - 6, b - 6, a + 6, b + 6], fill=(255, 200, 0), outline=(0, 0, 0), width=2)
a, b = P(*meta["wake"]); d.polygon([(a, b - 7), (a - 6, b + 5), (a + 6, b + 5)], fill=(0, 200, 255), outline=(0, 0, 0))
# coordinates: ticks every 20 m
for xv in range(int(math.ceil(x0 / 20) * 20), int(x0 + W * C) + 1, 20):
    a, _ = P(xv, z0); d.line([(a, pad_t + H * S), (a, pad_t + H * S + 6)], fill=0); d.text((a - 12, pad_t + H * S + 8), f"x {xv}", fill=0, font=f)
for zv in range(int(math.ceil(z0 / 20) * 20), int(z0 + H * C) + 1, 20):
    _, b = P(x0, zv); d.line([(pad_l - 6, b), (pad_l, b)], fill=0); d.text((4, b - 7), f"z {zv}", fill=0, font=f)
d.rectangle([pad_l, pad_t, pad_l + W * S, pad_t + H * S], outline=0)
d.text((pad_l, 10), f"Way home, seed {seed}: ground scan 0.25 m (drawn at 0.5 m), {W*C:.0f} x {H*C:.0f} m round the hull place", fill=0, font=fb)
# legend
lx = pad_l + W * S + 20; ly = pad_t
d.polygon([(lx + 20, ly), (lx + 10, ly + 30), (lx + 30, ly + 30)], fill=0); d.text((lx + 15, ly + 32), "N", fill=0, font=fb)
ly += 60
d.line([(lx, ly), (lx + 20 / C * S, ly)], fill=0, width=3); d.text((lx, ly + 5), "20 m", fill=0, font=f); ly += 35
items = [("box", (255, 200, 0), "his hull place"), ("tri", (0, 200, 255), "where he wakes"),
         ("dot", (0, 120, 0), "camp tree (live, can be felled)"), ("dot", (150, 150, 150), "dead tree / snag (no object)"), ("ring", (0, 90, 0), "tree used for the still rule"), ("cam", None, "where the 20:00 still was taken"), ("x", None, "the nose pinch, where stops are counted"),
         ("sq", col["F"], "face of 50 deg or more"), ("sq", col["W"], "wreck / bank (body does not fit)"),
         ("sq", col["R"], "rock / fixed thing"), ("sq", (200, 200, 215), "open ground (darker = higher)"),
         ("line", (0, 0, 0), "way out (the grid's shortest)"), ("dash", (0, 0, 0), "the grid's way home where it"), (None, None, "   refuses the way out reversed")]
for kind, c, t in items:
    if kind == "box": d.rectangle([lx, ly, lx + 12, ly + 12], fill=c, outline=0)
    elif kind == "tri": d.polygon([(lx + 6, ly), (lx, ly + 12), (lx + 12, ly + 12)], fill=c, outline=0)
    elif kind == "dot": d.ellipse([lx + 2, ly + 2, lx + 10, ly + 10], fill=c)
    elif kind == "ring": d.ellipse([lx, ly, lx + 12, ly + 12], outline=c, width=3)
    elif kind == "cam": d.rectangle([lx, ly + 1, lx + 12, ly + 11], fill=(255, 255, 255), outline=0, width=2); d.ellipse([lx + 4, ly + 4, lx + 8, ly + 8], fill=0)
    elif kind == "x": d.line([(lx, ly), (lx + 12, ly + 12)], fill=0, width=3); d.line([(lx, ly + 12), (lx + 12, ly)], fill=0, width=3)
    elif kind == "sq": d.rectangle([lx, ly, lx + 12, ly + 12], fill=c)
    elif kind == "line": d.line([(lx, ly + 6), (lx + 14, ly + 6)], fill=c, width=2)
    elif kind == "dash": d.line([(lx, ly + 6), (lx + 5, ly + 6)], fill=c, width=4); d.line([(lx + 9, ly + 6), (lx + 14, ly + 6)], fill=c, width=4)
    d.text((lx + 20, ly - 1), t, fill=0, font=f); ly += 20
ly += 10
for k, c in pal.items():
    d.line([(lx, ly + 6), (lx + 14, ly + 6)], fill=c, width=3); d.text((lx + 20, ly - 1), k, fill=0, font=f); ly += 18
if offnote:
    ly += 14; d.polygon([(lx + 12, ly + 6), (lx, ly), (lx, ly + 12)], fill=(0, 120, 0))
    for n_, t_ in enumerate(offnote): d.text((lx + 20, ly - 1 + 16 * n_), t_, fill=(0, 90, 0), font=f)
img.save(out)
print(out, img.size)
