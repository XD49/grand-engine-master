# BODY-OWN-1: big label on the three-quarter proof still (1920 wide). run: python -I label_own.py <q34.png> <out.png> <tris>
import sys
from PIL import Image, ImageDraw, ImageFont
src, out, tris = sys.argv[1], sys.argv[2], sys.argv[3]
im = Image.open(src).convert("RGB"); W, H = im.size
im = im.crop((int(W * 0.10), int(H * 0.08), int(W * 0.90), int(H * 0.95))).resize((1920, round(1920 * (H * 0.87) / (W * 0.80))), Image.LANCZOS)
W, H = im.size; top = 260
c = Image.new("RGB", (W, H + top), (30, 30, 32)); c.paste(im, (0, top)); d = ImageDraw.Draw(c)
d.text((W / 2, 95), "NEW BODY (ours) - three-quarter", font=ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 104), fill=(255, 255, 255), anchor="mm")
d.text((W / 2, 200), "%s tris, one welded mesh, flat grey, v03's review camera + light" % tris, font=ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 52), fill=(200, 200, 200), anchor="mm")
c.save(out); print("SAVED", out, c.size)
