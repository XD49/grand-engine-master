"""UI-MAP-3, second version: warmth as a thermal camera over the whole ground, machines as dots the arm lights. Pictures only.
   python ui_map_4.py   -> reports/ui/ui-map-3/4_* 5_* 6_*
   Uses the tube of ui_map_2.py, the warmth rule of ui_map_3.py and the fine lines of ui_radar_1.py."""
import ui_map_3 as W3
M = W3.M
BACK = M.BACK
import ui_radar_1 as RD
from ui_scene_1 import *
from ui_scene_1 import full, label, strip
M, T = W3.M, W3.M.T
OUT_ = out('ui-map-3')
L.back = BACK
#        share of the way from the coldest ground here to "it warms him", colour. No red: red is a machine. No white: that is the Watcher
COLD = [(0, (18, 14, 58)), (.3, (24, 42, 112)), (.6, (28, 88, 136)), (.85, (58, 132, 140)), (1, (112, 142, 118))]
HOTS = [(0, (150, 92, 30)), (.25, (206, 126, 34)), (.6, (244, 176, 52)), (1, (255, 226, 130))]
DAY = dict(air=W3.CR.DAY, wind=W3.CR.DAYWIND, fires=W3.FIRES, lee=())
NIGHT = dict(air=W3.DEEP[0], wind=W3.DEEP[1], fires=W3.FIRES, lee=W3.LEE)
WHO = {'day': DAY, 'dark': NIGHT}


def ramp(t, tab):
    a, c = zip(*tab)
    return np.stack([np.interp(t, a, [q[i] for q in c]) for i in range(3)], -1).astype(float)


def heat(F, inside):
    """colour of every spot. Amber starts where the ground warms him. The blues stretch over the ground on the glass, like the gain of a thermal camera: they say colder or warmer than the rest, not how cold"""
    g = F[inside & (F < .75)]
    lo, hi = np.percentile(g, 2), np.percentile(g, 93)              # the open ground gets most of the blues, or a whole hill is one colour
    c = ramp(np.interp(F, [lo, hi, max(hi + .3, .75)], [0, .82, 1]), COLD)
    c = c * np.interp(np.median(g), [-26, 0], [.66, 1])             # a deep night is darker all over
    h = ramp((F - .75) / 22, HOTS)
    return np.where((F >= .75)[..., None], h, c)


def felt(x, y, ppm, w):
    return W3.felt(x / ppm, -y / ppm, w['air'], w['wind'], W3.CLOTH, w['fires'], w['lee'])


def rims(v, x, y, d, r, k):
    for deg, wide, s in W3.RIM:
        o = np.abs((np.degrees(np.arctan2(x, -y)) - deg + 180) % 360 - 180)
        a = (np.clip(1.25 - o / wide, 0, 1) * np.clip((d - r + 9 * k) / (5 * k), 0, 1) * (d < r - 1) * s)[..., None]
        v = v * (1 - a) + a * np.array(HOTS[2][1], float)
    return v


def under(w, gain=.74):
    def f(x, y, r, ppm, gr, fresh, past, see):
        d = np.hypot(x, y)
        v = heat(felt(x, y, ppm, w), d < see) * gain
        v = v * (1 - .34 * gr[..., None])                             # height lines are cut into it, darker
        v = v * (.80 + .20 * fresh)[..., None] * (d < see)[..., None]  # the arm only refreshes it: brightness must not lie about warmth
        return rims(v, x, y, d, r, 1)
    return f


def tube(l, t, ms, marks):
    return W3.shot(l, t, under(WHO[l]), ms, marks)


def fine(l, t, ms, im=None, y0=None, home=(13, 17)):
    """the same in the fine lines of look 1"""
    im = L.back(l).copy() if im is None else im
    r, X, Y = 376, 960, y0 or M.Y0
    n = 2 * r + 1
    c, m = r, r / 80
    y, x = np.mgrid[0:n, 0:n] - float(c)
    d = np.hypot(x, y)
    F = felt(x, y, m, WHO[l])
    a = heat(F, d < r)
    a = a * np.where(F >= .75, .74, .56)[..., None]
    g = T.ground(n, n, m, M.AT[0], M.AT[1], 2.6)
    a = a * (1 - .30 * g[..., None])
    s = M.arm(t)
    past = (s - np.degrees(np.arctan2(x, -y))) % 360
    a = a * (.84 + .26 * np.exp(-past / 40))[..., None]
    a = rims(a, x, y, d, r, 4)
    p = RD.Pen(n, n)
    for q in (20, 40, 60):
        p.arc(c, c, q * m, 0, 360, RD.ICE, 1.3)
    for q in range(0, 360, 5):
        b, k = np.radians(q), 14 if q % 30 == 0 else 7
        p.line([(c + (r - 8) * np.sin(b), c - (r - 8) * np.cos(b)), (c + (r - 8 - k) * np.sin(b), c - (r - 8 - k) * np.cos(b))], RD.ICE, 1.3)
    b = np.radians(s)
    p.line([(c + 30 * np.sin(b), c - 30 * np.cos(b)), (c + 78 * m * np.sin(b), c - 78 * m * np.cos(b))], RD.ICE, 2.2)
    q = p.done()
    a = a * (1 - q.max(-1, keepdims=True) / 255 * .55) + q * .55
    p, dark = RD.Pen(n, n), np.zeros((n, n))

    def hush(u, v, w):
        dark[:] = np.maximum(dark, np.clip((w - np.hypot(x + c - u, y + c - v)) / 3, 0, 1))
    for q in (20, 40, 60):
        z = np.radians(236)
        p.text(c + q * m * np.sin(z), c - q * m * np.cos(z), f'{q} m' if q == 60 else str(q), RD.ICE, 20, 'mm')
    p.text(c, 34, 'N', RD.ICE, 34, 'mm')
    near_ = min(ms, key=lambda q: np.hypot(*q))
    for k, (u, v) in zip(W3.dots(ms, t), ms):
        z = {'m0': 9, 'm1': 6.5, 'm2': 5}[k[0]]
        X_, Y_ = c + u * m, c - v * m
        hush(X_, Y_, z + 6)
        p.dot(X_, Y_, z, M.COL[k[0]])
        if (u, v) == near_:
            hush(X_, Y_, 24)
            RD.corners(p, X_, Y_, 19, RD.HOT, 1.8)
            p.line([(X_ - 19, Y_ - 12), (X_ - 36, Y_ - 26), (X_ - 42, Y_ - 26)], RD.HOT, 1.6)
            p.text(X_ - 46, Y_ - 26, f'{np.hypot(u, v):.0f} m', RD.HOT, 24, 'rm')
    if home:                                                          # his home always reads: a dark flame cut in the amber, or an amber flame when the warm spot is small
        b = np.array([[q == '#' for q in w] for w in M.BITS['fire']], 'uint8') * 255
        b = np.asarray(Image.fromarray(b).resize((21, 24), LS), float) / 255
        i, j = int(c - home[1] * m - 12), int(c + home[0] * m - 10)
        big = 2 * np.sqrt(max(.3, 12 - .45 * WHO[l]['wind'])) * m > 26 and l == 'day'
        hush(j + 10, i + 12, 0 if big else 21)
        fl = np.zeros((n, n))
        fl[i:i + 24, j:j + 21] = b
    hush(c, c, 24)
    RD.mark(p, 'him', c, c, 14)
    q = p.done()
    a = a * (1 - .82 * dark[..., None])
    a = np.where(((q.max(-1) > 24) | p.clear)[..., None], q, a)
    if home:
        a = a * (1 - fl[..., None]) + fl[..., None] * (np.array([20, 14, 10.]) if big else np.array(AMBER, float) * 1.1)
    a[d > r - 2] = 0
    RD.lay_(im, RD.glass(n, n, np.clip(r + 2 - d, 0, 1), l, a, int(t * 100)), X - r, Y - r)
    RD.wear(im, X - r, Y - r, 2 * r, 2 * r, l, True, d)
    M.C.W8[0] = ''
    M.C.whole(im, 'map_ring', X - T.RR, Y - T.RR, l)
    return im


def scale():
    """what the colours mean"""
    im = Image.new('RGB', (1080, 118), (18, 20, 24))
    d = ImageDraw.Draw(im)
    for i in range(1000):
        c = ramp(np.array(i / 640), COLD) if i < 640 else ramp(np.array((i - 640) / 360), HOTS)
        d.line([40 + i, 12, 40 + i, 58], fill=tuple(int(v) for v in c))
    f = N.F(24)
    d.text((40, 74), 'the coldest ground here', font=f, fill=(200, 206, 212))
    d.text((672, 74), 'warmest open ground', font=f, fill=(200, 206, 212), anchor='ra')
    d.text((1040, 74), 'warms him', font=f, fill=(200, 206, 212), anchor='ra')
    d.line([680, 4, 680, 66], fill=(236, 238, 242), width=3)
    return im


if __name__ == '__main__':
    big = lambda im: im.resize((N.W, N.W), LS)
    D, K = tube('day', 2.9, W3.EIGHT, W3.WDAY), tube('dark', 2.9, W3.EIGHT, W3.WNIGHT)
    old = W3.shot('day', 2.9, W3.DAYF, W3.EIGHT, W3.WDAY)[0]
    f1, f2 = fine('day', 2.9, W3.EIGHT), fine('dark', 2.9, W3.EIGHT)
    for n, (im, s) in (('tube day', D), ('tube night', K)):
        print(n, {k: round(float(v), 1) for k, v in M.reads(im, s).items()})
    for l, w in WHO.items():
        y, x = np.mgrid[-80:81, -80:81] * 1.0
        F = felt(x, y, 1, w)[np.hypot(x, y) < 80]
        print(l, 'felt: coldest', round(float(F.min()), 1), 'middle', round(float(np.median(F)), 1), 'warms him on', round(float((F >= .75).mean() * 100), 1), '% of the glass')
    worst = 99
    for l in ('day', 'dark'):
        for t in M.TIMES:
            im, s = tube(l, t, W3.EIGHT, W3.WDAY if l == 'day' else W3.WNIGHT)
            worst = min([worst] + [float(v) for k, v in M.reads(im, s).items() if k[0] == 'm'])
    print('weakest machine dot, six moments, day and night', round(worst, 1))
    im, q = tube('day', 2.9, [(-40, 40), (-46, 36)], W3.WDAY)
    print('a machine on the warmest ground', {k: round(float(v), 1) for k, v in M.reads(im, q).items() if k[0] == 'm'})
    TRY = 'Version 2. Mock-up, not the game. The world is a real game still, he is pasted in. The tube is the approved one. Every mark is placed by me.'
    N.sheet('4_thermal', 'Warmth like a thermal camera', TRY, [
        ('Weak points first', M.B.NO(), ['The blues only compare. Dark blue is colder than the rest of this ground. It does not say how cold.', 'So the old hatch is gone, and with it "here you last under 5 minutes". The number at the top of the screen tells him how cold it is where he stands.', 'By day the open ground differs by about 1 degree here, at night by 2.3. I stretched the colours, as a real thermal camera does, or it would all be one blue.', 'Colour everywhere leaves less rest for the eye. The height lines and the wreck are fainter.', 'Not in the game today: the map, this picture and the click that opens it.']),
        ('By day', big(M.cut(D[0])), ['Yellow and amber: it warms him. Green-blue: low ground, a little warmer. Dark blue: the hill in the south, high and windy.', 'North west: a wreck that still burns. At the rim: something warm far away, only the side.', 'Red dots: machines. The arm lights them as it passes. They shrink, but stay.']),
        ('What the colours say', scale(), ['Amber always means the same: this ground warms him. Red stays only for machines.']),
        ('Deep in the night, with wind', big(M.cut(K[0])), ['Everything is darker, and the warm spots shrink. His fire warms less ground than its sign, so the flame sign comes back.']),
        ('Before and now', strip([M.cut(old).resize((536, 536), LS), M.cut(D[0]).resize((536, 536), LS)], ['version 1, marks', 'version 2, thermal'], 8), ['Hills now show as colour. In version 1 they were thin lines.']),
        ('The same in look 1 of the radar study', big(M.cut(f1)), ['Fine lines, the same colours, the same dots. The nearest machine has a box and a number.', 'The thermal picture is clearer here. On the old tube the dots and the dead side eat some of it.']),
        ('', big(M.cut(f2)), ['At night.'])], [])
