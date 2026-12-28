# FROST-BODY v03: fine 2-scale threshold grain (Art and Layout, 2026-12-13).
# Used ONLY to break the frost boundary at fine scale; coverage itself comes from the body shape.
# Tile = 0.15 m on the body (object scale 6.67): fine cells 12 px ~ 0.7 cm, coarse cells 32 px ~ 1.9 cm.
# Rank-equalised 0..1 so the boundary shift is even. Writes rime_grain_v03_256.png and _128.png (linear).
import os
import numpy as np
from PIL import Image
N = 256; rng = np.random.default_rng(11); here = os.path.dirname(os.path.abspath(__file__))
def wrap_noise(cells):
    g = rng.random((cells, cells))
    big = np.tile(g, (3, 3))
    im = Image.fromarray((big * 255).astype(np.uint8)).resize((N * 3, N * 3), Image.BICUBIC)
    return np.asarray(im, np.float32)[N:2 * N, N:2 * N] / 255.0
fine, coarse, grit = wrap_noise(N // 12), wrap_noise(N // 32), rng.random((N, N)).astype(np.float32)
v = 0.55 * fine + 0.30 * coarse + 0.15 * grit
r = np.empty(N * N, np.float32); r[np.argsort(v, axis=None)] = np.linspace(0, 1, N * N); v = r.reshape(N, N)
im = Image.fromarray((v * 255).astype(np.uint8), "L")
im.save(os.path.join(here, "rime_grain_v03_256.png")); im.resize((128, 128), Image.LANCZOS).save(os.path.join(here, "rime_grain_v03_128.png"))
print("ok")
