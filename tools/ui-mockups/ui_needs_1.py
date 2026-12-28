"""UI-NEEDS-1, version 2: what the first clothes still need. The cloth just above the item bar, the wood by the bench ghost. Pictures only.
   python ui_needs_1.py   -> reports/ui/ui-needs-1/      (the snow, the man and the bench: ui_drop_1_render.py, views taken, camp, bench)"""
from ui_drop_1 import *
from ui_scene_1 import full
import ui_build_cost_1 as BC
OUT_ = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), 'reports/ui/ui-needs-1')
os.makedirs(OUT_, exist_ok=True)
N.OUT = OUT_
Y, WP, HP = 876, 171, 67                                          # ends 943: the message line of the HUD starts at 952
PALE = .62                                                       # not there yet
GH = (1052, 330)                                                  # the price plate over the bench ghost
BAR0 = list(U.F.BAR)


def tile(im, item, x, y, light, s=1.0):
    U._worn.clear()
    lay(im, nine(cut('tile_b', 0, 0, 69, 69), 67, HP, 9), x, y, light)
    U.pic(im, item, x + 8, y + 8, 51, light, s)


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


def row(im, have, light, built=False, x=None, y=Y):
    """coat (pale until he has enough), cloth have/3, and at 3 of 3 the bench (pale until it stands)"""
    w = 67 + 6 + WP + (73 if have >= 3 else 0)
    x = 960 - w // 2 if x is None else x
    tile(im, 'coat', x, y, light, 1.0 if have >= 3 else PALE)
    need(im, 'cloth', x + 73, y, have, 3, light)
    if have >= 3:
        tile(im, 'bench', x + 73 + WP + 6, y, light, 1.0 if built else PALE)
    return im


def ghost(im, l):
    """the bench he has set but not paid: dim grey with a hatch, the approved look of UI-BUILD-COST-1"""
    m = np.abs(view('bench')['z'].clip(0, 99) - view('camp')['z'].clip(0, 99)) > .02
    e = m & ~ND.binary_erosion(m, iterations=2)
    yy, xx = np.mgrid[0:1080, 0:1920]
    c = np.array((104, 114, 126) if l == 'night' else (72, 80, 90), float)
    b = view('bench')['alb'][..., None]
    h = (np.where(((xx + yy) % 13) < 4, .85, .42) * m)[..., None]
    a = np.asarray(im, float)
    a = a * (1 - h) + c * (.62 + .55 * b) * h
    a[e] = a[e] * .1 + c * .9
    return Image.fromarray(a.clip(0, 255).astype('uint8'))


def world_(vn, l, cloth, sticks=24, note=()):
    """the slots must say the same as the row and the plate"""
    a = signs(ground(vn, l, 'A'), vn, l) if vn == 'taken' else ground('bench' if vn == 'bench' else 'camp', l, None)
    a = ghost(a, l) if vn == 'ghost' else a
    n = dict(cobble=('cloth', cloth), stick=('stick', sticks))
    U.F.BAR = [it if not it or it[0] not in n else (n[it[0]] + tuple(it[2:]) if n[it[0]][1] else None) for it in BAR0]
    a = hud(a, l, forced=False)
    return label(a, 24, 62, list(note)) if note else a


K = dict(day='day', night='fire')
GN = ['The grey bench is a ghost: he has set it, and it still needs wood.', 'The game asks 4 pieces of dead wood today.', 'Sticks are the approved rule. The number 12 is not approved yet.']


def at_ghost(l, have=5, cloth=1, item='stick', n=12, note=GN):
    im = world_('ghost', l, cloth, 0 if item == 'stick' else 24, note)
    BC.plate(im, *GH, have, n, K[l], item)
    return im


if __name__ == '__main__':
    TK = {(l, c): world_('taken', l, c) for l in ('day', 'night') for c in (0, 2, 3)}
    A1 = row(TK['day', 2].copy(), 2, 'day')
    A1.save(OUT_ + '/2_cloth_day_1080p.png')
    B1, B2 = at_ghost('day'), at_ghost('night')
    B1.save(OUT_ + '/3_wood_at_the_ghost_day_1080p.png')
    B2.save(OUT_ + '/4_wood_at_the_ghost_night_1080p.png')
    RN = ['He looks at the finished bench. The hold F sign is Coder 6\'s and is not drawn.']
    R1 = row(world_('bench', 'night', 3, 12, RN), 3, 'fire', True)
    R1.save(OUT_ + '/5_ready_night_1080p.png')
    R2 = row(world_('bench', 'day', 3, 12, RN), 3, 'day', True)
    box = (780, 860, 1140, 1080)

    def st(l):
        q = [(0, 'he looks at a cloth'), (2, 'he has two'), (3, 'enough: now the bench')]
        return strip([row(TK[l, c].copy(), c, K[l]).crop(box) for c, _ in q], [t for _, t in q], 0)
    v1 = need(im := world_('taken', 'day', 3, 0), 'stick', 911, Y, 5, 12, 'day') or im
    tile(v1, 'coat', 838, Y, 'day')
    gb = (870, 290, 1410, 700)
    rows = [('Weak points first', NO(), ['The game has no such row. It is new on the approved HUD, so it is a proposal. Nothing approved moves.', 'The price is not settled. 3 cloth is what the code takes today. Systems proposes the coat and 3 cloth, or 6 cloth without a coat. That is not approved.', 'The bench takes 4 pieces of dead wood in the game today. I drew sticks, because the stick is your approved wood for crafting. The number 12 is from the code, not from you.', 'The row stands low on the screen. You did not choose that place for building prices. Cloth has no ghost to stand by, so I still use it here.', 'He may not see that the pale coat means "not made yet".', 'The cloth picture is my stand-in.']),
            ('1  Cloth over the slots, wood by the ghost   (my pick)', full(A1), ['The row counts only the cloth. The low teal light on the cloth is the one proposed in UI-DROP-1.']),
            ('The cloth row, by day', st('day'), ['Pale coat: not enough yet. At 3 of 3 the coat is clear and the bench joins it.', 'The bench is pale until it stands.']),
            ('The cloth row, at night', st('night'), []),
            ('The wood, by the bench ghost', strip([B1.crop(gb), B2.crop(gb)], ['by day', 'at night'], 0), ['The approved price plate of UI-BUILD-COST-1, by the bench. One thing is new: the first number.', 'For a wall it is what he HAS. Here it is what already LIES on the bench. It works the same if he lays wood before he has any cloth.']),
            ('Ready', full(R2), ['The bench stands and he has 3 cloth. He looks at the bench. The hold F sign stays by the bench.']),
            ('2  Everything in the row', v1.crop((640, 860, 1280, 1080)), ['This was version 1, here with sticks.', '+ One place for the whole price.', '- He looks down for every stick, and the ghost is in front of him. You did not choose this place for a price.']),
            ('3  The cloth row at the right edge', row(TK['day', 2].copy(), 2, 'day', False, 1920 - 244, 821).crop((1280, 780, 1920, 1080)), ['+ The middle stays free.', '- The pick-up list of UI-DROP-1 wants the same place, and it is far from the slots.'])]
    N.sheet('1_needs_row', 'What the first clothes still need', 'Version 2. Mock-up, not the game. The snow, the man, the body, the cloth and the bench ghost are my scene. The HUD is the approved one.', rows, [])
    print('contrast number: row day', con(A1, (980, 886, 1070, 918)), 'ghost day', con(B1, (GH[0] + 75, 340, GH[0] + 150, 372)), 'ghost night', con(B2, (GH[0] + 75, 340, GH[0] + 150, 372)))
