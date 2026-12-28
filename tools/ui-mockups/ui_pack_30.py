"""The open pack with 30 places, 3 rows of 10 (decided 12-23), and the stamina glass by his hands (option B, decided 12-23), on the grid of ui_grid_1.py.
   python ui_pack_30.py   -> reports/ui/ui-grid-1/positions.json, and the checks
   use(): puts the new table and the new openpack into ui_grid_1. Call it after Art's hud3 is imported: hud3 changes the old pack for itself."""
import json
import os
import sys
import numpy as np
from PIL import Image
import ui_grid_1 as U
from ui_grid_1 import F, WHITE, ST, Q, G, X5, W, CB, MID

HAND = ('axe', 'bench')                                 # all he can make without a bench today
PACK = [q for q in F.PACK if q]                         # the same example things as before, in the new places
KG, LIMIT = 196, 500                                    # the things in the picture, by SYS-CARRY-1 (the flakes are my guess: not in the table)
OVER = (250, 146, 132)                                  # too heavy: lighter than the rounds' red, because the words are small
NEW = [
    ('open_panel', X5 - G, 615, 756, 384, CB, 'metal', 'pack open', 'by hand above, pack below, in one frame. 6 px bars'),
    ('hand_title', X5, 621, 744, 36, CB, 'metal', 'pack open', ''),
    ('hand_row', X5, 663, 369, Q, CB, 'metal', 'pack open', '2 of them, + 375 px'),
    ('pack_title', X5, 738, 744, 36, CB, 'metal', 'pack open', 'the weight stands at its right end'),
    ('pack_slot', X5, 780, Q, Q, CB, 'metal', 'pack open', '30: 10 across, 3 down, + 75 px each way. The same rows as list_row'),
    ('stamina_hand', 1025, 623, 20, 158, MID, 'metal', 'while he climbs', "example place, by his hands. Art's own size, not on the 3 px step"),
    ('stamina_glass', 1028, 633, 14, 138, MID, 'glass', 'while he climbs', 'middle of the glass is x 1035. Liquid from below, 138 px x stamina'),
]
GONE = ('open_panel', 'pack_slot', 'hand_row', 'climb_line')
NTEXT = [('pack title', X5 + 6, 756, 'left', 20, ''), ('pack weight', X5 + 738, 756, 'right', 20, 'what he carries / 500. Red over 500. Proposal, the place is not decided'),
         ('by hand title', X5 + 6, 639, 'left', 20, ''), ('by hand word', X5 + 75, 697.5, 'left', 24, '+ 375 px'),
         ('message', 960, 964.5, 'middle', 24, 'one line, at most 744 px. The middle of the state row and the injector. White, with a dark edge around the letters'),
         ('message, pack open', 960, 574.5, 'middle', 24, 'the same line, one row above the open pack')]
kg_ = [KG]


def openpack(im, light, ts):
    x, y, w, h = U.BOX['open_panel']
    F.bracket(im, x, y, w, h, light, 71, None, 3)
    for j, (k, b) in enumerate((('pack title', 'pack_title'), ('by hand title', 'hand_title'))):
        F.well(im, *U.BOX[b], light, 72 + j)
        U.dirt(im, U.BOX[b], 72 + j, .6, 0, light)
        U.text(im, k, k[:-6], WHITE, light)
    U.text(im, 'pack weight', f'{kg_[0]} / {LIMIT}', OVER if kg_[0] > LIMIT else WHITE, light)
    for i in range(30):
        dx, dy = i % 10 * ST, i // 10 * ST
        U.slot(im, X5 + dx, 780 + dy, PACK[i] if i < len(PACK) else None, light, 20 + i, '', False, 'item count', dx, 780 + dy - 1011)
    for i, k in enumerate(HAND):
        q = (X5 + i * 5 * ST, 663, 369, Q)
        F.well(im, *q, light, 75 + i, F.SLOT)
        U.dirt(im, q, 175 + i, .6, 0, light)
        U.pic(im, k, q[0] + 6, q[1] + 5, 59, light)
        U.text(im, 'by hand word', k, WHITE, light, dx=i * 5 * ST)
    statelist(im, light, ts)


def statelist(im, light, ts):
    """as in ui_grid_1, not changed"""
    x, y, w, h = U.BOX['list_panel']
    F.bracket(im, x, y, w, h, light, 78, None, 3)
    for i, b in enumerate(ts):
        q = (6, 780 + i * ST, 432, Q)
        F.well(im, *q, light, 80 + i)
        U.dirt(im, q, 180 + i, .7, 0, light)
        U.sign(im, U.shape(b[1], 42, Q, Q, 13, 13), 3, q[1], (240, 150, 58) if b[2] == U.OR else (222, 230, 238), light, f'list {b[1]}')
        U.text(im, 'state name', b[0], WHITE, light, dy=i * ST)
        U.text(im, 'state line', U.NEWLINE[b[0]], WHITE, light, dy=i * ST)
        if b[3]:
            g = U.BOX['list_clock_glass']
            F.glass(im, *g, light, 80)
            U.text(im, 'list clock', U.clock(b[3]), WHITE, light, 'list clock number', glass=True)
            U.dirt(im, g, 81, .5, 0, light)


def use(A3=None):
    U.PIECES[:] = [p for p in U.PIECES if p[0] not in GONE and p[0] not in {n[0] for n in NEW}] + NEW
    U.BOX.update({p[0]: p[1:5] for p in NEW})           # climb_line stays in BOX: Art's option pictures still ask for it
    U.TEXT[:] = [t for t in U.TEXT if t[0] not in {n[0] for n in NTEXT}] + NTEXT
    U.TX.update({t[0]: t[1:5] for t in NTEXT})
    U.openpack = openpack
    if A3:
        A3.STAM[:] = 'hand', .62
        return metal(A3)


def metal(A3):
    """Art's panel for 3 rows of 10. Until it is rendered: put together from Art's rendered panel for 6 rows of 5"""
    c, a = A3.sprite('pack_panel')
    p = A3.PAD['pack_panel']
    if c.shape[0] == 384 + 2 * p:
        return 'rendered by Art'
    assert c.shape[0] == 492 + 2 * p, c.shape
    o = np.dstack([c, a])
    n = np.zeros((384 + 2 * p, 756 + 2 * p, 4))

    def take(nx, ny, w, h, ox, oy):                     # all in px from the panel's own corner
        n[p + ny:p + ny + h, p + nx:p + nx + w] = o[p + oy:p + oy + h, p + ox:p + ox + w]
    full, L_, R_ = 756 + 2 * p, 6 + p, 6 + p
    take(-p, -p, full, p + 48, -p, -p)                  # top edge and the first title
    take(-p, 48, full, 75, -p, 48)                      # by hand: the edges
    take(6, 48, 369, 75, 381, 123), take(381, 48, 369, 75, 381, 48)
    take(-p, 123, full, 42, -p, 6)                      # second title
    take(-p, 165, full, 219 + p, -p, 273)               # the pack: the last three rows, with the bottom edge
    take(381, 165, 369, 219, 6, 48)                     # slots 6 to 10: the first three rows of the old slots
    take(375, 165, 6, 219, 300, 273)                    # no post between slot 5 and 6
    take(375, 117, 6, 6, 300, 117)
    for y, oy in ((6, 6), (123, 6)):                    # one title well: no post in it
        take(371, y, 14, 36, 420, oy)
    for x, w, ox in ((100, 220, 392), (320, 70, 440), (600, 70, 500)):       # the stamped marks stand on the upper title only
        take(x, 123, w, 36, ox, 6)
    A3._c['pack_panel'] = n[..., :3], n[..., 3]
    return "a stand-in, put together from Art's 6-row render"


def check():
    B = U.BOX
    o = B['open_panel']
    assert o[0] == B['item_bar'][0] and o[2] == B['item_bar'][2] and o[1] + o[3] == 999
    assert [780 + i * ST for i in range(3)] == [B['list_row'][1] + i * ST for i in range(3)] and 780 + 2 * ST + Q == 999
    assert B['hand_title'][1] == o[1] + G and B['hand_row'][1] == B['hand_title'][1] + 36 + G and B['pack_title'][1] == B['hand_row'][1] + Q + G and 780 == B['pack_title'][1] + 36 + G
    assert X5 + 9 * ST + Q == o[0] + o[2] - G
    res = {}
    for l, _ in F.LIGHTS:
        for kg in (KG, 540):
            kg_[0] = kg
            im = U.screen(l, 'pack', n=32)
            for key, m, x, y in U.READ:
                res.setdefault(key + ' over 500' * (key == 'pack weight' and kg > 500), []).append(U.ratio(im, m, x, y))
    kg_[0] = KG
    for k, v in sorted(res.items(), key=lambda q: min(q[1])):
        print(f'{k}: {min(v):.1f}', flush=True)
        assert min(v) >= 4.5, k


def positions():
    U.save()
    p = os.path.join(U.OUT, 'positions.json')
    r = json.load(open(p, encoding='utf8'))
    r['lines']['top']['hand_row'], r['lines']['top']['pack_rows'] = 663, [780, 855, 930]
    json.dump(r, open(p, 'w', encoding='utf8'), indent=1)


def sheet(src):
    im = U.screen('day', 'pack', .8, .55, True, True, 32, 3, 9)
    kg_[0] = 540
    dk = U.screen('dark', 'pack', .8, .55, True, True, 32, 3, 9)
    kg_[0] = KG
    g = Image.blend(im, Image.new('RGB', im.size, (18, 20, 24)), .28)
    d = U.ImageDraw.Draw(g, 'RGBA')
    for x in range(X5, X5 + 744, ST):
        d.rectangle([x, 600, x + Q - 1, 1079], fill=(*U.CY, 26), outline=(*U.CY, 120))
    for y in (615, 663, 738, 780, 855, 930, 1005):
        d.line([(0, y), (1420, y)], fill=(*U.MG, 255), width=2)
        d.rectangle([1420, y - 14, 1482, y + 14], fill=(12, 13, 16, 235))
        d.text((1451, y), str(y), font=U.N.F(22), fill=U.MG, anchor='mm')
    old = Image.open(os.path.join(U.N.ROOT, 'reports/ui/ui-psd-1/3_open_pack_v4_flattened.png')).convert('RGB')
    q, z = (0, 590, 1500, 1080), (1080, 353)
    U.N.sheet('5_pack_30_places', '30 places in the pack: 3 rows of 10', f'Pictures only. The scene is an old still with the old body. The panel metal is {src}.', [
        ('Cons', U.B.NO(), ['The panel is 42 px taller than before.', '"By hand" holds two things. A third needs one more row, 75 px higher.', 'The place of the weight is my proposal. It is not decided.', '+4 degrees in the state list is a proposal too.']),
        ('Before: 20 places', old.crop(q).resize(z, Image.LANCZOS), []),
        ('Now: 30 places', im.crop(q).resize(z, Image.LANCZOS), ['The pack uses the same ten columns as the item bar.', 'Its three rows are the same lines as the three states.']),
        ('The grid on top', g.crop(q).resize(z, Image.LANCZOS), []),
        ('Too heavy, in the dark', dk.crop(q).resize(z, Image.LANCZOS), ['Over 500 the number turns red: no run, no jump, no dodge.'])], [])


if __name__ == '__main__':
    sys.path.insert(0, os.path.join(U.N.ROOT, 'ArtSource/UI/Hud3D/v03'))
    import hud3 as A3
    src = use(A3)
    print('pack metal:', src)
    positions()
    check()
    sheet(src)
