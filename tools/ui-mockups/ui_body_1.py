"""UI-BODY-1 (23 Dec): everything on him at once, with the heat pack worn. Mock-ups over real Unity stills, true 1080p size."""
import os
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
import ammo_view as V
import pack_view as K
import ui_ammo_2 as A
import ui_fed_1 as F
import ui_night_1 as N
from ui_night_1 import W, BG, arr, img, glow

N.OUT = os.path.join(N.ROOT, 'reports/ui/ui-body-1')
OR, PALE = (232, 138, 40), (190, 208, 224)
LIGHTS = F.LIGHTS
CC = V.Cam(down=4, back=2.2, up=1.55, right=.0, fov=70)         # stand-in for the climb still: 350 px a metre at his back
CAMS = {'aim': V.Cam(), 'low': V.Cam(), 'climb': CC}
AT = {'aim': (38, 12, 0, (.035, .03, .03)), 'low': (38, 8, 0, (.035, .02, .03)), 'climb': (3, 4, -4, (-.42, .60, 0))}
BX = {'aim': (560, 540, 960, 960), 'low': (560, 540, 960, 960), 'climb': (560, 230, 960, 830)}
_c = {}


def world(pose, pts):
    return K.place(pts, *AT[pose])


def px(pose, pts):
    return CAMS[pose].px(world(pose, np.array(pts, float)))[:, :2]


def no_rifle():
    """the climbing still with the rifle taken off his back, filled from what is round it"""
    if 'nr' not in _c:
        a, m = F.climb_still()
        k = np.zeros(a.shape[:2], bool)
        poly = Image.new('1', (1920, 1080))
        ImageDraw.Draw(poly).polygon([(815, 318), (842, 322), (838, 350), (800, 470), (765, 600), (728, 688), (674, 672), (684, 500), (722, 500), (770, 410)], fill=1)
        k = np.asarray(Image.fromarray((np.asarray(poly) & (a.mean(2) < 62)).astype('uint8') * 255).filter(ImageFilter.MaxFilter(9))) > 0
        s = 4
        lo, kk = a[::s, ::s].copy(), k[::s, ::s]
        mm = m[::s, ::s].copy()
        lo[kk] = 150
        for _ in range(900):
            for z in (lo, mm):
                av = (np.roll(z, 1, 0) + np.roll(z, -1, 0) + np.roll(z, 1, 1) + np.roll(z, -1, 1)) / 4
                z[kk] = av[kk]
        up = lambda z: np.asarray(Image.fromarray(z.clip(0, 255).astype('uint8')).resize((1920, 1080), Image.BICUBIC)).astype(float)
        a = np.where(k[..., None], up(lo), a)
        m = np.where(k, up(mm * 255) / 255, m)
        _c['nr'] = a, m
    return _c['nr']


def base(light, pose, ammo, rifle='across'):
    key = light, pose, ammo, rifle
    if key in _c:
        return _c[key].copy()
    keep = A.OR, F.OR, F.climb_still
    A.OR = F.OR = ammo or (0, 0, 0)
    if pose == 'climb':
        if rifle != 'across':
            nr = no_rifle()
            F.climb_still = lambda: nr
        im = F.climb(light)
    else:
        im = A.scene(light, pose, 3, 45)
    A.OR, F.OR, F.climb_still = keep
    if ammo == (0, 0, 0):
        pass
    _c[key] = im
    return im.copy()


def paste(im, tris, col, light, pose, emit=None):
    """draw triangles on the still; emit = per-triangle light colour (0-1), adds a halo in the dark"""
    cam, b = CAMS[pose], BX[pose]
    ids = K.raster(cam, tris, b)
    c = K.lit(cam, tris, col, light)
    if emit is not None:
        c = np.maximum(c * (emit.max(1, keepdims=True) < .02), 0) + np.maximum(emit * 255, c * (emit.max(1, keepdims=True) >= .02))
    w, h = b[2] - b[0], b[3] - b[1]
    dn = lambda z: z.reshape(h, 3, w, 3, -1).mean((1, 3))
    on = (ids >= 0)[..., None]
    rgb, al = dn(np.where(on, c[ids], 0)), dn(on * 1.)
    full = arr(im)
    s = np.s_[b[1]:b[3], b[0]:b[2]]
    full[s] = full[s] * (1 - al) + rgb
    if emit is not None and F.G[light]:
        e = np.zeros_like(full)
        e[s] = dn(np.where(on, emit[ids] * 255, 0))
        for r, k in ((7, .55), (24, .45)):
            g = np.asarray(Image.fromarray(e.clip(0, 255).astype('uint8')).filter(ImageFilter.GaussianBlur(r))).astype(float)
            full += g * k * F.G[light]
    return img(full)


def mix(c, k):
    return np.array(c, float) / 255 * k


def pack(im, light, pose, warm=1.0, ring=None, ring_left=1.0, embers=None):
    """warm 0-1 = how bright the ring burns. ring_left < 1 = the ring burns away, clockwise from the top"""
    T = world(pose, K.T0.reshape(-1, 3)).reshape(-1, 3, 3)
    e = np.zeros((len(T), 3))
    hot = np.array(OR) * (.12 + .88 * warm) + np.array((30, -34, -22)) * (1 - warm) * .5
    c = mix(ring or hot, 1) if warm > 0 else np.zeros(3)
    r = (K.KIND == 1) & (K.NAT > 360 * (1 - ring_left))
    e[r] = c
    em = warm if embers is None else embers
    e[K.KIND == 2] = mix((255, 196, 110), em ** 1.2) if em > 0 else 0
    return paste(im, T, K.COL, light, pose, e)


def rifle_on(im, light, where):
    """the game's grey-box rifle while climbing, real length, hung on the pack"""
    if where == 'left':
        o, R = np.array((-.255, 1.0, -.10)), V.rot(0, 90, 0) @ V.rot(0, 0, -90)
    else:
        o, R = np.array((-.19, 1.03, -.13)), V.rot(90, 0, 0) @ V.rot(0, 0, 90)
    q = [f @ np.eye(3) for _, f in V.rifle_quads(np.zeros(3), R)]
    t = np.array([x for f in q for x in (f[[0, 1, 2]], f[[0, 2, 3]])]) + o
    t = world('climb', t.reshape(-1, 3)).reshape(-1, 3, 3)
    return paste(im, t, np.tile((.13, .135, .15), (len(t), 1)), light, 'climb')


# ---------------------------------------------------------------- where the meal goes
def strip(im, light, t, b, st, w=5, slot=11, dim=1.0):
    t, b = np.array(t, float), np.array(b, float)
    e = (b - t) / np.hypot(*(b - t))
    F.seg(im, t - e * 3, b + e * 3, slot, (10, 11, 13))
    if not st or st[1] <= 0:
        return im
    k, left = st
    top = b + (t - b) * left
    c = [int(v * dim * {'fire': .92, 'dark': .8, 'day': 1, 'fog': 1}[light]) for v in (OR if k == 'hot' else PALE)]
    if k == 'hot' and F.G[light]:
        F.seg(im, top, b, w, c, int(90 * F.G[light]), 4)
    F.seg(im, top, b, w, c)
    if k == 'hot':
        x, y = top
        im = glow(im, lambda d: d.ellipse([x - 7, y - 7, x + 7, y + 7], fill=(255, 170, 80, int(150 * F.G[light]))), 5)
        im = glow(im, lambda d: d.ellipse([x - 3.5, y - 3.5, x + 3.5, y + 3.5], fill=(255, 214, 150, 255)))
    return im


HOOD = {'aim': ((874, 608), (838, 616)), 'low': ((842, 606), (805, 609)), 'climb': ((834, 317), (797, 315))}      # right end, left end


def m_frame(im, light, pose, st, **k):
    p = px(pose, [(.168, 1.375, -.165), (.168, 1.155, -.165)])
    return strip(im, light, p[0], p[1], st, 6, 12)


def m_hood(im, light, pose, st, dim=1.0):
    return strip(im, light, *HOOD[pose], st, 5, 11, dim)


def full(light, pose, st, how, ammo=OR, warm=1.0, inj=True, worn=True, rifle=None, dim=1.0, injn=2, fr=0):
    rifle = rifle or ('left' if worn else 'across')
    im = base(light, pose, ammo, rifle if pose == 'climb' else 'across')
    if fr:
        im = frost(im, light, pose, fr)
    if inj:
        im = F.inj(im, light, pose, injn, ready=1.0 if inj == 'lit' or inj is True else .16)
    if how == 'hood':                    # before the pack, so the pack may cover it
        im = m_hood(im, light, pose, st, dim)
    if worn:
        if how == 'ring':
            k, left = st or ('hot', 0)
            im = pack(im, light, pose, .95, ring=None if k == 'hot' else PALE, ring_left=left, embers=warm)
        else:
            im = pack(im, light, pose, warm)
        if pose == 'climb' and rifle in ('left', 'low'):
            im = rifle_on(im, light, rifle)
    if how == 'frame':
        im = m_frame(im, light, pose, st)
    return im


# ---------------------------------------------------------------- pages
STD = {'aim': (600, 560, 535, 400), 'low': (600, 560, 535, 400), 'climb': (560, 250, 535, 500)}
SM = (655, 560, 262, 390)
NO = lambda: Image.new('RGB', (W, 1), BG)


def grid(f, pose):
    t = [A.crop(f(l), *STD[pose]) for l, _ in LIGHTS]
    return A.stack(A.row(t[:2], [n for _, n in LIGHTS[:2]]), A.row(t[2:], [n for _, n in LIGHTS[2:]]))


STS = [(('hot', 1), 'hot, just ate'), (('hot', .3), 'hot, nearly out'), (('cold', 1), 'cold'), (None, 'not fed')]


def states(how, light):
    return A.row([A.crop(full(light, 'low', s, how), *SM) for s, _ in STS], [n for _, n in STS], px=27)


def where_page(name, title, sub, how, cons, pros):
    N.sheet(name, title, sub, [
        ('Walking, night: what changes', states(how, 'dark'), []), ('Walking, snow: what changes', states(how, 'day'), []),
        ('Aiming, fed hot', grid(lambda l: full(l, 'aim', ('hot', .7), how), 'aim'), []),
        ('Climbing, fed hot', grid(lambda l: full(l, 'climb', ('hot', .7), how), 'climb'), []),
        ('Cons', NO(), cons), ('Pros', NO(), pros)], [])


def p1():
    def ghost(l, pose):
        im = full(l, pose, None, None, inj=True)
        t, b = [np.array(v, float) for v in F.WICK[pose]]
        F.seg(im, t, b, 13, (235, 240, 245))
        F.seg(im, t, b, 8, (150, 60, 50))
        return im
    N.sheet('1_what_the_pack_covers', '1  What the pack covers', 'This is the real pack model, drawn through the game camera. The head and the loose wires are my stand-ins.', [
        ('Before and with the pack', A.row([A.crop(F.f_wick(F.inj(base('day', 'aim', OR), 'day', 'aim', 2), 'day', 'aim', ('hot', .8)), *STD['aim']), A.crop(ghost('day', 'aim'), *STD['aim'])], ['before', 'with the pack']),
         ['The red mark is where the food wick was. The pack hides it completely.', 'The injectors, the rifle line and the magazines stay clear.']),
        ('All four lights, pack burning', grid(lambda l: full(l, 'aim', None, None), 'aim'), ['The ring is by far the biggest light on him.'])], [])


def p2():
    where_page('2_meal_on_the_frame', '2  The meal on the pack frame', 'The same burning line, moved to the right post of the pack.', 'frame',
               ['An orange line right beside an orange ring. They melt together at night.', 'Without the pack it needs another place, so he learns it twice.'],
               ['Twice as long as the first wick, so easier to read.', 'It stays in view aiming, walking and climbing.'])


def p3():
    where_page('3_meal_is_the_ring', '3  The meal is the ring', 'The ring burns away like a fuse as the meal runs out. The embers inside show his warmth.', 'ring',
               ['A ring that runs down is close to the countdown ring you do not want.', 'A meal does not feed a heater. The picture says something false.', 'Not fed looks like a broken heater.', 'His warmth is left with a tiny ember, and it is hard to see.', 'Without the pack there is no ring.'],
               ['The biggest read of the three.', 'It adds no new light.'])


def p4():
    where_page('4_meal_on_the_hood', '4  The meal on the hood  (my pick)', 'The burning line lies flat across the back of his hood. It burns from right to left.', 'hood',
               ['Small: 37 px long, 5 px thick.', 'It moves when he turns his head.', 'It sits near the middle of the view. It must stay dim.', 'Climbing with the pack, the head on the pack hides most of it. Only the right end shows.'],
               ['The same place before and after the heater.', 'It lies flat. The ammo lines stand up. The ring is round.', 'His head is always in view from behind.'])


def frost(im, light, pose, amt):
    m = F.mask(pose)
    n = F.noise(1920, 1080, 9, ((26, .45), (9, .3), (4, .25)))
    k = np.clip((n - (1 - amt) * .75) * 4, 0, 1) * .8 * m * (amt > 0)
    r = A.shade(np.full((1080, 1920, 3), 232.), light) * (1.9 if light == 'dark' else 1.12)
    a = arr(im)
    return img(a * (1 - k[..., None]) + np.clip(r, 0, 240) * k[..., None])


def p5():
    def tile(l, kind, w):
        im = base(l, 'low', PALE)
        if kind == 'warmth':
            im = pack(im, l, 'low', w)
        elif kind == 'both':
            im = pack(im, l, 'low', (1, .5, .1)[(1, .5, .1).index(w)], embers={1: 1, .5: .3, .1: 0}[w])
        elif kind == 'fuel':
            im = pack(im, l, 'low', 1, ring_left={1: 1, .5: .5, .1: .1}[w], embers=1)
        else:
            im = pack(frost(im, l, 'low', {1: 0, .5: .3, .1: .5}[w]), l, 'low', .45)
        return A.crop(im, 640, 560, 353, 350)
    tr = lambda kind, l, n: A.row([tile(l, kind, w) for w in (1, .5, .1)], n, px=30)
    a, b, c = ['warm', 'getting cold', 'freezing'], ['full', 'half', 'nearly empty'], ['warm', 'getting cold', 'freezing']
    N.sheet('5_what_the_heater_says', '5  What the heater light says', 'Four ways. The same pack each time.', [
        ('A  His warmth  (my pick)', A.stack(tr('warmth', 'dark', a), tr('warmth', 'day', a)), ['The whole ring gets dimmer as he gets colder. This is the only warmth read.', 'Con: a slow fade is hard to notice. He must compare it with before.', 'Con: in daylight the middle step is weak.']),
        ('B  Fuel left', A.stack(tr('fuel', 'dark', b), tr('fuel', 'day', b)), ['The ring shortens as fuel burns.', 'Con: whether the heater needs fuel is not decided.', 'Con: he can freeze with a full ring. That feels like a lie.']),
        ('C  Both', A.stack(tr('both', 'dark', a), tr('both', 'day', a)), ['Ring = warmth, embers = fuel.', 'Con: the embers are too small to read. I would not do this.']),
        ('D  Nothing', A.stack(tr('none', 'dark', c), tr('none', 'day', c)), ['The ring only says the heater is on. Frost on his body says how cold he is.', 'Con: at night the frost is hard to see.', 'Pro: it works the same before he has the heater.'])], [])


def p6():
    r = lambda l, am, i: A.crop(full(l, 'aim', ('hot', .7), 'hood', ammo=am, inj=i), *STD['aim'])
    two = lambda am, i: A.row([r('dark', am, i), r('day', am, i)], ['dark night', 'white snow'])
    N.sheet('6_count_the_lights', '6  Count the lights', 'Five lights: heater, meal, rounds on the rifle, spare magazines, injectors.', [
        ('All five as they are: too many', two(OR, True), ['Three of them are orange lines. At night they look like the same thing.']),
        ('Ammo turns pale', two(PALE, True), ['Orange now means heat, and only heat.', 'Con: ammo and injectors are both pale.', 'Con: you have already seen the ammo lines in orange.']),
        ('Injectors go dark too  (my pick)', two(PALE, 'dark'), ['The tubes light only when he is hurt, or while he uses one.', 'Con: at night he cannot count them until he is hurt.', 'Left on him: heater, meal, ammo. Two colours.']),
        ('The rule', NO(), ['Orange is heat: fire, heater, hot food.', 'Pale is everything else: ammo, injectors, cold food.', 'Red is danger only: the last rounds.', 'A light goes out when it has nothing to say.'])], [])


def p7():
    def across(l):
        im = pack(base(l, 'climb', PALE, 'none'), l, 'climb', 1)
        # the rifle where the game puts it today, now in front of the ring
        q = np.array([[(836, 322), (818, 318), (690, 668), (724, 680)]], float)[0]
        c = {'dark': (6, 7, 9), 'day': (30, 32, 37)}[l]
        A.quad(im, q[[0, 1, 2, 3]], c)
        return im
    side = lambda l, w: full(l, 'climb', None, None, ammo=PALE, inj='dark', rifle=w)
    row = lambda f: A.row([A.crop(f('dark'), *STD['climb']), A.crop(f('day'), *STD['climb'])], ['dark night', 'white snow'])
    N.sheet('7_rifle_and_pack', '7  The rifle and the pack', 'Climbing, his rifle goes on his back. The pack is there already. They collide.', [
        ('Where it goes today', row(across), ['In the game now it lies across the spine, inside the pack.', 'Moved out in front, it covers the ring and lies on the hot grille.']),
        ('On the left side of the pack  (my pick)', row(lambda l: side(l, 'left')), ['It hangs on the frame, muzzle up. It covers only the left edge of the ring.', 'Con: he gets wider on the left, and the barrel stands beside his head.', 'Con: his left arm can brush it when he reaches up.']),
        ('Flat under the pack', row(lambda l: side(l, 'low')), ['Con: it sticks out far on both sides.', 'Con: the barrel ends at his right elbow.'])], [])


def p8():
    pick = lambda l, pose, st=('hot', .7): full(l, pose, st, 'hood', ammo=PALE, inj='dark')
    bef = lambda l, pose, fr=0, st=None: full(l, pose, st, 'hood', ammo=PALE, inj='dark', worn=False, fr=fr)
    c = lambda im, p: A.crop(im, *STD[p])
    N.sheet('8_my_pick_before_and_after', '8  My pick, before and after the heater', 'The meal is on the hood in both. Only the pack is new.', [
        ('First night: no heater', A.stack(A.row([c(bef('fire', 'low', 0, ('hot', 1)), 'low'), c(bef('dark', 'low', .3, ('hot', .25)), 'low')], ['just ate by the fire', 'walking, getting cold']),
                                           A.row([c(bef('dark', 'aim', .5), 'aim'), A.crop(bef('dark', 'climb', .3, ('cold', .8)), STD['climb'][0], STD['climb'][1], STD['climb'][2], STD['climb'][2] * STD['aim'][3] // STD['aim'][2])], ['aiming, freezing', 'climbing, fed cold'])),
         ['Frost on his body, the shaking and the screen edge tell him he is cold.', 'Con: at night the frost on him is weak. The shaking must do more.']),
        ('With the heater: walking', grid(lambda l: pick(l, 'low'), 'low'), []), ('With the heater: aiming', grid(lambda l: pick(l, 'aim'), 'aim'), []),
        ('With the heater: climbing', grid(lambda l: pick(l, 'climb'), 'climb'), ['The rifle hangs on the left side of the pack.', 'Con: the head on the pack hides most of the meal line here.']),
        ('At true size in the whole view', A.crop(pick('dark', 'aim'), 420, 440, 1080, 608), ['Con: the ring outshines everything. At night it should burn at about half this.'])], [])


ALL = {str(i + 1): f for i, f in enumerate((p1, p2, p3, p4, p5, p6, p7, p8))}
if __name__ == '__main__':
    for k in sys.argv[1] if len(sys.argv) > 1 else ALL:
        ALL[k]()
