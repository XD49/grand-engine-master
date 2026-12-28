# FROST-BODY v01: tileable rime texture set for any body / kit material (Art and Layout, 2026-12-13).
# Writes 256 px sources and 128 px game maps:
#   rime_albedo   RGB  white-grey with a little cold blue, a few bright sparkle grains
#   rime_normal   RGB  OpenGL style (Y up, as Unity expects), from the full-growth thickness
#   rime_rough    L    matte 0.85-0.95, sparkle grains lower
#   rime_grow     L    THRESHOLD map: the growth value at which each texel freezes. Black = first (thin needles),
#                      mid grey = clusters round the needles, white = last (the crust between them).
#                      Frost shows where rime_grow < growth (growth 0..1 from the mask recipe).
# Real rime and hoarfrost start as separate small needles and plates on fibres and edges, the crystals then
# branch into clusters, and only at the end grow together into a crust; feather rime grows INTO the wind,
# so the needles lean one way (wind = +X in texture space; turn the projection to set the wind).
import os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

N = 256
rng = np.random.default_rng(7)
here = os.path.dirname(os.path.abspath(__file__))

def tile3(draw_fn):
    """draw on a 3x3 canvas so everything wraps, return the centre tile as float 0..1"""
    big = Image.new("L", (N * 3, N * 3), 0)
    d = ImageDraw.Draw(big)
    for ox in (0, N, 2 * N):
        for oy in (0, N, 2 * N):
            draw_fn(d, ox, oy)
    return np.asarray(big.crop((N, N, 2 * N, 2 * N)), np.float32) / 255.0

def blur_wrap(a, r):
    big = np.tile(a, (3, 3))
    im = Image.fromarray(np.clip(big * 255, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(r))
    return np.asarray(im, np.float32)[N:2 * N, N:2 * N] / 255.0

def wrap_noise(cell):
    g = rng.random((N // cell, N // cell))
    big = np.tile(g, (3, 3))
    im = Image.fromarray((big * 255).astype(np.uint8)).resize((N * 3, N * 3), Image.BICUBIC)
    return np.asarray(im, np.float32)[N:2 * N, N:2 * N] / 255.0

# 1. needles: short sharp crystals leaning into the wind (+X), a few forked
needles = []
for _ in range(900):
    x, y = rng.uniform(0, N), rng.uniform(0, N)
    a = math.radians(rng.normal(0, 28))                     # lean round the wind direction
    L = rng.uniform(3, 11)
    needles.append((x, y, a, L, rng.uniform(0.0, 0.22)))  # last = when it appears (0..0.22)
def draw_needles(d, ox, oy, val_fn, width=1):
    for (x, y, a, L, t) in needles:
        x1, y1 = x + math.cos(a) * L, y + math.sin(a) * L
        d.line([ox + x, oy + y, ox + x1, oy + y1], fill=val_fn(t), width=width)
        if L > 7:                                           # small fork at the tip
            for s in (-1, 1):
                b = a + s * math.radians(55)
                d.line([ox + x1 - math.cos(a) * 3, oy + y1 - math.sin(a) * 3,
                        ox + x1 - math.cos(a) * 3 + math.cos(b) * 3, oy + y1 - math.sin(a) * 3 + math.sin(b) * 3],
                       fill=val_fn(t + 0.05), width=1)
nmask = tile3(lambda d, ox, oy: draw_needles(d, ox, oy, lambda t: 255))
ntime = tile3(lambda d, ox, oy: draw_needles(d, ox, oy, lambda t: int(255 * (1 - t))))   # bright = early

# 2. clusters grow round the needles: nearness by stacked blurs (no scipy here)
near = np.maximum.reduce([blur_wrap(nmask, r) * k for r, k in ((1.2, 2.5), (2.5, 4.0), (4.5, 6.0))])   # small radii: many small gaps, no big holes
near = np.clip(near, 0, 1)
n_mid, n_fine = wrap_noise(16), wrap_noise(4)

# 3. threshold map: needles 0..0.22, clusters ~0.25..0.7 by nearness, crust fill 0.7..1 broken by noise
grow = 0.25 + (1 - near) * 0.55 + (n_mid - 0.5) * 0.08 + (n_fine - 0.5) * 0.12
grow = np.where(nmask > 0.3, 1 - ntime, grow)
# equalise: growth g covers about g of the surface (needles keep their early slots)
order = np.argsort(grow, axis=None)
eq = np.empty(N * N, np.float32); eq[order] = np.linspace(0, 1, N * N)
grow = eq.reshape(N, N)

# 4. thickness at full growth (for the normal): needles stand proud, clusters mid, crust lumpy
thick = np.clip(0.35 + 0.45 * near + 0.25 * nmask + (n_fine - 0.5) * 0.25 + (n_mid - 0.5) * 0.2, 0, 1)
thick = blur_wrap(thick, 0.6)
def normal_from(h, strength=2.2):
    dx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * 0.5 * strength
    dy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * 0.5 * strength
    n = np.dstack([-dx, dy, np.ones_like(h)])            # OpenGL: +Y up (image rows go down, so +dy)
    n /= np.linalg.norm(n, axis=2, keepdims=True)
    return (n * 0.5 + 0.5)
nrm = normal_from(thick)

# 5. albedo: white-grey with a little cold blue; denser crust a touch whiter; thin crystal edges greyer
base = np.array([0.80, 0.84, 0.88], np.float32)                     # hue ~210, low saturation
shade = 0.86 + 0.10 * near + 0.06 * (n_fine - 0.5) + 0.05 * nmask
alb = base * shade[..., None]
spark = (rng.random((N, N)) > 0.992).astype(np.float32) * (thick > 0.45)
alb = np.clip(alb + spark[..., None] * 0.12, 0, 1)
rough = np.clip(0.90 + 0.05 * (n_fine - 0.5) - spark * 0.45, 0, 1)

def save(name, arr, mode):
    a = np.clip(arr, 0, 1)
    im = Image.fromarray((a * 255).astype(np.uint8), mode)
    im.save(os.path.join(here, f"{name}_256.png"))
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(here, f"{name}_128.png"))
save("rime_albedo", alb, "RGB")
save("rime_normal", nrm, "RGB")
save("rime_rough", rough, "L")
save("rime_grow", grow, "L")
Image.fromarray((np.clip(thick, 0, 1) * 255).astype(np.uint8), "L").save(os.path.join(here, "rime_thick_256.png"))
print("saved; grow range", float(grow.min()), float(grow.max()), "mean", float(grow.mean()))
