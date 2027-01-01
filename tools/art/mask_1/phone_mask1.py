# MASK-1 gate picture (phone, 1080 wide): three covered heads side by side, weak points first, tris + texture, pick.
# Run: python -I phone_mask1.py <work dir>
import sys
from PIL import Image, ImageDraw, ImageFont
W = sys.argv[1]; R = W + "/r"
def font(s):
    for f in ("C:/Windows/Fonts/segoeui.ttf", "C:/Windows/Fonts/arial.ttf"):
        try: return ImageFont.truetype(f, s)
        except OSError: pass
    return ImageFont.load_default()
F1, F2, F3 = font(44), font(30), font(26)
BG = (24, 25, 27); TX = (232, 232, 228); DIM = (170, 172, 168); RED = (240, 120, 100); GRN = (150, 220, 150)
def text_block(lines, w=1080, pad=28):
    h = pad
    for f, c, s in lines: h += (f.size + 12) * max(1, len(wrap(s, f, w - 2 * pad)))
    im = Image.new("RGB", (w, h + pad), BG); d = ImageDraw.Draw(im); y = pad
    for f, c, s in lines:
        for ln in wrap(s, f, w - 2 * pad): d.text((pad, y), ln, font=f, fill=c); y += f.size + 12
    return im
def wrap(s, f, w):
    if not s: return [""]
    out, cur = [], ""
    for wd in s.split(" "):
        t = (cur + " " + wd).strip()
        if f.getlength(t) > w and cur: out.append(cur); cur = wd
        else: cur = t
    return out + [cur]
COL = 360
def tile(name, crop=None, h=360):
    im = Image.open(f"{R}/{name}.png").convert("RGB")
    if crop: im = im.crop(crop)
    im = im.resize((COL - 6, int((COL - 6) * im.height / im.width)))
    if im.height > h: im = im.crop((0, (im.height - h) // 2, im.width, (im.height - h) // 2 + h))
    return im
def row(names, label, crop=None):
    ims = [tile(f"{k}_{n}", crop) for k, n in zip("ABC", names)]; h = max(i.height for i in ims) + 44
    im = Image.new("RGB", (1080, h), BG); d = ImageDraw.Draw(im); d.text((14, 6), label, font=F3, fill=DIM)
    for i, t in enumerate(ims): im.paste(t, (i * COL + 3, 40))
    return im
parts = []
parts.append(text_block([(F1, TX, "MASK-1: three covered heads, first pass"),
    (F2, DIM, "Same body, head x0.92 as the skull under each cover, collar and neck untouched. Orange suit tint. Eevee."),
    (F2, RED, "WEAK POINTS FIRST"),
    (F3, RED, "All: no normal map yet; the skin of the head is switched off under each cover (the game needs a 'cover worn' switch for the head mesh)."),
    (F3, RED, "A: from behind at game distance it reads as a bald orange head, the same colour as the suit. Too clean: the frost and wear barely show. The goggle strap is a plain band."),
    (F3, RED, "B: the scarf is a smooth tube, not folded cloth. The scarf tail and the knot ends are flat slabs. The welding-strip ends stick out at the side. The wrap reads as stripes, not layers."),
    (F3, RED, "C: 744 tris, 44 over the 700 cap. The visor is a flat dark band with no frame. Under the visor there is only dark leather. The ear domes are plain."),
    (F3, GRN, "Turned head (60 degrees + nod): no gap at the collar on any of the three; the cover bottoms carry the neck's own bone weights.")]))
hdr = Image.new("RGB", (1080, 110), BG); d = ImageDraw.Draw(hdr)
for i, (t, s) in enumerate((("A  suit hood + goggles", "670 tris | 256 | suit tint"), ("B  makeshift wrap", "570 tris | 256 | no tint"), ("C  pilot hard helmet", "744 tris | 256 | no tint"))):
    d.text((i * COL + 12, 10), t, font=F2, fill=TX); d.text((i * COL + 12, 56), s, font=font(21), fill=DIM)
parts.append(hdr)
parts.append(row(["game_b"] * 3, "GAME DISTANCE, BEHIND (white day, fog)", crop=(760, 300, 1160, 800)))
parts.append(row(["game_bq"] * 3, "GAME DISTANCE, 3/4 BEHIND", crop=(760, 300, 1160, 800)))
for n, lab in (("b", "BACK"), ("bq", "3/4 BACK"), ("f", "FRONT"), ("q", "3/4 FRONT"), ("s", "SIDE"), ("turn", "HEAD TURNED 60 + NOD (collar check)"), ("turnb", "TURNED, FROM BEHIND")):
    parts.append(row([n] * 3, lab, crop=(40, 20, 600, 600)))
parts.append(text_block([(F2, GRN, "MY PICK: C, pilot hard helmet."),
    (F3, TX, "It is the only one that does not read as a bald head from behind at game distance: the pale dome stands out against the orange suit."),
    (F3, TX, "It ties him to the dead pilot he praised and to board D1, so the crash story shows on his head."),
    (F3, TX, "Its fixes are cheap: cut about 50 tris, add a visor frame, break up the visor with frost."),
    (F3, DIM, "Second choice B: it fits 'made it himself after the crash' best, but the scarf needs real folds first."),
    (F3, DIM, "A is the weakest as a start look, but it is a fine tinted suit item for later."),
    (F3, DIM, "Files: art-out/body-own-1/mask1 (Mask1_options.blend, tex/, r/). Scripts: tools/art/mask_1.")]))
H = sum(p.height for p in parts); out = Image.new("RGB", (1080, H), BG); y = 0
for p in parts: out.paste(p, (0, y)); y += p.height
out.save(W + "/MASK1_gate_phone.jpg", quality=90); print("saved", out.size)
