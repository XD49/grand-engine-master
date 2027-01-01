"""ENEMY-CONCEPT-1: three quick outline alternatives for a swarm body that is NOT a bell and NOT the spider pod.
Own drawings (Pillow), same crude silhouette style as the ENEMY-REF-1 summary. Run: python alt_bodies.py"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '..', '..', 'enemy-ref-1', 'tools'))
from silhouettes import Cv, man, CORE, BG, INK
from PIL import Image, ImageDraw
import sheets
from sheets import Page, F, W, GREY, RED

SNOW = (250, 251, 253)

def window(c, cx, cy, w, h, r=0.12):
    """open rib window with the core in it"""
    c.poly([(cx - w / 2, cy - h / 2), (cx + w / 2, cy - h / 2), (cx + w / 2, cy + h / 2), (cx - w / 2, cy + h / 2)], c.bg)
    for i in (-1, 0, 1):
        c.limb([(cx + i * w / 3, cy - h / 2), (cx + i * w / 3, cy + h / 2)], 0.03)
    c.core(cx, cy, r)

def hauler(c, asleep=False):
    # wedge on two skids, hauled by two thick hook arms; head = drum on a rear mast
    c.poly([(-0.78, 0.06), (0.55, 0.06), (0.74, 0.24), (0.38, 0.66), (-0.32, 0.74), (-0.80, 0.40)])
    c.limb([(-0.85, 0.05), (0.62, 0.05), (0.78, 0.2)], 0.07)
    window(c, -0.05, 0.42, 0.42, 0.3)
    c.limb([(-0.5, 0.7), (-0.5, 1.02)], 0.07); c.ell(-0.5, 1.05, 0.1, 0.08); c.ring(-0.58, 1.12, 0.2, teeth=12)
    if asleep:
        c.limb([(0.3, 0.6), (0.62, 0.68), (0.9, 0.5)], 0.13)
    else:
        c.limb([(0.3, 0.6), (0.78, 0.98), (1.12, 0.5), (1.06, 0.06)], 0.13)
        c.poly([(1.0, 0.1), (1.14, 0.1), (0.96, -0.08)])

def hound(c, asleep=False):
    # barrel on four thick pillar legs, low snout head, halo over the shoulders
    if asleep:
        c.poly([(-0.62, 0.0), (0.55, 0.0), (0.6, 0.45), (0.2, 0.62), (-0.6, 0.5)])
        window(c, -0.02, 0.3, 0.42, 0.28)
        c.limb([(0.5, 0.4), (0.82, 0.12)], 0.17)
        c.ring(0.28, 0.82, 0.2, teeth=12); c.limb([(0.28, 0.55), (0.28, 0.64)], 0.05)
        return
    for x, k in ((-0.45, -0.06), (-0.28, 0.05), (0.3, -0.05), (0.46, 0.06)):
        c.limb([(x, 0.6), (x + k, 0.32), (x, 0.05)], 0.17); c.foot(x + 0.02, 0.3, 0.07)
    c.poly([(-0.66, 0.5), (0.55, 0.46), (0.66, 0.98), (0.2, 1.08), (-0.66, 0.9)])
    window(c, -0.04, 0.74, 0.44, 0.3)
    c.limb([(0.55, 0.88), (0.86, 0.6)], 0.18); c.poly([(0.78, 0.5), (1.0, 0.5), (1.0, 0.64), (0.82, 0.7)])
    c.ring(0.3, 1.3, 0.2, teeth=12); c.limb([(0.3, 1.02), (0.3, 1.12)], 0.05)

def strider(c, asleep=False):
    # armless hunched box on two thick reverse-knee legs, head hangs low in front, halo on the back
    if asleep:
        c.poly([(-0.42, 0.0), (0.42, 0.0), (0.5, 0.58), (-0.24, 0.7)])
        window(c, 0.06, 0.32, 0.4, 0.3)
        c.ring(-0.22, 0.92, 0.2, teeth=12); c.limb([(-0.22, 0.66), (-0.22, 0.74)], 0.05)
        c.ell(0.55, 0.12, 0.11, 0.1)
        return
    for dx in (-0.06, 0.1):
        c.limb([(dx, 0.78), (dx - 0.26, 0.44), (dx + 0.04, 0.06)], 0.16); c.foot(dx + 0.1, 0.42, 0.07)
    c.poly([(-0.4, 0.66), (0.42, 0.72), (0.52, 1.3), (-0.24, 1.4)])
    window(c, 0.08, 1.02, 0.42, 0.32)
    c.limb([(0.42, 0.82), (0.62, 0.66)], 0.1); c.ell(0.66, 0.6, 0.12, 0.1)
    c.ring(-0.24, 1.6, 0.2, teeth=12); c.limb([(-0.24, 1.36), (-0.24, 1.42)], 0.05)

def strip(fn, sink):
    ppm = W / 6.4
    c = Cv(6.4, 2.45, ppm)
    c.ox = 1.15 * c.ppm; fn(c)
    # asleep, sunk into a drift
    gy = c.gy
    c.ox = 3.25 * c.ppm; c.gy = gy + sink * c.ppm; fn(c, True); c.gy = gy
    c.ox = 0
    c.d.polygon([c.P(2.3, -0.2), c.P(2.3, 0.40), c.P(2.7, 0.44), c.P(3.0, 0.56), c.P(3.5, 0.58), c.P(3.9, 0.45), c.P(4.25, 0.40), c.P(4.25, -0.2)], fill=SNOW)
    c.ox = 5.25 * c.ppm; man(c); c.ox = 0
    # ground + 40 cm snow line
    c.d.line([c.P(0, 0), c.P(6.4, 0)], fill=INK, width=6)
    x = 0.0
    while x < 6.4:
        if not 2.3 < x < 4.25: c.d.line([c.P(x, 0.40), c.P(x + 0.06, 0.40)], fill=(110, 145, 185), width=6)
        x += 0.11
    im = c.out(); d = ImageDraw.Draw(im)
    for t, xm in (('AWAKE', 0.55), ('ASLEEP IN THE SNOW', 2.55), ('1.8 m', 5.75)):
        d.text((xm * ppm, 14), t, font=F(32, True), fill=(90, 94, 100))
    return im

ALTS = [
    ('1  HAULER', 'My pick. A sledge that drags itself.', hauler, 0.0, [
        ('Shape', 'A low iron wedge on two skids, 0.75 m high, 1.5 m long. Two thick hook arms in front. The head is a small drum on a mast at the back, under the halo.'),
        ('Snow', 'The best of the three. It does not walk in snow, it slides on it. The wedge ploughs; the arms stab ahead and pull.'),
        ('Pile and climb', 'Honest. Two hook arms pull it over a wall, a wreck or each other. No cheat needed.'),
        ('Core', 'In an open rib window in the middle of the wedge, seen from both sides. From the front the arms swing across it.'),
        ('Risk', 'Low. At 30 m in drifts only the mast, the halo and the arms show. It may look like a seal, a little funny.')]),
    ('2  HOUND', 'The safe one. From board D.', hound, 0.12, [
        ('Shape', 'A barrel on four thick pillar legs, 1.0 m at the back, 1.5 m long. A low snout for a head. Halo over the shoulders.'),
        ('Snow', 'It bounds. Chest and belly plough. Four thick legs, not thin ones: it does not read as a spider.'),
        ('Pile and climb', 'It scrambles over its own kind well. A flat wall is a cheat, as with any dog.'),
        ('Core', 'In a rib window in the flank. Big and clear from the side, narrow from the front and back.'),
        ('Risk', 'The most expected shape: a robot dog. Eight leg parts to animate, the costliest of the three.')]),
    ('3  STRIDER', 'The strange one. Upright, no arms.', strider, 0.28, [
        ('Shape', 'A hunched iron box on two thick bird legs, 1.4 m high. No arms. The head hangs low in front like a lamp. Halo on its back.'),
        ('Snow', 'High steps, knees lift clear of 40 cm. The tallest, so the best seen in fog.'),
        ('Pile and climb', 'The worst. With no arms it can only jump or step onto things. Walls stop it.'),
        ('Core', 'In a window in the chest box at 1.0 m. Easy from front and side, hidden from behind by the back.'),
        ('Risk', 'Two legs and a stoop can read as a small person again. It fights the "pile and climb" hive rule.')]),
]

def build():
    p = Page()
    p.title('SWARM BODY: 3 OUTLINES, NOT A BELL', 'Quick black outlines only. Not the spider pod, not a bell. Which body carries the hive?')
    p.text('Orange = core, mid-body.  Dashed = 40 cm of snow.  The halo ring and the core window are the same on all three.', sz=34, col=GREY)
    for name, sub, fn, sink, lines in ALTS:
        p.bar(name + '   ' + sub)
        p.paste(strip(fn, sink))
        p.bullets(lines, sz=38)
    p.bar('MY ORDER: HAULER, HOUND, STRIDER')
    p.bullets([
        ('Why the hauler', 'It is the only one that truly does what the hive must do: plough deep snow, pile, and climb. And it is two moving parts, so the cheapest for 96 at once.'),
        ('Why not first', 'If he wants the swarm to stand tall and be seen in fog, the hound is safer. The strider only if piling and climbing are dropped.'),
        ('What does not change', 'Core in the middle, head elsewhere, no plates, shells asleep in the snow, the Shepherd wakes them.')], sz=38)
    p.save('SWARM_BODY_alternatives.jpg')

if __name__ == '__main__':
    build()
