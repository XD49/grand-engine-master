# MOB-LOOK-8 v11: compose the board sheets from look11.py / dead10b.py renders + the tex11.py atlas.
# usage: python -I board11.py <scratch v11 dir> <board out dir>
import sys, os, json
import numpy as np
from PIL import Image, ImageDraw, ImageFont
S, F = sys.argv[1], sys.argv[2]; os.makedirs(F, exist_ok=True)
fb = ImageFont.truetype("arial.ttf", 24); fs = ImageFont.truetype("arial.ttf", 19)
INFO = json.load(open(f"{S}/tex/tex_v11_info.json")); TPM = INFO["per_part_texels_per_m_at_1024"]["torso"]
def tpm(r): return round(TPM * r / 1024)
def sheet(name, title, cells, cw, ch, cols):
    rows = (len(cells) + cols - 1) // cols; im = Image.new("RGB", (cw * cols, 44 + rows * (ch + 30)), (25, 25, 28)); d = ImageDraw.Draw(im)
    d.text((10, 10), title, fill=(240, 240, 240), font=fb)
    for i, (path, cap) in enumerate(cells):
        x, y = (i % cols) * cw, 44 + (i // cols) * (ch + 30)
        im.paste(Image.open(path).convert("RGB").resize((cw, ch), Image.LANCZOS), (x, y + 30)); d.text((x + 8, y + 5), cap, fill=(230, 230, 230), font=fs)
    im.save(f"{F}/{name}.jpg", quality=90); print("SHEET", name)
def fog(src, T, out, cap, inset=True):
    b = np.asarray(Image.open(src).convert("RGB")).astype(float); t = np.asarray(Image.open(T).convert("L")).astype(float)[..., None] / 255
    im = Image.fromarray((b * t + np.array([150, 156, 168.]) * (1 - t)).clip(0, 255).astype("uint8")); W, H = im.size
    if inset:
        cx, cy = W // 2, H // 2                                       # every far camera aims at the body
        cr = im.crop((cx - 120, cy - 60, cx + 120, cy + 60)).resize((480, 240), Image.LANCZOS); im.paste(cr, (W - 500, 20))
        ImageDraw.Draw(im).rectangle((W - 500, 20, W - 20, 260), outline=(230, 230, 230), width=2)
    ImageDraw.Draw(im).text((20, 20), cap, fill=(30, 30, 30), font=fb); im.save(out, quality=88); return out
R = f"{S}/texr"; R1 = f"{S}/texr1024"; P = f"{S}/proc"
LAD = [(2048, "2048 source"), (1024, "1024"), (512, "512"), (128, "128 (asked)")]
sheet("v11_close_ladder", "v11 · same close-up of the shell at each texture size (one atlas for the whole body) · texels per metre on the shell",
      [(f"{P}/day_close_proc.jpg", "v10b shader (before)")] + [(f"{R}/day_close_tex{r}.jpg", f"{c}: {tpm(r)} px/m") for r, c in LAD], 540, 600, 5)
sheet("v11_day", "v11 · overcast day, standing · 1024 (top) vs 128 (bottom)",
      [(f"{R}/day_front_tex1024.jpg", "1024 front"), (f"{R}/day_back_tex1024.jpg", "1024 back"), (f"{R}/day_front_tex128.jpg", "128 front"), (f"{R}/day_back_tex128.jpg", "128 back")], 630, 700, 2)
sheet("v11_night", "v11 · night by a campfire (fire is a grey-box stand-in) · 1024 left, 128 right",
      [(f"{R1}/night_fire_tex1024.jpg", "1024, wide"), (f"{R}/night_fire_tex128.jpg", "128, wide"), (f"{R1}/night_fire2_tex1024.jpg", "1024, near"), (f"{R}/night_fire2_tex128.jpg", "128, near")], 800, 562, 2)
D1, D8 = f"{S}/dead1024", f"{S}/dead128"
sheet("v11_dead", "v11 · dead in the snow, raised forearm · shut / fed / gone · 1024 (top) vs 128 (bottom)",
      [(f"{D1}/dead_{s}_close.jpg", f"1024 {s}") for s in ("shut", "fed", "gone")] + [(f"{D8}/dead_{s}_close.jpg", f"128 {s}") for s in ("shut", "fed", "gone")], 560, 630, 3)
fa = fog(f"{R}/far25_tex128.png", f"{R}/far25_tex128_T.png", f"{S}/f_alive128.jpg", "standing, 25 m fog, 128 (inset 4x)")
fb_ = fog(f"{R1}/far25_tex1024.png", f"{R1}/far25_tex1024_T.png", f"{S}/f_alive1024.jpg", "standing, 25 m fog, 1024 (inset 4x)")
fd = fog(f"{D8}/dead_shut_25m.png", f"{D8}/dead_shut_25m_T.png", f"{S}/f_dead128.jpg", "dead shut, 25 m fog, 128")
fg = fog(f"{D8}/dead_gone_25m.png", f"{D8}/dead_gone_25m_T.png", f"{S}/f_gone128.jpg", "dead gone, 25 m fog, 128")
sheet("v11_far25", "v11 · 25 m in fog, eye height 1.6 m, 85 mm lens", [(fa, "alive 128"), (fb_, "alive 1024"), (fd, "dead shut 128"), (fg, "dead gone 128")], 840, 540, 2)
T = f"{S}/tex"
sheet("v11_atlas", "v11 · the atlas (1024 shown): albedo · normal (seams, rivets, dents) · roughness · metallic · baked AO",
      [(f"{T}/stoker_v11_{k}_1024.png", k) for k in ("albedo", "normal", "rough", "metal", "ao")], 400, 400, 5)
