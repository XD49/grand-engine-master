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
NIGHT, DAY = 10., 20.                                             # minutes, the game's clock. All 'left' here are real minutes in a hut like the hull; fuel is in still-air minutes


# ---------------------------------------------------------------- the rules of this proposal
def nights(left, to_dusk):
    """for each of the next three nights: the share of it that the fire covers. to_dusk < 0: that night has already begun"""
    o = []
    for i in range(3):
        a, b = to_dusk + i * (DAY + NIGHT), to_dusk + i * (DAY + NIGHT) + NIGHT
        a0 = max(a, 0)
        o.append(float(clip((left - a0) / max(b - a0, 1e-6))))
    return o


slots = lambda fuel: int(np.ceil(fuel / 20))                      # the heater's five slots, a fifth of a crate each
black = lambda fuel: int(np.ceil(17 * (fuel - 17) / 83)) if fuel > 17 else 0      # as in the render script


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


FL = {'wood_full': (.80, .13, 7), 'wood_half': (.55, .13, 6), 'wood_low': (0, 0, 0), 'coal_100': (.40, .36, 13), 'coal_66': (.40, .34, 13), 'coal_33': (.38, .32, 13), 'coal_10': (.16, .20, 4), 'coal_0': (0, 0, 0)}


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


def ask(im, light, sh, dx=0, dy=0, word='feed', line=None):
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
    if line:                                                      # the words of SYS-COAL-2 in place of the moons
        w2 = 236
        lay(im, V.nine(cut('tile_b', 0, 0, 69, 69), w2, 38, 9), x, y + h + 4, light)
        T.words(im, x + w2 / 2, y + h + 23, line, 21, WHITE, light, 'm', False, name='lasts ' + line)
    elif sh is not None:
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
ST = [('coal_100', 'just fed', 89, 0), ('coal_66', 'second evening', 59, 0), ('coal_33', 'third evening', 29, 0), ('coal_10', 'fourth day', 9, 10), ('coal_0', 'out', 0, 5)]
FUEL = dict(coal_100=100, coal_66=66, coal_33=33, coal_10=10, coal_0=0)
WD = [('wood_full', 'just fed, 6 min', 6.1, 0), ('wood_half', '3 min left', 3, -3), ('wood_low', 'embers', 1, -5)]
NB = (420, 0, 1440, 900)                                         # the fire in the near view
HB = (560, 380, 1240, 860)                                        # the fire in his own view


def main():
    third = lambda ims, box, names, n=3: strip([i.crop(box).resize(((PW - 5 * (n - 1)) // n, round((box[3] - box[1]) * ((PW - 5 * (n - 1)) // n) / (box[2] - box[0]))), LS) for i in ims], names, 5)
    C = [scene('near', s[0]) for s in ST]
    W = [scene('near', s[0]) for s in WD]
    H = {s[0]: scene('hut', s[0]) for s in ST + WD}
    heat = {n: still(f'hut_heat_{n}') for n in range(6)}
    row = lambda sts: strip([ask(Image.new('RGB', (1920, 1080), (46, 34, 26)), 'fire', nights(s[2], s[3])).crop((1095, 540, 1300, 660)) for s in sts], [s[1].replace(', ', ',\n').replace('second ', 'second\n').replace('third ', 'third\n').replace('fourth ', 'fourth\n') for s in sts], 4)
    A1 = screen(H['coal_66'], nights(59, 0), 59, 20)
    A2 = screen(H['wood_full'], nights(6.1, 0), 6.1, 14)
    A3_ = screen(H['coal_10'], None, 9, 17, prompt=False)
    A4 = screen(heat[4], nights(59, 0), 59, 20)
    o = [smoke(still('out'), 1, (92, 92, 95)), smoke(still('out'), .16, (176, 178, 182)), still('out')]
    sg = []
    for l in (12, 6.1, 2):
        old = ALL['fire']
        fire_line(l)
        g = Image.new('RGB', (1920, 1080), (46, 34, 26))
        V.lc(g, ['fire', 'roof'], 'fire')
        P.weather(g, 'A', 17, (-90, 1, 0), 'fire')
        ALL['fire'] = old
        sg.append(g.crop((CX - 80, 0, CX + 190, 140)))
    rows = [
        ('Cons first', NO(), ['He must learn the rule of the black coal. Nothing on the screen explains it.',
                              'The coal is careful. In a tight hut it can be all red and still last this night. So he sometimes feeds it 5 minutes early.',
                              'It holds at dusk only, and not in a hut that stops less than a quarter of the wind, nor in a blizzard.',
                              'From where he stands the fire is small. Black against red still reads, the number of lumps does not.',
                              'The fire says nothing when he is far away. Then only the smoke over the roof tells him, and not at night.',
                              'The moons are a guess. They count with the wind that gets in now. A new gap or a blizzard turns a bright moon grey.',
                              'The coal here is not modelled by Art. I built it to show the idea.']),
        ('1  Coal on the fire itself', third(C[:3], NB, ['just fed', 'second evening', 'third evening']), ['PROPOSAL. My rule: if he sees black coal at dusk, the fire lasts the night.', 'The last black lump goes red while there is still a night of fuel, even for a bad hut.', 'It burns from below. The top goes red last, and the heap sinks.', 'The flame and the heat stay the same all that time, as Systems wants.']),
        ('The last ten minutes, and out', third(C[3:], NB, ['9 minutes left', 'out, by day'], 2), ['No black left, grey ash, the flame sinks, the hut gets darker. This is the loudest sign, and he sees it without looking at the fire.']),
        ('Wood says the same thing faster', third(W, NB, [s[1] for s in WD]), ["Art's own fire already has these three steps. Nothing new to make.", 'It never lasts a night. Behind good walls he feeds it once more, as decided. Behind bad walls twice.']),
        ('As he sees it, 4 m from the camera, true size', third([H['coal_100'], H['coal_33'], H['coal_10']], (640, 420, 1000, 760), ['just fed', 'third evening', '9 minutes left']), []),
        ('2  The plain sign: three nights under "F feed"', full(A1), ['It shows only while he looks at the fire, close enough to feed it. Nothing new stands on the screen otherwise.', 'A bright moon: the fire lasts through that night.', 'Here: the second evening on coal. This night and the next are safe.']),
        ('The moons as the coal burns down', row(ST[:4]), ['On the fourth day no moon is bright. He must feed it before dark.']),
        ('The same sign with wood, at dusk', full(A2), ['The first moon is grey. The line under it says how much of the night the wood covers: 6 of 10 minutes, in a hut as tight as the crashed hull.', 'He knows at dusk that he must get up once.']),
        ('Or words, as Systems asks (SYS-COAL-2)', strip([ask(Image.new('RGB', (1920, 1080), (46, 34, 26)), 'fire', None, line=q).crop((1095, 540, 1365, 660)) for q in ('Lasts the night', 'Goes out tonight')], ['second evening, coal', 'wood at dusk'], 4), ['+ Nothing to learn. - Words to read on the screen, and it does not say how much is missing or how many nights are left.', 'ONE question for you: moons or words? I pick the moons. If a player does not understand them at once, take the words.']),
        ('If he does not look at the fire', full(A3_), ['The fire sign is already in the approved row. PROPOSAL: it gets a time line when the fire goes out in less than 10 minutes. With wood that is always.', 'The approved lines measure against the full time. This one measures against one night: 6 minutes of wood is a line of 6 tenths.', 'It shows only while the fire warms him. It is not red: feeding it is easy.']),
        ('That line, three times as large', strip([g.crop((132, 0, 236, 50)).resize((312, 150), LS) for g in sg], ['12 min left: no line', '6 min, or new wood', '2 minutes'], 4), []),
        ('From outside: the smoke', third(o, (700, 120, 1500, 1000), ['it burns', 'last ten minutes', 'out']), ['Dark and thick, then a thin pale wisp, then nothing. Smoke that follows the fire is already in the game.', 'It needs a hole in the roof or a chimney. In the fog he sees it only from near.']),
        ('3  On the home heater', full(A4), ['You approved its five glowing slots and its smoke on 9 December. I keep them as they are.', 'One slot is a fifth of a crate, 18 minutes in a tight hut. Two slots or more at dusk: the fire lasts the night, also behind bad walls.', 'Con: wood lights only one slot. That is honest, but it looks almost empty at once.', 'The heater comes from the older plan. Whether it is in the game now is not decided.']),
        ('The slots: 5, 4, 2, 1, 0', strip([heat[n].crop((880, 420, 1060, 650)).resize((196, 250), LS) for n in (5, 4, 2, 1, 0)], ['just fed', 'second\nevening', 'third\nevening', 'fourth day,\nor wood', 'out,\nby day'], 5), []),
        ('Other ways I looked at', strip([dial(1), dial(.55), dial(.1)], ['a dial: full', 'half', 'nearly out'], 8), ['A dial in the metal of the approved ring. It can only sit on a heater, never on an open fire.', '- One more thing to read where the slots already say it. So no, unless you like it better than the slots.', 'A count of fuel as in Valheim, "14 of 20". Familiar, but he must work out himself how long that lasts, and wood and coal differ 14 times.', 'A clock, "59:00". Exact, but it asks him to do sums about the night.']),
        ('What is real', NO(), HEAD + ['The feels-like numbers are from SYS-COAL-2, or between them. A crate of 100 minutes, 89 in a tight hut, is not decided.', 'I know what to look for. Nobody else has looked at these pictures yet.'])]
    N.sheet('1_the_fire_shows_it', 'How long the fire still lasts', 'Mock-ups, a proposal. The fire itself first, a plain sign second.', rows, [])
    for n, im in (('2_coal_second_evening', A1), ('3_wood_at_dusk', A2), ('4_nearly_out', A3_), ('5_heater', A4)):
        label(im, 24, 180, HEAD).save(f'{OUT}/{n}_1080p.png')


def numbers():
    sys.path.insert(0, os.path.abspath('../../reports/systems/sys-coal-2'))
    here = os.getcwd()
    os.chdir('../../reports/systems/sys-coal-2')
    from wind import lasts, wind
    os.chdir(here)
    for cut in (.85, .75, .59, .42, .25):
        use = sum(1 + .25 * wind(20 + s / 60) * (1 - cut) for s in range(600)) / 60
        end = [round(lasts(f, 20, cut), 1) for f in (100, 20.1, 17.1, 7)]
        print(f'walls stop {cut:.0%}: a night takes {use:.1f} | fed at dusk: a crate, two slots, the last black lump, two logs last', end)
    left, t = 100., 20.
    while left > 0:                                               # the hull, fed at dusk
        if round(t * 60) % 1800 == 1200 or round(t * 60) == 6000:
            print('hull, minute', round(t - 20), 'fuel', round(left, 1), 'left', round(lasts(left, t % 30, .75), 1), 'black', black(left), 'slots', slots(left))
        left -= (1 + .25 * wind(t) * .25) / 60
        t += 1 / 60
    for s in ST + WD:
        print(s[0], [round(x, 2) for x in nights(s[2], s[3])])
    for n in ('coal_100', 'coal_66', 'coal_33', 'coal_10', 'coal_0'):
        a = np.asarray(scene('hut', n), float).mean(-1)
        print(n, 'wall behind the fire', round(a[300:420, 800:1100].mean(), 1), 'whole picture', round(a.mean(), 1))
    im = screen(scene('hut', 'coal_66'), nights(59, 0), 59, 20)
    x = 1113 + (171 - 120) // 2
    print('contrast: bright moon', con(im, (x + 7, 615, x + 30, 638)), 'grey moon', con(im, (x + 84 + 7, 615, x + 84 + 30, 638)))


if __name__ == '__main__':
    os.makedirs(S, exist_ok=True)
    for f in sys.argv[1:] or ['numbers', 'main']:
        globals()[f]()
