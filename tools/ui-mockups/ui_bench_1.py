"""UI-BENCH-1: making things at the bench. Pictures only.   python ui_bench_1.py   -> reports/ui/ui-bench-1/
   The open pack is the approved one, not changed. The bench panel is put together from the same metal of Art's (hud3), only read."""
from ui_scene_1 import *
import ui_pack_30 as K

OUT = out('ui-bench-1')
ST, QQ = 75, 69
PX, PY, PWD = 1464, 390, 456                                      # flush to the right edge, 6 px over the injector's clock
IX = PX + 6
ROWS = PY + 48                                                    # the first row of the list
NEEDS, MAKE = ROWS + 4 * ST, ROWS + 5 * ST
H_ = 48 + 6 * ST
r_ = R
# stand-ins, flat: Art has no picture for these yet
S1.SH['rounds'] = ([np.array([(30, 34), (66, 34), (72, 66), (84, 92), (46, 96), (34, 68)], float), np.array([(34, 28), (40, 8), (46, 28)], float), np.array([(48, 28), (54, 8), (60, 28)], float)], [np.array([(40, 46), (62, 46), (63, 51), (41, 51)], float), np.array([(42, 62), (66, 62), (68, 67), (44, 67)], float)])
S1.SH['powder'] = ([r_(22, 30, 78, 94), r_(36, 14, 64, 26)], [np.vstack([bez((50, 42), (66, 62), (66, 80), (50, 80)), bez((50, 80), (34, 80), (34, 62), (50, 42))])])
S1.SH['metal'] = ([np.array([(8, 40), (40, 14), (62, 26), (94, 22), (90, 66), (58, 88), (34, 74), (12, 82)], float)], [disc(28, 46, 5), disc(76, 40, 5), disc(62, 70, 5)])
S1.SH['cloth'] = ([np.array([(10, 30), (70, 18), (90, 34), (90, 78), (28, 90), (10, 72)], float)], [np.array([(16, 44), (84, 32), (84, 37), (16, 49)], float), np.array([(16, 60), (84, 48), (84, 53), (16, 65)], float)])
S1.SH['reeds'] = ([np.array([(46, 96), (48, 6), (53, 6), (54, 96)], float), np.array([(38, 96), (18, 18), (23, 16), (45, 96)], float), np.array([(56, 96), (76, 16), (81, 18), (64, 96)], float), r_(45, 6, 56, 34), np.array([(15, 20), (24, 16), (32, 42), (23, 45)], float), np.array([(75, 16), (84, 20), (77, 45), (68, 42)], float)], [])
S1.SH['sledge'] = ([np.array([(4, 60), (10, 52), (18, 74), (92, 74), (92, 82), (14, 82)], float), r_(16, 40, 90, 50), r_(26, 50, 34, 74), r_(52, 50, 60, 74), r_(78, 50, 86, 74)], [])
S1.SH['pick'] = ([np.array([(20, 90), (58, 32), (66, 38), (28, 96)], float), np.vstack([bez((22, 22), (50, 4), (84, 24), (92, 66)), bez((92, 66), (74, 40), (52, 26), (22, 22))])], [])
FLAT = {'rounds', 'powder', 'metal', 'cloth', 'reeds', 'sledge', 'pick', 'log'}
# name, result, needs (thing, need), how the words of the button read
REC = [('magazine', 'rounds', [('powder', 1), ('metal', 1)], 'make, 45 rounds'),
       ('warm clothes', 'coat', [('coat', 1), ('cloth', 3)], 'make'),
       ('pickaxe', 'pick', [('metal', 4), ('stick', 2)], 'make'),
       ('sledge', 'sledge', [('log', 4), ('reeds', 6)], 'make')]
HAVE = dict(powder=2, metal=3, coat=1, cloth=5, stick=74, log=1, reeds=2)
PALEC = (222, 230, 238)


def world():
    a = Image.open(OUT + '/_stills/fix6_bench_built_of_4.png').convert('RGB')
    a = clean(a, [(300, 10, 980, 104), (1180, 0, 1280, 34), (0, 478, 400, 690)], 3)
    return a.transpose(Image.FLIP_LEFT_RIGHT).crop((107, 60, 1280, 720)).resize((1920, 1080), LS)


_m = {}


def metal():
    """Art's own pieces: the title and the slots of the pack panel, the rows of the state list, cut on their rails and put together again"""
    if _m:
        return _m[0]
    p = A3.PAD['pack_panel']
    q = A3.PAD['list_panel']
    pk = np.dstack([A3.sprite('pack_panel')[0], A3.sprite('pack_panel')[1] * 255])
    ls = np.dstack([A3.sprite('list_panel')[0], A3.sprite('list_panel')[1] * 255])
    e = min(p, q)
    pk, ls = pk[p - e:pk.shape[0] - (p - e), p - e:pk.shape[1] - (p - e)], ls[q - e:ls.shape[0] - (q - e), q - e:ls.shape[1] - (q - e)]
    six = np.hstack([pk[:, :e + 231], pk[:, -(e + 225):]])
    mid = ls[:, e + 100:e + 300]
    mid = np.dstack([np.asarray(Image.fromarray(mid[..., i].astype('float32')).resize((212, ls.shape[0]), LS)) for i in range(4)])
    ls = np.hstack([ls[:, :e + 100], mid, ls[:, e + 300:]])
    ls = ls[:, ::-1]                                              # the list hangs on the left edge of the screen, this one on the right
    row = lambda i: np.vstack([ls[e + 6 + 75 * i:e + 75 + 75 * i], ls[e + 75:e + 81]])
    a = np.vstack([six[:e + 48], row(1), row(2)[:75], row(1), row(2)[:75], six[e + 240:e + 315], ls[e + 156:]])
    _m[0] = a, e
    return _m[0]


def frame_(im, x, y, w, h, light, a=1.0, t=3):
    m = np.zeros((h, w))
    m[:t], m[-t:], m[:, :t], m[:, -t:] = 1, 1, 1, 1
    L.put(im, x, y, np.zeros((h, w, 3)) + np.array((226, 233, 240)) * T.SMALLM[light], m * a * (.62 + .38 * (WN.cloud(w, h, 7, 5) < .72)))


def thing(im, n, x, y, q, light, on=True):
    if n in FLAT:
        U.sign(im, U.shape(n, q - 14, q, q, 7, 7), x, y, PALEC if on else (118, 124, 132), light, f'thing {n} {q} {on}')
    else:
        U.pic(im, n, x, y, q, light, 1.0 if on else .45)


def words(im, x, y, s, px, light, on=True, side='l'):
    T.words(im, x, y, s, px, WHITE if on else (150, 156, 164), light, side, False, name='bench words')


def need(im, x, y, n, k, have, light):
    ok = have >= k
    thing(im, n, x + 6, y + 3, 57, light, ok)
    words(im, x + QQ - 6, y + 56, str(k) if ok else f'{have}/{k}', 20, light, True, 'r')
    if not ok:                                                    # the same white line as on the price by the ghost and on the signs: this holds him back
        L.put(im, x + 3, y + 3, np.zeros((4, 63, 3)) + np.array((206, 214, 220)) * T.SMALLM[light], np.full((4, 63), .95))


def panel(im, sel, light, have=HAVE, going=None, hover=None):
    a, e = metal()
    L.put(im, PX - e, PY - e, a[..., :3] * A3.dim(light), a[..., 3] / 255)
    words(im, IX + 6, PY + 24, 'bench', 20, light)
    for i, (nm, res, ns, _) in enumerate(REC):
        y = ROWS + i * ST
        ok = all(have[n] >= k for n, k in ns)
        thing(im, res, IX + 6, y + 5, 59, light, ok)
        words(im, IX + 75, y + 35, nm, 24, light, ok)
        if i == sel:
            frame_(im, IX, y, 444, QQ, light)
    nm, res, ns, bt = REC[sel]
    ok = all(have[n] >= k for n, k in ns)
    for j, (n, k) in enumerate(ns):
        need(im, IX + j * ST, NEEDS, n, k, have[n], light)
    if going is not None:
        w = int(436 * going)
        L.put(im, IX + 4, MAKE + 4, np.zeros((61, w, 3)) + np.array((150, 160, 170)) * T.SMALLM[light], .30 + .12 * WN.cloud(w, 61, 9, 4))
        L.put(im, IX + 4, MAKE + 60, np.zeros((5, w, 3)) + np.array(WHITE) * T.SMALLM[light], np.full((5, w), .95))
    if ok or going is not None:
        frame_(im, IX, MAKE, 444, QQ, light, .8, 2)
    words(im, IX + 222, MAKE + 34, bt if ok or going is not None else 'not enough', 24, light, ok or going is not None, 'm')
    return im


PACK0 = list(K.PACK)


def around(im, light, kind, spare, items, hp=.8, warm=.72):
    """the approved screen, open pack or not, on this still"""
    old, ob, pk = L.back, U.S.body, list(K.PACK)
    K.PACK[:] = items
    L.back = U.S.body = lambda *a, **k: im.copy()
    try:
        o = U.screen(light, kind, hp, warm, n=32, spare=spare, wait=None, inj=2, ts=U.STS if kind == 'pack' else [])
    finally:
        L.back, U.S.body = old, ob
        K.PACK[:] = pk
    V.lc(o, ['fire', 'roof', 'fed'], light)
    P.weather(o, 'A', 9 if light == 'day' else 2, (0, 1, 0), light)
    return o


def items(h):
    """what of it lies in the pack: 24 sticks are on the bar, the log is on the ground"""
    return [('stick', 50), ('kindling', 7), ('cobble', 5), ('coat', 1)]


def weight(h, spare):
    """SYS-CARRY-1's weights: the bar 71, 2 injectors, the magazines, then the pack"""
    return round(71 + 2 + spare + 100 + 3.5 + 10 + 5 + h['powder'] * .5 + h['metal'] * 20 + h['cloth'] + h['reeds'] * .5)


def flatpack(im, light, h):
    """things without a picture yet, put into the approved places"""
    for j, n in enumerate(('powder', 'metal', 'cloth', 'reeds')):
        if h[n]:
            x, y = 588 + (4 + j) * ST, 780
            thing(im, n, x + 6, y + 3, 57, light)
            if h[n] > 1:
                words(im, x + QQ - 6, y + 56, str(h[n]), 20, light, True, 'r')
    return im


def edge(im, light):
    """the pieces near the bench that count: a thin pale line around the log that lies there in the still"""
    a = np.asarray(im, float)
    x0, y0, x1, y1 = 1150, 290, 1500, 500
    g = a[y0:y1, x0:x1].mean(-1)
    m = g < np.median(g) * .72
    lb, n = ND.label(m)
    m = lb == 1 + np.argmax(ND.sum(m, lb, range(1, n + 1)))
    m = ND.binary_fill_holes(ND.binary_closing(m, iterations=2))
    r = ND.gaussian_filter((ND.binary_dilation(m, iterations=5) & ~ND.binary_dilation(m, iterations=2)).astype(float), .7)
    im = im.copy()
    L.put(im, x0, y0, np.zeros(m.shape + (3,)) + np.array((236, 240, 244)) * T.SMALLM[light], r * .95)
    return im


def scene(sel, light='day', have=HAVE, going=None, spare=3, glow=False, kind='pack'):
    w = world() if light == 'day' else dusk(world())
    if glow:
        w = edge(w, light)
    K.kg_[0] = weight(have, spare)
    im = around(w, light, kind, spare, items(have))
    K.kg_[0] = K.KG
    if kind == 'pack':
        flatpack(im, light, have)
        panel(im, sel, light, have, going)
    return im


def small(light='day'):
    """the other way: the recipes on the pack's own ten columns, one more row on top of the approved panel"""
    K.kg_[0] = weight(HAVE, 3)
    im = around(world(), light, 'pack', 3, items(HAVE))
    K.kg_[0] = K.KG
    flatpack(im, light, HAVE)
    p = A3.PAD['pack_panel']
    c, a = A3.sprite('pack_panel')
    put = lambda y, s: L.put(im, 582 - p, y, c[s] * A3.dim(light), a[s])
    under = world().crop((582 - p, 540 - p, 582 - p + c.shape[1], 540 + 129))
    im.paste(under, (582 - p, 540 - p))
    put(540 - p, np.s_[:p + 48])                                  # title
    put(588, np.s_[p + 240:p + 315])                              # ten places
    put(657, np.s_[p + 42:p + 48])
    # the old half and half row: names go, needs and the button come
    put(663, np.s_[p + 48:p + 123])
    words(im, 594, 564, 'bench: magazine', 20, light)
    for i, (n, on) in enumerate([('axe', 1), ('bench', 1)] + [(r[1], all(HAVE[q] >= k for q, k in r[2])) for r in REC]):
        thing(im, n, 588 + i * ST + 5, 588 + 5, 59, light, on)
    frame_(im, 588 + 2 * ST, 588, QQ, QQ, light)
    for j, (n, k) in enumerate(REC[0][2]):
        need(im, 588 + j * ST, 663, n, k, HAVE[n], light)
    frame_(im, 963, 663, 369, QQ, light, .8, 2)
    words(im, 963 + 184, 697, 'make, 45 rounds', 24, light, True, 'm')
    return im


MOCK = ['MOCK-UP, not a game screen.', 'World: a real game still, mirrored, cut and blown up 1.6 times.', 'Its test words are painted out. Grey test bench and test body.']


def main():
    after = dict(HAVE, powder=1, metal=2)
    a = scene(0)
    b = scene(3, glow=True)
    c = scene(0, going=.6)
    d = scene(0, have=after, spare=4)
    n = scene(3, 'dark', glow=True)
    old = U.prompt
    U.prompt = lambda i, l, w, h: old(i, l, 'make', .02)
    pr = around(world(), 'day', 'prompt', 3, items(HAVE))
    U.prompt = old
    s = small()
    bx, gb = (1455, 370, 1920, 900), (1455, 700, 1920, 1080)
    half = lambda ims, box, nm: strip([q.crop(box).resize((537, round((box[3] - box[1]) * 537 / (box[2] - box[0]))), LS) for q in ims], nm, 6)
    rows = [
        ('Cons first', NO(), ['The pack, the states and the bench are open together. That covers about a third of the screen.', 'The world does not stop. He does not see a raid that comes from the right.', 'The list has four rows. With a fifth recipe it must scroll.', 'Eight things have no picture yet. I drew flat white stand-ins.', 'The prices are numbers to tune in play. The pickaxe is a proposal from Systems, and its price, 4 metal and 2 sticks, is my guess.']),
        ('At the bench', full(a), ['He clicks the bench. The pack he knows opens, not changed. The bench opens on the right.', 'Top: what he can make. Below: what the chosen one needs. Last: the button.', 'Things he cannot make yet are grey, so he sees what to look for.']),
        ('The panel, larger', half([a, b], bx, ['he has all of it', 'something is missing']), ['Enough: only the price. Not enough: 1/4 and a white line on top, as on the price by a wall.', 'No red. Missing wood is not a danger.']),
        ('What lies near counts', full(b), ['Pack and ground within 5 m count together. So does a box at home.', 'The pieces that count get a thin pale line, also under snow. Here: one log, and the sledge needs four.', 'Wood in the places of the fire never counts and gets no line.']),
        ('One click makes it', half([c, d], bx, ['it fills, 3 s', 'done']), ['One click, no holding. A second click stops it, and nothing is lost. SYS-WRECK-1 says hold for 3 s: this is a change.', 'Its 3 s are for the magazine only. I use them for all four things.', 'Con: one click feels less like work than holding.']),
        ('The answer', strip([q.crop((1383, 885, 1920, 1080)) for q in (a, d)], ['before: 3 spare', 'after: 4 spare'], 6), ['A press clicks, and 3 magazines become 4. Powder and metal go down by one.', 'A change: SYS-WRECK-1 lets the magazine lie on the bench until he takes it. With 6 spare it still does.', 'My proposal, not decided: the coat he wears counts for the clothes.', 'The clothes go on him at once, as today. The sledge stands beside the bench. A pickaxe lands in the pack, or on the bench if the pack is full.', 'A click on "not enough" only gives the dull refused sound.']),
        ('In the pack', strip([q.crop((808, 775, 1345, 855)) for q in (a, d)], ['before', 'after'], 6), []),
        ('Dark night', full(n), ['I darkened the day still by hand.']),
        ('Before the click', full(pr), ['The approved sign by a thing. Its word is "make". He can click or press F.', 'My proposal, not decided: while the sign is up, the click belongs to the bench, and he does not swing the axe. With the gun up to his eye, the click still fires.']),
        ('The other way: all in the pack', full(s), ['The recipes stand on the ten columns of the pack, one row higher. Nothing opens on the right.', 'For it: more world, less mouse. Against it: only the chosen one has a name, and ten is the most.', 'My pick is the list on the right. New players know it from Valheim, and every thing has a name.']),
    ]
    N.sheet('1_the_bench', 'Making things at the bench', 'Pictures only. The world is a real game still. The pack panel (UI-PSD-1 v5) is not changed.', rows, [])
    label(a, 24, 180, MOCK).save(OUT + '/2_bench_1080p.png')
    label(b, 24, 180, MOCK + ['Sledge chosen: the log by the bench counts.']).save(OUT + '/3_missing_1080p.png')
    label(n, 24, 180, MOCK + ['Darkened by hand.']).save(OUT + '/4_night_1080p.png')
    label(s, 24, 180, MOCK + ['The other way, not my pick.']).save(OUT + '/5_other_way_1080p.png')
    for nme, im in (('day', a), ('day short', b), ('night', n)):
        print(nme, 'names', con(im, (IX + 75, ROWS + 20, IX + 230, ROWS + 50)), 'grey name', con(im, (IX + 75, ROWS + 2 * ST + 20, IX + 230, ROWS + 2 * ST + 50)), 'need', con(im, (IX + 30, NEEDS + 44, IX + 66, NEEDS + 68)), 'button', con(im, (IX + 130, MAKE + 20, IX + 310, MAKE + 50)))


if __name__ == '__main__':
    main()
