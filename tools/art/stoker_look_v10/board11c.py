# MOB-LOOK-8 v11c: compose the board sheets (same six as v11 + one 128 strip) from look11b.py / dead10b.py renders and grade11b.py maps.
# usage: python -I board11c.py <scratch v11c dir> <board out dir> <scratch v11b dir>
import sys, os, json
import numpy as np
from PIL import Image, ImageDraw, ImageFont
S, F, S11 = sys.argv[1], sys.argv[2], sys.argv[3]; os.makedirs(F, exist_ok=True)
fb = ImageFont.truetype("arial.ttf", 24); fs = ImageFont.truetype("arial.ttf", 19)
R, R8, D1, D8, T = f"{S}/r1024", f"{S}/r128", f"{S}/dead1024", f"{S}/dead128", f"{S}/tex"
INFO = json.load(open(f"{T}/tex_v11c_info.json")); ST = INFO["steps_mean_linear_albedo"]
def sheet(name, title, cells, cw, ch, cols):
    rows = (len(cells) + cols - 1) // cols; im = Image.new("RGB", (cw * cols, 44 + rows * (ch + 30)), (25, 25, 28)); d = ImageDraw.Draw(im)
    d.text((10, 10), title, fill=(240, 240, 240), font=fb)
    for i, (path, cap) in enumerate(cells):
        x, y = (i % cols) * cw, 44 + (i // cols) * (ch + 30); src = path if isinstance(path, Image.Image) else Image.open(path)
        im.paste(src.convert("RGB").resize((cw, ch), Image.LANCZOS), (x, y + 30)); d.text((x + 8, y + 5), cap, fill=(230, 230, 230), font=fs)
    im.save(f"{F}/{name}.jpg", quality=90); print("SHEET", name)
def fog(src, Tp, cap):
    b = np.asarray(Image.open(src).convert("RGB")).astype(float); t = np.asarray(Image.open(Tp).convert("L")).astype(float)[..., None] / 255
    im = Image.fromarray((b * t + np.array([150, 156, 168.]) * (1 - t)).clip(0, 255).astype("uint8")); W, H = im.size; cx, cy = W // 2, H // 2
    cr = im.crop((cx - 120, cy - 60, cx + 120, cy + 60)).resize((480, 240), Image.LANCZOS); im.paste(cr, (W - 500, 20))
    ImageDraw.Draw(im).rectangle((W - 500, 20, W - 20, 260), outline=(230, 230, 230), width=2); ImageDraw.Draw(im).text((20, 20), cap, fill=(30, 30, 30), font=fb); return im
sheet("v11c_close", "v11c · close-ups at 1024: soot round the door, ash under it, bright edges, rust in seams only, oil at the joints · v11b for comparison",
      [(f"{S11}/r1024/day_close_B.jpg", "v11b front (before)"), (f"{R}/day_close_B.jpg", "v11c front"), (f"{S11}/r1024/day_closeback_B.jpg", "v11b back (before)"), (f"{R}/day_closeback_B.jpg", "v11c back: seams, rivets, hatch frame"), (f"{R}/day_legs_B.jpg", "v11c knees, feet")], 540, 600, 5)
sheet("v11c_day", f"v11c · overcast day, value ladder against snow (bare-steel albedo A {ST['A']} / B {ST['B']} / C {ST['C']} linear; snow 0.62) · pick B",
      [(f"{R}/day_front_A.jpg", "A lighter"), (f"{R}/day_front_B.jpg", "B mid-dark (pick)"), (f"{R}/day_front_C.jpg", "C darker"), (f"{R}/day_back_B.jpg", "B back")], 540, 600, 4)
sheet("v11c_night", "v11c · night by a campfire: ~5 W (about 1500 lm) warm key, +1.6 EV night exposure, faint cold sky fill · 1024, pick B",
      [(f"{R}/night_fire_B.jpg", "night, wide"), (f"{R}/night_fire2_B.jpg", "night, near"), (f"{S11}/r1024/night_fire2_B.jpg", "v11b night (before): core rim cream"), (Image.open(f"{R}/day_close_B.jpg").crop((0, 150, 900, 783)), "day: same core material")], 800, 562, 2)
sheet("v11c_dead", "v11c · dead in the snow, raised forearm: cold set: no warm light (ember light + core glow off), frost on up faces, soot kept · 1024",
      [(f"{D1}/dead_{s}_close.jpg", s) for s in ("shut", "fed", "gone")], 560, 630, 3)
sheet("v11c_far25", "v11c · 25 m in fog, eye height 1.6 m, 85 mm lens · A / B / C alive, B dead",
      [(fog(f"{R}/far25_{k}.png", f"{R}/far25_T.png", f"alive {k}, 25 m (inset 4x)"), f"alive {k}") for k in "ABC"] +
      [(fog(f"{D1}/dead_shut_25m.png", f"{D1}/dead_shut_25m_T.png", "dead shut, 25 m"), "dead shut")], 840, 540, 2)
masks = Image.new("L", (1536, 1024))
for i, k in enumerate(("soot", "ash", "wear", "rust", "oil", "heat")): masks.paste(Image.open(f"{T}/mask_{k}_512.png").convert("L"), ((i % 3) * 512, (i // 3) * 512))
sheet("v11c_atlas", "v11c · the atlas at 1024 (shared L/R UVs, 58% used; back seams + rivets now in the normal) · wear masks: soot, ash, edges / rust, oil, heat band",
      [(f"{T}/stoker_v11c_{k}_1024.png", k) for k in ("albedoB", "albedoDead", "normal", "rough", "metal")] + [(masks, "masks")], 400, 400, 6)
sheet("v11c_strip128", "v11c · for the record: the same maps at 128 px",
      [(f"{R8}/day_front_B.jpg", "128 front"), (f"{R8}/day_close_B.jpg", "128 close"), (f"{D8}/dead_shut_close.jpg", "128 dead shut"),
       (fog(f"{R8}/far25_B.png", f"{R8}/far25_T.png", "128, 25 m"), "128, 25 m")], 480, 534, 4)
