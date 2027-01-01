"""SHEPHERD-8: armour on the chosen CRANE (variant B of cc7.py): 8 plates, 1 core, 2 modules, plus three candidate places. Renders from cc7.py (set plates, and again with EXTRA=1)."""
import os, json
from PIL import Image, ImageDraw
from sheets import Page, W, RED, WORK, F
from shep4 import R_, fit, tag, row
HAND = 'MY OWN 3D BLOCK MODEL (no AI)'
def cr(n, box): return R_(n).crop(box)
# ---------------------------------------------------------------- plates
NAMES = {'1': 'hood', '2': 'chest up', '3': 'chest low', '4': 'back up', '5': 'back low', '6': 'shoulder guard', '7': 'hip guard', '8': 'hip guard', 'C': 'CORE', 'M1': 'ARM DRIVE', 'M2': 'WALK DRIVE'}
def lab(n, keys):
    im = R_(n).convert('RGB'); d = ImageDraw.Draw(im); L = json.load(open(os.path.join(WORK, n + '.json')))
    for k in keys:
        x, y = L[k]; t = k; f = F(40, True); tw = d.textlength(t, font=f); col = (20, 60, 140) if k.isdigit() else ((200, 30, 20) if k == 'C' else ((190, 90, 0) if k in 'AT' else (0, 110, 85)))
        d.rectangle((x - tw / 2 - 10, y - 26, x + tw / 2 + 10, y + 26), fill=col); d.text((x - tw / 2, y - 24), t, font=f, fill=(255, 255, 255))
    return im.crop((100, 120, 1200, 1300))
p = Page(40000)
p.title('SHEPHERD-8: ARMOUR ON THE CRANE', 'Blue = the 8 plates. Green = the two machines. Red = core. The body is the one in the clip.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('From the arm side two round guards hide the rest', 'The shoulder guard and the hip guard are big discs. Behind them the chest and back plates cannot be seen.'),
           ('Chest and back pairs read as one plate each', 'Two slabs in a row with a gap. At 30 m the gap closes.'),
           ('The hood is weak', 'A small wedge on top of the body, behind the arm. It covers nothing and is hard to find.'),
           ('Legs, arm and staff carry no armour in the 8', 'They are the biggest shapes he sees. The last picture shows three more places, in orange. They would make 11, or they take the place of the hood and one of each pair.'),
           ('Where plates sit is my proposal', 'The Systems page was written for the no-arm body. I kept its cover rules; the shoulder guard stands in for the hoist guard.')], sz=38)
p.bar('1. SIDE: plates on')
p.paste(tag(fit(lab('p9_carry_on_side', ['6', '8']), 1500), HAND), x=210)
p.bar('2. THREE-QUARTER: plates on')
p.paste(fit(lab('p9_carry_on_front34', ['6', '8', '2', '3']), 1500), x=210)
p.bar('3. THE OTHER SIDE, AND FROM BEHIND')
p.paste(row([fit(lab('p9_carry_on_far', ['1', '2', '3', '4', '5', '7']), 940), fit(lab('p9_carry_on_back34', ['4', '5', '7']), 940)]))
p.bar('4. ALL PLATES SHOT OFF: the two machines and the core slot')
p.paste(row([fit(lab('p9_carry_off_side', ['M1', 'M2', 'C']), 940), fit(lab('p9_carry_off_front34', ['M1', 'M2']), 940)]))
p.bar('5. PLANTED AND HAMMERING: plates on, plates off')
p.paste(row([fit(lab('p9_plant_on_side', ['6', '8']), 940), fit(lab('p9_plant_off_side', ['M1', 'M2', 'C']), 940)]))
p.bar('WHAT COVERS WHAT')
p.table([['No', 'Plate', 'Covers'], ['1', 'Hood', 'nothing'], ['2, 3', 'Chest, upper and lower', 'the core, from the front'], ['4, 5', 'Back, upper and lower', 'the core, from behind'], ['6', 'Shoulder guard, the thickest', 'M1, the ARM DRIVE'], ['7, 8', 'Hip guards, one each side', 'M2, the WALK DRIVE (a flywheel each side)']], [200, 800, 920], sz=34)
p.bullets([('CORE', 'Mid-body. Its fire shows through a slot on each flank, open all the time.'),
           ('M1 ARM DRIVE', 'The drum the arm turns on. It swings the staff and hauls the weight up by a cable. Broken: the arm hangs, no more blows, no more rollers woken.'),
           ('M2 WALK DRIVE', 'One shaft through the hips, a flywheel on each side, seen turning when it walks. Broken: it cannot walk.')], sz=36)
p.bar('6. WHERE MORE ARMOUR READS BEST (orange, my proposal, not in the 8)')
p.paste(row([fit(lab('p9x_carry_on_side', ['A', 'T']), 940), fit(lab('p9x_plant_on_side', ['A', 'T']), 940)]))
p.bullets([('A: arm guard', 'A long slab on the upper arm. The arm is the biggest moving shape; armour here is seen in every swing.'),
           ('T: thigh plates', 'One on the outside of each leg. They make the legs read heavier without making them thicker.'),
           ('The count', 'With these it is 11. To stay at 8: drop the hood, make chest one plate and back one plate, and add A and the two T.')], sz=36)
p.save('SHEPHERD8_crane_armour.jpg')
