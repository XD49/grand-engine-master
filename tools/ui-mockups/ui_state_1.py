"""UI-STATE-1: the plain state row (square, glyph, countdown) and the list in the inventory. Pictures only.
   python ui_state_1.py [12]   -> reports/ui/ui-state-1/"""
import os, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageChops, ImageOps
import ui_night_1 as N, ui_ammo_2 as A, ui_fed_1 as F, ui_body_1 as B
from ui_body_1 import OR, PALE, BG, W
OUT = os.path.join(N.ROOT, 'reports/ui/ui-state-1')
os.makedirs(OUT, exist_ok=True)
N.OUT = OUT
B612 = os.path.join(N.ROOT, 'reports/ui/ui-ammo-2/_fonts/B612-Bold.ttf')
LIGHTS = F.LIGHTS
SS = 4
DARK = (10, 11, 13)
DIMMED = {'fire': .95, 'dark': .8, 'day': 1.0, 'fog': 1.0}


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


def bowl():
    return np.vstack([[(10, 52), (90, 52)], bez((90, 52), (90, 78), (80, 95), (64, 95)), bez((36, 95), (20, 95), (10, 78), (10, 52))])


def fed_hot():
    o = [bowl()]
    for x in (28, 50, 72):                       # three lines of steam
        c = np.vstack([bez((x, 42), (x - 12, 32), (x + 12, 20), (x, 6))])
        o.append(np.vstack([c - (4.5, 0), (c + (4.5, 0))[::-1]]))
    return o, []


def fed_cold():
    o = [bowl()]
    for a in (30, 90, 150):                      # a snowflake
        u = np.array([np.cos(np.radians(a)), np.sin(np.radians(a))])
        v = np.array([-u[1], u[0]])
        c = np.array([50, 22.0])
        o.append(np.array([c + u * 22 + v * 3.6, c + u * 22 - v * 3.6, c - u * 22 - v * 3.6, c - u * 22 + v * 3.6]))
    return o, []


SH = dict(fed_hot=fed_hot(), fed_cold=fed_cold(), flame=flame(), pot=pot(), roof=roof(), drop=drop(), wind=wind(), tube=tube())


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


# ---------------------------------------------------------------- the row. All numbers are px at 1920 x 1080
X0, Y0, SQ, PITCH = 40, 912, 64, 76       # first square: left, top, size; square to square
TIME_Y, TIME_PX, GLYPH = 993, 22, 46      # middle of the countdown, its size; glyph size
WHITE = (228, 234, 240)
SOFT = (176, 186, 197)
#        name, glyph, colour, seconds left (None = no countdown), its full time, what it does
HOT = ('Fed hot', 'fed_hot', OR, 72, 90, '+4 degrees, stamina and health return faster')
COLD = ('Fed cold', 'fed_cold', PALE, 31, 45, 'Stamina and health return faster, no warmth')
HEAT = ('Heated', 'flame', OR, None, 0, 'A fire warms you. Warmer heals faster')
ROOF = ('Sheltered', 'roof', PALE, None, 0, 'Less wind, so you lose warmth slower')
INJ = ('Injector', 'tube', PALE, 9, 15, 'Wait before you use the next one')
clock = lambda s: f'{s // 60}:{s % 60:02d}'


def label(im, x, cy, s, px, light, z=1.0, edge=2, anchor='m', col=WHITE):
    f = ImageFont.truetype(B612, int(px * z * SS))
    w, h = int(f.getlength(s) / SS) + 12, int(px * z * 1.6)
    m = Image.new('L', (w * SS, h * SS))
    ImageDraw.Draw(m).text((w * SS / 2, h * SS / 2), s, font=f, fill=255, anchor='mm')
    X = {'m': x - w / 2, 'l': x - 6, 'r': x - w + 6}[anchor]
    ink(im, m.resize((w, h), Image.LANCZOS), (X, cy - h / 2), col, 1, light, edge=edge)


def square(im, X, Y, t, light, z=1.0, sink=False):
    q = int(SQ * z)
    plate(im, X, Y, q, q, 1, 4, .86)
    if sink:
        h, w = max(2, int((q - 8 * z) * (t[3] / t[4] if t[3] else 1))), int(q - 8 * z)
        im.paste(tuple(int(v * .42 * DIMMED[light]) for v in t[2]), (int(X + 4 * z), int(Y + q - 4 * z - h), int(X + 4 * z + w), int(Y + q - 4 * z)))
    o = (SQ - GLYPH) / 2 * z
    ink(im, shape(t[1], GLYPH * z, q, q, o, o), (X, Y), t[2], 1, light)


def tiles(im, ts, light, x=X0, y=Y0, z=1.0, numbers=True, sink=False):
    for i, t in enumerate(ts):
        X, Y = int(x + i * PITCH * z), int(y)
        square(im, X, Y, t, light, z, sink)
        if numbers and t[3]:
            label(im, X + SQ * z / 2, Y + (TIME_Y - Y0) * z, clock(t[3]), TIME_PX, light, z)
    return im


def body(light, pose, worn=False):
    """the scene with him in it. Nothing lit on him but the heater ring"""
    k = (light, pose, PALE, 'left' if worn and pose == 'climb' else 'across')
    if k not in B._c:
        if pose == 'climb':
            keep = A.line, F.glow, F.climb_still
            A.line, F.glow = (lambda *a, **q: None), (lambda im, *a, **q: im)
            if worn:
                nr = B.no_rifle()
                F.climb_still = lambda: nr
            im = F.climb(light)
            A.line, F.glow, F.climb_still = keep
        else:
            im = A.scene(light, pose, 0, None)
        B._c[k] = im
    return B.full(light, pose, None, None, ammo=PALE, inj=False, worn=worn)


def frame(light, ts, worn=False, bar=True, life=.8, cold=.55, pose='low', **k):
    im = body(light, pose, worn)
    if bar:
        im = N.lifebar(im, 40, 1016, life=life, cold=cold)
    return tiles(im, ts, light, **k)


CUT = (0, 800, 535, 280)
GREY = (38, 42, 48)


def four(ts, **k):
    t = [A.crop(frame(l, ts, **k), *CUT) for l, _ in LIGHTS]
    n = [n for _, n in LIGHTS]
    return A.stack(A.row(t[:2], n[:2]), A.row(t[2:], n[2:]))


def spec():
    """the measures, at twice the size"""
    z, ox, oy = 2, 150, 70
    im = Image.new('RGB', (W, 400), GREY)
    im = N.glow(im, lambda d: d.rectangle([ox, oy + 208, ox + 716, oy + 256], fill=(16, 17, 20, 255), outline=(70, 74, 82, 255)))
    tiles(im, [HOT, HEAT, ROOF], 'fog', ox, oy, z)
    d = ImageDraw.Draw(im)
    f, c = N.F(26, False), (120, 200, 210)

    def h(x0, x1, y, t):
        d.line([(x0, y), (x1, y)], fill=c, width=2)
        for x in (x0, x1):
            d.line([(x, y - 7), (x, y + 7)], fill=c, width=2)
        d.text(((x0 + x1) / 2, y - 18), t, font=f, fill=c, anchor='mm')
    h(ox, ox + 128, oy - 22, '64')
    h(ox + 152, ox + 304, oy - 22, '76')
    d.line([(ox - 24, oy), (ox - 24, oy + 128)], fill=c, width=2)
    for y in (oy, oy + 128):
        d.line([(ox - 31, y), (ox - 17, y)], fill=c, width=2)
    d.text((ox - 38, oy + 64), '64', font=f, fill=c, anchor='rm')
    d.text((ox - 38, oy + 162), 'time 22', font=f, fill=c, anchor='rm')
    d.text((ox + 20, oy + 232), 'life bar, 40 from the left, top at 1016', font=f, fill=c, anchor='lm')
    d.text((ox, oy + 295), 'first square: 40 from the left, top at 912', font=f, fill=c, anchor='lm')
    return im


def pair(ts, w=535):
    im = Image.new('RGB', (w, 190), GREY)
    n = len(ts)
    for i, t in enumerate(ts):
        square(im, int(w / 2 + (i - n / 2) * 150 + 11), 31, t, 'fog', 2)
    return im


def p1():
    ts = [HOT, HEAT, ROOF]
    g = pair([HOT, COLD, HEAT, ROOF], W)
    N.sheet('1_state_row_v1', 'State row, version 1', 'A square, a glyph, and a countdown where there is a time.', [
        ('True size, all three at once', four(ts), []),
        ('The four glyphs, twice the size', A.stack(A.row([g], ['fed hot, fed cold, heated, sheltered']), A.row([ImageOps.grayscale(g).convert('RGB')], ['the same with no colour'])),
         ['Hot has steam. Cold has a snowflake.', 'So the two differ by shape, not only by colour.']),
        ('Hot and cold at true size', A.row([A.crop(frame(l, [t]), *CUT) for l, t in (('dark', HOT), ('dark', COLD))], ['fed hot', 'fed cold']), []),
        ('The whole screen', A.stack(A.row([frame('dark', [COLD, ROOF], worn=True)], ['dark night, cold meal, as if under a roof']), A.row([frame('day', [HOT], bar=False)], ['white snow, warm and unhurt: only the meal'])), []),
        ('Sizes, in px at 1080p', spec(), []),
        ('Later: numbers off', A.row([A.crop(frame(l, ts, numbers=False, sink=True), *CUT) for l in ('dark', 'day')], ['dark night', 'white snow']), ['One switch. The colour sinks instead.']),
        ('Cons', B.NO(), CONS1)], [])


CONS1 = ['He must learn four glyphs. The names are in the inventory.', 'The snowflake can read as "you are cold".', 'It still looks like Valheim. That is the choice for now.']

# ---------------------------------------------------------------- the inventory, open. Place from C4 v02, counts from the 12-16 rule
SL, SP = 60, 66                           # slot, slot to slot
GX = 960 - (SP * 10 - 6) // 2             # left of the grid
PY = 380                                  # top of the plates
LX, LW, ROWH = 40, GX - 16 - 12 - 40, 88  # the list: left, width, one state


def item(im, x, y, it, n, light):
    k = SL / 81

    def ic(d):
        c = (190, 200, 210, 255)
        P = lambda *q: [(x + a * k, y + b * k) for a, b in q]
        L = lambda a, b, w: d.line(P(a, b), fill=c, width=w)
        if it == 'axe':
            L((24, 62), (54, 24), 5)
            d.polygon(P((42, 20), (64, 26), (60, 46), (50, 34)), fill=c)
        if it == 'match':
            d.rectangle(P((20, 34), (60, 58)), outline=c, width=3)
            L((30, 30), (52, 20), 3)
        if it == 'tin':
            d.rectangle(P((25, 26), (57, 60)), outline=c, width=3)
            d.ellipse(P((25, 19), (57, 33)), outline=c, width=3)
        if it == 'stick':
            for o in (0, 12, 24):
                L((18 + o, 58), (38 + o, 22), 4)
        if it == 'flare':
            d.rectangle(P((35, 32), (46, 64)), fill=c)
            for q in ((40, 12), (28, 18), (52, 18)):
                L((40, 28), q, 3)
    plate(im, x, y, SL, SL, 1, 3, .86)
    if it:
        im = N.glow(im, ic) if it != 'tube' else im
        if it == 'tube':
            ink(im, shape('tube', 40, SL, SL, 10, 8), (x, y), (190, 200, 210), 1, 'day')
        if n > 1:
            label(im, x + SL - 5, y + SL - 12, str(n), 17, 'day', anchor='r')
    return im


def states(im, ts, x=LX, y=PY, w=LW):
    """one plate that grows with the number of states"""
    plate(im, x, y, w, ROWH * len(ts), 1, 5, .8)
    for i, t in enumerate(ts):
        Y = y + 12 + i * ROWH
        square(im, x + 12, Y, t, 'day')
        label(im, x + 90, Y + 17, t[0], 24, 'day', anchor='l')
        if t[3]:
            label(im, x + w - 16, Y + 17, clock(t[3]), 24, 'day', anchor='r')
        label(im, x + 90, Y + 47, t[5], 20, 'day', anchor='l', col=SOFT)
    return im


PACK = ['stick', 'tin', 'match', 'flare', 'tube'] + [None] * 15
CNT = [14, 2, 1, 3, 2]
BAR = ['axe', 'stick', 'tin', 'match', 'flare'] + [None] * 5
BCNT = [1, 6, 1, 1, 1]


def opened(light, ts, worn=False):
    im = body(light, 'low', worn)
    im = Image.blend(im, Image.new('RGB', im.size, (8, 9, 11)), .55)
    im = N.lifebar(im, 40, 1016, life=.8, cold=.55)
    plate(im, GX - 16, PY, SP * 10 - 6 + 32, 56 + SP * 2 + 10, 1, 5, .8)
    label(im, GX, PY + 30, 'Pack', 24, 'day', anchor='l')
    for i in range(20):
        im = item(im, GX + i % 10 * SP, PY + 56 + i // 10 * SP, PACK[i], (CNT + [0] * 20)[i], light)
    for i in range(10):
        im = item(im, GX + i * SP, 950, BAR[i], (BCNT + [0] * 10)[i], light)
    import ui_hud_1 as H
    im = H.injector(im, 'day', 2, 9)
    im = H.gun(im, 'day', 'rifle', 32, 3)
    return states(im, ts) if ts else im


def p2():
    a = opened('day', [HOT, HEAT, ROOF])
    b = opened('dark', [COLD, ROOF], True)
    all5 = Image.new('RGB', (W, 24 + ROWH * 4 + 28), GREY)
    states(all5, [HOT, COLD, HEAT, ROOF], (W - LW) // 2, 20)
    N.sheet('2_inventory_detail', 'With the inventory open', 'A list says what each square means. It sits left of the pack.', [
        ('The whole screen', A.stack(A.row([a], ['white snow, three states']), A.row([b], ['dark night, two states'])), []),
        ('True size', A.row([A.crop(a, 0, 340, W, 460)], ['']), []),
        ('All four lines, true size', all5, ['Hot and cold never show together. Here they are side by side to compare.', 'The degrees come from the meal: a ration bar says +2.']),
        ('What it does', B.NO(), ['The small row hides while the list is up.', 'The pack never moves, with or without states.', 'No state: no list.', 'The injector is not a state any more. Its square stays bottom right.']),
        ('Cons', B.NO(), CONS2)], [])


CONS2 = ['"Faster" does not say how much.', 'Up to three lines is a lot of text at once.', 'It takes the whole left side. Clothes and pack gear must go on the right.', 'On a phone the small line is hard to read.']


def glyphs():
    """white on clear, 256 x 256 = the whole 64 px square, so each lies straight on its square"""
    for g in ('fed_hot', 'fed_cold', 'flame', 'roof'):
        im = Image.new('RGBA', (256, 256), (255, 255, 255, 0))
        im.putalpha(shape(g, GLYPH * 4, 256, 256, 36, 36))
        im.save(os.path.join(N.ROOT, f'reports/ui/ui-state-1/glyph_{g}.png'))


if __name__ == '__main__':
    glyphs()
    for k in sys.argv[1] if len(sys.argv) > 1 else '12':
        dict(zip('12', (p1, p2)))[k]()
