"""UI-RADAR-1: three looks for the radar over a real still. Pictures only.
   python ui_radar_1.py [clip <folder>]   -> reports/ui/ui-radar-1/
   Places are (metres to his right, metres ahead). The raid, its places and its speed are mine."""
import json
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
from ui_scene_1 import *
from ui_scene_1 import full, label, con
import ui_map_2 as M

OUT_ = out('ui-radar-1')
ST = OUT_ + '/_stills/'
ICE, DIM, FAINT, BLUE = (176, 212, 230), (104, 134, 150), (52, 72, 84), (86, 176, 240)
HOT = (250, 96, 76)
PURE = (255, 255, 255)
SS = 3
FT = {}


def font(px):
    return FT.setdefault(px, ImageFont.truetype(U.S.B612, px))


#        kind, right, ahead at 0 s, and how it wanders. They come at him from ahead and to the right
RAID = [('small', 17, 43, 0), ('small', 27, 40, 1), ('small', 38, 35, 2), ('small', 45, 27, 3), ('small', 18, 53, 4), ('small', 50, 37, 5), ('big', 33, 47, 6)]
SLEEP = ('sleeper', -3.6, 3.6, 0)


def contacts(t):
    r = [SLEEP]
    for k, x, y, i in RAID:
        d = np.hypot(x, y)
        n = d - (1.5 if k == 'big' else 2.2) * t                    # my speed
        a = np.arctan2(x, y) + .05 * np.sin(t * .9 + i * 1.7)
        r.append((k, n * np.sin(a), n * np.cos(a), i))
    return r


class Pen:
    """draws light on black, 3 times too big, then shrinks it"""

    def __init__(s, w, h):
        s.w, s.h = w, h
        s.im = Image.new('RGB', (w * SS, h * SS))
        s.d = ImageDraw.Draw(s.im)
        s.clear = np.zeros((h, w), bool)                        # the ground behind a number stays empty

    def line(s, p, c, w=1.4):
        s.d.line([(x * SS, y * SS) for x, y in p], fill=c, width=max(1, round(w * SS)))

    def poly(s, p, c, fill=True, w=2):
        if fill:
            s.d.polygon([(x * SS, y * SS) for x, y in p], fill=c)
        else:
            s.line(list(p) + [p[0], p[1]], c, w)

    def arc(s, x, y, r, a0, a1, c, w=1.3):
        """degrees, 0 = up, clockwise"""
        s.d.arc([(x - r) * SS, (y - r) * SS, (x + r) * SS, (y + r) * SS], a0 - 90, a1 - 90, fill=c, width=max(1, round(w * SS)))

    def dot(s, x, y, r, c):
        s.d.ellipse([(x - r) * SS, (y - r) * SS, (x + r) * SS, (y + r) * SS], fill=c)

    def text(s, x, y, t, c, px=18, an='lm', back=True):
        b = s.d.textbbox((x * SS, y * SS), t, font=font(px * SS), anchor=an)
        if back:
            s.d.rectangle([b[0] - 3 * SS, b[1] - 2 * SS, b[2] + 3 * SS, b[3] + 2 * SS], fill=(0, 0, 0))
            q = [int(v / SS) for v in b]
            s.clear[max(0, q[1] - 3):q[3] + 4, max(0, q[0] - 5):q[2] + 6] = True
        s.d.text((x * SS, y * SS), t, font=font(px * SS), fill=c, anchor=an)

    def done(s):
        return np.asarray(s.im.resize((s.w, s.h), Image.BOX), float)


def k_(c, k):
    return tuple(int(v * k) for v in c)


def mark(p, kind, x, y, s, k=1.0, toward=0):
    """one shape for each kind. s = half size, k = how bright, toward = the way it walks"""
    if kind == 'small':                                             # a filled dart, points where it walks
        a = np.radians(toward)
        f = lambda r, b: (x + r * np.sin(a + b), y - r * np.cos(a + b))
        p.poly([f(s, 0), f(s, 2.5), f(s * .35, np.pi), f(s, -2.5)], k_(HOT, k))
    elif kind == 'big':                                             # a filled diamond in a diamond
        q = lambda r: [(x, y - r), (x + r, y), (x, y + r), (x - r, y)]
        p.poly(q(s * .78), k_(HOT, k))
        p.poly(q(s * 1.35), k_(HOT, k), False, 2.2)
    elif kind == 'sleeper':                                         # a block of ice: a six-sided ring with a bar
        p.poly([(x + s * np.cos(b), y + s * np.sin(b)) for b in np.arange(6) * np.pi / 3], k_(BLUE, k), False, 2.6)
        p.line([(x - s * .5, y), (x + s * .5, y)], k_(BLUE, k), 3)
    elif kind == 'him':
        p.poly([(x, y - s), (x + s * .8, y + s * .8), (x, y + s * .35), (x - s * .8, y + s * .8)], (120, 170, 196))


def corners(p, x, y, s, c, w=1.8, leg=.38):
    for a in (-1, 1):
        for b in (-1, 1):
            p.line([(x + a * s * (1 - leg), y + b * s), (x + a * s, y + b * s), (x + a * s, y + b * s * (1 - leg))], c, w)


def held(p, x, y, t, c=PURE, s0=74, s1=24):
    """he is held: white boxes close on his own mark. No line and no side, so it never says where the gaze comes from"""
    f = (t % 1.6) / 1.6
    corners(p, x, y, s1, c, 2.6, .5)
    s = s0 + (s1 - s0) * min(1, f * 1.35)
    corners(p, x, y, s, k_(c, .35 + .5 * f), 1.8, .3)


def glass(w, h, m, light, a, seed, base=(9, 14, 18)):
    """light on old dark glass"""
    g = np.array(base, float) + (L.noise(w, h, 4, 40)[..., None] + .5) * np.array([5, 7, 8])
    r = np.random.default_rng(seed)
    scan = np.where(np.arange(h) % 3 == 0, .84, 1.0)[:, None, None]
    glow = np.stack([M.blur(a[..., i] / 255, 5) for i in range(3)], -1) * 255
    v = g + a * scan + glow * .5 + (r.random((h, w)) ** 14)[..., None] * 60
    return np.dstack([v, m])


def spin(t):
    return (300 + 90 * t) % 360                                     # 4 s a turn, as approved


def fresh(x, y, t):
    """how lately the arm went over it. It never goes out: 78 % at the least"""
    past = (spin(t) - np.degrees(np.arctan2(x, y))) % 360
    return .78 + .22 * np.exp(-past / 70)


def seen(t, who=None):
    """where the arm last found each machine. It stays there until the arm passes again. Adds how many degrees ago"""
    es = np.arange(0, 4.4, .01)
    cs = [contacts(t - e) for e in es]
    o = []
    for j, q in enumerate(cs[0]):
        if q[0] == 'sleeper' or (who and q[3] != who):
            continue
        f = [(spin(t - e) - np.degrees(np.arctan2(c[j][1], c[j][2])) + 180) % 360 - 180 for e, c in zip(es, cs)]
        k = next(i for i in range(len(es) - 1) if f[i] >= 0 > f[i + 1] and f[i] < 90)      # the last time the arm met it, not its old place
        o.append((*cs[k][j], es[k] * 90))
    return o


def blobs(p, c, m, ms):
    """the dots of UI-MAP-3 in fine lines: bright and big when the arm passes, then smaller, never out. Closer than about 6 m they run together, so a crowd is one shape"""
    y, x = np.mgrid[0:p.h, 0:p.w].astype(float)
    k = 8
    on, col = np.zeros((p.h, p.w), bool), np.zeros((p.h, p.w, 3))
    far = np.full((p.h, p.w), 1e9)
    for u, v, past in ms:
        z = 12 if past < 60 else 9 if past < 170 else 7.5
        d = np.hypot(x - c - u * m, y - c + v * m)
        on |= d < z + k
        w = d < far
        far[w] = d[w]
        col[w] = np.array((255, 158, 142) if past < 60 else HOT if past < 170 else k_(HOT, .86))
    a = np.clip(ND.distance_transform_edt(np.pad(on, 1))[1:-1, 1:-1] - k + .5, 0, 1)
    return a, col


def way(x, y):
    return (np.degrees(np.arctan2(x, y)) + 180) % 360               # toward him


def near(c, n):
    r = sorted([q for q in c if q[0] == 'small'], key=lambda q: np.hypot(q[1], q[2]))[:n]
    return r + [q for q in c if q[0] != 'small']


# ---------------------------------------------------------------- look 1: fine lines in the approved round glass
FLAME = [[q == '#' for q in w] for w in M.BITS['fire']]
HOME = (-12, -34)                                                 # my place for his fire, in metres


def look1(im, light, t=1.1, bad=0, crowd=None):
    R, X, Y = 376, 960, M.LOW
    n = 2 * R + 1
    p, c, m = Pen(n, n), R, R / 80
    for a in range(0, 360, 5):                                      # ticks at the rim
        b, q = np.radians(a), 14 if a % 30 == 0 else 7
        p.line([(c + (R - 8) * np.sin(b), c - (R - 8) * np.cos(b)), (c + (R - 8 - q) * np.sin(b), c - (R - 8 - q) * np.cos(b))], DIM if a % 30 == 0 else FAINT, 1.4)
    for a in range(0, 360, 30):
        b = np.radians(a)
        p.line([(c + 20 * m * np.sin(b), c - 20 * m * np.cos(b)), (c + 76 * m * np.sin(b), c - 76 * m * np.cos(b))], k_(FAINT, .75), 1)
    for r in (10, 30, 50, 70):
        p.arc(c, c, r * m, 0, 360, k_(FAINT, .7), 1)
    for r in (20, 40, 60):
        p.arc(c, c, r * m, 0, 360, DIM, 1.6)
    s = spin(t)
    a = p.done()
    a += M.T.ground(n, n, m, M.AT[0], M.AT[1], 2.6)[..., None] * np.array(DIM) * .62      # height lines of the real ground
    y, x = np.mgrid[0:n, 0:n] - float(c)
    past = (s - np.degrees(np.arctan2(x, -y))) % 360
    d = np.hypot(x, y)
    a = np.maximum(a, a * (1 + 1.1 * np.exp(-past / 45))[..., None])
    a += (np.exp(-past / 26) * .17 * (d < 78 * m))[..., None] * np.array(ICE)
    # old: now and then a band slips sideways. bad = nearly broken: coarse, slipping, a dead side. The marks are drawn later, so no fault touches them
    z = np.random.default_rng(int(t * 6) + 40)
    for _ in range(5 if bad else int(z.random() < .22)):
        j, g_ = int(z.integers(60, n - 90)), int(z.integers(6, 34))
        a[j:j + g_] = np.roll(a[j:j + g_], int(z.integers(-26, 27)), 1)
    if bad:
        q = np.asarray(Image.fromarray(np.clip(a * 1.5, 0, 255).astype('uint8')).resize((n // 5, n // 5), Image.BOX).resize((n, n), Image.NEAREST), float)
        a = q * (np.arange(n) % 5 > 0)[:, None, None] * (np.arange(n) % 5 > 0)[None, :, None]
        j = 200
        a[j:j + 16] = np.maximum(a[j:j + 16], np.kron(z.random((2, n // 8 + 1)) ** 3, np.ones((8, 8)))[:16, :n, None] * np.array(ICE) * .8)
        k = ND.gaussian_filter(np.random.default_rng(3).random((n, n)), 26)
        k = (k - k.min()) / (k.max() - k.min())
        a *= (1 - .94 * np.clip(((-x * .7 + y * .55) / R + k * .8 - .85) * 9, 0, 1))[..., None]
    p = Pen(n, n)
    b = np.radians(s)
    p.line([(c + 30 * np.sin(b), c - 30 * np.cos(b)), (c + 78 * m * np.sin(b), c - 78 * m * np.cos(b))], ICE, 2.2)
    for r in (20, 40, 60):                                          # metres, on the empty side
        g = np.radians(236)
        p.text(c + r * m * np.sin(g), c - r * m * np.cos(g), f'{r} m' if r == 60 else str(r), ICE, 20, 'mm')
    ms = [(u, v, (s - np.degrees(np.arctan2(u, v))) % 360) for u, v in crowd] if crowd else [(q[1], q[2], q[4]) for q in seen(t)]
    al, col = blobs(p, c, m, ms)
    halo = ND.binary_dilation(al > .3, iterations=5)
    a = np.where(halo[..., None], a * .15, a) * (1 - al[..., None]) + col * al[..., None]
    u, v, _ = min(ms, key=lambda q: np.hypot(q[0], q[1]))           # only the nearest: a box and its metres, both from the last pass
    X_, Y_ = c + u * m, c - v * m
    o = 1 if u < 0 else -1
    corners(p, X_, Y_, 21, HOT, 1.8)
    p.line([(X_ + o * 21, Y_ - 12), (X_ + o * 38, Y_ - 26), (X_ + o * 44, Y_ - 26)], HOT, 1.6)
    p.text(X_ + o * 48, Y_ - 26, f'{np.hypot(u, v):.0f} m', HOT, 24, 'lm' if o > 0 else 'rm')
    if not crowd:
        mark(p, 'sleeper', c - 38, c - 38, 14)
        p.line([(c - 38 - 14, c - 38 - 14), (c - 72, c - 78), (c - 80, c - 78)], BLUE, 1.5)
        p.text(c - 84, c - 78, f'{np.hypot(SLEEP[1], SLEEP[2]):.0f} m', BLUE, 24, 'rm')
    for j, w in enumerate(FLAME):                                   # his home
        for i, q in enumerate(w):
            if q:
                g = 28 / len(FLAME)
                p.poly([(c + HOME[0] * m - 14 + i * g + e, c - HOME[1] * m - 14 + j * g + f) for e, f in ((0, 0), (g, 0), (g, g), (0, g))], AMBER)
    p.text(c, 36, 'N', ICE, 34, 'mm')
    held(p, c, c, t, s0=66, s1=22)
    mark(p, 'him', c, c, 13)
    q = p.done()
    a = np.where(((q.max(-1) > 24) | p.clear)[..., None], q, a)                 # marks lie over lines, they do not mix
    a[d > R - 2] = 0
    lay_(im, glass(n, n, np.clip(R + 2 - d, 0, 1), light, a, int(t * 100)), X - R, Y - R)
    wear(im, X - R, Y - R, 2 * R, 2 * R, light, True, d)
    M.C.W8[0] = ''
    M.C.whole(im, 'map_ring', X - M.T.RR, Y - M.T.RR, 'day' if light == 'day' else 'dark')
    return im


def lay_(im, g, x, y):
    M.put(im, x, y, g[..., :3], g[..., 3])


def wear(im, x, y, w, h, light, rnd, d=None, k=.6):
    v = WN.glasswear(w, h, 302, .85, .8, rnd, n=22)
    yy, xx = np.mgrid[0:h, 0:w]
    e = 1 - np.clip(np.minimum(np.minimum(xx, w - xx), np.minimum(yy, h - yy)) / 60, 0, 1) if not rnd else np.clip((np.hypot(xx - w / 2, yy - h / 2) / (w / 2) - .8) * 5, 0, 1)
    v[..., 3] *= .28 + .72 * e                                      # he keeps the middle clear
    M.put(im, x, y, v[..., :3] * M.T.BIGM['day' if light == 'day' else 'dark'], v[..., 3])


# ---------------------------------------------------------------- look 2: a slate in the hand, a fan of what is ahead
def fan(t):
    w, h = 984, 744
    p = Pen(w, h)
    cx, cy, m, A = 330, 640, 7.2, 62
    p.line([(660, 26), (660, h - 26)], DIM, 2)
    for r in range(10, 81, 10):
        p.arc(cx, cy, r * m, -A if r < 50 else -np.degrees(np.arcsin(min(1, 304 / (r * m)))), A if r < 50 else np.degrees(np.arcsin(min(1, 304 / (r * m)))), DIM if r % 20 == 0 else k_(FAINT, .9), 2.4 if r % 20 == 0 else 1.4)
    for a in range(-60, 61, 15):
        b = np.radians(a)
        q = min(80, 304 / m / max(1e-6, abs(np.sin(b))))
        p.line([(cx + 12 * m * np.sin(b), cy - 12 * m * np.cos(b)), (cx + q * m * np.sin(b), cy - q * m * np.cos(b))], k_(FAINT, .9), 1.4)
    f = (t % 3) / 3 * 84                                            # a ring of light runs outward
    for i in range(7):
        r = f - i * .6
        if 6 < r < 80:
            e = np.degrees(np.arcsin(min(1, 304 / (r * m)))) if r * m > 340 else A
            p.arc(cx, cy, r * m, -e, e, k_(ICE, .7 * (1 - i / 7) ** 2), 3)
    for r in (20, 40, 60, 80):
        p.text(cx - 268 if r > 40 else cx - r * m * np.sin(1.0), cy - (np.sqrt(max(0, (r * m) ** 2 - 268 ** 2)) if r > 40 else r * m * np.cos(1.0)), str(r), ICE, 26, 'mm')
    cs = contacts(t)
    for k, u, v, i in cs:
        if k == 'sleeper':
            X_, Y_ = cx - 74, cy - 60
        else:
            X_, Y_ = cx + u * m, cy - v * m
        if abs(X_ - cx) > 306:
            X_ = cx + 306 * np.sign(X_ - cx)
        z = {'small': 17, 'big': 21, 'sleeper': 22}[k]
        mark(p, k, X_, Y_, z, 1 if k == 'sleeper' else .82 + .18 * np.exp(-((f - np.hypot(u, v)) % 84) / 20), way(u, v))
        if k != 'small':
            corners(p, X_, Y_, 42 if k == 'big' else 32, BLUE if k == 'sleeper' else HOT, 2.6)
    for i, (k, u, v, j) in enumerate(sorted(near(cs, 1), key=lambda q: np.hypot(q[1], q[2]))):    # the nearest of each kind
        y = 120 + i * 178
        mark(p, k, 725, y, 26 if k != 'big' else 23, 1, 180)
        p.text(775, y, f'{np.hypot(u, v):.0f} m', BLUE if k == 'sleeper' else HOT, 58, 'lm')
        p.line([(690, y + 88), (w - 30, y + 88)], FAINT, 2)
        for g in range(24):                                         # a bar code that thickens as it comes near
            p.line([(692 + g * 11, y + 62), (692 + g * 11, y + 80)], BLUE if k == 'sleeper' else HOT, 5 if g < 24 * (1 - np.hypot(u, v) / 80) else .8)
    held(p, cx, cy, t, s0=92, s1=34)
    mark(p, 'him', cx, cy, 20)
    a = p.done()
    return glass(w, h, np.ones((h, w)), 'day', a, int(t * 100))


def warp(a, q, size):
    """a flat picture onto four corners"""
    w, h = a.size
    A = []
    for (x, y), (u, v) in zip(q, ((0, 0), (w, 0), (w, h), (0, h))):
        A += [[x, y, 1, 0, 0, 0, -u * x, -u * y], [0, 0, 0, x, y, 1, -v * x, -v * y]]
    c = np.linalg.solve(np.array(A, float), np.array([v for uv in ((0, 0), (w, 0), (w, h), (0, h)) for v in uv], float))
    return a.transform(size, Image.PERSPECTIVE, c, Image.BICUBIC)


def look2(im, light, t=1.1, at=(1010, 335), s=.94):
    dv, q = Image.open(ST + 'device.png'), json.load(open(ST + 'device.json'))
    k = .8 if light == 'day' else .34
    r, g, b, a = dv.split()
    dv = Image.merge('RGBA', [v.point(lambda z: int(z * k)) for v in (r, g, b)] + [a])
    sc = Image.fromarray(np.clip(np.dstack([fan(t)[..., :3], np.full((744, 984), 255)]), 0, 255).astype('uint8'), 'RGBA')
    wr = WN.glasswear(984, 744, 303, .8, .8, False, n=26)
    yy, xx = np.mgrid[0:744, 0:984]
    wr[..., 3] *= .22 + .78 * (1 - np.clip(np.minimum(np.minimum(xx, 984 - xx), np.minimum(yy, 744 - yy)) / 70, 0, 1))
    wr[..., :3] *= k
    sc.alpha_composite(Image.fromarray(np.clip(np.dstack([wr[..., :3], wr[..., 3] * 255]), 0, 255).astype('uint8'), 'RGBA'))
    big = (int(1000 * s) * 2, int(860 * s) * 2)
    dv = dv.resize(big, LS)
    dv.alpha_composite(warp(sc, [(x * s * 2, y * s * 2) for x, y in q], big))
    dv = dv.resize((big[0] // 2, big[1] // 2), LS)
    hud = im.crop((582, 1004, 1920, 1080))                           # the real HUD stays on top
    im.paste(dv, at, dv)
    im.paste(hud.crop((0, 0, 757, 76)), (582, 1004))
    im.paste(hud.crop((1044, 0, 1338, 76)), (1626, 1004))
    return im


# ---------------------------------------------------------------- look 3: a dot screen in the corner
def look3(im, light, t=1.1):
    w, h, px = 372, 372, 6
    n = w // px
    c, m = n / 2 - .5, (n / 2 - 1) / 60
    y, x = np.mgrid[0:n, 0:n] - c
    d = np.hypot(x, y) / m
    v = np.zeros((n, n, 3))
    r_ = np.random.default_rng(5)
    hum = np.clip(ND.gaussian_filter(r_.random((n, n)), 2.2) * 2.4 - 1.02, 0, 1)
    f = (t % 3) / 3 * 62
    v += (.07 + .30 * hum + .32 * np.exp(-np.abs(d - f) / 1.6) + .10 * np.exp(-((f - d) % 62) / 14))[..., None] * np.array(DIM)
    for r in (20, 40, 60):
        v = np.maximum(v, (np.abs(d - r) * m < .5)[..., None] * np.array(DIM) * .95)
    v[d > 61.5] = 0
    cs = contacts(t)
    for k, u, q, i in cs:                                           # a body is a cloud of dots
        if k == 'sleeper':
            continue
        e = np.hypot(x / m - u, y / m + q)
        v = np.maximum(v, np.clip(1.5 - e / (3.4 if k == 'big' else 1.7), 0, 1)[..., None] * np.array(HOT))
    e = np.maximum(np.abs(x + 6), np.abs(y + 6))
    v = np.where((e < 2.6)[..., None] & (e > 1.4)[..., None], np.array(BLUE, float), v)
    a = np.zeros((h, w, 3))
    yy, xx = np.mgrid[0:px, 0:px] - (px - 1) / 2
    lum = np.clip(v.max(-1) / 255, 0, 1)                            # brighter = a bigger dot
    rad = np.kron(np.sqrt(lum) * px * .62, np.ones((px, px)))
    D = np.tile(np.hypot(xx, yy), (n, n))
    full_ = np.kron(v / np.maximum(v.max(-1, keepdims=True), 1) * 255, np.ones((px, px, 1)))
    a = full_ * np.clip(rad - D + .5, 0, 1)[..., None] * np.kron(.35 + .65 * lum, np.ones((px, px)))[..., None]
    p = Pen(w, h)
    C_, S = c * px + px / 2, m * px
    for k, u, q, i in cs:
        if k == 'sleeper':
            continue
        X_, Y_ = C_ + u * S, C_ - q * S
        if k == 'big' or (k, u, q, i) in near(cs, 1):
            corners(p, X_, Y_, 24 if k == 'big' else 14, HOT, 1.8)
        if k == 'big':
            p.text(X_ + 30, Y_ + 4, f'{np.hypot(u, q):.0f}', HOT, 20, 'lm')
        elif (k, u, q, i) in near(cs, 1):
            p.line([(X_ - 14, Y_), (X_ - 30, Y_)], HOT, 1.5)
            p.text(X_ - 34, Y_, f'{np.hypot(u, q):.0f} m', HOT, 20, 'rm')
    for r in (20, 40):
        p.text(C_ - r * S * .8, C_ + r * S * .6, str(r), ICE, 18, 'mm')
    held(p, C_, C_, t, s0=46, s1=16)
    mark(p, 'him', C_, C_, 9)
    b = p.done()
    a = np.where(((b.max(-1) > 24) | p.clear)[..., None], b, a)
    g = glass(w, h, np.full((h, w), .94), light, a, int(t * 100))
    fr = nine(cut('tile_b', 0, 0, 69, 69), w + 20, h + 20, 12)
    lay(im, fr, 0, 0, 'day' if light == 'day' else 'dark')
    lay_(im, g, 10, 10)
    wear(im, 10, 10, w, h, light, False)
    return im


# ---------------------------------------------------------------- the small rough ones
def flat(im, pen):
    a = pen.done()
    al = np.clip(a.max(-1) / 255 * 1.15, 0, 1)
    M.put(im, 0, 0, a / np.maximum(a.max(-1, keepdims=True), 1) * 255, al)
    return im


def lockon():
    b, o = Image.open(ST + 'locked_night.png').convert('RGB'), []
    x, y = HIM
    for s, w in ((235, 2), (165, 3), (112, 5)):
        im = b.copy()
        p = Pen(*im.size)
        for g in (1.0, 1.32) if s > 120 else (1.0,):
            corners(p, x, y, s * g, PURE if g == 1 else k_(PURE, .5), w, .3)
        for a, c in ((0, -1), (0, 1), (-1, 0), (1, 0)):
            p.line([(x + a * s, y + c * s), (x + a * (s + 46), y + c * (s + 46))], PURE, 1.6)
        o.append(flat(im, p).crop((x - 330, y - 330, x + 330, y + 330)))
    return strip([v.resize((356, 356), LS) for v in o], ['it finds him', 'it closes', 'he is held'], 6)


def binoc():
    im = Image.open(ST + 'raid_day.png').convert('RGB').crop((985, 440, 1305, 620)).resize((1080, 607), Image.BICUBIC)
    p = Pen(1080, 607)
    for i in range(-20, 21):
        p.line([(540 + i * 20, 520), (540 + i * 20, 520 - (16 if i % 5 == 0 else 8))], ICE, 1.8)
    for i in range(-8, 9):
        p.line([(108, 303 + i * 20), (108 + (16 if i % 4 == 0 else 8), 303 + i * 20)], ICE, 1.8)
    corners(p, 338, 366, 78, HOT, 2.8, .3)
    p.line([(416, 288), (458, 240), (470, 240)], HOT, 2)
    mark(p, 'small', 490, 240, 15, 1, 180)
    p.text(514, 240, '42 m', HOT, 34)
    a = np.asarray(im, float) * np.array([.80, .90, .96])
    yy, xx = np.mgrid[0:607, 0:1080]
    k = np.minimum(np.hypot(xx - 360, yy - 303), np.hypot(xx - 720, yy - 303))
    g = p.done()
    im = Image.fromarray(np.clip(a * .82, 0, 255).astype('uint8'))
    M.put(im, 0, 0, np.zeros((607, 1080, 3)), np.clip(g.max(-1) / 255 * 0 + M.blur((g.max(-1) > 40) * 1.0, 5) * .7, 0, 1))
    flat(im, p)
    M.put(im, 0, 0, np.full((607, 1080, 3), (6, 8, 10.)), np.clip((k - 288) / 10, 0, 1))
    return im


def scan():
    im = Image.open(ST + 'sleeper_frozen.png').convert('RGB').crop((350, 112, 1150, 562)).resize((1080, 607), LS)
    s = 1080 / 800
    x0, y0, x1, y1 = [(v - o) * s for v, o in zip(BLOCK, (350, 112, 350, 112))]
    p = Pen(1080, 607)
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    for a, xx in ((1, x0), (-1, x1)):
        for b, yy in ((1, y0), (-1, y1)):
            p.line([(xx + a * 50, yy), (xx, yy), (xx, yy + b * 50)], ICE, 2.6)
    for i in range(0, 13):                                          # the height, one long tick a metre
        y = y1 + (y0 - y1) * i / 12
        p.line([(x1 + 12, y), (x1 + (30 if i % 4 == 0 else 20), y)], ICE, 2)
    p.text(x1 + 36, y0, '3 m', ICE, 26)
    p.arc(cx, cy, 26, 0, 360, BLUE, 2.6)
    p.dot(cx, cy, 6, BLUE)
    p.line([(cx - 19, cy - 19), (x0 - 40, y0 + 90), (x0 - 60, y0 + 90)], BLUE, 2.4)
    mark(p, 'sleeper', x0 - 226, y0 + 90, 20)
    p.text(x0 - 194, y0 + 90, '0.4 m', BLUE, 34)
    g = p.done()
    d_ = np.zeros((607, 1080))
    d_[int(y0 + 90 - 32):int(y0 + 90 + 32), int(x0 - 262):int(x0 - 66)] = 1
    d_[int(y0 - 24):int(y0 + 24), int(x1 + 28):int(x1 + 104)] = 1
    M.put(im, 0, 0, np.full((607, 1080, 3), (10, 14, 18.)), np.clip(M.blur((g.max(-1) > 40) * 1.0, 5) * .75 + M.blur(d_, 4) * .82, 0, 1))
    return flat(im, p)


HIM = (790, 725)
BLOCK = (565, 160, 975, 470)
LOOKS = (look1, look2, look3)
NAMES_ = ('1_fine_lines_on_M', '2_slate_in_the_hand', '3_dots_in_the_corner')
NOTE = {'day': ['Mock-up, not the game. The world and the HUD are a real test still,', 'forced by the test: noon, a warm thaw, kept alive. The radar is drawn on it.'],
        'night': ['Mock-up, not the game. A real night still, but on open ground:', 'no sleeper stands here. The radar shows the same moment as by day.']}
AT_ = {0: (20, 20), 1: (20, 20), 2: (20, 420)}


def base(l):
    return Image.open(ST + {'day': 'raid_day.png', 'night': 'locked_night.png'}[l]).convert('RGB')


def note(im, i, l):
    return label(im, *AT_[i], NOTE[l] + (['A LATE radar, with good parts. The first one is nearly broken.'] if i == 0 else []), 18)


def clip_(folder):
    import imageio_ffmpeg as I
    import subprocess
    b, fps, sec = base('day'), 24, 8
    f = subprocess.Popen([I.get_ffmpeg_exe(), '-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', '1920x1080', '-r', str(fps), '-i', '-', '-c:v', 'libx264', '-crf', '18', '-pix_fmt', 'yuv420p', folder + '/ui-radar-1_look_1.mp4'], stdin=subprocess.PIPE)
    for i in range(fps * sec):
        f.stdin.write(note(look1(b.copy(), 'day', i / fps), 0, 'day').tobytes())
    f.stdin.close()
    print('ffmpeg', f.wait())


def page():
    d1 = {(l, i): note(k(base(l), l), i, l) for l in ('day', 'night') for i, k in enumerate(LOOKS)}
    for (l, i), v in d1.items():
        v.save(f'{OUT_}/{NAMES_[i]}_{l}_1080p.png')
    import ui_map_3 as W3
    N.OUT = OUT_
    many = look1(base('day'), 'day', 1.1, crowd=W3.THIRTY)
    bad = look1(base('day'), 'day', 1.1, 1)
    ring, slate, corner = (548, 168, 1372, 992), (1100, 370, 1890, 1000), (0, 0, 396, 396)
    fr = strip([look1(base('day'), 'day', t).crop(ring).resize((356, 356), LS) for t in (1.1, 2.2, 3.5)], ['1.1 s', '2.2 s', '3.5 s'], 6)
    fr2 = strip([look1(base('day'), 'day', t).crop(ring).resize((356, 356), LS) for t in (5.1, 6.1, 7.4)], ['5.1 s', '6.1 s', '7.4 s'], 6)
    full_ = lambda i, l='day': full(d1[l, i])
    pair = lambda i, b: strip([d1[l, i].crop(b).resize((536, round(536 * (b[3] - b[1]) / (b[2] - b[0]))), LS) for l in ('day', 'night')], ['by day', 'at night'], 8)
    label(lockon(), 12, 392, ['Rough sketch, not the game. Real night still, boxes drawn on it.'], 16).save(OUT_ + '/6_lock_on_sketch.png')
    label(binoc(), 12, 574, ['Rough sketch, not the game. Real still, enlarged. 42 m is an example.'], 16).save(OUT_ + '/7_binoculars_sketch.png')
    label(scan(), 12, 574, ['Rough sketch, not the game. Real still, set there by the test. The numbers are examples.'], 16).save(OUT_ + '/8_scan_sketch.png')
    op = lambda n: Image.open(f'{OUT_}/{n}.png')
    fr_ = Image.new('RGB', (1080, fr.height * 2 + 6))
    fr_.paste(fr, (0, 0)), fr_.paste(fr2, (0, fr.height + 6))
    fr_ = label(fr_, 12, fr_.height - 34, ['Mock-up, not the game. The radar is drawn on a real still that does not move.'], 16)
    fr_.save(OUT_ + '/5_look_1_in_motion.png')
    rows = [
        ('Weak points first', NO(), ['Look 3 breaks your rule: no small map on the screen. I drew it so you can compare.', 'Look 2 needs a radar in his hand. The game has no such thing, and his rifle must go down.', 'Look 1 changes a picture you approved: the map on M was made of coarse dots.', 'In look 1 a machine is where the arm last passed it, up to 4 s ago. Looks 2 and 3 follow machines live, so they tell him more than you approved.', 'Machines far apart can still be counted, in every look. Only close ones run together.', 'Blue is the sleeper here, and blue is now also your colour for rare drops. One should change.', 'No radar shows machines like this in the game yet. The raid, its places and its speed are mine.', 'The scan and the binoculars do not exist in the game.']),
        ('How to read all three', NO(), ['He is the pale arrow. In look 1 north is up, as on your map, and he happens to face north. In looks 2 and 3 ahead is up.', 'Red: machines. Dots in look 1, as you liked them on the map. In look 2 a dart is small and a diamond is big. Blue: the sleeper.', 'White box closing on him: the Watcher holds him. White is only for the Watcher.', 'It never says where the Watcher is. The radar does not know.', 'It never writes a number of machines.']),
        ('1  Fine lines, in the map on M   (my pick)', full_(0), ['A thin arm turns once in 4 s. It lights each dot as it passes. Then the dot waits there, smaller, until the next pass. So does its number.', 'Only the nearest has a box and a number. This is a late radar, with good parts.', '+ No new thing to carry and no new key.', '+ It is the largest, so it reads best.', '- I left out the paths and the wreck, which your approved map shows. They must come back in, and that will be fuller.', '- It covers the fight while it is open. He walks at half speed, as you approved.']),
        ('', pair(0, ring), ['The night still is on open ground, without the sleeper. The radar shows the same moment.']),
        ('Look 1 with 30 machines', many.crop(ring).resize((700, 700), LS), ['Weak point: about 11 of the 30 stand alone, so he can still count many. Only close ones run together. The places are the ones from UI-MAP-3.']),
        ('Look 1 on a nearly broken radar: where he starts', bad.crop(ring).resize((700, 700), LS), ['You asked for an old, worn, almost broken radar. This keeps that: coarse, slipping, one side dead.', 'The marks and numbers stay sharp, so he can still trust them. You decided that better tubes glitch less and are never clean. New here: they would also turn coarse dots into fine lines.']),
        ('2  A slate in his hand', full_(1), ['It shows only what is ahead. Rings of light run outward. On the right: the nearest of each kind.', '+ He still sees the world. It feels most like a machine he carries.', '- Nothing behind him is shown, and a raid at the side is pushed to the edge.', '- The box is my stand-in and floats. Hands and a way to hold it are not made.']),
        ('', pair(1, slate), []),
        ('3  Dots in the corner', full_(2), ['Bodies are clouds of dots, like print in an old newspaper.', '+ Always there. Nothing to open.', '- It breaks your rule about small maps.', '- It is small: a raid becomes one red cloud.', '- He would watch the corner and not the fog.']),
        ('', pair(2, corner), []),
        ('Look 1 in motion', fr_, ['Six moments from the 8 s clip. The arm turns. A dot jumps nearer only when the arm passes it, and the number changes with it.']),
        ('Rough: the Watcher locks on', op('6_lock_on_sketch'), ['The box closes on him in the world, not on a screen he holds. The still is real and he is held in it.', 'It is new on the approved screen. The white line at the top already says he is held, so this may say it twice.']),
        ('Rough: binoculars', op('7_binoculars_sketch'), ['One box, one mark, one distance. The still is real, enlarged. The 42 m is an example.', 'They would let him see a machine before it hears him, but not count the raid for him.']),
        ('Rough: a scan of a sleeper before the thaw', op('8_scan_sketch'), ['How tall it is, how thick the ice is, and where its core sits. The numbers are examples.', 'You agreed to a scan of sleepers and loot. Only the sleeper is drawn.', 'It should not say how many machines will come. That is the risk he takes.'])]
    N.sheet('0_radar_looks', 'Three looks for the radar', 'Mock-up, not the game. The world and the HUD are real test stills, the radar is drawn on them. The method comes from NOMIAD. The colours, letters and marks do not.', rows, [])
    for w, i, b in (('raid number 44 m', 0, (931, 350, 997, 376)), ('ring number 40', 0, (788, 674, 820, 696)), ('slate 44 m', 1, (1616, 696, 1694, 728)), ('corner 44 m', 2, (165, 64, 216, 84))):
        print(w, 'day', con(d1['day', i], b), 'night', con(d1['night', i], b))


if __name__ == '__main__':
    if 'clip' in sys.argv:
        clip_(sys.argv[-1])
        sys.exit()
    page()
