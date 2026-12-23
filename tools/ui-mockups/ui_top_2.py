"""UI-TOP-2: feels-like and wind as one thing at the top centre, the Watcher's attention without a machine, and room for many states. Pictures only.
   python ui_top_2.py [check weather eyes together row screens grid]   -> reports/ui/ui-top-2/
   The ring (A) and the vane (D) are rendered in top_v01/. The approved screen comes from ui_grid_1 and Art's hud3, called and not changed."""
import os
import sys
import numpy as np
from PIL import Image, ImageDraw
import ui_top_1 as O
from ui_top_1 import U, F, L, T, WN, N, A3, WHITE, SC, NAMES, PW, LS, clip, cut, lay, nine, strip, say
import ui_state_1 as S1
from ui_state_1 import bez, shape, clock, OR

OUT = os.path.join(N.ROOT, 'reports/ui/ui-top-2')
os.makedirs(OUT, exist_ok=True)
N.OUT = O.OUT = OUT
HERE = os.path.dirname(os.path.abspath(__file__))
X0, CX, CY = 888, 960, 60                               # the ring: 144 wide over slots 5 and 6, its middle on the middle of the screen
ICE, AMBER = (226, 234, 240), (244, 176, 96)
RED = (238, 88, 70)
PEN = {}                                                # name -> samples for check()

# ---------------------------------------------------------------- the world behind: light effects go under the metal
_back, FX, DIM = L.back, [], [1.0]


def back(light, warm=.55):
    im = _back(light, warm).convert('RGB').copy()
    if DIM[0] < 1:
        im = Image.fromarray((np.asarray(im, float) * np.array([DIM[0], DIM[0] * 1.01, DIM[0] * 1.03])).clip(0, 255).astype('uint8'))
    for f in FX:
        f(im)
    return im


L.back = back


def glow(im, x, y, g, col=(246, 250, 255)):
    """light added to what is there. g = 0 to 1, may be larger"""
    h, w = g.shape
    x0, y0, x1, y1 = max(x, 0), max(y, 0), min(x + w, 1920), min(y + h, 1080)
    g = clip(g[y0 - y:y1 - y, x0 - x:x1 - x])[..., None]
    a = np.asarray(im.crop((x0, y0, x1, y1)).convert('RGB'), float)
    im.paste(Image.fromarray((a + (np.array(col, float) - a).clip(0) * g).clip(0, 255).astype('uint8')), (x0, y0))


# ---------------------------------------------------------------- part 1: the weather
_p = {}


def piece(im, n, x, y, light, k=1.0, pad=24):
    if n not in _p:
        a = np.asarray(Image.open(f'{HERE}/top_v01/png/{n}.png').convert('RGBA'), float)
        _p[n] = a[..., :3], a[..., 3] / 255
    c, a = _p[n]
    L.put(im, x - pad, y - pad, clip(c * np.array(F.DIMM[light]) * k / 255) * 255, a)


READ = []


def number(im, v, x, cy, px, light):
    n = len(T.LOG)
    T.words(im, x, cy, say(v), px, AMBER if v > 0 else WHITE, light, 'm', px > 40, name='feels')
    READ.extend(T.LOG[n:])


def ring(im, v, w, light):
    piece(im, 'ring', X0, 0, light)
    if w:
        piece(im, 'mark_%d_%d_%d' % w, X0, 0, light, 1.18 if light == 'dark' else 1)
    piece(im, 'glass_ring', X0, 0, light)
    number(im, v, CX + 1, CY + 1, 27, light)


def dish(im, v, w, light):
    piece(im, 'dish', X0, 0, light)
    if w:
        piece(im, 'vane_%d_%d_%d' % w, X0, 0, light, 1.18 if light == 'dark' else 1)
    number(im, v, CX + 1, 27.5, 31, light)


def ribbon(im, px, py, w, light, seed=4):
    """a torn strip of canvas on a pin, in real depth: from behind = it flies away from us, from the front = it comes at us"""
    k, n = 4, 60
    s = {0: 0, 1: .28, 2: .5, 3: .8, 4: 1.0}[w[1] if w and w[2] else 0]
    go = np.radians((w[0] if w else 0) + 180)
    fwd, side = np.cos(go), np.sin(go)
    LEN = 74
    r = np.random.default_rng(seed)
    P, Q_ = [], []
    x = y = z = 0.0
    for i in range(n + 1):
        t = i / n
        fall = np.radians(90 - 84 * s ** .8) + np.sin(t * 9 - 1) * .34 * s * (.3 + t) * (1.3 - s * .6)
        sway = np.sin(t * 7 + 1) * .45 * s
        dx, dz = side * np.cos(sway) - fwd * np.sin(sway), fwd * np.cos(sway) + side * np.sin(sway)
        P.append((x, y, z))
        hw = (6.4 if i else 4) * (1 if i < n - 8 else (n - i + 4) / 12)
        # the strip stands on its edge in the wind and turns a little, so it is never a line only
        tw = .5 + .5 * np.sin(t * 5)
        Q_.append((hw * (-dz * .55 * tw + (1 - s) * .9), hw * (.25 + .75 * s), hw * dx * .55 * tw))
        d = LEN / n
        x, y, z = x + dx * np.cos(fall) * d, y + np.sin(fall) * d, z + dz * np.cos(fall) * d
    W_, H_ = 220, 150
    cv = Image.new('RGBA', (W_ * k, H_ * k))
    D = ImageDraw.Draw(cv)

    def pr(a):
        q = 150 / (150 + a[2])
        return (W_ / 2 + a[0] * q) * k, (30 + (a[1] - 26) * q + 26 * 1) * k
    order = range(n) if fwd * s < 0 or s == 0 else range(n - 1, -1, -1)
    for i in order:
        a, b, u, v = np.array(P[i]), np.array(P[i + 1]), np.array(Q_[i]), np.array(Q_[i + 1])
        nrm = np.cross(b - a, u)
        nrm = nrm / (np.linalg.norm(nrm) + 1e-6)
        sh = .52 + .50 * abs(nrm @ np.array([-.45, -.55, -.70]))
        c = np.array((166, 158, 140)) * sh
        D.polygon([pr(a - u), pr(b - v), pr(b + v), pr(a + u)], fill=tuple(int(q) for q in c) + (255,))
        if i > n - 22 and i % 3 == 0:
            e = pr(b + v * (1 if r.random() < .5 else -1))
            D.line([e, (e[0] + r.normal(0, 14), e[1] + 14 + r.normal(0, 8))], fill=(140, 132, 114, 220), width=2)
    q = np.asarray(cv.resize((W_, H_), LS), float)
    al = q[..., 3] / 255
    f = (.74 + .34 * WN.cloud(W_, H_, 7, seed)) * (.92 + .16 * (np.add(*np.mgrid[0:H_, 0:W_]) % 2))
    st = clip((WN.cloud(W_, H_, 12, seed + 4) - .55) * 3)[..., None] * .5
    rgb = q[..., :3] * f[..., None] * (1 - st) + np.array([66, 50, 36]) * st
    ox, oy = px - W_ // 2, py - 30
    L.put(im, ox, oy, np.zeros((H_, W_, 3)) + 8, np.roll(L.blur(al, 1.8), (2, 1), (0, 1)) * .5)
    L.put(im, ox, oy, rgb * np.array(F.DIMM[light]) * 1.05, al)
    yy, xx = np.mgrid[0:12, 0:12]
    rr = np.hypot(xx - 5.5, yy - 5.5)
    L.put(im, px - 6, py - 6, np.zeros((12, 12, 3)) + np.array([120, 122, 122]) * np.array(F.DIMM[light]) * (1.3 - .1 * yy[..., None]), clip(4.6 - rr))


def pane(im, x, y, w, h, light):
    lay(im, nine(cut('gun_block', 148, 10, 136, 55), w + 4, h + 4, 14), x - 2, y - 2, light)


def cloth(im, v, w, light):
    lay(im, O.plate(144, 75, True), X0 - 24, -9, light)
    pane(im, X0 + 21, 6, 102, 42, light)
    number(im, v, CX + 1, 28, 32, light)
    ribbon(im, CX, 60, w, light)


def drift(im, v, w, light):
    """snow blows over the number's glass from the side the wind comes from, and stays lying at that side"""
    W_, H_, x0 = 198, 54, CX - 99
    lay(im, O.plate(222, 75, True), CX - 111 - 24, 0, light)
    pane(im, x0, 9, W_, H_, light)
    if w:
        a, s, on = w
        r = np.random.default_rng(12)
        k = 3
        cv = Image.new('L', (W_ * k, H_ * k))
        D = ImageDraw.Draw(cv)
        gx, gz = -np.sin(np.radians(a)), -np.cos(np.radians(a))              # where it goes: to the right, and away from us
        for _ in range(int({1: 34, 2: 50, 3: 80, 4: 190}[s] * (1 if on else .4))):
            x, y = r.uniform(0, W_), r.uniform(0, H_)
            ln = {1: 7, 2: 11, 3: 17, 4: 30}[s] * r.uniform(.5, 1.3)
            px, py = (x - W_ / 2) / 40, (y - H_ / 2) / 22
            dx, dy = gx * 1 + -gz * px * .35, .10 * abs(gx) - gz * .55 - gz * py * .45 * (gz < 0) + (r.normal(0, .06))
            m = np.hypot(dx, dy) + 1e-6
            dx, dy = dx / m, dy / m
            D.line([(x * k, y * k), ((x + dx * ln) * k, (y + dy * ln) * k)], fill=int(r.uniform(60, 220) * (1 if on else .5)), width=int(r.choice([2, 3, 5])))
        m = np.asarray(cv.resize((W_, H_), LS), float) / 255
        yy, xx = np.mgrid[0:H_, 0:W_].astype(float)
        dl = np.where(gx > 0, xx, W_ - xx) / max(abs(gx), .02)
        dv = np.where(gz > 0, H_ - yy, yy) / max(abs(gz), .02)
        e = np.minimum(dl, dv)
        c1, c2 = WN.cloud(W_, H_, 13, 31), WN.cloud(W_, H_, 3, 32, 2)
        bank = clip((s * 3.6 * (1 if on else .3) * (.5 + c1) - e) / 3) * (.6 + .5 * c2)
        q = np.minimum(np.minimum(xx, W_ - xx), np.minimum(yy, H_ - yy))
        L.put(im, x0, 9, np.zeros((H_, W_, 3)) + np.array((204, 216, 226)) * T.SMALLM[light], np.maximum(m * .8, bank) * clip((q - 2) / 2))
    number(im, v, CX + 1, 36.5, 38, light)


KIND = dict(A=ring, B=cloth, C=drift, D=dish)
HALF = dict(A=72, B=72, C=111, D=72)


def small(im, x, m, col, light, y=-3, q=45, px=29):
    """a small sign beside the weather: a tile of the same metal, 45 px"""
    lay(im, nine(cut('tile_a', 0, 0, 69, 69), q, q, 12), x, y, light)
    U.sign(im, shape(m, px, q, q, (q - px) / 2, (q - px) / 2 + 1), x, y, col, light, f'small {m}')


GLY = dict(fire=('flame', OR), roof=('roof', (222, 230, 238)), wet=('drop', (222, 230, 238)))


def weather(im, k, v, w, light, why=()):
    """why = the signs that explain the number. Left = makes him colder, right = makes him warmer"""
    KIND[k](im, v, w, light)
    l = [q for q in why if q == 'wet']
    r = [q for q in why if q != 'wet']
    for i, q in enumerate(l):
        small(im, CX - HALF[k] - 48 - i * 48, *GLY[q], light)
    for i, q in enumerate(r):
        small(im, CX + HALF[k] + 3 + i * 48, *GLY[q], light)
    return im


STEP = [('no wind', -8, None, ()), ('light wind,\nahead right', -10, (40, 1, 1), ()), ('strong,\nfrom the left', -18, (-90, 3, 1), ()), ('strong,\nfrom behind', -18, (180, 3, 1), ()),
        ('sheltered', -9, (-90, 1, 0), ('roof',)), ('blizzard', -34, (60, 4, 1), ()), ('by a fire', 6, (120, 1, 1), ('fire',)), ('wet', -16, (40, 1, 1), ('wet',))]


def clean(s, **k):
    k.setdefault('ts', [])
    return O.base(s, **k)


# ---------------------------------------------------------------- part 2: the Watcher's attention. All of it is light or frost, and it is drawn under the metal
def spokes(ang, seed, n=70):
    """uneven rays: how far the light reaches in each direction"""
    r = np.random.default_rng(seed)
    a = np.zeros_like(ang)
    for f in (3, 5, 9, 14, 23, 37, 61)[:7]:
        a += np.sin(ang * f + r.uniform(0, 6.3)) / f ** .35
    a = (a - a.min()) / (a.max() - a.min())
    return a


def field(w, h, cx, cy):
    y, x = np.mgrid[0:h, 0:w].astype(float)
    return x - cx, y - cy


def light_a(im, wd, sees, blind, side):
    """its own small light, under the weather"""
    x, y = field(520, 420, 260, 210)
    r = np.hypot(x, y)
    if blind:
        g = clip(1 - np.abs(r - 13) / 2.2) * .28 * WN.cloud(520, 420, 9, 3)
        glow(im, CX - 260, 171 - 210, g)
        return
    core = 2.6 + 6.5 * wd
    g = clip((core - r) / 1.6 + .5) * (1 if sees else .62) + np.exp(-(r / (core * 2.0)) ** 2) * (.62 if sees else .28) + np.exp(-r / (10 + 34 * wd)) * (.55 if sees else .22)
    if sees:
        s = spokes(np.arctan2(y, x), 5)
        g += np.exp(-r / (4 + 92 * wd * s ** 2.2)) * .75
        g += np.exp(-np.abs(y) / 1.6 - np.abs(x) / (150 * wd)) * .7              # the flat streak of a light that hits the eye
    glow(im, CX - 260, 171 - 210, g)


def light_b(im, wd, sees, blind, side):
    """white light spills in over the top edge"""
    if blind:
        return
    h = 460
    y, x = np.mgrid[0:h, 0:1920].astype(float)
    wide = 260 + 1150 * wd
    lane = np.exp(-(np.abs(x - CX) / wide) ** 2.4)
    n = WN.cloud(1920, 40, 90, 8)[20] * .6 + WN.cloud(1920, 40, 26, 9)[20] * .4  # shafts, wider as they fall
    xs = np.clip(CX + (x - CX) * (1 - y / 1500), 0, 1919).astype(int)
    sh = n[xs]
    deep = (14 + 190 * wd) * (.35 + 1.1 * sh)
    g = lane * np.exp(-y / deep) * (.95 if sees else .42)
    glow(im, 0, 0, g)


def light_c(im, wd, sees, blind, side):
    """a glint on the edge of the screen, on the Watcher's side. It opens into a slit"""
    H_, W_ = 30 + 170 * wd, 3 + 40 * wd ** 1.2
    h, w = 900, 420
    y, x = np.mgrid[0:h, 0:w].astype(float)
    y -= 450
    if blind:
        return
    e = W_ * np.sqrt(np.clip(1 - (np.abs(y) / H_) ** 1.5, 0, 1)) - x            # the lit slit: half an almond on the edge
    s = spokes(np.arctan2(y, x + 8), 9)
    v = .72 + .28 * s
    pup = clip((np.hypot(x * 1.0, y * .42) - W_ * .36) / 2.5) if wd > .3 else 1    # a dark middle
    g = clip(e / 1.4) * (np.abs(y) < H_) * v * pup * (1 if sees else .5)
    d = np.maximum(-e, 0) + np.maximum(np.abs(y) - H_, 0) * .5
    g = np.maximum(g, np.exp(-d / (6 + 26 * wd)) * (.6 if sees else .24) * clip(1.2 - e / 2.5))
    g += np.exp(-np.hypot(x, y * .75) / (40 + 130 * wd)) * (.42 if sees else .12)
    if sees:
        g += np.exp(-np.hypot(x, y) / (10 + 210 * wd * s ** 2)) * .3 * (e < 0)
    g = g * clip((w - x) / 200) * clip((450 - np.abs(y)) / 160)
    if side < 0:
        glow(im, 0, 430 - 450, g)
    else:
        glow(im, 1920 - w, 430 - 450, g[:, ::-1])


_f = {}


def ferns(wd):
    """frost needles that grow outwards from the two lids of an eye around the ring"""
    if wd in _f:
        return _f[wd]
    k, w, h = 2, 900, 330
    r = np.random.default_rng(21)
    cv = Image.new('L', (w * k, h * k))
    D = ImageDraw.Draw(cv)
    A, B = 150 + 170 * min(1, wd * 1.4), 72 + 34 * wd

    def fern(x, y, a, ln, deep):
        n = 5
        px, py = x, y
        for i in range(n):
            a2 = a + r.normal(0, .05)
            qx, qy = px + np.cos(a2) * ln / n, py + np.sin(a2) * ln / n
            D.line([(px * k, py * k), (qx * k, qy * k)], fill=int((235, 190, 150)[deep] * (1 - .55 * i / n)), width=(3, 2, 1)[deep])
            if deep < 2 and ln > 7:
                for sg in (-1, 1):
                    fern(qx, qy, a + sg * 1.0, ln * (.40 - .05 * i) * r.uniform(.6, 1.2), deep + 1)
            px, py = qx, qy
    cx, cy = w / 2, CY
    n = int(60 + 90 * wd)
    for i in range(n):
        t = r.uniform(-1, 1)
        x = cx + A * t
        yl = B * (1 - abs(t) ** 2.1)
        sg = 1 if r.random() < .72 else -1
        y = cy + sg * yl
        nx, ny = t * abs(t) * B / A * 1.6, sg
        fern(x, y, np.arctan2(ny, nx) + r.normal(0, .28), (12 + 62 * wd) * r.uniform(.45, 1.15) * (1.15 - .5 * abs(t)), 0)
    m = np.asarray(cv.resize((w, h), LS), float) / 255
    yy, xx = np.mgrid[0:h, 0:w].astype(float)
    t = (xx - cx) / A
    lid = np.where(np.abs(t) < 1, B * (1 - np.abs(np.clip(t, -1, 1)) ** 2.1), 0)
    d = np.abs(yy - cy) - lid + np.maximum(np.abs(t) - 1, 0) * A
    c1, c2 = WN.cloud(w, h, 20, 5), WN.cloud(w, h, 3, 6, 2)
    d = d + (c1 - .5) * 9 + (c2 - .5) * 5            # the lids are not a clean line
    bed = np.exp(-np.maximum(d, 0) / (5 + 22 * wd * c1)) * clip((d + 2.5) / 2.5) * (.35 + .6 * c2)
    inside = clip(-d / 3)
    _f[wd] = np.maximum(m * clip((d + 3) / 3), bed), inside, xx - cx, yy - cy
    return _f[wd]


def light_d(im, wd, sees, blind, side):
    """an eye forms in the frost on the glass. The ring is its middle"""
    f, inside, x, y = ferns(max(wd, .12))
    if blind:                                           # the flash melts it: only wet rests
        f = f * clip((WN.cloud(f.shape[1], f.shape[0], 30, 7) - .55) * 5) * .5
    r = np.hypot(x, y)
    if sees:
        s = spokes(np.arctan2(y, x), 3)
        g = inside * (np.exp(-np.maximum(r - 62, 0) / (30 + 120 * wd * s)) * .92)
        glow(im, CX - f.shape[1] // 2, 0, g)
    a = np.asarray(im.crop((CX - 450, 0, CX + 450, 330)), float)
    lum = 1.0 if sees else .72
    dark = L.lum(a).mean() < .05
    c = np.array((206, 220, 232)) * lum * ((.62 if not sees else .85) if dark else 1)
    al = f[..., None] * .92
    im.paste(Image.fromarray((a * (1 - al) + c * al).clip(0, 255).astype('uint8')), (CX - 450, 0))


HR = 82                                                 # the halo's radius


def light_e(im, wd, sees, blind, side):
    """the Watcher's halo: light stands behind the ring, and a thin circle closes around it. How far it has closed = the wanted level"""
    w, h = 900, 560
    x, y = field(w, h, 450, CY)
    r, an = np.hypot(x, y), np.abs(np.degrees(np.arctan2(x, y)))                # 0 = straight down, 180 = straight up
    n1 = WN.cloud(w, h, 16, 12)
    if blind:                                           # burnt out: some grey rests of the circle
        g = clip(1.6 - np.abs(r - HR)) * clip((n1 - .55) * 6) * .45
        if L.lum(np.asarray(im.crop((CX - 300, 0, CX - 200, 200)), float)).mean() > .2:
            L.put(im, CX - 450, 0, np.zeros((h, w, 3)) + (58, 60, 63), clip(g * 1.5))     # on a white sky the rests are dark
        else:
            glow(im, CX - 450, 0, g, (150, 156, 162))
        return
    s = spokes(np.arctan2(y, x), 7)
    top = 118                                           # above this angle the circle is off the screen: it is full when it gets there
    end = 12 + (top + 14 - 12) * wd
    k = clip((end - an) / 5)
    line = clip(1.5 + 1.3 * wd - np.abs(r - HR)) * k * (.86 + .3 * n1)
    soft = np.exp(-np.abs(r - HR) / (3 + 6 * wd)) * k * .45
    tip = np.exp(-np.hypot((an - end) * np.pi / 180 * HR, r - HR) / 4.5) * .8       # its two ends are the brightest
    if not sees and L.lum(np.asarray(im.crop((CX - 300, 0, CX - 200, 200)), float)).mean() > .2:      # a white sky: a thin shade beside the line
        L.put(im, CX - 450, 0, np.zeros((h, w, 3)) + (52, 55, 60), np.exp(-np.abs(r - HR) / 6) * k * .62)
        line = line * 1.6
    if sees:
        g = line + soft + tip
        g += np.exp(-np.maximum(r - 60, 0) / (5 + 24 * wd)) * .85
        g += np.exp(-np.maximum(r - 60, 0) / (6 + 125 * wd * s ** 2)) * .55 * wd ** .5
    else:
        g = line * .60 + soft * .4 + tip * .35 + np.exp(-np.maximum(r - 60, 0) / 7) * .22
    glow(im, CX - 450, 0, g * clip((450 - np.abs(x)) / 260) * clip((500 - y) / 200))


def over_e(im, wd, sees, blind):
    """a little of that light comes round the ring's rim"""
    if sees and not blind:
        x, y = field(240, 200, 120, CY)
        glow(im, CX - 120, 0, np.exp(-np.abs(np.hypot(x, y) - 62) / 3.2) * (.18 + .30 * wd))


EYE = dict(A=light_a, B=light_b, C=light_c, D=light_d, E=light_e)
ST = [('does not\nknow you', None, 0, 0), ('searching', .08, 0, 0), ('found you\n60', .60, 1, 0), ('wide awake\n100', 1.0, 1, 0), ('you hide,\nit falls: 35', .35, 0, 0), ('flash:\nblind 10 s', .5, 0, 1)]


def scene(s, eye, st, wk, v, w, why=(), row=None, side=-1, **k):
    """the whole screen: the world, the Watcher's light, the approved metal, the weather, the states"""
    FX.clear()
    DIM[0] = 1.0
    if eye and st[1] is not None:
        if st[2]:
            DIM[0] = .60 if s in ('day', 'dusk') else .72                   # decided: the world dims while the gaze is on him. The amount is mine
        FX.append(lambda im: EYE[eye](im, st[1], st[2], st[3], side))
    im = clean(s, **k)
    FX.clear()
    DIM[0] = 1.0
    if wk:
        weather(im, wk, v, w, SC[s], why)
        if eye == 'E' and st[1] is not None:
            over_e(im, st[1], st[2], st[3])
    if row:
        tiles(im, row, SC[s])
    return im


# ---------------------------------------------------------------- part 3: many states
poly = lambda *p: np.array(p, float)


def disc(x, y, r, n=30, a0=0, a1=360):
    t = np.radians(np.linspace(a0, a1, n))
    return np.stack([x + np.cos(t) * r, y + np.sin(t) * r], 1)


def bar_(x0, y0, x1, y1, w):
    d = np.array([x1 - x0, y1 - y0], float)
    u = np.array([-d[1], d[0]]) / np.hypot(*d) * w / 2
    return poly((x0, y0) + u, (x1, y1) + u, (x1, y1) - u, (x0, y0) - u)


def flake():
    o = []
    for a in range(0, 360, 60):
        u = np.array([np.cos(np.radians(a + 30)), np.sin(np.radians(a + 30))])
        o.append(bar_(50, 50, *(50 + u * 45), 7))
        for g in (-50, 50):
            v = np.array([np.cos(np.radians(a + 30 + g)), np.sin(np.radians(a + 30 + g))])
            o.append(bar_(*(50 + u * 24), *(50 + u * 24 + v * 17), 6))
    return o, []


def lungs():
    q = np.vstack([bez((44, 40), (40, 24), (30, 22), (24, 34)), bez((24, 34), (12, 56), (8, 74), (12, 90)), bez((12, 90), (28, 94), (44, 88), (44, 72)), [(44, 40)]])
    m = q * (-1, 1) + (100, 0)
    return [q, m, bar_(50, 4, 50, 34, 8), bar_(50, 30, 40, 46, 7), bar_(50, 30, 60, 46, 7)], []


def weight():
    return [poly((26, 38), (74, 38), (94, 94), (6, 94)), disc(50, 24, 18)], [disc(50, 24, 9), poly((36, 58), (64, 58), (50, 80))]


def can():
    return [poly((14, 50), (62, 50), (68, 92), (8, 92)), poly((54, 58), (92, 24), (96, 30), (66, 76)), poly((30, 50), (30, 38), (46, 38), (46, 50)),
            np.vstack([bez((90, 42), (94, 52), (98, 56), (98, 62)), bez((98, 62), (98, 72), (82, 72), (82, 62)), bez((82, 62), (82, 56), (86, 52), (90, 42))])], [poly((20, 60), (50, 60), (52, 68), (19, 68))]


def onfire():
    a, _ = S1.flame()
    man = np.vstack([disc(51, 56, 8.5)])
    body = np.vstack([bez((34, 97), (34, 76), (42, 69), (51, 69)), bez((51, 69), (60, 69), (68, 76), (68, 97))])
    return a, [man, body]


S1.SH.update(flake=flake(), lungs=lungs(), weight=weight(), can=can(), onfire=onfire())
PALE = (222, 230, 238)
#            name, sign, colour, seconds, how bad (2 = hurts him, 1 = holds him back, 0 = good), what it does
ALL = dict(burn=('Burning', 'onfire', RED, None, 2, 'You lose health. Lie in the snow'), frost=('Frostbite', 'flake', RED, None, 2, 'No warmth left. You lose health'),
           load=('Too heavy', 'weight', PALE, None, 1, 'Over 500. You are slow'), tired=('Out of breath', 'lungs', PALE, None, 1, 'No sprint until you have rested'),
           oil=('Oiled', 'can', PALE, 95, 1, 'A spark sets you on fire'), wet=('Wet', 'drop', PALE, None, 1, 'You cool down faster'), inj=('Injector', 'tube', PALE, 9, 1, 'Wait for the next one'),
           want=('Wanted', 'eye', PALE, None, 1, 'The Watcher knows you'),
           fed=('Fed hot', 'fed_hot', OR, 72, 0, '+4 degrees. You recover faster'), fire=('Heated', 'flame', OR, None, 0, 'A fire warms you. You heal faster'), roof=('Sheltered', 'roof', PALE, None, 0, 'Less wind. You cool down slower'))
S1.SH['eye'] = [np.vstack([bez((3, 50), (28, 14), (72, 14), (97, 50)), bez((97, 50), (72, 86), (28, 86), (3, 50))])], [np.vstack([bez((14, 50), (34, 24), (66, 24), (86, 50)), bez((86, 50), (66, 76), (34, 76), (14, 50))])]
_h = S1.SH['eye'][1][0]
S1.SH['eye'] = (S1.SH['eye'][0], [np.vstack([_h, _h[:1], disc(50, 50, 13, 30, 180, -180), _h[:1]])])
RANK = list(ALL)
ROWS, PER = (930, 819), 6                               # two lines, six in each: the row ends at x 444, like the open list


def tab(im, x, y, sec, light):
    A3.whole(im, 'clock_tab', x, y, light)
    n = len(T.LOG)
    T.words(im, x + 34.5, y + 15, clock(sec), 20, WHITE, light, 'm', False, name='state clock')
    READ.extend(T.LOG[n:])


def tile(im, x, y, q, light, i=0):
    n, m, col, sec, bad, _ = ALL[q]
    if x < 225 and y == 930:
        A3.whole(im, ('tile_a', 'tile_b', 'tile_c')[i % 3], x, y, light)
    else:                                               # nothing under it: no feet
        lay(im, cut(('tile_a', 'tile_b', 'tile_c')[i % 3], -10, -10, 89, 79), x - 10, y - 10, light)
    px = 40 if bad else 42
    U.sign(im, shape(m, px, 69, 69, 34.5 - px / 2, 34.5 - px / 2 + (3 if bad else 0)), x, y, col, light, f'st {q}')
    if bad:                                             # the mark: a painted bar on the top rim of the well, with a tooth in the middle
        w, h = 57, 12
        yy, xx = np.mgrid[0:h, 0:w]
        b = np.maximum(clip(5 - yy), clip(5 + 5.5 - np.abs(xx - 28) - yy + 0.0) * (yy < 10)) if bad == 2 else clip(3 - yy) * 1.0
        b = b * clip((WN.cloud(w, h, 4, 60 + i, 2) - .14) * 9)
        L.put(im, x + 6, y + 6, np.zeros((h, w, 3)) + np.array(RED if bad == 2 else (206, 214, 220)) * T.SMALLM[light], b * .94)
    if sec:
        tab(im, x, y - 36, sec, light)


def tiles(im, names, light, clocks=True):
    for i, q in enumerate(sorted(names, key=RANK.index)):
        tile(im, i % PER * 75, ROWS[i // PER], q, light, i)
    return im


def openlist(im, names, light):
    """the open pack's list with more than three: it grows upwards, 75 px for each state"""
    names = sorted(names, key=RANK.index)
    n = len(names)
    g = lambda a, b: cut('list_panel', -24, a, 492, b - a)
    q = np.vstack([g(-24, 75)] + [g(75, 150)] * (n - 2) + [g(150, 249)])
    top = 999 - 75 * n
    v = np.minimum(np.minimum(*[np.arange(89) - 0, 88 - np.arange(89)])[None], np.minimum(np.arange(33), 32 - np.arange(33))[:, None])
    v = clip(v / 3.0)[..., None]
    has, no = cut('list_panel', 350, 8, 89, 33), cut('list_panel', 350, 83, 89, 33)
    for i, k in enumerate(names):                       # the small window is only there where there is a time
        if (i == 0) != bool(ALL[k][3]):
            b = q[24 + i * 75 + 8:24 + i * 75 + 41, 374:463]
            b[:] = b * (1 - v) + (has if ALL[k][3] else no) * v
    lay(im, q, -24, top - 24, light)
    for i, k in enumerate(names):
        nm, m, col, sec, bad, what = ALL[k]
        y = top + 6 + i * 75
        U.sign(im, shape(m, 42, 69, 69, 13, 13), 3, y, col, light, f'list {k}')
        if bad:
            L.put(im, 6, y + 8, np.zeros((53, 5, 3)) + np.array(RED if bad == 2 else (206, 214, 220)) * T.SMALLM[light], .9 * clip((WN.cloud(5, 53, 4, i, 2) - .14) * 9))
        U.text(im, 'state name', nm, WHITE, light, dy=y - 780)
        U.text(im, 'state line', what, WHITE, light, dy=y - 780)
        if sec:
            U.text(im, 'list clock', clock(sec), WHITE, light, f'list clock {k}', dy=y - 780, glass=True)
    return im


# ---------------------------------------------------------------- the sheets
BG = (20, 22, 25)


def stack(ims, gap=8, w=PW):
    o = Image.new('RGB', (w, sum(i.height for i in ims) + gap * (len(ims) - 1)), BG)
    y = 0
    for i in ims:
        o.paste(i, ((w - i.width) // 2, y))
        y += i.height + gap
    return o


def eight(k, s='day', wd=266, h=150):
    b = clean(s)
    q = [weather(b.copy(), k, v, w, SC[s], why).crop((CX - wd // 2 + o, 0, CX + wd // 2 + o, h)) for _, v, w, why in STEP for o in [(0 if k != 'C' or not why else -31 if 'wet' in why else 31)]]
    nm = [t[0] for t in STEP]
    return stack([strip(q[:4], nm[:4], 5), strip(q[4:], nm[4:], 5)])


def zoom(k, s, i, j):
    q = []
    for t in (STEP[i], STEP[j]):
        a = weather(clean(s), k, t[1], t[2], SC[s], t[3])
        q.append(a.crop((CX - 135, 0, CX + 135, 141)).resize((535, 279), LS))
    return strip(q, None, 10)


def fourlights(k):
    q = []
    for s, i in (('day', 1), ('dusk', 2), ('night', 3), ('nbliz', 5)):
        t = STEP[i]
        q.append(weather(clean(s), k, t[1], t[2], SC[s], t[3]).crop((CX - 133, 0, CX + 133, 144)))
    return strip(q, ['white day', 'dusk', 'night', 'night blizzard'], 5)


def weathers():
    rows = [('Cons of all four', U.B.NO(), ['They stand in the sky, where the Watcher\'s light will be.', 'The direction turns with the camera, so the mark moves each time he looks around.', 'Pictures cannot show the movement, and movement helps B and C the most.']),
            ('What they all show', U.B.NO(), ['The number: how cold it feels. Amber when he gains warmth.', 'Where the wind comes from, seen from where he looks. Up = ahead of him.', 'How strong it is.', 'Small signs beside it say why: left = colder, right = warmer.'])]
    for k, head, ls in (('A', 'A  A ring around the number   (my pick)', ['- He must learn that the bottom of the ring is behind him.', '- It is round and dark, 144 x 123 px: the heaviest piece in the sky with D.', '+ The only one where ahead, behind, left and right are equally clear.', '+ The tooth is the side the wind comes from. More blocks = stronger. In shelter the tooth goes grey.', '+ To find the lee side: put a wall on the side of the tooth.']),
                        ('B', 'B  A strip of cloth under the number', ['- From behind it flies away from him and nearly vanishes. That is just when he needs it.', '- It never stands still, so it pulls the eye all the time.', '+ Everybody knows it. It is the least like an instrument.']),
                        ('C', 'C  Snow blows over the number', ['- The weakest for direction. From behind reads as "snow", not as "behind".', '- In a blizzard the snow works against the number.', '- 222 px wide, the widest.', '+ The most mood. The snow stays lying on the side of the wind.']),
                        ('D', 'D  A wind arrow in a dish   (my own)', ['- It points to where the wind goes. Some will read it the wrong way round.', '- From ahead and from behind it is short, because the dish lies flat.', '+ It lies like the ground, so he can walk where it points: that is the lee side.'])):
        rows += [(head, eight(k), []), (k + ', twice as large', zoom(k, 'day', 2, 5), ls), (k + ' in four lights, true size', fourlights(k), [])]
    N.sheet('1_weather_four_ways', 'Feels-like and wind in one piece, top centre', 'Pictures only. The small pictures are true size. A and D are modelled and rendered by me with Art\'s metal and light. B and C are drawn on Art\'s metal.', rows, [])


EB = dict(A=(700, 0, 1220, 300), B=(420, 0, 1500, 330), C=(0, 180, 520, 700), D=(600, 0, 1320, 260), E=(700, 0, 1220, 300))


def eyerow(k, s):
    q = []
    x0, y0, x1, y1 = EB[k]
    w = 348
    for t in ST:
        q.append(scene(s, k, t, 'A', -12, (40, 1, 1)).crop((x0, y0, x1, y1)).resize((w, int((y1 - y0) * w / (x1 - x0))), LS))
    nm = [t[0] for t in ST]
    return stack([strip(q[:3], nm[:3], 8), strip(q[3:], nm[3:], 8)])


def eyes():
    rows = [('Cons of all five', U.B.NO(), ['They tell what the beam, the sound and the machines already tell.', 'White light on a white day is weak. It works because the world dims while the gaze is on him, as decided.', 'All of them pull the look away from the machines.']),
            ('How to read them', U.B.NO(), ['Bright, with rays = its beam is on you, and wanted rises.', 'Dull, no rays = it has lost you, and wanted falls.', 'Nothing = it does not know you, or you are free.'])]
    for k, head, ls in (('E', '5  The halo   (my pick, my own idea)', ['- It shows him the Watcher\'s halo long before he has seen the Watcher.', '- Only fits a round weather piece: A.', '- Two rings close together. The inner one is wind, the outer one is the Watcher.', '+ The circle closes from below. How far it is closed = the wanted level, so 60 and 100 differ clearly.', '+ One place to look, and no extra room when nothing hunts him.']),
                        ('A', '1  Its own small light', ['- It takes the place under the weather, 170 px down, where he aims at far things.', '- The level is hard to read: 60 and 100 are "bright" and "brighter".', '+ The most honest: it is what the Watcher really looks like from far away.']),
                        ('B', '2  Light over the top edge', ['- Reads as weather or as a bright sky, most of all by day.', '- No level, only a feeling. When it falls it is nearly gone.', '+ No sign at all. The strongest mood at night.']),
                        ('C', '3  A slit on the side where it stands', ['- When it stands behind him there is no good place: the bottom is full of metal.', '- He must look at the edge of the screen, away from the fight.', '+ The only one that says which way to break its sight.']),
                        ('D', '4  An eye in the frost', ['- Frost already means cold on this screen. Now it would mean two things.', '- The slowest to change, and it covers the most sky.', '- By day it cannot be seen until it has found you.', '+ The most uncanny. Nobody put it there.'])):
        rows += [(head, eyerow(k, 'day'), []), (head[0] + ' at night', eyerow(k, 'night'), ls)]
    N.sheet('2_eye_five_ways', 'The Watcher\'s attention, without a machine', 'Pictures only. Light and frost are drawn by me. The world dims while the gaze is on him: decided, but the amount is my guess. Drawn with weather A.', rows, [])


def together():
    f = ST[2]
    pic = lambda e, w, y1=330, s='dusk': scene(s, e, f, w, -18, (-90, 3, 1), ('roof',) if False else ()).crop((420, 0, 1500, y1))
    rows = [('Around it: halo 5 on weather A   (my pick)', pic('E', 'A'), ['One place. It needs no room of its own.']),
            ('Under it: light 1, with weather A', pic('A', 'A'), ['Two things, one above the other. Works with every weather piece.']),
            ('Behind it: light 2, with weather A', pic('B', 'A'), ['The metal stands dark in front of the light. Works with every weather piece.']),
            ('Apart: slit 3', scene('dusk', 'C', f, 'A', -18, (-90, 3, 1)).resize((PW, 607), LS), ['The weather in the middle, the Watcher at the edge. Here it stands to his left.']),
            ('Around it: frost 4', pic('D', 'A'), ['The ring becomes the middle of the eye.']),
            ('Light 1 with weather B, the cloth', pic('A', 'B'), ['The light must go lower, or the cloth flies in front of it.'])]
    N.sheet('3_eye_and_weather_together', 'How the eye and the weather sit together', 'Dusk, found at 60, strong wind from the left. True size, except the whole screen.', rows, [])


TEN = ['burn', 'frost', 'load', 'tired', 'oil', 'wet', 'inj', 'fed', 'fire', 'roof']
SIX = ['load', 'tired', 'oil', 'wet', 'fed', 'fire']
THREE = ['oil', 'fed', 'fire']
OFF = ('wet', 'fire', 'roof', 'inj', 'want')            # these have a better place


def corner(im, y=770):
    return im.crop((0, y, 620, 1080)).resize((PW, int((1080 - y) * PW / 620)), LS)


def split(names, s='day', v=-12, w=(40, 1, 1)):
    im = clean(s, wait=9 if 'inj' in names else None)
    weather(im, 'A', v, w, SC[s], [q for q in ('wet', 'fire', 'roof') if q in names])
    return tiles(im, [q for q in names if q not in OFF], SC[s])


def legend():
    o = Image.new('RGB', (PW, 660), BG)
    d = ImageDraw.Draw(o)
    im = Image.new('RGB', (1920, 1080), (120, 125, 130))
    where = dict(wet='weather', fire='weather', roof='weather', inj='injector', want='the eye')
    for i, q in enumerate(RANK):
        x, y = 60 + i % 4 * 260, 20 + i // 4 * 215
        im2 = Image.new('RGB', (89, 89), (120, 125, 130))
        t = list(ALL[q])
        lay(im2, cut('tile_a', -10, -10, 89, 79), 0, 0, 'day')
        big = Image.new('RGB', (200, 300), (120, 125, 130))
        s = ALL[q]
        ALL[q] = s[:3] + (None,) + s[4:]
        tile(big, 60, 120, q, 'day', i)
        ALL[q] = s
        o.paste(big.crop((50, 110, 139, 199)).resize((134, 134), LS), (x, y))
        d.text((x + 67, y + 152), s[0], font=N.F(26), fill=(230, 234, 238), anchor='mm')
        d.text((x + 67, y + 182), where.get(q, 'row'), font=N.F(24, False), fill=(168, 174, 182), anchor='mm')
    return o


def row():
    al = lambda n: corner(tiles(clean('day'), n, 'day'))
    rows = [('Cons first', U.B.NO(), ['"Heated" and "sheltered" leave the approved row, and "fed" loses its fixed place at the left end. That needs your yes.', 'With bad ones first, the good ones move to the right each time something goes wrong.', 'Twelve small signs must be learned. Only the open pack has the names.']),
            ('Every sign, and where it lives', legend(), ['Red bar with a tooth = it hurts you now. White bar = it holds you back. No bar = good.', 'Hot meal and fed are one sign: he is only ever one of the two.', 'The oil time, and what oil does, are my guess.']),
            ('My layout: 3 states', corner(split(THREE)), ['"Heated" stands at the top, beside the number.']),
            ('My layout: 6 states', corner(split(SIX)), ['"Wet" and "heated" stand at the top. Four stay here.']),
            ('My layout: 10 states', corner(split(TEN)), ['Six is the most that can ever be here. So there is never a second line.']),
            ('The other four of the ten', split(TEN).crop((420, 0, 1500, 150)), ['Three explain the number. The injector already has its own clock at the right.']),
            ('All in one row: 3 states', al(THREE), []),
            ('All in one row: 6 states', al(SIX), ['Six fill the line. It ends at 444 px, like the open list.']),
            ('All in one row: 10 states', al(TEN), ['The seventh starts a second line above. The clocks stand between the lines.', 'It becomes a wall of signs, and the worst one is no longer easy to find.']),
            ('At the item bar', al(TEN + ['want']).crop((0, 140, PW, 540)), ['The row stops 138 px before the item bar and never goes over it.', 'Six also fits on a 16:10 screen. Seven does not.']),
            ('The full list in the open pack', scene('day', None, ST[0], 'A', -12, (40, 1, 1), ('fire', 'roof'), kind='pack') and packlist(), ['The list grows upwards, 75 px for each state. With ten it is 750 px high.', 'All states are here with name and time, also the ones that live at the top.'])]
    N.sheet('4_states_3_6_10', 'Room for twelve states', 'Pictures only. The corner is 1.7 times larger than on the screen.', rows, [])


def packlist():
    im = clean('day', kind='pack', ts=[])
    weather(im, 'A', -12, (40, 1, 1), 'day', ('wet', 'fire', 'roof'))
    openlist(im, TEN, 'day')
    return im.crop((0, 220, 1360, 1080)).resize((PW, 683), LS)


SHOTS = [('day', 'white_day', ST[1], -8, (40, 1, 1), ('fire',), ['fed'], 'searching, by a fire'), ('dusk', 'dusk', ST[2], -18, (-90, 3, 1), (), ['oil', 'fed'], 'found at 60, strong wind from the left'),
         ('night', 'night', ST[3], -18, (180, 3, 1), ('wet',), ['load', 'tired', 'oil', 'fed'], 'wanted 100, wet, wind from behind'), ('nbliz', 'night_blizzard', ST[4], -34, (60, 4, 1), (), ['frost', 'tired', 'fed'], 'hiding, it falls: 35')]


STILL = 'Mock-up. The world under the UI is an old grey-box still with the old body'
FORCED = dict(day=STILL + '.\nThe UI is drawn on it.', night=STILL + '.\nThe UI is drawn on it.',
              dusk=STILL + ',\ndarkened by hand to look like dusk. The UI is drawn on it.', nbliz=STILL + ',\ndarkened by hand, with drawn snow. The UI is drawn on it.')


def forced(im, s):
    """what is not real is written on the still itself, in the empty part of the sky"""
    d = ImageDraw.Draw(im, 'RGBA')
    b = d.multiline_textbbox((24, 24), FORCED[s], font=N.F(22))
    d.rectangle([b[0] - 10, b[1] - 8, b[2] + 10, b[3] + 8], fill=(14, 15, 18, 215))
    d.multiline_text((24, 24), FORCED[s], font=N.F(22), fill=(226, 230, 234))


def stamina(im, x, y, v, light):
    """the approved glass by his hands (option B), Art's own pieces. x = the middle of the glass, y = its upper end"""
    A3.whole(im, 'stamina_hand', x - 10, y - 10, light)
    A3.liquid(im, 'liquid_hand' + '_low' * (v < .25), x - 4.8, y, light, v, 138, True)
    A3.whole(im, 'glass_hand', x - 7, y, light)


def screens():
    rows = []
    for i, (s, f, st, v, w, why, r, t) in enumerate(SHOTS):
        im = scene(s, 'E', st, 'A', v, w, why, r)
        if 'tired' in r:                                # out of breath: the approved stamina glass is nearly empty
            stamina(im, *((948, 690) if s == 'night' else (948, 660)), .10, SC[s])
        crop = im.copy()
        forced(im, s)
        im.save(f'{OUT}/screen_{i + 1}_{f}.png')
        rows += [(f'{NAMES[s]}: {t}', im.resize((PW, 607), LS), []), ('The top, true size', crop.crop((420, 0, 1500, 250)), []), ('The corner, true size', crop.crop((0, 885, 1080, 1080)), [])]
    N.sheet('5_my_pick_in_four_lights', 'My pick on the whole screen, in four lights', 'Weather A, halo 5, and the short row. The approved parts are not changed. The world is old grey-box stills with the old body. Dusk and the night blizzard are darkened by hand.', rows, [])


def grid():
    im = scene('day', 'E', ST[2], 'A', -18, (-90, 3, 1), ('wet', 'fire', 'roof'), ['burn', 'frost', 'load', 'tired', 'oil', 'fed'])
    im = Image.blend(im, Image.new('RGB', im.size, (18, 20, 24)), .28)
    d = ImageDraw.Draw(im, 'RGBA')
    for x in [i * 75 for i in range(6)] + [588 + i * 75 for i in range(10)]:
        d.rectangle([x, 930 if x < 500 else 1005, x + 68, 1079], fill=(*U.CY, 26), outline=(*U.CY, 130))
    for x in (888, 963):
        d.rectangle([x, 0, x + 68, 1079], outline=(*U.CY, 90))
    d.line([(960, 0), (960, 1080)], fill=(*U.MG, 255), width=2)
    for y in (42, 123, 819, 930, 1005):
        d.line([(0, y), (1920, y)], fill=(*U.MG, 255), width=2)
        d.rectangle([1500, y - 14, 1570, y + 14], fill=(12, 13, 16, 235))
        d.text((1535, y), str(y), font=N.F(22), fill=U.MG, anchor='mm')
    im.save(OUT + '/6_grid_lines.png')
    N.sheet('6_grid', 'Where they stand', 'The same columns and lines as the approved screen.', [
        ('The whole screen', im.resize((PW, 607), LS), ['The ring is 144 wide and 123 high. Its middle is the middle of the screen, over slots 5 and 6. It hangs from the top edge.', 'The small signs are 45 wide and 42 high, 3 px apart, also on the top edge.', 'The state row stays on 930. A second line, if you ever want one, stands on 819.']),
        ('The top, true size', im.crop((420, 0, 1500, 200)), []), ('The corner, true size', im.crop((0, 780, 1080, 1080)), [])], [])


def check():
    worst = {}
    put = lambda k, v, *a: worst.setdefault(k, []).append((round(float(v), 2),) + a)
    lum = lambda im, b: L.lum(np.asarray(im.crop(b), float))
    con = lambda a, b: (max(a, b) + .05) / (min(a, b) + .05)
    for s in SC:
        for k in KIND:
            for t in STEP:
                del READ[:]
                im = weather(clean(s), k, t[1], t[2], SC[s], t[3])
                for n, m, x, y in READ:
                    put(('number', k), U.ratio(im, m, x, y), s, t[0].replace('\n', ' '))
        im = weather(clean(s), 'A', -18, (-90, 3, 1), SC[s])
        g = lum(im, (X0, 0, X0 + 144, 126))
        put(('ring: tooth against its groove', ''), con(np.median(g[57:63, 17:27]), np.median(g[57:63, 118:128])), s)
        im = weather(clean(s), 'A', -9, (-90, 1, 0), SC[s])
        g = lum(im, (X0, 0, X0 + 144, 126))
        put(('ring: grey tooth in shelter', ''), con(np.median(g[57:63, 17:27]), np.median(g[57:63, 118:128])), s)
        for st in ST[2:5]:
            im = scene(s, 'E', st, 'A', -18, (-90, 3, 1))
            g = lum(im, (CX - 160, 0, CX + 160, 200))
            put(('halo against the world', st[0].replace('\n', ' ')), con(g[CY + HR - 1:CY + HR + 2, 150:170].max(0).mean(), np.median(lum(im, (CX - 420, 60, CX - 300, 160)))), s)
        del READ[:]
        n0 = len(T.LOG)
        im = tiles(clean(s), TEN, SC[s])
        for n, m, x, y in READ:
            put(('state clock', ''), U.ratio(im, m, x, y), s)
        for n, m, x, y in T.LOG[n0:]:
            if n == '' and hasattr(m, 'shape'):
                pass
        for i, q in enumerate(sorted(TEN, key=RANK.index)):
            g = lum(im, (i % PER * 75 + 6, ROWS[i // PER] + 18, i % PER * 75 + 63, ROWS[i // PER] + 63))
            put(('state sign', q), con(np.percentile(g, 97), np.percentile(g, 20)), s)
    assert not [1 for k in RANK if 81 + U.ImageFont.truetype(U.S.B612, 80).getlength(ALL[k][5]) / 4 > 438], 'a line in the list is too long'
    for k, v in worst.items():
        print(k, min(v), flush=True)


if __name__ == '__main__':
    for f in (sys.argv[1:] or ['check', 'weathers', 'eyes', 'together', 'row', 'screens', 'grid']):
        globals()[f]()
