"""UI-PACK-2: the two things UI-PACK-1 did not draw: "drop 50 sticks", and how full is said without a word. Pictures only.
   python ui_pack_2.py   -> reports/ui/ui-pack-2/"""
import ui_pack_1 as PK
from ui_pack_1 import *

OUT = out('ui-pack-2')
PK.OUT = f'{REPS}/ui-pack-1'
Pt = lambda *p: np.array(p, float)
# a pack with things that stick out of it
S1.SH['full'] = ([Pt((20, 44), (80, 44), (86, 98), (14, 98)), Pt((26, 38), (14, 6), (24, 2), (38, 38)), R(42, 12, 60, 38), Pt((64, 38), (76, 10), (88, 16), (78, 38)), R(2, 56, 10, 88), R(90, 56, 98, 88)], [R(26, 62, 74, 68), R(43, 62, 57, 80)])
S1.SH['heavy_man'] = ([Pt((36, 2), (96, 2), (96, 44), (36, 44)), disc(15, 49, 13), Pt((26, 52), (82, 52), (86, 68), (34, 68)), Pt((68, 60), (86, 60), (96, 98), (78, 98)), Pt((36, 60), (56, 60), (50, 98), (32, 98))], [])
S1.SH['down'] = ([Pt((36, 6), (64, 6), (64, 48), (90, 48), (50, 96), (10, 48), (36, 48))], [])
ALL['full'] = ('Full', 'full', (222, 230, 238), None, 1, '')
ALL['load'] = ALL['load'][:1] + ('heavy_man',) + ALL['load'][2:]
V.ORDER.insert(0, 'full')
BARF = [('axe', 1, .6), ('match', 12), ('stick', 50), ('kindling', 50), ('cobble', 4), ('tin', 10), ('flare', 10), ('injector', 2), ('coat', 1), ('flake', 3)]
PACKF = [('ration', 20)] + FULL[1:]
GREY = (112, 118, 126)


def look():
    """the same still, cut round some sticks on the snow and blown up 2.1 times"""
    return PK.world().crop((28, 132, 928, 638)).resize((1920, 1080), LS)


def with_bar(f):
    old, F.BAR = F.BAR, BARF
    try:
        return f()
    finally:
        F.BAR = old


def shut(light, more=()):
    """the pack is closed, and he looks at a stick"""
    old = V.lc
    V.lc = lambda im, n, l, **k: old(im, n + list(more), l, **k)
    try:
        w = look() if light == 'day' else dusk(look())
        return N.cross(with_bar(lambda: around(w, light, 'play', 3, PACKF, 1.0, 1.0)))
    finally:
        V.lc = old


def plate(im, light, q=None, can=True):
    """the approved key plate, without the hold line: taking a stick is one press"""
    G = U.G
    x, y, w, h = U.BOX['prompt_plate']
    F.bracket(im, x, y, w, h, light, 31, None, 3)
    F.well(im, x + G, y + G, w - 12, h - 12, light, 32)
    U.dirt(im, (x + G, y + G, w - 12, h - 12), 33, .6, 0, light)
    F.bracket(im, x + 9, y + 9, 30, 30, light, 33, None, 3)
    c = WHITE if can else GREY
    U._worn.clear()                                               # words are kept by their name, not their colour
    U.text(im, 'prompt key', 'F', c, light)
    U.text(im, 'prompt word', 'take', c, light)
    if q:
        V.sign(im, q, x + w - 6 - 36, y + 6, 36, light, seed=1)
    return im


def drop_title(im, light, s):
    under = np.asarray(im)[741:771, 700:900].copy()
    im.paste(Image.fromarray(under), (590, 741))
    words(im, 594, 756, s, 20, light)


def dropping(light, mark=True, title=True):
    w = PK.world() if light == 'day' else dusk(PK.world())
    im = pack(DAY, light, w)
    ghost(im, 0, 'stick', 50, light)
    hand(im, (1440, 500), 'stick', 50, light)
    if title:
        drop_title(im, light, 'drop 50 sticks')
    if mark:
        U.sign(im, U.shape('down', 26, 30, 30, 2, 2), 1444, 548, PALEC, light, 'drop mark')
    return im


def main():
    dr, drn, dr0 = dropping('day'), dropping('dark'), dropping('day', False, False)
    base = {l: shut(l) for l in ('day', 'dark')}
    ok, a, an, hv = plate(base['day'].copy(), 'day'), plate(base['day'].copy(), 'day', 'full'), plate(base['dark'].copy(), 'dark', 'full'), plate(shut('day', ['load']), 'day', 'load', False)
    st = plate(base['day'].copy(), 'day', 'full', False)
    b = plate(base['day'].copy(), 'day')
    for i in range(10):
        frame_(b, 588 + i * ST, 1011, QQ, QQ, 'day', 1, 3)
    c = plate(shut('day', ['full']), 'day')
    op = with_bar(lambda: pack(PACKF, held=92))                    # 92 = what this bar weighs more than the usual one
    pb = (900, 480, 1320, 680)
    z = lambda ims, nm, bx, h: strip([q.crop(bx).resize((537, h), LS) for q in ims], nm, 6)
    rows = [('Cons first', NO(), ['The title is far from his mouse. So I added a small arrow on the stack itself.', 'The full sign is one more sign to learn. It is a ninth look next to the eight states.', 'He sees it only when he looks at a thing. Before that, nothing tells him.', 'The sign for "too heavy" here is my pick A from UI-SIGNS-2. It is not decided.']),
            ('1. Drop: the mouse is outside the pack', full(dr), ['The word "pack" turns into "drop 50 sticks". Back over the pack it says "pack" again.', 'An arrow down lies on the stack, right at his mouse. Both are new.', 'Over the pack, the bar and the list on the left, a click never drops.']),
            ('Before, and now', strip([q.crop((1330, 440, 1630, 640)).resize((537, 358), LS) for q in (dr0, dr)], ['UI-PACK-1', 'with the arrow'], 6), []),
            ('The title', dr.crop((582, 735, 1338, 855)).resize((PW, 171), LS), ['In the game today it says "stick x50: a place, or outside = drop", all the time.']),
            ('2. Full, pack closed: the three ways', NO(), ['All 40 places are taken: 10 on the bar and 30 in the pack. He looks at a stick on the snow.', 'In the code today the stick then goes into his arms, and nothing says why. Only wood does that.', 'A stone, a reed or a tin is refused: it stays on the ground.', 'When he takes many at once, a line of text says "the inventory is full". That line can go.']),
            ('A: a sign beside "take". My pick', z([ok, a], ['there is room', 'full'], pb, 256), ['A pack with things that stick out of it. The white bar says it holds him back.', 'He knows it BEFORE he presses. F still works: the stick goes into his arms.']),
            ('A: wood, and everything else', z([a, st], ['a stick', 'a stone, a reed, a tin'], pb, 256), ['White "take": it goes into his arms. Grey "take": it stays on the ground, with the dull refused sound.', 'I drew the grey plate on the same still. He looks at a stick there, not at a stone.', 'My rule: grey always means that F takes nothing.']),
            ('A, whole screen', full(a), []),
            ('B: the bar lights up after he presses', b.crop((500, 940, 1420, 1080)).resize((PW, 164), LS), ['No new sign. All ten places light up for half a second, with the dull refused sound.', 'Con: he learns it only after he pressed. And it looks as if he should pick a place.']),
            ('C: a sign by the ring, all the time', c.crop((600, 0, 1320, 130)).resize((PW, 195), LS), ['Con: a full pack is normal on the way home. So the sign would stand there for hours.']),
            ('At 600, nothing more goes in', z([a, hv], ['no place left: arms', '600: not at all'], pb, 256), ['The same plate, the other sign. "F take" turns grey, because the key does nothing.', 'He presses it anyway: the dull refused sound.', 'Arms full too: grey, with the full pack.', 'The stop at 600 is decided. In the world it is not built yet.']),
            ('Full, pack open', op.crop((576, 735, 1344, 1080)).resize((PW, 485), LS), ['No sign is needed here. There is no dark place left on the bar or in the pack.']),
            ('Dark night', strip([drn.crop((1330, 440, 1630, 640)).resize((537, 358), LS), an.crop((960, 510, 1290, 640)).resize((537, 212), LS)], ['drop', 'full'], 6), ['I darkened the day still by hand.'])]
    N.sheet('1_drop_and_full', 'Drop, and a full pack', 'Pictures only. The world is a real game still. The approved panel, bar and key plate are not changed.', rows, [])
    MK = ['MOCK-UP, not a game screen.', 'World: a real game still. Old grey body.']
    label(dr, 24, 180, MK + ['The mouse is outside the pack: a click drops the sticks.']).save(OUT + '/2_drop_1080p.png')
    label(a, 24, 180, MK + ['The still is blown up 2.1 times.', 'All 40 places are taken. He looks at a stick.']).save(OUT + '/3_full_1080p.png')
    print('weight', kg(PACKF) - 71 + 100 + 25 + 8 + 10 + 10 + 2 + 5 + 3)
    print('drop title', con(dr, (592, 744, 740, 770)), 'night', con(drn, (592, 744, 740, 770)), 'arrow', con(dr, (1444, 548, 1474, 578)), 'night', con(drn, (1444, 548, 1474, 578)))
    print('sign', con(a, (1249, 568, 1271, 592)), 'night', con(an, (1249, 568, 1271, 592)))


if __name__ == '__main__':
    main()
