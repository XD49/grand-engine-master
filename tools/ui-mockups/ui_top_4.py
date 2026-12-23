"""UI-TOP-4: the ring, the wanted line at 8 px and the eight signs on four real game stills, and the line made stronger by day. Pictures only.
   python ui_top_4.py [compare screens sheets check]   -> reports/ui/ui-top-4/
   Built on ui_top_3, which is called and not changed. The 4K crops are drawn again at twice the size (Art's and my @2x metal), not blown up. Only the world in them is blown up."""
import os
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from scipy import ndimage as ND
import ui_top_3 as V
from ui_top_3 import P, O, U, F, L, T, WN, N, A3, WHITE, SC, PW, LS, CX, CY, RED, ALL, clip, nine, strip, shape, glow, field, spokes, HR, EIGHT, BAD, GOOD, BIG, Q, FROM, SPAN

OUT = os.path.join(N.ROOT, 'reports/ui/ui-top-4')
os.makedirs(OUT, exist_ok=True)
N.OUT = O.OUT = P.OUT = V.OUT = OUT
SEEN = {'fog': .60, 'white': .60, 'dark': .72, 'hearth': .72}        # how far the world dims while its light is on him, as in UI-TOP-3
# scene: still, metal light, name, feels-like, wind, dim words
ST = {'fog': ('seed7_cw3_crash_fog_land', 'day', 'White day with fog', -8, (40, 1, 1)),
      'white': ('seed1_cw3_820m_blizzard_land', 'bliz', 'White-out blizzard', -34, (60, 4, 1)),
      'dark': ('seed1_cw4_night_beam_wide_bright', 'dark', 'Dark night', -18, (180, 3, 1)),
      'hearth': ('seed2_cw3_crash_night_land', 'fire', 'Night by the fire', -10, (-90, 1, 0))}
SC.update({k: v[1] for k, v in ST.items()})
_w = {}


def still(s):
    """the game still without its test words, at 1280 x 720. The words are filled from the pixels around them"""
    if s not in _w:
        a = np.asarray(Image.open(f'{OUT}/_stills/{ST[s][0]}.png').convert('RGB'), float)
        g = a.mean(-1)
        bg = ND.median_filter(g, 23)
        m = np.zeros(g.shape, bool)
        for x0, y0, x1, y1 in ((330, 0, 1050, 104), (1160, 0, 1280, 40), (0, 596, 400, 720)):
            m[y0:y1, x0:x1] = np.abs(g - bg)[y0:y1, x0:x1] > 4
        m = ND.binary_dilation(m, iterations=3)
        if s == 'white':                                                      # the Watcher's real beam crosses the words: leave it as it is
            yy, xx = np.mgrid[0:720, 0:1280]
            m &= ~((np.abs(xx - 526 - .35 * yy) < 34) & (yy < 110))
        i = ND.distance_transform_edt(m, return_distances=False, return_indices=True)
        b = a[tuple(i)]
        q = np.stack([ND.gaussian_filter(b[..., c], 2.2) for c in range(3)], -1)
        soft = ND.gaussian_filter(m.astype(float), .8)[..., None]
        _w[s] = Image.fromarray((a * (1 - soft) + q * soft).clip(0, 255).astype('uint8'))
    return _w[s]


def world(s, k):
    if k == 1:
        return still(s).resize((1920, 1080), LS)
    return still(s).crop((320, 0, 960, 360)).resize((1920, 1080), LS)          # the middle of the top edge of a 3840 x 2160 screen


# ---------------------------------------------------------------- the halo. MODE: old = UI-TOP-3, shade = my pick, steel = the other way
MODE = ['shade']


def under(d, n, k):
    """a dark, uneven shade that holds the line: nearly solid next to it, then gone"""
    e = d + (n - .5) * 5
    return clip(1.15 - np.maximum(e - 2.5, 0) / 6.5) ** 1.5


def halo(im, wd, sees, k=1):
    w, h = 900 * k, 560 * k
    X, Y = 960 - 450 * k, 0
    x, y = field(w, h, 450 * k, CY * k)
    x, y = x / k, y / k
    r, an = np.hypot(x, y), np.abs(np.degrees(np.arctan2(x, y)))
    n1, n2 = WN.cloud(w, h, 16 * k, 12), WN.cloud(w, h, 7 * k, 31)
    half = 4
    end = 12 + 118 * wd
    on = clip((end - an) * k / 2.5)
    d = np.maximum(np.abs(r - HR) - half, 0)
    line = clip((half - np.abs(r - HR)) * k + .5) * on * (.92 + .12 * n1)
    past = np.maximum(an - end, 0) * np.pi / 180 * HR                         # px past the end of the line
    if sees:                                                                  # its light in the sky: rays from outside the line
        s = spokes(np.arctan2(y, x), 7)
        out = clip((r - HR - half) / 3)
        g = np.exp(-np.maximum(r - 60, 0) / (4 + 5 * wd)) * .40
        g += out * np.exp(-np.maximum(r - HR, 0) / (6 + 125 * wd * s ** 2)) * .50 * wd ** .5
        fade = clip((450 - np.abs(x)) / 260) * clip((500 - y) / 200)
        glow(im, X, Y, np.where(r > HR + half, g * fade, g))
    if MODE[0] == 'steel':                                                    # a worn steel gutter the line lies in
        t = steel(w, h, k)
        dd = np.abs(r - HR)
        m = clip((9.5 - dd) * k + .5) * clip((133 - an) * k)
        rim = clip(1 - np.abs(dd - 8.2) / 1.3)
        c = t * (.55 + .5 * rim * (.6 + .8 * n2))[..., None] * np.where(dd < 6.6, .42, 1)[..., None]
        L.put(im, X, Y, c * np.array(F.DIMM[LIGHT[0]]), m)
    else:
        u = under(np.hypot(d, past), n2, k) * clip(1.4 - past / 9)
        L.put(im, X, Y, np.zeros((h, w, 3)) + (38, 41, 46), clip(u) * .72 * (.86 + .14 * n1))
    L.put(im, X, Y, np.zeros((h, w, 3)) + ((246, 250, 255) if sees else (232, 237, 242)), clip(line))
    if sees:                                                                  # a breath of light on the shade, so the line still looks lit
        glow(im, X, Y, np.exp(-d / 2.2) * on * .16)


LIGHT = ['day']


def steel(w, h, k):
    t = O.steeltex(300, 160, 4)
    t = np.asarray(Image.fromarray(t.clip(0, 255).astype('uint8')).resize((300 * k, 160 * k), LS), float)
    return np.tile(t, (h // t.shape[0] + 1, w // t.shape[1] + 1, 1))[:h, :w]


# ---------------------------------------------------------------- the same metal and marks at twice the size
_s = {}


def art(n):
    if n not in _s:
        p = A3.path(n).replace('.png', '@2x.png')
        a = np.asarray(Image.open(p).convert('RGBA'), float)
        q = A3.PAD[n] * 2
        _s[n] = np.dstack([a[..., :3], a[..., 3] / 255])[q:-q, q:-q]
    return _s[n]


def piece2(im, n, light, j=1.0):
    a = np.asarray(Image.open(f'{P.HERE}/top_v01/png/{n}@2x.png').convert('RGBA'), float)
    L.put(im, 960 - 72 * 2 - 48, -48, clip(a[..., :3] * np.array(F.DIMM[light]) * j / 255) * 255, a[..., 3] / 255)


def ring2(im, v, w, light):
    piece2(im, 'ring', light)
    piece2(im, 'mark_%d_%d_%d' % w, light, 1.18 if light == 'dark' else 1)
    piece2(im, 'glass_ring', light)
    s, col = P.say(v), P.AMBER if v > 0 else WHITE
    from PIL import ImageFont
    f = ImageFont.truetype(U.S.B612, 54 * 4)
    m = Image.new('L', (200 * 4, 100 * 4))
    ImageDraw.Draw(m).text((400, 200), s, font=f, fill=255, anchor='mm')
    m = np.asarray(m.resize((200, 100), LS), float) / 255
    one, x, y = np.ones((100, 200, 3)), 962 - 100, 122 - 50
    L.put(im, x, y, one * np.array([7, 11, 14]), clip(L.blur(m, 3.2) * 2.2) * .85)
    c = np.array(col, float) * T.SMALLM[light]
    L.put(im, x, y, one * c, L.blur(m, 5) * .22)
    L.put(im, x, y, one * c, m)


def sign2(im, q, x, y, s, light, seed=0):
    """V.sign at twice the size. x, y, s in 1080p px"""
    n, m, col, sec, bad, _ = ALL[q]
    X, Y, S = 960 + (x - 960) * 2, y * 2, s * 2
    p = nine(art(('tile_a', 'tile_b', 'tile_c')[seed % 3]), S, S, 2 * max(8, s // 4))
    L.put(im, X, Y, p[..., :3] * np.array(F.DIMM[light]), p[..., 3])
    rim = 2 * max(4, round(s * .11))
    px = 2 * round(s * .64)
    dy = 2 if sec else 4 if bad else 2
    pad = 28
    g = np.pad(np.asarray(shape(m, px, S, S, (S - px) / 2, (S - px) / 2 + dy), float) / 255, pad)
    one = np.ones(g.shape + (3,))
    L.put(im, X - pad, Y - pad, one * np.array([16, 17, 20]), clip(L.blur(g, 5.2) * 4.2) * .93)
    wear = clip((WN.cloud(g.shape[1], g.shape[0], 9, 60 + seed, 3) - .16) * 7) * .75 + .25
    L.put(im, X - pad, Y - pad, one * np.array(col, float) * T.SMALLM[light] * (.86 + .14 * WN.cloud(g.shape[1], g.shape[0], 26, seed)[..., None]), g * wear)
    if bad:
        w, h = S - 2 * rim, 2 * max(6, s // 5)
        yy, xx = np.mgrid[0:h, 0:w] / 2
        b = np.maximum(clip(3.2 - yy), clip(6.5 - np.abs(xx - (w / 2 - 1) / 2) - yy) * (yy < 6.5)) if bad == 2 else clip(2.2 - yy)
        L.put(im, X + rim, Y + rim, np.zeros((h, w, 3)) + np.array(RED if bad == 2 else (206, 214, 220)) * T.SMALLM[light], b * .95 * clip((WN.cloud(w, h, 8, 60 + seed, 2) - .12) * 9))
    if sec:
        w = S - 2 * rim
        L.put(im, X + rim, Y + S - rim - 8, np.zeros((8, w, 3)) + 8, np.full((8, w), .85))
        c = np.zeros((4, w, 3)) + np.array((244, 176, 96) if not bad else (222, 230, 238)) * T.SMALLM[light]
        L.put(im, X + rim, Y + S - rim - 6, c, np.broadcast_to(clip(w * min(1, sec / SPAN[q]) - np.arange(w)), (4, w)))


def rail2(im, x0, x1, light):
    p = nine(art('tile_b'), (x1 - x0) * 2, 36, 14)
    L.put(im, 960 + (x0 - 960) * 2, -18, p[..., :3] * np.array(F.DIMM[light]), p[..., 3])


def signs2(im, names, light):
    """the places are layout C's own: V.lc is run on an empty picture and tells where everything goes"""
    a, b, c = V.sign, V.lay, []
    V.sign = lambda i, q, x, y, s, l, lit=0, seed=0, **k: c.append(lambda: sign2(im, q, x, y, s, light, seed))
    V.lay = lambda i, p, x, y, l, k=1.0: c.append(lambda: rail2(im, x, x + p.shape[1], light))
    try:
        V.lc(im, names, light)
    finally:
        V.sign, V.lay = a, b
    for f in c:
        f()


# ---------------------------------------------------------------- a screen
def put(s, st, names=EIGHT, k=1):
    """st = (how much he is wanted, does it see him now) or None"""
    LIGHT[0] = light = SC[s]
    v, w = ST[s][3:]

    def behind(*a, **q):
        im = world(s, k)
        if st and st[1]:
            d = SEEN[s]
            im = Image.fromarray((np.asarray(im, float) * np.array([d, d * 1.01, d * 1.03])).clip(0, 255).astype('uint8'))
        if st:
            halo(im, *st, k) if MODE[0] != 'old' else V.halo(im, st[0], st[1], 0, 0)
        return im
    if k == 2:
        im = behind()
        signs2(im, names, light)
        ring2(im, v, w, light)
        return im
    old = L.back
    L.back = behind
    try:
        im = U.screen(light, 'aim', .45, 0, n=32, spare=3, wait=None, inj=2, ts=[])       # frostbite = no warmth left
    finally:
        L.back = old
    V.lc(im, names, light)
    P.weather(im, 'A', v, w, light)
    return im


LV = [('hides, 35', (.35, 0)), ('seen, 35', (.35, 1)), ('seen, 60', (.60, 1)), ('seen, 100', (1.0, 1))]


def label(im, s, k, st):
    im = im.copy()
    d = ImageDraw.Draw(im, 'RGBA')
    x, y = (1225 if s == 'hearth' else 24, 200) if k == 1 else (1090 if s == 'dark' else 24, 750)
    lv = f'wanted {round(st[0] * 100)}, ' + ('its light is on him' if st[1] else 'he hides')
    m = [f'MOCK-UP, not a game screen.', f'{ST[s][2]}: {lv}.', 'All eight states at once are forced, to show them.',
         f'World: a real game still from 19 to 20 Dec,', f'1280 x 720, blown up {"1.5" if k == 1 else "3"} times. Its test words are painted out.']
    m += ['Drawn by me: the ring, the line, the signs' + (', the rays, the dimmed world.' if st[1] else '.')]
    m += ['The middle of the top edge of a 3840 x 2160 screen, pixel for pixel.', 'The interface is drawn at this size.'] if k == 2 else []
    m += ['No flakes: the still has none.'] if s == 'white' else []
    m += ['MISSING: no light falls round him. In the game it would.'] if st[1] else []
    m = '\n'.join(m)
    f = N.F(20 if k == 1 else 26)
    b = d.multiline_textbbox((x, y), m, font=f, spacing=6)
    d.rectangle([b[0] - 10, b[1] - 8, b[2] + 10, b[3] + 8], fill=(14, 15, 18, 215))
    d.multiline_text((x, y), m, font=f, fill=(226, 230, 234), spacing=6)
    return im


def compare():
    bad = lambda s: strip([put(s, a).crop((CX - 133, 0, CX + 133, 190)) for _, a in LV], [a[0] for a in LV], 5)
    rows = [('Cons first', U.B.NO(), ['The dark shade makes the line about 8 px wider on each side.', 'The line glows less than before. A little of the light is lost so that the line stays sharp.', 'On a white day the mark is now white and dark at once, so it pulls the look more than before.'])]
    for s in ('fog', 'white'):
        for m, t, ls in (('old', 'before', []), ('shade', '1  dark shade   (my pick)', ['A dark, uneven shade on both sides of the line, like soot. No new shape in the sky.']), ('steel', '2  steel gutter', ['The line lies in it. Also strong enough. But it is a second dial around the first one, and it covers the most sky.'])):
            MODE[0] = m
            rows.append((f'{ST[s][2]}: {t}', bad(s), ls))
    MODE[0] = 'shade'
    N.sheet('5_the_line_by_day', 'The wanted line by day: before and after', 'Pictures only, true size. The world is real game stills. The ring, the line, the rays and the signs are drawn by me.', rows, [])


def screens():
    for i, s in enumerate(ST):
        st = (.60, 1) if s in ('fog', 'hearth') else (.35, 0)
        label(put(s, st), s, 1, st).save(f'{OUT}/{i + 1}_{s}_1080p.png')
        label(put(s, st, k=2), s, 2, st).save(f'{OUT}/{i + 1}_{s}_4k_crop.png')


def states():
    """every level on every background, true size"""
    rows = [(ST[s][2], strip([put(s, a).crop((CX - 133, 0, CX + 133, 190)) for _, a in LV], [a[0] for a in LV], 5), []) for s in ST]
    for s in ST:
        rows.append((ST[s][2] + ': the eight signs', put(s, None).crop((420, 0, 1500, 130)), []))
    N.sheet('6_all_levels', 'The line at all levels, and the eight signs', 'Pictures only, true size. All eight at once will be very rare. Left to right: load, oiled, wet, frostbite, burning | fire, shelter, fed.', rows, [])


def check():
    con = lambda a, b: (max(a, b) + .05) / (min(a, b) + .05)
    for m in ('old', 'shade', 'steel'):
        MODE[0] = m
        for s in ST:
            o = []
            for nm, a in LV:
                im = put(s, a)
                x, y = field(320, 200, 160, CY)
                r, an = np.hypot(x, y), np.degrees(np.arctan2(x, y))
                g = L.lum(np.asarray(im.crop((CX - 160, 0, CX + 160, 200)), float))
                w = []
                for c in range(-45, 46, 15):                                   # seven places along the line; the worst counts
                    q = np.abs(an - c) < 5
                    ln = np.median(g[q & (np.abs(r - HR) < 2.5)])
                    w.append((con(ln, np.median(g[q & (r > HR + 5) & (r < HR + 8)])), con(ln, np.median(g[q & (r > HR - 8) & (r < HR - 5)])), con(ln, np.median(g[q & (r > HR + 25) & (r < HR + 34)]))))
                o.append(nm + ' ' + ' / '.join('%.2f' % v for v in np.min(w, 0)))
            print(m, s, '|', ' | '.join(o), flush=True)
    MODE[0] = 'shade'
    pos, old = [], V.sign
    V.sign = lambda im, q, x, y, s, *a, **k: pos.append((q, x, y, s))
    V.lc(put('fog', None, []), EIGHT, 'day')
    V.sign = old
    for s in ST:
        for nm, a in (('no halo', None), ('seen 100', (1.0, 1))):
            im = put(s, a)
            v = []
            for q, x, y, z in pos:
                r = round(z * .2)
                g = L.lum(np.asarray(im.crop((x + r, y + r, x + z - r, y + z - r)), float))
                v.append((round(con(np.percentile(g, 97), np.percentile(g, 20)), 2), q))
            print('signs', s, nm, sorted(v)[:3])
    print('signs x', min(p[1] for p in pos), max(p[1] + p[3] for p in pos))


if __name__ == '__main__':
    for f in sys.argv[1:] or ['check', 'compare', 'screens', 'states']:
        globals()[f]()
