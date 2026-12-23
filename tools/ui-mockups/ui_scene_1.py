"""UI-SCENE-1: what the three jobs of 24 Dec share: game stills without their test words, the whole approved screen on them, the honest label.
   Used by ui_signs_1, ui_veh_1 and ui_build_cost_1. Built on ui_top_4, which is called and not changed."""
import os
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as ND
import ui_top_4 as W4
from ui_top_4 import V, P, O, U, F, L, T, WN, N, A3, WHITE, SC, PW, LS, CX, CY, RED, ALL, clip, nine, strip, shape, EIGHT, BIG, Q, SPAN
from ui_top_1 import cut, lay
from ui_state_1 import bez
S1 = P.S1
disc, NO = P.disc, U.B.NO
AMBER = (232, 138, 40)
PALE = (222, 230, 238)
REPS = os.path.join(N.ROOT, 'reports/ui')


def out(job):
    d = f'{REPS}/{job}'
    N.OUT = O.OUT = P.OUT = V.OUT = W4.OUT = d
    return d


def clean(a, boxes, th=4, white=()):
    """fill the test words inside the boxes from the pixels around them"""
    a = np.asarray(a.convert('RGB'), float)
    g = a.mean(-1)
    bg = ND.median_filter(g, 23)
    m = np.zeros(g.shape, bool)
    for x0, y0, x1, y1 in boxes:
        m[y0:y1, x0:x1] = np.abs(g - bg)[y0:y1, x0:x1] > th
    m = ND.binary_dilation(m, iterations=3)
    for x0, y0, x1, y1 in white:                                  # words over his body: only what is clearly lighter
        k = np.zeros(g.shape, bool)
        k[y0:y1, x0:x1] = (g - bg)[y0:y1, x0:x1] > 14
        m |= ND.binary_dilation(k, iterations=2)
    i = ND.distance_transform_edt(m, return_distances=False, return_indices=True)
    b = a[tuple(i)]
    q = np.stack([ND.gaussian_filter(b[..., c], 2.2) for c in range(3)], -1)
    s = ND.gaussian_filter(m.astype(float), .8)[..., None]
    return Image.fromarray((a * (1 - s) + q * s).clip(0, 255).astype('uint8'))


def dusk(im):
    """my own darkening of a day still"""
    a = np.asarray(im, float) / 255
    return Image.fromarray((clip(a ** 1.5 * np.array([.24, .27, .34]) + .012) * 255).astype('uint8'))


def whole(world, light, names, v, w, warm=.55, hp=.8, gun=True, kind='aim', halo=None):
    """the approved screen on a still: two bars, item bar, gun, injector, ring, rail C"""
    old = L.back

    def behind(*a, **k):
        im = world.copy()
        if halo:
            W4.LIGHT[0] = light
            W4.halo(im, *halo)
        return im
    L.back, A3.GUN[0] = behind, gun
    try:
        im = U.screen(light, kind, hp, warm, n=32, spare=3, wait=None, inj=2, ts=[])
    finally:
        L.back, A3.GUN[0] = old, True
    V.lc(im, names, light)
    P.weather(im, 'A', v, w, light)
    return im


def label(im, x, y, lines, px=20):
    im = im.copy()
    d = ImageDraw.Draw(im, 'RGBA')
    m, f = '\n'.join(lines), N.F(px)
    b = d.multiline_textbbox((x, y), m, font=f, spacing=6)
    d.rectangle([b[0] - 10, b[1] - 8, b[2] + 10, b[3] + 8], fill=(14, 15, 18, 225))
    d.multiline_text((x, y), m, font=f, fill=(226, 230, 234), spacing=6)
    return im


def con(im, box):
    g = L.lum(np.asarray(im.crop(box), float))
    a, b = np.percentile(g, 97), np.percentile(g, 20)
    return round(float((max(a, b) + .05) / (min(a, b) + .05)), 2)


def full(im):
    return im.resize((PW, 607), LS)


# ---------------------------------------------------------------- new marks, on a 100 x 100 field: (filled shapes, holes)
R = lambda a, b, c, d: np.array([(a, b), (c, b), (c, d), (a, d)], float)


def arc(cx, cy, r, w, a0, a1):
    return np.vstack([disc(cx, cy, r + w / 2, 24, a0, a1), disc(cx, cy, r - w / 2, 24, a1, a0)])


# an engine block, as on a car's dashboard
S1.SH['engine'] = ([np.array([(20, 34), (34, 34), (42, 24), (72, 24), (72, 38), (82, 38), (82, 46), (90, 46), (90, 34), (98, 34), (98, 82), (90, 82), (90, 70), (82, 70), (82, 82), (40, 82), (30, 70), (20, 70)], float),
                    R(4, 36, 12, 74), R(10, 49, 22, 59), R(38, 10, 78, 18), R(53, 16, 63, 26)], [])
# a small machine on four legs that feels waves of heat
_body = [np.vstack([disc(50, 58, 20, 24, 180, 360), [(74, 70), (26, 70)]]), np.array([(30, 62), (12, 74), (8, 96), (17, 96), (20, 79), (36, 70)], float), np.array([(70, 62), (88, 74), (92, 96), (83, 96), (80, 79), (64, 70)], float),
         np.array([(38, 68), (30, 96), (39, 96), (47, 70)], float), np.array([(62, 68), (70, 96), (61, 96), (53, 70)], float)]
_eye = [disc(50, 56, 7.5)]
S1.SH['near'] = (_body + [arc(50, 56, 32, 8, 218, 322)], _eye)
S1.SH['far'] = (_body + [arc(50, 56, 32, 8, 218, 322), arc(50, 56, 48, 8, 226, 314)], _eye)
S1.SH['log'] = ([np.vstack([disc(24, 62, 21, 24, 90, 270), disc(80, 36, 21, 24, -90, 90)])], [arc(24, 62, 13.5, 5, 0, 359.9), np.array([(48, 60), (84, 43), (86, 47), (50, 64)], float), np.array([(46, 46), (70, 35), (72, 39), (48, 50)], float)])
S1.SH['coal'] = ([np.array([(8, 74), (14, 50), (32, 42), (48, 56), (46, 82), (22, 90)], float), np.array([(52, 84), (54, 56), (70, 46), (92, 58), (94, 78), (76, 92)], float), np.array([(30, 36), (40, 14), (62, 10), (76, 26), (72, 40), (52, 50)], float)],
                 [np.array([(20, 56), (32, 50), (38, 56), (26, 62)], float), np.array([(42, 26), (56, 18), (62, 24), (48, 32)], float), np.array([(62, 62), (74, 54), (82, 60), (70, 68)], float)])
S1.SH['load'] = ([R(8, 78, 92, 88), disc(27, 62, 15), disc(50, 62, 0.1), disc(73, 62, 15), disc(50, 36, 15)], [disc(27, 62, 6), disc(73, 62, 6), disc(50, 36, 6)])
