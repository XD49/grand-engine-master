# python -B card.py <folder of the renders>: the three card pictures of ART-BLOCKS-2. Writing on them is for the reader; nothing in the world carries words
import sys, json, os; from PIL import Image, ImageDraw, ImageFont
S, O = sys.argv[1], os.path.dirname(os.path.abspath(__file__))+"/../../../../reports/art/art-blocks-2"; R1 = O+"/../art-blocks-1"; os.makedirs(O, exist_ok=True)
F = lambda n, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", n); INK, PALE = (32, 34, 38), (246, 246, 246)
def tx(d, x, y, t, n, b=False, c=INK, a="mm"): d.text((x, y), t, font=F(n, b), fill=c, anchor=a, stroke_width=4, stroke_fill=PALE if c == INK else INK)
YES = "The yes was for 23 x 22 m (dashed line)"
im = Image.open(S+"/two_day.png").convert("RGB"); W, H = im.size; d = ImageDraw.Draw(im); L = json.load(open(S+"/two_day.json"))
for o in L:
    P = lambda k: [(x*W, y*H) for x, y in o[k]]; q = P("old")
    for (x0, y0), (x1, y1) in zip(q, q[1:]+q[:1]):
        n = 26
        for i in range(0, n, 2): d.line([(x0+(x1-x0)*i/n, y0+(y1-y0)*i/n), (x0+(x1-x0)*(i+1)/n, y0+(y1-y0)*(i+1)/n)], fill=(255, 255, 255), width=7)
    m = P("men")
    for a, b in ((0, 1), (2, 3)): x, y = (m[a][0]+m[b][0])/2, (m[a][1]+m[b][1])/2; d.ellipse((x-46, y-46, x+46, y+46), outline=(255, 214, 64), width=6)
    x, y = m[2]; tx(d, x-60, y, "Man, 1.8 m", 36, a="rm")
    w = P("own"); x = (w[0][0]+w[1][0])/2; big = o["pitch"] == 10; tx(d, x, H-150, ("33 x 34 m: 2 m to walk" if big else "27 x 28 m: 1 m to walk"), 58, True); tx(d, x, H-85, ("The Lead's pick. " if big else "")+YES, 34)
tx(d, W/2, 60, "Seen from above with parts left off: the roofs, everything above 4 m, the rail and the hook. The fog is thinned.", 40); im.resize((2400, 1350), Image.LANCZOS).save(O+"/card_2_sizes_from_above.jpg", quality=90)
for t in ("day", "night"):
    out = Image.new("RGB", (1920, 2*1080+2*110+10), PALE); d = ImageDraw.Draw(out); y = 0
    for n, a in (("Aeye", "33 x 34 m: 2 m to walk (the Lead's pick)"), ("Aeye8", "27 x 28 m: 1 m to walk")): d.text((40, y+18), a, font=F(42, True), fill=INK); d.text((40, y+70), "The pouring room at eye height. The yes was for 23 x 22 m.", font=F(28), fill=INK); out.paste(Image.open(f"{S}/{n}_{t}.png").convert("RGB"), (0, y+110)); y += 1080+120
    out.save(f"{O}/card_3_inside_{t}.jpg", quality=88)
cells = [("1. Machine blocks: poured", R1+"/blocks_poured.jpg"), ("1. Rebel blocks: bolted", R1+"/blocks_bolted.jpg"), ("2. What poured blocks make when they join", R1+"/blocks_joined.jpg"), ("2. The machine wall (the older one, with 7 m bays)", R1+"/wall_day.jpg"), ("2. The rebel post", R1+"/post_day.jpg"), ("2. The daughter, 33 x 34 m (the yes was for 23 x 22 m)", S+"/Aair_day.png")]
w, h, g, t_ = 1280, 720, 24, 64; out = Image.new("RGB", (2*w+3*g, 3*(h+t_)+4*g), PALE); d = ImageDraw.Draw(out)
for i, (t, p) in enumerate(cells): x, y = g+(i % 2)*(w+g), g+i//2*(h+t_+g); d.text((x+4, y+10), t, font=F(38, True), fill=INK); out.paste(Image.open(p).convert("RGB").resize((w, h), Image.LANCZOS), (x, y+t_))
out.save(O+"/card_1_blocks_and_combinations.jpg", quality=90)
for n in ("Aair_day", "Aair8_day", "Bair_day", "Adoor_day"): Image.open(f"{S}/{n}.png").convert("RGB").save(f"{O}/{dict(Aair_day='daughter_33x34_day', Aair8_day='daughter_27x28_day', Bair_day='daughter_b_day', Adoor_day='door_square_day')[n]}.jpg", quality=88)
