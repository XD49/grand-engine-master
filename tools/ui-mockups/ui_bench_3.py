"""UI-BENCH-3: the bench as a grid of pictures in tabs, with a card at the mouse. 10 things and 156 things. Pictures only.
   blender -b -P ui_bench_3_items.py, then python ui_bench_3.py   -> reports/ui/ui-bench-3/   (the Lead's order calls it UI-BENCH-2; that number was taken)"""
import random
import ui_bench_2 as B2
from ui_bench_2 import *

OUT = out('ui-bench-3')
BN.OUT = f'{REPS}/ui-bench-1'
MKR = 1920 - 456                                                  # the right panel
# ---------------------------------------------------------------- the things
SIGN = dict(gun='rounds', body='body', tools='pick', camp='box', parts='part', machines='engine')
W_ = lambda s: [tuple(q.split(':')) if ':' in q else (q, q) for q in s.split()]
LATE = dict(
    gun=W_('mag1:magazine mag2:long_magazine mag3:drum shell1:shells shell2:slugs round1:sharp_rounds round2:heavy_rounds pistol rifle1:plain_gun rifle2:rifle_2 rifle3:rifle_3 smg1:fast_gun smg2:fast_gun_2 smg3:fast_gun_3 shot1:shotgun shot2:shotgun_2 shot3:shotgun_3 long1:long_gun long2:long_gun_2 heavy1:heavy_gun heavy2:heavy_gun_2 scope muzzle:brake longbarrel:long_barrel foregrip:grip flash:flashbang firebomb:fire_bottle mine flare'),
    body=W_('coat1:warm_clothes coat2:leather_coat coat3:field_coat coat4:storm_coat coat5:snow_coat boot1:boots boot2:climbing_boots boot3:high_boots pack1:pack pack2:big_pack pack3:frame_pack blanket backheater1:back_heater backheater2:back_heater_2 inj1:injector inj2:strong_injector inj3:heat_injector food1:tin food2:tall_tin food3:travel_food bowl:stew flask ropecoil:rope hook:climbing_hook piton:pitons'),
    tools=W_('axe axe2:steel_axe axe3:double_axe a_pick:pickaxe pick2:steel_pickaxe pick3:rock_breaker hammer crowbar shovel saw wrench knife drill:hand_drill cutter lamp1:lamp lamp2:strong_lamp torch candle horn compass bucket match:matches radio winch a_sledge:sledge'),
    camp=W_('box1:box box2:field_box box3:steel_box a_crate:crate a_chest:chest a_bunk:bunk stove1:stove stove2:tall_stove a_homeheat:heater a_burner:burner pot tent trap alarm:tin_alarm table rackw:shelf doorw:door barrel bench a_turret:turret ladder bell anvil'),
    parts=W_('gear1:gear gear2:steel_gear gear3:fine_gear spring1:spring spring2:strong_spring plate1:plate plate2:steel_plate plate3:armour_plate pipe1:pipe pipe2:copper_pipe bolts wire1:wire wire2:cable valve gauge core1:core core2:big_core piston bearing chain battery tube:glass_tube board:circuit magnet oil glass:lens brick funnel pulley'),
    machines=W_('a_smelter:smelter a_forge:forge a_hopper:hopper a_drill:drill_rig a_belt:belt a_splitter:splitter a_inserter:arm a_assembler:assembler a_lab:lab fan:blower tesla:coil engine1:engine engine2:big_engine track1:track ski:runners seat wheel tank1:tank tank2:twin_tank mount1:gun_mount plough radiator:sled_heater'))
EARLY = dict(gun=[('mag1', 'magazine'), ('flash', 'flashbang'), ('rifle1', 'plain gun')], body=[('coat1', 'warm clothes'), ('blanket', 'blanket'), ('boot2', 'climbing boots')],
             tools=[('a_pick', 'pickaxe'), ('hook', 'climbing hook'), ('a_sledge', 'sledge')], camp=[('box1', 'box')])
LATE = {k: [(a, b.replace('_', ' ')) for a, b in v] for k, v in LATE.items()}
BN.FLAT |= {'body', 'engine'}
NL = sum(map(len, LATE.values()))
rnd = random.Random(5)
READY = {a for v in LATE.values() for a, _ in v if rnd.random() < .42} | {'mag1', 'rifle2', 'shell1'}
READY -= {'heavy2', 'long1', 'scope'}
E_READY = {'mag1', 'coat1', 'blanket'}
DIRS = [f'{REPS}/ui-bench-3/_items', f'{REPS}/ui-frame-1/_items', f'{REPS}/ui-icons-1/_items']
_p = {}


def pic(n, q):
    if (n, q) not in _p:
        f = next(f'{d}/{n}.png' for d in DIRS if os.path.exists(f'{d}/{n}.png'))
        a = np.asarray(Image.open(f).convert('RGBA').resize((q, q), LS), float)
        _p[n, q] = a[..., :3], a[..., 3] / 255
    return _p[n, q]


def picture(im, n, x, y, q, light, on=True):
    c, a = pic(n, q)
    g = c.mean(-1, keepdims=True)
    if on:                                                        # dark things are lifted, or a black gun is lost on dark metal
        k = float((g[..., 0] * a).sum() / max(a.sum(), 1))
        c = 255 * (c / 255) ** (.62 if k < 75 else .85)
    else:
        lo, hi = np.percentile(g[a > .5], (5, 95))
        c = (70 + 90 * ((g - lo) / max(hi - lo, 1)).clip(0, 1)) * np.array((.92, 1.0, 1.08))
    L.put(im, x, y, (c * 1.1).clip(0, 255) * A3.dim(light), a * (1 if on else .85))


yy, xx = np.mgrid[0:QQ, 0:QQ]
HATCH = np.where((xx + yy) % 13 < 4, .42, .0)


def slot(im, x, y, n, light, on):
    picture(im, n, x + 6, y + 6, 57, light, on)
    if not on:                                                    # the same grey and the same hatch as the ghost that cannot be built
        m = HATCH.copy()
        m[:3], m[-3:], m[:, :3], m[:, -3:] = 0, 0, 0, 0
        L.put(im, x, y, np.zeros((QQ, QQ, 3)) + np.array((92, 101, 112)) * A3.dim(light), m)


def pieces(ten=False):
    """rows cut from Art's own pack panel: the title, the two middle rows, the last row with its lower edge"""
    p = A3.PAD['pack_panel']
    k = np.dstack([A3.sprite('pack_panel')[0], A3.sprite('pack_panel')[1] * 255])
    e = min(p, A3.PAD['list_panel'])
    k = k[p - e:k.shape[0] - (p - e), p - e:k.shape[1] - (p - e)]
    if not ten:
        k = np.hstack([k[:, :e + 231], k[:, -(e + 225):]])
    return k[:e + 48], k[e + 165:e + 240], k[e + 240:e + 315], k[e + 315:], e


def window(im, x, bottom, rows, title, light, ten=False):
    """x, bottom = the outer edge of the metal. Gives the y of the first row"""
    t, r1, r2, last, e = pieces(ten)
    a = np.vstack([t] + [(r1, r2)[i % 2] for i in range(rows - 1)] + [last])
    top = bottom - (48 + 75 * rows)
    L.put(im, x - e, top - e, a[..., :3] * A3.dim(light), a[..., 3] / 255)
    words(im, x + 12, top + 24, title, 20, light)
    return top + 48


def grid(im, x, bottom, cols, kinds, ready, light, op='gun', hover=None, going=None, rows=None):
    """tabs on top (none when there is only one page), then the pictures. x = the first slot. Gives where the pointed one is"""
    one = sum(map(len, kinds.values())) <= 3 * cols
    things = sum(kinds.values(), []) if one else kinds[op]
    rows = rows or -(-len(things) // cols)
    y = window(im, x - 6, bottom, rows + (not one), 'bench' if one else f'bench: {op}', light, cols == 10)
    if not one:
        for i, k in enumerate(kinds):
            tx = x + i * ST
            thing(im, SIGN[k], tx + 8, y + 6, 53, light)
            if any(a in ready for a, _ in kinds[k]):
                U.sign(im, U.shape('dot', 11, 11, 11, 0, 0), tx + 53, y + 6, PALEC, light, 'dot')
            if k == op:
                frame_(im, tx, y, QQ, QQ, light)
                bar(im, tx, y + QQ - 5, QQ, 5, light)
        y += ST
    at_ = None
    for i, (a, nm) in enumerate(things):
        sx, sy = x + i % cols * ST, y + i // cols * ST
        slot(im, sx, sy, a, light, a in ready)
        if a == hover:
            at_ = sx, sy
            if going is not None:
                w = int(63 * going)
                L.put(im, sx + 3, sy + 3, np.zeros((63, w, 3)) + np.array((150, 160, 170)) * T.SMALLM[light], np.full((63, w), .30))
                bar(im, sx + 3, sy + 60, w, 6, light, (236, 240, 244))
            frame_(im, sx, sy, QQ, QQ, light)
    return at_


def card(im, x, y, nm, does, needs, light, foot_=609):
    """name, what it does, then one row for each thing it needs: picture, name, what he has / what it takes"""
    a, e = metal()
    lo = e + 48
    n = 1 + len(needs)
    row = [a[lo:lo + 75], a[lo + 75:lo + 150]]
    tail = a[lo + 375:]                                           # the last wide row with its lower edge
    b = np.vstack([a[:lo]] + [row[i % 2] for i in range(n - 1)] + [tail])
    b = b.copy()
    b[lo:, e + 456:] = 0
    y = max(150, min(y, foot_ - 48 - 75 * n))
    L.put(im, x - e, y - e, b[..., :3] * A3.dim(light), b[..., 3] / 255)
    words(im, x + 12, y + 24, nm, 24, light)
    words(im, x + 444, y + 24, '3 s', 20, light, True, 'r')
    y += 48
    for i, s in enumerate(does):
        words(im, x + 16, y + (35 if len(does) == 1 else 22 + 26 * i), s, 20, light)
    for p, nme, have, k in needs:
        y += 75
        ok = have >= k
        if p in BN.FLAT:
            thing(im, p, x + 12, y + 6, 57, light, ok)
        else:
            picture(im, p, x + 12, y + 6, 57, light, True)
        words(im, x + 84, y + 35, nme, 24, light, ok)
        words(im, x + 436, y + 35, f'{have} / {k}', 24, light, True, 'r')
        if not ok:
            bar(im, x + 9, y + 3, 438, 4, light, (206, 214, 220))
    return im


def mouse(im, x, y):
    d = ImageDraw.Draw(im)
    q = [(x + a, y + b) for a, b in PKA]
    d.polygon(q, fill=(236, 240, 244), outline=(16, 18, 20))
    d.line(q + q[:1], fill=(16, 18, 20), width=2)


PKA = np.array([(0, 0), (0, 25), (6, 20), (10, 29), (15, 27), (11, 18), (19, 18)], float)
CARDS = dict(
    mag1=('magazine', ['45 rounds for the gun'], [('powder', 'powder', 2, 1), ('metal', 'metal', 3, 1)]),
    a_pick=('pickaxe', ['breaks stone and coal'], [('metal', 'metal', 3, 4), ('stick', 'sticks', 74, 2), ('part', 'machine part', 0, 1)]),
    heavy2=('heavy gun 2', ['three barrels, fires very fast', 'he walks slowly while it fires'], [('longbarrel', 'long barrel', 1, 3), ('gear2', 'steel gear', 6, 4), ('spring2', 'strong spring', 2, 2), ('plate2', 'steel plate', 4, 12)]),
    rifle2=('rifle 2', ['more damage than the plain gun', 'holds one gun mod more'], [('rifle1', 'plain gun', 1, 1), ('longbarrel', 'long barrel', 1, 1), ('gear1', 'gear', 9, 3)]))


def right(b, kinds, ready, light='day', op='gun', hover=None, going=None):
    """layout 1: at the right edge, six across"""
    im = b.copy()
    at_ = grid(im, MKR + 6, 888, 6, kinds, ready, light, op, hover, going, None if sum(map(len, kinds.values())) <= 18 else 5)
    if hover:
        card(im, MKR - 12 - 456, at_[1] - 48, *CARDS[hover], light)
        mouse(im, at_[0] + 40, at_[1] + 34)
    return im


def middle(b, kinds, ready, light='day', op='gun', hover=None, going=None):
    """layout 2: on the ten columns of the pack, straight above it"""
    im = b.copy()
    at_ = grid(im, 588, 609, 10, kinds, ready, light, op, hover, going, None if sum(map(len, kinds.values())) <= 30 else 3)
    if hover:
        card(im, 1350, at_[1] - 48, *CARDS[hover], light, 880)
        mouse(im, at_[0] + 40, at_[1] + 34)
    return im


# ---------------------------------------------------------------- the three games, as plain boxes drawn by me
def others():
    im = Image.new('RGB', (1080, 400), (24, 26, 29))
    d = ImageDraw.Draw(im)
    g, w, r_ = (74, 80, 88), (214, 222, 230), (120, 66, 60)
    f = lambda n: N.F(n)
    d.text((20, 14), 'Minecraft', font=f(26), fill=w)
    d.text((380, 14), 'Factorio', font=f(26), fill=w)
    d.text((740, 14), 'Subnautica', font=f(26), fill=w)
    for i in range(5):
        d.rectangle([20, 60 + i * 44, 52, 96 + i * 44], fill=w if i == 0 else g)
    d.rectangle([62, 60, 250, 84], outline=w)
    d.text((68, 60), 'search', font=f(18), fill=g)
    d.rectangle([258, 60, 330, 84], fill=g)
    for i in range(20):
        x, y = 62 + i % 5 * 54, 92 + i // 5 * 50
        d.rectangle([x, y, x + 48, y + 44], fill=g if i % 3 else r_)
    d.text((150, 300), '<  1 / 10  >', font=f(20), fill=w)
    for i in range(4):
        d.rectangle([380 + i * 78, 60, 450 + i * 78, 100], fill=w if i == 0 else g)
    for i in range(48):
        x, y = 380 + i % 10 * 31, 108 + i // 10 * 31
        d.rectangle([x, y, x + 28, y + 28], fill=g if i % 4 else (48, 51, 56))
    d.rectangle([520, 170, 690, 330], fill=(14, 15, 17), outline=w)
    for i, s in enumerate(('name', '4 gears', '2 plates', '1 wire')):
        d.text((530, 178 + i * 34), s, font=f(20), fill=(230, 110, 96) if i == 2 else w)
    for c, (x, n, on) in enumerate(((740, 4, 0), (830, 5, 2), (920, 5, 3))):
        for i in range(n):
            y = 60 + i * 50 + c * 14
            d.ellipse([x, y, x + 42, y + 42], fill=w if i == on else g)
        if c < 2:
            d.text((x + 56, 60 + on * 50 + c * 14 + 6), '>', font=f(24), fill=w)
    d.rectangle([972, 200, 1068, 330], fill=(14, 15, 17), outline=w)
    for i in range(3):
        d.text((980, 208 + i * 36), ('name', '2 x', '1 x')[i], font=f(20), fill=w)
    d.text((20, 352), 'tabs + search + pages', font=f(20), fill=w)
    d.text((380, 352), 'tabs + one grid + card', font=f(20), fill=w)
    d.text((740, 352), 'kind > kind > thing', font=f(20), fill=w)
    return im


def main():
    b, dk = base(), base('dark')
    nl, ne = NL, sum(map(len, EARLY.values()))
    print('late', nl, {k: len(v) for k, v in LATE.items()}, 'early', ne, 'pictures', sorted({a for v in LATE.values() for a, _ in v if not any(os.path.exists(f'{q}/{a}.png') for q in DIRS)}))
    R1, R1b = right(b, EARLY, E_READY, hover='mag1', going=.6), right(b, EARLY, E_READY, hover='a_pick')
    R2, R2n = right(b, LATE, READY, hover='heavy2'), right(dk, LATE, READY, 'dark', hover='rifle2')
    M1, M2 = middle(b, EARLY, E_READY, hover='a_pick'), middle(b, LATE, READY, hover='heavy2')
    k = list(LATE)
    six = [right(b, LATE, READY, op=q).crop((1458, 380, 1920, 900)) for q in k]
    tabs6 = Image.new('RGB', (1080, 826), (24, 26, 29))
    for i, q in enumerate(six):
        tabs6.paste(q.resize((354, 398), LS), (i % 3 * 363, i // 3 * 414))
    z = R1.crop((990, 480, 1920, 900)).resize((1080, 488), LS)
    z2 = R1b.crop((990, 370, 1920, 900)).resize((1080, 615), LS)
    z3 = R2.crop((990, 170, 1920, 900)).resize((1080, 848), LS)
    rows = [('Cons first', NO(), ['Not in the game today: this whole panel. The bench shows a plain text box there.', 'A picture has no name. He must point at it to read it.', 'Three versions of one gun look almost the same at 57 px. See the gun tab below.', 'More than half of a late tab is grey with a hatch. That is a busy picture.', f'{nl - ne} of the {nl} late things are my examples to fill the grid, not proposals for the game.']),
            ('What the three games do', others(), ['My own drawing of how each is built, not their screens.', 'Minecraft: a page holds 20, so 200 things are 10 pages. He types a name to find one.', 'Factorio: every thing always has the same place. He learns it with his hand. This is what I took.', 'Subnautica: three steps to one thing. Players called it cluttered already in 2017.']),
            ('My pick, layout 1: at the right edge. 10 things', full(R1), ['The place he said yes to. No tabs up to 18 things: that is my own rule. The card covers the end of the bench.', 'One click on the picture makes it. The picture itself fills for 3 s, so there is no button. Only the magazine has its 3 s from Systems.']),
            ('The card', z2, ['It comes when he points at a thing, and goes when he leaves it.', 'Name, what it does, and one row for each thing it needs: what he has / what it takes.', 'White line = this is what he lacks. The same as at the build ghost.']),
            (f'Layout 1 with {nl} things', full(R2), ['Six tabs, and nothing scrolls: 30 places in each tab. The fullest one has 29.', 'A white dot on a tab: something in there can be made now.']),
            ('The same, closer', z3, []),
            ('All six tabs', tabs6, ['gun, body, tools / camp, parts, machines.']),
            ('Layout 2: above the pack. 10 things', full(M1), ['The same ten columns as the pack and the bar, so his mouse moves less.', 'The card stands on the right.']),
            (f'Layout 2 with {nl} things', full(M2), ['Three rows of ten hold the same 30.', 'Against it: it covers the bench and the middle of the world, where a machine would come from.']),
            ('Dark night, layout 1', full(R2n), ['I darkened the day still by hand.'])]
    N.sheet('1_grid_and_card', 'The bench as pictures in tabs', 'Pictures only. The world is a real game still. The pack panel is not changed.', rows, [])
    mk = MOCK + [f'{nl - ne} of {nl} things are my examples.']
    label(R1, 24, 180, MOCK + ['10 things. The magazine is being made.']).save(OUT + '/2_right_10_1080p.png')
    label(R2, 24, 180, mk).save(OUT + '/3_right_late_1080p.png')
    label(M1, 24, 130, MOCK + ['10 things.']).save(OUT + '/4_middle_10_1080p.png')
    label(M2, 24, 130, mk).save(OUT + '/5_middle_late_1080p.png')
    label(R2n, 24, 180, mk + ['Darkened by hand.']).save(OUT + '/6_right_late_night_1080p.png')
    for nm, im in (('day', R2), ('night', R2n)):
        print(nm, 'names', con(im, (1080, 405, 1200, 440)))


if __name__ == '__main__':
    main()
