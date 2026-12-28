"""UI-RADAR-2: a small dot radar beside the item bar, and look 2's layout over the whole screen. Pictures only.
   python ui_radar_2.py [try]   -> reports/ui/ui-radar-2/
   One dot is 6 px at every upgrade. An upgrade gives reach and data, never finer dots.
   Places are (metres to his right, metres ahead). All of them, and every number, are mine."""
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
from ui_radar_1 import *
from ui_radar_1 import full, label, con
import ui_radar_1 as R1

OUT_ = out('ui-radar-2')
ST2 = OUT_ + '/_stills/'
D = 6                                                               # one dot, px
SLEEP_C = (200, 148, 136)                                           # the sleeper's new colour: machine red gone to ash. Hollow shape
PATH = (120, 150, 160)
STEP = {1: dict(name='early', reach=80, small=40), 2: dict(name='middle', reach=120, small=60), 3: dict(name='late', reach=160, small=80)}
FNT = ImageFont.load_default_imagefont()
HOME, WRECK, SLEEPER = (-56, 40), (58, 84), (-18, 31)
ROAD = [(-72, 50), (-56, 40), (-36, 28), (-16, 15), (0, 0), (10, -20), (6, -44)]
ROAD2 = [(0, 0), (14, 24), (22, 52), (44, 74), (58, 84), (66, 112), (40, 140)]
#        kind, right, ahead at 0 s, metres a second towards him
PACK = [('small', 17, 43, 2.2), ('small', 21, 47, 2.2), ('small', 27, 41, 2.2), ('small', 38, 36, 2.0), ('big', 33, 50, 1.5), ('small', 15, 52, 2.2),
        ('small', -9, -31, 1.2), ('small', -70, 92, .6), ('small', -76, 97, .6), ('small', -64, 99, .6), ('big', 18, 138, .4), ('small', 96, 88, .5)]          # nothing stands still: what makes no sound is not on the map
TURN = 4.0                                                          # the ring of light runs out once in 4 s, as the arm did


POW = .62                                                           # near metres are drawn wider than far ones


def far(d, reach):
    return (np.maximum(d, 1e-6) / reach) ** POW


def ringat(t, reach):
    return (t % TURN) / TURN * reach


def where(m, t):
    k, x, y, v = m
    d = np.hypot(x, y)
    n = max(4, d - v * t)
    return x / d * n, y / d * n


def found(t, reach):
    """where the ring last met each machine: (kind, right, ahead, speed, seconds ago). Nothing farther than the reach is known"""
    o = []
    for m in PACK:
        for e in np.arange(0, 2 * TURN, .02):
            x, y = where(m, t - e)
            d = np.hypot(x, y)
            if d < reach and 0 <= ringat(t - e, reach) - d < reach * .02 / TURN * 1.6 + .05 * m[3]:
                o.append((m[0], x, y, m[3], e))
                break
    return o


def lumps(cs, join, at=lambda c: (c[1], c[2])):
    """machines that stand close become one lump. A box goes round a lump, so it never says how many"""
    g = [[c] for c in cs]
    more = True
    while more:
        more = False
        for i in range(len(g)):
            for j in range(i + 1, len(g)):
                if min(np.hypot(at(a)[0] - at(b)[0], at(a)[1] - at(b)[1]) for a in g[i] for b in g[j]) < join:
                    g[i] += g.pop(j)
                    more = True
                    break
            if more:
                break
    return sorted(g, key=lambda q: min(np.hypot(a[1], a[2]) for a in q))


class Ink:
    """hard letters, boxes and lines on the whole screen. Letters are whole pixels, blown up 2 or 3 times"""

    def __init__(s, w=1920, h=1080):
        s.im, s.back = Image.new('RGB', (w, h)), Image.new('L', (w, h))
        s.d, s.b = ImageDraw.Draw(s.im), ImageDraw.Draw(s.back)

    def text(s, x, y, t, c=ICE, k=2, an='l', dark=205):
        t = t.upper()
        w, h = 6 * len(t), 11
        m = Image.new('L', (w + 2, h))
        ImageDraw.Draw(m).text((0, 0), t, font=FNT, fill=255)
        m = m.point(lambda v: 255 if v > 90 else 0).resize(((w + 2) * k, h * k), Image.NEAREST)
        x = int(x - (w * k if an == 'r' else w * k / 2 if an == 'm' else 0))
        y = int(y)
        if dark:
            s.b.rectangle([x - 2 * k, y, x + w * k + k, y + h * k - k], fill=dark)
        s.im.paste(c, (x, y), m)
        return x, x + w * k

    def line(s, p, c, w=3):
        s.d.line([(int(a), int(b)) for a, b in p], fill=c, width=w)

    def box(s, x0, y0, x1, y1, c, w=3, leg=None):
        """corners only when leg is given"""
        x0, y0, x1, y1 = [int(v) for v in (x0, y0, x1, y1)]
        if leg is None:
            s.d.rectangle([x0, y0, x1, y1], outline=c, width=w)
            return
        for x, a in ((x0, 1), (x1, -1)):
            for y, b in ((y0, 1), (y1, -1)):
                s.d.line([(x, y), (x + a * leg, y)], fill=c, width=w)
                s.d.line([(x, y), (x, y + b * leg)], fill=c, width=w)


def dots(v, seed=0, floor=.35):
    """a small picture becomes round dots on dark glass. A brighter dot is a bigger dot"""
    h, w = v.shape[:2]
    lum = np.clip(v.max(-1) / 255, 0, 1)
    yy, xx = np.mgrid[0:D, 0:D] - (D - 1) / 2
    r = np.kron(np.sqrt(lum) * D * .60, np.ones((D, D)))
    d = np.tile(np.hypot(xx, yy), (h, w))
    hue = v / np.maximum(v.max(-1, keepdims=True), 1) * 255
    hue = np.where((v[..., 0] > v[..., 2] * 1.2)[..., None], v, hue)   # warm marks keep their own colour
    a = np.clip(r - d + .5, 0, 1) * np.kron(floor + (1 - floor) * lum, np.ones((D, D)))
    return np.kron(hue, np.ones((D, D, 1))), a


BIT = {'him': ('...#...', '..###..', '..###..', '.#####.', '.##.##.', '##...##'),
       'home': ('...#..', '..##..', '.###..', '.####.', '######', '##..##', '.####.'),
       'small': ('.##.', '####', '####', '.##.'),
       'big': ('..##..', '.####.', '######', '######', '.####.', '..##..'),
       'sleeper': ('.####.', '#....#', '#.##.#', '#....#', '.####.'),
       'wreck': ('#....#', '.#..#.', '..##..', '.#..#.', '#....#')}


def stamp(v, kind, x, y, c, k=1.0, gap=True):
    b = np.array([[q == '#' for q in r] for r in BIT[kind]])
    h, w = b.shape
    x0, y0 = int(round(x - w / 2)), int(round(y - h / 2))
    H, W = v.shape[:2]
    for j in range(-1, h + 1):
        for i in range(-1, w + 1):
            X, Y = x0 + i, y0 + j
            if 0 <= X < W and 0 <= Y < H:
                on = 0 <= j < h and 0 <= i < w and b[j, i]
                if on:
                    v[Y, X] = np.array(c, float) * k
                elif gap:
                    v[Y, X] *= .12


def walked(ex, no):
    """1 where he has been, 0 where he has not: the ground is drawn only there"""
    q = np.full(ex.shape, 1e9)
    for r in (ROAD, ROAD2):
        for (a, b), (c, d) in zip(r, r[1:]):
            u = np.clip(((ex - a) * (c - a) + (no - b) * (d - b)) / ((c - a) ** 2 + (d - b) ** 2), 0, 1)
            q = np.minimum(q, np.hypot(ex - a - u * (c - a), no - b - u * (d - b)))
    return np.clip((30 - q) / 6, 0, 1), np.clip(1.4 - q, 0, 1)


def warmth(c, e):
    return np.array(c, float) * (.74 + .26 * np.exp(-e / .8)) + np.array([255, 235, 225]) * .20 * np.exp(-e / .35)


# ---------------------------------------------------------------- the small one: three places of the grid, square, on the bottom edge
SM = 219


def small(im, light, side='right', t=1.6, g=3, x=None, calm=False):
    x0 = x if x is not None else {'right': 1338, 'left': 582 - SM}[side]
    y0, n = 1080 - SM, 34
    m0 = (SM - n * D) // 2
    reach = STEP[g]['small']
    c, R_ = n / 2 - .5, n / 2 - 1.2
    y, xg = np.mgrid[0:n, 0:n] - c
    u = np.hypot(xg, y)
    d = reach * (u / R_) ** (1 / POW)
    ex, no = xg * d / np.maximum(u, .1), -y * d / np.maximum(u, .1)
    v = np.zeros((n, n, 3))
    r_ = np.random.default_rng(5)
    hum = np.clip(ND.gaussian_filter(r_.random((n, n)), 1.6) * 2.6 - 1.05, 0, 1)
    f = ringat(t, STEP[g]['reach'])
    v += (.10 + .20 * hum + .42 * np.exp(-np.abs(u - R_ * far(f, reach)) / .7) + .10 * np.exp(-np.clip(f - d, 0, 99) / 14) * (f > d))[..., None] * np.array(DIM)
    for r in (reach / 2, reach):
        v = np.maximum(v, (np.abs(u - R_ * far(r, reach)) < .5)[..., None] * np.array(DIM) * .8)
    gone, road = walked(ex, no)
    v = np.maximum(v, (road > .1)[..., None] * np.array(PATH) * .5)
    v[d > reach * 1.05] = 0
    if g == 1:                                                      # faults: many at first, a few for ever
        v[-9:, :9] *= .15
        v[12:14] = np.roll(v[12:14], 2, 1)
    v[22 if g < 3 else 27] = np.roll(v[22 if g < 3 else 27], 1, 0)

    def C(a, b):
        h = max(1e-6, np.hypot(a, b))
        k = R_ * far(h, reach) / h
        return c + a * k, c - b * k
    q = [z for z in found(t, STEP[g]['reach']) if np.hypot(z[1], z[2]) < reach * .90]

    def rim(a, b, lim=.93):
        k = min(1, reach * lim / max(1e-6, np.hypot(a, b)))
        return C(a * k, b * k)
    stamp(v, 'home', *rim(*HOME), AMBER, .95)
    if np.hypot(*SLEEPER) < reach:
        stamp(v, 'sleeper', *C(*SLEEPER), SLEEP_C)
    for k, a, b, s, e in q:
        X, Y = C(a, b)
        stamp(v, 'small', X, Y, warmth(HOT, e))
    for k, a, b, s, e in q:                                         # again, so no mark cuts another
        stamp(v, 'small', *C(a, b), warmth(HOT, e), gap=False)
    stamp(v, 'him', c, c, (226, 236, 244))
    hue, a = dots(v)
    ink = Ink(SM, SM)
    P_ = lambda X, Y: (m0 + X * D + D / 2, m0 + Y * D + D / 2)
    nx, ny = P_(*C(-.208 * reach * .92, .978 * reach * .92))      # he faces 12 degrees, so north is a little to his left
    ink.text(nx, ny - 11, 'N', ICE, 2, 'm')
    gs = lumps(q, 46, lambda z: P_(*C(z[1], z[2])))
    for i, b in enumerate(gs if g == 3 else gs[:1]):
        pts = [P_(*C(z[1], z[2])) for z in b]
        x_0, x_1 = min(p[0] for p in pts) - 15, max(p[0] for p in pts) + 15
        y_0, y_1 = min(p[1] for p in pts) - 15, max(p[1] for p in pts) + 15
        ink.box(x_0, y_0, x_1, y_1, HOT if i == 0 else k_(HOT, .7), 2, 9)
        near_ = min(np.hypot(z[1], z[2]) for z in b)
        if i == 0:
            low = y_1 + 24 < SM - 10
            ink.text(np.clip((x_0 + x_1) / 2, 42, SM - 42), y_1 + 2 if low else y_0 - 24, f'{near_:.0f} M', HOT, 2, 'm')
    if g >= 2:
        ink.text(9, SM - 27, f'{reach:.0f} M', DIM, 2)
    compose(im, x0, y0, SM, SM, hue, a, ink, m0, light, tint=np.full((SM, SM), .93), seed=int(t * 100))
    fr = nine(cut('tile_b', 0, 0, 69, 69), SM, SM, 10)
    yy, xx = np.mgrid[0:SM, 0:SM]
    edge = np.minimum(np.minimum(xx, SM - 1 - xx), np.minimum(yy, SM - 1 - yy))
    fr[..., 3] = fr[..., 3] * (edge < 8)
    lay(im, fr, x0, y0, 'day' if light == 'day' else 'dark')
    wear(im, x0 + 7, y0 + 7, SM - 14, SM - 14, light, False, k=.4)
    return im


def compose(im, x0, y0, w, h, hue, a, ink, pad, light, tint, seed=0):
    """dark glass, then dots, then letters"""
    H, A = np.zeros((h, w, 3)), np.zeros((h, w))
    hh, ww = min(h - pad, a.shape[0]), min(w - pad, a.shape[1])
    H[pad:pad + hh, pad:pad + ww], A[pad:pad + hh, pad:pad + ww] = hue[:hh, :ww], a[:hh, :ww]
    I = np.asarray(ink.im, float)
    on = I.max(-1) > 8
    bk = np.asarray(ink.back, float) / 255
    b = np.asarray(im.crop((x0, y0, x0 + w, y0 + h)).convert('RGB'), float)
    base = np.array([9, 14, 18.])
    tn = np.maximum(tint, bk)[..., None]
    o = b * (1 - tn) + base * tn
    A = A * (1 - bk)
    A = A[..., None]
    o = o * (1 - A) + H * A
    o = np.where(on[..., None], I, o)
    glow = np.stack([ND.gaussian_filter((H * A)[..., i] + I[..., i] * .5, 5) for i in range(3)], -1)
    o = o + glow * .22
    im.paste(Image.fromarray(o.clip(0, 255).astype('uint8')), (x0, y0))


# ---------------------------------------------------------------- the whole-screen one: look 2's fan, from his own feet
AX, AY, RAD, FAN = 800, 984, 770, 60                                # his feet, the reach in px, half the fan in degrees
COL = 1476                                                          # where the read-outs start


LOW = {1: 0, 2: 440, 3: 905}                                        # where the column ends
TOP = {'day': 640, 'night': 520}                                    # above this there is no body to keep clear


COVER = {}


def bigmap(im, light, t=1.6, g=3, op=1.0, keep=True, ringheld=False, stam=True):
    """op = how far it is open, 0 to 1. The picture comes from his feet outward, the letters last"""
    src = im.copy()
    reach = STEP[g]['reach']
    W, H = 320, 180
    y, x = np.mgrid[0:H, 0:W].astype(float)
    px, py = x * D + 3 - AX, AY - y * D - 3
    u, an = np.hypot(px, py), np.degrees(np.arctan2(px, py))
    d = reach * (u / RAD) ** (1 / POW)
    ex, no = px * d / np.maximum(u, 1), py * d / np.maximum(u, 1)
    R_ = lambda q: RAD * far(q, reach)
    fan_ = (np.abs(an) <= FAN) & (d <= reach) & (no > 0)
    v = np.zeros((H, W, 3))
    r_ = np.random.default_rng(3)
    hum = np.clip(ND.gaussian_filter(r_.random((H, W)), 2.2) * 2.6 - 1.05, 0, 1)
    f = ringat(t, reach)
    v += (.045 + .12 * hum + .34 * np.exp(-np.abs(u - R_(f)) / 10) + .12 * np.exp(-np.clip(R_(f) - u, 0, 999) / 110) * (f > d))[..., None] * np.array(DIM)
    for r in range(20, reach + 1, 20):
        v = np.maximum(v, (np.abs(u - R_(r)) < 3.2)[..., None] * np.array(DIM) * (.80 if r % 40 == 0 else .42))
    for a in range(-60, 61, 15):
        off = np.abs(np.radians(an - a)) * u
        v = np.maximum(v, ((off < 3.2) & (u > 150) & ((x + y) % 3 < 1.5))[..., None] * np.array(DIM) * .42)
    gone, road = walked(ex, no)
    z = M.T.ground(720, 720, 2.0, 40, 60, 2.6)
    z = ND.map_coordinates(z, [360 - no * 2, 360 + ex * 2], order=1, mode='constant')
    v = np.maximum(v, (z * gone * 1.3)[..., None] * np.array(DIM) * (.55 if g < 3 else .72))
    v = np.maximum(v, ((road > .25) & ((x + y).astype(int) % 2 == 0))[..., None] * np.array(PATH) * .9)
    # faults stay for ever, only fewer. They are laid before the marks, so none can move a mark
    z = np.random.default_rng(int(t * 6) + 40)
    for _ in range({1: 6, 2: 3, 3: 2}[g]):
        j, q = int(z.integers(30, 150)), int(z.integers(2, 6))
        v[j:j + q] = np.roll(v[j:j + q], int(z.integers(-7, 8)), 1)
    if g == 1:
        v[(an < -38) & (d > reach * .72)] *= .12                    # a dead corner
    v[~fan_] = 0

    def S_(a, b):
        h = max(1e-6, np.hypot(a, b))
        k = RAD * far(h, reach) / h
        return AX + a * k, AY - b * k
    P_ = lambda a, b: (S_(a, b)[0] / D - .5, S_(a, b)[1] / D - .5)
    inside = lambda a, b: b > 0 and np.hypot(a, b) < reach * .97 and abs(np.degrees(np.arctan2(a, b))) < FAN - 1
    cs = [q for q in found(t, reach)]
    front, rear = [q for q in cs if inside(q[1], q[2])], [q for q in cs if not inside(q[1], q[2])]
    if g == 3:                                                      # where each was before: a tail of dots
        for k, a, b, s, e in front:
            u = np.hypot(a, b)
            for i in range(1, 6):
                X, Y = P_(a * (1 + i * 2.6 * s / 2.2 / u), b * (1 + i * 2.6 * s / 2.2 / u))
                if 0 <= int(Y) < H and 0 <= int(X) < W and s:
                    v[int(round(Y)), int(round(X))] = np.array(HOT) * (.8 - i * .12)
    if inside(*WRECK):
        stamp(v, 'wreck', *P_(*WRECK), ICE, .9)
    if inside(*HOME):
        stamp(v, 'home', *P_(*HOME), AMBER)
    stamp(v, 'sleeper', *P_(*SLEEPER), SLEEP_C)
    for k, a, b, s, e in front:
        stamp(v, k, *P_(a, b), warmth(HOT, e))
    for k, a, b, s, e in front:
        stamp(v, k, *P_(a, b), warmth(HOT, e), gap=False)
    hue, A = dots(v, floor=.45)

    ink, taken = Ink(), [(1034, 676, 1060, 840)] if light == 'day' else []
    pct = lambda a, b: f'{int(round(np.degrees(np.arctan2(a, b)))) % 360:03d}'
    dist = lambda a, b: np.hypot(a, b)
    for r in range(40, reach + 1, 40):                              # metres on the fan's left edge
        q = np.radians(-FAN)
        X, Y = AX + R_(r) * np.sin(q), AY - R_(r) * np.cos(q)
        l_, r__ = ink.text(max(X - 8, 66), Y - 4, f'{r} M', ICE, 2, 'r' if X > 80 else 'l')
        taken.append((l_ - 4, Y - 6, r__ + 4, Y + 20))
    for a in range(-45, 46, 15):                                    # the compass on the rim. He faces 12 degrees here
        h = (12 + a) % 360
        q = np.radians(a)
        X, Y = AX + (RAD + 14) * np.sin(q), AY - (RAD + 14) * np.cos(q)
        if g >= 2 or a % 30 == 0:
            ink.text(X, Y - 11, f'{h:03d}', DIM, 2, 'm', 150)
            taken.append((X - 24, Y - 13, X + 24, Y + 13))
    q = np.radians(-12)
    ink.text(AX + (RAD - 26) * np.sin(q), AY - (RAD - 26) * np.cos(q) - 16, 'N', ICE, 4, 'm')
    taken.append((AX + (RAD - 26) * np.sin(q) - 18, AY - (RAD - 26) * np.cos(q) - 18, AX + (RAD - 26) * np.sin(q) + 18, AY - (RAD - 26) * np.cos(q) + 30))
    gs = lumps(front, 74, lambda z: S_(z[1], z[2]))
    seats = []

    def tag(x0, y0, x1, y1, rows, first=None):
        """rows of (words, colour, size) beside a box, where nothing else is written"""
        while True:
            w, h = max(len(q[0]) * 6 * q[2] for q in rows), sum(11 * q[2] + 2 for q in rows)
            for sd in (first,) if first else ('r', 'l', 'u', 'd'):
                X = {'r': x1 + 12, 'l': x0 - 12 - w}.get(sd, (x0 + x1 - w) / 2)
                Y = {'u': y0 - h - 6, 'd': y1 + 8}.get(sd, y0 - 2)
                bx = (X - 5, Y - 3, X + w + 5, Y + h + 3)
                ok = bx[0] > 8 and bx[2] < COL - 22 and bx[1] > 196 and bx[3] < 1000
                if ok and not any(bx[0] < q[2] and bx[2] > q[0] and bx[1] < q[3] and bx[3] > q[1] for q in taken):
                    taken.append(bx)
                    for t_, c_, k_s in rows:
                        ink.text(X + (w - len(t_) * 6 * k_s if sd == 'l' else (w - len(t_) * 6 * k_s) / 2 if sd in 'ud' else 0), Y, t_, c_, k_s)
                        Y += 11 * k_s + 2
                    return
            if len(rows) == 1:
                return
            rows = rows[:-1]
    fixed = [(S_(*SLEEPER), 27)] + [(S_(*q), 24) for q in (HOME, WRECK) if inside(*q)]
    taken += [(X - s_, Y - s_, X + s_, Y + s_) for (X, Y), s_ in fixed]
    todo = []
    for i, b in enumerate(gs):
        pts = [S_(z[1], z[2]) for z in b]
        r0 = 27
        x0, x1 = min(p[0] for p in pts) - r0, max(p[0] for p in pts) + r0
        y0, y1 = min(p[1] for p in pts) - r0, max(p[1] for p in pts) + r0
        n_ = min(b, key=lambda z: dist(z[1], z[2]))
        dn, sp = dist(n_[1], n_[2]), n_[3]                           # every word of a box is about its nearest machine
        big = n_[0] == 'big'
        more = [dist(z[1], z[2]) for z in b if z[0] == 'big' and z is not n_]
        c = HOT if i == 0 else k_(HOT, .84)
        seats.append(((x0 + x1) / 2, (y0 + y1) / 2, c, dn, sp, n_, big))
        taken.append((x0, y0, x1, y1))
        if i > 0 and g == 1:
            continue
        ink.box(x0, y0, x1, y1, c, 3, 15 if g < 3 else 18)
        rows = [(f'{dn:.0f} M', c, 3 if i == 0 else 2)]
        if g >= 2:
            rows.append((f'{sp:.1f} M/S' if sp else 'stands still', c, 2))
        if g == 3:
            if sp:
                rows.append((f'here in {dn / sp:.0f} S', c, 2))
            rows.append(('loud, a big one' if big else 'light steps', c, 2))
            rows.append((f'at {pct(n_[1], n_[2])}', c, 2))
            if more:
                rows.append((f'big one {min(more):.0f} M', c, 2))
        todo.append((x0, y0, x1, y1, rows))
    for q in todo:
        tag(*q)
    if g == 3:                                                      # thin lines from box to box, and to its line in the column
        for a, b in zip(seats, seats[1:]):
            ink.line([(a[0], a[1]), (b[0], b[1])], k_(HOT, .42), 1)
    # the sleeper, home, the wreck
    X, Y = S_(*SLEEPER)
    if g >= 2:
        ink.box(X - 27, Y - 24, X + 27, Y + 24, SLEEP_C, 3, 12)
    tag(X - 27, Y - 24, X + 27, Y + 24, [(q, SLEEP_C, 2) for q in (f'{dist(*SLEEPER):.0f} M', 'asleep', 'found before')[:g]])
    if inside(*HOME):
        X, Y = S_(*HOME)
        tag(X - 20, Y - 22, X + 20, Y + 24, [(q, AMBER, 2) for q in ((f'home {dist(*HOME):.0f} M', 'fire is lit') if g == 3 else (f'home {dist(*HOME):.0f} M',))], None)
    if inside(*WRECK) and g >= 2:
        X, Y = S_(*WRECK)
        tag(X - 18, Y - 16, X + 18, Y + 16, [(f'wreck {dist(*WRECK):.0f} M', ICE, 2)] + ([('no sound', ICE, 2)] if g == 3 else []))
    # what is behind him or beside him: the nearest one, at the foot of the fan, on its side
    rear = sorted([q for q in rear if dist(q[1], q[2]) < 60], key=lambda q: dist(q[1], q[2]))[:1]
    for k, a, b, s, e in rear:
        sx = -1 if a < 0 else 1
        w_ = f"{'behind' if b < 0 else 'beside'} {dist(a, b):.0f} M"
        X = 430 if sx < 0 else 1450
        ink.text(X, 900, w_, HOT, 3, 'm')
        for j in range(3):
            ink.line([(X - 24 + j * 24, 940), (X - 12 + j * 24, 952)], HOT, 5)
            ink.line([(X - 12 + j * 24, 952), (X + j * 24, 940)], HOT, 5)
    # the column: look 2's right side
    rows = [z for z in seats]
    yy = 214
    if g >= 2:
        ink.line([(COL - 16, 200), (COL - 16, LOW[g])], k_(DIM, .8), 2)
        for i, s in enumerate(rows[:2 if g == 2 else 4]):
            c = s[2]
            ink.text(COL, yy, f'{s[3]:.0f} M', c, 5 if i == 0 else 3)
            w = 210 if i == 0 else 130
            ink.text(COL + w, yy + 4, 'nearest ahead' if i == 0 else ('big one' if s[6] else 'light steps'), c, 2)
            if g == 3:
                ink.text(COL + w, yy + 28, f'{s[4]:.1f} M/S  at {pct(s[5][1], s[5][2])}' if i == 0 else '', c, 2)
            yy += 62 if i == 0 else 40
            for j in range(48):                                     # a bar code that thickens as it comes near
                on = j < 48 * (1 - s[3] / reach)
                ink.line([(COL + j * 8, yy), (COL + j * 8, yy + (18 if i == 0 else 12))], c if on else k_(c, .3), 4 if on else 2)
            yy += 40 if i == 0 else 32
        ink.text(COL, yy, f'home {dist(*HOME):.0f} M', AMBER, 3)
        ink.text(COL + 250, yy + 6, 'at ' + pct(*HOME), AMBER, 2)
        yy += 46
    if g == 3:                                                      # the rise and fall of the way he walked, back home, then lines that run
        ink.text(COL, yy, 'way home, climb 14 M', ICE, 2)
        yy += 28
        z = np.random.default_rng(8)
        hgt = ND.gaussian_filter1d(np.cumsum(z.normal(0, 1, 60)), 3)
        hgt = (hgt - hgt.min()) / (hgt.max() - hgt.min())
        for j in range(48):
            q = int(8 + 46 * hgt[j + 6])
            ink.line([(COL + j * 8, yy + 58 - q), (COL + j * 8, yy + 58)], k_(ICE, .75 if j % 12 else 1), 4)
        yy += 74
        ink.text(COL, yy, 'wind 6 M/S from 300', ICE, 2)
        yy += 24
        ink.text(COL, yy, f"feels {-6 if light == 'day' else -19} here", ICE, 2)
        yy += 34
        LOG = []
        for q in seats:
            LOG.append((f'{q[3]:.0f} M  {pct(q[5][1], q[5][2])}  ' + ('stands still' if not q[4] else 'loud, slow' if q[6] and q[4] < 1 else 'closing' if q[4] > 1 else 'slow'), HOT))
        LOG[1:1] = [(f'{dist(q[1], q[2]):.0f} M  behind  closing', HOT) for q in rear]
        LOG.insert(3, (f'{dist(*SLEEPER):.0f} M  asleep, found before', SLEEP_C))
        LOG += [('home  fire is lit', AMBER), ('wreck  no sound', ICE), ('snow slide, far', ICE), ('wind up 1 M/S', ICE)]
        i = 0
        while yy < 890 and i < len(LOG):
            ink.text(COL, yy, f'{int((t - i * .4) % TURN * 10):02d}  ' + LOG[i][0], k_(LOG[i][1], max(.62, 1 - i * .06)), 2)
            yy += 24
            i += 1
    if ringheld:
        s1, s0 = 34, 92
        for s in (s1, s0 + (s1 - s0) * .55):
            ink.box(AX - s, AY - 60 - s, AX + s, AY - 60 + s, PURE, 3, int(s * .5))

    # how dark the glass is: the world stays, darker behind letters, clear in front of his feet
    yy_, xx_ = np.mgrid[0:1080, 0:1920].astype(float)
    dd, aa = np.hypot(xx_ - AX, AY - yy_), np.degrees(np.arctan2(xx_ - AX, AY - yy_))
    F_ = np.clip((RAD + 40 - dd) / 40, 0, 1) * np.clip((FAN + 3 - np.abs(aa)) / 3, 0, 1)
    k = {'day': .74, 'night': .46}[light]
    T_ = F_ * k
    if g >= 2 and op >= 1:
        T_ = np.maximum(T_, np.clip((xx_ - COL + 50) / 30, 0, 1) * np.clip((LOW[g] + 17 - yy_) / 20, 0, 1) * np.clip((yy_ - 180) / 20, 0, 1) * (.80 if light == 'day' else .55))
    lane = np.exp(-(((xx_ - 800) / 190) ** 4)) * np.clip((yy_ - TOP[light]) / 90, 0, 1)      # his body, and the ground he steps on
    T_ = T_ * (1 - .72 * lane)
    if op < 1:
        T_ = T_ * np.clip((op * (RAD + 260) - dd) / 60, 0, 1)
        A = A * np.clip((op * (RAD + 260) - np.kron(np.hypot(x * D - AX, y * D - AY), np.ones((D, D)))) / 40 + .5, 0, 1)
        if op < 1:
            ink = Ink()
    mk = np.kron((np.abs(v - v.mean(-1, keepdims=True)).max(-1) > 22) & (v.max(-1) > 120) & fan_, np.ones((D, D))) > 0
    A = np.where(mk, A, A * (1 - .65 * lane))
    # marks keep a dark place under them, so snow cannot take them
    T_ = np.maximum(T_, np.clip(ND.gaussian_filter(ND.binary_dilation(mk, iterations=9).astype(float), 4), 0, 1) * .84 * np.clip((op * (RAD + 260) - dd) / 60, 0, 1))
    compose(im, 0, 0, 1920, 1080, hue, A, ink, 0, light, T_)
    COVER[g] = round(float((T_ > .3).mean()) * 100)
    if keep:                                                        # every approved part of the screen stays on top, untouched
        for bx in HUDS + ([STAM] if light == 'day' and stam else []):
            im.paste(src.crop(bx), bx[:2])
        a, b = np.asarray(im, float), np.asarray(src, float)        # the ring, its white line and the rays
        r = np.hypot(xx_ - 960, yy_ - 60)
        w = np.clip((118 - r) / 14, 0, 1)[..., None]
        im.paste(Image.fromarray((a * (1 - w) + b * w).clip(0, 255).astype('uint8')))
    return im


STAM = (1037, 678, 1057, 836)                                        # the stamina line beside him in the day still
HUDS = [(0, 1004, 296, 1080), (582, 1004, 1338, 1080), (1626, 1004, 1920, 1080)]


def day():
    """a real still: white day, he stands on the ridge. The game's own first screen is under the approved one"""
    a = Image.open(ST2 + 'white_day.png').convert('RGB')
    b = np.asarray(a, float).copy()
    b[926:1080, 1500:1920] = b[772:926, 1500:1920][::-1]              # the test's word box is painted out with the snow above it
    return whole(Image.fromarray(b.astype('uint8')), 'day', [], -6, (40, 1, 1))


def night():
    return Image.open(ST + 'locked_night.png').convert('RGB')


def walk(i):
    """frame i of a real clip of him walking on the animation test plane (20 Dec), with the approved screen on it"""
    a = Image.open(ST2 + f'walk_{i}.jpg').convert('RGB')
    a = clean(a, [(1500, 270, 1920, 350), (0, 280, 330, 336)], 3)
    return whole(a, 'day', [], -6, (40, 1, 1))


MOCK = 'MOCK-UP, not the game. The radar, its marks and its numbers are drawn by me.'
W_DAY = 'World: a real still, white day with fog. Its test words are painted out.'
W_NIGHT = 'World: a real still, dark night, the Watcher holds him.'
W_WALK = 'World: real frames of him walking, rifle up, on the animation test plane, 20 Dec.'


def note2(im, *l, y=24):
    return label(im, 24, y, l, 18)


def row(ims, names, w, gap=6):
    ims = [q if q.width == w else q.resize((w, round(q.height * w / q.width)), LS) for q in ims]
    o = Image.new('RGB', (len(ims) * w + (len(ims) - 1) * gap, ims[0].height + 40), (20, 22, 25))
    d = ImageDraw.Draw(o)
    for i, q in enumerate(ims):
        o.paste(q, (i * (w + gap), 40))
        d.text((i * (w + gap) + 10, 20), names[i], font=N.F(20), fill=(226, 230, 234), anchor='lm')
    return o


def stack(rows, gap=10, head=None):
    if head:                                                        # a sheet says on itself that it is a mock-up
        q = Image.new('RGB', (rows[0].width, 40), (20, 22, 25))
        ImageDraw.Draw(q).text((10, 20), head, font=N.F(20), fill=(226, 230, 234), anchor='lm')
        rows = [q] + rows
    o = Image.new('RGB', (max(q.width for q in rows), sum(q.height + gap for q in rows) - gap), (20, 22, 25))
    y = 0
    for q in rows:
        o.paste(q, (0, y))
        y += q.height + gap
    return o


OPEN = [(0, 'closed: the small radar'), (.10, '0.10 s: M is pressed, it starts at his feet'), (.25, '0.25 s'), (.40, '0.40 s: nearly open, no words yet'), (.60, '0.60 s: open, with its words'), (1.20, '1.20 s: he never stopped walking')]


def everything():
    day_, nig = day(), night()
    note2(small(day_.copy(), 'day', 'left', 1.6, 3), MOCK, W_DAY, 'Small radar on the LEFT of the item bar. Late radar.').save(OUT_ + '/1_small_left_day.png')
    note2(small(day_.copy(), 'day', 'right', 1.6, 3), MOCK, W_DAY, 'Small radar on the RIGHT of the item bar (my pick). Late radar.').save(OUT_ + '/2_small_right_day.png')
    note2(small(nig.copy(), 'night', 'right', 1.6, 2), MOCK, W_NIGHT, 'Small radar at night. Middle radar.').save(OUT_ + '/3_small_right_night.png')
    big = {}
    for g in (1, 2, 3):
        big[g] = bigmap(day_.copy(), 'day', 1.6, g)
        note2(big[g], MOCK, W_DAY, f"Full map, {STEP[g]['name']} radar: {STEP[g]['reach']} m.").save(OUT_ + f"/{3 + g}_full_day_{STEP[g]['name']}.png")
    ng = bigmap(nig.copy(), 'night', 1.6, 3, ringheld=True)
    note2(ng, MOCK, W_NIGHT, 'Full map at night, late radar. The white boxes say he is held, never from where.').save(OUT_ + '/7_full_night_late.png')
    nm = [f"{q['name'].upper()}: {q['reach']} m" for q in STEP.values()]
    cr = (850, 520, 1490, 900)
    stack([row([big[g] for g in STEP], nm, 640), row([big[g].crop(cr) for g in STEP], ['the same corner, 1 to 1: same dots', '', ''], 640)], head=MOCK).save(OUT_ + '/8_three_steps_full.png')
    sm = [small(day_.copy(), 'day', 'right', 1.6, g).crop((1338, 861, 1557, 1080)).resize((636, 636), Image.NEAREST) for g in STEP]
    sn = [small(nig.copy(), 'night', 'right', 1.6, g).crop((1338, 861, 1557, 1080)).resize((636, 636), Image.NEAREST) for g in STEP]
    ns = [f"{q['name'].upper()}: shows {q['small']} m round him" for q in STEP.values()]
    stack([row(sm, ns, 636), row(sn, ['the same at night', '', ''], 636)], head=MOCK).save(OUT_ + '/9_three_steps_small.png')
    fr = []
    for i, (t, w) in enumerate(OPEN):
        a = walk(i)
        op = min(1, t / .5)
        a = small(a, 'day', 'right', 1.6 + t, 3) if t == 0 else bigmap(a, 'day', 1.6 + t, 3, op=op, stam=False)
        if i == 0:
            a = note2(a, MOCK, W_WALK)
        fr.append(a)
    a_ = [w for t, w in OPEN]
    stack([row(fr[i:i + 2], a_[i:i + 2], 957) for i in (0, 2, 4)]).save(OUT_ + '/10_opening_while_he_walks.png')
    fr[4].save(S + 'w4.png')
    # checks
    print('screen under dark glass, %:', COVER)
    for nme, src, im in (('day', day_, big[3]), ('night', nig, ng)):
        print(nme, 'HUD pixels changed:', [int((np.asarray(src.crop(b)) != np.asarray(im.crop(b))).sum()) for b in HUDS + [(890, 0, 1030, 130)]])
    for nme, im, g in (('day', big[3], 3), ('night', ng, 3), ('day early', big[1], 1)):
        rc = STEP[g]['reach']
        out_ = {}
        for k, q in (('sleeper', SLEEPER), ('home', HOME), ('wreck', WRECK), ('machine', next(z[1:3] for z in found(1.6, rc) if z[0] == 'small'))):
            h = np.hypot(*q)
            if h < rc:
                X, Y = AX + q[0] / h * RAD * far(h, rc), AY - q[1] / h * RAD * far(h, rc)
                out_[k] = con(im, tuple(int(v) for v in (X - 20, Y - 20, X + 20, Y + 20)))
        print(nme, 'contrast', out_)
    for nme, im in (('small day', small(day_.copy(), 'day', 'right', 1.6, 3)), ('small night', small(nig.copy(), 'night', 'right', 1.6, 3))):
        print(nme, con(im, (1430, 950, 1466, 990)))


if __name__ == '__main__':
    S = 'C:/Users/User/AppData/Local/Temp/claude/8e4063593a6fe97b/7f8600bd-7ed3-4c8a-9229-9e61b2b6fea9/scratchpad/'
    if 'try' not in sys.argv:
        everything()
    else:
        a = day()
        a.save(S + 'q0.png')
        small(small(bigmap(a.copy(), 'day', 1.6, 3), 'day', 'right', 1.6, 3), 'day', 'left', 1.6, 1).save(S + 'q1.png')
        b = night()
        small(small(bigmap(b.copy(), 'night', 1.6, 1, ringheld=True), 'night', 'right', 1.6, 2), 'night', 'left', 1.6, 3).save(S + 'q2.png')
