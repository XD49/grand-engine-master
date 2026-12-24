"""UI-RADAR-4: every round radar from before the fan on one sheet, and pass 4, which goes on from the newest. Pictures only.
   python ui_radar_4.py [small]   -> reports/ui/ui-radar-4/
   Pass 4 = look1(bad=1) of ui_radar_1.py, larger. Places are (metres east, metres north), all mine.
   The small radar is parked by the director, 25 Dec. small draws it into _small_radar_parked/"""
import sys
import ui_radar_3 as R3
from ui_radar_3 import *
from ui_radar_3 import full, label, con
import ui_radar_1 as RD

OUT_ = out('ui-radar-4')
REP = N.ROOT + '/reports/ui/'
RB = 504                                                            # the big glass. 144 x 144 dots of 7 px; it was 150 x 150 of 5
SQ = 300                                                            # the small one: 48 x 48 dots of 6 px and its frame


def warm(ex, no, light, own):
    """how strongly each spot warms him, 0 to 1. His own fire is never smaller than own metres"""
    w = M4.WHO['day' if light == 'day' else 'dark']
    F = W3_.felt(np.clip(ex, -130, 130), np.clip(no, -130, 130), w['air'], w['wind'], W3_.CLOTH, w['fires'], w['lee'])
    k = np.where(F >= .75, np.clip(.45 + (F - .75) / 22, 0, 1), 0)
    h = np.hypot(ex - W3_.HOME[0], no - W3_.HOME[1])
    return np.maximum(k, np.where(h < own, .8, 0)), F


def amber(k):
    return M4.ramp(np.clip((k - .45) / .55, 0, 1), M4.HOTS) * (k > 0)[..., None]


def old(t, light, reach, dead, blue, held_, pack=None, start=300, heat=True, trail=False):
    """the nearly broken radar of round 1, drawn larger. Its lines, slips, dead side, dots and letters are kept"""
    R, D = RB, 7
    n, f = 2 * R, RB / 376
    c, m = R, R / reach
    st = reach // 4
    p = Pen(n, n)
    for a in range(0, 360, 5):
        b, q = np.radians(a), (14 if a % 30 == 0 else 7) * f
        p.line([(c + (R - 8) * np.sin(b), c - (R - 8) * np.cos(b)), (c + (R - 8 - q) * np.sin(b), c - (R - 8 - q) * np.cos(b))], DIM if a % 30 == 0 else FAINT, 1.4 * f)
    for a in range(0, 360, 30):
        b = np.radians(a)
        p.line([(c + st * m * np.sin(b), c - st * m * np.cos(b)), (c + 3.8 * st * m * np.sin(b), c - 3.8 * st * m * np.cos(b))], k_(FAINT, .75), f)
    for r in (1, 3, 5, 7):
        p.arc(c, c, r * st / 2 * m, 0, 360, k_(FAINT, .7), f)
    for r in (1, 2, 3):
        p.arc(c, c, r * st * m, 0, 360, DIM, 1.6 * f)
    s = rot(t, start)
    a = p.done()
    g = M.T.ground(n, n, m, M.AT[0], M.AT[1], 2.6)
    a += g[:n, :n, None] * np.array(DIM) * .62
    y, x = np.mgrid[0:n, 0:n] - c + .5
    past = (s - np.degrees(np.arctan2(x, -y))) % 360
    d = np.hypot(x, y)
    a = np.maximum(a, a * (1 + 1.1 * np.exp(-past / 45))[..., None])
    a += (np.exp(-past / 26) * .17 * (d < .975 * R))[..., None] * np.array(ICE)
    z = np.random.default_rng(int(t * 6) + 40)
    for _ in range(5 if dead else 3):
        j, g_ = int(z.integers(60, n - 90)), int(z.integers(8, 44))
        a[j:j + g_] = np.roll(a[j:j + g_], int(z.integers(-34, 35)), 1)
    q = np.asarray(Image.fromarray(np.clip(a * 1.5, 0, 255).astype('uint8')).resize((n // D, n // D), Image.BOX), float)
    yy, xx = np.mgrid[0:n // D, 0:n // D] - (n // D) / 2 + .5
    ex, no = xx * D / m, -yy * D / m
    dd = np.hypot(xx, yy) * D
    if heat:
        k, F = warm(ex, no, light, 2.6 * D / m)
        if blue:
            q = np.maximum(q, M4.heat(F, dd / m < min(80, reach)) * (F < .75)[..., None] * blue + q * .8)
        q = np.where((k > 0)[..., None], np.maximum(q * .5, amber(k) * .86), q)
        q = M4.rims(q, xx, yy, dd / D, R / D, .8)                     # warm things farther than it hears: only the side, as approved
    if trail:                                                       # every other dot from him to the fire that is his. An idea, not approved
        hx, hy = W3_.HOME[0] * m / D, -W3_.HOME[1] * m / D
        L_ = np.hypot(hx, hy)
        for e in np.arange(4, L_, 2):
            i, j = int(np.floor(hx / L_ * e + n // D / 2)), int(np.floor(hy / L_ * e + n // D / 2))
            if q[j, i, 0] < 150:                                    # it stops where the warm ground begins
                q[j, i] = np.array(ICE) * .62
    a = np.kron(q, np.ones((D, D, 1)))
    a *= (np.arange(n) % D > 0)[:, None, None] * (np.arange(n) % D > 0)[None, :, None]
    j = 268
    a[j:j + 21] = np.maximum(a[j:j + 21], np.kron(z.random((3, n // 7)) ** 3, np.ones((7, 7)))[:21, :n, None] * np.array(ICE) * .8)
    if dead:
        k = ND.gaussian_filter(np.random.default_rng(3).random((n, n)), 26 * f)
        k = (k - k.min()) / (k.max() - k.min())
        a *= (1 - .94 * np.clip(((-x * .7 + y * .55) / R + k * .8 - .85) * 9, 0, 1))[..., None]
    p = Pen(n, n)
    b = np.radians(s)
    p.line([(c + 40 * np.sin(b), c - 40 * np.cos(b)), (c + .975 * R * np.sin(b), c - .975 * R * np.cos(b))], ICE, 2.6)
    for r in (1, 2, 3):
        e = np.radians(128)
        p.text(c + r * st * m * np.sin(e), c - r * st * m * np.cos(e), f'{r * st} m' if r == 3 else str(r * st), ICE, 25, 'mm')
    cs = found(t, reach, pack, start)
    al, hue = np.zeros((n, n)), np.zeros((n, n, 3))
    for big in (False, True):
        v = [(q[1], q[2], q[3] * 90) for q in cs if (q[0] == 'big') == big]
        if v:
            a1, h1 = RD.blobs(p, c, m, v) if not big else fat(p, c, m, v)
            hue = np.where((a1 > al)[..., None], h1, hue)
            al = np.maximum(al, a1)
    hue = np.where(hue[..., 1:2] > 130, np.array((226, 84, 66.)), hue)      # just passed: brighter, but still red. White is only for the Watcher
    halo = ND.binary_dilation(al > .3, iterations=6)
    a = np.where(halo[..., None], a * .15, a) * (1 - al[..., None]) + hue * al[..., None]
    if cs:
        k, u, v, _ = min(cs, key=lambda q: np.hypot(q[1], q[2]))
        X_, Y_ = c + u * m, c - v * m
        o = 1 if u < 0 else -1
        w = 30 if k == 'big' else 24
        corners(p, X_, Y_, w, HOT, 2.2)
        p.line([(X_ + o * w, Y_ - 14), (X_ + o * (w + 20), Y_ - 32), (X_ + o * (w + 28), Y_ - 32)], HOT, 2)
        p.text(X_ + o * (w + 32), Y_ - 32, f'{np.hypot(u, v):.0f} m', HOT, 30, 'lm' if o > 0 else 'rm')
    if pack is None:
        X_, Y_ = c + SLEEPER[0] * m, c - SLEEPER[1] * m
        p.poly([(X_ + 17 * np.cos(b), Y_ + 17 * np.sin(b)) for b in np.arange(6) * np.pi / 3], SLEEP_C, False, 3)
        p.line([(X_ - 8, Y_), (X_ + 8, Y_)], SLEEP_C, 3.4)
        p.text(X_ - 26, Y_ - 22, f'{np.hypot(*SLEEPER):.0f} m', SLEEP_C, 26, 'rm')
    p.text(c, 44, 'N', ICE, 42, 'mm')
    if held_:
        held(p, c, c, t, s0=84, s1=32)
    mark(p, 'him', c, c, 18)
    q = p.done()
    a = np.where(((q.max(-1) > 24) | p.clear)[..., None], q, a)
    a[d > R - 2] = 0
    return a, d


def fat(p, c, m, v):
    """the big machine: a dot half as large again"""
    y, x = np.mgrid[0:p.h, 0:p.w].astype(float)
    al, col = np.zeros((p.h, p.w)), np.zeros((p.h, p.w, 3))
    for u, w, past in v:
        z = 18 if past < 60 else 15 if past < 170 else 13
        a = np.clip(z - np.hypot(x - c - u * m, y - c + w * m) + .5, 0, 1)
        col = np.where((a > al)[..., None], np.array((255, 158, 142) if past < 60 else HOT if past < 170 else k_(HOT, .86), float), col)
        al = np.maximum(al, a)
    return al, col


def face(light):
    """the inside of the device: dark, the metal hardly seen"""
    a = np.asarray(R3.plate('day'), float)
    return Image.fromarray((a * {'day': .17, 'night': .09}[light] + 4).clip(0, 255).astype('uint8'))


def big4(src, light, t=1.1, reach=80, dead=True, blue=0, held_=False, pack=None, start=300, heat=True, trail=False):
    im = face(light)
    a, d = old(t, light, reach, dead, blue, held_, pack, start, heat, trail)
    w = 2 * RB
    k = {'day': 1.0, 'night': .88}[light]
    lay_(im, glass(w, w, np.clip(RB - d, 0, 1), light, a * k, int(t * 100)), 960 - RB, 540 - RB)
    wear(im, 960 - RB, 540 - RB, w, w, light, True, d)
    ring(im, light)
    im.paste(src.crop(BARS), BARS[:2])
    return im


def small4(im, light, t=1.1, reach=60, held_=False, heat=True):
    """the round one of big dots, top right. Bright = a bigger dot, as in round 1"""
    n, px = 48, 6
    c = n / 2 - .5
    m = (n / 2 - .5) / reach
    y, x = np.mgrid[0:n, 0:n] - c
    u = np.hypot(x, y)
    r_ = np.random.default_rng(5)
    hum = np.clip(ND.gaussian_filter(r_.random((n, n)), 2.2) * 2.4 - 1.02, 0, 1)
    s = rot(t)
    past = (s - np.degrees(np.arctan2(x, -y))) % 360
    v = (.10 + .26 * hum + .42 * np.exp(-past / 30))[..., None] * np.array(DIM, float)
    for r in (reach / 3, reach * 2 / 3, reach):
        v = np.maximum(v, (np.abs(u - r * m + (.4 if r == reach else 0)) < .5)[..., None] * np.array(DIM) * .95)
    z = np.random.default_rng(int(t * 6) + 40)
    j = int(z.integers(30, 40))
    v[j:j + 2] = np.roll(v[j:j + 2], 3, 1)
    if heat:
        k, F = warm(x / m, -y / m, light, 1.6 / m)
        v = np.where((k > 0)[..., None], np.maximum(v * .4, amber(np.maximum(k, .6 * (k > 0)))), v)
    P = lambda a, b: (c + a * m, c - b * m)
    r4 = np.zeros((n, n, 3))
    cs = [q for q in found(t, reach) if np.hypot(q[1], q[2]) < reach * .93]
    if np.hypot(*SLEEPER) < reach:
        stamp(v, 'sleeper', *P(*SLEEPER), SLEEP_C)
    for k, a, b, e in cs:                                           # a machine is a small cloud of dots, as in round 1. Close ones run together
        X, Y = P(a, b)
        q = np.hypot(x + c - X, y + c - Y)
        g = 2.9 if k == 'big' else 1.9
        f = np.clip(1.5 - q / g, 0, 1)[..., None]
        v = np.where(f > .3, 0, v * (1 - .6 * (q < g * 2)[..., None]))
        r4 = np.maximum(r4, f * (np.array(HOT, float) * (1 - np.exp(-e / .9)) + np.array(RED0, float) * np.exp(-e / .9)))
    v = np.where(r4.max(-1, keepdims=True) > 30, r4, v)
    stamp(v, 'him', c, c, (226, 236, 244))
    v[u > n / 2] = 0
    lum = np.clip(v.max(-1) / 255, 0, 1)
    rad = np.kron(np.sqrt(lum) * px * .62, np.ones((px, px)))
    yy, xx = np.mgrid[0:px, 0:px] - (px - 1) / 2
    D = np.tile(np.hypot(xx, yy), (n, n))
    hue = np.kron(v / np.maximum(v.max(-1, keepdims=True), 1) * 255, np.ones((px, px, 1)))
    a = hue * np.clip(rad - D + .5, 0, 1)[..., None] * np.kron(.35 + .65 * lum, np.ones((px, px)))[..., None]
    w = n * px
    p = Pen(w, w)
    if cs:
        k, e, f, _ = min(cs, key=lambda q: np.hypot(q[1], q[2]))
        X, Y = P(e, f)[0] * px + 3, P(e, f)[1] * px + 3
        o = 1 if e < 0 else -1
        corners(p, X, Y, 17, HOT, 1.8)
        p.text(X + o * 22, Y, f'{np.hypot(e, f):.0f} m', HOT, 22, 'lm' if o > 0 else 'rm')
    p.text(w / 2, 14, 'N', ICE, 18, 'mm')
    if held_:
        held(p, w / 2, w / 2, t, s0=48, s1=25)
    b = p.done()
    a = np.where(((b.max(-1) > 24) | p.clear)[..., None], b, a)
    q = (SQ - w) // 2
    x0 = 1920 - SQ
    fr = nine(cut('tile_b', 0, 0, 69, 69), SQ, SQ, 10)
    lay(im, fr, x0, 0, 'day' if light == 'day' else 'dark')
    lay_(im, glass(w, w, np.full((w, w), .97), light, a * {'day': 1, 'night': .88}[light], int(t * 100)), x0 + q, q)
    wear(im, x0 + q, q, w, w, light, False)
    return im


MOCK4 = 'MOCK-UP, not the game. The radar, its marks and its numbers are drawn by me.'


def versions():
    """every round one from before the fan, oldest first, as it was sent"""
    o = lambda f: Image.open(REP + f).convert('RGB')
    sq = lambda im: im.resize((560, 560), LS)
    ring_ = (960 - 410, M.LOW - 410, 960 + 410, M.LOW + 410)
    day = RD.base('day')
    e = M4.W3
    v = [('A  UI-TUBE-1, 23 Dec: the first one', sq(o('ui-tube-1/2_the_map.png').crop((0, 1391, 534, 1925)))),
         ('B  UI-MAP-2, 23-24 Dec: worn, coarse dots', sq(M.full('day').crop((530, 150, 1390, 1010)))),
         ('C  UI-MAP-3, 24 Dec: B with warm spots, machines', sq(M.cut(e.shot('day', 2.9, e.DAYF, e.EIGHT, e.WDAY)[0]))),
         ('D  UI-MAP-3 v2, 25 Dec: B as a heat picture', sq(M.cut(M4.tube('day', 2.9, e.EIGHT, e.WDAY)[0]))),
         ('E  UI-MAP-3 v2, 25 Dec: heat, fine lines', sq(M.cut(M4.fine('day', 2.9, e.EIGHT)))),
         ('F  RADAR round 1: fine lines, good parts', sq(o('ui-radar-1/1_fine_lines_on_M_day_1080p.png').crop(ring_))),
         ('G  RADAR round 1: the same, nearly broken', sq(RD.look1(day.copy(), 'day', 1.1, 1).crop(ring_)))]
    r = [row([q for _, q in v[i:j]], [k for k, _ in v[i:j]], 560) for i, j in ((0, 4), (4, 7))]
    stack(r, head='MOCK-UPS, not the game. All my round full maps from before the fan, oldest first. Which one do you mean?').save(OUT_ + '/1_which_circle.png')


def everything():
    versions()
    a, b = R2.day(), R2.night()
    lab = lambda im, *l: label(im, 24, 24, l, 18)
    d1, k1 = big4(a, 'day'), big4(b, 'night')
    lab(d1.copy(), 'MOCK-UP, not the game.', 'Pass 4: radar G from round 1,', 'over the whole screen. By day.').save(OUT_ + '/2_full_map_day.png')
    lab(big4(b, 'night', held_=True), 'MOCK-UP, not the game.', 'Pass 4: at night, with wind.', 'White boxes: the Watcher holds him.', 'His fire is drawn larger than the', 'ground it warms: 5.8 m, really 2.7.').save(OUT_ + '/3_full_map_night.png')
    c = (456, 36, 1464, 1044)
    n1, n2 = big4(a, 'day', blue=.42), big4(b, 'night', blue=.42)
    stack([row([d1.crop(c), n1.crop(c)], ['1: only what warms him glows (my pick)', '2: the cold ground in blue too, as you approved in D'], 800), row([k1.crop(c), n2.crop(c)], ['at night, with wind', ''], 800)], head=MOCK4).save(OUT_ + '/4_how_much_heat.png')
    st = [d1, big4(a, 'day', reach=120, dead=False), big4(a, 'day', reach=160, dead=False)]
    stack([row([q.crop(c) for q in st], ['EARLY: 80 m, one dead side', 'MIDDLE: 120 m', 'LATE: 160 m'], 636)], head=MOCK4 + ' The dots stay the same size.').save(OUT_ + '/5_three_steps.png')
    m = RB / 80
    at = lambda x, y, s=26: (int(960 + x * m - s), int(540 - y * m - s), int(960 + x * m + s), int(540 - y * m + s))
    cs = found(1.1, 80)
    for n, im in (('day', d1), ('night', k1)):
        print(n, 'him', con(im, at(0, 0)), 'sleeper', con(im, at(*SLEEPER)), 'machines', [con(im, at(q[1], q[2])) for q in cs], 'home', con(im, at(*W3_.HOME, 40)))


def parked():
    a, b = R2.day(), R2.night()
    lab = lambda im, *l: label(im, 24, 24, l, 18)
    s1, s2 = small4(a.copy(), 'day'), small4(b.copy(), 'night')
    lab(s1.copy(), MOCK4, 'World: a real still, white day with fog. Its test words are painted out.', 'Small radar, top right.').save(OUT_ + '/_small_radar_parked/4_small_radar_day.png')
    lab(s2.copy(), MOCK4, 'World: a real still, dark night, the Watcher holds him.', 'Small radar, top right.').save(OUT_ + '/_small_radar_parked/5_small_radar_night.png')
    for n, src, im in (('day', a, s1), ('night', b, s2)):
        d = (np.asarray(src) != np.asarray(im)).any(-1)
        d[:SQ, 1920 - SQ:] = False
        print(n, 'pixels changed outside the small radar', int(d.sum()))


if __name__ == '__main__':
    if 'small' in sys.argv:
        parked()
    elif 'v' in sys.argv:
        versions()
    else:
        everything()
