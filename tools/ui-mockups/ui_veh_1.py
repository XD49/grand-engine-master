"""UI-VEH-1: what he sees while he drives, in the language of rail C. Pictures only. The approved screen is not changed.
   python ui_veh_1.py   -> reports/ui/ui-veh-1/"""
from ui_scene_1 import *

OUT = out('ui-veh-1')
S = OUT + '/_stills/'
DIMC = (112, 118, 126)
ALL['near'] = ('Noticed from 40 m', 'near', PALE, None, 1, 'A running engine draws machines')
ALL['far'] = ('Noticed from 60 m', 'far', PALE, None, 1, 'With the heater on, from farther')
for q in ('far', 'near'):
    V.ORDER.insert(V.ORDER.index('wet') + 1, q)

# ---------------------------------------------------------------- the engine block: the metal of the item bar, three places wide
BW, BX, BY = 231, 1389, 1005


def block(im, x, n, light):
    w = 75 * n
    p = np.hstack([cut('item_bar', 0, -12, w, 87), cut('item_bar', 750, -12, 6, 87)])
    lay(im, p, x, BY - 12, light)


def tile(im, x, y, m, col, light, bar=0, line=None, num='', up=0, s=69, px=46, seed=1):
    """one place: a mark, the bar of rail C on top (1 = holds him back, 2 = it is being hurt), its line at the bottom, a number"""
    g = np.pad(np.asarray(shape(m, px, s, s, (s - px) / 2, (s - px) / 2 + (up or (-2 if line is not None else 1))), float) / 255, 10)
    one = np.ones(g.shape + (3,))
    L.put(im, x - 10, y - 10, one * np.array([16, 17, 20]), clip(L.blur(g, 2.6) * 3) * .8)
    wear = clip((WN.cloud(g.shape[1], g.shape[0], 6, 60 + seed, 3) - .16) * 7) * .7 + .3
    L.put(im, x - 10, y - 10, one * np.array(col, float) * T.SMALLM[light], g * wear)
    if bar:
        w, h = s - 12, 12
        yy, xx = np.mgrid[0:h, 0:w]
        b = np.maximum(clip(4.2 - yy), clip(9 - np.abs(xx - (w - 1) / 2) - yy) * (yy < 9)) if bar == 2 else clip(3.2 - yy)
        L.put(im, x + 6, y + 5, np.zeros((h, w, 3)) + np.array(RED if bar == 2 else (206, 214, 220)) * T.SMALLM[light], b * .95 * clip((WN.cloud(w, h, 5, 60 + seed, 2) - .10) * 9))
    if line is not None:
        w = s - 14
        L.put(im, x + 7, y + s - 11, np.zeros((6, w, 3)) + 8, np.full((6, w), .88))
        L.put(im, x + 8, y + s - 10, np.zeros((4, w - 2, 3)) + np.array(PALE if col != AMBER else (244, 176, 96)) * T.SMALLM[light], np.broadcast_to(clip((w - 2) * line - np.arange(w - 2)), (4, w - 2)))
    if num:
        T.words(im, x + s - 5, y + s - (14 if line is None else 24), num, 21, WHITE, light, 'r', False, name='veh count')


FU = {'log': ('log', 1), 'coal': ('coal', 0), 'oil': ('can', 0)}


def engine(im, x, y, st, light, **k):
    """off, start (share of the 25 s still to go), run, hurt"""
    c, b, l = {'off': (DIMC, 0, None), 'start': (PALE, 1, k.get('left', .4)), 'run': (AMBER, 0, None), 'hurt': (AMBER, 2, None)}[st]
    tile(im, x, y, 'engine', c, light, b, l, px=50, seed=3)


def fuel(im, x, y, f, left, n, light):
    if f is None:
        return tile(im, x, y, 'log', DIMC, light, 1, 0.0, '0', up=-5, px=40, seed=4)
    m, b = FU[f]
    tile(im, x, y, m, PALE, light, b, left, str(n), up=-5, px=40, seed=4)


def load(im, x, y, a, b, light):
    tile(im, x, y, 'load', PALE if a else DIMC, light, 0, None, f'{a}/{b}', up=-13, px=36, seed=5)


def dash(im, light, st='run', f=('log', .6, 2), ld=(3, 4), x=BX):
    """my pick: the engine block in the free place between the item bar and the gun"""
    if st is None:                                                # the sledge: no engine, so only its load
        block(im, x + 150, 1, light)
        return load(im, x + 156, 1011, *ld, light)
    block(im, x, 3, light)
    engine(im, x + 6, 1011, st, light, left=.4)
    fuel(im, x + 81, 1011, *f, light)
    load(im, x + 156, 1011, *ld, light)


# ---------------------------------------------------------------- the worlds
def veh(n):
    a = Image.open(S + n + '.png').convert('RGB')                 # 960 x 540; its caption strip is cut off, and said again in my label
    return a.crop((30, 0, 930, 506)).resize((1920, 1080), LS)


def sledge():
    a = Image.open(S + 'sledge_home_frame1.png').convert('RGB')
    a = clean(a, [(0, 0, 640, 64), (0, 225, 138, 305)], 2, [(138, 236, 200, 305)])
    return a.crop((20, 0, 562, 305)).resize((1920, 1080), LS)


GREY = ['Grey test boxes from before Art\'s hulls, old body, plain sky.', 'The test place of VEH-1, not the game\'s look.']


def shot(w, light, names, v, wd, d, gun=True, **k):
    im = whole(w, light, names, v, wd, gun=gun, **k)
    if d is not None:
        dash(im, light, **d)
    return im


CR = (900, 930, 1920, 1080)                                       # the corner, true size
TP = lambda im: im.crop((420, 0, 1500, 135))


def corner(im):
    c = Image.new('RGB', (PW, 150), (20, 22, 27))
    c.paste(im.crop((840, 930, 1920, 1080)), (0, 0))
    return c


def cells(sts, light='day'):
    """a row of single places, twice as large"""
    o = []
    for f in sts:
        im = Image.new('RGB', (1920, 1080), (150, 156, 162) if light == 'day' else (24, 27, 33))
        block(im, BX, 1, light)
        f(im, BX + 6, 1011, light)
        o.append(im.crop((BX - 12, 990, BX + 93, 1080)).resize((210, 180), LS))
    return o


def main():
    W = {n: veh(n) for n in ('scout_30cm', 'hauler_towing_30cm', 'truck_30cm', 'crawler_bumps')}
    drive = (0, 3, 1)
    scout = shot(W['scout_30cm'], 'day', ['near'], -12, drive, dict(f=('log', .6, 2), ld=(3, 4)))
    haul = shot(W['hauler_towing_30cm'], 'day', ['near'], -10, (0, 2, 1), dict(f=('coal', .35, 1), ld=(7, 8)))
    crawl = shot(W['crawler_bumps'], 'day', ['far', 'fire'], 2, (0, 1, 1), dict(f=('coal', .8, 5), ld=(9, 12)))
    truck = shot(W['truck_30cm'], 'day', ['near'], -13, drive, dict(f=('oil', .5, 2), ld=(0, 6)))
    sl = shot(sledge(), 'bliz', [], -7, (0, 1, 1), dict(st=None, ld=(2, 4)))
    night = shot(dusk(W['scout_30cm']), 'dark', ['near', 'oil'], -24, drive, dict(f=('oil', .7, 1), ld=(2, 4)))
    # the other way: everything on the top rail
    for k, g, c, sec, bad in (('eng', 'engine', AMBER, None, 0), ('fuel', 'log', PALE, 60, 1), ('cargo', 'load', PALE, None, 0)):
        ALL[k] = (k, g, c, sec, bad, '')
        SPAN[k] = 100
        V.ORDER.append(k)
    top = shot(W['scout_30cm'], 'day', ['near', 'fuel', 'eng', 'cargo'], -12, drive, None)
    gun = whole(W['scout_30cm'], 'day', ['near'], -12, drive, gun=False)   # in the gun's place
    dash(gun, 'day', x=1689)

    rows = [('Cons first', NO(), ['One more block at the bottom. While he drives, the lower edge is nearly full.', 'It is at the bottom, and his eyes are far ahead. He can miss the last load of fuel. The engine\'s sound must say it first.', 'The drawing sign is on for the whole drive. A sign that is always on is soon not seen any more.', 'The gun block stays, but without a gun mount the driver cannot shoot.']),
            ('1  An engine block left of the gun   (my pick)', full(scout), []), ('', corner(scout), ['True size. Engine, fuel, load.', 'It uses the free place between the item bar and the gun. Nothing you approved moves.', 'It comes when he gets on, and goes when he gets off.']),
            ('What draws machines: a ninth sign, my proposal', TP(scout), ['True size. A small machine that feels heat, on the bad side: the engine is a danger to him, not to the sled.', 'Engine off, sign gone. That is the choice he has: hidden, or ready to leave.']),
            ('Engine heat: off, starting, running. And damage', strip(cells([lambda i, x, y, l: engine(i, x, y, 'off', l), lambda i, x, y, l: engine(i, x, y, 'start', l, left=.9), lambda i, x, y, l: engine(i, x, y, 'start', l, left=.3), lambda i, x, y, l: engine(i, x, y, 'run', l), lambda i, x, y, l: engine(i, x, y, 'hurt', l)]), ['off', 'starting', 'nearly', 'running', 'nearly broken'], 7),
             ['Twice as large. No needle: in the rules the engine cannot get too hot, so a needle would show nothing.', 'Starting: the line gets shorter, 25 s when cold, 5 s when warm or on oil.', 'The red bar is damage, not heat, and it is my addition. Three machines wreck a full sled in about 10 s, and nothing else would show it.']),
            ('Fuel: whole loads, as in the tank', strip(cells([lambda i, x, y, l: fuel(i, x, y, 'log', .6, 2, l), lambda i, x, y, l: fuel(i, x, y, 'coal', .8, 2, l), lambda i, x, y, l: fuel(i, x, y, 'oil', .5, 1, l), lambda i, x, y, l: fuel(i, x, y, 'coal', .10, 1, l), lambda i, x, y, l: fuel(i, x, y, None, 0, 0, l)]), ['log: weak', 'coal', 'oil', 'last bit', 'empty'], 7),
             ['The picture is the load that burns now. The line is what is left of it. The number is all loads in the tank, this one too.', 'White bar on a log = it holds him back: logs pull only 70%. That is the reason he is slow on a hill.', 'Con: he does not see what burns next.']),
            ('2  In the gun\'s place', corner(gun), ['- With a gun mount the driver needs the ammo count, and then the block has to jump.', '- A place that means two things. In a fight he looks there for rounds.', '+ The bottom is as quiet as on foot.']),
            ('3  All on the top rail', TP(top), ['- His body and the sled are mixed. A cold engine and a cold man are not the same.', '- 36 px is too small for a number, so there is no count of loads.', '- Fuel and load stand on the good or bad side, and are neither.', '+ Nearest to where he looks.'])]
    N.sheet('1_driving', 'What he sees while he drives', 'Pictures only. The world is real stills of the VEH-1 test: grey boxes, plain sky. Everything of the interface is drawn by me.', rows, [])

    rows = [('Cons first', NO(), ['The load numbers 7/8 and 0/6 and all fuel counts are my examples. Systems has not set the tank size, nor the load of a truck or a sled that tows.', 'The truck is only a test and not a step he will own.', 'The weight he can tow is not shown. If he takes too much, he only feels it.']),
            ('Sledge: no engine', full(sl), []), ('', corner(sl), ['Only the load. No engine, no fuel, and it draws nothing.', 'This picture is blurred: the only still of the pull is 640 px wide.']),
            ('Light scout', full(scout), []), ('', corner(scout), ['A log burns, 2 in the tank, 3 of 4 on the rack.']),
            ('Sledge hauler, towing', full(haul), []), ('', corner(haul), ['The load is one number for both: 4 on the rack and 4 on the sledge behind.']),
            ('Heavy crawler, heater on', full(crawl), []), ('', TP(crawl), ['Two waves instead of one: machines notice it from 60 m, not 40 m.', 'On the right the approved sign "heated": the heater warms him.', 'My question to Systems: does the heater count as "heated"? I took it as yes.']), ('', corner(crawl), []),
            ('Truck on wheels, test only', full(truck), []), ('', corner(truck), ['Oil burns, empty bed.']),
            ('Light scout at night', full(night), []), ('', corner(night), ['I darkened the day still by hand. He is oiled, and the tank is full of oil: the can at the top is his coat, the can below is the fuel.', 'Con: the same can for both. The places keep them apart.'])]
    N.sheet('2_each_vehicle', 'The four test vehicles and the sledge', 'Pictures only. My pick, on every vehicle. True size where it is not the whole screen.', rows, [])

    base = ['MOCK-UP, not a game screen.']
    for n, im, t in (('scout', scout, 'Light scout, engine running, a log burns.'), ('hauler', haul, 'Sledge hauler, towing.'), ('crawler', crawl, 'Heavy crawler, heater on.'), ('truck', truck, 'Truck on wheels: a test, not a step.'), ('scout_night', night, 'Light scout. I darkened the day still by hand.')):
        label(im, 24, 180, base + [t] + GREY + ['World: a real still, 960 x 540, cut and blown up 2.1 times.', 'Loads and fuel counts are my examples.']).save(f'{OUT}/3_{n}_1080p.png')
    label(sl, 1180, 180, base + ['Sledge, 2 of 4 logs. No engine.', 'World: one frame of a real clip from December, 640 x 360,', 'cut and blown up 3.5 times. Its test words are painted out as far as I could.']).save(OUT + '/3_sledge_1080p.png')
    for nm, im in (('day', scout), ('crawler', crawl), ('night', night), ('bliz', sl)):
        print(nm, [con(im, (BX + 6 + 75 * i + 12, 1023, BX + 6 + 75 * i + 57, 1068)) for i in range(3)], 'draw sign', con(im, (830, 8, 862, 36)))


if __name__ == '__main__':
    main()
