"""SHEPHERD-13: the two pictures for the modelled armour. Picture 1 = A mecha hard surface against B knight trial, same camera. Picture 2 = the five faith paints on both.
Reads work/f13_<mecha|knight>_<K|R|P|S|T>_{tq,front,back,left,right}.png made by look10.py (mode ab) on the v05 models."""
from PIL import Image, ImageDraw
from sheets import Page, W, RED, F
from shep4 import R_, fit, row
DK = (30, 32, 36)
SC = [('K', 'a KNIGHT STEEL'), ('R', 'b RELIQUARY'), ('P', 'c POURED GOLD'), ('S', 'd SHROUD'), ('T', 'e TEMPERED')]
def big(im, t, col, sz=46):
    d = ImageDraw.Draw(im); f = F(sz, True); tw = d.textlength(t, font=f); d.rectangle((0, 0, tw + 28, sz * 1.36), fill=col); d.text((14, sz * 0.12), t, font=f, fill=(255, 255, 255)); return im
def pair(view, crop, paint='K', lab=True):
    a, b = (R_('f13_%s_%s_%s' % (t, paint, view)).crop(crop) for t in ('mecha', 'knight'))
    if lab: big(a, 'A  MECHA HARD SURFACE', RED, 40); big(b, 'B  KNIGHT (trial)', DK, 40)
    return fit(row([a, b]), W)
def five(t, view, crop, pick=None, lab=True): return fit(row([big(R_('f13_%s_%s_%s' % (t, k, view)).crop(crop), n, RED if k == pick else DK, 40) if lab else R_('f13_%s_%s_%s' % (t, k, view)).crop(crop) for k, n in SC]), W)
N = 'MY OWN 3D MODELS AND PAINT (no AI, no photo). Same body, same camera in both columns. General styles only: no existing design, emblem or marking set was copied. All words are invented.'

p = Page(40000)
p.title('CRANE ARMOUR: A MECHA or B KNIGHT', 'The plates are real modelled shapes now, not paint. Red label = my pick.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('From 12 m and more, A and B look almost the same', 'The armour is a small part of this machine and the outline of each plate is the one you approved. The difference lives inside the plates, so you see it from about 8 m and closer.'),
           ('A is stepped blocks, not yet wild mecha', 'Each plate is now 6 to 13 separate blocks, 4 to 28 cm deep, with chamfers, real gaps, vent ribs, cups and hinge blocks. The big outline did not change. Fins or wings that break the outline are the next step, and they change the silhouette you approved, so I did not do them unasked.'),
           ('B reads as old boiler plate more than as a knight', 'The keel, the flutes and the lames are there, but they are shallow at this triangle count and the dark steel hides them. The gilt lines carry most of it. The helm is the one part that pushes towards "a man in armour", which you ruled out.'),
           ('Dark paint hides the modelling', 'On blackened steel the new shapes mostly vanish in our light. Picture 2 shows it: pale paint shows the forms best.'),
           ('The chest is the plate you see least', 'The body leans forward, so the breastplate faces the ground. The hip guard, the flanks and the back are what the player sees.'),
           ('More triangles', 'v03 and v04: 6,368. A: 7,780. B: 8,394. Both under the 9,000 we kept for this machine.'),
           ('Not in Unity yet', 'Both are checked in Blender only.')], sz=34)
p.bar('LEFT SIDE: the hip guard over the walk drive, the flank door over the core')
p.paste(pair('left', (60, 130, 840, 900)))
p.bar('BACK: the back plate')
p.paste(pair('back', (60, 120, 840, 900), lab=False))
p.bar('FRONT, from where the player stands: the breastplate and the hood')
p.paste(pair('front', (0, 0, 780, 780), lab=False))
p.bar('THREE-QUARTER, player for scale: from here they are nearly the same')
p.paste(pair('tq', (0, 180, 860, 960), lab=False))
p.bar('MY VIEW: A', RED)
p.bullets([('A fits the machine', 'Blocks, vents and hinges say "built in a foundry". They also say which plate comes off: every plate is a clear separate kit part.'),
           ('B fights the rule', 'Knight armour is made for a human body. On this body it only reads where the plate is big and flat (hip, back). I would keep B as PAINT and trim (gilt edges, rivets), on the A shapes.'),
           ('Both keep the game', 'Same names, pivots and clip frames as v04. Four plates round the core, two drives in the open, every plate held off the body on posts.')], sz=34)
p.text(N, sz=30)
p.save('SHEPHERD13_armour_A_vs_B.jpg')

p = Page(40000)
p.title('FAITH PAINT ON THE NEW SHAPES', 'Five paints on A (top rows) and on B (below). Same camera. Red label = my pick.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('Four of five are dark, and dark hides the shapes', 'a, b, c and e all end as "a dark machine". Only d SHROUD shows the modelled forms, because pale plates catch shadow.'),
           ('SHROUD melts in fog and adds a second red', 'It is the best for shape and the worst for reading from far. Its red words are dull ox-blood; the core stays the only red that pulses.'),
           ('RELIQUARY still looks like camouflage', 'The gold patches break up the new blocks instead of showing them.'),
           ('Gold lines are thin at game size', 'On a and c the gold sits in the seams. From 8 m it is a faint glint, not a colour.')], sz=34)
p.bar('A  MECHA: left side')
p.paste(five('mecha', 'left', (250, 250, 810, 850), pick='P'))
p.bar('A  MECHA: back')
p.paste(five('mecha', 'back', (160, 180, 760, 800), lab=False))
p.bar('B  KNIGHT: left side')
p.paste(five('knight', 'left', (250, 250, 810, 850), pick='K'))
p.bar('B  KNIGHT: back')
p.paste(five('knight', 'back', (160, 180, 760, 800), lab=False))
p.bar('MY PICK', RED)
p.bullets([('On A: c POURED GOLD', 'Dark cast iron, gold set in the seams and marks. Foundry and faith at once, and the drives and the core keep their own colour.'),
           ('On B: a KNIGHT STEEL', 'It is what the trial asked for. Blackened steel, worn gilt on rims and flutes.'),
           ('If the shapes must show: mix', 'Keep the plates dark, and paint two or three blocks per plate in SHROUD bone white (the hip beam, a shoulder block). The pale blocks show the form; the machine stays dark in fog. I can show this next if you want it.')], sz=34)
p.text(N, sz=30)
p.save('SHEPHERD13_faith_paint_on_shapes.jpg')
