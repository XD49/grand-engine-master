# python sheet_mast2.py <render folder> <out folder>
import sys; from PIL import Image, ImageDraw, ImageFont; R, O = sys.argv[1:3]; f = ImageFont.truetype("arial.ttf", 22); o = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def sheet(rows, name, w, h):
    n = max(len(r) for r in rows); W = Image.new("RGB", (n*w, len(rows)*h)); d = ImageDraw.Draw(W)
    for j, r in enumerate(rows):
        for i, (p, box, t) in enumerate(r): im = o(p); im = im.crop(box) if box else im; W.paste(im.resize((w, h), Image.LANCZOS if not box else Image.BICUBIC), (i*w, j*h)); d.rectangle((i*w, j*h, i*w+d.textlength(t, font=f)+14, j*h+30), fill=(0, 0, 0)); d.text((i*w+7, j*h+3), t, font=f, fill=(255, 255, 255))
    W.save(f"{O}/{name}.jpg", quality=92)
K = [("B", "today, 10 m"), ("T", "tall, 16 m"), ("C", "10 m + cloth"), ("TC", "16 m + cloth")]; b = lambda y: (840, y, 1080, y+135)
sheet([[(f"{k}_close", (440, 60, 1720, 780), t+", clear air") for k, t in K], [(f"d300_{k}", b(420), t+", 300 m, 4x") for k, t in K], [(f"d400_{k}", b(440), t+", 400 m, 4x") for k, t in K], [(f"h346_{k}", b(420), t+", snow hill behind, 346 m, 4x") for k, t in K]], "looks", 960, 540)
sheet([[("d300_B", None, "today, 300 m, whole screen"), ("d300_TC", None, "16 m + cloth, 300 m, whole screen")], [("d400_B", None, "today, 400 m, whole screen"), ("d400_TC", None, "16 m + cloth, 400 m, whole screen")]], "whole", 1920, 1080)
sheet([[("d300_trail", None, "trail, 300 m, whole screen"), ("d400_trail", None, "trail, 400 m, whole screen")], [("d300_trail", (780, 440, 1100, 620), "trail, 300 m, 3x"), ("plates_close", None, "plates close, clear air")]], "trail", 960, 540)
sheet([[(f"f210_{k}_{x}", (860, 400, 1100, 535), t+", 210 m, "+("near" if not x else "far")+" model, 4x") for k, t in K] for x in (0, 1)], "far", 960, 540)
sheet([[("d300_B", b(420), "no lamp, 300 m, 4x"), ("d300_lamp", b(420), "weak day lamp, 300 m, 4x"), ("d400_lamp", b(440), "weak day lamp, 400 m, 4x")]], "lamp", 960, 540)
