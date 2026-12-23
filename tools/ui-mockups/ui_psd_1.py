"""UI-PSD-1: the UI-FRAME-1 screen as layered Photoshop files, for the director to move about.
   python ui_psd_1.py        -> reports/ui/ui-psd-1/*.psd, then reopens each one, checks it and writes the lists
   Read his file back with:  python ui_psd_read.py <his file.psd>"""
import json
import os
import sys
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


class Tree:
    """groups and layers, lowest first"""
    def __init__(self):
        self.items, self.names = [], set()

    def add(self, path, name, fn, show=True):
        assert name not in self.names, name
        self.names.add(name)
        self.items.append((path, name, *(solve(fn) if callable(fn) else (fn, 0, 0)), show))

    def save(self, file, hidden=()):
        psd = PSDImage.new('RGB', (W, HT))
        made = {}

        def group(path):
            if path not in made:
                up, _, n = path.rpartition('/')
                g = psd.create_group(name=n)
                if up:
                    group(up).append(g)
                g.visible = path not in hidden
                made[path] = g
            return made[path]
        for path, name, im, x, y, show in self.items:
            g = group(path)
            l = clear(g, im, name, x, y)
            l.visible = show
        psd.save(os.path.join(OUT, file))


# ---------------------------------------------------------------- the parts
def backs(t, pics):
    """pics: name, picture. The first one is on"""
    for i, (n, im) in enumerate(pics):
        t.add('background', n, im.convert('RGB'), i == 0)


def life(t, hp, ice, plus):
    g = 'life bar'
    for n, k in (('life bar metal', 'metal'), ('life bar slot', 'back'), ('life red', 'fill'), ('life slot shadow', 'shadow'), ('ice in the slot', 'frost'), ('ice on the metal', 'rim')):
        def fn(im, k=k):
            a = np.asarray(F.v05(hp, ice, 1, k), float)
            F.put(im, 36, 1016 - 24, a[..., :3], a[..., 3] / 255)
        t.add(g, n, fn)
    t.add(g, 'healing plus metal', lambda im: F.bracket(im, 401, 1016, 24, 24, D, 8, None))
    m = H.mask([H.R(35, 4, 65, 96), H.R(4, 35, 96, 65)], 14, 14, 100, 100)
    t.add(g, 'healing plus dark', lambda im: F.paint(im, m, 406, 1021, (62, 66, 72), D), not plus)
    t.add(g, 'healing plus lit', lambda im: F.paint(im, m, 406, 1021, WHITE, D), plus)


def clockparts(t, g, n, cx, cy, s, seed, show=True):
    t.add(g, n + ' clock metal', lambda im: F.bracket(im, cx - 37, cy - 14, 74, 28, D, seed, None, 4))
    t.add(g, n + ' clock tube', lambda im: F.glass(im, cx - 32, cy - 9, 64, 19, D, seed))
    t.add(g, n + ' clock number', lambda im: T.words(im, cx, cy + .5, s, 19, WHITE, D))


def state(t, path, n, x, y, b, seed, time=True):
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
    t.add(g, 'item bar steel', lambda im: F.bracket(im, S.BARX - 9, S.BARY - 6, S.SP * 10 - 6 + 18, S.SL + 12, D, 11))
    for i, it in enumerate(F.BAR):
        slot(t, f'{g}/slot {i + 1}' + (f', {it[0]}' if it else ', empty'), f'slot {i + 1}', S.BARX + i * S.SP, S.BARY, it, i, str((i + 1) % 10), i == 0)

    def sel(im):
        q = S.SL
        m = np.zeros((q, q))
        m[:3], m[-3:], m[:, :3], m[:, -3:] = 1, 1, 1, 1
        F.put(im, S.BARX, S.BARY, np.ones((q, q, 3)) * np.array((226, 233, 240)), m * F.box(q, q, 3))
    t.add(g, 'selection marker', sel)


def injector(t, n, wait):
    x, y, g = H.IX, H.IY, 'gun block/injector'
    t.add(g, 'injector metal', lambda im: (F.bracket(im, x, y, 64, 64, D, 51, None), F.well(im, x + 5, y + 5, 54, 54, D, 52))[0])
    t.add(g, 'injector picture, waiting', lambda im: F.place(im, 'injector', x + 4, y + 5, 46, D, faint=.45), bool(wait))
    t.add(g, 'injector picture, ready', lambda im: F.place(im, 'injector', x + 4, y + 5, 46, D), not wait)
    t.add(g, 'injector count tube', lambda im: F.glass(im, x + 34, y + 32, 24, 26, D, 53))
    t.add(g, 'injector count', lambda im: T.words(im, x + 46, y + 45.5, str(n), 22, WHITE, D))
    clockparts(t, g + '/injector countdown', 'injector', x + 27, y - 17, clock(wait or 9), 77)


def gun(t, n, spare):
    x, y, g = H.GX, H.GY, 'gun block/gun'
    t.add(g, 'gun metal', lambda im: F.bracket(im, x, y, H.GW, H.GH, D, 23, 'corners'))
    t.add(g, 'gun picture well', lambda im: F.well(im, x + 12, y + 10, 172, 84, D, 24))
    t.add(g, 'rifle picture', lambda im: F.place(im, 'rifle_side', x + 18, y + 14, 160, D, True))
    t.add(g, 'spare magazine picture', lambda im: F.paint(im, H.ammomask('mag', .8), x + 22, y + 66, (222, 230, 238), D))
    t.add(g, 'spare magazine number', lambda im: F.say(im, x + 50, y + 79, str(spare), 28, WHITE, D, 'l'))
    t.add(g, 'rounds tube', lambda im: F.glass(im, x + 194, y + 12, 106, 80, D, 25))
    for v in (9, 32):
        t.add(g, f'rounds number {v}' + (', low' if v < 11 else ''), lambda im, v=v: T.words(im, x + H.GW - 18, y + 52, str(v), H.BIG, F.RD if v < 11 else WHITE, D, 'r', True), v == n)


def climb(t):
    g = 'climb stamina line, only while he climbs'
    x, y, w, h = 1022, 620, 5, 150
    t.add(g, 'climb line metal', lambda im: (F.bracket(im, x - 4, y - 4, w + 8, h + 8, D, 9, None, 3), F.well(im, x, y, w, h, D, 10, F.DEEP, 1))[0])
    for n, s, c, on in (('climb line fill', .62, WHITE, True), ('climb line fill, low', .2, (226, 70, 56), False)):
        t.add(g, n, lambda im, s=s, c=c: F.put(im, x, y + h - int(h * s), np.ones((int(h * s), w, 3)) * np.array(c), np.ones((int(h * s), w))), on)


def prompt(t):
    g = 'pick-up prompt, only near a thing'
    x, y, s = 1180, 560, 'search'
    w = int(F.ImageFont.truetype(S.B612, 26).getlength(s)) + 80
    a = int(x - w / 2)
    t.add(g, 'prompt metal', lambda im: (F.bracket(im, a, y - 24, w, 48, D, 31, None), F.well(im, a + 5, y - 19, w - 10, 38, D, 32))[0])
    t.add(g, 'prompt key metal', lambda im: F.bracket(im, a + 10, y - 15, 30, 30, D, 33, None, 4))
    t.add(g, 'prompt key letter', lambda im: F.say(im, a + 25, y, 'F', 20, WHITE, D))
    t.add(g, 'prompt word', lambda im: F.say(im, a + 52, y, s, 26, WHITE, D, 'l'))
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


# ---------------------------------------------------------------- the map: catch every brush stroke of the real drawing code, then name them
def strokes(draw):
    """what draw() puts down, in order: a list of (is it a mark, its strokes)"""
    ops, inmark = [], [None]
    put, mark, bez = T.put, T.mark, T.bezel

    def p(im, *a):
        if inmark[0] is None:
            ops.append((False, [a]))
        else:
            ops[inmark[0]][1].append(a)

    def m(*a, **k):
        ops.append((True, []))
        inmark[0] = len(ops) - 1
        mark(*a, **k)
        inmark[0] = None
    T.put, T.mark, T.bezel = p, m, lambda *a, **k: None
    try:
        draw(Image.new('RGB', (W, HT)))
    finally:
        T.put, T.mark, T.bezel = put, mark, bez
    return ops


def mapview(t, g, draw, plain, marks):
    ops = strokes(draw)
    a, b = iter(plain), iter(marks)
    for is_mark, st in ops:
        t.add(g, f'{next(b) if is_mark else next(a)} ({g.split("/")[-1][:1]})', lambda im, st=st: [L.put(im, *s) for s in st] and im)
    assert next(a, None) is None and next(b, None) is None, g


MAPS = ('map on M/1 near, the sweep', 'map on M/2 near, steady', 'map on M/3 far, the sweep', 'map on M/4 far, steady')


def mapparts(t):
    c = (T.RCX, T.RCY, T.RR, T.TUBE, D, 3)
    t.add('map on M', 'map feet', lambda im: F.bezel(im, *c, 'feet'))
    t.add('map on M', 'map glass', lambda im: F.bezel(im, *c, 'glass'))
    near = [f'{k}' for k in ('map fire', 'map wreck', 'map metal', 'map sled', 'map warm thing', 'map raider', 'map him', 'map north')]
    # his own list of things, in the order the drawing code has them
    k1 = {'fire': 'fire', 'wreck': 'wreck', 'metal': 'metal', 'sled': 'sled', 'warm': 'warm thing', 'raider': 'raider', 'mast': 'mast'}
    near = ['map ' + k1[k] for k, mx, mz in T.NEAR[D] if np.hypot(mx, mz) <= 80] + ['map him', 'map north letter']
    mapview(t, MAPS[0], lambda im: T.scope(im, D, 'sweep', T.NEAR[D], 322, at=T.AT[D]), ['map range rings', 'map sweep light', 'map ground lines', 'map sweep arm'], near)
    mapview(t, MAPS[1], lambda im: T.scope(im, D, 'steady', T.NEAR[D], 322, at=T.AT[D]), ['map range rings', 'map ground lines'], near)
    far, seen = [], {}
    for k, *_ in T.THINGS + [('raider',)] * 3:
        seen[k] = seen.get(k, 0) + 1
        far.append(f'map {k1[k]} {seen[k]}')
    tail = ['map him', 'map north letter', 'map scale line', 'map scale text']
    mapview(t, MAPS[2], lambda im: T.bigmap(im, D, 'sweep'), ['map ground', 'map what he hears'], far[:-2] + tail)
    mapview(t, MAPS[3], lambda im: T.bigmap(im, D, 'steady'), ['map ground'], far + tail)
    t.add('map on M', 'map ring', lambda im: F.bezel(im, *c, 'ring'))


# ---------------------------------------------------------------- the open pack
def panelpart(t, g, n, *b):
    t.add(g, n, lambda im: F.panel(im, *b))


def packparts(t):
    g = 'pack'
    panelpart(t, g, 'pack metal', S.PX, S.PY, S.PW, S.PH, D, 71)
    t.add(g, 'pack title', lambda im: F.say(im, S.PX + 18, S.PY + 25, 'pack', 20, WHITE, D, 'l'))
    for i, it in enumerate(F.PACK):
        slot(t, f'{g}/place {i + 1}' + (f', {it[0]}' if it else ', empty'), f'place {i + 1}', S.PX + 12 + i % 5 * S.SP, S.PY + 42 + i // 5 * S.SP, it, 20 + i)
    g = 'made by hand'
    panelpart(t, g, 'by hand metal', 1179, 687, 405, 183, D, 73)
    t.add(g, 'by hand title', lambda im: F.say(im, 1197, 710, 'by hand', 20, WHITE, D, 'l'))
    for i, k in enumerate(('axe', 'bench')):
        t.add(f'{g}/make {k}', f'make {k} frame', lambda im: F.well(im, 1195, 729 + i * 66, 373, 60, D, 75 + i, F.DEEP))
        t.add(f'{g}/make {k}', f'make {k} picture', lambda im: F.place(im, k, 1201, 732 + i * 66, 54, D))
        t.add(f'{g}/make {k}', f'make {k} word', lambda im: F.say(im, 1268, 759 + i * 66, k, 22, WHITE, D, 'l'))
    g = 'state list'
    ts = (HOT, HEAT, ROOF)
    panelpart(t, g, 'state list metal', S.LX, S.PY, S.LW, S.ROWH * 3, D, 78)
    for i, (b, k) in enumerate(zip(ts, ('fed', 'heated', 'sheltered'))):
        Y, p = S.PY + 12 + i * S.ROWH, f'{g}/{k} row'
        state(t, p, k, S.LX + 14, Y, b, i, False)
        t.add(p, k + ' name', lambda im: F.say(im, S.LX + 92, Y + 17, b[0], 24, WHITE, D, 'l'))
        if b[3]:
            t.add(p, k + ' clock tube', lambda im: F.glass(im, S.LX + S.LW - 98, Y + 3, 80, 28, D, 80))
            t.add(p, k + ' clock number', lambda im: T.words(im, S.LX + S.LW - 58, Y + 17.5, clock(b[3]), 24, WHITE, D))
        t.add(p, k + ' line', lambda im: F.say(im, S.LX + 92, Y + 47, b[5], 20, (214, 220, 227), D, 'l'))


# ---------------------------------------------------------------- build, then open again and check
BN = {'day': 'white day', 'bliz': 'blizzard, drawn by UI', 'fire': 'night by a fire', 'dark': 'dark night'}
CL, PR = 'climb stamina line, only while he climbs', 'pick-up prompt, only near a thing'


def build():
    F.metal()
    four = [(BN[l], L.back(l)) for l, _ in F.LIGHTS]
    t = Tree()
    backs(t, four + [('he climbs, white day', S.body(D, 'climb', True, .55))])
    hudparts(t, .62, .5, False, 9, 2, 9)
    climb(t), prompt(t)
    t.add('aim', 'aim cross', lambda im: N.cross(im))
    t.save('1_screen.psd', (CL, PR))

    t = Tree()
    backs(t, four)
    hudparts(t, .8, .5, True, 32, 2, None)
    mapparts(t)
    t.save('2_map_on_M.psd', MAPS[1:] + ('gun block/injector/injector countdown',))

    t = Tree()
    backs(t, [(BN[l], L.back(l) if l == 'bliz' else S.body(l, 'low', True, .55)) for l, _ in F.LIGHTS])
    hudparts(t, .8, .55, True, 32, 3, 9, False)
    packparts(t)
    t.save('3_open_pack.psd')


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


def check():
    F.metal()
    wd = BN['day']

    def climbing():
        im = S.body(D, 'climb', True, .55)
        F.itembar(im, D), F.life(im, D, .62, .5, False)
        for i, b in enumerate((HOT, HEAT, ROOF)):
            F.tile(im, 40 + i * 76, 912, b, D, i + 1)
        F.injector(im, D, 1, 9), F.gun(im, D, 9, 2)
        F.thin(im, D, .62, WHITE, 1022, 620, 5, 150)
        return im
    near = [m.split('/')[-1] for m in MAPS]
    prompted = T.hud(D, cross=False)
    F.prompt(prompted, D, 1180, 560, 'search', .6)
    tests = {'1_screen.psd': [('as saved: white day', (), lambda: T.hud(D)), ('blizzard', (wd, BN['bliz']), lambda: T.hud('bliz')),
                              ('climbing', (wd, 'he climbs, white day', CL, 'aim'), climbing), ('with the prompt', (PR, 'aim'), lambda: prompted)],
             '2_map_on_M.psd': [('as saved: near, the sweep', (), lambda: T.mapped(D))] + [
                 (n[2:], (near[0], n), lambda k=k: T.hud(D, n=32, wait=None, hp=.8, plus=True, **k)) for n, k in zip(near[1:], (dict(near='steady'), dict(far='sweep'), dict(far='steady')))],
             '3_open_pack.psd': [('as saved: white day', (), lambda: T.opened(D, [HOT, HEAT, ROOF]))]}
    md = ['# Every layer in the three files', '', 'Made by opening each saved file again in code. Lowest layer first. Left and top are in px on a 1920 x 1080 screen.', '']
    spec = {}
    for f, ts in tests.items():
        p = os.path.join(OUT, f)
        psd = PSDImage.open(p)
        r = rows(psd)
        spec[f] = r
        names = [q['name'] for q in r]
        for l in psd.descendants():
            if not l.is_group():
                ids = [c.id for c in l._record.channel_info]
                assert not l.has_mask() and ChannelID.TRANSPARENCY_MASK in ids, (l.name, ids)
        assert len(set(names)) == len(names)
        md += [f'## {f}', '', f'{psd.width} x {psd.height}, {len(r)} layers, {os.path.getsize(p) / 1e6:.1f} MB', '', '| Flattened, against the picture the sheet is made from | Biggest difference, of 255 | Pixels off by more than 3 |', '|---|---|---|']
        for n, swap, want in ts:
            a, b = np.asarray(flat(psd, swap), int), np.asarray(want(), int)
            d = np.abs(a - b).max(-1)
            md.append(f'| {n} | {d.max()} | {(d > 3).sum()} |')
            print(f, n, 'max', d.max(), 'over 3:', (d > 3).sum(), np.argwhere(d > 3)[:3].tolist())
        md += ['', '| Group | Layer | Left | Top | Width | Height | Shown |', '|---|---|---|---|---|---|---|']
        md += [f"| {q['group']} | {q['name']} | {q['left']} | {q['top']} | {q['width']} | {q['height']} | {'yes' if q['shown'] else 'hidden'} |" for q in r] + ['']
        flat(psd).save(os.path.join(OUT, f.replace('.psd', '_flattened.png')))
        print(f, len(r), 'layers', os.path.getsize(p) / 1e6)
    open(os.path.join(OUT, 'LAYERS.md'), 'w', encoding='utf8').write('\n'.join(md))
    json.dump(spec, open(os.path.join(OUT, 'positions.json'), 'w', encoding='utf8'), indent=1)


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    if 'check' not in sys.argv:
        build()
    check()
