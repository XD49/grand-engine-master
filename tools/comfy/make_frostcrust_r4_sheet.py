# Board card: frost crust round 4 = B1 Crystal crust + a bit of frost crown, on three natural ore outlines (no more squares).
# Art, 2026-12-02. Run after tools/blender/make_frostcrust_r4.py (v04).
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FCD = os.path.join(ROOT, "ArtSource", "Environment", "FrostCrust")
RD = os.path.join(FCD, "renders"); IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY, CY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150), (120, 210, 255)
DW, DH, PXM = 10.0, 6.0, 128
def ld(n, w, h, box=None):
    im = Image.open(os.path.join(RD, "crust_r4_%s_v04.png" % n)).convert("RGB")
    if box: im = im.crop(box)
    return im.resize((w, h), Image.NEAREST)
def cap(d, xy, t, s=13, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)
TILES = {}
for line in open(os.path.join(RD, "crust_r4_tiles_v04.txt")):
    k, pad, *t = line.split(); TILES[k] = (float(pad), [tuple(map(float, p.split(","))) for p in t])
def plan(opt, w, h):
    dec = Image.open(os.path.join(FCD, "tex", "oredecal_%s_frozen_v04.png" % opt)).convert("RGBA")
    im = Image.new("RGBA", dec.size, (122, 117, 108, 255)); im.alpha_composite(dec); d = ImageDraw.Draw(im)
    for x0, y0, x1, y1 in TILES[opt][1]:                                   # the vein squares = where the drills go (unchanged)
        X0, Y0, X1, Y1 = (x0 + DW / 2) * PXM, (DH / 2 - y1) * PXM, (x1 + DW / 2) * PXM, (DH / 2 - y0) * PXM
        d.rectangle([X0, Y0, X1, Y1], outline=CY, width=6)
        d.line([(X0 + X1) / 2, Y0, (X0 + X1) / 2, Y1], fill=CY, width=2); d.line([X0, (Y0 + Y1) / 2, X1, (Y0 + Y1) / 2], fill=CY, width=2)
    return im.convert("RGB").resize((w, h), Image.LANCZOS)
img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "Frost crust, round 4: B1 Crystal crust + a bit of frost crown, on natural ore patches (no more squares)", font=F(24), fill=ORANGE)
W, H = 480, 270; TW, TH = 400, 225; PW, PH = 320, 200
OPTS = (("O1", "O1. Blob, 1 m pad  (LD + my pick)", ("One ragged outline round both veins: an", "ellipse with 2-3 lobes. The pad is thinner", "ore; 4 loose stones. Fits the 1 m frost limit.")),
        ("O2", "O2. Pebble pools", ("A round pool on each vein and a smaller", "one bridging them. Softer and more", "natural; reads as two spots, not one.")),
        ("O3", "O3. Cluster", ("No shared outline: each vein is its own", "lumpy mound, rubble between. Most", "'pile of rocks', least like one patch.")))
for i, (k, t, lines) in enumerate(OPTS):
    y = 48 + i * (H + 10)
    img.paste(ld(k + "_frozen", W, H), (8, y)); cap(d, (18, y + 8), "Frozen", 13, ORANGE)
    img.paste(ld(k + "_thawed", TW, TH, (40, 0, 600, 315)), (8 + W + 6, y)); cap(d, (18 + W + 6, y + 8), "Thawed", 13, ORANGE)
    px = 8 + W + 6 + TW + 6
    img.paste(plan(k, PW, PH), (px, y)); cap(d, (px + 8, y + 8), "Plan: blue = vein squares (drills)", 13, CY)
    x = px + PW + 14
    d.text((x, y + 4), t, font=F(17), fill=ORANGE if k == "O1" else TXT)
    for j, s in enumerate(lines): d.text((x, y + 34 + j * 20), s, font=F(13, False), fill=TXT)
for j, s in enumerate(("Ice: round 3's B1 plates and ferns, now following the outline, plus a frost crown: two arcs of tall shards leaning out (the 3D ice you liked).",
                       "Gameplay unchanged: drills sit on the 2 x 2 vein squares (blue). The outline holds them whole (>= 0.25 m margin) and spills at most 1 m (LD: patch_pad_m 1.0).",
                       "Separate question (needs Systems): a rock-seam outline, a long 1-1.5 m wide vein, would change the drill rule (any tile inside = ore). Keep drill squares for now?",
                       "One painted ore decal + one frost decal per slot (128 px per metre, 16 colours). Files: tools/blender/make_frostcrust_r4.py, ArtSource/Environment/FrostCrust/ (v04).")):
    d.text((16, 886 + j * 24), s, font=F(14, False), fill=(TXT, TXT, CY, GREY)[j])
p = os.path.join(IMG, "Art - Frost crust round 4 ore outlines.png"); img.save(p); print("WROTE", p)
