# python sheet_mast3.py <render folder> <out folder>
import sys; from PIL import Image, ImageDraw, ImageFont; R, O = sys.argv[1:3]; f = ImageFont.truetype("arial.ttf", 22); o = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def sheet(rows, name, w, h):
    W = Image.new("RGB", (max(len(r) for r in rows)*w, len(rows)*h)); d = ImageDraw.Draw(W)
    for j, r in enumerate(rows):
        for i, (p, box, t) in enumerate(r): im = o(p); im = im.crop(box) if box else im; W.paste(im.resize((w, h), Image.BICUBIC if box else Image.LANCZOS), (i*w, j*h)); d.rectangle((i*w, j*h, i*w+d.textlength(t, font=f)+14, j*h+30), fill=(0, 0, 0)); d.text((i*w+7, j*h+3), t, font=f, fill=(255, 255, 255))
    W.save(f"{O}/{name}.jpg", quality=92)
K = [("TC", "one cloth (now)"), ("X", "two crossed cloths"), ("W", "wound sheet")]; Y = (0, 45, 90, 135)
sheet([[(f"{k}_{y}_close", (440, 60, 1720, 780), f"{t}, turned {y}, clear air") for y in Y] for k, t in K], "close", 800, 450)
sheet([[(f"d{d}_{k}_{y}", (840, z, 1080, z+135), f"{t}, turned {y}, {d} m, 3x") for y in Y] for d, z in ((300, 420), (400, 440)) for k, t in K], "fog", 720, 405)
sheet([[("d300_TC_90", None, "one cloth, seen from its end, 300 m, whole screen"), ("d300_X_90", None, "two crossed cloths, same view, whole screen")]], "whole", 1920, 1080)
sheet([[(f"f210_X_{y}_{x}", (840, 430, 1080, 565), f"turned {y}, 210 m, {'far' if x else 'near'} model, 3x") for y in Y] for x in (0, 1)], "far", 720, 405)
