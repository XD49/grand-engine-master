"""SHEPHERD-30 check sheet (for the Lead's gate): the lamp neck rooted on the LEFT shoulder. One sheet.
  python shep30.py <stills dir> <out prefix>      -> <out prefix>check.jpg"""
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'shep26b.py'), encoding='utf-8').read(); src = src[:src.index("rd = lambda fn")]; exec(src)
rd = lambda fn: [l.strip() for l in open(os.path.join(HERE, fn), encoding='utf-8') if l.strip()]; FULL = (0, 0, 800, 800); MID = (150, 110, 710, 670); TOP = (200, 60, 680, 540); GREEN = (30, 120, 60)
stack([head('SHEPHERD-30 CHECK: lamp neck on the LEFT shoulder'), text_block(['Same three links, same 4.4 m. Only the root moved: from the right shoulder to the left, away from the staff and the hammer. Plain shapes, held poses.'], F(31), bullet=''),
       head('WEAK POINTS FIRST', RED), text_block(rd('weak30.txt'), F(31)),
       head('(a) THE LEFT ROOT and the plates round it'), row([('a2_0790.png', 'ROOT behind the head plate, chimney 0.9 m behind it', DARK), ('a1_0790.png', 'WATCHING a player 11 m away', GREEN)], box=FULL),
       head('(b) LOOKING DOWN at a player 3 m away, and TO ITS OWN RIGHT'), row([('b1_0790.png', 'DOWN: lamp 2.5 m up', GREEN), ('c1_0790.png', 'RIGHT: neck leans, head turns 90 degrees', DARK)], box=FULL),
       head('(c) WALKING: the lamp hangs in front of the left chest'), row([('d1_0402.png', 'FRONT LEFT', DARK), ('d3_0402.png', 'FRONT', DARK)], box=FULL),
       head('(d) THE 0.25 m HEAD PORT (orange), player eye at 10 m'), row([('p1_0790.png', 'FIGHT, FRONT: clear', GREEN), ('p2_0402.png', 'WALK, FRONT: clear', GREEN), ('p3_0402.png', 'WALK, FRONT LEFT: hidden', RED)], box=TOP),
       head('(e) THE HAMMER: plant, drop, charged drop'), row([('h1_0711.png', 'PLANT hit', DARK), ('h2_0811.png', 'DROP hit', DARK), ('h3_0956.png', 'CHARGED DROP hit', DARK)], box=MID),
       head('NUMBERS'), text_block(rd('nums30.txt'), F(31), bullet='')], OUT + 'check.jpg')
