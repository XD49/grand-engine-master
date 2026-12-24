"""UI-TOP-BUILD-1: the page's eight cases made from the sprites and the page's numbers only, over a flat grey, beside the same from the game (HudGate.Top writes reports/hud1/top/case_*.png).
   python tools/hud/top_compare.py   -> reports/hud1/top/compare.png and the differences as text"""
import os
import re
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')
ART = os.path.join(ROOT, 'GrandEngine/Assets/_Survival/Hud/Top/Art')
DIR = os.path.join(ROOT, 'reports/hud1/top')
FONT = os.path.join(ROOT, 'GrandEngine/Assets/_Survival/Hud/Fonts/B612-Bold.ttf')
INK, AMBER, WHITE = (222, 230, 238), (244, 176, 96), (228, 234, 240)
LEFT, RIGHT = ['burn', 'frost', 'wet', 'oil', 'load'], ['fire', 'roof', 'fed_hot', 'fed_cold']
PLATE = dict(burn='b', frost='a', wet='c', oil='a', load='b', fire='b', roof='c', fed_hot='a', fed_cold='a')
clip = lambda v: np.clip(v, 0, 1)
size = lambda q: 45 if q in ('burn', 'frost') else 36
CASES = [([], 4, (0, 0, 1), None, 0, 0, {}),
         (['wet', 'fire', 'roof'], -3, (120, 2, 0), None, 0, 0, {}),
         (['oil', 'fed_cold'], -18, (-90, 3, 1), 0, 0, 0, dict(oil=.5, fed_cold=2 / 3)),
         (['load'], -18, (-90, 3, 1), .35, 0, 0, {}),
         (['load'], -18, (-90, 3, 1), .35, 1, 0, {}),
         (['burn', 'frost', 'wet'], -18, (-90, 3, 1), 1., 1, 0, {}),
         (['fed_hot'], -18, (-90, 3, 1), None, 0, 1, dict(fed_hot=.8)),
         (LEFT + RIGHT[:3], -18, (180, 4, 1), .6, 0, 0, dict(oil=.5, fed_hot=.8))]


def pic(n):
    a = np.asarray(Image.open(f'{ART}/{n}.png').convert('RGBA'), float)
    return np.dstack([a[..., :3], a[..., 3] / 255])


def put(im, a, x, y):
    """x, y: px on the 1920 screen; the picture im is x 510 to 1410, y 0 to 560, twice as large"""
    x, y = round((x - 510) * 2), round(y * 2)
    h, w = a.shape[:2]
    y0 = max(0, -y)
    s = im[y + y0:y + h, x:x + w]
    k = a[y0:, :, 3:]
    s[:] = s * (1 - k) + a[y0:, :, :3] * k


def rect(im, x, y, w, h, c, al=1.):
    put(im, np.dstack([np.zeros((round(2 * h), round(2 * w), 3)) + c, np.full((round(2 * h), round(2 * w)), al)]), x, y)


def halo(im, level, locked):
    y, x = np.mgrid[0:1120, 0:1800] / 2. + .25
    x, y = x - 450, y - 60
    r, an = np.hypot(x, y), np.abs(np.degrees(np.arctan2(x, y)))
    n = np.zeros((1120, 1800, 3)) + .5
    n[:360, 660:1140] = np.asarray(Image.open(f'{ART}/halo_noise.png').convert('RGB'), float) / 255
    n1, n2 = n[..., 0], n[..., 1]
    ray = np.asarray(Image.open(f'{ART}/halo_rays.png').convert('L'), float)[0] / 255
    ray = ray[((np.arctan2(y, x) + np.pi) / (2 * np.pi) * 2048).astype(int) % 2048]
    end = 12 + 118 * level
    on = clip((end - an) / 2.5)
    d, past = np.maximum(np.abs(r - 83) - 4, 0), np.maximum(an - end, 0) * np.pi / 180 * 83

    def layer(c, a):
        im[:] = im * (1 - a[..., None]) + np.array(c, float) * a[..., None]
    if locked:
        g = np.exp(-np.maximum(r - 60, 0) / (4 + 5 * level)) * .40
        far = g + clip((r - 87) / 3) * np.exp(-np.maximum(r - 83, 0) / (6 + 125 * level * ray ** 2)) * .50 * level ** .5
        layer((246, 250, 255), clip(np.where(r > 87, far * clip((450 - np.abs(x)) / 260) * clip((440 - y) / 200), g)))
    e = np.hypot(d, past) + (n2 - .5) * 5
    layer((38, 41, 46), clip(clip(1.15 - np.maximum(e - 2.5, 0) / 6.5) ** 1.5 * clip(1.4 - past / 9)) * .72 * (.86 + .14 * n1))
    layer((246, 250, 255) if locked else (232, 237, 242), clip(4 - np.abs(r - 83) + .5) * on * (.92 + .12 * n1))
    if locked:
        layer((246, 250, 255), clip(np.exp(-d / 2.2) * on * .16))


def page(case, grey):
    names, v, (turn, blocks, open_), level, locked, blind, left = case
    im = np.zeros((1120, 1800, 3)) + grey
    if blind:
        put(im, pic('halo_blind'), 840, 0)
    elif level is not None:
        halo(im, level, locked)
    at, rails = {}, []
    for way, order in ((-1, LEFT), (1, RIGHT)):
        x = 960 + way * 96
        for q in [q for q in order if q in names]:
            at[q] = x if way > 0 else x - size(q)
            x += way * (size(q) + 3)
        if x != 960 + way * 96:
            rails.append((x - 3, 894) if way < 0 else (1026, x + 3))
    for a, b in rails:
        s, w = pic('rail'), round(2 * (b - a))
        xs = np.interp(np.arange(w), [0, 14, w - 14, w], [0, 14, s.shape[1] - 14, s.shape[1]]).astype(int)
        ys = np.interp(np.arange(36), [0, 14, 22, 36], [0, 14, s.shape[0] - 14, s.shape[0]]).astype(int)
        put(im, s[ys][:, xs], a, -9)
    for q, x in at.items():
        s = size(q)
        k = 5 if s == 45 else 4
        put(im, pic(f'plate_{s}_{PLATE[q]}'), x, 3)
        put(im, pic('sign_' + q), x - 14, 3 - 14)
        if q in LEFT:
            put(im, pic('mark_hurts' if s == 45 else 'mark_holds'), x + k, 3 + k)
        if q in left:
            rect(im, x + k, 3 + s - k - 4, s - 2 * k, 4, (8, 8, 8), .85)
            rect(im, x + k, 3 + s - k - 3, (s - 2 * k) * left[q], 2, AMBER if q in RIGHT else INK)
    put(im, pic('ring'), 864, -24)
    if blocks:
        m = pic(f'wind_{blocks}{"" if open_ else "_lee"}')
        g = np.dstack([m[..., :3] * m[..., 3:], m[..., 3] * 255])
        g = np.dstack([np.asarray(Image.fromarray(g[..., c].astype('float32')).rotate(-turn, Image.BICUBIC, center=(192, 168))) for c in range(4)]).clip(0, 255)
        put(im, np.dstack([g[..., :3] / np.maximum(g[..., 3:] / 255, 1e-4), g[..., 3] / 255]), 864, -24)
    put(im, pic('ring_glass'), 864, -24)
    t = Image.new('L', (200, 100))
    ImageDraw.Draw(t).text((100, 50), (f'+{v}' if v > 0 else str(v).replace('-', '\u2212')) + '°', font=ImageFont.truetype(FONT, 54), fill=255, anchor='mm')
    put(im, np.dstack([np.zeros((100, 200, 3)) + (AMBER if v > 0 else WHITE), np.asarray(t, float) / 255]), 911, 36)
    return im.reshape(560, 2, 900, 2, 3).mean((1, 3))


ROWS = []
for i, c in enumerate(CASES):
    for grey in (166, 30):
        a, b = page(c, grey), np.asarray(Image.open(f'{DIR}/case_{i + 1}_{grey}.png').convert('RGB'), float)
        d = np.abs(a - b)
        part = lambda x0, y0, x1, y1: d[y0:y1, x0 - 510:x1 - 510].mean()
        print(f'case {i + 1} over {grey:3}: mean of all {d.mean():.2f} | signs left {part(640, 0, 864, 50):.2f} right {part(1056, 0, 1180, 50):.2f} | ring {part(900, 0, 1020, 120):.2f} | line {part(860, 0, 1060, 160):.2f} | rays {part(860, 160, 1060, 400):.2f} | worst {d.max():.0f} at {[int(q) for q in np.unravel_index(d.max(-1).argmax(), d.shape[:2])][::-1]}')
        cut = lambda q: Image.fromarray(q[:170, 120:690].clip(0, 255).astype('uint8')).resize((1140, 340), Image.LANCZOS)
        ROWS.append((i, grey, cut(a), cut(b)))
o = Image.new('RGB', (2300, 60 + 8 * 350 * 2), (60, 20, 60))
ImageDraw.Draw(o).text((10, 10), "left: from the page's numbers     right: the game", font=ImageFont.truetype(FONT, 30), fill='white')
for n, (i, g, a, b) in enumerate(ROWS):
    o.paste(a, (0, 60 + n * 350))
    o.paste(b, (1160, 60 + n * 350))
o.save(f'{DIR}/compare.png')
