"""SHEPHERD-36 sheet: the real model v16 (canister square to the head, new mount, short cowl).
  python shep36.py <stills dir from rend36.sh> <out prefix>   -> <out prefix>a.jpg (weak points, the views), b.jpg (the edge change before and after, numbers)"""
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'shep28w.py'), encoding='utf-8').read(); src = src[:src.index("def dist(n, hp, ap)")]; exec(src)
BX = (100, 100, 700, 700); R = lambda a, b, box=BX: row([(a[0] + '.png', a[1], a[2]), (b[0] + '.png', b[1], b[2])], box=box)
a = [head('SHEPHERD-36: the real model v16'), text_block(['v15 with the canister square to the head, the new mount, and the short cowl. Exported. Plain shapes and plain colours on the cowl.'], F(31), bullet=''),
     head('WEAK POINTS FIRST', RED), text_block(rd('weak36.txt'), F(30)),
     head('YOUR VIEW, STANDING'), R(('f6on_0790', '6 m, cowl on', GREEN), ('f6off_0790', '6 m, cowl off', GREEN)), R(('f10on_0790', '10 m, cowl on', GREEN), ('f10off_0790', '10 m, cowl off', GREEN)),
     R(('son_0790', 'side, cowl on: wires spread', GREEN), ('soff_0790', 'side, cowl off', GREEN)),
     head('IN THE STRIKE'), R(('k6on_0712', '6 m, cowl on', DARK), ('k6off_0712', '6 m, cowl off', DARK)), R(('k10on_0712', '10 m, cowl on', DARK), ('k10off_0712', '10 m, cowl off', DARK)),
     R(('kside_0712', 'side, cowl on', DARK), ('back_0790', 'from behind: open, wires out', DARK))]
stack(a, OUT + 'a.jpg')
a = [head('SHEPHERD-36: the edge change, before (35) and after (v16)'), text_block(['Before: the sides rose toward the front like a brim. After: the sides stand straight on the mount; the light shows through a low wide window.'], F(31), bullet=''),
     R(('b_s_0790', 'before, side', DARK), ('son_0790', 'after, side', GREEN)), R(('b_q_0790', 'before, front quarter', DARK), ('qon_0790', 'after, front quarter', GREEN)), R(('b_f_0790', 'before, front', DARK), ('f6on_0790', 'after, front', GREEN)),
     head('THE NUMBERS AND THE CHECKS'), text_block(rd('nums36.txt'), F(28), bullet='')]
stack(a, OUT + 'b.jpg')
