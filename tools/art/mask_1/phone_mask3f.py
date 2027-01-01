# MASK-3f frost sheet: MASK-3e (fingers) above, MASK-3f (grainy crust + visible breath fog) below; lens front, lens 3/4, goggle 3/4.
# Run: python -I phone_mask3f.py <art-out/body-own-1>
import sys
from PIL import Image, ImageDraw, ImageFont
B = sys.argv[1]; F = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 24); W = 1620
def lab(s):
    im = Image.new("RGB", (W, 40), (24, 24, 26)); ImageDraw.Draw(im).text((10, 7), s, fill=(230, 230, 230), font=F); return im
def row(k):
    o = Image.new("RGB", (W, 540)); o.paste(Image.open(f"{B}/{k}/r/o_lens.png").convert("RGB"), (0, 0))
    o.paste(Image.open(f"{B}/{k}/r/o_gq.png").convert("RGB").resize((540, 540)), (1080, 0)); return o
rows = [lab("MASK-3e  before: spiky fingers (read as flames / grass)"), row("mask3e"), lab("MASK-3f  after: grainy crust, dense at the bottom + outer low corner, clear under the brow; breath fog on his right lens"), row("mask3f")]
o = Image.new("RGB", (W, sum(r.height for r in rows))); y = 0
for r in rows: o.paste(r, (0, y)); y += r.height
o.save(f"{B}/mask3f/MASK3f_frost_gate.jpg", quality=88); print("GATE", o.size)
