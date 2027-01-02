"""SHEPHERD-28w sheets: the head weak place at 0.25 m, the director's mockup. Real game camera (1.2 m behind, 0.6 m right, 1.65 m up, 60 degrees; aimed 45), real crosshair size, real pixels.
  python shep28w.py <stills dir> <out prefix>      -> <out prefix>a.jpg, <out prefix>b.jpg"""
import sys, os, math
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'shep26b.py'), encoding='utf-8').read(); src = src[:src.index("rd = lambda fn")]; exec(src)
rd = lambda fn: [l.strip() for l in open(os.path.join(HERE, fn), encoding='utf-8') if l.strip()]; GREEN = (30, 120, 60); PXR = {'h': 540 / math.tan(math.radians(30)), 'a': 540 / math.tan(math.radians(22.5))}
def cross(d, cx, cy, g, k=1, edge=False):                    # HudFight.cs: gap g, arm 8 long, 2 thick, white at 85 percent
    l, t = 8 * k, 2 * k; g *= k
    for x0, y0, x1, y1 in ((cx - g - l, cy - t / 2, cx - g, cy + t / 2), (cx + g, cy - t / 2, cx + g + l, cy + t / 2), (cx - t / 2, cy - g - l, cx + t / 2, cy - g), (cx - t / 2, cy + g, cx + t / 2, cy + g + l)):
        d.rectangle((x0, y0, x1 - 1, y1 - 1), fill=(255, 255, 255, 217), outline=(20, 20, 20, 255) if edge else None)
def label(im, lab, col):
    d = ImageDraw.Draw(im); tw = d.textlength(lab, font=F(28, True)); d.rectangle((0, 0, tw + 24, 46), fill=col); d.text((12, 7), lab, font=F(28, True), fill=(255, 255, 255)); return im
def full(f, lab):
    im = Image.open(D + '/%s_0790.png' % f).convert('RGBA'); ov = Image.new('RGBA', im.size, (0, 0, 0, 0)); cross(ImageDraw.Draw(ov), 960, 540, 8 if f[0] == 'h' else 4); return label(Image.alpha_composite(im, ov).convert('RGB'), lab, DARK)
def zoom(f, deg):
    k = 8; im = Image.open(D + '/%s_0790.png' % f).convert('RGB').crop((900, 480, 1020, 600)).resize((960, 960), Image.NEAREST).convert('RGBA'); ov = Image.new('RGBA', im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(ov)
    r = math.radians(deg) * PXR[f[0]] * k; d.ellipse((480 - r, 480 - r, 480 + r, 480 + r), outline=(40, 90, 230, 255), width=4); cross(d, 480, 480, 8 if f[0] == 'h' else 4, k, True); Image.alpha_composite(im, ov).convert('RGB').save(D + '/z_%s.png' % f); return 'z_%s.png' % f
Z = (0, 0, 960, 960); C = (0, 0, 900, 900)
def dist(n, hp, ap): return [head('%d m away' % n), full('h%d' % n, 'NOT AIMING, the real screen. Blue line: top of the 2.6 m guard wall. Target %d pixels, crosshair gap 16' % hp),
                             row([(zoom('h%d' % n, 2.5), 'NOT AIMING x8: target %d px, gap 16' % hp, RED if hp < 16 else GREEN), (zoom('a%d' % n, 0.8), 'AIMED x8: target %d px, gap 8' % ap, GREEN)], box=Z),
                             text_block(['Each small square is one screen pixel. White: the crosshair. Blue ring: where the rounds can land.'], F(29), bullet='')]
stack([head('SHEPHERD-28w: the head weak place at 0.25 m'), text_block(['Cowl plate shot off. My proposal for what it is: a round open port on the nose of the head, 0.25 m, black rim, a dull hot glow inside. Drawn here as a plain orange disc.'], F(31), bullet=''),
       head('WEAK POINTS FIRST', RED), text_block(rd('weak28w.txt'), F(31)),
       head('Close: proposed and today'), row([('c1_0790.png', 'PROPOSED: 0.25 m port', GREEN), ('c2_0790.png', 'TODAY: whole head, 0.5 x 0.8 m', DARK), ('c3_0790.png', 'the port from its left', DARK)], box=C)] + dist(10, 25, 34), OUT + 'a.jpg')
stack([head('SHEPHERD-28w: 20 m and 30 m, and the numbers')] + dist(20, 12, 17) + dist(30, 8, 11) + [head('THE NUMBERS'), text_block(rd('nums28w.txt'), F(31), bullet='')], OUT + 'b.jpg')
