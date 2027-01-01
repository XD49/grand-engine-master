# BODY-OWN-1 body-shape sliders v2 sheet (no stacking: each number is each bone's final size; chest grows round fixed shoulder joints).
#   python sheet_sliders2.py <slider_test2 render folder> <out folder>
import sys, textwrap
from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1], sys.argv[2]; F = lambda s: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", s); L = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
V = {0: (".92", ".95", "1.05", "1.08"), 1: (".80", ".85", "1.20", "1.25"), 2: (".82", ".88", "1.15", "1.22"), 3: (".80", ".88", "1.18", "1.28"), 4: (".82", ".88", "1.18", "1.28")}
S = [(0, "HEIGHT", "spine + neck + thigh + shin length", ".92 - 1.08 (Coder 5 starts .95 - 1.05)", ["t"], "1.69 / 1.73 / 1.79 / 1.86 / 1.90 m (top of head)"),
     (1, "SHOULDERS", "collar bone length", ".80 - 1.25", ["t", "front"], ""),
     (2, "CHEST + WAIST", "spine girth, waist 80%; shoulder joints stay put", ".82 - 1.22", ["side", "front"], "reads from the side; front width is held by the fixed shoulder joints"),
     (3, "ARMS", "upper + lower arm girth", ".80 - 1.18", ["arm", "wrist"], "above 1.18 the sleeve cuff swells past the glove"),
     (4, "LEGS", "thigh + shin girth", ".82 - 1.18", ["front", "side"], "above 1.18 the thighs bulge out past the hips")]
tw = 260; rows = sum(len(s[4]) for s in S); H = 190 + rows * (tw + 8) + len(S) * 60; im = Image.new("RGB", (460 + 5 * tw, H), (26, 27, 30)); d = ImageDraw.Draw(im)
d.text((20, 16), "BODY SHAPE v2: five bone-scale sliders, NO stacking", font=F(46), fill=(240, 240, 240))
d.text((20, 80), "a number = each bone's final size (children do not inherit scale).  columns: low end | near low | base | near high | high end", font=F(24), fill=(190, 190, 190))
d.text((20, 118), "green = range I would allow.  Only Mixamo bones are scaled; no helper bones, no blend shapes.", font=F(24), fill=(190, 190, 190)); y = 180
for i, n, how, allow, shots, note in S:
    d.text((20, y), n, font=F(36), fill=(240, 240, 240)); d.text((20, y + 50), how, font=F(20), fill=(190, 190, 190)); d.text((20, y + 86), "allow " + allow, font=F(22), fill=(140, 230, 140))
    if note:
        for k, line in enumerate(textwrap.wrap(note, 36)): d.text((20, y + 124 + k * 26), line, font=F(18), fill=(255, 210, 120))
    for sh in shots:
        keys = [f"s{i}_0_{sh}", f"s{i}_1_{sh}", f"s{i}_b_{sh}" if sh != "t" else "base_t", f"s{i}_2_{sh}", f"s{i}_3_{sh}"]; labs = [V[i][0], V[i][1], "1.0", V[i][2], V[i][3]]
        for k, (kk, lb) in enumerate(zip(keys, labs)):
            t = L(kk); t = t.crop(((t.width - t.height * 420 // 640) // 2, 0, (t.width + t.height * 420 // 640) // 2, t.height)) if sh == "t" else t
            im.paste(t.resize((tw, tw)), (440 + k * tw, y)); d.text((446 + k * tw, y + 6), lb, font=F(22), fill=(20, 20, 20))
        y += tw + 8
    y += 60
im.save(f"{O}/BODY_SHAPE_sliders_v2.jpg", quality=88); print("SHEET", im.size)
