"""SHEPHERD-2: the three Shepherd looks redrawn for the decided roller (0.9 m spiked mine, furnace door eye, magnets).
Own drawings (Pillow), no AI. Run: python shep_sheets.py [looks|boxes|all]"""
import sys, math, random
from PIL import Image, ImageDraw
import bodies as B, mine as M
from bodies import S, man, lerp, INK, CORE, LAMP
from sheets import Page, F, W, GREY, RED, HIT
from body_sheets import strip, glow, SKY, SNOW, FOG, fogt
from mine_sheets import U, snow, at, GREYU

OR = (190, 90, 10); BL = (40, 90, 150)

# ---------------------------------------------------------------- look A, recut: no robe skirt, no bell shape
def vested(c, lift=0.0):
    for hx in (-0.14, 0.14):
        c.limb([(hx, 1.0), (hx - 0.03, 0.55), (hx + 0.02, 0.1)], 0.2); c.foot(hx + 0.08, 0.5, 0.1)
    c.poly([(-0.36, 0.62), (0.36, 0.62), (0.36, 1.98), (-0.36, 1.98)])
    c.cut([(-0.36, 1.12), (0.36, 1.12)]); c.cut([(0.0, 0.62), (0.0, 1.12)]); c.cut([(-0.36, 1.78), (0.36, 1.78)])
    c.window(0.0, 1.45, 0.3, 0.26, 0.1)
    c.ell(-0.3, 1.98, 0.2, 0.13); c.ell(0.3, 1.98, 0.2, 0.13)
    c.ell(0.03, 2.22, 0.13, 0.17); c.poly([(-0.1, 2.32), (0.03, 2.68), (0.16, 2.32)]); c.ring(0.02, 2.27, 0.44, teeth=24)
    sx = 0.85
    c.limb([(sx, lift + 0.3), (sx, 3.0 + lift), (sx + 0.1, 3.14 + lift), (sx + 0.3, 3.16 + lift)], 0.06)
    c.poly([(sx - 0.14, lift), (sx + 0.14, lift), (sx + 0.1, lift + 0.42), (sx - 0.1, lift + 0.42)])            # iron shoe
    c.limb([(sx + 0.3, 3.16 + lift), (sx + 0.3, 2.95 + lift)], 0.02)
    c.poly([(sx + 0.16, 2.95 + lift), (sx + 0.44, 2.95 + lift), (sx + 0.38, 2.68 + lift), (sx + 0.22, 2.68 + lift)]); c.core(sx + 0.3, 2.82 + lift, 0.07, LAMP)
    c.limb([(0.32, 1.9), (0.6, 1.55 + lift * 0.6), (sx, 1.6 + lift)], 0.1)
def vested_front(c):
    for sx in (-1, 1):
        c.limb([(0.24 * sx, 1.0), (0.26 * sx, 0.55), (0.26 * sx, 0.1)], 0.22); c.foot(0.26 * sx, 0.36, 0.1)
    c.poly([(-0.45, 0.62), (0.45, 0.62), (0.45, 1.98), (-0.45, 1.98)]); c.cut([(0, 0.62), (0, 1.12)]); c.cut([(-0.45, 1.12), (0.45, 1.12)])
    for x in (-0.1, 0, 0.1): c.poly([(x - 0.025, 1.28), (x + 0.025, 1.28), (x + 0.025, 1.62), (x - 0.025, 1.62)], c.corec)
    c.ell(-0.5, 1.98, 0.2, 0.15); c.ell(0.5, 1.98, 0.2, 0.15)
    c.ell(0, 2.22, 0.14, 0.15); c.poly([(-0.14, 2.32), (0, 2.68), (0.14, 2.32)]); c.ring(0, 2.3, 0.42, teeth=24)
    c.limb([(0.88, 0.3), (0.88, 3.0)], 0.06); c.poly([(0.74, 0), (1.02, 0), (0.98, 0.42), (0.78, 0.42)])
    c.poly([(0.74, 2.95), (1.02, 2.95), (0.96, 2.68), (0.8, 2.68)]); c.core(0.88, 2.82, 0.07, LAMP); c.limb([(0.55, 1.9), (0.88, 1.6)], 0.1)

LOOKS = {
 'A': dict(name='A  VESTED (the robe, recut: no skirt, no bell)', side=lambda c, k=0: vested(c, (0.55, 0.0, 0.0)[k]), rest=lambda c: vested(c, 0.0), front=vested_front,
           labels=[(1.45, 3.0, 'LAMP', OR, None), (1.5, 1.75, 'STAFF SHOE', OR, (0.9, 0.3)), (-1.9, 2.75, 'HALO', BL, None), (-2.0, 1.95, 'CORE', (200, 30, 30), (-0.1, 1.45))],
           acts=('LIFTS the staff 1.2 s', 'STRIKES the ground: the nearest shell lights', '2 s later: next blow, next shell'),
           notes=[('Weak point first', 'It is still the most human of the three: a tall man in a coat with a stick. Among dark rollers that reads fast, but it is a priest again, only slimmer.'),
                  ('Not a bell', 'The flared skirt is gone. A straight coat of slabs to the knee, two legs under it.'),
                  ('How it wakes them', 'The staff has a heavy iron shoe. Lift 1.2 s, strike. The blow runs through frozen ground. One shell wakes per blow, one blow every 2 s.'),
                  ('Light', 'The lamp moved from the back to the staff top, 3 m up. It bobs with every blow: he can see the rhythm in fog.')],
           plates=[['Breast, back', '2', 'Core'], ['Flank', '2', 'Core, from the sides'], ['Shoulder', '2', 'Striker motor (staff side), order coil (other side)'],
                   ['Coat tails', '4', 'Walk drive (rear pair)'], ['Leg greaves', '4', 'Knee joints']],
           boxes=[('core', 0.0, 1.45, 0.34, 0.34, 0.34, 'x2 damage. Open after breast or back plate is off.'), ('head', 0.03, 2.40, 0.30, 0.56, 0.30, 'Not a weak point.'),
                  ('part', 0.32, 1.98, 0.26, 0.28, 0.28, 'STRIKER MOTOR. Off = no more waking.'), ('part', 1.15, 2.82, 0.30, 0.30, 0.30, 'LAMP on the staff. Off = the flock loses its lead.'),
                  ('part', 0.0, 0.85, 0.40, 0.30, 0.30, 'WALK DRIVE. Off = it kneels.'), ('body', 0.0, 1.05, 0.50, 2.10, 0.50, 'Frame.')]),
 'B': dict(name='B  PILE DRIVER (my pick)', side=lambda c, k=0: B.shep_driver(c, (1.95, 0.15, 0.15)[k]), rest=lambda c: B.shep_driver(c, 1.0), front=B.shep_driver_front,
           labels=[(1.5, 1.75, 'DROP HAMMER', OR, (0.7, 1.3)), (1.05, 2.95, 'HOIST MOTOR', OR, None), (-2.5, 3.35, 'BRAZIER', OR, (-0.4, 3.15)), (-2.0, 2.1, 'CORE', (200, 30, 30), (-0.1, 1.62))],
           acts=('WINCHES the hammer up 1.2 s', 'DROPS it: the nearest shell lights', '2 s later: next blow, next shell'),
           notes=[('Weak point first', 'The faith read is thin: only the halo and the carried fire say "holy". It can slide toward a plain war machine. And a round head on square shoulders can read as a man in armour.'),
                  ('How it wakes them', 'Clank, clank, clank up the rail for 1.2 s, then the drop. The ground thumps, or the wreck rings if the shells hang on iron. One per blow, every 2 s.'),
                  ('Why he kills it first', 'It is a metronome. Every 2 s he hears one more roller made. The sound alone tells him where it is.'),
                  ('Light', 'The brazier rides at 3.5 m, three times the height of a roller. Nothing else in the crowd is above 1.2 m.')],
           plates=[['Chest, back', '2', 'Core'], ['Flank', '2', 'Core, from the sides'], ['Shoulder', '2', 'Jib winch (brazier), order coil'],
                   ['Hip', '2', 'Knee drives'], ['Leg slabs', '4', 'Leg frames'], ['Hammer guards', '2', 'Hoist motor and rail']],
           boxes=[('core', -0.05, 1.62, 0.34, 0.34, 0.34, 'x2 damage. Open after chest or back plate is off.'), ('head', -0.05, 2.32, 0.32, 0.36, 0.32, 'Not a weak point.'),
                  ('part', 0.62, 2.78, 0.34, 0.26, 0.34, 'HOIST MOTOR. Off = no more waking.'), ('part', -0.2, 3.12, 0.34, 0.32, 0.34, 'BRAZIER. Off = the flock loses its lead.'),
                  ('part', -0.03, 0.7, 0.70, 0.30, 0.40, 'KNEE DRIVES. Off = it kneels.'), ('body', 0.0, 1.1, 1.10, 2.20, 1.10, 'Frame, hammer and rail.')]),
 'C': dict(name='C  LAMP BEARER (four legs)', side=lambda c, k=0: B.shep_bearer(c, (0.0, 0.45, 0.45)[k]), rest=lambda c: B.shep_bearer(c, 0.0), front=B.shep_bearer_front,
           labels=[(2.0, 3.1, 'LAMP', OR, None), (-2.1, 3.3, 'HORN', OR, (-0.6, 2.8)), (-2.7, 2.55, 'BELLOWS', OR, (-0.7, 2.15)), (2.0, 2.2, 'CORE', (200, 30, 30), (0.1, 1.84))],
           acts=('The BELLOWS fill 1.2 s, the neck lifts', 'The HORN sounds, the lamp dips: the nearest shell lights', '2 s later: next call, next shell'),
           notes=[('Weak point first', 'An animal leading iron balls is two different worlds. The waking is a sound, so it is the weakest to SEE. And it is a second full body to animate: four long legs.'),
                  ('How it wakes them', 'The bellows fill 1.2 s, the horn sounds, the lamp dips toward the shell. One per call, every 2 s. No blow, so it cannot ring a wreck: hung shells make less sense with it.'),
                  ('Why he kills it first', 'The horn is the loudest thing in the zone. But a sound gives direction poorly in fog.'),
                  ('Light', 'The lamp on its neck at 3.3 m, inside the halo. From the side it is the clearest shape of the three.')],
           plates=[['Chest', '2', 'Core'], ['Flank', '2', 'Core, from the sides'], ['Rump', '2', 'Bellows, order coil'], ['Leg slabs', '8', 'Four leg drives']],
           boxes=[('core', 0.0, 1.84, 0.34, 0.34, 0.34, 'x2 damage. Open after a chest or flank plate is off.'), ('head', 0.98, 1.72, 0.26, 0.24, 0.28, 'Low in front. Not a weak point.'),
                  ('part', -0.62, 2.12, 0.40, 0.30, 0.42, 'BELLOWS. Off = no more waking.'), ('part', 1.5, 2.95, 0.36, 0.34, 0.36, 'LAMP on the neck. Off = the flock loses its lead.'),
                  ('part', -0.6, 1.55, 0.30, 0.30, 0.30, 'LEG DRIVE, 4 of them. One off = that corner sinks.'), ('body', 0.0, 1.15, 0.90, 2.30, 2.00, 'Frame and legs.')])}

def flock(L):
    def draw(c):
        for x, a in ((-5.6, 40), (-4.4, 190)): U(c, x, 0.5, a, lit=False)
        snow(c, [(-6.5, 0), (-6.5, 0.3), (-6.1, 0.7), (-5.6, 0.95), (-4.4, 0.95), (-3.9, 0.7), (-3.5, 0.3), (-3.5, 0)])
        c.label(-6.4, 1.8, 'DORMANT', BL)
        L['rest'](c)
        for x, y, t, col, to in L['labels']:
            c.label(x, y, t, col)
            if to: c.limb([(x + (len(t) * 0.155 + 0.05 if x < 0 else -0.05), y - 0.16), to], 0.02, col + (255,))
        for i, (x, a, e) in enumerate(((3.0, 250, 0), (4.3, 120, 0), (5.6, 200, 0), (6.9, 60, 0), (8.3, 8, 1))): U(c, x, 0.585, a, eye=e)
        c.ox += 10.0; man(c)
    return strip([(17.6, 6.8, draw, '')], 4.1, snow=False)

def wake(L):
    def cell(k):
        def draw(c):
            L['side'](c, k)
            lit1 = k >= 1; lit2 = k >= 2
            if k == 2: U(c, 5.3, 0.585, 30, eye=0.0)
            else: U(c, 2.1, 0.5, 80, lit=lit1, eye=0.0)
            U(c, 3.6, 0.5, 200, lit=lit2, eye=0.0)
            snow(c, [(-2.0, 0), (-2.0, 0.4), (6.5, 0.4), (6.5, 0)])
            for x, on, there in ((2.1, lit1, k < 2), (3.6, lit2, True)):
                if there: snow(c, [(x - 0.85, 0.38), (x - 0.55, 0.55), (x - 0.25, 0.9), (x + 0.25, 0.9), (x + 0.55, 0.55), (x + 0.85, 0.38)])
                if there and on: glow(c, x, 1.0)
            if k >= 1:
                for r in (0.5, 0.9, 1.3): c.d.arc([c.P(0.75 - r, 0.4 + r * 0.35)[0], c.P(0.75 - r, 0.4 + r * 0.35)[1], c.P(0.75 + r, 0.4 - r * 0.35)[0], c.P(0.75 + r, 0.4 - r * 0.35)[1]], 180, 360, fill=(110, 145, 185), width=6)
        return draw
    return strip([(8.6, 2.1, cell(k), L['acts'][k]) for k in range(3)], 4.2, snow=False)

def scene2(L, mode, n=20):
    SC = 2; Wp, Hp = W * SC, 660 * SC; f = 1663 * SC; hz = 250 * SC; cam = 1.6
    im = Image.new('RGB', (Wp, Hp), FOG); d = ImageDraw.Draw(im)
    for y in range(hz, Hp): d.line((0, y, Wp, y), fill=lerp(FOG, (240, 242, 245), ((y - hz) / (Hp - hz)) ** 0.6))
    rng = random.Random(7); objs = []
    for i in range(16): objs.append((rng.uniform(9, 48), rng.uniform(-1, 1), 'trunk', rng.random()))
    if mode == 30:
        for i in range(n): objs.append((28 + (i * 5 % 7) * 1.3, -11.5 + i * 1.2 + rng.uniform(-0.3, 0.3), 'side', i))
        objs.append((33.0, -6.0, 'shep', 0))
    else:
        for i in range(n): objs.append((9.5 + i * 0.85, ((i * 7) % 11 - 5) * 1.25 + rng.uniform(-0.4, 0.4), 'front', i))
        objs.append((19.0, -2.6, 'shepf', 0))
    for dd, x, kind, k in sorted(objs, key=lambda o: -o[0]):
        ppm = f / dd; gy = hz + cam * ppm; t = fogt(dd); ink = lerp(INK, FOG, t)
        if kind == 'trunk':
            cx = Wp / 2 + x * (Wp / 2); wd = 0.34 * ppm; top = gy - 9 * ppm
            d.polygon([(cx - wd / 2, gy), (cx + wd / 2, gy), (cx + wd * 0.28, top), (cx - wd * 0.28, top)], fill=ink)
            for j in range(3):
                by = gy - (2.2 + j * 1.7 + k) * ppm; sgn = 1 if (j + int(k * 10)) % 2 else -1
                d.line((cx, by, cx + sgn * (0.9 + k) * ppm, by - 0.5 * ppm), fill=ink, width=max(1, int(0.09 * ppm)))
            continue
        c = S(5.0, 4.6, ppm, ink=ink + (255,), ground=0.0, ss=1, core=lerp(CORE, FOG, t * 0.5) + (255,)); c.dark = lerp(M.DARK, FOG, t) + (255,)
        c.ox = 2.5
        if kind == 'side': M.mine_side(c, 'spike', (100, 250, 8, 170)[k % 4], eye=1.0 if k % 4 == 2 else 0.0)
        elif kind == 'front': M.mine_front(c, 'door', 1.0 if k % 3 == 0 else 0.0)
        elif kind == 'shep': L['rest'](c)
        else: L['front'](c)
        sp = c.im.crop((0, 0, c.w, c.h - int(0.30 * ppm))); cx = Wp / 2 + x * ppm
        im.paste(sp, (int(cx - 2.5 * ppm), int(gy - sp.height)), sp)
    im = im.resize((W, 660), Image.LANCZOS).crop((0, 40, W, 560)); dd = ImageDraw.Draw(im)
    dd.rectangle((0, 0, 560, 70), fill=(236, 238, 241)); dd.text((24, 12), 'AT %d m, 20 rollers' % mode, font=F(40, True), fill=(50, 54, 62))
    return im

def looks():
    p = Page(20000)
    p.title('SHEPHERD: 3 LOOKS, WITH ROLLERS', 'The one that wakes them, one every 2 s. Find it in a crowd of 20 and kill it first. No bell shape.')
    p.text('All three: 3 x a roller\'s health, 14 plates with parts under them, core mid-body, head elsewhere. Orange = parts he can shoot off. Rollers are 0.9 m.', sz=34, col=GREY)
    for k in 'ABC':
        L = LOOKS[k]
        p.bar(L['name'])
        p.bullets(L['notes'][:1], sz=38)
        p.paste(flock(L)); p.paste(wake(L)); p.paste(scene2(L, 30)); p.paste(scene2(L, 10))
        p.bullets(L['notes'][1:], sz=38)
    p.bar('WEAK POINTS OF ALL THREE', RED)
    p.bullets([('The rollers are spiked balls, the Shepherd is not', 'None of the three shares a shape with its flock. I think that is right: the keeper should not look like the kept. But the only family signs are the halo ring, the cast iron and the fire.'),
               ('At 30 m the light finds it, not the shape', 'In all three the high lamp is what he sees first. If the lamp is shot off, finding the Shepherd gets harder, not easier. That is a real trade he must weigh.'),
               ('One every 2 s is fast', '30 rollers a minute if it has shells to wake. The fight is a race to its hoist motor. If that is too hard: one every 3 s, or it must walk to each shell.'),
               ('The order coil', 'If the director says yes to "magnets only on a Shepherd\'s order", each look has an ORDER COIL under one plate: shoot it and all forms fall apart. Not decided, so it is only named in the plate table.')], sz=38)
    p.bar('MY ORDER: B, A, C')
    p.bullets([('B  Pile driver', 'The blow fits iron and frozen ground, the rhythm is a sound he can hunt, the fire is highest. Least human.'),
               ('A  Vested', 'Now second: without the skirt it is no bell, and the staff blow works like the hammer. Most "faith". Most human.'),
               ('C  Lamp bearer', 'Now last: a horn cannot ring a wreck, and rollers and a four-legged beast do not belong together.')], sz=38)
    p.save('SHEPHERD2_looks.jpg')

def boxes():
    p = Page(14000)
    p.title('SHEPHERD: CORE, PLATES, HIT BOXES', 'Metres from the feet. Side views face right. One set of boxes per look.')
    COL = {'core': (200, 30, 30), 'head': (120, 60, 170), 'part': (230, 120, 0), 'body': HIT}
    for k in 'ABC':
        L = LOOKS[k]
        p.bar(L['name'])
        def side(c, L=L):
            L['rest'](c)
            for kind, fwd, cz, w, h, dp, note in L['boxes'][::-1]: c.box(fwd, cz, dp, h, COL[kind] + (255,))
        def front(c, L=L):
            L['front'](c)
            kind, fwd, cz, w, h, dp, note = L['boxes'][0]; c.box(0, cz, w, h, COL['core'] + (255,))
        def flockfront(c):
            M.mine_front(c, 'door', 1.0)
        p.paste(strip([(5.4, 2.7, side, 'SIDE: red core, purple head, orange parts, blue frame'), (3.6, 1.8, front, 'FRONT: the core is mid-body'), (2.2, 1.1, flockfront, 'a roller, 0.9 m'), (1.8, 0.9, man, '1.8 m')], 3.9, snow=False))
        p.table([['Box', 'Centre height', 'Width', 'Height', 'Depth', 'Front + / back -', 'Note']] +
                [[kind.upper(), '%.2f' % cz, '%.2f' % w, '%.2f' % h, '%.2f' % dp, ('%+.2f' % fwd) if fwd else '0', note] for kind, fwd, cz, w, h, dp, note in L['boxes']],
                [130, 200, 130, 130, 130, 230, 890], sz=30)
        p.table([['Plates', 'How many', 'Under them']] + L['plates'] + [['Total', '14', '']], [420, 220, 1200], sz=32)
    p.bar('WHAT IS NOT IN THESE TABLES', RED)
    p.bullets([('Plate boxes', 'Each plate needs its own box (14 more per look). I wrote them for the old robed look only. I will write them for the look he picks, not for all three.'),
               ('Numbers are from flat outlines', 'Widths to the side are my estimate; there is no 3D blockout of B or C or the recut A yet.'),
               ('Health', 'Shepherd = 3 x a roller. Core hits x2 once a plate over it is gone. Unchanged.')], sz=38)
    p.save('SHEPHERD2_plates_boxes.jpg')

if __name__ == '__main__':
    a = sys.argv[1] if len(sys.argv) > 1 else 'all'
    if a in ('looks', 'all'): looks()
    if a in ('boxes', 'all'): boxes()
