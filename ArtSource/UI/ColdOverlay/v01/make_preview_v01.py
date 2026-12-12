# Preview sheet: both variants over the two cold stills (+ a plain snow-day card) at thin-rim and half-closed amounts.
# Shader rule used here: ice visible where growth >= 1 - amount (soft 0.03 edge), colour alpha-blended over the scene.
import os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
here = os.path.dirname(os.path.abspath(__file__))
stills = sys.argv[1:3]
PW, PH = 640, 360
def load(p): return np.asarray(Image.open(p).convert("RGB").resize((PW, PH), Image.LANCZOS), np.float32) / 255
bgs = [("night, clean still 100", load(stills[0])), ("night still 035", load(stills[1])),
       ("snow day (flat card)", np.full((PH, PW, 3), [0.86, 0.87, 0.88], np.float32))]
cols = [(b, a) for b in range(3) for a in (0.25, 0.6)]
try: font = ImageFont.truetype("arial.ttf", 22)
except Exception: font = ImageFont.load_default()
sheet = Image.new("RGB", (PW * len(cols), (PH + 34) * 2), (30, 30, 30))
d = ImageDraw.Draw(sheet)
for r, V in enumerate("AB"):
    c = np.asarray(Image.open(os.path.join(here, f"ice_overlay_color_{V}.png")).resize((PW, PH), Image.LANCZOS), np.float32) / 255
    g = np.asarray(Image.open(os.path.join(here, f"ice_overlay_growth_{V}.png")).resize((PW, PH), Image.LANCZOS), np.float32) / 255
    for k, (b, amt) in enumerate(cols):
        vis = np.clip((g - (1 - amt)) / 0.03 + 0.5, 0, 1) * (g > 0)
        a = (c[..., 3] * vis)[..., None]
        o = bgs[b][1] * (1 - a) + c[..., :3] * a
        x, y = k * PW, r * (PH + 34)
        sheet.paste(Image.fromarray((o * 255).astype(np.uint8)), (x, y + 34))
        d.text((x + 10, y + 6), f"{V}  {bgs[b][0]}  amount {amt} ({'thin rim' if amt < 0.5 else 'half closed'})", fill=(230, 230, 230), font=font)
sheet.save(os.path.join(here, "ice_overlay_preview_v01.png"))
print("saved", sheet.size)
