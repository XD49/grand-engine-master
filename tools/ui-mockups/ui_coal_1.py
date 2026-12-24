"""UI-COAL-1: how the fire at home shows how long its fuel still lasts, wood and coal. Pictures only.
   python ui_coal_1.py [numbers main]   -> reports/ui/ui-coal-1/
   The hut, the coal and the light are rendered by ui_coal_1_render.py (copies in _stills). Flames and smoke are drawn here, in the depth of the picture."""
from ui_scene_1 import *
import json
import sys
from ui_wind_1 import project, splat
OUT = out('ui-coal-1')
S = OUT + '/_stills/'
still = lambda n: Image.open(S + n + '.jpg').convert('RGB')
META = lambda n: json.load(open(S + n + '.json'))
NIGHT, DAY = 10., 20.                                             # minutes, SYS-COAL-2 and the game's clock
FULL = {'wood': 7., 'coal': 90.}


# ---------------------------------------------------------------- the rules of this proposal
def nights(left, to_dusk):
    """for each of the next three nights: the share of it that the fire covers. to_dusk < 0: that night has already begun"""
    o = []
    for i in range(3):
        a, b = to_dusk + i * (DAY + NIGHT), to_dusk + i * (DAY + NIGHT) + NIGHT
        a0 = max(a, 0)
        o.append(float(clip((left - a0) / max(b - a0, 1e-6))))
    return o


slots = lambda left: int(np.ceil(left / 18))                      # the heater's five slots, 18 minutes each


# ---------------------------------------------------------------- flames and smoke
def flames(im, name, h, wide, n=9, seed=2, a=1.0, low=False):
    """tongues in the depth of the picture. h = height of the highest in metres"""
    if not h:
        return im
    m, r = META(name), np.random.default_rng(seed)
    at = np.array(m['fire'])
    x0, y0, z0 = project(m['m'], np.array([at, at + (0, 0, 1)]))
    ppm = abs(y0[0] - y0[1])
    tot = np.zeros((1080, 1920))
    for k in range(n):
        ang, q = r.uniform(0, 6.28), wide * np.sqrt(r.random()) * (0 if k == 0 and not low else 1)
        hk = h * (1 if k == 0 else r.uniform(.40, .85)) * (1 - .35 * q / max(wide, .01))
        wk = (.16 if k == 0 else r.uniform(.07, .12)) * (h / .8) ** .5
        if low:                                                    # coal: short thin tongues out of the gaps, so the lumps stay in sight
            wk = r.uniform(.035, .055)
        N_ = 26000
        t = r.random(N_) ** 1.25
        prof = np.sin(np.pi * np.clip(t * .80 + .20, 0, 1)) ** .9 * (1 - t) ** .30
        ph = r.uniform(0, 6)
        sway = (np.sin(t * 5.2 + ph) * .10 + np.sin(t * 11 + ph * 2) * .035) * hk * t
        off = r.normal(0, .42, N_) * wk * prof
        p = np.array(at) + np.c_[np.cos(ang) * q * (1 - .6 * t) + off + sway, np.sin(ang) * q * (1 - .6 * t) + r.normal(0, .03, N_), (.02 if low else -.10) + t * hk]
        x, y, z = project(m['m'], p)
        tot += splat(x, y, (1 - t * .55), z, max(1.1, .0095 * ppm), .2) / (N_ / (hk * wk * ppm * ppm)) * 1.35
    d = clip(tot * .60)
    c = np.dstack([np.interp(d, [0, .15, .5, 1], [150, 235, 255, 255]), np.interp(d, [0, .15, .45, .75, 1], [22, 78, 140, 200, 236]), np.interp(d, [0, .3, .7, 1], [4, 14, 60, 160])])
    al = clip(d * 1.7) ** 1.15 * a
    g = np.asarray(im, float)
    halo = ND.gaussian_filter(d, .16 * ppm)[..., None] * np.array([96, 40, 9.]) * 1.0
    g = g + halo
    return Image.fromarray((g * (1 - al[..., None]) + c * al[..., None]).clip(0, 255).astype('uint8'))


def smoke(im, thick, grey, seed=3, wind=.55):
    if not thick:
        return im
    m, r, n = META('out'), np.random.default_rng(seed), 260000
    age = r.random(n) ** .75 * 6
    ph = ND.gaussian_filter1d(r.random(400), 5)
    ph = (ph - ph.min()) / np.ptp(ph)
    age = age[r.random(n) < .25 + .75 * ph[(age / 6 * 399).astype(int)]]
    n = len(age)
    p = np.array(m['fire']) + np.c_[wind * age, np.zeros(n), 1.2 * age] + r.normal(0, 1, (n, 3)) * (.13 + .12 * age[:, None])
    p[:, 0] += np.sin(age * 2.1) * .09 * age ** .8
    x, y, z = project(m['m'], p)
    al = clip(1 - np.exp(-splat(x, y, np.exp(-age / 3.6), z, 4.5) * 1.5 * thick)) * (.72 if thick > .5 else .5)
    a = np.asarray(im, float)
    return Image.fromarray((a * (1 - al[..., None]) + np.array(grey, float) * al[..., None]).clip(0, 255).astype('uint8'))


FL = {'wood_full': (.80, .13, 7), 'wood_half': (.55, .13, 6), 'wood_low': (0, 0, 0), 'coal_90': (.40, .36, 13), 'coal_60': (.40, .34, 13), 'coal_31': (.38, .32, 13), 'coal_9': (.16, .20, 4), 'coal_0': (0, 0, 0)}


def scene(view, st):
    h, w, n = FL[st]
    return flames(still(f'{view}_{st}'), f'{view}_{st}', h, w, n, a=1 if st.startswith('wood') else .62, low=st.startswith('coal'))


# ---------------------------------------------------------------- the plain sign
_a = np.radians(np.linspace(38, 322, 40))
_o = np.c_[50 + 42 * np.cos(_a), 50 + 42 * np.sin(_a)]
_b = np.radians(np.linspace(295, 65, 30))
_i = np.c_[66 + 35 * np.cos(_b), 50 + 35 * np.sin(_b)]
S1.SH['moon'] = ([np.vstack([_o, _i])], [])
INK = (222, 230, 238)


def moon(im, x, y, share, light, seed=0, s=36):
    """a night. Bright = the fire lasts through it. Grey = it does not; the line says how much of it"""
    lay(im, V.nine(cut(('tile_a', 'tile_b', 'tile_c')[seed % 3], 0, 0, 69, 69), s, s, 9), x, y, light)
    on = share >= .999
    px = 23
    k = np.asarray(shape('moon', px, s, s, (s - px) / 2, (s - px) / 2 - (0 if on or not share else 2)), float) / 255
    L.put(im, x, y, np.zeros((s, s, 3)) + np.array(INK if on else (78, 84, 92)) * T.SMALLM[light], k * (.96 if on else .9))
    if 0 < share < .999:
        w = s - 8
        L.put(im, x + 4, y + s - 8, np.zeros((4, w, 3)) + 8, np.full((4, w), .85))
        L.put(im, x + 4, y + s - 7, np.zeros((2, w, 3)) + np.array((244, 176, 96)) * T.SMALLM[light], np.broadcast_to(clip(w * share - np.arange(w)), (2, w)))


def ask(im, light, sh, dx=0, dy=0, word='feed'):
    """the approved F plate, and three nights under it"""
    G = U.G
    X, Y, w, h = U.BOX['prompt_plate']
    q = im.copy() if dx or dy else im
    x, y = X, Y
    F.bracket(im, x, y, w, h, light, 31, None, 3)
    F.well(im, x + G, y + G, w - 12, h - 12, light, 32)
    U.dirt(im, (x + G, y + G, w - 12, h - 12), 33, .6, 0, light)
    F.bracket(im, x + 9, y + 9, 30, 30, light, 33, None, 3)
    U._worn.clear()
    U.text(im, 'prompt key', 'F', WHITE, light)
    U.text(im, 'prompt word', word, WHITE, light)
    if sh is not None:
        for i, v in enumerate(sh):
            moon(im, x + (w - 3 * 36 - 2 * 6) // 2 + i * 42, y + h + 5, v, light, i)
    return im


def fire_line(left):
    """the fire's sign in the approved row gets the approved time line, only when less than a night of fuel is left"""
    n, m, c, _, b, z = ALL['fire']
    ALL['fire'] = (n, m, c, left * 60 if left < NIGHT else None, b, z)
    SPAN['fire'] = NIGHT * 60


def screen(world, sh, left, v, light='fire', warm=.9, prompt=True):
    old = ALL['fire']
    fire_line(left)
    try:
        im = whole(world, light, ['fire', 'roof'] if left else ['roof'], v, (-90, 1, 0), warm, .95)
    finally:
        ALL['fire'] = old
    return ask(im, light, sh) if prompt else im


def dial(share, light='fire', px=300):
    """Art's own ring as a gauge on the heater: three moons, a needle, no coloured zones"""
    T2 = P
    im = Image.new('RGB', (1920, 1080), (34, 32, 31))
    T2.piece(im, 'ring', T2.X0, 0, light)
    big = im.crop((CX - 72, CY - 60, CX + 72, CY + 66)).resize((144 * 4, 126 * 4), LS).convert('RGB')
    d = ImageDraw.Draw(big, 'RGBA')
    cx, cy, R0 = 288, 244, 150
    an = lambda u: np.radians(-215 + 250 * u)
    for i in range(10):
        a = an(i / 9)
        r1 = R0 - (30 if i % 3 == 0 else 15)
        d.line([cx + R0 * np.cos(a), cy + R0 * np.sin(a), cx + r1 * np.cos(a), cy + r1 * np.sin(a)], fill=(176, 172, 160, 200), width=7 if i % 3 == 0 else 4)
    for i in range(3):
        a = an((i + 1) / 3)
        m = shape('moon', 34, 34, 34, 0, 0)
        big.paste((178, 174, 162), (int(cx + (R0 - 56) * np.cos(a) - 17), int(cy + (R0 - 56) * np.sin(a) - 17)), m)
    a = an(share)
    t = np.array([np.cos(a), np.sin(a)])
    n = np.array([-t[1], t[0]])
    c = np.array([cx, cy])
    d.polygon([tuple(c + t * (R0 - 26)), tuple(c + n * 8 - t * 34), tuple(c - n * 8 - t * 34)], fill=(196, 188, 170, 255))
    d.ellipse([cx - 15, cy - 15, cx + 15, cy + 15], fill=(58, 55, 52, 255), outline=(20, 19, 18, 255), width=3)
    return big.resize((px, round(px * 126 / 144)), LS)


HEAD = ['MOCK-UP, not a game screen. The hut, the coal and the flames are mine.', "Fire of sticks, heater and body: Art's models. Burning times: SYS-COAL-2, a proposal."]
ST = [('coal_90', 'just fed', 89, 0), ('coal_60', 'second evening', 59, 0), ('coal_31', 'third evening', 29, 0), ('coal_9', 'fourth day', 9, 10), ('coal_0', 'out', 0, 5)]
WD = [('wood_full', 'just fed, 7 min', 7, 0), ('wood_half', '4 min left', 4, -3), ('wood_low', 'embers', 1, -6)]
NB = (420, 0, 1440, 900)                                         # the fire in the near view
HB = (560, 380, 1240, 860)                                        # the fire in his own view


def main():
    third = lambda ims, box, names, n=3: strip([i.crop(box).resize(((PW - 5 * (n - 1)) // n, round((box[3] - box[1]) * ((PW - 5 * (n - 1)) // n) / (box[2] - box[0]))), LS) for i in ims], names, 5)
    C = [scene('near', s[0]) for s in ST]
    W = [scene('near', s[0]) for s in WD]
    H = {s[0]: scene('hut', s[0]) for s in ST + WD}
    heat = {n: still(f'hut_heat_{n}') for n in range(6)}
    row = lambda sts: strip([ask(Image.new('RGB', (1920, 1080), (46, 34, 26)), 'fire', nights(s[2], s[3])).crop((1095, 540, 1300, 660)) for s in sts], [s[1].replace(', ', ',\n').replace('second ', 'second\n').replace('third ', 'third\n').replace('fourth ', 'fourth\n') for s in sts], 4)
    A1 = screen(H['coal_60'], nights(59, 0), 59, 20)
    A2 = screen(H['wood_full'], nights(7, 0), 7, 14)
    A3_ = screen(H['coal_9'], None, 9, 17, prompt=False)
    A4 = screen(heat[4], nights(59, 0), 59, 20)
    o = [smoke(still('out'), 1, (92, 92, 95)), smoke(still('out'), .16, (176, 178, 182)), still('out')]
    sg = []
    for l in (12, 7, 2):
        old = ALL['fire']
        fire_line(l)
        g = Image.new('RGB', (1920, 1080), (46, 34, 26))
        V.lc(g, ['fire', 'roof'], 'fire')
        P.weather(g, 'A', 17, (-90, 1, 0), 'fire')
        ALL['fire'] = old
        sg.append(g.crop((CX - 80, 0, CX + 190, 140)))
    rows = [
        ('Cons first', NO(), ['He must learn the rule of the black coal. Nothing on the screen explains it.',
                              'It holds only for the evening. By day a little black coal may be gone before dark. The moons are right at any hour.',
                              'From where he stands the fire is small. Black against red still reads, the number of lumps does not.',
                              'The fire says nothing when he is far away. Then only the smoke over the roof tells him, and not at night.',
                              'The moons are a guess about the future. A gap in the wall burns the fuel up to 2.5 times as fast, and a bright moon goes grey.',
                              'The coal here is not modelled by Art. I built it to show the idea.']),
        ('1  Coal on the fire itself', third(C[:3], NB, ['just fed', 'second evening', 'third evening']), ['PROPOSAL. My rule: if he sees black coal at dusk, the fire lasts the night.', 'It burns from below. The top goes red last, and the heap sinks.', 'The flame and the heat stay the same all that time, as Systems wants.']),
        ('The last ten minutes, and out', third(C[3:], NB, ['9 minutes left', 'out, by day'], 2), ['No black left, grey ash, the flame sinks, the hut gets darker. This is the loudest sign, and he sees it without looking at the fire.']),
        ('Wood says the same thing faster', third(W, NB, [s[1] for s in WD]), ["Art's own fire already has these three steps. Nothing new to make.", 'It never lasts a night. So he feeds it again, and that is decided.']),
        ('As he sees it, 4 m from the camera, true size', third([H['coal_90'], H['coal_31'], H['coal_9']], (640, 420, 1000, 760), ['just fed', 'third evening', '9 minutes left']), []),
        ('2  The plain sign: three nights under "F feed"', full(A1), ['It shows only while he looks at the fire, close enough to feed it. Nothing new stands on the screen otherwise.', 'A bright moon: the fire lasts through that night.', 'Here: the second evening on coal. This night and the next are safe.']),
        ('The moons as the coal burns down', row(ST[:4]), ['On the fourth day no moon is bright. He must feed it before dark.']),
        ('The same sign with wood, at dusk', full(A2), ['The first moon is grey. The line under it says how much of the night the wood covers: 7 of 10 minutes.', 'He knows at dusk that he must get up once.']),
        ('If he does not look at the fire', full(A3_), ['The fire sign is already in the approved row. PROPOSAL: it gets the approved time line when less than a night of fuel is left.', 'It shows only while the fire warms him. It is not red: feeding it is easy.']),
        ('That line, three times as large', strip([g.crop((132, 0, 236, 50)).resize((312, 150), LS) for g in sg], ['12 min left: no line', '7 minutes', '2 minutes'], 4), []),
        ('From outside: the smoke', third(o, (700, 120, 1500, 1000), ['it burns', 'last ten minutes', 'out']), ['Dark and thick, then a thin pale wisp, then nothing. Smoke that follows the fire is already in the game.', 'It needs a hole in the roof or a chimney. In the fog he sees it only from near.']),
        ('3  On the home heater', full(A4), ['You approved its five glowing slots and its smoke on 9 December. I keep them as they are.', 'One slot is 18 minutes of coal. Two slots or more at dusk: the fire lasts the night.', 'Con: wood lights only one slot. That is honest, but it looks almost empty at once.', 'The heater comes from the older plan. Whether it is in the game now is not decided.']),
        ('The slots: 5, 4, 2, 1, 0', strip([heat[n].crop((880, 420, 1060, 650)).resize((196, 250), LS) for n in (5, 4, 2, 1, 0)], ['just fed', 'second\nevening', 'third\nevening', 'fourth day,\nor wood', 'out,\nby day'], 5), []),
        ('Other ways I looked at', strip([dial(1), dial(.55), dial(.1)], ['a dial: full', 'half', 'nearly out'], 8), ['A dial in the metal of the approved ring. It can only sit on a heater, never on an open fire.', '- One more thing to read where the slots already say it. So no, unless you like it better than the slots.', 'A count of fuel as in Valheim, "14 of 20". Familiar, but he must work out himself how long that lasts, and wood and coal differ 13 times.', 'A clock, "59:00". Exact, but it asks him to do sums about the night.']),
        ('What is real', NO(), HEAD + ['The feels-like numbers are from SYS-COAL-2, or between them. The 90 minutes are not decided. With one day and night there would be one moon.', 'I know what to look for. Nobody else has looked at these pictures yet.'])]
    N.sheet('1_the_fire_shows_it', 'How long the fire still lasts', 'Mock-ups, a proposal. The fire itself first, a plain sign second.', rows, [])
    for n, im in (('2_coal_second_evening', A1), ('3_wood_at_dusk', A2), ('4_nearly_out', A3_), ('5_heater', A4)):
        label(im, 24, 180, HEAD).save(f'{OUT}/{n}_1080p.png')


def numbers():
    for f, l, d, w in (('wood at dusk', 7, 0, 1), ('wood, fed again at 7 min of the night', 7, -7, 1), ('coal at dusk', 89, 0, 1), ('coal, 2nd', 59, 0, 1), ('coal, 3rd', 29, 0, 1), ('coal, 4th day', 9, 10, 1), ('coal fed at noon', 90, 10, 1), ('coal 2nd, open night wind', 59 / 2.5, 0, 1)):
        print(f, [round(x, 2) for x in nights(l, d)], 'slots', slots(l))
    print('black lumps', {t: (int(np.ceil(17 * (t - 10) / 80)) if t > 10 else 0) for t in (90, 60, 31, 20, 11, 9)})
    for n in ('coal_90', 'coal_60', 'coal_31', 'coal_9', 'coal_0'):
        a = np.asarray(scene('hut', n), float).mean(-1)
        print(n, 'wall behind the fire', round(a[300:420, 800:1100].mean(), 1), 'whole picture', round(a.mean(), 1))
    im = screen(scene('hut', 'coal_60'), nights(59, 0), 59, 20)
    x = 1113 + (171 - 120) // 2
    print('contrast: bright moon', con(im, (x + 7, 615, x + 30, 638)), 'grey moon', con(im, (x + 84 + 7, 615, x + 84 + 30, 638)))


if __name__ == '__main__':
    os.makedirs(S, exist_ok=True)
    for f in sys.argv[1:] or ['numbers', 'main']:
        globals()[f]()
