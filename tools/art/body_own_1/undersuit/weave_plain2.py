# SUIT-WRINKLE-2 (d): a plain-weave detail normal made here (no download, own work). Plain weave = over-under in both directions,
# so it looks the same turned 90 degrees: the suit's UV islands (turned 0/90) no longer show the twill changing direction at seams.
# Tileable 512 px, 8 yarns per tile each way (the tile keeps the WRINKLE-1 UV tiling 24.6 -> ~1 mm yarns, a canvas-duck weight),
# yarn crowns + small slub unevenness so it is not CG-perfect. Output: OpenGL tangent normal (y up, Unity).
# Run: python -I weave_plain2.py <out png>
import sys, numpy as np
from PIL import Image
N = 512; Y = 8; rng = np.random.default_rng(7)
u = (np.arange(N) + .5) / N * Y; U, Vv = np.meshgrid(u, u)
iu, iv = np.floor(U).astype(int), np.floor(Vv).astype(int); fu, fv = U - iu, Vv - iv
over = (iu + iv) % 2 == 0                                         # warp on top where True, weft on top elsewhere
def crown(f): return np.sqrt(np.clip(1 - ((f - .5) / .46) ** 2, 0, 1))
def slub(idx, f, seed):                                          # tileable thickness wobble along each yarn
    r = np.random.default_rng(seed).random((Y, 4)); k = np.arange(4)
    return 1 + .12 * sum(np.sin(2 * np.pi * (kk + 1) * f / Y * Y / Y + r[idx % Y, kk] * 6.28) * (.5 ** kk) for kk in range(3))
warp = crown(fu) * (.55 + .45 * np.sin(np.pi * fv) * np.where(over, 1, -.6)) * slub(iu, Vv, 1)
weft = crown(fv) * (.55 + .45 * np.sin(np.pi * fu) * np.where(~over, 1, -.6)) * slub(iv, U, 2)
h = np.maximum(warp, weft) + .03 * rng.standard_normal((N, N))
h = h - h.mean()
k = np.fft.fftfreq(N); H = np.fft.fft2(h) * np.exp(-(k[None, :] ** 2 + k[:, None] ** 2) * (N / 180) ** 2 * 40); h = np.real(np.fft.ifft2(H))
s = 3.2; gx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * s; gy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * s
n = np.dstack([-gx, gy, np.ones_like(h)]); n /= np.linalg.norm(n, axis=2, keepdims=True)
Image.fromarray(np.uint8(np.clip((n * .5 + .5) * 255, 0, 255))).save(sys.argv[1]); print("WEAVE", sys.argv[1], "z min %.2f" % n[..., 2].min())
