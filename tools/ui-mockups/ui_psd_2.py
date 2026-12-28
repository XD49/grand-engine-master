"""UI-PSD-1 v5: the grid screen (UI-GRID-1) in Art's rendered metal and glass (ART-HUD-2) as layered Photoshop files.
   python ui_psd_2.py   -> reports/ui/ui-psd-1/*_v5.psd, opened again, checked against the screens put together by Art's code, and listed
   Read his file back with:  python ui_psd_read.py <his file.psd>
   Art's code and pictures are only read. Places come from the table in ui_grid_1.py."""
import json
import os
import sys
import numpy as np
from PIL import Image
from psd_tools import PSDImage
import ui_psd_1 as P
sys.path.insert(0, os.path.join(P.N.ROOT, 'ArtSource/UI/Hud3D/v03'))
import hud3 as A3                                       # Art's: puts their metal into my grid screens
U = A3.U
import ui_pack_30 as K
PACKMETAL = K.use(A3)                                   # 30 places, and stamina B
from ui_psd_1 import F, S, H, L, M2, WN, WHITE, HOT, HEAT, ROOF, OR, shape, clock, solve, cut
D, G, Q, ST, X5 = 'day', U.G, U.Q, U.ST, U.X5
P.moved = lambda path: (0, 0)                           # the old builder moves the item bar by itself
P.WORN[0] = P.MOVE[0] = False                           # everything drawn by ui_grid_1 is worn already, and stands on the grid already
M2.C.whole = A3.whole                                   # the radar draws itself with Art's first ring: use the one with the dirt pass
KS = ('fed', 'heated', 'sheltered')
CL, PR = 'climb stamina, only while he climbs', 'pick-up prompt, only near a thing'
MAPS = ('map on M/1 near', 'map on M/2 wheel out')


class Tree(P.Tree):
    def add(self, path, name, fn, show=True):
        self.put(path, name, *solve(lambda im: (fn(im), im)[1]), show)

    def metal(self, path, piece, x, y, name=None):
        self.add(path, name or piece.replace('_', ' ') + ' metal', lambda im: A3.whole(im, piece, x, y, D))


    def cutmetal(self, path, piece, x, y, parts, name):
        """Art's one picture, cut in the middle of the gaps, so each place moves with its own metal.
        parts: (group, name, box). What no part takes is the frame. Put together it is the same picture"""
        c, a = A3.sprite(piece)
        pic = np.dstack([c, np.round(a * 255)]).clip(0, 255).astype('uint8')
        x0, y0 = A3.R(x) - A3.PAD[piece], A3.R(y) - A3.PAD[piece]
        rest, out = pic.copy(), []
        for g, n, (bx, by, bw, bh) in parts:
            s = np.s_[max(by - 3 - y0, 0):max(by + bh + 3 - y0, 0), bx - 3 - x0:bx + bw + 3 - x0]
            out.append((g, n, pic[s].copy(), bx - 3, max(by - 3, y0)))
            rest[s][..., 3] = 0
        for g, n, q, qx, qy in [(path, name, rest, x0, y0)] + out:
            im, dx, dy = cut(q)
            self.put(g, n, im, qx + dx, qy + dy, True)


def orange(b):
    return (240, 150, 58) if b[2] == OR else (222, 230, 238)


def shade(t, g, n, x, y, w, h):
    t.add(g, n + ' shade', lambda im: L.put(im, x + 1, y + 1, np.zeros((h - 2, w - 2, 3)), np.full((h - 2, w - 2), .26)))


def slot(t, g, n, x, y, it, key='', dx=0, dy=0):
    if not it:
        shade(t, g, n, x, y, Q, Q)
    else:
        t.add(g, f'{n} {it[0]} picture', lambda im: U.pic(im, it[0], x + 5, y + (3 if len(it) > 2 else 5), Q - 10, D))
        if it[1] > 1:
            t.add(g, n + ' count', lambda im: U.text(im, 'item count', str(it[1]), WHITE, D, None, dx, dy))
        if len(it) > 2:
            def wear(im):
                d = F.ImageDraw.Draw(im)
                d.rectangle([x + 6, y + Q - 9, x + Q - 7, y + Q - 5], fill=(22, 24, 27))
                d.rectangle([x + 7, y + Q - 8, x + 7 + int((Q - 15) * it[2]), y + Q - 6], fill=tuple(int(v * .9) for v in WHITE))
            t.add(g, n + ' wear line', wear)
    if key:
        t.add(g, n + ' key number', lambda im: U.text(im, 'key number', key, (222, 228, 234), D, None, dx, dy))


def vessel(t, g, k, share, low, ice):
    """share: what is shown. low: the level of the hidden low liquid"""
    x, y, w, h = U.BOX[k + '_tube']
    t.add(g, f'{k} liquid', lambda im: A3.liquid(im, f'liquid_{k}', x, y + h / 2 - A3.TB, D, share, A3.TL))
    t.add(g, f'{k} liquid, low', lambda im: A3.liquid(im, f'liquid_{k}_low', x, y + h / 2 - A3.TB, D, low, A3.TL), False)
    t.add(g, f'{k} glass', lambda im: A3.whole(im, 'glass_' + k, x, y, D))
    start = lambda s: A3.TL * (s if k == 'warmth' else max(s, .5))
    t.add(g, f'{k} frost', lambda im: A3.frost(im, x, y, D, start(share), .75 if k == 'warmth' else .8), ice)
    t.add(g, f'{k} frost, low', lambda im: A3.frost(im, x, y, D, start(low), 1 if k == 'warmth' else .8), False)


def hudparts(t, hp, warm, healing, warming, n, spare, wait, states=True):
    g = 'item bar'
    gs = [f'{g}/slot {i + 1}' + (f', {it[0]}' if it else ', empty') for i, it in enumerate(F.BAR)]
    t.cutmetal(g, 'item_bar', *U.BOX['item_bar'][:2], [(gs[i], f'slot {i + 1} metal', (X5 + i * ST, 1011, Q, Q)) for i in range(10)], 'item bar frame metal')
    for i, it in enumerate(F.BAR):
        slot(t, gs[i], f'slot {i + 1}', X5 + i * ST, 1011, it, str((i + 1) % 10), i * ST)
    t.add(g + '/in his hand', 'selection marker', lambda im: A3.whole(im, 'slot_selected', X5, 1011, D))
    g = 'life and warmth'
    t.metal(g, 'life_block', 0, 1005)
    vessel(t, g + '/life tube', 'life', hp, .2, False), vessel(t, g + '/warmth tube', 'warmth', warm, .2, True)
    for k, m, on in (('healing', H.mask([H.R(35, 4, 65, 96), H.R(4, 35, 96, 65)], 15, 15, 100, 100), healing), ('warming', shape('flame', 17, 15, 17, -1, 0), warming)):
        x, y = U.BOX[k + '_plate'][:2]
        for s, c in (('dark', (92, 97, 104)), ('lit', (240, 150, 58) if k == 'warming' else WHITE)):
            t.add(g, f'{k} sign, {s}', lambda im: U.sign(im, m, x + 3, y + (3 if k == 'healing' else 2), c, D, k + '_plate'), on == (s == 'lit'))
    g, a = 'gun', U.BOX['gun_well']
    t.metal(g, 'gun_block', U.RX, 1005)
    t.add(g, 'rifle picture', lambda im: U.pic(im, 'rifle_side', a[0] + 6, a[1] + 3, 118, D))
    for v in (9, 32):
        t.add(g, f'rounds number {v}' + (', low' if v < 11 else ''), lambda im: U.text(im, 'rounds', str(v), F.RD if v < 11 else WHITE, D, f'rounds number {v}', glass=True), v == n)
    t.add(g, 'spare magazine picture', lambda im: U.sign(im, H.ammomask('mag', .55), a[0] + 98, a[1] + 28, (222, 230, 238), D, 'spare'))
    t.add(g, 'spare magazine number', lambda im: U.text(im, 'spare magazines', str(spare), WHITE, D))
    g, (x, y, w, h) = 'injector', U.BOX['injector']
    t.metal('gun', 'injector_feet', x, y, 'injector feet')         # hides with the gun: without it they stand on nothing
    t.metal(g, 'injector_tile', x, y)
    for s, f in (('waiting', .6), ('ready', 1.0)):
        t.add(g, 'injector picture, ' + s, lambda im: U.pic(im, 'injector', x + 9, y + 9, 50, D, f), bool(wait) == (s == 'waiting'))
    t.add(g, 'injector count', lambda im: U.text(im, 'injector count', '1', WHITE, D))
    clockparts(t, g + '/injector countdown', 'injector', clock(wait or 9))
    for i, (b, k) in enumerate(zip((HOT, HEAT, ROOF), KS) if states else ()):
        g, X = 'states/' + k, i * ST
        t.metal(g, 'tile_' + 'abc'[i], X, 930, k + ' metal')
        t.add(g, k + ' picture', lambda im: U.sign(im, shape(b[1], 42, Q, Q, 13, 13), X, 930, orange(b), D, f'state {b[1]}'))
        if b[3]:
            clockparts(t, g + '/fed clock', 'fed', clock(b[3]))


def clockparts(t, g, k, s):
    x, y = U.BOX[k + '_clock'][:2]
    t.metal(g, 'clock_tab', x, y, k + ' clock metal')
    t.add(g, k + ' clock number', lambda im: U.text(im, k + ' clock', s, WHITE, D, f'{k}_clock clock number', glass=True))


def climbs(t):
    """the glass by his hands: option B, decided 12-23"""
    t.metal(CL, 'stamina_hand', 1025, 623)
    for s, low, on in ((.62, '', True), (.22, '_low', False)):
        t.add(CL, 'stamina hand liquid' + ', low' * bool(low), lambda im: A3.liquid(im, 'liquid_hand' + low, 1035 - 4.8, 633, D, s, 138, True), on)
    t.add(CL, 'stamina hand glass', lambda im: A3.whole(im, 'glass_hand', 1028, 633, D))


def prompt(t):
    x, y, w, h = U.BOX['prompt_plate']
    t.metal(PR, 'prompt_plate', x, y)
    t.add(PR, 'prompt key letter', lambda im: U.text(im, 'prompt key', 'F', WHITE, D))
    t.add(PR, 'prompt word', lambda im: U.text(im, 'prompt word', 'search', WHITE, D))
    x, y, w, h = U.BOX['hold_bar']
    t.metal(PR, 'hold_bar', x, y)
    q = int((w - 12) * .6)
    t.add(PR, 'hold bar fill', lambda im: L.put(im, x + 6, y + 5, np.ones((5, q, 3)) * np.array(WHITE), .75 + .25 * WN.cloud(q, 5, 9, 4)))


def mapparts(t):
    for g, v in zip(MAPS, ('near', 'far')):
        ls, seen = [], 0
        M2.tube(Image.new('RGB', (P.W, P.HT)), D, P.MAPT, view=v, layers=ls)
        for k, a, x, y in ls:
            n = f"map {'glass, ground and faults' if k == 'glass' else P.MARKS.get(k, k)}"
            if k == 'raider' and v == 'far':
                seen += 1
                n += f' {seen}'
            im, dx, dy = cut(np.asarray(WN.sheet(a)))
            t.put(g, f'{n} ({g[9]})', im, x + dx, y + dy, True)
        t.add(g, f'map crack ({g[9]})', M2.crack)
    t.metal('map on M', 'map_ring', *U.BOX['map_ring'][:2])


def packparts(t):
    g = 'open pack'
    ps = [f'{g}/place {i + 1}' + (f', {K.PACK[i][0]}' if i < len(K.PACK) else ', empty') for i in range(30)]
    parts = [(f'{g}/{k} title', f'{k} title metal', U.BOX[b]) for k, b in (('by hand', 'hand_title'), ('pack', 'pack_title'))]
    parts += [(f'{g}/make {k}', f'make {k} metal', (X5 + i * 5 * ST, 663, 369, Q)) for i, k in enumerate(K.HAND)]
    parts += [(ps[i], f'place {i + 1} metal', (X5 + i % 10 * ST, 780 + i // 10 * ST, Q, Q)) for i in range(30)]
    t.cutmetal(g, 'pack_panel', *U.BOX['open_panel'][:2], parts, 'pack frame metal')
    for k in ('pack title', 'by hand title'):
        t.add(f'{g}/{k}', k, lambda im: U.text(im, k, k[:-6], WHITE, D))
    for kg in (196, 540):
        t.add(g + '/pack title', 'pack weight' + ', too heavy' * (kg > 500), lambda im: U.text(im, 'pack weight', f'{kg} / 500', K.OVER if kg > 500 else WHITE, D), kg < 500)
    for i in range(30):
        dx, dy = i % 10 * ST, i // 10 * ST
        slot(t, ps[i], f'place {i + 1}', X5 + dx, 780 + dy, K.PACK[i] if i < len(K.PACK) else None, '', dx, 780 + dy - 1011)
    for i, k in enumerate(K.HAND):
        n, x = f'make {k}', X5 + i * 5 * ST
        t.add(f'{g}/{n}', n + ' picture', lambda im: U.pic(im, k, x + 6, 668, 59, D))
        t.add(f'{g}/{n}', n + ' word', lambda im: U.text(im, 'by hand word', k, WHITE, D, dx=i * 5 * ST))
    g = 'state list'
    t.cutmetal(g, 'list_panel', *U.BOX['list_panel'][:2], [(f'{g}/{k} row', k + ' row metal', (6, 780 + i * ST, 432, Q)) for i, k in enumerate(KS)], 'state list frame metal')
    for i, (b, k) in enumerate(zip((HOT, HEAT, ROOF), KS)):
        p = f'{g}/{k} row'
        t.add(p, k + ' picture', lambda im: U.sign(im, shape(b[1], 42, Q, Q, 13, 13), 3, 780 + i * ST, orange(b), D, f'list {b[1]}'))
        t.add(p, k + ' name', lambda im: U.text(im, 'state name', b[0], WHITE, D, dy=i * ST))
        t.add(p, k + ' line', lambda im: U.text(im, 'state line', U.NEWLINE[b[0]], WHITE, D, dy=i * ST))
        if b[3]:
            t.add(p, k + ' row clock number', lambda im: U.text(im, 'list clock', clock(b[3]), WHITE, D, 'list clock number', glass=True))


FILES = ('1_screen_v5.psd', '2_map_on_M_v5.psd', '3_open_pack_v5.psd', '4_climbing_v5.psd')
CLIMB = 'he climbs, white day'
ONLY = [f for f in FILES if f[0] in ''.join(sys.argv[1:])]      # python ui_psd_2.py 4 -> writes that file only; the check reads all


def build():
    four = [(P.BN[l], L.back(l)) for l, _ in F.LIGHTS]
    for f in ONLY or FILES:
        t = Tree()
        pics = four + [(CLIMB, S.body(D, 'climb', True, .55))] if f[0] == '1' else [(CLIMB, S.body(D, 'climb', True, .55))] if f[0] == '4' else four if f[0] == '2' else [(P.BN[l], L.back(l) if l == 'bliz' else S.body(l, 'low', True, .55)) for l, _ in F.LIGHTS]
        for i, (n, im) in enumerate(pics):
            t.put('background', n, im.convert('RGBA'), 0, 0, i == 0)
        if f[0] == '1':
            hudparts(t, .62, .5, False, True, 9, 2, 9)
            climbs(t), prompt(t)
            t.add('aim', 'aim cross', lambda im: im.paste(P.N.cross(im)))
        elif f[0] == '4':                               # stamina B showing, in the only picture where it belongs
            hudparts(t, .62, .5, False, True, 9, 2, 9)
            climbs(t)
        elif f[0] == '2':
            hudparts(t, .8, .5, True, True, 32, 2, None)
            mapparts(t)
        else:
            hudparts(t, .8, .55, True, True, 32, 3, 9, False)
            packparts(t)
        t.save(f, ('' if f[0] == '4' else CL, PR, MAPS[1], 'injector/injector countdown' if f[0] == '2' else ''))
        print('saved', f, flush=True)


def views():
    s = U.screen
    tube = M2.tube

    def far():
        M2.tube = lambda *a: tube(*a, view='far')
        im = s(*m)
        M2.tube = tube
        return im

    def heavy():
        K.kg_[0] = 540
        im = s(*pk)
        K.kg_[0] = K.KG
        return im
    pk = (D, 'pack', .8, .55, True, True, 32, 3, 9)
    low = ('life liquid', 'life liquid, low', 'warmth liquid', 'warmth liquid, low', 'warmth frost', 'warmth frost, low', 'warming sign, dark', 'warming sign, lit')
    m = (D, 'map', .8, .5, True, True, 32, 2, None)
    return {FILES[3]: [('climbing', (), lambda: s(D, 'climb'))], FILES[0]: [('playing', (), lambda: s(D)), ('low', low, lambda: s(D, 'play', .2, .2, False, False)), ('with the prompt', (PR,), lambda: s(D, 'prompt')), ('climbing', (P.BN[D], CLIMB, 'aim', CL), lambda: s(D, 'climb'))],
            FILES[1]: [('map, near', (), lambda: s(*m)), ('map, wheeled out', ('1 near', '2 wheel out'), far)], FILES[2]: [('pack', (), lambda: s(*pk)), ('pack, too heavy', ('pack weight', 'pack weight, too heavy'), heavy)]}


def check():
    md = ['# Every layer in the v5 files', '', 'Made by opening each saved file again in code. Lowest layer first. Left and top are in px on a 1920 x 1080 screen. Rendered metal has its shadow and frost in the picture, so it is larger than its box in the grid table.', '']
    pj = os.path.join(P.OUT, 'positions.json')
    spec = json.load(open(pj, encoding='utf8'))
    bad = []
    for f, ts in views().items():
        p = os.path.join(P.OUT, f)
        psd = PSDImage.open(p)
        r = spec[f] = P.rows(psd)
        assert len({q['name'] for q in r}) == len(r)
        assert not any(l.has_mask() for l in psd.descendants())
        md += [f'## {f}', '', f'{psd.width} x {psd.height}, {len(r)} layers, {os.path.getsize(p) / 1e6:.1f} MB', '', "| Flattened, against the same screen put together by Art's code | Biggest difference, of 255 | Pixels off by more than 3 |", '|---|---|---|']
        for n, swap, want in ts:
            a, b = P.flat(psd, swap), want().convert('RGB')
            d = np.abs(np.asarray(a, int) - np.asarray(b, int)).max(-1)
            y, x = np.where(d > 3)
            print(f, n, 'max', d.max(), 'over 3:', len(y), (x.min(), y.min(), x.max(), y.max()) if len(y) else '', flush=True)
            md.append(f'| {n} | {d.max()} | {len(y)} |')
            bad += [n] if len(y) else []
            if swap == ():
                a.save(os.path.join(P.OUT, f.replace('.psd', '_flattened.png')))
        md += ['', '| Group | Layer | Left | Top | Width | Height | Shown |', '|---|---|---|---|---|---|---|']
        md += [f"| {q['group']} | {q['name']} | {q['left']} | {q['top']} | {q['width']} | {q['height']} | {'yes' if q['shown'] else 'hidden'} |" for q in r] + ['']
        print(f, len(r), 'layers', round(os.path.getsize(p) / 1e6, 1), 'MB', flush=True)
    open(os.path.join(P.OUT, 'LAYERS_v5.md'), 'w', encoding='utf8').write('\n'.join(md))
    json.dump(spec, open(pj, 'w', encoding='utf8'), indent=1)
    print('pack metal:', PACKMETAL)
    print('differs:', bad or 'nowhere')


if __name__ == '__main__':
    if 'check' not in sys.argv:
        build()
    check()
