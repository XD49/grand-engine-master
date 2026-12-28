"""The gun block at double height with the injector inside (the director's sketch 12-23, "a bit shorter horizontally" 12-24). A TRY, not picked: the main positions.json is not touched.
   python ui_gun_2.py   -> reports/ui/ui-gun-2/: positions_gun.json, the sheet, true size pictures, and the checks
   way A: 219 wide, everything the approved block has. way B: 144 wide, the narrowest. Both keep the rounds number and the injector where they are today."""
import json
import os
import sys
import numpy as np
from PIL import Image
import ui_grid_1 as U
import ui_pack_30 as K
sys.path.insert(0, os.path.join(U.N.ROOT, 'ArtSource/UI/Hud3D/v03'))
import hud3 as A3
from ui_grid_1 import F, L, WHITE, W

K.use(A3)
OUT = os.path.join(U.N.ROOT, 'reports/ui/ui-gun-2')
OLD = U.right, U.injector
TOP, ROW = 930, 1005                                    # the state row's top line, the bar row's top line
INJ, CLOCK = (1857, 936, 57, 57), (1857, 936, 57, 24)   # the injector's well is today's, to the pixel
ROUNDS = (1782, 1011, 132, 63)                          # today's glass is 132 wide too
WAYS = {'A': dict(block=(1701, TOP, 219, 150), gun=(1707, 936, 132, 57), pic=118, spare=(1707, 1011, 57, 63), mag=(1722, 1032)),
        'B': dict(block=(1776, TOP, 144, 150), gun=(1782, 936, 57, 57), pic=51, spare=None, mag=(1805, 970))}
WAY, GUN = ['A'], [True]
U.TX.update({'injector clock in': (1885.5, 948, 'middle', 20), 'spare A': (1750, 1042.5, 'right', 20), 'spare B': (1833, 980, 'right', 20)})


def cell(im, x, y, w, h, light):
    """a stand-in: Art's approved injector tile, cut in nine and made longer. Only to judge places and reading"""
    c, a = A3.sprite('injector_tile')
    p, k = A3.PAD['injector_tile'], 16
    t = np.dstack([c, a])

    def longer(t, n, ax):
        t = np.swapaxes(t, 0, ax)
        m = t[p + k:t.shape[0] - p - k]
        m = np.concatenate([m, m[::-1]] * (n // len(m) + 1))[:n - 2 * k]
        return np.swapaxes(np.concatenate([t[:p + k], m, t[-p - k:]]), 0, ax)
    if w != 69:
        t = longer(t, w, 1)
    if h != 69:
        t = longer(t, h, 0)
    L.put(im, x - p, y - p, t[..., :3] * A3.dim(light), t[..., 3])


def dark(im, name, ox, oy, h0, box, light):
    """Art's own dark glass, taken from the approved render and made higher in its middle"""
    c, a = A3.sprite(name)
    p = A3.PAD[name]
    x, y, w, h = box
    t = np.dstack([c, a])[p + oy:p + oy + h0, p + ox:p + ox + w]
    m = t[h0 // 2 - 3:h0 // 2 + 3]
    m = np.concatenate([m, m[::-1]] * 9)[:h - h0]
    t = np.concatenate([t[:h0 // 2], m, t[h0 // 2:]])
    L.put(im, x, y, t[..., :3] * A3.dim(light), t[..., 3])


def inj(im, light, n, wait):
    """the same place with a gun and without one, so nothing jumps when he changes hands"""
    x, y = INJ[0] - 6, INJ[1] - 6
    cell(im, x, y, 69, 69, light)
    U.pic(im, 'injector', x + 9, y + 9, 50, light, .6 if wait else 1.0)
    U.text(im, 'injector count', str(n), WHITE, light)
    if wait:                                            # the glass is there only while it counts
        dark(im, 'clock_tab', 6, 6, 18, CLOCK, light)
        U.text(im, 'injector clock in', U.clock(wait), WHITE, light, f'injector clock in {wait}', glass=True)
        U.dirt(im, CLOCK, 79, .5, 0, light)


def right(im, light, n, spare):
    if not GUN[0]:
        return
    q = WAYS[WAY[0]]
    x, y, w, h = q['block']
    g, s = q['gun'], q['spare']
    L.put(im, x + 4, y + 4, np.zeros((h - 4, w - 8, 3)) + np.array((26, 28, 31)) * A3.dim(light), np.ones((h - 4, w - 8)))
    cell(im, g[0] - 6, g[1] - 6, g[2] + 12, 69, light)
    U.pic(im, 'rifle_side', g[0] + (g[2] - q['pic']) // 2, g[1] + (3 if s else 1), q['pic'], light)
    if s:
        cell(im, s[0] - 6, s[1] - 6, 69, 75, light)
    U.sign(im, U.H.ammomask('mag', .55), *q['mag'], (222, 230, 238), light, f'spare {WAY[0]}')
    U.text(im, f'spare {WAY[0]}', str(spare), WHITE, light)
    cell(im, ROUNDS[0] - 6, ROUNDS[1] - 6, 144, 75, light)
    dark(im, 'gun_block', 150, 12, 51, ROUNDS, light)
    U.text(im, 'rounds', str(n), F.RD if n <= 10 else WHITE, light, f'rounds number {n}', glass=True)
    U.dirt(im, ROUNDS, 32, .45, .5 if light != 'fire' else 0, light)


def screen(way, light='day', gun=True, n=32, spare=3, wait=9, inj_=1):
    """way None: the approved one"""
    U.right, U.injector = OLD if way is None else (right, inj)
    WAY[0], GUN[0], A3.GUN[0] = way or 'A', gun, gun
    try:
        return U.screen(light, 'play', .62, .5, False, True, n, spare, wait, inj=inj_)
    finally:
        (U.right, U.injector), GUN[0], A3.GUN[0] = OLD, True, True


def check():
    B = U.BOX
    assert TOP == B['state_tile'][1] and ROW == B['left_block'][1] and INJ[0] - 6 == B['injector'][0] and INJ[1] - 6 == B['injector'][1]
    assert WAYS['A']['block'][2] == 2 * 75 + 69 and WAYS['B']['block'][2] == 75 + 69       # three and two places of the 75 step, from the right edge
    for q in WAYS.values():
        x, y, w, h = q['block']
        assert x + w == W and y + h == 1080 and x == q['gun'][0] - 6 and ROUNDS[0] + ROUNDS[2] == W - 6
    assert ROUNDS[1] == B['slot'][1]                                                     # the glass starts where the item places start
    f = U.ImageFont.truetype(U.S.B612, 60)
    assert f.getlength('188') < 1902 - ROUNDS[0]                                          # three figures fit
    res, seen = {}, ('rounds', 'spare A', 'spare B', 'injector count', 'injector clock in')
    for way in WAYS:
        for l, _ in F.LIGHTS:
            for gun, n, wait in ((True, 32, 9), (True, 9, None), (False, 9, 9)):
                im = screen(way, l, gun, n, 3, wait)
                for key, m, x, y in U.READ:
                    if key in seen:
                        res.setdefault(key + ' red' * (key == 'rounds' and n < 11) + ' no gun' * (not gun), []).append(U.ratio(im, m, x, y))
    for k, v in sorted(res.items(), key=lambda q: min(q[1])):
        print(f'{k}: {min(v):.1f}', flush=True)
        assert min(v) >= (3 if ' red' in k else 4.5), k   # 3 for the big red number, as on the approved screen


def positions():
    P = lambda b: dict(left=b[0], top=b[1], width=b[2], height=b[3], from_bottom_right=[b[0] - W, b[1] - 1080])
    T_ = lambda k: dict(x=U.TX[k][0], middle_y=U.TX[k][1], side=U.TX[k][2], size=U.TX[k][3])
    o = dict(status='TO TRY. Not picked by the director. Do not build it yet.', screen=[W, 1080], lines=dict(top=TOP, cut=[993, 1011], bottom_row=ROW),
             same_in_both=dict(injector_tile=P((1851, 930, 69, 69)), injector_well=P(INJ), injector_picture=P((1860, 939, 50, 50)), injector_count=T_('injector count'), countdown_glass=P(CLOCK), countdown=T_('injector clock in'),
                               rounds_glass=P(ROUNDS), rounds=T_('rounds')),
             no_gun='only injector_tile stays, same place, same count, same countdown inside')
    for k, q in WAYS.items():
        o[k] = dict(block=P(q['block']), gun_well=P(q['gun']), gun_picture_width=q['pic'], spare_well=P(q['spare']) if q['spare'] else 'none: in the gun well, under the gun', spare=T_(f'spare {k}'))
    json.dump(o, open(os.path.join(OUT, 'positions_gun.json'), 'w', encoding='utf8'), indent=1)


def sheet():
    z = (1440, 890, 1920, 1080)
    big = lambda im: im.crop(z).resize((1080, 428), Image.LANCZOS)
    a, b, o = screen('A'), screen('B'), screen(None)

    def lines(im):
        g = Image.blend(im, Image.new('RGB', im.size, (18, 20, 24)), .25)
        g = g.crop(z).resize((1080, 428), Image.LANCZOS)
        d = U.ImageDraw.Draw(g, 'RGBA')
        s = 1080 / 480
        for y in (930, 1005):
            v = (y - z[1]) * s
            d.line([(0, v), (1080, v)], fill=(*U.MG, 255), width=2)
            d.rectangle([0, v - 15, 66, v + 15], fill=(12, 13, 16, 235))
            d.text((33, v), str(y), font=U.N.F(24), fill=U.MG, anchor='mm')
        for x in (1626, 1701, 1776, 1851):
            v = (x - z[0]) * s
            d.line([(v, 40), (v, 428)], fill=(*U.CY, 255), width=2)
            d.text((v + 4, 34), str(x), font=U.N.F(24), fill=U.CY, anchor='ls')
        return g
    U.N.sheet('1_gun_block_two_widths', 'The gun block: taller, narrower, injector inside', "Pictures only. Not picked. The metal is a stand-in: Art's injector tile made longer. Art draws the real one.", [
        ('Cons', U.B.NO(), ['A: 219 px wide. It covers 14 % more of the screen than today, because it is taller.', 'B: 144 px wide, 25 % less covered than today. The gun is half as big. Six kinds of gun will be hard to tell apart.', 'Both: the countdown covers the top of the injector while it counts.', 'Without a gun the injector stands alone above an empty corner.', 'Both: the right corner is no longer a mirror of the left one.']),
        ('Today, approved', big(o), []),
        ('A: 219 wide. My pick', big(a), ['As wide as the three states on the left.', 'Gun, number and injector keep their size.']),
        ('B: 144 wide, the narrowest', big(b), ['The number and the injector count keep their size.', 'The gun does not.']),
        ('No gun in his hands', big(screen('A', gun=False)), ['Only the injector stays. It does not move.']),
        ('Ready to use, and 9 rounds left', big(screen('A', n=9, wait=None)), ['No glass on the injector when it is ready.']),
        ('In the dark, B', big(screen('B', 'dark')), []),
        ('The lines', U.A.stack(lines(a), lines(b)), ['Top: 930, the top of the state row.', 'Middle: 1005, the top of the life block and the item bar.'])], [])
    a.save(os.path.join(OUT, 'true_size_A.png')), b.save(os.path.join(OUT, 'true_size_B.png'))


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    positions(), check()
    U.N.OUT = OUT
    sheet()
    px = lambda b: b[2] * b[3]
    print('px covered: today', 294 * 75 + 69 * 69 + 69 * 30, {k: px(q['block']) for k, q in WAYS.items()})
