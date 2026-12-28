# python sheet_knocker.py <stills> <out.jpg>
import sys, os; A = sys.argv[1:]; from PIL import Image, ImageDraw, ImageFont
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/"+("arialbd.ttf" if b else "arial.ttf"), s); W, G = 900, 14; FG, AMB, DIM = (232, 232, 228), (240, 176, 84), (165, 170, 176); s = Image.new("RGB", (W*3+G*2, 5100), (22, 24, 27)); d = ImageDraw.Draw(s)
def pic(f, x, y, w, h, q=None, crop=None):
    im = Image.open(f).convert("RGB"); im = im.crop(crop) if crop else im; k = max(w/im.width, h/im.height); im = im.resize((round(im.width*k), round(im.height*k)), Image.LANCZOS); l, t = (im.width-w)//2, (im.height-h)//2; s.paste(im.crop((l, t, l+w, t+h)), (x, y))
    if q: d.rectangle((x+10, y+10, x+26+d.textlength(q, font=F(22, True)), y+44), fill=(12, 13, 15)); d.text((x+18, y+14), q, font=F(22, True), fill=FG)
def para(q, x, y, w, c=FG):
    cur = ""
    for v in q.split()+[None]:
        if v is None or d.textlength(cur+" "+v, font=F(24)) > w: d.text((x, y), cur.strip(), font=F(24), fill=c); y += 31; cur = v or ""
        else: cur += " "+v
    return y+5
T = dict(A=("A   DOWN ON ITS HAMMER", "Kneels. 2.5 m high, 5.0 m wide. Core 1.4 m over the snow.", ["From far it is a low heap, like a rock.", "It looks beaten, not dangerous. It promises the least of a fight.", "Its back can be stood on, 2.5 m up."]),
 B=("B   STOPPED IN ITS CHARGE", "Runs. 2.7 m high, 4.7 m wide. Core 1.7 m over the snow.", ["The longest, 6.4 m, so it needs the most ice and level ground.", "The core is at the height of his face, so he reaches up.", "In the ice the run hardly shows. It reads as a heap with a box."]),
 C=("C   HAMMER STILL RAISED   (my pick)", "Buried to the chest. 4.3 m high, 5.2 m wide. Core 1.1 m over the snow.", ["Its legs are under the snow, so he does not see how big it is.", "An arm out of the ground is a picture other games use too.", "The hammer over him never falls. It may feel like a trick.", "Its back is the lowest, 1.8 m: the easiest to stand on and shoot from."]))
d.text((16, 14), "ART-SLEEPER-KNOCKER-1   The Knocker (the charger) as the first sleeper", font=F(40, True), fill=FG); d.text((16, 66), "Concept block-outs drawn in Blender. Not the game, not finished models. The flame and the ice are stand-ins.", font=F(24), fill=DIM)
for i, (k, (t, z, cons)) in enumerate(T.items()):
    x = i*(W+G); y = 122; d.text((x+16, y), t, font=F(36, True), fill=AMB if k == "C" else FG); d.text((x+16, y+46), z, font=F(24), fill=DIM); y += 88; d.text((x+16, y), "Weak points", font=F(25, True), fill=AMB); y += 34
    for q in cons: y = para(q, x+16, y, W-36)
    y = 440
    for n, h, q in (("whole", 700, "Frozen: what shows through"), ("half", 700, "Half thawed"), ("take", 700, "Ice gone: the core sits in its open neck"), ("back", 600, "Half thawed, from behind"), ("30w", 420, "Whole ice, from 30 m in day fog, enlarged 2.5 times"), ("30", 420, "Half thawed, from 30 m in day fog, enlarged 2.5 times")): pic(f"{A[0]}/{k}_{n}.png", x, y, W, h, q); y += h+10
y += 14; d.text((16, y), "The same machine on its feet, and which Knocker this is", font=F(36, True), fill=FG); y += 56
pic(f"{A[0]}/up.png", 0, y, 1500, 800, "Left: him, 1.8 m. Middle: the Knocker, 5.3 m, lid shut. Right: the charger he has played against, a grey box today"); H = os.path.dirname(os.path.abspath(__file__))+"/../../../.."
pic(H+"/reports/explore/enemies/en_v02_01_lineup.png", 1514, y, 500, 800, "Drawn 6 December", (606, 696, 736, 904)); x = 2034; pic(H+"/reports/explore/world/frontier_v01/02_outpost.jpg", 2034, y+500, 680, 300, "The metal look to reach")
for q in ("I used the grey Knocker of 6 December (second line-up). No head, a barrel of lapped plates, one long hammer arm, about 5 m high. That sheet says: rough, nothing locked.", "The red one with spikes was dropped by the director on 6 December, so I did not use it.", "New: the lid on its neck opens, and the core sits inside.", "The charger he has fought is a grey box: 3 m long, on four legs. The two bodies do not match yet.", "That charger can be hurt when the vent on its front glows. If the vent becomes this neck, the sleeper shows him where to shoot later."): y = para(q, x, y, W*3+G*2-x-20)+12
s = s.crop((0, 0, s.width, 4970)); os.makedirs(os.path.dirname(A[1]), exist_ok=True); s.save(A[1], quality=88); print(s.size)
