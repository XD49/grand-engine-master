# Watcher v02 post pass on the SDXL pictures: ground fog bank (day), one eye glow, optional beam (night), flakes, grain.
# python post_v02.py in.png out.png day|night --eye x y [--fog y_top y_full] [--beam x1 y1 x2 y2] [--fire x y] [--seed N]
import argparse, os
import numpy as np
from PIL import Image, ImageFilter

ap = argparse.ArgumentParser()
ap.add_argument("inp"); ap.add_argument("out"); ap.add_argument("mode", choices=["day", "night"])
ap.add_argument("--eye", type=float, nargs=2); ap.add_argument("--eye-r", type=float, default=3.0)
ap.add_argument("--fog", type=float, nargs=2, help="fog starts at y_top and is full at y_full")
ap.add_argument("--fog-max", type=float, default=0.8)
ap.add_argument("--beam", type=float, nargs=4, help="beam ground end, left and right x,y pairs")
ap.add_argument("--fire", type=float, nargs=2); ap.add_argument("--seed", type=int, default=3)
a = ap.parse_args()
if os.path.exists(a.out): print("EXISTS, not overwriting:", a.out); raise SystemExit
rng = np.random.default_rng(a.seed)
im = np.asarray(Image.open(a.inp).convert("RGB")).astype(np.float32) / 255.0
H, W, _ = im.shape
yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)

def smooth_noise(scale, sx=1.0):
    n = rng.random((max(2, int(H / scale)), max(2, int(W / scale / sx)))).astype(np.float32)
    return np.asarray(Image.fromarray((n * 255).astype(np.uint8)).resize((W, H), Image.BICUBIC)).astype(np.float32) / 255.0

if a.fog:                                            # a drifting ground fog bank, streaky sideways
    y0, y1 = a.fog
    t = np.clip((yy - y0) / max(1.0, y1 - y0), 0, 1); t = t * t * (3 - 2 * t)
    n = 0.55 * smooth_noise(60, 4) + 0.3 * smooth_noise(22, 3) + 0.15 * smooth_noise(8, 2)
    f = np.clip(t * (0.55 + 0.75 * n) * a.fog_max, 0, 0.95)[..., None]
    band = (im[int(y0) - 40:int(y0), :, :].mean(axis=(0, 1)) * 0.5 + np.array([0.83, 0.84, 0.86]) * 0.5)
    im = im * (1 - f) + band * f

if a.beam and a.eye:                                 # night beam wedge from the eye to the ground
    ex, ey = a.eye; lx, ly, rx, ry = a.beam
    def side(px, py, qx, qy): return (qx - px) * (yy - py) - (qy - py) * (xx - px)
    inside = (side(ex, ey, lx, ly) <= 0) == (side(ex, ey, rx, ry) >= 0)
    mx, my = (lx + rx) / 2, (ly + ry) / 2
    traw = ((xx - ex) * (mx - ex) + (yy - ey) * (my - ey)) / ((mx - ex) ** 2 + (my - ey) ** 2)
    t = np.clip(traw, 0, 1.05)
    halfw = np.hypot(rx - lx, ry - ly) / 2 * t + 1.5
    d = np.abs((xx - ex) * (my - ey) - (yy - ey) * (mx - ex)) / np.hypot(mx - ex, my - ey)
    edge = np.clip(1 - d / halfw, 0, 1) ** 0.8 * (traw > 0)
    fade = 1 - np.clip((t - 0.7) / 0.32, 0, 1) ** 2
    b = (edge * fade * (0.55 - 0.3 * t) * (0.7 + 0.5 * smooth_noise(30, 0.5)))[..., None]
    im = im + b * np.array([0.85, 0.92, 1.0])

if a.eye:                                            # the one eye: tiny hot core + soft halo
    ex, ey = a.eye; r2 = (xx - ex) ** 2 + (yy - ey) ** 2
    g = (np.exp(-r2 / (2 * a.eye_r ** 2)) * 1.2 + np.exp(-r2 / (2 * (a.eye_r * 6) ** 2)) * (0.25 if a.mode == "day" else 0.6))[..., None]
    im = im + g * np.array([0.92, 0.97, 1.0])

if a.fire:                                           # warm light pool on the snow around the fire (night)
    fx, fy = a.fire; r2 = ((xx - fx) / 1.0) ** 2 + ((yy - fy) / 0.45) ** 2
    im = im + (np.exp(-r2 / (2 * 70 ** 2)) * 0.35)[..., None] * np.array([1.0, 0.55, 0.22])

im = np.clip(im, 0, None)                            # bloom
bright = np.clip(im - (0.9 if a.mode == "day" else 0.5), 0, None)
bl = np.asarray(Image.fromarray(np.clip(bright * 255, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(14))).astype(np.float32) / 255.0
im = im + bl * 0.8

flakes = np.zeros((H, W), np.float32)                # falling snow, two sizes
for count, rad, val in ((650, 1, 0.35), (70, 2, 0.25)):
    px = rng.integers(0, W, count); py = rng.integers(0, H, count)
    flakes[py, px] = val
    if rad > 1: flakes = np.maximum(flakes, np.asarray(Image.fromarray((flakes * 255).astype(np.uint8)).filter(ImageFilter.MaxFilter(3))).astype(np.float32) / 255.0 * 0.7)
flakes = np.asarray(Image.fromarray((flakes * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.8))).astype(np.float32) / 255.0
fc = np.array([0.92, 0.93, 0.95]) if a.mode == "day" else np.array([0.5, 0.52, 0.58])
if a.mode == "night" and a.fire:
    fx, fy = a.fire; near = np.exp(-((xx - fx) ** 2 + (yy - fy) ** 2) / (2 * 160 ** 2))[..., None]
    fc = fc * (1 - near) + np.array([1.0, 0.7, 0.4]) * near
im = im * (1 - flakes[..., None]) + fc * flakes[..., None]

v = np.clip(1 - 0.35 * (((xx / W - 0.5) * 1.3) ** 2 + ((yy / H - 0.5) * 1.6) ** 2), 0, 1)[..., None]
im = im * (0.75 + 0.25 * v)
im = im + rng.normal(0, 0.018, im.shape).astype(np.float32)
Image.fromarray(np.clip(im * 255, 0, 255).astype(np.uint8)).save(a.out); print("WROTE", a.out)
