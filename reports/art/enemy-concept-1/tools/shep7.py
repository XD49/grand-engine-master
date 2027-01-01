"""SHEPHERD-7: the silhouette sheet of the ONE-ARMED Cross Carrier (four proportions), from the renders of cc7.py (set sil)."""
import os
from PIL import Image
from sheets import Page, W, RED, WORK
from shep4 import R_, fit, tag, row
HAND = 'MY OWN 3D BLOCK MODEL (no AI)'
def cr(n, box): return R_(n).crop(box)
p = Page(40000)
p.title('SHEPHERD-7: ONE ARM, FOUR PROPORTIONS', 'Black on fog, 10 m, beside the player and a roller. Thick legs. No hand: a rotary wrist.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('The fog is thinned so the shape reads', 'Our fog is 19 m. Here the near things use 60 m. In the real fog at 10 m black goes to mid grey. You asked for dark; this is how I got it. It must be solved in the game too (darker metal, or less fog near).'),
           ('Two different readings of your swing, I could not tell which you mean', 'A and C: the tower leans on the back, is thrown over the top, and its HEAVY HEAD beats the ground (it lies on the ground). B and D: the staff drags behind, is twirled over the top, its FOOT stabs the ground, it stands upright and a weight drops down it. The clips show one of each.'),
           ('From the front all four are a cluttered block', 'The arm and the staff sit on one side and cover each other. The front view has no clear shape yet. Only the side view is strong.'),
           ('It may read as a crouching beast', 'Knees backward and a deep stoop keep it away from "a man", but A and C look like an animal on its haunches. B is the least animal, the most machine.'),
           ('The cross is weak in B and D', 'When the staff drags, the crossbar is at the hand and hides in the body. In A and C it stands high over the back and reads at once.'),
           ('Proportion is still block work', 'Boxes and rods. No plates drawn yet: 1 core, 2 modules, 8 plates are in words only at the end.')], sz=38)
names = dict(A='A  OX: low, thick legs. The head beats the ground.', B='B  CRANE: tall, long arm. Twirl, stab, weight drops.',
             C='C  HUNCHBACK: huge back. The head beats the ground.', D='D  GATE: widest stance. Twirl, stab, weight drops.')
for k in 'ABCD':
    p.bar(names[k])
    p.paste(tag(row([cr('s7_%s_carry_side' % k, (150, 60, 1250, 940)), cr('s7_%s_carry_front' % k, (60, 100, 940, 804))]), HAND))
    p.paste(row([cr('s7_%s_plant_side' % k, (150, 60, 1250, 940))]).resize((W // 2, int(880 * (W // 2) / 1100))), x=W // 4)
    p.text('Top: carrying, side and front. Below: at the hit.', sz=34)
p.bar('WHAT DIFFERS')
p.table([['', 'A OX', 'B CRANE', 'C HUNCHBACK', 'D GATE'], ['Hip height', '1.55 m', '2.0 m', '1.5 m', '1.45 m'], ['Leg thickness', '0.50 m', '0.42 m', '0.55 m', '0.60 m'], ['Stance width', '1.6 m', '1.3 m', '1.4 m', '2.1 m'],
         ['Body', 'medium, stoop 40', 'slim, upright 58', 'huge hump, stoop 28', 'wide 1.5 m, stoop 50'], ['Arm', '3.6 m, thick', '4.3 m, slim', '3.6 m, thickest', '3.8 m, thick'], ['Staff', '5.5 m', '6.5 m', '5.0 m', '6.0 m'], ['Head weight', '0.75 m block', '0.6 m', '0.9 m', '0.7 m'], ['Swing', 'head beats ground', 'twirl and stab', 'head beats ground', 'twirl and stab']],
        [330, 390, 390, 410, 400], sz=32)
p.bar('MY PICK: A and B, one of each swing. The clips show these.')
p.bar('1 CORE, 2 MODULES, 8 PLATES (my proposal)')
p.bullets([('Core', 'Mid-body, fire seen through a slot on each flank. Same as decided.'),
           ('Module 1: the ARM DRIVE, at the shoulder', 'The big drum the arm turns on. It swings the staff and, by a cable along the arm, lifts the weight. Broken: the arm hangs, no more blows. It replaces the hoist motor.'),
           ('Module 2: the WALK DRIVE, at the hip', 'One shaft, a flywheel on each side. Broken: it cannot walk. As decided.'),
           ('8 plates', 'Hood 1. Chest 2. Back 2. Shoulder guard 1 (over the arm drive, the thickest). Hip guards 2. Same cover as the Systems page, with the shoulder guard in place of the hoist guard.')], sz=36)
p.save('SHEPHERD7_silhouettes.jpg')
