"""SHEPHERD-26b sheets: (a) the play model v13b with the full-size work light on its new swing, (b) the v12 moves as stills for the Lead's gate.
  python shep26b.py <model stills dir> <moves stills dir> <out prefix>"""
import sys
from PIL import Image, ImageDraw, ImageFont
D, OUT = sys.argv[1], sys.argv[2]
F = lambda s, b=False: ImageFont.truetype('C:/Windows/Fonts/arialbd.ttf' if b else 'C:/Windows/Fonts/arial.ttf', s)
W = 1920; BLUE = (36, 80, 170); DARK = (28, 30, 34); RED = (190, 40, 36)
def wrap(d, t, f, w):
    out = []; line = ''
    for wd in t.split():
        if d.textlength(line + ' ' + wd, font=f) > w and line: out.append(line); line = wd
        else: line = (line + ' ' + wd).strip()
    return out + [line]
def text_block(lines, f, bullet='!', pad=24):
    tmp = ImageDraw.Draw(Image.new('RGB', (10, 10))); rows = []
    for t in lines: rows += [(bullet if i == 0 else '', x) for i, x in enumerate(wrap(tmp, t, f, W - 2 * pad - 40))]
    lh = int(f.size * 1.32); im = Image.new('RGB', (W, lh * len(rows) + 2 * pad), (244, 244, 240)); d = ImageDraw.Draw(im)
    for i, (b, x) in enumerate(rows):
        if b: d.text((pad, pad + i * lh), b, font=f, fill=RED)
        d.text((pad + 40, pad + i * lh), x, font=f, fill=DARK)
    return im
def head(t, col=BLUE):
    im = Image.new('RGB', (W, 84), col); ImageDraw.Draw(im).text((24, 18), t, font=F(40, True), fill=(255, 255, 255)); return im
def row(items, box=(40, 90, 680, 730)):
    n = len(items); w = W // n; im = Image.new('RGB', (W, w), (203, 207, 214)); d = ImageDraw.Draw(im)
    for i, (fn, lab, col) in enumerate(items):
        im.paste(Image.open(D + '/' + fn).convert('RGB').crop(box).resize((w, w)), (i * w, 0)); tw = d.textlength(lab, font=F(28, True)); d.rectangle((i * w, 0, i * w + tw + 24, 46), fill=col); d.text((i * w + 12, 7), lab, font=F(28, True), fill=(255, 255, 255))
        if i: d.line((i * w, 0, i * w, w), fill=(20, 20, 20), width=3)
    return im
def stack(parts, fn):
    im = Image.new('RGB', (W, sum(p.height for p in parts)), (255, 255, 255)); y = 0
    for p in parts: im.paste(p, (0, y)); y += p.height
    im.save(fn, quality=87); print('sheet', fn, im.size)
rd = lambda fn: [l.strip() for l in open(fn, encoding='utf-8') if l.strip()]
stack([head('SHEPHERD-26b: play model v13b. Work light back at full size'), head('WEAK POINTS FIRST', RED), text_block(rd('weak26b.txt'), F(31)),
       head('WALK: the lamp rides on top of the arm, lens ahead and down'), row([('mq_0402.png', 'FRONT RIGHT', DARK), ('mf_0402.png', 'ITS RIGHT', DARK), ('mb_0402.png', 'ITS LEFT', DARK)]),
       head('ATTACKS: it hangs down behind the right shoulder'), row([('mq_0790.png', 'FRONT RIGHT', DARK), ('d_0790.png', 'RIGHT', DARK), ('p_0711.png', 'PLANT HIT', DARK)])], OUT + '_modela.jpg')
stack([head('SHEPHERD-26b: the v12 moves as stills, for the gate'), head('WEAK POINTS FIRST', RED), text_block(rd('weak26m.txt'), F(31)),
       head('WALK: one stride (1.6 m a step in the clip)'), row([('w_0402.png', 'STEP START', DARK), ('w_0423.png', 'PASSING', DARK), ('w_0444.png', 'FOOT DOWN, BODY SINKS', DARK), ('w_0465.png', 'PASSING', DARK)]),
       head('PLANT: the staff goes into the ground'), row([('p_0655.png', 'LIFT', DARK), ('p_0700.png', 'DRIVE DOWN', DARK), ('p_0711.png', 'HIT', RED)]),
       head('DROP: the weight falls on the planted staff'), row([('d_0790.png', 'WEIGHT UP', DARK), ('d_0811.png', 'HIT', RED)])], OUT + '_movesa.jpg')
stack([head('CHARGE HAUL, variant A: the spinner'), row([('ha_0840.png', 'LOW', DARK), ('ha_0870.png', 'MIDDLE', DARK), ('ha_0904.png', 'TOP, HELD', DARK)]),
       head('CHARGE HAUL, variant B: the inner light'), row([('hb_0840.png', 'LOW', DARK), ('hb_0870.png', 'MIDDLE', DARK), ('hb_0904.png', 'TOP, HELD', DARK)]),
       head('CHARGED DROP'), row([('cd_0950.png', 'FALLING', DARK), ('cd_0957.png', 'HIT', RED)]),
       head('PULL-OUT: the staff comes free, back to the walk'), row([('po_1070.png', 'PULLING', DARK), ('po_1100.png', 'FREE', DARK), ('po_1140.png', 'BACK TO CARRY', DARK)])], OUT + '_movesb.jpg')
