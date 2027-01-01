# BASE-BODY-1 texture prep (system Python + PIL): photo sources -> the tiles the Blender bake reads.
# python -I bb1_texprep.py <src_dir> <tex_dir>
#   src_dir = art-out/base-body-1/src (rocketbox/ = Microsoft Rocketbox MIT head photo texture; ph/, acg/ = CC0 fabric photos)
# Outputs: skin_tile.png (tileable skin from the photo neck), face.png (head photo, hair darkened, eyes filled,
#          empty background filled), hair_tile.png (dark hair photo tile).
import sys, os
import numpy as np
from PIL import Image, ImageFilter, ImageDraw

SRC, OUT = sys.argv[1], sys.argv[2]
os.makedirs(OUT, exist_ok=True)

def tileable(a):
    """make a patch tile without mirroring: cross-fade it with its half-offset copy through a soft cross mask."""
    h, w = a.shape[:2]
    b = np.roll(np.roll(a, h // 2, 0), w // 2, 1)
    y = np.abs(np.linspace(-1, 1, h))[:, None]; x = np.abs(np.linspace(-1, 1, w))[None, :]
    m = np.clip(np.maximum(x, y) * 1.6 - 0.6, 0, 1)[..., None]      # 1 near the patch edges -> use the offset copy there
    return a * (1 - m) + b * m

head = np.asarray(Image.open(os.path.join(SRC, "rocketbox", "m004_head_color.tga")).convert("RGB")).astype(np.float32) / 255.0
H = head.shape[0]; s = H / 1024.0

# --- skin tile: neck and jaw skin from the photo, evened out, made tileable
y0, y1, x0, x1 = [int(v * s) for v in (560, 690, 400, 620)]
patch = head[y0:y1, x0:x1]
blur = np.asarray(Image.fromarray((patch * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(18 * s))).astype(np.float32) / 255.0
patch = np.clip(patch / np.maximum(blur, 1e-3) * patch.reshape(-1, 3).mean(0), 0, 1)    # keep pores, drop the shading
tile = tileable(patch)
Image.fromarray((tile * 255).astype(np.uint8)).resize((256, 256), Image.LANCZOS).save(os.path.join(OUT, "skin_tile.png"))

# --- face: darken the grey hair, fill the empty eye sockets, fill the black background
f = head.copy()
mx = f.max(2); mn = f.min(2); sat = (mx - mn) / np.maximum(mx, 1e-3); lum = f.mean(2)
bg = mx < 0.06
yy = np.arange(H)[:, None] / H
Y, X = np.ogrid[:H, :H]
oval = ((X - 512 * s) / (178 * s)) ** 2 + ((Y - 372 * s) / (228 * s)) ** 2          # the face
ears = np.minimum(((X - 255 * s) / (52 * s)) ** 2 + ((Y - 380 * s) / (70 * s)) ** 2,
                  ((X - 770 * s) / (52 * s)) ** 2 + ((Y - 380 * s) / (70 * s)) ** 2)
hairw = np.clip((oval - 1.0) / 0.25, 0, 1) * np.clip((ears - 1.0) / 0.4, 0, 1) * np.clip((0.50 - yy) / 0.08, 0, 1)
hairw = np.maximum(hairw, np.clip((0.30 - sat) / 0.14, 0, 1) * np.clip((lum - 0.12) / 0.1, 0, 1) * (yy < 0.22))
hairw = np.asarray(Image.fromarray((hairw * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(3 * s))).astype(np.float32) / 255.0
dark = np.array([0.045, 0.034, 0.026])
hair = dark * (0.55 + 0.9 * (lum / max(lum[hairw > 0.5].mean(), 1e-3)))[..., None]
hair = hair * 0.7 + f * np.array([0.34, 0.27, 0.24]) * 0.3 + 0.012      # buzz cut: scalp shows through
f = f * (1 - hairw[..., None]) + hair * hairw[..., None]
# eyes: the photo has empty sockets; paste the photo eyeball from the same sheet into them
eye = head[int(905 * s):int(965 * s), int(232 * s):int(328 * s)]
ew, eh = int(62 * s), int(30 * s)
eyeim = Image.fromarray((eye * 255).astype(np.uint8)).resize((ew, eh), Image.LANCZOS)
fim = Image.fromarray((np.clip(f, 0, 1) * 255).astype(np.uint8))
mask = Image.new("L", (ew, eh), 0); ImageDraw.Draw(mask).ellipse((0, 0, ew - 1, eh - 1), fill=255)
mask = mask.filter(ImageFilter.GaussianBlur(2 * s))
for cx in (437, 587):
    fim.paste(eyeim, (int(cx * s) - ew // 2, int(292 * s) - eh // 2), mask)
f = np.asarray(fim).astype(np.float32) / 255.0
# upper lid shadow
lid = np.zeros((H, H), np.float32)
for cx in (437, 587):
    yy2, xx2 = np.ogrid[:H, :H]
    d = ((xx2 - cx * s) / (36 * s)) ** 2 + ((yy2 - 281 * s) / (9 * s)) ** 2
    lid = np.maximum(lid, np.clip(1.2 - d, 0, 1))
f *= (1 - 0.45 * lid[..., None])
# background: scalp colour above the face band, skin below
skin_mean = tile.reshape(-1, 3).mean(0)
fill = np.where(yy[..., None] < 0.55, dark * 1.1, skin_mean * 0.9)
f = np.where(bg[..., None], fill, f)
f = np.asarray(Image.fromarray((np.clip(f, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.MedianFilter(3))).astype(np.float32) / 255.0
Image.fromarray((f * 255).astype(np.uint8)).resize((1024, 1024), Image.LANCZOS).save(os.path.join(OUT, "face.png"))

# --- hair tile: a dark scalp patch from the converted face
hp = f[int(60 * s):int(230 * s), int(80 * s):int(300 * s)]
Image.fromarray((tileable(hp) * 255).astype(np.uint8)).resize((256, 256), Image.LANCZOS).save(os.path.join(OUT, "hair_tile.png"))
print("skin mean", skin_mean.round(3))
