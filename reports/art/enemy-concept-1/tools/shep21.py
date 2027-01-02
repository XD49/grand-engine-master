"""SHEPHERD-21: one picture of the armour + head + lamp pass: weak points, before | after per view, the lamp lit and dead, plates shot off.
  python shep21.py <stills_dir> <out.jpg> <tris_before> <tris_after> [weak points text file]      (stills b_ = before, a_ = after, d_ = lamp dead, o_ = plates off; armour21.py)"""
import sys, os
from PIL import Image, ImageDraw
from sheets import F
D, OUT, T0, T1 = sys.argv[1:5]; WEAK = [l.strip() for l in open(sys.argv[5], encoding='utf-8') if l.strip()] if len(sys.argv) > 5 else []
DK, RED_, BG, WID = (30, 32, 36), (190, 30, 30), (236, 238, 242), 1920; HW = (WID - 6) // 2
def tag(im, t, col, sz=30):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((0, 0, w + 22, sz * 1.4), fill=col); d.text((11, sz * 0.14), t, font=f, fill=(255, 255, 255)); return im
def pic(n, t, col, w=HW): im = Image.open(os.path.join(D, n + '.png')).convert('RGB'); return tag(im.resize((w, int(im.height * w / im.width)), Image.LANCZOS), t, col)
def rowof(ims, gap=6):
    r = Image.new('RGB', (WID, max(i.height for i in ims)), BG); x = 0
    for i in ims: r.paste(i, (x, 0)); x += i.width + gap
    return r
def head(t, col=DK): im = Image.new('RGB', (WID, 64), col); ImageDraw.Draw(im).text((16, 10), t, font=F(36, True), fill=(255, 255, 255)); return im
def text(lines, sz=30, pad=16):
    f = F(sz); d0 = ImageDraw.Draw(Image.new('RGB', (4, 4))); out = []
    for l in lines:
        cur = ''
        for wd in l.split(' '):
            if d0.textlength(cur + ' ' + wd, font=f) > WID - 2 * pad and cur: out.append(cur); cur = '    ' + wd
            else: cur = (cur + ' ' + wd) if cur else wd
        out.append(cur)
    im = Image.new('RGB', (WID, int(len(out) * sz * 1.38 + pad)), BG); d = ImageDraw.Draw(im)
    for i, l in enumerate(out): d.text((pad, i * sz * 1.38 + pad / 2), l, font=f, fill=DK)
    return im
parts = [head('SHEPHERD-21   CRANE: ARMOUR + HEAD + LAMP (stills first)   %s > %s triangles' % (T0, T1))]
if WEAK: parts += [head('WEAK POINTS FIRST', RED_), text(WEAK)]
for n, t in (('core', 'THE CORE AREA: the four body plates now close round it'), ('tq', 'THREE-QUARTER'), ('front', 'FRONT'), ('side', 'SIDE'), ('head', 'THE HEAD: sensor slit, brow, jaw, cheek vents, bolted cover, hinge'), ('lamp', 'THE LAMP: a crane work light, a part to shoot')):
    parts += [head(t), rowof([pic('b_' + n, 'BEFORE', DK), pic('a_' + n, 'AFTER', RED_)])]
w3 = (WID - 12) // 3
parts += [head('LAMP SHOT OUT  |  PLATES SHOT OFF (front, left flank, hood): the frame and core as before'), rowof([pic('d_lamp', 'Lamp_Lens dead', DK, w3), pic('o_tq', 'three plates off', DK, w3), pic('o_core', 'core open', DK, w3)])]
H = sum(p.height for p in parts) + 6 * len(parts); sheet = Image.new('RGB', (WID, H), BG); y = 0
for p in parts: sheet.paste(p, (0, y)); y += p.height + 6
sheet.save(OUT, quality=86); print('sheet', OUT, sheet.size)
