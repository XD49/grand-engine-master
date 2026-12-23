"""UI-STATE-1: a small state sign on screen (fed / warmed / sheltered). Pictures only.
   python ui_state_1.py [digits]   -> reports/ui/ui-state-1/"""
import os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageChops, ImageOps
import ui_night_1 as N, ui_ammo_2 as A, ui_fed_1 as F, ui_body_1 as B
from ui_body_1 import OR, PALE, BG, W
OUT = os.path.join(N.ROOT, 'reports/ui/ui-state-1')
os.makedirs(OUT, exist_ok=True)
N.OUT = OUT
STENCIL = os.path.join(N.ROOT, 'reports/ui/ui-ammo-2/_fonts/AllertaStencil-Regular.ttf')
LIGHTS = F.LIGHTS
SS = 4
DARK = (10, 11, 13)
DIMMED = {'fire': .95, 'dark': .8, 'day': 1.0, 'fog': 1.0}


def S(fed=None, fire=False, roof=False, wet=False):
    return dict(fed=fed, fire=fire, roof=roof, wet=wet)


ALLON = S(('hot', .75), True, True)


# ---------------------------------------------------------------- small shapes, as masks in a 100 x 100 box
def bez(p0, p1, p2, p3, n=16):
    t = np.linspace(0, 1, n)[:, None]
    p0, p1, p2, p3 = [np.array(p, float) for p in (p0, p1, p2, p3)]
    return (1 - t) ** 3 * p0 + 3 * (1 - t) ** 2 * t * p1 + 3 * (1 - t) * t * t * p2 + t ** 3 * p3


def flame():
    a = [bez((50, 96), (18, 96), (12, 66), (30, 44)), bez((30, 44), (32, 58), (38, 60), (42, 56)), bez((42, 56), (34, 34), (46, 16), (58, 4)),
         bez((58, 4), (56, 26), (86, 42), (84, 68)), bez((84, 68), (82, 88), (68, 96), (50, 96))]
    b = [bez((52, 90), (38, 88), (38, 74), (52, 58)), bez((52, 58), (54, 70), (68, 74), (64, 84)), bez((64, 84), (62, 89), (58, 90), (52, 90))]
    return [np.vstack(a)], [np.vstack(b)]


def pot():
    r = np.vstack([[(14, 40), (86, 40)], bez((86, 40), (86, 70), (78, 88), (62, 88)), bez((38, 88), (22, 88), (14, 70), (14, 40))])
    return [r], []


def roof():
    return [np.array([(50, 10), (96, 52), (88, 61), (50, 27), (12, 61), (4, 52)], float), np.array([(20, 62), (30, 54), (30, 92), (20, 92)], float), np.array([(80, 62), (70, 54), (70, 92), (80, 92)], float)], []


def drop():
    return [np.vstack([bez((50, 6), (60, 30), (80, 48), (80, 66)), bez((80, 66), (80, 86), (66, 96), (50, 96)), bez((50, 96), (34, 96), (20, 86), (20, 66)), bez((20, 66), (20, 48), (40, 30), (50, 6))])], []


def wind():
    o = []
    for y, x1 in ((28, 76), (50, 94), (72, 64)):
        o.append(np.array([(6, y - 5), (x1, y - 5), (x1, y + 5), (6, y + 5)], float))
    return o, []


def tube():
    return [np.array([(38, 10), (62, 10), (62, 74), (38, 74)], float), np.array([(47, 74), (53, 74), (53, 96), (47, 96)], float), np.array([(28, 4), (72, 4), (72, 10), (28, 10)], float)], [np.array([(45, 22), (55, 22), (55, 66), (45, 66)], float)]


SH = dict(flame=flame(), pot=pot(), roof=roof(), drop=drop(), wind=wind(), tube=tube())


def shape(name, size, w, h, x, y, keep=1.0):
    """mask in a w x h layer; keep = the bottom share that is left"""
    m = Image.new('L', (int(w * SS), int(h * SS)))
    d = ImageDraw.Draw(m)
    k = size / 100 * SS
    for q in SH[name][0]:
        d.polygon([(x * SS + a * k, y * SS + b * k) for a, b in q], fill=255)
    for q in SH[name][1]:
        d.polygon([(x * SS + a * k, y * SS + b * k) for a, b in q], fill=0)
    if keep < 1:
        bb = m.getbbox()
        if bb:
            d.rectangle([0, 0, m.width, bb[3] - (bb[3] - bb[1]) * keep], fill=0)
    return m.resize((int(w), int(h)), Image.LANCZOS)


def rim(m, px=3):
    """the outline of a mask, drawn inside it"""
    b = ImageOps.expand(m, px, 0)
    return ImageOps.crop(ImageChops.subtract(b, b.filter(ImageFilter.MinFilter(px * 2 - 1))), px)


def ink(im, m, xy, col, a=1.0, light='dark', halo=False, edge=0):
    x, y = int(xy[0]), int(xy[1])
    if edge:
        big = Image.new('L', (m.width + 16, m.height + 16))
        big.paste(m, (8, 8))
        e = big.filter(ImageFilter.MaxFilter(edge * 2 + 1)).filter(ImageFilter.GaussianBlur(.8)).point(lambda v: int(v * .85 * a))
        im.paste(Image.new('RGB', e.size, DARK), (x - 8, y - 8), e)
    if halo and F.G[light]:
        big = Image.new('L', (m.width + 40, m.height + 40))
        big.paste(m, (20, 20))
        big = big.filter(ImageFilter.GaussianBlur(5)).point(lambda v: int(v * .35 * a * F.G[light]))
        im.paste(Image.new('RGB', big.size, tuple(col)), (x - 20, y - 20), big)
    c = tuple(int(v * DIMMED[light]) for v in col)
    im.paste(Image.new('RGB', m.size, c), (x, y), m.point(lambda v: int(v * a)))


def plate(im, x, y, w, h, a=1.0, r=5, op=.74, line=True):
    m = Image.new('L', (w * SS, h * SS))
    ImageDraw.Draw(m).rounded_rectangle([0, 0, w * SS - 1, h * SS - 1], r * SS, fill=255)
    m = m.resize((w, h), Image.LANCZOS)
    im.paste(Image.new('RGB', (w, h), (14, 16, 19)), (int(x), int(y)), m.point(lambda v: int(v * op * a)))
    if line:
        im.paste(Image.new('RGB', (w, h), (96, 104, 114)), (int(x), int(y)), rim(m, 2).point(lambda v: int(v * .8 * a)))


hue = lambda s: OR if s['fed'] and s['fed'][0] == 'hot' else PALE
listed = lambda s: [(n, c, k) for n, c, k, on in (('pot', hue(s), s['fed'] and s['fed'][1], s['fed']), ('flame', OR, 1, s['fire']), ('roof', PALE, 1, s['roof']), ('drop', PALE, 1, s['wet'])) if on]


# ---------------------------------------------------------------- the five looks; x, y = bottom left corner
_n = F.noise(400, 80, 21, ((9, .5), (4, .3), (2, .2)))


def l_plate(im, x, y, s, light, a=1.0, z=1.0):
    """A: painted steel plates with one word. The paint wears off as the meal runs out."""
    for i, (n, c, k) in enumerate(listed(s)):
        w, h = int(158 * z), int(40 * z)
        Y = int(y - h - i * (h + 6 * z))
        plate(im, x, Y, w, h, a, 3, .9)
        m = Image.new('L', (w * SS, h * SS))
        d = ImageDraw.Draw(m)
        d.text((w * SS / 2, h * SS / 2), {'pot': 'FED', 'flame': 'WARM', 'roof': 'SHELTER', 'drop': 'WET'}[n], font=ImageFont.truetype(STENCIL, int(27 * z * SS)), fill=255, anchor='mm')
        for sx in (9, 149):
            d.ellipse([(sx - 2.5) * z * SS, (20 - 2.5) * z * SS, (sx + 2.5) * z * SS, (20 + 2.5) * z * SS], fill=120)
        m = m.resize((w, h), Image.LANCZOS)
        full = m
        if k < 1:
            nz = np.asarray(Image.fromarray((_n[:40, :158] * 255).astype('uint8')).resize((w, h)), float) / 255
            nz = np.argsort(np.argsort(nz.ravel())).reshape(h, w) / (w * h)
            m = Image.fromarray((np.asarray(m, float) * np.clip((k - nz) * 6 + .5, 0, 1)).astype('uint8'))
        ink(im, full, (x, Y), (70, 74, 80), a, light)
        ink(im, m, (x, Y), c, a, light)
    return im


def l_square(im, x, y, s, light, a=1.0, z=1.0):
    """B: a square for each state. The colour sinks as the meal runs out."""
    t = int(62 * z)
    for i, (n, c, k) in enumerate(listed(s)):
        X, Y = int(x + i * (t + 8 * z)), int(y - t)
        plate(im, X, Y, t, t, a, 4)
        h = int((t - 8) * k)
        im.paste(Image.new('RGB', (t - 8, max(1, h)), tuple(int(v * .42 * DIMMED[light]) for v in c)), (X + 4, Y + t - 4 - h), Image.new('L', (t - 8, max(1, h)), int(230 * a)))
        ink(im, shape(n, 42 * z, t, t, 10 * z, 10 * z), (X, Y), tuple(int(v * (.55 + .45 * min(1, k * 3))) for v in c), a, light)
    return im


def l_sign(im, x, y, s, light, a=1.0, z=1.0):
    """C: one square, one picture. Roof on top, pot in the middle, fire below."""
    t = int(100 * z)
    if not listed(s):
        return im
    X, Y = int(x), int(y - t)
    plate(im, X, Y, t, t, a, 5, .86)
    r = Image.new('L', (t * SS, t * SS))
    ImageDraw.Draw(r).line([(10 * z * SS, 30 * z * SS), (50 * z * SS, 9 * z * SS), (90 * z * SS, 30 * z * SS)], fill=255, width=int(6.5 * z * SS), joint='curve')
    r = r.resize((t, t), Image.LANCZOS)
    P = (66 * z, t, t, 17 * z, 5 * z)
    p = shape('pot', *P)
    fl = shape('flame', 26 * z, t, t, 37 * z, 68 * z)
    for x0 in (15, 65):
        fl = ImageChops.lighter(fl, shape('flame', 20 * z, t, t, x0 * z, 73 * z))
    off = (92, 99, 107)
    ink(im, r, (X, Y), PALE if s['roof'] else off, a if s['roof'] else a * .5, light)
    ink(im, rim(p, 2), (X, Y), hue(s) if s['fed'] else off, a if s['fed'] else a * .6, light)
    if s['fed']:
        ink(im, shape('pot', *P, max(.14, s['fed'][1])), (X, Y), hue(s), a, light)
    ink(im, fl, (X, Y), OR if s['fire'] else off, a if s['fire'] else a * .5, light, halo=s['fire'])
    if s['wet']:
        for dx in (5, 79):
            ink(im, shape('drop', 16 * z, t, t, dx * z, 42 * z), (X, Y), PALE, a, light)
    return im


def l_strip(im, x, y, s, light, a=1.0, z=1.0):
    """D: on the life bar. The meal is a thin line over it, the others small marks on its end."""
    im = N.lifebar(im, x, y - 26, life=.8, cold=.55)
    if s['fed']:
        L = 358
        plate(im, x, y - 41, L, 8, a, 1, .8, False)
        im.paste(tuple(int(v * DIMMED[light]) for v in hue(s)), (int(x) + 1, int(y) - 40, int(x + 1 + (L - 2) * s['fed'][1]), int(y) - 34))
    X = x + 370
    for n, c, k in listed(s):
        if n != 'pot':
            ink(im, shape(n, 32, 34, 34, 1, 1), (X, y - 31), c, a, light, edge=2)
            X += 42
    return im


def l_bare(im, x, y, s, light, a=1.0, z=1.0):
    """E: no box. Marks beside his shoulder, only for a moment."""
    for i, (n, c, k) in enumerate(listed(s)):
        t = int(46 * z)
        Y = y - t - i * (t + 10 * z)
        f = shape(n, t, t, t, 0, 0)
        ink(im, rim(f, 2) if k < 1 else f, (x, Y), c, a, light, edge=2)
        if k < 1:
            ink(im, shape(n, t, t, t, 0, 0, .4 * 0 + k), (x, Y), c, a, light)
    return im


HIM = (628, 742)
CORNER = (40, 1040)


def lifeup(im, on=True, life=.8, cold=.55):
    return N.lifebar(im, 40, 1016, life=life, cold=cold) if on else im


def world(light, pose='low', worn=False, st=None, how=None, inj='dark'):
    return B.full(light, pose, st, how, ammo=PALE, inj=inj, worn=worn)


def shot(look, light, s, a=1.0, bar=True, **k):
    im = world(light, **k)
    if look is l_strip:
        return look(im, *CORNER, s, light, a)
    if look is l_bare:
        return look(im, *HIM, s, light, a)
    return look(lifeup(im, bar), 40, 1002 if bar else 1040, s, light, a)


def big(look, sts):
    """the look at twice its size on flat dark, so its parts can be seen"""
    ims = []
    for s, _ in sts:
        if look is l_strip:
            im = Image.new('RGB', (470, 100), (38, 42, 48))
            look(im, 10, 85, s, 'fog')
            im = look(im, 10, 85, s, 'fog')
        else:
            im = Image.new('RGB', (470, 330), (38, 42, 48))
            n = len(listed(s))
            if look is l_sign:
                im = Image.new('RGB', (300, 260), (38, 42, 48))
                look(im, 50, 230, s, 'fog', 1, 2)
            elif look is l_square:
                w = n * 105 - 12
                look(im, (470 - w) // 2, 212, s, 'fog', 1, 1.5)
            elif look is l_plate:
                look(im, 100, 255 if n > 1 else 195, s, 'fog', 1, 1.7)
            else:
                look(im, 195, 310 if n > 1 else 205, s, 'fog', 1, 1.8)
        ims.append(im)
    t = [A.row(ims[i:i + 2], [n for _, n in sts[i:i + 2]]) for i in range(0, len(ims), 2)] if look is not l_sign else [A.row(ims[i:i + 3], [n for _, n in sts[i:i + 3]], px=28) for i in range(0, len(ims), 3)]
    return A.stack(*t)


STS4 = [(ALLON, 'fed hot, warm, sheltered'), (S(('hot', .15)), 'hot meal, nearly out'), (S(('cold', .75)), 'fed cold'), (S(('cold', .5), False, True), 'fed cold, sheltered')]
STS6 = STS4[:1] + [(S(('hot', .15)), 'nearly out')] + [(S(('cold', .75)), 'fed cold'), (S(None, True), 'only by a fire'), (S(None, False, True), 'only sheltered'), (S(None, True, True, True), 'later: wet')]
STS6[0] = (ALLON, 'all three')
CUT = (0, 780, 535, 300)
CUTHIM = (560, 540, 535, 400)


def four(look, s=ALLON, cut=None, **k):
    cut = cut or (CUTHIM if look is l_bare else CUT)
    t = [A.crop(shot(look, l, s, **k), *cut) for l, _ in LIGHTS]
    n = [n for _, n in LIGHTS]
    return A.stack(A.row(t[:2], n[:2]), A.row(t[2:], n[2:]))


def look_page(name, title, sub, look, cons, pros, sts=STS4):
    N.sheet(name, title, sub, [('Close up', big(look, sts), []), ('True size, four lights', four(look), []),
                               ('The whole screen', A.row([shot(look, 'dark', ALLON)], ['dark night']), []),
                               ('Cons', B.NO(), cons), ('Pros', B.NO(), pros)], [])


# ---------------------------------------------------------------- pages
def p1():
    rows = [('pot', OR, 'Fed', 'Nothing shows it', 'mark'), ('roof', PALE, 'Sheltered', 'He sees a roof, not if it counts', 'mark'), ('flame', OR, 'Warmed by fire', 'He sees fire, not its reach', 'mark'),
            ('drop', PALE, 'Wet (later)', 'It stays on after the water', 'mark'), ('wind', PALE, 'Wind, blizzard (later)', 'Snow and sound already say it', 'no mark'), ('tube', PALE, 'Injector waiting', 'The tube on his arm says it', 'no mark')]
    H = 128
    im = Image.new('RGB', (W, H * len(rows)), (26, 29, 35))
    d = ImageDraw.Draw(im)
    for i, (g, c, a, b, m) in enumerate(rows):
        y = i * H
        on = m == 'mark'
        if i:
            d.line([(40, y), (W - 40, y)], fill=(56, 60, 68))
        ink(im, shape(g, 70, 74, 74, 2, 2), (44, y + 27), c if on else (92, 98, 106), 1, 'day')
        d.text((150, y + 40), a, font=N.F(38), fill=(236, 239, 242) if on else (150, 156, 164), anchor='lm')
        d.text((150, y + 88), b, font=N.F(34, False), fill=(160, 166, 174), anchor='lm')
        d.text((W - 44, y + 64), m, font=N.F(36), fill=(236, 239, 242) if on else (120, 126, 134), anchor='rm')
    N.sheet('1_which_states_get_a_mark', '1  Which states get a mark', 'A mark is only for what he cannot see or hear.', [
        ('The states', im, ['Three marks now, one later.', 'Fed hot is orange. Fed cold is pale. It is one mark, not two.'])], [])


def p2():
    look_page('2_look_A_plates', 'A  Painted plates', 'A steel plate with one word. The paint wears off as the meal runs out.', l_plate,
              ['It is text. You asked for fewer words on screen.', 'Three words is what Valheim shows under its icons.', 'It needs translating for other languages.', 'Worn paint looks like dirt before it looks like time.'],
              ['Nothing to learn.', 'The strongest flavour of the five.'])


def p3():
    look_page('3_look_B_squares', 'B  Squares that sink', 'One square for each state. The colour sinks as the meal runs out. No number.', l_square,
              ['The closest to Valheim: a row of icon squares.', 'The row changes length, so a mark moves when another goes.', 'It gets longer with each new state.'],
              ['The closest to what you said: squares with what he has.', 'Easy to add to.'])


def p4():
    look_page('4_look_C_one_sign', 'C  One sign  (my pick)', 'One square, one picture: a pot over a fire under a roof. Each part lights when it is true.', l_sign,
              ['He has to learn it once.', 'It holds four states at most. A fifth does not fit.', 'The parts are small: the whole sign is 100 px, the pot 54.', 'A pot says food, but he may have eaten a tin.'],
              ['It never moves and never grows.', 'It shows what is missing too: a dark roof means find one.', 'Not a row of icons, so it does not look like Valheim.', 'The meal sinks inside the pot. No number, no ring.'], STS6)


def p5():
    look_page('5_look_D_on_the_life_bar', 'D  On the life bar', 'The meal is a thin line on top of the life bar. Fire and roof are small marks at its end.', l_strip,
              ['A thin line over a life bar means stamina in most games.', 'It cannot show without the life bar, so the bar is up more often.', 'Three things in one bar: life, frost and meal.'],
              ['The smallest: one corner, one block.', 'The meal line is long, so it is the easiest to judge.'])


def p6():
    look_page('6_look_E_beside_him', 'E  Marks beside him', 'No box. They show by his shoulder for 3 seconds when something changes, then go.', l_bare,
              ['Near the aim point. It gets in the way in a fight.', 'Floating marks beside a body look like a phone game.', 'Without a box it needs a dark edge to read on snow.', 'It must hide while he aims, so he misses changes then.', 'A change he does not see is gone. There is nothing to look at later.'],
              ['He cannot miss it.', 'The corner stays empty.'])


def at(light, where, s=ALLON):
    im = world(light)
    if where == 'corner':
        return l_sign(lifeup(im), 40, 1002, s, light)
    if where == 'bar':
        im = N.bar(im, 2, [('axe', 0), ('match', 2), ('tin', 1)])
        return l_sign(im, 1106, 1021, s, light)
    return l_sign(im, 590, 742, s, light)


def p7():
    r = lambda w: A.row([at('dark', w)], ['dark night'])
    two = lambda w, c: A.row([A.crop(at('fire', w), *c), A.crop(at('day', w), *c)], ['by a fire', 'white snow'])
    N.sheet('7_where_it_sits', '7  Where it sits', 'The same sign in three places. The whole screens are about phone size.', [
        ('In the corner, on the life bar  (my pick)', A.stack(r('corner'), two('corner', CUT)), ['Life, frost and state in one corner.', 'Con: far from his eyes. A change there needs a sound.']),
        ('Beside the item bar', A.stack(r('bar'), two('bar', (780, 860, 535, 220))), ['Con: the item bar hides after 2 seconds, so the sign stands alone.', 'Con: it can read as one more item.']),
        ('Beside him', A.stack(r('him'), two('him', CUTHIM)), ['Con: it covers the place he walks into on the left.', 'Pro: closest to his eyes.'])], [])


def p8():
    C = (0, 860, 430, 220)
    # moment, state, life bar up?, sign up in the 'on change' version?
    T = [('eats by the fire', 'fire', S(('hot', 1), True), False, True), ('10 s later', 'fire', S(('hot', .97), True), False, False), ('walks off, warm', 'dark', S(('hot', .9)), False, True),
         ('half the meal later', 'dark', S(('hot', .55)), False, False), ('getting cold', 'dark', S(('hot', .4)), True, True), ('10 s of meal left', 'dark', S(('hot', .06)), True, True)]

    def strip(always):
        t = []
        for n, l, s, b, on in T:
            im = lifeup(world(l), b, 1.0, .4)
            if always or on:
                im = l_sign(im, 40, 1002 if b else 1040, s, l)
            t.append(A.crop(im, *C))
        n = [x[0] for x in T]
        return A.stack(A.row(t[:3], n[:3], px=29), A.row(t[3:], n[3:], px=29))
    N.sheet('8_always_or_on_change', '8  Always there, or only on a change', 'The same walk, twice.', [
        ('Always there', strip(True), ['What he loses: a quiet screen. At home, by a fire, it never goes.', 'He stops seeing it, so he can miss the end.', 'Pro: he can check it at any moment.']),
        ('On a change, and with the life bar  (my pick)', strip(False), ['It shows 3 seconds when a part turns on or off.', 'It shows for the last 10 seconds of the meal.', 'It stays while the life bar is up: hurt or getting cold.', 'What he loses: warm and unhurt, he cannot check the meal.', 'So opening the item bar shows it too.'])], [])


def p9():
    st = ('hot', .55)
    s = S(st)
    cut = (0, 472, 1080, 608)

    def v(l, how, worn=True):
        return A.crop(l_sign(lifeup(world(l, 'low', worn, st if how else None, how)), 40, 1002, s, l), *cut)
    two = lambda how: A.stack(A.row([v('dark', how)], ['dark night']), A.row([v('day', how)], ['white snow']))
    N.sheet('9_with_the_body_lights', '9  With the lights on his body', 'True size. The meal is about half gone.', [
        ('The sign takes the meal  (my pick)', two(None), ['Left on his body: heater ring and ammo.', 'Con: the meal is no longer on him. He looks at a corner to see it.']),
        ('Both: the hood line and the sign', two('hood'), ['Con: the same thing twice. The two must always agree.', 'Con: the hood line is one more light on him.', 'Pro: he sees the meal without looking away from the walk.'])], [])


def p10():
    f = lambda l, pose, s, worn, bar=True, a=1: l_sign(lifeup(world(l, pose, worn), bar, .9, .5), 40, 1002 if bar else 1040, s, l) if a else lifeup(world(l, pose, worn), bar)
    one = lambda im, n: A.row([im], [n])
    N.sheet('10_my_pick_in_play', '10  My pick in play', 'One sign in the corner. It comes and goes with the life bar.', [
        ('First night, no heater', A.stack(one(f('fire', 'low', S(('hot', 1), True), False, False), 'eats at the fire: pot fills, fire lit'),
                                           one(f('dark', 'low', S(('hot', .5)), False), 'walking away, getting cold: fire dark, pot sinking')), []),
        ('With the heater', A.stack(one(world('day', 'low', True), 'warm and unhurt: nothing on the screen'),
                                    one(f('fog', 'aim', S(('cold', .6), False, True), True), 'cold meal, under a roof')), []),
        ('The end of the meal', A.row([A.crop(f('dark', 'low', S(('hot', .08)), True), *CUT), A.crop(f('dark', 'low', S(None), True), *CUT)], ['last 10 seconds', 'gone']),
         ['The last bit flickers. Then the pot goes dark, he shudders, and there is one sound.', 'With all parts dark, the sign goes away.'])], [])


ALL = {'1': p1, '2': p2, '3': p3, '4': p4, '5': p5, '6': p6, '7': p7, '8': p8, '9': p9, 'x': p10}
if __name__ == '__main__':
    for k in sys.argv[1] if len(sys.argv) > 1 else ALL:
        ALL[k]()
