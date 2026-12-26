# labels on the pictures from above: python -B sheet.py <render dir> <out dir> <seed ...>
import sys, json; from PIL import Image, ImageDraw, ImageFont, ImageEnhance; import stations as s
src, out = sys.argv[1:3]; F = lambda n, b=True: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", n)
for sd in sys.argv[3:]:
    im = Image.open(f"{src}/{sd}_air_day.png").convert("RGB"); im = ImageEnhance.Contrast(im).enhance(1.25); L = json.load(open(f"{src}/{sd}_air_day.json")); d = ImageDraw.Draw(im); P = {k: (x*im.width, y*im.height) for k, x, y in L}
    r = {}
    for k, v in P.items():
        if k[0] == "P" and "_" in k: a, b = k[1:].split("_"); r.setdefault(int(a), []).append((int(b), v))
    for i, q in r.items():
        q = [v for _, v in sorted(q)]
        for a, b in list(zip(q, q[1:])): d.line([a, b], fill=(20, 110, 200), width=5)
    def tag(p, t, bg, f=F(25), fg=(255, 255, 255)):
        b = d.textbbox(p, t, font=f, anchor="mm"); d.rectangle((b[0]-7, b[1]-5, b[2]+7, b[3]+5), fill=bg); d.text(p, t, font=f, fill=fg, anchor="mm")
    for k in s.FLOW:
        if k in P: tag(P[k], f"{s.FLOW.index(k)+1 if not isinstance(s.FLOW, dict) else s.FLOW[k]} {s.FULL[k]}", (25, 25, 28))
    for k, t in (("rail", "RAIL GATE"), ("main", "MAIN GATE"), ("flap", "LOW FLAP"), ("slag", "SLAG CLIMB"), ("drain", "LOW DRAIN"), ("breach0", "BREACH"), ("breach1", "BREACH"), ("breach2", "BREACH")):
        if "GATE_"+k in P: tag(P["GATE_"+k], t, (190, 80, 10), F(23))
    x, y = P["MAN"]; d.ellipse((x-24, y-24, x+24, y+24), outline=(200, 20, 20), width=4); d.text((x+32, y), "a man, 1.8 m", font=F(26), fill=(200, 20, 20), anchor="lm")
    (x0, y0), (x1, _) = P["BAR0"], P["BAR1"]; y0 += 65*(sd[0] == "F"); d.rectangle((x0, y0-5, x1, y0+5), fill=(20, 20, 20)); [d.rectangle((q-3, y0-16, q+3, y0+16), fill=(20, 20, 20)) for q in (x0, x1)]; d.text(((x0+x1)/2, y0+38), "100 m", font=F(32), fill=(20, 20, 20), anchor="mm")
    d.text((24, 20), f"Fortress from seed {sd[1:]}, uphill is up" if sd[0] == "F" else f"Layout from seed {sd}" if sd[-1] not in "CD" else f"The same daughter, seed {sd[:-1]}, {dict(C='crippled', D='dead')[sd[-1]]}", font=F(44), fill=(20, 20, 20)); d.text((24, 74), "Numbers = the order the metal moves.  Blue = the way a man walks.  Orange = ways in.", font=F(27, False), fill=(40, 40, 40)); im.save(out+"/"+("fortress_seed"+sd[1:] if sd[0] == "F" else "layout_seed"+sd if sd[-1] not in "CD" else "state_"+dict(C="crippled", D="dead")[sd[-1]])+".jpg", quality=88)
