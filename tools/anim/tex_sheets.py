# TEX-1: lays out the raw frames from AnimCheck.CheckTex into labelled comparison sheets (JPG).
# usage: python tools/anim/tex_sheets.py reports/playtest/2026-12-10_tex1
# Panels are the game's own pixels (1:1, no scaling), except the chest crop, which is also shown enlarged x2 (nearest) under it.
import os, sys
from PIL import Image, ImageDraw, ImageFont

out = sys.argv[1]; raw = os.path.join(out, "raw")
levels = [l.split("\t") for l in open(os.path.join(out, "levels.tsv")).read().strip().splitlines()[1:]]
label = {int(l[0]): f"{l[1]} px   {int(l[4]) / 1048576:.2f} MB GPU" for l in levels}
fmt = levels[0][2]
try: font = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 26); small = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 20)
except OSError: font = small = ImageFont.load_default()
VIEW = {"0": "close (play camera, over the shoulder, 1.85 m)", "1": "normal third person (4 m)", "2": "far (15 m)"}

def sheet(files, title, dst, scale=1):
    ims = [Image.open(f).convert("RGB") for f in files]
    if scale != 1: ims = [i.resize((i.width * scale, i.height * scale), Image.NEAREST) for i in ims]
    pw, ph = max(340, max(i.width for i in ims)), max(i.height for i in ims); gap, top, lab = 8, 44, 34 # wide enough for the label (far panels are small)
    s = Image.new("RGB", (len(ims) * pw + (len(ims) - 1) * gap, top + lab + ph), (30, 30, 30)); d = ImageDraw.Draw(s)
    d.text((10, 8), title, fill=(235, 235, 235), font=small)
    for k, im in enumerate(ims):
        x = k * (pw + gap); s.paste(im, (x, top + lab)); d.text((x + 8, top + 4), label[k], fill=(255, 190, 90), font=font)
    q = 92
    while True:
        s.save(dst, "JPEG", quality=q, subsampling=0 if q >= 90 else 2)
        if os.path.getsize(dst) < 5 * 1024 * 1024 or q <= 60: break
        q -= 6
    print(f"{os.path.basename(dst)}: {s.width}x{s.height}, {os.path.getsize(dst) / 1048576:.2f} MB, q{q}")

shots = [l.split("\t") for l in open(os.path.join(out, "shots.tsv")).read().strip().splitlines()[1:]]
groups = {}
for name, look, view, res in shots: groups.setdefault((look, view, res), []).append(name)
for (look, view, res), names in sorted(groups.items()):
    names.sort(key=lambda n: int(n.rsplit("_", 1)[1]))
    look_name = "review light" if look == "review" else "the play look (fog + grading)"
    title = f"TEX-1  body A2b base colour ({fmt}, mips)  |  {VIEW[view]}  |  {res}p screen, game pixels 1:1  |  {look_name}  |  one frozen frame"
    sheet([os.path.join(raw, n + ".png") for n in names], title, os.path.join(out, f"tex1_{look}_{['close', 'normal', 'far'][int(view)]}_{res}p.jpg"))
chest = [os.path.join(raw, f"chest_{k}.png") for k in range(len(levels))]
if all(os.path.exists(c) for c in chest):
    sheet(chest, "TEX-1  mask + chest, close (play camera), 1440p screen, game pixels 1:1  |  review light", os.path.join(out, "tex1_chest_close_1440p.jpg"))
    sheet(chest, "TEX-1  mask + chest, close, 1440p, enlarged x2 (nearest) to see the pixels  |  review light", os.path.join(out, "tex1_chest_close_1440p_x2.jpg"), 2)
