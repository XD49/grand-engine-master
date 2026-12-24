"""UI-RADAR-3: the map as a device held to his face, over the whole screen, and the small radar top right. Pictures only.
   python ui_radar_3.py [try]   -> reports/ui/ui-radar-3/
   Only warmth and machines. The dots are 6 px on the big glass and 4 px on the small one, at every upgrade.
   Places are (metres east, metres north). All of them are mine."""
import sys
import ui_radar_2 as R2
from ui_radar_2 import *
from ui_radar_2 import full, label, con
import ui_map_4 as M4

OUT_ = out('ui-radar-3')
ST3 = OUT_ + '/_stills/'
SLEEPER = (-17, -9)
#        kind, east, north at 0 s, metres a second towards him
PACK = [('small', 17, 43, 2.2), ('small', 22, 47, 2.2), ('small', 28, 41, 2.2), ('small', 38, 36, 2.0), ('big', 33, 50, 1.5), ('small', 12, 54, 2.2), ('small', -34, -48, 1.2), ('small', -62, 12, .6),
        ('small', 88, 70, .8), ('small', 95, 62, .8), ('big', -70, 118, .4), ('small', -104, -30, .5)]
RED0 = (255, 150, 132)
CX_, CY_, RAD = 960, 540, 504
SM = 268                                                            # the small one: 65 x 65 dots of 4 px, and its frame


def rot(t, start=300):
    return (start + 90 * t) % 360                                   # 4 s a turn, as approved


def where(m, t):
    k, x, y, v = m
    d = np.hypot(x, y)
    n = v(t) if callable(v) else max(4, d - v * t)
    return x / d * n, y / d * n


def found(t, reach, pack=None, start=300):
    """where the arm last met each machine: (kind, east, north, seconds ago). It waits there until the arm comes round again"""
    o = []
    for m in pack or PACK:
        last = None
        for e in np.arange(0, 4.6, .01):
            x, y = where(m, t - e)
            f = (rot(t - e, start) - np.degrees(np.arctan2(x, y)) + 180) % 360 - 180
            if last is not None and last >= 0 > f and last < 90:
                if np.hypot(x, y) < reach * .97:
                    o.append((m[0], x, y, e))
                break
            last = f
    return o


def dots(v, D, floor=.45, fat=.60):
    h, w = v.shape[:2]
    lum = np.clip(v.max(-1) / 255, 0, 1)
    yy, xx = np.mgrid[0:D, 0:D] - (D - 1) / 2
    r = np.kron((.55 + .45 * np.sqrt(lum)) * D * fat, np.ones((D, D)))
    d = np.tile(np.hypot(xx, yy), (h, w))
    a = np.clip(r - d + .5, 0, 1) * np.kron(np.clip(lum * 6, 0, 1), np.ones((D, D)))
    return np.kron(v, np.ones((D, D, 1))), a


W3_ = M4.W3


def ground(ex, no, light, d, reach, gain=.80):
    """the approved thermal picture: blues compare, amber warms him"""
    w = M4.WHO['day' if light == 'day' else 'dark']
    F = W3_.felt(np.clip(ex, -130, 130), np.clip(no, -130, 130), w['air'], w['wind'], W3_.CLOTH, w['fires'], w['lee'])
    c = M4.heat(F, d < min(reach, 80))
    k = np.where(F >= .75, .92, gain)[..., None]
    return c * k, F


BITS = {'small': ('.##.', '####', '####', '.##.'), 'big': ('.####.', '######', '######', '######', '######', '.####.'),
        's4': ('.##.', '####', '####', '.##.'), 'b4': ('.###.', '#####', '#####', '#####', '.###.'), 'him4': ('...#...', '..###..', '..###..', '.#####.', '.##.##.', '##...##')}
R2.BIT.update(s3=('###', '###', '###'), s4=BITS['s4'], b4=BITS['b4'], hom=('...#..', '..##..', '.###..', '.####.', '######', '##..##', '.####.'))


def glasspic(t, light, reach, n, home, bad=0, pack=None, start=300, small_=False, square=False):
    """n x n dots. Gives the picture and where a metre lands on it"""
    c = n / 2 - .5
    R_ = n / 2 - (.5 if square else 0)
    y, x = np.mgrid[0:n, 0:n] - c
    m = R_ / reach                                                  # dots in a metre
    u = np.hypot(x, y)
    d = u / m
    v, F = ground(x / m, -y / m, light, d, reach)
    s = rot(t, start)
    past = (s - np.degrees(np.arctan2(x, -y))) % 360
    v = v * (.80 + .34 * np.exp(-past / 38))[..., None]
    step = reach // 4 if not small_ else reach // 2
    for r in range(step, reach, step):
        v = np.where((np.abs(u - r * m) < .5)[..., None], v * .45 + np.array(ICE) * (.42 if not small_ else .34), v)
    off = np.abs(((np.degrees(np.arctan2(x, -y)) - s + 180) % 360) - 180) * np.pi / 180 * u
    v = np.where(((off < .75) & (u > 4) & (np.abs(((np.degrees(np.arctan2(x, -y)) - s + 180) % 360) - 180) < 90))[..., None], np.array(ICE, float) * .95, v)
    z = np.random.default_rng(int(t * 6) + 40)                      # faults stay for ever. They are laid before the marks, so none moves a mark
    for _ in range(4 if bad else 1 if small_ else 2):
        j, q = int(z.integers(n // 8, n - n // 8)), int(z.integers(1, 4))
        v[j:j + q] = np.roll(v[j:j + q], int(z.integers(-5, 6)), 1)
    if bad:                                                         # a dead side, as on the first radar
        k = ND.gaussian_filter(np.random.default_rng(3).random((n, n)), n / 28)
        k = (k - k.min()) / (k.max() - k.min())
        v *= (1 - .93 * np.clip(((-x * .7 + y * .55) / R_ + k * .8 - .92) * 9, 0, 1))[..., None]
    P = lambda a, b: (c + a * m, c - b * m)
    hx, hy = W3_.HOME
    if home and np.hypot(hx, hy) < reach:
        if home == 'sign':
            stamp(v, 'hom', *P(hx, hy), AMBER)
        elif home == 'ring':
            q = np.hypot(x - hx * m, y + hy * m)
            r = max(5 if not small_ else 4, 2 * np.sqrt(12) * m * .9)
            v = np.where((np.abs(q - r) < .5)[..., None], np.array(AMBER, float) * 1.05, np.where((np.abs(q - r) < 1.5)[..., None], v * .35, v))
    cs = found(t, reach * (1 if not square else 1.2), pack, start)
    cs = [q for q in cs if max(abs(q[1]), abs(q[2])) < reach * .95] if square else cs
    if np.hypot(*SLEEPER) < reach and pack is None:
        stamp(v, 'sleeper', *P(*SLEEPER), SLEEP_C)
    for gap in (True, False):
        for k, a, b, e in cs:
            f = np.exp(-e / .9)
            col = np.array(HOT, float) * (1 - f) + np.array(RED0, float) * f
            stamp(v, {'small': 's4' if not small_ else 's3', 'big': 'big' if not small_ else 'b4'}[k], *P(a, b), col * (.86 + .14 * f), gap=gap)
    stamp(v, 'him', c, c, (226, 236, 244))
    if not square:
        v[u > R_ - .3] = 0
    return v, P, cs


TX = N.ROOT + '/ArtSource/Materials/MaterialMakerTrial/v2_frontier/512/IndustrialPlate_Frosted_'


def plate(light):
    """the device round the glass, very near his eyes: Art's frosted plate, lit from above, dark toward the glass"""
    tile = lambda k, z: np.tile(np.asarray(Image.open(TX + k + '.png').convert('RGB').resize((z, z), LS), float), (3, 4, 1))[80:1160, 60:1980]
    c, q = tile('colour', 640) / 255, tile('normal', 640) / 127.5 - 1
    n = (q * np.array([-.25, .72, .65])).sum(-1)
    yy, xx = np.mgrid[0:1080, 0:1920].astype(float)
    r = np.hypot(xx - CX_, yy - CY_)
    g = np.clip(.30 + 1.0 * n, .12, 1.5) * np.interp(r, [500, 600, 760, 1100], [.35, .62, 1, .60]) * (1.12 - .34 * yy / 1080)
    v = np.clip(c, 0, 1) ** .9 * 255 * g[..., None] * {'day': 1.0, 'night': .40}[light]
    return Image.fromarray(v.clip(0, 255).astype('uint8'))


BARS = (0, 1004, 296, 1080)


def ring(im, light):
    """Art's ring of the approved map, drawn larger"""
    s = Image.new('RGB', (900, 900), (0, 0, 0))
    q = Image.new('RGB', (900, 900), (255, 255, 255))
    for z in (s, q):
        M.C.W8[0] = ''
        M.C.whole(z, 'map_ring', 450 - M.T.RR, 450 - M.T.RR, 'day' if light == 'day' else 'dark')
    a, b = np.asarray(s, float), np.asarray(q, float)
    al = 1 - np.clip((b - a).mean(-1, keepdims=True) / 255, 0, 1)
    c = np.where(al > .02, a / np.maximum(al, .02), 0)
    n = round(900 * RAD / 372)
    f = Image.fromarray(np.dstack([c, al * 255]).clip(0, 255).astype('uint8'), 'RGBA').resize((n, n), LS)
    im.paste(f, (CX_ - n // 2, CY_ - n // 2), f)


def bigmap(im, light, t=1.1, reach=80, home=None, bad=0, held_=False, pack=None, start=300, bars=True, near_=True):
    src = im.copy()
    im = plate(light)
    n = 2 * RAD // 6
    v, P, cs = glasspic(t, light, reach, n, home, bad, pack, start)
    hue, a = dots(v, 6)
    w = 2 * RAD
    ink = Ink(w, w)
    Q = lambda x, y: (P(x, y)[0] * 6 + 3, P(x, y)[1] * 6 + 3)
    m = RAD / reach
    ink.text(RAD, 22, 'N', ICE, 4, 'm')
    for r in range(reach // 4, reach, reach // 4):
        q = np.radians(128)
        ink.text(RAD + r * m * np.sin(q), RAD - r * m * np.cos(q) - 16, f'{r} M' if r == reach * 3 // 4 else str(r), ICE, 3, 'm')
    if cs and near_:                                                # only the nearest: a box and its metres, both from the last pass
        k, x, y, e = min(cs, key=lambda q: np.hypot(q[1], q[2]))
        X, Y = Q(x, y)
        s = 30 if k == 'big' else 24
        ink.box(X - s, Y - s, X + s, Y + s, HOT, 3, 14)
        o = -1 if x > 0 else 1
        ink.text(X + o * (s + 12), Y - 24, f'{np.hypot(x, y):.0f} M', HOT, 4, 'l' if o > 0 else 'r')
    if np.hypot(*SLEEPER) < reach and pack is None:
        X, Y = Q(*SLEEPER)
        ink.text(X - 30, Y - 14, f'{np.hypot(*SLEEPER):.0f} M', SLEEP_C, 3, 'r')
    if held_:
        for s in (40, 64):
            ink.box(RAD - s, RAD - s, RAD + s, RAD + s, PURE if s == 40 else k_(PURE, .75), 4, int(s * .5))
    yy, xx = np.mgrid[0:w, 0:w] - RAD + .5
    d = np.hypot(xx, yy)
    g = Image.new('RGB', (w, w), (9, 14, 18))
    compose(g, 0, 0, w, w, hue, a, ink, 0, light, np.ones((w, w)), int(t * 100))
    q = np.asarray(g, float) * np.interp(d, [RAD - 60, RAD], [1, .55])[..., None] * {'day': 1.0, 'night': .86}[light]
    M.put(im, CX_ - RAD, CY_ - RAD, q, np.clip(RAD - d, 0, 1))
    wear(im, CX_ - RAD, CY_ - RAD, w, w, light, True, d)
    ring(im, light)
    if bars:
        im.paste(src.crop(BARS), BARS[:2])
    return im


def small(im, light, t=1.1, reach=60, home=None, held_=False, px=4, x0=None, pack=None, start=300, bad=0):
    """flush in the corner, top right"""
    b = 6 if x0 is None else 0
    x0, y0 = 1920 - SM, 0
    n = (SM - 8) // px
    v, P, cs = glasspic(t, light, reach, n, home, bad, pack, start, small_=True, square=True)
    hue, a = dots(v, px)
    ink = Ink(SM, SM)
    pad = (SM - n * px) // 2
    Q = lambda x, y: (pad + P(x, y)[0] * px + px / 2, pad + P(x, y)[1] * px + px / 2)
    ink.text(SM / 2, 10, 'N', ICE, 2, 'm')
    if cs:
        k, x, y, e = min(cs, key=lambda q: np.hypot(q[1], q[2]))
        X, Y = Q(x, y)
        s = 13
        ink.box(X - s, Y - s, X + s, Y + s, HOT, 2, 9)
        o = -1 if x > 0 else 1
        ink.text(X + o * (s + 7), Y - 11, f'{np.hypot(x, y):.0f} M', HOT, 2, 'l' if o > 0 else 'r')
    if held_:
        for s in (20, 40):
            ink.box(SM / 2 - s, SM / 2 - s, SM / 2 + s, SM / 2 + s, PURE, 2, int(s * .5))
    g = Image.new('RGB', (SM, SM), (9, 14, 18))
    compose(g, 0, 0, SM, SM, hue, a, ink, pad, light, np.ones((SM, SM)), int(t * 100))
    q = np.asarray(g, float) * {'day': .96, 'night': .80}[light]
    im.paste(Image.fromarray(q.clip(0, 255).astype('uint8')), (x0, y0))
    fr = nine(cut('tile_b', 0, 0, 69, 69), SM, SM, 10)
    yy, xx = np.mgrid[0:SM, 0:SM]
    fr[..., 3] = fr[..., 3] * (np.minimum(np.minimum(xx, SM - 1 - xx), np.minimum(yy, SM - 1 - yy)) < 8)
    lay(im, fr, x0, y0, 'day' if light == 'day' else 'dark')
    wear(im, x0 + 7, y0 + 7, SM - 14, SM - 14, light, False, k=.4)
    return im


NOTE_ = 'MOCK-UP, not the game. The map, its marks and its numbers are drawn by me.'
OPT = [(None, 'A: no sign, as you asked'), ('ring', 'B: a thin ring round his own fire'), ('sign', 'C: the fire sign, as before')]


def charger(t):
    """metres from him: it walks at 2.2 m/s, stops at 20 m and winds up for 2.4 s, then runs at 12 m/s. The game's own numbers"""
    a, b = 6 / 2.2, 6 / 2.2 + 2.4
    return 26 - 2.2 * t if t < a else 20 if t < b else max(.8, 20 - 12 * (t - b))


ONE = [('big', 1.6, 26, charger)]
AT_ = [(.35, 'walk', 'he opens the map'), (3.5, 'windup', 'it stops and winds up, with a rising whine'), (5.95, 'charge', 'it runs at 12 m/s'), (6.75, 'hit', 'it hits him')]


def everything():
    a, b = R2.day(), R2.night()
    D_ = {h: bigmap(a.copy(), 'day', home=h) for h, _ in OPT}
    K_ = {h: bigmap(b.copy(), 'night', home=h) for h, _ in OPT}
    held_ = bigmap(b.copy(), 'night', held_=True)
    lab = lambda im, *l: label(im, 24, 24, l, 18)
    lab(D_[None], 'MOCK-UP, not the game.', 'He holds the map to his face.', 'He cannot walk. The game runs on.', 'By day.').save(OUT_ + '/1_full_map_day.png')
    lab(held_, 'MOCK-UP, not the game.', 'At night, with wind.', 'The white boxes: the Watcher', 'holds him. Never from where.').save(OUT_ + '/2_full_map_night.png')
    sd = {h: small(a.copy(), 'day', home=h) for h, _ in OPT}
    sk = {h: small(b.copy(), 'night', home=h) for h, _ in OPT}
    lab(sd[None], NOTE_, 'World: a real still, white day with fog. Its test words are painted out.', 'Small map, top right.').save(OUT_ + '/3_small_map_day.png')
    lab(sk[None], NOTE_, 'World: a real still, dark night, the Watcher holds him.', 'Small map, top right.').save(OUT_ + '/4_small_map_night.png')
    z = (1920 - SM, 0, 1920, SM)
    big = lambda im: im.crop(z).resize((636, 636), Image.NEAREST)
    old = R2.small(a.copy(), 'day', 'right', 1.6, 3).crop((1338, 861, 1557, 1080)).resize((520, 520), Image.NEAREST)
    new = sd[None].crop(z).resize((636, 636), Image.NEAREST)
    q = Image.new('RGB', (636, 636), (20, 22, 25))
    q.paste(old, (58, 58))
    old2 = sk[None].crop(z).resize((636, 636), Image.NEAREST)
    stack([row([q, new, old2], ['round 2: 34 x 34 dots of 6 px', 'now: 65 x 65 dots of 4 px', 'now, at night'], 636)], head='MOCK-UP, not the game. Both sizes are drawn in true proportion to each other.').save(OUT_ + '/5_small_map_before_and_now.png')
    c = (456, 36, 1464, 1044)
    w_ = [k for _, k in OPT]
    stack([row([D_[h].crop(c) for h, _ in OPT], w_, 636), row([K_[h].crop(c) for h, _ in OPT], ['at night, with wind', '', ''], 636), row([big(sd[h]) for h, _ in OPT], ['the small map, by day', '', ''], 636)], head=NOTE_).save(OUT_ + '/6_with_and_without_the_fire_sign.png')
    st = [bigmap(a.copy(), 'day', reach=r, bad=r == 80) for r in (80, 120, 160)]
    stack([row([q.crop(c) for q in st], ['EARLY: 80 m, one dead side', 'MIDDLE: 120 m', 'LATE: 160 m'], 636)], head=NOTE_ + ' The dots stay the same size.').save(OUT_ + '/7_three_steps.png')
    # what the map hides
    top, bot = [], []
    for t, n, w in AT_:
        m = bigmap(a.copy(), 'day', t, pack=ONE, start=346)
        top.append(m)
        bot.append(Image.open(ST3 + n + '.jpg').resize((1920, 1080), LS))
        print(t, 'true', round(charger(t), 1), 'map says', [round(float(np.hypot(q[1], q[2])), 1) for q in found(t, 80, ONE, 346)])
    r1 = row(top, [f'{t:.1f} s: {w}' for t, n, w in AT_], 636)
    r2 = row(bot, [f'the truth: {max(0, charger(t)):.0f} m away' if t < 6.5 else 'the truth: it is on him' for t, n, w in AT_], 636)
    low = []
    for f, w in ((0, '4.0 s: he hears the whine and presses M'), (.12, '4.1 s'), (.25, '4.25 s: the map is down'), (None, 'left: 2.5 s to jump aside or shoot the open vent')):
        g = Image.open(ST3 + 'windup.jpg').resize((1920, 1080), LS)
        if f is not None and f < .25:
            m = bigmap(a.copy(), 'day', 4.0 + f, pack=ONE, start=346, bars=False)
            y = int(1080 * (f / .25) ** 1.4)
            g.paste(m.crop((0, 0, 1920, 1080 - y)), (0, y))
        if f is None:
            g = g.crop((700, 220, 1340, 580)).resize((1920, 1080), LS)
        low.append(g)
    r3 = row(low, [w for f, w in ((0, '4.0 s: he hears the whine and presses M'), (0, '4.1 s: he lowers it'), (0, '4.25 s: it is down'), (0, 'enlarged: the vent is open, 2.5 s left'))], 636)
    stack([r1, r2, r3], head='MOCK-UP, not the game. Top: all he sees. Middle: the same moment without the map. Bottom: he hears it and lowers the map. World: Blender, Art\'s charger. No screen marks are drawn there.').save(OUT_ + '/8_what_the_map_hides.png')
    # checks
    m = RAD / 80
    at = lambda x, y, s=22: (int(CX_ + x * m - s), int(CY_ - y * m - s), int(CX_ + x * m + s), int(CY_ - y * m + s))
    cs = found(1.1, 80)
    for n, im in (('day', D_[None]), ('night', K_[None])):
        print(n, 'him', con(im, at(0, 0)), 'sleeper', con(im, at(*SLEEPER)), 'weakest machine', min(con(im, at(q[1], q[2])) for q in cs), 'number', con(im, (926, 258, 1026, 296)))
    for n, im in (('small day', sd[None]), ('small night', sk[None])):
        P = glasspic(1.1, 'day', 60, 65, None, small_=True, square=True)
        g = [P[1](q[1], q[2]) for q in P[2]]
        lu = L.lum(np.asarray(im, float))
        o = []
        for x, y in g:                                              # they stand close, so: the mark's own dots against the darkest tenth round it
            X, Y = int(1920 - SM + 6 + x * 4), int(6 + y * 4)
            o.append(round(float((np.median(lu[Y - 4:Y + 4, X - 4:X + 4]) + .05) / (np.percentile(lu[max(0, Y - 13):Y + 13, X - 13:X + 13], 10) + .05)), 1))
        print(n, 'machines', o)
    for n, src, im in (('day', a, sd[None]), ('night', b, sk[None])):
        d = (np.asarray(src) != np.asarray(im)).any(-1)
        d[:SM, 1920 - SM:] = False
        print(n, 'pixels changed outside the small map', int(d.sum()))


if __name__ == '__main__':
    S = 'C:/Users/User/AppData/Local/Temp/claude/8e4063593a6fe97b/7f8600bd-7ed3-4c8a-9229-9e61b2b6fea9/scratchpad/'
    if 'try' in sys.argv:
        a = R2.day()
        b = R2.night()
        bigmap(a.copy(), 'day').save(S + 'q0.png')
        bigmap(b.copy(), 'night', home='ring', held_=True).save(S + 'q1.png')
        small(a.copy(), 'day').save(S + 'q2.png')
        small(b.copy(), 'night', home='ring').save(S + 'q3.png')
    else:
        everything()
