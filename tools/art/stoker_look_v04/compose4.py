# MOB-LOOK-4 board images: G (traced from the director's sketch) and GD (same body + rivets/dents), scenes, fog, core out.
# usage: python compose4.py <graded dir> <board dir>
import sys, os
from PIL import Image, ImageDraw, ImageFont
IN, OUT = sys.argv[1], sys.argv[2]; os.makedirs(OUT, exist_ok=True)
NAME = {"G": "G traced from the director's sketch", "GD": "GD = G + rivets, seams, dents"}
try: F = ImageFont.truetype("arial.ttf", 24)
except Exception: F = ImageFont.load_default()
def label(im, t):
    d = ImageDraw.Draw(im); w = d.textlength(t, font=F)
    d.rectangle((0, 0, w + 16, 36), fill=(20, 20, 22)); d.text((8, 5), t, fill=(235, 235, 235), font=F); return im
for f in sorted(os.listdir(IN)):
    if not f.endswith(".png") or f.endswith("_T.png") or "ortho" in f: continue
    k = f[:-4]; im = Image.open(f"{IN}/{f}").convert("RGB")
    lk = k.split("_")[0]
    if k.startswith("fog_"):
        im.save(f"{OUT}/{k}.jpg", quality=90); w, h = im.size
        im.crop((w // 2 - 400, h // 2 - 130, w // 2 + 400, h // 2 + 70)).resize((1600, 400), Image.LANCZOS).save(f"{OUT}/{k}_zoom.jpg", quality=90)
    elif k == "G_core":
        label(im, "core out: empty socket, the spoked core alone, the core on the player's pack").save(f"{OUT}/{k}.jpg", quality=90)
    else:
        label(im, NAME.get(lk, lk)).save(f"{OUT}/{k}.jpg", quality=90)
print("composed")
