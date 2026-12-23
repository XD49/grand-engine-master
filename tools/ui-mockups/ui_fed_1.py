"""UI-FED-1 (23 Dec): six ways to show "fed", and the injectors on his arm. Mock-ups over real Unity stills, true 1080p size."""
import os
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
import ui_night_1 as N
import ui_ammo_2 as A
from ui_night_1 import W, BG, ICE, arr, img, load, glow, polymask

N.OUT = os.path.join(N.ROOT, 'reports/ui/ui-fed-1')
OR, PALE, RD = (232, 138, 40), (176, 194, 212), (214, 62, 48)
LIGHTS = [('fire', 'by a fire'), ('dark', 'dark night'), ('day', 'white snow'), ('fog', 'fog')]
G = {'fire': 1.0, 'dark': 1.0, 'day': 0.0, 'fog': .3}      # how much halo a glow gets
_m = {}


def noise(w, h, seed=3, octs=((90, .5), (34, .3), (12, .2))):
    r = np.random.default_rng(seed)
    out = np.zeros((h, w))
    for s, k in octs:
        g = Image.fromarray((r.random((h // s + 3, w // s + 3)) * 255).astype('uint8'))
        out += k * np.asarray(g.resize((w + s, h + s), Image.BICUBIC))[:h, :w] / 255
    return (out - out.min()) / (out.max() - out.min())


def climb_still():
    c = load(A.RAW + '/still_climb_60.png').crop((1440, 270, 1920, 540)).resize((1920, 1080), Image.BICUBIC)
    a = arr(c)
    k = (a[..., 2] >= a[..., 0] - 5)
    k[:, :675] = k[:, 985:] = False
    k[:265] = k[950:] = False
    m = Image.fromarray((k * 255).astype('uint8')).filter(ImageFilter.MedianFilter(7))
    return a, np.asarray(m.filter(ImageFilter.GaussianBlur(1.2))) / 255.


def climb(light):
    a, m = climb_still()
    g = a.mean(2, keepdims=True)
    wall = a * .35 + g * .65
    x = np.linspace(-.1, 1, 1920)[None, :, None]
    if light == 'fire':
        w, b = wall * (np.array([.10, .12, .15]) + np.array([.42, .22, .10]) * np.clip(x, 0, 1) ** 1.3), a * (np.array([.13, .16, .21]) + np.array([.62, .35, .17]) * np.clip(x, 0, 1) ** 1.2)
    elif light == 'dark':
        w, b = wall * np.array([.16, .18, .22]), a * np.array([.10, .115, .14])
    elif light == 'day':
        w, b = np.clip(wall * 1.36, 0, 214), a * .95
    else:
        w, b = (wall * .55 + 176 * .45) * np.array([.97, .99, 1.0]), a * .72 + 30
    im = img(w * (1 - m[..., None]) + b * m[..., None])
    for i in range(3):
        cx, cy = 776 + i * 17, 621 + i * 5
        im = glow(im, lambda d: d.rectangle([cx - 7, cy - 24, cx + 7, cy + 26], fill=(16, 17, 20, 255)))
        A.line(im, np.array([[cx - 1.5, cy - 17], [cx + 1.5, cy - 17], [cx + 1.5, cy + 17], [cx - 1.5, cy + 17]]), OR, light)
    return im


_b = {}


def base(light, pose):
    if (light, pose) not in _b:
        _b[light, pose] = climb(light) if pose == 'climb' else A.scene(light, pose, 3, 45)
    return _b[light, pose].copy()


def mask(pose):
    if pose not in _m:
        if pose == 'climb':
            a, m = climb_still()
            _m[pose] = m * (a.mean(2) > 45)
        else:
            f, poly = A.CUT[pose]
            m = np.asarray(polymask((1280, 720), poly).resize((1920, 1080), Image.LANCZOS)) / 255.
            src = arr(load(A.RAW + '/' + f).resize((1920, 1080), Image.LANCZOS)).mean(2)
            _m[pose] = m * (src > 45)
    return _m[pose]


def seg(im, p, q, w, col, a=255, blur=0):
    p, q = np.array(p, float), np.array(q, float)
    n = np.array([-(q - p)[1], (q - p)[0]])
    n = n / np.hypot(*n) * w / 2
    A.quad(im, np.array([p - n, q - n, q + n, p + n]), col, a, blur=blur)


# ---------------------------------------------------------------- a: the stamina line
def f_line(im, light, pose, st, share=.8):
    x, y0, h, w = 1152, 238, 270, 7
    c = np.array(ICE, float)
    if st:
        k, left = st
        c = c * (1 - left) + np.array(OR if k == 'hot' else (120, 158, 206)) * left if left < 1 else np.array(OR if k == 'hot' else (120, 158, 206), float)
    c = tuple(int(v) for v in c)
    y1, yt = y0 + h, y0 + h - h * share
    im = glow(im, lambda d: d.rectangle([x - 2, y0 - 2, x + w + 2, y1 + 2], fill=(8, 10, 13, 170)))
    if G[light]:
        im = glow(im, lambda d: d.rectangle([x - 2, yt - 2, x + w + 2, y1 + 2], fill=(*c, 110)), 5, G[light])
    return glow(im, lambda d: d.rectangle([x, yt, x + w, y1], fill=(*c, 245)))


# ---------------------------------------------------------------- b: the wick on his left shoulder blade
WICK = {'aim': ((770, 698), (786, 738)), 'low': ((764, 712), (779, 753)), 'climb': ((744, 398), (737, 442))}


def f_wick(im, light, pose, st, bright=1.0):
    t, b = [np.array(v, float) for v in WICK[pose]]
    e = (b - t) / np.hypot(*(b - t))
    seg(im, t - e * 3, b + e * 3, 11, (10, 11, 13))
    if not st or st[1] <= 0:
        return im
    k, left = st
    top = b + (t - b) * left
    dim = {'fire': .92, 'dark': .8, 'day': 1, 'fog': 1}[light] * bright
    c = [int(v * dim) for v in (OR if k == 'hot' else PALE)]
    if k == 'hot' and G[light]:
        seg(im, top, b, 5, c, int(90 * G[light]), 4)
    seg(im, top, b, 5, c)
    if k == 'hot':                              # the ember at the burning end
        if G[light]:
            im = glow(im, lambda d: d.ellipse([top[0] - 7, top[1] - 7, top[0] + 7, top[1] + 7], fill=(255, 170, 80, int(150 * G[light]))), 5, bright)
        im = glow(im, lambda d: d.ellipse([top[0] - 3.5, top[1] - 3.5, top[0] + 3.5, top[1] + 3.5], fill=(255, 214, 150, int(255 * bright))))
    return im


# ---------------------------------------------------------------- c: breath
MOUTH = {'aim': (908, 634), 'low': (872, 622), 'climb': (850, 322)}


def f_breath(im, light, pose, st):
    x, y = MOUTH[pose]
    hot = st and st[0] == 'hot'
    k = (.35 + .65 * st[1]) if hot else (.42 if st else .22)
    col, al = {'fire': ((214, 158, 112), 150), 'dark': ((92, 104, 122), 105), 'day': ((246, 249, 252), 215), 'fog': ((226, 230, 234), 170)}[light]
    r = np.random.default_rng(8)
    n = int(16 * k) + 2
    ly = Image.new('L', im.size)
    d = ImageDraw.Draw(ly)
    for i in range(n):
        t = i / 15
        cx, cy, s = x + 14 + t * 150 + r.normal(0, 5 + 9 * t), y - t * 74 + r.normal(0, 4 + 9 * t), 9 + t * 34
        d.ellipse([cx - s, cy - s * .72, cx + s, cy + s * .72], fill=int(255 * (1 - t * .72) * (1 if hot else .55)))
    ly = np.asarray(ly.filter(ImageFilter.GaussianBlur(7))) / 255. * (.55 + .45 * noise(1920, 1080, 5, ((40, .6), (15, .4))))
    if pose != 'climb':
        ly = ly * (1 - np.asarray(Image.fromarray((mask(pose) * 255).astype('uint8')).filter(ImageFilter.MaxFilter(3))) / 255.)
    a = arr(im)
    ly = (ly * al / 255)[..., None]
    return img(a * (1 - ly) + np.array(col) * ly)


# ---------------------------------------------------------------- d: the tin with an ember in it
TIN = {'aim': (764, 893), 'low': (762, 896), 'climb': (752, 706)}


def f_tin(im, light, pose, st):
    if not st:
        return im
    x, y = TIN[pose]
    k, left = st
    body = {'fire': (74, 52, 40), 'dark': (30, 33, 38), 'day': (120, 124, 130), 'fog': (112, 116, 121)}[light]
    top, dk = tuple(int(v * 1.35) for v in body), tuple(int(v * .6) for v in body)
    im = glow(im, lambda d: (d.line([(x, y - 46), (x - 1, y - 20)], fill=(12, 12, 14, 255), width=3), d.rectangle([x - 15, y - 21, x + 15, y + 21], fill=(*body, 255)),
                             d.ellipse([x - 15, y + 15, x + 15, y + 27], fill=(*body, 255)), d.ellipse([x - 15, y - 27, x + 15, y - 15], fill=(*top, 255), outline=(*dk, 255)),
                             d.line([(x - 15, y - 9), (x + 15, y - 9)], fill=(*dk, 255), width=1), d.line([(x - 15, y + 12), (x + 15, y + 12)], fill=(*dk, 255), width=1)))
    holes = [(x - 8 + 8 * i, y - 2 + 8 * j) for i in range(3) for j in range(2)]
    if k == 'hot':
        c = tuple(int(OR[i] * (.35 + .65 * left)) for i in range(3))
        if G[light]:
            im = glow(im, lambda d: [d.ellipse([a - 5, b - 5, a + 5, b + 5], fill=(*c, 150)) for a, b in holes], 4, G[light] * left)
        return glow(im, lambda d: [d.ellipse([a - 2.4, b - 2.4, a + 2.4, b + 2.4], fill=(*c, 255)) for a, b in holes])
    im = glow(im, lambda d: [d.ellipse([a - 2, b - 2, a + 2, b + 2], fill=(10, 11, 13, 255)) for a, b in holes])
    r = np.random.default_rng(2)
    fr = tuple(int(v) for v in A.shade(np.full((1, 2, 3), 235.), light)[0, 0])
    return glow(im, lambda d: [d.ellipse([a, b, a + 2.5, b + 2.5], fill=(*fr, 210)) for a, b in zip(r.uniform(x - 14, x + 12, 60), y + 19 - r.exponential(9, 60).clip(0, 36))])


# ---------------------------------------------------------------- e: the frost edge of the screen
def f_edge(im, light, pose, st):
    amt = .54 if not st else (.54 if st[0] == 'cold' else .54 * (1 - st[1]) + .04 * st[1])
    yy, xx = np.mgrid[0:1080, 0:1920]
    d = np.minimum(np.minimum(xx, 1919 - xx), np.minimum(yy, 1079 - yy)) / 330.
    r = np.hypot((xx - 960) / 960, (yy - 540) / 540)
    v = amt * 1.25 - d * .62 + (r - 1.0) * .25 + (noise(1920, 1080, 11, ((120, .4), (40, .3), (9, .3))) - .5) * .55
    al = np.clip(v * 2.4, 0, 1) ** 1.2 * .82
    c = {'fire': (150, 158, 172), 'dark': (74, 84, 100), 'day': (240, 244, 248), 'fog': (228, 233, 238)}[light]
    tex = .82 + .36 * noise(1920, 1080, 21, ((14, .5), (5, .5)))
    a = arr(im)
    return img(a * (1 - al[..., None]) + np.array(c) * tex[..., None] * al[..., None])


# ---------------------------------------------------------------- f: the coat thaws
HEART = {'aim': (800, 745, 1.0), 'low': (800, 755, 1.0), 'climb': (768, 470, .85)}


def f_coat(im, light, pose, st):
    m = mask(pose)
    x, y, s = HEART[pose]
    yy, xx = np.mgrid[0:1080, 0:1920]
    n = noise(1920, 1080, 9, ((26, .45), (9, .3), (4, .25)))
    dist = np.hypot((xx - x) / s, (yy - y) / (1.25 * s))
    reach = 0 if not st or st[0] == 'cold' else 30 + 135 * st[1]
    fr = np.clip((dist - reach + (n - .5) * 60) / 22, 0, 1) if reach else np.ones_like(n)
    fr = fr * np.clip((n - .22) * 3.2, 0, 1) * .85 * m
    keep = Image.new('L', im.size)              # magazines and rifle stay clean
    ImageDraw.Draw(keep).rectangle((760, 588, 824, 662) if pose == 'climb' else (768, 838, 872, 930), fill=255)
    keep = np.asarray(keep.filter(ImageFilter.GaussianBlur(5))) / 255.
    fr = fr * (1 - keep)
    src = arr(im)
    m = m * (1 - np.clip((src[..., 0] - src[..., 2] - 45) / 40, 0, 1) * keep)      # the amber lines keep their light
    a = arr(im)
    coat = a * (1 - m[..., None]) + a * m[..., None] * (.42 if light in ('day', 'fog') else .8)
    if reach:                                    # damp and dark where it has melted
        coat *= 1 - (np.clip((reach + 12 - dist) / 24, 0, 1) * .28 * m)[..., None]
    rime = A.shade(np.full((1080, 1920, 3), 232.), light) * (1.55 if light == 'dark' else 1.15)
    im = img(coat * (1 - fr[..., None]) + np.clip(rime, 0, 238) * fr[..., None])
    if pose != 'climb':         # the coat pass must not dim the lights on him
        A.line(im, A.butt(pose, .04, .96), OR, light)
    return im


# ---------------------------------------------------------------- injectors on the right upper arm
BAND = {'aim': ((846, 787), (.45, .89)), 'low': ((852, 803), (.5, .87)), 'climb': ((884, 480), (.63, .77))}


def inj(im, light, pose, n, slots=2, ready=1.0):
    (cx, cy), e = BAND[pose]
    e = np.array(e) / np.hypot(*e)
    p = np.array([e[1], -e[0]])
    s = .8 if pose == 'climb' else 1
    c0 = np.array([cx, cy], float)
    for o in (-9, 9):
        seg(im, c0 + e * o * s - p * 22 * s, c0 + e * o * s + p * 22 * s, 4, (14, 15, 17))
    for i in range(slots):
        c = c0 + p * (i - (slots - 1) / 2) * 15 * s
        if i < n:
            seg(im, c - e * 20 * s, c + e * 20 * s, 9 * s, {'day': (70, 74, 80), 'fog': (72, 76, 81), 'fire': (44, 36, 32), 'dark': (24, 27, 31)}[light])
            q = [int(v * ready * {'fire': .85, 'dark': .72, 'day': 1, 'fog': 1}[light]) for v in (214, 232, 240)]
            if G[light] and ready > .6:
                seg(im, c - e * 12 * s, c + e * 12 * s, 3, q, int(80 * G[light]), 3)
            seg(im, c - e * 12 * s, c + e * 12 * s, 3, q)
    return im


# ---------------------------------------------------------------- pages
BOX = {'line': {'aim': (660, 230, 535, 620), 'low': (660, 230, 535, 620), 'climb': (660, 200, 535, 560)}, 'std': {'aim': (600, 560, 535, 400), 'low': (600, 560, 535, 400), 'climb': (560, 250, 535, 500)},
       'full': {k: (0, 0, 1920, 1080) for k in ('aim', 'low', 'climb')}}
SM = {'line': (790, 230, 430, 640), 'std': (700, 570, 262, 380), 'breath': (780, 540, 262, 300), 'full': (0, 0, 1920, 1080)}


def grid(fn, box, pose, st):
    t = [A.crop(fn(base(l, pose), l, pose, st), *BOX[box][pose]) for l, _ in LIGHTS]
    return A.stack(A.row(t[:2], [n for _, n in LIGHTS[:2]]), A.row(t[2:], [n for _, n in LIGHTS[2:]]))


def states(fn, box, light, stl=None):
    s = stl or [(('hot', 1), 'hot, just ate'), (('hot', .3), 'hot, nearly out'), (('cold', 1), 'cold'), (None, 'not fed')]
    return A.row([A.crop(fn(base(light, 'low'), light, 'low', a), *SM[box]) for a, _ in s], [b for _, b in s], px=27) if box != 'full' else \
        A.stack(*[A.row([A.crop(fn(base(light, 'low'), light, 'low', a), *SM[box]) for a, _ in s[i:i + 2]], [b for _, b in s[i:i + 2]]) for i in (0, 2)])


def page(name, title, sub, fn, box, cons, pros, end, extra=(), foot=(), small=None):
    sm = small or box
    N.sheet(name, title, sub, [
        ('Night: what changes', states(fn, sm, 'dark'), []), ('Snow: what changes', states(fn, sm, 'day'), []),
        *extra,
        ('Aiming, fed hot', grid(fn, box, 'aim', ('hot', .8)), []), ('Climbing, fed hot', grid(fn, box, 'climb', ('hot', .8)), []),
        ('How it ends', Image.new('RGB', (W, 1), BG), end), ('Cons', Image.new('RGB', (W, 1), BG), cons), ('Pros', Image.new('RGB', (W, 1), BG), pros)], foot)


def p_a():
    page('a_stamina_line', 'a  The stamina line carries it', 'Orange when fed hot, blue-grey when fed cold. The colour drains to white.', f_line, 'line',
         ['Pale blue against white is hard to tell on snow.', 'He cannot judge how much is left from a fading colour.', 'Low stamina turns the line red, so he loses the food read just when he is tired.', 'It is a bar with a second meaning. Closest to other games.'],
         ['Nothing new on the screen.', 'It sits where food matters: stamina.'],
         ['The line comes up for the last 10 s, then blinks once to white.'],
         foot=['When it shows: 3 s after he eats, whenever stamina is in use, and for the last 10 s of the meal.'])


def p_b():
    page('b_wick', 'b  A wick on his shoulder  (my pick)', 'A short line on the left shoulder blade burns down. Hot has an ember at the tip. Cold is pale and has none.', f_wick, 'std',
         ['One more orange line on a body that already has ammo lines.', 'It is small: 43 px tall, 5 wide, on a 1080p screen.', 'It has to be learned. Nothing about a line says food.', 'Cold on snow is the weakest read.'],
         ['Always there, and off the screen edge.', 'Length shows roughly how much is left.', 'Stays clear of the rifle when he climbs.'],
         ['The last bit flickers for 10 s. Then it goes dark, with a sound and a shudder.', 'Cold ends the same way, without the ember.'])


def p_c():
    page('c_breath', 'c  Breath and body only', 'No mark at all. Thick steam when fed hot, thin when cold.', f_breath, 'std',
         ['In the dark there is nothing to light the breath.', 'White steam is lost on white snow.', 'He faces away from us, so the steam is half hidden.', 'Hard breathing already means tired. Two meanings.', 'It cannot say how much is left.'],
         ['The most natural, and the least like any other game.', 'The ending can be strong: he shudders and pulls his collar in, with one long cold breath.'],
         ['The steam thins out, then the shudder and one clear sound.'], small='breath')


def p_d():
    page('d_tin', 'd  The tin on his belt', 'He keeps the empty tin with an ember in it. The holes glow, then go dark, and he drops it.', f_tin, 'std',
         ['With five or six spare magazines it fights them for the same hip.', 'It only fits tins. A ration bar or a fish has no tin.', 'A cold tin is only a grey shape: hard to see at night.', 'How much is left is a guess.'],
         ['It tells a story. Hot food really comes from the fire.', 'The end is an event: the tin falls and clanks. The sound could even draw enemies.'],
         ['The holes go dark. He unhooks the tin and drops it in the snow.'])


def p_e():
    page('e_frost_edge', 'e  The frost on the screen edge', 'Fed hot pushes the frost back. It creeps in as the meal runs out.', f_edge, 'full',
         ['The frost already means "you are cold". He cannot tell food from a warm place.', 'Cold food changes nothing here, so it cannot be shown.', 'On snow, white frost is hard to see.', 'If he is not cold, there is no frost to push back.'],
         ['Seen without looking.', 'Shows what a hot meal does.'],
         ['The frost is back at full. There is no clear moment.', 'Pictures on this page are the whole screen, shrunk.'])


def p_f():
    page('f_coat_thaws', 'f  The coat thaws  (my own idea)', 'Frost sits on his coat. A hot meal melts a dark patch on his back. The frost grows back as it runs out.', f_coat, 'std',
         ['Slow and soft. The moment it ends is not clear.', 'Cold food cannot be shown.', 'Standing by a fire would melt it too, so it reads as "warm", not "fed".', 'In the dark it is hard to see.'],
         ['Big: his whole back is the read.', 'Uses the coat frost you already wanted, and no mark at all.'],
         ['The last dark patch closes over. It needs the sound to be noticed.'],
         foot=['The coat is drawn dark on this page. The test body is pale.'])


def p_inj():
    cnt = lambda l: A.row([A.crop(inj(base(l, 'aim'), l, 'aim', n), 770, 700, 170, 190) for n in (2, 1, 0)], ['2', '1', '0'], px=36)
    four = lambda pose, b: (lambda t: A.stack(A.row(t[:2], [n for _, n in LIGHTS[:2]]), A.row(t[2:], [n for _, n in LIGHTS[2:]])))(
        [A.crop(inj(base(l, pose), l, pose, 2), *b) for l, _ in LIGHTS])

    def use(k, life):
        im = inj(base('fire', 'low'), 'fire', 'low', 1, ready=.38)
        a, b = np.array((775., 628.)), np.array((801., 655.))
        e = (b - a) / np.hypot(*(b - a))
        seg(im, b, b + e * 6, 2, (150, 150, 150))
        seg(im, a, b, 11, (50, 42, 38))
        if k:
            q0 = a + e * 4 + (b - a - e * 8) * (1 - k)
            seg(im, q0, b - e * 4, 4, (214, 232, 240), 110, 4)
            seg(im, q0, b - e * 4, 4, (214, 232, 240))
        im = N.lifebar(im, life=life, cold=.1)
        bar = im.crop((30, 1000, 415, 1056)).resize((385, 56))
        o = Image.new('RGB', (385, 470), BG)
        o.paste(im.crop((660, 560, 1045, 960)), (0, 0))
        o.paste(bar, (0, 410))
        return o
    N.sheet('g_injectors', 'g  Injectors on his right arm', 'Two tubes in a band on the upper arm. Each has a pale line. Pale, so it is not mistaken for ammo.', [
        ('How many are left: night', cnt('dark'), []), ('How many are left: snow', cnt('day'), ['Each line is 24 px tall and 3 wide. A third would still fit.']),
        ('Using one', A.row([use(1, .3), use(.5, .55), use(0, .8)], ['0 s', '1.2 s', '2.5 s'], px=34), ['He presses it to his neck. The line in the tube runs out as the life bar fills by half.', 'The other tube goes dim until he may use it, 15 s later.', 'None left: he slaps the empty band and it clicks.']),
        ('Aiming', four('aim', BOX['std']['aim']), []), ('Climbing', four('climb', BOX['std']['climb']), []),
        ('Cons', Image.new('RGB', (W, 1), BG), ['The arm moves a lot, so the count is hard to read while running.', 'Fed cold is pale too. Shape and place must keep them apart.', 'His hand is not drawn here.']),
        ('Pros', Image.new('RGB', (W, 1), BG), ['The right arm faces the camera both aiming and climbing.', 'His left hand reaches it easily.'])])


def p_pick():
    b = BOX['std']['low']
    allm = lambda im, l, pose, st, **k: inj(f_wick(im, l, pose, st, **k), l, pose, 2)
    s1 = allm(base('fire', 'low'), 'fire', 'low', ('hot', 1))
    s2 = allm(base('dark', 'low'), 'dark', 'low', ('hot', .5))
    s3 = allm(base('dark', 'low'), 'dark', 'low', ('hot', .1), bright=.75)
    s4 = f_breath(allm(base('dark', 'low'), 'dark', 'low', None), 'dark', 'low', ('hot', 1))
    full = allm(base('dark', 'aim'), 'dark', 'aim', ('hot', .5))
    N.sheet('h_my_pick_in_play', 'h  My pick in play', 'The wick from b, and the ending from c.', [
        ('Eats by the fire, then walks out', A.row([A.crop(s1, *b), A.crop(s2, *b)], ['just ate: it lights', 'half gone']), []),
        ('Runs out', A.row([A.crop(s3, *b), A.crop(s4, *b)], ['last 10 s: it flickers', 'out: one long breath']), ['He shudders and pulls his collar in. One clear sound.', 'The breath is weak in the dark, so the sound and the shudder must do the work.']),
        ('Everything on him at once, true size', A.crop(full, 420, 440, 1080, 608), ['Rounds on the stock, spares on the hip, food on the shoulder, injectors on the arm.', 'Con: this is close to the limit. I would add no more lights to his body.'])])


ALL = dict(a=p_a, b=p_b, c=p_c, d=p_d, e=p_e, f=p_f, g=p_inj, h=p_pick)
if __name__ == '__main__':
    for k in sys.argv[1] if len(sys.argv) > 1 else 'abcdefgh':
        ALL[k]()
