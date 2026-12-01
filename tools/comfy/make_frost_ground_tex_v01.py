# 128 px tileable textures for the frost-ground shader (Art, 2026-12-02; plan: reports/Art - Frost mask shader plan v01.md).
#   T_WarmGround_v01: the thawed court ground (grey-brown grit, the heat-card GROUND colour), tiled every 4 m
#   T_FrostCrust_v01: the frozen crust (blue-white, crack lines, darker grit showing through), tiled every 4 m
#   T_FrostNoise_v01: R = soft blob noise for the edge wobble (16 m), G = fine grain, B = crack mask (for the damp ring)
# All are made with periodic (FFT) noise, so they tile with no seam. PS2 budget: 128 px, no normal maps.
import os
import numpy as np
from PIL import Image
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.environ.get("FROST_TEX_OUT") or os.path.join(ROOT, "GrandEngine", "Assets", "_Game", "Art", "Shaders", "Frost"); os.makedirs(OUT, exist_ok=True)
N = 128
rng = np.random.default_rng(20261202)


def pnoise(scale, seed):
    """periodic noise: white noise low-passed in frequency space; scale = feature size in px"""
    r = np.random.default_rng(seed).standard_normal((N, N))
    f = np.fft.fftfreq(N)[:, None] ** 2 + np.fft.fftfreq(N)[None, :] ** 2
    n = np.real(np.fft.ifft2(np.fft.fft2(r) * np.exp(-f * (scale ** 2) * 9.0)))
    return (n - n.min()) / (n.max() - n.min())


def save(a, name):
    p = os.path.join(OUT, name)
    assert not os.path.exists(p), "refusing to overwrite " + p
    Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).save(p); print("WROTE", p)


# warm ground: grey-brown grit with a few darker stones
base = np.array([122, 117, 108.])
g = 0.55 * pnoise(10, 1) + 0.3 * pnoise(3, 2) + 0.15 * pnoise(1, 3)
stones = (pnoise(4, 4) > 0.78).astype(float) * 0.5
warm = base[None, None, :] * (0.78 + 0.42 * g[..., None] - 0.25 * stones[..., None])
warm[..., 0] += 6 * pnoise(16, 5)                                           # a faint rust drift
save(warm, "T_WarmGround_v01.png")

# frost crust: pale blue-white, soft patches, crack lines where grit shows through
fbase = np.array([186, 198, 206.])
c = 0.6 * pnoise(12, 11) + 0.4 * pnoise(3, 12)
v = pnoise(6, 13)
cracks = np.clip(1 - np.abs(v - 0.5) * 28, 0, 1) * (pnoise(20, 14) > 0.45)  # thin ridge lines, broken up
frost = fbase[None, None, :] * (0.86 + 0.2 * c[..., None])
frost = frost * (1 - 0.35 * cracks[..., None]) + np.array([96, 92, 86.]) * 0.35 * cracks[..., None]
frost[..., 2] += 8 * pnoise(8, 15)                                          # bluer in the hollows
save(frost, "T_FrostCrust_v01.png")

# noise: R blob (edge wobble), G grain, B crack mask
noise = np.stack([pnoise(14, 21) * 255, pnoise(2, 22) * 255, cracks * 255], -1)
save(noise, "T_FrostNoise_v01.png")
