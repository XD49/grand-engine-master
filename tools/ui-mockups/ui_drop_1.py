"""UI-DROP-1: how dropped things look on the ground. Pictures only.
   python ui_drop_1.py [numbers three colours pick full]   -> reports/ui/ui-drop-1/
   The snow and what lies on it are rendered by ui_drop_1_render.py (_stills). Fog, light, smoke, names and signs are drawn here, in the depth of the picture."""
from ui_scene_1 import *
import json
import sys
from PIL import ImageFont
from ui_wind_1 import project, splat
OUT = out('ui-drop-1')
S = OUT + '/_stills/'
RANK = ['worn', 'normal', 'rare', 'special', 'unique']
# what the names are written in, and the darker one that colours snow by day
# the director, 24 Dec: normal white, rare blue, special gold, unique orange-red. Four grades: what was "worn" is a normal thing now
_W, _B, _G, _O = (240, 244, 248), (72, 146, 250), (255, 214, 64), (255, 92, 40)
INK = dict(worn=_W, normal=_W, rare=_B, special=_G, unique=_O)
DEEP = dict(worn=(255, 255, 255), normal=(255, 255, 255), rare=(22, 74, 214), special=(214, 158, 0), unique=(214, 44, 4))      # white by day is brighter than this snow, the others are darker
GRADE = dict(worn=1, normal=1, rare=2, special=3, unique=4)
FOUR = ['normal', 'rare', 'special', 'unique']
NAME = dict(worn='Old pistol', normal='Kit bag', rare='Steady rifle', special='Flight suit', unique='The Long Quiet')
GOOD = ['rare', 'special', 'unique']
# the director, 24 Dec: every drop has a light that reads through fog. Ammo and materials have no grade and keep one quiet teal
SMALL = ['mag', 'metal', 'cloth']
PLAIN = SMALL + ['worn', 'normal']
GLOW = {**INK, **{k: (112, 206, 214) for k in SMALL}}
DEEP.update({k: (16, 104, 116) for k in SMALL})
HOLD2 = .9                                                       # the ordinary ones are small, so fog may take less from them
FLOOR = dict(mag=14, metal=14, cloth=14, worn=22, normal=22)      # px: never lower than this on the screen
LEVEL = dict(mag=-1.6, metal=-1.6, cloth=-1.6, worn=-.6, normal=-.6, rare=0, special=1, unique=2)
TALL = dict(mag=.35, metal=.35, cloth=.35, worn=.9, normal=.9, rare=1.5, special=2.4, unique=3.8)
SIZE = dict(mag=.5, metal=.5, cloth=.5, worn=.8, normal=.8, rare=1., special=1.25, unique=1.6)
PUFF = dict(mag=.25, metal=.25, cloth=.25, worn=.5, normal=.5, rare=.75, special=1., unique=1.35)
FOG = dict(day=(250, (152, 156, 162)), fog=(60, (150, 154, 160)), night=(250, (22, 28, 36)))      # metres where 98 % is gone
LIGHT = dict(day='day', fog='day', night='fire')
HOLD = .55                                                       # a drop's own light never falls below this share in fog
_c = {}


def view(n):
    if n not in _c:
        m = json.load(open(S + n + '.json'))
        z = np.asarray(Image.open(f'{S}{n}_z.png'), float) / 65535 * 100
        z[z > 99.9] = 1e4
        day = np.asarray(Image.open(f'{S}{n}_day.png').convert('RGB'), float)
        X, Y = np.meshgrid((np.arange(1920) + .5) / 960 - 1, 1 - (np.arange(1080) + .5) / 540)
        inv = np.linalg.inv(np.array(m['m']))
        p = np.stack([X, Y, np.full_like(X, .5), np.ones_like(X)], -1) @ inv.T
        d = p[..., :3] / p[..., 3:] - np.array(m['cam'])
        d /= np.linalg.norm(d, axis=-1, keepdims=True)
        _c[n] = dict(m=m, z=z, day=day, night=np.asarray(Image.open(f'{S}{n}_night.png').convert('RGB'), float), w=np.array(m['cam']) + d * z[..., None], alb=(day.mean(-1) / 165).clip(0, 1.2))
    return _c[n]


def thru(z, l):
    return np.exp(-(z / FOG[l][0]) ** 2 * 3.912)


def pt(v, p):
    x, y, z = project(v['m']['m'], np.array([p], float))
    return x[0], y[0], float(np.linalg.norm(np.array(p) - np.array(v['m']['cam'])))


def fogged(v, l, a):
    t = thru(v['z'], l)[..., None]
    return a * t + np.array(FOG[l][1], float) * (1 - t)


def put(a, m, c, night):
    """m = 0..1 cover. By day it colours, at night it only adds light"""
    m, c = clip(m)[..., None], np.array(c, float)
    return a + (c - a).clip(0) * m if night else a * (1 - m) + c * m


def pool(v, a, k, at, R, s, l, hold):
    d = np.linalg.norm(v['w'] - np.array(at), axis=-1)
    f = np.exp(-(d / R) ** 2) * s * hold
    if l == 'night':
        return a + np.array(GLOW[k], float) * (f * v['alb'] * .85)[..., None]
    t = np.array(DEEP[k], float) / 255
    return a * (1 - f[..., None] * (1 - (.25 + .75 * t)) * 1.15).clip(0, 1)


def column(v, a, k, at, l, hold):
    """light standing in the frost over the thing"""
    H = TALL[k]
    x, y, z = pt(v, at)
    _, yt, _ = pt(v, (at[0], at[1], at[2] + H))
    ppm = (y - yt) / H
    H = max(H, FLOOR.get(k, 0) / ppm)
    yt = y - H * ppm
    Y, X = np.mgrid[0:1080, 0:1920]
    q = clip((y - Y) / (y - yt))
    w = max(.055 * ppm, 4.2) * (1 + .9 * q)
    r = np.random.default_rng(5)
    f = np.exp(-((X - x) / (w * 1.5)) ** 2) * (1 - q) ** 1.1 * (Y <= y + 1) * .40
    n = int(5200 * H / 2.4)                    # grains of frost that catch it: this is what he sees
    t = r.random(n) ** 1.35 * H
    g = np.array(at) + np.c_[r.normal(0, 1, n) * np.maximum(.05 + .035 * t, 3.2 / ppm), r.normal(0, .05, n), t]
    gx, gy, gz = project(v['m']['m'], g)
    gr = splat(gx, gy, r.random(n) ** 3 * (1 - t / H) ** .6, gz, max(.8, .0045 * ppm))
    f = f + clip(gr / (n / (H * max(.13, 8.3 / ppm) * ppm * ppm)) * 1.25) * .75
    wide = np.exp(-((X - x) / (w * 3.6)) ** 2) * (1 - q) ** 1.5 * (Y <= y + 1) * .20
    see = v['z'] > z - .25
    n = l == 'night'
    return put(a, clip(f * (.85 if n else .95) + wide) * see * hold, GLOW[k] if n else DEEP[k], n)


def lamp(v, a, k, at, l, hold):
    """a small lamp on the thing itself, no column"""
    x, y, z = pt(v, (at[0], at[1], at[2] + .12))
    Y, X = np.mgrid[0:1080, 0:1920]
    d = np.hypot(X - x, Y - y)
    see = (v['z'] > z - .5) | (v['z'] > 3.6) & (np.abs(Y - y) < 400) & (v['z'] > z * .55)
    n, s = l == 'night', SIZE[k] * (8.2 / z) ** .6
    a = put(a, (np.exp(-(d / (15 * s)) ** 2) * .55 + np.exp(-d / (30 * s)) * (.42 if n or l == 'fog' else .22)) * see * hold, GLOW[k] if n else DEEP[k], n)
    return put(a, clip(max(1.6, 4.2 * s) - d + .5) * see, [min(255, c + 40) for c in GLOW[k]], False)


def smoke(v, a, k, at, l, hold):
    """coloured smoke that leans with the wind"""
    r, n = np.random.default_rng(9), 90000
    s = PUFF[k]
    t = r.random(n) ** .8
    p = np.array(at) + np.c_[t ** 1.25 * 1.5 * s, np.zeros(n), t * 2.4 * s] + r.normal(0, 1, (n, 3)) * (.05 + .26 * t[:, None]) * s
    p[:, 0] += np.sin(t * 9) * .12 * t
    p[:, 2] = np.maximum(p[:, 2], at[2])
    x, y, z = project(v['m']['m'], p)
    ppm = abs(pt(v, at)[1] - pt(v, (at[0], at[1], at[2] + 1))[1])
    d = splat(x, y, 1 - .8 * t, z, max(1.4, .035 * ppm)) / (n / (ppm * ppm * 1.6 * s * s))
    f = (1 - np.exp(-d * 1.25)) * (v['z'] > pt(v, at)[2] - .25)
    n_ = l == 'night'                                             # smoke is not a lamp: at night it only shows as far as something lights it
    c = np.array(DEEP[k], float) * (.95 if not n_ else .62) + (np.array([70, 62, 60]) if not n_ else 0)
    return put(a, f * (.88 if not n_ else .62) * hold, c, False)


def ground(vn, l, how, night_fire=True, drops=None, only=None):
    v = view(vn)
    a = v['night' if l == 'night' else 'day'].copy()
    for k, at in v['m']['drops'].items():                         # what falls melts a dark hollow in the snow
        if k in RANK and (only is None or k in only):
            f = np.exp(-(np.linalg.norm((v['w'] - np.array(at))[..., :2], axis=-1) / .55) ** 4) * .30
            a = a * (1 - f[..., None])
    for k, x, y, z in v['m']['small']:
        f = np.exp(-(np.hypot(v['w'][..., 0] - x, v['w'][..., 1] - y) / .24) ** 4) * .26
        a = a * (1 - f[..., None])
    a = fogged(v, l, a)
    if how:
        spots = {**{k: at for k, at in v['m']['drops'].items() if k in RANK}, **{k: list(np.mean([q[1:] for q in v['m']['small'] if q[0] == k], 0)) for k in {q[0] for q in v['m']['small']}}}
        for k in sorted(spots, key=LEVEL.get):                    # one light for a heap of the same
            if only is None or k in only:
                at = spots[k]
                hold = max(float(thru(pt(v, at)[2], l)), HOLD2 if k in PLAIN else HOLD)
                i = LEVEL[k]
                if how == 'A':
                    a = column(v, pool(v, a, k, at, .55 + .13 * i, .62 + .08 * i, l, hold), k, at, l, hold)
                if how == 'B':
                    a = lamp(v, pool(v, a, k, at, .45 + .10 * i, .55, l, hold), k, at, l, hold)
                if how == 'C':
                    a = smoke(v, pool(v, a, k, at, .40, .35, l, hold), k, at, l, hold)
    im = Image.fromarray(a.clip(0, 255).astype('uint8'))
    return fire(im, v) if l == 'night' else im


def fire(im, v):
    r = np.random.default_rng(2)
    at = np.array(v['m']['fire'])
    tot = np.zeros((1080, 1920))
    ppm = abs(pt(v, at)[1] - pt(v, at + (0, 0, 1))[1])
    for k in range(8):
        q, an = .16 * np.sqrt(r.random()) * (k > 0), r.uniform(0, 6.3)
        hk, n = .75 * (1 if k == 0 else r.uniform(.4, .85)), 16000
        t = r.random(n) ** 1.25
        prof = np.sin(np.pi * np.clip(t * .8 + .2, 0, 1)) ** .9 * (1 - t) ** .3
        p = at + np.c_[np.cos(an) * q + r.normal(0, .42, n) * .12 * prof + np.sin(t * 5 + k) * .08 * t, np.full(n, np.sin(an) * q), .08 + t * hk]
        x, y, z = project(v['m']['m'], p)
        tot += splat(x, y, 1 - t * .55, z, 1.5) / (n / (hk * .12 * ppm * ppm)) * 1.35
    d = clip(tot * .6) * (v['z'] > pt(v, at)[2] - .7)
    c = np.dstack([np.interp(d, [0, .15, .5, 1], [150, 235, 255, 255]), np.interp(d, [0, .15, .45, .75, 1], [22, 78, 140, 200, 236]), np.interp(d, [0, .3, .7, 1], [4, 14, 60, 160])])
    al = (clip(d * 1.7) ** 1.15)[..., None]
    g = np.asarray(im, float) + ND.gaussian_filter(d, .16 * ppm)[..., None] * np.array([90, 38, 8.])
    return Image.fromarray((g * (1 - al) + c * al).clip(0, 255).astype('uint8'))


# ---------------------------------------------------------------- names and signs
def wide(s, px):
    return int(ImageFont.truetype(U.S.B612, px * 4).getlength(s) / 4)


def notches(im, x, y, k, c, w=7):
    """1 to 4 cuts: the grade for eyes that do not tell the colours apart"""
    d = ImageDraw.Draw(im)
    n = GRADE[k]
    for i in range(n):
        d.rectangle([x + i * (w + 3), y, x + i * (w + 3) + w - 1, y + 3], fill=c)
    return n * (w + 3) - 3


def plate(im, k, x, y, light, key=False, name=None, px=20, side='m'):
    """dark steel, the name in its colour, the rank as cuts. x = middle, or its right side"""
    s = name or NAME[k]
    w, H = wide(s, px) + 26 + (34 if key else 0), 40
    x0 = int(x - w / 2 if side == 'm' else x - w)
    U._worn.clear()
    lay(im, nine(cut('tile_b', 0, 0, 69, 69), w, H, 9), x0, y, light)
    if key:
        T.words(im, x0 + 23, y + 18, 'F', 20, WHITE, light, 'm', False, name='key')
        ImageDraw.Draw(im).line([x0 + 37, y + 9, x0 + 37, y + H - 10], fill=(96, 100, 106))
    T.words(im, x0 + (w + (34 if key else 0)) / 2, y + 17, s, px, INK[k], light, 'm', False, name='n ' + k)
    n = GRADE[k]
    notches(im, int(x0 + (w + (34 if key else 0)) / 2 - (n * 10 - 3) / 2), y + 31, k, INK[k])
    return x0, w


def names(im, vn, l, how, key='rare', only=None):
    v = view(vn)
    done = []
    for k in RANK:
        if k not in v['m']['drops'] or (only and k not in only):
            continue
        at = v['m']['drops'][k]
        x, y, _ = pt(v, (at[0], at[1], at[2] + .45))
        y = int(y) - 44
        w = wide(NAME[k], 20) + 26 + (34 if k == key else 0)
        while any(abs(x - a) < (w + b) / 2 + 4 and abs(y - c) < 44 for a, b, c in done):
            y -= 4
        done.append((x, w, y))
        plate(im, k, x, y, LIGHT[l], k == key)
    return im


def glyph(k, s=26):
    m = Image.new('L', (s * 4, s * 4))
    d = ImageDraw.Draw(m)
    q = lambda *p: [c * s * 4 / 24 for c in p]
    if k == 'mag':
        d.polygon(q(8, 3, 16, 3, 18, 21, 10, 21), fill=255)
        for y in (7, 11, 15):
            d.line(q(10.5 + y * .1, y, 14.5 + y * .1, y), fill=0, width=5)
    if k == 'metal':
        d.polygon(q(2, 14, 9, 5, 21, 8, 22, 13, 14, 12, 11, 20, 4, 19), fill=255)
        d.ellipse(q(8, 9, 11, 12), fill=0)
    if k == 'cloth':
        d.polygon(q(3, 6, 12, 4, 21, 7, 20, 14, 21, 19, 16, 17, 13, 20, 9, 17, 4, 19, 5, 12), fill=255)
        d.line(q(8, 7, 9, 15), fill=0, width=5)
    return m.resize((s, s), LS)


SM = (200, 206, 212)


def signs(im, vn, l):
    v, by = view(vn), {}
    for k, *p in v['m']['small']:
        by.setdefault(k, []).append(p)
    for k, p in by.items():                                       # one sign for a heap of the same
        c = np.mean(p, 0)
        x, y, _ = pt(v, (c[0], c[1], c[2] + .18))
        T.mark(im, glyph(k), x - 13, y - 30, SM, LIGHT[l], True, 's ' + k)
    return im


def ticks(im, vn, l):
    """far away: no names, a small cut over each piece of gear"""
    v = view(vn)
    for k in RANK:
        at = v['m']['drops'].get(k)
        if at:
            x, y, _ = pt(v, (at[0], at[1], at[2] + .5))
            m = Image.new('L', (48, 40))
            ImageDraw.Draw(m).polygon([(4, 8), (44, 8), (24, 34)], fill=255)
            T.mark(im, m.resize((12, 10), LS), x - 6, y - 10, INK[k], LIGHT[l], True, 't ' + k)
    return im


def near(l, how, key=None):
    return signs(names(ground('near', l, how), 'near', l, how, key), 'near', l)


def far(l, how):
    return ticks(ground('far', l, how), 'far', l)


# ---------------------------------------------------------------- the one sheet
F_ = lambda px, b=False: ImageFont.truetype('C:/Windows/Fonts/' + ('arialbd.ttf' if b else 'arial.ttf'), px)
HOW = dict(A=('A  Light in the frost   (my pick)', ['Height should show over a fold (reasoned, not drawn). Weakest:', 'the genre\'s own sign, many look like a fair, B is clearer in fog.']),
           B=('B  A lamp on the thing', ['Quiet, and very clear on flat snow. Weakest: a fold hides', 'it, and it can be taken for the eye of a live machine.']),
           C=('C  Coloured smoke', ['Strong by day. Weakest: breaks the rule: small drops are', 'lost in fog at 30 m. Faint at night, and wind blows it away.']))


def three():
    im = Image.new('RGB', (1920, 1080), (18, 20, 24))
    d = ImageDraw.Draw(im)
    d.text((24, 14), 'What falls on the ground: three directions', font=F_(34, True), fill=(236, 238, 242))
    d.text((24, 58), 'Mock-up, not the game. Weak points first: nothing drops gear today, ranks and these names do not exist yet, and this many at once is forced.', font=F_(21), fill=(176, 182, 190))
    x0, W_, y0, H_ = 78, 608, 196, 262
    for i, h in enumerate('ABC'):
        x = x0 + i * (W_ + 8)
        d.text((x, 94), HOW[h][0], font=F_(26, True), fill=(236, 238, 242))
        for j, t in enumerate(HOW[h][1]):
            d.text((x, 128 + 25 * j), t, font=F_(20), fill=(176, 182, 190))
        for j, l in enumerate(('day', 'night', 'fog')):
            y = y0 + j * (H_ + 6)
            a = near(l, h).crop((655, 330, 1345, 330 + round(H_ * 690 / 400))).resize((400, H_), LS)
            b = far(l, h).crop((880, 400, 1140, 400 + round(H_ * 260 / 204))).resize((204, H_), LS)
            im.paste(a, (x, y))
            im.paste(b, (x + 404, y))
            for t, xx in (('5 m', x + 8), ('30 m', x + 412)):
                d.text((xx, y + H_ - 26), t, font=F_(18, True), fill=(240, 240, 240), stroke_width=2, stroke_fill=(20, 22, 26))
    for j, t in enumerate(('Day', 'Night, by the fire', 'Fog, 60 m')):
        q = Image.new('RGB', (H_, 40), (18, 20, 24))
        ImageDraw.Draw(q).text((H_ / 2, 20), t, font=F_(24, True), fill=(236, 238, 242), anchor='mm')
        im.paste(q.rotate(90, expand=True), (22, y0 + j * (H_ + 6)))
    y = 1012
    x = 78
    for k in FOUR:
        plate(im, k, x + 90, y, 'day', name=k.capitalize())
        x += 160
    d.text((x + 24, y - 2), 'The same colours and cuts in all three. The cuts, 1 to 4, are for eyes that do not tell the colours apart.', font=F_(20), fill=(200, 205, 212))
    d.text((x + 24, y + 24), 'Your colours. Ammo and materials have no grade and keep the low teal light.', font=F_(20), fill=(200, 205, 212))
    im.save(OUT + '/1_three_directions_1080p.png')


def gather(im, l, rows):
    """what he just took: right edge, over the injector clock, newest lowest, gone after 3 s"""
    y = 888 - 40
    for k, t in reversed(rows):
        if k in RANK:
            plate(im, k, 1920, y, LIGHT[l], name=t, side='r')
        else:
            w = 40 + wide(t, 20) + 14
            U._worn.clear()
            lay(im, nine(cut('tile_b', 0, 0, 69, 69), w, 40, 9), 1920 - w, y, LIGHT[l])
            T.mark(im, glyph(k), 1920 - w + 9, y + 7, SM, LIGHT[l], False, 'g ' + k)
            T.words(im, 1920 - w + 38 + wide(t, 20) / 2, y + 20, t, 20, WHITE, LIGHT[l], 'm', False, name='g ' + t)
        y -= 46
    return im


def hud(im, l, spare=3, forced=True):
    old = U.screen
    U.screen = lambda *a, **k: old(*a, **{**k, 'spare': spare})
    try:
        im = whole(im, LIGHT[l], ['fire'] if l == 'night' else [], -14 if l == 'night' else -6, (-90, 1, 0), .62 if l == 'night' else .5, .8)
    finally:
        U.screen = old
    return label(im, 24, 22, ['Mock-up, not the game' + (': this many at once is forced' if forced else '')])


def full():
    hud(near('night', 'A'), 'night').save(OUT + '/2_pick_5m_night_1080p.png')
    hud(near('day', 'A'), 'day').save(OUT + '/3_pick_5m_day_1080p.png')
    hud(far('fog', 'A'), 'fog').save(OUT + '/4_pick_30m_fog_1080p.png')
    hud(far('night', 'A'), 'night').save(OUT + '/5_pick_30m_night_1080p.png')


def pick():
    for l, n in (('night', 6), ('day', 8)):
        a = signs(names(ground('body', l, 'A'), 'body', l, 'A', 'rare'), 'body', l)
        hud(a, l, forced=False).save(f'{OUT}/{n}_searched_{l}_1080p.png')
        b = signs(ground('taken', l, 'A'), 'taken', l)
        gather(hud(b, l, 5, False), l, [('mag', '+2'), ('rare', NAME['rare'])]).save(f'{OUT}/{n + 1}_taken_{l}_1080p.png')


# ---------------------------------------------------------------- measured
def lab(a):
    a = np.asarray(a, float) / 255
    a = np.where(a > .04045, ((a + .055) / 1.055) ** 2.4, a / 12.92) @ np.array([[.4124, .3576, .1805], [.2126, .7152, .0722], [.0193, .1192, .9505]]).T / np.array([.9505, 1, 1.089])
    f = np.where(a > .008856, np.cbrt(a), 7.787 * a + 16 / 116)
    return np.stack([116 * f[..., 1] - 16, 500 * (f[..., 0] - f[..., 1]), 200 * (f[..., 1] - f[..., 2])], -1)


def measure():
    print('30 m: screen points that differ clearly (dE > 12) from the same picture without the sign; and the strongest dE')
    for l in ('day', 'night', 'fog'):
        z = lab(ground('far', l, None))
        for h in 'ABC':
            for k in ['mag', 'normal'] + GOOD:
                e = np.linalg.norm(lab(ground('far', l, h, only=[k])) - lab(ground('far', l, None, only=[k])), axis=-1)
                print(l, h, k, int((e > 12).sum()), round(float(np.percentile(e[e > 2], 99)) if (e > 2).any() else 0))
    M = dict(normal=np.eye(3), red_weak=np.array([[.152, 1.053, -.205], [.115, .786, .099], [-.004, -.048, 1.052]]), green_weak=np.array([[.367, .861, -.228], [.280, .673, .047], [-.012, .043, .969]]))
    for n, m in M.items():
        q = {}
        for k, c in dict(teal=GLOW['mag'], heat=(232, 138, 40), danger=(242, 92, 74), **{g: INK[g] for g in FOUR}).items():
            u = np.array(c) / 255
            u = np.where(u > .04045, ((u + .055) / 1.055) ** 2.4, u / 12.92) @ m.T
            u = clip(u)
            q[k] = lab(np.where(u > .0031308, 1.055 * u ** (1 / 2.4) - .055, 12.92 * u) * 255)
        print(n, sorted((round(float(np.linalg.norm(q[a] - q[b]))), a, b) for i, a in enumerate(q) for b in list(q)[i + 1:] if {a, b} != {'heat', 'danger'})[:6])


def colours():
    """the four colours alone: near and far, in the three lights"""
    im = Image.new('RGB', (1920, 1080), (18, 20, 24))
    d = ImageDraw.Draw(im)
    d.text((24, 14), 'The four colours, near and far', font=F_(34, True), fill=(236, 238, 242))
    d.text((24, 58), 'Mock-up, not the game. Large: 5 m. Small: 30 m, twice its size on the screen. The light is direction A.', font=F_(21), fill=(176, 182, 190))
    for j, l in enumerate(('day', 'fog', 'night')):
        n, f = names(ground('near', l, 'A'), 'near', l, 'A', None), ground('far', l, 'A')
        for i, k in enumerate(FOUR):
            x, y = 78 + i * 460, 140 + j * 310
            px, py, _ = pt(view('near'), view('near')['m']['drops'][k])
            qx, qy, _ = pt(view('far'), view('far')['m']['drops'][k])
            im.paste(n.crop((int(px - 150), int(py - 235), int(px + 150), int(py + 65))), (x, y))
            im.paste(f.crop((int(qx - 37), int(qy - 110), int(qx + 38), int(qy + 40))).resize((150, 300), LS), (x + 304, y))
            if not j:
                d.text((x, y - 36), k.capitalize(), font=F_(26, True), fill=INK[k])
    for j, t in enumerate(('Day', 'Fog, 60 m', 'Night, by the fire')):
        q = Image.new('RGB', (300, 40), (18, 20, 24))
        ImageDraw.Draw(q).text((150, 20), t, font=F_(24, True), fill=(236, 238, 242), anchor='mm')
        im.paste(q.rotate(90, expand=True), (22, 140 + j * 310))
    im.save(OUT + '/0_four_colours_1080p.png')


if __name__ == '__main__':
    for f in sys.argv[1:] or ['three']:
        globals()[f]()
