"""SHEPHERD-31b sheets: the brain canister with real texture and shader (mockup on v14).
  python shep31b.py <stills dir> <out prefix>      -> <out prefix>a.jpg (close alive, all plates off), b.jpg (his view 10 and 20 m), c.jpg (states, dead, textures, shader)"""
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'shep28w.py'), encoding='utf-8').read(); src = src[:src.index("def dist(n, hp, ap)")]; exec(src)
CC = (150, 150, 1050, 1050); CW = (0, 0, 1200, 1200)
def rng(n, hp, ap): return [head('%d m away' % n), full('h%d' % n, 'NOT AIMING, the real screen. Glass %d pixels, crosshair gap 16' % hp),
                            row([(zoom('h%d' % n, 2.5), 'NOT AIMING x8: glass %d px' % hp, RED if hp < 16 else GREEN), (zoom('a%d' % n, 0.8), 'AIMED x8: glass %d px' % ap, GREEN)], box=Z)]
def crop(f, b, out): Image.open(D + '/' + f).convert('RGB').crop(b).save(D + '/' + out); return out
def hitz():
    Image.open(D + '/ahit_0790.png').convert('RGB').crop((900, 480, 1020, 600)).resize((960, 960), Image.NEAREST).save(D + '/z_ahit.png'); return 'z_ahit.png'
stack([head('SHEPHERD-31b: the brain in glass, with texture and shader'), text_block(['The brain is now seen alive. A cold light in the cradle base shines up through see-through fluid. Folds, dirty frosted glass. Mockup on v14.'], F(31), bullet=''),
       head('WEAK POINTS FIRST', RED), text_block(rd('weak31b.txt'), F(31)),
       head('1. Close, alive, cowl off'), row([('cf_0790.png', 'front', DARK), ('cl_0790.png', 'front-left', DARK)], box=CC), row([('cr_0790.png', 'front-right', DARK), ('cs_0790.png', 'left side: end-on', DARK)], box=CC),
       head('All eight plates off: still the only cold light'), row([(crop('pw_0790.png', (0, 100, 1400, 1300), 'pw_c.png'), 'cold glass, white lamp', DARK)], box=(0, 0, 1400, 1200))], OUT + 'a.jpg')
stack([head('SHEPHERD-31b: 2. fight range, his third-person view')] + rng(10, 24, 34) + rng(20, 12, 16) + [head('Hit, aimed, 10 m'), row([(hitz(), 'HIT x8: deep blue, lit bubbles', RED), ('z_a10.png', 'alive x8, for compare', GREEN)], box=Z),
       text_block(['Each small square is one screen pixel. White: the crosshair. Blue ring: where the rounds can land.'], F(29), bullet='')], OUT + 'b.jpg')
stack([head('SHEPHERD-31b: 3. the four states'), row([('hd_0790.png', 'cowl on', DARK), ('cf_0790.png', 'cowl off, alive', GREEN)], box=CC), row([('ht_0790.png', 'hit: deep blue, bubbles', RED), ('dd_0790.png', 'dead: light out, brain still seen', DARK)], box=CC),
       head('4. Dead, close'), row([('dd_0790.png', 'frost on the machine; the fluid is dark and clear', DARK)], box=(300, 300, 900, 900)),
       head('5. The three textures (128 pixels, shown big)'), row([('tex_brain31b_brain.png', 'brain: folds, lit from under', DARK), ('tex_brain31b_brain_n.png', 'brain: normal', DARK), ('tex_brain31b_glass.png', 'glass: frost, dirt, scratches', DARK)], box=(0, 0, 384, 384)),
       head('THE SHADER AND THE NUMBERS'), text_block(rd('nums31b.txt'), F(29), bullet='')], OUT + 'c.jpg')
