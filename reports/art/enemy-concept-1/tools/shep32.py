"""SHEPHERD-32 sheets: three neck moods as held key poses (v14, plain shapes).
  python shep32.py <stills dir (v_<pose>_1200.png his view at 11 m, s_<pose>_1200.png side with the light cone)> <out prefix>   -> <prefix>a.jpg searching, b.jpg curious, c.jpg angry, d.jpg the test without labels + numbers"""
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'shep28w.py'), encoding='utf-8').read(); src = src[:src.index("def dist(n, hp, ap)")]; exec(src)
S8 = (0, 0, 800, 800); v = lambda p: 'v_%s_1200.png' % p; s = lambda p: 's_%s_1200.png' % p
def mood(tag, title, line, poses, fn, extra=()):
    parts = [head('SHEPHERD-32: neck mood %s' % title), text_block([line], F(31), bullet='')] + list(extra)
    parts += [head('His view, 11 m away')] + [row([(v(p), l, DARK) for p, l in poses[i:i + 2]], box=S8) for i in range(0, len(poses), 2)]
    parts += [head('From the side (the cone is the light)')] + [row([(s(p), l, DARK) for p, l in poses[i:i + 2]], box=S8) for i in range(0, len(poses), 2)]
    stack(parts, fn)
mood('a', 'SEARCHING', 'It has not found him. The neck stands tall and the head sweeps far over him, stops, stares, moves on. Slow.',
     [('search1', '1. sweep left'), ('search2', '2. stop and stare, far off'), ('search3', '3. move on, right'), ('watch', '(the normal watching pose)')], OUT + 'a.jpg', [head('WEAK POINTS FIRST', RED), text_block(rd('weak32.txt'), F(31))])
mood('b', 'CURIOUS', 'It has seen him and wants a better look. The neck reaches out toward him and the head cocks to one side, then the other.',
     [('curious1', '1. seen him: starts to reach'), ('curious2', '2. cranes in, head cocked'), ('curious3', '3. cocked the other way'), ('curious4', '4. closer and lower')], OUT + 'b.jpg')
mood('c', 'ANGRY (after a hit)', 'The hit knocks the head aside. It rears up and back, then drives the head low and straight at him and holds a hard stare.',
     [('angry1', '1. HIT: head knocked aside'), ('angry2', '2. rears up and back'), ('angry3', '3. head pushed low at him'), ('angry4', '4. hard stare, held')], OUT + 'c.jpg')
def sil(p):
    im = Image.open(D + '/' + v(p)).convert('L').point(lambda x: 0 if x < 150 else 255).convert('RGB'); fn = 'sil_%s.png' % p; im.save(D + '/' + fn); return fn
stack([head('SHEPHERD-32: the test without labels'), text_block(['Black shapes only, his view at 11 m. One row is one mood. Can you tell which is searching, curious, angry? (Answer at the bottom.)'], F(31), bullet=''),
       row([(sil(p), '', DARK) for p in ('curious1', 'curious2', 'curious3', 'curious4')], box=S8), row([(sil(p), '', DARK) for p in ('angry1', 'angry2', 'angry3', 'angry4')], box=S8), row([(sil(p), '', DARK) for p in ('search1', 'search2', 'search3', 'watch')], box=S8),
       text_block(['Answer: top curious, middle angry, bottom searching (its last picture is the normal watching pose).'], F(27), bullet=''),
       head('THE NUMBERS'), text_block(rd('nums32.txt'), F(29), bullet='')], OUT + 'd.jpg')
