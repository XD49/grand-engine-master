# Board card: frost crust round 3, look B only, three variants (director picked B 2026-12-02: crisper crystals, more ore contrast,
# a nicer frost-to-ground edge). Art, 2026-12-02. Run after tools/blender/make_frostcrust_r3.py (v03).
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FCD = os.path.join(ROOT, "ArtSource", "Environment", "FrostCrust")
RD = os.path.join(FCD, "renders"); IMG = os.path.join(ROOT, "reports", "board", "img")
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150)
def ld(n, w, h, box=None):
    im = Image.open(os.path.join(RD, "crust_r3_%s_v03.png" % n)).convert("RGB")
    if box: im = im.crop(box)
    return im.resize((w, h), Image.NEAREST)
def cap(d, xy, t, s=14, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)
img = Image.new("RGB", (1600, 1000), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "Frost crust, round 3: look B (hoarfrost), three variants. Crisper crystals, copper vs blue frost, a softer edge", font=F(24), fill=ORANGE)
W, H = 512, 288; CW = 384
VARS = (("B1", "B1. Crystal crust", ("Frost plates with cracks between them;", "about half of each vein shows through.", "Shard clusters. Reads 'sealed' most.")),
        ("B2", "B2. Fern lace", ("No solid crust: ferns lace over the ore.", "The most copper colour, the lightest look.", "Few, small shards.")),
        ("B3", "B3. Frost crown", ("The vein centres stay open and glow;", "a thick rim and a crown of tall shards", "frame each vein like a set stone.")))
for i, (k, t, lines) in enumerate(VARS):
    y = 48 + i * (H + 8)
    img.paste(ld(k, W, H), (8, y)); cap(d, (18, y + 8), "Frozen", 14, ORANGE)
    img.paste(ld(k + "_close", CW, H, (64, 0, 576, 360)), (8 + W + 6, y)); cap(d, (18 + W + 6, y + 8), "Close-up", 14, ORANGE)
    x = 8 + W + 6 + CW + 16
    d.text((x, y + 6), t + ("  (my pick)" if k == "B1" else ""), font=F(20), fill=ORANGE if k == "B1" else TXT)
    if k == "B1":
        for j, s in enumerate(("Why: it reads 'sealed' at game zoom and still", "shows which ore; on thaw the plates crack",
                               "and slide off, a clear 'the side is open' beat.")):
            d.text((x, y + 120 + j * 22), s, font=F(15, False), fill=GREY)
    for j, s in enumerate(lines): d.text((x, y + 40 + j * 22), s, font=F(15, False), fill=TXT)
    if k == "B2":
        th = ld("thawed", 220, 124); img.paste(th, (x, y + 140)); cap(d, (x + 6, y + 146), "Thawed (all three)", 12, ORANGE)
    sw = Image.open(os.path.join(FCD, "tex", "frost_%s_v03.png" % k)).convert("RGBA")
    bgc = Image.new("RGBA", sw.size, (122, 117, 108, 255)); bgc.alpha_composite(sw)
    sw = bgc.convert("RGB").resize((180, 99), Image.NEAREST); img.paste(sw, (1600 - 188, y + 180)); d.text((1600 - 188, y + 282), "decal (7.5 x 4.1 m)", font=F(11, False), fill=GREY)
d.text((16, 936), "All three: one painted frost decal per slot (128 px per metre, 16 colours, Closest); blue shadows, white lit edges; frost stays within 1 m of the vein (LD);", font=F(14, False), fill=TXT)
d.text((16, 958), "a faint cold, damp ring frames the edge. Ice shards are 6-sided and lean outward. Files: tools/blender/make_frostcrust_r3.py, ArtSource/Environment/FrostCrust/ (v03).", font=F(14, False), fill=GREY)
p = os.path.join(IMG, "Art - Frost crust round 3 hoarfrost.png"); img.save(p); print("WROTE", p)
