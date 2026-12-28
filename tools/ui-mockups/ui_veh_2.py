"""UI-VEH-2: the engine's heat and fuel on the vehicle itself, at the place where he feeds it. Pictures only. The approved screen is not changed.
   blender ... -P ui_veh_2_render.py, then python ui_veh_2.py   -> reports/ui/ui-veh-2/"""
from ui_veh_1 import *

OUT = out('ui-veh-2')
N.OUT = OUT
S = OUT + '/_stills/'
GX = BX + 150                                                     # one place, next to the gun
P0, P1 = (0, 3, 1), (0, 1, 1)


def st(n):
    return Image.open(S + n + '.jpg').convert('RGB')


def scr(n, light, names=(), v=-12, w=P0, d=None, **k):
    im = whole(st(n), light, list(names), v, w, **k)
    if d:
        block(im, GX, 1, light)
        d(im, GX + 6, 1011, light)
    return im


LAST = lambda i, x, y, l: fuel(i, x, y, 'log', .3, 1, l)
HURT = lambda i, x, y, l: engine(i, x, y, 'hurt', l)
SLED = (820, 420, 1100, 760)


def true(ns, box=SLED):
    return [st(n).crop(box) for n in ns]


def corner2(im):
    c = Image.new('RGB', (PW, 160), (20, 22, 27))
    c.paste(im.crop((840, 920, 1920, 1080)), (0, 0))
    return c


def lum(a):
    a = np.asarray(a, float) / 255
    a = np.where(a <= .04045, a / 12.92, ((a + .055) / 1.055) ** 2.4)
    return a @ np.array([.2126, .7152, .0722])


def main():
    day = scr('day', 'day')
    night = scr('night', 'dark', v=-24)
    last = scr('ride4', 'day', ['near'], d=LAST)
    hurt = scr('nride2', 'dark', ['near'], v=-24, d=HURT)
    tow = scr('tow', 'day', v=-10)
    crawl = scr('crawler_night', 'dark', ['fire'], v=2, w=(0, 1, 1))
    f0 = scr('feed', 'day', v=-8, w=P1)
    f1 = scr('feed_open', 'dark', v=-18, w=P1)
    five = ['off', 'starting', 'running', 'half', 'last load']
    rows = [('Cons first', NO(), ['Not in the game today: the firebox, fuel for the engine, and the three small signs. No new key.', 'He sees it only while the camera looks at the back. If he looks behind him, it is gone.', 'A loaded sledge behind hides it, more so on a hill or in a turn.', 'It is a new part. Art has to build it, and the sled gets 16 cm longer.', 'It does not say which fuel burns. Logs and coal glow alike.', 'At riding distance the box is only 90 px wide. Full, half and last are easy to tell. 4 or 5 is not.']),
            ('The firebox at the tail   (my pick)', full(day), ['The ring on his back is his warmth. The slots at the tail are the engine: how full and how hot.', 'On the screen: nothing new at all.']),
            ('The same at night', full(night), ['The light falls on the snow behind him.']),
            ('Where it sits', full(st('side')), ['Under the log rack, over the hitch. He takes a log from the rack, and the door is right there.', 'The plate leans back 16 degrees, towards the camera. The pipe blows low and to the right, not into the picture.', 'The home heater has the same five slots, and they mean the same: fuel.']),
            ('What it says: from near', strip([st(f'near{i}').crop((560, 220, 1420, 980)).resize((210, 186), LS) for i in range(5)], five, 6), []),
            ('At riding distance, true size, by day', strip([a.crop((35, 90, 245, 340)) for a in true([f'ride{i}' for i in range(5)])], five, 6), []),
            ('At riding distance, true size, at night', strip([a.crop((35, 90, 245, 340)) for a in true([f'nride{i}' for i in range(5)])], five, 6),
             ['How many slots glow = how full. From the bottom up.', 'How bright = how hot. Dull red and thick smoke: it still starts. Amber: ready to go.', 'All black: the engine is cold and no machine notices it. But then he cannot see the fuel either. He must walk up to it, and look in at the door.']),
            ('He feeds it there', full(f0), ['He gets off, takes a log and walks to the tail. No key on the screen. One slot glows: the last load.']),
            ('He lays the wood in by hand', full(f1), ['As at every fire today: he carries the wood and lays it in. One more slot lights up.', 'The door stands open while he is there with wood in his hands. That is my proposal.', 'At night the open door throws light. It says: do this fast.']),
            ('What is still on the screen: the last load', full(last), []), ('', corner2(last), ['The fuel shows next to the gun only when the last load burns. That is my addition.', 'Top left: a machine has noticed the engine. Only then, as approved.']),
            ('And: nearly broken', full(hurt), []), ('', corner2(hurt), ['The engine with the red bar, as approved. At all other times this place is empty.', 'The block of three from UI-VEH-1 goes. What he carries, he sees on the rack.']),
            ('The other look: a ring, as on his back', strip([st('day_ring').crop((760, 400, 1160, 780)), st('night_ring').crop((760, 400, 1160, 780))], ['by day', 'at night'], 6), ['+ The same shape as his own heater, which is what you named.', '- Two rings, one above the other. Which one is him, which one is the engine?', '- From the home heater he knows slots as fuel.']),
            ('Towing a loaded sledge', full(tow), ['Two layers of logs, and the lower slots are gone. With three layers I expect none is left. Not drawn.', 'That is the main reason for the sign of the last load.']),
            ('The heavy crawler', full(crawl), ['The same box, 1.7 times as large, between the tracks.'])]
    N.sheet('1_on_the_vehicle', 'The engine shows its own heat', 'A proposal, not decided. The world is my own Blender scene, not the game. Sled and body: Art\'s grey hulls, coloured by me. The box is mine.', rows, [])
    base = ['MOCK-UP, not a game screen.', 'World: my Blender scene. Hull and body: Art\'s. The firebox is mine.']
    for n, im, t in (('day', day, 'Engine running, four of five loads.'), ('night', night, 'Engine running, four of five loads.'), ('last_load', last, 'The last load burns, a machine has noticed.'), ('feeding', f1, 'He lays a log in by hand. The box is not in the game.')):
        label(im, 24, 180, base + [t]).save(f'{OUT}/2_{n}_1080p.png')
    for n in ('ride1', 'ride2', 'ride4', 'nride1', 'nride2', 'nride4', 'day_ring', 'crawler', 'tow'):
        a = np.asarray(st(n)).astype(int)
        m = (a[..., 0] > 150) & (a[..., 0] - a[..., 2] > 110)
        m[:620 if n not in ('tow',) else 560] = False
        if m.any():
            y, x = np.nonzero(m)
            k = (slice(y.min() - 7, y.max() + 1), slice(x.min(), x.max() + 1))       # with the dark slot above it
            b = a[k]
            q = lum(b[m[k]]).mean()
            r = lum(b[~m[k]])
            print(n, 'lit', x.max() - x.min() + 1, 'x', y.max() - y.min() + 1, 'px, contrast', round((q + .05) / (np.median(r) + .05), 1) if len(r) else '')
        else:
            print(n, 'no lit dots')


if __name__ == '__main__':
    main()
