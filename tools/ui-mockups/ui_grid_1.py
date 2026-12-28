"""UI-GRID-1: one grid for the whole screen. Everything is placed from the table PIECES, nothing by eye.
   python ui_grid_1.py        -> reports/ui/ui-grid-1/: positions.json, true size screens, the sheets, and the checks
   The pack here is the old one (20 places). ui_pack_30.py puts the decided 30 places over it and writes positions.json: run that one last."""
import json
import os
import sys
import zlib
import numpy as np
from PIL import Image, ImageDraw, ImageFont
import ui_psd_1 as P                                    # brings the drawing parts and the wear
import ui_map_2 as M2
from ui_psd_1 import N, S, H, L, T, F, WN, C
from ui_state_1 import WHITE, HOT, HEAT, ROOF, shape, clock, OR
import ui_ammo_2 as A
import ui_body_1 as B

OUT = os.path.join(N.ROOT, 'reports/ui/ui-grid-1')
os.makedirs(OUT, exist_ok=True)
N.OUT = OUT
W, HT = 1920, 1080
G, Q = 6, 69                                            # the gap (and every metal rim), the slot
ST = Q + G                                              # one step, 75
ROW = {'bottom': 1005, 'second': 930, 'clock': 894}     # the only top lines on the playing screen
X5 = 588                                                # left of slot 1
RX = W - 4 * ST + G                                     # left of the right block, 1626
T.RCY = M2.Y0 = 501                                     # the map's middle
NEWLINE = {'Fed hot': '+4 degrees. You recover faster', 'Heated': 'A fire warms you. You heal faster', 'Sheltered': 'Less wind. You cool down slower'}
AMB = (198, 134, 66)

# ---------------------------------------------------------------- the table: name, left, top, width, height, anchor, who, when, note
LB, CB, RB, MID = 'left bottom', 'centre bottom', 'right bottom', 'centre'
PIECES = [
    ('item_bar', X5 - G, 1005, 10 * ST - G + 2 * G, 75, CB, 'metal', 'always', 'no lower rim: the slots end on the screen edge'),
    ('slot', X5, 1011, Q, Q, CB, 'metal', 'always', '10 of them, + 75 px each'),
    ('slot_selected', X5, 1011, Q, Q, CB, 'metal', 'over the slot in his hand', '+ 75 px for each slot'),
    ('left_block', 0, 1005, 294, 75, LB, 'metal', 'always', 'life and warmth'),
    ('life_tube', 12, 1017, 243, 21, LB, 'glass', 'always', 'clear bore. Liquid from the left, 243 px x life'),
    ('warmth_tube', 12, 1047, 243, 21, LB, 'glass', 'always', 'clear bore. Liquid from the left, 243 px x warmth. Frost from the right end up to the liquid'),
    ('healing_plate', 261, 1017, 21, 21, LB, 'metal', 'always', 'plus: lit while life is rising'),
    ('warming_plate', 261, 1047, 21, 21, LB, 'metal', 'always', 'flame: lit while warmth is rising'),
    ('right_block', RX, 1005, 294, 75, RB, 'metal', 'gun in hand', 'mirror of the left block'),
    ('gun_well', RX + 12, 1017, 132, 51, RB, 'metal', 'gun in hand', ''),
    ('rounds_glass', RX + 150, 1017, 132, 51, RB, 'glass', 'gun in hand', ''),
    ('state_tile', 0, 930, Q, Q, LB, 'metal', 'state on, pack closed', 'up to 4, + 75 px each. Well 57 x 57'),
    ('injector', W - Q, 930, Q, Q, RB, 'metal', 'always', 'well 57 x 57. No screen inside'),
    ('fed_clock', 0, 894, Q, 30, LB, 'metal', 'fed, pack closed', 'glass 6 px in from each side. Always the first tile'),
    ('injector_clock', W - Q, 894, Q, 30, RB, 'metal', 'while the injector waits', 'glass 6 px in from each side'),
    ('open_panel', X5 - G, 657, 756, 342, CB, 'metal', 'pack open', 'pack and by hand in one frame. 6 px bar at x 957. Title strip 663 to 699'),
    ('pack_slot', X5, 705, Q, Q, CB, 'metal', 'pack open', '5 across, 4 down, + 75 px each way'),
    ('hand_row', X5 + 5 * ST, 705, 369, Q, CB, 'metal', 'pack open', '4 of them, + 75 px each'),
    ('list_panel', 0, 774, 444, 225, LB, 'metal', 'pack open', 'three states. Takes the place of the tiles'),
    ('list_row', 6, 780, 432, Q, LB, 'metal', 'pack open', '3 of them, + 75 px each'),
    ('list_clock_glass', 357, 786, 75, 24, LB, 'glass', 'pack open and fed', ''),
    ('map_ring', 960 - 408, 501 - 408, 816, 816, MID, 'metal', 'on M', 'middle 960, 501. Clear glass radius 376'),
    ('climb_line', 1029, 630, 12, 144, MID, 'metal', 'while he climbs', 'slot 1032, 633, 6 x 138. Example place, beside him'),
    ('prompt_plate', 1113, 555, 171, 48, MID, 'metal', 'near a thing', 'example place: it moves with the thing. Stretch the middle for a longer word'),
    ('hold_bar', 1113, 609, 171, 15, MID, 'metal', 'while he holds the key', 'slot 6 px in, 3 px high'),
]
BOX = {p[0]: p[1:5] for p in PIECES}
TEXT = [                                                # name, x, middle y, side, px
    ('rounds', RX + 276, 1042.5, 'right', 60, 'red at 10 or less'), ('spare magazines', RX + 138, 1055, 'right', 20, 'same as an item count'),
    ('item count', X5 + Q - 6, 1067, 'right', 20, '+ 75 px each'), ('injector count', W - 12, 980, 'right', 20, 'same as an item count'),
    ('key number', X5 + 7, 1024, 'left', 16, '+ 75 px each'), ('fed clock', 34.5, 909, 'middle', 20, ''), ('injector clock', W - 34.5, 909, 'middle', 20, ''),
    ('pack title', X5 + 6, 681, 'left', 20, ''), ('by hand title', X5 + 5 * ST + 6, 681, 'left', 20, ''), ('by hand word', X5 + 5 * ST + 75, 739.5, 'left', 24, '+ 75 px each'),
    ('state name', 81, 799, 'left', 24, '+ 75 px each'), ('state line', 81, 830, 'left', 20, '+ 75 px each'), ('list clock', 394.5, 798, 'middle', 20, ''),
    ('prompt key', 1137, 579, 'middle', 20, ''), ('prompt word', 1161, 579, 'left', 24, '')]
TX = {t[0]: t[1:5] for t in TEXT}


# ---------------------------------------------------------------- drawing
_worn = {}


def mine(im, name, fn, x, y, w, h, light):
    """one of my own parts, worn. fn(im, dx, dy) draws it with its places moved by dx, dy"""
    k = (name, x, y, w, h, light)
    if k not in _worn:
        p, (x0, y0) = 24, (int(x) - 24, int(y) - 24)
        a, b = Image.new('RGB', (int(w) + 2 * p, int(h) + 2 * p)), Image.new('RGB', (int(w) + 2 * p, int(h) + 2 * p), (255, 255, 255))
        fn(a, -x0, -y0), fn(b, -x0, -y0)
        a, b = np.asarray(a, float), np.asarray(b, float)
        al = np.clip(1 - (b - a).mean(-1) / 255, 0, 1)
        al[al < 1.5 / 255] = 0
        c = np.where(al[..., None] > 0, a / np.maximum(al, 1e-6)[..., None], 0)
        v, dx, dy = P.cut(np.dstack([np.clip(np.round(c), 0, 255), np.round(al * 255)]).astype('uint8'))
        _worn[k] = P.worn(name, v), x0 + dx, y0 + dy
    q, x, y = _worn[k]
    im.paste(q, (x, y), q)


def text(im, key, s, col, light, name=None, dx=0, dy=0, glass=False):
    x, cy, side, px = TX[key]
    x, cy, an = x + dx, cy + dy, side[0]
    w = ImageFont.truetype(S.B612, px * 4).getlength(s) / 4      # as drawn: at 1x the letters are rounded wider
    x0 = {'r': x - w, 'l': x, 'm': x - w / 2}[an]
    fn = (lambda i, a, b: T.words(i, x + a, cy + b, s, px, col, light, an, px > 40, name=key)) if glass else (lambda i, a, b: F.say(i, x + a, cy + b, s, px, col, light, an, key))
    n = len(T.LOG)
    mine(im, name or f'{key} {s} {dx} {dy}' + ' line' * (px <= 24), fn, x0, cy - px, w, px * 2, light)
    del T.LOG[n:]
    f = ImageFont.truetype(S.B612, px * 4)
    m = Image.new('L', (int(w) + 24, px * 2))
    big = Image.new('L', (m.width * 4, m.height * 4))
    ImageDraw.Draw(big).text((big.width / 2, big.height / 2), s, font=f, fill=255, anchor='mm')
    READ.append((key, np.asarray(big.resize(m.size, Image.LANCZOS), float) / 255, int(round(x0 + w / 2 - m.width / 2)), int(round(cy - px))))


READ = []


def pic(im, name, x, y, q, light, faint=1.0, flip=False):
    mine(im, f'{name} {faint} picture {x} {y}', lambda i, a, b: F.place(i, name, x + a, y + b, q, light, flip, faint), x, y, q, q, light)


def dirt(im, box, seed, much=1.0, frost=0.0, light='day'):
    a = WN.glasswear(box[2], box[3], seed, much, frost)
    L.put(im, box[0], box[1], a[..., :3] * T.SMALLM[light], a[..., 3])


def frame(im, name, light, seed, wells=(), dx=0):
    x, y, w, h = BOX[name]
    F.bracket(im, x + dx, y, w, h, light, seed, None, 3)
    for i, b in enumerate(wells):
        F.well(im, *b, light, seed + i + 1, F.SLOT)


def vessel(im, name, share, col, light, frost=0.0, low=.25):
    """a sight glass lying down: dark bore, liquid from the left with a round end, a cut mark at a quarter"""
    x, y, w, h = BOX[name]
    F.glass(im, x, y, w, h, light, 5)
    yy, xx = np.mgrid[0:h, 0:w].astype(float)
    n = w * share
    v = (yy + .5) / h * 2 - 1
    end = n - 3.2 * v ** 2                              # the liquid's end is bent where it holds to the glass
    m = np.clip(end - xx, 0, 1) * (share > 0)
    r = np.sqrt(np.clip(1 - (v * .96) ** 2, 0, 1))
    c = np.array(col, float) * (.42 + .62 * r)[..., None]
    c *= (.90 + .16 * WN.cloud(w, h, 26, 9))[..., None]
    c += (np.clip(1 - np.abs(xx - end + 1.5) / 1.6, 0, 1) * .5)[..., None] * np.array(col)
    L.put(im, x, y, c * T.SMALLM[light], m * F.box(w, h, 4) * .97)
    if frost:
        f = np.clip((xx - n - 5) / 26, 0, 1) * np.clip(frost * 1.25 - .30 + (WN.cloud(w, h, 5, 3) - .5) * 1.1 + (WN.cloud(w, h, 2.2, 4, 2) - .5) * .7, 0, 1)
        L.put(im, x, y, np.ones((h, w, 3)) * np.array((196, 209, 219)) * T.BIGM[light], f * F.box(w, h, 4) * .8)
    sh = np.clip(1 - np.abs(yy - 4) / 1.6, 0, 1) * .34 + np.clip(1 - np.abs(yy - h + 3) / 1.2, 0, 1) * .10
    L.put(im, x, y, np.ones((h, w, 3)) * 226, sh * (.5 + .5 * WN.cloud(w, h, 30, 11)))                  # light on the round glass
    k = int(w * low)
    L.put(im, x + k, y, np.ones((h, 1, 3)) * np.array((214, 222, 228)), np.where(np.abs(yy[:, :1] - h / 2) > 4, .75, .0))
    dirt(im, BOX[name], zlib.crc32(name.encode()) % 999, .55, 0, light)


def bar(im, light, items=None):
    x, y, w, h = BOX['item_bar']
    F.bracket(im, x, y, w, h + 8, light, 11, None, 3)
    for i, it in enumerate(items or F.BAR):
        slot(im, X5 + i * ST, 1011, it, light, i, str((i + 1) % 10), i == 0, 'item count', i * ST, 0)


def slot(im, x, y, it, light, seed, key='', on=False, count='item count', dx=0, dy=0):
    F.well(im, x, y, Q, Q, light, 60 + seed, F.SLOT if it else tuple(int(v * .74) for v in F.SLOT))
    dirt(im, (x, y, Q, Q), 500 + seed, .55, 0, light)
    if it:
        pic(im, it[0], x + 5, y + (3 if len(it) > 2 else 5), Q - 10, light)
        if it[1] > 1:
            text(im, 'item count', str(it[1]), WHITE, light, None, dx, dy)
        if len(it) > 2:
            d = ImageDraw.Draw(im)
            d.rectangle([x + 6, y + Q - 9, x + Q - 7, y + Q - 5], fill=(22, 24, 27))
            d.rectangle([x + 7, y + Q - 8, x + 7 + int((Q - 15) * it[2]), y + Q - 6], fill=tuple(int(v * .9 * T.SMALLM[light]) for v in WHITE))
    if on:
        m = np.zeros((Q, Q))
        m[:3], m[-3:], m[:, :3], m[:, -3:] = 1, 1, 1, 1
        L.put(im, x, y, np.ones((Q, Q, 3)) * np.array((226, 233, 240)) * T.SMALLM[light], m * (.62 + .38 * (WN.cloud(Q, Q, 7, 5) < .72)))
    if key:
        text(im, 'key number', key, (222, 228, 234), light, None, dx, dy)


def sign(im, m, x, y, col, light, name):
    mine(im, f'{name} sign {col} {x}', lambda i, a, b: F.paint(i, m, x + a, y + b, col, light), x, y, m.shape[1] if hasattr(m, 'shape') else m.width, 64, light)


def left(im, light, hp, warm, healing, warming):
    x, y, w, h = BOX['left_block']
    F.bracket(im, x, y, w, h + 8, light, 21, None, 3)
    vessel(im, 'life_tube', hp, (172, 46, 40), light, .9 if warm <= 0 else 0)
    vessel(im, 'warmth_tube', warm, AMB, light, 1 - warm)
    for n, m, on in (('healing_plate', H.mask([H.R(35, 4, 65, 96), H.R(4, 35, 96, 65)], 15, 15, 100, 100), healing), ('warming_plate', shape('flame', 17, 15, 17, -1, 0), warming)):
        x, y, w, h = BOX[n]
        F.well(im, x, y, w, h, light, 7, F.DEEP)
        c = ((240, 150, 58) if n[0] == 'w' else WHITE) if on else (92, 97, 104)
        sign(im, m, x + 3, y + (3 if n[0] == 'h' else 2), c, light, n)


def right(im, light, n, spare):
    x, y, w, h = BOX['right_block']
    F.bracket(im, x, y, w, h + 8, light, 23, None, 3)
    a, b = BOX['gun_well'], BOX['rounds_glass']
    F.well(im, *a, light, 24)
    dirt(im, a, 31, .6, 0, light)
    pic(im, 'rifle_side', a[0] + 6, a[1] + 3, 118, light)
    F.glass(im, *b, light, 25)
    text(im, 'rounds', str(n), F.RD if n <= 10 else WHITE, light, f'rounds number {n}', glass=True)
    dirt(im, b, 32, .45, .5 if light != 'fire' else 0, light)
    sign(im, H.ammomask('mag', .55), a[0] + 98, a[1] + 28, (222, 230, 238), light, 'spare')
    text(im, 'spare magazines', str(spare), WHITE, light)


def clk(im, name, s, light):
    x, y, w, h = BOX[name]
    frame(im, name, light, 77)
    F.glass(im, x + 6, y + 6, w - 12, h - 12, light, 78)
    text(im, name.replace('_', ' '), s, WHITE, light, f'{name} clock number', glass=True)
    dirt(im, (x + 6, y + 6, w - 12, h - 12), 79, .5, 0, light)


def states(im, light, ts):
    x, y, w, h = BOX['state_tile']
    for i, b in enumerate(ts):
        X = x + i * ST
        F.bracket(im, X, y, w, h, light, 40 + i, None, 3)
        F.well(im, X + G, y + G, w - 2 * G, h - 2 * G, light, 44 + i)
        dirt(im, (X + G, y + G, w - 2 * G, h - 2 * G), 90 + i, .6, 0, light)
        sign(im, shape(b[1], 42, Q, Q, 13, 13), X, y, (240, 150, 58) if b[2] == OR else (222, 230, 238), light, f'state {b[1]}')
        if b[3]:
            assert i == 0
            clk(im, 'fed_clock', clock(b[3]), light)


def injector(im, light, n, wait):
    x, y, w, h = BOX['injector']
    F.bracket(im, x, y, w, h, light, 51, None, 3)
    F.well(im, x + G, y + G, w - 2 * G, h - 2 * G, light, 52)
    dirt(im, (x + G, y + G, w - 2 * G, h - 2 * G), 53, .6, 0, light)
    pic(im, 'injector', x + 9, y + 9, 50, light, .6 if wait else 1.0)
    text(im, 'injector count', str(n), WHITE, light)
    if wait:
        clk(im, 'injector_clock', clock(wait), light)


def openpack(im, light, ts):
    x, y, w, h = BOX['open_panel']
    F.bracket(im, x, y, w, h, light, 71, None, 3)
    for j, k in enumerate(('pack title', 'by hand title')):
        F.well(im, X5 + j * 5 * ST, 663, 369, 36, light, 72 + j)
        dirt(im, (X5 + j * 5 * ST, 663, 369, 36), 72 + j, .6, 0, light)
        text(im, k, k[:-6], WHITE, light)
    for i, it in enumerate(F.PACK):
        dx, dy = i % 5 * ST, i // 5 * ST
        slot(im, X5 + dx, 705 + dy, it, light, 20 + i, '', False, 'item count', dx, 705 + dy - 1011)
    for i, k in enumerate(('axe', 'bench', None, None)):
        q = (X5 + 5 * ST, 705 + i * ST, 369, Q)
        F.well(im, *q, light, 75 + i, F.SLOT if k else tuple(int(v * .74) for v in F.SLOT))
        dirt(im, q, 175 + i, .6, 0, light)
        if k:
            pic(im, k, q[0] + 6, q[1] + 5, 59, light)
            text(im, 'by hand word', k, WHITE, light, dy=i * ST)
    x, y, w, h = BOX['list_panel']
    F.bracket(im, x, y, w, h, light, 78, None, 3)
    for i, b in enumerate(ts):
        q = (6, 780 + i * ST, 432, Q)
        F.well(im, *q, light, 80 + i)
        dirt(im, q, 180 + i, .7, 0, light)
        sign(im, shape(b[1], 42, Q, Q, 13, 13), 3, q[1], (240, 150, 58) if b[2] == OR else (222, 230, 238), light, f'list {b[1]}')
        text(im, 'state name', b[0], WHITE, light, dy=i * ST)
        text(im, 'state line', NEWLINE[b[0]], WHITE, light, dy=i * ST)
        if b[3]:
            g = BOX['list_clock_glass']
            F.glass(im, *g, light, 80)
            text(im, 'list clock', clock(b[3]), WHITE, light, 'list clock number', glass=True)
            dirt(im, g, 81, .5, 0, light)


def climb(im, light, share):
    x, y, w, h = BOX['climb_line']
    F.bracket(im, x, y, w, h, light, 9, None, 3)
    F.well(im, x + 3, y + 3, 6, h - 6, light, 10, F.DEEP, 1)
    n = int((h - 6) * share)
    L.put(im, x + 3, y + h - 3 - n, np.ones((n, 6, 3)) * np.array(WHITE) * T.SMALLM[light], .72 + .28 * WN.cloud(6, n, 9, 4))


def prompt(im, light, word, hold):
    x, y, w, h = BOX['prompt_plate']
    F.bracket(im, x, y, w, h, light, 31, None, 3)
    F.well(im, x + G, y + G, w - 12, h - 12, light, 32)
    dirt(im, (x + G, y + G, w - 12, h - 12), 33, .6, 0, light)
    F.bracket(im, x + 9, y + 9, 30, 30, light, 33, None, 3)
    text(im, 'prompt key', 'F', WHITE, light)
    text(im, 'prompt word', word, WHITE, light)
    x, y, w, h = BOX['hold_bar']
    F.bracket(im, x, y, w, h, light, 34, None, 3)
    F.well(im, x + 6, y + 5, w - 12, 5, light, 35, F.DEEP, 1)
    L.put(im, x + 6, y + 5, np.ones((5, int((w - 12) * hold), 3)) * np.array(WHITE) * T.SMALLM[light], .75 + .25 * WN.cloud(int((w - 12) * hold), 5, 9, 4))


STS = [HOT, HEAT, ROOF]


def screen(light='day', kind='play', hp=.62, warm=.5, healing=False, warming=True, n=9, spare=2, wait=9, ts=STS, inj=1):
    """kind: play, pack, map, climb, prompt"""
    del READ[:]
    im = {'pack': lambda: S.body(light, 'low', True, .55) if light != 'bliz' else L.back(light), 'climb': lambda: S.body('day', 'climb', True, .55)}.get(kind, lambda: L.back(light))().convert('RGB').copy()
    bar(im, light), left(im, light, hp, warm, healing, warming), right(im, light, n, spare), injector(im, light, inj, wait)
    if kind == 'pack':
        openpack(im, light, ts)
    else:
        states(im, light, ts)
    if kind == 'map':
        M2.tube(im, light, .77)
    if kind == 'climb':
        climb(im, light, .62)
    if kind == 'prompt':
        prompt(im, light, 'search', .6)
    return N.cross(im) if kind in ('play', 'prompt') else im


# ---------------------------------------------------------------- the grid on top
CY, MG = (70, 235, 255), (255, 80, 190)


def ruler(im, kind='play'):
    im = Image.blend(im, Image.new('RGB', im.size, (18, 20, 24)), .28)
    d = ImageDraw.Draw(im, 'RGBA')
    f = N.F(22)
    for a, b in ((0, 294), (X5, X5 + 744), (RX, W)):    # the columns
        for x in range(a, b, ST):
            d.rectangle([x, 640, x + Q - 1, HT], fill=(*CY, 26), outline=(*CY, 120))
    ys = [894, 930, 1005] if kind != 'pack' else [657, 705, 780, 855, 930, 1005]
    for y in ys + [999, HT - 1]:
        d.line([(0, y), (W, y)], fill=(*MG, 255), width=2)
    for i, y in enumerate(ys):
        X = 440 if kind != 'pack' else 1420
        d.rectangle([X, y - 28, X + 62, y - 2], fill=(12, 13, 16, 235))
        d.text((X + 31, y - 15), str(y), font=f, fill=MG, anchor='mm')
    for x in (0, 294, X5 - G, X5 + 744 + G, RX, W - 1):
        d.line([(x, 860 if kind != 'pack' else 600), (x, HT)], fill=(*CY, 255), width=2)
        d.text((min(max(x, 30), W - 40), 846 if kind != 'pack' else 586), str(x if x < W - 1 else W), font=f, fill=CY, anchor='mm')
    return im


OLDPLAY = [('item_bar', 0, 0), ('gun_housing', 0, 0), ('injector_frame', 0, 0), ('clock_tab', 0, 0), ('clock_tab', -1848, 146), ('tile_a', 0, 0), ('tile_b', 0, 0), ('tile_c', 0, 0), ('life_housing', 0, 0), ('plus_plate', 0, 0)]


def oldboxes():
    import csv
    r = {q['piece']: q for q in csv.DictReader(open(os.path.join(N.ROOT, 'ArtSource/UI/Hud3D/v02/positions.csv'), encoding='utf8'))}
    m = json.load(open(os.path.join(N.ROOT, 'ArtSource/UI/Hud3D/v02/measured.json')))
    return r, m


def before():
    """Art's screen as it is now, with a line at the top of every part"""
    im = Image.open(os.path.join(N.ROOT, 'reports/art/art-hud-1/true_size_full.png')).convert('RGB')
    r, _ = oldboxes()
    tops = {}
    for n, dx, dy in OLDPLAY:
        tops.setdefault(int(r[n]['box_top']) + dy, []).append(n)
    g = Image.blend(im, Image.new('RGB', im.size, (18, 20, 24)), .28)
    d = ImageDraw.Draw(g, 'RGBA')
    for i, y in enumerate(sorted(tops)):
        d.line([(0, y), (W, y)], fill=(*MG, 255), width=2)
        X = 420 if i % 2 else 480
        d.rectangle([X, y - 12, X + 56, y + 12], fill=(12, 13, 16, 235))
        d.text((X + 28, y), str(y), font=N.F(22), fill=MG, anchor='mm')
    return im, g, sorted(tops)


# ---------------------------------------------------------------- checks
def check():
    out = []
    play = [('item_bar', 0), ('left_block', 0), ('right_block', 0), ('injector', 0), ('injector_clock', 0), ('fed_clock', 0)] + [('state_tile', i * ST) for i in range(4)]
    boxes = [(n, BOX[n][0] + dx, *BOX[n][1:]) for n, dx in play]
    tops = sorted({b[2] for b in boxes})
    assert tops == [894, 930, 1005], tops
    grid = [p for p in PIECES if not p[0].startswith('stamina')]        # the glass by his hands follows his body, not the grid
    for p in grid:
        assert all(v % 3 == 0 for v in p[1:5]), p
    for i, a in enumerate(boxes):                       # nothing overlaps, and the gap up and across inside a block is always 6
        for b in boxes[i + 1:]:
            gx, gy = max(a[1], b[1]) - min(a[1] + a[3], b[1] + b[3]), max(a[2], b[2]) - min(a[2] + a[4], b[2] + b[4])
            assert max(gx, gy) >= 0, (a, b)
            if min(gx, gy) < 0 and 0 <= max(gx, gy) < 100:
                assert max(gx, gy) in (G, ST + G) or max(gx, gy) > 200 or (gx > 0 and gx % ST == G), (a, b, gx, gy)
    mir = lambda n: (W - BOX[n][0] - BOX[n][2], *BOX[n][1:])
    assert mir('right_block') == BOX['left_block'] and mir('injector') == BOX['state_tile'] and mir('injector_clock') == BOX['fed_clock']
    assert BOX['open_panel'][0] == BOX['item_bar'][0] and BOX['open_panel'][2] == BOX['item_bar'][2] and W - 2 * BOX['item_bar'][0] == BOX['item_bar'][2]
    for n in ('open_panel', 'list_panel'):
        assert BOX[n][1] + BOX[n][3] == 999
    for hh, r in ((720, 2 / 3), (1080, 1), (1440, 4 / 3), (2160, 2)):
        assert all(abs(v * r - round(v * r)) < 1e-9 for p in grid for v in p[1:5]), hh
    for t in NEWLINE.values():
        w = ImageFont.truetype(S.B612, 80).getlength(t) / 4
        assert 81 + w <= 438 - G, (t, w)
    for wide in (1728, 1920, 2520):                     # 16:10, 16:9, 21:9, all 1080 high: the list, the pack and the right block stay apart
        assert wide / 2 - 378 - 444 >= G and wide / 2 - 378 - 294 >= G, wide
    rows = {}
    for l, _ in F.LIGHTS:
        for kind, k in (('play', {}), ('pack', dict(n=32)), ('prompt', {})):
            im = screen(l, kind, **k)
            for key, m, x, y in READ:
                rows.setdefault(key + (' red' if key == 'rounds' and k == {} else ''), {}).setdefault(l, []).append(ratio(im, m, x, y))
    for k, v in rows.items():
        out.append((k, [min(v[l]) if l in v else None for l, _ in F.LIGHTS]))
        assert min(q for q in out[-1][1] if q) >= (3 if k == 'rounds red' else 4.5), out[-1]
        print(k, [f'{q:.1f}' if q else '-' for q in out[-1][1]], flush=True)
    return out


def ratio(im, m, x, y):
    p = 6
    m = np.pad(m, p)
    x, y = x - p, y - p
    h = min(m.shape[0], HT - y)
    m = m[:h]
    return T.ratio(im, m, x, y)


def save():
    r = dict(screen=[W, HT], units='px on a 1920 x 1080 screen; scale by screen height; left/top/width/height of the metal, without shadow or frost', module=dict(slot=Q, gap=G, rim=G, step=ST),
             lines=dict(top=dict(bottom_row=1005, second_row=930, clock_row=894, pack_rows=[705, 780, 855, 930]), left_block=[0, 294], item_bar=[X5 - G, X5 + 744 + G], right_block=[RX, W]),
             anchor='keep the distance to this corner or edge when the screen is wider or narrower', pieces={}, text={})
    for n, x, y, w, h, an, who, when, note in PIECES:
        dx = {LB: x, RB: x - W, CB: x - W // 2, MID: x - W // 2}[an]
        dy = y - HT if an != MID else y - HT // 2
        r['pieces'][n] = dict(left=x, top=y, width=w, height=h, anchor=an, from_anchor=[dx, dy], made_of=who, shown=when, note=note)
    for n, x, cy, side, px, note in TEXT:
        r['text'][n] = dict(x=x, middle_y=cy, side=side, px=px, font='B612 Bold', note=note)
    json.dump(r, open(os.path.join(OUT, 'positions.json'), 'w', encoding='utf8'), indent=1)


LN = [l for l, _ in F.LIGHTS]
NM = {'day': 'white day', 'bliz': 'blizzard, drawn by me', 'fire': 'night by a fire', 'dark': 'dark night'}


def sheets(tb=None):
    TRY = 'A try. The metal here is plain blocks, to judge the places only. Art makes the real metal.'
    b, bg, tops = before()
    a = screen()
    a.save(os.path.join(OUT, 'true_size_after.png'))
    lo, ro, mi = (0, 820, 640, 260), (1280, 820, 640, 260), (560, 900, 800, 180)
    z = lambda im: A.stack(A.row([im.crop((q[0], q[1], q[0] + q[2], q[1] + q[3]))for q in (lo, ro)], ['left corner', 'right corner']))
    N.sheet('1_before_after', 'One grid: before and after', TRY, [
        ('Cons', B.NO(), ['The life bar is shorter: 243 px. It was 340. It is twice as high.', 'The rounds number is a little smaller: 60. It was 64.', 'The rifle picture is smaller: 118 px wide. It was 160.', 'Straight lines everywhere can look more like a panel and less like scrap. The wear must do that work.']),
        ('Before', A.stack(b.resize((1080, 608)), z(b)), []),
        ('After', A.stack(a.resize((1080, 608)), z(a)), []),
        ('Before: every top edge', A.stack(bg.resize((1080, 608)), z(bg)), [f'{len(tops)} different top edges: {", ".join(map(str, tops))}.']),
        ('After: every top edge', A.stack(ruler(a).resize((1080, 608)), z(ruler(a))), ['3 top edges: 894, 930, 1005.', 'The left and right corners are mirrors.', 'The first slot, the first state and the injector are all 69 px.'])], [])
    pk, mp = screen('day', 'pack', .8, .55, True, True, 32, 3, 9), screen('day', 'map', .8, .5, True, True, 32, 2, None)
    N.sheet('2_pack_map_climb', 'The same grid when things open', TRY, [
        ('Cons', B.NO(), ['Half of "by hand" is empty, because he knows two things.', 'The state text had to get shorter to fit.', 'The open pack hides his legs and pack.']),
        ('Pack open', A.stack(pk.resize((1080, 608)), ruler(pk, 'pack').resize((1080, 608))), ['The pack stands on the item bar. Its slots are the same columns as slots 1 to 5.', '"By hand" stands over slots 6 to 0.', 'The list takes the place of the state tiles, with the same bottom line.']),
        ('Pack, closer', pk.crop((0, 640, 1350, 1080)).resize((1080, 352), Image.LANCZOS), []),
        ('Map', mp.resize((1080, 608)), ['The gap above the ring and under it is now the same.']),
        ('Climbing and picking up', A.stack(*[A.row([screen('day', k).crop((700, 480, 1400, 1080))], [n]) for k, n in (('climb', 'the stamina line'), ('prompt', 'the prompt'))]), [])], [])

    def tubes(hp, w, **k):
        return screen('day', 'play', hp, w, **k).crop((0, 990, 330, 1080)).resize((990, 270), Image.LANCZOS)
    N.sheet('3_life_and_warmth', 'Life and warmth: two sight glasses', TRY + ' Art models the glass.', [
        ('Cons', B.NO(), ['Two tubes of the same size. He must learn: red on top is life, amber below is warmth.', 'No number. He reads about a tenth, not a point.', 'The flame sign says the same as the Heated state. It is there so the lower tube has a name.']),
        ('Well', A.row([tubes(.9, .85, healing=False, warming=True)], ['life 90 %, warmth 85 %, warming up']), []),
        ('Half', A.row([tubes(.62, .5, healing=True, warming=False)], ['life 62 %, healing. Warmth 50 %']), ['Frost grows from the empty end up to the liquid. It never covers the liquid.']),
        ('Low', A.row([tubes(.2, .2, healing=False, warming=False)], ['both under the mark']), ['The cut mark in the glass is at a quarter.', 'Under it the liquid trembles and slowly glows brighter and darker. Nothing else on the screen does that.']),
        ('Warmth at zero', A.row([tubes(.45, 0, healing=False, warming=False)], ['now the frost climbs to the life tube too']), ['So he sees why life is falling.'])], [])
    four = [screen(l) for l in LN]
    foot = []
    if tb:
        foot = ['Lowest contrast of the four lights: ' + ', '.join(f'{k} {min(q for q in v if q):.1f}' for k, v in tb) + '.', 'My floor is 4.5 for words and small numbers, and 3 for the big number.']
    N.sheet('4_four_lights', 'The same screen in four lights', TRY, [
        ('Playing', A.stack(*[A.row([i], [NM[l]]) for i, l in zip(four, LN)]), []),
        ('Closer', A.stack(*[A.row([i.crop((0, 880, 640, 1080)), i.crop((1280, 880, 1920, 1080))], ['', NM[l]]) for i, l in zip(four, LN)]), [])], foot)


if __name__ == '__main__':
    save()
    if 'test' in sys.argv:
        t = sys.argv[-1]
        screen().save(t + '/g1.png'), screen('day', 'pack', .8, .2, True, False, 32, 3).save(t + '/g2.png'), ruler(screen()).save(t + '/g3.png')
    else:
        sheets(check())
