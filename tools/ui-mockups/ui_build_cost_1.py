"""UI-BUILD-COST-1: what a wall (3 sticks), a floor (2) and a lean-to (24) cost, and what he lacks, while he places it. Pictures only.
   python ui_build_cost_1.py   -> reports/ui/ui-build-cost-1/"""
from ui_scene_1 import *

OUT = out('ui-build-cost-1')
S = OUT + '/_stills/'
GREEN, HOLLOW = (120, 168, 128), (222, 230, 238)


# ---------------------------------------------------------------- the plate: the approved "F" plate and its line, with a stick in place of the key
def plate(im, x, y, have, need, light, item='stick'):
    ok = have >= need
    A3.whole(im, 'prompt_plate', x, y, light)
    U.pic(im, item, x + 8, y + 3, 42, light, 1.0 if ok else .75)
    s = str(need) if ok else f'{have}/{need}'
    T.words(im, x + 112, y + 25, s, 32, WHITE, light, 'm', False, name='build cost')
    if not ok:                                                    # rail C: a white bar = it holds him back
        w = 171 - 14
        yy, xx = np.mgrid[0:4, 0:w]
        L.put(im, x + 7, y + 5, np.zeros((4, w, 3)) + np.array((206, 214, 220)) * T.SMALLM[light], np.full((4, w), .95) * clip((WN.cloud(w, 4, 5, 62, 2) - .10) * 9))
    A3.whole(im, 'hold_bar', x, y + 52, light)                    # one short piece for every stick
    X, W, g = x + 7, 171 - 14, 3 if need < 10 else 2
    for i in range(need):
        a, b = X + round(i * (W + g) / need), X + round((i + 1) * (W + g) / need) - g
        on = i < have
        L.put(im, a, y + 56, np.zeros((7, b - a, 3)) + (np.array(WHITE) * T.SMALLM[light] if on else np.array((74, 80, 88))), np.full((7, b - a), .96 if on else .75))


def poly(im, ps, fill, line, w=2, a=1.0):
    """a see-through shape, drawn at four times the size"""
    k = 3
    m, n = Image.new('L', (1920 * k, 1080 * k)), Image.new('L', (1920 * k, 1080 * k))
    d, e = ImageDraw.Draw(m), ImageDraw.Draw(n)
    for p in ps:
        q = [(x * k, y * k) for x, y in p]
        d.polygon(q, fill=255)
        e.line(q + q[:1], fill=255, width=w * k, joint='curve')
    for z, c, o in ((m, fill, .42 * a), (n, line, .95 * a)):
        if c is not None:
            im.paste(Image.new('RGB', im.size, c), (0, 0), z.resize(im.size, LS).point(lambda v: int(v * o)))
    return im


# ---------------------------------------------------------------- the three worlds
def w_wall():
    a = Image.open(S + 'grid1_1_slab_cells.png').convert('RGB')
    a = clean(a, [(420, 0, 860, 70), (0, 540, 385, 720)], 3)
    return a.crop((240, 60, 1264, 636)).resize((1920, 1080), LS)


WALL = [(1.875 * (x - 240), 1.875 * (y - 60)) for x, y in ((713, 198), (775, 190), (757, 285), (705, 297))]


def w_floor():
    a = Image.open(S + 'floor_6x6_on_4_poles.png').convert('RGB')
    a = clean(a, [(560, 160, 1360, 215), (700, 20, 1240, 90), (0, 580, 560, 888)], 4, [(680, 480, 1240, 512)])
    return a.crop((298, 0, 1622, 745)).resize((1920, 1080), LS)


def floorghost():
    Lp, Tp, Rp, Bp = [np.array(p, float) for p in ((563, 604), (1015, 500), (1469, 647), (971, 976))]
    a, b = Rp + (Bp - Rp) * .02, Rp + (Bp - Rp) * .155
    v = (Rp - Tp) / 6 * 1.12
    return [[a, a + v, b + v * 1.05, b]]


def w_lean():
    a = Image.open(S + 'grid1b_0_start_piles.png').convert('RGB')
    a = clean(a, [(430, 0, 860, 100), (0, 540, 400, 720), (1060, 0, 1280, 36)], 3)
    return a.resize((1920, 1080), LS)


def cam(p, h=2.2, pitch=19.7, fov=60):
    """metres (right, up, away from the camera) to px. The camera is my estimate from his size on the still"""
    x, y, z = p
    y = y - h
    t = np.radians(pitch)
    d = z * np.cos(t) - y * np.sin(t)
    u = y * np.cos(t) + z * np.sin(t)
    f = 540 / np.tan(np.radians(fov / 2))
    return 960 + f * x / d, 540 - f * u / d


def leanghost():
    """the lean-to as it is in the code (LeanTo.cs, 13 Dec): 2 posts, a ridge, 6 poles, 12 cover branches = 21 pieces"""
    CX, Z0 = 2.3, 5.4
    o = []

    def bar(a, b, r, up=False):                                    # a round pole seen as a flat strip
        a, b = np.array(a, float), np.array(b, float)
        p, q = np.array(cam(a)), np.array(cam(b))
        n = np.array([-(q - p)[1], (q - p)[0]]) / max(np.hypot(*(q - p)), 1e-6)
        k = lambda v: r * 540 / np.tan(np.radians(30)) / v[2]
        o.append([p + n * k(a), q + n * k(b), q - n * k(b), p - n * k(a)])
    for x in (-1.1, 1.1):
        bar((CX + x, 0, Z0), (CX + x, 1.4, Z0), .04)
    bar((CX - 1.2, 1.44, Z0), (CX + 1.2, 1.44, Z0), .04)
    top = 1.4 + .08 + .03
    back = np.sqrt(4 - top ** 2)
    for i in range(6):
        x = CX - 1 + 2 * i / 5
        bar((x, 0, Z0 + back), (x, top * 1.1, Z0 - back * .1), .03)
    for r in range(4):
        t = (r + .5) / 4
        for c in (-.85, 0, .85):
            bar((CX + c - .5, top * t, Z0 + back * (1 - t)), (CX + c + .5, top * t, Z0 + back * (1 - t)), .02)
    return o


def hollow(im, ps):
    """the lock of 2 December: a ghost that cannot be built is dim steel grey with a hatch"""
    m = Image.new('L', im.size)
    d = ImageDraw.Draw(m)
    for p in ps:
        d.polygon([tuple(q) for q in p], fill=255)
    yy, xx = np.mgrid[0:1080, 0:1920]
    dark = im.getpixel((960, 300))[0] < 90
    c = np.array((104, 114, 126) if dark else (72, 80, 90))
    h = np.where(((xx + yy) % 13) < 4, .85, .30)[..., None] * (np.asarray(m, float) / 255)[..., None]
    a = np.asarray(im, float)
    im.paste(Image.fromarray((a * (1 - h) + c * h).astype('uint8')))
    return poly(im, ps, None, tuple(int(v) for v in c), 2, .9)


def others():
    """the other pieces that cost something in the game now"""
    o = []
    for have, need, it in ((3, 3, 'stick'), (2, 2, 'stick'), (1, 3, 'cobble')):
        im = Image.new('RGB', (1920, 1080), (150, 156, 162))
        plate(im, 100, 100, have, need, 'day', it)
        o.append(im.crop((85, 85, 286, 180)))
    return strip(o, ['stair', 'ammo box', 'stone slab, 1 of 3'], 10)


def fits(im, ps):
    return poly(im, ps, GREEN, (150, 196, 158), 2)


def scene(w, light, d, names, v, wd, n):
    """n = how many sticks he has: the count in the item bar must agree with the plate"""
    old = F.BAR
    F.BAR = [(it if not it or it[0] != 'stick' else ('stick', n) + tuple(it[2:])) for it in old]
    if n == 0:
        F.BAR = [None if it and it[0] == 'stick' else it for it in F.BAR]
    try:
        im = whole(w, light, names, v, wd)
    finally:
        F.BAR = old
    d(im)
    return im


def main():
    ww, wf, wl = w_wall(), w_floor(), w_lean()
    grey = ww.copy()                                              # the same still, its own green ghost made grey, for "he lacks"
    m = Image.new('L', ww.size)
    ImageDraw.Draw(m).polygon([(x + (3 if x > 940 else -3), y + (3 if y > 340 else -3)) for x, y in WALL], fill=255)
    g = np.asarray(ww, float)
    k = np.asarray(m, bool)
    around = g[int(WALL[0][1]) - 12:int(WALL[0][1]) - 4, 880:990].mean((0, 1))
    g[k] = around + (g[k].mean(-1, keepdims=True) - g[k].mean()) * .5
    grey = Image.fromarray(g.clip(0, 255).astype('uint8'))
    PW_, PF_, PL_ = (1032, 330), (1580, 640), (1500, 560)

    def dw(have, at=PW_):
        return lambda im: (hollow(im, [WALL]) if have < 3 else None, plate(im, *at, have, 3, 'day'))

    def df(have):
        return lambda im: ((hollow if have < 2 else fits)(im, floorghost()), plate(im, *PF_, have, 2, 'day'))

    def dl(have):
        return lambda im: ((hollow if have < 24 else fits)(im, leanghost()), plate(im, *PL_, have, 24, 'day'))
    A = {'wall_ok': scene(ww, 'day', dw(24), [], -1, (0, 1, 0), 24), 'wall_lacks': scene(grey, 'day', dw(1), [], -1, (0, 1, 0), 1),
         'floor_ok': scene(wf, 'day', df(8), [], 1, (0, 1, 0), 8), 'floor_lacks': scene(wf, 'day', df(1), [], 1, (0, 1, 0), 1),
         'lean_ok': scene(wl, 'day', dl(31), ['fire'], 10, (0, 1, 0), 31), 'lean_lacks': scene(wl, 'day', dl(14), ['fire'], 10, (0, 1, 0), 14)}
    b_ok = scene(ww, 'day', dw(24, (874, 942)), [], -1, (0, 1, 0), 24)
    b_no = scene(grey, 'day', dw(1, (874, 942)), [], -1, (0, 1, 0), 1)
    night = scene(dusk(wl), 'dark', lambda im: (hollow(im, leanghost()), plate(im, *PL_, 14, 24, 'dark')), ['fire'], -6, (0, 1, 0), 14)
    pair = lambda a, b, bx: strip([A[a].crop(bx), A[b].crop(bx)], ['he has enough', 'he lacks some'], 10)

    def bx(c, w=535, h=400):
        x = int(np.clip(c[0] - w // 2, 0, 1920 - w))
        y = int(np.clip(c[1] - h // 2, 0, 1080 - h))
        return x, y, x + w, y + h
    rows = [('Cons first', NO(), ['One more thing in the middle of the picture, and it moves with the ghost.', 'For the lean-to the 24 pieces are 5 px each. Nobody counts them. He reads the number.', 'The lean-to is all thin poles, so the hatch is hard to see on it. There the plate does the work.', 'It says how many sticks, but not why a place does not fit. That is still a line of text in the game.']),
            ('1  The price by the ghost   (my pick)', full(A['wall_ok']), []),
            ('Wall, 3 sticks', pair('wall_ok', 'wall_lacks', bx((985, 350))), ['True size. Enough: only the price.', 'Not enough: what he has / what it needs, a white bar on top, and the ghost turns grey with a hatch.', 'One short piece of the line for every stick. The empty ones are what he lacks.', 'It is the approved plate of the F prompt, with a stick in place of the key.']),
            ('Floor, 2 sticks', pair('floor_ok', 'floor_lacks', bx((1620, 650))), ['He has 8, or 1.']),
            ('Lean-to, 24 sticks', strip([A[a].crop((1060, 280, 1700, 660)).resize((535, 318), LS) for a in ('lean_ok', 'lean_lacks')], ['he has enough', 'he lacks some'], 10), ['A little smaller than true size. He has 31, or 14.', 'The shape is the lean-to that is in the code since 13 Dec: 21 real pieces of wood. The price of 24 sticks is newer, so the shape may change.']), ('', full(A['lean_lacks']), ['The whole screen: 10 sticks short. The item bar shows the same 14.']),
            ('The other pieces with a price', others(), ['True size. Stair 3 sticks, ammo box 2, stone slab 3 stones. A stone slab shows a stone.', 'These are the prices in the game now. The stair is still open with you.']),
            ('The same at night', night.crop((640, 150, 1720, 660)), ['I darkened the day still by hand.']),
            ('What is wrong in the game now', NO(), ['The ghost stays green when he has too few sticks. The click says no.', 'When he picks a piece with B, a line of text gives the price and what he has. Then the ghost says yes anyway.', 'So he walks round, finds the place, clicks, and hears no. The grey ghost says it before.', 'Grey with a hatch is a lock of 2 December, from the old factory game, for "cannot be built". Does it still hold? Today the game shows red.', 'Con: the same grey for a bad place and for too few sticks. The white bar on the plate is what tells them apart.']),
            ('2  Always above the item bar', strip([b_ok.crop(bx((960, 880))), b_no.crop(bx((960, 880)))], ['he has enough', 'he lacks some'], 10), ['+ Always in the same place, as in many building games. The middle stays free.', '- His eyes are on the ghost. He has to look down for every piece.', '- Low on the screen it covers his own body.'])]
    N.sheet('1_what_it_costs', 'What it costs, while he places it', 'Pictures only. Real game stills from 19 and 20 Dec with the old body. The green wall ghost is the game\'s own. The floor ghost, the lean-to ghost and every grey ghost are drawn by me.', rows, [])
    base = ['MOCK-UP, not a game screen.']
    for i, (n, t, w) in enumerate((('wall_ok', 'Wall: 3 sticks, he has enough. The green ghost is the game\'s own.', '1280 x 720, cut and blown up 1.9 times'), ('wall_lacks', 'Wall: he has 1 of 3. I drew the grey ghost.', '1280 x 720, cut and blown up 1.9 times'),
                                   ('floor_ok', 'Floor: 2 sticks, he has enough. I drew the ghost.', '1920 x 888, cut and blown up 1.45 times'), ('floor_lacks', 'Floor: he has 1 of 2. I drew the ghost.', '1920 x 888, cut and blown up 1.45 times'),
                                   ('lean_ok', 'Lean-to: 24 sticks, he has enough. I drew the ghost.', '1280 x 720, blown up 1.5 times'), ('lean_lacks', 'Lean-to: he has 14 of 24. I drew the ghost.', '1280 x 720, blown up 1.5 times'))):
        label(A[n], 24, 180, base + [t, 'World: a real game still, ' + w + '.', 'Old player body. Its test words are painted out, which left smears.']).save(f'{OUT}/2_{n}_1080p.png')
    for nm, im, p, l in (('day', A['wall_lacks'], PW_, 0), ('night', night, PL_, 0)):
        print(nm, 'number', con(im, (p[0] + 80, p[1] + 10, p[0] + 145, p[1] + 40)), 'pieces', con(im, (p[0] + 7, p[1] + 56, p[0] + 164, p[1] + 63)))


if __name__ == '__main__':
    main()
