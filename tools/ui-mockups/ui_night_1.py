"""UI-NIGHT-1 (23 Dec): climb stamina, ammo, pick-ups, all together. Mock-ups only.
Draws over real Unity stills (reports/ui/ui-night-1/_raw) and the approved grey-box props sheet (ART-CRASH-1)."""
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from audit_after_v01 import F

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
OUT = os.path.join(ROOT, 'reports/ui/ui-night-1')
RAW = os.path.join(OUT, '_raw')
W = 1080
BG, TXT, DIM = (20, 22, 27), (236, 236, 236), (164, 170, 180)
ICE, RED, AMB = (230, 238, 246), (206, 74, 60), (236, 150, 44)
rng = np.random.default_rng(4)

load = lambda p: Image.open(p).convert('RGB')
arr = lambda im: np.asarray(im).astype(float)
img = lambda a: Image.fromarray(np.clip(a, 0, 255).astype('uint8'))


def polymask(size, *polys):
    m = Image.new('L', (size[0] * 3, size[1] * 3), 0)
    d = ImageDraw.Draw(m)
    for p in polys:
        d.polygon([(x * 3 + 1, y * 3 + 1) for x, y in p], fill=255)
    return m.resize(size, Image.LANCZOS)


def glow(im, fn, blur=0, k=1.0):
    """draw with fn(d) on a clear layer, optional blur, and lay it over im"""
    ly = Image.new('RGBA', im.size, (0, 0, 0, 0))
    fn(ImageDraw.Draw(ly))
    if blur:
        ly = ly.filter(ImageFilter.GaussianBlur(blur))
    if k != 1:
        ly.putalpha(ly.getchannel('A').point(lambda v: int(v * k)))
    return Image.alpha_composite(im.convert('RGBA'), ly).convert('RGB')


# ---------------------------------------------------------------- climb still
BODY = [(575, 42), (583, 49), (588, 60), (590, 70), (612, 80), (636, 99), (658, 102), (673, 105), (683, 113), (687, 108), (686, 100),
        (678, 93), (685, 82), (684, 77), (702, 66), (720, 72), (727, 83), (723, 97), (709, 104), (706, 111), (715, 131), (719, 142),
        (700, 197), (694, 217), (672, 240), (640, 269), (622, 286), (626, 300), (621, 352), (633, 367), (628, 372), (593, 392), (591, 388),
        (610, 360), (602, 318), (600, 308), (592, 307), (592, 297), (598, 294), (600, 275), (596, 240), (599, 222), (607, 214), (646, 208),
        (652, 185), (660, 173), (655, 175), (608, 174), (597, 180), (601, 167), (650, 162), (668, 145), (672, 129), (655, 125), (629, 114), (583, 76), (577, 60)]
ARMS = [[(575, 42), (583, 49), (588, 60), (590, 70), (612, 80), (636, 99), (673, 105), (680, 120), (672, 129), (655, 125), (629, 114), (583, 76), (577, 60)],
        [(597, 180), (601, 167), (650, 162), (662, 152), (660, 173), (655, 175), (608, 174)]]
CROP = (340, 12, 1060, 417)


def climb(stage):
    """0 = just took hold, 1 = half gone, 2 = low. The body part only; returns the graded full 1280x720 still"""
    a = arr(load(RAW + '/still_climb.png'))
    size = (1280, 720)
    m = arr(polymask(size, BODY)) / 255
    # the still is from before the rifle went to his back: take it out of the hand, lay it on the spine
    gun = [(565, 87), (571, 87), (601, 163), (601, 184), (593, 184), (583, 175), (573, 122)]
    gm = arr(polymask(size, gun).filter(ImageFilter.MaxFilter(5))) / 255 * (1 - m)
    for y in range(80, 190):
        xs = [x for x in range(606, 637) if m[y, x] < 0.01] or [635]
        a[y] = a[y] * (1 - gm[y][:, None]) + np.median(a[196 if y > 148 else y, range(606, 634) if y > 148 else xs], 0) * gm[y][:, None]
    # night grade: my change, the still is a day test scene
    sky = np.linspace(0, 1, 720)[:, None, None]
    n = a * np.array([.20, .25, .34]) * (0.75 + 0.35 * sky)
    b = a * np.array([.52, .57, .66])
    n = n * (1 - m[..., None]) + b * m[..., None]
    im = img(n)
    im = glow(im, lambda d: (d.line([(716, 108), (695, 214)], fill=(16, 18, 22, 255), width=7), d.line([(712, 128), (704, 168)], fill=(16, 18, 22, 255), width=11),
                             d.line([(719, 108), (699, 212)], fill=(92, 100, 112, 255), width=1)))
    if stage:  # arms shake: two soft copies, and the breath
        base = arr(im)
        am = polymask(size, *ARMS)
        for dx, dy, k in ([(3, -3, .30), (-3, 3, .30)] if stage == 1 else [(7, -6, .42), (-6, 7, .42), (3, 3, .3)]):
            sh = np.roll(arr(im), (dy, dx), (0, 1))
            sm = np.roll(arr(am), (dy, dx), (0, 1)) / 255 * k
            base = base * (1 - sm[..., None]) + sh * sm[..., None]
        im = img(base)
    puffs = [[(664, 90, 9, 60)], [(662, 88, 12, 120), (644, 78, 15, 80)], [(664, 90, 13, 190), (645, 78, 19, 150), (622, 62, 23, 95)]][stage]
    for x, y, r, al in puffs:
        im = glow(im, lambda d: d.ellipse([x - r, y - r * .7, x + r, y + r * .7], fill=(214, 224, 236, al)), 5)
    if stage == 2:  # the boot scrapes: grit falls
        im = glow(im, lambda d: [d.ellipse([x, y, x + s, y + s], fill=(190, 198, 210, 230)) for x, y, s in
                                 [(588, 398, 4), (597, 410, 3), (582, 414, 3), (603, 396, 3), (592, 404, 2), (586, 408, 3)]])
    sn = rng.random((90, 3))
    return glow(im, lambda d: [d.ellipse([x * 1280, y * 720, x * 1280 + 1 + s * 1.6, y * 720 + 1 + s * 1.6], fill=(220, 228, 238, 130)) for x, y, s in sn], .4)


def vline(im, x, y0, h, share, low, w=5, k=1.0):
    """option A: a plain upright line; it empties from the top"""
    c = RED if low else ICE
    y1 = y0 + h
    yt = y1 - h * share
    im = glow(im, lambda d: d.rectangle([x, y0, x + w, y1], fill=(8, 10, 13, 150)))
    im = glow(im, lambda d: d.rectangle([x - 2, yt - 2, x + w + 2, y1 + 2], fill=(*c, 120)), 5, k)
    return glow(im, lambda d: d.rectangle([x, yt, x + w, y1], fill=(*c, 245)), 0, k)


def cropup(im, box=CROP):
    return im.crop(box).resize((W, round(W * (box[3] - box[1]) / (box[2] - box[0]))), Image.LANCZOS)


# ---------------------------------------------------------------- crash still, 1920 x 1080
P = [(500, 464), (530, 445), (546, 440), (553, 430), (554, 408), (566, 397), (586, 396), (598, 418), (593, 432), (577, 454), (561, 465), (568, 480), (564, 478),
     (580, 459), (586, 456), (600, 434), (601, 431), (605, 431), (605, 441), (607, 452), (606, 465), (600, 470), (597, 482), (602, 488), (604, 550), (601, 566), (592, 576), (583, 574),
     (568, 555), (580, 598), (590, 625), (610, 690), (612, 720), (552, 720), (570, 692), (539, 643), (520, 620), (503, 583), (496, 553), (499, 480)]


def night():
    return load(RAW + '/still_crash_2000.png').crop((0, 130, 820, 591)).resize((1920, 1080), Image.BICUBIC)


def lit(a, xs, warm=(1.0, .56, .28), cold=(.13, .16, .21), k=.62):
    """light a grey cut-out from the fire at the right"""
    t = np.clip(xs, 0, 1)[None, :, None] ** 1.5
    return a * (np.array(cold) * (1 - t) + np.array(warm) * k * t)


def man(im, mags=1, warm=.62):
    src = load(RAW + '/still_rifle.png')
    box = (480, 385, 620, 720)
    a = arr(src.crop(box))
    m = polymask(src.size, P).crop(box)
    c = img(lit(a, np.linspace(-.1, 1.0, 140)))
    k = 1.5
    size = (int(140 * k), int(335 * k))
    c, m = c.resize(size, Image.LANCZOS), m.resize(size, Image.LANCZOS)
    ox, oy = 720, 1080 - size[1]
    im = im.copy()
    im.paste(c, (ox, oy), m)
    pt = lambda x, y: (ox + (x - 480) * k, oy + (y - 385) * k)
    # the warmth gauge on his back (approved idea, drawn plainly here)
    a0, a1 = pt(516, 470), pt(526, 502)
    f = lambda t: (a1[0] + (a0[0] - a1[0]) * t, a1[1] + (a0[1] - a1[1]) * t)
    im = glow(im, lambda d: d.line([a0, a1], fill=(10, 11, 13, 255), width=14))
    im = glow(im, lambda d: d.line([a1, f(warm)], fill=(*AMB, 200), width=12), 6)
    im = glow(im, lambda d: d.line([a1, f(warm)], fill=(*AMB, 255), width=6))
    # belt and the spare magazines on it: one shape = one magazine
    im = glow(im, lambda d: d.line([pt(499, 573), pt(530, 567), pt(556, 560)], fill=(14, 14, 16, 255), width=7))
    for i in range(mags):
        x, y = pt(502 + i * 8.6, 570 - i * 1.7)
        im = glow(im, lambda d: d.polygon([(x, y), (x + 9, y - 1), (x + 12, y + 25), (x + 3, y + 27)], fill=(22, 22, 25, 255), outline=(186, 128, 82, 255)))
    return im


def label(m):
    par, L, prev = [0], np.zeros(m.shape, int), []

    def f(x):
        while par[x] != x:
            x = par[x]
        return x
    for y in range(m.shape[0]):
        d = np.diff(np.r_[0, m[y].astype(int), 0])
        cur = []
        for s, e in zip(np.where(d == 1)[0], np.where(d == -1)[0]):
            i = len(par)
            par.append(i)
            for ps, pe, pi in prev:
                if ps < e and s < pe:
                    par[f(pi)] = f(i)
            L[y, s:e] = i
            cur.append((s, e, i))
        prev = cur
    return np.array([f(i) for i in range(len(par))])[L]


def props():
    """cut the approved grey boxes out of Art's sheet"""
    s = load(ROOT + '/reports/art/art-crash-1/ART-CRASH-1_sheet.png')
    k, out = 2880 / 2108, {}
    for n, b in dict(shut=(324, 504, 608, 790), open=(620, 504, 901, 790), crew=(1495, 504, 1780, 790)).items():
        im = s.crop([int(v * k) for v in b])
        a = arr(im)
        L = label((a[..., 2] - a[..., 0] < 7) & (a.mean(2) < 175))
        u, c = np.unique(L[L > 0], return_counts=True)
        inv = label(np.pad(L != u[c.argmax()], 1, constant_values=True))
        m = Image.fromarray(((inv != inv[0, 0])[1:-1, 1:-1] * 255).astype('uint8'))
        bb = m.getbbox()
        out[n] = (im.crop(bb), m.crop(bb).filter(ImageFilter.GaussianBlur(.7)))
    return out


PROPS = props()


def put(im, name, x, y, w, k=.62):
    """prop with its foot centre at x, y"""
    c, m = PROPS[name]
    h = round(w * c.height / c.width)
    c, m = c.resize((w, h), Image.LANCZOS), m.resize((w, h), Image.LANCZOS)
    c = img(lit(arr(c) * 1.05, np.linspace(.35, 1, w), k=k))
    im = glow(im, lambda d: d.ellipse([x - w * .55, y - h * .14, x + w * .5, y + h * .1], fill=(5, 3, 2, 190)), 10)
    im.paste(c, (int(x - w / 2), int(y - h)), m)
    return im


# ---------------------------------------------------------------- marks (px at 1080p)
def cross(im, x=960, y=540):
    return glow(im, lambda d: [d.rectangle(r, fill=(*ICE, 215)) for r in
                               [(x - 17, y - 1, x - 8, y + 1), (x + 8, y - 1, x + 17, y + 1), (x - 1, y - 17, x + 1, y - 8), (x - 1, y + 8, x + 1, y + 17)]])


def text(im, xy, s, px, col=ICE, a=240, anchor='lm', bold=True):
    im = glow(im, lambda d: d.text(xy, s, font=F(px, bold), fill=(0, 0, 0, 190), anchor=anchor), 3)
    return glow(im, lambda d: d.text(xy, s, font=F(px, bold), fill=(*col, a), anchor=anchor))


def magrow(im, x, y, n, new=None, slots=0, s=1.0, a=235):
    """spare magazines as shapes. new = index just added (bright); slots = faint outlines up to this many"""
    def one(d, i, fill, out):
        X = x + i * 19 * s
        d.polygon([(X, y), (X + 11 * s, y), (X + 14 * s, y + 27 * s), (X + 3 * s, y + 27 * s)], fill=fill, outline=out)
    if new is not None:
        im = glow(im, lambda d: one(d, new, (*ICE, 255), None), 7)
    return glow(im, lambda d: ([one(d, i, (0, 0, 0, 90), (*ICE, 90)) for i in range(n, slots)],
                               [one(d, i, (*ICE, 255 if i == new or new is None else 150) if a > 200 else (*ICE, a), (0, 0, 0, 160)) for i in range(n)]))


def prompt(im, x, y, word, fill=None, a=240):
    """F + one word, on the thing itself. fill = share of a hold"""
    tw = F(30).getlength(word)
    x0 = x - (tw + 50) / 2
    im = glow(im, lambda d: (d.rounded_rectangle([x0, y - 19, x0 + 38, y + 19], 5, fill=(10, 12, 15, 170), outline=(*ICE, a), width=2)))
    im = text(im, (x0 + 19, y), 'F', 26, a=a, anchor='mm')
    im = text(im, (x0 + 50, y), word, 30, a=a)
    if fill is not None:
        im = glow(im, lambda d: (d.rectangle([x0, y + 28, x0 + 50 + tw, y + 33], fill=(8, 10, 13, 170)), d.rectangle([x0, y + 28, x0 + (50 + tw) * fill, y + 33], fill=(*ICE, 245))))
    return im


def bar(im, sel, items, cx=960, y=940):
    """the item bar that exists today (ToolBar.cs): shows 2 s after a change, then fades"""
    sz, gap = 81, 9
    x0 = cx - (len(items) * (sz + gap) - gap) / 2
    for i, (it, n) in enumerate(items):
        x = x0 + i * (sz + gap)
        on = i == sel
        im = glow(im, lambda d: d.rectangle([x, y, x + sz, y + sz], fill=(18, 19, 22, 190), outline=(*ICE, 235 if on else 60), width=3 if on else 1))

        def ic(d, c=(*ICE, 245 if on else 130)):
            if it == 'axe':
                d.line([(x + 24, y + 62), (x + 54, y + 24)], fill=c, width=6)
                d.polygon([(x + 42, y + 20), (x + 64, y + 26), (x + 60, y + 46), (x + 50, y + 34)], fill=c)
            if it == 'match':
                d.rectangle([x + 20, y + 34, x + 60, y + 58], outline=c, width=4)
                d.line([(x + 30, y + 30), (x + 52, y + 20)], fill=c, width=4)
            if it == 'tin':
                d.rectangle([x + 25, y + 26, x + 57, y + 60], outline=c, width=4)
                d.ellipse([x + 25, y + 19, x + 57, y + 33], outline=c, width=4)
        im = glow(im, ic)
        if n:
            im = text(im, (x + sz - 6, y + sz - 14), str(n), 22, a=235 if on else 140, anchor='rm')
    return im


def lifebar(im, x=40, y=1016, life=.8, cold=.45, stam=None, low=False):
    """the ice life bar that exists today, drawn simply; stamina is the thin line over it"""
    im = glow(im, lambda d: (d.rectangle([x, y, x + 358, y + 24], fill=(16, 17, 20, 235), outline=(70, 74, 82, 255)), d.rectangle([x + 9, y + 6, x + 9 + 340 * life, y + 18], fill=(138, 40, 34, 255)),
                             d.rectangle([x + 9, y + 3, x + 9 + 340 * cold, y + 21], fill=(222, 232, 242, 175))))
    if stam is not None:
        c = RED if low else ICE
        im = glow(im, lambda d: (d.rectangle([x, y - 14, x + 358, y - 9], fill=(8, 10, 13, 170)), d.rectangle([x, y - 14, x + 358 * stam, y - 9], fill=(*c, 250))))
    return im


# ---------------------------------------------------------------- sheets
def wrap(s, px, w, b=False):
    out, cur = [], ''
    for t in s.split():
        if F(px, b).getlength((cur + ' ' + t).strip()) > w:
            out.append(cur)
            cur = t
        else:
            cur = (cur + ' ' + t).strip()
    return out + [cur]


def sheet(name, title, sub, rows, foot=()):
    """rows: (head, picture, [lines])"""
    parts = [('t', title), ('s', sub)]
    H = 40 + 62 * len(wrap(title, 52, W - 80, True)) + 44 * len(wrap(sub, 34, W - 80)) + 24
    for h, p, ls in rows:
        H += 60 + p.height + 14 + sum(44 * len(wrap(l, 34, W - 80)) for l in ls) + 34
    H += sum(46 * len(wrap(l, 34, W - 80)) for l in foot) + (30 if foot else 0)
    s = Image.new('RGB', (W, H), BG)
    d = ImageDraw.Draw(s)
    y = 34

    def para(t, px, c, st, b=False):
        nonlocal y
        for l in wrap(t, px, W - 80, b):
            d.text((40, y), l, font=F(px, b), fill=c)
            y += st
    para(title, 52, TXT, 62, True)
    para(sub, 34, DIM, 44)
    y += 24
    for h, p, ls in rows:
        d.text((40, y), h, font=F(40), fill=TXT)
        y += 60
        s.paste(p, (0, y))
        y += p.height + 14
        for l in ls:
            para(l, 34, DIM, 44)
        y += 34
    for l in foot:
        para(l, 34, TXT, 46)
    s.save(f'{OUT}/{name}.png')
    print(name, s.size)
    return s


VX, VY, VH = 768, 160, 180  # the climb line on the 1280x720 still: 0.60 W, 0.22 H, a quarter of the height


def sheet_climb():
    A = [cropup(vline(climb(i), VX, VY, VH, v, i == 2, k=k)) for i, v, k in [(0, .96, .75), (1, .5, .75), (2, .24, 1)]]
    sheet('1A_climb_line_by_the_hands', '1A  Stamina: a line by the hands  (my pick)', 'The body warns first. The line only says how much is left.', [
        ('Takes hold', A[0], ['One white line appears beside him.', 'It empties from the top.']),
        ('Half gone', A[1], ['Arms start to shake. Breath comes faster.', 'The line does not change colour.']),
        ('Low: about 4 s of climbing left', A[2], ['Arms shake hard, a boot scrapes, grit falls.', 'The line turns red and beats with his breath.'])],
        ['Goes away: 1 s after he stands, or at once when he falls.'])
    b = lifebar(climb(2).resize((1920, 1080), Image.LANCZOS), stam=.24, low=True)
    zoom = b.crop((0, 940, 480, 1080)).resize((W, 315), Image.LANCZOS)
    sheet('1B_climb_line_in_the_corner', '1B  Stamina: the line in the corner', 'Same body, same rules. The line stays where the test bar is today.', [
        ('Low, the whole screen', b.resize((W, 608), Image.LANCZOS), ['The eyes are on the hands. The line is far away, bottom left.']),
        ('The corner, enlarged', zoom, ['Thin line = stamina. Under it, the life bar with its ice.'])],
        ['Goes away: 1 s after he stands, or at once when he falls.'])


MID = (580, 420, 1540, 960)


def sheet_ammo():
    n = night()
    m1, m3 = cross(man(n, 1)), cross(man(n, 3))
    num = lambda im, s, c=ICE: text(im, (984, 568), s, 40, c)
    r = [man(n, 3), num(m3, '32'), num(m3, '8', RED), magrow(cross(man(n, 2)), 986, 556, 2, slots=3)]
    r = [x.crop(MID).resize((W, 608), Image.LANCZOS) for x in r]
    sheet('2A_ammo_belt_and_aim_point', '2A  Ammo: on the belt, and by the aim point  (my pick)', 'Spare magazines hang on his belt. The number is there only while the rifle is up.', [
        ('Walking', r[0], ['Nothing on the screen. (Old still: the rifle would be down.)', 'Three magazines on the belt = three spare.']),
        ('Aiming or firing', r[1], ['Rounds left, beside the aim point.']),
        ('Last 10 rounds', r[2], ['The number turns red. Each shot gets a dry tick (that sound is in already).']),
        ('Reloading', r[3], ['The number goes. The spares show, and one is gone.', 'This is the read for when it is too dark to see the belt.'])],
        ['Goes away: 1 s after the rifle comes down.'])
    c = man(n, 0)
    c = magrow(text(cross(c), (1868, 1000), '32', 64, anchor='rm'), 1690, 984, 3, s=1.2)
    z = c.crop((1500, 920, 1920, 1080)).resize((W, 411), Image.LANCZOS)
    sheet('2B_ammo_corner', '2B  Ammo: quiet corner', 'Rounds and spare magazines together, bottom right.', [
        ('Aiming, the whole screen', c.resize((W, 608), Image.LANCZOS), ['Nothing on the belt. Nothing by the aim point.']),
        ('The corner, enlarged', z, ['Three shapes = three spare. 32 = rounds in the rifle.'])],
        ['Goes away: 3 s after the last shot, reload or pick-up.'])


CASE = (1330, 800, 190)


def sheet_pick():
    n = night()
    box = (720, 400, 1680, 940)
    up = lambda im, b=box: im.crop(b).resize((W, 608), Image.LANCZOS)
    a = prompt(cross(put(man(n, 1), 'shut', *CASE)), 1330, 655, 'magazine')
    b = magrow(cross(put(man(n, 2), 'open', *CASE)), 986, 556, 2, new=1)
    f = put(man(n, 6), 'shut', *CASE)
    f = magrow(prompt(cross(f), 1330, 655, 'magazine', a=95), 986, 556, 6)
    c0 = put(man(n, 2), 'crew', 1330, 850, 230)
    c = prompt(cross(c0), 1330, 575, 'search', fill=.6)
    e = bar(cross(c0), 2, [('axe', 0), ('match', 2), ('tin', 1)])
    sheet('3_pick_up', '3  Picking things up', 'One key, one word, on the thing itself. The answer shows where it went.', [
        ('Ammo case: the prompt', up(a), ['Shows within 2 m. Goes when he steps away.']),
        ('Ammo case: the answer', up(b), ['The lid opens and stays open: this case is done.', 'The new magazine lights up for 2 s. It also hangs on the belt.']),
        ('Belt full: the refusal', up(f), ['The lid stays shut. The word goes dim. Six spares show for 2 s.']),
        ('A dead crewman: the prompt', up(c), ['Hold F. The line under the word fills (1.5 s, as in the game now).']),
        ('A find: where it goes', up(e, (480, 484, 1440, 1024)), ['Tin, matches, flare, blanket: the item bar rises for 2 s. The new slot is bright.', 'The coat goes straight onto his body. No bar.'])])


def sheet_all():
    n = night()
    im = prompt(cross(put(man(n, 3), 'shut', *CASE)), 1330, 655, 'magazine')
    im = text(im, (984, 568), '32', 40)
    im = vline(im, 1152, 238, 270, .5, False, w=7)
    im = bar(im, 2, [('axe', 0), ('match', 2), ('tin', 1)])
    im = lifebar(im)
    # number tags sit beside the marks
    tags = [('1', 1196, 262), ('2', 1070, 568), ('3', 668, 850), ('4', 1492, 655), ('5', 1140, 980), ('6', 668, 700), ('7', 440, 1028)]
    d = ImageDraw.Draw(im)
    for t, x, y in tags:
        d.ellipse([x - 25, y - 25, x + 25, y + 25], fill=(236, 236, 236), outline=(20, 22, 27), width=3)
        d.text((x, y), t, font=F(36), fill=(20, 22, 27), anchor='mm')
    for a, b in [((693, 850), (752, 868)), ((693, 700), (770, 722))]:
        d.line([a, b], fill=(236, 236, 236), width=3)
    im.save(OUT + '/_raw/all_1080p.png')
    # who shows when
    cols = ['walk', 'aim', 'climb', 'take']
    marks = [('1 climb line', '..X.'), ('2 rounds, spares', '.X.X'), ('3 belt', 'BBBB'), ('4 F + word', 'X..X'), ('5 item bar', '...X'), ('6 warmth, back', 'BBBB'), ('7 life bar', 'hhhh')]
    t = Image.new('RGB', (W, 90 + 66 * len(marks)), (28, 31, 37))
    d = ImageDraw.Draw(t)
    for i, c in enumerate(cols):
        d.text((440 + i * 170, 44), c, font=F(38), fill=TXT, anchor='mm')
    for j, (m, r) in enumerate(marks):
        y = 90 + 66 * j
        d.line([(40, y), (W - 40, y)], fill=(60, 64, 72))
        d.text((40, y + 33), m, font=F(34, False), fill=TXT, anchor='lm')
        for i, v in enumerate(r):
            x = 440 + i * 170
            if v == 'X':
                d.rectangle([x - 52, y + 14, x + 52, y + 52], fill=ICE)
            if v == 'B':
                d.rectangle([x - 52, y + 14, x + 52, y + 52], outline=(150, 156, 166), width=3)
            if v == 'h':
                d.text((x, y + 33), 'if hurt', font=F(28, False), fill=DIM, anchor='mm')
    sheet('4_all_together', '4  All the marks in one frame', 'This never happens in play. It shows that no mark sits on another.', [
        ('Every mark at once', im.resize((W, 608), Image.LANCZOS), []),
        ('Who shows when', t, ['Filled = on the screen. Outline = on his body.', 'Take: spares for ammo, item bar for the rest.'])],
        ['Most at one moment in play: two (a full belt at a case, or aiming next to one). The life bar joins if he is hurt or cold.'])


if __name__ == '__main__':
    sheet_climb()
    sheet_ammo()
    sheet_pick()
    sheet_all()
