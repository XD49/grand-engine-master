"""SHEPHERD-16b: SHROUD on the whole machine (eight plates, detailed body): A mecha against B knight, then honestly in the game's fog at 12 m and 20 m, then the MIX idea on A.
Reads work/f16_<mecha|knight>_<S|M|P>_*.png (look10.py modes body and dist on the v08 models with env ARMOUR_TEX / YELLOW_TEX)."""
from PIL import Image, ImageDraw
from sheets import Page, W, RED, F
from shep4 import R_, fit, row
DK = (30, 32, 36)
def big(im, t, col, sz=40):
    d = ImageDraw.Draw(im); f = F(sz, True); tw = d.textlength(t, font=f); d.rectangle((0, 0, tw + 28, sz * 1.36), fill=col); d.text((14, sz * 0.12), t, font=f, fill=(255, 255, 255)); return im
def two(view, crop, lab=True):
    a, b = (R_('f16_%s_S_%s' % (t, view)).crop(crop) for t in ('mecha', 'knight'))
    if lab: big(a, 'A  MECHA + SHROUD', RED); big(b, 'B  KNIGHT + SHROUD', DK)
    return fit(row([a, b]), W)
def far(d): return fit(row([big(R_('f16_mecha_S_d%d' % d).crop((150, 150, 750, 750)), 'A shroud', RED, 34), big(R_('f16_knight_S_d%d' % d).crop((150, 150, 750, 750)), 'B shroud', DK, 34), big(R_('f16_mecha_P_d%d' % d).crop((150, 150, 750, 750)), 'A poured gold (dark)', (90, 95, 105), 34)]), W)
p = Page(30000)
p.title('CRANE IN SHROUD', 'Bone white armour on the whole machine. Eight plates, detailed body. A mecha and B knight.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('At 20 m in the fog the armour is gone', 'Pale plates are the colour of the fog. What is left is the dark frame: the machine looks thinner and lighter, not bigger. Row 5 shows it beside the dark paint.'),
           ('At 12 m it reads, but as a pale machine', 'Less heavy and less threatening than dark steel. It also loses the split we want: dark body, armour over it, drives marked. Here the armour is the quiet part.'),
           ('Close up it is the best of the five for story', 'Wax seals, litany lines, stained cloth white. It looks old and holy. That is its case.'),
           ('The MIX keeps too little', 'Dark plates with a few bone white blocks: from 12 m the blocks are small flecks. It reads as the dark paint with chips. It would need whole plates in white (hood and shoulder guard, say) to count.'),
           ('A and B differ least in this paint', 'White flattens the plate shapes. My pick stays A, and dark.')])
p.bar('1. THE WHOLE MACHINE')
p.paste(two('tq', (0, 130, 920, 1250)))
def s4(view, crop): return fit(row([big(R_('f16_%s_S_%s' % (t, view)).crop(crop), n, c, 34) for t, n, c in (('mecha', 'A', RED), ('knight', 'B', DK))]), W // 2)
def pair(v1, c1, v2, c2):
    a, b = s4(v1, c1), s4(v2, c2); h = min(a.height, b.height); im = Image.new('RGB', (W, h), (233, 231, 225)); im.paste(a.crop((0, 0, W // 2, h)), (0, 0)); im.paste(b.crop((0, 0, W // 2, h)), (W // 2 + 4, 0)); return im
p.bar('2. LEFT SIDE, and RIGHT SIDE'); p.paste(pair('left', (60, 130, 840, 900), 'rleg', (40, 130, 820, 900)))
p.bar('3. BACK'); p.paste(two('back', (0, 150, 900, 800), lab=False))
p.bar('4. IN THE GAME\'S FOG, 12 m AWAY', RED); p.paste(far(12))
p.bar('5. IN THE GAME\'S FOG, 20 m AWAY', RED); p.paste(far(20))
p.text('Fog as in the game (19 m). The grey figure is 1.8 m. The right picture is the same machine in dark poured gold, for compare.', 36)
p.bar('6. THE MIX ON A: dark plates, bone white blocks')
p.paste(fit(row([big(R_('f16_mecha_M_tq').crop((0, 250, 920, 1170)), 'MIX, close', DK, 34), big(R_('f16_mecha_M_left').crop((0, 0, 900, 900)), 'left side', DK, 34), big(R_('f16_mecha_M_d12').crop((150, 150, 750, 750)), 'at 12 m', DK, 34), big(R_('f16_mecha_M_d20').crop((150, 150, 750, 750)), 'at 20 m', DK, 34)]), W))
p.text('MY OWN 3D MODELS AND PAINT (no AI, no photo). All words on the plates are invented.', 30)
p.save('SHEPHERD16_shroud.jpg')
