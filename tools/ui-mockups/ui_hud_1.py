"""UI-HUD-1: gun, ammo and injectors at the bottom right. Pictures only, true 1080p size.
   python ui_hud_1.py [123]"""
import os
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
import ui_night_1 as N
import ui_ammo_2 as A
import ui_body_1 as B
import ui_state_1 as S
from ui_state_1 import W, LIGHTS, GREY, WHITE, PALE, SS, plate, ink, shape, label, clock

RD = (226, 70, 56)
DIM = (112, 120, 130)
OUT = 'reports/ui/ui-hud-1'
# ---------------------------------------------------------------- places, px at 1920 x 1080
IX, IY = 1816, 860                        # the injector square, 64, on top of the gun plate
WAIT = -17                                # the wait, middle of the text, from the top of the square
GX, GY, GW, GH = 1568, 936, 312, 104      # the gun plate
GUNW = 150                                # gun picture, 150 x 45
BIG, SPARE = 64, 30                       # text


def P(*q):
    return np.array(q, float)


def R(x0, y0, x1, y1):
    return P((x0, y0), (x1, y0), (x1, y1), (x0, y1))


GRIP = lambda x, y, h=10: P((x, y), (x + 7, y), (x + 4, y + h), (x - 3, y + h))
# side views in a 100 x 30 box, muzzle to the right (turned to the left when drawn)
GUNS = dict(
    rifle=[P((0, 9), (17, 8), (17, 16), (5, 20), (0, 20)), R(16, 7, 53, 16), R(52, 8, 77, 14), R(76, 10, 99, 12.4), P((38, 16), (46, 16), (51, 28), (43, 29)), GRIP(23, 16), R(26, 3.4, 44, 5.6), R(28, 5, 31, 8), R(39, 5, 42, 8), R(90, 6, 92, 11)],
    pistol=[R(28, 5, 76, 13), R(31, 13, 64, 16.5), P((30, 13), (43, 13), (38, 30), (25, 30)), R(43, 21, 54, 23), R(52, 15, 54.4, 23)],
    shotgun=[P((0, 13), (21, 8), (21, 16), (2, 23), (0, 23)), R(20, 7.5, 42, 16), R(41, 8, 99, 10.8), R(41, 12.4, 86, 15), R(54, 11.4, 73, 17.4), GRIP(25, 15, 8)],
    sniper=[P((0, 11), (21, 11), (21, 18), (10, 19), (4, 24), (0, 24)), R(20, 11, 48, 18), R(47, 13, 100, 15), R(93, 11.6, 100, 16.4), R(23, 2.6, 51, 7.6), R(29, 7, 32, 12), R(42, 7, 45, 12), R(36, 18, 43, 23), GRIP(25, 18, 9), P((66, 15), (69, 15), (65, 28), (62, 28))],
    machine_gun=[P((0, 8), (15, 7), (15, 17), (0, 20)), R(14, 6, 57, 17), R(31, 16, 50, 29), R(56, 8, 83, 14), R(82, 10, 99, 12.6), GRIP(20, 17), R(30, 2.4, 44, 4.4), R(30, 3, 32, 7), R(42, 3, 44, 7), P((77, 14), (79.5, 14), (87, 29), (84, 29)), P((75, 14), (78, 14), (71, 29), (68, 29))],
    launcher=[P((0, 8), (19, 7), (19, 15), (0, 20)), R(18, 4.6, 91, 16), R(89, 2.4, 98, 18.2), GRIP(27, 16), GRIP(64, 16), R(50, .4, 56, 5)])
NAMES = dict(rifle='rifle', pistol='pistol', shotgun='shotgun', sniper='sniper', machine_gun='machine gun', launcher='launcher')
MAG = [P((26, 8), (70, 8), (84, 88), (40, 92))]
ROUND = [P((50, 4), (62, 20), (66, 38), (34, 38), (38, 20)), R(34, 42, 66, 94)]


def mask(polys, w, h, bw, bh, flip=False):
    m = Image.new('L', (w * SS, h * SS))
    d = ImageDraw.Draw(m)
    for q in polys:
        d.polygon([(((bw - x) if flip else x) / bw * w * SS, y / bh * h * SS) for x, y in q], fill=255)
    return m.resize((w, h), Image.LANCZOS)


gunmask = lambda g, z=1.0: mask(GUNS[g], int(GUNW * z), int(GUNW * .3 * z), 100, 30, True)
ammomask = lambda k, z=1.0: mask(MAG if k == 'mag' else ROUND, int(28 * z), int(30 * z), 93, 100)


def gun(im, light, g='rifle', n=45, spare=3, kind='mag', low=10, load=None, x=GX, y=GY, z=1.0):
    """load = how far the reload is, 0 to 1"""
    q = lambda v: int(round(v * z))
    plate(im, x, y, q(GW), q(GH), 1, 4, .86)
    ink(im, gunmask(g, z), (x + q(14), y + q(11)), PALE, 1, light)
    c = WHITE if spare else RD
    ink(im, ammomask(kind, z), (x + q(16), y + q(62)), PALE if spare else RD, 1, light if spare else 'day')
    label(im, x + q(52), y + q(78), str(spare), SPARE, light if spare else 'day', z, anchor='l', col=c)
    red = load is None and n <= low
    label(im, x + q(GW - 16), y + q(50), str(n), BIG, 'day' if red else light, z, anchor='r', col=RD if red else DIM if load is not None else WHITE)
    if load is not None:
        im.paste((44, 48, 54), (x + q(178), y + q(88), x + q(GW - 16), y + q(94)))
        im.paste(tuple(int(v * S.DIMMED[light]) for v in WHITE), (x + q(178), y + q(88), x + q(178) + int(q(GW - 16 - 178) * load), y + q(94)))
    return im


def heal(im, light, on, x=410, y=1016, z=1.0):
    """the plus beside the life bar. on: healing. off: waiting after a hurt, only its outline"""
    q = int(24 * z)
    m = mask([R(35, 4, 65, 96), R(4, 35, 96, 65)], q, q, 100, 100)
    if on:
        ink(im, m, (x, y), WHITE, 1, light, edge=2)
    else:
        ink(im, m, (x, y), (30, 33, 38), 1, 'day', edge=2)
        ink(im, S.rim(m, 3), (x, y), (150, 158, 168), 1, light)
    return im


def injector(im, light, n=2, wait=None, using=None, x=IX, y=IY, z=1.0, press=None, broken=None, wall=False):
    """n = carried; wait = seconds to the next; using = how much of the shot is in, 0 to 1;
    press = how far the 1 s of use is; broken = the same, when a knock stopped it; wall = he cannot use it now"""
    q = int(64 * z)
    plate(im, x, y, q, q, 1, 4, .86)
    if using is not None:
        h = int((q - 8 * z) * (1 - using))
        im.paste(tuple(int(v * .42 * S.DIMMED[light]) for v in PALE), (int(x + 4 * z), int(y + q - 4 * z - h), int(x + q - 4 * z), int(y + q - 4 * z)))
    for v, c in ((press, PALE), (broken, RD)):
        if v is not None:
            h = int((q - 8 * z) * v)
            im.paste(tuple(int(u * (.42 if c is PALE else .6) * S.DIMMED[light]) for u in c), (int(x + 4 * z), int(y + q - 4 * z - h), int(x + q - 4 * z), int(y + q - 4 * z)))
    on = n and (wait is None or using is not None) and not wall
    ink(im, shape('tube', 46 * z, q, q, 1 * z, 9 * z), (x, y), PALE if on else DIM, 1, light)
    label(im, x + q - 7 * z, y + q - 17 * z, str(n), 24, light, z, anchor='r', col=WHITE if n else DIM)
    if wait and n:
        label(im, x + q / 2, y + WAIT * z, clock(wait), 22, light, z)
    return im


CUT = (1385, 800, 535, 280)
HOT, COLD, HEAT, ROOF = S.HOT, S.COLD, S.HEAT, S.ROOF


def hud(light, pose='low', ts=(), bar=True, g=dict(), inj=dict(), life=.8, cold=.55, aim=False, items=True, plus=None):
    im = S.body(light, pose, True, cold if bar else 1.0)
    if items:
        S.itembar(im)
    if bar:
        im = N.lifebar(im, 40, 1016, life=life, cold=cold)
        if plus is not None:
            heal(im, light, plus)
    S.tiles(im, ts, light)
    if inj is not None:
        injector(im, light, **inj)
    if g is not None:
        gun(im, light, **g)
    return N.cross(im) if aim else im


def cell(light, g=None, inj=None):
    return A.crop(hud(light, 'low', (), False, g, inj, items=False), *CUT)


TOP = 832                                 # the top of the whole stack, with the wait showing


def dims(im, f=None, c=(120, 200, 210)):
    d = ImageDraw.Draw(im)
    f = f or N.F(26, False)

    def h(x0, x1, y, t):
        d.line([(x0, y), (x1, y)], fill=c, width=2)
        for x in (x0, x1):
            d.line([(x, y - 7), (x, y + 7)], fill=c, width=2)
        d.text(((x0 + x1) / 2, y - 20), t, font=f, fill=c, anchor='mm')

    def v(y0, y1, x, t, side=1):
        d.line([(x, y0), (x, y1)], fill=c, width=2)
        for y in (y0, y1):
            d.line([(x - 7, y), (x + 7, y)], fill=c, width=2)
        d.text((x + 14 * side, (y0 + y1) / 2), t, font=f, fill=c, anchor='lm' if side > 0 else 'rm')
    return d, h, v, f, c


def spec():
    z, ox, oy = 2, 110, 60 - TOP * 2
    im = Image.new('RGB', (W, 730), GREY)
    X, Y = lambda x: ox + (x - GX) * z, lambda y: oy + y * z
    gun(im, 'fog', 'rifle', 45, 3, x=X(GX), y=Y(GY), z=z)
    injector(im, 'fog', 1, 9, x=X(IX), y=Y(IY), z=z)
    d, h, v, f, c = dims(im)
    h(X(GX), X(GX + GW), Y(GY) - 22, '')
    d.text((X(GX) + 200, Y(GY) - 44), '312', font=f, fill=c, anchor='mm')
    v(Y(IY), Y(IY + 64), X(IX) - 24, '64', -1)
    v(Y(GY), Y(GY + GH), X(GX) - 24, '104', -1)
    v(Y(TOP), Y(GY + GH), X(GX + GW) + 30, '208 in all')
    for i, t in enumerate(('gun plate: left 1568, top 936, 40 from the right and the bottom', 'injector square: left 1816, top 860, 12 above the plate', 'wait: 22, middle at y 843, over the middle of the square', 'big number 64, spare number 30, injector count 24')):
        d.text((40, Y(GY + GH) + 46 + i * 50), t, font=f, fill=c, anchor='lm')
    return im


def room(im):
    """how far the stack is from the aim point"""
    im = im.copy()
    d, h, v, f, c = dims(im, N.F(44, False), (150, 225, 235))
    d.rectangle([GX - 6, TOP - 4, GX + GW + 6, GY + GH + 6], outline=c, width=3)
    v(540, TOP - 4, 1720, '292', 1)
    h(960, GX - 6, 660, '608')
    d.line([(960, 560), (960, 680)], fill=c, width=2)
    d.line([(980, 540), (1740, 540)], fill=c, width=2)
    return im


def p1():
    full = dict(n=45, spare=3)
    c = [cell(l, dict(n=32, spare=3), dict(n=2)) for l, _ in LIGHTS]
    n = [n for _, n in LIGHTS]
    k = lambda *a: [cell('dark', *x) for x in a]
    N.sheet('1_gun_block', 'Gun, ammo and injectors', 'Gun at the far right. Injector on top of it, its wait above that.', [
        ('Cons', B.NO(), CONS),
        ('True size, four lights', A.stack(A.row(c[:2], n[:2]), A.row(c[2:], n[2:])), []),
        ('Ammo', A.stack(
            A.row(k((full, dict(n=2)), (dict(n=9, spare=3), dict(n=2))), ['full: 45, and 3 magazines', '10 or fewer: red']),
            A.row(k((dict(n=0, spare=3), dict(n=2)), (dict(n=9, spare=3, load=.6), dict(n=2))), ['empty: red 0', 'reloading: grey, a bar fills, 2 s']),
            A.row(k((dict(n=31, spare=0), dict(n=2)), (dict(n=0, spare=0), dict(n=2))), ['last magazine: red 0 below', 'nothing left'])), []),
        ('Injectors', A.stack(
            A.row(k((full, dict(n=2)), (full, dict(n=2, press=.6))), ['two, ready', '1. he uses one: it fills, 1 s']),
            A.row(k((full, dict(n=1, wait=15, using=.4)), (full, dict(n=1, wait=9))), ['2. it works: it drains, 2.5 s', '3. grey: 9 s to the next']),
            A.row(k((full, dict(n=2, broken=.6)), (full, dict(n=0))), ['knocked down: red, still 2', 'none left'])), ['Knocked down in the first second: he keeps the injector and can try again at once.']),
        ('Healing or waiting, true size', healing(), ['The plus sits beside the life bar.', 'No plus: nothing heals him here.']),
        ('Which gun: room for all six', six(), ['Only the shape changes. The numbers stay in place.', 'These shapes are mine. Only the rifle is close to a model we have.']),
        ('Sizes, in px at 1080p', spec(), [])], [])


CONS = ['The corner is taller: 180 px, and 208 while he waits. It was 104.', 'With the gun away, the injector stands alone over an empty corner.', 'The corner is far from the aim point. In a fight he can miss the red.', 'The gun block is up all the time he holds a gun.', 'The spare count is magazines. A half-full one he throws away is not shown.', 'Four plain numbers near each other: rounds, spares, injectors, seconds.']


def healing():
    def c(l, plus):
        return A.crop(hud(l, 'low', [HOT], True, None, None, .7, .5, False, False, plus), 0, 800, 535, 280)
    return A.stack(A.row([c('dark', True), c('dark', False)], ['healing', 'just hurt: waits 5 s']), A.row([c('day', True), c('day', False)], ['healing', 'just hurt: waits 5 s']))


def six():
    im = Image.new('RGB', (W, 3 * 124 + 60 + 3 * 44), GREY)
    d = ImageDraw.Draw(im)
    rows = [('rifle', 45, 3, 'mag'), ('pistol', 14, 6, 'mag'), ('shotgun', 6, 24, 'round'), ('sniper', 5, 4, 'mag'), ('machine_gun', 120, 2, 'mag'), ('launcher', 1, 8, 'round')]
    for i, (g, n, s, k) in enumerate(rows):
        x, y = 120 + i % 2 * 528, 24 + i // 2 * 180
        gun(im, 'fog', g, n, s, k, 0, x=x, y=y)
        d.text((x + GW / 2, y + GH + 24), NAMES[g], font=N.F(30), fill=(236, 240, 244), anchor='mm')
    return im


def p2():
    top = lambda i, x, y, w, h: A.crop(i, x, y, w, h)
    fight = hud('fire', 'aim', [HOT, HEAT, ROOF], True, dict(n=9, spare=2), dict(n=1, wait=9), .62, .5, True, True, False)
    walk = hud('day', 'low', [], False, dict(n=45, spare=3), dict(n=2))
    away = hud('dark', 'climb', [HOT], True, None, dict(n=2, wall=True), .8, .5, False, True, True)
    away = N.vline(away, 1022, 620, 150, .62, False)
    calm = hud('dark', 'climb', [HOT], False, None, None)
    calm = N.vline(calm, 1022, 620, 150, .62, False)
    N.sheet('2_whole_screen', 'The whole screen', 'Left: him. Middle: his ten items. Right: gun and injectors.', [
        ('Cons', B.NO(), ['With everything on, six things stand along the bottom.', 'The plus is small. In a fight he can miss it.']),
        ('Everything on at once', A.row([fight], ['a fight by the fire: just hurt, half warm, low, waiting']), ['The stamina line cannot join this. It shows only on a climb, and then the gun is away.', 'His second gun is not shown.']),
        ('Does it reach into the play area? No', A.row([room(fight)], ['px from the aim point to the stack']), ['It stays in the lowest quarter of the screen.']),
        ('Rifle in hand, warm and unhurt', A.row([walk], ['the gun, the injectors and the item bar']), []),
        ('Rifle away', A.stack(A.row([away], ['climbing, hurt: the injector is grey, no hand is free']), A.row([calm], ['climbing, unhurt'])), []),
        ('True size: both corners, a fight', A.stack(top(fight, 0, 800, 1080, 280), top(fight, 840, 800, 1080, 280)), ['Top: left corner. Bottom: right corner.'])], [])


def files():
    d = os.path.join(N.ROOT, OUT)
    os.makedirs(d, exist_ok=True)

    def out(name, m):
        im = Image.new('RGBA', m.size, (255, 255, 255, 0))
        im.putalpha(m)
        im.save(f'{d}/{name}.png')
    for g in GUNS:
        out('gun_' + g, gunmask(g, 4))
    out('ammo_magazine', ammomask('mag', 4))
    out('ammo_round', ammomask('round', 4))
    out('glyph_heal', mask([R(35, 4, 65, 96), R(4, 35, 96, 65)], 96, 96, 100, 100))
    out('glyph_injector', shape('tube', 184, 256, 256, 4, 36))


if __name__ == '__main__':
    N.OUT = os.path.join(N.ROOT, OUT)
    files()
    for k in sys.argv[1] if len(sys.argv) > 1 else '12':
        dict(zip('12', (p1, p2)))[k]()
