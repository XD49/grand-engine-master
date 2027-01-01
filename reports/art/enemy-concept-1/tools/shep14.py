"""SHEPHERD-14: two pictures. 1 = the TWO OPTIONS (A mecha, B knight), each a full look with its best paint, a strip of other paints under each.
2 = the BODY under the armour, shared by both: pipes, ladders, rams, boxes, sized to a person.
Reads work/f14_<mecha|knight>_{tq,legs,rleg,arm,armin,back,left}.png (look10.py mode body, v06 models) and work/f13_* for the paint strips (v05: armour paint only)."""
import sys
from PIL import Image, ImageDraw
from sheets import Page, W, RED, F
from shep4 import R_, fit, row
DK = (30, 32, 36); CHECK = sys.argv[1] if len(sys.argv) > 1 else ''
SC = [('K', 'knight steel'), ('R', 'reliquary'), ('P', 'poured gold'), ('S', 'shroud'), ('T', 'tempered')]
def big(im, t, col, sz=46):
    d = ImageDraw.Draw(im); f = F(sz, True); tw = d.textlength(t, font=f); d.rectangle((0, 0, tw + 28, sz * 1.36), fill=col); d.text((14, sz * 0.12), t, font=f, fill=(255, 255, 255)); return im
def two(view, crop, lab=True):
    a, b = (R_('f14_%s_%s' % (t, view)).crop(crop) for t in ('mecha', 'knight'))
    if lab: big(a, 'A  MECHA + POURED GOLD', RED, 40); big(b, 'B  KNIGHT + KNIGHT STEEL', DK, 40)
    return fit(row([a, b]), W)
def strip(t, used): return fit(row([big(R_('f13_%s_%s_left' % (t, k)).crop((150, 200, 800, 850)), n + (' (shown)' if k == used else ''), RED if k == used else DK, 44) for k, n in SC]), W)
N = 'MY OWN 3D MODELS AND PAINT (no AI, no photo). General styles only: no existing design, emblem or marking set was copied. All words are invented.'

p = Page(40000)
p.title('CRANE: TWO OPTIONS', 'A mecha or B knight. EIGHT plates. Same detailed body under both. Fog as in the stills (42 m).')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('From here the two still look alike', 'Same body, same plate outlines. The choice is about the feel up close, and about the paint.'),
           ('The new small details are small on purpose', 'A rung is 30 cm, a hand wheel 20 cm. At 12 m in fog they are a texture of light lines, not shapes. They work from about 8 m and closer. Picture 2 shows them close.'),
           ('B still reads as boiler plate with gold lines', 'And its helm pushes towards "a man in armour". My pick stays A.'),
           ('The eighth plate hides the right thigh', 'With a guard on both hips, the ladders and pipes on both thighs show only from behind and below. The staff also hangs in front of the right guard.'),
           ('More triangles again', 'A: 10,134. B: 10,884, with eight plates. Before the details, seven plates: 7,780 and 8,394. Picture 2 has the budget.')], sz=34)
p.bar('THE TWO OPTIONS, a 1.8 m figure beside them')
p.paste(two('tq', (0, 130, 920, 1250)))
p.bar('LEFT SIDE')
p.paste(two('left', (60, 130, 840, 900), lab=False))
p.bar('RIGHT SIDE: the eighth plate, a hip guard like the left one')
p.paste(two('rleg', (0, 100, 860, 900), lab=False))
p.bar('A: other paints (small, the armour only)'); p.paste(strip('mecha', 'P'))
p.bar('B: other paints (small, the armour only)'); p.paste(strip('knight', 'K'))
p.text('The paint strips were rendered before the body details were added. They show seven plates; the eighth takes the same paint as the left hip guard.', sz=30)
p.text(N, sz=30)
p.save('SHEPHERD14_two_options.jpg')

p = Page(40000)
p.title('THE BODY UNDER THE ARMOUR', 'Shared by A and B. Every small part is sized to a person, so the machine reads huge.')
p.bar('WEAK POINTS FIRST', RED)
p.bullets([('It is a first layer, not yet "a lot"', 'About 55 small parts were added. The legs and the arm carry them; the body core is hidden by the armour, so little was added there.'),
           ('The shins and the forearm got little', 'The shin folds into the thigh with 1 cm to spare, and the lamp chain hangs beside the forearm. My first try put cables and a ladder there and it cut the step height from 1.2 m to 0.5 m. I took them off again.'),
           ('The staff shaft stays bare', 'The weight slides along the whole shaft, so nothing can stand on it. Only bolts and a warning plate on the weight and the anvil.'),
           ('The feed pipes from the core to the drives are still the old glowing lines', 'They are thin. Making them thick pipes is next if you want it.'),
           ('Rivet lines and seams are texture only', 'One pixel is 1.6 cm at our density, so a rivet is one or two pixels. It reads as grain, not as rivets, unless you stand next to the foot.'),
           ('Both thighs are hidden by the hip guards', 'Eight plates: their ladders and pipes show only from behind and below.'),
           ('Checks', CHECK or 'See the report.')], sz=34)
def one(v, crop, t='mecha'): return R_('f14_%s_%s' % (t, v)).crop(crop)
p.bar('LEGS, a 1.8 m figure beside the foot')
p.text('Grab rail on the toe cap. Small ram and cables on the left shin. Bolt heads on the sole, ankle and knee.', sz=32)
p.paste(fit(one('legs', (0, 200, 1000, 1000)), W))
p.bar('RIGHT LEG')
p.text('The new right hip guard covers the thigh ladder and pipes. What still shows: the hose loop, bolts, the grab rails.', sz=32)
p.paste(fit(one('rleg', (0, 150, 900, 900)), W))
p.bar('THE ARM')
p.text('Left: a ladder on the outside, pipes under it. Right: box, hand wheel and warning plate on the inside.', sz=32)
p.paste(fit(row([one('arm', (0, 0, 900, 900)), one('armin', (0, 130, 620, 750))]), W))
p.bar('BACK')
p.text('The arm with its ladder and hand wheel. Boxes and lines between the back plate and the hood.', sz=32)
p.paste(fit(one('back', (0, 0, 900, 780)), W))
p.bar('WHAT WAS ADDED, and its size')
p.table([('Part', 'Where', 'Size'), ('Ladder', 'both thighs, upper arm', 'rungs 20 to 28 cm wide, 30 cm apart'), ('Pipes with clamps', 'thighs, under the arm', '6 to 7 cm thick'), ('Cable bundles', 'left shin, forearm', '4 to 5 cm each'),
         ('Small ram', 'left shin', '12 cm barrel'), ('Hose loop', 'the big ram on each thigh', '6 cm'), ('Grab rail', 'each toe cap, front of the neck', '11 cm high'),
         ('Hand wheel', 'arm, neck hatch, drain cock', '20 cm'), ('Junction box, hatch', 'thighs, arm, back', '18 to 30 cm'), ('Bolt heads', 'knees, ankles, soles, wrist, weight', '5 to 8 cm'), ('Warning plate', 'thighs, arm, weight', '10 to 30 cm')], (430, 800, 690), sz=32)
p.bar('BUDGET, frank')
p.table([('Version', 'A', 'B'), ('Before the details, 7 plates (v05)', '7,780', '8,394'), ('NEAR, as shown, 8 plates (v06)', '10,134', '10,884'), ('FAR, my estimate: details off, armour as one slab a plate', 'about 6,500', 'about 6,500')], (1000, 460, 460), sz=34)
p.bullets([('The details cost 2,036 triangles', 'Ladders about 600, pipes and cables about 750, the rest about 700. The eighth plate costs 318 on A and 454 on B.'),
           ('A far version is not built', 'It would be the v04 model plus a plain eighth plate: same outline, same pivots. Switch at about 15 m; in 19 m fog nobody sees the change.'),
           ('More is possible', 'Doubling the small parts would put the near version near 13,000. That is your call.')], sz=34)
p.text(N, sz=30)
p.save('SHEPHERD14_body_details.jpg')
