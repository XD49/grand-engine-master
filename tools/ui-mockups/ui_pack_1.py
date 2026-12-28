"""UI-PACK-1: using the pack. Pictures only.   python ui_pack_1.py   -> reports/ui/ui-pack-1/
   The panel, its places and the bar are the approved ones (v5), not changed. New: how things move in it, the name line, and what he wears."""
import ui_bench_1 as BN
from ui_bench_1 import *

OUT = out('ui-pack-1')
# weights: SYS-CARRY-1 section 5. The flakes are my guess, they are not in that table
KG = dict(stick=2, kindling=.5, cobble=2, reeds=.5, metal=20, powder=.5, cloth=1, tin=1, injector=1, match=0, flare=1, coat=5, flake=1, coal=10, blanket=3, mod=1, part=1, core=10, ration=.5, axe=0)
KIT = 48 + 10 + 8 + 3 + 2 + 3 + 2                                 # the bar as drawn, 3 magazines, 2 injectors
S1.SH['mod'] = ([r_(8, 40, 64, 62), r_(64, 32, 76, 70), r_(76, 44, 94, 58)], [r_(16, 47, 26, 55), r_(32, 47, 42, 55), r_(48, 47, 58, 55)])
S1.SH['part'] = ([np.array([(50 + (44 if i % 4 < 2 else 33) * np.cos(i * np.pi / 16 + .1), 50 + (44 if i % 4 < 2 else 33) * np.sin(i * np.pi / 16 + .1)) for i in range(32)])], [disc(50, 50, 15)])
S1.SH['core'] = ([r_(24, 22, 76, 78), r_(34, 8, 66, 18), r_(34, 82, 66, 92)], [r_(36, 32, 64, 38), r_(36, 46, 64, 52), r_(36, 60, 64, 66)])
S1.SH['blanket'] = ([r_(12, 30, 88, 72)], [r_(28, 30, 32, 72), r_(68, 30, 72, 72), r_(12, 49, 28, 52), r_(72, 49, 88, 52)])
S1.SH['ration'] = ([r_(14, 28, 86, 74)], [r_(22, 36, 78, 41), r_(22, 61, 50, 66)])
S1.SH['face'] = ([np.vstack([bez((50, 6), (92, 6), (92, 60), (50, 94)), bez((50, 94), (8, 60), (8, 6), (50, 6))])], [disc(32, 42, 11), disc(68, 42, 11), r_(40, 68, 60, 73)])
S1.SH['back'] = ([r_(20, 22, 80, 94), r_(36, 8, 64, 16), r_(30, 8, 38, 24), r_(62, 8, 70, 24)], [r_(28, 34, 72, 39), r_(32, 58, 68, 62), r_(32, 82, 68, 86)])
S1.SH['feet'] = ([np.array([(28, 6), (62, 6), (62, 56), (92, 68), (94, 82), (28, 82)], float), r_(26, 86, 95, 94)], [r_(28, 22, 62, 26)])
S1.SH['body'] = ([np.array([(34, 8), (66, 8), (94, 28), (84, 50), (74, 44), (74, 94), (26, 94), (26, 44), (16, 50), (6, 28)], float)], [np.array([(48, 16), (52, 16), (52, 94), (48, 94)], float)])
NEWF = {'mod', 'part', 'core', 'blanket', 'ration', 'coal'}
BN.FLAT |= NEWF
DAY = [('stick', 50), ('metal', 6), ('kindling', 7), ('cobble', 5), ('coat', 1), ('cloth', 5), ('powder', 2), ('reeds', 6), ('part', 10), ('blanket', 1)]
FULL = [('stick', 50), ('kindling', 50), ('cobble', 12), ('coat', 1), ('blanket', 1), ('cloth', 14), ('powder', 9), ('part', 31), ('metal', 4), ('core', 1),
        ('mod', 1), ('mod', 1), ('mod', 1), ('mod', 1), ('mod', 1), ('mod', 1), ('mod', 1), ('mod', 1), ('mod', 1), ('mod', 1),
        ('tin', 10), ('tin', 4), ('flare', 10), ('flare', 5), ('ration', 8), ('reeds', 24), ('coal', 3), ('flake', 6), ('injector', 2), ('injector', 2)]
CL, CR = 588, 780


def kg(items):
    return int(KIT + sum(KG[q[0]] * q[1] for q in items if q) + .5)


def world():
    return Image.open(OUT + '/_stills/see_Survival_Loop.png').convert('RGB')


def at(i):
    return (CL + i % 10 * ST, CR + i // 10 * ST) if i < 30 else (CL + (i - 30) * ST, 1011)


def pack(items, light='day', w=None, held=0):
    """the approved open pack with these things in it"""
    items = list(items)
    K.kg_[0] = kg(items) + held                                   # what he holds with the mouse still counts
    im = around(w or (world() if light == 'day' else dusk(world())), light, 'pack', 3, [q if q and q[0] not in BN.FLAT else None for q in items], 1.0, 1.0)
    K.kg_[0] = K.KG
    for i, q in enumerate(items):
        if q and q[0] in BN.FLAT:
            x, y = at(i)
            thing(im, q[0], x + 6, y + 3, 57, light)
            if q[1] > 1:
                words(im, x + QQ - 6, y + 56, str(q[1]), 20, light, True, 'r')
    return im


def ghost(im, i, name, n, light):
    """a place whose stack is in his hand: the thing stays, faint, until he puts it down"""
    x, y = at(i)
    m = np.full((QQ, QQ), .62)
    L.put(im, x, y, np.zeros((QQ, QQ, 3)) + np.array((40, 42, 45)) * T.SMALLM[light], m)
    frame_(im, x, y, QQ, QQ, light, .7, 2)


ARROW = np.array([(0, 0), (0, 25), (6, 20), (10, 29), (15, 27), (11, 18), (19, 18)], float)


def hand(im, i, name, n, light, dx=0, dy=0, arrow=True):
    """what he holds with the mouse, over a place (or anywhere)"""
    x, y = i if isinstance(i, tuple) else at(i)
    if name:
        thing(im, name, x + dx, y + dy, 72, light)
        if n > 1:
            words(im, x + dx + 72, y + dy + 62, str(n), 20, light, True, 'r')
    if arrow:
        d = ImageDraw.Draw(im)
        q = [(x + (22 if name else 34) + a, y + (14 if name else 30) + b) for a, b in ARROW]
        d.polygon(q, fill=(236, 240, 244), outline=(16, 18, 20))
        d.line(q + q[:1], fill=(16, 18, 20), width=2)
    return im


def light_up(im, i, light):
    x, y = at(i)
    frame_(im, x, y, QQ, QQ, light, 1, 3)


def nameline(im, light, name, n):
    """the title of the pack turns into the name of what he points at"""
    under = np.asarray(im)[741:771, 700:900].copy()               # the same metal, a part of it without words
    im.paste(Image.fromarray(under), (590, 741))
    k = KG[name]
    f = lambda v: str(int(v)) if v == int(v) else str(v)
    words(im, 594, 756, f'{WORD.get(name, name)}, {n} x {f(k)} = {f(n * k)}', 20, light)


WORD = dict(part='parts', cobble='stone', match='matches', tin='tins')


def worn(im, light, on=('coat', None, None, None), n=4):
    """his clothes: one column of the same places, beside the pack, on the pack's own lines"""
    c, a = A3.sprite('pack_panel')
    p = A3.PAD['pack_panel']
    x = 582 - 12 - 81
    top = 999 - 6 - n * ST
    lines = [np.s_[p + 159 + 75 * r:p + 234 + 75 * r] for r in range(3)]
    pc = np.dstack([c * A3.dim(light), a])
    col = lambda r: np.hstack([pc[r, :p + 75], pc[r, -(p + 6):]])
    rows = [col(np.s_[:p + 6])] + [col(np.s_[p + 165 + 75 * (r % 2):p + 240 + 75 * (r % 2)]) for r in range(n - 1)] + [col(np.s_[p + 315:384 + 2 * p])]
    m = np.vstack(rows)
    L.put(im, x - p, top - p, m[..., :3], m[..., 3])
    for i in range(n):
        y = top + 6 + i * ST
        k = ('body', 'face', 'back', 'feet')[i]
        if on[i]:
            thing(im, on[i], x + 11, y + 5, 59, light)
        else:
            U.sign(im, U.shape(k, 40, QQ, QQ, 14, 14), x + 6, y, (112, 118, 126), light, f'worn {k}')
    return im


def main():
    a = pack(DAY)
    pt = pack(DAY)
    light_up(pt, 1, 'day')
    nameline(pt, 'day', 'metal', 6)
    hand(pt, 1, None, 0, 'day')
    # moving
    m0 = pack(DAY)
    ghost(m0, 0, 'stick', 50, 'day')
    light_up(m0, 13, 'day')
    hand(m0, 13, 'stick', 50, 'day', 22, 16)
    m1 = pack([None] + DAY[1:] + [None] * 3 + [('stick', 50)])
    h0 = pack([('stick', 25)] + DAY[1:], held=50)
    light_up(h0, 13, 'day')
    hand(h0, 13, 'stick', 25, 'day', 22, 16)
    h1 = pack([('stick', 25)] + DAY[1:] + [None] * 3 + [('stick', 25)])
    # too heavy
    hv = [q if q[0] != 'metal' else ('metal', 15) for q in DAY]
    over = pack(hv)
    overn = pack(hv, 'dark')
    # the sign when the pack is closed
    old = V.lc
    V.lc = lambda im, n, l, **k: old(im, n + ['load'], l, **k)
    shut = around(world(), 'day', 'aim', 3, DAY, 1.0, 1.0)
    V.lc = old
    f = pack(FULL)
    wn = worn(pack([q for q in DAY if q[0] != 'coat']), 'day')
    now = Image.open(OUT + '/_stills/see_Survival_Loop_pack.png').convert('RGB')
    box = (450, 600, 1350, 1080)
    two = lambda ims, nm, b=(576, 735, 1344, 1080): strip([q.crop(b).resize((537, round((b[3] - b[1]) * 537 / (b[2] - b[0]))), LS) for q in ims], nm, 6)
    rows = [
        ('Cons first', NO(), ['With the pack open he cannot see his own feet, and the world does not stop.', 'Most places show a picture and no name. He must point at a thing to read it.', 'With a stack picked up, a click outside throws it on the ground. A wrong click does that too.', 'Ten things here have no picture yet. I drew flat white stand-ins.']),
        ('Today in the game', full(now), ['A real screen, with nothing drawn on it. The places and clicks already work.']),
        ('Our look on it', full(a), ['Nothing in the panel is changed since UI-PSD-1 v5. 10 places on the bar and 30 in the pack, as decided.', 'The approved picture had 20 places, with "by hand" on the right. We have no recorded yes for "by hand" on top.']),
        ('Moving a stack', two([m0, m1], ['one click picks it up', 'the next click puts it down']), ['Its old place goes dark until he puts it down. If he closes the pack, it is still there.', 'On the same thing: the stack fills up to 50. On another thing: the two change places.', 'New: the stack follows the mouse. Outside the pack the title says "drop 50 sticks".', 'A thing on the bar is a key: 3 takes a stick in his hand. In the gun scenes the same keys choose the weapon: a clash, not solved here.']),
        ('Half of it', two([h0, h1], ['right click takes half', 'left click puts it down']), ['Half a stack cannot change places with another thing. He should hear the refused sound: today there is no answer at all.']),
        ('What is it, and how heavy', pt.crop(box).resize((1080, 576), LS), ['New: he points at a thing, and the word "pack" turns into its name and weight.', 'It needs no new box. Here: 6 metal of 20 each are 120. So he sees why metal is the heavy one.']),
        ('Too heavy', over.crop(box).resize((1080, 576), LS), ['Over 500 the number turns red. He walks slowly: no run, no jump, no dodge, and his stamina does not come back.', 'At 600 nothing more goes in. In the world today only the red number and the sign work. The slow walk and the stop at 600 are in the playground only.']),
        ('Too heavy, pack closed', shut.crop((600, 0, 1320, 240)).resize((1080, 360), LS), ['The weight sign on the left says it. Whether this state gets a sign is still an open question on the board.']),
        ('Full: 30 of 30', full(f), ['Every gun mod takes its own place, so mods fill the pack before the weight does.', 'A thing he already has still goes on its stack. A new small thing goes into his arms, as in the code today.', 'I drew no "full" word: he sees no dark place left.']),
        ('What he wears', full(wn), ['A proposal, not approved. One column beside the pack: body, face, back, feet.', 'My pick: do not build it yet. Today only the coat can be worn, so three places would stay empty.', 'It comes with the second thing he can wear.']),
        ('Dark night', full(overn), ['I darkened the day still by hand.']),
    ]
    N.sheet('1_the_pack', 'Using the pack', 'Pictures only. The world is a real game still. The panel (UI-PSD-1 v5) is not changed.', rows, [])
    MK = ['MOCK-UP, not a game screen.', 'World: a real game still. Old grey body.']
    label(a, 24, 180, MK).save(OUT + '/2_pack_1080p.png')
    label(m0, 24, 180, MK + ['Moving a stack of 50 sticks.']).save(OUT + '/3_moving_1080p.png')
    label(f, 24, 180, MK + ['All 30 places taken.']).save(OUT + '/4_full_1080p.png')
    label(wn, 24, 180, MK + ['What he wears: a proposal, on the left of the pack.']).save(OUT + '/5_worn_1080p.png')
    label(overn, 24, 180, MK + ['Too heavy. Darkened by hand.']).save(OUT + '/6_night_1080p.png')
    for q, i in (('day', DAY), ('heavy', hv), ('full', FULL)):
        print(q, kg(i), len(i))
    for q, im in (('day', a), ('heavy', over), ('night heavy', overn)):
        print(q, 'weight', con(im, (1215, 744, 1330, 770)), 'count', con(im, (620, 825, 654, 848)))
    print('name', con(pt, (592, 744, 780, 770)), 'worn empty', con(wn, (505, 785, 555, 840)))


if __name__ == '__main__':
    main()
