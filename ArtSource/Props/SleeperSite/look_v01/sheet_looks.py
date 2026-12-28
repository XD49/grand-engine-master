# python sheet_looks.py <stills> <out.jpg>
import sys, os; sys.argv, A = [sys.argv[0]], sys.argv[1:]; from PIL import Image, ImageDraw, ImageFont
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/"+("arialbd.ttf" if b else "arial.ttf"), s); W, G = 900, 14; s = Image.new("RGB", (W*3+G*2, 2420), (22, 24, 27)); d = ImageDraw.Draw(s); FG, AMB, DIM = (232, 232, 228), (240, 176, 84), (165, 170, 176)
T = dict(A=("A   THE OX", "Asleep 3.6 m high, on its feet 5.8 m. Core 1.3 m over the snow.", ["Seen from the front it is a dark heap; closest to today's stand-in.", "Its head hangs over the core, so a high camera may not see the glow.", "Four heavy legs are slow. It would push and stamp, not cut."], "The machines were beasts of burden before they were an army."),
 B=("B   THE SITTER", "Asleep 4.0 m high, on its feet 6.6 m. Core 1.9 m over the snow.", ["It gives the Watcher's shape away long before he may see it.", "Walking on two legs in snow is the hardest to animate.", "A man of steel with a light in his chest is a well-known picture.", "The core is as high as his head: he must reach up."], "The Watcher is not alone: they were made in its image."),
 C=("C   THE SAW", "Asleep 4.3 m high, on its feet 6.0 m. Core 1.6 m over the snow.", ["From far it may look like an old mill wheel, not like a machine that sleeps.", "It is the widest, 5.8 m, so it needs the most ice and the most room.", "The teeth are cartoon-like if they are made too big."], "The raiders' saw was a tool first: these machines cut the forest down."))
for i, (k, (t, z, cons, w)) in enumerate(T.items()):
    x = i*(W+G); im = lambda n, h: s.paste(Image.open(f"{A[0]}/look_{k}_{n}.png").convert("RGB").resize((W, h), Image.LANCZOS), (x, y)); tag = lambda q: (d.rectangle((x+10, y+10, x+26+d.textlength(q, font=F(22, True)), y+44), fill=(12, 13, 15)), d.text((x+18, y+14), q, font=F(22, True), fill=FG))
    d.text((x+16, 14), t, font=F(40, True), fill=FG); d.text((x+16, 64), z, font=F(24), fill=DIM); y = 106; im("sleep", 750); tag("Asleep, half thawed"); y += 760; im("30", 450); tag("From 30 m in day fog, picture enlarged 2.5 times"); y += 460; im("up", 750); tag("If it ever wakes: on its feet, a man for scale"); y += 768
    def para(q, y, c=FG):
        cur = ""
        for v in q.split()+[None]:
            if v is None or d.textlength(cur+" "+v, font=F(24)) > W-36: d.text((x+16, y), cur.strip(), font=F(24), fill=c); y += 31; cur = v or ""
            else: cur += " "+v
        return y+4
    d.text((x+16, y), "Cons", font=F(25, True), fill=AMB); y += 34
    for q in cons: y = para(q, y)
    d.text((x+16, 2300), "What it says about the world", font=F(25, True), fill=AMB); para(w, 2334)
d.text((16, 2388), "Concept block-outs drawn in Blender, not the game and not finished models.", font=F(19), fill=DIM); os.makedirs(os.path.dirname(A[1]), exist_ok=True); s.save(A[1], quality=90)
