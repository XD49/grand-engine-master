"""UI-TUBE-1: the cold tube look through the whole approved layout, and the radar map. Pictures only.
   python ui_tube_1.py [123]   -> reports/ui/ui-tube-1/"""
import os
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont
import ui_night_1 as N
import ui_ammo_2 as A
import ui_body_1 as B
import ui_state_1 as S
import ui_hud_1 as H
import ui_look_1 as L
from ui_state_1 import W, SS, OR, PALE, WHITE, SOFT, HOT, COLD, HEAT, ROOF, shape, clock
from ui_look_1 import put, blur, box, noise, edge, steel, LIGHTS, TINT

NAMES = {'day': 'white day', 'bliz': 'blizzard, drawn by me', 'fire': 'night by a fire', 'dark': 'dark night'}
OUT = os.path.join(N.ROOT, 'reports/ui/ui-tube-1')
RD, DIM, GREY = H.RD, H.DIM, S.GREY
plate = L.plate_b
BIGM = {'day': 1.0, 'bliz': 1.0, 'fire': .95, 'dark': .80}      # glyphs and the big number
SMALLM = {'day': 1.0, 'bliz': 1.0, 'fire': 1.0, 'dark': .95}    # small text is hardly dimmed at night
LOG = []                                                        # what was drawn where, to measure it


# ---------------------------------------------------------------- the marks
def mark(im, m, x, y, col, light, small=False, name=''):
    """small: whole, sharp, no second picture, no lines through it"""
    x, y, p = int(round(x)), int(round(y)), 14
    m = np.pad(np.asarray(m, float) / 255, p)
    h, w = m.shape
    x, y = x - p, y - p
    red = col == RD
    col = (242, 92, 74) if red else col
    c = np.array(col, float) * (1 if red else (SMALLM if small else BIGM)[light])
    one = np.ones((h, w, 3))
    if small:
        put(im, x, y, one * np.array([7, 11, 14]), np.clip(blur(m, 1.6) * 2.2, 0, 1) * .85)
        put(im, x, y, one * c, blur(m, 2.5) * .22)
        put(im, x, y, one * c, m)
    else:
        put(im, x, y, one * c, blur(m, 5) * (.22 if red else .5))
        put(im, x + 4, y, one * c, m * .16)
        rows = np.where((np.arange(h) + y) % 3 == 0, .90 if red else .62, 1.0)[:, None]
        put(im, x, y, one * (c * .9 + 24 * (1 - red)), m * rows)
    LOG.append((name, m, x, y))


def words(im, x, cy, s, px, col, light, anchor='m', big=False, room=None, name=''):
    """room = the widest it may be: a long word is made narrower, never lower"""
    f = ImageFont.truetype(S.B612, int(px * SS))
    w, h = int(f.getlength(s) / SS) + 12, int(px * 1.6)
    m = Image.new('L', (w * SS, h * SS))
    ImageDraw.Draw(m).text((w * SS / 2, h * SS / 2), s, font=f, fill=255, anchor='mm')
    if room and w - 12 > room:
        w = room + 12
    X = {'m': x - w / 2, 'l': x - 6, 'r': x - w + 6}[anchor]
    mark(im, m.resize((w, h), Image.LANCZOS), X, cy - h / 2, col, light, not big, name)


# ---------------------------------------------------------------- the approved parts, at the approved places
def tab(im, cx, cy, s, light, seed):
    plate(im, cx - 32, cy - 12, 64, 24, light, seed, True)
    words(im, cx, cy, s, 22, WHITE, light, name='countdown')


def tile(im, x, y, t, light, seed=1, time=True):
    plate(im, x, y, 64, 64, light, 40 + seed, True)
    mark(im, shape(t[1], 46, 64, 64, 9, 9), x, y, t[2], light)
    if t[3] and time:
        tab(im, x + 32, y + 81, clock(t[3]), light, 60 + seed)


def injector(im, light, n, wait=None, x=H.IX, y=H.IY):
    plate(im, x, y, 64, 64, light, 51, True)
    mark(im, shape('tube', 46, 64, 64, 1, 9), x, y, DIM if wait or not n else PALE, light)
    words(im, x + 57, y + 47, str(n), 24, WHITE if n else (150, 158, 168), light, 'r', name='injectors')
    if wait:
        tab(im, x + 32, y - 17, clock(wait), light, 77)


def gun(im, light, n, spare, x=H.GX, y=H.GY):
    plate(im, x, y, H.GW, H.GH, light, 23)
    mark(im, H.gunmask('rifle'), x + 14, y + 11, PALE, light)
    mark(im, H.ammomask('mag'), x + 16, y + 62, PALE, light)
    words(im, x + 52, y + 78, str(spare), H.SPARE, WHITE, light, 'l', name='spare magazines')
    words(im, x + H.GW - 16, y + 50, str(n), H.BIG, RD if n <= 10 else WHITE, light, 'r', True, name='red rounds' if n <= 10 else 'rounds')


def slot(im, x, y, it, light, key='', seed=0, on=False):
    q = S.SL
    plate(im, x, y, q, q, light, 100 + seed, True, on)
    if on:                                          # in his hand: a lit frame
        m = np.zeros((q, q))
        m[:3], m[-3:], m[:, :3], m[:, -3:] = 1, 1, 1, 1
        put(im, x, y, np.ones((q, q, 3)) * np.array(PALE) * BIGM[light], m * box(q, q, 4) * .8)
    if key:
        words(im, x + 7, y + 13, key, 16, (204, 211, 219), light, 'l', name='key number')
    if it:
        words(im, x + q / 2, y + 32, it[0], 16, WHITE, light, room=60, name='item name')
        words(im, x + q / 2, y + 51, str(it[1]), 20, WHITE, light, name='item count')
        if len(it) > 2:
            d = ImageDraw.Draw(im)
            d.rectangle([x + 7, y + q - 8, x + q - 8, y + q - 6], fill=(30, 36, 42))
            d.rectangle([x + 7, y + q - 8, x + 7 + int((q - 15) * it[2]), y + q - 6], fill=tuple(int(v * SMALLM[light]) for v in WHITE))


def itembar(im, light):
    for i, it in enumerate(S.BAR):
        slot(im, S.BARX + i * S.SP, S.BARY, it, light, str((i + 1) % 10), i, i == 0)


def life(im, light, hp, ice, plus=None):
    L.life(im, 'B', light, hp, ice)
    if plus is not None:
        m = H.mask([H.R(35, 4, 65, 96), H.R(4, 35, 96, 65)], 24, 24, 100, 100)
        mark(im, m, 410, 1016, WHITE if plus else DIM, light, True, 'healing plus')


def climbline(im, light, share, low, x=1022, y=620, h=150):
    """the built line, 5 wide, as a thin glass rod"""
    plate(im, x - 4, y - 4, 13, h + 8, light, 9, True)
    m = Image.new('L', (5, h))
    ImageDraw.Draw(m).rectangle([0, int(h * (1 - share)), 5, h], fill=255)
    mark(im, m, x, y, RD if low else WHITE, light, True, 'climb line')


def prompt(im, light, x, y, word, fill=None):
    f = ImageFont.truetype(S.B612, 26)
    w = int(f.getlength(word)) + 74
    x0 = int(x - w / 2)
    plate(im, x0, y - 22, w, 44, light, 31, True)
    d = Image.new('L', (32, 32))
    ImageDraw.Draw(d).rounded_rectangle([0, 0, 31, 31], 4, outline=255, width=2)
    mark(im, d, x0 + 8, y - 16, PALE, light, True)
    words(im, x0 + 24, y, 'F', 20, WHITE, light, name='key')
    words(im, x0 + 52, y, word, 26, WHITE, light, 'l', name='prompt')
    if fill is not None:
        plate(im, x0, y + 26, w, 11, light, 32, True)
        mark(im, Image.new('L', (int((w - 6) * fill), 5), 255), x0 + 3, y + 29, WHITE, light, True)


def pack(im, light, ts):
    plate(im, S.PX, S.PY, S.PW, S.PH, light, 71)
    words(im, S.PX + 14, S.PY + 21, 'pack', 20, SOFT, light, 'l', name='panel title')
    for i, it in enumerate(S.PACK):
        slot(im, S.PX + 12 + i % 5 * S.SP, S.PY + 42 + i // 5 * S.SP, it, light, '', 20 + i)
    plate(im, 1179, 687, 405, 183, light, 72)
    words(im, 1193, 708, 'by hand', 20, SOFT, light, 'l')
    for i, t in enumerate(('axe', 'bench')):
        plate(im, 1191, 729 + i * 69, 381, 63, light, 73 + i, True)
        words(im, 1207, 761 + i * 69, t, 22, WHITE, light, 'l')
    h = S.ROWH * len(ts)
    plate(im, S.LX, S.PY, S.LW, h, light, 75)
    for i, t in enumerate(ts):
        Y = S.PY + 12 + i * S.ROWH
        tile(im, S.LX + 12, Y, t, light, i, False)
        words(im, S.LX + 90, Y + 17, t[0], 24, WHITE, light, 'l', name='state name')
        if t[3]:
            words(im, S.LX + S.LW - 16, Y + 17, clock(t[3]), 24, WHITE, light, 'r')
        words(im, S.LX + 90, Y + 47, t[5], 20, SOFT, light, 'l', name='state line')


# ---------------------------------------------------------------- the radar
P = H.P
wreckg = [P((4, 62), (20, 34), (52, 26), (44, 50), (54, 58), (46, 74), (10, 78)), P((62, 24), (96, 30), (98, 66), (64, 76), (70, 60), (58, 50))]
sledg = [P((6, 74), (82, 74), (94, 56), (99, 61), (86, 84), (6, 84)), P((14, 40), (76, 40), (76, 62), (14, 62))]
raidg = [P((50, 8), (92, 88), (50, 68), (8, 88))]
mastg = [P((44, 30), (56, 30), (60, 96), (40, 96)), P((20, 6), (32, 12), (28, 22), (32, 34), (20, 40), (14, 22)), P((80, 6), (68, 12), (72, 22), (68, 34), (80, 40), (86, 22))]
sqo = lambda q: Image.fromarray(np.pad(np.zeros((q - 6, q - 6), 'uint8'), 3, constant_values=255))


def dotg(q):
    m = Image.new('L', (q * SS, q * SS))
    ImageDraw.Draw(m).ellipse([0, 0, q * SS - 1, q * SS - 1], fill=255)
    return m.resize((q, q), Image.LANCZOS)


def glyph(kind, z=1.0):
    k = lambda v: int(round(v * z))
    if kind == 'metal':
        return sqo(k(12)), PALE
    if kind == 'warm':
        return dotg(k(12)), OR
    if kind == 'fire':
        return shape('flame', k(24), k(24), k(24), 0, 0), OR
    if kind == 'raider':
        return H.mask(raidg, k(18), k(18), 100, 100), RD
    return H.mask(dict(wreck=wreckg, sled=sledg, mast=mastg)[kind], k(25), k(25), 100, 100), PALE


def heights():
    """the real ground of seed 1: 16 m a step. The coder's marks and lines are taken out"""
    p = os.path.join(N.ROOT, 'reports/ui/ui-tube-1/_raw/heights_seed1_10km.png')
    a = np.asarray(Image.open(p).convert('RGB'), float)[190:450, 190:450]
    bad = np.abs(a[..., 0] - a[..., 2]) > 6
    h = a[..., 0].copy()
    h[bad] = np.nan
    while np.isnan(h).any():
        q = np.pad(h, 1, mode='edge')
        n = np.stack([q[1 + j:q.shape[0] - 1 + j, 1 + i:q.shape[1] - 1 + i] for j in (-1, 0, 1) for i in (-1, 0, 1)])
        with np.errstate(all='ignore'):
            import warnings
            warnings.simplefilter('ignore')
            v = np.nanmean(n, 0)
        h = np.where(np.isnan(h), v, h)
    return h


_h = None


def ground(w, h, ppm, ox=0.0, oz=0.0, step=2.6, turn=0.0):
    """height lines, 0 to 1. ppm = px in a metre; ox, oz = the middle, metres east and north of the crash; turn = degrees"""
    global _h
    if _h is None:
        a = np.pad(heights(), 1, mode='edge')     # one light smoothing: the picture has whole steps of grey
        _h = sum(a[1 + j:a.shape[0] - 1 + j, 1 + i:a.shape[1] - 1 + i] * (4 >> (abs(i) + abs(j))) for i in (-1, 0, 1) for j in (-1, 0, 1)) / 16
    y, x = np.mgrid[0:h, 0:w]
    ex, no = (x - w / 2) / ppm, -(y - h / 2) / ppm
    a = np.radians(turn)
    ex, no = ex * np.cos(a) + no * np.sin(a) + ox, -ex * np.sin(a) + no * np.cos(a) + oz
    u, v = 313 - 190 + ex / 16, 321 - 190 - no / 16
    i, j = np.clip(np.floor(u).astype(int), 1, 256), np.clip(np.floor(v).astype(int), 1, 256)
    fu, fv = u - i, v - j

    def cub(p0, p1, p2, p3, t):
        return p1 + .5 * t * (p2 - p0 + t * (2 * p0 - 5 * p1 + 4 * p2 - p3 + t * (3 * (p1 - p2) + p3 - p0)))
    r = [cub(*[_h[j + b, i + c] for c in (-1, 0, 1, 2)], fu) for b in (-1, 0, 1, 2)]
    z = cub(*r, fv) / step
    gy, gx = np.gradient(z)
    g = np.hypot(gx, gy) + 1e-6
    d = np.abs((z + .5) % 1 - .5) / g
    bold = np.abs((z / 5 + .5) % 1 - .5) * 5 / g
    return np.clip(np.clip(1.3 - d, 0, 1) * .55 + np.clip(1.9 - bold, 0, 1) * .6, 0, 1) * np.clip(1.6 - g * 4, .25, 1)


HERE = (-170, 280)                                  # where he stands, metres east and north of the crash
RR, RCX, RCY = 408, 960, 476                        # the map on M: outer radius, middle. The item bar stays free under it
TUBE = 376                                          # radius of the glass


def bezel(im, cx, cy, R, r, light, seed=3):
    """black glass in a round worn iron ring with four rivets"""
    q = R * 2 + 2
    y, x = np.mgrid[0:q, 0:q] - R
    d = np.hypot(x, y)
    c = steel(q, q, seed) * .5 + noise(q, q, 5, 4)[..., None] * 30
    c = c * (1 + .35 * np.clip(-(x + y) / R, -1, 1))[..., None]
    c = c * (1 - .45 * np.clip(2.2 - np.abs(d - R), 0, 1))[..., None]
    for a in (45, 135, 225, 315):
        rx, ry = np.cos(np.radians(a)) * (R + r) / 2, np.sin(np.radians(a)) * (R + r) / 2
        e = np.hypot(x - rx, y - ry)
        for s, col in ((4.6, 26), (3.4, 128)):
            m = np.clip(s - e + .5, 0, 1)[..., None]
            c = c * (1 - m) + col * m
    c = c * np.array(TINT[light])
    glass = np.array([8, 13, 17]) + np.clip(1 - d / r, 0, 1)[..., None] * np.array([12, 21, 27])
    glass[(np.arange(q) + cy - R) % 3 == 0] *= .66
    g = np.clip(r - d + .5, 0, 1)[..., None]
    put(im, cx - R, cy - R, c * (1 - g) + glass * g, np.clip(R - d + .5, 0, 1))


def scope(im, light, how, marks, turn=300.0, reach=80, cx=RCX, cy=RCY, R=RR, r=TUBE, head=0.0, at=HERE, z=2.0):
    """the map, near view. how: 'sweep' or 'steady'. marks: kind, metres to his right, metres ahead"""
    bezel(im, cx, cy, R, r, light)
    q = r * 2
    y, x = np.mgrid[0:q, 0:q] - r + .5
    d, ang = np.hypot(x, y), np.degrees(np.arctan2(x, -y)) % 360
    inside = np.clip(r - 2 - d, 0, 1)
    ppm = (r - 6) / reach
    k = BIGM[light]
    base = np.array(PALE) * k
    one = np.ones((q, q, 3))
    blz = light == 'bliz'
    lines = np.clip(1.0 - np.abs(d - (r - 6) / 2), 0, 1) * .30 + np.clip(1.0 - np.abs(d - (r - 6)), 0, 1) * .35
    put(im, cx - r, cy - r, one * base, lines * inside)
    if how == 'steady':
        g = ground(q, q, ppm, at[0], at[1], 2.6, head)
        put(im, cx - r, cy - r, one * base, (g * .55 + blur(g, 2) * .3) * inside)
    else:
        past = (turn - ang) % 360                   # degrees since the arm was here
        put(im, cx - r, cy - r, one * base, np.exp(-past / 26) * .30 * inside)
        g = ground(q, q, ppm, at[0], at[1], 2.6, head)
        put(im, cx - r, cy - r, one * base, (g * .7 + blur(g, 2) * .3) * (.10 + .75 * np.exp(-past / 120)) * inside * (np.clip((r * .5 - d) / 20, 0, 1) if blz else 1))
        arm = np.clip(1.4 - np.abs(x * np.cos(np.radians(turn)) + y * np.sin(np.radians(turn))), 0, 1) * (x * np.sin(np.radians(turn)) - y * np.cos(np.radians(turn)) > 0)
        put(im, cx - r, cy - r, one * base, np.clip(arm * .95 + blur(arm, 3), 0, 1) * inside)
    if blz:                                         # driven snow: noise on the glass, half the reach
        n = np.random.default_rng(8).random((q // 3 + 1, q // 3 + 1)).repeat(3, 0).repeat(3, 1)[:q, :q]
        put(im, cx - r, cy - r, one * base, (n > .80) * np.clip((d - r * .42) / (r * .25), .08, .55) * inside)
    for kind, mx, mz in marks:
        dist = np.hypot(mx, mz)
        if dist > reach * (.5 if blz else 1):
            continue
        a = 1.0
        if how == 'sweep':
            a = np.exp(-((turn - np.degrees(np.arctan2(mx, mz))) % 360) / 200)
        m, col = glyph(kind, z)
        m = m.point(lambda v: int(v * a))
        mark(im, m, cx + mx * ppm - m.width / 2, cy - mz * ppm - m.height / 2, col, light, True)
    me = H.mask([P((50, 4), (84, 92), (50, 72), (16, 92))], int(15 * z), int(18 * z), 100, 100)
    mark(im, me, cx - 7.5 * z, cy - 9 * z, WHITE, light, True)
    na = np.radians(-head)                          # north: a tick on the ring and one letter
    nx, ny = cx + np.sin(na) * (r - 13 * z), cy - np.cos(na) * (r - 13 * z)
    words(im, nx, ny, 'N', 16 * z, WHITE, light, name='north')


MX, MY, MW, MH = RCX - TUBE - 8, RCY - TUBE - 8, TUBE * 2 + 16, TUBE * 2 + 16
PPM = .56
PATH = [(0, 0), (70, 40), (150, 60), (240, 130), (330, 150), (400, 230), (380, 330), (300, 390), (330, 150), (430, 90), (520, 60), (0, 0), (-60, -80), (-150, -140), (-260, -150), (-330, -230), (-430, -260), (-150, -140), (-160, -30), (-120, 80), (-190, 180), (-170, 280)]


def walked(w, h, r=80):
    """where he has been, and how long ago: 0 never, 1 now"""
    a = np.zeros((h, w))
    pts = []
    for (x0, y0), (x1, y1) in zip(PATH, PATH[1:]):
        n = max(1, int(np.hypot(x1 - x0, y1 - y0) / 14))
        pts += [(x0 + (x1 - x0) * t / n, y0 + (y1 - y0) * t / n) for t in range(n)]
    pts.append(PATH[-1])
    y, x = np.mgrid[0:h, 0:w]
    for i, (px, py) in enumerate(pts):
        d = np.hypot((x - w / 2) / PPM - px, -(y - h / 2) / PPM - py)
        a = np.maximum(a, np.clip((r - d) / 10, 0, 1) * (.42 + .58 * (i / len(pts)) ** 1.5))
    return a


THINGS = [('fire', 0, 0, 1), ('wreck', -53, 28, 1), ('metal', 7, -72, 1), ('warm', 31, 41, 1), ('wreck', 330, 190, .55), ('metal', 442, 252, .5), ('metal', 300, 432, .5), ('warm', 560, 90, .6), ('sled', -27, -37, 1), ('mast', -262, -150, .8),
          ('metal', -470, -226, .75), ('wreck', -205, 118, .9), ('metal', -118, 300, 1)]


def bigmap(im, light, how):
    """north is up. Black = he has never been there"""
    bezel(im, RCX, RCY, RR, TUBE, light)
    w, h = MW - 16, MH - 16
    g, seen = ground(w, h, PPM), walked(w, h)
    k = seen if how == 'sweep' else (seen > .02) * np.clip(seen * 3, 0, 1) * .95
    n = np.random.default_rng(2).random((h, w))
    rim_ = np.clip(1 - np.abs(np.clip(seen, 0, .42) / .42 - .5) * 5, 0, 1)
    yy, xx = np.mgrid[0:h, 0:w]
    inside = np.clip(TUBE - 2 - np.hypot(xx - w / 2, yy - h / 2), 0, 1)
    a = ((g * .85 + blur(g, 2.5) * .35 + .05) * k + rim_ * .20) * inside
    a[(np.arange(h) + MY + 8) % 3 == 0] *= .6
    put(im, MX + 8, MY + 8, np.ones((h, w, 3)) * np.array(PALE) * BIGM[light], np.clip(a, 0, 1) + (n > .985) * .10 * inside)
    cx, cy = MX + MW / 2, MY + MH / 2
    things = [t for t in THINGS]
    if how == 'steady':
        things = [(a_, b_, c_, 1) for a_, b_, c_, _ in things] + [('raider', 60, -70, 1), ('raider', 84, -52, 1), ('raider', -240, -200, 1)]
    else:
        things += [('raider', -128, 226, .9)]
    for kind, x, z, f in things:
        m, col = glyph(kind, 1.15)
        m = m.point(lambda v: int(v * f))
        mark(im, m, cx + x * PPM - m.width / 2, cy - z * PPM - m.height / 2, col, light, True)
    if how == 'sweep':                              # the ring he hears now
        y, x = np.mgrid[0:h, 0:w]
        d = np.hypot(x - w / 2 - HERE[0] * PPM, y - h / 2 + HERE[1] * PPM)
        put(im, MX + 8, MY + 8, np.ones((h, w, 3)) * np.array(PALE) * BIGM[light], np.clip(1.6 - np.abs(d - 80 * PPM), 0, 1) * .8 + np.clip(1 - d / (80 * PPM), 0, 1) * .10)
    me = H.mask([P((50, 4), (84, 92), (50, 72), (16, 92))], 18, 22, 100, 100)
    mark(im, me.rotate(-28, expand=True, resample=Image.BICUBIC), cx + HERE[0] * PPM - 12, cy - HERE[1] * PPM - 13, WHITE, light, True)
    words(im, cx, MY + 34, 'N', 22, WHITE, light, name='north')
    q = int(100 * PPM)
    m = Image.new('L', (q, 9))
    d = ImageDraw.Draw(m)
    d.rectangle([0, 6, q, 8], fill=255), d.rectangle([0, 0, 2, 8], fill=255), d.rectangle([q - 3, 0, q, 8], fill=255)
    mark(im, m, RCX - 62, MY + MH - 66, PALE, light, True)
    words(im, RCX - 62 + q + 12, MY + MH - 62, '100 m', 20, SOFT, light, 'l')


# ---------------------------------------------------------------- whole screens
# metres east and north of him
CAMP = [('fire', 13, 17), ('wreck', -40, 45), ('metal', 20, -55), ('sled', -14, -20), ('warm', 44, 58), ('raider', 60, -26)]
NEAR = {'day': CAMP, 'fire': CAMP,
        'bliz': [('metal', 24, 18), ('mast', -20, -22), ('wreck', -50, 48)],
        'dark': [('raider', 40, 48), ('raider', 52, 40), ('metal', -30, 52), ('mast', -34, -46)]}
AT = {'day': (-13, -17), 'fire': (-13, -17), 'bliz': (-242, -128), 'dark': (-228, -104)}   # where he stands


def hud(light, near=None, far=None, n=9, spare=2, inj=1, wait=9, ts=(HOT, HEAT, ROOF), hp=.62, ice=.5, plus=False, turn=322, cross=True):
    """near, far: the map is open, 'sweep' or 'steady'"""
    im = L.back(light)
    itembar(im, light)
    life(im, light, hp, ice, plus)
    for i, t in enumerate(ts):
        tile(im, 40 + i * 76, 912, t, light, i + 1)
    injector(im, light, inj, wait)
    gun(im, light, n, spare)
    if far:
        bigmap(im, light, far)
    elif near:
        scope(im, light, near, NEAR[light], turn, at=AT[light])
    return N.cross(im) if cross and not near and not far else im


def mapped(light):
    return hud(light, near='sweep', n=32, wait=None, hp=.8, plus=True)


def opened(light, ts):
    im = S.body(light, 'low', True, .55)
    itembar(im, light)
    life(im, light, .8, .55, True)
    pack(im, light, ts)
    injector(im, light, 1, 9)
    gun(im, light, 32, 3)
    return im


# ---------------------------------------------------------------- how strong: the whole stroke, against what is 2 to 4 px round it
def ratio(im, m, x, y):
    h, w = m.shape
    core = m > .8
    g = lambda r: np.asarray(Image.fromarray((m * 255).astype('uint8')).filter(ImageFilter.MaxFilter(r)), float) / 255
    ring = (g(9) > .3) & (g(5) < .1)
    a = L.lum(np.asarray(im.crop((x, y, x + w, y + h)).convert('RGB'), float))
    p, b = a[core].mean(), a[ring].mean()
    return (max(p, b) + .05) / (min(p, b) + .05)


ROWS = ['red rounds', 'countdown', 'spare magazines', 'injectors', 'item name', 'item count', 'key number']


def measure():
    out = {}
    for l, _ in LIGHTS:
        LOG.clear()
        im = hud(l, cross=False)
        log = [g for g in LOG]
        for r in ROWS:
            out[r, l, 1] = min(ratio(im, *g[1:]) for g in log if g[0] == r)
        # the look as it was in UI-LOOK-1, measured the same way
        old, keep = [], L.mark
        names = {(22,): 'countdown'}

        def spy(im_, look, m, x, y, col, light, seed=1, keep_=False, soft=False, **k):
            keep(im_, look, m, x, y, col, light, seed, k.get('keep', keep_), soft)
            old.append((np.pad(np.asarray(m, float) / 255, 14), int(round(x)) - 14, int(round(y)) - 14, col, soft))
        L.mark = spy
        im = L.back(l)
        for i, it in enumerate(S.BAR[:4]):
            L.slot(im, 'B', S.BARX + i * S.SP, S.BARY, it, l, str(i + 1), i, i == 0)
        nslot = len(old)
        L.tile(im, 'B', 40, 912, HOT, l, 1)
        L.injector(im, 'B', l, 1, 9)
        L.gun(im, 'B', l, 9, 2)
        L.mark = keep
        t = [o for o in old if o[4]]
        s = [o for o in old[:nslot] if o[4]]
        rest = [o for o in old[nslot:] if o[4]]
        pick = dict(zip(['countdown', 'injectors', 'c2', 'spare magazines', 'red rounds'], rest))
        groups = {'key number': s[0::3], 'item name': s[1::3], 'item count': s[2::3], **{k: [v] for k, v in pick.items()}}
        groups['countdown'] += groups.pop('c2')
        for r in ROWS:
            out[r, l, 0] = min(ratio(im, *o[:3]) for o in groups[r])
    return out


def table():
    t = measure()
    rows = [(r, n) for r in ROWS for _, n in LIGHTS]
    im = Image.new('RGB', (W, 96 + 74 * len(ROWS) + 16), (28, 31, 37))
    d = ImageDraw.Draw(im)
    for i, (_, n) in enumerate(LIGHTS):
        d.text((430 + i * 175, 48), {'night by a fire': 'fire'}.get(n, n), font=N.F(34), fill=N.TXT, anchor='mm')
    for j, r in enumerate(ROWS):
        y = 96 + 74 * j
        d.line([(40, y), (W - 40, y)], fill=(60, 64, 72))
        d.text((40, y + 37), r, font=N.F(34, False), fill=N.TXT, anchor='lm')
        for i, (l, _) in enumerate(LIGHTS):
            a, b = t[r, l, 0], t[r, l, 1]
            d.text((424 + i * 175, y + 38), f'{a:.1f}', font=N.F(30, False), fill=N.DIM, anchor='rm')
            d.text((440 + i * 175, y + 37), f'{b:.1f}', font=N.F(38), fill=(236, 120, 104) if b < (3 if r == 'red rounds' else 4.5) else N.TXT, anchor='lm')
    for r in ROWS:
        print(r, [f'{t[r, l, 0]:.1f}>{t[r, l, 1]:.1f}' for l, _ in LIGHTS])
    return im


# ---------------------------------------------------------------- pages
def grow(im, x, y, w, h, z):
    return A.crop(im, x, y, w, h).resize((int(w * z), int(h * z)), Image.LANCZOS)


def p1():
    bl, dk = hud('bliz'), hud('dark')
    cl = S.body('day', 'climb', True, .55)
    itembar(cl, 'day')
    life(cl, 'day', .8, .5, True)
    injector(cl, 'day', 2)
    lo = cl.copy()
    climbline(cl, 'day', .62, False)
    climbline(lo, 'day', .2, True)
    pk = [S.body(l, 'low', True, .55) for l in ('day', 'dark')]
    prompt(pk[0], 'day', 1180, 560, 'search')
    prompt(pk[1], 'dark', 1180, 560, 'search', .6)
    a, b = opened('day', [HOT, HEAT, ROOF]), opened('dark', [COLD, ROOF])
    N.sheet('1_every_part', 'The cold tube, every part', 'The approved layout. Nothing has moved.', [
        ('Cons', B.NO(), ['It is made of light, so at night it is one more bright thing.', 'The open pack is a lot of black glass on white snow.', 'The key numbers and item names are still small. They are 16 px.', 'Lines on big marks can flicker when the screen is not 1080 high.', 'He must wear his crew helmet from the first minute, or nothing explains it.']),
        ('The right corner, 2 x', A.stack(A.row([grow(bl, 1380, 822, 540, 230, 2)], ['blizzard, drawn by me']), A.row([grow(dk, 1380, 822, 540, 230, 2)], ['dark night'])), []),
        ('States and life bar, 2 x', A.row([grow(dk, 22, 896, 540, 164, 2)], ['dark night, just hurt: the plus is grey']), []),
        ('Item places, 3 x', A.stack(A.row([grow(bl, S.BARX - 20, S.BARY - 14, 360, 97, 3)], ['blizzard, drawn by me']), A.row([grow(dk, S.BARX - 20, S.BARY - 14, 360, 97, 3)], ['dark night'])), ['Small text has no lines through it and no second picture.', 'The thing in his hand has a lit frame.']),
        ('Contrast: before, and now', table(), ['Small grey: the look he picked. White: now.', 'The lowest that is easy to read is 4.5 for small text and 3 for the big number.', 'Counted over the whole stroke, lines too.']),
        ('Climbing', A.row([A.crop(cl, 700, 480, 535, 400), A.crop(lo, 700, 480, 535, 400)], ['the line beside him', 'low: red']), ['Same place and width as the built line.']),
        ('Picking up', A.row([A.crop(p, 912, 440, 535, 260) for p in pk], ['one key, one word', 'held: the line fills']), []),
        ('The pack, open', A.stack(A.row([a], ['white day']), A.row([b], ['dark night'])), []),
        ('The pack at true size', A.stack(A.crop(a, 0, 490, W, 400), A.crop(b, 700, 490, W, 400)), ['Top: the state list. Bottom: the pack and what he can make by hand.'])], [])


def legend():
    items = [('fire', 'his fire'), ('wreck', 'a wreck he has stood at'), ('metal', 'metal, not known yet'), ('warm', 'something warm, not known yet'), ('sled', 'his sled'), ('mast', 'a mast he built'), ('raider', 'a machine that moves')]
    im = Image.new('RGB', (W, 78 * 4 + 20), (10, 15, 19))
    for i, (k, t) in enumerate(items):
        x, y = 50 + i // 4 * 560, 50 + i % 4 * 78
        m, c = glyph(k, 1.8)
        mark(im, m, x + 20 - m.width / 2, y - m.height / 2, c, 'day', True)
        ImageDraw.Draw(im).text((x + 66, y), t, font=N.F(30, False), fill=N.TXT, anchor='lm')
    return im


def ladder():
    """true scale: how far each step hears, on the real ground"""
    w, h, ppm = W, 760, 1.12
    im = Image.new('RGB', (w, h), (8, 13, 17))
    g = ground(w, h, ppm, 60, 60)
    put(im, 0, 0, np.ones((h, w, 3)) * np.array(PALE), g * .20)
    cx, cy = 400, 380
    y, x = np.mgrid[0:h, 0:w]
    d = np.hypot(x - cx, y - cy)
    for r, k in ((80, 1), (160, .9), (300, .8)):
        put(im, 0, 0, np.ones((h, w, 3)) * np.array(PALE), np.clip(1.8 - np.abs(d - r * ppm), 0, 1) * k)
    put(im, 0, 0, np.ones((h, w, 3)) * np.array([150, 162, 172]), np.clip(1 - (d - 45 * ppm) / 12, 0, 1) * .55)
    put(im, 0, 0, np.zeros((h, w, 3)) + np.array([8, 13, 17]), np.clip((x - 700) / 60, 0, 1) * .85)
    dr = ImageDraw.Draw(im)
    for r, t, yy in ((45, '45 m: what his eyes get in fog', 90), (80, '80 m: the first radar', 230), (160, '160 m: the better tube', 370), (300, '300 m: a mast he built', 510)):
        a = np.radians({45: -60, 80: -35, 160: 0, 300: 22}[r])
        px, py = cx + np.cos(a) * r * ppm, cy + np.sin(a) * r * ppm
        dr.line([(px, py), (740, yy)], fill=(120, 200, 210), width=2)
        for k, l in enumerate(N.wrap(t, 30, 270)):
            dr.text((750, yy + k * 36), l, font=N.F(30), fill=N.TXT, anchor='lm')
    mark(im, H.mask([P((50, 4), (84, 92), (50, 72), (16, 92))], 18, 22, 100, 100), cx - 9, cy - 11, WHITE, 'day', True)
    return im


def warming(share):
    """the tube coming on: the picture opens from one bright line"""
    im = L.back('day')
    bezel(im, RCX, RCY, RR, TUBE, 'day')
    q = TUBE * 2 - 8
    full = A.crop(mapped('day'), RCX - q // 2, RCY - q // 2, q, q)
    h = max(4, int(q * share))
    pic = np.asarray(full.resize((q, h), Image.LANCZOS).convert('RGB'), float)
    pic = pic + (np.array(PALE) - pic) * (.9 * (1 - share) ** 3)
    y, x = np.mgrid[0:h, 0:q]
    m = np.clip(TUBE - 6 - np.hypot(x - q / 2, y - h / 2), 0, 1)
    if h > 8:
        m = m * np.clip((.985 - np.hypot((x - q / 2) / (q / 2), (y - h / 2) / (h / 2))) * h / 2, 0, 1)
    put(im, RCX - q // 2, RCY - h // 2, pic, m)
    return A.crop(im, RCX - 412, RCY - 412, 824, 824)


def p2():
    def glass(how, turn=322):
        return A.crop(hud('day', near=how, turn=turn), RCX - 412, RCY - 412, 824, 824)
    on = [warming(k) for k in (.01, .45, 1)]
    s1, s2, st = glass('sweep', 60), glass('sweep', 322), glass('steady')
    N.sheet('2_the_map', 'The map, on M', 'Two ways. Both are one round tube over the middle of the screen. My pick is 1, the sweep.', [
        ('Cons of both', B.NO(), ['Any map takes some of the fog away.', 'It covers him and what is in front of him.', 'The game does not stop while it is open.']),
        ('Open and close', A.row(on, ['press M', '0.1 s', '0.2 s: on']), ['M again closes it, the same way back, in 0.1 s.', 'Aiming, shooting, running, jumping or a hit closes it at once.']),
        ('The game goes on. What he risks', B.NO(), ['He can only walk, at half speed.', 'He cannot see what comes at him. He only hears it.', 'The cold goes on, and his fire burns down.', 'His countdowns go on too.']),
        ('1  The sweep: an arm goes round every 4 s', A.row([s1, s2], ['the arm lights it', 'then it fades']), ['He loses: a mark can be 4 s old.', 'He loses: he must wait a turn, with the map over his eyes.', 'He keeps: the fog. He knows something is there, not what it is.', 'He keeps: being afraid to look for too long.']),
        ('1  On the screen', A.row([mapped('day')], ['press M: what is near him now']), []),
        ('1  Wheel out', A.row([hud('day', far='sweep')], ['all the ground he has walked']), ['Black: he has never been there. Old ground is dim.', 'Marks stay where he last heard them, so they can be wrong.']),
        ('2  Steady: always on, always right', A.row([s2, st], ['1, the sweep', '2, steady']), ['He loses: the fright. He sees every machine at once.', 'He loses: getting lost.', 'He gets: one short look is enough.', 'He gets: a map he never has to doubt.']),
        ('2  Wheel out', A.row([hud('day', far='steady')], ['every mark is where it is now, machines too']), []),
        ('With the pack', A.stack(A.row([mapped('day')], ['M: the map']), A.row([opened('day', [HOT, HEAT, ROOF])], ['Tab: the pack'])), ['Only one is open at a time. They need the same place.', 'Tab on the map: the map closes and the pack opens. M on the pack: the other way.', 'He loses: he cannot look at both at once.']),
        ('What the marks mean', legend(), ['An unknown mark gets its shape after he has stood by it.', 'On the map, red is only for machines and orange is only for heat.']),
        ('How far it hears', ladder(), ['Not tested.', 'Machines show only with a listening part, a turret or a mast.', 'In a blizzard the reach is half, and snow fills the glass.'])], [])


def p3():
    ims, ms = {l: hud(l) for l, _ in LIGHTS}, {l: mapped(l) for l, _ in LIGHTS}
    two = (('day', 'bliz'), ('fire', 'dark'))
    crops = lambda d, *b: A.stack(*[A.row([A.crop(d[l], *b) for l in k], [NAMES[l] for l in k]) for k in two])
    N.sheet('3_four_lights', 'The whole screen, four lights', 'A fight: just hurt, low on rounds. Then the same screen with the map open.', [
        ('Cons', B.NO(), ['Seven things are on the screen in a fight.', 'In the dark the open map is the brightest thing he has.']),
        ('In a fight', A.stack(*[A.row([ims[l]], [NAMES[l]]) for l, _ in LIGHTS]), []),
        ('The map open', A.stack(*[A.row([ms[l]], [NAMES[l]]) for l, _ in LIGHTS]), []),
        ('The right corner at true size', crops(ims, 1385, 800, 535, 280), []),
        ('The left corner at true size', crops(ims, 0, 800, 535, 280), [])], [])


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    N.OUT = OUT
    for k in sys.argv[1] if len(sys.argv) > 1 else '123':
        dict(zip('123', (p1, p2, p3)))[k]()
