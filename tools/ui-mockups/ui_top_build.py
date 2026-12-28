"""UI-TOP-BUILD-1: cuts the sprites for the top of the screen, then builds the top again from those sprites and the page's numbers only, and compares it with UI-TOP-4.
   python ui_top_build.py [sprites check sheets]   -> reports/ui/ui-top-build-1/
   Everything is cut at twice the size (@2x). All numbers here are px on a 1920 x 1080 screen, from its top left."""
import os
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont
import ui_top_4 as W
from ui_top_4 import V, P, U, L, F, T, WN, N, ALL, EIGHT, BAD, RED, WHITE, clip, nine, shape, spokes, HR, ST, SC

OUT = os.path.join(N.ROOT, 'reports/ui/ui-top-build-1')
SP = OUT + '/sprites'
os.makedirs(SP, exist_ok=True)
N.OUT = OUT
INK, ORANGE, AMBER = (222, 230, 238), (232, 138, 40), (244, 176, 96)
# ---------------------------------------------------------------- the page's numbers
PLATE = dict(burn='b', frost='a', wet='c', oil='a', load='b', fire='b', roof='c', fed='a', fed_cold='a')     # one plate each, so a sign keeps its plate when it moves
ORDER_L, ORDER_R = ['burn', 'frost', 'wet', 'oil', 'load'], ['fire', 'roof', 'fed']
SIZE = lambda q: 45 if q in ('burn', 'frost') else 36
RIM = {36: 4, 45: 5}
GLYPH = {q: ALL[q][1:3] for q in EIGHT}
GLYPH['fed_cold'] = ('fed_cold', INK)
RED_, HOLD = ('burn', 'frost'), ('wet', 'oil', 'load')


def save(n, a):
    """a = h x w x 4, colour 0 to 255 and alpha 0 to 1"""
    a = np.dstack([a[..., :3], a[..., 3] * 255]).clip(0, 255).round().astype('uint8')
    Image.fromarray(a, 'RGBA').save(f'{SP}/{n}@2x.png', optimize=True)


def over(c, a, C, A):
    """C over c, not premultiplied"""
    o = A + a * (1 - A)
    return (C * A[..., None] + c * (a * (1 - A))[..., None]) / np.maximum(o, 1e-5)[..., None], o


def sprites():
    for f in os.listdir(SP):
        os.remove(f'{SP}/{f}')
    H = f'{P.HERE}/top_v01/png/'
    for n, m in [('ring', 'ring'), ('ring_glass', 'glass_ring')] + [(f'wind_{s}{"" if on else "_lee"}', f'mark_0_{s}_{on}') for s in (1, 2, 3, 4) for on in (1, 0)]:
        a = np.asarray(Image.open(f'{H}{m}@2x.png').convert('RGBA'), float)
        save(n, np.dstack([a[..., :3], a[..., 3] / 255]))
    save('rail', W.art('tile_b')[:, :])                                       # sliced: 14 px of the file (7 on the screen) at each side stay as they are
    for s in (36, 45):
        for k in 'abc':
            save(f'plate_{s}_{k}', nine(W.art('tile_' + k), 2 * s, 2 * s, 2 * max(8, s // 4)))
    S = 90                                                                    # the lit face of a new sign, white: tint it red
    x, y = np.meshgrid(np.arange(S), np.arange(S))
    d = np.minimum(np.minimum(x, y), S - 1 - np.maximum(x, y)) / 2 - 5 + 1
    save('plate_45_lit', np.dstack([np.full((S, S, 3), 255.), clip(d) * (.86 + .14 * WN.cloud(S, S, 10, 7))]))
    pad = 28
    for i, (q, (m, col)) in enumerate(GLYPH.items()):                         # the sign itself with its dark edge, 14 px of air round the plate's size
        s = SIZE(q)
        px, S = round(s * .64), 2 * s
        dy = 2 if q in ('oil', 'fed', 'fed_cold') else 4 if q in RED_ + HOLD else 2
        g = np.pad(np.asarray(shape(m, 2 * px, S, S, (S - 2 * px) / 2, (S - 2 * px) / 2 + dy), float) / 255, pad)
        wear = clip((WN.cloud(g.shape[1], g.shape[0], 9, 60 + i, 3) - .16) * 7) * .75 + .25
        c = np.array(col, float) * (.86 + .14 * WN.cloud(g.shape[1], g.shape[0], 26, i)[..., None])
        save('sign_' + ('fed_hot' if q == 'fed' else q), np.dstack(over(np.zeros(c.shape) + (16, 17, 20), clip(L.blur(g, 5.2) * 4.2) * .93, c, g * wear)))
    for n, s, bad in (('hurts', 45, 2), ('holds', 36, 1)):                    # red with a tooth, white bar
        w, h = 2 * (s - 2 * RIM[s]), 2 * max(6, s // 5)
        yy, xx = np.mgrid[0:h, 0:w] / 2
        b = np.maximum(clip(3.2 - yy), clip(6.5 - np.abs(xx - (w / 2 - 1) / 2) - yy) * (yy < 6.5)) if bad == 2 else clip(2.2 - yy)
        save('mark_' + n, np.dstack([np.zeros((h, w, 3)) + (RED if bad == 2 else (206, 214, 220)), b * .95 * clip((WN.cloud(w, h, 8, 61, 2) - .12) * 9)]))
    n1, n2 = WN.cloud(1800, 1120, 32, 12)[:360, 660:1140], WN.cloud(1800, 1120, 14, 31)[:360, 660:1140]
    Image.fromarray((np.dstack([n1, n2, n1 * 0]) * 255).round().astype('uint8')).save(f'{SP}/halo_noise@2x.png')
    r = spokes((np.arange(2048) + .5) / 2048 * 2 * np.pi - np.pi, 7)
    Image.fromarray(np.repeat((r * 255).round().astype('uint8')[None], 4, 0)).save(f'{SP}/halo_rays.png')
    y, x = np.mgrid[0:360, 0:480] / 2.
    r = np.hypot(x - 120, y - 60)
    b = clip((3.7 - np.abs(r - HR)) * 2) * clip((n1 - .55) * 6)                # its own dark shade is in the picture
    save('halo_blind', np.dstack(over(np.zeros((360, 480, 3)) + (38, 41, 46), clip(L.blur(b, 5) * 2.6) * .72, np.zeros((360, 480, 3)) + (150, 156, 162), b)))
    print(len(os.listdir(SP)), 'files,', sum(os.path.getsize(f'{SP}/{f}') for f in os.listdir(SP)) // 1024, 'KB')


# ---------------------------------------------------------------- the top, from the sprites only. A world picture of 1920 x 1080 is the middle of the top edge at 4K: x 480 to 1440, twice
_c = {}


def spr(n):
    if n not in _c:
        a = np.asarray(Image.open(f'{SP}/{n}.png').convert('RGBA'), float)
        _c[n] = np.dstack([a[..., :3], a[..., 3] / 255])
    return _c[n]


def put(im, a, x, y, tint=(1, 1, 1), al=1.0):
    L.put(im, round((x - 480) * 2), round(y * 2), a[..., :3] * np.array(tint), a[..., 3] * al)


def rect(im, x, y, w, h, col, al=1.0):
    if w > 0:
        put(im, np.dstack([np.zeros((round(2 * h), round(2 * w), 3)) + col, np.full((round(2 * h), round(2 * w)), al)]), x, y)


def halo(im, level, locked):
    """the page's formula, as a shader would run it. p = px on the screen from the middle of the ring"""
    y, x = np.mgrid[0:1080, 0:1920] / 2.
    x, y = x - 480, y - 60
    r, an = np.hypot(x, y), np.abs(np.degrees(np.arctan2(x, y)))              # an: 0 = straight down, 180 = straight up
    q = np.asarray(Image.open(f'{SP}/halo_noise@2x.png'), float) / 255
    n = np.zeros((1080, 1920, 3)) + .5
    n[:360, 720:1200] = q
    n1, n2 = n[..., 0], n[..., 1]
    ray = np.asarray(Image.open(f'{SP}/halo_rays.png'), float)[0] / 255
    ray = ray[((np.arctan2(y, x) + np.pi) / (2 * np.pi) * 2048).astype(int) % 2048]
    end = 12 + 118 * level
    on = clip((end - an) * 2 / 2.5)
    d = np.maximum(np.abs(r - 83) - 4, 0)
    past = np.maximum(an - end, 0) * np.pi / 180 * 83
    layer = lambda c, a: L.put(im, 0, 0, np.zeros((1080, 1920, 3)) + c, a)
    if locked:
        g = np.exp(-np.maximum(r - 60, 0) / (4 + 5 * level)) * .40
        far = g + clip((r - 87) / 3) * np.exp(-np.maximum(r - 83, 0) / (6 + 125 * level * ray ** 2)) * .50 * level ** .5
        fade = clip((450 - np.abs(x)) / 260) * clip((440 - y) / 200)
        layer((246, 250, 255), clip(np.where(r > 87, far * fade, g)))
    e = np.hypot(d, past) + (n2 - .5) * 5
    layer((38, 41, 46), clip(clip(1.15 - np.maximum(e - 2.5, 0) / 6.5) ** 1.5 * clip(1.4 - past / 9)) * .72 * (.86 + .14 * n1))
    layer((246, 250, 255) if locked else (232, 237, 242), clip((4 - np.abs(r - 83)) * 2 + .5) * on * (.92 + .12 * n1))
    if locked:
        layer((246, 250, 255), clip(np.exp(-d / 2.2) * on * .16))


def blind(im):
    put(im, spr('halo_blind@2x'), 840, 0)


def layout(states):
    """state -> x of its left side. The order rule of the page, nothing else"""
    o, rails = {}, []
    for sg, order in ((-1, ORDER_L), (1, ORDER_R)):
        l = [q for q in order if q in states]
        x = 960 + sg * 96
        for q in l:
            o[q] = x if sg > 0 else x - SIZE(q)
            x += sg * (SIZE(q) + 3)
        if l:
            rails.append((x - 3, 894) if sg < 0 else (1026, x + 3))
    return o, rails


def top(im, states, left, v, wind, level, locked, metal=(1, 1, 1), ink=1.0, isblind=False, shade=1.0):
    """left = share of the time left for oil and fed"""
    if isblind:
        blind(im)
    elif level is not None:
        halo(im, level, locked)
    o, rails = layout(states)
    for a, b in rails:
        r = spr('rail@2x')
        put(im, nine(r, 2 * (b - a), 36, 14), a, -9, metal)
    for q, x in o.items():
        s, y, k = SIZE(q), 3, RIM[SIZE(q)]
        put(im, spr(f'plate_{s}_{PLATE[q]}@2x'), x, y, metal)
        put(im, spr('sign_' + ('fed_hot' if q == 'fed' else q) + '@2x'), x - 14, y - 14, (ink,) * 3)
        if q in RED_ or q in HOLD:
            put(im, spr('mark_hurts@2x' if q in RED_ else 'mark_holds@2x'), x + k, y + k, (ink,) * 3)
        if q in left:
            w = s - 2 * k
            rect(im, x + k, y + s - k - 4, w, 4, (8, 8, 8), .85)
            rect(im, x + k, y + s - k - 3, w * left[q], 2, np.array(AMBER if q in ('fed', 'fed_cold') else INK) * ink)
    put(im, spr('ring@2x'), 864, -24, metal)
    a, s, on = wind
    if s:
        m = spr(f'wind_{s}{"" if on else "_lee"}@2x')
        g = np.dstack([m[..., :3] * m[..., 3:], m[..., 3] * 255]).clip(0, 255)
        g = np.dstack([np.asarray(Image.fromarray(g[..., c].astype('float32'), 'F').rotate(-a, Image.BICUBIC, center=(192, 168))) for c in range(4)]).clip(0, 255)
        m = np.dstack([g[..., :3] / np.maximum(g[..., 3:] / 255, 1e-4), g[..., 3] / 255])
        put(im, m, 864, -24, np.array(metal) * shade)
    put(im, spr('ring_glass@2x'), 864, -24, metal)
    f = ImageFont.truetype(U.S.B612, 54 * 4)
    m = Image.new('L', (800, 400))
    ImageDraw.Draw(m).text((400, 200), P.say(v), font=f, fill=255, anchor='mm')
    m = np.asarray(m.resize((200, 100), Image.LANCZOS), float) / 255
    col = np.array(AMBER if v > 0 else WHITE, float) * ink
    for c, al in (((7, 11, 14), clip(L.blur(m, 3.2) * 2.2) * .85), (col, L.blur(m, 5) * .22), (col, m)):
        put(im, np.dstack([np.zeros((100, 200, 3)) + c, al]), 911, 36)
    return im


LEFT = dict(oil=.5, fed=.8)


def mine(s, st):
    im = W.world(s, 2)
    if st[1]:
        d = W.SEEN[s]
        im = Image.fromarray((np.asarray(im, float) * np.array([d, d * 1.01, d * 1.03])).clip(0, 255).astype('uint8'))
    li = SC[s]
    return top(im, EIGHT, LEFT, ST[s][3], ST[s][4], st[0], st[1], F.DIMM[li], T.SMALLM[li], shade=1.18 if li == 'dark' else 1)


def check():
    W.MODE[0] = 'shade'
    o, rails = layout(EIGHT)
    print('places', o, rails)
    for s in ST:
        for nm, st in W.LV:
            a, b = np.asarray(mine(s, st), float), np.asarray(W.put(s, st, k=2), float)
            d = np.abs(a - b).max(-1)
            r = lambda x0, y0, x1, y1: d[2 * y0:2 * y1, 2 * (x0 - 480):2 * (x1 - 480)]
            print(s, nm, 'mean %.2f | halo and ring %.2f | signs %.2f | worst %d at %s' % (d.mean(), r(860, 0, 1060, 160).mean(), r(650, 0, 860, 50).mean(), d.max(), [int(q) // 2 for q in np.unravel_index(d.argmax(), d.shape)][::-1]))


def day(states, left=LEFT, v=-18, wind=(-90, 3, 1), level=.6, locked=True, s='fog', **k):
    im = W.world(s, 2)
    if locked and level is not None:
        d = W.SEEN[s]
        im = Image.fromarray((np.asarray(im, float) * np.array([d, d * 1.01, d * 1.03])).clip(0, 255).astype('uint8'))
    li = SC[s]
    return top(im, states, left, v, wind, level, locked, F.DIMM[li], T.SMALLM[li], shade=1.18 if li == 'dark' else 1, **k)


GREEN = (120, 226, 170)


def measures():
    """one picture, five times as large. Everything in green is mine and not part of the screen"""
    K, x0, x1, y1 = 5, 640, 1190, 160
    im = day(EIGHT, level=.6)
    a = im.crop((2 * (x0 - 480), 0, 2 * (x1 - 480), 2 * y1)).resize(((x1 - x0) * K, y1 * K), Image.LANCZOS)
    o = Image.new('RGB', (a.width, 150 + a.height + 420), (20, 21, 26))
    o.paste(a, (0, 150))
    d = ImageDraw.Draw(o)
    f, g = N.F(30), N.F(44)
    d.text((24, 20), 'The top at 1080p, five times as large. All numbers are px on a 1920 x 1080 screen, from its top left.', font=g, fill=(236, 238, 240))
    d.text((24, 84), 'MOCK-UP on an old game still. Green is not part of the screen. All eight signs at once are forced.', font=f, fill=(170, 176, 182))
    X, Y = lambda x: (x - x0) * K, lambda y: 150 + y * K
    base = 150 + a.height

    def dim(xa, xb, y, s, below=True):
        xa, xb = X(xa), X(xb)
        d.line([(xa, y), (xb, y)], fill=GREEN, width=3)
        for x in (xa, xb):
            d.line([(x, y - 12), (x, y + 12)], fill=GREEN, width=3)
        d.text(((xa + xb) / 2, y + (14 if below else -12)), s, font=f, fill=GREEN, anchor='mt' if below else 'mb')

    def drop(x, y0, y):
        for q in range(int(Y(y0)), int(y), 16):
            d.line([(X(x), q), (X(x), min(q + 8, y))], fill=GREEN, width=2)
    o_, rails = layout(EIGHT)
    y = Y(62)
    for q, x in o_.items():
        dim(x, x + SIZE(q), y, str(SIZE(q)))
        d.text((X(x + SIZE(q) / 2), y + 52), f'x {x}', font=f, fill=GREEN, anchor='mt')
    dim(864, 960, Y(152), '96: from the middle to the first sign')
    drop(864, 48, Y(152)), drop(960, 60, Y(152))
    for (p, q), n in zip(rails, ('rail 648 to 894', 'rail 1026 to 1176')):
        dim(p, q, base + 40, n)
    ls = ['Middle of the ring: x 960, y 60.   Ring picture: x 864, y -24, 192 x 174 px.',
          'Signs: y 3. Gap 3. A sign that hurts is 45 px, all others 36.',
          'Wanted line: 8 px wide, its middle 83 px from the middle of the ring. It grows from straight down to both sides.',
          'Number: B612 Bold 27 px, its middle at x 961, y 61.   Time line: 28 x 2 px on a dark strip of 28 x 4, 4 px in from the plate.',
          'Rail: 18 px high, y -9 to 9, so 9 show. It goes in behind the ring. The halo lies behind the rail, the signs and the ring.']
    for i, l in enumerate(ls):
        d.text((24, base + 130 + i * 54), l, font=N.F(36), fill=(226, 230, 234))
    o.save(OUT + '/1_measures.png')


def cases():
    """everything the coder can compare his screen with"""
    C = [('Nothing wrong, not wanted', dict(states=[], left={}, level=None, v=4, wind=(0, 0, 1))),
         ('Wet, by a fire, in shelter: the tooth goes grey', dict(states=['wet', 'fire', 'roof'], left={}, level=None, v=-3, wind=(120, 2, 0))),
         ('Oiled 45 of 90 s, cold food 30 of 45 s. Wanted just over 0', dict(states=['oil', 'fed_cold'], left=dict(oil=.5, fed_cold=2 / 3), level=0, locked=False)),
         ('Wanted 35, not locked on', dict(states=['load'], left={}, level=.35, locked=False)),
         ('Wanted 35, locked on: rays, brighter line, darker world', dict(states=['load'], left={}, level=.35)),
         ('Wanted 100, locked on, frostbite and burning', dict(states=['burn', 'frost', 'wet'], left={}, level=1.0)),
         ('The Watcher is blind (new: first shown here)', dict(states=['fed'], left=dict(fed=.8), level=None, locked=False, isblind=True)),
         ('All eight, dark night, wanted 60, not locked on. Shelter: grey wind', dict(states=EIGHT, left=LEFT, level=.6, locked=False, s='dark', wind=(180, 4, 0)))]
    w, h, r = 1200, 340, 460
    o = Image.new('RGB', (w * 2 + 20, 90 + r * 4 - 40), (20, 21, 26))
    d = ImageDraw.Draw(o)
    d.text((24, 18), 'Eight cases to compare with. Twice the 1080p size. Built from the sprites and numbers of this page only. MOCK-UP on old game stills.', font=N.F(34), fill=(236, 238, 240))
    for i, (n, k) in enumerate(C):
        k = dict(k)
        names = k.pop('states')
        l_ = k.pop('left')
        s = k.get('s', 'fog')
        if 'fed_cold' in names:
            ORDER_R.append('fed_cold')
            k['cold'] = 1
        k.pop('cold', None)
        im = day(names, l_, **k)
        if 'fed_cold' in names:
            ORDER_R.remove('fed_cold')
        x, y = (i % 2) * (w + 20), 90 + i // 2 * r
        d.text((x + 24, y + 8), n, font=N.F(32), fill=(226, 230, 234))
        o.paste(im.crop((330, 0, 330 + w, h)), (x, y + 56))
    o.save(OUT + '/2_cases.png')


def atlas():
    fs = sorted(f for f in os.listdir(SP))
    o = Image.new('RGB', (1720, 2600), (96, 100, 104))
    d = ImageDraw.Draw(o)
    x = y = 20
    row = 0
    for f in fs:
        a = Image.open(f'{SP}/{f}')
        a = a.convert('RGBA')
        if a.width > 1000:
            a = a.resize((800, 24))
        w = max(a.width, 270)
        if x + w > 1700:
            x, y, row = 20, y + row + 56, 0
        o.paste(a, (x, y), a)
        d.text((x, y + a.height + 4), f.replace('.png', ''), font=N.F(20), fill=(10, 12, 14))
        x, row = x + w + 14, max(row, a.height)
    o.crop((0, 0, 1720, y + row + 50)).save(OUT + '/3_sprites.png')


def sheets():
    measures(), cases(), atlas()


if __name__ == '__main__':
    todo = sys.argv[1:] or ['sprites', 'check', 'sheets']
    for f in todo:
        globals()[f]()
