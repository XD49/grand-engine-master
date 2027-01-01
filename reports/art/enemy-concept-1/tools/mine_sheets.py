"""ROLLER-2 pictures: eye holes, the spiked mine, joining by magnet. Own drawings (Pillow), no AI.
Run: python mine_sheets.py [eye|mine|magnet|all]"""
import sys, math
from PIL import Image, ImageDraw
import bodies as B, mine as M
from bodies import S, man, lerp, INK, CORE
from sheets import Page, F, W, GREY, RED
from body_sheets import strip, wall, glow, SKY, SNOW, FOG, fogt

BLUE = (70, 150, 235, 255)
def snow(c, pts): c.poly(pts, SNOW + (255,))
def at(c, x, y, fn):
    c.put(dx=x, dy=y); fn(c); c.reset()
def spark(c, p, q, on=True):
    mx, my = (p[0] + q[0]) / 2, (p[1] + q[1]) / 2; dx, dy = q[0] - p[0], q[1] - p[1]; n = math.hypot(dx, dy) or 1; ux, uy = -dy / n, dx / n
    if not on: return
    for k in (-0.16, 0.0, 0.16):
        c.limb([(mx + ux * k - dx / n * 0.1, my + uy * k - dy / n * 0.1), (mx + ux * (k + 0.07), my + uy * (k + 0.07)), (mx + ux * k + dx / n * 0.1, my + uy * k + dy / n * 0.1)], 0.045, BLUE)

EYES = [('iris', '1  IRIS OF CAST LEAVES', [
            ('Tell', 'Six heavy leaves grind apart. The hole grows from a point to full. The clearest tell of the six: he sees HOW open it is.'),
            ('Target', 'Full round 26 cm when open. The best target.'),
            ('Risk', 'A round hole that widens is a camera or a pupil. It is the one closest to "cute eye". Six-sided, thick, slow and sooty helps; it does not remove it.')]),
        ('door', '2  FURNACE DOOR', [
            ('Tell', 'A round cast lid slides aside on two rails. A growing crescent of fire. Very clear, and it has a sound: iron on iron.'),
            ('Target', 'Full round 26 cm when open. As good as the iris.'),
            ('Risk', 'The least like an eye: it is a stove. But the lid needs room beside the hole, so two spikes fewer on that side. A little plain.')]),
        ('seam', '3  THE SEAM PARTS', [
            ('Tell', 'The mould seam cracks open and glows. Shut, it is only a line, so the unit looks whole and dead.'),
            ('Target', 'A slit 16 cm wide and 38 cm tall. Narrower than asked: harder to hit from the side of its path.'),
            ('Risk', 'The most frightening and the most ours: nobody reads a crack as cute. But a vertical slit can read as a cat\'s eye. And it is the smallest target.')]),
        ('grille', '4  PIERCED GRILLE', [
            ('Tell', 'A shutter turns behind seven holes. They light one after another. Clear at close range.'),
            ('Target', '26 cm across, but a third of it is iron. Shots on the bars should not count, or he will feel cheated.'),
            ('Risk', 'Reads as a speaker or a drain cover. At 10 m the holes melt into one dim spot.')]),
        ('socket', '5  DEEP SOCKET', [
            ('Tell', 'A plug draws back down a stepped funnel. The fire is far inside and small.'),
            ('Target', 'The weakest: the fire itself is 9 cm. The funnel is 26 cm, but only a straight-on shot reaches the core.'),
            ('Risk', 'A dot in rings is a target sign, or a pupil in an eye. At 10 m the fire is nearly gone.')]),
        ('holes', '6  RING OF SMALL HOLES', [
            ('Tell', 'Eight holes light up one by one round a boss, like a clock. The best COUNTDOWN: he sees when it will leap.'),
            ('Target', 'The worst: eight holes of 5 cm. There is no one place to shoot.'),
            ('Risk', 'Reads as a dial or a burner. Good tell, bad target.')])]

def fog_inset(kind, w, h):
    ins = Image.new('RGB', (w, h), FOG); d = ImageDraw.Draw(ins); gy = h - 70
    for y in range(gy - 10, h): d.line((0, y, w, y), fill=lerp(FOG, (236, 238, 241), min(1, (y - gy + 10) / 60)))
    pp = 831.5 / 10; t = fogt(10)
    for k, (tt, cap) in enumerate(((0.0, 'shut'), (1.0, 'open'))):
        s = S(2.0, 2.0, pp, ink=lerp(INK, FOG, t) + (255,), ground=0.0, ss=3, core=lerp(CORE, FOG, t * 0.5) + (255,)); s.dark = lerp(M.DARK, FOG, t) + (255,)
        s.ox = 1.0; M.mine_front(s, kind, tt)
        sp = s.out(); sp = sp.crop((0, 0, sp.width, sp.height - int(0.2 * pp)))
        x = int(w * (0.28 + 0.44 * k)); ins.paste(sp, (x - sp.width // 2, gy - sp.height), sp)
        d.text((x - 30, gy + 14), cap, font=F(26, True), fill=(90, 94, 100))
    d.rectangle((0, 0, w - 1, h - 1), outline=(120, 124, 130), width=3)
    d.text((14, 10), 'AT 10 m IN FOG, true size', font=F(26, True), fill=(70, 74, 82))
    return ins

GREYU = (120, 123, 130, 255); IRON = (96, 100, 108, 255); WOOD = (128, 98, 66, 255)
def U(c, x, y, ang=0, lit=True, eye=1.0):
    """a unit with its CENTRE at x, y"""
    ink = c.ink
    if not lit: c.ink = GREYU
    at(c, x, y - 0.585, lambda c: M.mine_side(c, 'spike', ang, lit=lit, eye=eye if lit else 0.0)); c.ink = ink

def metal_sheet():
    def wreck(c):
        c.poly([(0, 0), (0.5, 2.9), (2.0, 4.3), (7.5, 4.7), (9.0, 3.6), (9.0, 0)], IRON); c.poly([(8.9, 2.5), (12.4, 3.1), (12.4, 3.45), (8.9, 3.3)], IRON)
        for x in (2.2, 4.0, 5.8, 7.6): c.limb([(x, 0.1), (x + 0.15, 4.2)], 0.05, (70, 74, 82, 255))
        c.poly([(3.2, 1.2), (4.6, 1.2), (4.4, 2.4), (3.3, 2.3)], (40, 42, 48, 255))
        pts = [(-0.5, 0.62, 200), (-0.32, 1.72, 95), (0.0, 2.95, 320), (0.85, 3.98, 60), (3.0, 4.95, 150), (4.1, 5.05, 0)]
        for x, y, a in pts: U(c, x, y, a)
        for (x, y, a), (nx, ny) in zip(pts, ((1, 0.15), (1, 0.15), (0.8, -0.2), (0.7, -0.7), (0, -1), (0, -1))): spark(c, (x, y), (x + nx * 1.1, y + ny * 1.1))
        # leap and stick
        for i in range(9):
            t = i / 9; c.ell(-5.2 + 3.4 * t, 0.6 + 4.6 * t - 3.4 * t * t, 0.045, 0.045, (110, 114, 122, 255))
        U(c, -5.4, 0.585, 30); U(c, -1.65, 2.0, 10); spark(c, (-1.65, 2.0), (-0.55, 2.15))
        c.d.line([c.P(-2.6, 2.6), c.P(-2.6, 0.02)], fill=(110, 145, 185), width=6); c.label(-5.3, 3.75, 'leap and stick: up to 2.5 m', (40, 90, 150))
        c.label(1.5, 5.9, 'roll up: any height, slowly', (40, 90, 150))
        c.ox += 14.2; man(c)
    def larder(c):
        c.poly([(0, 0), (0.4, 3.6), (1.0, 3.6), (1.2, 0)], IRON); c.poly([(0.3, 3.3), (6.8, 3.9), (6.8, 4.25), (0.3, 3.9)], IRON)
        for x, a in ((1.9, 80), (2.95, 200), (4.0, 310), (5.05, 140), (6.1, 20)): U(c, x, 2.88 + (x - 0.3) * 0.092, a, lit=False)
        for y in (0.62, 1.68): U(c, 1.72, y, 100 + y * 90, lit=False)
        c.ox += 9.2; man(c)
    def drop(c):
        c.poly([(0, 0), (0.4, 3.6), (1.0, 3.6), (1.2, 0)], IRON); c.poly([(0.3, 3.3), (6.8, 3.9), (6.8, 4.25), (0.3, 3.9)], IRON)
        U(c, 1.9, 3.0, 80, lit=False); U(c, 6.1, 3.4, 20, lit=False)
        U(c, 2.95, 1.9, 200); U(c, 4.0, 0.9, 310); U(c, 5.2, 0.585, 0); U(c, 1.72, 0.62, 190)
        for x, y in ((2.95, 2.75), (4.0, 1.8), (4.0, 2.4)): c.limb([(x, y), (x, y + 0.45)], 0.03, (150, 155, 165, 255))
        c.ox += 9.4; B.shep_driver(c, 0.15)
    def metalwall(c):
        c.poly([(0, 0), (0.3, 0), (0.3, 3.0), (0, 3.0)], IRON)
        for y in (0.75, 1.5, 2.25): c.limb([(0, y), (0.3, y)], 0.03, (70, 74, 82, 255))
        for y, a in ((0.62, 190), (1.68, 80), (2.74, 300)): U(c, -0.55, y, a); spark(c, (-0.55, y), (0.45, y))
        U(c, 0.25, 3.58, 350); c.ox += 2.2; man(c)
    def woodwall(c):
        c.poly([(0, 0), (0.3, 0), (0.3, 3.0), (0, 3.0)], WOOD)
        for y in (0.5, 1.0, 1.5, 2.0, 2.5): c.limb([(0, y), (0.3, y)], 0.025, (90, 68, 46, 255))
        k = 0
        for row, n in enumerate((3, 2, 1)):
            for i in range(n): U(c, -0.62 - (n - 1 - i) * 1.0 - row * 0.5, 0.585 + row * 0.87, 40 + 77 * k); k += 1
        c.ox += 2.2; man(c)
    def machine(c):
        c.poly([(0, 0), (2.4, 0), (2.4, 1.8), (0, 1.8)], IRON); c.poly([(1.6, 1.8), (2.1, 1.8), (2.0, 3.4), (1.7, 3.4)], IRON); c.ell(0.8, 0.9, 0.5, 0.5, (70, 74, 82, 255))
        U(c, -0.55, 0.62, 170); spark(c, (-0.55, 0.62), (0.45, 0.62)); U(c, 0.7, 2.36, 250); spark(c, (0.7, 2.36), (0.7, 1.4)); U(c, 2.95, 1.2, 20); spark(c, (2.95, 1.2), (1.95, 1.2))
        c.ox += 4.6; man(c)
    p = Page(12000)
    p.title('ROLLER: THEY SNAP ONTO METAL', 'Decided: units clamp onto wrecks, metal walls and his metal buildings. Drawn at 0.9 m.')
    p.bar('ON THE CRASH WRECK')
    p.paste(strip([(21.4, 6.2, wreck, '')], 6.6, snow=False))
    p.bullets([('Two ways up', 'ROLL UP: it rolls up the iron, spikes ticking on the plate, a blue spark at the contact. Half its ground speed. LEAP AND STICK: it leaps and clamps where it lands, up to 2.5 m.'),
               ('How high', 'As high as the iron goes. The top of the wreck is not safe. My proposal.'),
               ('Overhangs', 'A magnet would hold under an overhang. I propose: they can HANG there but not MOVE there. So the old rule stays true for him: an overhang stops a climbing swarm.'),
               ('The tell', 'The tick of spikes on plate is loud and new. He hears them on his roof before he sees them.'),
               ('Weak point while climbing', 'On a wall the eye turns round slowly and the unit cannot leap. Shoot it and it simply falls off. Climbing units are easy kills: that is the price they pay.')], sz=38)
    p.bar('HIS BASE: IRON IS A LADDER, WOOD IS NOT')
    p.paste(strip([(5.4, 2.2, metalwall, 'METAL WALL 3 m: they roll straight up and over'), (7.4, 4.3, woodwall, 'WOOD WALL 3 m: no grip. They must pile: six reach 2.9 m'), (8.6, 2.2, machine, 'HIS MACHINES: they clamp on')], 4.6, snow=False))
    p.bullets([('Metal wall', 'Strong against damage, but a ladder for rollers. One unit is over a 3 m metal wall in a few seconds.'),
               ('Wood wall', 'They cannot climb it. But they pile, and at 0.9 m six units already reach 2.9 m. So wood only wins if it is HIGHER than the pile they can make, or if he shoots the pile.'),
               ('Honest about that', 'At 0.9 m the old "2 m wall" stops nothing. Wall heights in the building rules need a second look. My advice: piles cap at 3 high (2.6 m), so a 3 m wood wall holds and a 2 m one does not.'),
               ('Stone and snow', 'No grip either. Same as wood.'),
               ('His machines', 'Idea, not decided: a unit clamped on a machine jams it until he shoots it off. Strong pressure on a factory. Could be too much in number.'),
               ('The choice it gives him', 'Metal: tough but climbable. Wood: weak and burns but no grip. That is a real building decision, and it comes free from one rule.')], sz=38)
    p.bar('THE SHEPHERD HANGS ITS DORMANT SHELLS')
    p.paste(strip([(11.4, 1.0, larder, 'DORMANT: dark, frosted, hung under a wreck like fruit'), (12.6, 1.0, drop, 'THE HAMMER FALLS: they light, let go and drop')], 4.8, snow=False))
    p.bullets([('A second place to sleep', 'In the snow they are bumps he cannot see. On a wreck they are dark balls he CAN see, if he looks up. Wrecks are his loot places: now each one may be a nest.'),
               ('Fair warning', 'Hung shells are dark, frost-white on top, no fire. He can count them before he goes in. He can shoot them while they sleep: slow, loud, and it may bring the Shepherd.'),
               ('The waking act', 'The hammer blow runs through the iron. They light one by one, let go, and fall. A 3 m drop onto him is a leap hit.'),
               ('Why would they hang?', 'Off the ground they do not get buried and lost. It reads as a keeper storing its flock.')], sz=38)
    p.bar('WEAK POINTS', RED)
    p.bullets([('Nowhere is safe', 'With magnets, height on iron is no refuge. Keep wood, stone, snow and overhangs as real refuges or the game loses its breathing places.'),
               ('Wrecks are his reward places', 'If every wreck is a nest, looting becomes a chore. My advice: one wreck in three or four.'),
               ('Climbing pathfinding', 'Rolling up arbitrary metal shapes is real work for the Coder. Flat walls and marked wreck faces first; not every surface.'),
               ('His gun is metal', 'He will ask why his rifle and his metal gear are not pulled. Answer: the pull is short range, unit to plate. I would not add a pull on him.'),
               ('Sticking to each other anywhere', 'Forms, walls and machines all use the same spark. In a big fight there may be too many sparks to read.')], sz=38)
    p.save('ROLLER2_snap_onto_metal.jpg')

def iris_sheet():
    K = 3.2; e = 0.13 * K; LAMPC = (255, 214, 120, 255); DK = M.DARK + (255,)
    def face(t):
        def draw(c):
            c.detail = True; y = 0.72
            for k in range(10):
                a = 2 * math.pi * (k + 0.5) / 10; c.poly([(0.6 * math.cos(a - 0.16), y + 0.6 * math.sin(a - 0.16)), (0.78 * math.cos(a), y + 0.78 * math.sin(a)), (0.6 * math.cos(a + 0.16), y + 0.6 * math.sin(a + 0.16))])
            c.ell(0, y, 0.64, 0.64); M.eye(c, 'iris', t, 0, y, e)
            if t > 0.3:
                for dx in (-0.2, 0.0, 0.2): c.limb([(dx, y + e + 0.3), (dx + 0.05, y + e + 0.42), (dx - 0.03, y + e + 0.54)], 0.018, (150, 155, 165, 255))
            c.detail = False
        return draw
    def section(c):
        y = 0.95; wall = 0.06 * K; lf = 0.04 * K
        for sg in (1, -1):
            c.poly([(0, y + sg * e), (wall, y + sg * e), (wall + 0.08, y + sg * (e + 0.75)), (-0.1, y + sg * (e + 0.75)), (-0.18, y + sg * (e + 0.3)), (0, y + sg * (e + 0.3))])
            c.poly([(-0.06 - lf, y + sg * 0.16), (-0.06, y + sg * 0.2), (-0.06, y + sg * (e + 0.26)), (-0.06 - lf, y + sg * (e + 0.26))], DK)       # a leaf, cut through
            c.ell(-0.06 - lf / 2, y + sg * (e + 0.16), 0.05, 0.05, c.bg)                                                                   # its pin
            c.poly([(-0.14 - lf, y + sg * (e + 0.02)), (-0.3 - lf, y + sg * (e + 0.02)), (-0.3 - lf, y + sg * (e + 0.24)), (-0.14 - lf, y + sg * (e + 0.24))])  # ring gear
        c.ell(-1.0, y, 0.095 * K, 0.095 * K, c.corec); c.ell(-0.98, y - 0.02, 0.15, 0.14, LAMPC)
        for dy in (-0.14, 0.0, 0.14): c.limb([(-0.6, y + dy), (-0.5, y + dy + 0.04), (-0.4, y + dy - 0.03), (-0.3, y + dy + 0.02)], 0.016, (230, 150, 70, 255))
        c.label(0.32, y + 0.95, 'SHELL 6 cm', OR2); c.label(0.32, y + 0.45, 'LEAF 4 cm thick', OR2); c.label(0.32, y - 0.05, 'gap never seals', OR2)
        c.label(0.32, y - 0.6, 'RING turns all six', OR2); c.label(-1.75, y + 0.55, 'CORE, 20 cm back', OR2)
        c.d.line([c.P(0.4, y - e), c.P(0.4, y + e)], fill=(40, 90, 150), width=6); c.label(0.46, y - 0.33, '26 cm', (40, 90, 150))
    def leaf(c):
        y = 0.8
        pts = [(-0.5, y - 0.2), (-0.1, y - 0.42), (0.42, y - 0.3), (0.62, y + 0.05), (0.3, y + 0.12), (0.05, y + 0.02), (-0.2, y + 0.3), (-0.52, y + 0.25)]
        c.poly(pts); c.ell(-0.36, y + 0.05, 0.07, 0.07, c.bg); c.cut([(-0.1, y - 0.38), (0.0, y - 0.05)], 0.02); c.ell(0.3, y - 0.15, 0.05, 0.03, DK)
        c.poly([(0.5, y + 0.07), (0.62, y + 0.05), (0.56, y - 0.04)], c.bg)
        c.label(-0.62, y + 0.6, 'ONE LEAF: sand cast,', OR2); c.label(-0.62, y + 0.4, 'a chipped tip', OR2); c.label(-1.15, y - 0.55, 'pin hole', OR2)
    OR2 = (190, 90, 10)
    p = Page(8000)
    p.title('ROLLER: THE IRIS EYE, CLOSE UP', 'Decided: the iris of cast leaves. Six thick, sooty, uneven leaves. A furnace port, not a lens.')
    p.bar('WEAK POINT FIRST', RED)
    p.bullets([('It is still the one closest to a pupil', 'A round hole that widens and looks at him. Everything below is there to fight that. In motion it will be judged again.')], sz=38)
    p.bar('SHUT, A THIRD, TWO THIRDS, OPEN')
    p.paste(strip([(1.9, 0.95, face(t), cap) for t, cap in ((0.0, 'SHUT, rolling: two cracks of fire'), (0.33, 'A THIRD: 0.2 s'), (0.67, 'TWO THIRDS: 0.4 s'), (1.0, 'OPEN: 26 cm, 0.6 s to shoot'))], 1.75, snow=False))
    p.bullets([('Six-sided, never round', 'The hole is a crooked hexagon at every step. No two leaves are the same size. A lens is round and clean; this is neither.'),
               ('It never seals', 'Shut, two seams leak a crack of fire. So a rolling unit blinks a thin line, not a dot.'),
               ('Thick', 'Each leaf is 4 cm of cast iron. He sees a dark step, the edge of the leaves, all round the fire: the grey band in the picture.'),
               ('Slow and grinding', 'It opens in jerks over 0.6 s: leaf by leaf, not all six smoothly. Iron on iron, and soot falls out.'),
               ('Fire behind, not a glowing disc', 'The core sits 20 cm back. He looks down a short hot tunnel with heat haze over it. No flat orange lens.'),
               ('It does not follow him', 'The eye has no pupil to move. The whole ball must turn to aim. That alone removes most of the "looking at me" feeling.')], sz=38)
    p.bar('HOW IT IS BUILT')
    p.paste(strip([(4.4, 2.2, section, 'CUT THROUGH THE PORT, from the side (outside is right)'), (3.2, 1.3, leaf, ''), ], 2.1, snow=False))
    p.bullets([('Parts', 'Six leaves on six pins in the shell. One toothed ring behind them turns all six. Two moving pieces to animate: the ring, and the leaves as one set with a small offset each.'),
               ('Target', 'The hit box stays the 26 cm round. Shots that hit a leaf edge when it is part open do not count.'),
               ('Triangles', 'About 90 for the iris near (six leaves of 12, a rim, the tunnel). Far: a flat disc that swaps dark for lit. Inside the 420 already counted.')], sz=38)
    p.bar('AT 10 m IN FOG')
    ins = fog_inset('iris', 900, 330); row = Image.new('RGB', (W, 370), (215, 213, 206)); row.paste(ins, (510, 20)); p.paste(row)
    p.bullets([('Honest', 'At 10 m it is a spot of fire about 2 cm on his screen, six-sided or not. He reads lit or dark. All of the leaf work is for the last 5 m and for the boss forms.'),
               ('What carries at range', 'The crack of fire blinking as it rolls, then the spot growing in jerks. The jerks are the tell.')], sz=38)
    p.save('ROLLER2_iris_closeup.jpg')

def eye_sheet():
    p = Page(14000)
    p.title('ROLLER: THE EYE HOLE, 6 WAYS', 'On the spiked mine, 0.9 m. No square cut. A furnace port, not a pupil.')
    p.text('Each row: shut and rolling, opening, open at the stop before the leap. Then shut and open at 10 m in fog.', sz=34, col=GREY)
    cw = 1.5
    for kind, name, notes in EYES:
        p.bar(name)
        cells = [(cw, cw / 2, (lambda c, k=kind, t=t: M.mine_front(c, k, t)), cap) for t, cap in ((0.0, 'SHUT, rolling'), (0.5, 'OPENING'), (1.0, 'OPEN: shoot now'))]
        cells.append((cw, cw / 2, lambda c: None, ''))
        im = strip(cells, 1.42, snow=False)
        ppm = W / (4 * cw); ih = int(1.42 * ppm) - 30
        im.paste(fog_inset(kind, int(cw * ppm) - 30, ih), (int(3 * cw * ppm) + 15, im.height - ih - 15))
        p.paste(im); p.bullets(notes, sz=36)
    p.bar('MY ANSWER')
    p.bullets([('DECIDED after this sheet', 'The director chose 1, the IRIS. See the close-up sheet ROLLER2_iris_closeup.jpg. My pick below is kept as a record.'),
               ('Clearest target', 'Iris and furnace door: a full round 26 cm. Then the seam (narrow), the grille (barred). Socket and ring of holes fail as targets.'),
               ('Clearest tell', 'Iris (he sees how far open), then furnace door, then the ring of holes (a countdown).'),
               ('Least like a cute eye', 'Furnace door and seam. The iris is the most like a pupil.'),
               ('My pick: 2, the FURNACE DOOR', 'Full target, clear tell, a sound, and nobody will call it cute. It is a stove door on a mine.'),
               ('Second: 3, the SEAM', 'If he wants fear over fairness. It could be the look of a later, harder unit: same body, smaller target.'),
               ('A mix worth a look', 'Door lid that slides, with the seam running through it: the lid is split and the two halves part. Not drawn. Say if wanted.'),
               ('At 10 m, honest', 'All six are a spot of fire about 2 cm on his screen. What he reads at 10 m is lit or dark, not the shape. The shape matters inside 5 m and in the boss forms.')], sz=38)
    p.save('ROLLER2_eye_hole.jpg')

def mine_sheet():
    MS, MF = M.mine_side, M.mine_front
    p = Page(16000)
    p.title('ROLLER: THE SPIKED MINE', 'Shell A with spikes all round. The spikes are why it hurts him.')
    p.bar('3 KINDS OF SPIKE')
    p.paste(strip([(2.3, 1.15, lambda c: MS(c, 'horn', 15), 'A  HORNS: 8 long, capped, like a sea mine'), (2.3, 1.15, lambda c: MS(c, 'stud', 15), 'B  STUDS: 16 low cast knobs'),
                   (2.3, 1.15, lambda c: MS(c, 'spike', 15), 'C  SPIKES: short and thick. DECIDED'), (1.5, 0.75, man, '1.8 m')], 2.1, snow=False))
    p.paste(strip([(2.3, 1.15, lambda c: MF(c, 'iris', 1, var='horn'), 'A front'), (2.3, 1.15, lambda c: MF(c, 'iris', 1, var='stud'), 'B front'),
                   (2.3, 1.15, lambda c: MF(c, 'iris', 1, var='spike'), 'C front, with the iris eye'), (1.5, 0.75, lambda c: None, '')], 1.5, snow=False))
    p.bullets([('A  Horns', 'The true sea-mine look: he knows it at once. But thin horns snap in his mind, they tangle when units stack, and long horns make it roll like a square wheel.'),
               ('B  Studs', 'Rolls best and stacks best. But a stud does not look like it wounds. It is a mace head or a dog toy.'),
               ('C  Spikes: DECIDED by the director', 'About 40 on the whole ball; 12 show in outline. Short cast pyramids as thick as a fist. They clearly wound, they do not snap, and units mesh spike between spike.'),
               ('Count, honest', '12 round the rim in this side view. All over the ball it is about 40 spikes. That is the triangle cost: see numbers.')], sz=38)
    p.bar('SIZE: 0.9 m (decided)')
    def sizes(c):
        MS(c, 'spike', 15); c.ox += 1.6; MF(c, 'iris', 1); c.ox += 1.7; man(c)
    def sunk(c):
        MS(c, 'spike', 60); c.ox += 1.6; MF(c, 'iris', 1); c.ox += 1.7; man(c); c.ox -= 3.3; snow(c, [(-1.2, 0), (-1.2, 0.4), (4.3, 0.4), (4.3, 0)])
    p.paste(strip([(5.5, 1.2, sizes, 'Shell 0.9 m. 1.17 m over the spikes. Side and front.'), (5.5, 1.2, sunk, 'In 40 cm of fresh snow: 77 cm shows, hip high')], 2.1, snow=False))
    p.bullets([('The eye', 'A 26 cm port at 58 cm from the ground on hard snow, lower when it has sunk.'),
               ('The cost of 0.9', 'Forms get big: a chain of 12 is 11 m, a wall of 9 is 2.9 m high. And a loose pile of six already tops a 2 m wall.')], sz=38)
    p.bar('ROLLING ON SPIKES')
    def fresh(c):
        snow(c, [(-1.9, 0), (-1.9, 0.12), (-0.5, 0.12), (-0.5, 0)])
        MS(c, 'spike', 70)
        snow(c, [(0.1, 0), (0.1, 0.45), (0.45, 0.62), (0.8, 0.45), (2.0, 0.4), (2.0, 0)])
        for dx, dy in ((-0.75, 0.75), (-0.95, 0.55), (-0.85, 0.95)): c.ell(dx, dy, 0.05, 0.05, SNOW + (255,))
    def packed(c):
        snow(c, [(-1.9, 0), (-1.9, 0.14), (2.0, 0.14), (2.0, 0)]); at(c, 0, 0.1, lambda c: MS(c, 'spike', 200))
    def track(c):      # seen from above
        snow(c, [(-1.8, 0.05), (1.8, 0.05), (1.8, 1.55), (-1.8, 1.55)])
        c.poly([(-1.8, 0.35), (1.8, 0.35), (1.8, 1.25), (-1.8, 1.25)], (226, 231, 238, 255))
        for i in range(13):
            for j, yy in enumerate((0.45, 0.65, 0.8, 0.95, 1.15)):
                c.ell(-1.7 + i * 0.28 + (0.14 if j % 2 else 0), yy, 0.045, 0.045, (150, 160, 175, 255))
    p.paste(strip([(3.9, 1.9, fresh, 'FRESH SNOW: sinks to its spikes, ploughs. Spikes throw snow up behind.'), (3.9, 1.9, packed, 'PACKED TRAIL: rides on the spike tips. Fast.'),
                   (3.8, 1.9, track, 'THE TRACK from above: a groove 0.9 m wide full of punch holes')], 1.7, snow=False))
    p.bullets([('Grip', 'Spikes are paddles. In fresh snow it still sinks and ploughs, but it no longer spins in place: better uphill than the smooth ball. Still slower than him in fresh snow.'),
               ('On his packed trail', 'It rolls on the tips and chews the trail up. A walked path with punch holes in it means rollers used it. He can read that.'),
               ('It does not roll smooth', 'Twelve spikes make it rock and clatter: a heavy tick, tick, tick that speeds up. That is its sound and its warning.'),
               ('On ice and rock', 'Tips skate. It is loud and poor at turning. A frozen pond is a place to fight them.')], sz=38)
    p.bar('THE KICK RAM, AND HOW THE SPIKES WOUND')
    def ram(c):
        MS(c, 'spike', 8, kick=0.3); c.label(-1.9, 2.25, 'RAM = the fat spike', (190, 90, 10)); c.label(-1.9, 1.95, 'opposite the eye', (190, 90, 10))
    def leap(c):
        at(c, 0.0, 0.75, lambda c: MS(c, 'spike', -8)); c.ox += 1.55; man(c)
    def over(c):
        c.put(rot=90, piv=(0, 0), dx=0.9, dy=0.18); man(c); c.reset(); at(c, -0.3, 0.3, lambda c: MS(c, 'spike', 250))
    def crowd(c):
        man(c)
        for x, y, a in ((-0.95, 0, 8), (0.95, 0, 170), (-1.55, 0.75, 30), (1.5, 0.8, 140), (-2.0, 0, 200), (2.05, 0, 300)): at(c, x, y, lambda c, a=a: MS(c, 'spike', a))
    p.paste(strip([(3.6, 2.1, ram, 'STOP, AIM, KICK'), (3.5, 0.9, leap, '1  LEAP HIT'), (3.4, 1.4, over, '2  RUN OVER'), (5.0, 2.5, crowd, '3  CROWDED')], 2.6, snow=False))
    p.bullets([('The ram', 'One spike is fatter: the ram, straight opposite the eye. It fires into the ground and throws the unit eye first. So the eye and the ram are always on one line: if he sees the eye, it is aimed.'),
               ('Shoot the ram', 'From behind or as it rolls round. That unit can only roll after that. My proposal, third hit box.'),
               ('1  Leap hit', 'A heavy blow plus a spike wound: big damage, he is knocked down, and he bleeds for a few seconds. The bleed is new: my proposal.'),
               ('2  Run over', 'Only when he is down or on a packed trail. Many small wounds as it goes across.'),
               ('3  Crowded', 'Pressed between units he takes steady spike damage and cannot walk out: he must dodge or climb. This is "kill by crowding" made visible.'),
               ('Why it reads', 'He never has to be told why a rolling ball hurts. He can see it.')], sz=38)
    p.bar('WHAT SPIKES CHANGE IN THE NUMBERS')
    p.table([['What', 'Smooth ball 0.7 m (before)', 'Spiked mine, 0.9 m'],
             ['Triangles near', 'about 220', 'about 420 (40 spikes of 4 faces, shell 180, eye and ram 80)'],
             ['Triangles far', 'about 80', 'about 110 (a ball and 12 flat spikes)'],
             ['For 96 at once', 'about 10,500', 'about 16,800 (20 near + 76 far)'],
             ['Moving parts', '2', '3: shell, eye lid, ram'],
             ['Hit boxes (m from feet)', 'core 0.35 high', 'core: centre 0.58, 0.26 wide, 0.26 high, 0.16 deep, front +0.38. Ram: centre 0.58, 0.16 x 0.16 x 0.22, back -0.50. Body: centre 0.58, 1.17 all ways']], [400, 430, 1010], sz=32)
    p.text('Estimates, not measured. The body box is over the spikes; it could be the shell only (0.9) if shots between spikes should miss.', sz=30, col=GREY)
    p.bar('WEAK POINTS', RED)
    p.bullets([('Familiar', 'A spiked ball is a sea mine, a mace, a well-known game trap. The heavy cast iris and the magnet forms must carry "ours".'),
               ('Stacking is no longer free', 'Smooth balls pile by themselves. Spiked ones lock at odd angles. The pile needs the magnet to look right, and piles will look messier than I draw.'),
               ('Spikes hide the eye', 'From the side the spikes round the port cover part of it. I keep a clear ring round the eye, so near the eye there are no spikes: a bald patch.'),
               ('Cute is mostly gone', 'The spikes and the heavy iris do the work. What remains: a single leaping ball can still be funny when it misses and sticks in the snow.'),
               ('Costs 60 percent more triangles', 'Still under the old bodies, but no longer half.')], sz=38)
    p.save('ROLLER2_spiked_mine.jpg')

def magnet_sheet():
    MS, MF = M.mine_side, M.mine_front; D = 1.0      # centre to centre when clamped: spikes between spikes
    def unit(c, x, y, ang, lit=True, eye=1.0):
        ink = c.ink
        if not lit: c.ink = (120, 123, 130, 255)
        at(c, x, y, lambda c: MS(c, 'spike', ang, lit=lit, eye=eye if lit else 0.6)); c.ink = ink
    def chain_pts(n_flat, rise): return [(i * D, 0.0) for i in range(n_flat)] + rise
    def draw_chain(c, pts, dead=None, head=True):
        for i, (x, y) in enumerate(pts):
            unit(c, x, y, (0 if (head and i == len(pts) - 1) else 75 + i * 47 + (15 if i % 2 else 0)), lit=(i != dead))
        for i, (x, y) in enumerate(pts):
            if i and i != dead and i - 1 != dead: spark(c, (x, y + 0.585), (pts[i - 1][0], pts[i - 1][1] + 0.585))
    def hold(c):
        draw_chain(c, [(0, 0), (D, 0)], head=False)
    def broken(c):
        pts = [(0, 0), (D, 0), (2 * D + 0.25, -0.08), (3 * D + 0.5, 0), (4 * D + 0.5, 0)]
        draw_chain(c, pts, dead=2, head=False)
    def sticks(c):
        c.poly([(1.0, 0), (1.5, 0), (1.5, 3.0), (1.0, 3.0)], (96, 100, 108, 255)); c.poly([(0.2, 3.0), (1.5, 3.0), (1.5, 3.2), (0.2, 3.2)], (96, 100, 108, 255))
        for x, y, a in ((0.42, 0.0, 200), (0.42, 1.0, 90), (0.42, 2.0, 330)): unit(c, x, y, a)
        spark(c, (0.42, 0.585), (0.42, 1.585)); spark(c, (0.42, 1.585), (0.42, 2.585))
        for y in (0.585, 1.585, 2.585): spark(c, (0.7, y), (1.2, y))
        c.ox += 2.7; man(c)
    def snake(c):
        a = 7 * D
        draw_chain(c, chain_pts(8, [(a + 0.8, 0.6), (a + 1.3, 1.45), (a + 2.0, 2.15), (a + 3.0, 2.25)])); c.ox += a + 4.8; man(c)
    def wallram(c):
        pts = {}
        for row, n in enumerate((4, 3, 2)):
            for i in range(n): pts[(row, i)] = ((i - (n - 1) / 2) * D, row * 0.87)
        for (r, i), (x, y) in pts.items():
            if i: spark(c, (x, y + 0.585), (x - D, y + 0.585))
            if r:
                for j in (i, i + 1): spark(c, (x, y + 0.585), (pts[(r - 1, j)][0], pts[(r - 1, j)][1] + 0.585))
        for (r, i), (x, y) in pts.items(): unit(c, x, y, 20 + 70 * i + 50 * r, eye=1.0 if (r + i) % 3 == 0 else 0.0)
        c.ox += 4.6
        for i in range(4):
            if i: spark(c, (i * D, 0.585), ((i - 1) * D, 0.585))
        for i in range(4): at(c, i * D, 0, lambda c, i=i: MF(c, 'iris', 1.0 if i % 2 == 0 else 0.0))
        c.ox += 4.6; man(c)
    def figure(c):
        h = 0.9
        u = [(-0.52, 0), (0.52, 0), (-0.52, h), (0.52, h), (-0.52, 2 * h), (0.52, 2 * h), (-0.5, 3 * h), (0.5, 3 * h), (-0.5, 4 * h), (0.5, 4 * h),
             (-1.5, 4 * h), (1.5, 4 * h), (-1.75, 3 * h + 0.05), (1.75, 3 * h + 0.05), (0.0, 5 * h - 0.03)]
        links = [(0, 2), (2, 4), (4, 6), (6, 8), (1, 3), (3, 5), (5, 7), (7, 9), (4, 5), (6, 7), (8, 9), (8, 10), (9, 11), (10, 12), (11, 13), (8, 14), (9, 14)]
        for a, b in links: spark(c, (u[a][0], u[a][1] + 0.585), (u[b][0], u[b][1] + 0.585))
        for i, (x, y) in enumerate(u): unit(c, x, y, 0 if i == 14 else 35 + i * 53, eye=1.0 if i in (14, 3, 6) else 0.0)
        c.ox += 3.6; man(c)
    p = Page(14000)
    p.title('ROLLER: JOINING BY MAGNET', 'No hooks, no rings, no chain. Units clamp spike between spike. Drawn at 0.9 m.')
    p.bar('THE HOLD')
    p.paste(strip([(3.4, 1.2, hold, 'CLAMPED: spikes mesh, blue sparks jump where two units hold'), (6.6, 1.1, broken, 'A KILLED UNIT goes dark. Its magnet dies with its core. The form breaks THERE.'),
                   (4.4, 0.9, sticks, 'They also climb iron: a wreck wall, HIS metal wall')], 3.5, snow=False))
    p.bullets([('How he reads the hold', 'A small blue spark jumps between every two joined units, with a hum. No spark = not joined. Blue is used nowhere else on the enemy, so it means "magnet" only. My proposal; the Lead offered hum, frost or spark and I take spark + hum.'),
               ('Where a form breaks', 'A unit\'s magnet dies with its core. Kill one and it goes dark, its sparks stop, and it drops out. The neighbours must roll together again: 2 s in which the form is open.'),
               ('Frost as a second sign', 'Joined units pull frost into lines between them, like iron filings. Cheap as a texture. Only worth it if the spark is too weak in fog.')], sz=38)
    p.bar('1  THE CHAIN  (12 units, 11 m, head at 2.8 m)')
    p.paste(strip([(15.6, 1.0, snake, '')], 3.8, snow=False))
    p.bullets([('What it does', 'A line of units end to end in one groove. The front four lift off the ground on the pull of the ones behind: a rearing head with its eye on him. It strikes down like a flail.'),
               ('How to kill it', 'The head unit, or any link: the chain breaks at the dark unit and the front part falls.')], sz=38)
    p.bar('2  THE WALL (9)  AND  THE RAM (4 abreast)')
    p.paste(strip([(14.2, 2.2, wallram, '')], 3.6, snow=False))
    p.bullets([('Wall', '4-3-2, 2.9 m high and 4 m wide. It blocks his shots at the Shepherd. Only some eyes are open at a time: those are the ones to shoot.'),
               ('Ram', 'Four side by side roll as one spiked log 4.2 m wide. Shoot one and it splits into two short logs that veer apart.'),
               ('How to kill it', 'Wall: a bottom unit. The stack above loses its hold and falls.')], sz=38)
    p.bar('3  THE TALL ONE  (15 units, 5.6 m)')
    p.paste(strip([(8.2, 2.6, figure, '')], 6.0, snow=False))
    p.bullets([('What it does', 'Legs of three, trunk of four, arms of two, one head. At 0.9 m a unit it is 5.6 m tall: a real boss.'),
               ('How to kill it', 'Head unit, or a knee: it falls to that side and must rebuild.'),
               ('Frank', 'Still the form most likely to look like a toy. Spikes help: it is now a thing of maces, not of snowballs. I would still build the chain first.')], sz=38)
    p.bar('MAGNET AGAINST HOOKS, FRANKLY')
    p.bullets([('Gains: forms anywhere, any shape', 'No fixed hook and ring, so any unit joins any unit at any angle. Forms can break and re-form in the fight. New forms later cost no new art.'),
               ('Gains: they stick to iron', 'Wreck walls, his metal walls, his machines. A metal wall is no longer a safe wall: they roll up it. Wood and stone stay safe. That gives his building materials a meaning. Overhangs of iron too? I would say no: keep the overhang rule.'),
               ('Gains: his own iron', 'An idea, not decided: a joined form pulls at his gun for a moment, or loose scrap flies to it. Strong, but it takes control from him. I would not start with it.'),
               ('Loses: the hold is invisible', 'A hook he can see. A magnet he cannot. All of the reading now hangs on the spark and the dark dead unit. In thick fog at 30 m he will not see sparks.'),
               ('Loses: it is less physical', 'Hooks look like a machine faith built by hand. Magnets lean toward science fiction. The spark must stay small and cold, not a lightning show.'),
               ('Loses: why do loose ones not clump?', 'He will ask. Answer: the magnet is only switched on by a Shepherd\'s order. Loose rollers are not magnetic. So killing the Shepherd also stops all joining.'),
               ('My view', 'Magnet is the better choice for the game: more forms, a use for metal against wood, a clear reason the Shepherd matters. The price is one more effect to read.')], sz=38)
    p.save('ROLLER2_magnet_joining.jpg')

if __name__ == '__main__':
    a = sys.argv[1] if len(sys.argv) > 1 else 'all'
    if a in ('eye', 'all'): eye_sheet()
    if a in ('mine', 'all'): mine_sheet()
    if a in ('magnet', 'all'): magnet_sheet()
    if a in ('metal', 'all'): metal_sheet()
    if a in ('iris', 'all'): iris_sheet()
