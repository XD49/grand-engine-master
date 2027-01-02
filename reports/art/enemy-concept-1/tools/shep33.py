"""SHEPHERD-33 check sheets: the brain canister in the real model (v15 = v14b + canister).
  python shep33.py <stills dir> <out prefix>   -> <out prefix>a.jpg (weak points, the model, cowl on, the clash), b.jpg (glass before / after, states, numbers)"""
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'shep28w.py'), encoding='utf-8').read(); src = src[:src.index("def dist(n, hp, ap)")]; exec(src)
CC = (150, 150, 1050, 1050); CW = (0, 0, 1200, 1200)
def px(f, out, k=90):                                                                      # the middle of a real 1920 x 1080 screen, each screen pixel shown big
    im = Image.open(D + '/' + f).convert('RGB'); w, h = im.size; im.crop((w // 2 - k, h // 2 - k, w // 2 + k, h // 2 + k)).resize((960, 960), Image.NEAREST).save(D + '/' + out); return out
stack([head('SHEPHERD-33: the brain canister is in the real model (v15)'), text_block(['The approved canister, unchanged, now part of the play model with the jerk fix. Only the frost on the glass is calmer.'], F(31), bullet=''),
       head('WEAK POINTS FIRST', RED), text_block(rd('weak33.txt'), F(31)),
       head('1. In the model, cowl off'), row([('ga_0790.png', 'front', GREEN), ('gl_0790.png', 'front-left', GREEN)], box=CC),
       head('2. Cowl on: his view, 10 m, aimed'), row([(px('c10_0790.png', 'z_c10.png'), 'cowl on: nothing shows', GREEN), (px('a10_0790.png', 'z_a10.png'), 'cowl shot off', GREEN)], box=(0, 0, 960, 960)),
       head('3. Cowl on, close: the clash', RED), row([('hs_0790.png', 'from the side: cold glow under the visor', RED), ('ht2_0790.png', 'from above: two glass tips in the slits', RED)], box=CC),
       row([('xr1_0790.png', 'cowl shown see-through, front', DARK), ('xr2_0790.png', 'see-through, side: the plate cuts the glass', DARK)], box=(0, 0, 700, 700))], OUT + 'a.jpg')
stack([head('SHEPHERD-33: 4. the glass frost, before and after'), row([('gb_0790.png', 'BEFORE (31b): blocky frost over the brain', RED), ('ga_0790.png', 'AFTER: softer, stays near the rims', GREEN)], box=(300, 200, 900, 800)),
       head('5. Hit and dead (made by the one "alive" number)'), row([('ht_0790.png', 'hit: deep blue, bubbles', DARK), ('dd_0790.png', 'dead: light out, brain still seen', DARK)], box=CC),
       head('6. His real screen, 10 m, not aiming'), row([(px('h10_0790.png', 'z_h10.png', 60), 'each square = one screen pixel', DARK)], box=(0, 0, 960, 960)),
       head('THE NUMBERS AND THE CHECKS'), text_block(rd('nums33.txt'), F(29), bullet='')], OUT + 'b.jpg')
