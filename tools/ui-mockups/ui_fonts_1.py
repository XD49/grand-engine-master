"""UI-AMMO-2, font pages (23 Dec): five free typefaces and today's plain one, in the real uses at true 1080p size."""
import itertools
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont
import ui_night_1 as N
import ui_ammo_2 as A
from ui_night_1 import F, W, BG, TXT, DIM, ICE, arr, img, load, glow

D = A.OUT + '/_fonts/'
RD = (222, 66, 50)
FONTS = [('Arimo[wght].ttf', 'Arimo Bold', 'the plain one: same shapes as the game today'), ('B612-Bold.ttf', 'B612 Bold', 'made for aircraft cockpit screens'),
         ('BarlowCondensed-SemiBold.ttf', 'Barlow Condensed', 'road signs and number plates'), ('RoutedGothic-Regular.ttf', 'Routed Gothic', 'lettering cut into old control panels'),
         ('ShareTechMono-Regular.ttf', 'Share Tech Mono', 'machine read-out, every digit the same width'), ('AllertaStencil-Regular.ttf', 'Allerta Stencil', 'stencilled plate')]
_c = {}


def raw(f, px):
    if (f, px) not in _c:
        t = ImageFont.truetype(D + f, px)
        if 'wght' in f:
            t.set_variation_by_axes([700])
        _c[f, px] = t
    return _c[f, px]


def T(f, px):
    """every face at the same digit height as Arimo at px, so nobody wins by being bigger"""
    h = lambda g: (lambda b: b[3] - b[1])(raw(g, 400).getbbox('0'))
    return raw(f, round(px * h(FONTS[0][0]) / h(f)))


def put(im, xy, s, f, px, col=ICE, a=245, anchor='lm', mode='outline'):
    t = T(f, px)
    x, y = xy
    if anchor[1] == 'm':       # centre on the digits, not on the font's own line box
        b = t.getbbox('0', anchor='ls')
        y, anchor = y - (b[1] + b[3]) / 2, anchor[0] + 's'
    if mode == 'plate':
        b = t.getbbox(s, anchor=anchor)
        im = glow(im, lambda d: d.rounded_rectangle([x + b[0] - 8, y + b[1] - 7, x + b[2] + 8, y + b[3] + 7], 4, fill=(10, 12, 15, 175)))
    if mode in ('shadow', 'outline'):
        im = glow(im, lambda d: d.text((x, y), s, font=t, fill=(0, 0, 0, 190), anchor=anchor), 3)
    if mode == 'outline':
        im = glow(im, lambda d: d.text((x, y), s, font=t, fill=(8, 10, 13, 225), anchor=anchor, stroke_width=2, stroke_fill=(8, 10, 13, 225)))
    return glow(im, lambda d: d.text((x, y), s, font=t, fill=(*col, a), anchor=anchor))


_b = {}


def base(name):
    if name not in _b:
        if name == 'day':       # the camera a little lower, so the marks lie on snow: the hard case
            im = load(A.RAW + '/still_day.png').crop((240, 270, 1040, 720)).resize((1920, 1080), Image.BICUBIC)
            im.paste(im.crop((420, 740, 800, 1080)).filter(ImageFilter.GaussianBlur(6)), (0, 740))    # the test text, painted out
        else:
            im = A.back(name)
        c, m = N.PROPS['crew']
        w, h = 230, round(230 * c.height / c.width)
        c, m = c.resize((w, h), Image.LANCZOS), m.resize((w, h), Image.LANCZOS)
        c = img(A.shade(arr(c) * 1.05, name))
        im.paste(c, (1330 - w // 2, 850 - h), m)
        _b[name] = im
    return _b[name].copy()


def aim(im, s, f, mode='outline'):
    if mode in ('outline', 'plate'):      # the aim mark needs the same dark edge
        im = glow(im, lambda d: [d.rectangle(q, fill=(8, 10, 13, 200)) for q in
                                 [(941, 537, 954, 543), (966, 537, 979, 543), (957, 521, 963, 534), (957, 546, 963, 559)]])
    return put(N.cross(im), (984, 568), s, f, 40, RD if int(s) <= 10 else ICE, mode=mode)


def prompt(im, f, x=1330, y=600, word='search', mode='outline'):
    tw = T(f, 30).getlength(word)
    x0 = x - (tw + 50) / 2
    im = glow(im, lambda d: d.rounded_rectangle([x0, y - 19, x0 + 38, y + 19], 5, fill=(10, 12, 15, 190), outline=(*ICE, 240), width=2))
    im = put(im, (x0 + 19, y), 'F', f, 26, anchor='mm', mode='bare')
    return put(im, (x0 + 50, y), word, f, 30, mode=mode)


def bar(im, f):
    im = N.bar(im, 1, [('axe', 0), ('match', 0), ('tin', 0)])
    x0 = 960 - (3 * 90 - 9) / 2
    for i, n in ((1, 8), (2, 13)):
        im = put(im, (x0 + i * 90 + 75, 940 + 67), str(n), f, 21, a=245 if i == 1 else 170, anchor='rm', mode='bare')
    return im


def full(name, f, s='32', mode='outline'):
    return bar(prompt(aim(base(name), s, f, mode), f, mode=mode), f)


def tile(name, f):
    im = full(name, f)
    red = aim(base(name), '8', f)
    o = Image.new('RGB', (535, 404), BG)
    o.paste(im.crop((930, 505, 1050, 605)), (0, 0))
    o.paste(red.crop((930, 505, 1050, 605)), (125, 0))
    o.paste(im.crop((820, 930, 1105, 1030)), (250, 0))
    o.paste(im.crop((1062, 560, 1597, 859)), (0, 105))
    return o


LAB = [('dark', 'dark night'), ('fire', 'by the fire'), ('day', 'white snow'), ('fog', 'fog')]


def diff():
    """share of the ink that is NOT common to two digits, best alignment, at the aim-point size"""
    out = {}
    for f, n, _ in FONTS:
        r = []
        for a, b in ('17', '38', '68', '08'):
            g = []
            for s in (a, b):
                m = Image.new('L', (60, 60))
                ImageDraw.Draw(m).text((30, 45), s, font=T(f, 40), fill=255, anchor='ms')
                g.append(np.asarray(m) / 255.)
            r.append(min(1 - np.minimum(g[0], np.roll(g[1], k, 1)).sum() / np.maximum(g[0], np.roll(g[1], k, 1)).sum() for k in range(-6, 7)))
        out[n] = [round(v * 100) for v in r]
    return out


CONS = {
    'Arimo Bold': ['Con: no character at all. It looks like a test build.', 'Pro: every word reads.'],
    'B612 Bold': ['Con: a bit soft and round. It says instrument, not worn metal.', 'Pro: strong strokes and an open 3, and the number does not jump sideways while it counts.'],
    'Barlow Condensed': ['Con: narrow, so 6 and 8 look more alike here than in any other.', 'Pro: the least room. You approved it on 2 December for the old screens.'],
    'Routed Gothic': ['Con: thin strokes, so it fades first. It is also the widest.', 'Pro: the closest to the Frontier control panel.'],
    'Share Tech Mono': ['Con: feels like a computer, not a worn machine.', 'Pro: digits never jump sideways. It would suit an old screen, such as the map.'],
    'Allerta Stencil': ['Con: the cuts make words busy, and a small 8 looks broken.', 'Pro: the strongest flavour. Good for painted plates in the world.']}


def page_use(k, part, rows):
    ps = []
    for f, n, what in rows:
        g = A.stack(A.row([tile(a, f) for a, _ in LAB[:2]], [b for _, b in LAB[:2]]), A.row([tile(a, f) for a, _ in LAB[2:]], [b for _, b in LAB[2:]]))
        ps.append((n + (': my pick' if n == PICK else ''), g, [what[0].upper() + what[1:] + '.'] + CONS[n]))
    N.sheet(k, f'6  Type in real use, part {part}', 'True size on a 1080p screen. All digits are the same height. All have a thin dark outline.', ps)


PICK = 'B612 Bold'


def page_digits():
    df = diff()
    rows = []
    for f, n, _ in FONTS:
        p = Image.new('RGB', (W, 250), (34, 37, 43))
        p = put(p, (40, 66), '0123456789', f, 104, mode='bare')
        for i, q in enumerate(('17', '38', '68', '08')):
            p = put(p, (40 + i * 165, 185), q, f, 60, mode='bare')
            p = put(p, (735 + i * 84, 185), q, f, 40, mode='bare')
        a = df[n]
        rows.append((n, p, [f'Difference: 1/7 {a[0]}%, 3/8 {a[1]}%, 6/8 {a[2]}%, 0/8 {a[3]}%.']))
    N.sheet('7_digits', '7  Can the digits be told apart?', 'Bottom right in each box is the true aim-point size. A higher % means the two digits look less alike.', rows)
    return df


def page_snow():
    f = dict((n, f) for f, n, _ in FONTS)[PICK]
    ps = []
    for m, h, l in [('bare', 'Nothing', 'Lost on snow.'), ('shadow', 'Soft shadow', 'What my earlier pictures used. Weak on snow.'), ('outline', 'Thin dark outline, 2 px  (my pick)', 'Holds on snow, and is hardly noticed at night. The aim mark needs it too: without it, it nearly vanishes.'),
                    ('plate', 'Dark plate', 'The safest read, but a box sits by the aim point all the time.')]:
        g = []
        for w in ('day', 'fog'):
            im = prompt(aim(base(w), '32', f, m), f, mode=m)
            o = Image.new('RGB', (535, 150), BG)
            o.paste(im.crop((930, 490, 1110, 640)), (0, 0))
            o.paste(im.crop((1155, 525, 1505, 675)), (185, 0))
            g.append(o)
        ps.append((h, A.row(g, ['white snow', 'fog']), [l]))
    N.sheet('8_on_snow', '8  What does type need on snow?', f'{PICK}, true size.', ps)


def page_phone():
    ps = []
    for f, n, _ in FONTS:
        ps.append((n, A.row([tile(a, f) for a, _ in LAB], [b for _, b in LAB], px=28), []))
    f = dict((n, f) for f, n, _ in FONTS)[PICK]
    ps.append((f'The whole screen, {PICK}', A.stack(*[full(w, f).resize((W, 608), Image.LANCZOS) for w in ('dark', 'day')]), []))
    N.sheet('9_phone_size', '9  The same pictures, shrunk for a phone', 'Half of true size. The last two are the whole 1080p screen.', ps)


if __name__ == '__main__':
    print(page_digits())
    page_use('6_type_in_use_part1', 1, FONTS[:3])
    page_use('6_type_in_use_part2', 2, FONTS[3:])
    page_snow()
    page_phone()
    w = {n: round(T(f, 40).getlength('32')) for f, n, _ in FONTS}
    print('width of 32', w, 'digit height', raw(FONTS[0][0], 40).getbbox('0'), raw(FONTS[0][0], 21).getbbox('0'))
    print('all digits same width', {n: len({round(T(f, 40).getlength(c), 1) for c in '0123456789'}) == 1 for f, n, _ in FONTS})
