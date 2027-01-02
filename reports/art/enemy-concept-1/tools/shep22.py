"""SHEPHERD-22: the damage state sheets, one per group.   python shep22.py <j3 stills dir> <j2 stills dir> <out dir>      (stills from damage22.py and armour21.py; texts weak22a/b/c.txt, names22a/b/c.txt beside this file)"""
import sys, os
from PIL import Image, ImageDraw
from sheets import F
D3, D2, OUT = sys.argv[1:4]; HERE = os.path.dirname(os.path.abspath(__file__)); DK, RED_, BG, WID = (30, 32, 36), (190, 30, 30), (236, 238, 242), 1920
def tag(im, t, col, sz=26):
    d = ImageDraw.Draw(im); f = F(sz, True); w = d.textlength(t, font=f); d.rectangle((0, 0, w + 18, sz * 1.4), fill=col); d.text((9, sz * 0.14), t, font=f, fill=(255, 255, 255)); return im
def pic(p, t, col, w): im = Image.open(p + '.png').convert('RGB'); return tag(im.resize((w, int(im.height * w / im.width)), Image.LANCZOS), t, col)
def rowof(ims, gap=6):
    r = Image.new('RGB', (WID, max(i.height for i in ims)), BG); x = 0
    for i in ims: r.paste(i, (x, 0)); x += i.width + gap
    return r
def head(t, col=DK): im = Image.new('RGB', (WID, 64), col); ImageDraw.Draw(im).text((16, 10), t, font=F(36, True), fill=(255, 255, 255)); return im
def text(name, sz=30, pad=16):
    lines = [l.rstrip() for l in open(os.path.join(HERE, name), encoding='utf-8') if l.strip()]; f = F(sz); d0 = ImageDraw.Draw(Image.new('RGB', (4, 4))); out = []
    for l in lines:
        cur = ''
        for wd in l.split(' '):
            if d0.textlength(cur + ' ' + wd, font=f) > WID - 2 * pad and cur: out.append(cur); cur = '    ' + wd
            else: cur = (cur + ' ' + wd) if cur else wd
        out.append(cur)
    im = Image.new('RGB', (WID, int(len(out) * sz * 1.38 + pad)), BG); d = ImageDraw.Draw(im)
    for i, l in enumerate(out): d.text((pad, i * sz * 1.38 + pad / 2), l, font=f, fill=DK)
    return im
def save(name, parts):
    H = sum(p.height for p in parts) + 6 * len(parts); s = Image.new('RGB', (WID, H), BG); y = 0
    for p in parts: s.paste(p, (0, y)); y += p.height + 6
    s.save(os.path.join(OUT, name), quality=86); print('sheet', name, s.size)
j3 = lambda n: os.path.join(D3, n); j2 = lambda n: os.path.join(D2, n); w3 = (WID - 12) // 3; w4 = (WID - 18) // 4
save('SHEPHERD22a_module_broken.jpg', [head('SHEPHERD-22a   DAMAGE: A MODULE BROKEN   (stills, guard already shot off)'), head('WEAK POINTS FIRST', RED_), text('weak22a.txt'),
    head('ARM DRIVE broken: drum torn open, belt snapped, cables out, oil; its glow dies'), rowof([pic(j2('q_sh'), 'healthy', DK, w3), pic(j3('arm0_cl'), 'BROKEN', RED_, w3), pic(j3('arm1_ps'), 'after: arm dead, staff down', RED_, w3)]),
    head('WALK DRIVE broken: flywheel holed, spoke out, stack kinked over, oil down the leg'), rowof([pic(j2('q_hip'), 'healthy', DK, w3), pic(j3('wk0_cl'), 'BROKEN', RED_, w3), pic(j3('wk2_ps'), 'after: the heavy walk', RED_, w3)]),
    head('NAMES FOR THE CODER'), text('names22a.txt', 27)])
save('SHEPHERD22b_body_health.jpg', [head('SHEPHERD-22b   DAMAGE: BODY HEALTH 75 / 50 / 25 %   (stills)'), head('WEAK POINTS FIRST', RED_), text('weak22b.txt'),
    head('ALL PLATES ON: what the player sees in a normal fight'), rowof([pic(j3('b100_nr'), '100 %', DK, w4), pic(j3('b75_nr'), '75 %', RED_, w4), pic(j3('b50_nr'), '50 %', RED_, w4), pic(j3('b25_nr'), '25 %', RED_, w4)]),
    head('BODY PLATES SHOT OFF: the damage on the frame'), rowof([pic(j3('o75_nr'), '75 %', RED_, w3), pic(j3('o50_nr'), '50 %', RED_, w3), pic(j3('o25_nr'), '25 %', RED_, w3)]),
    head('NAMES FOR THE CODER'), text('names22b.txt', 27)])
save('SHEPHERD22c_core_stages.jpg', [head('SHEPHERD-22c   DAMAGE: THE CORE, whole > cracked > badly cracked > about to go   (stills)'), head('WEAK POINTS FIRST', RED_), text('weak22c.txt'),
    head('ALL PLATES ON: the seams tell it'), rowof([pic(j3('c%d_sm' % i), t, RED_ if i else DK, w4) for i, t in enumerate(('whole', 'cracked', 'badly cracked', 'about to go'))]),
    head('FRONT PLATE, LEFT FLANK AND HOOD SHOT OFF: the core itself'), rowof([pic(j3('k%d_op' % i), t, RED_ if i else DK, w4) for i, t in enumerate(('whole', 'cracked', 'badly cracked', 'about to go'))]),
    head('NAMES FOR THE CODER'), text('names22c.txt', 27)])
