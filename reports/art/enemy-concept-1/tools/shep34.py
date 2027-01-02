"""SHEPHERD-34 sheets: the canister's angle (three readings) and a head cowl made to fit each. Mockups on copies of v15.
  python shep34.py <stills dir> <out prefix>   -> <out prefix>a.jpg (weak points, the three side by side), b.jpg, c.jpg, d.jpg (details of A, B, C; numbers on d)"""
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'shep28w.py'), encoding='utf-8').read(); src = src[:src.index("def dist(n, hp, ap)")]; exec(src)
BX = (100, 100, 700, 700); FULL = (0, 0, 800, 800)
N = dict(A='A. UPRIGHT JAR (as now)', B='B. SQUARE TO THE HEAD', C='C. ALONG THE HEAD')
S = dict(A='Stands straight up when the machine stands.', B='Stands square on the sloped top of the head, on the nose barrel.', C='Lies along the head, plugged into the front of the head block.')
a = [head('SHEPHERD-34: which way does the brain sit?'), text_block(['Three readings, side by side. Each has its mount and a cowl made to fit. Mockup: plain shapes, nothing exported.'], F(31), bullet=''),
     head('WEAK POINTS FIRST', RED), text_block(rd('weak34.txt'), F(30))]
for o in 'ABC':
    a += [head(N[o]), text_block([S[o]], F(31), bullet=''),
          row([(o + 'f0_0790.png', 'his view, cowl off', GREEN), (o + 's0_0790.png', 'from the side, standing', GREEN)], box=BX),
          row([(o + 'l0_0712.png', 'leaned in the strike', DARK), (o + 'f1_0790.png', 'cowl on: the fitted cap', GREEN)], box=BX)]
stack(a, OUT + 'a.jpg')
for o, nm in (('A', 'b'), ('B', 'c'), ('C', 'd')):
    b = [head('SHEPHERD-34 details: ' + N[o])]
    b += [row([(o + 'q1_0790.png', 'front quarter, cowl on', GREEN), (o + 'q0_0790.png', 'front quarter, cowl off', GREEN)], box=BX),
          row([(o + 's1_0790.png', 'side, cowl on', GREEN), (o + 'l1_0712.png', 'strike, cowl on: the glow', DARK)], box=BX),
          row([(o + 'w0_0470.png', 'walking, lamp hanging: not hidden', DARK), (o + 'wq_0470.png', 'walking, lamp side', DARK)], box=BX)]
    if o == 'C': b += [head('THE NUMBERS AND THE CHECKS'), text_block(rd('nums34.txt'), F(28), bullet='')]
    stack(b, OUT + nm + '.jpg')
