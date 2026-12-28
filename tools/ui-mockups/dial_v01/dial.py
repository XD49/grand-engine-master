"""The weather dial, UI-TOP-1 option E, and its small wind dial. A mock-up piece in Art's own method: real relief, Art's metal maps, Art's light.
   python dial.py <map folder> [names]   then render with ArtSource/UI/Hud3D/v02/render_hud.py and v03/finish.py (see build.sh). Nothing in Art's folder is changed."""
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '../../../ArtSource/UI/Hud3D/v02'))
import numpy as np
from scipy import ndimage as ND
from shape import Piece, fbm, clip, lin

BIG = dict(w=144, h=150, cx=72, cy=66, R=62, r=52, sweep=120, tip=43, tail=14, hub=5.2, seed=43)
SMALL = dict(w=75, h=75, cx=37.5, cy=38, R=31, r=25.5, sweep=100, tip=20, tail=7, hub=3.2, seed=57)
rad = np.radians


def polar(p, g):
    x, y = p.X - g['cx'], p.Y - g['cy']
    return np.hypot(x, y), np.degrees(np.arctan2(x, -y))                    # 0 = straight up, + = to the right


def body(g, big):
    p = Piece(g['w'], g['h'], 24, g['seed'])
    d, an = polar(p, g)
    R, r = g['R'], g['r']
    p.up(p.cb(0, 0, g['w'], g['h'] + 24, 7), 9, 2.4)
    p.up(d - R - 2.2, 10.2, 1.2)                                            # a flat ring under the bezel, then the turned brass rim
    m = (R + r) / 2
    p.tube(d - m, 15.5, (R - r) / 2)
    p.up(np.abs(d - r - 1.3) - 1.3, 13.2, .8)
    p.H = np.where(d < r, 3.2, p.H)
    ring = (d > r - .2) & (d < R + .4)
    p.brass = ring * 1.
    p.hit = np.maximum(p.hit, clip(1.4 - np.abs(d - R + 1) / 1.6) * clip((fbm(p.sh, 16, 5, 2) - .45) * 5) * .8)
    w, h = g['w'], g['h']
    if big:
        for x, y, k in ((8, 8, 'hex'), (136, 8, 'slot'), (8, 124, 'slot'), (136, 124, 'hex'), (22, 141, 'rivet'), (122, 141, 'gone')):
            p.bolt(x, y, 2.6, 1.7, False, k)
        p.up(p.cb(33, 112, 78, 34, 4), 16.5, 1.6)                           # the number's own little plate, bolted over the rim
        p.window(38, 117, 68, 24, 4., 4, 2.8)
        p.calm(42, 118, 60, 22, .08, 3)
        p.weld(4, 60, 4, 84, 1.1)
        p.bend(144, 0, 20, -2, 2, 1.5)
    else:
        for x, y, k in ((6, 6, 'slot'), (69, 6, 'hex'), (6, 69, 'hex'), (69, 69, 'rivet')):
            p.bolt(x, y, 2.3, 1.6, False, k)
    p.grind(4 if big else 2)
    p.ice(.8, 1.6)
    p.H = np.where(d < r - .3, 3.2, p.H); p.iced = np.where(d < r, 0, p.iced)
    if big:
        p.H = np.where((d < r) & (p.cb(33, 112, 78, 34, 4) < 0), 16, p.H)
    p.maps()
    n, f, c = fbm(p.sh, 26, 9, 3), fbm(p.sh, 5, 10, 3), fbm(p.sh, 9, 11, 3)
    b = p.brass * (1 - p.iced.clip(0, 1)) * (d > r - .2) * (1 - (p.cb(33, 112, 78, 34, 4) < 0 if big else 0))
    dull = b * (1 - .80 * clip((c - .50) * 5))                              # old brass: brown in the hollows, a little yellow where hands touch it
    p.C = p.C * (1 - dull[..., None]) + (lin((88, 78, 58)) * (.45 + .75 * n[..., None]) * (.7 + .6 * f[..., None])) * dull[..., None]
    p.M, p.R = np.maximum(p.M * (1 - b), dull * .6), p.R * (1 - dull) + (.40 + .25 * f) * dull
    # the face: enamel gone grey and yellow, damp stains from the rim, chips down to rust
    k = clip((r - .4 - d) * 2) * (1 - (p.cb(33, 112, 78, 34, 4) < .3 if big else 0))
    e = lin((122, 119, 108)) * (.74 + .40 * n[..., None])
    st = clip((d / r - .62 + (n - .5) * .9) * 2.2) * (.45 + .55 * f)
    low = clip((p.Y - g['cy']) / r * .8 + (n - .5) * 1.1)
    e = e * (1 - (st * .62)[..., None]) + lin((72, 60, 42)) * (st * .62)[..., None]
    e = e * (1 - (low * .45)[..., None]) + lin((62, 54, 42)) * (low * .45)[..., None]
    tide = np.exp(-((d - r * (.70 + .22 * (n - .5))) / .8) ** 2) * clip((fbm(p.sh, 18, 12, 2) - .45) * 5)
    e = e * (1 - (tide * .4)[..., None]) + lin((66, 46, 28)) * (tide * .4)[..., None]
    ink = np.zeros(p.sh)
    arc = lambda a, w: np.abs((an - a + 180) % 360 - 180) * np.pi / 180 * d - w
    S = g['sweep']
    if big:
        for i, a in enumerate(np.linspace(-S, S, 33)):                      # one mark each 2.5 degrees of cold, long at each 10
            L = i % 4 == 0
            if i != 16:
                ink = np.maximum(ink, clip(-(np.maximum(arc(a, .95 if L else .5), np.abs(d - (r - (9 if L else 7.6))) - (4.6 if L else 3.0))) * 3 + .5) * (.96 if L else .85))
        ink = np.maximum(ink, clip(-(np.abs(d - (r - 4.2)) - .45) * 3 + .5) * (np.abs(an) < S + .4) * .8)
        z = np.maximum(arc(0, 2.5), np.abs(d - (r - 12)) - 8)              # zero: a long broad mark, straight up
        ink = np.maximum(ink, clip(-z * 3 + .5))
        for t, a in (('40', -S), ('20', -S / 2), ('20', S / 2), ('40', S)):
            q = r - 20
            ink = np.maximum(ink, p.glyphs(t, g['cx'] + np.sin(rad(a)) * q - 6.2, g['cy'] - np.cos(rad(a)) * q - 6.8, 10.5) * .86)
    else:                                                                   # the wind: a wedge that grows from still to storm
        t = clip((an + S) / (2 * S))
        ink = clip(-(np.abs(d - (r - 6.6)) - (.9 + 2.6 * t)) * 3 + .5) * (np.abs(an) < S)
        gap = np.abs(((an + S) % 50 + 25) % 50 - 25) * np.pi / 180 * d
        ink = ink * clip((gap - .8) * 2 + (t < .02))
    ink = ink * np.maximum(clip((fbm(p.sh, 7, 21, 3) - .22) * 7), (np.abs(an) < 12) * .9 * big)                       # print worn off in places
    e = e * (1 - ink[..., None] * .95) + lin((17, 18, 20)) * ink[..., None] * .95
    chip = clip((np.maximum(clip(1 - np.abs(d - r) / 5), clip((fbm(p.sh, 30, 31, 2) - .66) * 6) * .75 * (d > r * .35)) * .8 + (fbm(p.sh, 6, 32, 3) - .5) * 1.5 - .70) * 9) * (np.minimum(np.abs(an), 99) > 14) * (1 - ink)
    e = e * (1 - chip[..., None]) + lin((50, 34, 25)) * (.6 + .8 * f[..., None]) * chip[..., None]
    sh = clip(1 - (r - d) / 5.5) * clip(.4 - (p.X - g['cx'] + p.Y - g['cy']) / (r * 1.6))   # dirt in the corner under the rim
    e = e * (1 - sh[..., None] * .55)
    p.C = p.C * (1 - k[..., None]) + clip(e) * k[..., None]
    p.M *= 1 - k
    p.R = p.R * (1 - k) + (.52 + .25 * st) * k
    p.H = p.H - chip * k * .35
    return p


def needle(g, a, big):
    """thin blued steel, a little rust, on a brass cap. It stands 5 px over the face, so its shadow is real"""
    p = Piece(g['w'], g['h'], 24, 5)
    x, y = p.X - g['cx'], p.Y - g['cy']
    u, v = x * np.sin(rad(a)) - y * np.cos(rad(a)), x * np.cos(rad(a)) + y * np.sin(rad(a))
    s = 1 if big else .9
    w = np.where(u > 0, 3.2 - 1.5 * clip(u / g['tip']), 1.5 + .9 * clip(-u / g['tail'])) * s
    m = np.maximum(np.abs(v) - w, np.maximum(u - g['tip'], -u - g['tail']))
    d = np.hypot(x, y)
    p.H = np.where(m < 0, 8 + np.clip(-m, 0, 1.2) * .5, p.H)
    p.H = np.where(d < g['hub'], np.maximum(p.H, 9 + np.sqrt(np.maximum(g['hub'] ** 2 - d * d, 0)) * .55), p.H)
    f = fbm(p.sh, 5, 8, 3)[..., None]
    c = lin((8, 9, 11)) * (.8 + .4 * f)
    c = c * (1 - clip((f - .55) * 5) * .5) + lin((56, 34, 24)) * clip((f - .55) * 5) * .5
    h = (d < g['hub'])[..., None]
    c = np.where(h, lin((84, 76, 60)) * (.6 + .7 * f), c)
    p.C, p.M, p.R, p.see = clip(c), np.where(h[..., 0], .55, 0.), np.full(p.sh, .85), np.ones(p.sh)
    return p


def lens(g, big):
    """what the glass adds: the window light, dust, one crack. finish.py turns black into clear"""
    p = Piece(g['w'], g['h'], 24, 7)
    d, an = polar(p, g)
    r = g['r']
    m = (d < r + .6) & (True if not big else p.cb(33, 112, 78, 34, 4) > 0)
    p.H = np.where(m, 14 + 9 * (r / 52) * np.sqrt(np.maximum(1 - (d / (r * 1.25)) ** 2, 0)), -1.)
    n, f, l = fbm(p.sh, 22, 3, 3), fbm(p.sh, 4, 4, 2), fbm(p.sh, 60, 6, 2)
    A, c = np.zeros(p.sh), np.zeros(p.sh + (3,))

    def on(col, q):
        nonlocal A, c
        q = clip(q) * m
        c = c * (1 - q[..., None]) + lin(col) * q[..., None]
        A = A * (1 - q) + q
    on((10, 11, 12), clip((d / r - .90) * 8) * .55)
    on((58, 52, 42), clip(1 - (r - d) / (2 + 7 * n * clip(.5 + (p.Y - g['cy']) / r))) * .7)
    on((176, 190, 202), np.exp(-((d - r * .80) / (r * .055)) ** 2) * clip(1 - np.abs(an + 48) / 34) * .42 * (.6 + .5 * l))
    on((150, 166, 180), np.exp(-((d - r * .88) / (r * .035)) ** 2) * clip(1 - np.abs(an - 135) / 24) * .25)
    on((92, 92, 86), clip((n - .60) * 5) * (.3 + .7 * f) * .28)
    g2 = np.random.default_rng(12)
    from PIL import Image, ImageDraw
    sc = Image.new('L', (p.sh[1], p.sh[0]))
    D = ImageDraw.Draw(sc)
    for _ in range(26 if big else 10):
        x, y, L, q = g2.uniform(0, p.sh[1]), g2.uniform(0, p.sh[0]), g2.uniform(12, 90), g2.normal(.6, .5)
        D.line([(x, y), (x + L * np.cos(q), y + L * np.sin(q))], fill=int(g2.uniform(60, 220)))
    on((170, 178, 184), ND.gaussian_filter(np.asarray(sc, float) / 255, .6) * .5)
    p.C, p.M, p.R, p.see = c, np.zeros(p.sh), np.clip(.12 + A * .5, .05, .8), A
    return p


VALS = (-40, -34, -30, -26, -18, -15, -10, -9, -8, 0, 8)
WINDS = (0, 10, 20, 30, 40, 50, 55, 75, 90, 100)
ALL = dict(dial=lambda: body(BIG, True), wdial=lambda: body(SMALL, False), glass_dial=lambda: lens(BIG, True), glass_wdial=lambda: lens(SMALL, False))
ALL.update({f'needle_{v}': (lambda v=v: needle(BIG, v / 40 * BIG['sweep'], True)) for v in VALS})
ALL.update({f'wneedle_{v}': (lambda v=v: needle(SMALL, (v / 50 - 1) * (SMALL['sweep'] - 6), False)) for v in WINDS})
if __name__ == '__main__':
    O, *names = sys.argv[1:]
    os.makedirs(O, exist_ok=True)
    for n, f in ALL.items():
        if not names or n in names:
            p = f()
            p.save(f'{O}/{n}.npz')
            print(n, p.sh, bool(np.isnan(p.C).any()), flush=True)
