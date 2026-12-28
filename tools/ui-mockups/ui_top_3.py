"""UI-TOP-3: a thicker wanted line on the halo, and all states as small signs at the top. Pictures only.
   python ui_top_3.py [check halos layouts times fresh bad screens grid]   -> reports/ui/ui-top-3/
   Weather A and halo 5 are decided (12-24). Built on ui_top_2, which is called and not changed."""
import os
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
import ui_top_2 as P
from ui_top_2 import O, U, F, L, T, WN, N, A3, WHITE, SC, NAMES, PW, LS, CX, CY, RED, PALE, ALL, RANK, clip, cut, lay, nine, strip, stack, shape, glow, field, spokes, clock

OUT = os.path.join(N.ROOT, 'reports/ui/ui-top-3')
os.makedirs(OUT, exist_ok=True)
N.OUT = O.OUT = P.OUT = OUT
HR, THICK = 83, dict(thin=5, middle=8, thick=12)
TH = ['middle']


# ---------------------------------------------------------------- the halo with a line of one even thickness. Its length is the level
def halo(im, wd, sees, blind, side):
    w, h = 900, 560
    x, y = field(w, h, 450, CY)
    r, an = np.hypot(x, y), np.abs(np.degrees(np.arctan2(x, y)))
    n1 = WN.cloud(w, h, 16, 12)
    half = THICK[TH[0]] / 2
    white = L.lum(np.asarray(im.crop((CX - 300, 0, CX - 200, 200)), float)).mean() > .2
    if blind:
        g = clip(half * .8 + .5 - np.abs(r - HR)) * clip((n1 - .55) * 6)
        if white:
            L.put(im, CX - 450, 0, np.zeros((h, w, 3)) + (58, 60, 63), g * .7)
        else:
            glow(im, CX - 450, 0, g * .45, (150, 156, 162))
        return
    end = 12 + 118 * wd
    k = clip((end - an) / 2.5)
    line = clip(half + .5 - np.abs(r - HR)) * k * (.9 + .16 * n1)
    d = np.maximum(np.abs(r - HR) - half, 0)
    if sees:
        s = spokes(np.arctan2(y, x), 7)
        out = clip((r - HR - half) / 3)                 # the rays start outside the line, so the line stays a line
        g = np.maximum(line, np.exp(-d / 5) * k * .42)
        g += np.exp(-np.maximum(r - 60, 0) / (4 + 5 * wd)) * .40
        g += out * np.exp(-np.maximum(r - HR, 0) / (6 + 125 * wd * s ** 2)) * .50 * wd ** .5
        fade = clip((450 - np.abs(x)) / 260) * clip((500 - y) / 200)
        glow(im, CX - 450, 0, np.where(r > HR + half, g * fade, g))
    else:
        if white:                                       # a white sky: a thin shade on both sides of the line
            L.put(im, CX - 450, 0, np.zeros((h, w, 3)) + (44, 47, 52), np.exp(-d / 4) * k * .92)
        glow(im, CX - 450, 0, line * (1.0 if white else .68) + np.exp(-d / 4) * k * (.0 if white else .16))


P.EYE['E'] = halo
P.over_e = lambda im, wd, sees, blind: None
LV = [('hides, 35', .35, 0, 0), ('seen, 35', .35, 1, 0), ('seen, 60', .60, 1, 0), ('seen, 100', 1.0, 1, 0)]
FREE = ('', None, 0, 0)

# ---------------------------------------------------------------- the small signs
SPAN = dict(oil=90, inj=20, fed=90)                    # oil and food: SYS-STATE-1
ALL['oil'] = ALL['oil'][:3] + (45,) + ALL['oil'][4:]
ALL['burn'] = ALL['burn'][:5] + ('You lose health. Dive into the snow',)
# what hurts first, then what changes the feels-like number, then the rest
ORDER = ['burn', 'frost', 'wet', 'oil', 'load', 'tired', 'inj', 'fire', 'roof', 'fed']
EIGHT = ['burn', 'frost', 'wet', 'oil', 'load', 'fire', 'roof', 'fed']   # the list Systems proposes
THREE, SIX, TEN = P.THREE, P.SIX, P.TEN
BAD = lambda n: [q for q in sorted(n, key=ORDER.index) if ALL[q][4]]
GOOD = lambda n: [q for q in sorted(n, key=ORDER.index) if not ALL[q][4]]
READ = []


def sign(im, q, x, y, s, light, lit=0.0, line=True, num=False, seed=0):
    """one small sign, s px wide. lit = 0 to 1: how far the plate is lit up when the state is new"""
    n, m, col, sec, bad, _ = ALL[q]
    lay(im, nine(cut(('tile_a', 'tile_b', 'tile_c')[seed % 3], 0, 0, 69, 69), s, s, max(8, s // 4)), x, y, light)
    rim = max(4, round(s * .11))
    if lit:
        a = clip(np.minimum(np.minimum(*np.meshgrid(np.arange(s), np.arange(s))), s - 1 - np.maximum(*np.meshgrid(np.arange(s), np.arange(s)))) - rim + 1.0)
        a = a * (.86 + .14 * WN.cloud(s, s, 5, 7))
        L.put(im, x, y, np.zeros((s, s, 3)) + np.array(RED if bad == 2 else (206, 214, 220)) * T.SMALLM[light], a * lit)
    px = round(s * .64)
    dy = 1 if (line and sec) else 2 if bad else 1
    col = tuple(int(c * (1 - lit) + 14 * lit) for c in col)
    U.sign(im, shape(m, px, s, s, (s - px) / 2, (s - px) / 2 + dy), x, y, col, light, f'top {q}')
    if bad and lit < .5:                                # the same mark as before: red with a tooth = it hurts, white = it holds you back
        w, h = s - 2 * rim, max(6, s // 5)
        yy, xx = np.mgrid[0:h, 0:w]
        b = np.maximum(clip(3.2 - yy), clip(6.5 - np.abs(xx - (w - 1) / 2) - yy) * (yy < 6.5)) if bad == 2 else clip(2.2 - yy)
        L.put(im, x + rim, y + rim, np.zeros((h, w, 3)) + np.array(RED if bad == 2 else (206, 214, 220)) * T.SMALLM[light], b * .95 * clip((WN.cloud(w, h, 4, 60 + seed, 2) - .12) * 9))
    if sec and line:                                    # the time: a line that gets shorter
        w = s - 2 * rim
        f = min(1, sec / SPAN[q])
        L.put(im, x + rim, y + s - rim - 4, np.zeros((4, w, 3)) + 8, np.full((4, w), .85))
        c = np.zeros((3, w, 3)) + np.array((244, 176, 96) if not bad else (222, 230, 238)) * T.SMALLM[light]
        L.put(im, x + rim, y + s - rim - 3, c[:2], np.broadcast_to(clip(w * f - np.arange(w)), (2, w)))
    if num and sec:
        w, h = max(s + 6, 45), 22
        lay(im, nine(cut('clock_tab', 0, 0, 69, 30), w, h, 9), x + (s - w) // 2, y + s - 2, light)
        k = len(T.LOG)
        T.words(im, x + s / 2, y + s - 2 + h / 2, clock(sec), 17, WHITE, light, 'm', False, name='top clock')
        READ.extend(T.LOG[k:])


Q, BIG = 36, 45                                         # a state that hurts him is larger


def side(im, names, x, sg, size, light, gap=3, y=-3, new=None, **k):
    """signs from x outwards. sg = -1 to the left, 1 to the right. new = {state: (size, lit)}"""
    for i, q in enumerate(names):
        s, lit = (new or {}).get(q, (size(q), 0))
        sign(im, q, int(x if sg > 0 else x - s), y, s, light, lit, seed=i + (sg > 0), **k)
        x += sg * (s + gap)
    return x


def la(im, n, light, **k):
    """A: right beside the ring"""
    side(im, BAD(n), CX - 75, -1, lambda q: Q, light, **k)
    side(im, GOOD(n), CX + 75, 1, lambda q: Q, light, **k)


def lb(im, n, light, **k):
    """B: an arc outside the halo. Bad from the left downwards, good from the right downwards"""
    R = 112
    k = {a: b for a, b in k.items() if a != 'new'}
    for sg, l in ((-1, BAD(n)), (1, GOOD(n))):
        for i, q in enumerate(l):
            a = np.radians((100 - i * 19.6))
            sign(im, q, int(round(CX + sg * np.sin(a) * R - Q / 2)), int(round(CY + np.cos(a) * R - Q / 2)), Q, light, seed=i, **k)


FROM = 96


def lc(im, n, light, **k):
    """C: on a thin rail, clear of the halo. The worst stands nearest to the ring and is larger"""
    size = lambda q: BIG if ALL[q][4] == 2 else Q
    for sg, l in ((-1, BAD(n)), (1, GOOD(n))):
        if not l:
            continue
        w = sum((k.get('new') or {}).get(q, (size(q), 0))[0] + 3 for q in l) + 3
        x0, x1 = (CX - FROM - w, CX - 66) if sg < 0 else (CX + 66, CX + FROM + w)
        rail = nine(cut('tile_b', 0, 0, 69, 69), x1 - x0, 18, 7)
        lay(im, rail, x0, -9, light)
        side(im, l, CX + sg * FROM, sg, size, light, y=3, **k)


LAY = dict(A=la, B=lb, C=lc)


def top(s, lay_, names, st=FREE, v=-18, w=(-90, 3, 1), under=None, bars=None, **k):
    """the whole screen. The ring is put on after the rail, so the rail goes in behind it"""
    im = P.scene(s, 'E', st, None, v, w, **(bars or {}))
    if under:
        under(im)
    if lay_ == 'C':
        lc(im, names, SC[s], **k)
    P.weather(im, 'A', v, w, SC[s])
    if lay_ in ('A', 'B'):
        LAY[lay_](im, names, SC[s], **k)
    return im


crop = lambda im, h=200: im.crop((420, 0, 1500, h))


# ---------------------------------------------------------------- the sheets
def halos():
    q = lambda s, st, w=(-90, 3, 1): P.scene(s, 'E', st, 'A', -18, w).crop((CX - 133, 0, CX + 133, 190))
    rows = [('Cons first', U.B.NO(), ['A thicker line covers more sky, and it pulls the look more.', 'On a white day it is weak. While he hides, it is white on white, and needs a dark shade beside it.', 'While it sees him, the line sits in its own light. Its edge gets softer as the danger grows: only 1.75 to 1 at 100. I want 3.']),
            ('What changed besides the thickness', U.B.NO(), ['The line now has one even thickness. Only its length says how much you are wanted.', 'The rays start outside the line, and the light between line and ring is weaker. So the line stays a line at 100.'])]
    for t, nm in (('thin', '1  5 px'), ('middle', '2  8 px   (my pick)'), ('thick', '3  12 px')):
        TH[0] = t
        rows += [(nm + ', day', strip([q('day', a) for a in LV], [a[0] for a in LV], 5), []),
                 (nm + ', night', strip([q('night', a) for a in LV], [a[0] for a in LV], 5), {'thin': ['The old line was 4 to 6 px.'], 'middle': ['Clearly thicker, and still thinner than the wind blocks (13 px).'], 'thick': ['As thick as the wind blocks. This is where the two begin to look alike.']}[t])]
    TH[0] = 'middle'
    z = lambda s, st, w: P.scene(s, 'E', st, 'A', -34, w).crop((CX - 133, 0, CX + 133, 160)).resize((535, 322), LS)
    far = lambda s, st, w: P.scene(s, 'E', st, 'A', -34, w).crop((CX - 133, 0, CX + 133, 160)).resize((89, 53), LS).resize((535, 322), Image.BICUBIC)
    a, b = ('night', LV[0], (180, 4, 1)), ('day', LV[0], (180, 4, 1))
    c, d = ('night', LV[2], (180, 4, 1)), ('day', LV[2], (180, 4, 1))
    rows += [('Wind or wanted? The worst case', strip([z(*a), z(*b)], ['night, hides, 35', 'day, hides, 35'], 10), ['A storm from behind and a low wanted level: both sit at the bottom.', 'Wind = blocks with a tooth, on dark metal, inside the rim. Wanted = one smooth line of light, outside the rim, in the open sky.']),
             ('The same while it sees you, 60', strip([z(*c), z(*d)], ['night', 'day'], 10), []),
             ('As seen from the corner of the eye', strip([far(*a), far(*d)], ['night, hides, 35', 'day, seen, 60'], 10), ['Made six times coarser, to test it. The dark rim still keeps them apart.', 'My test only. Nobody has tried it in play.'])]
    N.sheet('1_halo_three_lines', 'The halo with a thicker wanted line', 'Pictures only. True size, except where it says larger. The light is drawn by me.', rows, [])


HUN = ('', 1.0, 1, 0)


def layouts():
    rows = [('Cons of all three', U.B.NO(), ['The sky is where he looks for far things, and where the Watcher\'s light is. Every sign covers a piece of it.', 'Now warmth, wind, wanted and all states share one place. In a bad moment all of them change there at the same time.', 'A sign of 36 px is about half of the old one. New players will not know them. Only the open pack has the names.']),
            ('What they all share', U.B.NO(), ['Bad on the left, good on the right.', 'Nearest to the ring: first what hurts, then what changes the number (wet, fire, shelter). Then the rest.', 'Red with a tooth = it hurts you. White bar = it holds you back. No bar = good.', 'The bottom left keeps only the two bars. The old clocks are gone: a thin line on the sign gets shorter instead.'])]
    for k, nm, ls in (('C', 'C  On a thin rail, clear of the halo   (my pick, my own)', ['- The widest: with ten states it is 594 px, about a third of the screen.', '- Seven against three. With many bad states it hangs to the left.', '+ The halo stays free all the way round, so 100 still reads as 100.', '+ It hangs only 39 px into the view. A state that hurts is larger: 48 px.']),
                      ('A', 'A  One row right beside the ring', ['- The signs cover the ends of the halo. From about 80 on, he cannot see how far it has closed.', '- The strongest light is right behind them.', '+ The shortest, and the most quiet when nothing hunts him.']),
                      ('B', 'B  An arc around the ring', ['- The worst with the halo: the signs stand in the middle of the rays and break them up.', '- It hangs 190 px into the view, five times as deep as C.', '- With ten it looks like a second gauge around the first.', '+ All in one glance when there are only three.'])):
        rows += [(nm, crop(top('day', k, THREE)), ['3 states']), ('', crop(top('day', k, SIX)), ['6 states']), ('', crop(top('day', k, TEN)), ['10 states']),
                 (k + ' with the halo at 100, day', crop(top('day', k, TEN, HUN), 240), []), (k + ' with the halo at 100, night', crop(top('night', k, TEN, HUN), 240), ls)]
        if k == 'C':
            old = ORDER[:]
            ORDER.sort(key=lambda q: q != 'wet')
            other = top('day', 'C', EIGHT)
            ORDER[:] = old
            rows += [('C with the eight Systems proposes', crop(top('day', k, EIGHT)), ['Systems cuts "out of breath" (the stamina glass shows it) and the injector (it has its own clock).', 'Then it is five against three, and more even.']),
                     ('The other order: the number first', crop(other), ['Wet stands nearest even when something hurts him. Systems wants this. Then what hurts is not always in the same place.'])]
    N.sheet('2_states_at_the_top', 'All states at the top', 'Pictures only. True size: this is how small they are. The injector is drawn here to fill up the ten. It already has its own clock at the right.', rows, [])


def zoomed(im, x0=600, x1=1140, h=110):
    return im.crop((x0, 0, x1, h)).resize((PW, h * PW // (x1 - x0)), LS)


def times():
    n = ['load', 'oil', 'wet', 'fed', 'fire']
    a = top('day', 'C', n)
    b = P.scene('day', None, FREE, None, 0, None)
    lc(b, n, 'day', line=False)
    P.weather(b, 'A', -18, (-90, 3, 1), 'day')
    size = lambda q: Q
    x = CX - FROM
    for i, q in enumerate(BAD(n)):
        if q == 'oil':
            sign(b, q, x - Q, 3, Q, 'day', line=False, num=True, seed=i)
        x -= Q + 3
    sign(b, 'fed', CX + FROM + (Q + 3) * GOOD(n).index('fed'), 3, Q, 'day', line=False, num=True, seed=2)
    night = top('night', 'C', n, HUN)
    pk = O.base('day', kind='pack', ts=[])
    n4 = [q for q in n if q != 'load']                  # the pack in this picture holds 196 of 500: not too heavy
    lc(pk, n4, 'day')
    P.weather(pk, 'A', -18, (-90, 3, 1), 'day')
    P.openlist(pk, n4, 'day')
    rows = [('Cons first', U.B.NO(), ['This changes something you decided. On 23 December you said "only have the countdown". A line has no countdown.', 'The line does not say how many seconds. Two signs with half a line can have very different times.', 'He must open the pack to know exactly.']),
            ('1  A line that gets shorter   (my pick)', crop(a, 150), ['True size.']), ('', zoomed(a), ['Twice as large. Oiled is half gone. Fed has most of its time left. The times come from Systems.']),
            ('The same at night, halo at 100', zoomed(night), []),
            ('2  Numbers for the two that matter most', crop(b, 150), ['True size. Fed and oiled: food runs out, and oil burns.']),
            ('', zoomed(b), ['- 17 px letters. My smallest size anywhere else is 20. On a TV or a phone they are gone.', '- They hang another 20 px into the sky, and a moving number pulls the look every second.', '+ Exact.']),
            ('What I would do', U.B.NO(), ['Version 1. You said "just for us to know we have something", and a line does that.', 'In the last ten seconds the line blinks slowly, so the end does not come as a surprise.']),
            ('The exact times are in the open pack', pk.resize((PW, 607), LS), ['As decided. The list opens at the bottom left, above the two bars, and closes with the pack.'])]
    N.sheet('3_times', 'Time without numbers', 'Pictures only.', rows, [])


def fresh():
    n0 = ['oil', 'fed', 'fire']
    def fr(s, q, seq, st=FREE):
        o = []
        for x in seq:
            nm = n0 if x is None else n0 + [q]
            o.append(top(s, 'C', nm, st, new=None if x is None else {q: x}).crop((688, 0, 688 + 212, 110)))
        return o
    grow = [None, (72, .9), (72, 0), (57, 0), (BIG, 0)]
    gl = ['before', '0.0 s', '0.3 s', '0.9 s', '1.1 s: rests']
    fl = [None, (BIG, .95), (BIG, 0), (BIG, .95), (BIG, 0)]
    fn = ['before', '0.0 s', '0.2 s', '0.4 s', '0.6 s: rests']
    w1 = [None, (54, 0), (54, 0), (45, 0), (Q, 0)]
    wn = ['before', '0.0 s', '0.3 s', '0.5 s', '0.6 s: rests']
    rows = [('Cons first', U.B.NO(), ['In a fight he may still miss it. The sound and his body must say it too.', 'When a new one comes, the others move aside. Places are not fixed.', 'Stills only. The speed must be judged moving.']),
            ('1  It comes large, then shrinks   (my pick)', strip(fr('day', 'frost', grow), gl, 5), ['For states that hurt. Here: frostbite. It comes at 72 px, twice a normal sign, lit red. It stays large for about a second.']),
            ('The same at night, halo at 100', strip(fr('night', 'frost', grow, HUN), gl, 5), []),
            ('2  It only flashes twice', strip(fr('day', 'frost', fl), fn, 5), ['Smaller and quieter. At night with the halo at 100 it is easy to miss:']),
            ('', strip(fr('night', 'frost', fl, HUN), fn, 5), []),
            ('What I would do', strip(fr('day', 'wet', w1), wn, 5), ['Burning and frostbite: large, then shrink.', 'Wet, oiled, too heavy: a little larger, then shrink, as here with "wet". No flash. White light is only for the Watcher.', 'Good states just appear.'])]
    N.sheet('4_a_new_bad_state', 'How he notices a new bad state', 'Pictures only. A piece of the top, left of the ring, true size. Red only for what hurts.', rows, [])


def bad():
    far = lambda im: [glow(im, 700 - 60, 24 - 60, clip(3.2 - np.hypot(*field(120, 120, 60, 60))) + np.exp(-np.hypot(*field(120, 120, 60, 60)) / 9) * .55),
                      glow(im, 1112 - 60, 20 - 60, clip(2.4 - np.hypot(*field(120, 120, 60, 60))) + np.exp(-np.hypot(*field(120, 120, 60, 60)) / 7) * .45)]
    rows = [('Is it going to be bad? My answer', U.B.NO(), ['No, if they stay small, stay on the top edge, and leave the halo free.', 'It is bad with seven or more at once, and it is bad while he looks up a mountain.', 'The bottom left was safer: nothing far away is ever there. You pay with sky for a quiet corner.']),
            ('Two far lights in the sky, no states', crop(top('night', 'C', [], under=far), 150), ['I put two lights near the top edge. This happens when he looks up from a valley.']),
            ('The same with ten states', crop(top('night', 'C', TEN, under=far), 150), ['Both are gone. He would have to tilt the view a little.']),
            ('With three', crop(top('night', 'C', THREE, under=far), 150), ['One of the two is still covered.']),
            ('What makes it less bad', U.B.NO(), ['When he aims, the good signs could fade away. That is a proposal, not drawn.', 'The injector stays at the right with its own clock, and wanted is the halo. With the list from Systems, eight is the most, and that is very rare.'])]
    N.sheet('5_where_it_is_bad', 'Where the top is a bad place', 'Pictures only. The two far lights are put there by me, to test it.', rows, [])


SHOTS = [('day', 'white_day', LV[0], -8, (40, 1, 1), ['fed', 'fire'], 'by a fire, hiding, wanted 35'), ('dusk', 'dusk', LV[2], -18, (-90, 3, 1), ['oil', 'fed'], 'seen, wanted 60, strong wind from the left'),
         ('night', 'night', LV[3], -18, (180, 3, 1), ['load', 'oil', 'wet', 'fed'], 'seen, wanted 100, four states'), ('nbliz', 'night_blizzard', LV[0], -34, (60, 4, 1), ['frost', 'fed'], 'hiding, wanted 35, frostbite')]


def screens():
    rows = []
    for i, (s, f, st, v, w, r, t) in enumerate(SHOTS):
        im = top(s, 'C', r, st, v, w, bars=dict(hp=.45, warm=0) if 'frost' in r else None)   # frostbite = no warmth left
        if 'tired' in r:
            P.stamina(im, 948, 690 if s == 'night' else 660, .10, SC[s])
        c = im.copy()
        d = ImageDraw.Draw(im, 'RGBA')                  # the mock-up label, below the signs
        b = d.multiline_textbbox((24, 80), P.FORCED[s], font=N.F(22))
        d.rectangle([b[0] - 10, b[1] - 8, b[2] + 10, b[3] + 8], fill=(14, 15, 18, 215))
        d.multiline_text((24, 80), P.FORCED[s], font=N.F(22), fill=(226, 230, 234))
        im.save(f'{OUT}/screen_{i + 1}_{f}.png')
        rows += [(f'{NAMES[s]}: {t}', im.resize((PW, 607), LS), []), ('The top, true size', crop(c, 230), []), ('The bottom left, true size', c.crop((0, 960, 1080, 1080)), [])]
    N.sheet('6_my_pick_in_four_lights', 'My pick on the whole screen, in four lights', 'Rail C, wanted line 8 px, times as lines. The world is old grey-box stills with the old body. Dusk and the night blizzard are darkened by hand.', rows, [])


def grid():
    im = top('day', 'C', TEN, LV[2])
    im = Image.blend(im, Image.new('RGB', im.size, (18, 20, 24)), .28)
    d = ImageDraw.Draw(im, 'RGBA')
    for x in (888, 1032):
        d.line([(x, 0), (x, 1080)], fill=(*U.CY, 120))
    d.line([(960, 0), (960, 1080)], fill=(*U.MG, 255), width=2)
    for x in (CX - FROM, CX + FROM):
        d.line([(x, 0), (x, 180)], fill=(*U.MG, 255), width=1)
    for y in (39, 48, 123, 1005):
        d.line([(0, y), (1920, y)], fill=(*U.MG, 200), width=1)
    N.sheet('7_grid', 'Where they stand', 'The middle of the ring is the middle of the screen.', [
        ('The whole screen', im.resize((PW, 607), LS), ['The rail is 9 px high, on the top edge.', 'The first sign starts 96 px from the middle on both sides. The halo ends at 87.', 'Signs are 36 px, 3 px apart, and end at 39. Signs that hurt are 45 px and end at 48.', 'Nothing stands above the two bars any more.']),
        ('The top, true size', crop(im), []), ('The bottom left, true size', im.crop((0, 960, 1080, 1080)), [])], [])


def check():
    w = {}
    put = lambda k, v, *a: w.setdefault(k, []).append((round(float(v), 2),) + a)
    lum = lambda im, b: L.lum(np.asarray(im.crop(b), float))
    con = lambda a, b: (max(a, b) + .05) / (min(a, b) + .05)
    for s in SC:
        for st in LV:
            im = P.scene(s, 'E', st, 'A', -18, (-90, 3, 1))
            g = lum(im, (CX - 160, 0, CX + 160, 200))
            ln = np.median(g[CY + HR - 2:CY + HR + 3, 155:166])
            put(('wanted line against the sky beside it', st[0]), con(ln, np.median(g[CY + HR + 7:CY + HR + 12, 155:166])), s)
            put(('wanted line against its own edge', st[0]), con(ln, np.median(g[CY + HR + 5:CY + HR + 8, 155:166])), s)
            put(('wanted line against the open sky', st[0]), con(ln, np.median(g[CY + HR + 25:CY + HR + 40, 155:166])), s)
        for nm, st in (('quiet', FREE), ('halo 100', HUN)):
            for k in LAY:
                im = top(s, k, TEN, st)
                pos = []
                old = globals()['sign']
                globals()['sign'] = lambda im, q, x, y, sz, *a, **kw: pos.append((q, x, y, sz))
                LAY[k](im.copy(), TEN, SC[s])
                globals()['sign'] = old
                for q, x, y, sz in pos:
                    r = round(sz * .2)
                    g = lum(im, (x + r, max(0, y + r), x + sz - r, y + sz - r))
                    put(('sign on its plate, ' + nm, k), con(np.percentile(g, 97), np.percentile(g, 20)), s, q)
                if s == 'day' and nm == 'quiet':
                    x = [p[1] for p in pos] + [p[1] + p[3] for p in pos]
                    print(k, 'x', min(x), max(x), 'low', max(p[2] + p[3] for p in pos), 'area', sum(p[3] * (p[3] + min(0, p[2])) for p in pos))
    for k, v in w.items():
        print(k, min(v), flush=True)


if __name__ == '__main__':
    for f in (sys.argv[1:] or ['check', 'halos', 'layouts', 'times', 'fresh', 'bad', 'screens', 'grid']):
        globals()[f]()
