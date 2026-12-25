"""UI-KIT-1: the build menu for the one building system, and the test panel behind F12. Pictures only.
   blender -b --factory-startup -P ui_kit_1_render.py -- <_stills>, then python ui_kit_1.py   -> reports/ui/ui-kit-1/"""
import ui_craft_1 as C
from ui_craft_1 import *
import ui_build_cost_1 as BC

OUT = out('ui-kit-1')
S = OUT + '/_stills/'
Z = dict(steel='Bolted_', pour='Poured_')
NAMES = ['Wall', 'Window', 'Low wall', 'Doorway', 'Post', 'Floor', 'Roof', 'Stair', 'Ammo box', 'Stone slab']
SETS = dict(
    wood=['Wood_wall', None, None, None, None, 'Wood_floor', None, 'Wood_stair', 'Wood_box', 'Wood_slab'],
    steel=['Bolted_Wall_1x2', 'Bolted_Window_1x2', 'Bolted_Low_Wall_1x1', 'Bolted_Doorway_1x2', 'Bolted_Post_1x2', 'Bolted_Floor_1x1', 'Bolted_Roof_1x1', 'Bolted_Stair_1x1', 'Wood_box', 'Wood_slab'],
    pour=['Poured_Wall_Plain_1x3', None, 'Poured_Block_2x1', 'Poured_Doorway_4x4', 'Poured_Pier_1x4', 'Poured_Floor_Plain_2x2', 'Poured_Roof_2x2', 'Poured_Ramp_2x2', 'Wood_box', 'Wood_slab'])
MATS = [('wood', 'Wood'), ('steel', 'Bolted steel'), ('pour', 'Concrete')]
BX, BY = 588, 1011                                                # the first slot of the item bar on the still


def world(solid=None, ghost=None, ok=True):
    """the still, with pieces laid in with their shadow, and the ghost: the game's green, or the approved grey hatch"""
    a = np.asarray(Image.open(C.S + 'world_day.png').convert('RGB'), float)
    b = a.copy()
    g = lambda n, t: np.asarray(Image.open(f'{S}{n}_{t}.png').convert('RGB'), float)
    if solid:
        o = np.asarray(Image.open(f'{S}{solid}_obj.png'), float)
        m = o[..., 3:] / 255
        sh = ND.gaussian_filter((g(solid, 'with').mean(-1) / g(solid, 'without').mean(-1).clip(1)).clip(.3, 1), 2)
        sh = np.where(m[..., 0] > .5, 1, sh)[..., None]
        z = np.asarray(Image.open(f'{S}{solid}_z.png'), float)[..., None] / 65535 * 100
        k = np.exp(-(z / 60) ** 2 * 1.6)
        b = b * (.25 + .75 * sh) * (1 - m) + (o[..., :3] * .8 * k + np.array([178, 180, 183.]) * (1 - k)) * m
    if ghost:
        o = np.asarray(Image.open(f'{S}{ghost}_obj.png'), float)
        m = o[..., 3] / 255
        l = o[..., :3].mean(-1, keepdims=True)
        l = l / max(l[m > .5].mean(), 1)                          # the form stays readable through the colour
        yy, xx = np.mgrid[0:1080, 0:1920]
        if ok:
            c, h = np.array((120, 168, 128.)) * l.clip(.55, 1.35), m * .62
        else:
            c, h = np.array((72, 80, 90.)) * l.clip(.7, 1.2), m * np.where((xx + yy) % 13 < 4, .9, .42)
        b = b * (1 - h[..., None]) + c * h[..., None]
        e = (ND.binary_dilation(m > .5, iterations=2) & (m < .5))[..., None]
        b = np.where(e, np.array((150, 196, 158.)) if ok else np.array((72, 80, 90.)), b)
    for x0, y0, x1, y1 in ((0, 1002, 296, 1080), (582, 1002, 1340, 1080), (1624, 1002, 1920, 1080), (886, 0, 1100, 126)):
        b[y0:y1, x0:x1] = a[y0:y1, x0:x1]
    return Image.fromarray(b.clip(0, 255).astype('uint8'))


_i = {}


def icon(im, n, x, y, q, on=True, faint=.6):
    if (n, q) not in _i:
        a = Image.open(f'{S}icon_{n}.png').convert('RGBA')
        a = a.crop(a.getbbox())
        k = q / max(a.size)
        a = a.resize((max(1, round(a.width * k)), max(1, round(a.height * k))), LS)
        o = Image.new('RGBA', (q, q))
        o.paste(a, ((q - a.width) // 2, (q - a.height) // 2))
        a = np.asarray(o, float)
        _i[n, q] = a[..., :3], a[..., 3] / 255
    c, a = _i[n, q]
    if not on:
        c = c.mean(-1, keepdims=True) * np.array((.72, .77, .83))
    else:
        c = 255 * (c / 255) ** .85
    L.put(im, x, y, c.clip(0, 255) * A3.dim('day'), a * (1 if on else faint))


def menu(im, mat_, held, sticks=8):
    """the ten pieces stand in the ten places of the item bar while he builds; over them one strip, 48 high, with the materials"""
    a = np.asarray(im, float)
    clean_ = a[BY + 24:BY + 68, BX + ST:BX + ST + QQ].copy()      # place 1 holds his box: cover it with the bare metal of place 2
    L.put(im, BX, BY + 24, clean_, np.ones(clean_.shape[:2]))
    clean_ = a[BY + 10:BY + 24, BX + ST + 22:BX + ST + QQ].copy()
    L.put(im, BX + 22, BY + 10, clean_, np.ones(clean_.shape[:2]))
    for i, n in enumerate(SETS[mat_]):
        x = BX + i * ST
        if n:
            icon(im, n, x + 18, BY + 17, 47)
        else:
            icon(im, SETS['steel'][i], x + 18, BY + 17, 47, False)
            m = HATCH.copy()
            m[:3], m[-3:], m[:, :3], m[:, -3:], m[:24, :24] = 0, 0, 0, 0, 0
            L.put(im, x, BY, (np.zeros((QQ, QQ, 3)) + np.array((92, 101, 112)))[:1080 - BY], m[:1080 - BY])
        words(im, x + 6, BY + 13, str((i + 1) % 10), 20, 'day')
    frame_(im, BX + held * ST, BY, QQ, 1080 - BY, 'day')
    t, _, _, _, e = pieces(True)
    t = t[:e + 48].copy()
    bare(t, e, e + 240, e + 590)
    bare(t, e, e + 590, e + 744)
    y = 1006 - 48
    L.put(im, 582 - e, y - e, t[..., :3] * A3.dim('day'), t[..., 3] / 255)
    for i, (k, nm) in enumerate(MATS):
        x, on = 588 + i * 250, k == mat_
        if k == 'wood':
            U.pic(im, 'stick', x + 6, y + 5, 38, 'day', 1.0 if on else .75)
        else:
            icon(im, dict(steel='Bolted_Floor_1x1', pour='Poured_Block_2x1')[k], x + 8, y + 6, 36, on, 1)
        words(im, x + 54, y + 24, nm, 20, 'day', on)
        if k == 'wood':
            words(im, x + 232, y + 24, str(sticks), 20, 'day', on, 'r')
        if on:
            frame_(im, x, y + 2, 244, 44, 'day')
    return im


def price(im, x, y, mat_, have=8, need=3):
    if mat_ == 'wood':
        return BC.plate(im, x, y, have, need, 'day')
    A3.whole(im, 'prompt_plate', x, y, 'day')                      # no price is set: a question mark, no number of mine
    icon(im, dict(steel='Bolted_Floor_1x1', pour='Poured_Block_2x1')[mat_], x + 10, y + 5, 40)
    T.words(im, x + 112, y + 25, '?', 32, WHITE, 'day', 'm', False, name='open price')


def shot(mat_, held, have=8, ok=True):
    im = world(mat_, mat_ + '_g', ok)
    o = np.asarray(Image.open(f'{S}{mat_}_g_obj.png'))[..., 3] > 128
    ys, xs = np.nonzero(o)
    menu(im, mat_, held, have)
    price(im, int(xs.max()) + 26, int(ys.mean()) - 30, mat_, have)
    return im


KEYS = ('Keys on this picture: B on and off, 1 to 0 the piece, mouse wheel the material', 'Today only B exists, in the building test scenes: it steps through the pieces', 'In the game the ghost stands at the crosshair. Here it stands beside the fire')


def do_menu():
    im = shot('steel', 1)
    tag(im, 'The combined world has no building in it yet. The walls and', 'the green ghost are laid in by me, from Art\'s kit', 'The strip and the ten pieces are new', *KEYS, 'No price is set for steel: the plate shows "?"', y=150).save(OUT + '/1_build_menu_1080p.png')


def panel4(cells, title, sub, path, box=(0, 0, 924, 480)):
    im = Image.new('RGB', (1920, 1200), (18, 20, 24))
    d = ImageDraw.Draw(im)
    d.text((24, 10), title, font=DR.F_(28, True), fill=INKW)
    d.text((24, 46), sub, font=DR.F_(20), fill=(176, 182, 190))
    for i, (q, h_, t) in enumerate(cells):
        x, y = 24 + i % 2 * 948, 84 + i // 2 * 556
        q = q.crop(box)
        w = 924
        im.paste(q.resize((w, round(q.height * w / q.width)), LS).crop((0, 0, w, 480)) if q.height * w / q.width > 480 else q.resize((w, round(q.height * w / q.width)), LS), (x, y + 60))
        d.text((x, y + 2), h_, font=DR.F_(24, True), fill=INKW)
        d.text((x, y + 32), t, font=DR.F_(20), fill=(200, 206, 212))
    im.save(path)


def two(im):
    """the ghost and the bar of one screen, both at true size"""
    o = Image.new('RGB', (924, 480), (18, 20, 24))
    o.paste(im.crop((990, 262, 1914, 602)), (0, 0))
    o.paste(im.crop((498, 946, 1422, 1080)), (0, 346))
    return o


def do_answers():
    panel4([(two(shot('wood', 0)), '1  Wood, wall held', 'The price of the build: 3 sticks. He clicks: the piece stands, a wood knock.'),
            (two(shot('wood', 0, 1, False)), '2  Too few sticks', 'Grey hatch, 1/3 on the plate. He clicks: the refused thud, nothing is set.'),
            (two(shot('steel', 1)), '3  One notch of the wheel: bolted steel', 'The ten pictures change. A light rattle. Hatched in wood = no such piece.'),
            (two(shot('pour', 0)), '4  One notch more: concrete', 'Taller, thicker pieces. There is no window, so place 2 is hatched.')],
           'The build menu: the same ten places in every material', 'Mock-up, not the game. Real still; pieces and ghosts laid in by me. Sounds are described, not made. "?" = no price is set yet.', OUT + '/2_build_answers.png')


# ---------------------------------------------------------------- F12
def btn(im, x, y, w, s, on=False, dim=False):
    """chosen or the one to press: lighter metal and the white line; the others: dark with a thin line"""
    L.put(im, x, y, np.zeros((36, w, 3)) + np.array((82, 91, 101) if on else (14, 16, 19)), np.full((36, w), .95 if on else .8))
    frame_(im, x, y, w, 36, 'day', 1.0 if on else .3 if dim else .45, 3 if on else 1)
    T.words(im, x + w // 2, y + 18, s, 20, WHITE if not dim else (150, 156, 164), 'day', 'm', False, name=f'btn {s} {dim}')


def test(im, run=False, seed='7', hour=13., level=3, place=0, note=None):
    a, e = metal()
    a = np.hstack([a[:, :e + 200], a[:, e + 212:]])[:, ::-1]
    lo = e + 48
    q = metal()[0][:lo]
    t = np.hstack([q[:, :e + 200], q[:, e + 212:]]).copy()
    bare(t, e, e + 290, e + 436)
    row = lambda i: np.vstack([a[lo + 75 * (i % 2):lo + 75 * (i % 2) + 25], a[lo + 75 * (i % 2) + 50:lo + 75 * (i % 2) + 75]])
    last = a[lo + 375:]
    b = np.vstack([t] + [row(i) for i in range(4)] + [last[:25], last[50:]])
    y = 992 - 48 - 250
    L.put(im, -e, y - e, b[..., :3] * A3.dim('day'), b[..., 3] / 255)
    words(im, 12, y + 24, 'Test', 20, 'day')
    words(im, 432, y + 24, 'F12 closes', 20, 'day', False, 'r')
    y += 48
    R_ = lambda i: y + 50 * i
    words(im, 14, R_(0) + 24, 'Wave 4, 13 alive' if run else 'Raid', 20, 'day')
    btn(im, 312, R_(0) + 6, 120, 'Stop' if run else 'Start', True)
    words(im, 14, R_(1) + 24, 'Start level', 20, 'day', not run)
    btn(im, 312, R_(1) + 6, 36, '–', dim=run)
    T.words(im, 372, R_(1) + 24, str(level), 24, WHITE, 'day', 'm', False, name='lv')
    btn(im, 396, R_(1) + 6, 36, '+', dim=run)
    words(im, 14, R_(2) + 24, 'Enemies of', 20, 'day')
    btn(im, 172, R_(2) + 6, 84, 'Here', place == 0)
    for i in range(4):
        btn(im, 264 + 43 * i, R_(2) + 6, 39, str(i + 1), place == i + 1)
    words(im, 14, R_(3) + 24, 'Time', 20, 'day')
    x0, w = 172, 176
    L.put(im, x0, R_(3) + 21, np.zeros((6, w, 3)) + 14, np.full((6, w), .85))
    k = round(hour / 24 * (w - 10))
    L.put(im, x0 + k, R_(3) + 10, np.zeros((28, 10, 3)) + np.array((226, 233, 240)), np.full((28, 10), .95))
    words(im, 432, R_(3) + 24, f'{int(hour):02d}:{int(hour % 1 * 60):02d}', 20, 'day', True, 'r')
    words(im, 14, R_(4) + 24, 'Seed', 20, 'day')
    btn(im, 172, R_(4) + 6, 84, seed)
    btn(im, 288, R_(4) + 6, 144, 'New world')
    if note:
        words(im, 14, y - 48 - 26, note, 20, 'day')
    return y


def do_test():
    im = test_(still())
    mouse(im, 372, 772)
    tag(im, 'This panel is new. F12 in the build shows test text and test keys', 'The build has no raid levels and no enemies by place yet', 'Level, time and seed are examples', y=150, x=460).save(OUT + '/3_test_panel_1080p.png')
    a = test_(still())
    b = test_(still(), run=True)
    c = test_(still(), run=True, place=3, hour=22.5)
    c = c.copy()
    d = test_(still(), seed='9')
    d_ = d
    k = (0, 560, 940, 1049)
    P_ = [(a, '1  Before', 'He sets level and place, then clicks Start. A click sound. The panel stays open.'),
          (b, '2  The raid runs', 'Start becomes Stop. Wave and machines alive are counted. The level is locked.'),
          (c, '3  He changes place and time', 'The next wave is of place 3. The light changes at once (not drawn).'),
          (d_, '4  A new seed', 'He types it and clicks New world: it loads again. A seed the build refuses: refused sound.')]
    panel4(P_, 'The test panel: every click is answered', 'Mock-up, not the game. The panel on the real still, nothing else changed. Sounds are described, not made.', OUT + '/4_test_answers.png', k)


def test_(im, **k):
    test(im, **k)
    return im


if __name__ == '__main__':
    do_menu(), do_answers(), do_test()
