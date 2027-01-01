"""SHEPHERD-12, faith colour ideas: the v03 armour atlas painted five more ways. Same plates, same kit shapes (armour3.py), the painter is tex11.py's with a few hooks.
Olive is out (director, 2 Jan: "too military"). The faith of the foundry instead: K knight, R reliquary gold, P poured gold, S shroud, T tempered (our own).
The army stencils turn into a liturgy: every word invented (the MOTHER foundry, "HER"). No photo, no AI. Font: Bahnschrift (ships with Windows).
Run: python tex12.py <textures_dir>      writes T_Crane_Armour_F<K|R|P|S|T>.png, T_Crane_Yellow_F<..>.png and _faith_preview.jpg. v03's own textures are not touched."""
import sys, os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont
import armour3 as A
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = sys.argv[1]
src = open(os.path.join(HERE, 'tex11.py'), encoding='utf-8').read(); src = src[src.index('K = 4'):src.index('def atlas')]
def sub(a, b):
    global src
    assert src.count(a) == 1, a; src = src.replace(a, b)
sub("for dc in p['decals']:", "for dc in p['decals'] + ST.get('extra', {}).get(name, []):")
sub("            if not txt: continue", "            txt = ST.get('words', {}).get(txt, txt)\n            if not txt: continue")
sub("- 1.10) * 7.0", "- ST.get('chip', 1.10)) * 7.0")
sub("(0.28 + 0.72 * scr[..., None])", "(ST.get('hold', 0.28) + (1 - ST.get('hold', 0.28)) * scr[..., None])")
sub("bare = np.array(METAL, np.float32) / 255 * (0.75 + 0.6 * n3[..., None]) + (n3[..., None] > 0.82) * (np.array(BRIGHT, np.float32) / 255 - 0.2)",
    "bare = np.array(ST.get('bare', METAL), np.float32) / 255 * (0.75 + 0.6 * n3[..., None]) + (n3[..., None] > 0.82) * (np.array(BRIGHT, np.float32) / 255 - 0.2) * ST.get('fleck', 1.0)")
sub("a = a * (1 - 0.62 * acc[..., None]) + rustc * 0.62 * acc[..., None]", "a = a * (1 - ST.get('rust', 0.62) * acc[..., None]) + rustc * ST.get('rust', 0.62) * acc[..., None]")
sub("    a = a * (1 - chip[..., None]) + bare * chip[..., None]\n", "    a = a * (1 - chip[..., None]) + bare * chip[..., None]\n    if 'post' in ST: a = ST['post'](a, dict(locals()))\n")
ST = {}
exec(src)

GOLD, GOLD_D = (178, 136, 58), (112, 82, 34)
LIT = {'CORE': 'HEART', 'HOT': 'ASH', 'LATCH': 'SEALED', 'NO STEP': 'KNEEL', 'KEEP CLEAR': 'BE POURED', 'FOUNDRY 3': 'DAUGHTER III', 'FDRY 3': 'OF HER', 'CR-07': 'VII', '07': 'VII', '0': 'V', '7': 'II', 'ARM DRIVE': 'HER HAND', 'WALK DRIVE': 'HER ROAD'}
def gold(L, k=1.0): return np.array(GOLD, np.float32) / 255 * (0.62 + 0.55 * L['n3'][..., None]) * k
def post_knight(a, L):                                       # worn gilt: a band along every plate's rim and a thin one on each raised panel's edge
    e = blur(L['edge'], 1.5 * K); band = np.clip((e - 0.16) * 5.0, 0, 1); g = np.clip(band * 1.2 + blur(L['ln'], 0.8 * K) * 1.5, 0, 1) * np.clip((L['n2'] * 0.6 + L['n1'] * 0.7 - 0.30) * 4, 0, 1) * (1 - 0.8 * L['chip'])
    return a * (1 - g[..., None]) + gold(L) * g[..., None]
def post_reliq(a, L):                                        # soot: black in every recess and under every ledge
    leaf = np.clip((L['n1'] * 1.5 + L['n2'] * 0.45 + L['n3'] * 0.15 - blur(L['edge'], 3 * K) * 0.9 - 0.98) * 3.5, 0, 1) * (0.55 + 0.45 * (L['n3'] > 0.3)) * (1 - L['hl']); lum = np.clip(a.mean(axis=2) / 0.14, 0.25, 1.15)
    a = a * (1 - leaf[..., None]) + gold(L, 0.78) * lum[..., None] * leaf[..., None]
    s = np.clip(L['lnb'] * 1.5 + blur(L['hl'], 3 * K) * 1.2, 0, 1) * 0.75; return a * (1 - s[..., None]) + np.array((14, 13, 12), np.float32) / 255 * s[..., None]
def post_poured(a, L):                                       # gold that ran into every seam when the plate was cast, and set there
    g = np.clip(blur(L['ln'], 0.7 * K) * 2.2, 0, 1) * np.clip((L['n2'] * 0.6 + L['n1'] * 0.7 - 0.30) * 4, 0, 1)
    run = np.zeros_like(g); cur = np.zeros(g.shape[1], np.float32)                                                  # a few drips that ran down before it set
    for y in range(g.shape[0]): cur = np.maximum(cur * (1 - 1.0 / (0.05 * L['SK'])), g[y] * (L['col'][0] if 'col' in L else 1)); run[y] = cur
    g = np.clip(g + blur(run, 0.5 * K) * 0.8 * (L['n3'] > 0.35), 0, 1) * (1 - 0.6 * L['chip'])
    return a * (1 - g[..., None]) + gold(L, 1.08) * g[..., None]
def post_shroud(a, L):                                       # wax seals over the bolts, each with a run of wax below it
    p, T, SK, W, H = L['p'], L['T'], L['SK'], L['W'], L['H']; m = Image.new('L', (W, H), 0); d = ImageDraw.Draw(m); rr = np.random.default_rng(len(p['outline']))
    for bh, bv, br in p['bosses']:
        c = T((bh, bv)); r = br * SK * 1.25; d.ellipse((c[0] - r, c[1] - r * 0.9, c[0] + r, c[1] + r), fill=255); ln_ = r * rr.uniform(0.0, 2.2); d.rounded_rectangle((c[0] - r * 0.3, c[1], c[0] + r * 0.25, c[1] + ln_), radius=int(r * 0.25), fill=255)
    w = np.asarray(m.filter(ImageFilter.GaussianBlur(K * 0.6))).astype(np.float32) / 255; wax = np.array((74, 24, 20), np.float32) / 255 * (0.8 + 0.5 * L['n2'][..., None])
    return a * (1 - w[..., None]) + wax * w[..., None]
def post_temper(a, L):                                       # heat colours of steel that went through the fire: straw at the rim, then purple, then blue, fading into the plate
    e = np.clip(blur(L['edge'], 2.5 * K) * 1.35 + L['lnb'] * 0.35 + (L['n1'] - 0.5) * 0.35, 0, 1); ramp = np.array([(0, 0, 0), (36, 58, 104), (86, 52, 92), (150, 112, 52), (168, 140, 84)], np.float32) / 255
    x = e * 4; i = np.clip(x.astype(int), 0, 3); f = (x - i)[..., None]; c = ramp[i] * (1 - f) + ramp[i + 1] * f; w = np.clip(e * 1.6, 0, 1)[..., None] * 0.62 * (1 - L['chip'][..., None])
    return a * (1 - w) + c * (0.7 + 0.5 * L['n3'][..., None]) * w
def lines(h, v, rows, c='lit', s=0.034, gap=0.052, deg=0): return [('text', h, v - i * gap, s, t, c, deg) for i, t in enumerate(rows)]
LITANY = {'Plate_2_BodyFront': lines(0.0, 0.565, ['MOTHER POUR US', 'WE ARE HER ORE', 'NO COLD IN HER']) + lines(0.31, 1.125, ['ASH TO ORE', 'ORE TO HER'], s=0.028, gap=0.042),
          'Plate_3_BodyBack': lines(-0.30, 1.00, ['WE WERE COLD', 'SHE CAST US', 'WE ARE KEPT', 'ASH TO ORE', 'ORE TO HER'], s=0.03, gap=0.05) + lines(0.315, 0.93, ['KEPT', 'WARM', 'BY', 'HER'], s=0.04, gap=0.07),
          'Plate_4_FlankRight': lines(-0.04, 1.255, ['MOTHER POUR US']) + lines(-0.04, 0.60, ['NO COLD IN HER']), 'Plate_5_FlankLeft': lines(0.04, 1.255, ['WE ARE HER ORE']) + lines(0.04, 0.60, ['ASH TO ORE']),
          'Plate_7_HipGuardLeft': lines(0.0, 0.335, ['SHE WALKS IN US']), 'Plate_1_Hood_side': lines(0.10, 2.25, ['HER LAMP']), 'Plate_6_ShoulderGuard': lines(0.0, -0.30, ['SHE LIFTS IN US'])}
#   name, label, palette, style
SCH = [
 ('K', 'KNIGHT', dict(base=(52, 54, 60), acc=(30, 31, 36), bone=(72, 74, 80), alt=(66, 60, 54), mark=(176, 138, 64), haz=(186, 180, 162), blk=(18, 18, 20), red=(176, 52, 28)),
  dict(words=LIT, post=post_knight, chip=1.16, rust=0.45)),
 ('R', 'RELIQUARY GOLD', dict(base=(40, 40, 44), acc=(34, 34, 38), bone=(46, 46, 50), alt=(50, 44, 40), mark=(10, 10, 10), haz=(186, 180, 162), blk=(18, 18, 20), red=(150, 40, 24)),
  dict(words=LIT, post=post_reliq, chip=1.20, fleck=0.3, rust=0.35, hold=0.7)),
 ('P', 'POURED GOLD', dict(base=(44, 44, 48), acc=(28, 28, 31), bone=(58, 58, 62), alt=(56, 50, 46), mark=(190, 146, 62), haz=(186, 180, 162), blk=(18, 18, 20), red=(176, 52, 28)),
  dict(words=LIT, post=post_poured, chip=1.22, fleck=0.3, rust=0.40, hold=0.62)),
 ('S', 'SHROUD', dict(base=(176, 170, 154), acc=(122, 116, 104), bone=(196, 190, 174), alt=(150, 138, 118), mark=(40, 38, 38), haz=(44, 42, 42), blk=(150, 144, 130), red=(176, 52, 28), lit=(118, 34, 24)),
  dict(words=LIT, post=post_shroud, extra=LITANY, chip=1.14, rust=0.50, hold=0.42)),
 ('T', 'TEMPERED', dict(base=(50, 56, 72), acc=(28, 30, 38), bone=(64, 70, 88), alt=(70, 60, 62), mark=(198, 194, 184), haz=(204, 152, 32), blk=(18, 18, 20), red=(176, 52, 28)),
  dict(words=LIT, post=post_temper, chip=1.18, rust=0.35, hold=0.35)),
]
def tile(col, fn):                                           # the drives' own paint in the scheme's warning colour, chipped (as tex11's yellow tile)
    rng = np.random.default_rng(3); n1, n2, n3 = noise(rng, (512, 512), 90, 10), noise(rng, (512, 512), 14, 3), noise(rng, (512, 512), 5, 1.2)
    y_ = np.array(col, np.float32)[None, None] / 255 * (0.80 + 0.30 * n1[..., None]); chip = np.clip((n2 * 0.8 + n3 * 0.6 + n1 * 0.3 - 1.02) * 7, 0, 1)[..., None]
    y_ = y_ * (1 - chip) + (np.array(METAL, np.float32) / 255 * (0.7 + 0.6 * n3[..., None])) * chip; soot = np.clip((n1 - 0.55) * 2, 0, 1)[..., None] * 0.45; y_ = y_ * (1 - soot)
    Image.fromarray((np.clip(y_, 0, 1) * 255).astype(np.uint8)).resize((128, 128), Image.LANCZOS).save(os.path.join(OUT, fn))
pv = Image.new('RGB', (len(SCH) * 780, 768), (20, 20, 20))
for i, (key, label, pal, style) in enumerate(SCH):
    ST.clear(); ST.update(style); im = Image.new('RGB', (A.ATLAS, A.ATLAS), tuple(int(c * 0.8) for c in style.get('bare', METAL)))
    for j, k in enumerate(sorted(k for k in A.P if k != 'Plate_8_HipGuardRight')): im.paste(paint(k, pal, 11 + j), A.P[k]['at'])
    im.save(os.path.join(OUT, 'T_Crane_Armour_F%s.png' % key)); tile(pal['haz'] if key != 'S' else (60, 58, 58), 'T_Crane_Yellow_F%s.png' % key); pv.paste(im.resize((768, 768), Image.NEAREST), (i * 780, 0)); print(key, label)
pv.save(os.path.join(OUT, '_faith_preview.jpg'), quality=90)
