"""SHEPHERD-24 sheet: python shep24.py <stills_dir> <out.jpg> (writes <out>a.jpg and <out>b.jpg) <weak file>     stills: b_<view>.png (SHEPHERD-21) and a_<view>.png (SHEPHERD-24)"""
import sys, os, textwrap
from PIL import Image, ImageDraw
from sheets import F
D, OUT, WEAK = sys.argv[1:4]; W = 1920; rows = []
def head(t, col=(28, 28, 32)):
    im = Image.new('RGB', (W, 64), col); ImageDraw.Draw(im).text((16, 12), t, font=F(34, True), fill=(255, 255, 255)); return im
def text(lines, size=28):
    ls = [l2 for l in lines for l2 in textwrap.wrap(l, 118, subsequent_indent='    ')]; im = Image.new('RGB', (W, len(ls) * (size + 12) + 28), (240, 240, 243)); d = ImageDraw.Draw(im)
    for i, l in enumerate(ls): d.text((16, 14 + i * (size + 12)), l, font=F(size), fill=(20, 20, 24))
    return im
def pair(v, cap, crop=None):
    im = Image.new('RGB', (W, W // 2), (0, 0, 0)); d = ImageDraw.Draw(im)
    for i, (p, lab, col) in enumerate((('b', 'BEFORE (SHEPHERD-21)', (90, 90, 96)), ('a', 'AFTER (SHEPHERD-24)', (30, 120, 60)))):
        s = Image.open(os.path.join(D, '%s_%s.png' % (p, v))).convert('RGB')
        if crop: s = s.crop(crop)
        im.paste(s.resize((W // 2 - 4, W // 2)), (i * (W // 2 + 2) + (0 if i == 0 else 2), 0)); x = i * W // 2 + 8; t = lab + ('   ' + cap if i == 0 else ''); w = d.textlength(t, font=F(28, True)); d.rectangle([x, 8, x + w + 16, 48], fill=col); d.text((x + 8, 11), t, font=F(28, True), fill=(255, 255, 255))
    return im
rows += [head('SHEPHERD-24   CRANE: REAL DETAIL on the bone white plates (stills, on v11b)'), head('WEAK POINTS FIRST', (190, 30, 30)), text(open(WEAK, encoding='utf-8').read().strip().split('\n'))]
for v, cap in (('tq', '3/4 front'), ('front', 'front'), ('side', 'side'), ('back', 'back')): rows.append(pair(v, cap, (120, 80, 920, 880)))
rows += [head('AT 20 m IN THE FOG'), pair('far', '20 m', (250, 100, 850, 700)), head('CLOSE: two plates, the head, the cloth'), pair('hip', 'hip guard'), pair('backp', 'back plate'), pair('head', 'head'), pair('cloth', 'chest strip -> cloth')]
rows += [head('WHAT CHANGED'), text(['1. The noise texture is gone. New painted sheet T_Crane_Armour_24.png (512 px, 15 tiles): plain bone white, panel lines, bolts, chips only on edges and round bolts, frost only on faces that look up.',
    '2. Layers: three overlapping lames on each hip guard and on the back, two on the apron under the chest, four ribs on the shoulder disc. All are parts of the same eight shoot-off plates.',
    '3. The head uses the new sheet. No new shapes on it.',
    '4. The chest strip was the part "Rags": five tapered steel bars hanging from the chest since v01, meant as rags. Now two torn cloths on a rail, with the cloth picture and cut-out edge of ART-CLOTH-2 (crash site cloth).',
    'Triangles: v11b 10,170 -> with the SHEPHERD-21 pass 12,360 -> now 12,584. The hoist cable is unchanged.'])]
cut = [i for i, r in enumerate(rows) if r.size[1] == 64][3]                      # the second file starts at 'CLOSE'
for part, rs in (('a', rows[:cut]), ('b', [head('SHEPHERD-24, page 2: CLOSE-UPS')] + rows[cut:])):
    H = sum(r.size[1] for r in rs); im = Image.new('RGB', (W, H)); y = 0
    for r in rs: im.paste(r, (0, y)); y += r.size[1]
    o = OUT.replace('.jpg', '%s.jpg' % part); im.save(o, quality=86); print('sheet', o, im.size)
