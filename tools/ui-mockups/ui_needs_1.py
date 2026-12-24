"""UI-NEEDS-1: what the first clothes still need: a picture and two numbers, just above the item bar. Pictures only.
   python ui_needs_1.py   -> reports/ui/ui-needs-1/"""
from ui_drop_1 import *
from ui_scene_1 import full
OUT_ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), 'reports/ui/ui-needs-1')
os.makedirs(OUT_, exist_ok=True)
N.OUT = OUT_
Y, WP, HP = 876, 171, 67                                          # ends 943: the message line of the HUD starts at 952


def tile(im, item, x, y, light):
    U._worn.clear()
    lay(im, nine(cut('tile_b', 0, 0, 69, 69), 67, HP, 9), x, y, light)
    U.pic(im, item, x + 8, y + 8, 51, light, 1.0)


def need(im, item, x, y, have, n, light):
    """the approved plate of UI-BUILD-COST-1, but always with both numbers"""
    A3.whole(im, 'prompt_plate', x, y, light)
    U.pic(im, item, x + 8, y + 3, 42, light, 1.0)
    T.words(im, x + 112, y + 25, f'{have}/{n}', 32, WHITE, light, 'm', False, name='need')
    A3.whole(im, 'hold_bar', x, y + 52, light)
    X, W, g = x + 7, WP - 14, 3
    for i in range(n):
        a, b = X + round(i * (W + g) / n), X + round((i + 1) * (W + g) / n) - g
        L.put(im, a, y + 56, np.zeros((7, b - a, 3)) + (np.array(WHITE) * T.SMALLM[light] if i < have else np.array((74, 80, 88))), np.full((7, b - a), .96 if i < have else .75))


def row(im, step, have, light, x=None, y=Y):
    """step: cloth, wood or ready"""
    w = 67 + 6 + (67 if step == 'ready' else WP)
    x = 960 - w // 2 if x is None else x
    tile(im, 'coat', x, y, light)
    if step == 'ready':
        tile(im, 'bench', x + 73, y, light)
    else:
        need(im, 'cloth' if step == 'cloth' else 'deadwood', x + 73, y, have, 3 if step == 'cloth' else 4, light)
    return im


def both(im, light):
    tile(im, 'coat', 748, Y, light)
    need(im, 'cloth', 821, Y, 2, 3, light)
    need(im, 'deadwood', 998, Y, 1, 4, light)
    return im


BAR0 = list(U.F.BAR)


def world_(l, n):
    """n = cloth in the pack: the slot must say the same as the row"""
    a = signs(ground('taken', l, None), 'taken', l)
    U.F.BAR = [(it if not it or it[0] != 'cobble' else (('cloth', n) + tuple(it[2:]) if n else None)) for it in BAR0]
    return hud(a, l, forced=False)


if __name__ == '__main__':
    D_, N_ = {k: world_('day', k) for k in (0, 2, 3)}, {k: world_('night', k) for k in (0, 2, 3)}
    d, n, n3 = D_[2], N_[2], N_[3]
    row(d.copy(), 'cloth', 2, 'day').save(OUT_ + '/2_cloth_day_1080p.png')
    row(n3.copy(), 'wood', 1, 'fire').save(OUT_ + '/3_wood_night_1080p.png')
    row(n3.copy(), 'ready', 0, 'fire').save(OUT_ + '/4_ready_night_1080p.png')
    box = (790, 860, 1130, 1080)

    def st(w, l):
        q = [(0, 'cloth', 0, 'he sees the first cloth'), (2, 'cloth', 2, 'two in the pack'), (3, 'cloth', 3, 'enough: shown for a second'), (3, 'wood', 1, 'then the wood on the bench'), (3, 'ready', 0, 'ready: go to the bench')]
        p = [row(w[c].copy(), t, h, l).crop(box) for c, t, h, _ in q]
        return strip(p[:3], [x[3] for x in q[:3]], 8), strip(p[3:], [x[3] for x in q[3:]], 8)
    rows = [('Weak points first', NO(), ['It is new on the approved HUD, so it is a proposal. Nothing approved moves.', 'It can be read as "make a bench out of a coat" the first time. The coat in front has to teach it.', 'The wood counts what lies on the bench, not what is in the slots below it.', 'The cloth and the dead wood pictures are my stand-ins. Art has not made them.']),
            ('1  One need at a time   (my pick)', full(row(d.copy(), 'cloth', 2, 'day')), ['Just above the slots, in the middle. The message line keeps its place under it.']),
            ('The five moments, by day', st(D_, 'day')[0], []), ('', st(D_, 'day')[1], ['True size. The coat says what it is for. Then a picture and two numbers.', 'One short piece of the line for each cloth or each wood. No words.']),
            ('The same at night', st(N_, 'fire')[0], []), ('', st(N_, 'fire')[1], []),
            ('2  Both needs together', both(d.copy(), 'day').crop((640, 860, 1280, 1080)), ['+ He sees the whole price at once.', '- Twice as wide, and the wood says nothing to him before the cloth is found.']),
            ('3  At the right edge, over the gun', row(d.copy(), 'cloth', 2, 'day', 1920 - 244, 821).crop((1280, 780, 1920, 1080)), ['+ The middle stays free.', '- The pick-up list of UI-DROP-1 wants the same place, and it is far from the slots.'])]
    N.sheet('1_needs_row', 'What the first clothes still need', 'Mock-up, not the game. The snow, the body and the cloth are my scene. The HUD is the approved one.', rows, [])
    p = row(d.copy(), 'cloth', 2, 'day')
    q = row(n.copy(), 'wood', 1, 'fire')
    print('contrast number', con(p, (980, 886, 1070, 918)), con(q, (980, 886, 1070, 918)))
