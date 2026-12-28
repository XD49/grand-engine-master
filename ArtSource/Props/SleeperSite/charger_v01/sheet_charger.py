# python sheet_charger.py <stills> <out.jpg>
import sys, os; A = sys.argv[1:]; from PIL import Image, ImageDraw, ImageFont
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/"+("arialbd.ttf" if b else "arial.ttf"), s); W, G = 900, 14; FG, AMB, DIM = (232, 232, 228), (240, 176, 84), (165, 170, 176); s = Image.new("RGB", (W*3+G*2, 8000), (22, 24, 27)); d = ImageDraw.Draw(s)
def pic(f, x, y, w, h, q=None):
    im = Image.open(f"{A[0]}/{f}.png").convert("RGB"); k = max(w/im.width, h/im.height); im = im.resize((round(im.width*k), round(im.height*k)), Image.LANCZOS); l, t = (im.width-w)//2, (im.height-h)//2; s.paste(im.crop((l, t, l+w, t+h)), (x, y))
    if q: d.rectangle((x+10, y+10, x+26+d.textlength(q, font=F(22, True)), y+44), fill=(12, 13, 15)); d.text((x+18, y+14), q, font=F(22, True), fill=FG)
def para(q, x, y, w, c=FG):
    cur = ""
    for v in q.split()+[None]:
        if v is None or d.textlength(cur+" "+v, font=F(24)) > w: d.text((x, y), cur.strip(), font=F(24), fill=c); y += 31; cur = v or ""
        else: cur += " "+v
    return y+5
T = dict(A=("A   IT LAY DOWN", "Legs folded. 1.9 m high. Core 1.1 m over the snow.", ["The lowest one. The easiest one to climb and shoot from.", "In whole ice it is a plain dome. One foot and the glowing vent show."]),
 B=("B   IT WAS CLIMBING OUT", "Tail in the snow, one leg up. 2.0 m high. Core 1.5 m.", ["The core looks up. From close in front, the ram plate is in his way.", "He reaches over the plate for the core, about 0.9 m."]),
 C=("C   IT FELL ON ITS SIDE", "Legs stiff in the air. 2.3 m high. Core 1.1 m.", ["The vent lies on its side, so it is less clear where its front is.", "In whole ice it is the most like a box."]))
d.text((16, 14), "ART-SLEEPER-CHARGER-1   The charger of the first raid, frozen in three ways", font=F(40, True), fill=FG); d.text((16, 66), "Concept block-outs drawn in Blender. Not the game, not finished models. The flame, the ice and the man are stand-ins.", font=F(24), fill=DIM)
for i, (k, (t, z, cons)) in enumerate(T.items()):
    x = i*(W+G); y = 116; d.text((x+16, y), t, font=F(36, True), fill=FG); d.text((x+16, y+46), z, font=F(24), fill=DIM); y += 86; d.text((x+16, y), "Weak points", font=F(25, True), fill=AMB); y += 34
    for q in cons: y = para(q, x+16, y, W-36)
    y = 390
    for n, h, q in (("whole", 640, "Frozen: what shows through"), ("half", 640, "Half thawed"), ("take", 700, "Ice gone: the core sits behind the vent"), ("back", 560, "Half thawed, from behind"), ("night", 600, "Whole ice, at night, by his fire"), ("30n", 420, "First sight, no fire: whole ice, 30 m, day fog, enlarged"), ("30w", 420, "The same with his fire lit"), ("wside", 560, "Whole ice, from the side"), ("wback", 560, "Whole ice, from behind")): pic(f"{k}_{n}", x, y, W, h, q); y += h+10
y += 14; d.text((16, y), "The same machine awake, beside the one he fought", font=F(36, True), fill=FG); y += 54
pic("up", 0, y, 1420, 800, "Left: him, 1.8 m. Middle: the new skin. Right: the grey box, my drawing of it"); pic("up_back", 1434, y, 700, 800, "From behind"); x = 2160
for q in ("The body and the places of the legs and the vent come from the grey box. In all, the new one is 0.2 m higher, 0.2 m wider and 0.3 m longer.", "The grey box here has rivets, worn metal and a square vent. In the game it is plain grey with a rounded vent.", "New: plates, cables, a knee in each leg, and a toothed ring round the vent.", "He shoots the vent when it glows. The core sits behind that same vent.", "So the sleeper shows him where to shoot. The new vent is 0.6 m high, the old one 0.36 m: an easier target."): y = para(q, x, y, W*3+G*2-x-20)+14
s = s.crop((0, 0, s.width, y+560)); os.makedirs(os.path.dirname(A[1]), exist_ok=True); s.save(A[1], quality=88); print(s.size)
