"""UI-MAP-3: a second picture on the map, how warm the ground is; and machines as dots that the arm lights. Pictures only.
   python ui_map_3.py   -> reports/ui/ui-map-3/
   Uses the tube of ui_map_2.py. Warmth: the game's own rule for a fire (Burn.HeatAt, BurnSettings) and reports/systems/cold_rules.py."""
import sys
import numpy as np
from PIL import Image
import ui_map_2 as M
from ui_map_2 import A, B, N, T, OR, PALE, WHITE, RED
sys.path.insert(0, N.ROOT + '/reports/systems')
import cold_rules as CR

OUT = N.ROOT + '/reports/ui/ui-map-3'
AMB = np.array(OR, float)
ICE = np.array((116, 140, 160), float)
GREY_M = 3.0                                              # metres of height in one grey of the picture: my guess

# ---------------------------------------------------------------- machines as dots
M.BITS['m0'] = ('.###.', '#####', '#####', '#####', '.###.')
M.BITS['m1'] = ('###', '###', '###')
M.BITS['m2'] = ('##', '##')
_f = M.BITS['fire']                                       # home on the warm picture: the warm ground itself, with the flame cut out of it
M.BITS['home'] = tuple(''.join('.' if np.hypot(a - 5.5, b - 5.5) > 6 or (2 <= a < 10 and 2 <= b - .5 < 9 and _f[a - 2][int(b - 2.5)] == '#') else '#' for b in range(12)) for a in range(12))
M.COL['home'] = OR
M.COL.update(m0=(255, 138, 116), m1=(250, 104, 84), m2=RED)
M.TRUST = M.TRUST + ('m0', 'm1', 'm2', 'home')


def dots(ms, t):
    """each machine with the size its age gives it: how far the arm has gone since it passed"""
    out = []
    for x, z in ms:
        age = (M.arm(t) - np.degrees(np.arctan2(x, z))) % 360
        out.append(('m0' if age < 60 else 'm1' if age < 170 else 'm2', x, z))
    return out


ONE = [(46, -30)]
LONE = (50, 27)                                           # the one of the close look
EIGHT = [(46, -30), (51, -27), (49, -36), (56, -33), (-22, 58), (-17, 61), (30, 52), (-36, -8)]
rnd = np.random.default_rng(11)
THIRTY = []
for cx, cz, n in ((44, -34, 9), (-20, 56, 8), (52, 28, 6), (-38, 4, 4), (12, -62, 3)):
    k = 0
    while k < n:
        p = (cx + rnd.normal(0, 7.5), cz + rnd.normal(0, 7.5))
        if np.hypot(*p) < 77 and all(np.hypot(p[0] - a, p[1] - b) > 3 for a, b in THIRTY):
            THIRTY.append(p)
            k += 1

# ---------------------------------------------------------------- warmth on the ground


def fire_heat(ex, no, f, wind):
    """Burn.HeatAt: 2.5 degrees at 1 m for each kW, at most 70; reach 2 x root of kW; more on the lee side. The wind carries 0.45 kW away for each m/s, and its push is full at 8 m/s (BurnSettings)"""
    fx, fz, kw = f
    kw = max(.3, kw - .45 * wind)
    d = np.hypot(ex - fx, no - fz)
    reach = 2 * np.sqrt(kw)
    fall = np.where(d <= 1, 1 + .4 * (1 - d), np.clip(1 - (d - 1) / (reach - 1), 0, 1) ** 2)
    side = ((ex - fx) * .8 + (no - fz) * -.6) / np.maximum(d, .01) * min(1, wind / 8)
    return min(70, 2.5 * kw) * fall * np.where(side > 0, 1 + .5 * side, 1 + .5 * side)


def felt(ex, no, air, wind, cloth, fires, lee=()):
    T.ground(9, 9, 1)
    h = T._h
    u, v = 123 + (ex + M.AT[0]) / 16, 131 - (no + M.AT[1]) / 16
    i, j = np.floor(u).astype(int), np.floor(v).astype(int)
    a, b = u - i, v - j
    z = ((h[j, i] * (1 - a) + h[j, i + 1] * a) * (1 - b) + (h[j + 1, i] * (1 - a) + h[j + 1, i + 1] * a) * b) * GREY_M
    z = z - z.min()                                       # the lowest ground in the glass = the low ground of the rule
    shelter = np.zeros_like(ex)
    for lx, lz, r in lee:
        shelter = np.maximum(shelter, np.clip(1.6 - np.hypot(ex - lx, no - lz) / r, 0, 1) * CR.HULL)
    w = wind * np.minimum(2, 1 + .0033 * z) * (1 - .85 * shelter) * 3.6
    t = air - .06 * z
    p = np.maximum(w, 4.8) ** .16
    f = np.where(w < 4.8, t, 13.12 + .6215 * t - 11.37 * p + .3965 * t * p) + cloth
    for q in fires:
        f = f + fire_heat(ex, no, q, wind)
    return f


def ground_heat(air, wind, cloth, fires, lee=(), rim=(), way='hatch'):
    """the second picture: amber warms him, plain ground holds, cold ground is hatched (or black)"""
    def f(x, y, r, ppm, gr, fresh, past, see):
        F = felt(x / ppm, -y / ppm, air, wind, cloth, fires, lee)
        k = (.45 + .55 * fresh)[..., None]
        d = np.hypot(x, y)
        fast = F < -3.2                                   # warmth is gone in under 5 minutes: 100 / (.104 x 3.2)
        slow = (F < -.75) & ~fast
        warm = F >= .75
        v = (gr * .80)[..., None] * np.array(PALE) * (~fast & ~warm)[..., None]
        v = np.maximum(v, ((~fast & ~warm & ~slow) * .16)[..., None] * np.array(PALE))
        a = np.round(x - y).astype(int)
        v = np.maximum(v, (slow & (a % 8 == 0))[..., None] * ICE * .6)
        if way == 'hatch':
            v = np.maximum(v, (fast & (a % 5 < 2))[..., None] * ICE * .62)
        st = np.clip(np.floor(F / 5) + 1, 1, 4) / 4       # four steps of amber
        v = np.maximum(v, (warm * (.34 + .66 * st))[..., None] * AMB)
        v = v * k * (d < see)[..., None]
        for deg, wide, s in rim:                          # heat farther away: only a side, at the rim
            o = np.abs((np.degrees(np.arctan2(x, -y)) - deg + 180) % 360 - 180)
            v = np.maximum(v, (np.clip(1.25 - o / wide, 0, 1) * np.clip((d - r + 9) / 5, 0, 1) * (d < r - 1) * s)[..., None] * AMB)
        return v
    return f


def turning(old, new, gone):
    """the arm paints the new picture over the old one: gone = degrees since the click"""
    def f(x, y, r, ppm, gr, fresh, past, see):
        o = (gr * (.13 + .62 * fresh) * (np.hypot(x, y) < see))[..., None] * np.array(PALE) if old is None else old(x, y, r, ppm, gr, fresh, past, see)
        return np.where((past < gone)[..., None], new(x, y, r, ppm, gr, fresh, past, see), o)
    return f


HOME = (13, 17)
FIRES = [(13, 17, 12), (-40, 40, 40)]                     # his fire, and a wreck that still burns
RIM = [(292, 13, .95), (200, 7, .6)]
CLOTH = CR.CLOTHES
MARK = [('fire', 13, 17), ('wreck', -40, 40), ('sled', -14, -20)]
WDAY = [('home', 13, 17), ('sled', -14, -20)]              # the burning wreck is only its warmth here
WNIGHT = [('fire', 13, 17), ('sled', -14, -20)]
DAYF = ground_heat(CR.DAY, CR.DAYWIND, CLOTH, FIRES, rim=RIM)
nair, nwind = CR.nair(1.2), .5                             # the evening before the wind comes
DEEP = (CR.nair(6), CR.nwind(6))
LEE = [(-40, 40, 7), (12, 18, 5)]


def shot(l, t, under=None, ms=(), marks=MARK, **k):
    M.UNDER[0] = under
    try:
        return M.shot(l, t, marks=list(marks) + dots(ms, t), **k)
    finally:
        M.UNDER[0] = None


cut = M.cut


def near(im, x, z, w=230):
    """a close look at a place on the ground"""
    p = M.R / 80
    X, Y = M.X0 + x * p, M.Y0 - z * p
    return im.crop((int(X - w / 2), int(Y - w / 2), int(X + w / 2), int(Y + w / 2))).resize((500, 500), Image.NEAREST)


def main():
    T_ = 2.9
    day = shot('day', T_, DAYF, ONE, WDAY)
    old = shot('day', T_, None, ONE)
    ng = shot('dark', T_, ground_heat(*DEEP, CLOTH, FIRES, LEE, RIM), ONE, WNIGHT)
    nb = shot('dark', T_, ground_heat(*DEEP, CLOTH, FIRES, LEE, RIM, way='black'), ONE, WNIGHT)
    turn = [shot('day', t, turning(None, DAYF, g), ONE)[0] for t, g in ((.5, 45), (1.8, 162), (3.4, 306))]
    # one machine after the arm: age 5, 100, 200, 350 degrees
    b0 = np.degrees(np.arctan2(*LONE)) % 360
    tt = np.arange(0, 4, .01)
    ages = np.array([(M.arm(q) - b0) % 360 for q in tt])
    ts = [float(tt[np.argmin(np.abs(ages - a))]) for a in (4, 90, 180, 330)]
    pulse = [near(shot('dark', q, None, [LONE])[0], *LONE) for q in ts]
    counts = [shot('dark', T_, None, ms) for ms in (ONE, EIGHT, THIRTY)]
    old_mark = M.shot('dark', T_, marks=MARK + [('raider', *q) for q in THIRTY])[0]
    both = shot('dark', T_, ground_heat(*DEEP, CLOTH, FIRES, LEE, RIM), THIRTY, WNIGHT)
    N.OUT = OUT
    big = lambda im: im.resize((N.W, N.W), Image.LANCZOS)
    M.UNDER[0], M.MARKS[0] = ground_heat(*DEEP, CLOTH, FIRES, LEE, RIM), WNIGHT + dots(EIGHT, 1.45)
    scr = M.full('dark', states=['wet', 'fed'], v=-22, wind=(-90, 3, 1))
    M.UNDER[0] = M.MARKS[0] = None
    N.OUT = OUT
    TRY = 'A proposal, not decided. The tube is the approved one. Stills only: nothing was seen moving in the game.'
    N.sheet('1_warmth', 'The map shows how warm the ground is', TRY, [
        ('Cons first', B.NO(), ['Not in the game today: the whole map, this picture, and the click that turns it over.', 'On a calm day the low ground is all the same. The picture tells him little then.', 'A fire keeps him warm to about 6 m by day, and 1.5 m at most in the deep night wind. On this map that is a small spot.', 'He must turn the map over and lose the plain ground for a while.', 'It is one more thing to learn.']),
        ('Two pictures on one tube', A.row([cut(old[0]), cut(day[0])], ['the ground, as approved', 'how warm it is, by day']), ['Left click turns it over, with the map open. My pick, not tested.', 'Him, his home, machines and north stay in both.']),
        ('By day', big(cut(day[0])), ['His fire: the warm ground itself is the sign, with the flame cut out of it. It keeps him warm to about 6 m from the fire.', 'North west: a wreck that still burns. It warms farther than his fire.', 'Plain ground: he can stay 20 minutes and more. Thin lines: the hill in the south, slowly colder.', 'Amber at the rim: something warm, farther than 80 m. Only the side, not how far and not what.']),
        ('Deep in the night, with wind', big(cut(ng[0])), ['Hatch: his warmth is gone in under 5 minutes. The same idea as "you cannot build this".', 'Warm places shrink in the wind. His fire warms less ground than the flame sign, so the sign comes back.', 'He sees where he has to be, and that the way there is cold.']),
        ('He clicks, and the arm paints it', A.row([cut(i) for i in turn], ['0.5 s', '1.8 s', '3.4 s']), ['The new picture comes with the arm, over the old one. It takes one turn, 4 s.', 'That is slow on purpose, like the rest of this old tube.']),
        ('Cold ground: hatch or black?', A.row([cut(ng[0]), cut(nb[0])], ['A  hatch, my pick', 'B  black']), ['B is calmer and darker. But black also means "too far to hear", and the dead corner is black.']),
    ], [])
    N.sheet('2_machines', 'Machines as dots', TRY, [
        ('Cons first', B.NO(), ['Not in the game today: the map, its arm and the dots.', 'A dot is where the machine WAS when the arm passed. That is up to 4 s old.', 'He no longer sees what kind of machine it is. The approved red sign had a shape, but only one.', 'Dots closer than 4 to 6 m run together. He sees "many", not a number.']),
        ('One machine, after the arm has passed', A.row(pulse, ['just passed', 'after 1 s', 'after 2 s', 'before the next']), ['It flashes, then shrinks until the arm comes back.', 'It never goes out. A machine that is heard must always be on the map (decided with UI-MAP-2).', 'So it fades in size more than in light: a small full red dot still reads.']),
        ('One, and eight', A.row([cut(counts[0][0]), cut(counts[1][0])], ['1', '8']), ['A group of four in the south east, two in the north, two alone.']),
        ('Thirty', big(cut(counts[2][0])), ['He sees five groups, and where the gap is.']),
        ('Thirty with the old red sign', A.row([cut(old_mark), cut(counts[2][0])], ['the sign of UI-MAP-2', 'dots']), ['The sign has 7 dots each way. Thirty of them hide the ground.']),
        ('Thirty on the warm picture', A.row([cut(both[0])], ['']), ['Red stays red on the hatch.']),
        ('The whole screen', scr.resize((N.W, round(N.W * 9 / 16)), Image.LANCZOS), ['Night, eight machines. The world is a real game still, he is pasted in.']),
    ], [])
    from PIL import ImageDraw
    d = ImageDraw.Draw(scr)
    d.rectangle((14, 176, 452, 312), fill=(24, 26, 32))
    for i, q in enumerate(('MOCK-UP, not a game screen.', 'World: a real game still, he is pasted in.', 'Every mark on the map is placed by me.', 'Not in the game: the map, the warm picture,', 'the dots, and the left click for it.')):
        d.text((24, 182 + 25 * i), q, font=N.F(20), fill=(236, 236, 236))
    scr.save(OUT + '/3_whole_screen_1080p.png')
    for n, (im, s) in dict(day=day, night=ng, one=counts[0], eight=counts[1], thirty=counts[2], both=both).items():
        print(n, {k: round(float(v), 1) for k, v in M.reads(im, s).items()})
    g = {}
    for l, _ in M.LIGHTS:
        for t in M.TIMES:
            for u in (None, ground_heat(*DEEP, CLOTH, FIRES, LEE, RIM)):
                im, s = shot(l, t, u, ONE)
                for k, v in M.reads(im, s).items():
                    k = 'machine' if k[0] == 'm' else k
                    g[l, k, u is None] = min(g.get((l, k, u is None), 99), v)
    for k in sorted(g):
        print(k, round(float(g[k]), 1))


if __name__ == '__main__':
    main()
