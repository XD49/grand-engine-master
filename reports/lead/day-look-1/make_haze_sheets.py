# DAY-LOOK-1, look.day_haze: lays the bench's stills into labelled sheets. Use: python make_haze_sheets.py <raw folder> <out folder>
import sys, os
from PIL import Image, ImageDraw, ImageFont
raw, out = sys.argv[1], sys.argv[2]; os.makedirs(out, exist_ok=True)
try: font = ImageFont.truetype("arialbd.ttf", 30)
except Exception: font = ImageFont.load_default()
W, H = 960, 540
def sheet(name, cells, cols):
    rows = (len(cells) + cols - 1) // cols; sh = Image.new("RGB", (W * cols, H * rows), (20, 20, 20))
    for i, (f, label) in enumerate(cells):
        p = os.path.join(raw, f)
        if not os.path.exists(p): print("missing", f); continue
        im = Image.open(p).convert("RGB").resize((W, H)); d = ImageDraw.Draw(im)
        d.rectangle((0, H - 46, W, H), fill=(0, 0, 0)); d.text((12, H - 42), label, fill=(255, 255, 255), font=font)
        sh.paste(im, ((i % cols) * W, (i // cols) * H))
    sh.save(os.path.join(out, name)); print(name)
vis = [("today", "today (white day, fog 40 to 220 m)"), ("haze", "hazy sun, today's fog"), ("haze_v2", "hazy sun, sight x2"), ("haze_v4", "hazy sun, sight x4"), ("haze_v12", "hazy sun, sight x12 (near clear)"), ("haze+snowbest", "today's fog + every snow switch"), ("haze_v2+snowbest", "sight x2 + every snow switch"), ("haze_v4+snowbest", "sight x4 + every snow switch")]
sheet("haze_how_much_noon.png", [(f"vis_noon_gosun_{s}.png", "noon, sun 12 deg, looking south: " + l) for s, l in vis], 4)
sheet("haze_noon_12_or_22.png", [("vis_noon_gosun_haze_v2.png", "sight x2, noon sun 12 deg"), ("vis_noon_gosun_sunpath22+haze_v2.png", "sight x2, noon sun 22 deg"), ("vis_noon_gosun_haze_v4.png", "sight x4, noon sun 12 deg"), ("vis_noon_gosun_sunpath22+haze_v4.png", "sight x4, noon sun 22 deg")], 2)
sheet("haze_shafts_on_off.png", [("vis_noon_gosun_haze_v2+noshaft.png", "sight x2, shafts off"), ("vis_noon_gosun_haze_v2.png", "sight x2, shafts on")], 2)
sheet("haze_forest_under_ridge.png", [("vis_noon_gfsun_today.png", "forest under the south ridge: today"), ("vis_noon_gfsun_haze.png", "hazy sun: the ridge hides the sun, no shadows")], 2)
sets = [("today", "today"), ("hazebest", "hazy sun"), ("hazebest+snowbest", "+ every snow switch"), ("hazebest+snowbest+colour", "+ more colour")]
cells = []
for t, tl in (("sunrise", "morning, toward the sun"), ("sunset", "sunset, toward the sun"), ("noonaway", "noon, back to the sun"), ("noonside", "noon, sun from the right")):
    for s, l in sets: cells.append((f"time_{t}_got_{s}.png", f"{tl}: {l}"))
sheet("haze_times_forest_edge.png", cells, 4)
cells = []
for t, tl in (("sunrise", "morning, toward the sun"), ("sunset", "sunset, toward the sun"), ("noonaway", "noon, back to the sun"), ("noonside", "noon, sun from the right")):
    for s, l in sets: cells.append((f"time_{t}_gft_{s}.png", f"forest under the ridge, {tl}: {l}"))
sheet("haze_times_forest_under_ridge.png", cells, 4)
wash = [("today", "the wash as today"), ("colour", "toned-down wash (look.day_colour)"), ("snowbest", "every snow switch, wash as today"), ("snowbest+colour", "every snow switch + more colour"), ("hazebest+snowbest", "hazy sun + snow, wash as today"), ("hazebest+snowbest+colour", "hazy sun + snow + more colour")]
for cam, nm in (("gosun", "toward_sun"), ("gfn", "forest_north")):
    sheet(f"wash_pair_{nm}.png", [(f"wash_noon_{cam}_{s}.png", l) for s, l in wash], 2)
