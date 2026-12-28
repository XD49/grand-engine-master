# Post for stoker_look_v01 renders: depth fog from the _T pass, a soft glow round the fire, then the washed-out grade
# (lifted blacks, everything grey except fire colours). usage: python post.py <in_dir> <out_dir> [names...]
import sys, os, glob, numpy as np
from PIL import Image, ImageFilter
IN, OUT = sys.argv[1], sys.argv[2]
names = sys.argv[3:] or [os.path.basename(p) for p in glob.glob(os.path.join(IN, "*.png")) if not p.endswith("_T.png")]
FOGC = np.array([150, 156, 168], np.float32) / 255

def fire_mask(a):
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    mx = a.max(-1); mn = a.min(-1); sat = (mx - mn) / np.maximum(mx, 1e-4)
    return np.clip((sat - 0.22) / 0.2, 0, 1) * (r > g) * (g >= b * 0.9) * np.clip((mx - 0.35) / 0.2, 0, 1)

for n in names:
    a = np.asarray(Image.open(os.path.join(IN, n)).convert("RGB")).astype(np.float32) / 255
    fm0 = fire_mask(a)
    tp = os.path.join(IN, n.replace(".png", "_T.png"))
    if os.path.exists(tp):
        T = np.asarray(Image.open(tp).convert("L")).astype(np.float32)[..., None] / 255
        fc = FOGC * (0.62 if "_edge" in n else 0.30 if "_night" in n else 0.92 if "_frozen" in n else 1.0)   # dusk/night fog is darker
        a = a * T + fc * (1 - T)
        # fire seen through fog: keep some of its punch (a lamp in fog still reads), plus a halo
        src = np.asarray(Image.open(os.path.join(IN, n)).convert("RGB")).astype(np.float32) / 255
        a = a * (1 - fm0[..., None] * 0.55) + src * fm0[..., None] * 0.55 * np.maximum(T, 0.35)
    fm = fire_mask(a)
    glow = Image.fromarray((np.clip(a * fm[..., None], 0, 1) * 255).astype(np.uint8))
    g1 = np.asarray(glow.filter(ImageFilter.GaussianBlur(6))).astype(np.float32) / 255
    g2 = np.asarray(glow.filter(ImageFilter.GaussianBlur(22))).astype(np.float32) / 255
    a = 1 - (1 - a) * (1 - np.clip(g1 * 0.6 + g2 * 0.45, 0, 1))
    # washed grade: desaturate all but fire, lift blacks, soften contrast
    L = (a @ np.array([0.2126, 0.7152, 0.0722], np.float32))[..., None]
    keep = np.maximum(fm, fire_mask(a))[..., None]
    a = L + (a - L) * (0.25 + 0.75 * keep)
    a = 0.08 + a * 0.88
    Image.fromarray((np.clip(a, 0, 1) * 255 + 0.5).astype(np.uint8)).save(os.path.join(OUT, n))
    print("post", n)
