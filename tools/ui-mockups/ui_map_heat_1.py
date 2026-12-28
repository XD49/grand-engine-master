"""UI-MAP-HEAT-1: the full map as contour lines and heat points. A look study, pictures only.
   python ui_map_heat_1.py   -> reports/ui/ui-map-heat-1/
   REAL: the ground, seed 1 round the crash (ground_seed1.npz, 1 m squares, metres over the crash, from Level Design's dump of the
   game's own land code), the places of the crash fires and of the third sleeper, the heights the clothes open (SYS-CLOTHES-CRAFT-1).
   MINE: where he stands and walked, his fire, the far heat, the machines, every fire's size, and the look."""
import numpy as np
from PIL import Image, ImageDraw, ImageFont
from scipy.ndimage import gaussian_filter, maximum_filter, map_coordinates
from ui_radar_2 import row, stack
import ui_radar_4 as R4
from ui_radar_4 import label, con

OUT = R4.N.ROOT + '/reports/ui/ui-map-heat-1/'
Z_ = np.load(OUT + 'ground_seed1.npz')
UP, X0, Z0 = gaussian_filter(Z_['up_dm'] / 10., 1.2), int(Z_['x0']), int(Z_['z0'])
B612 = __import__('ui_drop_1').U.S.B612
W, H, S = 1920, 1080, 2                                               # one map dot = 2 x 2 px
PXM = 1.6                                                             # px in a metre: the screen shows 1200 x 675 m
LINE, FROST, HIM = np.array((164, 172, 171)), np.array((214, 226, 226)), (226, 232, 230)
HEAT = [(0, (0, 0, 0)), (.22, (92, 34, 8)), (.5, (206, 104, 22)), (.78, (250, 184, 62)), (1, (255, 238, 176))]
YOU = (-46, 62)                                                       # metres east and north of the crash
HOME = (-60, 30, 4)                                                   # east, north, kW
CRASH = [(7.2, -2.4, 14), (16.9, -3.8, 3), (24.2, 27.8, 2), (19, -31.6, 3)]
FAR = (58, 179, 30)                                                   # 156 m from him: at the edge of the late range
SLEEPER = (-360, -120)
STEPS = dict(coat=25, warm=50, suit=125)
MACH = [(38, 118, 200), (47, 126, 205), (30, 131, 196), (-128, -6, 80), (-139, 2, 84)]   # east, north, heading


def at(e, n, you=YOU):
    return W / 2 + (e - you[0]) * PXM, H / 2 - (n - you[1]) * PXM


def ground(you=YOU):
    x = (np.arange(W // S) + .5) * S; y = (np.arange(H // S) + .5) * S
    e = (x - W / 2) / PXM + you[0]; n = (H / 2 - y) / PXM + you[1]
    E, N = np.meshgrid(e, n)
    return E, N, map_coordinates(UP, [N - Z0, E - X0], order=1, mode='nearest')


def edge(k):
    """the dots where a step of height begins: one dot wide"""
    a = np.zeros(k.shape, bool); a[:, 1:] |= k[:, 1:] != k[:, :-1]; a[1:] |= k[1:] != k[:-1]
    return a


def ramp(v):
    s = [q for q, _ in HEAT]
    return np.stack([np.interp(v, s, [c[i] for _, c in HEAT]) for i in range(3)], -1)


def size(kw):
    return 5 + 3.1 * kw ** .5                                        # px, the bright part


def draw(fires, reach=160, frost=None, machines=(), step=5, boxes=True, trail=True, you=YOU, sleeper=True, names=True, seed=3, light='night', dim=1.):
    E, N, U = ground(you)
    rng = np.random.default_rng(seed)
    D = np.hypot(E - you[0], N - you[1])
    inside = D <= reach
    k = np.floor(U / step).astype(int)
    thin = edge(k); fat = edge(np.floor(U / (step * 5)).astype(int))
    gy, gx = np.gradient(U, S / PXM)
    flat = np.hypot(gx, gy) < .22                                     # on gentle ground a step of 2.5 m is drawn too, weaker, so the valley is not empty
    half = edge(np.floor(U / (step / 2)).astype(int)) & flat
    crowd = np.clip(1.25 - np.hypot(gx, gy) * .5, .5, 1)              # lines that stand close are drawn weaker, or a cliff turns into a white field
    a = np.where(fat, .86, np.where(thin, .58 * crowd, np.where(half, .3, 0)))
    a = a * np.where(inside, 1, .72)
    im = a[..., None] * LINE
    if frost is not None:
        over = U >= frost
        # small blobs of the line are left out: only hills more than about 20 m wide count
        over = gaussian_filter(over.astype(float), 5) > .5
        l = edge(over)
        g = gaussian_filter(over.astype(float), 3)
        b_, c_ = np.gradient(g); L = np.hypot(b_, c_) + 1e-9
        yy, xx = np.nonzero(edge(over))
        im = np.where(l[..., None], FROST * dim, im)
        # teeth on the cold side, one each 11 dots along the line
        used = np.zeros(over.shape, bool)
        for y, x in zip(yy, xx):
            if used[max(0, y - 7):y + 8, max(0, x - 7):x + 8].any():
                continue
            used[y, x] = True
            for t in range(1, 7):
                p, q = int(round(y + b_[y, x] / L[y, x] * t)), int(round(x + c_[y, x] / L[y, x] * t))
                if 0 <= p < over.shape[0] and 0 <= q < over.shape[1]:
                    im[p, q] = FROST * dim * (1 - t * .07)
    if trail:                                                        # his own steps, under the heat
        P = np.array([(4, -6), (-8, 2), (-26, 6), (-44, 14), (-55, 24), (-57, 33), (-52, 46), you], float)
        t = np.r_[0, np.cumsum(np.hypot(*np.diff(P, axis=0).T))]; q = np.arange(0, t[-1] - 11, 5)
        for e, n in zip(np.interp(q, t, P[:, 0]), np.interp(q, t, P[:, 1])):
            x, y = at(e, n, you); x, y = int(x / S), int(y / S); im[y:y + 2, x:x + 2] = (206, 214, 214)
    # heat, on the same dots
    v = np.zeros(E.shape)
    halo = np.zeros(E.shape)
    for e, n, kw in fires:
        r = size(kw) / PXM; d = np.hypot(E - e, N - n)
        near = np.hypot(e - you[0], n - you[1]) <= reach
        if near:
            v = np.maximum(v, np.clip(1.22 - d / r * .62, 0, 1))
            halo = halo + .3 * np.exp(-(d / (r * 1.9)) ** 2)
    for e, n, hd in machines:
        if np.hypot(e - you[0], n - you[1]) <= reach:
            for q in range(5):                                       # it moves: a short tail behind it
                a_ = np.radians(hd); d = np.hypot(E - e + np.sin(a_) * q * 3.4, N - n + np.cos(a_) * q * 3.4)
                v = np.maximum(v, np.where(d < 2.5 - q * .28, .4 - q * .05, 0))
    v = np.where(v < .2, 0, v)
    hot = ramp(np.clip(v, 0, 1))
    im = np.where((v > 0)[..., None], hot, im + ramp(np.clip(halo, 0, .5)) * .8)
    im = im * (1 + .09 * (rng.random(E.shape)[..., None] - .5))
    im = im * {'day': 1., 'night': .9}[light]
    im = np.clip(im + rng.random(E.shape)[..., None] ** 14 * 26, 0, 255)
    for _ in range(4):                                               # the slips of the old radar, fewer and smaller
        y, h_ = rng.integers(20, 500), rng.integers(2, 8); im[y:y + h_] = np.roll(im[y:y + h_], rng.integers(-5, 6), 1)
    pic = Image.fromarray(im.astype('uint8')).resize((W, H), 0)
    g = ImageDraw.Draw(pic)
    cx, cy = at(*you, you)
    r = reach * PXM
    for t in np.arange(0, 360, 1.5):                                 # the edge of what he can feel: a dotted ring with a tick each 30 degrees
        q = np.radians(t); x, y = cx + r * np.sin(q), cy - r * np.cos(q)
        if t % 30 == 0:
            g.line((x, y, x + 13 * np.sin(q), y - 13 * np.cos(q)), fill=tuple(FROST.astype(int)), width=2)
        else:
            g.rectangle((x - 1, y - 1, x, y), fill=(168, 176, 176))
    T = lambda x, y, s, z, c=HIM, an='lm': g.text((x, y), s, font=font(z), fill=tuple(int(q) for q in c), anchor=an, stroke_width=3, stroke_fill=(0, 0, 0))
    if sleeper:
        x, y = at(*SLEEPER, you); h6 = [(x + 13 * np.sin(q), y - 13 * np.cos(q)) for q in np.radians(np.arange(0, 361, 60))]
        g.polygon(h6, fill=(0, 0, 0)); g.line(h6, fill=HIM, width=3); g.line((x - 5, y, x + 5, y), fill=HIM, width=3)
    if boxes:
        for e, n, kw in fires:
            d = np.hypot(e - you[0], n - you[1])
            if d > reach or (kw < 10 and (e, n) != HOME[:2]):
                continue
            x, y = at(e, n, you); s = size(kw) + 9
            for a_, b_ in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
                g.line([(x + a_ * s, y + b_ * (s - 7)), (x + a_ * s, y + b_ * s), (x + a_ * (s - 7), y + b_ * s)], fill=(206, 214, 214), width=2)
            T(x + s + 9, y - s + 6, '%d m' % round(d), 22)
    if names:
        top = (U == maximum_filter(U, 110)) & (U > 40)                 # MY ADDITION: the tops carry their height, or a peak looks like a pit
        for y, x in zip(*np.nonzero(top)):
            x, y = x * S, y * S
            if 60 < x < W - 90 and 150 < y < H - 100:
                g.line((x - 4, y, x + 4, y), fill=(168, 176, 176), width=2); g.line((x, y - 4, x, y + 4), fill=(168, 176, 176), width=2)
                T(x + 10, y, '%d m up' % round(U[y // S, x // S]), 18, (168, 176, 176))
        T(cx, cy - r - 28, 'N', 26, an='mm')
        T(cx + r * .72, cy + r * .72 + 16, '%d m' % reach, 20, (168, 176, 176))
    a_ = 11
    g.polygon([(cx, cy - a_ - 4), (cx + a_, cy + a_), (cx, cy + a_ - 6), (cx - a_, cy + a_)], fill=(0, 0, 0), outline=(0, 0, 0), width=4)
    g.polygon([(cx, cy - a_ - 4), (cx + a_, cy + a_), (cx, cy + a_ - 6), (cx - a_, cy + a_)], fill=HIM)
    pic.paste(BARS[light], (0, 1004))
    return pic


def font(z):
    return ImageFont.truetype(B612, z)


MOCK = 'MOCK-UP, not the game. It has no heat range and no frost line yet.'
REAL = 'The ground is real: seed 1, round the crash.'


def raid():
    rng = np.random.default_rng(8); o = []
    for _ in range(38):
        a, d = np.radians(rng.normal(18, 26)), rng.uniform(48, 150)
        o.append((YOU[0] + d * np.sin(a), YOU[1] + d * np.cos(a), np.degrees(a) + 180))
    return o


def main():
    global BARS
    import ui_radar_2 as R2
    a, b = R2.day(), R2.night()
    BARS = dict(day=a.crop((0, 1004, 296, 1080)), night=b.crop((0, 1004, 296, 1080)))
    say = lambda im, *l: label(im, 24, 24, (MOCK, REAL, *l), 18)
    home, hold = HOME, CRASH[0]
    day = draw([(*HOME[:2], 3), CRASH[2]], frost=25, light='day')
    say(day.copy(), 'Day. He wears the coat.', 'His own fire is low, one crash fire still burns.').save(OUT + '1_day.png')
    night = draw([(*HOME[:2], 8), hold])
    say(night.copy(), 'Night. Two fires burn: his, and the wreck.', 'No frost line: it is midnight. He comes back from no height.').save(OUT + '2_night_two_fires.png')
    far = draw([(*HOME[:2], 8), hold, FAR])
    say(far.copy(), 'Night. Something burns at the edge of his range.', 'The map does not say what it is.').save(OUT + '3_far_unknown_heat.png')
    fire = [(*HOME[:2], 4)]
    fr = {k: draw(fire, frost=v, light='day') for k, v in STEPS.items()}
    say(fr['coat'].copy(), 'Day. Poor clothes: the coat.', 'The frost line lies 25 m above the crash.').save(OUT + '4_frost_line_coat.png')
    say(fr['warm'].copy(), 'Day. Better clothes: the warm clothes.', 'The frost line lies 50 m above the crash.').save(OUT + '5_frost_line_warm_clothes.png')
    E, N, U = ground(); 
    for k, v in STEPS.items():
        print(k, 'share of the screen under the line %.0f%%' % (100 * (U < v).mean()))
    stack([row([fr['coat'], fr['warm'], fr['suit']], ['The coat: 25 m', 'Warm clothes: 50 m', 'The mended suit: 125 m'], 960)], head=MOCK + ' ' + REAL + ' The frost line with three kinds of clothes, by day.').save(OUT + '6_frost_line_three_clothes.png')
    five = draw([(*HOME[:2], 8), hold], machines=MACH)
    many = draw([(*HOME[:2], 8), hold], machines=raid())
    say(five.copy(), 'A TRY, not decided: machines as faint heat.', 'Five machines walk in his range. The two fires as before.').save(OUT + '7_machines_five.png')
    q = (560, 180, 1360, 900)
    stack([row([night.crop(q), five.crop(q), many.crop(q)], ['Without machines', 'TRY: five machines', 'TRY: a raid of 38'], 800)], head=MOCK + ' ' + REAL + ' Night. The machines are mine.').save(OUT + '8_machines_with_without.png')
    R = [draw([(*HOME[:2], 8), hold, FAR], reach=k) for k in (80, 120, 160, 300)]
    stack([row(R[:2], ['80 m, the first approved step', '120 m, the second approved step'], 1400), row(R[2:], ['160 m, the last approved step', 'MY IDEA: 300 m'], 1400)], head=MOCK + ' ' + REAL + ' The same night, the same three fires. Only the range differs.').save(OUT + '9_range.png')
    old = Image.open(R4.N.ROOT + '/reports/ui/ui-radar-4/8_to_build_night.png').convert('RGB')
    stack([row([old, far], ['OLD: the round radar. Its ground is drawn by hand', 'NEW: contour lines and heat points. Its ground is real'], 1400)], head=MOCK + ' Not the same moment. The old one shows 80 m to each side, the new one 600 m left and right, 337 m up and down.').save(OUT + '10_old_and_new.png')
    two = [(*HOME[:2], 8), hold]
    N3 = [draw(two, frost=125, light='day'), draw(two, frost=25), draw(two, frost=10), night]
    stack([row(N3[:2], ['By day: 125 m', '19:00: 25 m'], 1400), row(N3[2:], ['21:00: 10 m', 'Midnight: none'], 1400)], head=MOCK + ' ' + REAL + ' The mended suit. The line comes down in the evening.').save(OUT + '11_frost_line_comes_down.png')
    stay = draw(two, frost=125, dim=.5)
    stack([row([night, stay, N3[1]], ['A. Gone all night', 'B. The day line stays, dim (125 m)', 'C. It comes down: here 19:00, 25 m'], 960)], head=MOCK + ' ' + REAL + ' Night, the mended suit.').save(OUT + '12_frost_line_night_choices.png')
    q = (900, 520, 1200, 760)
    more = draw([*two, *CRASH[1:]])
    stack([row([night.crop(q), more.crop(q)], ['The big wreck fire alone', 'With the three small ones: one runs into it'], 900)], head=MOCK + ' Seen three times closer.').save(OUT + '13_small_fire_beside_big.png')
    p = lambda im, e, n, s: con(im, (int(at(e, n)[0] - s), int(at(e, n)[1] - s), int(at(e, n)[0] + s), int(at(e, n)[1] + s)))
    for n, im in (('day', day), ('night', far)):
        print(n, 'him', p(im, *YOU, 14), 'home', p(im, *HOME[:2], 40), 'lines outside', con(im, (100, 100, 300, 300)))
    print('machine', p(five, *MACH[0][:2], 8), 'frost', con(day, (300, 660, 500, 720)))


if __name__ == '__main__':
    main()
