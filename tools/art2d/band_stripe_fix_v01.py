# Art 2D fix (2026-12-05): turn a solid yellow band/sash on the Master's coat in a raw Codex story picture into the
# black-and-yellow HAZARD STRIPE band (yours #F2B226 + stencil #1E1E1E, 45 deg stripes). Keeps the raw base finish and its shading:
# only yellow pixels inside --box (required) are touched; dark stripes take the stencil colour scaled by the pixel's own light.
# Usage: python tools/art2d/band_stripe_fix_v01.py <in.png> <out.png> --box x0 y0 x1 y1 [--period px]
import sys, numpy as np
from PIL import Image
a = sys.argv[1:]; src, dst = a[0], a[1]
box = [int(v) for v in a[a.index("--box") + 1:a.index("--box") + 5]] if "--box" in a else None
im = np.asarray(Image.open(src).convert("RGB")).astype(float) / 255
r, g, b = im[..., 0], im[..., 1], im[..., 2]; mx, mn = im.max(-1), im.min(-1); s = (mx - mn) / (mx + 1e-6)
m = (r > 0.35) & (g > 0.22) & (b < 0.4) & (s > 0.42) & (r >= g * 0.95) & (g > b * 1.5) & ((r - g) < 0.38)
if box: z = np.zeros_like(m); z[box[1]:box[3], box[0]:box[2]] = True; m &= z
ys, xs = np.nonzero(m); w = xs.max() - xs.min() + 1; h = ys.max() - ys.min() + 1
th = max(4, m.sum() / max(w, h))                              # band thickness ~ area / length
per = float(a[a.index("--period") + 1]) if "--period" in a else max(6.0, th * 1.1)
yy, xx = np.mgrid[0:im.shape[0], 0:im.shape[1]]
dark = (((xx + yy) / per).astype(int) % 2 == 0) & m
lum = im.max(-1); ref = np.percentile(lum[m], 90)
st = np.array([0x1E, 0x1E, 0x1E]) / 255
out = im.copy(); out[dark] = np.clip(st[None, :] * (0.6 + 0.8 * (lum[dark] / ref))[:, None], 0, 1)
Image.fromarray((out * 255 + 0.5).astype(np.uint8)).save(dst)
print("band px %d  bbox %d,%d %dx%d  thickness %.1f  period %.1f  -> %s" % (m.sum(), xs.min(), ys.min(), w, h, th, per, dst))
