# SUIT-WRINKLE-2 gate sheet: columns BEFORE (approved us6 suit) | WRINKLE-1 (+zip) | WRINKLE-2 256 | WRINKLE-2 512, same poses as
# WRINKLE-1's sheet; then LARGE close-ups of WRINKLE-2 256 (elbow, knee, waist, shoulder blades, chin-to-belt zip, bent joints in
# the crouch-aim), two per row; then the game view from behind in the white day + fog, two suit colours.
# Zipper rows first (Lead), then the folds. Run: python -I phone_wrinkle3.py <wr1 work folder> <out jpg>
import sys
from PIL import Image, ImageDraw, ImageFont
WK, OUTJ = sys.argv[1], sys.argv[2]; R = WK + "/r4/"; F = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 22); f2 = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 19)
W = 1600; K = ("before", "w1", "w2_256", "w2_512"); col = W // len(K); rows = []
def lab(s, w=W, h=34, font=F):
    im = Image.new("RGB", (w, h), (24, 24, 26)); ImageDraw.Draw(im).text((10, 6), s, fill=(230, 230, 230), font=font); return im
def fit(im, w, h):
    s = min(w / im.width, h / im.height); return im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
def row(shot, h, crop=None, keys=K):
    o = Image.new("RGB", (W, h)); cw = W // len(keys)
    for i, k in enumerate(keys):
        im = Image.open(f"{R}{k}_{shot}.png").convert("RGB")
        if crop: im = im.crop(crop)
        im = fit(im, cw, h); o.paste(im, (i * cw + (cw - im.width) // 2, (h - im.height) // 2))
    return o
def pair(a, b, k="w2_256", h=800):
    o = Image.new("RGB", (W, h))
    for i, s in enumerate((a, b)):
        im = fit(Image.open(f"{R}{k}_{s}.png").convert("RGB"), W // 2, h); o.paste(im, (i * (W // 2) + (W // 2 - im.width) // 2, (h - im.height) // 2))
    return o
rows.append(lab("SUIT-WRINKLE-2   BEFORE (approved suit)  |  WRINKLE-1  |  WRINKLE-2 256  |  WRINKLE-2 512   (WRINKLE-2 = cloth-run bake + loops + dirt)"))
rows.append(lab("ZIPPER FIRST (accepted as built; now with the collar-front Head weight moved to the chest: less lean on a head turn)", font=f2, h=28))
for shot, h, t in (("zipf", 560, "zip front, chin to belt"), ("zipq", 560, "zip 3/4, chin to belt"), ("collar", 380, "collar front close"), ("collarq", 380, "collar 3/4 close"),
                   ("turn", 380, "head turned 60 + nod, balaclava tucked: no gap; zip stays nearer the midline"), ("turnq", 380, "the same, from his left"), ("up", 380, "looking up")):
    rows.append(lab(t, font=f2, h=28)); rows.append(row(shot, h))
rows.append(lab("FOLDS", font=f2, h=28))
for shot, h, t in (("b", 560, "back, idle (the view he sees all game)"), ("f", 560, "front, idle"), ("q", 560, "3/4, idle"),
                   ("crouch", 520, "crouch aiming: knees and elbows bent"), ("run", 540, "run frame, side"),
                   ("elbow", 400, "close: left elbow"), ("kneepit", 400, "close: back of the left knee"), ("waist", 400, "close: waist"), ("back", 400, "close: shoulder blades"),
                   ):
    rows.append(lab(t, font=f2, h=28)); rows.append(row(shot, h))
rows.append(lab("WRINKLE-2 256 LARGE: left elbow | back of the knee"))
rows.append(pair("elbow", "kneepit"))
rows.append(lab("WRINKLE-2 256 LARGE: waist | shoulder blades")); rows.append(pair("waist", "back"))
rows.append(lab("WRINKLE-2 256 LARGE: zip chin to belt, front | 3/4")); rows.append(pair("zipf", "zipq", h=1000))
rows.append(lab("WRINKLE-2 256 LARGE, bent joints in the crouch-aim: knee front | knee pit")); rows.append(pair("ckneef", "ckneep"))
for cn, t in (("or", "GAME VIEW, white day + fog, from behind, run frame: orange"), ("sl", "GAME VIEW: slate (tint still works with the dirt)")):
    rows.append(lab(t, font=f2, h=28)); rows.append(row(f"game_{cn}", 420, (560, 160, 1360, 1080)))
    rows.append(lab(t.split(":")[0] + ", 3/4 idle", font=f2, h=28)); rows.append(row(f"gameq_{cn}", 420, (560, 160, 1360, 1080)))
H = sum(r.height for r in rows); o = Image.new("RGB", (W, H)); y = 0
for r in rows: o.paste(r, (0, y)); y += r.height
o.save(OUTJ, quality=86); print("GATE", OUTJ, o.size)
