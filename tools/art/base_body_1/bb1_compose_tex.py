# BASE-BODY-1 textured under-suit: labels for the phone pictures (PIL).
# python -I bb1_compose_tex.py <render_dir> <page_dir> <what> [take]
#   what: take (needs take = knit|quilt|cable) | shoulder
import sys, os
from PIL import Image, ImageDraw, ImageFont
R, P, WHAT = sys.argv[1], sys.argv[2], sys.argv[3]
TAKE = sys.argv[4] if len(sys.argv) > 4 else "knit"
os.makedirs(P, exist_ok=True)
F = lambda s: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", s)
def strip(im, text, size=58, h=104):
    W, H = im.size; out = Image.new("RGB", (W, H + h), (22, 22, 24)); out.paste(im, (0, 0))
    d = ImageDraw.Draw(out); d.text((W // 2, H + h // 2), text, font=F(size), fill=(240, 240, 240), anchor="mm"); return out
def tags(im, items, size=50, y=36):
    d = ImageDraw.Draw(im)
    for x, t in items:
        tw = d.textlength(t, font=F(size)); d.rectangle((x - tw / 2 - 16, y - 8, x + tw / 2 + 16, y + size + 12), fill=(22, 22, 24))
        d.text((x, y + size / 2 + 3), t, font=F(size), fill=(240, 240, 240), anchor="mm")
    return im
def jpg(im, name): im.save(os.path.join(P, name), quality=90); print(name)

NAMES = {"knit": ("1", "Plain dark flight layer"), "quilt": ("2", "Quilted, laced, mended by hand"), "cable": ("3", "Cable runs and sockets")}
if WHAT == "take":
    n, title = NAMES[TAKE]
    im = Image.open(os.path.join(R, f"tex_{TAKE}_frontback.png")).convert("RGB")
    im = tags(im, [(250, "FRONT"), (1670, "BACK")])
    jpg(strip(im, f"Under-suit {n}: {title}"), f"1{n}_suit{n}_{TAKE}.jpg")
elif WHAT == "shoulder":
    src = Image.open(os.path.join(R, f"shoulder_{TAKE}.png")).convert("RGB")
    CX = [280, 705, 1145, 1580]               # figure centres, measured on the render
    im = src.crop((0, 300, 1920, 880))
    im = tags(im, [(492, "BEFORE: game body now"), (1362, "AFTER: under-suit")], 46, 24)
    d = ImageDraw.Draw(im)
    for x, t in zip(CX, ["arm down", "arm raised"] * 2): d.text((x, 545), t, font=F(38), fill=(30, 30, 32), anchor="mm")
    zoom = Image.new("RGB", (1920, 420), (22, 22, 24))   # the same pixels, shoulders only, 2x
    for i, x in enumerate(CX):
        w = 230 if i % 2 == 0 else 236
        c = src.crop((x - w // 2, 355, x + w // 2, 355 + 200)).resize((w * 2, 400), Image.NEAREST)
        c = c.crop(((c.width - 470) // 2, 0, (c.width - 470) // 2 + 470, 400))
        zoom.paste(c, (8 + i * 478, 10))
    out = Image.new("RGB", (1920, im.height + zoom.height)); out.paste(im, (0, 0)); out.paste(zoom, (0, im.height))
    jpg(strip(out, "Shoulder from behind at game camera distance (about 6 m); bottom row = same shot, 2x", 44, 96), "14_shoulder_before_after.jpg")
