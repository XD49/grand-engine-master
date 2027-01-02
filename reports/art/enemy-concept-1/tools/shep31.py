"""SHEPHERD-31 sheets: the head weak place as a brain in a glass canister (mockup on v14, plain shapes and colours).
  python shep31.py <stills dir> <out prefix>      -> <out prefix>a.jpg (close), b.jpg (fight range), c.jpg (dead, states, numbers)"""
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'shep28w.py'), encoding='utf-8').read(); src = src[:src.index("def dist(n, hp, ap)")]; exec(src)
C9 = (0, 0, 900, 900); S7 = (0, 0, 700, 700)
def rng(n, hp, ap): return [head('%d m away' % n), full('h%d' % n, 'NOT AIMING, the real screen. Glass %d pixels, crosshair gap 16' % hp),
                            row([(zoom('h%d' % n, 2.5), 'NOT AIMING x8: glass %d px, gap 16' % hp, RED if hp < 16 else GREEN), (zoom('a%d' % n, 0.8), 'AIMED x8: glass %d px, gap 8' % ap, GREEN)], box=Z)]
def crop(f, b, out): Image.open(D + '/' + f).convert('RGB').crop(b).save(D + '/' + out); return out
stack([head('SHEPHERD-31: the head weak place, a brain in a glass canister'), text_block(['Cowl plate shot off: a glass canister, 0.25 m across, in a black cradle on the nose of the head. Pale cold lit fluid, wires. Plain shapes and plain colours.'], F(31), bullet=''),
       head('WEAK POINTS FIRST', RED), text_block(rd('weak31.txt'), F(31)),
       head('1. Close, alive, cowl off'), row([('cf_0790.png', 'front', DARK), ('cl_0790.png', 'front-left', DARK)], box=C9), row([('cr_0790.png', 'front-right', DARK), ('cs_0790.png', 'left side', DARK)], box=C9),
       head('All eight plates off: cold glass, warm core, white lamp'), row([(crop('pw_0790.png', (0, 100, 1400, 1300), 'pw_c.png'), 'the only cold light on the machine', DARK)], box=(0, 0, 1400, 1200))], OUT + 'a.jpg')
stack([head('SHEPHERD-31: dead, and the four states'), head('3. Dead, 1.5 m away: the light is out and the brain shows'), row([('dd_0790.png', 'frost on everything but the glass; a faint haze above it', DARK)], box=(0, 0, 1600, 1200)),
       head('4. States'), row([('s1_0790.png', 'cowl on', DARK), ('s2_0790.png', 'cowl off, alive', GREEN)], box=S7), row([('s3_0790.png', 'hit: flash and bubbles', RED), ('s4_0790.png', 'dead: light out, fluid dark', DARK)], box=S7),
       head('THE NUMBERS'), text_block(rd('nums31.txt'), F(31), bullet='')], OUT + 'c.jpg')
stack([head('SHEPHERD-31: 2. fight range, his third-person view')] + rng(10, 24, 34) + rng(20, 12, 16) + [text_block(['Each small square is one screen pixel. White: the crosshair. Blue ring: where the rounds can land. The white shape above is the lamp-eye.'], F(29), bullet='')], OUT + 'b.jpg')
