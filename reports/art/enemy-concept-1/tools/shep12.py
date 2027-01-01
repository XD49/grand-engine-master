"""SHEPHERD-12: the two faith-colour pictures. Reads work/f12_<K|R|P|S|T>_{tq,closeF,closeR,far}.png made by look10.py (mode faith) with tex12.py's atlases on the v03 model."""
import os
from PIL import Image, ImageDraw
from sheets import Page, W, RED, WORK, F, ROOT
from shep4 import R_, fit, row
DK, GY, GO = (30, 32, 36), (90, 95, 105), (150, 105, 20)
SC = [('K', 'a KNIGHT'), ('R', 'b RELIQUARY'), ('P', 'c POURED GOLD'), ('S', 'd SHROUD'), ('T', 'e TEMPERED')]
def big(im, t, col, sz=46):
    d = ImageDraw.Draw(im); f = F(sz, True); tw = d.textlength(t, font=f); d.rectangle((0, 0, tw + 28, sz * 1.36), fill=col); d.text((14, sz * 0.12), t, font=f, fill=(255, 255, 255)); return im
def strip(suf, crop, lab=True, pick='P'): return fit(row([big(R_('f12_%s_%s' % (k, suf)).crop(crop), n, RED if k == pick else DK) if lab else R_('f12_%s_%s' % (k, suf)).crop(crop) for k, n in SC]), W)
N = 'MY OWN 3D MODEL AND PAINT, the same v03 model and camera in every column (no AI, no photo). All words are invented.'
p = Page(40000)
p.title('CRANE: FIVE FAITH COLOURS', 'Olive is out. Same v03 model, same camera. Red label = my pick.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('Paint alone changes little from far away', 'The armour is only a small part of this machine. At 26 m in our real fog (bottom row) four of the five look the same: a dark machine, a red core, a lamp. Colour is a CLOSE-UP choice. If faith must read from far, it needs a SHAPE (see picture 2).'),
           ('Gold sits next to the bronze drives', 'Much gold (b) and the bronze drives become one warm mass: the drives stop standing out. Thin gold (a, c) does not have this problem.'),
           ('Yellow-black drive bands fight gold', 'So in a, b and c the drive bands are BONE WHITE and black. In d they are black. Only e keeps yellow.'),
           ('Red words fight the core', 'In d the litany is dark ox-blood red and does not glow. It is still a second red. The core stays the only red that pulses.'),
           ('Pale plates melt into the fog', 'd SHROUD is the palest: from far the plates vanish and leave a thin frame. It is also the only one that looks different from far.'),
           ('The cloth on KNIGHT is a mock-up', 'Three strips hung under the plates, drawn only for this picture. Not in the model. Real cloth needs its own order.')], sz=34)
p.bar('CLOSE: the shoulder guard (over the arm drive) and the flank')
p.paste(strip('closeR', (150, 20, 750, 700)))
p.bar('THREE-QUARTER FRONT, day look, player for scale')
p.paste(strip('tq', (0, 180, 600, 960), lab=False))
p.bar('FAR: 26 m, in the game\'s own 19 m fog')
p.paste(strip('far', (60, 270, 600, 720), lab=False))
p.text(N, sz=30)
p.save('SHEPHERD12_faith_colours_1.jpg')

p = Page(40000)
p.title('FAITH COLOURS: CLOSE, AND MY PICK', 'The chest and flank, close. Red label = my pick.')
p.bar('THE FIVE, CLOSE ON THE CHEST')
p.paste(strip('closeF', (60, 0, 660, 760)))
p.bar('WHAT EACH ONE IS')
p.bullets([('a KNIGHT', 'Blackened steel. Worn gilt on every plate rim. Cloth strips (mock-up). Risk: it is the closest to "a man in armour", which you ruled out. Without the cloth it is just a dark machine.'),
           ('b RELIQUARY GOLD', 'Gold leaf over black iron, most of it gone, soot in the recesses. The strongest "holy object" read. Risk: the patches can look like camouflage, and the gold swallows the bronze drives.'),
           ('c POURED GOLD (my pick)', 'Dark cast iron. Gold ran into every seam and into the marks when the plate was cast, and set there. It says FOUNDRY and FAITH at once. The gold is thin, so the drives and the core keep their own colour. Dark plates hold in fog.'),
           ('d SHROUD', 'Bone white, with a hand-stencilled litany in dark red and wax seals over the bolts. The most dreadful close up. Risk: second red, and it melts in fog.'),
           ('e TEMPERED (my own)', 'Steel that went through the fire: blue-black plates with heat colours (straw, purple, blue) at the rims, ash-white marks. No gold and no red, so no clash. Risk: the quietest; it can read as plain blue steel.')], sz=34)
p.bar('THE WORDS: FROM ARMY STENCILS TO A LITURGY (all invented)')
p.bullets([('The big number', '07 becomes VII. It still reads at play distance on the shoulder guard.'),
           ('The drives', 'ARM DRIVE becomes HER HAND. WALK DRIVE becomes HER ROAD. "Her" is the Mother foundry.'),
           ('The core', 'CORE becomes HEART. KEEP CLEAR becomes BE POURED. NO STEP becomes KNEEL. FOUNDRY 3 becomes DAUGHTER III.'),
           ('The litany (on d only, so far)', 'MOTHER POUR US. WE ARE HER ORE. NO COLD IN HER. ASH TO ORE, ORE TO HER. SHE WALKS IN US. It can go on any scheme.'),
           ('Risk', 'The liturgy hides what a part does. A player reads WALK DRIVE at once; HER ROAD he must learn. We can keep the plain word small under it.')], sz=34)
p.bar('IF FAITH MUST READ FROM FAR: IT NEEDS SHAPE, NOT PAINT', GO)
p.bullets([('My proposal, for a later order', 'Keep c POURED GOLD as the paint. Add one or two shapes that say faith in the outline: hanging cloth or chains with small cast tokens under the plates, and a ring of cast spikes (a halo) behind the lamp on the staff head. These change the approved outline a little, so they need your yes.'),
           ('A cheaper mix', 'c as the base, plus the litany lines of d in pale ash instead of red. No second red, and the words stay.')], sz=34)
p.text(N, sz=30)
p.save('SHEPHERD12_faith_colours_2.jpg')
