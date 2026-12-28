# LIFE-BAR HUD mock v02: approved life bar v05 (textures) composited into the STAM-1 game stills, bottom-left.
# Paints out the old red bar, the old stamina box, the key-hint line (and the warmth figure in s4),
# redraws stamina as a thin plain line above the life bar and the key hints to the right of the bar.
import os, numpy as np
from PIL import Image, ImageDraw, ImageFont
R = "D:/Game Dev/Dopamine Factory"
SRC = "D:/Game Dev/GE-merge-12-13/reports/playtest/2026-12-14_stam1"
TX = R + "/ArtSource/Board/Cold/life_bar_v05/textures"
OUT = R + "/ArtSource/Board/Cold/life_bar_hud_v02"
os.makedirs(OUT, exist_ok=True)
ICE = (222, 232, 242)

def tex(n): return Image.open(f"{TX}/{n}@2x.png").convert("RGBA")

def bar(life, cold, S=2):
    """Bar at 2x of the 1080p size; returns RGBA and the housing origin inside it (in 2x px)."""
    P = 12 * S; W = (358 + 24) * S; H = (24 + 24) * S
    im = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    ox, oy = P, P
    def put(t, x, y): im.alpha_composite(t, (int(round(ox + x * S)), int(round(oy + y * S))))
    put(tex("lb_housing"), 0, 0)
    put(tex("lb_backwall"), 9, 6)
    sw = 340 * S; sh = 12 * S; sx, sy = ox + 9 * S, oy + 6 * S
    lay = Image.new("RGBA", (sw, sh), (0, 0, 0, 0)); d = ImageDraw.Draw(lay)
    lx = int(round(sw * life)); cx = int(round(sw * cold))
    if lx > 0: d.rectangle([0, 0, lx - 1, sh - 1], fill=(138, 40, 34, 255))
    im.alpha_composite(lay, (sx, sy))
    im.alpha_composite(tex("lb_inner_shadow"), (sx, sy))
    tile = tex("lb_frost_tile"); tw = tile.width
    full = Image.new("RGBA", (sw, sh))
    for k in range(0, sw, tw): full.paste(tile, (k, 0))
    fa = np.asarray(full).astype(np.float32)
    def region(x0, x1, mul, flat=0):
        if x1 <= x0: return
        a = np.zeros((sh, sw, 4), np.float32)
        if flat:
            f = np.zeros_like(a); f[:, x0:x1, :3] = ICE; f[:, x0:x1, 3] = flat
            im.alpha_composite(Image.fromarray(f.astype(np.uint8)), (sx, sy))
        a[:, x0:x1] = fa[:, x0:x1]; a[..., 3] *= mul
        im.alpha_composite(Image.fromarray(a.clip(0, 255).astype(np.uint8)), (sx, sy))
    region(0, min(lx, cx), 122 / 255)                  # frost on the red
    region(lx, cx, 163 / 255, flat=102)                # back frost between life and the cold front
    if lx < cx < sw: put(tex("lb_slot_front"), 9 + 340 * cold, 6)
    hx = int(round(358 * S * cold))
    for n, y in (("lb_rim_top", -8), ("lb_rim_bottom", 16)):
        t = tex(n)
        if hx > 0: put(t.crop((0, 0, hx, t.height)), 0, y)
    if 0 < cold < 1:
        nd = tex("lb_front_needles"); put(nd, 358 * cold - 1, -5); put(nd.transpose(Image.FLIP_TOP_BOTTOM), 358 * cold - 1, 23)
    if cold >= 1: put(tex("lb_ice_cap"), 349, -3)
    return im, (ox, oy)

def scaled_bar(life, cold, width):
    """Bar scaled so the housing is `width` px wide; premultiplied downscale, no fringe."""
    im, (ox, oy) = bar(life, cold); S = 2
    k = width / (358 * S)
    a = np.asarray(im).astype(np.float32); a[..., :3] *= a[..., 3:4] / 255
    nw, nh = int(round(im.width * k)), int(round(im.height * k))
    ch = [np.asarray(Image.fromarray(a[..., c]).resize((nw, nh), Image.LANCZOS)) for c in range(4)]
    b = np.stack(ch, -1); al = np.clip(b[..., 3:4], 0, 255)
    rgb = np.where(al > 0.5, b[..., :3] * 255 / np.maximum(al, 1e-3), 0)
    out = Image.fromarray(np.concatenate([rgb, al], -1).clip(0, 255).astype(np.uint8))
    return out, (ox * k, oy * k), k * S          # k*S = px per 1080p unit

def clone_fill(img, box, src_dy):
    """Seamless clone: fill box with pixels from src_dy rows above, matched to the box border (Laplace on the offset)."""
    x0, y0, x1, y1 = box
    a = img.astype(np.float32)
    src = a[y0 - src_dy:y1 - src_dy + 2, x0 - 1:x1 + 1].copy()
    tgt = a[y0 - 1:y1 + 1, x0 - 1:x1 + 1]
    if src.shape != tgt.shape: src = a[y0 - src_dy - 1:y1 - src_dy + 1, x0 - 1:x1 + 1].copy()
    d = tgt - src
    inner = np.zeros(d.shape[:2], bool); inner[1:-1, 1:-1] = True
    # init: vertical linear blend of the border offsets
    h = d.shape[0]
    for y in range(1, h - 1):
        t = y / (h - 1); d[y, 1:-1] = d[0, 1:-1] * (1 - t) + d[-1, 1:-1] * t
    for _ in range(4000):
        n = (d[:-2, 1:-1] + d[2:, 1:-1] + d[1:-1, :-2] + d[1:-1, 2:]) / 4
        d[1:-1, 1:-1] = n
    a[y0:y1, x0:x1] = (src + d)[1:-1, 1:-1]
    return a.clip(0, 255).astype(np.uint8)

HINT = "F take     Q down     hold Q all     C match     H help"
FONT = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 14)

from PIL import ImageFilter
def mask_fill(a, mask, iters=1500):
    """Harmonic (Laplace) fill of the masked pixels from their surroundings; small masks keep the frost around them."""
    ys, xs = np.where(mask); y0, y1, x0, x1 = ys.min() - 2, ys.max() + 3, xs.min() - 2, xs.max() + 3
    b = a[y0:y1, x0:x1].astype(np.float32); m = mask[y0:y1, x0:x1]
    blur = np.asarray(Image.fromarray(a[y0:y1, x0:x1]).filter(ImageFilter.GaussianBlur(6))).astype(np.float32)
    b[m] = blur[m]
    for _ in range(iters):
        n = (np.roll(b, 1, 0) + np.roll(b, -1, 0) + np.roll(b, 1, 1) + np.roll(b, -1, 1)) / 4
        b[m] = n[m]
    out = a.copy(); out[y0:y1, x0:x1] = b.clip(0, 255).astype(np.uint8); return out

def old_hud_mask(a):
    """Old stamina box + red bar (rects) + the key-hint glyphs and shadows (per pixel)."""
    m = np.zeros(a.shape[:2], bool)
    m[646:667, 17:187] = True; m[680:701, 17:187] = True
    Y0, Y1, X0, X1 = 688, 708, 8, 350
    band = a[Y0:Y1, X0:X1].astype(np.float32).mean(2)
    med = np.asarray(Image.fromarray(band.astype(np.uint8)).filter(ImageFilter.MedianFilter(9))).astype(np.float32)
    t = np.abs(band - med) > 14
    t = np.asarray(Image.fromarray((t * 255).astype(np.uint8)).filter(ImageFilter.MaxFilter(3))) > 0
    m[Y0:Y1, X0:X1] |= t
    return m

def figure_mask(a):
    """s4 warmth figure: brighter than its blurred surroundings inside its box."""
    Y0, Y1, X0, X1 = 552, 652, 28, 72
    L = a[Y0:Y1, X0:X1].astype(np.float32).mean(2)
    blur = np.asarray(Image.fromarray(a).filter(ImageFilter.GaussianBlur(14))).astype(np.float32)[Y0:Y1, X0:X1].mean(2)
    m = (L - blur) > 8
    m = np.asarray(Image.fromarray((m * 255).astype(np.uint8)).filter(ImageFilter.MinFilter(3)).filter(ImageFilter.MaxFilter(7))) > 0
    full = np.zeros(a.shape[:2], bool); full[Y0:Y1, X0:X1] = m; return full

def frame(name, life, cold, stam, cap=None, height=28, exhausted=False, figure=False):
    im = Image.open(f"{SRC}/{name}.png").convert("RGB")
    a = np.asarray(im)
    if figure: a = mask_fill(a, figure_mask(a))                    # warmth figure (s4)
    a = mask_fill(a, old_hud_mask(a))
    im = Image.fromarray(a).convert("RGBA")
    u = height / 24; width = 358 * u                                 # v05 proportions: housing 358 x 24
    b, (ox, oy), u = scaled_bar(life, cold, width)
    hx0 = 20
    hbot = 708 - 8 * u                                               # bottom spikes end 12 px above the screen edge
    htop = hbot - 24 * u
    im.alpha_composite(b, (int(round(hx0 - ox)), int(round(htop - oy))))
    lx0 = hx0 + 9 * u; lw = 340 * u; ly = int(round(htop - 8 * u - 7))   # stamina: 3 px line above the top spikes
    d = ImageDraw.Draw(im, "RGBA")
    d.rectangle([round(lx0), ly, round(lx0 + lw) - 1, ly + 2], fill=(48, 50, 54, 150))
    fill = (163, 86, 80, 255) if exhausted else (186, 198, 212, 255)
    if stam > 0: d.rectangle([round(lx0), ly, round(lx0 + lw * stam) - 1, ly + 2], fill=fill)
    if cap is not None: d.rectangle([round(lx0 + lw * cap), ly, round(lx0 + lw) - 1, ly + 2], fill=(74, 96, 124, 220))
    tx = hx0 + 358 * u + 28; cy = htop + 12 * u
    bb = d.textbbox((0, 0), HINT, font=FONT); ty = cy - (bb[1] + bb[3]) / 2
    d.text((tx + 1, ty + 1), HINT, font=FONT, fill=(50, 51, 53, 200))
    d.text((tx, ty), HINT, font=FONT, fill=(196, 197, 199, 255))
    return im.convert("RGB"), (round(358 * u), height)

import sys
PICK = int(sys.argv[1]) if len(sys.argv) > 1 else 28
S2 = "s2_bar_half_after_a_run"
F, names = {}, {}
for h in (22, 28, 32):
    F[f"z{h}"], wh = frame(S2, 1.0, 0.4, 0.5, height=h); names[f"z{h}"] = f"size_{wh[0]}x{wh[1]}_s2_ice40"
for k, (n, lf, cd, st, kw) in {"s1": ("s1_bar_full", 1.0, 0.0, 1.0, {}),
        "s2": (S2, 1.0, 0.4, 0.5, {}),
        "s3": ("s3_bar_exhausted", 1.0, 1.0, 0.04, {"exhausted": True}),
        "s4": ("s4_bar_capped_by_cold", 0.4, 1.0, 0.65, {"cap": 0.65, "figure": True})}.items():
    F[k], wh = frame(n, lf, cd, st, height=PICK, **kw)
names.update({"s1": "s1_life_full_no_ice", "s2": "s2_ice40", "s3": "s3_iced_cap_life_full", "s4": "s4_iced_cap_life40"})
for k, im in F.items(): im.save(f"{OUT}/{names[k]}.png")

lab = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 22)
CW, CH = 640, 120; CX, CY = 0, 600
rows = [["z22", "z28"], ["z32", "s1"], ["s2", "s3"], ["s4", None]]
Wd = 2560; Hd = 40 + 4 * (720 + 34) + 2 * (CH * 2 + 34)
sh = Image.new("RGB", (Wd, Hd), (18, 18, 20)); d = ImageDraw.Draw(sh)
d.text((10, 8), f"LIFE-BAR HUD mock v02: sizes on s2 (row 1 + row 2 left), the four states at {round(358*PICK/24)}x{PICK}; 1:1, then bottom-left crops x2 nearest", font=lab, fill=(230, 230, 230))
y = 40
for r in rows:
    for i, k in enumerate(r):
        if k is None: continue
        sh.paste(F[k], (i * 1280, y)); d.text((i * 1280 + 8, y + 722), names[k], font=lab, fill=(230, 230, 230))
    y += 720 + 34
for r in (["z22", "z28"], ["z32", "s4"]):
    for i, k in enumerate(r):
        c = F[k].crop((CX, CY, CX + CW, CY + CH)).resize((2 * CW, 2 * CH), Image.NEAREST)
        sh.paste(c, (i * 1280, y)); d.text((i * 1280 + 8, y + 2 * CH + 4), names[k] + "  (x2 nearest)", font=lab, fill=(230, 230, 230))
    y += 2 * CH + 34
sh.save(f"{OUT}/life_bar_hud_v02_sheet.png")
print("done", names)
