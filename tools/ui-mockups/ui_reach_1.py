"""UI-CRAFT-1, the bench counts what is in reach: pack, ground and chests within 5 m. One number, and one small line that says where. Pictures only.
   blender -b --factory-startup -P ui_craft_1_render.py -- <_stills> near, then python ui_reach_1.py   -> reports/ui/ui-craft-1/11"""
import ui_craft_1 as C
from ui_craft_1 import *

COATED = [('coat2', 'Coat', '3°', '', True)] + BARE[1:]


def where(pack=0, ground=0, chest=0):
    """nothing to say when all of it is on him"""
    q = [f'{n} {k}' for n, k in (('pack', pack), ('ground', ground), ('chest', chest)) if k]
    return ', '.join(q).capitalize() if ground or chest else ''


def card_(im, x, y, nm, does, needs):
    """the approved card. needs: (picture, name, has, takes, where). A row with the small line has its number up beside the name, as on the panel Worn"""
    up = {f'{a} / {k}' for _, _, a, k, w in needs if w}
    old = B3.words
    B3.words = lambda i, x_, y_, s, *q: old(i, x_, y_ - 12 if s in up else y_, s, *q)
    try:
        card(im, x, y, nm, does, [(p, '' if w else n, a, k) for p, n, a, k, w in needs], 'day')
    finally:
        B3.words = old
    y = max(150, min(y, 609 - 48 - 75 * (1 + len(needs)))) + 48
    for p, n, a, k, w in needs:
        y += 75
        if w:
            words(im, x + 84, y + 23, n, 24, 'day', a >= k)
            words(im, x + 84, y + 53, w, 20, 'day', a >= k)


if __name__ == '__main__':
    if sys.argv[1:] == ['big']:                                   # a test for large numbers and for a thing he lacks, not for the page
        im = darker(still())
        card_(im, 1002, 300, 'Large numbers', ['A test'], [('cloth', 'Cloth', 1197, 20, where(99, 99, 999)), ('metal', 'Metal', 3, 4, where(1, 0, 2))])
        im.crop((980, 280, 1480, 640)).save(S + 'big_test.png')
        sys.exit()
    im = packed(darker(still('near')), [('cloth', 1)] + HAVE1[1:], kg=115)
    worn(im, COATED, '3° warmer')
    at_ = grid(im, MKR + 6, 888, 6, dict(gun=LIST), CAN, 'day', 'gun', 'coat1', None)
    over(im, 'Bench', 1476, 714)
    card_(im, MKR - 12 - 456, at_[1] - 48, 'Warm clothes', CARDS['coat1'][1],
          [('coat2', 'Coat, worn', 1, 1, ''), ('cloth', 'Cloth', 5, 3, where(1, 1, 3))])
    mouse(im, at_[0] + 40, at_[1] + 34)
    tag(im, 'The build has no bench panel, no panel Worn and no chest', 'I laid in the bench, the loose cloth and an old box of', 'Art'"'"'s as the chest. Things and prices are examples', y=130).save(OUT + '/11_bench_in_reach_1080p.png')
