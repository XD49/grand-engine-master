"""SHEPHERD-28 sheets: the work light locked upright in the attack form, one sheet per reading (A mast braced on the forearm, B catch arm from the body).
  python shep28.py <stills dir> <out prefix>      [A] [B]      -> <out prefix>A.jpg"""
import sys
src = open(__file__.replace('shep28.py', 'shep26b.py'), encoding='utf-8').read(); src = src[:src.index("rd = lambda fn")]; sys.argv = [sys.argv[0], sys.argv[1], sys.argv[2]]; exec(src)
rd = lambda fn: [l.strip() for l in open(fn, encoding='utf-8') if l.strip()]; FULL = (0, 0, 800, 800); GREEN = (30, 120, 60)
T = dict(A=('A: MAST. The lamp\'s own stalk stands on the forearm, a brace drops into a toothed shelf', 'WALK: brace folded on the stalk', 'ATTACK: brace in the shelf'),
         B=('B: CATCH ARM. A bar from the shoulder, always parallel to the upper arm, grips the stalk', 'WALK: fork open above the elbow', 'ATTACK: fork grips the stalk'))
for r in sys.argv[3:] or 'A':          # the director picked A ("1 lamp own arm"); B stays buildable
    t, lw, ll = T[r]
    stack([head('SHEPHERD-28: the lamp raised and locked in the fight'), text_block([t[3:], 'Locked: lamp head 6.0 to 7.3 m up. Head turns all the way round (stop at 170 each way for the cable), tilts 60 down to 30 up.'], F(31), bullet=''), head('WEAK POINTS FIRST', RED), text_block(rd(__file__.replace('shep28.py', 'weak28%s.txt' % r)), F(31)),
           head('WALK, SWING UP, LOCKED: from the player\'s side'), row([(r + 's_0402.png', 'WALK: HANGS, SWINGS', DARK), (r + 's_0727.png', 'AFTER THE PLANT: SWINGS UP', DARK), (r + 's_0790.png', 'LOCKED UPRIGHT', GREEN)], box=FULL),
           head('THE LOCK, close'), row([(r + 'cw_0402.png', lw, DARK), (r + 'c_0790.png', ll, GREEN)], box=(60, 0, 800, 740)),
           head('LOCKED, FROM THE FRONT: only the head turns, it follows the player'), row([(r + 'L_0790.png', 'HEAD 90 LEFT', DARK), (r + 'f_0790.png', 'ON THE PLAYER', GREEN), (r + 'R_0790.png', 'HEAD 90 RIGHT', DARK)], box=(100, 0, 700, 600)),
           head('CHARGED HIT, and the whole machine FROM 20 m'), row([(r + 's_0957.png', 'CHARGED HIT: lamp clear of the hammer', RED), (r + 'far_0790.png', 'FROM 20 m, player eye height', DARK)], box=FULL)], OUT + r + '.jpg')
