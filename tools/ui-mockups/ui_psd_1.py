"""UI-PSD-1: the UI-FRAME-1 screen as layered Photoshop files, for the director to move about.
   python ui_psd_1.py          -> reports/ui/ui-psd-1/*_v3.psd, then reopens each one, checks it and writes the lists
   python ui_psd_1.py _light   -> the same with another set of Art's sprites (the ending of the file names)
   v3: my own layers are worn too, with separate 'glass wear' layers, and the map is the worn radar of UI-MAP-2.
   Every part has two metal groups, 'metal, drawn' (hidden) and 'metal, rendered' (shown, Art's sprites, found by name).
   Read his file back with:  python ui_psd_read.py <his file.psd>"""
import csv
import json
import os
import sys
import zlib
import numpy as np
from PIL import Image
from psd_tools import PSDImage
from psd_tools.api.layers import PixelLayer
from psd_tools.constants import ChannelID, Compression
import ui_night_1 as N
import ui_state_1 as S
import ui_hud_1 as H
import ui_look_1 as L
import ui_tube_1 as T
import ui_frame_1 as F
import ui_worn as WN
import ui_map_2 as M2
sys.path.insert(0, os.path.join(N.ROOT, 'ArtSource/UI/Hud3D/v01'))
import compose as C                                     # Art's own way of putting the sprites on: only used to check mine
from ui_state_1 import WHITE, HOT, HEAT, ROOF, shape, clock, OR

OUT = os.path.join(N.ROOT, 'reports/ui/ui-psd-1')
W, HT = 1920, 1080
D = 'day'
F.MARK[0] = False                                       # the orange note corners are for the sheets, not for this


# ---------------------------------------------------------------- one part -> one clear picture
def solve(fn):
    """draw it on black and on white: what differs is how clear it is"""
    k, w = Image.new('RGB', (W, HT)), Image.new('RGB', (W, HT), (255, 255, 255))
    k2, w2 = fn(k), fn(w)
    k, w = np.asarray(k2 or k, float), np.asarray(w2 or w, float)
    a = np.clip(1 - (w - k).mean(-1) / 255, 0, 1)
    a[a < 1.5 / 255] = 0
    c = np.where(a[..., None] > 0, k / np.maximum(a, 1e-6)[..., None], 0)
    return cut(np.dstack([np.clip(np.round(c), 0, 255), np.round(a * 255)]).astype('uint8'))


def cut(v):
    im = Image.fromarray(v, 'RGBA')
    b = im.getchannel('A').getbbox()
    return im.crop(b), b[0], b[1]


def clear(parent, im, name, x, y):
    """a layer with real see-through pixels. The library's own call stores them as a mask over a solid box when the file is RGB"""
    rec, ch = PixelLayer._build_layer_record_and_channels(im, name, x, y, Compression.RLE, version=1, depth=8)
    l = PixelLayer(parent, rec, ch)
    parent.append(l)
    return l


ART = os.path.join(N.ROOT, 'ArtSource/UI/Hud3D/v01')
SET = next((a for a in sys.argv[1:] if a.startswith('_')), '')
SPRITES = {r['piece']: r for r in csv.DictReader(open(os.path.join(ART, 'positions.csv'), encoding='utf8'))}
DRAWN, REND = 'metal, drawn', 'metal, rendered'
OLDMETAL = (' frame', ' metal', ' tube', 'bar steel', 'life bar slot', 'picture well', 'selection marker', 'map feet', 'map ring', 'ice on the metal')

# flush to the screen edges (director, 12-23): px each part moves from its UI-FRAME-1 place. The first line that fits counts
FLUSH = (('item bar', 0, 83), ('gun block/gun', 33, 33), ('gun block/injector/injector countdown', 36, 33), ('gun block/injector', 35, 33),
         ('life bar', -40, 33), ('state row/fed/fed clock', -31, 33), ('state row', -37, 33), ('state list', -31, 0))
MOVE = [True]
WORN = [True]                                           # off only for the files that are compared with Art's screens


def worn(name, im):
    """nothing of mine stays clean: which wear a layer gets, by its name"""
    s = zlib.crc32(name.encode()) % 100000
    if name.startswith(('map ', 'rendered ', 'aim')) or name in BACKS or name.endswith(OLDMETAL + (' shade', 'glass wear', 'ice in the slot')):
        return im
    if name.endswith((' clock number', 'injector count', ' fill', 'fill, low', 'wear line')) or name.startswith(('rounds number', 'life red')):
        return WN.tube(im, s)
    if ' picture' in name and not name.startswith(('fed', 'heated', 'sheltered', 'spare')):
        return WN.thing(im, s)
    return WN.paint(im, s, 0 if name.endswith(('key number', ' line')) else .55 if im.height < 26 else 1)


def moved(path):
    for p, dx, dy in FLUSH if MOVE[0] else ():
        if path == p or path.startswith(p + '/'):
            return dx, dy
    return (0, 83) if path.startswith('item bar') else (0, 0)


BACKS = set()


class Tree:
    """groups and layers, lowest first. A # in a path keeps two groups of one name apart"""
    def __init__(self):
        self.items, self.names = [], set()

    def put(self, path, name, im, x, y, show):
        assert name not in self.names, name
        self.names.add(name)
        if WORN[0]:
            im = worn(name, im)
        dx, dy = moved(path)
        self.items.append((path, name, im, x + dx, y + dy, show))

    def add(self, path, name, fn, show=True):
        if name.endswith(OLDMETAL) and 'rendered' not in name:
            top = path.split('/')[0]
            g = top if top in ('item bar', 'pack', 'made by hand') else path
            over = '#2' if name.endswith(('count tube', 'selection marker', 'ice on the metal', 'hold bar metal')) else ''
            path = f'{g}/{DRAWN}{over}'
        self.put(path, name, *(solve(fn) if callable(fn) else (fn, 0, 0)), show)

    def art(self, path, piece, x, y, what='', over='', left=None):
        """one of Art's sprites, its box at x, y. left: show only this many px of the box, from the left"""
        f = os.path.join(ART, 'png', piece + SET + '.png')
        f = f if os.path.exists(f) else os.path.join(ART, 'png', piece + '.png')
        r_, v = SPRITES[piece], np.array(Image.open(f).convert('RGBA'))
        m = int(r_['margin'])
        assert v.shape[:2] == (int(r_['png_height']), int(r_['png_width'])), piece
        if left is not None:
            v[:, m + left:] = 0
        im, cx, cy = cut(v)
        self.put(f'{path}/{REND}{over}', f'rendered {piece}' + (f', {what}' if what else ''), im, x - m + cx, y - m + cy, True)

    def window(self, path, name, x, y, w, h, frost=0, over='#3', much=1.0):
        """dirt and scratches on a piece of glass, a layer of its own"""
        n = name + ' glass wear'
        self.put(path, n, WN.sheet(WN.glasswear(w, h, zlib.crc32(n.encode()) % 100000, much, frost)), x, y, WORN[0])

    def save(self, file, hidden=()):
        psd = PSDImage.new('RGB', (W, HT))
        made = {}

        def group(path):
            if path not in made:
                up, _, n = path.rpartition('/')
                g = psd.create_group(name=n.split('#')[0])
                if up:
                    group(up).append(g)
                g.visible = path not in hidden and n.split('#')[0] != DRAWN
                made[path] = g
            return made[path]
        for path, name, im, x, y, show in self.items:
            g = group(path)
            l = clear(g, im, name, x, y)
            l.visible = show
        psd.save(file if os.path.isabs(file) else os.path.join(OUT, file))


# ---------------------------------------------------------------- the parts
def backs(t, pics):
    """pics: name, picture. The first one is on"""
    for i, (n, im) in enumerate(pics):
        BACKS.add(n)
        t.add('background', n, im.convert('RGB'), i == 0)


def life(t, hp, ice, plus):
    g = 'life bar'
    t.art(g, 'life_housing', 40, 1016)
    t.art(g, 'plus_plate', 401, 1016)
    for n, k in (('life bar metal', 'metal'), ('life bar slot', 'back'), ('life red', 'fill'), ('life slot shade', 'shadow'), ('ice in the slot', 'frost'), ('ice on the metal', 'rim')):
        def fn(im, k=k):
            a = np.asarray(F.v05(hp, ice, 1, k), float)
            F.put(im, 36, 1016 - 24, a[..., :3], a[..., 3] / 255)
        t.add(g, n, fn)
    t.window(g, 'life slot', 46, 1022, 346, 12)
    t.art(g, 'life_ice', 40, 1016, over='#2', left=int(358 * ice))
    t.add(g, 'healing plus metal', lambda im: F.bracket(im, 401, 1016, 24, 24, D, 8, None))
    m = H.mask([H.R(35, 4, 65, 96), H.R(4, 35, 96, 65)], 14, 14, 100, 100)
    t.add(g, 'healing plus dark', lambda im: F.paint(im, m, 406, 1021, (92, 97, 104), D), not plus)
    t.add(g, 'healing plus lit', lambda im: F.paint(im, m, 406, 1021, WHITE, D), plus)


def clockparts(t, g, n, cx, cy, s, seed, show=True):
    g = f'{g}/{n} clock' if g.startswith('state') else g
    t.art(g, 'clock_tab', cx - 37, cy - 14, n)
    t.add(g, n + ' clock metal', lambda im: F.bracket(im, cx - 37, cy - 14, 74, 28, D, seed, None, 4))
    t.add(g, n + ' clock tube', lambda im: F.glass(im, cx - 32, cy - 9, 64, 19, D, seed))
    t.add(g, n + ' clock number', lambda im: T.words(im, cx, cy + .5, s, 19, WHITE, D))
    t.window(g, n + ' clock', cx - 32, cy - 9, 64, 19, much=.6)


def state(t, path, n, x, y, b, seed, time=True):
    t.art(path, 'tile_frame', x, y, n)
    t.add(path, n + ' metal', lambda im: (F.bracket(im, x, y, 64, 64, D, 40 + seed, 'corners'), F.well(im, x + 9, y + 9, 46, 46, D, 44 + seed))[0])
    t.add(path, n + ' picture', lambda im: F.paint(im, shape(b[1], 38, 64, 64, 13, 13), x, y, (240, 150, 58) if b[2] == OR else (222, 230, 238), D))
    if b[3] and time:
        clockparts(t, path, n, x + 32, y + 81, clock(b[3]), 60 + seed)


def slot(t, g, n, x, y, it, seed, key='', on=False):
    q = S.SL
    t.add(g, n + ' frame', lambda im: F.well(im, x, y, q, q, D, 60 + seed, tuple(v + 10 for v in F.SLOT) if on else F.SLOT if it else tuple(int(v * .74) for v in F.SLOT)))
    if it:
        t.add(g, f'{n} {it[0]} picture', lambda im: F.place(im, it[0], x + 5, y + (3 if len(it) > 2 else 5), q - 10, D))
        if it[1] > 1:
            t.add(g, n + ' count', lambda im: F.say(im, x + q - 6, y + q - 13, str(it[1]), 20, WHITE, D, 'r'))
        if len(it) > 2:
            def wear(im):
                d = F.ImageDraw.Draw(im)
                d.rectangle([x + 6, y + q - 9, x + q - 7, y + q - 5], fill=(22, 24, 27))
                d.rectangle([x + 7, y + q - 8, x + 7 + int((q - 15) * it[2]), y + q - 6], fill=WHITE)
            t.add(g, n + ' wear line', wear)
    if key:
        t.add(g, n + ' key number', lambda im: F.say(im, x + 7, y + 13, key, 16, (222, 228, 234), D, 'l'))


def itembar(t):
    g = 'item bar'
    t.art(g, 'item_bar', S.BARX - 9, S.BARY - 6)
    for i, it in enumerate(F.BAR):
        if not it:
            t.put(f'{g}/{REND}', f'slot {i + 1} shade', Image.new('RGBA', (S.SL - 2, S.SL - 2), (0, 0, 0, round(255 * (.12 if SET else .26)))), S.BARX + i * S.SP + 1, S.BARY + 1, True)
    t.add(g, 'item bar steel', lambda im: F.bracket(im, S.BARX - 9, S.BARY - 6, S.SP * 10 - 6 + 18, S.SL + 12, D, 11))
    for i, it in enumerate(F.BAR):                      # all the drawn frames first, so they lie under the pictures
        slot(t, f'{g}/slot {i + 1}' + (f', {it[0]}' if it else ', empty'), f'slot {i + 1}', S.BARX + i * S.SP, S.BARY, it, i, str((i + 1) % 10), i == 0)

    def sel(im):
        q = S.SL
        m = np.zeros((q, q))
        m[:3], m[-3:], m[:, :3], m[:, -3:] = 1, 1, 1, 1
        F.put(im, S.BARX, S.BARY, np.ones((q, q, 3)) * np.array((226, 233, 240)), m * F.box(q, q, 3))
    t.add(g, 'selection marker', sel)
    t.art(g, 'slot_selected', S.BARX, S.BARY, over='#2')


def injector(t, n, wait):
    x, y, g = H.IX, H.IY, 'gun block/injector'
    t.art(g, 'injector_frame', x, y)
    t.add(g, 'injector metal', lambda im: (F.bracket(im, x, y, 64, 64, D, 51, None), F.well(im, x + 5, y + 5, 54, 54, D, 52))[0])
    t.add(g, 'injector picture, waiting', lambda im: F.place(im, 'injector', x + 4, y + 5, 46, D, faint=.45), bool(wait))
    t.add(g, 'injector picture, ready', lambda im: F.place(im, 'injector', x + 4, y + 5, 46, D), not wait)
    t.add(g, 'injector count tube', lambda im: F.glass(im, x + 34, y + 32, 24, 26, D, 53))
    t.add(g, 'injector count', lambda im: T.words(im, x + 46, y + 45.5, str(n), 22, WHITE, D))
    t.window(g, 'injector count', x + 34, y + 32, 24, 26)
    clockparts(t, g + '/injector countdown', 'injector', x + 27, y - 17, clock(wait or 9), 77)


def gun(t, n, spare):
    x, y, g = H.GX, H.GY, 'gun block/gun'
    t.art(g, 'gun_housing', x, y)
    t.add(g, 'gun metal', lambda im: F.bracket(im, x, y, H.GW, H.GH, D, 23, 'corners'))
    t.add(g, 'gun picture well', lambda im: F.well(im, x + 12, y + 10, 172, 84, D, 24))
    t.add(g, 'rifle picture', lambda im: F.place(im, 'rifle_side', x + 18, y + 14, 160, D, True))
    t.add(g, 'spare magazine picture', lambda im: F.paint(im, H.ammomask('mag', .8), x + 22, y + 66, (222, 230, 238), D))
    t.add(g, 'spare magazine number', lambda im: F.say(im, x + 50, y + 79, str(spare), 28, WHITE, D, 'l'))
    t.add(g, 'rounds tube', lambda im: F.glass(im, x + 194, y + 12, 106, 80, D, 25))
    for v in (9, 32):
        t.add(g, f'rounds number {v}' + (', low' if v < 11 else ''), lambda im, v=v: T.words(im, x + H.GW - 18, y + 52, str(v), H.BIG, F.RD if v < 11 else WHITE, D, 'r', True), v == n)
    t.window(g, 'rounds', x + 194, y + 12, 106, 80, .55, much=.8)


def climb(t):
    g = 'climb stamina line, only while he climbs'
    x, y, w, h = 1022, 620, 5, 150
    t.art(g, 'climb_line', x - 4, y - 4)
    t.add(g, 'climb line metal', lambda im: (F.bracket(im, x - 4, y - 4, w + 8, h + 8, D, 9, None, 3), F.well(im, x, y, w, h, D, 10, F.DEEP, 1))[0])
    for n, s, c, on in (('climb line fill', .62, WHITE, True), ('climb line fill, low', .2, (226, 70, 56), False)):
        t.add(g, n, lambda im, s=s, c=c: F.put(im, x, y + h - int(h * s), np.ones((int(h * s), w, 3)) * np.array(c), np.ones((int(h * s), w))), on)


def prompt(t):
    g = 'pick-up prompt, only near a thing'
    x, y, s = 1180, 560, 'search'
    w = int(F.ImageFont.truetype(S.B612, 26).getlength(s)) + 80
    a = int(x - w / 2)
    t.art(g, 'prompt_plate', x - 81, y - 24)
    t.add(g, 'prompt metal', lambda im: (F.bracket(im, a, y - 24, w, 48, D, 31, None), F.well(im, a + 5, y - 19, w - 10, 38, D, 32))[0])
    t.add(g, 'prompt key metal', lambda im: F.bracket(im, a + 10, y - 15, 30, 30, D, 33, None, 4))
    t.add(g, 'prompt key letter', lambda im: F.say(im, a + 25, y, 'F', 20, WHITE, D))
    t.add(g, 'prompt word', lambda im: F.say(im, a + 52, y, s, 26, WHITE, D, 'l'))
    t.art(g, 'hold_bar', a + 1, y + 26, over='#2')
    t.add(g, 'prompt hold bar metal', lambda im: (F.bracket(im, a + 1, y + 26, w - 2, 13, D, 9, None, 3), F.well(im, a + 5, y + 30, w - 10, 5, D, 10, F.DEEP, 1))[0])
    t.add(g, 'prompt hold bar fill', lambda im: F.put(im, a + 5, y + 30, np.ones((5, int((w - 10) * .6), 3)) * np.array(WHITE), np.ones((5, int((w - 10) * .6)))))


def hudparts(t, hp, ice, plus, n, spare, wait, states=True):
    itembar(t)
    life(t, hp, ice, plus)
    if states:
        for i, (b, k) in enumerate(((HOT, 'fed'), (HEAT, 'heated'), (ROOF, 'sheltered'))):
            state(t, 'state row/' + k, k, 40 + i * 76, 912, b, i + 1)
    injector(t, 1, wait)
    gun(t, n, spare)


# ---------------------------------------------------------------- the map: the worn radar, first tube, in pieces
MAPS = ('map on M/1 near', 'map on M/2 wheel out')
MAPT = .77                                              # the moment of the turn
MARKS = {'him': 'him', 'fire': 'home fire', 'raider': 'machine', 'north': 'north letter'}


def mapparts(t):
    c = (T.RCX, T.RCY, T.RR, T.TUBE, D, 3)
    for g, v in zip(MAPS, ('near', 'far')):
        ls, seen = [], {}
        M2.tube(Image.new('RGB', (W, HT)), D, MAPT, view=v, layers=ls)
        for k, a, x, y in ls:
            n = f"map {'glass, ground and faults' if k == 'glass' else MARKS.get(k, k)}"
            seen[n] = seen.get(n, 0) + 1
            n += f' {seen[n]}' if k == 'raider' and v == 'far' else ''
            im, dx, dy = cut(np.asarray(WN.sheet(a)))
            t.put(g, f'{n} ({g[9]})', im, x + dx, y + dy, True)
        t.add(g, f'map crack ({g[9]})', lambda im: M2.crack(im))
    t.add('map on M', 'map feet', lambda im: F.bezel(im, *c, 'feet'))
    t.add('map on M', 'map ring', lambda im: F.bezel(im, *c, 'ring'))
    t.art('map on M', 'map_ring', T.RCX - T.RR, T.RCY - T.RR)


# ---------------------------------------------------------------- the open pack
def panelpart(t, g, n, *b):
    t.add(g, n, lambda im: F.panel(im, *b))


def packparts(t):
    g = 'pack'
    t.art(g, 'pack_panel', S.PX, S.PY)
    panelpart(t, g, 'pack metal', S.PX, S.PY, S.PW, S.PH, D, 71)
    t.add(g, 'pack title', lambda im: F.say(im, S.PX + 18, S.PY + 25, 'pack', 20, WHITE, D, 'l'))
    for i, it in enumerate(F.PACK):
        slot(t, f'{g}/place {i + 1}' + (f', {it[0]}' if it else ', empty'), f'place {i + 1}', S.PX + 12 + i % 5 * S.SP, S.PY + 42 + i // 5 * S.SP, it, 20 + i)
    g = 'made by hand'
    t.art(g, 'hand_panel', 1179, 687)
    panelpart(t, g, 'by hand metal', 1179, 687, 405, 183, D, 73)
    t.add(g, 'by hand title', lambda im: F.say(im, 1197, 710, 'by hand', 20, WHITE, D, 'l'))
    for i, k in enumerate(('axe', 'bench')):
        t.add(f'{g}/make {k}', f'make {k} frame', lambda im: F.well(im, 1195, 729 + i * 66, 373, 60, D, 75 + i, F.DEEP))
        t.add(f'{g}/make {k}', f'make {k} picture', lambda im: F.place(im, k, 1201, 732 + i * 66, 54, D))
        t.add(f'{g}/make {k}', f'make {k} word', lambda im: F.say(im, 1268, 759 + i * 66, k, 22, WHITE, D, 'l'))
    g = 'state list'
    ts = (HOT, HEAT, ROOF)
    t.art(g, 'list_panel', S.LX, S.PY)
    panelpart(t, g, 'state list metal', S.LX, S.PY, S.LW, S.ROWH * 3, D, 78)
    for i, (b, k) in enumerate(zip(ts, ('fed', 'heated', 'sheltered'))):
        Y, p = S.PY + 12 + i * S.ROWH, f'{g}/{k} row'
        state(t, p, k, S.LX + 14, Y, b, i, False)
        t.add(p, k + ' name', lambda im: F.say(im, S.LX + 92, Y + 17, b[0], 24, WHITE, D, 'l'))
        if b[3]:
            t.add(p, k + ' clock tube', lambda im: F.glass(im, S.LX + S.LW - 98, Y + 3, 80, 28, D, 80))
            t.add(p, k + ' clock number', lambda im: T.words(im, S.LX + S.LW - 58, Y + 17.5, clock(b[3]), 24, WHITE, D))
            t.window(p, k + ' row clock', S.LX + S.LW - 98, Y + 3, 80, 28)
        t.add(p, k + ' line', lambda im: F.say(im, S.LX + 92, Y + 47, b[5], 20, (214, 220, 227), D, 'l'))


# ---------------------------------------------------------------- build, then open again and check
BN = {'day': 'white day', 'bliz': 'blizzard, drawn by UI', 'fire': 'night by a fire', 'dark': 'dark night'}
CL, PR = 'climb stamina line, only while he climbs', 'pick-up prompt, only near a thing'


def build(out=OUT):
    C.use('drawn')
    four = [(BN[l], L.back(l)) for l, _ in F.LIGHTS]
    t = Tree()
    backs(t, four + [('he climbs, white day', S.body(D, 'climb', True, .55))])
    hudparts(t, .62, .5, False, 9, 2, 9)
    climb(t), prompt(t)
    t.add('aim', 'aim cross', lambda im: N.cross(im))
    t.save(os.path.join(out, '1_screen_v3.psd'), (CL, PR))

    t = Tree()
    backs(t, four)
    hudparts(t, .8, .5, True, 32, 2, None)
    mapparts(t)
    t.save(os.path.join(out, '2_map_on_M_v3.psd'), MAPS[1:] + ('gun block/injector/injector countdown',))

    t = Tree()
    backs(t, [(BN[l], L.back(l) if l == 'bliz' else S.body(l, 'low', True, .55)) for l, _ in F.LIGHTS])
    hudparts(t, .8, .55, True, 32, 3, 9, False)
    packparts(t)
    t.save(os.path.join(out, '3_open_pack_v3.psd'))


def rows(psd):
    out = []

    def walk(g, path, on):
        for l in g:
            p = path + '/' + l.name if path else l.name
            if l.is_group():
                walk(l, p, on and l.visible)
            else:
                out.append(dict(group=path, name=l.name, left=l.left, top=l.top, width=l.width, height=l.height, shown=bool(on and l.visible)))
    walk(psd, '', True)
    return out


def flat(psd, swap=()):
    """swap: layer or group names to turn over before flattening"""
    for l in psd.descendants():
        if l.name in swap:
            l.visible = not l.visible
    im = psd.composite(force=True, ignore_preview=True).convert('RGB')
    for l in psd.descendants():
        if l.name in swap:
            l.visible = not l.visible
    return im


def views():
    """the same screens put together the other way: by Art's compose.py, straight on the picture"""
    wd = BN['day']
    sw = (DRAWN, REND)

    def climbing():
        im = S.body(D, 'climb', True, .55)
        F.itembar(im, D), F.life(im, D, .62, .5, False)
        for i, b in enumerate((HOT, HEAT, ROOF)):
            F.tile(im, 40 + i * 76, 912, b, D, i + 1)
        F.injector(im, D, 1, 9), F.gun(im, D, 9, 2)
        F.thin(im, D, .62, WHITE, 1022, 620, 5, 150)
        return im

    def prompted():
        im = T.hud(D, cross=False)
        F.prompt(im, D, 1180, 560, 'search', .6)
        return im
    m = dict(n=32, wait=None, hp=.8, plus=True)
    return {'1_screen_v3.psd': [('playing', SET, (), lambda: T.hud(D)), ('climbing', SET, (wd, 'he climbs, white day', CL, 'aim'), climbing), ('with the prompt', SET, (PR, 'aim'), prompted)],
            '2_map_on_M_v3.psd': [('map closed', SET, ('map on M',), lambda: T.hud(D, cross=False, **m))],
            '3_open_pack_v3.psd': [('pack', SET, (), lambda: T.opened(D, [HOT, HEAT, ROOF])), ('pack, drawn metal', 'drawn', sw, lambda: T.opened(D, [HOT, HEAT, ROOF]))]}


def check(tmp):
    """tmp holds the same files with only the item bar moved, as Art's screens have it. Those are compared with Art's; the real ones must be those plus the moves"""
    md = ['# Every layer in the v3 files', '', 'Made by opening each saved file again in code. Lowest layer first. Left and top are in px on a 1920 x 1080 screen.', '']
    pj = os.path.join(OUT, 'positions.json')
    spec = json.load(open(pj, encoding='utf8'))
    for f, ts in views().items():
        p = os.path.join(OUT, f)
        psd, base = PSDImage.open(p), PSDImage.open(os.path.join(tmp, f))
        r, r0 = rows(psd), rows(base)
        spec[f] = r
        names = [q['name'] for q in r]
        assert len(set(names)) == len(names)
        for a, b, la, lb in zip(r, r0, [l for l in psd.descendants() if not l.is_group()], [l for l in base.descendants() if not l.is_group()]):
            MOVE[0] = True
            u = moved(a['group'])
            MOVE[0] = False
            v = moved(a['group'])
            assert a['name'] == b['name'] and (a['left'] - b['left'], a['top'] - b['top']) == (u[0] - v[0], u[1] - v[1]), (a, b)
            pa, pb = np.asarray(la.topil()), np.asarray(lb.topil())
            assert pa.shape == pb.shape and (pa[..., 3] <= pb[..., 3]).all(), a
            WORN[0] = True
            assert np.array_equal(pa, pb) or worn(a['name'], lb.topil()) is not lb.topil() and np.array_equal(pa, np.asarray(worn(a['name'], lb.topil()))), a
            WORN[0] = False
            assert not la.has_mask() and ChannelID.TRANSPARENCY_MASK in [c.id for c in la._record.channel_info], a
        md += [f'## {f}', '', f'{psd.width} x {psd.height}, {len(r)} layers, {os.path.getsize(p) / 1e6:.1f} MB', '', '| Flattened, against the same screen put together by the other code | Biggest difference, of 255 | Pixels off by more than 3 |', '|---|---|---|']
        for n, kind, swap, want in ts:
            C.use(kind)
            if kind == 'drawn':
                S.BARY += 83
            a, b = np.asarray(flat(base, swap), int), np.asarray(want(), int)
            C.use('drawn')
            d = np.abs(a - b).max(-1)
            md.append(f'| {n} | {d.max()} | {(d > 3).sum()} |')
            y, x = np.where(d > 3)
            print(f, n, 'max', d.max(), 'over 3:', len(y), (x.min(), y.min(), x.max(), y.max()) if len(y) else '', flush=True)
        md += ['', '| Group | Layer | Left | Top | Width | Height | Shown |', '|---|---|---|---|---|---|---|']
        md += [f"| {q['group']} | {q['name']} | {q['left']} | {q['top']} | {q['width']} | {q['height']} | {'yes' if q['shown'] else 'hidden'} |" for q in r] + ['']
        if f.startswith('2_'):                          # the pieces of the radar against the radar drawn in one go
            for v, sw in (('near', ()), ('far', ('1 near', '2 wheel out'))):
                want_ = flat(psd, sw + ('map on M',))
                M2.tube(want_, D, MAPT, view=v)
                d = np.abs(np.asarray(flat(psd, sw), int) - np.asarray(want_, int)).max(-1)
                md += ['', f'The radar, {v}: pieces against one drawing, biggest difference {d.max()}, over 3: {(d > 3).sum()} px.']
                print(f, 'radar', v, d.max(), (d > 3).sum(), flush=True)
        flat(psd).save(os.path.join(OUT, f.replace('.psd', '_flattened.png')))
        print(f, len(r), 'layers', os.path.getsize(p) / 1e6, flush=True)
    open(os.path.join(OUT, 'LAYERS_v3.md'), 'w', encoding='utf8').write('\n'.join(md))
    json.dump(spec, open(pj, 'w', encoding='utf8'), indent=1)


if __name__ == '__main__':
    import tempfile
    with tempfile.TemporaryDirectory() as tmp:
        build()
        MOVE[0] = WORN[0] = False
        build(tmp)
        check(tmp)
