"""UI-MAP-2: the sweep map as an old, nearly broken radar tube. Pictures only.
   python ui_map_2.py [1234g]   -> reports/ui/ui-map-2/   (g = a moving picture into the folder in UI_MAP_2_GIF)
   Everything is drawn on a coarse grid of dots first, then each dot becomes a spot of light.
   TRUST holds the marks no fault may remove: him, his home, any machine that is heard, and north."""
import os
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
import ui_night_1 as N
import ui_ammo_2 as A
import ui_body_1 as B
import ui_state_1 as S
import ui_look_1 as L
import ui_tube_1 as T
import ui_frame_1 as F
import ui_worn as WN
sys.path.insert(0, os.path.join(N.ROOT, 'ArtSource/UI/Hud3D/v01'))
import compose as C                                     # Art's rendered ring
from ui_state_1 import WHITE, OR, PALE
from ui_look_1 import put, blur
from ui_tube_1 import NAMES

OUT = os.path.join(N.ROOT, 'reports/ui/ui-map-2')
X0, Y0, R = T.RCX, T.RCY, T.TUBE                        # middle and radius of the glass, px
RED = (242, 92, 74)
LIGHTS = F.LIGHTS
#          dot px, metres it hears, dim side, dead patch, marks that miss a turn, jitter, static, name
GRADE = {1: dict(px=6, reach=80, dull=.45, dead=True, drop=True, jit=1, grain=.012, burn=1.0, dirt=1.0, name='nearly broken'),
         2: dict(px=5, reach=120, dull=.32, dead=False, drop=True, jit=1, grain=.007, burn=.75, dirt=.9, name='worn'),
         3: dict(px=4, reach=160, dull=.22, dead=False, drop=False, jit=0, grain=.003, burn=.5, dirt=.75, name='best')}
BITS = {'him': ('...#...', '...#...', '..###..', '..###..', '.#####.', '.#####.', '###.###', '##...##'),
        'fire': ('...#...', '..##...', '..###.#', '.######', '#######', '###.###', '##...##', '.##.##.'),
        'raider': ('...#...', '...#...', '..###..', '..###..', '.#####.', '.##.##.', '##...##'),
        'wreck': ('..##...##.', '.###..####', '####.#####', '###...####', '####.####.'),
        'metal': ('#####', '#...#', '#...#', '#...#', '#####'), 'warm': ('.###.', '#####', '#####', '#####', '.###.'),
        'sled': ('.######..', '.######.#', '........#', '#########'), 'mast': ('#.....#', '.#...#.', '#..#..#', '...#...', '...#...', '..###..', '..###..')}
COL = {'him': WHITE, 'fire': OR, 'raider': RED, 'warm': OR}
TRUST = ('him', 'fire', 'raider')
CAMP = [('fire', 13, 17), ('wreck', -40, 45), ('metal', 20, -55), ('sled', -14, -20), ('warm', 44, 58), ('raider', 60, -26)]
BLIZ = CAMP[:-1] + [('raider', 27, -14)]
AT = (-13, -17)
UNDER = [None]                                          # UI-MAP-3 puts another picture of the ground here. None = the height lines
MARKS = [None]                                          # and other marks on the whole screen
SPIN, FROM = 90.0, 300.0                                # degrees a second, where the arm is at 0 s


def arm(t):
    """the arm sticks at 1.95 s for .35 s, then catches up. A turn is always 4 s"""
    k = t if t < 1.95 else 1.95 if t < 2.3 else min(t, 1.95 + (t - 2.3) * 2.2)
    return (FROM + SPIN * k) % 360


def bitmap(kind, px, small=False):
    if px == 6 and not small:
        return np.array([[c == '#' for c in r] for r in BITS[kind]], float)
    q = {'him': (42, 48), 'fire': (42, 48), 'raider': (42, 42), 'metal': (28, 28), 'warm': (28, 28), 'wreck': (56, 50), 'sled': (52, 46), 'mast': (46, 50)}[kind]
    b = np.array([[c == '#' for c in r] for r in BITS[kind]], 'uint8') * 255
    if small:                                           # wheel out: every mark is smaller, but never under 4 dots
        s = .72 if kind in TRUST else .6
        n = [max(4, round(v * s)) for v in b.shape]
        return (np.asarray(Image.fromarray(b).resize((n[1], n[0]), Image.BOX), float) / 255 > .42).astype(float)
    if kind == 'metal':
        n = q[0] // px
        m = np.zeros((n, n))
        w = max(1, n // 5)
        m[:w], m[-w:], m[:, :w], m[:, -w:] = 1, 1, 1, 1
        return m
    if kind == 'warm':
        m = T.dotg(q[0])
    elif kind == 'him':
        m = T.H.mask([T.P((50, 4), (84, 92), (50, 72), (16, 92))], *q, 100, 100)
    elif kind == 'fire':
        m = T.shape('flame', q[0], *q, 0, 0)
    else:
        m = T.H.mask(dict(wreck=T.wreckg, sled=T.sledg, mast=T.mastg, raider=T.raidg)[kind], *q, 100, 100)
    return np.asarray(m.resize((q[0] // px, q[1] // px), Image.BOX), float) / 255


def letter(px):
    f = ImageFont.truetype(S.B612, 46)
    m = Image.new('L', (48, 48))
    ImageDraw.Draw(m).text((24, 24), 'N', font=f, fill=255, anchor='mm')
    return np.clip(np.asarray(m.resize((48 // px, 48 // px), Image.BOX), float) / 255 * 1.3, 0, 1)


def patch(x, y, r):
    """the dead corner: burnt out behind the crack. Left and a little down"""
    a, d = np.degrees(np.arctan2(x, -y)) % 360, np.hypot(x, y) / r
    edge = .70 + .05 * np.sin(a * .35) + .03 * np.sin(a * 1.1 + 2)
    return (np.abs(a - 247) < 21 - 4 * np.sin(d * 9)) & (d > edge)


def tube(im, light, t, cause='', g=1, view='near', warm=1.0, marks=None, seed=0, at=AT, layers=None):
    """cause: 'cold' (with warm 0 to 1), 'hit', 'watcher', and the blizzard comes with its light. Returns the trusted marks, to measure"""
    G_ = GRADE[g]
    px, rnd = G_['px'], np.random.default_rng(100 + int(t * 1000) + seed)
    n = 2 * (R // px) + 1
    c = n // 2
    y, x = np.mgrid[0:n, 0:n] - float(c)
    r = R / px
    d, ang = np.hypot(x, y), np.degrees(np.arctan2(x, -y)) % 360
    blz, far, deg = light == 'bliz' or 'bliz' in cause, view == 'far', arm(t)
    past = (deg - ang) % 360
    reach = G_['reach']
    ppm = T.PPM / px if far else (r - 1) / reach       # dots in a metre
    see = r * .5 if blz and not far else r - 1
    v = np.zeros((n, n, 3))

    def lit(m, col):
        v[:] = np.maximum(v, m[..., None] * np.array(col, float))
    fresh = np.exp(-past / 120)
    # ---- what it hears
    if far:
        gr = T.ground(n, n, ppm)
        keep, T.PPM = T.PPM, ppm
        seen = T.walked(n, n)
        T.PPM = keep
        lit(gr * seen * .62 + seen * .13, PALE)
        hx, hy = T.HERE[0] * ppm, -T.HERE[1] * ppm
    else:
        gr = T.ground(n, n, ppm, at[0], at[1], 2.6)
        if UNDER[0] is None:
            lit(gr * (.13 + .62 * fresh) * (d < see), PALE)
        else:
            v = np.maximum(v, UNDER[0](x, y, r, ppm, gr, fresh, past, see))
        hx = hy = 0
        lit(np.clip(1 - np.abs(d - r * .5), 0, 1) * .3 + np.clip(1 - np.abs(d - r + 2), 0, 1) * .3, PALE)
    dh = np.hypot(x - hx, y - hy)
    pa = (deg - np.degrees(np.arctan2(x - hx, -(y - hy)))) % 360
    a_ = np.radians(deg)
    arm_ = (np.abs((x - hx) * np.cos(a_) + (y - hy) * np.sin(a_)) < .75) & ((x - hx) * np.sin(a_) - (y - hy) * np.cos(a_) > 0)
    ear = dh < (80 * ppm if far else r)
    v += (np.exp(-pa / 24) * .30 * ear)[..., None] * np.array(PALE)
    lit(arm_ * ear * .95, PALE)
    dead = patch(x, y, r) if G_['dead'] else np.zeros((n, n), bool)
    trust, spots = np.zeros((n, n, 3)), []
    lost = {'metal'} if G_['drop'] and not far else set()   # this one misses this turn
    marks = MARKS[0] if marks is None else marks
    things = marks if marks is not None else ([(k, a, b) for k, a, b, _ in T.THINGS] + [('raider', -128, 226)] if far else BLIZ if blz else CAMP)
    shake = int(rnd.integers(-1, 2)) if G_['jit'] and ('hit' in cause or 'watcher' in cause) else 0    # they shake together, or they would run into each other
    for k, mx, mz in things + [('him', 0, 0)]:
        X, Y = (hx, hy) if k == 'him' else (mx * ppm, -mz * ppm)
        dist = np.hypot(X, Y)
        if k != 'him' and not far and dist > (r if k == 'fire' else see) - 3:   # his home is known, not heard: a storm cannot take it
            continue
        b = bitmap(k, px, far)
        if k in TRUST and px < 6:
            b = np.clip(b * 1.7, 0, 1)                  # full dots at the edge of a mark, or it goes weak
        h, w = b.shape
        moved = False
        if dead[int(np.clip(round(c + Y), 0, n - 1)), int(np.clip(round(c + X), 0, n - 1))]:
            if k not in TRUST:
                continue
            while dead[max(0, int(c + Y - h / 2)):int(c + Y + h / 2) + 1, max(0, int(c + X - w / 2)):int(c + X + w / 2) + 1].any():
                X, Y, moved = X * .98, Y * .98, True    # slides in along the same bearing, to the nearest live glass
        jit = shake if k in TRUST else 0
        i, j = int(round(c + Y - h / 2)), int(round(c + X - w / 2)) + jit
        age = 0 if k in ('him', 'fire') or far else (deg - np.degrees(np.arctan2(mx, mz))) % 360
        f = max(np.exp(-age / 200), .80 if k in TRUST else .34)
        if k in lost:
            f = .12
        ii, jj = slice(max(0, i), min(n, i + h)), slice(max(0, j), min(n, j + w))
        b = b[ii.start - i:ii.stop - i, jj.start - j:jj.stop - j]
        col = np.array(COL.get(k, PALE), float)
        if k in TRUST:
            trust[ii, jj] = np.maximum(trust[ii, jj], b[..., None] * col * f)
            spots.append((k, ii, jj, b, moved))
        else:
            v[ii, jj] = np.maximum(v[ii, jj], b[..., None] * col * f)
            if G_['drop'] and k == 'wreck' and not far:     # this one smears: light runs on to the right
                for s, q in ((2, .5), (4, .28), (6, .14)):
                    k2 = slice(jj.start + s, min(n, jj.stop + s))
                    v[ii, k2] = np.maximum(v[ii, k2], b[:, :k2.stop - k2.start, None] * col * f * q)
    b = letter(px)
    i, j = int(c - r * .93), c - b.shape[1] // 2
    trust[i:i + b.shape[0], j:j + b.shape[1]] = np.maximum(trust[i:i + b.shape[0], j:j + b.shape[1]], b[..., None] * np.array(WHITE) * .92)
    spots.append(('north', slice(i, i + b.shape[0]), slice(j, j + b.shape[1]), b, False))
    # ---- what is wrong with it
    v *= (1 - G_['dull'] * np.clip((x * .8 + y * .6) / r * .5 + .5 + .25 * np.sin(x / r * 4 + 1) * np.sin(y / r * 3), 0, 1))[..., None]
    if True:                                            # burnt into the glass: old rings, off centre, and the place where the arm once stood for years
        o = np.hypot(x + 3, y - 4)
        q = np.clip(1 - np.abs(o - r * .5), 0, 1) + np.clip(1 - np.abs(o - r * .25), 0, 1) * .8 + ((np.abs((x + 3) * .5 + (y - 4) * .866) < .8) & (x > 0)) * .8
        v = np.maximum(v, np.clip(q, 0, 1)[..., None] * np.array((66, 58, 44)) * G_['burn'])
        v *= (.72 + .36 * WN.cloud(n, n, 9, 40 + g))[..., None]                       # uneven phosphor
    roll = ((t / 4.0 * 1.0 + .15) % 1) * n              # one band climbs the glass once a turn
    rows = np.arange(n)
    sh = np.where(np.abs(rows - (n - roll)) < n * .045, 2 if g == 1 else 1, 0) * (G_['jit'] > 0)
    if g == 1:
        sh = sh + (rnd.random(n) < .05) * rnd.integers(-1, 2, n)
    if 'hit' in cause:
        sh = sh + rnd.integers(-3, 4, n)
    if 'watcher' in cause:
        for q in range(5 if g == 1 else 3):
            s0 = int(rnd.integers(6, n - 14))
            sh[s0:s0 + int(rnd.integers(5, 13))] += int(rnd.choice([-1, 1]) * rnd.integers(6, 17 if g == 1 else 9))
    v = np.stack([np.roll(v[i], int(sh[i]), 0) for i in range(n)])
    if True:
        v[np.abs(rows - (n - roll)) < 1.2] += 16 if g < 3 else 7
    s = rnd.random((n, n))
    spark = (s < G_['grain']) * .7
    burst = np.zeros(n)
    if (g == 1 and 1.3 < t % 4 < 1.6) or 'watcher' in cause:   # a burst: a few rows of static, a fifth of a second
        q = int(rnd.integers(n * .55, n * .8))
        burst[q:q + 5] = .30
    if blz:
        spark = np.maximum(spark, (s < np.where(d > see, .26, .035)) * np.where(d > see, .5, .6))
    spark = np.maximum(spark, (s < burst[:, None]) * .75)
    v = np.maximum(v, (spark * (.6 + .4 * rnd.random((n, n))))[..., None] * np.array(PALE))
    v[dead] = 0
    v[dead & (rnd.random((n, n)) < .012)] = 60
    if warm < 1:                                        # cold: the middle comes first, the rim last
        v *= (np.clip((warm * 1.5 - d / r) * 2.2, 0, 1) * (.25 + .75 * warm))[..., None]
    hole = blur(np.pad((trust.max(-1) > 40).astype(float), 3), 1.3)[3:-3, 3:-3] > .06
    v = np.where(hole[..., None], v * .10, v)           # static and lines stop one dot away from a mark he must trust
    v = v * T.BIGM[light]
    v[d > r - .5] = 0
    hard = trust * T.SMALLM[light]
    v = np.where((hard.max(-1) > 40)[..., None], 0, v)
    # ---- dots to light
    big = np.kron(v, np.ones((px, px, 1)))
    u = (np.arange(px) + .5) / px - .5
    e = np.maximum(np.abs(u)[:, None] * 1.0, np.abs(u)[None] * .82) if px > 3 else np.abs(u)[:, None] * np.ones((1, px))
    prof = np.clip(1.25 - 1.9 * e ** 1.6 * 2, .30, 1)
    big = big * np.tile(prof, (n, n))[..., None]
    big = np.maximum(big, np.kron(hard, np.ones((px, px, 1))) * np.tile(np.maximum(prof, .86), (n, n))[..., None])   # fuller dots: they must read
    m = big.shape[0]
    glow = np.stack([blur(big[..., k], 7) for k in range(3)], -1)
    yy, xx = np.mgrid[0:m, 0:m] - (m - 1) / 2
    dd = np.hypot(xx, yy)
    glass = np.array([8, 13, 17]) + np.clip(1 - dd / R, 0, 1)[..., None] * np.array([10, 17, 22])
    if True:
        glass = glass + (L.noise(m, m, 4, 40)[..., None] + .5) * np.array([5, 6, 7])   # old dirt inside the glass
    if G_['dead']:                                      # burnt out: no light at all, a brown stain, a pale edge
        dm = blur(np.kron(dead.astype(float), np.ones((px, px))), 5)[..., None]
        ed = np.clip(dm * (1 - dm) * 4, 0, 1)
        glass = glass * (1 - dm) + dm * np.array([27, 22, 18]) * (1 + .5 * L.noise(m, m, 8, 14)[..., None]) + ed * np.array([22, 17, 12])
    out = glass + big + glow * .42
    if light in ('day', 'bliz'):                        # daylight on dirty glass
        out = out + (np.clip(1 - np.abs(xx + yy + 330) / 90, 0, 1) * 9)[..., None]
    o0 = (X0 - m // 2, Y0 - m // 2)
    if layers is not None:                              # for the Photoshop files: the same picture in pieces
        hm = np.kron(hard.max(-1) > 40, np.ones((px, px), bool))
        layers.append(('glass', np.dstack([out * (1 - hm[..., None]) + glass * hm[..., None], np.clip(R + 3 - dd, 0, 1)]), o0[0], o0[1]))
        for k, ii, jj, b, mv in spots:
            q = np.s_[ii.start * px:ii.stop * px, jj.start * px:jj.stop * px]
            layers.append((k, np.dstack([out[q], hm[q]]), o0[0] + jj.start * px, o0[1] + ii.start * px))
    put(im, o0[0], o0[1], out, np.clip(R + 3 - dd, 0, 1))
    wear = WN.glasswear(2 * R, 2 * R, 300 + g, G_['dirt'], 0 if light == 'fire' else .8, True, n=(34, 26, 20)[g - 1])
    clearer = np.asarray(Image.fromarray((np.kron(hole, np.ones((px, px))) * 255).astype('uint8')).resize((2 * R, 2 * R)), float) / 255
    wear[..., 3] *= 1 - .8 * np.clip(blur(clearer, 3), 0, 1)               # his glove keeps these clear: a rule, like the static
    put(im, X0 - R, Y0 - R, wear[..., :3] * T.BIGM[light], wear[..., 3])    # on top of the glass: dirt, scratches, frost
    if layers is not None:
        layers.append(('dirt, scratches and frost', np.dstack([wear[..., :3] * T.BIGM[light], wear[..., 3]]), X0 - R, Y0 - R))
    crack(im, g)
    C.W8[0] = ''
    C.whole(im, 'map_ring', X0 - T.RR, Y0 - T.RR, light)
    return [(k, (o0[0] + jj.start * px, o0[1] + ii.start * px), np.kron(b, np.ones((px, px))), mv) for k, ii, jj, b, mv in spots]


def crack(im, g=1):
    """drawn on the glass itself, so it is thin and sharp. 1 a broken corner, 2 one long crack, 3 a chip at the rim"""
    q = 2
    m = Image.new('L', (R * 2 * q, R * 2 * q))
    d = ImageDraw.Draw(m)
    rnd = np.random.default_rng(5)

    def line(a, d0, d1, wob, w):
        p = []
        for i, k in enumerate(np.linspace(d0, d1, 9)):
            b = np.radians(a + (rnd.uniform(-wob, wob) if i else 0))
            p.append(((R + np.sin(b) * R * k) * q, (R - np.cos(b) * R * k) * q))
        d.line(p, fill=255, width=w)
        return p
    for a, e, w in {1: ((249, .52, 4), (236, .74, 3), (262, .66, 3), (226, .87, 2), (271, .84, 2), (243, .80, 2)), 2: ((38, .60, 3), (43, .86, 2)), 3: ((128, .90, 3), (133, .93, 2), (123, .94, 2))}[g]:
        p = line(a, 1.0, e, .7, w)
        if w > 2 and g < 3:                                       # one short branch from each long line
            x0, y0 = p[5]
            b = np.radians(a + (24 if a > 247 else -24))
            d.line([(x0, y0), (x0 - np.sin(-b) * R * .09 * q * -1 * -1, y0 + np.cos(b) * R * .09 * q)], fill=220, width=2)
    for k, a0, a1 in () if g > 1 else ((.93, 236, 262), (.84, 236, 249), (.76, 249, 262)):    # pieces between the long lines
        d.line([((R + np.sin(np.radians(b)) * R * (k + o)) * q, (R - np.cos(np.radians(b)) * R * (k + o)) * q) for b, o in zip(np.linspace(a0, a1, 3), (0, -.02, .01))], fill=190, width=2)
    a = np.asarray(m.resize((R * 2, R * 2), Image.LANCZOS), float) / 255
    one = np.ones((R * 2, R * 2, 3))
    put(im, X0 - R + 1, Y0 - R + 1, one * 4, a * .8)
    put(im, X0 - R, Y0 - R, one * np.array((150, 166, 178)), a * .55)


# ---------------------------------------------------------------- how well it reads
def lum(a):
    a = np.asarray(a, float) / 255
    a = np.where(a <= .04045, a / 12.92, ((a + .055) / 1.055) ** 2.4)
    return a @ np.array([.2126, .7152, .0722])


def reads(im, spots):
    """the whole mark, dots and gaps, against the 2 dots of glass round it"""
    a, out = lum(im), {}
    for k, (x, y), m, mv in spots:
        p = 14
        q = np.pad(m > .5, p)
        near = blur(q.astype(float), 5) > .02
        w = a[y - p:y + m.shape[0] + p, x - p:x + m.shape[1] + p]
        q, near = q[:w.shape[0], :w.shape[1]], near[:w.shape[0], :w.shape[1]]
        v = (w[q].mean() + .05) / (w[near & ~blurred(q)].mean() + .05)
        out[k] = min(out.get(k, 99), v)
    return out


def blurred(q):
    return blur(q.astype(float), 1.5) > .15


def shot(light, t, **k):
    im = L.back(light).copy()
    s = tube(im, light, t, **k)
    return im, s


CUT = (530, 46, 860, 860)
cut = lambda im: A.crop(im, *CUT)
SHORT = {'day': 'day', 'bliz': 'blizzard', 'fire': 'fire', 'dark': 'dark'}
TIMES = (0.05, .77, 1.45, 2.1, 2.9, 3.7)
TRY = 'A try, not decided. The steel ring is the one Art rendered. Stills only: nothing was seen moving in the game. '


def strip(l, across):
    ims = [cut(shot(l, t)[0]) for t in TIMES]
    tx = [f'{t:.1f} s' for t in (0, .8, 1.5, 2.1, 2.9, 3.7)]
    if across == 2:
        tx = [a + b for a, b in zip(tx, ('', '', ': static', ': the arm sticks', ': it caught up', ': nearly round'))]
    return A.stack(*[A.row(ims[i:i + across], tx[i:i + across]) for i in range(0, 6, across)])


def p1():
    N.sheet('1_one_turn', 'The worn radar: one turn of 4 s', TRY + 'Six stills of the same turn. Read left to right, then down.', [
        ('Cons', B.NO(), ['It is worse at its job. He must learn to read it.', 'The marks are blocks now. A far mark is a guess until he has met it.', 'A turn still costs 4 s with the map over his eyes. Faults make him want two.', 'Moving faults can annoy. It needs a "calm picture" switch in the settings.']),
        ('White day', strip('day', 2), ['The grid is 125 x 125 dots. Each dot is 6 px on a 1080 screen.', 'At 1.5 s a burst of static. At 2.1 s the arm is stuck. It catches up, so a turn is always 4 s.', 'The metal south of him misses this turn. The wreck in the north west smears.']),
        ('Blizzard, drawn by me', strip('bliz', 3), ['It hears half as far. Past that there is only static.']),
        ('Night by a fire', strip('fire', 3), []),
        ('Dark night', strip('dark', 3), [])], [])


def tag(im, marks):
    im = im.copy()
    d = ImageDraw.Draw(im)
    for n, x, y in marks:
        d.ellipse([x - 21, y - 21, x + 21, y + 21], fill=(236, 236, 236), outline=(20, 22, 27), width=3)
        d.text((x, y), n, font=N.F(30), fill=(20, 22, 27), anchor='mm')
    return im


def p2():
    big = tag(cut(shot('day', 1.45)[0]), [('1', 365, 150), ('2', 690, 690), ('3', 745, 225), ('4', 110, 575), ('5', 600, 405), ('6', 325, 215), ('7', 562, 688), ('8', 640, 590)])
    big = big.resize((W_, round(860 * W_ / 860)), Image.LANCZOS)
    cold = [cut(shot('dark', .4 + .7 * i, cause='cold', warm=w)[0]) for i, w in enumerate((.12, .5, 1.0))]
    fake = shot('day', 2.9, marks=CAMP + [('raider', -30, 34)])[0]
    away = [('fire', 13, 17), ('raider', -66, -27)]
    behind = shot('day', .3, marks=away)[0]
    N.sheet('2_the_faults', 'The faults are a system', TRY, [
        ('Cons', B.NO(), ['Four causes is a lot to learn. The blizzard is the only one he will get at once.', 'The tear near the Watcher gives it away before he sees it. I think that is good, but it is a hint.']),
        ('Always there: this is how it looks', big, ['1  Coarse dots.', '2  One side is dimmer.', '3  Old rings and an old arm, burnt in brown. Never the shape of a mark.', '4  A dead corner behind the crack.', '5  A pale band climbs the glass once a turn. Static comes once a turn, for 0.3 s.', '6  Some marks smear.', '7  Some marks miss a turn. Only things that cannot hurt him.', '8  Lines jump one dot.', 'On the glass: scratches where his glove wiped grit, dirt at the rim where it does not reach, frost that goes by a fire.']),
        ('Cause: a blizzard', A.row([cut(shot('day', 2.9)[0]), cut(shot('bliz', 2.9)[0])], ['calm', 'blizzard']), ['It hears half as far, and static fills the rest.', 'He learns: go home, or trust your ears.']),
        ('Cause: he is freezing', A.row(cold, ['0.2 s', '0.9 s', '1.6 s: ready']), ['The tube warms up slowly, from the middle out. By a fire it takes 0.2 s.', 'His own mark, his home and any machine show from the first moment.', 'He learns: look at the map before you go out.']),
        ('Cause: he is hit', A.row([cut(shot('fire', 2.9)[0]), cut(shot('fire', 2.9, cause='hit')[0])], ['calm', 'just hit']), ['A hit closes the map, as before. If he opens it again within 3 s, it is still shaking.']),
        ('Cause: the Watcher is near', A.row([cut(shot('dark', 2.9)[0]), cut(shot('dark', 2.9, cause='watcher')[0])], ['calm', 'near the Watcher']), ['The picture tears sideways. It is the only fault that does.', 'The tears never point to it. The map never shows the Watcher.']),
        ('What a fault may never do', B.NO(), ['Hide him, or show him in a wrong place.', 'Hide his home, when it is inside the glass.', 'Hide a machine that is heard.', 'Show a machine that is not there. Static is always pale, never red.', 'Hide north, or turn the picture.', 'Shut the map, or make a turn longer than 4 s.', 'Move a mark he must trust by more than one dot. The dead corner is the one exception, next.']),
        ('A machine behind the dead corner', A.row([cut(behind)], ['drawn at the edge of the live glass']), ['It is 71 m away. It is drawn at about 40 m, in the right direction.', 'So it can look nearer than it is, never further. That is the price of the dead corner.']),
        ('False echoes: an option. My answer is no', A.row([cut(shot('day', 2.9)[0]), cut(fake)], ['the truth', 'with a false machine']), ['He gains a fright, two or three times.', 'He loses trust. After that he ignores red, and a real one kills him.', 'He cannot learn from it, because it has no cause.', 'Metal that misses a turn gives doubt too, and it is safe.'])], [])


W_ = N.W


def measure():
    """the worst number over six moments of the turn. [0] nothing wrong but age, [1] cold + hit + Watcher at once"""
    t = {}
    for l, _ in LIGHTS:
        for bad in (0, 1):
            for at_ in TIMES:
                for view in ('near', 'far'):
                    im, s = shot(l, at_, view=view, **(dict(cause='cold hit watcher', warm=.12) if bad else {}))
                    for k, v in reads(im, s).items():
                        t[k, l, bad] = min(t.get((k, l, bad), 99), v)
    return t


def table():
    t, rows = measure(), [('him', 'him'), ('fire', 'his home'), ('raider', 'a machine'), ('north', 'north')]
    im = Image.new('RGB', (W_, 96 + 74 * 4 + 16), (28, 31, 37))
    d = ImageDraw.Draw(im)
    for i, (l, _) in enumerate(LIGHTS):
        d.text((430 + i * 175, 48), SHORT[l], font=N.F(34), fill=N.TXT, anchor='mm')
    for j, (k, n) in enumerate(rows):
        y = 96 + 74 * j
        d.line([(40, y), (W_ - 40, y)], fill=(60, 64, 72))
        d.text((40, y + 37), n, font=N.F(34, False), fill=N.TXT, anchor='lm')
        for i, (l, _) in enumerate(LIGHTS):
            d.text((424 + i * 175, y + 38), f'{t[k, l, 0]:.1f}', font=N.F(30, False), fill=N.DIM, anchor='rm')
            d.text((440 + i * 175, y + 37), f'{t[k, l, 1]:.1f}', font=N.F(38), fill=(236, 120, 104) if t[k, l, 1] < 3 else N.TXT, anchor='lm')
        print(n, [f'{t[k, l, 0]:.1f}>{t[k, l, 1]:.1f}' for l, _ in LIGHTS])
    return im


def p3():
    tb = table()
    worst = [cut(shot(l, 2.9, cause='cold hit watcher', warm=.45)[0]) for l, _ in LIGHTS]
    gs = [shot('day', 2.9, g=g) for g in (1, 2, 3)]
    for g, (im, s) in zip((1, 2, 3), gs):
        print('tube', g, {k: round(float(v), 1) for k, v in reads(im, s).items()})
    bl = [cut(shot('bliz', 2.9, g=g)[0]) for g in (1, 2, 3)]
    N.sheet('3_reading_and_tubes', 'The worst case, and a better tube', TRY, [
        ('Cons', B.NO(), ['A machine is the weakest mark. Red on black is dark by nature.', 'The steps are small to look at. He will feel the reach and the missed marks more than the picture.']),
        ('Everything wrong at once', A.stack(A.row(worst[:2], ['white day', 'blizzard']), A.row(worst[2:], ['night by a fire', 'dark night'])), ['Freezing, just hit and near the Watcher. Four things still read: him, his home, a machine, north.', 'Everything else may be lost here.']),
        ('Contrast', tb, ['Small grey: a normal turn. White: everything wrong at once.', 'The lowest of six moments, near and wheeled out. The floor is 3.', 'It holds because static, dirt and frost stop short of these four.']),
        ('Better tubes', A.stack(A.row([cut(i) for i, _ in gs], ['1  nearly broken', '2  worn', '3  best']), A.row(bl, ['1  in a blizzard', '2', '3'])), ['1  Nearly broken. Hears 80 m. 125 dots across. Dead corner, broken glass, some marks smear or miss a turn.', '2  Worn. 120 m, 151 dots. No dead corner. One long crack. Some marks still smear and miss a turn.', '3  Best. 160 m, 189 dots. No mark is lost. Still old glass: scratches, dirt, burnt rings, a chipped rim, weak static.', 'No tube is ever clean. The causes stay on all three: a blizzard still halves the best one.', 'So the first tube makes him want the next. The world still beats the best one.'])], [])


def hud(l, worn=True):
    """the other parts, from the same layers as the Photoshop files: rendered metal, flush, my own parts worn"""
    import ui_psd_1 as P
    C.use('drawn')
    P.D, P.WORN[0] = l, worn
    t = P.Tree()
    P.hudparts(t, .62, .5, False, 9, 2, 9)
    im = L.back(l).copy()
    for path, n, q, x, y, show in t.items:
        if show and P.DRAWN not in path:
            if n.startswith(('rendered', 'life red', 'life slot shade', 'ice in')):# Art's sprites get the light of the scene, as in compose.py
                v = np.asarray(q, float).copy()
                v[..., :3] = np.clip(v[..., :3] * C.dim(l), 0, 255)
                q = Image.fromarray(v.astype('uint8'), 'RGBA')
            im.paste(q, (x, y), q)
    hud.last = t
    return im


BACK = L.back                                            # ui_top_1 and 2 put their own background here when they load
LOW = 580                                               # where the map's middle has to be on the whole screen: under the ring and the wanted line, over the item bar (it was 476)


def full(l, view='near', states=(), v=-18, wind=(180, 3, 1), halo=None, y=LOW, clear=False):
    """the decided screen of 24 Dec 2026: UI-TOP-4's ring, line and signs at the top, only the bars at the bottom left. halo = (how much he is wanted, does it see him)"""
    global Y0
    import ui_top_4 as W
    N.OUT = OUT                                         # ui_top_4 sets its own folder when it loads
    k = {'day': 'fog', 'bliz': 'white', 'fire': 'hearth', 'dark': 'dark'}[l]
    W.LIGHT[0], old, keep = l, W.L.back, Y0

    def behind(*a, **q):
        im = BACK(l).copy()
        if halo and halo[1]:
            d = W.SEEN[k]
            im = Image.fromarray((np.asarray(im, float) * np.array([d, d * 1.01, d * 1.03])).clip(0, 255).astype('uint8'))
        if halo:
            W.halo(im, *halo)
        if not clear:
            tube(im, l, 1.45, view=view)
        return im
    W.L.back, Y0 = behind, y
    try:
        im = W.U.screen(l, 'aim', .62, .5, n=9, spare=2, wait=None, inj=2, ts=[])
    finally:
        W.L.back, Y0 = old, keep
    W.V.lc(im, list(states), l)
    W.P.weather(im, 'A', v, wind, l)
    return im


def p4():
    sh = lambda ims, tx: A.stack(*[A.row([a], [b]) for a, b in zip(ims, tx)])
    ims = [full('day', states=['wet'], v=-8, wind=(40, 1, 1), halo=(.35, 0)),
           full('bliz', states=['frost', 'load'], v=-34, wind=(60, 4, 1)),
           full('fire', states=['fire', 'fed'], v=3, wind=(-90, 1, 0)),
           full('dark', states=['wet', 'load', 'fed'], halo=(.60, 1))]
    old = full('dark', states=['wet', 'load', 'fed'], halo=(.60, 1), y=476)
    N.sheet('4_whole_screen', 'The whole screen with the map open', TRY + 'The top is the layout decided on 24 December. The signs, the numbers and the wanted line are examples I set.', [
        ('Cons', B.NO(), ['It covers him and what is in front of him, as before.', 'It now covers more of the ground at his feet, and less of the sky.', 'It is tight: about 10 px free over and under the map.']),
        ('What gives way: the map', A.stack(A.row([old.crop((480, 0, 1440, 1080)), ims[3].crop((480, 0, 1440, 1080))], ['old height, new top', 'now: 104 px lower'])), ['Left: the map at its height of 23 December, under the top decided on 24 December. It covers the line.', 'Same size. Nothing at the top or bottom moves or hides.', 'He must still see that he is hunted while he reads the map.']),
        ('M: near', sh(ims, ['white day. Wanted 35, he hides', 'blizzard, drawn by me. Not wanted', 'night by a fire. Not wanted', 'dark night. Wanted 60, its light is on him (1)']), ['(1) The still has no light falling on him. I drew only the rays and the darker world.']),
        ('Wheel out: all the ground he has walked', sh([full('day', 'far', ['wet'], -8, (40, 1, 1), (.35, 0)), full('dark', 'far', ['wet', 'load', 'fed'])], ['white day', 'dark night']), ['Marks are smaller here, so shapes are rougher.']),
        ('True size', A.row([ims[0].crop((530, 0, 1390, 1080))], ['on a 1080 screen, a little enlarged']), [])], [])


def gif():
    """24 steps of the turn, for the eye only. Never goes in the repository"""
    p = os.environ['UI_MAP_2_GIF']
    fs = [cut(shot('dark', i / 12)[0]).resize((480, 480), Image.LANCZOS).quantize(96) for i in range(48)]
    fs[0].save(p, save_all=True, append_images=fs[1:], duration=83, loop=0)
    print(p, os.path.getsize(p) // 1024, 'KB')


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    N.OUT = OUT
    for k in sys.argv[1] if len(sys.argv) > 1 else '1234':
        dict(zip('1234g', (p1, p2, p3, p4, gif)))[k]()
