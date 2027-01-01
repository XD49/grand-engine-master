"""SHEPHERD-14: the fine detail of the body goes in the texture. T_Crane_Steel6.png = tex10's steel tile (128 px, 2 m a tile at 64 px a metre) with plate seams every metre and a rivet every 12.5 cm beside them, and rust runs under the seams.
Run: python tex14.py <textures_dir>. Hand-made by this script on Art 2's own tile: no photo, no AI."""
import sys, os
import numpy as np
from PIL import Image
T = sys.argv[1]; a = np.asarray(Image.open(os.path.join(T, 'T_Crane_Steel.png')).convert('RGB')).astype(np.float32) / 255; n = a.shape[0]; assert n == 128, n
rng = np.random.default_rng(6); rust = np.array((0.36, 0.20, 0.11), np.float32)
for c in (20, 84):                                           # a seam across and a seam down, every metre
    a[c, :] *= 0.45; a[c + 1, :] = np.clip(a[c + 1, :] * 1.25 + 0.03, 0, 1); a[:, c] *= 0.45; a[:, c + 1] = np.clip(a[:, c + 1] * 1.25 + 0.03, 0, 1)
    for x in range(4, n, 8):                                 # rivets: a light head, a dark foot
        for yy, xx in ((c - 3, x), (x, c - 3)):
            a[yy % n, xx % n] = np.clip(a[yy % n, xx % n] * 1.7 + 0.06, 0, 1); a[(yy + 1) % n, xx % n] *= 0.5
    for x in range(n):                                       # rust runs down from the seam
        if rng.random() < 0.28:
            L = int(rng.integers(3, 14))
            for k in range(L): f = 0.5 * (1 - k / L); a[(c + 2 + k) % n, x] = a[(c + 2 + k) % n, x] * (1 - f) + rust * f
Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).save(os.path.join(T, 'T_Crane_Steel6.png')); print('T_Crane_Steel6.png')
