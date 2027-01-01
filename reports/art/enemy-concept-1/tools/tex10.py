"""SHEPHERD-10 item 2: the Crane's textures, the house way: real photos (ambientCG, CC0, already in ArtSource/_PhotoSource),
graded dark, rust and frost laid in, then cut down to 128 px for a 2 m tile = 64 px a metre.
Run: python tex10.py <out_dir>"""
import sys, os, glob
import numpy as np
from PIL import Image, ImageFilter
OUT = sys.argv[1]; os.makedirs(OUT, exist_ok=True)
SRC = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', '..', 'ArtSource', '_PhotoSource', 'ambientCG')
def load(n, k='Color'): return np.asarray(Image.open(glob.glob(os.path.join(SRC, n, '*_%s.jpg' % k))[0]).convert('RGB').resize((512, 512), Image.LANCZOS)).astype(np.float32) / 255
rng = np.random.default_rng(7)
def noise(sz, blur):
    a = rng.random((sz, sz)).astype(np.float32); im = Image.fromarray((a * 255).astype(np.uint8), 'L').resize((512, 512), Image.BICUBIC)
    a = np.asarray(im.filter(ImageFilter.GaussianBlur(blur))).astype(np.float32) / 255; return (a - a.min()) / (a.max() - a.min() + 1e-6)
soot, steel, rustp, worn, snow = load('Metal046B'), load('Metal038'), load('Metal041B'), load('Metal032'), load('Snow015')
lum = lambda a: a.mean(axis=2, keepdims=True)
rmask = np.clip((rustp[..., 0:1] - rustp[..., 2:3] - 0.12) * 4, 0, 1)                     # where the photo is rusty
detail = (lum(soot) - lum(soot).mean()) * 2.2 + (lum(steel) - lum(steel).mean()) * 1.6   # the photos' grain and stains
blot = noise(9, 22)[..., None]; fine = noise(128, 0.6)[..., None]
pits = (noise(170, 0.9)[..., None] > 0.80).astype(np.float32) * noise(40, 3)[..., None]          # pitting: small dark holes, in patches
_s = rng.random((4, 96)).astype(np.float32); streak = np.asarray(Image.fromarray((_s * 255).astype(np.uint8), 'L').resize((512, 512), Image.BICUBIC)).astype(np.float32)[..., None] / 255
streak = np.clip((streak - 0.74) * 4.0, 0, 1) * np.clip((noise(5, 30)[..., None] - 0.35) * 2.2, 0, 1)                # rust and melt water run DOWN the part
def grade(base_rgb, rust_amt, rust_rgb, dark_blot, grain=1.0, pit=0.6, run=0.6):
    a = np.array(base_rgb, np.float32)[None, None, :] / 255 * (1 + detail * grain) * (1 - dark_blot * (blot > 0.55) * (blot - 0.55) * 2.2)
    rm = np.clip(rmask * rust_amt + streak * run, 0, 1)
    a = a * (1 - rm) + np.array(rust_rgb, np.float32)[None, None, :] / 255 * (0.6 + 0.8 * lum(rustp)) * rm
    return np.clip(a * (1 - pits * pit) + (fine - 0.5) * 0.03, 0, 1)
def frost(a, amt, patch=1.0, speck=0.45):
    smask = np.clip((lum(snow) - 0.50) * 3.0, 0, 1) * (0.45 + 0.55 * noise(7, 20)[..., None]); smask = np.clip(smask * amt * patch + (fine > 0.80) * speck * amt, 0, 1) * (1 - streak * 0.8)
    return a * (1 - smask) + np.array((196, 206, 220), np.float32)[None, None, :] / 255 * (0.80 + 0.20 * lum(snow)) * smask
def save(a, name):
    im = Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).resize((128, 128), Image.LANCZOS); im.save(os.path.join(OUT, name + '.png')); return im
S = grade((36, 37, 41), 0.55, (74, 40, 24), 0.5)                            # BODY: warm from the works, so bare: near black, pitted, rust runs
P = grade((92, 98, 108), 0.75, (104, 54, 28), 0.3, grain=0.8, run=0.9)      # ARMOUR: stands off the heat, so cold: paler steel under hard rime
M = grade((80, 54, 28), 0.25, (30, 22, 18), 0.7, pit=0.3, run=0.2)          # MODULES: oily bronze, sooted
ims = [save(frost(S, 0.30, 0.3, 0.25), 'T_Crane_Steel'), save(frost(P, 1.25, 1.0, 0.5), 'T_Crane_Plate'), save(frost(M, 0.15, 0.1, 0.2), 'T_Crane_Module'), save(frost(S * 0.5 + P * 0.5, 0.7), 'T_Crane_Frost')]
sheet = Image.new('RGB', (4 * 260, 260), (30, 30, 30))
for i, im in enumerate(ims): sheet.paste(im.resize((256, 256), Image.NEAREST), (i * 260 + 2, 2))
sheet.save(os.path.join(OUT, '_textures_preview.jpg'), quality=90); print('textures done')
