"""UI-BENCH-3, build sheet: the metal and the signs as sprites, one picture with every size, one with every state.
   python ui_bench_build_1.py   -> reports/ui/ui-bench-3/sheet/   The look is the approved one, layout 1, with the four real things of SYS-PRICE-1."""
import ui_bench_3 as B
from ui_bench_3 import *

OUT = f'{REPS}/ui-bench-3/sheet'
os.makedirs(OUT + '/sprites', exist_ok=True)
FOUR = dict(all=[('mag1', 'magazine'), ('coat1', 'warm clothes'), ('a_pick', 'pickaxe'), ('a_sledge', 'sledge')])
B.CARDS.update(
    mag1=('magazine', ['45 rounds for the gun'], [('powder', 'powder', 2, 1), ('metal', 'metal', 3, 1)]),
    coat1=('warm clothes', ['6 degrees warmer than none'], [('coat', 'coat', 1, 1), ('cloth', 'cloth', 5, 3)]),
    a_pick=('pickaxe', ['breaks stone and coal'], [('metal', 'metal', 3, 4), ('stick', 'sticks', 74, 2), ('part', 'machine part', 0, 1)]),
    a_sledge=('sledge', ['carries 800'], [('log', 'logs near the bench', 1, 4), ('reeds', 'reeds', 2, 6)]))


def save(a, n):
    Image.fromarray(a.clip(0, 255).astype('uint8'), 'RGBA').save(f'{OUT}/sprites/{n}.png')


def sprites():
    t, r1, r2, last, e = pieces()
    for a, n in ((t, 'bench_title'), (r1, 'bench_row_a'), (r2, 'bench_row_b'), (last, 'bench_row_last')):
        save(a, n)
    a, e = metal()
    lo = e + 48
    a = a.copy()
    for q, n in ((a[:lo], 'card_title'), (a[lo:lo + 75], 'card_row_a'), (a[lo + 75:lo + 150], 'card_row_b'), (a[lo + 375:], 'card_row_last')):
        q = q.copy()
        if n != 'card_title':
            q[:, e + 456:] = 0
        save(q, n)
    m = HATCH.copy()
    m[:3], m[-3:], m[:, :3], m[:, -3:] = 0, 0, 0, 0
    save(np.dstack([np.zeros((QQ, QQ, 3)) + (92, 101, 112), m * 255]), 'cannot_hatch')
    for n in ('rounds', 'body', 'pick', 'box', 'part', 'engine', 'powder', 'metal', 'cloth', 'reeds', 'log'):
        s = U.shape(n, 100, 114, 114, 7, 7)
        s = s[0] if isinstance(s, tuple) else s
        s = np.asarray(s, float)
        s = s[..., -1] if s.ndim == 3 else s
        save(np.dstack([np.full(s.shape + (3,), 255.), s * 255 / max(s.max(), 1e-6)]), 'sign_' + n)
    print({f: Image.open(f'{OUT}/sprites/{f}').size for f in sorted(os.listdir(OUT + '/sprites'))})


def mark(d, x0, y0, x1, y1, s, side):
    c = (255, 220, 90)
    d.line((x0, y0, x1, y1), fill=c, width=2)
    for x, y in ((x0, y0), (x1, y1)):
        d.line((x - 5, y, x + 5, y) if x0 == x1 else (x, y - 5, x, y + 5), fill=c, width=2)
    x, y = (x0 + x1) / 2, (y0 + y1) / 2
    at = {'l': (x - 9, y, 'rm'), 'r': (x + 9, y, 'lm'), 't': (x, y - 7, 'mb'), 'b': (x, y + 7, 'mt')}[side]
    d.text(at[:2], s, font=N.F(20), fill=c, anchor=at[2], stroke_width=3, stroke_fill=(16, 18, 20))


def main():
    sprites()
    b = base()
    im = right(b, LATE, READY, hover='rifle2')
    d = ImageDraw.Draw(im)
    top = 888 - 48 - 75 * 6
    hx, hy = next((1470 + i % 6 * 75, top + 48 + 75 + i // 6 * 75) for i, (a, _) in enumerate(LATE['gun']) if a == 'rifle2')
    cy = max(150, min(hy - 48, 609 - 48 - 300))
    mark(d, 1464, top - 20, 1920, top - 20, '456', 't')
    mark(d, 996, cy - 20, 1452, cy - 20, 'card 456', 't')
    mark(d, 1452, cy + 330, 1464, cy + 330, '', 'b')
    d.text((1440, cy + 352), 'gap 12', font=N.F(20), fill=(255, 220, 90), anchor='rm', stroke_width=3, stroke_fill=(16, 18, 20))
    mark(d, 1452, top, 1452, top + 48, 'title 48', 'l') if cy + 348 < top else None
    mark(d, 1446, top + 48 + 75, 1446, top + 48 + 150, 'row 75', 'l') if cy + 348 < top else None
    mark(d, 984, cy, 984, cy + 48, '48', 'l')
    mark(d, 984, cy + 48, 984, cy + 123, '75', 'l')
    mark(d, 984, cy + 123, 984, cy + 198, '75', 'l')
    mark(d, 1470, 896, 1539, 896, '69', 'b')
    mark(d, 1545, 896, 1620, 896, 'step 75', 'b')
    d.text((1452, 888), 'bottom edge y 888', font=N.F(20), fill=(255, 220, 90), anchor='rm', stroke_width=3, stroke_fill=(16, 18, 20))
    d.text((910, 900), 'Mock-up, not the game', font=N.F(20), fill=(40, 44, 48))
    im.crop((900, 130, 1920, 930)).save(OUT + '/1_sizes.png')
    rd = {'mag1', 'coat1'}
    C = (990, 250, 1920, 900)
    cells = [('Nothing pointed at', right(b, FOUR, rd)), ('Can be made', right(b, FOUR, rd, hover='mag1')), ('Being made, 60%', right(b, FOUR, rd, hover='mag1', going=.6)),
             ('Something is missing', right(b, FOUR, rd, hover='a_pick')), ('Clothes, he has a coat', right(b, FOUR, rd, hover='coat1')), ('Nothing can be made', right(b, FOUR, set(), hover='a_sledge'))]
    w, h = 930, 650
    s = Image.new('RGB', (2 * w + 20, 3 * (h + 44) + 40), (24, 26, 29))
    d = ImageDraw.Draw(s)
    d.text((10, 8), 'Mock-up, not the game. The numbers are made up, the prices are from SYS-PRICE-1', font=N.F(20), fill=(170, 178, 186))
    for i, (n, q) in enumerate(cells):
        x, y = i % 2 * (w + 20), i // 2 * (h + 44) + 40
        d.text((x + 10, y + 8), n, font=N.F(24), fill=(226, 233, 240))
        s.paste(q.crop(C), (x, y + 40))
    s.save(OUT + '/2_states.png')


if __name__ == '__main__':
    main()
