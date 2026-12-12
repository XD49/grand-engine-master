# ICE-1 screen frost generator v01 (Art and Layout, 2026-12-12).
# Grows fern frost from the screen edges and writes, per variant:
#   ice_overlay_color_<V>.png  RGBA 2048x1152, alpha 0 where there is no ice
#   ice_overlay_growth_<V>.png L 2048x1152, white = ice appears first, black = never (centre ~25% of the screen)
# Shader use: show ice where growth >= 1 - amount (amount 0 = clear, 1 = fully closed).
# Usage: python gen_frost_v01.py A   (or B)
import math, random, sys, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

W, H = 2048, 1152
SS = 2                                    # supersample
SW, SH = W * SS, H * SS
CX, CY = W / 2, H / 2
SAFE_A, SAFE_B = 0.282 * W, 0.282 * H    # ellipse = 25% of the screen area, never covered

VARIANTS = {
    # A: finer, feathery fern frost: long smooth fronds, dense short parallel barbs
    "A": dict(seed=11, spacing=95, stem_len=(380, 700), stem_w=1.8, barb_every=2, barb_ratio=0.16,
              barb_angle=48, depth=2, wiggle=0.012, curl=0.010, barb_noise=0.10, film=0.22,
              rime_band=(25, 70), rime_grain=3, rime_cover=0.50, second=260),
    # B: chunkier, hard rime: thick fronds, fewer longer barbs, wide granular rime band
    "B": dict(seed=23, spacing=110, stem_len=(300, 560), stem_w=6.5, barb_every=3, barb_ratio=0.20,
              barb_angle=55, depth=1, wiggle=0.016, curl=0.008, barb_noise=0.12, film=0.30,
              rime_band=(80, 200), rime_grain=7, rime_cover=0.72, second=150),
}

def in_safe(x, y, k=1.0):
    return ((x - CX) / (SAFE_A * k)) ** 2 + ((y - CY) / (SAFE_B * k)) ** 2 < 1.0

def edge_dist(x, y):
    return min(x, W - x, y, H - y)

OCC = {}
CELL = 12.0

def grow(segs, x, y, ang, length, width, t, depth, P, rnd, side_speed=1.0, fid=0, stop_k=1.1):
    step = 5.0
    n = max(2, int(length / step))
    curl = rnd.gauss(0, P["curl"]) if depth == 0 else rnd.gauss(0, P["curl"] * 0.5)
    for i in range(n):
        ang += curl + rnd.gauss(0, P["wiggle"])
        nx, ny = x + math.cos(ang) * step, y + math.sin(ang) * step
        if in_safe(nx, ny, stop_k) or not (-20 < nx < W + 20 and -20 < ny < H + 20):
            break
        if depth == 0:                                   # main stems do not cross another frond's stem
            cell = (int(nx // CELL), int(ny // CELL))
            owner = OCC.get(cell)
            if owner is not None and owner != fid and i > 3:
                break
            OCC[cell] = fid
        w = width * (1.0 - 0.65 * i / n)
        segs.append((x, y, nx, ny, max(w, 0.6), t, depth))
        t += step * side_speed
        x, y = nx, ny
        if depth < P["depth"] and i > 1 and i % P["barb_every"] == 0:
            rem = (n - i) * step
            blen = (rem * P["barb_ratio"] + 8) * rnd.uniform(1 - P["barb_noise"], 1 + P["barb_noise"])
            a = math.radians(P["barb_angle"] + rnd.gauss(0, 4))
            sides = (1, -1)
            for s in sides:
                grow(segs, x, y, ang + s * a, blen, width * (0.5 if depth == 0 else 0.6), t, depth + 1, P, rnd, side_speed * 1.35, fid, stop_k)

def value_noise(rng, cell, shape=(H, W)):
    gh, gw = shape[0] // cell + 2, shape[1] // cell + 2
    g = Image.fromarray((rng.random((gh, gw)) * 255).astype(np.uint8), "L")
    g = g.resize((gw * cell, gh * cell), Image.BICUBIC)
    return np.asarray(g, dtype=np.float32)[: shape[0], : shape[1]] / 255.0

def main(V):
    P = VARIANTS[V]
    rnd = random.Random(P["seed"])
    rng = np.random.default_rng(P["seed"])
    segs = []
    # seeds along the four edges, denser in the corners
    perim = []
    for x in np.arange(0, W, P["spacing"]):
        perim += [(x, 0.0), (x, float(H))]
    for y in np.arange(0, H, P["spacing"]):
        perim += [(0.0, y), (float(W), y)]
    for _ in range(int(len(perim) * 0.35)):
        cx, cy = rnd.choice([(0, 0), (W, 0), (0, H), (W, H)])
        perim.append((abs(cx - rnd.uniform(0, W * 0.18)), abs(cy - rnd.uniform(0, H * 0.25))))
    OCC.clear()
    rnd.shuffle(perim)
    for fid, (x, y) in enumerate(perim):
        x += rnd.uniform(-P["spacing"] / 2, P["spacing"] / 2)
        y += rnd.uniform(-P["spacing"] / 2, P["spacing"] / 2)
        x, y = min(max(x, 0), W), min(max(y, 0), H)
        ang = math.atan2(CY - y, CX - x) + math.radians(rnd.gauss(0, 30))
        L = rnd.uniform(*P["stem_len"]) * (1.25 if edge_dist(x, y) < 1 and (x < 1 or x > W - 1) else 1.0)
        t0 = rnd.uniform(0, 70)
        grow(segs, x, y, ang, L, P["stem_w"] * rnd.uniform(0.75, 1.25), t0, 0, P, rnd, 1.0, fid, rnd.uniform(1.06, 1.35))
    # second wave: fronds that nucleate in the gaps as the frost front passes (start time ~ distance from the edge)
    n2, fid = 0, len(perim)
    while n2 < P["second"]:
        x, y = rnd.uniform(0, W), rnd.uniform(0, H)
        e = math.sqrt(((x - CX) / SAFE_A) ** 2 + ((y - CY) / SAFE_B) ** 2)
        if e < 1.25:
            continue
        cell = (int(x // CELL), int(y // CELL))
        if cell in OCC:
            continue
        n2 += 1; fid += 1
        ang = math.atan2(CY - y, CX - x) + math.radians(rnd.gauss(0, 40))
        grow(segs, x, y, ang, rnd.uniform(*P["stem_len"]) * 0.6, P["stem_w"] * rnd.uniform(0.6, 1.0),
             edge_dist(x, y) * 1.1 + rnd.uniform(20, 90), 0, P, rnd, 1.0, fid, rnd.uniform(1.04, 1.2))
    print(V, "segments", len(segs))
    tmax = max(s[5] for s in segs) + 1

    bright = Image.new("L", (SW, SH), 0)
    shade = Image.new("L", (SW, SH), 0)
    core = Image.new("L", (SW, SH), 0)
    tim = Image.new("L", (SW, SH), 0)
    db, ds, dc, dt = (ImageDraw.Draw(i) for i in (bright, shade, core, tim))
    off = 1.6 * SS                                   # light from top-left: dark relief on the lower-right side
    for (x0, y0, x1, y1, w, t, d) in sorted(segs, key=lambda s: -s[5]):
        p = [x0 * SS, y0 * SS, x1 * SS, y1 * SS]
        wi = max(1, int(round(w * SS)))
        lv = 255 if d == 0 else (225 if d == 1 else 195)
        db.line(p, fill=lv, width=wi)
        ds.line([p[0] + off, p[1] + off, p[2] + off, p[3] + off], fill=255, width=wi)
        if w * SS >= 3.5:
            dc.line(p, fill=255, width=max(1, int(wi * 0.35)))
        dt.line(p, fill=int(1 + 254 * (1 - t / tmax)), width=wi + SS)

    def down(img):
        return np.asarray(img.resize((W, H), Image.LANCZOS), dtype=np.float32) / 255.0
    B, S, C, T = down(bright), down(shade), down(core), down(tim)

    # rime band at the edges: granular frost that appears first
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    ed = np.minimum(np.minimum(xx, W - xx), np.minimum(yy, H - yy))
    band = P["rime_band"][0] + (P["rime_band"][1] - P["rime_band"][0]) * value_noise(rng, 90)
    grain = value_noise(rng, P["rime_grain"]) * 0.6 + value_noise(rng, P["rime_grain"] * 4) * 0.4
    inband = np.clip(1 - ed / band, 0, 1)
    rime = np.clip((grain - (1 - inband * P["rime_cover"] * 1.4)) * 6, 0, 1) * (inband > 0)
    rime_t = np.clip(ed / band, 0, 1) * 0.22                       # 0..0.22 of the growth time
    rime_g = np.where(rime > 0.05, 1 - rime_t, 0)

    # safe centre: hard zero inside, soft ramp just outside
    e = np.sqrt(((xx - CX) / SAFE_A) ** 2 + ((yy - CY) / SAFE_B) ** 2)
    safe = np.clip((e - 1.0) / 0.04, 0, 1)

    growth = np.maximum(T * 0.78, rime_g) * safe     # rime = top 22% (thin rim first), ferns grow inward below it
    film = np.asarray(Image.fromarray((np.clip(B * 3, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(10)), np.float32) / 255.0
    film = np.clip(film * 1.6, 0, 1) * P["film"]
    dark = np.clip(np.clip(S - B, 0, 1) * 0.9 + C * 0.8, 0, 1)
    alpha = np.clip(np.maximum.reduce([B * 0.92, dark * 0.8, rime * 0.8, film]), 0, 1) * safe

    light = np.array([0.86, 0.90, 0.94], np.float32)                # slate-blue white, hue ~207
    deep = np.array([0.16, 0.21, 0.27], np.float32)
    k = np.clip(dark / np.maximum(B + dark, 1e-3), 0, 1)[..., None]
    rgb = light * (1 - k) + deep * k
    rgb = rgb * (0.92 + 0.08 * grain[..., None])
    out = Image.fromarray(np.dstack([np.clip(rgb, 0, 1) * 255, alpha[..., None] * 255]).astype(np.uint8), "RGBA")
    here = os.path.dirname(os.path.abspath(__file__))
    out.save(os.path.join(here, f"ice_overlay_color_{V}.png"))
    Image.fromarray((np.clip(growth, 0, 1) * 255).astype(np.uint8), "L").save(os.path.join(here, f"ice_overlay_growth_{V}.png"))
    print(V, "saved")

if __name__ == "__main__":
    for v in (sys.argv[1:] or ["A", "B"]):
        main(v)
