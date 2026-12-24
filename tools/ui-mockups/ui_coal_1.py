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
YES, NOT = 'Lasts the night', 'Will not last the night'


# ---------------------------------------------------------------- the one answer, as the game would count it (SYS-COAL-2, wind.py)
def rule():
    here, p = os.getcwd(), os.path.abspath('../../reports/systems/sys-coal-2')
    sys.path.insert(0, p)
    os.chdir(p)
    from wind import lasts
    os.chdir(here)
    return lasts


def answer(fuel, minute, walls=.75):
    """fuel in still-air minutes, minute of the day (0 dawn, 20 dusk, 30 dawn). (minutes until it goes out, does it reach the next dawn)"""
    left = LASTS(fuel, minute, walls) if fuel else 0
    return left, left >= 30 - minute % 30


LASTS = rule()
slots = lambda fuel: int(np.ceil(fuel / 20))                      # the heater's five slots, a fifth of a crate each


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


def moon(im, x, y, on, light, seed=0, s=36):
    """look B: the same answer as a sign. Bright = lasts the night, grey = will not"""
    lay(im, V.nine(cut(('tile_a', 'tile_b', 'tile_c')[seed % 3], 0, 0, 69, 69), s, s, 9), x, y, light)
    px = 23
    k = np.asarray(shape('moon', px, s, s, (s - px) / 2, (s - px) / 2), float) / 255
    L.put(im, x, y, np.zeros((s, s, 3)) + np.array(INK if on else (78, 84, 92)) * T.SMALLM[light], k * (.96 if on else .9))


def ask(im, light, ok, look='words', word='feed'):
    """the approved F plate, and the answer under it"""
    G = U.G
    X, Y, w, h = U.BOX['prompt_plate']
    x, y = X, Y
    F.bracket(im, x, y, w, h, light, 31, None, 3)
    F.well(im, x + G, y + G, w - 12, h - 12, light, 32)
    U.dirt(im, (x + G, y + G, w - 12, h - 12), 33, .6, 0, light)
    F.bracket(im, x + 9, y + 9, 30, 30, light, 33, None, 3)
    U._worn.clear()
    U.text(im, 'prompt key', 'F', WHITE, light)
    U.text(im, 'prompt word', word, WHITE, light)
    if look == 'words':
        w2, t = (190, YES) if ok else (272, NOT)
        lay(im, V.nine(cut('tile_b', 0, 0, 69, 69), w2, 38, 9), x, y + h + 4, light)
        T.words(im, x + w2 / 2, y + h + 23, t, 21, WHITE, light, 'm', False, name='lasts ' + t)
    elif look == 'moon':
        moon(im, x, y + h + 5, ok, light)
    return im


def screen(world, ok, v, light='fire', warm=.9, prompt=True, look='words'):
    im = whole(world, light, ['fire', 'roof'], v, (-90, 1, 0), warm, .95)
    return ask(im, light, ok, look) if prompt else im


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
# still, what it is, fuel, minute of the day
ST = [('coal_100', 'first dusk', 100, 20), ('coal_66', 'second dusk', 66, 20), ('coal_33', 'third dusk', 33, 20), ('coal_10', 'fourth day', 10, 10), ('coal_0', 'out', 0, 12)]
WD = [('wood_full', 'two logs at dusk', 7, 20), ('wood_half', '3 min left', 3.5, 23), ('wood_low', 'embers', 1, 25)]
NB = (420, 0, 1440, 900)                                         # the fire in the near view
HB = (560, 380, 1240, 860)                                        # the fire in his own view


def main():
    third = lambda ims, box, names, n=3: strip([i.crop(box).resize(((PW - 5 * (n - 1)) // n, round((box[3] - box[1]) * ((PW - 5 * (n - 1)) // n) / (box[2] - box[0]))), LS) for i in ims], names, 5)
    C = [scene('near', s[0]) for s in ST]
    W = [scene('near', s[0]) for s in WD]
    H = {s[0]: scene('hut', s[0]) for s in ST + WD}
    heat = {n: still(f'hut_heat_{n}') for n in range(6)}
    small = lambda q, look, w=300: ask(Image.new('RGB', (1920, 1080), (46, 34, 26)), 'fire', q, look).crop((1095, 540, 1095 + w, 660))
    ok = lambda f, m, c=.75: answer(f, m, c)[1]
    A1 = screen(H['coal_66'], ok(66, 20), 20)
    A2 = screen(H['wood_full'], ok(7, 20), 14)
    A3_ = screen(H['coal_10'], None, 17, prompt=False)
    A4 = screen(heat[4], ok(66, 20), 20)
    A5 = screen(H['wood_full'], ok(7, 20), 14, look='moon')
    o = [smoke(still('out'), 1, (92, 92, 95)), smoke(still('out'), .16, (176, 178, 182)), still('out')]
    rows = [
        ('Cons first', NO(), ['The answer is a guess. The game counts with the wind that gets in now. A new gap or a blizzard makes it wrong.',
                              'They are words to read, on a screen that has almost none.',
                              'He gets the answer only when he looks at the fire from close by.',
                              'Red coal cannot turn black again. If he closes a gap, the words can say yes while the coal still looks like no.',
                              'The flame can sink while the words say yes. It says "10 minutes or less", the words say "until dawn or not".',
                              'At dawn the count asks about the next night. So a yes can turn to no at that moment.',
                              'If he never looks, only the sinking flame and the dark tell him. That is the last ten minutes.',
                              'The coal here is not modelled by Art. I built it to show the idea.']),
        ('One answer, counted by the game', full(A1), ['The answer is the one in SYS-COAL-2: does the fuel that is left reach the next dawn, with the wind that gets in?', 'It stands under "F feed", only while he looks at the fire from close by. Second dusk on coal: yes.']),
        ('The same with wood, at dusk', full(A2), ['Two logs last 6 minutes in a hut as tight as the crashed hull. The night is 10. So: no.']),
        ('He feeds it again in the night', strip([small(ok(7, 20), 'words'), small(ok(7, 26), 'words')], ['two logs, at dusk', 'two more, 6 min later'], 4), ['Now it says yes, and he can sleep. Behind bad walls it still says no, and it is right.']),
        ('Look A: words', strip([small(True, 'words'), small(False, 'words')], ['A, words: yes', 'A, words: no'], 4), ['My pick. Nothing to learn, and a wrong guess here kills him.']),
        ('Look B: one moon', strip([small(True, 'moon'), small(False, 'moon')], ['B, one moon: yes', 'B, one moon: no'], 4), ['+ No words, smaller. - He must learn it, and a grey moon can mean "it is not night".']),
        ('Look B on the full screen', full(A5), []),
        ('I changed one of the words', NO(), ['SYS-COAL-2 says "Goes out tonight". By day that is not true for wood: laid at noon, it goes out in 6 minutes, not tonight.', '"Will not last the night" is true at any hour.']),
        ('The coal on the fire', third(C[:3], NB, ['first dusk', 'second dusk', 'third dusk']), ['The same count drives the coal. Black on top: the answer is yes. All red: no. So coal and words do not say two things.', 'It burns from below, and the heap sinks. Nobody has to learn this. The words say it.', 'The flame and the heat stay the same all that time, as Systems wants.']),
        ('The last ten minutes, and out', third(C[3:], NB, ['9 minutes left', 'out, by day'], 2), ['The flame sinks when the same count says 10 minutes or less. Grey ash, and the hut gets darker.']),
        ('Wood', third(W, NB, ['just fed, 6 min', '3 min left', 'embers']), ["Art's own fire already has these three steps. Wood is always in its last ten minutes, so it sinks all the time."]),
        ('As he sees it, 4 m from the camera, true size', third([H['coal_100'], H['coal_33'], H['coal_10']], (640, 420, 1000, 760), ['first dusk', 'third dusk', '9 minutes left']), []),
        ('If he does not look at the fire', full(A3_), ['The approved signs at the top stay as they are. The hut is darker and the fire is small. Nothing else tells him.']),
        ('From outside: the smoke', third(o, (700, 120, 1500, 1000), ['it burns', 'last ten minutes', 'out']), ['Smoke that follows the fire is already in the game. It gets thin when the flame sinks.', 'It needs a hole in the roof or a chimney. In fog and at night he does not see it.']),
        ('On the home heater', full(A4), ['The same line. The five slots and the smoke you approved on 9 December stay as they are. They show how much fuel is in it, not if it lasts the night.', 'Whether this heater is in the game now is not decided.']),
        ('The slots: 5, 4, 2, 1, 0', strip([heat[n].crop((880, 420, 1060, 650)).resize((196, 250), LS) for n in (5, 4, 2, 1, 0)], ['first\ndusk', 'second\ndusk', 'third\ndusk', 'fourth day,\nor wood', 'out,\nby day'], 5), []),
        ('What I dropped', NO(), ['Coal that goes red at a fixed 10 or 17 minutes. That was a second rule, and with 10 it was wrong behind bad walls.', 'Three moons for three nights, and a time line on the approved fire sign. More to read, with a measure of their own.', 'A dial, a count of lumps, a clock: he would have to do the sum himself.']),
        ('What is real', NO(), HEAD + ['The feels-like numbers are from SYS-COAL-2, or between them. A crate of 100 minutes, 89 in a tight hut, is not decided.', 'I know what to look for. No player has seen these pictures.'])]
    N.sheet('1_the_fire_shows_it', 'Does the fire last the night?', 'Mock-ups, a proposal. One answer, counted by the game.', [r for r in rows], [])
    for n, im in (('2_coal_second_dusk', A1), ('3_wood_at_dusk', A2), ('4_nearly_out', A3_), ('5_heater', A4), ('6_look_b_moon', A5)):
        label(im, 24, 180, HEAD).save(f'{OUT}/{n}_1080p.png')


def numbers():
    W_ = (.85, .75, .59, .42, .25)
    print('walls stop', W_)
    for n, f, m in (('crate at dusk', 100, 20), ('66 at dusk', 66, 20), ('33 at dusk', 33, 20), ('10.2 at dusk (the Checker)', 10.2, 20), ('10 at noon', 10, 10), ('two logs at noon', 7, 10), ('two logs at dusk', 7, 20)):
        print(n, [(round(a, 1), 'yes' if b else 'no') for a, b in (answer(f, m, c) for c in W_)])
    r = []
    for c in W_:                                                  # the second wood feeding, when the first is burnt
        t = answer(7, 20, c)[0]
        a, b = answer(7, 20 + t, c)
        r.append((round(t, 1), round(a, 1), 'yes' if b else 'no'))
    print('wood again when the first is out', r)
    print('two more logs at minute 6 of the night, hull', answer(7, 26))


if __name__ == '__main__':
    os.makedirs(S, exist_ok=True)
    for f in sys.argv[1:] or ['numbers', 'main']:
        globals()[f]()
