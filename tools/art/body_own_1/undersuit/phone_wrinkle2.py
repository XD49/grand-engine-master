# SUIT-WRINKLE-1 gate sheet, round 2 (with the full-length zip): BEFORE = the approved suit as it is (r3_before), AFTER 256 / 512 = folds +
# weave + zip up the collar (r3). Zipper rows first, then the fold rows, then the game view in fog in two suit colours.
# Run: python -I phone_wrinkle2.py <wr1 work folder>
import sys
from PIL import Image, ImageDraw, ImageFont
WK = sys.argv[1]; R = WK + "/r3/"; RB = WK + "/r3_before/"; F = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 22); f2 = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 19)
W = 1500; col = W // 3; rows = []
def lab(s, w=W, h=34, font=F):
    im = Image.new("RGB", (w, h), (24, 24, 26)); ImageDraw.Draw(im).text((10, 6), s, fill=(230, 230, 230), font=font); return im
def trio(shot, h, crop=None):
    o = Image.new("RGB", (W, h))
    for i, k in enumerate(("before", "a256", "a512")):
        im = Image.open(f"{RB if k == 'before' else R}{k}_{shot}.png").convert("RGB")
        if crop: im = im.crop(crop)
        s = min(col / im.width, h / im.height); im = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS); o.paste(im, (i * col + (col - im.width) // 2, (h - im.height) // 2))
    return o
rows.append(lab("SUIT-WRINKLE-1 + ZIP   columns: BEFORE (channels + noise, zip stops at the collar)  |  AFTER 256  |  AFTER 512"))
for shot, h, t, c in (("zipf", 700, "ZIP front, chin to belt: crotch end -> chest -> up the collar front -> slider + pull tab at the top", None), ("zipq", 700, "ZIP 3/4, chin to belt", None),
                      ("collar", 420, "collar front close", None), ("collarq", 420, "collar 3/4 close", None), ("turn", 420, "head turned 60 with a nod (balaclava tucked): no gap; the zip leans with the collar", None),
                      ("turnq", 420, "the same, from his left", None), ("up", 420, "looking up", None)):
    rows.append(lab(t, font=f2, h=28)); rows.append(trio(shot, h, c))
for shot, h, t, c in (("f", 520, "front, idle", None), ("b", 520, "back, idle", None), ("q", 520, "3/4, idle", None),
                      ("crouch", 500, "crouch aiming (Mixamo clip): knee and elbows bent", None), ("run", 500, "run frame (Mixamo clip), side", None),
                      ("elbow", 420, "close: left elbow bent (crouch aiming)", None), ("kneepit", 420, "close: back of the left knee, bent", None),
                      ("waist", 420, "close: waist, bent forward", None), ("back", 420, "close: shoulder blades", None)):
    rows.append(lab(t, font=f2, h=28)); rows.append(trio(shot, h, c))
for cn, t in (("or", "GAME VIEW, white day + fog, from behind, run frame: orange suit"), ("sl", "GAME VIEW: slate suit (second colour; tint mask still works)")):
    rows.append(lab(t, font=f2, h=28)); rows.append(trio(f"game_{cn}", 420, (560, 160, 1360, 1080)))
H = sum(r.height for r in rows); o = Image.new("RGB", (W, H)); y = 0
for r in rows: o.paste(r, (0, y)); y += r.height
o.save(WK + "/WRINKLE2_gate_phone.jpg", quality=86); print("GATE", WK + "/WRINKLE2_gate_phone.jpg", o.size)
