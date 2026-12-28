"""UI-LOOK-1: three looks for the approved HUD layout. Pictures only. Same places, sizes and glyphs as UI-STATE-1 and UI-HUD-1.
   python ui_look_1.py [0ABC]   -> reports/ui/ui-look-1/"""
import os
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont
import ui_night_1 as N
import ui_ammo_2 as A
import ui_body_1 as B
import ui_state_1 as S
import ui_hud_1 as H
from ui_state_1 import W, SS, OR, PALE, WHITE, HOT, COLD, HEAT, ROOF, shape, clock

OUT = os.path.join(N.ROOT, 'reports/ui/ui-look-1')
STEEL = os.path.join(N.ROOT, 'ArtSource/Materials/MaterialMakerTrial/v2_frontier/512/IndustrialSheet_Dry_colour.png')
RD, DIM, BONE = H.RD, H.DIM, (214, 212, 200)
LIGHTS = [('day', 'white day'), ('bliz', 'blizzard'), ('fire', 'night by a fire'), ('dark', 'dark night')]
S.DIMMED['bliz'] = 1.0
# what the light does to the plates, and to the marks on them
TINT = {'day': (1.0, 1.0, 1.0), 'bliz': (.94, .97, 1.0), 'fire': (.80, .70, .62), 'dark': (.50, .54, .60)}
MARK = {'day': 1.0, 'bliz': 1.0, 'fire': .95, 'dark': .8}


# ---------------------------------------------------------------- helpers
def noise(w, h, seed, cell):
    """soft noise, 0 to 1; cell = the size of a blot, px"""
    r = np.random.default_rng(seed)
    q = Image.fromarray((r.random((int(h / cell) + 3, int(w / cell) + 3)) * 255).astype('uint8'))
    q = q.resize((int(q.width * cell), int(q.height * cell)), Image.BICUBIC).crop((0, 0, w, h))
    return np.asarray(q, float) / 255


def rough(w, h, seed):
    return noise(w, h, seed, 9) * .5 + noise(w, h, seed + 1, 4) * .3 + noise(w, h, seed + 2, 2) * .2


def put(im, x, y, rgb, a):
    x, y = int(x), int(y)
    im.paste(Image.fromarray(np.clip(rgb, 0, 255).astype('uint8')), (x, y), Image.fromarray(np.clip(a * 255, 0, 255).astype('uint8')))


def edge(w, h):
    """px to the nearest side, and to the top"""
    y, x = np.mgrid[0:h, 0:w]
    return np.minimum(np.minimum(x, w - 1 - x), np.minimum(y, h - 1 - y)), y


def box(w, h, r):
    m = Image.new('L', (w * SS, h * SS))
    ImageDraw.Draw(m).rounded_rectangle([0, 0, w * SS - 1, h * SS - 1], r * SS, fill=255)
    return np.asarray(m.resize((w, h), Image.LANCZOS), float) / 255


def blur(m, r):
    return np.asarray(Image.fromarray((np.clip(m, 0, 1) * 255).astype('uint8')).filter(ImageFilter.GaussianBlur(r)), float) / 255


_st = None


def steel(w, h, seed):
    """Art's steel sheet, one texel = 2 px, so it stays soft like the game's textures"""
    global _st
    if _st is None:
        _st = Image.open(STEEL).convert('RGB').resize((1024, 1024), Image.BILINEAR)
    r = np.random.default_rng(seed)
    x, y = int(r.integers(0, 1024 - w)), int(r.integers(0, 1024 - h))
    return np.asarray(_st.crop((x, y, x + w, y + h)), float)


# ---------------------------------------------------------------- the three plates
def plate_a(im, x, y, w, h, light, seed, small=False, on=False):
    """dark worn steel: bare edges, a little rust, snow on the top edge"""
    e, top = edge(w, h)
    n = rough(w, h, seed)
    c = steel(w, h, seed)
    c = c * (.50 if on else .27) + (c - c.mean((0, 1))) * .30
    c *= (1.10 - .22 * top / max(1, h))[..., None]
    bare = np.clip((n * 4.6 - e) / 2, 0, 1) * (e < 6)
    c = c * (1 - bare[..., None] * .75) + np.array([142, 149, 156]) * bare[..., None] * .75
    c[-2:] *= .5
    c[:, -1:] *= .6
    c[:1] = c[:1] * .4 + np.array([150, 158, 166]) * .6
    if not small:                                       # bolts, with a rust ring, in the corners
        k = 9 if h > 80 else 7
        for bx, by in ((k, k), (w - k, k), (k, h - k), (w - k, h - k)):
            yy, xx = np.mgrid[0:h, 0:w]
            d = np.hypot(xx - bx, yy - by)
            for r, col, a in ((5.2, (92, 62, 46), .7), (3.6, (22, 24, 27), .9), (2.7, (118, 124, 130), 1)):
                m = np.clip(r - d + .5, 0, 1) * a
                c = c * (1 - m[..., None]) + np.array(col) * m[..., None]
    rust = np.clip((noise(w, h, seed + 7, 14) - .66) * 4, 0, 1) * np.clip(1 - e / 14, 0, 1) * .6
    c = c * (1 - rust[..., None]) + np.array([104, 66, 46]) * rust[..., None]
    c = c * np.array(TINT[light])
    put(im, x, y, c, box(w, h, 2))
    if small and h < 30:
        return
    # snow lies on the top edge; it goes 3 px over it
    lie = np.clip(noise(w, 1, seed + 3, 22)[0] * 3.2 - 1.0, 0, 1)
    up, dn = lie * 2.6, lie * (1.2 + 5 * noise(w, 1, seed + 9, 3)[0] ** 2)
    yy = np.arange(9)[:, None]
    a = np.clip(yy - (3 - up) + .5, 0, 1) * np.clip(3 + dn - yy + .5, 0, 1) * (lie > .15)
    put(im, x, y - 3, np.full((9, w, 3), 1.) * np.array([222, 229, 236]) * np.array(TINT[light]) * (1.25 if light == 'dark' else 1), a * .92)


def plate_b(im, x, y, w, h, light, seed, small=False, on=False):
    """a cold tube: black glass in a thin worn frame, lines across it"""
    e, top = edge(w, h)
    n = rough(w, h, seed)
    f = 2 if small else 3
    g = np.clip(e / (min(w, h) * .5), 0, 1) ** .6
    c = np.array([9, 14, 18]) + g[..., None] * np.array([11, 19, 25]) * (2.0 if on else 1)
    rows = ((np.arange(h) + int(y)) % 3 == 0)
    c[rows] *= .62
    c += (np.random.default_rng(seed).random((h, w, 1)) - .5) * 9
    yy, xx = np.mgrid[0:h, 0:w]
    glare = np.clip(1 - np.abs((xx + yy * .6) - w * .24) / 12, 0, 1) * (.06 if not small else 0)
    c += glare[..., None] * 160
    fr = np.clip(f + .5 - e, 0, 1)
    fc = steel(w, h, seed) * .55 + n[..., None] * 26
    c = c * (1 - fr[..., None]) + fc * np.array(TINT[light]) * fr[..., None]
    put(im, x, y, c, box(w, h, 6 if not small else 4) * .97)


def plate_c(im, x, y, w, h, light, seed, small=False, on=False):
    """dark glass with ice growing in from the sides, and old scratches"""
    x, y = int(x), int(y)
    e, top = edge(w, h)
    bg = np.asarray(im.crop((x, y, x + w, y + h)).filter(ImageFilter.GaussianBlur(5)), float)
    c = bg * (.24 if on else .10) + np.array([13, 17, 21])
    r = np.random.default_rng(seed)
    s = Image.new('L', (w * 2, h * 2))
    d = ImageDraw.Draw(s)
    for _ in range(int(w * h / 900) + 2):
        px, py, a, l = r.random() * w * 2, r.random() * h * 2, r.normal(-.5, .35), r.random() * 60 + 14
        d.line([(px, py), (px + np.cos(a) * l, py + np.sin(a) * l)], fill=int(r.integers(40, 110)), width=1)
    s = np.asarray(s.resize((w, h), Image.LANCZOS), float) / 255
    c += s[..., None] * 90 * np.array(TINT[light])
    reach = (3 if small else 5) + noise(w, h, seed + 2, 11) * (4 if small else 11)
    corner = np.clip(1 - np.minimum.reduce([np.hypot(*(np.mgrid[0:h, 0:w] - np.array([cy, cx])[:, None, None])) for cy in (0, h - 1) for cx in (0, w - 1)]) / (min(w, h) * .3), 0, 1)
    ice = np.clip((reach + corner * 9 - e) / 5, 0, 1) * (.35 + .65 * noise(w, h, seed + 4, 2))
    c = c * (1 - ice[..., None] * .8) + np.array([196, 210, 222]) * np.array(TINT[light]) * ice[..., None] * .8
    put(im, x, y, c, box(w, h, 3) * (.93 + ice * .07))


PLATES = dict(A=plate_a, B=plate_b, C=plate_c)


def mark(im, look, m, x, y, col, light, seed=1, keep=False, soft=False):
    """a glyph or a number. m = mask; keep = danger or small: it must stay whole"""
    x, y = int(round(x)), int(round(y))
    p = 14
    m = np.pad(np.asarray(m, float) / 255, p)
    h, w = m.shape
    c = np.array(col, float) * (1.0 if col == RD else MARK[light])
    x, y = x - p, y - p
    if look == 'A':                                     # paint: chips gone, and thin in places
        n = noise(w, h, seed, 5) * .45 + noise(w, h, seed + 1, 2.5) * .55
        rimm = np.clip((.97 - blur(m, 2.2)) * 1.4, 0, 1)  # paint goes first at its sides
        chip = 0 if keep else np.clip((n - .74 + rimm * .10) * 9, 0, 1) * .7
        thin = 1 - noise(w, h, seed + 5, 12) * (.06 if keep else .16)
        put(im, x + 1, y + 1, np.zeros((h, w, 3)) + 8, m * .55)
        put(im, x, y, np.ones((h, w, 3)) * c, m * (1 - chip) * thin)
    elif look == 'B':                                   # light: a bloom, a second faint picture, dark lines
        gl = blur(m, 5) * .55
        put(im, x, y, np.ones((h, w, 3)) * c, gl)
        put(im, x + (3 if soft else 5), y, np.ones((h, w, 3)) * c, m * .20)
        rows = np.where((np.arange(h) + y) % 3 == 0, .82 if keep else .52, 1.0)[:, None]
        put(im, x, y, np.ones((h, w, 3)) * (c * .86 + 36), m * rows)
    else:                                               # scratched in: fine strokes, a rough side
        r = np.random.default_rng(seed)
        s = Image.new('L', (w * 2, h * 2), 0)
        d = ImageDraw.Draw(s)
        for i in range(-h * 2, w * 2, 4):
            j = i + r.integers(-2, 3)
            d.line([(j, h * 2), (j + h * 1.1, 0)], fill=int(r.integers(120, 255)), width=1)
        s = np.asarray(s.resize((w, h), Image.LANCZOS), float) / 255
        put(im, x, y, np.zeros((h, w, 3)) + 6, np.clip(blur(m, 1.4) * 1.5, 0, 1) * .75)
        body = m * (.96 if keep else .62)
        put(im, x, y, np.ones((h, w, 3)) * c, np.clip(body + m * s * .55, 0, 1))


def words(im, look, x, cy, s, px, col, light, anchor='m', big=False, keep=False):
    f = ImageFont.truetype(S.B612, int(px * SS))
    w, h = int(f.getlength(s) / SS) + 12, int(px * 1.6)
    m = Image.new('L', (w * SS, h * SS))
    ImageDraw.Draw(m).text((w * SS / 2, h * SS / 2), s, font=f, fill=255, anchor='mm')
    if big and look == 'A':                             # stencil bridges, cut into the same type
        d, q = ImageDraw.Draw(m), (w * SS - f.getlength(s)) / 2
        for c in s:
            cw = f.getlength(c)
            if c in '0689':
                k = q + cw * (.53 if c != '0' else .5)
                d.rectangle([k - px * SS * .032, 0, k + px * SS * .032, h * SS], fill=0)
            q += cw
    X = {'m': x - w / 2, 'l': x - 6, 'r': x - w + 6}[anchor]
    mark(im, look, m.resize((w, h), Image.LANCZOS), X, cy - h / 2, col, light, len(s) * 7 + int(px), keep or not big, True)


white = lambda look: BONE if look == 'A' else WHITE
pale = lambda look: BONE if look == 'A' else PALE


# ---------------------------------------------------------------- the parts, at the approved places
def tab(im, look, cx, cy, s, light, seed):
    """a countdown, on a small plate of its own"""
    PLATES[look](im, cx - 32, cy - 12, 64, 24, light, seed, True)
    words(im, look, cx, cy, s, 22, white(look), light, keep=True)


def tile(im, look, x, y, t, light, seed=1):
    PLATES[look](im, x, y, 64, 64, light, 40 + seed, True)
    mark(im, look, shape(t[1], 46, 64, 64, 9, 9), x, y, t[2] if t[2] == OR else pale(look), light, seed * 3 + 5)
    if t[3]:
        tab(im, look, x + 32, y + 81, clock(t[3]), light, 60 + seed)


def injector(im, look, light, n, wait=None, x=H.IX, y=H.IY):
    PLATES[look](im, x, y, 64, 64, light, 51, True)
    off = wait or not n
    mark(im, look, shape('tube', 46, 64, 64, 1, 9), x, y, DIM if off else pale(look), light, 8, True)
    words(im, look, x + 57, y + 47, str(n), 24, white(look) if n else DIM, light, 'r', keep=True)
    if wait:
        tab(im, look, x + 32, y - 17, clock(wait), light, 77)


def gun(im, look, light, n, spare, x=H.GX, y=H.GY):
    PLATES[look](im, x, y, H.GW, H.GH, light, 23)
    mark(im, look, H.gunmask('rifle'), x + 14, y + 11, pale(look), light, 31)
    mark(im, look, H.ammomask('mag'), x + 16, y + 62, pale(look), light, 12, True)
    words(im, look, x + 52, y + 78, str(spare), H.SPARE, white(look), light, 'l', keep=True)
    words(im, look, x + H.GW - 16, y + 50, str(n), H.BIG, RD if n <= 10 else white(look), light, 'r', True, n <= 10)


def life(im, look, light, share, ice, x=40, y=1016):
    """the bar as it is in the game: a steel frame, red inside, ice that grows on the frame from the left"""
    w, h, L = 358, 24, 340
    if look == 'B':
        plate_b(im, x, y, w, h, light, 5, True)
    elif look == 'C':
        plate_c(im, x, y, w, h, light, 5, True)
    else:
        e, _ = edge(w, h)
        c = steel(w, h, 5) * .78
        c = c * np.array(TINT[light])
        c[:1] *= 1.25
        c[-1:] *= .5
        put(im, x, y, c, box(w, h, 3))
        d = ImageDraw.Draw(im)
        for bx in (x + 4, x + w - 5):
            d.ellipse([bx - 2, y + 10, bx + 2, y + 14], fill=(40, 43, 47))
    k = np.array(TINT[light]) * (1.35 if light == 'dark' else 1)
    put(im, x + 9, y + 6, np.ones((12, L, 3)) * np.array([44, 48, 55]) * k, np.full((12, L), 1. if look == 'A' else .55))
    red = np.ones((12, int(L * share), 3)) * np.array([150, 40, 34]) * (.85 if light == 'dark' else 1)
    if look == 'A':
        red *= (.86 + .22 * rough(red.shape[1], 12, 9))[..., None]
    if look == 'B':
        red *= 1.25
        red[(np.arange(12) + y + 6) % 3 == 0] *= .55
    red[:2] *= .6
    put(im, x + 9, y + 6, red, np.ones(red.shape[:2]))
    # the ice: thick on the frame, thin over the red, spikes up and down
    q = int(9 + L * ice)
    a = np.zeros((h + 16, w))
    n = noise(w, h + 16, 88, 3)
    a[8:15, :q] = n[8:15, :q] > .42
    a[25:32, :q] = n[25:32, :q] > .42
    a[14:26, :q] = (noise(w, h + 16, 90, 2)[14:26, :q] > .93) * .45
    r = np.random.default_rng(3)
    for sx in range(1, q - 1, 3):
        t = int(max(0, r.normal(2, 3)))
        a[8 - min(8, t):9, sx] = .9
        t = int(max(0, r.normal(1.5, 3)))
        a[31:32 + min(7, t), sx] = .9
    put(im, x, y - 8, np.ones((h + 16, w, 3)) * np.array([222, 231, 240]) * np.array([MARK[light]]) * 1.0, blur(a, .5) * .95)


def slot(im, look, x, y, it, light, key='', seed=0, on=False):
    q = S.SL
    PLATES[look](im, x, y, q, q, light, 100 + seed, True, on)
    if key:
        words(im, look, x + 10, y + 11, key, 13, white(look), light, keep=True)
    if it:
        px = 17
        while ImageFont.truetype(S.B612, px).getlength(it[0]) > q - 8:
            px -= 1
        words(im, look, x + q / 2, y + 30, it[0], px, white(look), light, keep=True)
        words(im, look, x + q / 2, y + 50, str(it[1]), 19, white(look), light, keep=True)
        if len(it) > 2:
            d = ImageDraw.Draw(im)
            d.rectangle([x + 7, y + q - 9, x + q - 8, y + q - 6], fill=(16, 18, 21))
            d.rectangle([x + 7, y + q - 9, x + 7 + int((q - 15) * it[2]), y + q - 6], fill=tuple(int(v * MARK[light]) for v in white(look)))


# ---------------------------------------------------------------- the scenes
_sc = {}


def back(light, warm=.55):
    if light != 'bliz':
        return S.body(light, 'aim', True, warm)
    if 'bliz' not in _sc:                               # the fog still, whiter, with driven snow. Mine, not a game still
        a = np.asarray(S.body('fog', 'aim', True, warm), float)
        a = a * .40 + np.array([206, 212, 218]) * .60
        r = np.random.default_rng(4)
        for cnt, ln, wd, al, bl in ((2600, 16, 1, 190, .6), (700, 46, 3, 170, 1.6), (90, 120, 9, 120, 5)):
            m = Image.new('L', (1920, 1080))
            d = ImageDraw.Draw(m)
            for _ in range(cnt):
                x, y, t = r.random() * 2100 - 90, r.random() * 1160 - 40, r.normal(.22, .06)
                d.line([(x, y), (x - np.cos(t) * ln, y + np.sin(t) * ln)], fill=al, width=wd)
            m = np.asarray(m.filter(ImageFilter.GaussianBlur(bl)), float)[..., None] / 255
            a = a * (1 - m) + np.array([244, 247, 250]) * m
        _sc['bliz'] = Image.fromarray(np.clip(a, 0, 255).astype('uint8'))
    return _sc['bliz'].copy()


def hud(look, light, n=9, spare=2, inj=1, wait=9, ts=(HOT, HEAT, ROOF), hp=.62, ice=.5, aim=True):
    im = back(light)
    if look == '0':                                     # today's clean look, to compare
        S.itembar(im)
        N_l = 'fog' if light == 'bliz' else light
        im = N.lifebar(im, 40, 1016, life=hp, cold=ice)
        S.tiles(im, ts, N_l)
        H.injector(im, N_l, inj, wait)
        H.gun(im, N_l, 'rifle', n, spare)
    else:
        for i, it in enumerate(S.BAR):
            slot(im, look, S.BARX + i * S.SP, S.BARY, it, light, str((i + 1) % 10), i, i == 0)
        life(im, look, light, hp, ice)
        for i, t in enumerate(ts):
            tile(im, look, 40 + i * 76, 912, t, light, i + 1)
        injector(im, look, light, inj, wait)
        gun(im, look, light, n, spare)
    return N.cross(im) if aim else im


# ---------------------------------------------------------------- how strong the numbers are
def lum(a):
    a = np.asarray(a, float) / 255
    a = np.where(a <= .04045, a / 12.92, ((a + .055) / 1.055) ** 2.4)
    return a @ np.array([.2126, .7152, .0722])


def contrast(im, x, y, w, h, red):
    """the mark against what is right behind it: WCAG ratio. The mark = its strongest third, behind = the dark half of the box"""
    a = np.asarray(im.crop((x, y, x + w, y + h)).convert('RGB'), float)
    key = (a[..., 0] - a[..., 1:].mean(-1)) if red else a.mean(-1)
    hi = key > np.percentile(key, 50) + (key.max() - np.percentile(key, 50)) * .6
    lo = key < np.percentile(key, 50)
    m, b = np.median(lum(a[hi])), np.median(lum(a[lo]))
    return (max(m, b) + .05) / (min(m, b) + .05)


SPOTS = [('red rounds', 1820, 960, 46, 52, True), ('countdown', 1820, 834, 56, 18, False)]


def table():
    looks = [('0', 'now'), ('A', 'A'), ('B', 'B'), ('C', 'C')]
    out = {}
    for k, _ in looks:
        for l, _ in LIGHTS:
            im = hud(k, l)
            for s in SPOTS:
                out[k, l, s[0]] = contrast(im, *s[1:])
    return out


# ---------------------------------------------------------------- pages
R_CUT, L_CUT = (1385, 800, 535, 280), (0, 800, 535, 280)


def closeup(look):
    """twice the size"""
    im = hud(look, 'bliz')
    big = A.crop(im, 1380, 822, 540, 230).resize((1080, 460), Image.LANCZOS)
    left = A.crop(im, 22, 896, 540, 164).resize((1080, 328), Image.LANCZOS)
    sl = A.crop(im, S.BARX - 20, S.BARY - 18, 360, 105).resize((1080, 315), Image.LANCZOS)
    return A.stack(A.row([big], ['gun, injector, countdown']), A.row([left], ['states and life bar']), A.row([sl], ['item places, 3 x. The first is in his hand']))


def page(look, name, title, sub, cons, build):
    ims = [(hud(look, l), n) for l, n in LIGHTS]
    N.sheet(name, title, sub, [
        ('Cons', B.NO(), cons),
        ('Close up, in the blizzard', closeup(look), []),
        ('True size, four lights', A.stack(*[A.row([A.crop(i, *L_CUT), A.crop(i, *R_CUT)], [n + ': left', 'right']) for i, n in ims]), []),
        ('The whole screen', A.stack(*[A.row([i], [n]) for i, n in ims]), []),
        ('To build it', B.NO(), build)], [])


TEXT = dict(
    A=('A_worn_steel', 'A  Worn steel, old paint', 'My pick. The marks are old paint on dark steel, with snow on the top edges.',
       ['The plates are solid. They hide a little more of the world than today.', 'Twenty small steel plates can look busy when the pack is open.', 'Orange paint is only paint. It does not glow like heat.', 'Steel panels are common in survival games.', 'The gaps in the big number make it a little slower to read than today.'],
       ['One steel texture from Art, cut to each size.', 'The snow edge and the bolts are separate pieces.', 'The wear is baked into the glyph pictures.', 'The danger red and the small numbers have no chips.']),
    B=('B_cold_tube', 'B  Cold tube', 'The marks are light on black glass, with lines and a faint second picture.',
       ['He has no screen on him. Nothing in the world explains it.', 'The lines and the second picture soften the small numbers.', 'It can look like a computer game about computers.', 'It needs red and orange. The locked rule for glass scopes allows one glow colour.'],
       ['One small shader for the lines, the glow and the second picture.', 'No new texture. It is the cheapest to change later.', 'The lines must follow the screen height, or they flicker.']),
    C=('C_iced_glass', 'C  Iced glass', 'The marks are scratched into dark glass, with ice coming in from the sides.',
       ['Ice on the life bar already means cold. Ice everywhere makes that harder to read.', 'The scratches make the red number a little weaker.', 'On white snow the ice melts into the background, so the plate loses its shape.', 'The blur behind the glass costs a little every frame.'],
       ['One glass shader with a blur of the world behind it.', 'One ice texture for each size.', 'The scratches are baked into the glyph pictures.']))


def compare():
    t = table()
    c = {(k, l): A.crop(hud(k, l), *R_CUT) for k in '0ABC' for l in ('bliz', 'dark')}
    nm = {'0': 'now', 'A': 'A  worn steel', 'B': 'B  cold tube', 'C': 'C  iced glass'}
    im = Image.new('RGB', (W, 90 + 8 * 62 + 20), (28, 31, 37))
    d = ImageDraw.Draw(im)
    for i, k in enumerate('0ABC'):
        d.text((590 + i * 135, 44), {'0': 'now'}.get(k, k), font=N.F(38), fill=N.TXT, anchor='mm')
    j = 0
    for s in SPOTS:
        for l, n in LIGHTS:
            y = 90 + 62 * j
            d.line([(40, y), (W - 40, y)], fill=(60, 64, 72))
            d.text((40, y + 31), f'{s[0]}, {n}', font=N.F(32, False), fill=N.TXT, anchor='lm')
            for i, k in enumerate('0ABC'):
                v = t[k, l, s[0]]
                d.text((590 + i * 135, y + 31), f'{v:.1f}', font=N.F(34), fill=(236, 120, 104) if v < 3 else N.TXT, anchor='mm')
            j += 1
    for k, v in t.items():
        print(k, round(v, 2))
    ref = Image.open(os.path.join(N.ROOT, 'reports/explore/world/frontier_v01/full/03_siren_board.png')).convert('RGB')
    s = ref.width
    ref = ref.crop((int(s * .36), int(s * .16), int(s * .76), int(s * .76 * .5 + s * .02))).resize((1080, int(1080 * (s * .40 - s * .16) / (s * .40))), Image.LANCZOS)
    N.sheet('0_three_looks', 'Three looks, one layout', 'Nothing has moved. My pick is A.', [
        ('Why A', B.NO(), ['It is closest to the board in the picture below: dark, worn, bolted steel.', 'The board has dark numbers on pale tags. I turned that round, so the numbers stay bright at night.', 'The life bar in the game is already worn steel with ice. A makes the rest match it.', 'Its con: solid plates hide a little more of the world.']),
        ('In the blizzard, true size', A.stack(A.row([c['0', 'bliz'], c['A', 'bliz']], [nm['0'], nm['A']]), A.row([c['B', 'bliz'], c['C', 'bliz']], [nm['B'], nm['C']])), []),
        ('In a dark night, true size', A.stack(A.row([c['0', 'dark'], c['A', 'dark']], [nm['0'], nm['A']]), A.row([c['B', 'dark'], c['C', 'dark']], [nm['B'], nm['C']])), []),
        ('How strong the numbers are', im, ['Contrast against the plate. 3 is the usual lowest for big text, 4.5 for small text. All three pass.', 'B is strongest for the red number. C is weakest.']),
        ('The target: Frontier v01', ref, [])], [])


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    N.OUT = OUT
    for k in sys.argv[1] if len(sys.argv) > 1 else '0ABC':
        compare() if k == '0' else page(k, *TEXT[k])
