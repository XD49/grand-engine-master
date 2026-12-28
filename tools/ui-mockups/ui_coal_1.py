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


# ---------------------------------------------------------------- the words
IF_FED = 'Lasts the night if you feed it'                         # SYS-COAL-2 version 4, its proposal
WIDE = {YES: 190, NOT: 272, IF_FED: 330}


def say(im, light, t):
    """the words alone, where he looks. No key: he lays the wood on by hand"""
    x, y = U.BOX['prompt_plate'][:2]
    U._worn.clear()
    lay(im, V.nine(cut('tile_b', 0, 0, 69, 69), WIDE[t], 38, 9), x, y, light)
    T.words(im, x + WIDE[t] / 2, y + 19, t, 21, WHITE, light, 'm', False, name='lasts ' + t)
    return im


def screen(world, t, v, light='fire', warm=.9):
    im = whole(world, light, ['fire', 'roof'], v, (-90, 1, 0), warm, .95)
    return say(im, light, t) if t else im


HEAD = ['MOCK-UP, not a game screen. The hut, the coal and the flames are mine.', "Fire of sticks, heater and body: Art's models. Burning times: SYS-COAL-2, a proposal."]
# still, what it is, fuel, minute of the day
ST = [('coal_100', 'first dusk', 100, 20), ('coal_66', 'second dusk', 66, 20), ('coal_33', 'third dusk', 33, 20), ('coal_10', 'fourth day', 10, 10), ('coal_0', 'out', 0, 12)]
WD = [('wood_full', 'two logs at dusk', 7, 20), ('wood_half', '3 min left', 3.5, 23), ('wood_low', 'embers', 1, 25)]
NB = (420, 0, 1440, 900)                                         # the fire in the near view
HB = (560, 380, 1240, 860)                                        # the fire in his own view


def main():
    third = lambda ims, box, names, n=3: strip([i.crop(box).resize(((PW - 5 * (n - 1)) // n, round((box[3] - box[1]) * ((PW - 5 * (n - 1)) // n) / (box[2] - box[0]))), LS) for i in ims], names, 5)
    H = {n: scene('hut', n) for n in ('coal_66', 'wood_full', 'coal_10')}
    C = [scene('near', s[0]) for s in ST[:3]]
    ans = lambda f, m, c=.75: YES if answer(f, m, c)[1] else NOT
    small = lambda t: say(Image.new('RGB', (1920, 1080), (46, 34, 26)), 'fire', t).crop((1095, 540, 1455, 610))
    A1, A2 = screen(H['coal_66'], ans(66, 20), 20), screen(H['wood_full'], ans(7, 20), 14)
    A3_ = screen(H['wood_full'], IF_FED, 14)
    A4 = screen(still('hut_heat_4'), ans(66, 20), 20)
    ev = [ans(12, 20, .25), ans(12, 20, .85), ans(12, 20, .25), ans(24, 20, .25)]
    print('one evening', ev)
    rows = [
        ('Cons first', NO(), ['Not in the game today: these words, coal on a fire, and the home heater.',
                              'He must go back to the fire and look, to see that a wall has helped.',
                              'It counts the wind as it is now. The wind rises at midnight, so near the limit a yes can be wrong.',
                              'It speaks of the fire, not of him. Behind bad walls he can freeze beside a burning fire.',
                              'At dawn it starts to ask about the next night. So a yes can turn to no at that moment.']),
        ('Approved: the words alone. No key', full(A1), ['They show when he stands close and looks at the fire. The "F feed" plate is gone. It was my invention.', 'He feeds it as today: he carries the wood and lays it on the fire.']),
        ('Wood at dusk', full(A2), ['Two logs burn 6 minutes in the crashed hull, and the night is 10. So: no.']),
        ('One evening: the words follow what he does', strip([small(q).resize((534, 104), LS) for q in ev[:2]], ['a wall stands open', 'he closes it'], 6), []),
        ('', strip([small(q).resize((534, 104), LS) for q in ev[2:]], ['a machine breaks it again', 'he lays more coal on'], 6), ['Coal for 12 minutes at dusk. In the last step he lays on 12 minutes more.', 'It counts again when wood or coal goes on or off, when a wall, door or roof opens or closes, and when the wind changes.', 'It takes the wind of the last minute. So the words do not jump with every gust.']),
        ("Tonight's weather: no third wording", NO(), ['A blizzard that puts the fire out is the same answer for him: "Will not last the night". He does the same thing about it.', 'WHY it goes out belongs to a forecast, and that waits.', 'So the weather can be counted later, and these words stay as they are.']),
        ("Systems' third answer, for wood. Not approved", full(A3_), ['Two logs never last the night. So the plain "no" would stand there every evening, and he stops reading it.', 'This one says: you have enough wood here, but you must wake up and feed it.', '- The longest words on the screen. - He may read only "Lasts the night" and sleep.', 'I would take it.']),
        ('Coal: the same count, in the coal itself', third(C, NB, ['first dusk', 'second dusk', 'third dusk']), ['Black on top while the answer is yes, all red when it is no. As on the last page, not changed.']),
        ('At the home heater', full(A4), ['The same words. The five slots stay as approved: they show how much is in it.']),
        ('What is real', NO(), HEAD + ['Yes and no are counted with the wind of an ordinary night, by Systems\' own file. The wind of the moment gives the same words in these cases.', 'No player has seen these pictures.'])]
    N.sheet('1_the_fire_shows_it', 'Does the fire last the night?', 'Version 4. The words are approved. Pictures only, nothing is built.', rows, [])
    for n, im, t in (('2_coal_second_dusk', A1, 'Coal, second dusk.'), ('3_wood_at_dusk', A2, 'Two logs at dusk.'), ('4_wood_if_fed', A3_, "The third answer is Systems' proposal, not approved."), ('5_heater', A4, 'The heater is not in the game.')):
        label(im, 24, 180, HEAD + ['The words are not in the game yet. ' + t]).save(f'{OUT}/{n}_1080p.png')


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
