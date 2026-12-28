"""UI-PACK-3: how the mouse works in the pack. Pictures only.   python ui_pack_3.py   -> reports/ui/ui-pack-3/
   The panel is the approved one, not changed."""
import ui_pack_1 as PK
from ui_pack_1 import *
from PIL import ImageFont

OUT = out('ui-pack-3')
PK.OUT = f'{REPS}/ui-pack-1'
B = (576, 735, 1344, 1080)
HV = [q if q[0] != 'metal' else ('metal', 15) for q in DAY]


def bar_with(more, f):
    old, F.BAR = F.BAR, list(F.BAR)[:6] + more + list(F.BAR)[6 + len(more):]
    try:
        return f()
    finally:
        F.BAR = old


def bar_at(i):
    return at(30 + i)


def cap(im, x, y, s, light='day'):
    """a key or a mouse button, drawn in the picture for the reader. It is not on his screen"""
    d = ImageDraw.Draw(im)
    f = N.font(20) if hasattr(N, 'font') else ImageFont.truetype('arialbd.ttf', 20)
    w = int(d.textlength(s, font=f)) + 20
    d.rounded_rectangle((x, y, x + w, y + 32), 6, fill=(236, 240, 244), outline=(16, 18, 20), width=2)
    d.text((x + w / 2, y + 16), s, font=f, fill=(16, 18, 20), anchor='mm')
    return im


def three(ims, names):
    return strip([q.crop(B).resize((537, round(345 * 537 / 768)), LS) for q in ims], names, 6)


def main():
    fl = DAY[:7] + [('flare', 5)] + DAY[8:]
    # 1. quick move
    s0 = pack(fl)
    light_up(s0, 7, 'day')
    hand(s0, (at(7)[0] - 18, at(7)[1] - 14), None, 0, 'day')
    cap(s0, at(7)[0] - 20, at(7)[1] + 78, 'Shift + left')
    s1 = bar_with([('flare', 7)], lambda: pack(fl[:7] + [None] + fl[8:], held=5 * KG['flare']))
    x, y = bar_at(6)
    frame_(s1, x, y, QQ, QQ, 'day', 1, 3)
    # 2. one by one
    st = [('stick', 25)] + DAY[1:]
    a0 = pack(st, held=2 * 25)
    light_up(a0, 13, 'day')
    hand(a0, 13, 'stick', 25, 'day', 22, 16)
    cap(a0, at(13)[0] - 20, at(13)[1] + 108, 'Right')
    a1 = pack(st + [None] * 3 + [('stick', 1)], held=2 * 24)
    hand(a1, 13, 'stick', 24, 'day', 74, 26)
    # 3. drop one, and the weight
    q0 = pack(HV)
    light_up(q0, 1, 'day')
    hand(q0, (at(1)[0] - 18, at(1)[1] - 14), None, 0, 'day')
    cap(q0, at(1)[0] + 20, at(1)[1] + 78, 'Q')
    h2 = [q if q[0] != 'metal' else ('metal', 14) for q in DAY]
    q1 = pack(h2)
    light_up(q1, 1, 'day')
    hand(q1, (at(1)[0] - 18, at(1)[1] - 14), None, 0, 'day')
    rows = [
        ('Cons first', NO(), ['Not in the game he plays: these three clicks, and this pack panel. There the pack knows only left click.', 'Nothing on the screen teaches these clicks. Minecraft does not either: people learn them from each other.', 'Right click changes its meaning with a stack picked up. On Coder 6\'s new screen it takes the stack back.', 'Q is one key away from Tab, so he can drop a thing by mistake. It lies in front of him.', 'The world does not stop while he sorts.']),
        ('1. Shift and click: it jumps', three([s0, s1], ['5 flares in the pack', 'one click: 7 on the bar']), ['5 flares jump to the 2 on the bar. With none there, they go to the first free place.', 'From the bar it jumps to the pack. With a box open: pack to box, box to pack. This is the click he will use most.']),
        ('2. Right click: one by one', three([a0, a1], ['25 sticks picked up', 'one put down, 24 left']), ['He goes on clicking, and each click puts one more down.', 'So he can take exactly 7 sticks for the way. In the game he plays he can only move the whole stack.']),
        ('3. Q over a thing: one falls out', three([q0, q1], ['too heavy: 517', 'one metal less: 497']), ['Our own part: the number answers at once, so he drops just enough to run again.', 'Q held: the whole stack. In the world Q already works so: a press puts one down, held puts all down.', 'The white key labels are for this page only. They are not on his screen.']),
        ('The whole screen', full(q0), ['The panel is not changed.']),
    ]
    N.sheet('1_the_mouse', 'The mouse in the pack', 'Pictures only. The world is a real game still. The panel is not changed.', rows, [])
    MK = ['MOCK-UP, not a game screen.', 'World: a real game still. Old grey body.', 'White key labels: for this page only.', 'NEW, not in the game yet: ']
    for im, n, t in ((s0, '2_shift_1080p', 'Shift + left.'), (a0, '3_one_by_one_1080p', 'right click, one by one.'), (q0, '4_drop_one_1080p', 'Q over a thing.')):
        label(im, 24, 180, MK[:3] + [MK[3] + t]).save(f'{OUT}/{n}.png')
    print(kg(HV), kg(h2))


if __name__ == '__main__':
    main()
