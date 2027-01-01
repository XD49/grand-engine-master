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
def grade(base_rgb, rust_amt, rust_rgb, dark_blot, grain=1.0):
    a = np.array(base_rgb, np.float32)[None, None, :] / 255 * (1 + detail * grain) * (1 - dark_blot * (blot > 0.55) * (blot - 0.55) * 2.2)
    a = a * (1 - rmask * rust_amt) + np.array(rust_rgb, np.float32)[None, None, :] / 255 * (0.6 + 0.8 * lum(rustp)) * rmask * rust_amt
    return np.clip(a + (fine - 0.5) * 0.035, 0, 1)
def frost(a, amt, patch=1.0):
    smask = np.clip((lum(snow) - 0.55) * 3.0, 0, 1) * (0.55 + 0.45 * noise(24, 3)[..., None]); smask = np.clip(smask * amt * patch + (fine > 0.78) * 0.45 * amt, 0, 1)
    return a * (1 - smask) + np.array((205, 214, 226), np.float32)[None, None, :] / 255 * (0.82 + 0.18 * lum(snow)) * smask
def save(a, name):
    im = Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).resize((128, 128), Image.LANCZOS); im.save(os.path.join(OUT, name + '.png')); return im
S = grade((46, 47, 52), 0.45, (70, 40, 26), 0.5)                 # forged frame steel: near black, brown rust in the stains
P = grade((78, 84, 96), 0.70, (92, 50, 30), 0.35, grain=0.8)     # armour plate: colder and lighter, more rust
M = grade((74, 52, 30), 0.25, (36, 26, 20), 0.6)                # the machines: oily bronze
ims = [save(frost(S, 0.5, 0.15), 'T_Crane_Steel'), save(frost(P, 0.6, 0.2), 'T_Crane_Plate'), save(frost(M, 0.35, 0.1), 'T_Crane_Module'), save(frost(S * 0.5 + P * 0.5, 0.62), 'T_Crane_Frost')]
sheet = Image.new('RGB', (4 * 260, 260), (30, 30, 30))
for i, im in enumerate(ims): sheet.paste(im.resize((256, 256), Image.NEAREST), (i * 260 + 2, 2))
sheet.save(os.path.join(OUT, '_textures_preview.jpg'), quality=90); print('textures done')
