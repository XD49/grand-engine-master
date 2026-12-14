# honest comparison overlay (v08): his v01 silhouette scaled x1.25 vs the reworked v08, ortho 1 px = 1.25 mm. usage: python proof6.py <dir> <view> <mine> <out.jpg>
import sys, numpy as np
from PIL import Image, ImageDraw
def dil(m):
    o = m.copy(); o[1:] |= m[:-1]; o[:-1] |= m[1:]; o[:, 1:] |= m[:, :-1]; o[:, :-1] |= m[:, 1:]
    o[1:, 1:] |= m[:-1, :-1]; o[:-1, :-1] |= m[1:, 1:]; o[1:, :-1] |= m[:-1, 1:]; o[:-1, 1:] |= m[1:, :-1]; return o
def dist(m, n=80):                       # chessboard distance (mm) from m, up to n
    d = np.full(m.shape, n, float); cur = m.copy(); d[cur] = 0
    for i in range(1, n):
        nx = dil(cur); d[nx & ~cur] = i; cur = nx
    return d
def erode(m, k): return ~dil(~m) if k == 1 else erode(~dil(~m), k - 1)
d, view, mine, out = sys.argv[1:5]
def mask(k):
    a = np.asarray(Image.open(f"{d}/{k}_ortho_{view}.png").convert("RGBA"))[..., 3]; return a > 127
H, M = mask("his"), mask(mine)
grow, lost = M & ~H, H & ~M
dist_out = dist(H)          # mm outside his outline
dist_in = dist(~H)
g = dist_out[grow]; l = dist_in[lost]
big = grow & (dist_out > 3)
blobs = []
for y in range(0, H.shape[0], 40):
    for x in range(0, H.shape[1], 40):
        c = big[y:y+40, x:x+40]
        if c.any(): blobs.append((int(dist_out[y:y+40, x:x+40][c].max()), int(c.sum()), (y + 20, x + 20)))
blobs = sorted(blobs, reverse=True)[:8]
edge = lambda m: m ^ erode(m, 2)
img = np.full(H.shape + (3,), 236, np.uint8)
img[H] = (205, 205, 210); img[grow] = (255, 170, 90); img[lost] = (90, 170, 255)
img[edge(M)] = (210, 90, 0); img[edge(H)] = (20, 20, 30)
im = Image.fromarray(img); dr = ImageDraw.Draw(im)
dr.text((14, 12), f"{view}: black = director's outline, orange = v08 outline (both at 1.0 m)", fill=(0, 0, 0))
dr.text((14, 28), f"added area {grow.sum()*1.5625/100:.0f} cm2 ({100*grow.sum()/H.sum():.1f}% of his), removed {lost.sum()*1.5625/100:.0f} cm2 ({100*lost.sum()/H.sum():.1f}%); max out {(g.max() if g.size else 0)*1.25:.0f} mm, max in {(l.max() if l.size else 0)*1.25:.0f} mm", fill=(0, 0, 0))
for mx, ar, (cy, cx) in blobs: dr.ellipse((cx - 22, cy - 22, cx + 22, cy + 22), outline=(200, 0, 0), width=2); dr.text((cx + 25, cy - 6), f"{mx*1.25:.0f} mm", fill=(200, 0, 0))
im.save(out, quality=92)
print("PROOF", view, mine, "his_px", int(H.sum()), "added", int(grow.sum()), "removed", int(lost.sum()), "maxout", round(float(g.max()) if g.size else 0, 1), "maxin", round(float(l.max()) if l.size else 0, 1), "blobs", [(b[0], b[1], (int(b[2][1]), int(b[2][0]))) for b in blobs])
