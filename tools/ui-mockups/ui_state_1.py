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


def body(light, pose, worn=True, warm=1.0):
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
    return B.full(light, pose, None, None, ammo=PALE, inj=False, worn=worn, warm=warm)


def frame(light, ts, bar=True, life=.8, cold=.55, pose='low', **k):
    im = itembar(body(light, pose, True, cold if bar else 1.0))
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
        ('Cons', B.NO(), CONS1),
        ('True size, all three at once', four(ts), []),
        ('The four glyphs, twice the size', A.stack(A.row([g], ['fed hot, fed cold, heated, sheltered']), A.row([ImageOps.grayscale(g).convert('RGB')], ['the same with no colour'])),
         ['Hot has steam. Cold has a snowflake.', 'So the two differ by shape, not only by colour.']),
        ('Hot and cold at true size', A.row([A.crop(frame(l, [t]), *CUT) for l, t in (('dark', HOT), ('dark', COLD))], ['fed hot', 'fed cold']), []),
        ('The whole screen', A.stack(A.row([frame('dark', [COLD, ROOF])], ['dark night, cold meal, as if under a roof']), A.row([frame('day', [HOT], bar=False)], ['white snow, warm and unhurt: only the meal'])), []),
        ('Sizes, in px at 1080p', spec(), []),
        ('Later: numbers off', A.row([A.crop(frame(l, ts, numbers=False, sink=True), *CUT) for l in ('dark', 'day')], ['dark night', 'white snow']), ['One switch. The colour sinks instead.'])], [])


CONS1 = ['He must learn four glyphs. The names are in the inventory.', 'The snowflake can read as "you are cold".', 'It still looks like Valheim. That is the choice for now.']

# ---------------------------------------------------------------- the inventory as built: LoopInventory.cs at bf2bfdd03
# its sizes are for 1280 x 720, so x 1.5 here: place 46 -> 69, gap 4 -> 6, bar 64 -> 96 from the bottom
SL, SP = 69, 75
BARX, BARY = 960 - (SP * 10 - 6) // 2, 1080 - 96 - 69      # 588, 915
PW, PH = SP * 5 - 6 + 24, 354                             # the pack plate: 5 wide, 4 high
PX, PY = 960 - (PW + 1) // 2, 1080 - 210 - 354            # 763, 516
LX, LW, ROWH = 40, 565, 88                                # the list: left, width, one state
g = lambda v: (int(v * 255),) * 3
BAR = [('axe', 1, .6), ('match', 12), ('stick', 24), ('kindling', 20)] + [None] * 6
PACK = [('stick', 50), ('kindling', 7), ('flake', 3), ('cobble', 5)] + [None] * 16


def fill(im, x, y, w, h, c, a):
    im.paste(Image.blend(im.crop((x, y, x + w, y + h)), Image.new('RGB', (w, h), c), a), (x, y))


def words(im, x, y, s, px, anchor='mm', c=(242, 242, 242)):
    d = ImageDraw.Draw(im)
    d.text((x + 1, y + 1), s, font=N.F(px, False), fill=(0, 0, 0), anchor=anchor, align='center')
    d.text((x, y), s, font=N.F(px, False), fill=c, anchor=anchor, align='center')


def place(im, x, y, it, key='', light='day', skin=False):
    if skin:
        plate(im, x, y, SL, SL, 1, 4, .86)
    else:
        fill(im, x, y, SL, SL, g(.3), .9)
    if key:
        words(im, x + 5, y + 2, key, 15, 'la')
    if it:
        words(im, x + SL // 2, y + SL // 2, f'{it[0]}\n{it[1]}', 19)
        if len(it) > 2:
            fill(im, x + 6, y + SL - 9, SL - 12, 4, g(.08), .9)
            fill(im, x + 6, y + SL - 9, int((SL - 12) * it[2]), 4, g(.85), .95)


def itembar(im, skin=False):
    """the ten places. In the game they are always there"""
    for i, it in enumerate(BAR):
        place(im, BARX + i * SP, BARY, it, str((i + 1) % 10), skin=skin)
    return im


def packgrid(im, skin=False):
    if skin:
        plate(im, PX, PY, PW, PH, 1, 5, .8)
        plate(im, 1179, 687, 405, 183, 1, 5, .8)
    else:
        fill(im, PX, PY, PW, PH, g(.12), .85)
        fill(im, 1179, 687, 405, 183, g(.12), .85)
    words(im, 960, PY + 18, 'pack   (Tab closes; click two places to swap)', 18)
    for i, it in enumerate(PACK):
        place(im, PX + 12 + i % 5 * SP, PY + 42 + i // 5 * SP, it, skin=skin)
    words(im, 1381, 705, 'by hand   (click to make)', 19)
    for i, t in enumerate(('AXE', 'BENCH')):
        if skin:
            plate(im, 1191, 729 + i * 69, 381, 63, 1, 4, .86)
        else:
            fill(im, 1191, 729 + i * 69, 381, 63, g(.26), .9)
        words(im, 1203, 760 + i * 69, t, 18, 'lm', g(.62))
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


def opened(light, ts, skin=False):
    import ui_hud_1 as H
    im = body(light, 'low', True, .55)
    im = N.lifebar(im, 40, 1016, life=.8, cold=.55)
    H.heal(im, light, True)
    packgrid(itembar(im, skin), skin)
    H.injector(im, light, 1, 9)
    H.gun(im, light, 'rifle', 32, 3)
    return states(im, ts) if ts else im


def places():
    """where the list goes, half size"""
    im = opened('day', [HOT, HEAT, ROOF])
    im = Image.blend(im, Image.new('RGB', im.size, GREY), .35)
    d = ImageDraw.Draw(im)
    f, c = N.F(44, False), (20, 90, 105)
    d.rectangle([LX, PY, PX - 1, 870], outline=c, width=4)
    for x0, x1, y, t in ((LX, LX + LW, 470, '565'), (LX + LW, PX, 470, '158')):
        d.line([(x0, y), (x1, y)], fill=c, width=4)
        for x in (x0, x1):
            d.line([(x, y - 14), (x, y + 14)], fill=c, width=4)
        d.text(((x0 + x1) / 2, y - 34), t, font=f, fill=c, anchor='mm')
    d.text((LX + 330, 828), 'free: 723 x 354', font=f, fill=c, anchor='mm')
    return im


def p2():
    a = opened('day', [HOT, HEAT, ROOF])
    b = opened('dark', [COLD, ROOF])
    all5 = Image.new('RGB', (W, 24 + ROWH * 4 + 28), GREY)
    states(all5, [HOT, COLD, HEAT, ROOF], (W - LW) // 2, 20)
    N.sheet('2_inventory_detail', 'With the inventory open', 'The pack as it is built, and a list that says what each square means.', [
        ('Cons', B.NO(), CONS2),
        ('The whole screen', A.stack(A.row([a], ['white snow, three states']), A.row([b], ['dark night, two states'])), []),
        ('True size', A.row([A.crop(a, 0, 480, W, 420)], ['']), []),
        ('Where the list goes', A.row([places()], ['px at 1080p']), ['Its top is level with the top of the pack.']),
        ('All four lines, true size', all5, ['Hot and cold never show together. Here they are side by side to compare.', 'The degrees come from the meal: a ration bar says +2.']),
        ('What it does', B.NO(), ['Tab opens the pack and the list together.', 'The small row hides while the list is up.', 'No state: no list.']),
        ('Later: the pack in the same colours', A.row([opened('day', [HOT, HEAT, ROOF], True)], ['only the colours change']), [])], [])


CONS2 = ['The pack is light grey and the list is dark. They do not match yet.', '"Faster" does not say how much.', 'Up to three lines is a lot of text at once.', 'On a phone the small line is hard to read.']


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
