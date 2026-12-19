# Watcher v01 post: eye bloom, falling snow, light grade. python post_v01.py in.png out.png A|B
import sys, numpy as np
from PIL import Image, ImageFilter, ImageDraw

src, out, fr = sys.argv[1:4]
night = fr == "B"
im = Image.open(src).convert("RGB")
a = np.asarray(im).astype(np.float32) / 255
H, W = a.shape[:2]
rng = np.random.default_rng(11)

# night: paint the eye's beam shaft as a soft additive wedge (Eevee has no cheap volumetric shaft at this scale)
if night:
    import json, os
    bj = src[:-4] + "_beam.json"
    if os.path.exists(bj):
        J = json.load(open(bj)); E = np.array(J["eye"]) * (W, H); L = np.array(J["end_l"]) * (W, H); R = np.array(J["end_r"]) * (W, H)
        yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
        Cn = (L + R) / 2; ax = Cn - E; ln = np.linalg.norm(ax); u = ax / ln; nv = np.array([-u[1], u[0]])
        t = ((xx - E[0]) * u[0] + (yy - E[1]) * u[1]) / ln
        o = (xx - E[0]) * nv[0] + (yy - E[1]) * nv[1]
        half = 1.5 + np.clip(t, 0, 1) * np.linalg.norm(R - L) / 2
        tc = np.clip((t - 0.7) / 0.32, 0, 1); prof = np.exp(-(o / half) ** 2 * 2.2) * (t > 0) * (1 - tc * tc * (3 - 2 * tc))
        fall = 0.35 * np.exp(-np.clip(t, 0, 1) * 2.2) + 0.10
        shaft = (prof * fall)[..., None] * np.array([1.0, 0.86, 0.64], np.float32)
        a = 1 - (1 - a) * (1 - np.clip(shaft, 0, 1))
        # faint glow in the fog round the head
        r2 = ((xx - E[0]) ** 2 + (yy - E[1]) ** 2) / (0.05 * W) ** 2
        a = 1 - (1 - a) * (1 - (np.exp(-r2) * 0.10)[..., None] * np.array([1.0, 0.86, 0.64], np.float32))

# bloom from the brightest pixels (eye, beam, fire)
lum = a.mean(2)
th = 0.55 if night else 0.97
mask = np.clip((lum - th) / (1 - th + 1e-3), 0, 1)[..., None] * a
bl = np.zeros_like(a)
for r, k in ((4, 0.9), (16, 0.7), (60, 0.5 if night else 0.25)):
    m = Image.fromarray((np.clip(mask, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(r))
    bl += np.asarray(m).astype(np.float32) / 255 * k
a = 1 - (1 - a) * (1 - np.clip(bl, 0, 1))   # screen

# grade: gentle S-curve, keep it washed out
if not night:
    a = np.clip((a - 0.5) * 1.12 + 0.5, 0, 1)

# vignette
yy, xx = np.mgrid[0:H, 0:W]
d = np.sqrt(((xx - W / 2) / (W / 2)) ** 2 + ((yy - H / 2) / (H / 2)) ** 2)
a *= (1 - (0.10 if not night else 0.35) * np.clip(d - 0.4, 0, 1) ** 1.5)[..., None]

# falling snow: far fine flakes + a few near soft ones
img = Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).convert("RGBA")
for layer, (n, rmin, rmax, blur, alpha) in enumerate(((2600, 0.6, 1.4, 0.4, 120), (500, 1.5, 3.0, 1.2, 110), (40, 4, 8, 3, 90))):
    lay = Image.new("RGBA", (W, H), (255, 196, 140, 0) if night else (245, 247, 250, 0)); dr = ImageDraw.Draw(lay)
    for _ in range(n):
        x, y = rng.uniform(0, W), rng.uniform(0, H); r = rng.uniform(rmin, rmax)
        if night:
            # only flakes near the fire (lower right of frame) or in the beam catch light
            fx, fy = 0.62 * W, 0.86 * H
            near = np.exp(-(((x - fx) / (0.2 * W)) ** 2 + ((y - fy) / (0.25 * H)) ** 2))
            if rng.random() > near * 0.8 + 0.015: continue
            col = (255, 196, 140, int(alpha * (0.4 + 0.8 * near)))
        else:
            col = (245, 247, 250, alpha)
        dr.ellipse((x - r, y - r * 1.3, x + r, y + r * 1.3), fill=col)
    lay = lay.filter(ImageFilter.GaussianBlur(blur))
    img = Image.alpha_composite(img, lay)

# fine grain
g = rng.normal(0, 0.012 if not night else 0.008, (H, W, 1)).astype(np.float32)
b = np.asarray(img.convert("RGB")).astype(np.float32) / 255 + g
Image.fromarray((np.clip(b, 0, 1) * 255).astype(np.uint8)).save(out)
print("post", out)
