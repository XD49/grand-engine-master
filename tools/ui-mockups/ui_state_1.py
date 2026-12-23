"""UI-STATE-1: the plain state row (square, glyph, name, countdown). Pictures only.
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


# ---------------------------------------------------------------- the row. All numbers are px at 1920 x 1080
X0, Y0, SQ, PITCH = 40, 888, 64, 112      # first square: left, top, size; square to square
NAME_Y, TIME_Y = 966, 991                 # middle of the text lines
NAME_PX, TIME_PX, GLYPH = 20, 22, 44
WHITE = (228, 234, 240)
#        name, glyph, colour, seconds left (None = no countdown), its full time, glyph's nudge down
HOT = ('Fed hot', 'pot', OR, 72, 90, -6)
COLD = ('Fed cold', 'pot', PALE, 31, 45, -6)
HEAT = ('Heated', 'flame', OR, None, 0, 0)
ROOF = ('Sheltered', 'roof', PALE, None, 0, 0)
INJ = ('Injector', 'tube', PALE, 9, 15, 0)
clock = lambda s: f'{s // 60}:{s % 60:02d}'


def label(im, cx, cy, s, px, light, z=1.0, edge=2):
    f = ImageFont.truetype(B612, int(px * z * SS))
    w, h = int(f.getlength(s) / SS) + 12, int(px * z * 1.6)
    m = Image.new('L', (w * SS, h * SS))
    ImageDraw.Draw(m).text((w * SS / 2, h * SS / 2), s, font=f, fill=255, anchor='mm')
    ink(im, m.resize((w, h), Image.LANCZOS), (cx - w / 2, cy - h / 2), WHITE, 1, light, edge=edge)


def tiles(im, ts, light, x=X0, y=Y0, z=1.0, names=True, numbers=True, sink=False):
    q = int(SQ * z)
    for i, (n, g, c, t, full, dy) in enumerate(ts):
        X, Y = int(x + i * PITCH * z), int(y)
        plate(im, X, Y, q, q, 1, 4, .86)
        if sink:
            h = max(2, int((q - 8 * z) * (t / full if t else 1)))
            w = int(q - 8 * z)
            im.paste(tuple(int(v * .42 * DIMMED[light]) for v in c), (int(X + 4 * z), int(Y + q - 4 * z - h), int(X + 4 * z + w), int(Y + q - 4 * z)))
        ink(im, shape(g, GLYPH * z, q, q, 10 * z, (10 + dy) * z), (X, Y), c, 1, light)
        if names:
            label(im, X + q / 2, Y + (NAME_Y - Y0) * z, n, NAME_PX, light, z)
        if numbers and t:
            label(im, X + q / 2, Y + (TIME_Y - Y0) * z, clock(t), TIME_PX, light, z)
    return im


def frame(light, ts, worn=False, bar=True, life=.8, cold=.55, pose='low', **k):
    im = B.full(light, pose, None, None, ammo=PALE, inj='dark', worn=worn)
    if bar:
        im = N.lifebar(im, 40, 1016, life=life, cold=cold)
    return tiles(im, ts, light, **k)


CUT = (0, 800, 535, 280)


def four(ts, **k):
    t = [A.crop(frame(l, ts, **k), *CUT) for l, _ in LIGHTS]
    n = [n for _, n in LIGHTS]
    return A.stack(A.row(t[:2], n[:2]), A.row(t[2:], n[2:]))


def spec():
    """the measures, at twice the size"""
    z, ox, oy = 2, 150, 70
    im = Image.new('RGB', (W, 470), (38, 42, 48))
    im = N.glow(im, lambda d: d.rectangle([ox, oy + 256, W, oy + 256 + 48], fill=(16, 17, 20, 255), outline=(70, 74, 82, 255)))
    tiles(im, [HOT, HEAT, ROOF, INJ], 'fog', ox, oy, z)
    d = ImageDraw.Draw(im)
    f, c = N.F(26, False), (120, 200, 210)

    def h(x0, x1, y, t):
        d.line([(x0, y), (x1, y)], fill=c, width=2)
        for x in (x0, x1):
            d.line([(x, y - 7), (x, y + 7)], fill=c, width=2)
        d.text(((x0 + x1) / 2, y - 18), t, font=f, fill=c, anchor='mm')

    def v(y0, y1, x, t):
        d.line([(x, y0), (x, y1)], fill=c, width=2)
        for y in (y0, y1):
            d.line([(x - 7, y), (x + 7, y)], fill=c, width=2)
        d.text((x - 14, (y0 + y1) / 2), t, font=f, fill=c, anchor='rm')
    h(ox, ox + 128, oy - 22, '64')
    h(ox + 224, ox + 448, oy - 22, '112')
    v(oy, oy + 128, ox - 24, '64')
    d.text((ox - 38, oy + 156), 'name 20', font=f, fill=c, anchor='rm')
    d.text((ox - 38, oy + 206), 'time 22', font=f, fill=c, anchor='rm')
    d.text((ox + 20, oy + 280), 'life bar, 40 from the left, top at 1016', font=f, fill=c, anchor='lm')
    d.text((ox, oy + 345), 'first square: 40 from the left, top at 888', font=f, fill=c, anchor='lm')
    return im


def p1():
    ts = [HOT, HEAT, ROOF, INJ]
    N.sheet('1_state_row_v1', 'State row, version 1', 'A square, a glyph, a name, and a countdown where there is a time.', [
        ('True size, all four at once', four(ts), []),
        ('The whole screen', A.stack(A.row([frame('dark', [COLD, ROOF], worn=True)], ['dark night, cold meal, as if under a roof']), A.row([frame('day', [HOT], bar=False)], ['white snow, warm and unhurt: only the meal'])), []),
        ('Sizes, in px at 1080p', spec(), []),
        ('Order, left to right', A.row([A.crop(tiles(Image.new('RGB', (535, 170), (38, 42, 48)), t, 'fog', 40, 24), 0, 0, 535, 170) for t in ([HOT, HEAT, ROOF, INJ], [ROOF, INJ])], ['Fed, Heated, Sheltered, Injector', 'one ends: the rest close up']),
         ['Hot and cold share one place. He has one meal at a time.', 'The injector is last. It is short, so nothing moves when it goes.']),
        ('Cons', B.NO(), ['It looks like Valheim. That is the choice for now.', 'Four names is a lot of words for our screen.', 'Names are the longest part, and need translating.', 'On a phone the names are hard to read.'])], [])


def p2():
    ts = [HOT, HEAT, ROOF, INJ]
    c = lambda l, **k: A.crop(frame(l, ts, **k), *CUT)
    two = lambda **k: A.row([c('dark', **k), c('day', **k)], ['dark night', 'white snow'])
    N.sheet('2_later_less_familiar', 'Later: less like Valheim', 'The same row with things switched off. Nothing is redrawn.', [
        ('Numbers off: the colour sinks', two(numbers=False, sink=True), ['Con: he sees about how much, not how many seconds.']),
        ('Names off too', two(numbers=False, names=False, sink=True), ['Con: he must know the glyphs by then.', 'So names could show only the first few times.'])], [])


def glyphs():
    """white on clear, 256 x 256 = the whole 64 px square, so each lies straight on its square"""
    for g, dy in (('pot', -6), ('flame', 0), ('roof', 0), ('tube', 0)):
        im = Image.new('RGBA', (256, 256), (255, 255, 255, 0))
        im.putalpha(shape(g, GLYPH * 4, 256, 256, 40, (10 + dy) * 4))
        im.save(os.path.join(N.ROOT, f'reports/ui/ui-state-1/glyph_{g}.png'))


if __name__ == '__main__':
    glyphs()
    for k in sys.argv[1] if len(sys.argv) > 1 else '12':
        dict(zip('12', (p1, p2)))[k]()
