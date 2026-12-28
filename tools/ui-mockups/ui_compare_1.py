"""UI-CRAFT-1, the director's note of 26 Dec: green numbers for better, red for worse, when a find is compared with his own. Pictures only.
   python ui_compare_1.py   -> reports/ui/ui-craft-1/8..10
   The panel is the approved one of picture 6. New: the colour of the number and its mark."""
import numpy as np
import ui_craft_1 as C
from ui_craft_1 import *

GOOD, BAD = (130, 235, 110), (255, 128, 122)
SAME = INKW
COAT = ('Lined field coat', 'rare', 'coat4', ['Thick lining: 2° warmer', 'Light cut: stamina back 10 % faster'],
        [('Warmth', '6°', '8°', 1), ('Stamina back', '0', '+10 %', 1), ('Stops wind to', '2 m/s', '0', -1)])
ODD = ('Dead gunner\'s coat', 'unique', 'coat4', ['Heavy felt: stops wind up to 4 m/s', 'Stiff arms: stamina back 10 % slower'],
       [('Warmth', '6°', '6°', 0), ('Stamina back', '0', '−10 %', -1), ('Stops wind to', '2 m/s', '4 m/s', 1)])
X0, Y0 = 1350, 888 - 48 - 75 * 5


def tri(im, x, y, up, col, name):
    m = Image.new('L', (72, 72))
    ImageDraw.Draw(m).polygon([(36, 6), (68, 62), (4, 62)] if up else [(36, 66), (68, 10), (4, 10)], fill=255)
    T.mark(im, m.resize((18, 18), LS), x, y, col, 'day', True, name)


def lines(im, x, y, it):
    """the text of the comparison: the same on metal and on black glass"""
    nm, g, _, own, rows = it
    T.words(im, x + 12, y + 21, nm, 24, DR.INK[g], 'day', 'l', False, name='coat')
    DR.notches(im, x + 12, y + 38, g, DR.INK[g], 12)
    y += 48
    for i, q in enumerate(own):
        T.words(im, x + 16, y + 22 + 26 * i, q, 20, DR.INK[g], 'day', 'l', False, name='roll')
    y += 75
    words(im, x + 290, y + 35, 'On you', 20, 'day', True, 'r')
    words(im, x + 404, y + 35, 'This', 20, 'day', True, 'r')
    for i, (k, p, q, s) in enumerate(rows):
        yy_ = y + 75 * (i + 1) + 35
        words(im, x + 16, yy_, k, 20, 'day')
        words(im, x + 290, yy_, p, 24, 'day', True, 'r')
        col = {1: GOOD, 0: SAME, -1: BAD}[s]
        T.words(im, x + 404, yy_, q, 24, col, 'day', 'r', False, name=f'number {s}')
        if s:
            tri(im, x + 418, yy_ - 10, s > 0, col, f'mark {s}')


def screen(it):
    im = packed(darker(still()), HAVE1 + [(it[2], 1)], kg=123)
    worn(im, BARE, '6° warmer', 0)
    sx, sy = 588 + 4 * ST, 780
    frame_(im, sx, sy, QQ, QQ, 'day')
    mouse(im, sx + 40, sy + 34)
    return im


def steel(im, it, x=X0, y=Y0):
    a, e = metal()
    lo = e + 48
    a = a[:, :482]
    b = np.vstack([a[:lo]] + [a[lo + 75 * (i % 2):lo + 75 * (i % 2) + 75] for i in range(4)] + [a[lo + 375:]])
    L.put(im, x - e, y - e, b[..., :3] * A3.dim('day'), b[..., 3] / 255)
    lines(im, x, y, it)
    return im


def glass(im, it, x=X0, y=Y0):
    """the thin-line look of the map: black, fine dotted lines, corner marks, a few slips"""
    w, h = 444, 48 + 75 * 5
    r = np.random.default_rng(4)
    a = np.zeros((h, w, 3)) + (5, 6, 8)
    a += (r.random((h, w)) ** 16)[..., None] * 46
    q = np.array((150., 160., 168.))
    for i in range(5):
        a[48 + 75 * i, 12:w - 12:3] = q * .8
    for cx, sx in ((0, 1), (w - 1, -1)):
        for cy, sy in ((0, 1), (h - 1, -1)):
            for t in range(2):
                for k in range(26):
                    a[cy + sy * t, cx + sx * k] = a[cy + sy * k, cx + sx * t] = (226, 233, 240)
    L.put(im, x, y, a, np.full((h, w), .93))
    lines(im, x, y, it)
    z = np.asarray(im).copy()                                    # slips lie between the rows, never through a number
    for yy_ in (y + 122, y + 197, y + 346):
        z[yy_:yy_ + 3, x + 6:x + w - 6] = np.roll(z[yy_:yy_ + 3, x + 6:x + w - 6], 5, 1)
    im.paste(Image.fromarray(z))
    return im


# Machado, Oliveira, Fernandes 2009, full strength, on linear light
EYES = [('Most eyes', np.eye(3)),
        ('Weak in red (protan)', [[.152286, 1.052583, -.204868], [.114503, .786281, .099216], [-.003882, -.048116, 1.051998]]),
        ('Weak in green (deutan), the most common', [[.367322, .860646, -.227968], [.280085, .672501, .047413], [-.011820, .042940, .968881]]),
        ('Weak in blue (tritan), rare', [[1.255528, -.076749, -.178779], [-.078411, .930809, .147602], [.004733, .691367, .303900]])]
lin = lambda a: np.where(a <= .04045, a / 12.92, ((a + .055) / 1.055) ** 2.4)
gam = lambda a: np.where(a <= .0031308, a * 12.92, 1.055 * a.clip(1e-9) ** (1 / 2.4) - .055)


def eye(im, m):
    a = lin(np.asarray(im.convert('RGB'), float) / 255) @ np.array(m).T
    return Image.fromarray((gam(a.clip(0, 1)) * 255).round().astype('uint8'))


def eyes_sheet():
    box_ = (1340, 456, 1816, 896)
    A, B, G = (f(screen(it), it).crop(box_) for f, it in ((steel, COAT), (steel, ODD), (glass, ODD)))
    k = .76
    w, h = round(A.width * k), round(A.height * k)
    im = Image.new('RGB', (4 * (w + 20) + 20 + 90, 3 * (h + 14) + 112), (18, 20, 24))
    d = ImageDraw.Draw(im)
    d.text((20, 10), 'MOCK-UP, not the game. The same comparison as other eyes see it', font=DR.F_(26, True), fill=INKW)
    d.text((20, 44), 'Computed, not tried with a person. Coats, names and numbers are examples. The black look is only a test.', font=DR.F_(19), fill=(176, 182, 190))
    for j, (n, m) in enumerate(EYES):
        x = 110 + j * (w + 20)
        d.text((x, 76), n, font=DR.F_(18, True), fill=INKW)
        for i, q in enumerate((A, B, G)):
            im.paste(eye(q, m).resize((w, h), LS), (x, 106 + i * (h + 14)))
    for i, t in enumerate((('Blue', 'coat'), ('Orange-', 'red coat'), ('Black', 'look'))):
        for q, s in enumerate(t):
            d.text((14, 106 + i * (h + 14) + h // 2 - 22 + 22 * q), s, font=DR.F_(18, True), fill=INKW)
    im.save(OUT + '/10_compare_other_eyes.png')
    return im.size


def con(a, b):
    y = lambda c: lin(np.array(c, float) / 255) @ (.2126, .7152, .0722)
    p, q = sorted((y(a), y(b)))
    return (q + .05) / (p + .05)


if __name__ == '__main__':
    a = steel(screen(COAT), COAT)
    tag(a, 'New: green and red numbers, with the marks. Found clothes', 'with their own lines are not in the build. The name,', 'the lines and every number are my examples', y=130).save(OUT + '/8_compare_green_red_1080p.png')
    b = glass(screen(ODD), ODD)
    tag(b, 'A TEST of the same colours in the thin-line look of the', 'map. The steel panel stays the approved one. Found', 'clothes with their own lines are not in the build.', 'Every name and number is my example', y=130).save(OUT + '/9_compare_black_look_1080p.png')
    print(eyes_sheet())
    s = steel(screen(COAT), COAT)
    z = np.asarray(s, float)[Y0 + 48 + 80:Y0 + 48 + 370, X0 + 170:X0 + 215].reshape(-1, 3)
    for n, g in (('metal mean', z.mean(0)), ('metal brightest 5 %', np.percentile(z, 95, 0)), ('black', (5, 6, 8))):
        print(n, np.round(g), 'green', round(con(GOOD, g), 1), 'red', round(con(BAD, g), 1), 'white', round(con(INKW, g), 1))
