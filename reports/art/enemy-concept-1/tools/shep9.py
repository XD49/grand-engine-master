"""SHEPHERD-9: the Crane's core behind BODY PLATES, and how each weak point sits under its plate.
Renders from cc7.py (set armour, variant B). Two phone sheets: core + cutaway, and the two modules."""
import os, json
from PIL import Image, ImageDraw
from sheets import Page, W, RED, WORK, F
from shep4 import R_, fit, tag, row
HAND = 'MY OWN 3D BLOCK MODEL (no AI)'
COL = dict(C=(200, 30, 20), M1=(0, 110, 85), M2=(0, 110, 85))
def pic(n, keys=(), crop=(0, 120, 1300, 1000), names=None):
    im = R_(n).convert('RGB'); d = ImageDraw.Draw(im); L = json.load(open(os.path.join(WORK, n + '.json')))
    for k in keys:
        x, y = L[k]; t = (names or {}).get(k, k); f = F(44, True); tw = d.textlength(t, font=f); col = COL.get(k, (20, 60, 140))
        d.rectangle((x - tw / 2 - 12, y - 30, x + tw / 2 + 12, y + 30), fill=col); d.text((x - tw / 2, y - 27), t, font=f, fill=(255, 255, 255))
    return fit(im.crop(crop), W)
def ghost(a, b, crop, keys, names):
    on = R_(a).convert('RGB'); off = R_(b).convert('RGB'); im = Image.blend(off, on, 0.30); d = ImageDraw.Draw(im); L = json.load(open(os.path.join(WORK, b + '.json')))
    for k in keys:
        x0, y0 = L[k]; t = names[k]; f = F(40, True); tw = d.textlength(t, font=f); x = max(x0 - 330, 150 + tw / 2 + 30); y = y0 + dict(C=0, M1=-60, M2=60)[k]; d.line((x, y, x0, y0), fill=COL[k], width=6); d.ellipse((x0 - 10, y0 - 10, x0 + 10, y0 + 10), fill=COL[k]); d.rectangle((x - tw / 2 - 12, y - 28, x + tw / 2 + 12, y + 28), fill=COL[k]); d.text((x - tw / 2, y - 25), t, font=f, fill=(255, 255, 255))
    return fit(im.crop(crop), W)
def sight(n):
    im = R_(n).convert('RGB').crop((320, 180, 960, 540)).resize((1920, 1080), Image.LANCZOS); d = ImageDraw.Draw(im); cx, cy = 960, 540
    for a, b in (((cx - 46, cy), (cx - 14, cy)), ((cx + 14, cy), (cx + 46, cy)), ((cx, cy - 46), (cx, cy - 14)), ((cx, cy + 14), (cx, cy + 46))): d.line((a, b), fill=(255, 255, 255), width=5)
    return im
def steps(p, nm, key, names, cap):
    for i, t in enumerate(cap): p.bar(t); p.paste(pic('a10_%s_%d' % (nm, i), (key,) if i == 2 else (), names=names) if i else tag(pic('a10_%s_0' % nm), HAND))

p = Page(40000)
p.title('SHEPHERD-9: THE CORE BEHIND BODY PLATES', 'Blue = armour plate. Red = core. Green = the two machines. The Crane as in the clip.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('On the arm side the body plate is almost hidden', 'The shoulder guard and the hip guard sit in front of that flank. The core window on that side is a narrow gap between two discs. From the other three sides it is wide open.'),
           ('From the front the planted staff stands in the way', 'While it hammers, the staff and the weight cover part of the breastplate. He has to shoot past them or go round.'),
           ('The core is a small target', 'A ball 0.54 m across in a window about 1.1 by 0.75 m. The 15 m picture is zoomed in 3 times so you can see it; without zoom the core is a dot. That may be right for a hard game; it is not tuned.'),
           ('No glow at the seams yet', 'With all plates on, nothing shows where the core is. A faint light in the plate seams is the plan; it is not drawn.'),
           ('The plate falls in two clean halves', 'A stand-in. The real break needs a crack, sparks and a drop that reads as heavy.'),
           ('Blocks, flat colours', 'This shows where things sit and how big they are. It is not the look.')], sz=38)
p.bar('THE WHOLE BODY, PLATES GHOSTED: all three inside at once')
p.paste(tag(ghost('a10_all_side_on', 'a10_all_side_off', (150, 60, 1150, 1000), ['C', 'M1', 'M2'], dict(C='CORE', M1='ARM DRIVE', M2='WALK DRIVE')), HAND))
p.text('The torso is a cage: two blocks, a spine, four posts, two ribs. The core hangs in the middle. Body plates close the cage on all four sides.', sz=36)
steps(p, 'coreS', 'C', dict(C='CORE'), ['CORE 1: body plate on. Nothing to shoot.', 'CORE 2: the plate cracks and falls', 'CORE 3: a window on that side. Now he can shoot the core.'])
p.bar('CORE FROM 15 m, zoomed in 3 times')
p.paste(sight('a10_coreS_sight'))
p.text('The core is 0.54 m across. The window is about 1.1 m by 0.75 m. Cage bars cross it.', sz=36)
p.bar('THE COUNT: still 8')
p.table([['No', 'Plate', 'Covers', 'Size'], ['1', 'Hood', 'nothing', 'small'], ['2', 'Body front (breastplate)', 'the core, from the front', '1.3 x 0.9 m'], ['3', 'Body back', 'the core, from behind', '1.5 x 0.95 m'], ['4', 'Body flank, arm side', 'the core, from that side', '1.25 x 0.8 m'], ['5', 'Body flank, far side', 'the core, from that side', '1.25 x 0.8 m'],
         ['6', 'Shoulder guard, the thickest', 'the ARM DRIVE', '1.35 m disc'], ['7, 8', 'Hip guards', 'the WALK DRIVE, one flywheel each', '1.4 m discs']], [150, 620, 720, 430], sz=32)
p.bullets([('Flanks are their own plates', 'Four body plates, one per side. Break the one facing you and the core is open to you, and only from there.'),
           ('What changed', 'The two chest slabs became one breastplate, the two back slabs one back plate. The two freed plates became the flanks. The fire slot that was always open is gone.'),
           ('If the hood should go', 'It covers nothing. It could become an arm guard instead. Say if you want that.')], sz=36)
p.save('SHEPHERD9_core_body_plates.jpg')

p = Page(40000)
p.title('SHEPHERD-9: THE TWO MACHINES UNDER THEIR PLATES', 'Arm drive under the shoulder guard. Walk drive under a hip guard.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('Both guards are the same round disc', 'Shoulder guard and hip guard look alike. He cannot tell which machine is under which without learning it. They need different shapes.'),
           ('Both machines are plain drums', 'A green disc each. The arm drive should show a gear ring and the cable drum; the walk drive spokes and a crank. Not drawn.'),
           ('The walk drive has two sides', 'One flywheel under each hip guard. I assume breaking either flywheel stops the walk. Systems must say.'),
           ('While the staff drags, it crosses both guards', 'These pictures are of the planted pose, where both are clear. In the walk, seen from the arm side, the staff runs across them.')], sz=38)
steps(p, 'arm', 'M1', dict(M1='ARM DRIVE'), ['ARM DRIVE 1: shoulder guard on', 'ARM DRIVE 2: the guard cracks and falls', 'ARM DRIVE 3: the drum the arm turns on, 1.0 m across'])
p.bar('ARM DRIVE FROM 15 m, zoomed in 3 times')
p.paste(sight('a10_arm_sight'))
steps(p, 'hip', 'M2', dict(M2='WALK DRIVE'), ['WALK DRIVE 1: hip guard on', 'WALK DRIVE 2: the guard cracks and falls', 'WALK DRIVE 3: the flywheel, 1.1 m across, turning when it walks'])
p.bar('WALK DRIVE FROM 15 m, zoomed in 3 times')
p.paste(sight('a10_hip_sight'))
p.bullets([('Arm drive broken', 'The arm hangs. No more blows, no more rollers woken.'), ('Walk drive broken', 'It cannot walk. It can still hammer where it stands.')], sz=36)
p.save('SHEPHERD9_modules_under_plates.jpg')
