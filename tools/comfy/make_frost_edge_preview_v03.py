# Frost edge before/after (Art, 2026-12-02): v02 (tight 0.6 m edge) vs v03 (wide soft fringe broken by noise), build mode off/on.
# Runs the shader's own albedo maths (Heat.hlsl FrostFromS + FrostGround frag) on the real 128 px textures, top-down, no lighting.
# A look check only; the in-game capture is the real test. Refuses to overwrite.
import os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
TX = os.path.join(ROOT, "GrandEngine", "Assets", "_Game", "Art", "Shaders", "Frost")      # read only
OUT = os.environ.get("FROST_PREVIEW_OUT") or os.path.join(ROOT, "reports", "board", "img", "Art - Frost edge v02 vs v03.png")
if os.path.exists(OUT): print("EXISTS, not overwriting:", OUT); sys.exit(0)
def tex(n): return np.asarray(Image.open(os.path.join(TX, n)).convert("RGB"), np.float32) / 255
WARM, ICE, NOISE = tex("T_WarmGround_v01.png"), tex("T_FrostCrust_v01.png"), tex("T_FrostNoise_v01.png")
def samp(t, u, v):                                   # bilinear, wrapped, u/v in tiles
    h, w = t.shape[:2]; x = u * w - 0.5; y = v * h - 0.5
    x0 = np.floor(x).astype(int); y0 = np.floor(y).astype(int); fx = (x - x0)[..., None]; fy = (y - y0)[..., None]
    a = t[y0 % h, x0 % w]; b = t[y0 % h, (x0 + 1) % w]; c = t[(y0 + 1) % h, x0 % w]; d = t[(y0 + 1) % h, (x0 + 1) % w]
    return (a * (1 - fx) + b * fx) * (1 - fy) + (c * (1 - fx) + d * fx) * fy
PX = 0.04; R = 50.0                                  # m per pixel; south face radius as in the capture
xs = np.arange(-14, 14, PX); zs = np.arange(-63, -41, PX)          # world x, z (south face: z < 0)
X, Z = np.meshgrid(xs, zs[::-1])                     # top of the image = further from the engine
S = R - np.sqrt(X ** 2 + Z ** 2)
warm = samp(WARM, X / 4, Z / 4); ice = samp(ICE, X / 7, Z / 7); nz = samp(NOISE, X / 16, Z / 16)
XR = X * 0.866 - Z * 0.5; ZR = X * 0.5 + Z * 0.866
fine = samp(NOISE, XR / 3 + 0.37, ZR / 3 + 0.37)[..., 0]
def frost_v02(blend=0.6, wob=0.8):
    return np.where(S >= 0, 0, np.clip((-S - nz[..., 0] * wob) / blend, 0, 1))
def frost_v03(blend=8.0, wob=1.5, a=0.45):
    t = np.clip((-S - nz[..., 0] * wob) / blend, 0, 1); n = np.clip(0.35 * nz[..., 0] + 0.65 * fine, 0, 1)
    f = np.clip((t - a * n) / (1 - a), 0, 1); return np.where(S >= 0, 0, f)
def shade(frost, v03, build, damp_w=3.0, damp_dark=0.28, grid_dark=0.28, lw=0.5):
    damp = np.where(S > 0, 1 - np.clip(S / damp_w, 0, 1), 1.0 if v03 else 0.0)
    g = warm * (1 - damp_dark * damp * (0.7 + 0.3 * nz[..., 1]))[..., None]
    if build:
        f = np.abs(np.mod(np.stack([X, Z], -1) + 0.5, 1) - 0.5); w = PX * 1.2
        l1 = 1 - np.clip(np.minimum(f[..., 0] / w, f[..., 1] / w), 0, 1)
        g = np.where((S >= 0)[..., None], g * (1 - grid_dark * l1)[..., None], g)
    c = g * (1 - frost[..., None]) + ice * frost[..., None]
    if build:
        e = np.clip((S + PX) / PX, 0, 1) * np.clip((lw - S) / PX, 0, 1)
        c = c * (1 - e[..., None]) + np.array([1, 0.69, 0.29]) * e[..., None]
    return Image.fromarray((np.clip(c, 0, 1) * 255).astype(np.uint8))
f2, f3 = frost_v02(), frost_v03()
tiles = [[shade(f2, False, False), shade(f2, False, True)], [shade(f3, True, False), shade(f3, True, True)]]
tw, th = tiles[0][0].size
def font(sz, bold=False):
    for f in (("segoeuib.ttf" if bold else "segoeui.ttf"), "arial.ttf"):
        try: return ImageFont.truetype(f, sz)
        except OSError: pass
    return ImageFont.load_default()
M, TOP, LAB = 40, 150, 50
W = M * 3 + tw * 2; H = TOP + (th + LAB + 30) * 2 + 120
bg, ink, dim, acc = (28, 30, 36), (236, 228, 210), (160, 160, 168), (240, 170, 70)
s = Image.new("RGB", (W, H), bg); d = ImageDraw.Draw(s)
d.text((M, 24), "Frost edge: before (v02) and after (v03)", fill=acc, font=font(44, True))
d.text((M, 84), "Top-down patch of the south edge, 28 x 22 m, the engine is above (top = warm side). Same textures and maths as the shader, no lighting.",
       fill=dim, font=font(24))
labels = [["BEFORE v02, build off: a hard 1 m edge", "BEFORE v02, build on"],
          ["AFTER v03, build off: ~8 m soft fringe, snow melting in patches", "AFTER v03, build on: still fully thawed to the line"]]
for r in range(2):
    for c in range(2):
        x = M + c * (tw + M); y = TOP + r * (th + LAB + 30)
        s.paste(tiles[r][c], (x, y)); d.text((x, y + th + 8), labels[r][c], fill=ink, font=font(26))
y = TOP + 2 * (th + LAB + 30)
d.text((M, y), "v03 values: _FrostBlend 8, _FrostWobble 1.5, _EdgeNoise 0.45 (new), _EdgeNoiseTile 3 (new). Full crust from 9.5 m past the line.",
       fill=dim, font=font(24))
d.text((M, y + 40), "Inside the orange line nothing changes: no frost anywhere you can build.", fill=dim, font=font(24))
os.makedirs(os.path.dirname(OUT), exist_ok=True); s.save(OUT); print("WROTE", OUT, s.size)
