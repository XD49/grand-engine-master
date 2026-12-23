"""UI-TOP-1: the Watcher's eye at the top, and the feels-like number with the wind. Pictures only. Nothing approved is changed.
   python ui_top_1.py   -> reports/ui/ui-top-1/   (metal and glass are cut from Art's rendered pieces; the eye, the crystals and the cloth are drawn here)"""
import os
import sys
import numpy as np
from PIL import Image, ImageDraw
import ui_grid_1 as U
from ui_grid_1 import F, L, T, WN, N, WHITE, AMB
sys.path.insert(0, os.path.join(N.ROOT, 'ArtSource/UI/Hud3D/v03'))
import hud3 as A3

OUT = os.path.join(N.ROOT, 'reports/ui/ui-top-1')
os.makedirs(OUT, exist_ok=True)
COLD, ORANGE, PALE = (150, 182, 205), (244, 132, 44), (228, 236, 242)
EX, EW, EH = 888, 144, 75                               # the eye: over slots 5 and 6, its middle is x 960
FX = 300                                                # next to the life block: free in every state of the screen
clip = lambda v: np.clip(v, 0, 1)

# ---------------------------------------------------------------- the four lights: (scene, light of the metal)
SC = {'day': 'day', 'dusk': 'dark', 'night': 'dark', 'nbliz': 'dark'}
NAMES = {'day': 'White day', 'dusk': 'Dusk', 'night': 'Night', 'nbliz': 'Night blizzard'}
_back, now = L.back, ['day']


def back(light, warm=.55):
    s = now[0]
    if s in ('day', 'night'):
        return _back(SC[s], warm)
    a = np.asarray(_back('day' if s == 'dusk' else 'bliz', warm).convert('RGB'), float) / 255
    y = np.linspace(0, 1, 1080)[:, None, None]
    if s == 'dusk':                                     # my own darkening of the day still
        a = a ** 1.25 * (np.array([.36, .40, .50]) * (1 - y) + np.array([.31, .36, .46]) * y) + np.array([.05, .03, .02]) * np.exp(-((y - .30) / .12) ** 2)
    else:                                               # and of the blizzard still
        a = clip(a - .28) * np.array([.30, .34, .40]) + np.array([.02, .025, .03])
    return Image.fromarray((clip(a) * 255).astype('uint8'))


L.back = back


def base(s, **k):
    now[0] = s
    q = dict(hp=.8, warm=.55, n=32, spare=3, wait=None, inj=2)
    q.update(k)
    return U.screen(SC[s], q.pop('kind', 'aim'), q.pop('hp'), q.pop('warm'), **q)


# ---------------------------------------------------------------- pieces cut from Art's rendered metal
def cut(name, x, y, w, h):
    c, a = A3.sprite(name)
    p = A3.PAD[name]
    return np.dstack([c, a])[p + y:p + y + h, p + x:p + x + w].copy()


def lay(im, p, x, y, light, k=1.0):
    L.put(im, x, y, p[..., :3] * np.array(F.DIMM[light]) * k, p[..., 3])


def plate(w, h, top=False):
    """a worn plate from the state list: w wide. top = hangs from the top of the screen, else stands on its lower edge"""
    y0, hh = (150 + 6, 69 + 24) if top else (-24, h + 24)

    def strip(y, m, seed):                              # the panel has no left edge (it stands on the screen's edge), so its right edge is turned round
        r = cut('list_panel', 444 - 12, y, 36, m)
        n = w - 24
        x = {0: 70, 1: 170, 2: 20}[seed]
        return np.hstack([r[:, ::-1], cut('list_panel', x, y, n, m), r])
    if h > 75 and not top:                              # tall: the panel's own rows, without the bars between them
        q, i = strip(-24, 99, 0), 0
        while q.shape[0] < h + 24:
            i += 1
            q = np.vstack([q[:-4], strip(160, 60, 1 + i % 2)])
        return q[:h + 24]
    return strip(y0, hh, 1 if top else 0)


def nine(p, w, h, c):
    """a smaller or wider piece with the same corners"""
    H, W = p.shape[:2]
    xs = np.r_[np.arange(c), np.linspace(c, W - c - 1, w - 2 * c).round().astype(int), np.arange(W - c, W)]
    ys = np.r_[np.arange(c), np.linspace(c, H - c - 1, h - 2 * c).round().astype(int), np.arange(H - c, H)]
    return p[ys][:, xs]


def steeltex(w, h, seed=0):
    q = cut('list_panel', 90, 160, 330, 58)[..., :3]
    q = np.vstack([q, q[::-1], q])
    r = np.random.default_rng(seed)
    x, y = r.integers(0, 330 - min(w, 329)), r.integers(0, max(1, 174 - h))
    return q[y:y + h, x:x + w]


# ---------------------------------------------------------------- part 1: the eye
SS = 4


def down(a):
    h, w = a.shape[0] // SS, a.shape[1] // SS
    return a.reshape(h, SS, w, SS, -1).mean((1, 3))


def up(a):
    return a.repeat(SS, 0).repeat(SS, 1)


HWX, HHY = 60, 29.5                                     # half width and half height of the eye's opening


def eye(kind, wide, sees, look=0.0, col=PALE, blind=False):
    """wide = the wanted level, 0 to 1. sees = is its light on him now. Returns rgba, 144 x 75, and the light that spills"""
    w, h = EW * SS, EH * SS
    yy, xx = np.mgrid[0:h, 0:w].astype(float)
    x, y = (xx + .5) / SS - 72, (yy + .5) / SS - 35
    tx = up(steeltex(EW, EH, 3))
    col = np.array(col, float)
    lit = 0 if blind else (1.0 if sees else .46)
    a = np.zeros((h, w))
    c = np.zeros((h, w, 3))
    grain = up(WN.cloud(EW, EH, 14, 5)[..., None])[..., 0]
    fine = up(WN.cloud(EW, EH, 3, 8, 2)[..., None])[..., 0]
    if kind == 'A':
        R = 30.0
        r, d0 = np.hypot(x, y), 0
        e = R - r
        inside = e > 0
        ex, ey = x, y
    else:
        t = np.clip(np.abs(x) / HWX, 0, 1)
        hx = HHY * (1 - t ** 2.0) ** .92
        e = np.where(np.abs(x) < HWX, (hx - np.abs(y)) / np.sqrt(1 + (2 * HHY * t / HWX) ** 2), -9)
        inside = e > 0
        ex, ey = x - look * 20, y
    er = np.hypot(ex, ey)
    # what lies behind the lid: old glass, a ring, a dark middle
    g = np.array([9, 13, 17]) + np.zeros((h, w, 3))
    ang = np.arctan2(ey, ex)
    streak = .80 + .20 * np.sin(ang * 23 + 3 * np.sin(ang * 5)) * clip((er - 8) / 8)
    pr = 7.0 if sees else 9.5
    ring = clip(1 - np.abs(er - 21) / 1.5) * .55
    glow = np.exp(-(er / (19 if sees else 24)) ** 2) * 1.0 + .30
    v = glow * streak * (.86 + .24 * grain) - ring
    if not blind:
        v = v * clip((er - pr) / 1.6 + .04)
        g = g + clip(v)[..., None] * col * lit
    else:                                               # burnt out: no light, no middle, a grey stain where the flash was
        g = g + (np.exp(-(er / 24) ** 2) * (.45 + .5 * grain) * (.7 + .5 * fine))[..., None] * np.array([92, 96, 98])
    g += (clip(1 - np.hypot((x + 14) / 13, (y + 15) / 4.5)) * .5)[..., None] * 90           # the sky on the glass
    wd = clip(wide)
    if kind == 'A':                                     # eight blades, each lies over the next
        n, d = 8, R * .97 * wd
        turn = .9 * (1 - wd)
        s = np.stack([np.cos(k * 2 * np.pi / n + turn) * x + np.sin(k * 2 * np.pi / n + turn) * y - d for k in range(n)])
        cov = s > 0
        first = cov & ~np.roll(cov, 1, 0)
        k = first.argmax(0)
        lid = cov.any(0)
        s0 = np.take_along_axis(s, k[None], 0)[0]
        sp = np.take_along_axis(np.roll(s, 1, 0), k[None], 0)[0]       # how far under the blade before it
        sh = .78 + .30 * np.cos(k * 2 * np.pi / n + turn + 2.2)
        sh = sh * (.52 + .48 * clip(-sp / 5)) + clip(1 - s0 / 1.0) * .55
        near = np.where(lid, 0, -s.max(0))
    else:
        q = np.abs(y) / np.maximum(hx, 1e-3)
        lid = q > wd * (.995 if wd < .99 else 1.2)
        s = (q - wd) * hx                               # px from the lid's edge
        b = 9.0
        k = np.floor(s / b)
        f = s / b - k
        uplid = y < 0
        sh = np.where(uplid, .92, .66) * (1.05 - .12 * k) * (.62 + .38 * clip((1 - f) * 4)) + clip(1 - f * b / 1.2) * np.where(uplid, .75, .95)
        near = np.where(lid, 0, (wd - q) * hx)
        # rivets along each blade
        for rx in (-30, 0, 30):
            sh += (np.hypot(x - rx, (f - .5) * b) < 1.3) * .28 - (np.hypot(x - rx, (f - .5) * b - 1.2) < 1.5) * .22
    if kind == 'C':
        return None
    met = (tx * 1.25 + 10) * sh[..., None] * 1.12
    rust = clip((grain * .6 + fine * .5 - .58) * 5) * .55
    met = met * (.84 if kind == 'A' else 1)
    met = met * (1 - rust[..., None]) + np.array([92, 56, 36]) * rust[..., None] * sh[..., None]
    g = g * (.35 + .65 * clip(near / 4))[..., None]     # the lid's shadow on the glass
    q = np.where(lid[..., None], met, g)
    q = q * (.45 + .55 * clip(e / 3.5))[..., None]      # it lies deep in the plate
    c, a = q, inside.astype(float)
    # the lip around it: worn bright on top, dark under
    lip = clip(1 - np.abs(e + 1.8) / 1.8)
    lc = tx * 1.0 + np.where(y > 0, 46, -14)[..., None] * (.5 + .7 * grain[..., None])
    c = np.where((e <= 0)[..., None], lc, c)
    a = np.where(e <= 0, lip, a)
    # the shadow around the lip
    out = np.dstack([c, a])
    o = down(np.dstack([c * a[..., None], a]))
    al = o[..., 3]
    rgb = o[..., :3] / np.maximum(al, 1e-4)[..., None]
    sp = down((inside & ~lid).astype(float)[..., None])[..., 0] * lit
    return np.dstack([rgb, al]), sp


def almond(k, wide, thick=2.4):
    """a flat painted eye: outline, and the opening filled"""
    w, h = EW * k, EH * k
    yy, xx = np.mgrid[0:h, 0:w].astype(float)
    x, y = (xx + .5) / k - 72, (yy + .5) / k - 35
    t = np.clip(np.abs(x) / 52, 0, 1)
    hx = 24 * (1 - t ** 2)
    e = np.where(np.abs(x) < 52, (hx - np.abs(y)) / np.sqrt(1 + (48 * t / 52) ** 2), -9)
    line = (e > 0) & (e < thick)
    fill = (np.abs(y) < hx * wide) & (e > thick + 1.8)
    r = np.hypot(x, y)
    return line, fill & ~((r < 7.5) & (wide > .2)), None


def draweye(im, kind, wide, sees, light, look=0.0, col=PALE, blind=False, frost=0.0, X=EX, Y=0):
    p = plate(EW, EH, True)
    lay(im, p, X - 24, Y - 0, light)
    if kind == 'C':
        ln, fi, _ = almond(4, wide)
        m = down(ln.astype(float)[..., None])[..., 0]
        f = down(fi.astype(float)[..., None])[..., 0]
        wear = 1 - .55 * clip((WN.cloud(EW, EH, 4, 21, 2) - .80) * 8)
        dk = L.blur(np.maximum(m, f), 2.4)
        L.put(im, X, Y, np.zeros((EH, EW, 3)) + 14, clip(dk * 2.4) * .8)
        L.put(im, X, Y, np.zeros((EH, EW, 3)) + np.array((168, 176, 184)) * T.SMALLM[light], m * wear * .9)
        c = np.array((74, 78, 82) if blind else col, float) * (1 if sees or blind else .50)
        c = c * (.84 + .2 * WN.cloud(EW, EH, 9, 4))[..., None]
        if blind:                                       # painted over: only stripes left
            f = f * ((np.add(*np.mgrid[0:EH, 0:EW]) % 9) < 4)
        L.put(im, X, Y, c, f * wear)
        sp = f * (1.0 if sees else 0)
    else:
        e, sp = eye(kind, wide, sees, look, col, blind)
        lum = np.array(F.DIMM[light])
        g = np.dstack([sp > .3] * 3)
        L.put(im, X, Y, np.where(g, e[..., :3], e[..., :3] * lum), e[..., 3])
        d = WN.glasswear(120, 58, 77, .7, 0)
        inner = clip(e[6:64, 12:132, 3])
        L.put(im, X + 12, Y + 6, d[..., :3], d[..., 3] * inner * (sp[6:64, 12:132] > .02))
    if sees and not blind:                              # its light falls on the plate, and a little on the air
        b = np.zeros((EH + 80, EW + 120))
        b[:EH, 60:60 + EW] = sp
        g = L.blur(b, 6) * .30 + L.blur(b, 20) * .30
        g = g * (1.0 if light == 'dark' else .55)
        a = np.asarray(im.crop((X - 60, 0, X + EW + 60, EH + 80)), float) if Y == 0 else np.asarray(im.crop((X - 60, Y, X + EW + 60, Y + EH + 80)), float)
        a = a + (255 - a) * (g[..., None] * np.array(col, float) / 255) * (1 - np.pad(sp, ((0, 80), (60, 60))))[..., None]
        im.paste(Image.fromarray(np.clip(a, 0, 255).astype('uint8')), (X - 60, Y))
    return im


# name, wanted, its light is on him, where it looks, flash-blind
STATES = [('Does not know you', None, 0, 0, 0), ('It heard you: searching', .08, 0, -.8, 0), ('Found you: wanted 60', .60, 1, 0, 0), ('Wanted rising: 80', .80, 1, 0, 0),
          ('Wide open: wanted 100', 1.0, 1, 0, 0), ('You hide, it falls: 35', .35, 0, .8, 0), ('Flash: blind for 10 s', .50, 0, 0, 1)]


# ---------------------------------------------------------------- part 2: feels-like and the wind
def cloth(im, x, y, w, h, wind, light, seed=3):
    """a torn strip of canvas tied to a pin. It hangs in still air and stands straight out in a storm. wind 0 to 1"""
    k = 4
    n = 44
    ln = w - 9
    r = np.random.default_rng(seed)
    a0 = np.radians(88 - 84 * wind ** 1.05)
    px, py, pts = 5.0, 8.0 + 8 * wind, []
    for i in range(n + 1):
        t = i / n
        a = a0 + np.sin(t * (7 + 5 * wind) - .6) * (.10 + 1.0 * wind * (1.15 - wind)) * (.45 + .8 * t) - .30 * t * (.05 < wind < .9)
        pts.append((px, py, a))
        s = min(ln, h - 14) if wind < .15 else ln * (1 if wind > .5 else .84)
        px, py = px + np.cos(a) * s / n, py + np.sin(a) * s / n
    im4 = Image.new('RGBA', (w * k, h * k))
    d = ImageDraw.Draw(im4)
    tear = np.cumsum(r.normal(0, .5, n + 1))
    for i in range(n):
        (x0, y0, a), (x1, y1, b) = pts[i], pts[i + 1]
        W0 = (4.6 if wind > .05 else 3.8) + .4 * np.sin(i * 1.9) * (i / n) + 1.2 * np.sin(i / n * 5)
        if i > n - 9:
            W0 *= (n - i + 3) / 12
        s = .78 + .42 * np.sin(i / n * (8 + 6 * wind) + .8)
        c = np.array((168, 160, 142)) * np.clip(s, .45, 1.15)
        q = [(x0 - np.sin(a) * W0, y0 + np.cos(a) * W0), (x1 - np.sin(b) * W0, y1 + np.cos(b) * W0), (x1 + np.sin(b) * W0, y1 - np.cos(b) * W0), (x0 + np.sin(a) * W0, y0 - np.cos(a) * W0)]
        d.polygon([(u * k, v * k) for u, v in q], fill=tuple(int(v) for v in c) + (255,))
        if i % 3 == 0 and i > 26:                       # loose threads
            u, v = q[0 if r.random() < .5 else 3]
            d.line([(u * k, v * k), ((u + np.cos(a) * 5 + r.normal(0, 1)) * k, (v + np.sin(a) * 5 + r.normal(0, 2)) * k)], fill=(150, 142, 124, 230), width=2)
    q = np.asarray(im4.resize((w, h), Image.LANCZOS), float)
    v = (.74 + .34 * WN.cloud(w, h, 7, seed)) * (.92 + .16 * (np.add(*np.mgrid[0:h, 0:w]) % 2))
    stain = clip((WN.cloud(w, h, 12, seed + 4) - .55) * 3)[..., None] * .5
    rgb = q[..., :3] * v[..., None] * (1 - stain) + np.array([66, 50, 36]) * stain
    al = q[..., 3] / 255
    sh = np.roll(L.blur(al, 1.6), (2, 1), (0, 1))
    L.put(im, x, y, np.zeros((h, w, 3)) + 8, sh * .55)
    L.put(im, x, y, rgb * np.array(F.DIMM[light]) * 1.08, al)
    yy, xx = np.mgrid[0:h, 0:w]                         # the pin and its knot
    rr = np.hypot(xx - 5, yy - pts[0][1])
    L.put(im, x, y, np.zeros((h, w, 3)) + np.array([116, 118, 118]) * np.array(F.DIMM[light]) * (1.25 - .22 * (yy - pts[0][1] + 3)[..., None] / 3), clip(3.6 - rr))


def well(im, x, y, w, h, light, dark=.40):
    p = nine(cut('tile_a', 4, 4, 61, 61), w + 4, h + 4, 8)
    lay(im, p, x - 2, y - 2, light)
    L.put(im, x, y, np.zeros((h, w, 3)) + 6, np.full((h, w), dark))


def glass(im, x, y, w, h, light):
    lay(im, nine(cut('gun_block', 148, 10, 136, 55), w + 4, h + 4, 14), x - 2, y - 2, light)


def num(im, s, x, cy, px, light, col=WHITE, side='middle'):
    n = len(T.LOG)
    T.words(im, x, cy, s, px, col, light, side[0], px > 40, name='feels')
    READ.extend(T.LOG[n:])
    d = WN.glasswear(110, 40, 17, .5, 0)                # wiped a thousand times: scratches over the number
    L.put(im, x - (55 if side == 'middle' else 110), cy - 20, d[..., :3], d[..., 3] * .5 * (np.abs(np.arange(40) - 20) < 13)[:, None])


say = lambda v: ('\u2212' if v < 0 else '+' if v > 0 else '') + str(abs(v)) + '\u00b0'


def tint(q, v):
    """the liquid: pale and cold under zero, amber over it"""
    if v > 0:
        return q
    l = q[..., :3] @ np.array([.45, .45, .10])
    o = q.copy()
    o[..., :3] = np.clip(l[..., None] / 118 * np.array(COLD), 0, 255)
    return o


def line(im, x, y, w, h, light, col=(226, 232, 236), a=.95):
    L.put(im, x, y, np.zeros((h, w, 3)) + np.array(col) * T.SMALLM[light], (a * (.72 + .28 * WN.cloud(max(w, 4), max(h, 4), 5, 6)))[:h, :w])


READ = []
LO, HI = -40, 20


def tubeup(im, x, y, v, light):
    """Art's standing glass, 138 px long: -40 at the foot, +20 at the head"""
    s = clip((v - LO) / (HI - LO))
    A3.whole(im, 'stamina_hand', x - 3, y - 10, light)
    q = A3.sprite('liquid_hand')
    p, n = A3.PAD['liquid_hand'], int(round(138 * s))
    k = min(9, n)
    a = np.dstack(q)
    a = np.vstack([a[p:p + k], a[p + 138 - n + k:p + 138]])
    if v > 0:
        l = a[..., :3].mean(-1, keepdims=True)
        a[..., :3] = np.clip(l / 190 * np.array((226, 136, 48)), 0, 255)
    else:
        a[..., :3] = np.clip(a[..., :3] * np.array([.80, .92, 1.0]), 0, 255)
    L.put(im, x - p, y + 138 - n, a[..., :3] * (.92 if light == 'dark' else 1), a[..., 3])
    g = np.dstack(A3.sprite('glass_hand'))
    pp = A3.PAD['glass_hand']
    # the stamina glass has its red ring at a quarter. A thermometer has none: that piece is replaced by a clean part of the same glass
    g[pp + 92:pp + 116] = g[pp + 60:pp + 84]
    lay(im, g, x - pp, y - pp, light)


def scale(im, x, y, light, w=9):
    for v in range(LO, HI + 1, 10):
        yy = int(round(y + 138 * (HI - v) / (HI - LO)))
        if v:
            line(im, x, yy, w - (0 if v % 20 == 0 else 4), 1, light, a=.7)
    z = int(round(y + 138 * HI / (HI - LO)))
    return z


def one(im, v, wind, light, x=FX):
    """1: a spirit thermometer. The number and the cloth stand under it, on the same line as the bars"""
    h = 231
    lay(im, plate(69 + 6, h), x - 24, 1080 - h - 24, light)
    X, Y = x + 40, 1080 - h + 15
    z = scale(im, x + 12, Y, light, 14)
    tubeup(im, X, Y, v, light)
    line(im, x + 9, z - 1, 28, 3, light)
    line(im, x + 54, z - 1, 10, 3, light)
    glass(im, x + 6, 1017, 63, 51, light)
    num(im, say(v), x + 38, 1042.5, 26, light)


def windwell(im, x, y, w, h, wind, light):
    well(im, x, y, w, h, light)
    cloth(im, x, y, w, h, wind, light)


def lying(im, x, y, w, v, light, lo=-30, hi=30):
    g = np.dstack(A3.sprite('glass_warmth'))
    p = A3.PAD['glass_warmth']
    L0 = A3.TL
    cutg = lambda a, q: np.hstack([a[:, :q + 12], a[:, q + L0 - (w - 12):]])
    F.bracket  # the bed is cut from the life block, so the glass lies in the same kind of slot
    b = np.dstack(A3.sprite('life_block'))
    P = A3.PAD['life_block']
    bed = b[P + 38:P + 68, P + 4:P + 263]
    lay(im, np.hstack([bed[:, :60], bed[:, 259 - (w + 16 - 60):]]), x - 8, y - 4, light)
    n = int(round(w * clip((v - lo) / (hi - lo))))
    if n > 2:
        q = np.dstack(A3.sprite('liquid_warmth'))
        pp = A3.PAD['liquid_warmth']
        k = min(9, n)
        q = np.hstack([q[:, pp:pp + n - k], q[:, pp + L0 - k:pp + L0]])
        q = tint(q, v)
        L.put(im, x, int(y + 10.5 - A3.TB + .5) - pp, q[..., :3] * (.92 if light == 'dark' else 1), q[..., 3])
    g = cutg(g, p)
    lay(im, g, x - p, y - p + int((21 - (g.shape[0] - 2 * p)) / 2), light)
    z = x + w * (0 - lo) // (hi - lo)
    line(im, z - 1, y - 5, 3, 31, light)
    for t in range(lo, hi + 1, 10):
        if t not in (0, lo, hi):
            line(im, x + w * (t - lo) // (hi - lo), y - 4, 1, 5, light, a=.75)


def two(im, v, wind, light, x=FX):
    """2: a lying glass in one line with the amber bar, zero in the middle"""
    lay(im, plate(276, 75), x - 24, 1005 - 24, light)
    lying(im, x + 14, 1047, 168, v, light)
    glass(im, x + 58, 1012, 80, 26, light)
    num(im, say(v), x + 98, 1025, 22, light)
    windwell(im, x + 198, 1015, 66, 53, wind, light)


def three(im, v, wind, light, x=FX):
    """3: only the number, in a glass like the rounds"""
    lay(im, plate(228, 75), x - 24, 1005 - 24, light)
    windwell(im, x + 12, 1015, 66, 53, wind, light)
    glass(im, x + 87, 1015, 129, 53, light)
    num(im, say(v)[:-1], x + 206, 1035, 40, light, side='right')
    a, w = x + 92, 118                                  # the small line under it: zero in the middle
    line(im, a, 1061, w, 1, light, a=.55)
    line(im, a + w // 2 - 1, 1056, 3, 9, light)
    p = int(a + w * clip((v + 30) / 60))
    line(im, min(p, a + w // 2), 1060, max(2, abs(p - a - w // 2)), 3, light, (236, 150, 60) if v > 0 else COLD)


def crystals(w, h, much, seed=5):
    """ice needles that grow from the foot of the glass. much 0 to 1 = how high"""
    k = 4
    r = np.random.default_rng(seed)
    im = Image.new('L', (w * k, h * k))
    d = ImageDraw.Draw(im)

    def fern(x, y, a, ln, deep):
        x1, y1 = x + np.cos(a) * ln, y - np.sin(a) * ln
        d.line([(x * k, y * k), (x1 * k, y1 * k)], fill=int(150 + 100 * r.random()), width=(5, 3, 2)[min(deep, 2)])
        if deep < 2 and ln > 5:
            for t in np.arange(.22, .97, .11 if deep == 0 else .2):
                for sgn in (-1, 1):
                    fern(x + (x1 - x) * t, y + (y1 - y) * t, a + sgn * .95, ln * .36 * (1.1 - t) + 1, deep + 1)
    top = h * much
    for i in range(int(5 + 9 * much)):
        fern(r.uniform(3, w - 3), h + 2, np.pi / 2 + r.normal(0, .30), top * r.uniform(.62, 1.06), 0)
    m = np.asarray(im.resize((w, h), Image.LANCZOS), float) / 255
    y = np.mgrid[0:h, 0:w][0]
    bed = clip((y - (h - top * .45)) / (top * .5 + 1e-3)) * (.55 + .5 * WN.cloud(w, h, 4, seed, 2)) * (much > .02)
    return np.maximum(m, bed * .85)


def four(im, v, wind, light, x=FX):
    """4: a storm glass. Ice needles grow in it as it gets colder. Over zero the ice is gone and the liquid is amber"""
    h = 231
    lay(im, plate(75, h), x - 24, 1080 - h - 24, light)
    gx, gy, gw, gh = x + 14, 1080 - h + 14, 38, 140
    yy, xx = np.mgrid[0:gh * SS, 0:gw * SS].astype(float)
    X, Y = (xx + .5) / SS - gw / 2, (yy + .5) / SS
    R = gw / 2
    e = np.minimum(R - np.abs(X), np.where(Y < R, R - np.hypot(X, Y - R), 99))
    e = np.minimum(e, np.where(Y > gh - 8, 8 - np.hypot(np.maximum(np.abs(X) - R + 8, 0), Y - gh + 8), 99))
    m = down((e > 0).astype(float)[..., None])[..., 0]
    e = down(e[..., None])[..., 0]
    X, Y = down(X[..., None])[..., 0], down(Y[..., None])[..., 0]
    LV = 17                                             # the liquid's top
    zero = 47                                           # the zero line; the ice may grow 93 px under it
    c = np.zeros((gh, gw, 3)) + np.array([13, 19, 24]) + (clip(1 - np.abs(X) / R))[..., None] * np.array([16, 24, 30])
    if v > 0:
        s = clip(v / 20)
        am = clip((Y - LV) / 1.2) * (.30 + .60 * s) * (.75 + .3 * WN.cloud(gw, gh, 16, 4))
        c = c * (1 - am[..., None]) + np.array((214, 122, 40)) * am[..., None] * (.55 + .5 * clip(1 - np.abs(X) / R))[..., None]
    else:
        am = clip((Y - LV) / 1.2) * .22
        c = c * (1 - am[..., None]) + np.array((104, 116, 122)) * am[..., None]
        f = np.zeros((gh, gw))
        n = gh - zero - 4
        f[zero:zero + n] = crystals(gw, n, clip(-v / 32) ** .8)
        c = c * (1 - f[..., None] * .93) + np.array((206, 222, 232)) * f[..., None] * .93
    c += (clip(1 - np.abs(Y - LV) / 1.0) * .5)[..., None] * np.array([150, 170, 180])
    c += (clip(1 - np.abs(X + R * .55) / 1.7) * clip((Y - 8) / 10) * (.4 + .6 * WN.cloud(gw, gh, 20, 8)))[..., None] * 74
    c *= (.45 + .55 * clip(e / 3))[..., None]
    L.put(im, gx - 3, gy - 3, np.zeros((gh + 6, gw + 6, 3)) + 6, L.blur(np.pad(m, 3), 1.6) * .9)
    L.put(im, gx, gy, c * (.93 if light == 'dark' else 1), m)
    d = WN.glasswear(gw, gh, 41, .8, 0)
    L.put(im, gx, gy, d[..., :3], d[..., 3] * m)
    for yb in (gy + 26, gy + gh - 16):                  # two steel straps hold it
        t = steeltex(gw + 10, 7, yb)
        L.put(im, gx - 5, yb, t * np.array(F.DIMM[light]) * np.array([1.6, 1.2, 1, .9, .8, .65, .45])[:, None, None], np.ones((7, gw + 10)))
    line(im, gx - 7, gy + zero - 1, 12, 3, light), line(im, gx + gw - 5, gy + zero - 1, 13, 3, light)
    for t in (10, 20, 30):
        line(im, gx + gw + 1, int(gy + zero + (gh - zero - 4) * t / 40), 5, 1, light, a=.75)
    glass(im, x + 6, 1017, 63, 51, light)
    num(im, say(v), x + 38, 1042.5, 26, light)


def windbox(im, wind, light, x):
    """the wind for the two standing ones: a tile of its own"""
    lay(im, plate(75, 75), x - 24, 1005 - 24, light)
    windwell(im, x + 9, 1015, 60, 53, wind, light)


_dial = {}


def dialpiece(im, name, x, y, light, pad=24):
    """a piece from dial_v01/png: made here in Art's method and rendered in Art's light"""
    if name not in _dial:
        a = np.asarray(Image.open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'dial_v01/png', name + '.png')).convert('RGBA'), float)
        _dial[name] = a[..., :3], a[..., 3] / 255
    c, a = _dial[name]
    k = np.array(F.DIMM[light])
    if light == 'dark' and name in ('dial', 'wdial'):   # a level must read at night: like the liquid, the face is dimmed less than the metal
        yy, xx = np.mgrid[0:c.shape[0], 0:c.shape[1]]
        X, Y, q = (72, 66, 51) if name == 'dial' else (37.5, 38, 25)
        m = clip((q - np.hypot(xx - pad - X, yy - pad - Y)) / 1.5) * ((yy - pad < 112) | (name != 'dial'))
        k = k * (1 + .30 * m[..., None])
    L.put(im, x - pad, y - pad, np.clip(c * k, 0, 255), a)


def winddial(im, wind, light, x, y=1005):
    from dial_v01.dial import WINDS
    w = min(WINDS, key=lambda q: abs(q - wind * 100))
    for n in ('wdial', f'wneedle_{w}', 'glass_wdial'):
        dialpiece(im, n, x, y, light)


def five(im, v, wind, light, x=FX):
    """5: a barometer face with a needle. Zero straight up, cold to the left, warm to the right"""
    for n in ('dial', f'needle_{v}', 'glass_dial'):
        dialpiece(im, n, x, 930, light)
    num(im, say(v), x + 72, 1059, 24, light)


FEEL = {1: one, 2: two, 3: three, 4: four, 5: five, 6: five}
LET = {1: 'A', 2: 'B', 3: 'C', 4: 'D', 5: 'E', 6: 'E'}                    # 6 = the dial with the small wind dial instead of the cloth


def feel(im, k, v, wind, light, x=FX):
    FEEL[k](im, v, wind, light, x)
    if k in (1, 4):
        windbox(im, wind, light, x + 81)
    if k == 5:
        windbox(im, wind, light, x + 150)
    if k == 6:
        winddial(im, wind, light, x + 150)
    return im


# ---------------------------------------------------------------- frost on the glass
def rime(im, b, much, seed, light, keep=None):
    """grows from the rim to the middle. much 0 to 1. keep = the box of the number: no ice there, his thumb wipes it"""
    x, y, w, h = b
    yy, xx = np.mgrid[0:h, 0:w]
    q = min(w, h)
    e = np.minimum(np.minimum(xx, w - 1 - xx), np.minimum(yy, h - 1 - yy)) / q         # 0 at the rim, .5 in the middle
    c1, c2 = WN.cloud(w, h, max(6, q / 3), seed), WN.cloud(w, h, 2.6, seed + 1, 2)
    f = clip((much * .40 - e + (c1 - .5) * .34 * much + (c2 - .5) * .30 * much) * 7) * (.55 + .5 * c2)
    if keep:
        X, Y, W_, H_ = keep
        dx, dy = np.maximum(np.maximum(X - x - xx, xx - (X + W_ - x)), 0), np.maximum(np.maximum(Y - y - yy, yy - (Y + H_ - y)), 0)
        f = f * clip((np.hypot(dx, dy) - 6 + (c2 - .5) * 2) / 3)
    if h == 21:                                         # a bar: the middle of the liquid stays free, so the level can be read
        f = f * clip((np.abs(yy - 10) - 4.5) / 2.5)
    L.put(im, x, y, np.zeros((h, w, 3)) + np.array((200, 214, 224)) * (.80 if light == 'dark' else 1), f * .92 * (much > 0))


def frosted(im, v, light, eyeon=True, k=2, x=FX, clocks=True, wait=False):
    m = clip(-v / 30) ** .8
    nb = {1: (x + 9, 1030, 58, 26), 2: (x + 66, 1015, 64, 20), 3: (x + 124, 1017, 84, 36), 4: (x + 9, 1030, 58, 26), 5: (x + 44, 1048, 56, 22)}[min(k, 5)]
    g = [((12, 1017, 243, 21), None), ((RX_ + 150, 1017, 132, 51), (RX_ + 196, 1022, 82, 42))]
    if clocks:
        g += [((6, 900, 57, 18), (12, 902, 45, 14))]
    if wait:
        g += [((1857, 900, 57, 18), (1863, 902, 45, 14))]
    g += {1: [((x + 6, 1017, 63, 51), nb)], 2: [((x + 58, 1012, 80, 26), nb), ((x + 14, 1047, 168, 21), None)], 3: [((x + 87, 1015, 129, 53), nb)], 4: [((x + 6, 1017, 63, 51), nb), ((x + 14, 863, 38, 140), None)], 5: [((x + 38, 1047, 68, 24), nb)]}[min(k, 5)]
    for i, (b, kp) in enumerate(g):
        rime(im, b, m, 300 + i, light, kp)
    if k >= 5:                                          # the round glass: from the rim, never to the middle of the scale
        yy, xx = np.mgrid[0:104, 0:104]
        d = np.hypot(xx - 51.5, yy - 51.5) / 52
        c1, c2 = WN.cloud(104, 104, 14, 341), WN.cloud(104, 104, 2.6, 342, 2)
        f = clip((m * .10 - (1 - d) + (c1 - .5) * .16 * m + (c2 - .5) * .10 * m) * 9) * (.55 + .5 * c2) * (d < 1) * clip((84 - yy) / 22) * (m > 0)
        L.put(im, x + 20, 944, np.zeros((104, 104, 3)) + np.array((200, 214, 224)) * (.80 if light == 'dark' else 1), f * .9)
    b = (12, 1047, 243, 21)                             # the amber bar: only its top edge, because there the frost already means warmth he has lost
    rime(im, b[:3] + (8,), m * .8, 330, light)
    if eyeon:                                           # the eye's corners
        q = im.crop((EX, 0, EX + EW, EH)).convert('RGB')
        a = Image.new('RGB', q.size)
        a.paste(q)
        rime(a, (12, 5, 120, 60), m * .8, 350, light)
        t = np.clip(np.abs(np.arange(EW) - 71.5) / HWX, 0, 1)
        mk = (np.abs(np.arange(EH) - 35)[:, None] < (HHY * (1 - t ** 2) ** .92)[None]).astype(float)
        im.paste(a, (EX, 0), Image.fromarray((mk * 255).astype('uint8')))
    return im


RX_ = U.RX


def shifted(s, v, wind, dx=81, **k):
    """the Lead's place: the thermometer first, the approved block and the state tiles 81 px to the right"""
    names = ('left_block', 'life_tube', 'warmth_tube', 'healing_plate', 'warming_plate', 'state_tile', 'fed_clock')
    b, t = {n: U.BOX[n] for n in names}, U.TX['fed clock']
    for n in names:
        U.BOX[n] = (b[n][0] + dx,) + tuple(b[n][1:])
    U.TX['fed clock'] = (t[0] + dx,) + tuple(t[1:])
    im = base(s, **k)
    U.BOX.update(b)
    U.TX['fed clock'] = t
    one(im, v, wind, SC[s], 3)
    windbox(im, wind, SC[s], 81 + 294 + 6)
    return im


def full(s, eye_, st, k, v, wind, col=PALE, **q):
    im = base(s, **q)
    if eye_ and st[1] is not None:
        draweye(im, eye_, st[1], st[2], SC[s], st[3], col, st[4])
    top = im.crop((0, 700, 447, 1003))
    feel(im, k, v, wind, SC[s])
    frosted(im, v, SC[s], bool(eye_ == 'B' and st[1] is not None), k, FX, q.get('kind') != 'pack', q.get('wait'))
    if q.get('kind') == 'pack':                         # the open state list lies over whatever stands higher than the bottom row
        im.paste(top, (0, 700))
    return im


# ---------------------------------------------------------------- the sheets
PW = 1080
LS = Image.LANCZOS


def label(d, x, y, t, px=24, c=(168, 174, 182), an='mm'):
    d.multiline_text((x, y), t, font=N.F(px), fill=c, anchor=an, align='center')


def strip(ims, names=None, gap=6, bg=(20, 22, 25)):
    w, h = ims[0].size
    o = Image.new('RGB', (PW, h + (70 if names else 0)), bg)
    d = ImageDraw.Draw(o)
    x = (PW - len(ims) * w - (len(ims) - 1) * gap) // 2
    for i, q in enumerate(ims):
        o.paste(q, (x, 70 if names else 0))
        if names:
            label(d, x + w // 2, 34, names[i], 24)
        x += w + gap
    return o


SHORT = ['does not\nknow you', 'searching', 'found you\n60', 'rising\n80', 'wide open\n100', 'you hide\n35', 'flash\nblind']


def eyerow(k, s, names=True, col=PALE):
    b = base(s)
    q = []
    for n, w, sees, l, bl in STATES:
        i = b.copy()
        if w is not None:
            draweye(i, k, w, sees, SC[s], l, col, bl)
        q.append(i.crop((EX - 1, 0, EX + EW + 1, 96)))
    return strip(q, SHORT if names else None, 7)


def eyes():
    big = {}
    for k in 'ABC':
        q = []
        for st in (STATES[1], STATES[2], STATES[4], STATES[5]):
            i = base('day')
            draweye(i, k, st[1], st[2], 'day', st[3])
            q.append(i.crop((EX - 6, 0, EX + EW + 6, 84)).resize((525, 283), LS))
        o = Image.new('RGB', (PW, 283 * 2 + 10), (20, 22, 25))
        for j, i in enumerate(q):
            o.paste(i, (10 + j % 2 * 535, j // 2 * 293))
        big[k] = o
    N.OUT = OUT
    N.sheet('1_eye_three_ways', 'The eye: how much the Watcher wants you', 'Pictures only. The eye is drawn by me. The plate is cut from the approved metal. Each strip is true size.', [
        ('Cons of any eye', U.B.NO(), ['It shows an eye long before you have seen the Watcher\'s face.', 'The light, the sound and the machines already tell most of this.', 'It pulls the look to the top while machines come at you.']),
        ('How to read it', U.B.NO(), ['How far it is open = the wanted level.', 'Light in it = its beam is on you now, and wanted rises.', 'No light in it = it has lost you, and wanted falls.', 'Not there at all = it does not know you, or you are free.']),
        ('B  A lid of metal blades   (my pick)', eyerow('B', 'day'), ['+ Reads as an eye at once, and as being watched.', '- An almond eye is human. The Watcher\'s own eye is one small round light.']),
        ('B, 3.4 times larger', big['B'], ['Searching, found at 60, wide open at 100, and falling at 35.']),
        ('A  A round shutter', eyerow('A', 'day'), ['+ Round, like the Watcher\'s own eye.', '- Reads as a camera. Half closed and dark, it is only a hole.']),
        ('A, 3.4 times larger', big['A'], []),
        ('C  A painted eye', eyerow('C', 'day'), ['+ The clearest from the corner of the eye.', '- A flat sign. It says "eye", but nothing looks at you.']),
        ('C, 3.4 times larger', big['C'], [])], [])


def lights_eye():
    rows = []
    for s in SC:
        rows.append((NAMES[s], Image.new('RGB', (PW, 1)), []))
        for k in 'BAC':
            rows.append((k, eyerow(k, s, k == 'B'), []))
    N.sheet('2_eye_in_four_lights', 'The eye in four lights', 'True size. Dusk and the night blizzard are my own darkening of the day and blizzard stills.', rows, [])


def lock():
    q = []
    for s in ('day', 'night'):
        o = []
        for c in (PALE, ORANGE):
            i = base(s)
            draweye(i, 'B', .9, 1, SC[s], 0, c)
            o.append(i.crop((EX - 60, 0, EX + EW + 60, 130)).resize((528, 260), LS))
        q.append(strip(o, ['stays white', 'turns orange'], 10))
    N.sheet('3_lock_on_white_or_orange', 'The moment it locks on: white or orange', 'White is decided. Orange is only the test. Drawn on B, twice as large.', [
        ('Cons of orange', U.B.NO(), ['On this screen orange already means warmth: the bar, the fire and the hot food.', 'An orange eye says "good" in that language.']),
        ('White day', q[0], []), ('Night', q[1], ['My pick: white. The light that comes on in the eye is the signal.'])], [])


def trio(k, s='day', shift=False):
    q = []
    for v, w in ((-18, .55), (0, .2), (8, 0)):
        i = feel(base(s), k, v, w, SC[s])
        q.append(i.crop((292, 840, 582, 1080)))
    return strip(q, ['\u221218, wind', '0, light wind', '+8, no wind'], 8)


def corner(im, w=600, y=840):
    return im.crop((0, y, w, 1080)).resize((PW, int((1080 - y) * PW / w)), LS)


def feels():
    big = lambda k, v=-18: corner(feel(base('day'), k, v, .55, 'day'), 600, 850)
    N.sheet('4_temperature_A_to_E', 'Question 2: how do we show "feels like"?', 'Five ways. Pictures only. Small strips are true size, the corners are 1.8 times larger.', [
        ('Cons of all five', U.B.NO(), ['They put more metal in the lower left corner.', 'They stand 6 px from the life block.']),
        ('What they all show', U.B.NO(), ['Zero has the longest mark.', 'Under zero the amber bar falls. Over zero it fills.', 'The small box beside it is the wind (next sheet).']),
        ('E  A worn dial   (my pick)', big(5), ['- The biggest and lightest thing in the corner: 144 x 150 px.', '- With the pack open, the state list covers its upper half. The number stays in sight.', '+ Read without reading: needle left of the top = you lose warmth, right = you gain.', '+ Room from 40 under to 40 over zero.']),
        ('True size', trio(5), []),
        ('A  A standing thermometer   (the Lead\'s pick)', big(1), ['- 231 px tall. The open pack covers its glass.', '+ The one everybody knows.']),
        ('True size', trio(1), []),
        ('A at the left end, as asked', corner(shifted('day', -18, .55), 600, 850), ['The approved block and signs must move 81 px to the right. That needs your yes.']),
        ('B  A lying glass', big(2), ['- It ends at 30 under zero. Colder than that, only the number tells.', '- It looks like a third bar.', '+ The lowest one. In sight with the pack open.']),
        ('True size', trio(2), []),
        ('C  Only the number', big(3), ['- The least like an instrument.', '+ The smallest and the fastest.']),
        ('True size', trio(3), []),
        ('D  A storm glass', big(4, -26), ['- The slowest to read, and as tall as A.', '+ Ice needles grow in it as it gets colder. Nobody else has it.']),
        ('True size', trio(4), [])], [])


def wind():
    q = []
    for w in (0, .25, .5, .75, 1):
        i = Image.new('RGB', (80, 72), (92, 96, 100))
        well(i, 7, 9, 66, 53, 'day')
        cloth(i, 7, 9, 66, 53, w, 'day')
        q.append(i.resize((208, 187), LS))
    ts = [U.STS[2]]
    a = feel(base('day', ts=ts), 5, -9, 0, 'day')
    b = feel(base('day', ts=[]), 5, -18, .75, 'day')
    v = []
    for w in (0, .3, .5, .75, 1):
        i = Image.new('RGB', (80, 80), (92, 96, 100))
        winddial(i, w, 'day', 2, 3)
        v.append(i.resize((208, 208), LS))
    pair = [feel(base('day'), k, -18, .75, 'day').crop((292, 900, 562, 1080)).resize((535, 357), LS) for k in (5, 6)]
    N.sheet('5_wind', 'The wind: cloth or needle', 'Drawn beside the dial. The feels-like number already holds the wind.', [
        ('Side by side, twice as large', strip(pair, ['A  cloth', 'B  needle'], 10), []),
        ('A  A torn strip of cloth   (my pick)', strip(q, ['still', 'light', 'some', 'strong', 'storm'], 8), ['- It always blows to the right. It does not show where the wind comes from.', '+ It moves. The eye finds it without looking.']),
        ('B  A small dial with a needle', strip(v, ['still', 'light', 'some', 'strong', 'storm'], 8), ['- At true size the needle is thin, and two dials side by side look alike.', '+ One family with the temperature dial.']),
        ('In the wind', corner(b), ['The cloth stands out. The number is low.']),
        ('The same wind, behind a wall', corner(a), ['The cloth hangs, the roof sign is on, and the number is better.', 'So "sheltered" needs no new sign.'])], [])


def frost():
    rows = []
    for v, w in ((0, .1), (-10, .4), (-30, .9)):
        i = full('day', 'B', STATES[2], 5, v, w, wait=9)
        a = i.crop((0, 880, 582, 1080)).resize((PW, 371), LS)
        b = i.crop((1620, 880, 1920, 1080)).resize((556, 371), LS)
        c = i.crop((EX - 4, 0, EX + EW + 4, 80)).resize((514, 271), LS)
        o = Image.new('RGB', (PW, 371 * 2 + 10), (20, 22, 25))
        o.paste(a, (0, 0)), o.paste(b, (0, 381)), o.paste(c, (566, 431))
        rows.append(('Feels like ' + (say(v)[:-1]), o, {0: ['Only the frost that is approved today.'], -10: ['Frost starts in the corners of every glass.'], -30: ['It reaches in from every side. The numbers stay free.']}[v]))
    N.sheet('6_frost_on_the_glass', 'Frost grows on all the glass as it gets colder', 'An extra sign only. 1.85 times larger than on the screen.', [
        ('Cons', U.B.NO(), ['On the amber bar, frost already means lost warmth. So there I put it on the top edge only.', 'It must melt within seconds at a fire, or it lies.', 'It makes the bars a little thinner to read.'])] + rows, [])


SHOTS = [('day', STATES[1], -8, .3), ('dusk', STATES[2], -15, .5), ('night', STATES[4], -18, .2), ('nbliz', STATES[5], -34, 1.0)]


def screens():
    rows, res = [], {}
    for i, (s, st, v, w) in enumerate(SHOTS):
        im = full(s, 'B', st, 5, v, w)
        im.save(f'{OUT}/screen_{i + 1}_{ {"day": "white_day", "dusk": "dusk", "night": "night", "nbliz": "night_blizzard"}[s]}.png')
        rows.append((f'{NAMES[s]}: {st[0][0].lower() + st[0][1:]}, feels like {say(v)[:-1]}', im.resize((PW, 607), LS), []))
        rows.append(('True size', im.crop((420, 0, 1500, 110)), []))
        rows.append(('', im.crop((0, 885, 1080, 1080)), []))
    N.sheet('7_my_pick_in_four_lights', 'My pick on the whole screen, in four lights', 'Eye B with the dial E and the cloth. The darkening of the world while it holds you is not drawn.', rows, [])


def grid():
    im = full('day', 'B', STATES[2], 5, -18, .55)
    im = Image.blend(im, Image.new('RGB', im.size, (18, 20, 24)), .28)
    d = ImageDraw.Draw(im, 'RGBA')
    for x in [FX + i * 75 for i in range(3)] + [588 + i * 75 for i in range(10)]:
        d.rectangle([x, 1005, x + 68, 1079], fill=(*U.CY, 26), outline=(*U.CY, 130))
    for x in (888, 963):
        d.rectangle([x, 0, x + 68, 1079], outline=(*U.CY, 90))
    d.line([(960, 0), (960, 1080)], fill=(*U.MG, 255), width=2)
    for y in (75, 930, 1005, 1057):
        d.line([(0, y), (1920, y)], fill=(*U.MG, 255), width=2)
        d.rectangle([1500, y - 14, 1570, y + 14], fill=(12, 13, 16, 235))
        d.text((1535, y), str(y), font=N.F(22), fill=U.MG, anchor='mm')
    im.save(OUT + '/8_grid_lines.png')
    pk = full('day', None, STATES[0], 5, -18, .55, kind='pack')
    N.sheet('8_grid', 'Where they stand', 'The same columns and lines as the approved screen.', [
        ('The whole screen', im.resize((PW, 607), LS), ['The eye is 144 x 75 and hangs from the top. Its middle is the middle of the screen, over slots 5 and 6.', 'The dial is 144 x 150: two columns wide, from the line of the state signs to the bottom edge. The cloth is one column.']),
        ('The eye, true size', im.crop((420, 0, 1500, 110)), []), ('The corner, true size', im.crop((0, 885, 1080, 1080)), []),
        ('With the pack open', pk.crop((0, 590, 1350, 1080)).resize((PW, 392), LS), ['The state list covers the upper half of the dial. The number and the cloth stay in sight.'])], [])


def lights_feel():
    rows = []
    for k in (1, 2, 3, 4, 5):
        q = []
        for s, v, w in (('day', -8, .3), ('dusk', -15, .5), ('night', -18, .2), ('nbliz', -34, 1)):
            i = feel(base(s), k, v, w, SC[s])
            q.append(i.crop((296, 840, 562 if k != 2 else 580, 1080)).crop((0, {1: 0, 4: 0, 5: 80}.get(k, 150), 266, 240)))
        rows.append((LET[k], strip(q, ['white day', 'dusk', 'night', 'night blizzard'], 4), []))
    N.sheet('4b_temperature_in_four_lights', 'The five in four lights', 'True size, before any frost. Strip B is cut at its right end.', rows, [])


def check():
    worst = {}
    for s in SC:
        for k in FEEL:
            for v in (-34, -18, 0, 8):
                del READ[:]
                im = feel(base(s), k, v, .5, SC[s])
                im = frosted(im, v, SC[s], False, k)
                for n, m, x, y in READ + [q for q in U.READ if q[0] == 'rounds']:
                    worst.setdefault((k if n == 'feels' else 'rounds', n), []).append((U.ratio(im, m, x, y), s, v))
        for v in (-34, -18, 0, 8):                      # the needle against the face
            g = L.lum(np.asarray(frosted(feel(base(s), 5, v, .5, SC[s]), v, SC[s], False, 5), float))
            a = np.radians(v * 3)
            P = lambda q, o=0: g[int(round(996 - np.cos(a) * q + np.sin(a) * o)), int(round(FX + 72 + np.sin(a) * q + np.cos(a) * o))]
            n_, f_ = np.median([min(P(q, o) for o in (-1.5, -.7, 0, .7, 1.5)) for q in range(12, 38)]), np.median([P(q, o) for q in range(12, 34) for o in (-8, 8)])
            worst.setdefault(('dial', 'needle on face'), []).append(((f_ + .05) / (n_ + .05), s, v))
        for k in 'ABC':                                 # the open part against the lid, found at 60
            im = base(s)
            draweye(im, k, .6, 1, SC[s])
            g = L.lum(np.asarray(im.crop((EX, 0, EX + EW, EH)), float))
            a, b = np.percentile(g[32:39, 56:62], 60), g[8:14, 60:84].mean()
            worst.setdefault(('eye ' + k, 'light against lid'), []).append(((a + .05) / (b + .05), s, 0))
    for k, v in worst.items():
        print(k, '%.1f' % min(v)[0], min(v)[1:], flush=True)


if __name__ == '__main__':
    N.OUT = OUT
    for f in (sys.argv[1:] or ['check', 'eyes', 'lights_eye', 'lock', 'feels', 'lights_feel', 'wind', 'frost', 'screens', 'grid']):
        globals()[f]()
