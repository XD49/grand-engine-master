"""Wear for everything UI draws: nothing on his screen is clean or new (director, 12-23). Every mark has a cause:
   scratches = grit under his glove when he wipes the glass; dirt = the rim and corners, where the glove does not reach;
   frost = the cold, gone by a fire; dead specks and uneven light = old phosphor; chipped paint = years of hands."""
import numpy as np
from PIL import Image, ImageDraw
from ui_look_1 import blur


def cloud(w, h, cell, seed, deep=3):
    """soft noise, 0 to 1"""
    r, o, k = np.random.default_rng(seed), np.zeros((h, w)), 0
    for i in range(deep):
        c = max(1.5, cell / 2 ** i)
        g = Image.fromarray((r.random((int(h / c) + 3, int(w / c) + 3)) * 255).astype('uint8'))
        o += np.asarray(g.resize((w, h), Image.BICUBIC), float) / 255 / 2 ** i
        k += 1 / 2 ** i
    o /= k
    return np.clip((o - o.min()) / max(1e-6, o.max() - o.min()), 0, 1)


def scratches(w, h, seed, n, long=.5, q=3):
    """thin arcs, most of them one way: a hand wipes the same way each time"""
    r = np.random.default_rng(seed)
    m = Image.new('L', (w * q, h * q))
    d = ImageDraw.Draw(m)
    s = max(w, h)
    for i in range(n):
        x, y, a = r.uniform(0, w), r.uniform(0, h), np.radians(r.normal(-28, 16))
        ln, bend, v = s * long * r.uniform(.25, 1), r.uniform(-.5, .5), int(r.uniform(60, 235))
        p = []
        for t in np.linspace(-.5, .5, 9):
            b = a + bend * t
            p.append(((x + np.cos(b) * ln * t) * q, (y + np.sin(b) * ln * t) * q))
        d.line(p, fill=v, width=q if i % 4 == 0 else max(1, q - 1))
    return np.asarray(m.resize((w, h), Image.LANCZOS), float) / 255 * (.35 + .65 * cloud(w, h, max(6, s / 9), seed + 5))


def rimdist(w, h, round_=False):
    """0 at the edge, 1 a fifth of the way in"""
    y, x = np.mgrid[0:h, 0:w]
    if round_:
        return np.clip((min(w, h) / 2 - np.hypot(x - w / 2 + .5, y - h / 2 + .5)) / (min(w, h) * .1), 0, 1)
    k = np.minimum(np.minimum(x, w - 1 - x), np.minimum(y, h - 1 - y))
    return np.clip(k / (min(w, h) * .22), 0, 1)


def over(a, c, b):
    """b (h w 4, 0 to 1 alpha) on a"""
    na = c + a[..., 3] * (1 - c)
    rgb = (np.array(b, float) * c[..., None] + a[..., :3] * (a[..., 3] * (1 - c))[..., None]) / np.maximum(na, 1e-6)[..., None]
    return np.dstack([rgb, na])


def glasswear(w, h, seed, amount=1.0, frost=.0, round_=False, n=None):
    """a clear picture to lie on top of a window"""
    a = np.zeros((h, w, 4))
    e, c = 1 - rimdist(w, h, round_), cloud(w, h, max(8, min(w, h) / 5), seed)
    a = over(a, np.clip(e * (.35 + .9 * c), 0, 1) * .46 * amount, (58, 51, 42))                         # dirt
    a = over(a, np.clip((cloud(w, h, max(10, min(w, h) / 2.2), seed + 1) - .5) * 2, 0, 1) * .10 * amount, (150, 158, 164))     # a greasy smear
    sc = scratches(w, h, seed + 2, n or max(4, int(3 + (w * h) ** .5 / 11)))
    a = over(a, np.roll(sc, 1, 0) * .45 * amount, (0, 0, 0))
    a = over(a, sc * .42 * amount, (196, 208, 216))
    if frost:
        y = np.arange(h)[:, None] / h
        q = min(w, h)
        c1, c2 = cloud(w, h, max(4, q / 16), seed + 4), cloud(w, h, 2.4, seed + 6, 2)
        f = np.clip(e ** 1.6 * 1.15 - (.52 if round_ else .74) + (c1 - .5) * .9 + (c2 - .5) * .55 - y * .5, 0, 1)
        a = over(a, np.clip(f * 2.2, 0, 1) * (.45 + .5 * c2) * frost, (206, 217, 225))
    if round_:
        yy, xx = np.mgrid[0:h, 0:w]
        a[..., 3] *= np.clip(min(w, h) / 2 - np.hypot(xx - w / 2 + .5, yy - h / 2 + .5), 0, 1)
    return a


def sheet(a):
    return Image.fromarray(np.dstack([np.clip(a[..., :3], 0, 255), np.clip(a[..., 3], 0, 1) * 255]).round().astype('uint8'), 'RGBA')


def tube(im, seed):
    """a number behind glass: uneven phosphor, a few dead specks"""
    v = np.asarray(im, float).copy()
    h, w = v.shape[:2]
    v[..., :3] *= (.86 + .24 * cloud(w, h, max(5, h * .5), seed))[..., None]
    s = cloud(w, h, 2.6, seed + 1, 1)
    v[..., 3] *= np.where((s > .945) & (h > 24), .35, 1)
    return Image.fromarray(np.clip(v, 0, 255).round().astype('uint8'), 'RGBA')


def paint(im, seed, bite=1.0):
    """a word or a sign painted on metal: chipped, dirty. bite 0 = only dirty, for the smallest"""
    v = np.asarray(im, float).copy()
    h, w = v.shape[:2]
    c = cloud(w, h, max(6, h * .45), seed)
    v[..., :3] *= ((.76 if bite == 1 else .84 if bite else .93) + .24 * c)[..., None] * np.array([1, .985, .95])
    if bite:
        s = cloud(w, h, 4.5, seed + 1, 2)
        v[..., 3] *= 1 - .80 * bite * np.clip((s - .74) * 9, 0, 1) * (v[..., :3].max(-1) > 90)
    return Image.fromarray(np.clip(v, 0, 255).round().astype('uint8'), 'RGBA')


def thing(im, seed):
    """a carried thing: soot and dirt in patches, some rime on top"""
    v = np.asarray(im, float).copy()
    h, w = v.shape[:2]
    y = np.linspace(0, 1, h)[:, None]
    c = np.clip(cloud(w, h, max(8, w * .4), seed) * (.35 + .75 * y) * 1.25 - .12, 0, 1)      # soot, more of it low down where it is set down
    v[..., :3] *= 1 - c[..., None] * np.array([.44, .47, .51])
    sc = scratches(w, h, seed + 1, 7, .35)[..., None]
    v[..., :3] = v[..., :3] * (1 - .30 * np.roll(sc, 1, 0)) + (200 - v[..., :3]).clip(0) * .22 * sc      # scuffs
    v[..., :3] *= (.90 + .16 * cloud(w, h, 3, seed + 2, 1))[..., None]
    return Image.fromarray(np.clip(v, 0, 255).round().astype('uint8'), 'RGBA')
