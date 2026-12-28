"""UI-FRAME-1, a TRY: every part in a metal bracket like the approved iced life bar (v05), cold glass only behind running
   numbers, real pictures of the items.   python ui_frame_1.py [1234]   -> reports/ui/ui-frame-1/
   Item pictures come first: blender -b -P ui_frame_1_items.py"""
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
import ui_tube_1 as T
from ui_state_1 import W, SS, OR, PALE, WHITE, SOFT, HOT, COLD, HEAT, ROOF, shape, clock
from ui_look_1 import put, blur, box, noise, LIGHTS

OUT = os.path.join(N.ROOT, 'reports/ui/ui-frame-1')
V5 = os.path.join(N.ROOT, 'ArtSource/Board/Cold/life_bar_v05')
NAMES, RD, DIM = T.NAMES, T.RD, T.DIM
DIMM = {'day': (1, 1, 1), 'bliz': (1, 1, 1), 'fire': (.90, .85, .81), 'dark': (.72, .75, .80)}     # the whole of the metal at night
STEEL, WALL, DEEP = (100, 104, 110), (66, 70, 76), (46, 49, 54)
SLOT = (54, 58, 63)                                    # the first two are v05's own
OLD = {k: getattr(T, k) for k in ('bezel', 'itembar', 'life', 'tile', 'injector', 'gun', 'pack')}


# ---------------------------------------------------------------- metal
def brushed(w, h, col, seed, k=1.0):
    """v05's steel: flat grey, short level strokes, a little of Art's worn sheet"""
    r = np.random.default_rng(seed)
    m = Image.new('L', (w, h), 128)
    d = ImageDraw.Draw(m)
    for _ in range(int(w * h / 34)):
        x, y, n = r.integers(-6, w), r.integers(0, h), r.integers(2, 9)
        d.line([(x, y), (x + n, y)], fill=int(128 + r.choice((-16, -10, 8)) * k))
    a = np.asarray(m, float) - 128
    s = L.steel(w, h, seed).mean(-1)
    return np.ones((h, w, 3)) * np.array(col, float) + (a + np.clip(s - s.mean(), -34, 26) * .34 * k)[..., None]


def bracket(im, x, y, w, h, light, seed=1, rivets='ends', r=5):
    x, y, w, h = int(x), int(y), int(w), int(h)
    c = brushed(w, h, STEEL, seed)
    c[:1], c[-1:] = (152, 158, 166), (52, 54, 58)
    c[1:2] = c[1:2] * .5 + np.array((126, 131, 138)) * .5
    c[:, :1], c[:, -1:] = c[:, :1] * .8 + 28, c[:, -1:] * .72
    n = noise(w, h, seed + 9, 3)                    # rubbed corners
    e, _ = L.edge(w, h)
    c += ((e < 3) & (n > .72))[..., None] * 9
    k = np.array(DIMM[light])
    put(im, x + 2, y + 3, np.zeros((h, w, 3)), box(w, h, r) * .30)
    put(im, x, y, c * k, box(w, h, r) * .97)
    pts = {'ends': [(4.5, h / 2), (w - 5.5, h / 2)], 'corners': [(5, 5), (w - 6, 5), (5, h - 6), (w - 6, h - 6)], None: []}[rivets]
    for px, py in pts:
        rivet(im, x + px, y + py, light)


def rivet(im, cx, cy, light, r=2.0):
    q = int(r * 2 + 5)
    x0, y0 = int(cx - q / 2), int(cy - q / 2)
    yy, xx = np.mgrid[0:q, 0:q]
    d = np.hypot(xx + x0 - cx, yy + y0 - cy)
    k = np.array(DIMM[light])
    put(im, x0, y0, np.ones((q, q, 3)) * np.array((48, 50, 54)) * k, np.clip(r + 1.4 - d, 0, 1))
    put(im, x0, y0, np.ones((q, q, 3)) * np.array((136, 142, 149)) * k, np.clip(r + .3 - d, 0, 1))


def well(im, x, y, w, h, light, seed=2, col=WALL, r=3):
    """a place cut into the metal: v05's back wall, its shadow along the top"""
    x, y, w, h = int(x), int(y), int(w), int(h)
    c = brushed(w, h, col, seed, .6)
    yy, xx = np.mgrid[0:h, 0:w]
    c *= (1 - .62 * np.clip(1 - yy / 5, 0, 1) - .22 * np.clip(1 - xx / 4, 0, 1))[..., None]
    c[-1:] = c[-1:] * .4 + np.array((140, 146, 153)) * .6
    put(im, x, y, c * np.array(DIMM[light]), box(w, h, r))


def glass(im, x, y, w, h, light, seed=3):
    """a small tube window: a dark lip, black glass, lines"""
    x, y, w, h = int(x), int(y), int(w), int(h)
    k = np.array(DIMM[light])
    put(im, x - 2, y - 2, np.ones((h + 4, w + 4, 3)) * np.array((40, 43, 47)) * k, box(w + 4, h + 4, 5))
    put(im, x - 1, y + h + 1, np.ones((1, w + 2, 3)) * np.array((150, 156, 163)) * k, np.ones((1, w + 2)) * .7)
    yy, xx = np.mgrid[0:h, 0:w]
    d = np.hypot((xx - w / 2) / (w / 2), (yy - h / 2) / (h / 2))
    c = np.array([8, 13, 17]) + np.clip(1.15 - d, 0, 1)[..., None] * np.array([13, 23, 29])
    c[(np.arange(h) + y) % 3 == 0] *= .62
    c += (np.clip(1 - np.abs(yy - 2 - xx * .02) / 1.6, 0, 1) * np.clip(1 - xx / w * 1.3, 0, 1))[..., None] * 26
    put(im, x, y, c, box(w, h, 4))


# ---------------------------------------------------------------- marks on metal are paint: no glow, no lines
def paint(im, m, x, y, col, light, name=''):
    x, y, p = int(round(x)), int(round(y)), 14
    m = np.pad(np.asarray(m, float) / 255, p)
    h, w = m.shape
    one = np.ones((h, w, 3))
    put(im, x - p, y - p, one * np.array([16, 17, 20]), np.clip(blur(m, 2.6) * 4.2, 0, 1) * .93)
    put(im, x - p, y - p, one * np.array(col, float) * T.SMALLM[light], m)
    T.LOG.append((name, m, x - p, y - p))


def say(im, x, cy, s, px, col, light, anchor='m', name=''):
    f = ImageFont.truetype(S.B612, int(px * SS))
    w, h = int(f.getlength(s) / SS) + 12, int(px * 1.6)
    m = Image.new('L', (w * SS, h * SS))
    ImageDraw.Draw(m).text((w * SS / 2, h * SS / 2), s, font=f, fill=255, anchor='mm')
    paint(im, m.resize((w, h), Image.LANCZOS), {'m': x - w / 2, 'l': x - 6, 'r': x - w + 6}[anchor], cy - h / 2, col, light, name)


# ---------------------------------------------------------------- pictures
_pic = {}


def picture(name, q, flip=False):
    """washed out to our colours: 40 % of the colour gone, blacks lifted"""
    if (name, q, flip) not in _pic:
        a = Image.open(os.path.join(OUT, '_items', name + '.png')).convert('RGBA')
        if name == 'rifle_side':
            a = a.crop(a.getbbox())
            a = a.resize((q, int(a.height * q / a.width)), Image.LANCZOS)
        else:
            a = a.resize((q, q), Image.LANCZOS)
        if flip:
            a = a.transpose(Image.FLIP_LEFT_RIGHT)
        v = np.asarray(a, float)
        c, al = v[..., :3], v[..., 3] / 255
        g = c.mean(-1, keepdims=True)
        c = g + (c - g) * .6
        c = 18 + c * .93
        for _ in range(12):                          # every picture is lifted until its bright third is bright enough
            b = np.sort(L.lum(c)[al > .9])
            if b[-len(b) // 3:].mean() >= .34:
                break
            c = np.clip(c * 1.09 + 3, 0, 236)
        for _ in range(12):                          # and a pale one is held down, so the count over it stays clear
            if L.lum(c)[al > .9].mean() <= .36:
                break
            c = c * .95
        _pic[name, q, flip] = np.clip(c, 0, 236), al
    return _pic[name, q, flip]


def place(im, name, x, y, q, light, flip=False, faint=1.0):
    c, al = picture(name, q, flip)
    h, w = al.shape
    p = 6
    sh = blur(np.pad(al, p), 2)
    put(im, x - p + 1, y - p + 2, np.zeros((h + 2 * p, w + 2 * p, 3)) + 12, np.clip(sh * 1.4, 0, 1) * .60 * faint)
    put(im, x, y, c * np.array(DIMM[light]), al * faint)


# ---------------------------------------------------------------- the parts, at the approved places
STAND = {'injector', 'flare', 'match', 'flake', 'cobble', 'coat', 'kindling'}     # no model of their own
MARK = [True]


def standin(im, name, x, y, q):
    """an orange corner on the SHEET, not a part of the HUD: this picture is a stand-in"""
    if MARK[0] and name in STAND:
        k = max(13, q // 5)
        ImageDraw.Draw(im).polygon([(x + q - k, y), (x + q - 1, y), (x + q - 1, y + k - 1)], fill=(240, 150, 58))


def slotin(im, x, y, it, light, key='', seed=0, on=False):
    q = S.SL
    well(im, x, y, q, q, light, 60 + seed, tuple(v + 10 for v in SLOT) if on else SLOT if it else tuple(int(v * .74) for v in SLOT))
    if it:
        place(im, it[0], x + 5, y + (3 if len(it) > 2 else 5), q - 10, light)
        if it[1] > 1:
            say(im, x + q - 6, y + q - 13, str(it[1]), 20, WHITE, light, 'r', 'item count')
        if len(it) > 2:                             # wear: a small copy of the life bar's slot
            d = ImageDraw.Draw(im)
            d.rectangle([x + 6, y + q - 9, x + q - 7, y + q - 5], fill=(22, 24, 27))
            d.rectangle([x + 7, y + q - 8, x + 7 + int((q - 15) * it[2]), y + q - 6], fill=tuple(int(v * T.SMALLM[light]) for v in WHITE))
    if on:                                          # in his hand: a bright frame
        m = np.zeros((q, q))
        m[:3], m[-3:], m[:, :3], m[:, -3:] = 1, 1, 1, 1
        put(im, x, y, np.ones((q, q, 3)) * np.array((226, 233, 240)) * T.SMALLM[light], m * box(q, q, 3))
    if it:
        standin(im, it[0], x, y, q)
    if key:
        say(im, x + 7, y + 13, key, 16, (222, 228, 234), light, 'l', 'key number')


BAR = [('axe', 1, .6), ('match', 12), ('stick', 24), ('kindling', 20), ('cobble', 4), ('tin', 3), ('flare', 2), None, None, None]
PACK = [('stick', 50), ('kindling', 7), ('flake', 3), ('cobble', 5), ('coat', 1)] + [None] * 15


def itembar(im, light, on=0, items=None):
    bracket(im, S.BARX - 9, S.BARY - 6, S.SP * 10 - 6 + 18, S.SL + 12, light, 11)
    for i, it in enumerate(items or BAR):
        slotin(im, S.BARX + i * S.SP, S.BARY, it, light, str((i + 1) % 10), i, i == on)


def tex(n, k=1):
    return Image.open(f'{V5}/textures/{n}{"@2x" if k == 2 else ""}.png').convert('RGBA')


def v05(hp, ice, k=1, only='metal back fill shadow frost rim'):
    """the approved bar, from its own files, in its own order (HANDOFF.md). Clear picture, 24 px spare above and below"""
    im = Image.new('RGBA', (400 * k, 72 * k))
    X, Y = 4 * k, 24 * k
    now = ['metal']
    A_ = lambda t, x, y: im.alpha_composite(t, (int(x), int(y))) if now[0] in only.split() else None
    A_(tex('lb_housing', k), X, Y)
    now[0] = 'back'
    A_(tex('lb_backwall', k), X + 9 * k, Y + 6 * k)
    n, q = int(340 * hp) * k, int(340 * ice) * k
    now[0] = 'fill'
    A_(Image.new('RGBA', (n, 12 * k), (138, 40, 34, 255)), X + 9 * k, Y + 6 * k)
    now[0] = 'shadow'
    A_(tex('lb_inner_shadow', k), X + 9 * k, Y + 6 * k)
    now[0] = 'frost'
    t = tex('lb_frost_tile', k)
    strip = Image.new('RGBA', (340 * k, 12 * k))
    for i in range(5):
        strip.paste(t, (i * 68 * k, 0))
    fade = lambda s, a: Image.merge('RGBA', (*s.split()[:3], s.split()[3].point(lambda v: int(v * a / 255))))
    if min(n, q):
        A_(fade(strip.crop((0, 0, min(n, q), 12 * k)), 122), X + 9 * k, Y + 6 * k)
    if q > n:
        A_(Image.new('RGBA', (q - n, 12 * k), (222, 232, 242, 102)), X + 9 * k + n, Y + 6 * k)
        A_(fade(strip.crop((n, 0, q, 12 * k)), 163), X + 9 * k + n, Y + 6 * k)
        if ice < 1:
            A_(tex('lb_slot_front', k), X + 9 * k + q, Y + 6 * k)
    now[0] = 'rim'
    c = int(358 * ice) * k
    if c:
        A_(tex('lb_rim_top', k).crop((0, 0, c, 16 * k)), X, Y - 8 * k)
        A_(tex('lb_rim_bottom', k).crop((0, 0, c, 16 * k)), X, Y + 16 * k)
        nd = tex('lb_front_needles', k)
        if ice < 1:
            A_(nd, X + c - k, Y - 5 * k), A_(nd.transpose(Image.FLIP_TOP_BOTTOM), X + c - k, Y + 23 * k)
        else:
            A_(tex('lb_ice_cap', k), X + 349 * k, Y - 3 * k)
    return im


def life(im, light, hp, ice, plus=None):
    a = np.asarray(v05(hp, ice), float)
    put(im, 36, 1016 - 24, a[..., :3] * np.array(DIMM[light]), a[..., 3] / 255)
    if plus is not None:
        bracket(im, 401, 1016, 24, 24, light, 8, None)
        m = H.mask([H.R(35, 4, 65, 96), H.R(4, 35, 96, 65)], 14, 14, 100, 100)
        paint(im, m, 406, 1021, WHITE if plus else (62, 66, 72), light, 'healing plus')


def tab(im, cx, cy, s, light, seed):
    """a clock that runs: glass in a small bracket"""
    bracket(im, cx - 37, cy - 14, 74, 28, light, seed, None, 4)
    glass(im, cx - 32, cy - 9, 64, 19, light, seed)
    T.words(im, cx, cy + .5, s, 19, WHITE, light, name='countdown')


def tile(im, x, y, t, light, seed=1, time=True):
    bracket(im, x, y, 64, 64, light, 40 + seed, 'corners')
    well(im, x + 9, y + 9, 46, 46, light, 44 + seed)
    paint(im, shape(t[1], 38, 64, 64, 13, 13), x, y, (240, 150, 58) if t[2] == OR else (222, 230, 238), light, 'state')
    if t[3] and time:
        tab(im, x + 32, y + 81, clock(t[3]), light, 60 + seed)


def injector(im, light, n, wait=None, x=H.IX, y=H.IY):
    bracket(im, x, y, 64, 64, light, 51, None)
    well(im, x + 5, y + 5, 54, 54, light, 52)
    place(im, 'injector', x + 4, y + 5, 46, light, faint=.45 if wait or not n else 1)
    standin(im, 'injector', x, y, 64)
    glass(im, x + 34, y + 32, 24, 26, light, 53)
    T.words(im, x + 46, y + 45.5, str(n), 22, WHITE if n else (150, 158, 168), light, name='injectors')
    if wait:
        tab(im, x + 27, y - 17, clock(wait), light, 77)


def gun(im, light, n, spare, x=H.GX, y=H.GY):
    bracket(im, x, y, H.GW, H.GH, light, 23, 'corners')
    well(im, x + 12, y + 10, 172, 84, light, 24)
    place(im, 'rifle_side', x + 18, y + 14, 160, light, True)
    paint(im, H.ammomask('mag', .8), x + 22, y + 66, (222, 230, 238), light)
    say(im, x + 50, y + 79, str(spare), 28, WHITE, light, 'l', 'spare magazines')
    glass(im, x + 194, y + 12, 106, 80, light, 25)
    T.words(im, x + H.GW - 18, y + 52, str(n), H.BIG, RD if n <= 10 else WHITE, light, 'r', True, name='red rounds' if n <= 10 else 'rounds')


def thin(im, light, share, col, x, y, w, h):
    """a metal slot that fills, like the life bar. Tall ones fill from below"""
    bracket(im, x - 4, y - 4, w + 8, h + 8, light, 9, None, 3)
    well(im, x, y, w, h, light, 10, DEEP, 1)
    if h > w:
        n = int(h * share)
        put(im, x, y + h - n, np.ones((n, w, 3)) * np.array(col) * T.SMALLM[light], np.ones((n, w)))
    else:
        n = int(w * share)
        put(im, x, y, np.ones((h, n, 3)) * np.array(col) * T.SMALLM[light], np.ones((h, n)))


def prompt(im, light, x, y, word, fill=None):
    w = int(ImageFont.truetype(S.B612, 26).getlength(word)) + 80
    x0 = int(x - w / 2)
    bracket(im, x0, y - 24, w, 48, light, 31, None)
    well(im, x0 + 5, y - 19, w - 10, 38, light, 32)
    bracket(im, x0 + 10, y - 15, 30, 30, light, 33, None, 4)
    say(im, x0 + 25, y, 'F', 20, WHITE, light, name='key')
    say(im, x0 + 52, y, word, 26, WHITE, light, 'l', 'prompt')
    if fill is not None:
        thin(im, light, fill, WHITE, x0 + 5, y + 30, w - 10, 5)


def panel(im, x, y, w, h, light, seed):
    bracket(im, x, y, w, h, light, seed, 'corners', 6)
    well(im, x + 10, y + 10, w - 20, h - 20, light, seed + 1, WALL)


def pack(im, light, ts):
    panel(im, S.PX, S.PY, S.PW, S.PH, light, 71)
    say(im, S.PX + 18, S.PY + 25, 'pack', 20, WHITE, light, 'l', 'panel title')
    for i, it in enumerate(PACK):
        slotin(im, S.PX + 12 + i % 5 * S.SP, S.PY + 42 + i // 5 * S.SP, it, light, '', 20 + i)
    panel(im, 1179, 687, 405, 183, light, 73)
    say(im, 1197, 710, 'by hand', 20, WHITE, light, 'l')
    for i, t in enumerate(('axe', 'bench')):
        well(im, 1195, 729 + i * 66, 373, 60, light, 75 + i, DEEP)
        if os.path.exists(os.path.join(OUT, '_items', t + '.png')):
            place(im, t, 1201, 732 + i * 66, 54, light)
        say(im, 1268, 759 + i * 66, t, 22, WHITE, light, 'l')
    h = S.ROWH * len(ts)
    panel(im, S.LX, S.PY, S.LW, h, light, 78)
    for i, t in enumerate(ts):
        Y = S.PY + 12 + i * S.ROWH
        tile(im, S.LX + 14, Y, t, light, i, False)
        say(im, S.LX + 92, Y + 17, t[0], 24, WHITE, light, 'l', 'state name')
        if t[3]:
            glass(im, S.LX + S.LW - 98, Y + 3, 80, 28, light, 80)
            T.words(im, S.LX + S.LW - 58, Y + 17.5, clock(t[3]), 24, WHITE, light)
        say(im, S.LX + 92, Y + 47, t[5], 20, (214, 220, 227), light, 'l', 'state line')


def bezel(im, cx, cy, R, r, light, seed=3, only=None):
    """the map's frame: the same steel as the bars, round, on four feet"""
    k = np.array(DIMM[light])
    for a in (45, 135, 225, 315) if only in (None, 'feet') else ():     # the feet
        t = brushed(96, 96, STEEL, seed + a)
        t[:1], t[-1:] = (152, 158, 166), (52, 54, 58)
        fx, fy = cx + np.cos(np.radians(a)) * (R - 6), cy + np.sin(np.radians(a)) * (R - 6)
        put(im, fx - 48, fy - 48, t * k, box(96, 96, 7))
    if only == 'feet':
        for a in (45, 135, 225, 315):
            rivet(im, cx + np.cos(np.radians(a)) * (R + 38), cy + np.sin(np.radians(a)) * (R + 38), light, 4)
        return
    q = R * 2 + 2
    y, x = np.mgrid[0:q, 0:q] - R
    d = np.hypot(x, y)
    if only != 'glass':
        put(im, cx - R + 2, cy - R + 4, np.zeros((q, q, 3)), np.clip(R + 1 - d, 0, 1) * .35 * (1 if only is None else np.clip(d - r - 8, 0, 1)))
    c = brushed(q, q, STEEL, seed)
    up = np.clip(-(x * .4 + y) / R, -1, 1)[..., None]
    lip = np.clip(1.8 - np.abs(d - R + 1.5), 0, 1)[..., None]
    c = c * (1 - lip) + (102 + 52 * up) * lip
    lip = np.clip(3 - np.abs(d - r - 2), 0, 1)[..., None]
    c = c * (1 - lip) + (62 - 40 * up) * lip
    g = np.array([8, 13, 17]) + np.clip(1 - d / r, 0, 1)[..., None] * np.array([12, 21, 27])
    g[(np.arange(q) + cy - R) % 3 == 0] *= .66
    m = np.clip(r - d + .5, 0, 1)[..., None]
    if only == 'glass':                             # goes a little under the ring, so no gap shows when the ring moves
        put(im, cx - R, cy - R, g, np.clip(r + 3 - d, 0, 1))
        return
    if only == 'ring':
        put(im, cx - R, cy - R, c * k, np.clip(R - d + .5, 0, 1) * (1 - m[..., 0]))
    else:
        put(im, cx - R, cy - R, c * k * (1 - m) + g * m, np.clip(R - d + .5, 0, 1))
    for a in (45, 135, 225, 315):
        c_, s_ = np.cos(np.radians(a)), np.sin(np.radians(a))
        rivet(im, cx + c_ * (R + r) / 2, cy + s_ * (R + r) / 2, light, 5)
        if only is None:
            rivet(im, cx + c_ * (R + 38), cy + s_ * (R + 38), light, 4)


def metal(on=True):
    """UI-TUBE-1's screens with these parts in them"""
    for k in OLD:
        setattr(T, k, globals()[k] if on else OLD[k])


# ---------------------------------------------------------------- how strong
ROWS = ['red rounds', 'countdown', 'injectors', 'spare magazines', 'item count', 'key number']


def measure():
    out = {}
    MARK[0] = False
    for new in (0, 1):
        metal(bool(new))
        for l, _ in LIGHTS:
            T.LOG.clear()
            im = T.hud(l, cross=False)
            for r in ROWS:
                out[r, l, new] = min(T.ratio(im, *g[1:]) for g in T.LOG if g[0] == r)
    for l, _ in LIGHTS:                             # a picture: its brightest third against the bare metal round it
        low = []
        for n in [i[0] for i in BAR + PACK if i]:
            im = Image.new('RGB', (69, 69))
            well(im, 0, 0, 69, 69, l, 60, SLOT)
            b = L.lum(np.asarray(im, float))[8:-6, 6:-6].mean()
            place(im, n, 5, 5, 59, l)
            v = np.sort(L.lum(np.asarray(im, float))[5:64, 5:64][picture(n, 59)[1] > .9])
            p = v[-len(v) // 3:].mean()
            low.append(((max(p, b) + .05) / (min(p, b) + .05), n))
        out['picture', l, 1] = min(low)[0]
        print(l, sorted((round(a, 1), n) for a, n in low)[:4])
    MARK[0] = True
    return out


def table():
    t = measure()
    rows = ROWS + ['picture']
    im = Image.new('RGB', (W, 96 + 74 * len(rows) + 16), (28, 31, 37))
    d = ImageDraw.Draw(im)
    for i, (_, n) in enumerate(LIGHTS):
        d.text((430 + i * 175, 48), {'night by a fire': 'fire'}.get(n, n), font=N.F(34), fill=N.TXT, anchor='mm')
    for j, r in enumerate(rows):
        y = 96 + 74 * j
        d.line([(40, y), (W - 40, y)], fill=(60, 64, 72))
        d.text((40, y + 37), {'picture': 'weakest picture'}.get(r, r), font=N.F(34, False), fill=N.TXT, anchor='lm')
        for i, (l, _) in enumerate(LIGHTS):
            b = t[r, l, 1]
            if (r, l, 0) in t:
                d.text((424 + i * 175, y + 38), f'{t[r, l, 0]:.1f}', font=N.F(30, False), fill=N.DIM, anchor='rm')
            d.text((440 + i * 175, y + 37), f'{b:.1f}', font=N.F(38), fill=(236, 120, 104) if b < (3 if r in ('red rounds', 'picture') else 4.5) else N.TXT, anchor='lm')
        print(r, [(f'{t[r, l, 0]:.1f}>' if (r, l, 0) in t else '') + f'{t[r, l, 1]:.1f}' for l, _ in LIGHTS])
    return im


# ---------------------------------------------------------------- pages
TRY = 'A try, not decided. Orange corner: my stand-in picture, no model of its own. The corner is a note, not part of the screen. '
grow = T.grow


def ref():
    """top: the approved sheet itself. Below: the same files, in this try"""
    s = Image.open(f'{V5}/life_bar_v05.png').convert('RGB')
    a = s.crop((784, 748, 1526, 858)).resize((1080, 160), Image.LANCZOS)
    b = Image.new('RGB', (1080, 160), (22, 25, 32))
    t = v05(.4, .7, 2)
    t = t.resize((int(t.width * 1.37), int(t.height * 1.37)), Image.LANCZOS)
    b.paste(t, (26, 160 // 2 - t.height // 2), t)
    return A.stack(A.row([a], ['the sheet he approved, 14 December']), A.row([b], ['this try: the same picture files']))


def p1():
    metal()
    day, bl, dk = T.hud('day'), T.hud('bliz'), T.hud('dark')
    cl = S.body('day', 'climb', True, .55)
    itembar(cl, 'day', None), life(cl, 'day', .8, .5, True), injector(cl, 'day', 2)
    lo = cl.copy()
    thin(cl, 'day', .62, WHITE, 1022, 620, 5, 150), thin(lo, 'day', .2, (226, 70, 56), 1022, 620, 5, 150)
    pk = [S.body(l, 'low', True, .55) for l in ('day', 'dark')]
    prompt(pk[0], 'day', 1180, 560, 'search'), prompt(pk[1], 'dark', 1180, 560, 'search', .6)
    a, b = T.opened('day', [HOT, HEAT, ROOF]), T.opened('dark', [COLD, ROOF])
    N.sheet('1_every_part', 'Metal brackets, glass for the numbers', TRY + 'The approved layout has not moved.', [
        ('Cons', B.NO(), ['It is heavier. The item bar is now one strip of steel, 762 px wide.', 'Grey steel on a grey world: it can look dull.', 'In the slots the names are gone. A picture must do the job alone.', 'Key numbers are weaker: 10.3 before, 5.3 now, on snow.', 'Two looks on one screen: metal and glass.']),
        ('The whole screen', A.row([day], ['white day, a fight']), []),
        ('What it copies', ref(), ['File: ArtSource/Board/Cold/life_bar_v05/life_bar_v05.png', 'He said: I like this life bar version already.', 'Same steel, same edge, same rivets, same red, same ice.', 'Ice is only ever on the life bar. On other parts it would lie about the cold.']),
        ('The right corner, 2 x', A.stack(A.row([grow(bl, 1380, 822, 540, 230, 2)], ['blizzard, drawn by me']), A.row([grow(dk, 1380, 822, 540, 230, 2)], ['dark night'])), ['The rifle is the grey-box model in the game now.', 'The injector is my stand-in. There is no model yet.']),
        ('States and life bar, 2 x', A.row([grow(dk, 22, 896, 540, 164, 2)], ['dark night, just hurt: the plus is dark']), []),
        ('Item bar, 3 x', A.stack(A.row([grow(bl, S.BARX - 20, S.BARY - 14, 360, 97, 3)], ['1 is in his hand: bright frame']), A.row([grow(bl, S.BARX + 355, S.BARY - 14, 360, 97, 3)], ['8, 9 and 0 are empty: darker'])), ['The number at the bottom is how many. One thing shows no number.', 'The white line under the axe is its wear.']),
        ('What gets glass', B.NO(), ['Rounds. Injectors left. Any clock that runs.', 'That is all. My rule: glass only for a number that changes while he fights or waits.']),
        ('What stays metal', B.NO(), ['Climbing line: it is a bar, and bars are metal, like his life.', 'State pictures, spare magazines, item counts, key numbers, the pack.']),
        ('Contrast: full glass, and now', table(), ['Small grey: the last sheet. White: now.', 'Easy to read starts at 4.5 for small text, and 3 for the big number and pictures.', 'Picture: its brightest third against the metal.']),
        ('Climbing', A.row([A.crop(cl, 700, 480, 535, 400), A.crop(lo, 700, 480, 535, 400)], ['a slot that empties', 'low: red']), []),
        ('Picking up', A.row([A.crop(p, 912, 440, 535, 260) for p in pk], ['one key, one word', 'held: the slot fills']), []),
        ('The pack, open', A.stack(A.row([a], ['white day']), A.row([b], ['dark night'])), []),
        ('The pack at true size', A.stack(A.crop(a, 0, 490, W, 400), A.crop(b, 700, 490, W, 400)), [])], [])


REAL = [('axe', 'axe', 'real model', 1), ('stick', 'stick', 'real model, one from the bundle', 1), ('tin', 'food tin', 'real model, one cut from the stack', 1),
        ('rifle', 'rifle', 'the grey boxes in the game', 2), ('kindling', 'kindling', 'my stand-in: a loose heap. Art makes the ground model', 0), ('coat', 'coat', 'cut off a body model of ours. No coat of its own', 2),
        ('injector', 'injector', 'no model. My stand-in', 0), ('flare', 'flare', 'no model. My stand-in', 0), ('match', 'matches', 'no model. My stand-in: the box', 0), ('flake', 'flake', 'no model. My stand-in', 0), ('cobble', 'cobble', 'no model. My stand-in', 0)]


def roll():
    im = Image.new('RGB', (W, 176 * len(REAL)), (28, 31, 37))
    d = ImageDraw.Draw(im)
    for i, (k, n, t, how) in enumerate(REAL):
        y = i * 176
        d.line([(40, y), (W - 40, y)], fill=(60, 64, 72))
        bracket(im, 40, y + 13, 150, 150, 'day', i, 'corners')
        well(im, 50, y + 23, 130, 130, 'day', i + 30)
        place(im, k, 55, y + 28, 120, 'day')
        standin(im, k, 40, y + 13, 150)
        bracket(im, 224, y + 47, 81, 81, 'day', i + 5, None)
        slotin(im, 230, y + 53, (k, 1), 'day', '', i)
        d.text((345, y + 66), n, font=N.F(36), fill=N.TXT, anchor='lm')
        d.text((345, y + 112), t, font=N.F(28, False), fill=((236, 160, 90), (150, 206, 160), N.DIM)[how], anchor='lm')
    return im


def kinds():
    im = Image.new('RGB', (W, 330), (120, 126, 133))
    for i, (it, on, t) in enumerate(((None, False, 'empty'), (('stick', 24), False, 'a stack'), (('stick', 24), True, 'in his hand'), (('axe', 1, .6), False, 'wears out'))):
        q = Image.new('RGB', (87, 87), (120, 126, 133))
        bracket(q, 3, 3, 81, 81, 'day', 4, None)
        slotin(q, 9, 9, it, 'day', str(i + 1), i, on)
        im.paste(q.resize((244, 244), Image.LANCZOS), (14 + i * 268, 10))
        ImageDraw.Draw(im).text((136 + i * 268, 290), t, font=N.F(30), fill=(20, 22, 26), anchor='mm')
    return im


def woods():
    """matches, stick, kindling side by side: 3 x, then true size in the four lights"""
    three = [('match', 12), ('stick', 24), ('kindling', 20)]
    def strip(l, col):
        q = Image.new('RGB', (S.SP * 3 + 24, 93), col)
        bracket(q, 6, 6, S.SP * 3 + 12, 81, l, 4, None)
        for i, it in enumerate(three):
            slotin(q, 15 + i * S.SP, 12, it, l, str(i + 2), i)
        return q
    big = strip('day', (120, 126, 133))
    im = Image.new('RGB', (W, 300 + 160), (120, 126, 133))
    b = big.resize((big.width * 3, big.height * 3), Image.LANCZOS)
    im.paste(b, ((W - b.width) // 2, 10))
    d = ImageDraw.Draw(im)
    for i, (l, n) in enumerate(LIGHTS):
        col = {'day': (176, 180, 184), 'bliz': (186, 191, 196), 'fire': (70, 38, 18), 'dark': (16, 18, 21)}[l]
        d.rectangle([i * 270, 300, i * 270 + 269, 460], fill=col)
        q = strip(l, col)
        im.paste(q, (i * 270 + (270 - q.width) // 2, 312))
        d.text((i * 270 + 135, 432), {'night by a fire': 'fire'}.get(n, n), font=N.F(28), fill=(20, 22, 26) if l in ('day', 'bliz') else N.TXT, anchor='mm')
    return A.stack(A.row([im], ['top: 3 x. Below: true size']))


def p2():
    metal()
    N.sheet('2_item_pictures', 'Real pictures in the slots', TRY + 'Left: big. Right: true size in a slot.', [
        ('Cons', B.NO(), ['Stick, axe and rifle are long and thin, so they are small in a square.', 'I made the axe handle 1.6 x, its head 1.5 x and the stick 2.6 x thicker, or they vanish.', 'Matches show as a box, so one match and a full box look the same. Only the number tells.', 'A new item cannot go in the game until it has a model.']),
        ('A slot, 3 x', kinds(), ['When he picks a thing, its name shows over the bar for 2 s. My call, not drawn.']),
        ('Three that looked alike', woods(), ['A box, one stick, a crumbled heap. The heap is what the director asked for.']),
        ('Every item', roll(), ['No log here. It is hauled, so it never sits in a slot.']),
        ('How we make them', B.NO(), ['One small scene: fixed camera, fixed light, clear back.', 'Each model is put in it and a picture is saved, 276 px, for big screens too.', 'One long thing lies from bottom left to top right. Heaps and boxes lie flat.', 'Then 40 % of the colour is taken out, so they sit in our grey world.', 'Dark things are made brighter, and very pale things a little darker.', 'When a model changes, the same script makes a new picture.']),
        ('What is missing', B.NO(), ['No model at all: injector, flare, match, flake, cobble.', 'Kindling: Art makes a ground model, a loose heap.', 'Only grey boxes: rifle.', 'No model of its own: the coat.', 'The flare has an orange band, not red. Red is only for danger.'])], [])


def p3():
    metal()

    def tube(how, turn=322):
        return A.crop(T.hud('day', near=how, turn=turn), 530, 40, 860, 860)
    s1, s2, st = tube('sweep', 60), tube('sweep', 322), tube('steady')
    N.sheet('3_the_map', 'The map on M, in metal', TRY + 'The map is still a tube. Only its frame has changed.', [
        ('Cons', B.NO(), ['The frame has feet now, so it covers a little more of the world.', 'It covers him and what is in front of him, as before.']),
        ('On the screen', A.row([T.mapped('day')], ['press M']), []),
        ('1  The sweep', A.row([s1, s2], ['the arm lights it', 'then it fades']), ['He keeps the fright. A mark can be 4 s old.']),
        ('2  Steady', A.row([s2, st], ['1, the sweep', '2, steady']), ['One short look is enough. He sees every machine at once.']),
        ('Wheel out', A.stack(A.row([T.hud('day', far='sweep')], ['1, the sweep']), A.row([T.hud('day', far='steady')], ['2, steady'])), []),
        ('Dark night', A.row([T.mapped('dark')], ['the glass is the bright thing, not the metal']), [])], [])


def p4():
    metal()
    ims, ms = {l: T.hud(l) for l, _ in LIGHTS}, {l: T.mapped(l) for l, _ in LIGHTS}
    two = (('day', 'bliz'), ('fire', 'dark'))
    crops = lambda d, *b: A.stack(*[A.row([A.crop(d[l], *b) for l in k], [NAMES[l] for l in k]) for k in two])
    N.sheet('4_four_lights', 'The whole screen, four lights', TRY + 'A fight: just hurt, low on rounds. Then the map.', [
        ('Cons', B.NO(), ['By day the steel is darker than the snow, so it stands out.', 'At night I dim the metal by a quarter, the life bar too. The approved bar was never dimmed.']),
        ('In a fight', A.stack(*[A.row([ims[l]], [NAMES[l]]) for l, _ in LIGHTS]), []),
        ('The map open', A.stack(*[A.row([ms[l]], [NAMES[l]]) for l, _ in LIGHTS]), []),
        ('Contrast: full glass, and now', table(), ['Small grey: the last sheet. White: now.', 'Good is 4.5 for small text, 3 for the big number and pictures.']),
        ('The right corner at true size', crops(ims, 1385, 800, 535, 280), []),
        ('The left corner at true size', crops(ims, 0, 800, 535, 280), []),
        ('The item bar at true size', A.stack(*[A.row([A.crop(ims[l], S.BARX - 14, S.BARY - 20, 535, 109) for l in k], [NAMES[l] for l in k]) for k in two]), [])], [])


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    N.OUT = OUT
    for k in sys.argv[1] if len(sys.argv) > 1 else '1234':
        dict(zip('1234', (p1, p2, p3, p4)))[k]()
