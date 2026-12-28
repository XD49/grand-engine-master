"""BUILD-RADAR-4: his fire at its true size, and one idea that tells his fire from the wreck. Pictures only.
   python ui_radar_5.py   -> reports/ui/ui-radar-4/ 6, 7 and 8
   The warmth follows WoodFire.PoolFeltC, FireRig.FeltCap, WindShelter.Keep and Felt.WindChill of origin/survival/sleeper-1.
   Flat ground, the approved fires of 12 and 40 kW, and Systems' night air and wind are mine to choose."""
import ui_radar_4 as R4
from ui_radar_4 import *
from ui_radar_4 import full, label, con

OLD_WARM = R4.warm
CLOTH, FALL, LEAN, KEEP = 6, 6.2, .35, .05                          # FrozenDead.clothesC, WindSettings
OPEN = [False]                                                      # True: nothing shelters the fires


def soft(h, cap):
    k = cap / 2
    return np.where(h <= k, h, k + k * (1 - np.exp(-(h - k) / k)))


def felt5(ex, no, light):
    w = M4.WHO['day' if light == 'day' else 'dark']
    sh = np.zeros_like(ex, float)
    lee = [] if OPEN[0] else w['lee']
    at = lambda e, n: max([float(np.clip(1.6 - np.hypot(e - x, n - z) / r, 0, 1)) * W3_.CR.HULL for x, z, r in lee] + [0])
    for x, z, r in lee:
        sh = np.maximum(sh, np.clip(1.6 - np.hypot(ex - x, no - z) / r, 0, 1) * W3_.CR.HULL)
    v = w['wind'] * (1 - .85 * sh)
    p = np.maximum(v * 3.6, 4.8) ** .16
    chill = np.where(v * 3.6 < 4.8, w['air'], 13.12 + .6215 * w['air'] - 11.37 * p + .3965 * w['air'] * p)
    h, best, keep = 0, 0, 1
    for x, z, kw in w['fires']:
        d = np.maximum(np.hypot(ex - x, no - z), .01)
        cos = np.maximum(0, ((ex - x) * .8 + (no - z) * -.6) / d)       # the wind goes to the south-east, as in the approved heat picture
        mean = .5 * (w['wind'] * (1 - .85 * at(x, z)) + v) * (1 - LEAN * cos)
        near = kw / np.maximum(.25, d * d)                          # the strongest fire at this spot decides
        keep = np.where(near > best, np.maximum(KEEP, np.exp(-mean / FALL)), keep)
        best = np.maximum(best, near)
        e = 2.4 + .74 * kw ** .5
        h = h + soft(np.array(11. * kw), 70) * (1 - np.clip(np.hypot(ex - x, no - z) / e, 0, 1) ** 4)
    return chill + CLOTH + soft(h, 35) * keep, h


def true(ex, no, light, own):
    """a dot is lit if the middle of its ground makes his warmth go up. own is not used: nothing is drawn larger"""
    F, h = felt5(ex, no, light)
    return np.where((F > 0) & (h > 0), np.clip(.45 + F / 22, 0, 1), 0), F


def width(light, fire=0):
    x, z, _ = M4.WHO['day']['fires'][fire]
    d = np.arange(0, 12, .01)
    out = []
    for a in np.radians(np.arange(0, 360, 5)):
        F, h = felt5(x + d * np.sin(a), z + d * np.cos(a), light)
        ok = (F > 0) & (h > 0)
        out.append(d[ok].max() if ok.any() else 0)
    return min(out) * 2, max(out) * 2


C = (456, 36, 1464, 1044)
P5 = 'MOCK-UP, not the game. The radar, its marks and its numbers are drawn by me.'


def main():
    b, a = R2.night(), R2.day()
    lab = lambda im, *l: label(im, 24, 24, l, 18)
    was = [big4(b, 'night'), big4(b, 'night', reach=160, dead=False)]
    R4.warm = true
    now = [big4(b, 'night'), big4(b, 'night', reach=160, dead=False)]
    for l in ('day', 'night'):
        print(l, 'his fire warms %.1f to %.1f m' % width(l), 'the wreck %.1f to %.1f m' % width(l, 1))
    OPEN[0] = True
    bare = big4(b, 'night')
    print('night, open: his fire warms %.1f to %.1f m' % width('night'), 'the wreck %.1f to %.1f m' % width('night', 1), 'beside his fire he feels %.0f' % felt5(np.array(13.), np.array(17.3), 'night')[0])
    OPEN[0] = False
    stack([row([q.crop(C) for q in was], ['BEFORE, night with wind, 80 m: drawn 5.8 m, my old rule', 'BEFORE, 160 m: drawn 11.6 m'], 800),
           row([q.crop(C) for q in now], ['NOW, 80 m: every dot is ground that warms him', 'NOW, 160 m: the same ground, fewer dots'], 800)], head=P5).save(OUT_ + '/6_his_fire_true_size.png')
    stack([row([now[0].crop(C), bare.crop(C)], ['Both fires in shelter, as good as inside the hull', 'The same fires in open wind: they burn, but warm nobody'], 800)], head=P5 + ' Night, wind 6 m/s.').save(OUT_ + '/10_windy_night_open_fire.png')
    t = dict(start=150)
    off, on = big4(b, 'night', **t), big4(b, 'night', trail=True, **t)
    far = big4(b, 'night', reach=160, dead=False, trail=True, **t)
    stack([row([off.crop(C), on.crop(C), far.crop(C)], ['As approved: which fire is his?', 'IDEA, not approved: a line of dots runs to his', 'IDEA at 160 m'], 636)], head=P5 + ' Night, with wind.').save(OUT_ + '/7_which_fire_is_his.png')
    day = big4(a, 'day', trail=True, **t)
    im = big4(b, 'night', held_=True)
    lab(im, 'MOCK-UP, not the game.', 'The full map to build. Night, with wind.', 'White boxes: the Watcher holds him.', 'Drawn as if he had walked all of it.', 'Ground he has not walked stays dark.').save(OUT_ + '/8_to_build_night.png')
    lab(big4(a, 'day'), 'MOCK-UP, not the game.', 'The full map to build. By day.', 'Drawn as if he had walked all of it.', 'Ground he has not walked stays dark.').save(OUT_ + '/9_to_build_day.png')
    m = RB / 80
    at = lambda x, y, s=26: (int(960 + x * m - s), int(540 - y * m - s), int(960 + x * m + s), int(540 - y * m + s))
    for n, i in (('day', big4(a, 'day')), ('night', big4(b, 'night'))):
        print(n, 'him', con(i, at(0, 0)), 'home', con(i, at(*W3_.HOME, 40)), 'sleeper', con(i, at(*SLEEPER)), 'machines', [con(i, at(q[1], q[2])) for q in found(1.1, 80)])
    f = lambda im: con(im, at(6.5, 8.5, 20))
    print('trail day', f(day), 'night', f(on), 'and without it', f(off))


if __name__ == '__main__':
    main()
