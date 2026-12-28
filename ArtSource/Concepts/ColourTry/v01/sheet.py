# python sheet.py <folder with the stills> <out.jpg>
import sys; from PIL import Image, ImageDraw, ImageFont; from dirs import D
S, O = sys.argv[1:]; W, H, G, T, L = 1200, 675, 14, 190, 0; F = lambda n, b=False: ImageFont.truetype("C:/Windows/Fonts/"+("segoeuib.ttf" if b else "segoeui.ttf"), n)
N = dict(A=("A   Unit marks", ("army red", "brass", "ice blue")), B=("B   Warning marks", ("warning yellow", "teal", "blood red")), C=("C   Field paint", ("field green", "rescue orange", "violet")))
im = Image.new("RGB", (W*3+G*4, T+(H+G)*3+450+G), (22, 24, 27)); d = ImageDraw.Draw(im)
for i, q in enumerate("ABC"):
    x = G+i*(W+G); d.text((x+4, 18), N[q][0], font=F(54, True), fill=(235, 235, 235))
    for k, (g, w) in enumerate(zip(("human", "loot", "machine"), N[q][1])): a = x+4+k*395; d.rectangle((a, 106, a+58, 164), fill=D[q][g]); d.text((a+70, 100), {"human": "human-made", "loot": "loot", "machine": "machine"}[g], font=F(28, True), fill=(225, 225, 225)); d.text((a+70, 133), w, font=F(27), fill=(170, 174, 180))
    for j, v in enumerate(("day", "night", "machine")): im.paste(Image.open(f"{S}/{q}_{v}.png").convert("RGB").resize((W, H), Image.LANCZOS), (x, T+j*(H+G)))
for i, q in enumerate("ABC"): im.paste(Image.open(f"{S}/{q}_ore.png").convert("RGB").resize((W, 450), Image.LANCZOS), (G+i*(W+G), T+3*(H+G)))
im.save(O, quality=90); print(im.size)
