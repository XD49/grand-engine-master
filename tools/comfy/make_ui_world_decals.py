# World decals asked for by the UI Designer (HUD v1): the FULL stamp on a full bar tray (amber) and the frost ring on a
# starving fuel tray (frost-blue). Art, 2026-12-02. PS2 rules: 128 px = 1 m, 16 colours, Closest filter, no colour below #404040.
# FULL stamp: 2 x 1 m sprayed stencil, the four-dot row under it all lit (four strokes = full; firing-order script).
# Frost ring: 2.5 m ring around a 2 x 2 m tray, frost ferns growing inward, four tick notches like a dial face.
# Run: python tools/comfy/make_ui_world_decals.py
import os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "ArtSource", "UI", "Decals"); os.makedirs(OUT, exist_ok=True)
IMG = os.path.join(ROOT, "reports", "board", "img")
VER = "v01"
hexc = lambda h: tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))
AMBER, AMBER_HI, AMBER_LO = hexc("#D8A24A"), hexc("#F0C46A"), hexc("#9C7232")
ICE, ICE_HI, ICE_LO, TOPB = hexc("#9CC6E4"), hexc("#E6F2FA"), hexc("#5E86A8"), hexc("#73B3FF")

def save16(rgba, name):
    """16 colours on RGB, alpha in 4 steps (0, 1/3, 2/3, 1), never below #404040 where visible"""
    a = np.asarray(rgba).astype(np.float32)
    rgb = np.maximum(a[..., :3], 64)
    al = np.round(a[..., 3] / 255 * 3) / 3 * 255
    q = Image.fromarray(rgb.astype(np.uint8)).quantize(16, method=Image.MEDIANCUT, dither=Image.NONE).convert("RGB")
    out = np.dstack([np.asarray(q), al.astype(np.uint8)])
    p = os.path.join(OUT, "%s_%s.png" % (name, VER))
    if os.path.exists(p): raise SystemExit("exists, bump VER: " + p)
    Image.fromarray(out, "RGBA").save(p); print("WROTE", p); return Image.fromarray(out, "RGBA")

def noise(w, h, s, seed):
    r = np.random.default_rng(seed)
    n = Image.fromarray((r.random((h // s + 2, w // s + 2)) * 255).astype(np.uint8)).resize((w, h), Image.BILINEAR)
    return np.asarray(n).astype(np.float32) / 255

def full_stamp():
    W, H = 256, 128
    m = Image.new("L", (W, H), 0); d = ImageDraw.Draw(m)
    f = ImageFont.truetype("C:/Windows/Fonts/STENCIL.TTF", 64)
    tw = d.textlength("FULL", font=f); d.text(((W - tw) / 2, 8), "FULL", font=f, fill=255)
    for i in range(4):                                                   # four strokes, all lit
        cx = W / 2 + (i - 1.5) * 30; d.ellipse([cx - 9, 92, cx + 9, 110], fill=255)
    d.rectangle([6, 4, W - 7, H - 5], outline=255, width=4)              # bolted-plate frame = the player's build
    for x, y in ((14, 12), (W - 15, 12), (14, H - 13), (W - 15, H - 13)): d.ellipse([x - 4, y - 4, x + 4, y + 4], fill=0)
    soft = np.asarray(m.filter(ImageFilter.GaussianBlur(1.2))).astype(np.float32) / 255   # overspray
    wear = noise(W, H, 6, 3) * 0.6 + noise(W, H, 2, 4) * 0.4
    alpha = np.clip(soft * 1.3 - (wear > 0.74) * 0.9, 0, 1)                 # worn-off chips
    plate = np.zeros((H, W), np.float32); plate[2:H - 2, 2:W - 2] = 1      # dark painted patch so amber reads on amber bars
    plate = np.clip(plate - (noise(W, H, 3, 6) > 0.8) * 0.6, 0, 1)
    sh = noise(W, H, 16, 5)[..., None]
    col = np.array(AMBER_LO) * (1 - sh) + np.array(AMBER_HI) * sh
    col = col * 0.55 + np.array(AMBER) * 0.45
    base = np.array(hexc("#4C4F57")) * (0.9 + 0.2 * noise(W, H, 8, 8))[..., None]
    col = base * (1 - alpha[..., None]) + col * alpha[..., None]; alpha = np.maximum(alpha, plate * 0.95)
    return save16(np.dstack([col, alpha * 255]).astype(np.uint8), "DECAL_full_stamp")

def frost_ring():
    S = 384; c = S / 2; rng = random.Random(11)
    yy, xx = np.mgrid[0:S, 0:S].astype(np.float32); r = np.hypot(xx - c, yy - c); ang = np.arctan2(yy - c, xx - c)
    R0 = 150 + 8 * noise(S, S, 40, 1) - 4                               # ragged ring radius (~1 m out from the centre)
    band = np.clip(1 - np.abs(r - R0) / 9, 0, 1)
    m = Image.new("L", (S, S), 0); d = ImageDraw.Draw(m)
    for _ in range(110):                                                  # ferns growing inward from the ring
        a = rng.uniform(0, 2 * math.pi); r1 = 152 + rng.uniform(-4, 4); L = rng.uniform(14, 30)
        x0, y0 = c + r1 * math.cos(a), c + r1 * math.sin(a); x1, y1 = c + (r1 - L) * math.cos(a), c + (r1 - L) * math.sin(a)
        d.line([x0, y0, x1, y1], fill=255, width=2)
        for t in np.linspace(0.15, 0.85, 5):
            px, py = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t; bl = L * 0.35 * (1 - t)
            for s in (-1, 1):
                b = a + math.pi + s * 0.7
                d.line([px, py, px + bl * math.cos(b), py + bl * math.sin(b)], fill=200, width=1)
    for k in range(4):                                                   # four notches, dial-like (circle = old / holy)
        a = k * math.pi / 2 + math.pi / 4
        d.line([c + 158 * math.cos(a), c + 158 * math.sin(a), c + 176 * math.cos(a), c + 176 * math.sin(a)], fill=255, width=5)
    fern = np.asarray(m).astype(np.float32) / 255
    alpha = np.clip(np.maximum(band * 0.95, fern) * (0.75 + 0.25 * noise(S, S, 4, 2)), 0, 1)
    alpha[r > 182] = 0
    t = np.clip((r - 125) / 30, 0, 1)[..., None]                         # whiter at the rim, bluer inward
    col = np.array(ICE) * (1 - t) + np.array(ICE_HI) * t
    col = col * (0.85 + 0.15 * noise(S, S, 3, 7)[..., None])
    col = np.where((band > 0.85)[..., None], np.array(TOPB) * 0.5 + col * 0.5, col)
    col = np.where((fern > 0.5)[..., None] & (r < 140)[..., None], np.array(ICE_LO) * 0.4 + col * 0.6, col)
    return save16(np.dstack([col, alpha * 255]).astype(np.uint8), "DECAL_frost_ring")

def ground(w, h):
    g = Image.open(os.path.join(ROOT, "ArtSource", "Concept", "T19_Calib", "tex", "v17", "P_rock_step4.png")).convert("RGB")
    out = Image.new("RGB", (w, h))
    for x in range(0, w, g.width):
        for y in range(0, h, g.height): out.paste(g, (x, y))
    return out

def tray(img, box, fill, edge):
    d = ImageDraw.Draw(img); d.rectangle(box, fill=fill, outline=edge, width=6)
    x0, y0, x1, y1 = box
    for i in range(1, 4): d.line([x0 + (x1 - x0) * i / 4, y0 + 8, x0 + (x1 - x0) * i / 4, y1 - 8], fill=edge, width=3)

def card(stamp, ring):
    F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
    ORANGE, TXT, BG, GREY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150)
    img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
    d.text((16, 10), "World decals for the HUD v1: the FULL stamp and the frost ring (PS2: 128 px per metre, 16 colours)", font=F(26), fill=ORANGE)
    # left: the FULL stamp on a full bar tray (top view, 1 m = 128 px)
    sc = ground(704, 640); tray(sc, (96, 64, 608, 576), (128, 116, 100), (98, 92, 84))
    for i in range(6):
        for j in range(4): ImageDraw.Draw(sc).rectangle([130 + j * 116, 110 + i * 70, 220 + j * 116, 160 + i * 70], fill=(200, 148, 66), outline=(150, 104, 46))
    sc.paste(stamp, (224, 256), stamp)
    img.paste(sc, (16, 56)); d.text((26, 62), "Bar tray, full (4 x 4 m, top view)", font=F(15), fill=TXT)
    # right: the frost ring on a starving fuel tray
    sc = ground(704, 640); tray(sc, (128, 96, 576, 544), (112, 104, 96), (90, 86, 80))      # 2 m at 1.75x
    big = ring.resize((672, 672), Image.NEAREST); sc.paste(big, (352 - big.width // 2, 320 - big.height // 2), big)
    img.paste(sc, (736, 56)); d.text((746, 62), "Fuel tray, starving (2 x 2 m, ring 2.35 m on a 3 m decal, shown 1.75x)", font=F(15), fill=TXT)
    # swatches at true size on grey and on dark
    x = 1456
    for k, im in enumerate((stamp.resize((128, 64), Image.NEAREST), ring.resize((128, 128), Image.NEAREST))):
        y = 60 + k * 170; d.rectangle([x - 4, y - 4, x + 136, y + 136], fill=(96, 96, 96)); img.paste(im, (x, y + (32 if k == 0 else 0)), im)
    d.text((x, 200), "stamp, 2 x 1 m", font=F(13, False), fill=GREY); d.text((x, 366), "ring (half size)", font=F(13, False), fill=GREY)
    lines = ("FULL stamp: sprayed stencil, amber #D8A24A, on a dark painted patch in a bolted frame (boxes and bolts = the player's builds). The four dots under it are",
             "the stroke row, all four lit: full. Chipped, so it reads as paint on the tray, not a HUD label. Fades in over 0.3 s when the tray fills.",
             "Frost ring: frost-blue ferns grow inward from a ragged ring; four notches like a dial face. It creeps in as the fuel runs low and",
             "melts back when fuel arrives. Same ice colours as the frost crust (#9CC6E4, rim #E6F2FA), so 'cold = starving' reads the same everywhere.",
             "Both are flat decals (alpha), Closest filter; the tray mesh needs nothing new. Files: ArtSource/UI/Decals/, tools/comfy/make_ui_world_decals.py.")
    for j, s in enumerate(lines): d.text((16, 716 + j * 24), s, font=F(15, False), fill=TXT if j < 4 else GREY)
    p = os.path.join(IMG, "Art - World decals FULL stamp and frost ring.png"); img.save(p); print("WROTE", p)

if __name__ == "__main__":
    card(full_stamp(), frost_ring())
