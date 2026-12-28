"""UI-BENCH-2: the bench with 10 and with 20 recipes: scroll, groups or tabs. Pictures only.
   python ui_bench_2.py   -> reports/ui/ui-bench-2/"""
import ui_bench_1 as BN
from ui_bench_1 import *
import ui_icons_1                                                 # the shapes of the gun mod and the blanket

OUT = out('ui-bench-2')
BN.OUT = f'{REPS}/ui-bench-1'
END = PY + H_                                                     # the lower edge stays where it is in UI-BENCH-1
Pt = lambda *p: np.array(p, float)
SH = S1.SH
SH['hook'] = ([Pt((30, 96), (42, 96), (62, 22), (50, 18)), np.vstack([bez((14, 44), (26, 14), (56, 4), (90, 26)), bez((90, 26), (62, 20), (36, 26), (14, 44))])], [])
SH['saw'] = ([Pt((6, 40), (70, 28), (70, 54), (62, 48), (56, 58), (48, 50), (42, 60), (34, 52), (28, 62), (20, 53), (12, 60)), R(70, 22, 94, 62)], [R(77, 32, 87, 52)])
SH['bar'] = ([Pt((20, 92), (28, 98), (74, 30), (66, 24)), np.vstack([bez((66, 24), (74, 4), (92, 6), (94, 28)), bez((94, 28), (86, 16), (78, 16), (74, 30))])], [])
SH['shovel'] = ([R(46, 4, 54, 56), R(34, 2, 66, 10), Pt((32, 52), (68, 52), (68, 80), (50, 98), (32, 80))], [])
SH['boot'] = ([Pt((28, 6), (60, 6), (60, 54), (90, 64), (92, 80), (28, 80)), Pt((30, 82), (40, 82), (35, 97)), Pt((52, 82), (62, 82), (57, 97)), Pt((78, 82), (88, 82), (83, 97))], [])
SH['lamp'] = ([R(28, 82, 72, 96), R(32, 34, 68, 78), Pt((34, 30), (66, 30), (58, 18), (42, 18)), R(38, 6, 62, 12), R(38, 6, 43, 20), R(57, 6, 62, 20)], [np.vstack([bez((50, 44), (62, 58), (62, 72), (50, 72)), bez((50, 72), (38, 72), (38, 58), (50, 44))])])
SH['box'] = ([R(8, 26, 92, 84)], [R(8, 44, 42, 48), R(58, 44, 92, 48), R(20, 58, 80, 62)])
SH['torch'] = ([Pt((42, 50), (58, 50), (54, 98), (46, 98)), np.vstack([bez((50, 2), (74, 26), (70, 46), (50, 46)), bez((50, 46), (30, 46), (26, 26), (50, 2))])], [])
SH['stove'] = ([R(18, 34, 82, 84), R(22, 84, 32, 97), R(68, 84, 78, 97), R(56, 4, 68, 34)], [R(32, 50, 68, 70)])
SH['flash'] = ([R(34, 26, 66, 94), R(42, 10, 58, 24), Pt((60, 10), (80, 18), (80, 50), (73, 50), (73, 24), (60, 18))], [R(34, 42, 66, 47), R(34, 72, 66, 77)])
SH['shells'] = ([R(10, 34, 34, 92), R(38, 20, 62, 92), R(66, 34, 90, 92)], [R(10, 74, 34, 79), R(38, 74, 62, 79), R(66, 74, 90, 79)])
SH['rope'] = ([disc(46, 46, 40), Pt((74, 70), (92, 92), (84, 98), (62, 76))], [disc(46, 46, 17)])
BN.FLAT |= {'hook', 'bar', 'saw', 'shovel', 'boot', 'rope', 'lamp', 'box', 'torch', 'stove', 'flash', 'shells', 'mod', 'blanket'}
# kind: its name and its sign; then (name, picture, can he make it now, in the ten already)
KIND = [('gun', 'rounds'), ('body', 'coat'), ('tools', 'pick'), ('camp', 'box')]
ALLR = [[('magazine', 'rounds', 1, 1), ('flashbang', 'flash', 0, 1), ('plain gun', 'rifle', 0, 1), ('shells', 'shells', 1, 0), ('flare', 'flare', 1, 0)],
        [('warm clothes', 'coat', 1, 1), ('blanket', 'blanket', 1, 1), ('climbing boots', 'boot', 0, 1), ('rope', 'rope', 0, 0), ('injector', 'injector', 0, 0)],
        [('pickaxe', 'pick', 0, 1), ('climbing hook', 'hook', 0, 1), ('crowbar', 'bar', 1, 0), ('shovel', 'shovel', 0, 0), ('saw', 'saw', 0, 0)],
        [('sledge', 'sledge', 0, 1), ('box', 'box', 0, 1), ('lamp', 'lamp', 0, 0), ('torch', 'torch', 1, 0), ('stove', 'stove', 0, 0)]]
rec = lambda n: [[r for r in k if n == 20 or r[3]] for k in ALLR]


def plate(im, rows, light):
    """rows: 'r' = a row of the list, 's' = six slots. The metal is UI-BENCH-1's, put together again. Gives the top"""
    a, e = metal()
    lo = e + 48
    row = [a[lo:lo + 75], a[lo + 75:lo + 150]]
    six = a[lo + 300:lo + 375]
    b = np.vstack([a[:lo]] + [six if q == 's' else row[i % 2] for i, q in enumerate(rows)] + [a[lo + 300:]])
    y = END - 48 - 75 * (len(rows) + 2)
    L.put(im, PX - e, y - e, b[..., :3] * A3.dim(light), b[..., 3] / 255)
    words(im, IX + 6, y + 24, 'bench', 20, light)
    return y + 48


def line(im, y, r, light, on=False):
    thing(im, r[1], IX + 6, y + 5, 59, light, r[2])
    words(im, IX + 75, y + 35, r[0], 24, light, r[2])
    if on:
        frame_(im, IX, y, 444, QQ, light)


def foot(im, nm, light):
    ns, bt = next((r[2], r[3]) for r in REC if r[0] == nm)
    ok = all(HAVE[n] >= k for n, k in ns)
    for j, (n, k) in enumerate(ns):
        need(im, IX + j * ST, NEEDS, n, k, HAVE[n], light)
    if ok:
        frame_(im, IX, MAKE, 444, QQ, light, .8, 2)
    words(im, IX + 222, MAKE + 34, bt if ok else 'not enough', 24, light, ok, 'm')


def bar(im, x, y, w, h, light, c=(210, 218, 226), a=.95):
    L.put(im, x, y, np.zeros((h, w, 3)) + np.array(c) * T.SMALLM[light], np.full((h, w), a))


def scroll(im, n, light='day', at=0):
    flat = sum(rec(n), [])
    y = plate(im, 'r' * 6, light)
    for i, r in enumerate(flat[at:at + 6]):
        line(im, y + 75 * i, r, light, r[0] == 'magazine')
    x, hh = IX + 435, 6 * 75 - 6
    bar(im, x, y, 5, hh, light, (20, 22, 26), .7)
    bar(im, x, y + hh * at // n, 5, hh * 6 // n, light)
    foot(im, 'magazine', light)
    return im


def groups(im, n, light='day', op=0):
    k = rec(n)
    y = plate(im, 'r' * (4 + len(k[op])), light)
    for i, (nm, sg) in enumerate(KIND):
        bar(im, IX + 2, y + 2, 440, 65, light, (120, 130, 140), .22)
        words(im, IX + 14, y + 35, nm, 24, light)
        words(im, IX + 428, y + 35, str(len(k[i])), 20, light, True, 'r')
        y += 75
        if i == op:
            for r in k[i]:
                line(im, y, r, light, r[0] == 'magazine')
                y += 75
    foot(im, 'magazine', light)
    return im


def tabs(im, n, light='day', op=0, sel=None):
    k = rec(n)
    y = plate(im, 's' + 'r' * 5, light)
    for i, (nm, sg) in enumerate(KIND):
        x = IX + i * ST
        thing(im, sg, x + 6, y + 4, 57, light)                   # grey would say "cannot be made"
        if any(r[2] for r in k[i]):                               # something in there can be made now
            U.sign(im, U.shape('dot', 11, 11, 11, 0, 0), x + 53, y + 6, PALEC, light, 'dot')
        if i == op:
            frame_(im, x, y, QQ, QQ, light)
            bar(im, x, y + QQ - 5, QQ, 5, light)
    words(im, IX + 4 * ST + 8, y + 35, KIND[op][0], 20, light)
    sel = sel or k[op][0][0]
    for i, r in enumerate(k[op]):
        line(im, y + 75 * (i + 1), r, light, r[0] == sel)
    foot(im, sel, light)
    return im


def base(light='day'):
    w = world() if light == 'day' else dusk(world())
    K.kg_[0] = weight(HAVE, 3)
    im = around(w, light, 'pack', 3, items(HAVE))
    K.kg_[0] = K.KG
    return flatpack(im, light, HAVE)


SH['dot'] = ([disc(50, 50, 48)], [])


def main():
    b, d = base(), base('dark')
    g = lambda f, *a, **k: f((d if k.get('light') == 'dark' else b).copy(), *a, **k)
    A10, A20, B10, B20 = g(scroll, 10), g(scroll, 20), g(groups, 10), g(groups, 20)
    C10, C20, C20t, Cn = g(tabs, 10), g(tabs, 20), g(tabs, 20, op=2), g(tabs, 20, op=2, light='dark')
    A20b = g(scroll, 20, at=9)
    bx = (1455, 0, 1920, 900)
    half = lambda ims, nm, box=bx: strip([q.crop(box).resize((537, round((box[3] - box[1]) * 537 / (box[2] - box[0]))), LS) for q in ims], nm, 6)
    lo = (1455, 225, 1920, 900)
    rows = [('Cons first', NO(), ['With tabs he sees only one kind at a time. The dot on a sign has to be learned.', 'With 10 recipes tabs are half empty. A plain list would be enough there.', 'The panel is two rows higher than in UI-BENCH-1. It covers more of the world on the right.', 'Four are from UI-BENCH-1. That a flashbang and a plain gun are made here is decided too.', 'The other 14 are my examples to fill the list, not proposals for the game.']),
            ('My pick: tabs', full(C20), ['Four signs on top: gun, body, tools, camp. One click opens a kind.', 'A white dot on a sign: something in there can be made now.', 'Five rows are always enough for 20 recipes. Nothing scrolls.']),
            ('Tabs: 10 and 20', half([C10, C20], ['10 recipes', '20 recipes'], lo), []),
            ('Tabs: another kind', half([C20, C20t], ['gun', 'tools'], lo), ['The rest of the panel stays in its place: what it needs, and the button.']),
            ('Scroll: 10 and 20', half([A10, A20], ['10 recipes', '20 recipes'], lo), ['One list, as in Valheim. The mouse wheel moves it. Six rows show.', 'For it: nothing new to learn.', 'Against it: with 20, 14 are hidden, and nothing tells him that one of them can be made.']),
            ('Scroll, half way down', half([A20, A20b], ['top', 'after 9 rows'], lo), ['The chosen thing is out of sight, but its price still stands below.']),
            ('Groups: 10 and 20', half([B10, B20], ['10 recipes', '20 recipes']), ['A click opens one kind, the others close.', 'Against it: every heading takes a whole row. With 20 the panel is almost as high as the screen.', 'And the headings move when he opens another kind.']),
            ('When', NO(), ['Up to 6 recipes: the plain list of UI-BENCH-1, two rows higher. No tabs.', 'From 7: tabs. He learns the new look once.', 'More than 5 in one kind: that kind scrolls. Before that, a fifth kind: there is room for one more sign.', 'The recipes in the ten columns of the pack, the other way in UI-BENCH-1, cannot hold 20.']),
            ('Dark night', full(Cn), ['I darkened the day still by hand.'])]
    N.sheet('1_ten_and_twenty', 'The bench with 10 and 20 recipes', 'Pictures only. The world is a real game still. The pack panel is not changed.', rows, [])
    label(C20, 24, 180, MOCK + ['20 recipes, 14 of them are my examples.']).save(OUT + '/2_tabs_1080p.png')
    label(Cn, 24, 180, MOCK + ['Darkened by hand. 14 of 20 recipes are my examples.']).save(OUT + '/3_tabs_night_1080p.png')
    label(A20, 24, 180, MOCK + ['Scroll, not my pick. 14 of 20 recipes are my examples.']).save(OUT + '/4_scroll_1080p.png')
    y = END - 48 - 75 * 8 + 48
    for nme, im in (('day', C20t), ('night', Cn)):
        print(nme, 'tab word', con(im, (IX + 308, y + 22, IX + 370, y + 48)), 'name', con(im, (IX + 75, y + 75 * 3 + 20, IX + 130, y + 75 * 3 + 50)), 'grey', con(im, (IX + 75, y + 75 + 20, IX + 170, y + 75 + 50)), 'dot', con(im, (IX + 50, y + 3, IX + 67, y + 20)))
    print('tops', END - 48 - 75 * 8, END - 48 - 75 * 11, 'low', END)


if __name__ == '__main__':
    main()
