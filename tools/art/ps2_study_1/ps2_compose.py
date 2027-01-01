# PS2-STUDY-1: compose the two phone pictures from the renders. run: python -I ps2_compose.py <renderdir> <outdir>
import sys, os
from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1], sys.argv[2]; os.makedirs(O, exist_ok=True)
W, M, CW = 1920, 18, 616
BG, FG, ORG, GR = (18, 18, 22), (240, 240, 240), (255, 196, 120), (150, 150, 155)
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
COLS = [("870", "v03 today"), ("1,800", "middle step"), ("3,500", "PS2 hero level")]
KEYS = ["870", "1800", "3500"]
PARTS = {"870": "head ~100, hands ~300", "1800": "head ~390, hands ~270", "3500": "head ~820, hands ~550"}
def wrap(d, text, font, width):
    out, line = [], ""
    for w in text.split():
        t = (line + " " + w).strip()
        if d.textlength(t, font=font) > width and line: out.append(line); line = w
        else: line = t
    return out + [line]
def build(title, cells, notes, path):
    # cells: list per column of (image, height) rows
    tmp = ImageDraw.Draw(Image.new("RGB", (10, 10)))
    nl = [(wrap(tmp, n, F(40, b), W - 80), b, c) for n, b, c in notes]
    colh = sum(h + M for _, h in cells[0])
    H = 130 + 190 + colh + 20 + sum(len(l) * 52 + 18 for l, _, _ in nl) + 40
    im = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(im)
    d.text((40, 30), title, font=F(72, True), fill=FG)
    for ci, (big, sub) in enumerate(COLS):
        x = M + ci * (CW + M); y = 130
        d.text((x + 8, y), big, font=F(110, True), fill=ORG)
        d.text((x + 10, y + 125), "tris whole body, " + sub, font=F(34, True), fill=FG)
        d.text((x + 10, y + 165), PARTS[KEYS[ci]], font=F(26), fill=GR)
        y += 210
        for img, h in cells[ci]:
            im.paste(img, (x, y)); y += h + M
    y = 130 + 190 + colh + 30
    for lines, b, c in nl:
        for l in lines: d.text((40, y), l, font=F(40, b), fill=c); y += 52
        y += 18
    im.save(path, quality=92); print(path, im.size)
def fit(p, w, crop=None):
    i = Image.open(os.path.join(R, p)).convert("RGB")
    if crop: i = i.crop(crop)
    h = round(i.height * w / i.width); return i.resize((w, h), Image.LANCZOS), h
src = "Stand-in: Microsoft Rocketbox male (MIT licence), auto-reduced in Blender, wearing a hoodie. A hand-built model at the same count looks cleaner, because its edges follow the forms. Same T-pose, height and cameras for all three."
c1 = [[fit(k + "_close_wire.png", CW), fit(k + "_close_smooth.png", CW), fit(k + "_hand_wire.png", CW)] for k in KEYS]
build("PS2 study 1: what more triangles buy (close)", c1, [
    ("870: a block head with no face and a mitten hand. It reads as a mannequin, not as PS2.", True, ORG),
    ("1,800: the first budget that reads as PS2. A real face (brow, nose, lips, jaw), separate fingers and a collar. The arm outline is still polygonal.", True, ORG),
    ("3,500: rounder shoulders and arms, a smoother face, and folds in the clothes. It is close to a PS2 lead character (MGS2/3 Snake is about 4,000, from memory, not an official figure).", True, ORG),
    (src, False, GR)], os.path.join(O, "PS2_study_1_close.jpg"))
c2 = [[fit(k + "_back_wire.png", CW, (20, 250, 620, 860)), fit(k + "_back_smooth.png", CW, (20, 250, 620, 860))] for k in KEYS]
build("PS2 study 1: from behind, game distance", c2, [
    ("About 3.6 m behind him, as the game camera sits. Here the head shape is what changes most from 870 to 1,800.", True, ORG),
    ("1,800 and 3,500 look almost the same at this distance. The extra 1,700 triangles pay off only in close shots.", True, ORG),
    (src, False, GR)], os.path.join(O, "PS2_study_1_behind.jpg"))
