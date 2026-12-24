"""UI-CLIMB-1: what the screen shows on a hand way, with bare hands and with gear, and the hand way seen from its foot. Pictures only.
   python ui_climb_1.py   -> reports/ui/ui-climb-1/
   The rock is rendered by ui_climb_1_render.py from Art's kit (its png kept as jpg). The climber is cut out of a real game still."""
from ui_scene_1 import *
import ui_signs_1 as SG

OUT = out('ui-climb-1')
S = OUT + '/_stills/'
still = lambda n: Image.open(S + n + ('.png' if os.path.exists(S + n + '.png') else '.jpg')).convert('RGB')
HX, HY = 690, 300                                                 # where the cut-out stands: its hands end left of the glass
GX, GY = 1035, 633                                                # the approved place of the glass


def body():
    """the climber of a real game still: his colours, how much of him, and his shadow on the wall behind"""
    a = np.asarray(still('line_screen_clean_15').crop((740, 420, 1080, 930)), float)
    lu, blue = a.mean(-1), a[..., 2] - a[..., 0]
    m = (lu > 82) | (blue < 9.3) & (lu > 45) | (blue < 4)                                  # wall and shadow are blue, he and the rifle are grey
    m = ND.binary_opening(m, iterations=1)
    lb, n = ND.label(m)
    m = lb == 1 + np.argmax(ND.sum(m, lb, range(1, n + 1)))
    m = ND.binary_closing(m, iterations=2)
    hole, n = ND.label(~m)
    for i in range(1, n + 1):
        if (hole == i).sum() < 60:
            m |= hole == i
    far = ND.binary_dilation(m, iterations=3)
    i = ND.distance_transform_edt(far, return_distances=False, return_indices=True)
    sh = ND.gaussian_filter(clip(lu / 56)[tuple(i)], 4)           # shadow: how much darker the wall is
    h, w = m.shape
    e = np.minimum.outer(np.minimum(np.arange(h), np.arange(h)[::-1]), np.full(w, 999))
    e = clip(np.minimum(e, np.minimum(np.arange(w), np.arange(w)[::-1])[None]) / 34)
    sh = 1 - (1 - sh) * e
    j = ND.distance_transform_edt(~ND.binary_erosion(m), return_distances=False, return_indices=True)
    return a[tuple(j)], clip((ND.gaussian_filter(m.astype(float), .8) - .25) * 1.7), sh


def climber(im, light, dx=0, dy=0):
    c, m, s = body()
    k = 1.12
    z = lambda q, mode='F': np.asarray(Image.fromarray(q.astype('float32'), mode).resize((int(q.shape[1] * k), int(q.shape[0] * k)), LS))
    c, m, s = np.dstack([z(c[..., i]) for i in range(3)]), clip(z(m)), clip(z(s))
    a = np.asarray(im, float).copy()
    x, y = HX + dx, HY + dy
    h, w = m.shape
    q = a[y:y + h, x:x + w]
    q *= s[..., None] ** .8
    c = c * (np.array([.93, .97, 1.02]) * .86 if light == 'day' else np.array([.80, .50, .30]) * .78)
    a[y:y + h, x:x + w] = q * (1 - m[..., None]) + c * m[..., None]
    return Image.fromarray(a.clip(0, 255).astype('uint8'))


def glass(im, x, y, v, light):
    """the approved glass. Red under 30, where the thin line is and where the game's own warning starts (my older pictures: under 25)"""
    A3.whole(im, 'stamina_hand', x - 10, y - 10, light)
    A3.liquid(im, 'liquid_hand' + '_low' * (v < .30), x - 4.8, y, light, v, 138, True)
    A3.whole(im, 'glass_hand', x - 7, y, light)


def empty(im, x, y):
    """nothing left: out of breath until 30, with UI-SIGNS-1's white mark"""
    SG.glass(im, .02, 'day', True, x, y)
    return im


def four(ims, b, names):
    q = [i.crop(b) for i in ims]
    w = (PW - 15) // 4
    return strip([i.resize((w, round(i.height * w / i.width)), LS) for i in q], names, 5)


def wall(light, v, names=(), hp=.92, warm=.55, **k):
    im = climber(still('climb_' + ('day' if light == 'day' else 'night')), light, **k)
    im = whole(im, light, list(names), 4 if light == 'day' else -14, (0, 1, 0), warm, hp)
    if v is not None:
        glass(im, GX, GY, v, light)
    return im


def mark(im, x, y):
    """the way I do not pick: a small plate with two arrows up, only while he looks at the foot"""
    im = im.copy()
    k = 4
    t = Image.new('RGBA', (48 * k, 48 * k))
    d = ImageDraw.Draw(t)
    d.rectangle([0, 0, 48 * k - 1, 48 * k - 1], fill=(18, 20, 24, 215), outline=(120, 126, 134, 255), width=k)
    for yy in (25, 38):
        d.line([(12 * k, yy * k), (24 * k, (yy - 12) * k), (36 * k, yy * k)], fill=(226, 230, 234, 255), width=4 * k, joint='curve')
    t = t.resize((48, 48), LS)
    im.paste(t, (x - 24, y - 24), t)
    return im


def lumratio(im, a, b):
    g = L.lum(np.asarray(im, float))
    q = [np.median(g[y0:y1, x0:x1]) + .05 for x0, y0, x1, y1 in (a, b)]
    return round(float(max(q) / min(q)), 2)


REAL = ['MOCK-UP, not a game screen.', "Rock: Art's cliff kit, rendered in Blender at the game's camera distance."]
CUT = 'Climber: cut out of a real game still of 23 Dec and put on the rock.'
STEPS = [('fresh, 90', .90), ('arms shake, 42', .42), ('red, 26', .26), ('a boot slips, 12', .12)]


def main():
    bx = (740, 310, 1090, 860)
    b2 = (740, 310, 1277, 860)
    day = [wall('day', v) for _, v in STEPS]
    night = [wall('dark', v) for _, v in STEPS]
    nm = [n for n, _ in STEPS]
    fall = empty(wall('day', None), GX, GY)
    rest0 = whole(still('rest_day'), 'day', [], 4, (0, 1, 0), .55, .92)
    rests = []
    for v in (.40, .70, 1.0):
        r = rest0.copy()
        glass(r, GX, GY, v, 'day')
        rests.append(r)
    heavy = whole(still('rest_day'), 'day', ['load'], 4, (0, 1, 0), .55, .92)
    glass(heavy, GX, GY, .40, 'day')
    fell = whole(still('fell_day'), 'day', [], 4, (0, 1, 0), .55, .62)
    before = whole(still('fell_day'), 'day', [], 4, (0, 1, 0), .55, .92)
    empty(fell, 1250, 600)
    tops = []
    for v in (.87, .75, .50, .28):
        r = rest0.copy()
        glass(r, GX, GY, v, 'day')
        tops.append(r.crop((GX - 100, 600, GX + 100, 800)))
    near, mid, dark = still('foot_near_day'), still('foot_mid_day'), still('foot_near_night')
    foot = lambda im, li: whole(im, li, [], 4 if li == 'day' else -14, (0, 1, 0), .55, .92)
    fn, fm, fd = foot(near, 'day'), foot(mid, 'day'), foot(dark, 'dark')
    marked = mark(fn, 930, 700)
    rows = [
        ('Cons first', NO(), ['The glass is 14 px wide. A player who looks up for the next hold can miss it. The shaking arms should say it first. But the shake is turned down to 0.22, and nobody has tested if he notices.', 'With no marker, a new player may never learn that pale broken rock is a way up.', 'Snow lies pale on other rock too. After a blizzard the difference gets smaller.', 'Nothing tells him before the climb if his stamina is enough.', 'At night without a fire at the foot he will not see the way at all.', 'From 150 m the way is still faint. I show it from 13 and 26 m only.']),
        ('On the wall', full(day[1]), ['Decided on 23 Dec: the glass by his hands. It replaced the thin line 1A.', 'Nothing else is added to the screen.']),
        ('It runs out', four(day, bx, nm), ['Under 50 his arms shake. Under 30 the level is red and his knees shake. Under 14 a boot slips.', 'The shaking is in the game already. It does not show in a still.']),
        ('The same at night, fire below', four(night, bx, nm), []),
        ('Out of stamina', strip([day[3].crop(b2), fall.crop(b2)], ['12 left', 'he lets go: empty, white mark at 30'], 5), ['No word, no flash. The empty glass stays while he falls. He knows why.', 'The white mark at 30 is my proposal in UI-SIGNS-1.', 'The right picture is the last moment on the wall. I have no good still of the fall.']),
        ('A rest', full(rests[0]), ['He stands. After 2 s the glass fills, 5 a second.', 'On a face of 42 to 60 degrees he can also hold still and rest: 1.5 a second, no wait.', 'No sign says "you can rest here". The glass that fills is the answer.']),
        ('It fills, then it goes', four(rests + [rest0], (740, 440, 1090, 940), ['40', '70', 'full', 'gone, 1 s later']), []),
        ('A rest with a pack over 500', strip([heavy.crop((640, 420, 1177, 960)), heavy.crop((690, 0, 1227, 540))], ['the glass stays still', 'the load sign is already up'], 5), ['Nothing comes back. The approved load sign is the only reason he gets.']),
        ('He lands, hard ground', full(fell), ['A 4 m fall on hard ground or thin snow costs 30 health in the game today. In loose snow over 30 cm it costs 15.', 'The empty glass shows on the ground too (decided 24 Dec). He is out of breath until the level is over 30.', 'The game already dips the view and plays a thud and a grunt.', 'I add nothing. No red screen edge.']),
        ('His life, true size', strip([before.crop((0, 990, 537, 1080)), fell.crop((0, 990, 537, 1080))], ['before, 92', 'after, 62'], 5), ['Con: a bar that drops at once does not show how much he lost.']),
        ('What is left at the top, bare hands', strip(tops, ['light', 'light, new number', 'over 500', 'over 500, blizzard'], 5), ['After a 25 m hand way with no rest. 87 is the game today. 75, 50 and 28 are proposals in SYS-CLIMB-1.', 'With climbing gear: the same glass, and the level falls half as fast (also a proposal).', 'He wears the gear, so no pack place and no sign for it.']),
        ('From the foot of way A, 13 m away', full(fn), ['My pick: no marker. The rock tells.', 'The way is a pale broken strip in dark rock, with a snow heap at its foot.']),
        ('From 26 m', full(fm), []),
        ('At night, by a fire', full(fd), []),
        ('The other way: a small mark', marked.crop((540, 400, 1340, 850)).resize((PW, 607), LS), ['Two arrows up, only when he looks at the foot from close by.', 'For it: nobody misses the first way. Against it: he stops reading the rock and looks for arrows.']),
    ]
    N.sheet('1_climbing', 'Climbing with bare hands', "Pictures only. The rock is Art's kit in Blender, not the game. The climber is cut out of a game still. The dark standing and lying body is a plain test body.", rows, [])
    label(day[2], 24, 180, REAL + [CUT, 'Stamina 26: red.']).save(OUT + '/2_strain_1080p.png')
    label(night[3], 24, 180, REAL + [CUT, 'Stamina 12: a boot slips. A fire burns below.']).save(OUT + '/3_about_to_fall_night_1080p.png')
    label(rests[0], 24, 180, REAL + ['Plain test body. He rests at 11.9 m. Stamina 40, it fills.']).save(OUT + '/4_rest_1080p.png')
    label(fell, 24, 180, REAL + ['Plain test body. He fell 4 m on hard ground. Life went from 92 to 62.', 'Out of breath: the empty glass stays. White mark at 30: my proposal.']).save(OUT + '/5_fell_1080p.png')
    label(fn, 24, 180, REAL + ['Plain test body, 13 m from the foot. No marker.']).save(OUT + '/6_foot_no_marker_1080p.png')
    g = (GX - 13, GY + 4, GX + 13, GY + 134)
    print('glass contrast day', [con(i, g) for i in day], 'night', [con(i, g) for i in night], 'rest', [con(i, g) for i in rests])
    st, rk = (880, 480, 1060, 780), (1250, 480, 1700, 780)
    print('pale strip : dark rock  near', lumratio(near, st, rk), 'night', lumratio(dark, st, rk), 'mid', lumratio(mid, (890, 330, 990, 620), (1150, 330, 1600, 620)))


if __name__ == '__main__':
    main()
