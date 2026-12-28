"""UI-WIND-1: how he reads the wind before he leaves home, and the moment on top of the cliff. Pictures only.
   python ui_wind_1.py [numbers main check]   -> reports/ui/ui-wind-1/
   The cliff and the body are rendered by ui_wind_1_render.py out of Art's kit (copies in _stills). Smoke and snow are drawn here, in the depth of the picture."""
from ui_scene_1 import *
import json
import sys
from PIL import ImageFont
T2 = P
sys.path[:0] = [os.path.join(N.ROOT, 'reports/systems')]
import cold_rules as C

OUT = out('ui-wind-1')
S = OUT + '/_stills/'
still = lambda n: Image.open(S + n + '.jpg').convert('RGB')
META = lambda n: json.load(open(S + n + '.json'))
FOGC = 170.                                                       # the grey of the sky in the render
# ---------------------------------------------------------------- the numbers: SYS-WRECK-4 version 2, and SYS-WRECK-5 for the wind that grows past the top
MADE, SUIT, NONE = (2., 6.), (4., 9.), (0., 0.)                   # wind kept out, warmth
SOLDIER = (0., 3.)
DAYS = [('normal day', 1.2, 1.7), ('windy day', 2.0, 1.7), ('bad morning', 2.0, 3.0)]


def feels(v, wear, h=0.):
    """(feels-like, degrees the wind takes)"""
    t = C.DAY - .06 * h
    bite = (C.chill(t, v) - t) * min(1, max(0, v - wear[0]) / (1 if wear[0] else .001))
    return round(t + bite + wear[1], 1), round(-bite, 1)


def blocks(v):
    return 1 if v < 1.6 else 2 if v < 2.1 else 3 if v < 4.1 else 4


KILL = 4.


def look(v, wear, h=0., ang=-38):
    f, b = feels(v, wear, h)
    return f, ang, blocks(v), 'grey' if b < .3 else 'red' if b >= KILL else 'white', b


def ring(im, v, ang, n, how, light='day', small=None):
    """the decided ring. how: grey = kept out, white = bites through, red = kills"""
    T2.piece(im, 'ring', T2.X0, 0, light)
    a = np.asarray(Image.open(f'{P.HERE}/top_v01/png/mark_0_{n}_{0 if how == "grey" else 1}.png').convert('RGBA'), float)
    cx, cy = CX - T2.X0 + 24, CY + 24                             # the ring's centre inside the sprite
    q = Image.fromarray(a.astype('uint8')).rotate(-ang, Image.BICUBIC, center=(cx, cy))
    a = np.asarray(q, float)
    c = a[..., :3]
    if how == 'red':
        g = c.mean(-1, keepdims=True) / 170
        c = g * np.array(RED) * 1.02
    L.put(im, T2.X0 - 24, -24, clip(c * np.array(F.DIMM[light]) / 255) * 255, a[..., 3] / 255)
    T2.piece(im, 'glass_ring', T2.X0, 0, light)
    if small:                                                     # Systems' way: the wind as a second number
        T2.number(im, v, CX + 1, CY - 7, 23, light)
        d = ImageDraw.Draw(im)
        d.text((CX + 1, CY + 17), small[0], font=ImageFont.truetype(U.S.B612, 17), fill=small[1], anchor='mm')
    else:
        T2.number(im, v, CX + 1, CY + 1, 27, light)
    return im


# ---------------------------------------------------------------- snow and smoke, as points in the depth of the picture
def project(m, p):
    q = np.c_[p, np.ones(len(p))] @ np.array(m).T
    w = np.maximum(q[:, 3], 1e-6)
    return (q[:, 0] / w * .5 + .5) * 1920, (1 - (q[:, 1] / w * .5 + .5)) * 1080, q[:, 3]


def splat(x, y, w, z, blur, near=1.):
    ok = (z > near) & (x >= 0) & (x < 1919) & (y >= 0) & (y < 1079)
    d = np.zeros((1080, 1920))
    np.add.at(d, (y[ok].astype(int), x[ok].astype(int)), np.broadcast_to(w, x.shape)[ok])
    return ND.gaussian_filter(d, blur)


FOGK = {}


def through(dist):
    """how much of a thing still shows through the game's fog at this distance, measured on the rock of my three renders"""
    if not FOGK:
        rock = {}
        for n, d in (('foot13', 17), ('near60_normal', 66), ('near110_normal', 116), ('home182_normal', 188)):
            m = META(n if n == 'foot13' else n.split('_')[0])
            e = np.array([p for p in m['edge'] if 1 < abs(p[0] + 8) and abs(p[0]) < 20])
            e[:, 2] -= 8
            e[:, 1] = 3.5
            x, y, z = project(m['m'], e)
            g = np.asarray(still(n), float).mean(-1)
            rock[d] = np.median([np.median(g[int(b) - 3:int(b) + 4, int(a) - 6:int(a) + 7]) for a, b in zip(x, y) if 10 < a < 1910 and 10 < b < 1070])
        FOGK.update(rock)
    ds = sorted(FOGK)
    return float(np.interp(dist, ds, [(FOGC - FOGK[d]) / (FOGC - 52) for d in ds]))


AMOUNT = dict(normal=0, windy=.42, bad=1.75)


def pour(im, name, day, seed=2, gain=1.):
    """loose snow over the edge and down in front of the rock. The wind of the cliff top carries it"""
    k = AMOUNT[day]
    if not k:
        return im
    m = META(name)
    r = np.random.default_rng(seed)
    e = np.array(m['edge'])
    e = e[np.abs(e[:, 0]) < 42]
    v = {'windy': 3.6, 'bad': 5.0}[day]
    n = 260000
    # it comes in tongues, thick and thin
    xs = e[:, 0]
    t0 = ND.gaussian_filter1d(r.random(len(xs)), 2.2)
    t0 = clip((t0 - np.percentile(t0, 38 if day == 'windy' else 8)) / np.ptp(t0) * 1.7) + (.0 if day == 'windy' else .22)
    i = r.choice(len(xs), n, p=t0 / t0.sum())
    p = e[i] + np.c_[r.uniform(-.3, .3, n), np.zeros(n), np.zeros(n)]
    life = r.exponential(2.4 if day == 'windy' else 4.2, n)
    age = r.random(n) * life
    w = np.array(m['wind'])
    # the first metres out, then the air behind the edge is slack and it falls
    outw = v * .9 * (1 - np.exp(-age / 1.0)) * 1.0
    puff = r.normal(0, 1, (n, 3)) * (.12 + .34 * age[:, None] ** .8)
    p = p + w * outw[:, None] + puff * (1, .7, .8)
    p[:, 2] += .35 * np.exp(-age) + np.sin(p[:, 0] * .7 + seed) * .3 - 1.5 * age * (1 + .1 * age) * .9
    x, y, z = project(m['m'], p)
    f = 1080 / (2 * np.tan(np.radians(35))) / np.maximum(z, 2)    # px per metre
    dist = float(np.median(z))
    d = splat(x, y, (f / f.mean()) ** 0, z, max(1.0, .11 * float(np.median(f))))
    d = d / (float(np.median(f)) ** -2 * n / 700)                 # points per square metre -> thickness

    th = through(dist)
    al = clip(1 - np.exp(-d * k * gain * 1.6))
    col = FOGC + th * (206 - FOGC)
    a = np.asarray(im, float)
    c = np.array([col * .985, col, col * 1.02])
    return Image.fromarray((a * (1 - al[..., None]) + c * al[..., None]).clip(0, 255).astype('uint8'))


def smoke(im, name, wind, seed=3):
    """as the game does it: rises at about 1.2 m/s and moves with 0.6 of the wind (FireView.cs)"""
    m = META(name)
    r = np.random.default_rng(seed)
    n = 220000
    age = r.random(n) ** .75 * 5.
    w = np.array(m['wind'])
    # it leaves the fire in puffs
    ph = ND.gaussian_filter1d(r.random(400), 5)
    ph = (ph - ph.min()) / np.ptp(ph)
    keep = r.random(n) < .25 + .75 * ph[(age / 5. * 399).astype(int)]
    age = age[keep]
    n = len(age)
    p = np.array(m['fire']) + (0, 0, .35) + np.c_[np.zeros(n), np.zeros(n), 1.2 * age] + w * (wind * .6 * age)[:, None]
    p += r.normal(0, 1, (n, 3)) * (.07 + .105 * age[:, None])
    s = np.c_[np.sin(age * 2.3 + 1), np.cos(age * 1.7), np.zeros(n)] * .10 * age[:, None] ** .8
    x, y, z = project(m['m'], p + s)
    d = splat(x, y, np.exp(-age / 3.4), z, 4.5)
    al = clip(1 - np.exp(-d * 1.15)) * .62
    a = np.asarray(im, float)
    a = a * (1 - al[..., None]) + np.array([84, 84, 87.]) * al[..., None]
    # a small flame, so the smoke has a fire
    n = 9000
    age = r.random(n)
    p = np.array(m['fire']) + (0, 0, .22) + np.c_[r.normal(0, .10, n) * (1 - age), r.normal(0, .1, n) * (1 - age), .55 * age] + w * (wind * .10 * age)[:, None]
    x, y, z = project(m['m'], p)
    d = clip(splat(x, y, 1, z, 2.2) * .42)
    c = np.dstack([np.full(d.shape, 255.), 120 + 95 * d, 34 + 70 * d ** 2])
    return Image.fromarray((a * (1 - d[..., None]) + c * d[..., None]).clip(0, 255).astype('uint8'))


def streaks(im, v, seed=5, low=False):
    """snow in the air along the ground on top. It comes at him, from ahead on the left"""
    r = np.random.default_rng(seed)
    m = META('top')
    a = np.asarray(im, float)
    n = int(900 * (v / 3) ** 1.4)
    k = np.array(m['cam'])
    w = np.array(m['wind'])
    p = k + np.c_[r.uniform(-14, 16, n), r.uniform(1.6, 26, n), -r.exponential(.8, n) - .3 + r.uniform(0, 2.4, n) * (r.random(n) < .5)]
    g = np.array(m['man'])[2]
    p[:, 2] = np.maximum(p[:, 2], g + .05)
    big = Image.new('L', (1920, 1080))
    d = ImageDraw.Draw(big)
    x0, y0, z0 = project(m['m'], p)
    x1, y1, z1 = project(m['m'], p + w * v * .03)
    lay = np.zeros((1080, 1920))
    for i in range(n):
        if min(z0[i], z1[i]) > 1.2:
            d.line([(x0[i], y0[i]), (x1[i], y1[i])], fill=int(clip(1.3 / z0[i] ** .5) * 235), width=max(1, int(9 / z0[i])))
    lay = ND.gaussian_filter(np.asarray(big, float) / 255, .9)
    # low drift: long soft bands over the ground
    nn = 60000
    q = np.array(m['man']) + np.c_[r.uniform(-16, 18, nn), r.uniform(-3, 40, nn), np.zeros(nn)]
    band = np.sin(q @ np.array([-w[1], w[0], 0]) * 1.7 + 1.4 * np.sin(q @ w * .35)) > .35
    q = q[band]
    q[:, 2] += r.exponential(.16, len(q))
    x, y, z = project(m['m'], q)
    lo = splat(x, y, 1, z, (2, 9))
    lo = clip(lo / np.percentile(lo[lo > .001], 97)) * .5 * min(1, (v - 2) / 2)
    a = a * (1 - lo[..., None]) + np.array([214, 217, 221]) * lo[..., None]
    a = a * (1 - lay[..., None] * .85) + np.array([232, 236, 241]) * lay[..., None] * .85
    return Image.fromarray(a.clip(0, 255).astype('uint8'))


# ---------------------------------------------------------------- the pictures
def hud(world, wind, wear, h=0, names=(), warm=.8, hp=.95, ang=-38, small=None, force=None):
    f, an, n, how, b = look(wind, wear, h, ang)
    old = P.weather
    P.weather = lambda im, *a, **k: ring(im, f, an, n, force or how, small=small)
    try:
        im = whole(world, 'day', list(names), f, (0, 1, 0), warm, hp)
    finally:
        P.weather = old
    return im


def rings(cs, w=250):
    """cs: (wind, wear, height above the crash)"""
    o = []
    for v, wear, h in cs:
        g = Image.new('RGB', (1920, 1080), (170, 172, 176))
        f, an, n, how, b = look(v, wear, h)
        o.append(ring(g, f, an, n, how).crop((CX - w // 2, 0, CX + w // 2, 150)))
    return o


ANG = -38
HEAD = ['MOCK-UP, not a game screen. Rendered in Blender in the game\'s day fog.', "Art's cliff piece and mast. Smoke, flame, snow in the air, coat and loose cloth: mine.", 'The numbers are proposals of SYS-WRECK-4 and 5.']


def home(day, bare=False):
    im = still('home182_' + day)
    im = pour(im, 'home182', day)
    im = smoke(im, 'home182', {'normal': 1.2, 'windy': 2, 'bad': 2}[day])
    return im


def near(where, day):
    return pour(still(f'{where}_{day}'), where, day)


def top(who, v):
    return streaks(still('top_' + who), v)


TOPH = 26                                                         # the lowest of the three real tops is 24 m over the crash


def main():
    D = ('normal', 'windy', 'bad')
    nm = [f'{a}\n{b:g} m/s here, {b + c:.1f} on top' for a, b, c in DAYS]
    nm2 = ['normal day', 'windy day', 'bad morning']
    H = [hud(home(d), DAYS[i][1], MADE) for i, d in enumerate(D)]
    N1, N2 = [[near(w, d) for d in D] for w in ('near110', 'near60')]
    b = (735, 0, 1375, 1080)
    third = lambda ims, box, names: strip([i.crop(box).resize(((PW - 10) // 3, round((box[3] - box[1]) * ((PW - 10) // 3) / (box[2] - box[0]))), LS) for i in ims], names, 5)
    cl = lambda ims, box: [i.crop(box) for i in ims]
    ed = (780, 430, 1130, 640)
    t_made = hud(top('hug', 3.0), 3.0, MADE, TOPH, warm=.55, ang=-52)
    t_suit = hud(top('up', 3.0), 3.0, SUIT, TOPH, warm=.80, ang=-52)
    t_bad = hud(top('hug', 5.2), 5.2, SUIT, TOPH, warm=.55, ang=-52)
    # the moment, in steps
    st = [(1.3, MADE, TOPH), (2.4, MADE, TOPH), (3.0, MADE, TOPH), (3.0, SUIT, TOPH), (5.2, SUIT, TOPH)]
    sn = ['at the edge,\nmade clothes', '25 m on,\nmade clothes', '40 m on,\nmade clothes', '40 m on,\nflight suit', 'bad morning,\nflight suit']
    three = strip(rings([(1.2, MADE, 0), (2.0, MADE, 0), (3.0, MADE, 0)]), ['1.2 m/s', '2 m/s', '3 m/s, made clothes'], 8)
    three_c = strip(rings([(1.2, SOLDIER, 0), (2.0, SOLDIER, 0), (3.0, SOLDIER, 0)]), ["1.2 m/s", '2 m/s', "3 m/s, soldier's coat"], 8)
    three_s = strip(rings([(1.2, SUIT, 0), (2.0, SUIT, 0), (3.0, SUIT, 0)]), ['1.2 m/s', '2 m/s', '3 m/s, flight suit'], 8)
    step = strip(rings(st, 196), sn, 6)

    def sysway(v, wear, h=0):
        g = Image.new('RGB', (1920, 1080), (170, 172, 176))
        f = feels(v, wear, h)[0]
        col = (232, 238, 242) if v <= 2 else P.AMBER if v < 2.5 else RED
        return ring(g, f, ANG, 1, 'white', small=(f'{v:.1f}', tuple(int(c) for c in col))).crop((CX - 98, 0, CX + 98, 150))
    sysr = strip([sysway(v, w, h) for v, w, h in st], sn, 6)
    old = strip([ring(Image.new('RGB', (1920, 1080), (170, 172, 176)), feels(v, MADE)[0], ANG, 1, 'white').crop((CX - 125, 0, CX + 125, 150)) for v in (1.2, 2.0, 2.9)], ['1.2 m/s', '2 m/s', '2.9 m/s'], 8)
    rows = [
        ('Cons first', NO(), ['Nothing at home warns him clearly. The cliff is the only thing that shows a bad morning, and from home it is faint. The rock is only 13 steps of 255 darker than the sky there. He must walk about 70 m towards it to be sure.',
                              'His fire and the ring are the same on a windy day and a bad morning. At home the wind is the same on both.',
                              'Snow hardly drifts at 3 m/s in the real world. The veil is drawn stronger than nature.',
                              'On a normal day nothing at home warns him that the top kills in made clothes. A quiet morning does not mean the top is safe.', 'If fog is thicker, or it is night, the cliff shows nothing.',
                              'He must learn the blocks. Nothing on the screen explains them.',
                              'All of it needs a day wind that changes. In the game it is always 1.2 today.',
                              'I know what to look for. Nobody else has looked at these pictures yet.']),
        ('1  From home, 182 m from the cliff', third(H, b, nm), ['The smoke leans about 30 degrees at 1.2 m/s and 45 degrees at 2. That is how the game moves smoke today.',
                                                                'The rock from home: clean, then thin snow falls over its edge, then the top of the dark rock is gone.',
                                                                'The snow must fall in front of the dark rock. Up in the pale sky nobody would see it.']),
        ('The same rock, twice as large', third(H, ed, nm2), ['This is its true size on a 1080p screen. 182 m is the hand way on one real map. The cliff line starts 109 to 187 m from the crash.']),
        ('From 110 m', third(N1, (420, 330, 1500, 760), nm2), []),
        ('From 60 m', third(N2, (380, 330, 1640, 1000), nm2), ['The loose cloth on the mast says the same thing: it hangs, it lifts, it stands straight out.', 'The mast is not decided yet. The snow works without it.']),
        ('2  The ring says if his clothes hold', three, ['PROPOSAL. It changes the block steps of UI-TOP-BUILD-1 and gives red a job. The ring itself stays as decided. No new meter.',
                                                                           'Grey blocks: this wind takes nothing from him.',
                                                                           'White blocks: it bites through.',
                                                                           'Red blocks: the wind alone takes 4 degrees or more. He must get out of it. Snowfall does that on low ground too.',
                                                                           'He can learn one rule: made clothes hold two blocks, the flight suit three, nothing holds four.', 'It costs one thing: snowfall and a blizzard both show four blocks.']),
        ('The same three winds in the soldier\'s coat', three_c, ['The coat keeps no wind out. At 1.2 the ring is grey, because in the game so weak a wind chills nobody.', 'The 3 m/s on low ground never comes by day. It is here only because you asked for three strengths.']),
        ('The same three winds in the flight suit', three_s, []),
        ('3  40 m past the top: normal day, made clothes', full(t_made), ['The wind grows over the first 40 m, about 25 seconds. First snow comes at him and his coat begins to flap. Then the ring goes grey, white, red and the number falls to about -7. Then he pulls his shoulders up and his arms in.',
                                                                            'The picture is about half a minute past the top. By Systems\' sums he must turn back by 70 to 90 seconds past the top.',
                                                                            'All pictures here: ' + ' '.join(HEAD)]),
        ('The same wind in the flight suit', full(t_suit), ['The snow and the coat are the same as before. He stands upright. The blocks are grey.', 'The pose is what tells him that his clothes hold.']),
        ('A bad morning, even in the flight suit', full(t_bad), ['Four blocks, red. Nothing he owns holds this wind.']),
        ('The ring past the top', step, ['White comes only for a few seconds. It is the step between "fine" and "get out".', 'On the climb the ring is still grey. A howl that grows while he climbs warns him there, and a little snow off the edge just above him. That snow is not drawn, and neither is his bend on the climb.']),
        ('4  The other way: the wind as a number', sysr, ["Systems' idea, drawn fairly. White, amber above 2, red from 2.5.",
                                                          '- In the flight suit on a normal day it is red, but the suit holds that wind. It lies.',
                                                          '- Amber on this ring already means "he gets warmer".',
                                                          '- At home it is never amber or red, so it does not warn him before he goes either.',
                                                          '+ Exact, and nothing to learn. If you want a number, let it follow his clothes, not the wind.']),
        ('Why the steps must change', old, ['With the first steps all three winds show one white block. He would see no difference at all.']),
        ('If he never looks at the bar', NO(), ['Before he leaves: he misses nothing. The ring cannot warn him of the cliff. Only the cliff can.',
                                               'On top: he still has the snow, the coat, the pose and the howl.',
                                               'He misses how bad it is, and that the suit fails on a bad morning a little before he does.',
                                               'He also misses how long he has. The warmth bar says that, not the ring.',
                                               'Sound is the only sign that works in thick fog. I cannot show it here. A blizzard at night hides that too.'])]
    N.sheet('1_the_wind', 'Reading the wind before he leaves home', 'Mock-ups. World first: smoke, snow over the cliff, his coat. The ring comes second.', rows, [])
    for n, im in (('2_home_normal', H[0]), ('3_home_windy', H[1]), ('4_home_bad', H[2]), ('5_top_made_clothes', t_made), ('6_top_flight_suit', t_suit), ('7_top_bad_day', t_bad)):
        label(im, 24, 180, HEAD).save(f'{OUT}/{n}.png')


def numbers():
    for w, n in ((NONE, 'bare'), (SOLDIER, 'coat'), (MADE, 'made'), (SUIT, 'suit')):
        for v in (1.2, 2., 3.):
            print(n, 'home', v, look(v, w))
        for a, b, c in DAYS:
            for h in (24, 36, 45):
                v = b * (1 + .0033 * h) + c
                print('   ', n, a, 'top', h, round(v, 2), look(v, w, h))
    for v in (5, 7, 10, 15):
        print('storm', v, look(v, MADE), look(v, SUIT))
    print({d: round(through(d), 2) for d in (17, 66, 116, 188)}, FOGK)


def check():
    """how strongly the snow over the edge changes the picture, against a normal day"""
    for w in ('home182', 'near110', 'near60'):
        a = np.asarray(still(w + '_normal'), float).mean(-1)
        for d in ('windy', 'bad'):
            q = pour(still(w + '_normal'), w, d)
            g = np.asarray(q, float).mean(-1)
            ch = np.abs(g - a)
            m = ch >= 6
            ys, xs = np.nonzero(m)
            print(w, d, 'pixels changed by 6 or more:', int(m.sum()), 'tall', int(np.ptp(ys)) if len(ys) else 0, 'strongest', round(float(np.percentile(ch[m], 95)), 1) if m.any() else 0, 'rock against sky', round(FOGC - float(np.percentile(a[430:760, 900:1000], 5)), 1))
    for v in (1.2, 2, 3):
        print('smoke lean', v, round(np.degrees(np.arctan(.6 * v / 1.2))))


if __name__ == '__main__':
    for f in sys.argv[1:] or ['numbers', 'main', 'check']:
        globals()[f]()
