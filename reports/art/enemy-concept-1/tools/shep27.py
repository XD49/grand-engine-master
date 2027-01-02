"""SHEPHERD-27 sheet: the work light simulated as a hanging thing (play model v13c).
  python shep27.py <stills dir> <approved 24h front png> <out.jpg>"""
import sys
from PIL import Image, ImageDraw
src = open(__file__.replace('shep27.py', 'shep26b.py'), encoding='utf-8').read(); src = src[:src.index("rd = lambda fn")]; sys.argv = [sys.argv[0], sys.argv[1], sys.argv[3], sys.argv[2]]; exec(src)
REF = sys.argv[3]; rd = lambda fn: [l.strip() for l in open(fn, encoding='utf-8') if l.strip()]
def two(a, b, la, lb):
    w = W // 2; im = Image.new('RGB', (W, w), (203, 207, 214)); d = ImageDraw.Draw(im)
    for i, (fn, lab, box) in enumerate(((a, la, (130, 60, 880, 810)), (b, lb, (150, 110, 740, 700)))):
        im.paste(Image.open(fn).convert('RGB').crop(box).resize((w, w)), (i * w, 0)); tw = d.textlength(lab, font=F(30, True)); d.rectangle((i * w, 0, i * w + tw + 24, 50), fill=DARK if i else (30, 120, 60)); d.text((i * w + 12, 8), lab, font=F(30, True), fill=(255, 255, 255))
    d.line((w, 0, w, w), fill=(20, 20, 20), width=3); return im
stack([head('SHEPHERD-27: play model v13c. The lamp hangs in front again'), head('WEAK POINTS FIRST', RED), text_block(rd(__file__.replace('shep27.py', 'weak27.txt')), F(31)),
       head('WALK, FRONT: approved 24h beside v13c'), two(REF, D + '/wf_0402.png', 'APPROVED 24h', 'v13c, LAMP 25 cm INWARD')], OUT.replace('.jpg', 'a.jpg'))
stack([head('WALK TO PLANT: the arm lifts, the lamp is carried round'), row([('g_0640.png', '1 HANGS', DARK), ('g_0665.png', '2 ARM LIFTS', DARK), ('g_0680.png', '3 STAFF UP', DARK)], box=(100, 0, 800, 700)), row([('g_0695.png', '4 SWINGS ROUND', DARK), ('g_0711.png', '5 HIT, ON THE SHOULDER', RED)], box=(100, 0, 800, 700)),
       head('ATTACKS FROM THE FRONT, player eye height: is the lamp a target?'), row([('af_0711.png', 'PLANT HIT', RED), ('af_0730.png', 'KNOCKED UP', DARK), ('af_0790.png', 'DROP LOOP', DARK)], box=(120, 60, 720, 660)), row([('af_0920.png', 'CHARGE HOLD', DARK), ('af_0957.png', 'CHARGED HIT', RED)], box=(120, 60, 720, 660))], OUT.replace('.jpg', 'b.jpg'))
