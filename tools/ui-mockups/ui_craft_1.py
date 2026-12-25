"""UI-CRAFT-1: the bench, what he wears, a found coat against his own, drops on a heap of dead machines. Pictures only.
   blender -b --factory-startup -P ui_craft_1_render.py -- <_stills>, then python ui_craft_1.py [bench answer gear coat loot]   -> reports/ui/ui-craft-1/"""
import json
import sys
import ui_drop_1 as DR
import ui_bench_3 as B3
from ui_bench_3 import *

OUT = out('ui-craft-1')
S = OUT + '/_stills/'
BN.OUT = f'{REPS}/ui-bench-1'
MOCK1 = 'MOCK-UP, not a game screen'
INKW = (236, 240, 244)


def still(n=None):
    """the real still of the combined world; n = bench or loot, laid in from my own render with its shadow"""
    a = np.asarray(Image.open(S + 'world_day.png').convert('RGB'), float)
    if not n:
        return Image.fromarray(a.astype('uint8'))
    g = lambda t: np.asarray(Image.open(f'{S}{n}_{t}.png').convert('RGB'), float)
    o = np.asarray(Image.open(f'{S}{n}_obj.png'), float)
    m = o[..., 3:] / 255
    sh = ND.gaussian_filter((g('with').mean(-1) / g('without').mean(-1).clip(1)).clip(.3, 1), 2)
    sh = np.where(m[..., 0] > .5, 1, sh)[..., None]
    z = np.asarray(Image.open(f'{S}{n}_z.png'), float)[..., None] / 65535 * 100
    k = np.exp(-(z / 60) ** 2 * 1.6)                              # the still's own haze
    c = (o[..., :3] * .92) * k + np.array([178, 180, 183.]) * (1 - k)
    b = a * (.25 + .75 * sh) * (1 - m) + c * m
    me = (np.asarray(Image.open(S + 'world_day.png').convert('RGB'), float))
    for x0, y0, x1, y1 in ((0, 1002, 296, 1080), (582, 1002, 1340, 1080), (1624, 1002, 1920, 1080), (886, 0, 1100, 126)):
        b[y0:y1, x0:x1] = me[y0:y1, x0:x1]                        # the HUD of the still stays on top
    return Image.fromarray(b.clip(0, 255).astype('uint8'))


def darker(im):
    """the build darkens the world when the pack is open: measured on two stills of the same place"""
    return Image.fromarray((np.asarray(im, float) * DIM).clip(0, 255).astype('uint8'))


DIM = .72
CAP = {'pack title': 'Pack', 'by hand title': 'Made by hand'}
_t = U.text


def text_(im, k, s, *a, **q):
    if k == 'by hand word':
        dx = q.get('dx', 0)
        words(im, 588 + 75 + dx, 684, s.capitalize(), 24, 'day')
        words(im, 588 + 75 + dx, 712, '1 stick, 1 stone' if s == 'axe' else '4 thin dead wood', 18, 'day')
        return
    return _t(im, k, CAP.get(k, s), *a, **q)


U.text = text_


def packed(w, things, states=(0, 1, 2), feels=25, kg=119):
    """the approved open pack and HUD on the still. things: (picture, number)"""
    old, ob, pk = L.back, U.S.body, list(K.PACK)
    K.PACK[:] = []
    K.kg_[0] = kg
    L.back = U.S.body = lambda *a, **k: w.copy()
    try:
        o = U.screen('day', 'pack', 1., .98, n=44, spare=1, wait=None, inj=2, ts=[U.STS[i] for i in states])
    finally:
        L.back, U.S.body = old, ob
        K.PACK[:] = pk
        K.kg_[0] = K.KG
    V.lc(o, ['fire'], 'day')
    P.weather(o, 'A', feels, (0, 1, 0), 'day')
    for i, (n, k) in enumerate(things):
        x, y = 588 + i % 10 * ST, 780 + i // 10 * ST
        put_(o, n, x, y)
        if k > 1:
            words(o, x + QQ - 6, y + 56, str(k), 20, 'day', True, 'r')
    return o


def put_(im, n, x, y, q=57, on=True):
    if n in BN.FLAT - {'blanket', 'hook'} or n == 'stick':
        thing(im, n, x + (QQ - q) // 2, y + (QQ - q) // 2, q, 'day', on)
    else:
        picture(im, n, x + (QQ - q) // 2, y + (QQ - q) // 2, q, 'day', on)


# ---------------------------------------------------------------- the bench
LIST = [('coat1', 'Warm clothes'), ('mag1', 'Magazine'), ('flash', 'Flashbangs'), ('blanket', 'Core lining'), ('coat3', 'Mended suit'),
        ('a_pick', 'Pickaxe'), ('a_sledge', 'Sledge'), ('rifle1', 'Second gun'), ('mount1', 'Rifle slot'), ('gear1', 'Machine part')]
CAN = {'coat1', 'mag1'}
HAVE1 = [('cloth', 5), ('metal', 3), ('powder', 2), ('stick', 8)]
CARDS.update(coat1=('Warm clothes', ['Keep you 6° warmer. Your coat: 3°', 'They go on you at once'], [('coat2', 'Coat, worn', 1, 1), ('cloth', 'Cloth', 5, 3)]),
             a_pick=('Pickaxe', ['Breaks stone and coal'], [('metal', 'Metal', 3, 4), ('stick', 'Sticks', 32, 2), ('gear1', 'Machine part', 0, 1)]))


def cell(im, x, y, n, nm, on):
    slot(im, x, y, n, 'day', on)
    s = nm.split(' ') if DR.wide(nm, 20) > 144 else [nm]
    for i, q in enumerate(s):
        words(im, x + 73, y + 35 + (i - (len(s) - 1) / 2) * 24, q, 20, 'day', on)


def named(im, hover=None):
    """layout B: the same place and the same card, but two across with the names written, like the row Made by hand in the build"""
    a, e = metal()
    lo = e + 48
    rows = -(-len(LIST) // 2)
    a = a[:, :482]                                               # what is past the post is the seam of the wide sheet
    b = np.vstack([a[:lo]] + [a[lo + 75 * (i % 2):lo + 75 * (i % 2) + 75] for i in range(rows - 1)] + [a[lo + 375:]])
    y = 888 - 48 - 75 * rows
    L.put(im, MKR - e, y - e, b[..., :3] * A3.dim('day'), b[..., 3] / 255)
    words(im, MKR + 12, y + 24, 'Bench', 20, 'day')
    y += 48
    post = b[lo:lo + 69, e:e + 6]
    at_ = None
    for i, (n, nm) in enumerate(LIST):
        x, yy_ = MKR + 6 + i % 2 * 225, y + i // 2 * ST
        if i % 2:
            L.put(im, x - 6, yy_, post[..., :3] * A3.dim('day'), np.ones(post.shape[:2]))
        cell(im, x, yy_, n, nm, n in CAN)
        if n == hover:
            at_ = x, yy_
            frame_(im, x, yy_, 219, QQ, 'day')
    return at_


def bench(which, hover='coat1', going=None, things=HAVE1, can=CAN):
    im = packed(darker(still('bench')), things)
    if which == 'A':
        at_ = grid(im, MKR + 6, 888, 6, dict(gun=LIST), can, 'day', 'gun', hover, going)
        over(im, 'Bench', 1476, 714)
    else:
        at_ = named(im, hover)
    if hover:
        card(im, MKR - 12 - 456, at_[1] - 48, *CARDS[hover], 'day')
        mouse(im, at_[0] + 40, at_[1] + 34)
    return im


def over(im, s, x, y):
    """the old kit writes 'bench' in small letters; the build has capitals"""
    a, e = metal()
    L.put(im, x - 4, y - 14, a[e + 10:e + 38, e + 120:e + 210, :3] * A3.dim('day'), np.ones((28, 90)))
    words(im, x, y, s, 20, 'day')


def tag(im, *lines, x=24, y=180):
    return label(im, x, y, [MOCK1, 'World: a real still of the combined world', *lines])


def do_bench():
    tag(bench('A'), 'The bench is laid in by me, and the still', 'is darkened as the build does with the pack open', 'The build makes warm clothes with one press of F', 'and has no such panel. Things and prices are examples').save(OUT + '/1_bench_A_1080p.png')
    tag(bench('B'), 'The bench is laid in by me, and the still', 'is darkened as the build does with the pack open', 'Layout B changes a locked panel: a proposal only', 'No such panel in the build. Things and prices are examples').save(OUT + '/2_bench_B_1080p.png')


# ---------------------------------------------------------------- what he wears
WORN = [('coat1', 'Warm clothes', '6°', 'Stops wind up to 2 m/s', True), ('blanket', 'Core lining, 1 of 3', '1°', 'Works without fuel', True), ('hook', 'Climbing gear', '', 'You can climb any wall', True)]
BARE = [('coat1', 'Warm clothes', '6°', 'Stops wind up to 2 m/s', True), ('blanket', 'Core lining, 0 of 3', '', '', False), ('hook', 'Climbing gear, none', '', '', False)]


def left(im, x, bottom, rows, title, right_):
    """a panel of wide rows at the left edge, cut from the bench's own metal and turned round"""
    a, e = metal()
    a = np.hstack([a[:, :e + 200], a[:, e + 212:]])[:, ::-1]   # 444 wide, like the signs under it
    lo = e + 48
    t = a[:lo].copy()
    q = metal()[0][:lo]
    t[:, :e + 200], t[:, e + 200:] = q[:, :e + 200], q[:, e + 212:]          # the title is not turned
    bare(t, e, e + 290, e + 436)
    b = np.vstack([t] + [a[lo + 75 * (i % 2):lo + 75 * (i % 2) + 75] for i in range(rows - 1)] + [a[lo + 375:]])
    y = bottom - 48 - 75 * rows
    L.put(im, x - e, y - e, b[..., :3] * A3.dim('day'), b[..., 3] / 255)
    words(im, x + 12, y + 24, title, 20, 'day')
    words(im, x + 432, y + 24, right_, 20, 'day', True, 'r')
    return y + 48


def bare(t, e, x0, x1):
    """no stamped marks under the number"""
    q = t[e + 9:e + 39, e + 130:e + 210]
    q = np.hstack([q, q[:, ::-1]] * 3)[:, :x1 - x0]
    t[e + 9:e + 39, x0:x1] = q


def PLACE():
    """one empty place of Art's pack panel"""
    t, r1, r2, last, e = pieces(True)
    return r1[:QQ, e + 6:e + 6 + QQ, :3]


def page(im, x, y, w, h):
    """a page 756 wide: the title of the pack panel, a plain field of the same metal, its posts and its lower edge"""
    t, r1, r2, last, e = pieces(True)
    t = t.copy()
    bare(t, e, e + 590, e + 744)
    H = h - 48
    f = np.zeros((H + e, t.shape[1], 4))
    a, e2 = metal()
    q = a[e2 + 48 + 6:e2 + 48 + 63, e2 + 100:e2 + 420]             # the inside of a wide row
    q = np.vstack([q, q[::-1]])
    q = np.hstack([q, q[:, ::-1]])
    k = np.tile(q, (H // q.shape[0] + 2, w // q.shape[1] + 2, 1))[:H, :w]
    f[:H, e:e + w] = k
    f[..., 3][:H, e:e + w] = 255
    yy_ = np.linspace(0, 1, H)[:, None, None]
    g = np.minimum(np.minimum(np.arange(w), np.arange(w)[::-1])[None], np.minimum(np.arange(H), np.arange(H)[::-1])[:, None])
    f[:H, e:e + w, :3] *= (.62 + .38 * np.clip((g - 4) / 26, 0, 1))[..., None]
    side = np.tile(np.vstack([r1, r2]), (H // 150 + 2, 1, 1))[:H]
    f[:H, :e + 6], f[:H, -(e + 6):] = side[:, :e + 6], side[:, -(e + 6):]
    lo = last[-(e + 7):]
    f[-(e + 7):] = lo
    b = np.vstack([t, f])
    L.put(im, x - e, y - e, b[..., :3] * A3.dim('day'), b[..., 3] / 255)


def worn(im, rows, total, lit=None):
    y = left(im, 0, 768, 3, 'Worn', total)
    for i, (n, nm, c, s, on) in enumerate(rows):
        put_(im, n, 9, y + 75 * i, 57, on)
        words(im, 84, y + 75 * i + (23 if s else 35), nm, 24, 'day', on)
        if s:
            words(im, 84, y + 75 * i + 53, s, 20, 'day', on)
        if c:
            words(im, 428, y + 75 * i + 23, c, 24, 'day', True, 'r')
        if i == lit:
            frame_(im, 6, y + 75 * i, 432, QQ, 'day')
    return y


def gear_a():
    """layout A: three rows over the signs that say how he is. Left = he, middle = pack, right = bench"""
    im = packed(darker(still()), HAVE1)
    worn(im, WORN, '7° warmer')
    return im


def gear_b():
    """layout B: a page over the pack: the body with places round it"""
    im = packed(darker(still()), HAVE1)
    x, y, w, h = 582, 186, 756, 426
    page(im, x, y, w, h)
    words(im, x + 12, y + 24, 'Worn', 20, 'day')
    words(im, x + 744, y + 24, '7° warmer', 20, 'day', True, 'r')
    f = Image.open(S + 'figure.png').convert('RGBA')
    f = f.crop(f.getbbox())
    k = 352 / f.height
    f = f.resize((round(f.width * k), 352), LS)
    a = np.asarray(f, float)
    L.put(im, x + 378 - f.width // 2, y + 58, (a[..., :3] * 1.15 + 8).clip(0, 255), a[..., 3] / 255)
    L_ = [('coat1', 'Warm clothes', '6° warmer'), ('blanket', 'Core lining', '1° warmer'), (None, 'Lining, empty', ''), (None, 'Lining, empty', '')]
    R_ = [('rifle1', 'Rifle', 'In your hands'), (None, 'Second gun', 'Empty'), ('hook', 'Climbing gear', 'Any wall'), ('axe', 'Axe', 'Key 1')]
    for side, q in enumerate((L_, R_)):
        for i, (n, nm, s) in enumerate(q):
            sx, sy = (x + 18 if side == 0 else x + 669), y + 66 + i * 87
            L.put(im, sx, sy, PLACE() * A3.dim('day'), np.ones((QQ, QQ)))
            if n:
                put_(im, n, sx, sy)
            tx = sx + 81 if side == 0 else sx - 12
            words(im, tx, sy + (22 if s else 35), nm, 20, 'day', bool(n), 'l' if side == 0 else 'r')
            if s:
                words(im, tx, sy + 48, s, 20, 'day', bool(n), 'l' if side == 0 else 'r')
    return im


def do_gear():
    tag(gear_a(), 'Darkened as the build does. The panel Worn is new:', 'the build has nothing like it', 'Signs, things and numbers are examples', y=130).save(OUT + '/4_gear_A_1080p.png')
    tag(gear_b(), 'Darkened as the build does. The page Worn is new:', 'the build has nothing like it. The grey body', 'with its heat pack is a test model. Signs, things', 'and numbers are examples', y=130).save(OUT + '/5_gear_B_1080p.png')


# ---------------------------------------------------------------- what answers his click at the bench
def do_answer():
    A = bench('A').crop((990, 330, 1920, 900))
    B = bench('A', going=.6).crop((990, 330, 1920, 900))
    c = packed(darker(still('bench')), [('cloth', 2)] + HAVE1[1:])
    worn(c, BARE, '6° warmer', 0)
    C = c.crop((0, 440, 930, 1010))
    d_ = bench('A', 'a_pick').crop((990, 330, 1920, 900))
    T_ = [(A, '1  He points', 'The card says what it takes. Bright pictures can be made now. Silent.'),
          (B, '2  He clicks', 'The picture fills for 3 s. Work sounds at the bench. He can walk away: it stops.'),
          (C, '3  It is made', 'The clothes are on him: the row lights up, 3° is now 6°. Cloth 5 is now 2. One clear sound.'),
          (d_, '4  He clicks what he cannot make', 'The white line over what he lacks blinks twice, with the refused sound.')]
    im = Image.new('RGB', (1920, 1080), (18, 20, 24))
    d = ImageDraw.Draw(im)
    d.text((24, 10), 'Layout A: every click is answered', font=DR.F_(28, True), fill=INKW)
    d.text((520, 16), 'Mock-up, not the game. Things and prices are examples. The sounds are described, not made. The panel Worn is new (picture 4).', font=DR.F_(20), fill=(176, 182, 190))
    for i, (q, h_, t) in enumerate(T_):
        x, y = 24 + i % 2 * 948, 52 + i // 2 * 514
        im.paste(q.resize((718, 440), LS), (x, y + 60))
        d.text((x, y + 2), h_, font=DR.F_(24, True), fill=INKW)
        d.text((x, y + 32), t, font=DR.F_(20), fill=(200, 206, 212))
    im.save(OUT + '/3_bench_answers.png')


# ---------------------------------------------------------------- a found coat against his own
def arrow(im, x, y, up):
    m = Image.new('L', (72, 72))
    ImageDraw.Draw(m).polygon([(36, 6), (68, 62), (4, 62)] if up else [(36, 66), (68, 10), (4, 10)], fill=255)
    T.mark(im, m.resize((18, 18), LS), x, y, INKW if up else (150, 156, 164), 'day', True, f'arrow {up}')


def do_coat():
    im = packed(darker(still()), HAVE1 + [('coat4', 1)], kg=123)
    worn(im, BARE, '6° warmer', 0)
    sx, sy = 588 + 4 * ST, 780
    frame_(im, sx, sy, QQ, QQ, 'day')
    a, e = metal()
    lo, n = e + 48, 5
    a = a[:, :482]                                               # what is past the post is the seam of the wide sheet
    b = np.vstack([a[:lo]] + [a[lo + 75 * (i % 2):lo + 75 * (i % 2) + 75] for i in range(n - 1)] + [a[lo + 375:]]).copy()
    x, y = 1350, 888 - 48 - 75 * n
    L.put(im, x - e, y - e, b[..., :3] * A3.dim('day'), b[..., 3] / 255)
    words(im, x + 12, y + 22, '', 24, 'day')
    T.words(im, x + 12, y + 21, 'Lined field coat', 24, DR.INK['rare'], 'day', 'l', False, name='coat')
    DR.notches(im, x + 12, y + 38, 'rare', DR.INK['rare'], 12)
    y += 48
    for i, q in enumerate(('Thick lining: 2° warmer', 'Light cut: stamina back 10 % faster')):
        T.words(im, x + 16, y + 22 + 26 * i, q, 20, DR.INK['rare'], 'day', 'l', False, name='roll')
    y += 75
    words(im, x + 290, y + 35, 'On you', 20, 'day', True, 'r')
    words(im, x + 404, y + 35, 'This', 20, 'day', True, 'r')
    for i, (k, p, q, up) in enumerate((('Warmth', '6°', '8°', True), ('Stamina back', '0', '+10 %', True), ('Stops wind to', '2 m/s', '0', False))):
        yy_ = y + 75 * (i + 1) + 35
        words(im, x + 16, yy_, k, 20, 'day')
        words(im, x + 290, yy_, p, 24, 'day', True, 'r')
        words(im, x + 404, yy_, q, 24, 'day', True, 'r')
        arrow(im, x + 418, yy_ - 10, up)
    mouse(im, sx + 40, sy + 34)
    tag(im, 'Darkened as the build does. Found clothes with', 'their own lines are not in the build. The name,', 'the lines and every number are my examples', y=130).save(OUT + '/6_found_coat_1080p.png')


# ---------------------------------------------------------------- the heap
def do_loot():
    m = json.load(open(S + 'loot.json'))
    st = still('loot')
    day = np.asarray(st, float)
    z = np.asarray(Image.open(S + 'loot_z.png'), float) / 65535 * 100
    X, Y = np.meshgrid((np.arange(1920) + .5) / 960 - 1, 1 - (np.arange(1080) + .5) / 540)
    p = np.stack([X, Y, np.full_like(X, .5), np.ones_like(X)], -1) @ np.linalg.inv(np.array(m['m'])).T
    d = p[..., :3] / p[..., 3:] - np.array(m['cam'])
    d /= np.linalg.norm(d, axis=-1, keepdims=True)
    DR._c['loot'] = dict(m=m, z=z, day=day, night=day, w=np.array(m['cam']) + d * z[..., None], alb=(day.mean(-1) / 165).clip(0, 1.2))
    DR.FOG['day'] = (1e6, (150, 154, 160))
    im = DR.signs(DR.names(DR.ground('loot', 'day', 'A'), 'loot', 'day', 'A', 'rare'), 'loot', 'day')
    im = tag(im, 'I laid in the heap, the drops and their lights', 'In the build bodies are gone after 8 s, some leave', 'a grey scrap without a light. There is no big one:', 'mine is the same machine made larger', y=126)
    im.save(OUT + '/7_loot_heap_1080p.png')


# ---------------------------------------------------------------- run
def main():
    for k in sys.argv[1:] or ['bench', 'answer', 'gear', 'coat', 'loot']:
        globals()['do_' + k]()


if __name__ == '__main__':
    main()
