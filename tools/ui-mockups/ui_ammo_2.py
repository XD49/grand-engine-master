"""UI-AMMO-2 (23 Dec): glowing lines for ammo. Mock-ups only, drawn over real Unity stills at true 1080p size."""
import os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
import ui_night_1 as N
from ui_night_1 import F, W, BG, TXT, DIM, ICE, arr, img, load, glow, polymask, text
import ammo_view as V

OUT = os.path.join(N.ROOT, 'reports/ui/ui-ammo-2')
RAW = OUT + '/_raw'
N.OUT = OUT
OR, RD = (232, 138, 40), (214, 62, 48)
YAW = 38
LOW = [(528, 412), (533, 402), (545, 392), (556, 389), (572, 400), (577, 404), (574, 420), (568, 436), (566, 446), (560, 446), (553, 462), (556, 472), (568, 491), (590, 479),
       (600, 476), (600, 465), (606, 457), (608, 436), (612, 436), (612, 457), (616, 460), (618, 475), (618, 485), (614, 490), (614, 519), (621, 524), (621, 536), (615, 538),
       (613, 565), (606, 562), (602, 575), (592, 588), (585, 593), (580, 591), (574, 578), (574, 590), (580, 600), (590, 625), (600, 650), (612, 680), (617, 700), (617, 720),
       (553, 720), (565, 700), (578, 692), (568, 676), (540, 645), (525, 622), (515, 602), (503, 580), (502, 550), (498, 500), (493, 478), (500, 466), (518, 446), (531, 442), (533, 430), (529, 420)]
ARM = [(560, 515), (604, 545), (602, 577), (592, 590), (585, 594), (578, 590), (571, 570), (556, 545)]
CUT = {'aim': ('still_aim.png', N.P), 'low': ('still_low.png', LOW)}
up = lambda im, b: im.crop(b).resize((1920, 1080), Image.BICUBIC)
_bg = {}


def back(name):
    if name not in _bg:
        _bg[name] = {'fire': N.night, 'dark': lambda: img(arr(up(load(RAW + '/still_night.png'), (400, 100, 1280, 595))) * .62),
                     'day': lambda: up(load(RAW + '/still_day.png'), (0, 120, 800, 570)), 'fog': lambda: up(load(RAW + '/still_fog.png'), (400, 100, 1280, 595))}[name]()
    return _bg[name].copy()


def shade(a, name):
    x = np.linspace(-.1, 1, a.shape[1])
    if name == 'fire':
        return N.lit(a, x)
    return a * {'dark': np.array([.085, .1, .125]), 'day': np.array([.95, .97, 1.0]), 'fog': np.array([.72, .74, .77])}[name]


def quad(im, q, col, a=255, ss=4, blur=0, clip=None):
    x0, y0 = np.floor(q.min(0)).astype(int) - 44
    x1, y1 = np.ceil(q.max(0)).astype(int) + 44
    m = Image.new('L', ((x1 - x0) * ss, (y1 - y0) * ss))
    ImageDraw.Draw(m).polygon([((x - x0) * ss, (y - y0) * ss) for x, y in q], fill=a)
    m = m.resize((x1 - x0, y1 - y0), Image.LANCZOS)
    if blur:
        m = m.filter(ImageFilter.GaussianBlur(blur))
    if clip is not None:
        m = Image.fromarray((np.asarray(m) * clip[y0:y1, x0:x1]).astype('uint8'))
    im.paste(Image.new('RGB', m.size, tuple(col)), (x0, y0), m)


def line(im, q, col, name, bloom=1.0, clip=None):
    """a worn indicator: a plain strip, a small faint halo"""
    k = {'fire': .92, 'dark': .8, 'day': 1.0, 'fog': 1.0}[name]
    c = [int(v * k) for v in col]
    h = {'fire': 60, 'dark': 60, 'day': 0, 'fog': 18}[name] * bloom
    if h:
        quad(im, q, c, int(min(255, h)), blur=3 * max(1, bloom ** .5))
    if bloom > 3:
        for b, a in ((14, 255), (14, 255), (14, 255), (7, 255), (7, 255), (3, 255)):
            quad(im, q, (255, 150, 50), a, blur=b)
        c = (255, 225, 170)
    quad(im, q, c, 255, clip=clip)


CAM = V.Cam(9.2)
BUTT = ((0, -.019, -.2506), (0, .049, -.2506))    # the end of the stock, 9 cm


def butt(pose, a=0, b=1, w=.0085):
    p, q = np.array(BUTT[0]), np.array(BUTT[1])
    s, e = p + (q - p) * a, p + (q - p) * b
    x = np.array([w / 2, 0, 0])
    return CAM.px(V.on_rifle(pose, [s - x, e - x, e + x, s + x]))[:, :2]


def scene(name, pose='aim', spares=3, rounds=45, phis=None, yaw=YAW, bloom=1.0, lines=True, through=False, hot=(), gauge=0, side=1):
    im = back(name)
    f, poly = CUT[pose]
    src = load(RAW + '/' + f)
    box = (480, 380, 640, 720)
    s15 = lambda i: i.resize((240, 510), Image.LANCZOS)
    c, m = s15(img(shade(arr(src.crop(box)), name))), s15(polymask(src.size, poly).crop(box))
    im.paste(c, (720, 570), m)
    body = im.copy()
    # belt, spares
    cc = (.005 if pose == 'aim' else -.005, 0, 0)
    amb = {'fire': (46, 33, 26), 'dark': (13, 14, 17), 'day': (52, 54, 58), 'fog': (56, 58, 62)}[name]
    belt = [(1, q) for _, q in V.hip(yaw, cc, y0=.955, y1=.99, rx=.138, rz=.108)]
    pl = [(phis or V.PHI)[i] for i in (3, 4, 5, 2, 1, 0)][:spares]   # the last ones left are the best seen
    qs, st = V.hip(yaw, cc) + [(2, q) for _, q in belt], []
    for i, ph in enumerate(pl):
        fs, l = V.spare(ph * side, yaw, cc)
        qs += [(10 + i * 10 + j, q) for j, q in enumerate(fs)]
        qs.append((10 + i * 10 + 9, l))
        st.append(l)
    x0, y0, x1, y1 = 690, 790, 940, 990
    ids, _ = V.draw(CAM, qs, 3)
    ids = ids[y0 * 3:y1 * 3, x0 * 3:x1 * 3]
    a = arr(im.crop((x0, y0, x1, y1)).resize(((x1 - x0) * 3, (y1 - y0) * 3), Image.NEAREST))
    a[ids == 2] = np.array(amb) * .7
    sh = [1.0, 1.0, .55, 1.5, .75, 1.15]
    for i in range(len(pl)):
        for j in range(6):
            a[ids == 10 + i * 10 + j] = np.array(amb) * sh[j]
        a[ids == 10 + i * 10 + 9] = np.array(amb) * .35
    vis = [(ids == 10 + i * 10 + 9) for i in range(len(pl))]
    t = img(a).resize((x1 - x0, y1 - y0), Image.LANCZOS)
    im.paste(t, (x0, y0))
    for i, l in enumerate(st):
        cl = np.zeros((1080, 1920))
        cl[y0:y1, x0:x1] = np.asarray(Image.fromarray((vis[i] * 255).astype('uint8')).resize((x1 - x0, y1 - y0), Image.LANCZOS)) / 255
        if lines and (cl.sum() > 8 or through):
            line(im, CAM.px(l)[:, :2], (255, 176, 80) if i in hot else OR, name, bloom * (1.8 if i in hot else 1), None if through else cl)
    if pose == 'low' and not through:    # his forearm hangs in front of the outer spares
        am = polymask(src.size, ARM).crop(box)
        im.paste(body.crop((720, 570, 960, 1080)), (720, 570), s15(am))
    # the warmth tube on his back
    p0, p1 = [np.array(v) * 1.5 for v in (((516, 470), (526, 502)) if pose == 'aim' else ((511, 474), (518, 508)))]
    if gauge:
        im = glow(im, lambda d: d.line([tuple(p0), tuple(p1)], fill=(12, 13, 15, 255), width=13))
        e = p1 + (p0 - p1) * gauge
        im = glow(im, lambda d: d.line([tuple(p1), tuple(e)], fill=(*OR, 255), width=6))
    # the loaded line, on the end of the stock
    if rounds is not None:
        quad(im, butt(pose, 0, 1, .014), (7, 8, 9))
        if rounds:
            line(im, butt(pose, .04, .04 + .92 * rounds / 45), RD if rounds <= 10 else OR, name, bloom)
    return im


def number(im, n, x=984, y=568):
    return text(im, (x, y), str(n), 40, RD if n <= 10 else ICE)


def crop(im, x, y, w, h, to=None):
    c = im.crop((x, y, x + w, y + h))
    return c.resize((to, round(h * to / w)), Image.LANCZOS) if to else c


def row(ims, labels, gap=10, px=30):
    w = (W - gap * (len(ims) - 1)) // len(ims)
    ims = [i.resize((w, round(i.height * w / i.width)), Image.LANCZOS) for i in ims]
    o = Image.new('RGB', (W, ims[0].height + 48), BG)
    d = ImageDraw.Draw(o)
    for i, (im, l) in enumerate(zip(ims, labels)):
        o.paste(im, (i * (w + gap), 0))
        d.text((i * (w + gap) + w / 2, ims[0].height + 24), l, font=F(px), fill=TXT, anchor='mm')
    return o


HIP = (690, 800, 230, 190)
GUN = {'aim': (840, 630, 90, 150), 'low': (870, 640, 90, 220)}
FULL = (420, 440, 1080, 608)


def stack(*ims):
    o = Image.new('RGB', (W, sum(i.height for i in ims) + 10 * (len(ims) - 1)), BG)
    y = 0
    for i in ims:
        o.paste(i, (0, y))
        y += i.height + 10
    return o


def page_belt():
    rows = []
    for n, h, ls in [('fire', 'Night, by a fire', ['Easy to read.']), ('dark', 'Night, away from any light', ['The best case. Only the lines show.', 'The dead crewman or a wall behind him changes nothing.']),
                     ('day', 'White daylight snow', ['The worst case. The dark magazine shapes do the work, not the glow.']), ('fog', 'Fog', ['He is only 2 m from the camera, so fog hardly touches the lines.'])]:
        rows.append((h, stack(crop(scene(n, 'aim', 6), *FULL), row([crop(scene(n, 'aim', k), *HIP) for k in (6, 3, 1, 0)], ['6', '3', '1', '0'], px=36)), ls))
    rows[1] = (rows[1][0], rows[1][1], ['The best case. Only the lines show.'])
    N.sheet('1_belt_lines', '1  Spare magazines on the belt', 'Big picture: true size on a 1080p screen. Small ones: the hip, about 1.2 times bigger.', rows,
            ['One line is 39 px tall and 3 px wide on a 1080p screen. The two at the far edge are only 1 to 2 px wide.'])


def xray():
    im = scene('day', 'aim', 0, None)
    R = V.rot(*V.FIT['aim'][1])
    mg = [CAM.px(q)[:, :2] for i, q in V.rifle_quads(np.array(V.FIT['aim'][0]), R) if i == 7]
    c = crop(im, 820, 640, 120, 150).resize((840, 1050), Image.LANCZOS)
    d = ImageDraw.Draw(c)
    for q in mg:
        d.line([tuple((np.array(p) - (820, 640)) * 7) for p in [*q, q[0]]], fill=(80, 200, 255), width=4)
    b = scene('day', 'aim', 0, 45)
    c2 = crop(b, 820, 640, 120, 150).resize((840, 1050), Image.LANCZOS)
    return row([c, c2], ['blue = the magazine, hidden', 'the line on the stock end'], px=32)


def page_rifle():
    st = (45, 22, 10, 0)
    lab = ['45 full', '22 half', '10', '0']
    N.sheet('2_line_on_the_rifle', '2  The magazine in the rifle', 'From our camera the stock hides it completely. A line on it would never be seen.', [
        ('Why the line must move', xray(), ['So the same line shows on the end of the stock, which faces us.']),
        ('Aiming, true size', crop(scene('dark', 'aim', 3, 45), *FULL), ['34 px tall, 3 px wide. One round is 0.7 px.']),
        ('Aiming, 3 times bigger', row([crop(scene('dark', 'aim', 3, k), *GUN['aim']) for k in st], lab), ['Full, half and red can be read. The exact count cannot.']),
        ('Aiming in snow, 3 times bigger', row([crop(scene('day', 'aim', 3, k), *GUN['aim']) for k in st], lab), []),
        ('Not aiming, true size', crop(scene('fire', 'low', 3, 45), *FULL), ['32 px tall. Just as clear.']),
        ('Not aiming, 3 times bigger', row([crop(scene('fire', 'low', 3, k), *GUN['low']) for k in st], lab), [])],
        ['Red at 10 is only 7 px tall. The dry tick sound must carry that warning too.'])


def page_versions():
    b = (700, 480, 535, 500)

    def two(f):
        return row([crop(f(scene('dark', 'aim', 3, 32), 32), *b), crop(f(scene('dark', 'aim', 3, 8), 8), *b)], ['32 rounds', '8 rounds'], px=36)
    x = lambda im: N.cross(im)
    N.sheet('3_three_versions', '3  Pick one: how much number?', 'All at true size. The lines are the same in all three.', [
        ('a  Lines only, never a number', two(lambda i, n: x(i)), ['Con: he cannot know 14 from 20.', 'Pro: the cleanest screen.']),
        ('b  Number while aiming', two(lambda i, n: number(x(i), n)), ['Con: the number does the work, so the line is mostly for looks.', 'Pro: he always knows.']),
        ('c  Number in the last 10 only  (my pick)', two(lambda i, n: number(x(i), n) if n <= 10 else x(i)), ['Con: something pops up in the middle of a fight.', 'Pro: the line covers the easy part. The number comes when it matters.'])])


def page_reload():
    g = (700, 610, 260, 380)
    A = [scene('dark', 'aim', 3, 0), scene('dark', 'aim', 3, None, hot=(2,)), scene('dark', 'aim', 2, None), scene('dark', 'aim', 2, 45)]
    quad(A[1], butt('aim', 0, 1, .014), (7, 8, 9))
    quad(A[2], butt('aim', 0, 1, .014), (7, 8, 9))
    A[3] = A[3]
    line(A[3], butt('aim', .04, .96), (255, 176, 80), 'dark', 1.8)
    N.sheet('4_reload', '4  Reload, 2 seconds', 'Twice as big as on a 1080p screen.', [
        ('At 0 s and 0.5 s', row([crop(A[0], *g), crop(A[1], *g)], ['the rifle line is dark', 'one spare brightens'], px=34), ['It brightens as his hand reaches it.']),
        ('At 1 s and 2 s', row([crop(A[2], *g), crop(A[3], *g)], ['that spare is gone', 'the rifle line lights up'], px=34), ['The new line flashes once, then goes dim.'])],
        ['The hands are not drawn, and he would lower the rifle here. The swap itself is hidden behind the stock, so the lines must tell it.'])


def page_problems():
    g = (690, 760, 260, 230)
    wh = dict(yaw=YAW)
    six = [32 + d for d in (-47, -28, -10, 10, 28, 47)]
    cl = load(RAW + '/still_climb_60.png').crop((480 * 3 + 150, 270, 480 * 3 + 330, 540))
    k = 6
    c = img(arr(cl.resize((180 * k, 270 * k), Image.BICUBIC)) * np.array([.3, .34, .42]))
    z = 468 / 180 / k       # the grid I read it from
    P = lambda x, y: (x / z, y / z)
    d = ImageDraw.Draw(c)
    for i in range(3):
        x, y = P(112 + i * 11, 402 + i * 3)
        c = glow(c, lambda d: d.rectangle([x - 9, y - 26, x + 9, y + 30], fill=(18, 19, 22, 255)))
        c = glow(c, lambda d: d.line([(x, y - 17), (x, y + 20)], fill=(*OR, 255), width=6))
    c = c.crop((0, 150 * 1, 1080, 1130))
    N.sheet('5_problems', '5  What can go wrong', 'Left is the fault. Right is my answer.', [
        ('Which hip?', row([crop(scene('dark', 'aim', 6, side=-1), *g), crop(scene('dark', 'aim', 6), *g)], ['left hip: three hidden', 'right hip: all six seen'], px=32), ['He stands half turned to the right, so his left hip is behind him.', 'Con of the right hip: his left hand has to reach across to it.']),
        ('Lines seen through his body', row([crop(scene('dark', 'aim', 6, side=-1, through=True), *g), crop(scene('dark', 'aim', 6, side=-1), *g)], ['glow drawn on top', 'hidden by his body'], px=32), ['Shown on the left hip, where his body is in the way.', 'The glow must be part of the magazine, never a mark drawn over the picture.']),
        ('Glow turning into a blob', row([crop(scene('dark', 'aim', 6, bloom=7), *g), crop(scene('dark', 'aim', 6), *g)], ['too bright', 'under the glow limit'], px=32), ['Our screen glow starts at brightness 0.95. The lines must stay under it.']),
        ('Six at a glance', row([crop(scene('dark', 'aim', 6, phis=six), *g), crop(scene('dark', 'aim', 6), *g)], ['six in a row', '3 + 3'], px=32), ['The gap lets him see "three and three" without counting.']),
        ('Same orange, two meanings', row([crop(scene('dark', 'aim', 3, gauge=.62), 700, 610, 260, 380), crop(scene('dark', 'aim', 3), 700, 610, 260, 380)], ['warmth tube on', 'warmth tube off, as now'], px=32), ['The warmth tube is switched off in the game today.', 'If it comes back it is the brightest line, and it could be read as ammo.']),
        ('Climbing', c, ['The right hip stays clear, so the spares still read.', 'Con: the end of the stock points down, so the rifle line is not seen. He cannot shoot here anyway.'])],
        ['The spares in the climbing picture are placed by eye.'])


if __name__ == '__main__':
    page_belt()
    page_rifle()
    page_versions()
    page_reload()
    page_problems()
