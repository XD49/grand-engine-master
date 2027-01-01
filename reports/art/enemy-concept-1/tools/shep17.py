"""SHEPHERD-17: the director's paint (2 Jan): "bone white at the armor", the rest black steel. Pale = the eight plates that can be shot off.
Reads work/f17_<mecha|knight>_<W|D|X>_*.png (look10.py modes body, dist, combo on the v08 models; W plain bone white, D dirty, X = W with three plates hidden) and f16_mecha_P_d* (dark paint, for compare)."""
from PIL import Image, ImageDraw
from sheets import Page, W, RED, F
from shep4 import R_, fit, row
DK = (30, 32, 36); GR = (90, 95, 105)
def big(im, t, col, sz=40):
    d = ImageDraw.Draw(im); f = F(sz, True); tw = d.textlength(t, font=f); d.rectangle((0, 0, tw + 28, sz * 1.36), fill=col); d.text((14, sz * 0.12), t, font=f, fill=(255, 255, 255)); return im
def two(view, crop, lab=True):
    a, b = (R_('f17_%s_W_%s' % (t, view)).crop(crop) for t in ('mecha', 'knight'))
    if lab: big(a, 'A  MECHA', RED); big(b, 'B  KNIGHT', DK)
    return fit(row([a, b]), W)
def s4(view, crop): return fit(row([big(R_('f17_%s_W_%s' % (t, view)).crop(crop), n, c, 34) for t, n, c in (('mecha', 'A', RED), ('knight', 'B', DK))]), W // 2)
def pair(v1, c1, v2, c2):
    a, b = s4(v1, c1), s4(v2, c2); h = min(a.height, b.height); im = Image.new('RGB', (W, h), (233, 231, 225)); im.paste(a.crop((0, 0, W // 2, h)), (0, 0)); im.paste(b.crop((0, 0, W // 2, h)), (W // 2 + 4, 0)); return im
C = (150, 150, 750, 750)
def far(d): return fit(row([big(R_('f17_mecha_W_d%d' % d).crop(C), 'A bone white', RED, 30), big(R_('f17_knight_W_d%d' % d).crop(C), 'B bone white', DK, 30), big(R_('f17_mecha_D_d%d' % d).crop(C), 'A dirty bone', GR, 30), big(R_('f16_mecha_P_d%d' % d).crop(C), 'A all dark', GR, 30)]), W)
p = Page(30000)
p.title('CRANE: BONE ARMOUR, BLACK STEEL', 'Pale = the eight plates that can be shot off. Everything else is black steel.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('At 20 m in the fog the pale plates are gone', 'They take the colour of the fog. The machine reads by its black frame, its lamp and its smoke. Dirty plates do not fix it: they are a little greyer, not clearer.'),
           ('At 12 m it works', 'Pale plates on a black frame read, and it is not a white machine: frame, legs, arm and staff stay black.'),
           ('From the front the armour hardly shows', 'The plates sit on the sides, top and back. Facing the player in a wind-up, he sees mostly black steel. The paint tells "shoot here" from the side, not head on.'),
           ('Shot off works well', 'A lost plate leaves black steel and the hot core showing. The change is clear close up and at 12 m.'),
           ('A and B', 'B has larger smooth plates, so it shows more white and reads a little better far away. A shows more black between its panels.'),
           ('What I painted', 'Pale: the eight plates only (hood, body front, body back, both flanks, shoulder guard, both hip guards). No words, no red: the core is the only red. The drives lost their paint and are black. Base is the forged steel the body already had; no gold.')])
p.bar('1. THE WHOLE MACHINE')
p.paste(two('tq', (0, 130, 920, 1250)))
p.bar('2. LEFT SIDE, and RIGHT SIDE'); p.paste(pair('left', (60, 130, 840, 900), 'rleg', (40, 130, 820, 900)))
p.bar('3. BACK'); p.paste(two('back', (0, 150, 900, 800), lab=False))
p.bar('4. THREE PLATES SHOT OFF: hood, left flank, left hip guard', RED)
p.paste(fit(row([big(R_('f17_mecha_W_tq').crop((0, 250, 920, 1170)), 'all eight', DK, 34), big(R_('f17_mecha_X_tq').crop((0, 250, 920, 1170)), 'three gone', RED, 34), big(R_('f17_mecha_X_left').crop((0, 0, 900, 900)), 'three gone, left side', RED, 34)]), W))
p.bar('5. IN THE GAME\'S FOG, 12 m AWAY', RED); p.paste(far(12))
p.bar('6. IN THE GAME\'S FOG, 20 m AWAY', RED); p.paste(far(20))
p.text('Fog as in the game (19 m). The grey figure is 1.8 m.', 36)
p.bar('7. IN A WIND-UP, as the player sees it from 5 m')
p.paste(fit(row([big(R_('f17_mecha_W_wind606').crop((160, 0, 1120, 720)), 'wind-up 1', DK, 34), big(R_('f17_mecha_W_wind640').crop((320, 0, 1280, 720)), 'wind-up 2', DK, 34)]), W))
p.text('MY OWN 3D MODELS AND PAINT (no AI, no photo).', 30)
p.save('SHEPHERD17_bone_armour.jpg')
