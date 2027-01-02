"""SHEPHERD-35 sheets: the head cowl for the canister square to the head, as a designed plate, in two designs. Mockups on copies of v15.
  python shep35.py <stills dir from rend35.sh> <out prefix>   -> <out prefix>a.jpg (weak points, the two side by side), b.jpg (the hint at 10 m, day and night; underneath), c.jpg (the mount; numbers)"""
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'shep28w.py'), encoding='utf-8').read(); src = src[:src.index("def dist(n, hp, ap)")]; exec(src)
from PIL import Image
BX = (100, 100, 700, 700); FULL = (0, 0, 800, 800); N1, N2 = '1 LONG', '2 SHORT'
for d in '12':                                                            # the 10 m frames: cut the head out of the full 1080p frame, 3 times bigger, no smoothing
    for n in ('day10', 'ngt10'): Image.open(os.path.join(D, '%s%s_0790.png' % (d, n))).crop((810, 340, 1110, 640)).resize((800, 800), Image.NEAREST).save(os.path.join(D, '%s%sx_0790.png' % (d, n)))
pair = lambda n, f, cap, col=GREEN, box=BX: row([('1%s_%s.png' % (n, f), N1 + ': ' + cap, col), ('2%s_%s.png' % (n, f), N2 + ': ' + cap, col)], box=box)
a = [head('SHEPHERD-35: the head cowl as a designed plate'), text_block(['Canister square to the head (your pick). Two cowl designs. Mockup: plain shapes, plain colours, nothing exported.',
     '1 LONG: one slab running back into the old cowl. Closed all round. Two vent slots show the cold light.', '2 SHORT: covers the weak place only; the black head shows behind. The light shows under the front edge.'], F(31), bullet=''),
     head('WEAK POINTS FIRST', RED), text_block(rd('weak35.txt'), F(30)),
     head('YOUR VIEW, STANDING'), pair('f6on', '0790', '6 m'), pair('f10on', '0790', '10 m'), pair('qon', '0790', 'front quarter'), pair('son', '0790', 'side'),
     head('IN THE STRIKE'), pair('k6on', '0712', '6 m: you see the roof', DARK), pair('kside', '0712', 'side', DARK)]
stack(a, OUT + 'a.jpg')
b = [head('SHEPHERD-35: does the hint read at 10 m?'), text_block(['Cut from a full 1080p game frame in the game fog, shown 3 times bigger. At night a small cold light inside the cowl is added: the game would need that light or a glowing strip.'], F(31), bullet=''),
     pair('day10x', '0790', '10 m, day, fog', box=FULL), pair('ngt10x', '0790', '10 m, night', DARK, box=FULL), pair('ngt6', '0790', '6 m, night, close', DARK),
     head('FROM UNDERNEATH'), pair('under', '0790', 'from 3 m, below')]
stack(b, OUT + 'b.jpg')
c = [head('SHEPHERD-35: the mount, cowl off (same under both cowls)'),
     row([('1mount_0790.png', 'from above: top cap, wires back to the clamp', GREEN), ('1mside_0790.png', 'side: collar, foot plate, bracket', GREEN)], box=BX),
     row([('1f6off_0790.png', 'your view 6 m, cowl off', GREEN), ('1f10off_0790.png', '10 m, cowl off', GREEN)], box=BX),
     row([('1qoff_0790.png', 'front quarter, cowl off', GREEN), ('1k6off_0712.png', 'strike 6 m, cowl off', DARK)], box=BX),
     head('THE NUMBERS AND THE CHECKS'), text_block(rd('nums35.txt'), F(28), bullet='')]
stack(c, OUT + 'c.jpg')
