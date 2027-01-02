"""SHEPHERD-29 sheets: the work light on a jointed neck rooted on the body. Two sheets: (a) weak points, raised, looking down, sideways and behind; (b) walk hang, joints and ranges, the light cone.
  python shep29.py <stills dir> <out prefix>      -> <out prefix>a.jpg, <out prefix>b.jpg"""
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'shep26b.py'), encoding='utf-8').read(); src = src[:src.index("rd = lambda fn")]; exec(src)
rd = lambda fn: [l.strip() for l in open(os.path.join(HERE, fn), encoding='utf-8') if l.strip()]; FULL = (0, 0, 800, 800); MID = (150, 110, 710, 670); GREEN = (30, 120, 60)
def wide(fn, lab, col):
    im = Image.open(D + '/' + fn).convert('RGB'); im = im.resize((W, im.height * W // im.width)); d = ImageDraw.Draw(im); tw = d.textlength(lab, font=F(28, True)); d.rectangle((0, 0, tw + 24, 46), fill=col); d.text((12, 7), lab, font=F(28, True), fill=(255, 255, 255)); return im
stack([head('SHEPHERD-29: the lamp on a jointed neck. No lock'), text_block(['Three links on a post on the body frame, at the right shoulder behind the head plate. 4.4 m from the first joint to the lamp. The lamp is the head and the eye.',
                                                                                  'Root on the body, not on the forearm: the hammer arm no longer throws the lamp about, and the lamp can come down in front of a close player.'], F(31), bullet=''),
       head('WEAK POINTS FIRST', RED), text_block(rd('weak29.txt'), F(31)),
       head('(a) RAISED: it watches, and it cranes up to look far'), row([('a1_0790.png', 'WATCHING a player 11 m away: lamp 5.2 m up', GREEN), ('a2_0790.png', 'CRANED UP to search far: lamp 6.1 m up', DARK)], box=MID),
       head('(b) LOOKING DOWN at a player 3 m from its feet'), row([('b1_0790.png', 'REACHES FORWARD AND DOWN: lamp 2.5 m up', GREEN), ('e2_0790.png', 'the same, from its left', DARK)], box=FULL),
       wide('b2_0790.png', 'CLOSE THIRD-PERSON VIEW, camera 2.8 m behind the player: the lamp stays on screen', GREEN),
       head('(c) SIDEWAYS AND BEHIND'), row([('c1_0790.png', 'LEFT: neck curves round', DARK), ('c2_0790.png', 'BEHIND: turns left-about', DARK), ('c3_0790.png', 'RIGHT: head only, arm in the way', RED)], box=MID)], OUT + 'a.jpg')
stack([head('SHEPHERD-29: walk hang, joints, light cone'),
       head('(d) WALKING: the two booms hold an arch, the last joint goes limp, the lamp hangs and swings'), row([('d1_0402.png', 'ITS RIGHT: lamp hangs where it hung before', DARK), ('d2_0402.png', 'FRONT LEFT', DARK)], box=FULL),
       head('(e) THE JOINTS and how far each one turns'), row([('e1_0790.png', 'post, Neck_1, Neck_2, Neck_3, fork, lamp', DARK), ('b1_0790.png', 'folded forward and down', DARK)], box=FULL), text_block(rd('joints29.txt'), F(31), bullet=''),
       head('(f) THE LIGHT CONE'), wide('f1_0790.png', 'OUT OF THE LENS, along the way the head points', GREEN),
       text_block(['The cone starts at the lens (0.48 m wide) and runs along the head\'s forward axis. Drawn here 24 degrees wide: a 5 m spot on a player 11 m away.', 'The width and length are stand-ins. Coder 3 fits the Watcher\'s own numbers.'], F(31), bullet='')], OUT + 'b.jpg')
