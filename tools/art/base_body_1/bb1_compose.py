# BASE-BODY-1: labels and sheets from the renders (PIL). python bb1_compose.py <render_dir> <page_dir>
import sys, os
from PIL import Image, ImageDraw, ImageFont
R, P = sys.argv[1], sys.argv[2]; os.makedirs(P, exist_ok=True)
F = lambda s: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", s)
def strip(im, text, size=64, h=110):
    W, H = im.size; out = Image.new("RGB", (W, H + h), (22, 22, 24)); out.paste(im, (0, 0))
    d = ImageDraw.Draw(out); d.text((W // 2, H + h // 2), text, font=F(size), fill=(240, 240, 240), anchor="mm"); return out
def tags(im, items, size=54, y=40):
    d = ImageDraw.Draw(im)
    for x, t in items:
        tw = d.textlength(t, font=F(size)); d.rectangle((x - tw / 2 - 18, y - 8, x + tw / 2 + 18, y + size + 14), fill=(22, 22, 24))
        d.text((x, y + size / 2 + 3), t, font=F(size), fill=(240, 240, 240), anchor="mm")
    return im
def jpg(im, name): im.save(os.path.join(P, name), quality=90)
X3 = [410, 960, 1510]
fr = Image.open(os.path.join(R, "states_front.png")).convert("RGB"); bk = Image.open(os.path.join(R, "states_back.png")).convert("RGB")
jpg(strip(tags(fr.copy(), zip(X3, ["A  Underwear", "B  Under-suit", "C  Uniform remains"])), "What he wears with nothing on - FRONT"), "01_unclothed_front.jpg")
jpg(strip(tags(bk.copy(), zip(X3, ["A  Underwear", "B  Under-suit", "C  Uniform remains"])), "What he wears with nothing on - BACK"), "02_unclothed_back.jpg")
for k, name in zip(X3, "ABC"):
    a = fr.crop((k - 320, 0, k + 320, 1080)); b = bk.crop((k - 320, 0, k + 320, 1080))
    s = Image.new("RGB", (1280, 1080)); s.paste(a, (0, 0)); s.paste(b, (640, 0))
    jpg(strip(s, {"A": "A  Underwear", "B": "B  Under-suit (pick)", "C": "C  Uniform remains"}[name] + "  - front / back", 48, 90), f"sheet_{name}.jpg")
ln = Image.open(os.path.join(R, "creator_lineup.png")).convert("RGB")
xs = [int(960 + (i - 2.5) * 287) for i in range(6)]
jpg(strip(tags(ln, zip(xs, ["1", "2", "3", "4", "5", "6"]), 48), "Six rebels from one creator"), "03_creator_six.jpg")
jpg(strip(Image.open(os.path.join(R, "creator_behind_coats.png")).convert("RGB"), "Telling players apart from behind (game camera)"), "04_read_from_behind.jpg")
ims = [Image.open(os.path.join(R, f"creator_head{i}.png")).convert("RGB") for i in range(6)]
w, h = ims[0].size; g = Image.new("RGB", (w * 3, h * 2))
for i, im in enumerate(ims): g.paste(tags(im, [(w // 2, str(i + 1))], 44, 24), ((i % 3) * w, (i // 3) * h))
jpg(strip(g.resize((1920, int(1920 * 2 * h / (3 * w)))), "Heads close up (placeholder head mesh)", 48, 90), "sheet_heads.jpg")
print("ok")
