"""SHEPHERD-26 sheet: the play model (24h armour built into v12), what was cut after the clash check, numbers.
  python shep26.py <stills dir> <play13.json> <clash.json> <clash_v12.json> <out prefix> weak26.txt"""
import sys, json
from PIL import Image, ImageDraw, ImageFont
D, J, C, C0, OUT, WK = sys.argv[1:7]; info = json.load(open(J)); cl = json.load(open(C))['res']; c0 = json.load(open(C0))['res']
F = lambda s, b=False: ImageFont.truetype('C:/Windows/Fonts/arialbd.ttf' if b else 'C:/Windows/Fonts/arial.ttf', s)
W = 1920; BLUE = (36, 80, 170); DARK = (28, 30, 34); RED = (190, 40, 36)
def wrap(d, t, f, w):
    out = []; line = ''
    for wd in t.split():
        if d.textlength(line + ' ' + wd, font=f) > w and line: out.append(line); line = wd
        else: line = (line + ' ' + wd).strip()
    return out + [line]
def text_block(lines, f, col=DARK, pad=24, bullet=None, bg=(244, 244, 240)):
    tmp = ImageDraw.Draw(Image.new('RGB', (10, 10))); rows = []
    for t in lines:
        w_ = wrap(tmp, t, f, W - 2 * pad - 40); rows += [((bullet or '') if i == 0 else '', x) for i, x in enumerate(w_)]
    lh = int(f.size * 1.32); im = Image.new('RGB', (W, lh * len(rows) + 2 * pad), bg); d = ImageDraw.Draw(im)
    for i, (b, x) in enumerate(rows):
        if b: d.text((pad, pad + i * lh), b, font=f, fill=RED)
        d.text((pad + 40, pad + i * lh), x, font=f, fill=col)
    return im
def head(t, col=BLUE):
    im = Image.new('RGB', (W, 84), col); ImageDraw.Draw(im).text((24, 18), t, font=F(40, True), fill=(255, 255, 255)); return im
def row(items, h=None):
    n = len(items); w = W // n; h = h or w; im = Image.new('RGB', (W, h), (203, 207, 214)); d = ImageDraw.Draw(im)
    for i, (fn, lab, col) in enumerate(items):
        a = Image.open(D + '/' + fn).convert('RGB'); s = max(w / a.width, h / a.height); a = a.resize((int(a.width * s) + 1, int(a.height * s) + 1)); x0 = (a.width - w) // 2; y0 = (a.height - h) // 2; im.paste(a.crop((x0, y0, x0 + w, y0 + h)), (i * w, 0))
        tw = d.textlength(lab, font=F(30, True)); d.rectangle((i * w, 0, i * w + tw + 28, 50), fill=col); d.text((i * w + 14, 8), lab, font=F(30, True), fill=(255, 255, 255))
        if i: d.line((i * w, 0, i * w, h), fill=(20, 20, 20), width=3)
    return im
def stack(parts, fn):
    im = Image.new('RGB', (W, sum(p.height for p in parts)), (255, 255, 255)); y = 0
    for p in parts: im.paste(p, (0, y)); y += p.height
    im.save(fn, quality=87); print('sheet', fn, im.size)
weak = [l.strip() for l in open(WK, encoding='utf-8') if l.strip()]
a = [head('SHEPHERD-26: the play model. 24h armour built in, plain colours, v12 moves'), head('WEAK POINTS FIRST', RED), text_block(weak, F(31), bullet='!'),
     head('THE MODEL: bone white armour, dark frame, glow only on core and modules'), row([('p_f_0402.png', 'FRONT', DARK), ('p_r_0402.png', 'ITS RIGHT', DARK), ('p_l_0402.png', 'ITS LEFT', DARK)]), row([('p_rb_0402.png', 'BACK RIGHT', DARK), ('p_lb_0402.png', 'BACK LEFT', DARK), ('p_fog_0402.png', '17 m, GAME FOG', DARK)])]
stack(a, OUT + 'a.jpg')
tv = info['trim_values']; per = info['per_object']
rows = ['%s: %s' % (k.replace('|', ' against '), '%d of 799 frames' % len(v)) for k, v in sorted(cl.items()) if not (k in c0 and len(c0[k]) >= 799) and len(v) < 799 or k.startswith('Plate_6')]
b = [head('IN THE MOVES: plant and charged drop'), row([('p_f_0704.png', 'PLANT', DARK), ('p_f_0980.png', 'CHARGED DROP', DARK)], 900),
     head('WHAT I CUT (left: as approved, right: the play model)'),
     row([('u_r_0402.png', '24h: staff goes THROUGH the shield', RED), ('p_r_0402.png', 'PLAY: shield moved in, flat', BLUE)], 800),
     row([('u_lamp_0660.png', '24h: wide back wing, big lamp', RED), ('p_lamp_0660.png', 'PLAY: narrow wing, half lamp', BLUE)], 800),
     row([('u_hip_0469.png', '24h: hinge bar through the stack', RED), ('p_hip_0469.png', 'PLAY: short bar, shallow walls', BLUE)], 800),
     text_block(info['trims'], F(29), bullet='-'),
     head('NUMBERS'), text_block(['%d objects, %d triangles (v12: 39 and 10,338). Plates %d, frame and core cradle (Cage) %d, lamp %d.' % (info['objects'], info['tris'], sum(v for k, v in per.items() if k.startswith('Plate_')), per['Cage'], per['Censer'] + per['Lamp_Head'] + per['Lamp_Lens']),
        '6 materials: M_Crane_Armour, M_Crane_Frame, M_Crane_Glow (modules), M_Crane_Core, M_Crane_Fire (lamp lens), M_Crane_ChargeGlow (v12 charge light).',
        'Clips are v12, untouched: same names, same frames, same hit frames. Chest bars (Rags) removed.',
        'Clash check: every part against every part it moves against, every frame 402 to 1200. 42 crossing pairs before the cuts, 12 after; 6 of the 12 are old joint overlaps.',
        'Still crossing (new or changed): ' + '; '.join(rows) + '.'], F(29))]
stack(b, OUT + 'b.jpg')
