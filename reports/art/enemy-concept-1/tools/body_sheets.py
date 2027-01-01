"""ENEMY-CONCEPT-1: play sheets for the three swarm bodies, the group-in-fog test, and the Shepherd looks.
Own drawings (Pillow), no AI. Run: python body_sheets.py [hauler|hound|strider|group|shep|all]"""
import os, sys, random, math
from PIL import Image, ImageDraw
import bodies as B
from bodies import S, man, lerp, INK, CORE
import sheets
from sheets import Page, F, W, GREY, RED, HIT, wrap

SKY = (224, 228, 233); SNOW = (250, 251, 253); WALL = (96, 100, 108)

def strip(cells, h_m, snow=True, cap_sz=30, drifts=()):
    """cells: (width_m, origin_x_m, draw(c), caption). One row of pictures on a shared ground line."""
    tot = sum(c[0] for c in cells); ppm = W / tot
    c = S(tot, h_m, ppm, bg=SKY + (255,), ground=0.16)
    x0 = 0.0; seps = []
    for w, ox, fn, cap in cells:
        c.ox = x0 + ox; c.reset(); fn(c); c.reset(); x0 += w; seps.append(x0)
    c.ox = 0
    for a, b, top in drifts:      # snow drift over a sleeper: metres across the whole strip
        c.poly([(a, -0.3), (a, 0.40), (a + 0.3, 0.44), ((a + b) / 2 - 0.2, top), ((a + b) / 2 + 0.3, top), (b - 0.3, 0.44), (b, 0.40), (b, -0.3)], SNOW + (255,))
    c.d.line([c.P(0, 0), c.P(tot, 0)], fill=INK, width=6)
    if snow:
        x = 0.0
        while x < tot:
            if not any(a < x < b for a, b, _ in drifts): c.d.line([c.P(x, 0.40), c.P(x + 0.06, 0.40)], fill=(110, 145, 185), width=6)
            x += 0.11
    im = c.out().convert('RGB'); d = ImageDraw.Draw(im)
    for px, py, t, col, sz in c.labels:
        d.text((px, py), t, font=F(sz, True), fill=col)
    for sx in seps[:-1]: d.line((sx * ppm, 0, sx * ppm, im.height), fill=(190, 194, 200), width=3)
    # captions above
    f = F(cap_sz, True); x0 = 0.0; rows = []
    for w, ox, fn, cap in cells:
        rows.append((x0 * ppm, wrap(d, cap, f, w * ppm - 30))); x0 += w
    ch = max(len(r[1]) for r in rows) * (cap_sz + 6) + 22
    out = Image.new('RGB', (W, ch + im.height), (215, 213, 206)); od = ImageDraw.Draw(out)
    for x, lines in rows:
        for i, ln in enumerate(lines): od.text((x + 14, 10 + i * (cap_sz + 6)), ln, font=f, fill=INK)
    out.paste(im, (0, ch))
    return out

def wall(c, x, h=2.0):
    c.poly([(x, 0), (x + 0.3, 0), (x + 0.3, h), (x, h)], WALL + (255,))

def glow(c, x, y):
    c.ell(x, y, 0.5, 0.16, (255, 190, 120, 255))
    for dx in (-0.25, 0.0, 0.25): c.limb([(x + dx, y + 0.25), (x + dx + 0.06, y + 0.5), (x + dx - 0.04, y + 0.75)], 0.025, (150, 155, 165, 255))

# ---------------------------------------------------------------- per body data
def boxes_side(c, bx):
    for k, col in (('body', HIT), ('head', (120, 60, 170)), ('core', (200, 30, 30))):
        f, z, w, h, dp = bx[k]; c.box(f, z, dp, h, col + (255,))
def boxes_front(c, bx):
    for k, col in (('body', HIT), ('head', (120, 60, 170)), ('core', (200, 30, 30))):
        f, z, w, h, dp = bx[k]; c.box(0, z, w, h, col + (255,))

def sheet(name, key, title, sub, side, front, bx, moves, attack, pile, wake, dead, texts, nums, weak, h_pile=2.9, drifts=(), h_attack=2.3, h_move=1.9, h_wake=1.9):
    p = Page(16000)
    p.title(title, sub)
    p.bar('CORE, HEAD AND THE 3 HIT BOXES')
    def sv(c): side(c); boxes_side(c, bx)
    def fv(c): front(c); boxes_front(c, bx)
    p.paste(strip([(3.3, 1.5, sv, 'SIDE  (front is right)'), (2.0, 1.0, fv, 'FRONT'), (1.5, 0.75, man, '1.8 m')], 2.3))
    p.text('Orange = core.   Red box = core hit box.   Purple = head.   Blue = body.   Dashed = 40 cm of snow.', sz=32, col=GREY)
    p.bullets(texts['core'], sz=38)
    p.table([['Box', 'Centre height', 'Width', 'Height', 'Depth', 'Front + / back -']] +
            [[k.upper()] + ['%.2f' % v for v in (bx[k][1], bx[k][2], bx[k][3], bx[k][4])] + [('%+.2f' % bx[k][0]) if bx[k][0] else '0'] for k in ('core', 'head', 'body')],
            [300, 330, 260, 260, 260, 430], sz=34)
    p.text('Metres from the feet. One box per row.', sz=30, col=GREY)
    p.bar('HOW IT MOVES IN 40 CM OF SNOW'); p.paste(strip(moves, h_move)); p.bullets(texts['move'], sz=38)
    p.bar('HOW IT HURTS HIM'); p.paste(strip(attack, h_attack, snow=False)); p.bullets(texts['attack'], sz=38)
    p.bar('PILE AND CLIMB'); p.paste(strip(pile, h_pile, snow=False)); p.bullets(texts['pile'], sz=38)
    p.bar('WAKING OUT OF THE SNOW'); p.paste(strip(wake, h_wake, drifts=drifts)); p.bullets(texts['wake'], sz=38)
    p.bar('DEAD, AND CARRIED HOME'); p.paste(strip(dead, 1.9, snow=False)); p.bullets(texts['dead'], sz=38)
    p.bar('NUMBERS FOR 96 AT ONCE'); p.table([['What', 'Number', 'Note']] + nums, [430, 560, 850])
    p.bar('WHERE IT IS WEAK', RED); p.bullets(weak, sz=38)
    p.save(name)

# ================================================================ HAULER
def hauler_sheet():
    H = B.hauler
    bx = {'core': (-0.05, 0.42, 0.28, 0.28, 0.28), 'head': (-0.50, 1.05, 0.22, 0.18, 0.22), 'body': (-0.03, 0.40, 0.70, 0.76, 1.56)}
    def pin(c):
        H(c, 'chop'); c.put(dx=-0.75, dy=0.55, rot=24); H(c, 'reach'); c.reset(); c.ox += 1.5; man(c)
    def pile(c):
        H(c, 'pull'); c.put(dx=1.55); H(c, 'pull'); c.put(dx=0.75, dy=0.66, rot=8); H(c, 'chop'); c.put(dx=-0.85, dy=0.3, rot=30); H(c, 'climb'); c.reset()
    def climb(c):
        wall(c, 0.12); c.put(rot=60, piv=(-0.8, 0.05)); H(c, 'wall'); c.reset()
    def towed(c):
        H(c, 'dead', lit=False); c.put(dx=2.55, flip=-1); H(c, 'chop'); c.reset()
    sheet('SWARM_A_hauler_play_sheet.jpg', 'hauler', 'SWARM BODY 1: HAULER', 'A sledge that drags itself with two hook arms. 0.75 m high, 1.5 m long.',
          lambda c: H(c, 'reach'), B.hauler_front, bx,
          moves=[(2.6, 1.1, lambda c: H(c, 'lift'), '1  ARMS SWING forward over the snow'), (2.6, 1.1, lambda c: H(c, 'reach'), '2  HOOKS STAB in ahead'),
                 (2.6, 1.1, lambda c: H(c, 'pull'), '3  IT PULLS: the wedge slides up to the hooks')],
          attack=[(2.6, 1.0, lambda c: H(c, 'strike'), '1  Both arms go UP. Half a second to read.'),
                  (3.2, 1.0, lambda c: (H(c, 'chop'), setattr(c, 'ox', c.ox + 1.55), man(c)), '2  CHOP: the hooks come down on him'),
                  (4.6, 2.3, pin, '3  It HOLDS. The next one climbs over it.')],
          pile=[(5.6, 2.1, pile, 'PILE: they hook onto each other and drag themselves up'), (3.4, 1.7, climb, '2 m WALL: hooks over the top, then it pulls')],
          wake=[(2.4, 1.2, lambda c: H(c, 'sleep', lit=False), 'ASLEEP: a mast and a ring in a drift'), (2.4, 1.2, lambda c: (H(c, 'sleep'), glow(c, -0.05, 0.62)), 'WOKEN: the drift glows and steams, 2 s'),
                (2.6, 1.1, lambda c: H(c, 'lift'), 'ARMS punch out first'), (2.6, 1.1, lambda c: H(c, 'reach'), 'It drags itself out')],
          drifts=[(0.2, 2.2, 0.72), (2.6, 4.6, 0.72), (5.0, 6.3, 0.6)],
          dead=[(3.0, 1.3, lambda c: H(c, 'dead', lit=False), 'DEAD: arms drop, core dark. A low wreck.'), (5.2, 1.3, towed, 'CARRIED HOME: another one hooks it and drags it backward')],
          texts={
              'core': [('Core', 'A ball 24 cm wide in an open rib window in the flank, 42 cm up. Seen and hit from both sides.'),
                       ('From the front', 'Only a slit of fire in the nose, 10 cm wide. Hard to hit head-on. He must step to the side.'),
                       ('Head', 'A small drum on a mast at the back, under the halo ring. It sniffs heat. Not a weak point.')],
              'move': [('It does not walk', 'Swing, stab, pull. Each pull is a lurch of about 1 m. The wedge ploughs a trench; the rest follow in it.'),
                       ('What he sees in deep snow', 'The arms rising and falling, and the mast with the ring. The body is mostly under the snow line.'),
                       ('Speed', 'Jerky: fast in the pull, still in the swing. That gives him a beat to shoot in.')],
              'attack': [('Hook', 'Arms up is the warning. The chop hits hard and the hooks hold him for a moment.'),
                         ('Kill by crowding', 'One holds, the others drag themselves onto it and onto him. That is the hive rule, and this body does it for real.'),
                         ('My proposal', 'The "hold" is new. If being held is not wanted, the chop only slows him for 1 s.')],
              'pile': [('Honest', 'Hook arms are made for this. No cheat. A 2 m wall is the limit of its reach (body 1.5 m + arm).'),
                       ('No overhang', 'It needs an edge to hook. A roof edge that sticks out stops it. That matches the decided rule.')],
              'wake': [('Asleep', 'Flat under a drift. Only the mast and the toothed ring stand out, like a small marker. A field of markers = a sleeping flock.'),
                       ('Interrupt', 'Shoot the glowing drift in the 2 s and it does not come out.')],
              'dead': [('What is left', 'The whole wreck. To salvage: 2 hook arms, skid iron, and the core if it was not shot.'),
                       ('Carried home', 'A live one hooks the nose and drags the dead one backward. Slow. He can follow the drag trail home.')]},
          nums=[['Size', '0.75 m high (ring 1.3), 1.5 m long, 0.7 wide', 'Knee-high to the man. The ring is at his chest.'],
                ['Moving parts', '5', 'Body, 2 arms x 2 pieces. The fewest of the three.'],
                ['Triangles', 'about 400 near, 140 far', '20 near + 76 far = about 18,600 for 96.'],
                ['Hit boxes', '3', 'Core, head, body. Arms are not hit boxes: bullets pass.']],
          weak=[('Low', 'At 30 m in drifts it is a ring on a stick and two arms. It may not read as a body at all.'),
                ('Core hard from the front', 'A charging hauler shows him only a slit. Good if we want him to move sideways, bad if he is cornered.'),
                ('Can look funny', 'A thing that drags itself on its belly can read as a seal. The arms must be heavy and the pull violent.'),
                ('Slow on open ground?', 'If it must keep up with a running man, a dragging machine looks wrong at speed.')])

# ================================================================ HOUND
def hound_sheet():
    D = B.hound
    bx = {'core': (-0.04, 0.74, 0.28, 0.28, 0.28), 'head': (0.89, 0.60, 0.26, 0.22, 0.30), 'body': (-0.03, 0.54, 0.55, 1.08, 1.36)}
    def pile(c):
        D(c, 'gather'); c.put(dx=1.7); D(c, 'stand'); c.put(dx=0.6, dy=0.95, rot=12); D(c, 'gather'); c.put(dx=-1.1, dy=0.28, rot=32, piv=(-0.45, 0.05)); D(c, 'stand'); c.reset()
    def climb(c):
        wall(c, 0.42); c.put(rot=58, piv=(-0.45, 0.05)); D(c, 'stand'); c.reset()
    def drag(c):
        B.hound_dead(c); c.put(dx=2.2, flip=-1); D(c, 'stand', bite=True, dy=-0.0); c.reset()
    sheet('SWARM_B_hound_play_sheet.jpg', 'hound', 'SWARM BODY 2: HOUND', 'A barrel on four thick legs. 1.0 m at the back, 1.5 m long.',
          lambda c: D(c, 'stand'), B.hound_front, bx,
          moves=[(2.7, 1.3, lambda c: D(c, 'gather'), '1  GATHER: legs under, belly in the snow'), (2.9, 1.4, lambda c: D(c, 'stretch'), '2  BOUND: clear of the snow'),
                 (2.8, 1.3, lambda c: D(c, 'land'), '3  LAND: front legs punch in'), (2.5, 1.2, lambda c: D(c, 'stand'), '4  On packed trail it trots')],
          attack=[(2.6, 1.2, lambda c: D(c, 'gather'), '1  It SINKS low. Half a second.'),
                  (3.8, 1.3, lambda c: (D(c, 'stretch', bite=True), setattr(c, 'ox', c.ox + 1.75), man(c)), '2  LEAP at chest height, jaw open'),
                  (3.4, 1.2, lambda c: (D(c, 'land', bite=True), setattr(c, 'ox', c.ox + 1.5), man(c)), '3  RAM and BITE: he is knocked back')],
          pile=[(6.2, 2.4, pile, 'PILE: they scramble onto each other'), (3.4, 1.2, climb, '2 m WALL: reared up it reaches 1.5 m. Not over, alone.')],
          wake=[(2.5, 1.2, B.hound_asleep, 'ASLEEP: a curled lump, the ring showing'), (2.5, 1.2, lambda c: (B.hound_asleep(c, True), glow(c, 0.0, 0.62)), 'WOKEN: glow and steam, 2 s'),
                (2.8, 1.3, lambda c: D(c, 'gather'), 'It gets its legs under'), (2.6, 1.2, lambda c: D(c, 'stand'), 'Up. Shakes the snow off.')],
          drifts=[(0.25, 2.25, 0.62), (2.75, 4.75, 0.62)],
          dead=[(3.2, 1.3, B.hound_dead, 'DEAD: on its side, legs stiff'), (5.0, 1.2, drag, 'CARRIED HOME: another takes it in the jaw and drags')],
          texts={
              'core': [('Core', 'A ball 24 cm wide in an open rib window through the flank, 74 cm up. Big and clear from both sides.'),
                       ('From the front', 'The chest and the head hide it. Only a slit of fire shows. Same problem as the hauler.'),
                       ('Head', 'A low snout with a jaw, in front. It sniffs heat and it bites. Not a weak point.')],
              'move': [('It bounds', 'In deep snow a dog does not walk, it jumps: gather, bound, land. Each bound about 1.5 m.'),
                       ('What he sees', 'Bodies rising out of the snow and dropping back. The ring over the shoulders stays in view.'),
                       ('Procession', 'The leader breaks trail by bounding. The ones behind trot in its trench.')],
              'attack': [('Leap and ram', 'Sinking low is the warning. It leaves the snow, so the core is open in the air for a moment.'),
                         ('Kill by crowding', 'Knock-back is the danger: he is pushed off his feet and the pack closes.')],
              'pile': [('Good over its own kind', 'Four legs scramble well. Three deep gets one over a 2 m wall.'),
                       ('A flat wall alone is a cheat', 'Any dog shape will have to slide up a wall if it must climb alone.')],
              'wake': [('Asleep', 'Curled under a drift with the ring just out. Reads as a buried animal.'),
                       ('Interrupt', 'Shoot the glow in the 2 s.')],
              'dead': [('What is left', 'The whole body. To salvage: 4 legs, the jaw, and the core if it was not shot.'),
                       ('Carried home', 'Dragged by the jaw of another. Easy to read, like a dog carrying a pup.')]},
          nums=[['Size', '1.0 m at the back (ring 1.5), 1.5 m long, 0.55 wide', 'Waist-high to the man.'],
                ['Moving parts', '10', 'Body, head, 4 legs x 2 pieces. The most of the three.'],
                ['Triangles', 'about 520 near, 180 far', '20 near + 76 far = about 24,100 for 96.'],
                ['Hit boxes', '3', 'Core, head, body. Legs count as body.']],
          weak=[('A robot dog', 'The most seen machine enemy there is. The faith look has to carry all the strangeness.'),
                ('Costly', '10 moving parts x 96 = 960, twice the hauler. And a four-leg gait that looks right is the most animation work.'),
                ('Core hard from the front', 'Same as the hauler: a charging hound shows a slit.'),
                ('Wall climbing is a cheat', 'Alone it cannot. It needs the pile.')])

# ================================================================ STRIDER
def strider_sheet():
    T = B.strider
    bx = {'core': (0.08, 1.02, 0.28, 0.28, 0.28), 'head': (0.66, 0.60, 0.24, 0.22, 0.26), 'body': (0.05, 0.70, 0.60, 1.40, 0.95)}
    def step(c):
        B.strider_asleep(c); c.put(dx=-0.25, dy=0.66); T(c, 'stepb'); c.reset()
    def stop(c):
        wall(c, 0.85); T(c, 'stand')
    def dead(c):
        c.put(rot=-96, piv=(0.5, 0.0), dx=-0.4, dy=0.3); T(c, 'stand', lit=False); c.reset()
    def drag(c):
        dead(c); c.put(dx=2.6, flip=-1); T(c, 'stepb', lean=-12); c.reset()
    sheet('SWARM_C_strider_play_sheet.jpg', 'strider', 'SWARM BODY 3: STRIDER', 'A hunched iron box on two thick bird legs. No arms. 1.4 m high.',
          lambda c: T(c, 'stand'), B.strider_front, bx,
          moves=[(2.4, 1.1, lambda c: T(c, 'stand'), '1  STAND'), (2.5, 1.1, lambda c: T(c, 'stepa'), '2  KNEE UP: the foot clears the snow'),
                 (2.6, 1.2, lambda c: T(c, 'stepb'), '3  PLANT far ahead, body rocks over'), (2.4, 1.1, lambda c: T(c, 'crouch'), '4  CROUCH before a jump')],
          attack=[(2.6, 1.0, lambda c: T(c, 'stamp'), '1  One foot goes UP high. Half a second.'),
                  (3.4, 1.0, lambda c: (T(c, 'stamp', lean=-14), setattr(c, 'ox', c.ox + 1.5), man(c)), '2  STAMP: the foot comes down on him'),
                  (3.4, 1.0, lambda c: (T(c, 'stepb', lean=-22), setattr(c, 'ox', c.ox + 1.45), man(c)), '3  or RAM with the box')],
          pile=[(4.4, 1.6, step, 'PILE: one folds down, the next steps on it. A 0.7 m stair.'), (3.6, 1.2, stop, '2 m WALL: it stops. Three stairs needed.')],
          wake=[(2.4, 1.2, B.strider_asleep, 'ASLEEP: folded, only the ring out'), (2.4, 1.2, lambda c: (B.strider_asleep(c, True), glow(c, 0.05, 0.75)), 'WOKEN: glow and steam, 2 s'),
                (2.5, 1.2, lambda c: T(c, 'crouch'), 'The box lifts out of the drift'), (2.4, 1.1, lambda c: T(c, 'stand'), 'It stands: the tallest rise')],
          drifts=[(0.2, 2.2, 0.8), (2.6, 4.6, 0.8)],
          dead=[(3.4, 1.4, dead, 'DEAD: tips on its face, legs in the air'), (5.0, 1.4, drag, 'CARRIED HOME: another pushes it with the box')],
          h_pile=2.9, h_attack=2.3, h_move=2.1, h_wake=2.1,
          texts={
              'core': [('Core', 'A ball 24 cm wide in an open cage in the chest box, 1.0 m up. Seen and hit from the front and both sides.'),
                       ('From behind', 'The back of the box hides it. That is the only blind side.'),
                       ('Head', 'A small drum hanging low in front, like a lamp on a hook. It sniffs heat. Not a weak point.')],
              'move': [('High steps', 'Knee up, foot clear of 40 cm, plant far ahead. The box rocks forward over each step.'),
                       ('What he sees', 'The whole body stays above the snow. Box, fire and ring are all in view. The best read in fog.'),
                       ('Procession', 'A line of rocking boxes. Honest and cheap to animate.')],
              'attack': [('Stamp', 'The foot going up is the warning. It comes down hard. A heavy, clear hit.'),
                         ('Ram', 'It leans and drives the box into him.'),
                         ('Kill by crowding', 'Weak. With no arms they cannot hold him. They only push.')],
              'pile': [('The worst of the three', 'No arms means no grip. One must fold down for the next to step up. Three stairs for a 2 m wall.'),
                       ('It fights the hive rule', '"Pile and climb over each other" will look staged, or must be cut for this body.')],
              'wake': [('Asleep', 'Folded down under a drift. Only the ring and the top of the box show.'),
                       ('The rise', 'It stands straight up out of the snow to 1.4 m. The clearest waking of the three.'),
                       ('Interrupt', 'Shoot the glow in the 2 s.')],
              'dead': [('What is left', 'The box on its face. To salvage: 2 legs, the box iron, and the core if it was not shot.'),
                       ('Carried home', 'The hardest. No arms, no jaw. Another can only push it through the snow.')]},
          nums=[['Size', '1.4 m high (ring 1.8), 0.9 m long, 0.6 wide', 'Chest-high to the man.'],
                ['Moving parts', '6', 'Box, head, 2 legs x 2 pieces.'],
                ['Triangles', 'about 420 near, 150 far', '20 near + 76 far = about 19,800 for 96.'],
                ['Hit boxes', '3', 'Core, head, body. Legs count as body.']],
          weak=[('It can read as a small person', 'Two legs and a stoop. No arms and the bird knee help, but in fog it may be a child again.'),
                ('Pile and climb do not work', 'The biggest fault. It breaks one of the hive rules he chose.'),
                ('Carrying the dead is weak', 'Pushing a body is not "carrying home".'),
                ('Top-heavy', 'A box on two thin points in deep snow: it should fall over. The legs must be thick and the feet wide.')])

# ================================================================ GROUP IN FOG
FOG = (203, 208, 214)
def fogt(d): return 1 - math.exp(-d / 19.0)

def scene(side_fns, front_fn, mode):
    SC = 2; Wp, Hp = W * SC, 660 * SC; f = 1663 * SC; hz = 250 * SC; cam = 1.6
    im = Image.new('RGB', (Wp, Hp), FOG); d = ImageDraw.Draw(im)
    for y in range(hz, Hp):
        d.line((0, y, Wp, y), fill=lerp(FOG, (240, 242, 245), ((y - hz) / (Hp - hz)) ** 0.6))
    rng = random.Random(7)
    objs = []
    for i in range(16):
        objs.append((rng.uniform(9, 48), rng.uniform(-1, 1), 'trunk', rng.random()))
    if mode == 30:
        for i in range(12): objs.append((30 + (i * 5 % 7) * 1.1, -10.5 + i * 1.75 + rng.uniform(-0.3, 0.3), 'side', i))
        objs.append((37.0, -7.2, 'shep', 0))
    else:
        pts = [(10, 0.4), (11.5, -2.6), (12.5, 2.9), (14, -0.9), (15, 4.6), (16, -4.8), (17.5, 1.6), (19, -2.4), (20.5, 5.5), (22, -6.5), (23, 0.2), (24.5, 3.4)]
        for i, (dd, x) in enumerate(pts): objs.append((dd, x, 'front', i))
        objs.append((31.0, -7.5, 'shepf', 0))
    for dd, x, kind, k in sorted(objs, key=lambda o: -o[0]):
        ppm = f / dd; gy = hz + cam * ppm; t = fogt(dd); ink = lerp(INK, FOG, t)
        if kind == 'trunk':
            cx = Wp / 2 + x * (Wp / 2) * 1.0; wd = 0.34 * ppm; top = gy - 9 * ppm
            d.polygon([(cx - wd / 2, gy), (cx + wd / 2, gy), (cx + wd * 0.28, top), (cx - wd * 0.28, top)], fill=ink)
            for j in range(3):
                by = gy - (2.2 + j * 1.7 + k) * ppm; sgn = 1 if (j + int(k * 10)) % 2 else -1
                d.line((cx, by, cx + sgn * (0.9 + k) * ppm, by - 0.5 * ppm), fill=ink, width=max(1, int(0.09 * ppm)))
            continue
        c = S(5.0, 4.6, ppm, ink=ink + (255,), ground=0.0, ss=1, core=lerp(CORE, FOG, t * 0.5) + (255,))
        c.ox = 2.5
        if kind == 'side': side_fns[k % len(side_fns)](c)
        elif kind == 'front': front_fn(c)
        elif kind == 'shep': c.ox = 2.0; B.shep_robed(c)
        else: c.ox = 2.5; B.shep_robed_front(c)
        sink = int(0.30 * ppm); sp = c.im.crop((0, 0, c.w, c.h - sink))
        cx = Wp / 2 + x * ppm
        im.paste(sp, (int(cx - 2.5 * ppm), int(gy - sp.height)), sp)
    return im.resize((W, 660), Image.LANCZOS)

def group():
    p = Page(9000)
    p.title('12 IN THE FOG: WHICH BODY READS?', 'His eye height. Dead trunks, 30 cm of them sunk in snow. The robed Shepherd behind.')
    p.text('Same places, same fog, same trunks in every row. Only the body changes. 30 m = the line passing. 10 m = they have turned to him.', sz=34, col=GREY)
    rows = [('1  HAULER', [lambda c: B.hauler(c, 'reach'), lambda c: B.hauler(c, 'pull'), lambda c: B.hauler(c, 'lift')], B.hauler_front),
            ('2  HOUND', [lambda c: B.hound(c, 'gather'), lambda c: B.hound(c, 'stretch'), lambda c: B.hound(c, 'land')], B.hound_front),
            ('3  STRIDER', [lambda c: B.strider(c, 'stepa'), lambda c: B.strider(c, 'stepb'), lambda c: B.strider(c, 'stand')], B.strider_front)]
    for name, sides, front in rows:
        p.bar(name)
        for mode in (30, 10):
            im = scene(sides, front, mode); d = ImageDraw.Draw(im)
            d.rectangle((0, 0, 250, 84), fill=(236, 238, 241)); d.text((30, 18), 'AT %d m' % mode, font=F(44, True), fill=(50, 54, 62))
            p.paste(im)
        p.bullets(VERDICT[name], sz=38)
    p.bar('WHAT THE TEST SAYS')
    p.bullets(SUMMARY, sz=38)
    p.save('SWARM_GROUP_fog_test.jpg')

VERDICT = {
    '1  HAULER': [('At 30 m', 'A low line of hooks and rings. He reads "things with arms", not bodies. The fires are small but there.'),
                  ('At 10 m', 'The strongest of the three. Two raised arms, a ring, a slit of fire. Wide and angry. But the core is only a slit.')],
    '2  HOUND': [('At 30 m', 'The weakest. Low lumps that melt into each other. Only the bounding ones stand out.'),
                 ('At 10 m', 'Head-on a hound is a narrow post with a ring. Twelve of them read as a row of stakes, not a pack.')],
    '3  STRIDER': [('At 30 m', 'The clearest. Each one is a separate upright box with its own fire. He can count them.'),
                   ('At 10 m', 'The clearest target: a big round fire at chest height on every one. But it is a little friendly, a lamp on legs.')]}
SUMMARY = [('Reads best in fog', 'Strider, then hauler, then hound. The hound loses this test clearly.'),
           ('Most threat at 10 m', 'Hauler. The raised arms do what a face would do.'),
           ('Easiest to shoot', 'Strider: the core faces him. Hauler and hound show only a slit head-on.'),
           ('My pick is still the hauler', 'It is the only one that piles and climbs for real. But the test says: make it taller (ring at 1.5 m) and open the nose so the fire shows from the front.'),
           ('A fourth way', 'Hauler arms on the strider box: an upright box with two hook arms. It would read, climb and show its core. But two legs and two arms is a small person again. Say if you want it drawn.'),
           ('Limits of this test', 'Flat outlines, no motion, no real fog or light. Motion will help the hound most and the strider least.')]

# ================================================================ SHEPHERD LOOKS
def shep_row(fn, front, label_fn, h_m, swarm_x=0.0):
    def far(c): pass
    ppm = W / 8.6
    c = S(8.6, h_m, ppm, bg=SKY + (255,), ground=0.16)
    c.ox = 1.9; fn(c); label_fn(c)
    c.ox = 4.6; front(c)
    c.ox = 6.2; man(c)
    c.ox = 0
    c.d.line([c.P(0, 0), c.P(8.6, 0)], fill=INK, width=6)
    x = 0.0
    while x < 6.9:
        c.d.line([c.P(x, 0.40), c.P(x + 0.06, 0.40)], fill=(110, 145, 185), width=6); x += 0.11
    im = c.out().convert('RGB'); d = ImageDraw.Draw(im)
    for px, py, t, col, sz in c.labels: d.text((px, py), t, font=F(sz, True), fill=col)
    # inset: at 40 m in fog, with three swarm in front
    iw, ih = 330, im.height - 120; ins = Image.new('RGB', (iw, ih), FOG); idr = ImageDraw.Draw(ins)
    pp = 2 * 1663 / 40.0; gy = ih - 60
    for y in range(gy - 10, ih): idr.line((0, y, iw, y), fill=lerp(FOG, (236, 238, 241), (y - gy + 10) / 70))
    t = fogt(40); ink = lerp(INK, FOG, t)
    s = S(6.0, 4.6, pp, ink=ink + (255,), ground=0.0, ss=1, core=lerp(CORE, FOG, t * 0.5) + (255,)); s.ox = 3.0; fn(s)
    sp = s.im.crop((0, 0, s.w, s.h - int(0.3 * pp))); ins.paste(sp, (int(iw / 2 - 3.0 * pp), gy - sp.height), sp)
    for k, xx in enumerate((-1.5, 1.2)):
        pq = 2 * 1663 / 34.0; tq = fogt(34)
        s2 = S(4.0, 2.4, pq, ink=lerp(INK, FOG, tq) + (255,), ground=0.0, ss=1, core=lerp(CORE, FOG, tq * 0.5) + (255,)); s2.ox = 2.0; B.hauler(s2, ('reach', 'pull', 'lift')[k])
        sp2 = s2.im.crop((0, 0, s2.w, s2.h - int(0.3 * pq))); ins.paste(sp2, (int(iw / 2 + xx * pq - 2.0 * pq), gy + 24 - sp2.height), sp2)
    idr.rectangle((0, 0, iw - 1, ih - 1), outline=(120, 124, 130), width=3)
    im.paste(ins, (W - iw - 24, 70)); d.text((W - iw - 24, 22), 'AT 40 m IN FOG, 2 x', font=F(30, True), fill=(70, 74, 82))
    d.text((int(1.1 * ppm), 14), 'SIDE', font=F(30, True), fill=(90, 94, 100)); d.text((int(3.45 * ppm), 14), 'FRONT', font=F(30, True), fill=(90, 94, 100))
    return im

def shep():
    OR = (190, 90, 10); BL = (40, 90, 150)
    def lab_robed(c):
        c.label(1.2, 2.55, 'STAFF', OR); c.label(-1.75, 1.15, 'LAMP', OR); c.label(-1.35, 2.75, 'HALO', BL)
    def lab_driver(c):
        c.label(0.95, 1.3, 'DROP HAMMER', OR); c.label(0.85, 2.75, 'HOIST MOTOR', OR); c.label(-1.7, 3.1, 'BRAZIER', OR)
    def lab_bearer(c):
        c.label(0.5, 3.5, 'LAMP', OR); c.label(-1.75, 3.1, 'HORN', OR); c.label(-1.78, 2.2, 'BELLOWS', OR)
    p = Page(12000)
    p.title('SHEPHERD: 3 LOOKS', 'The robed one is not confirmed. Two without a robe that still read as the one who wakes the others.')
    p.text('All three: 3 x the swarm health, 14 plates with parts under them, core mid-body, head elsewhere. Orange names = parts he can shoot off.', sz=34, col=GREY)
    p.bar('A  ROBED  (the one drawn so far)')
    p.paste(shep_row(B.shep_robed, B.shep_robed_front, lab_robed, 3.3))
    p.bullets([('Shape', '2.7 m. A robe of iron plates, one arm, a staff with a bell, a lamp on a boom.'),
               ('How it wakes them', 'Lifts the staff 1.2 s, strikes the ground, a toll. Shells rise.'),
               ('Parts to shoot', 'Striker motor (no more waking), lamp (flock loses its lead), walk drive (it kneels), core.'),
               ('Risk', 'At 40 m it is a priest. And its skirt is the shape he just refused for the swarm: a bell.')], sz=38)
    p.bar('B  PILE DRIVER  (no robe, my pick)')
    p.paste(shep_row(lambda c: B.shep_driver(c, 1.0), B.shep_driver_front, lab_driver, 4.0))
    p.bullets([('Shape', '2.8 m at the head, 3.5 m at the brazier. A slab trunk on two pillar legs. A drop hammer on a rail in front. A fire basket hoisted high on a jib.'),
               ('How it wakes them', 'The hammer is winched up 1.2 s (clank, clank), then drops. The ground thumps, shells rise. Same beat as the staff, clearly a machine.'),
               ('Parts to shoot', 'Hoist motor on the rail top (no more waking), brazier (flock loses its lead), a knee drive (it kneels), core behind the chest slab.'),
               ('The 14 plates', 'Chest, back, 2 flank, 2 shoulder, 2 hip, 4 leg slabs, 2 hammer guards.'),
               ('Why leader', 'The fire is above the fog line and above every swarm body. Nothing else in the world carries a light that high.'),
               ('Risk', 'The faith read is thinner: only the halo and the carried fire say "holy". It can slide toward a plain war machine (board C). And a round head on square shoulders can read as a man in armour.')], sz=38)
    p.bar('C  LAMP BEARER  (no robe, four legs)')
    p.paste(shep_row(B.shep_bearer, B.shep_bearer_front, lab_bearer, 4.0))
    p.bullets([('Shape', '2.2 m at the back, 3.3 m at the lamp. A long body on four tall legs. The lamp hangs from a neck mast inside the halo. A big horn on its back.'),
               ('How it wakes them', 'The bellows fill 1.2 s (the drum swells, a rising wheeze), then the horn sounds. No strike: a call. Shells rise.'),
               ('Parts to shoot', 'Bellows (no more waking), lamp (flock loses its lead), a leg drive (it sinks at one corner), core in the flank.'),
               ('The 14 plates', '2 chest, 2 flank, 2 rump, 8 leg slabs.'),
               ('Why leader', 'A herd animal with a light on a pole: the lead animal. With the hound body it is one family. From the side it is the clearest of the three at 40 m.'),
               ('Risk', 'Four more legs to animate. With the hauler or the strider as swarm it is a different kind of animal. A horn is sound only: the waking act is weaker to SEE.')], sz=38)
    p.bar('MY ORDER: B, C, A')
    p.bullets([('B with any swarm body', 'The hammer keeps the act he already liked in the Shepherd (raise, strike, they rise) and drops the robe.'),
               ('C only with the hound', 'Then swarm and Shepherd are one herd.'),
               ('A only if he likes the priest', 'It is the most "faith", but it is the robe and the bell shape again.')], sz=38)
    p.save('SHEPHERD_looks.jpg')

def contact():
    cells = [(2.6, 1.1, lambda c, k=k: B.hauler(c, k), k) for k in B.H_ARMS]
    strip(cells[:4], 2.0).save(os.path.join(sheets.WORK, '_t_hauler1.jpg')); strip(cells[4:], 2.0).save(os.path.join(sheets.WORK, '_t_hauler2.jpg'))

if __name__ == '__main__':
    a = sys.argv[1] if len(sys.argv) > 1 else 'all'
    if a in ('hauler', 'all'): hauler_sheet()
    if a in ('hound', 'all'): hound_sheet()
    if a in ('strider', 'all'): strider_sheet()
    if a in ('group', 'all'): group()
    if a in ('shep', 'all'): shep()
