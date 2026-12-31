# FOREST-LOOK-1: puts the bench's raw stills (ForestLookBench, 1920x1080 png + shots.csv) on labelled sheets.
#   python make_sheets.py <folder of the raw stills> <folder for the sheets>
# Every picture carries its label ON the picture: the camera, the weather the game was in, the time, the fog's start and end, and what the bench forced.
import csv, os, sys
from PIL import Image, ImageDraw, ImageFont, ImageChops

src, out = sys.argv[1], sys.argv[2]
os.makedirs(out, exist_ok=True)
rows = {}
for r in csv.reader(open(os.path.join(src, 'shots.csv'))):
    rows[r[0]] = dict(cam=r[1], set=r[2], state=r[3], kind=r[4], time=r[5], clock=r[6], fog0=r[7], fog1=r[8], wind=r[10], fall=r[11], forced=r[13] if len(r) > 13 else '')

W, H, BAR = 960, 540, 46
try:
    F1 = ImageFont.truetype('arialbd.ttf', 19); F2 = ImageFont.truetype('arial.ttf', 15); F3 = ImageFont.truetype('arialbd.ttf', 26)
except OSError:
    F1 = F2 = F3 = ImageFont.load_default()

CAMS = {'a': 'a  inside the forest, eye height', 'b': 'b  forest edge, looking out', 'c': 'c  looking up through the trunks', 'd': 'd  fallen trunk, close',
        'e': 'e  night, one campfire (place of a)', 'f': 'f  blizzard, inside the forest'}
LEVERS = {  # switch: (title, what it is in nature, [(state, cam), ...])
    'snowcap': ('Snow on the wood', 'Falling snow settles on anything flat enough to hold it; wind plasters it onto the side the wind hits.', [('day', 'd'), ('day', 'a'), ('day', 'c')]),
    'hoar': ('Frost outline (hoar)', 'In still freezing fog, ice crystals grow on every thin edge and whiten the outline of twigs and trunks.', [('day', 'a'), ('day', 'c'), ('day', 'd')]),
    'wood': ('Wet-dark and dry-grey wood', 'Dead wood with no bark dries to silver-grey; where melt water or snow touches it, it goes dark.', [('day', 'a'), ('day', 'd'), ('night', 'e')]),
    'sway': ('Wind motion', 'Dead poles are stiff: in wind only the top moves a few centimetres and the thin stubs tremble. A STILL CANNOT SHOW IT.', [('day', 'a')]),
    'lowfog': ('Fog that lies low', 'Cold air is heavy and pools on the ground, so fog is thickest low and thins with height.', [('day', 'b'), ('day', 'a'), ('day', 'c')]),
    'tonesteps': ('Trunks in grey steps (PROPOSAL, not nature)', 'Not a natural effect: the fog on trunks is snapped to 4 grey tones, like layers of paper, as in the reference picture.', [('day', 'a'), ('day', 'b')]),
    'veil': ('Ground mist in patches', 'A thin sheet of fog or blown snow, knee high, drifts over the ground in patches with the wind.', [('day', 'a'), ('day', 'd'), ('night', 'e')]),
    'sparkle': ('Snow sparkle', 'Fresh snow crystals are tiny mirrors: a few of them catch the light and flash as you move.', [('night', 'e'), ('day', 'd')]),
    'shade': ('Blue-grey shade on snow', 'Snow in shade is lit only by the sky, not by the fire or sun, so the shade looks cool blue-grey.', [('night', 'e'), ('day', 'b'), ('day', 'd')]),
    'ridges': ('Wind ripples on snow', 'Wind carves the snow surface into small hard ridges that run along the wind (sastrugi).', [('day', 'b'), ('day', 'd'), ('night', 'e')]),
    'fireshadow': ('Trunk shadows on the snow by the fire', 'A fire is a low, small light: every trunk throws a long shadow straight away from it across the snow.', [('night', 'e')]),
    'skylight': ('Light from the whole sky', 'Under cloud the light comes from the whole sky above: tops are lighter, undersides darker.', [('day', 'c'), ('day', 'd'), ('day', 'a')]),
    'grade': ('Grade: cool darks, warm lights', 'Not nature: a colour finish. Darks lifted off black and cooled, lights a touch warm, the wash kept.', [('day', 'a'), ('night', 'e'), ('blizzard', 'f')]),
}
STATE = {'day': 'white overcast day, snow falling', 'night': 'night, snow falling, one campfire', 'blizzard': 'blizzard, day', 'calm': 'calm day (game weather Calm)', 'clear': 'clear day (game weather Clear)'}


def name(state, cam, set_, fog=''):
    return f'{state}_{cam}_{set_}{fog}.png'


def tile(fn, head, colour=(255, 255, 255)):
    r = rows[fn]
    im = Image.open(os.path.join(src, fn)).convert('RGB').resize((W, H), Image.LANCZOS)
    t = Image.new('RGB', (W, H + BAR), (22, 24, 28)); t.paste(im, (0, BAR)); d = ImageDraw.Draw(t)
    d.text((8, 3), head, font=F1, fill=colour)
    forced = 'clock paused' + (', ' + r['forced'] if r['forced'] else '')
    d.text((8, 26), f"{STATE.get(r['state'], r['state'])} | {'midnight' if r['time'] == 'night' else 'midday'} | fog {float(r['fog0']):.0f}-{float(r['fog1']):.0f} m | wind {r['wind']} m/s | forced: {forced}", font=F2, fill=(190, 196, 204))
    return t


def sheet(tiles, cols, title, sub, path):
    n = len(tiles); rws = (n + cols - 1) // cols; top = 74
    s = Image.new('RGB', (cols * W, top + rws * (H + BAR)), (12, 13, 16)); d = ImageDraw.Draw(s)
    d.text((10, 6), title, font=F3, fill=(255, 255, 255)); d.text((10, 44), sub, font=F2, fill=(200, 206, 214))
    for i, t in enumerate(tiles): s.paste(t, ((i % cols) * W, top + (i // cols) * (H + BAR)))
    s.save(os.path.join(out, path), optimize=True); print('made', path, s.size)


HDR = 'Stills taken the HDR way (camera draws in the screen\'s HDR format). FOREST-LOOK-1 bench, seed 1, real forest near the wake place. A proposal: nothing here is in the game he plays.'
for lv, (title, nature, places) in LEVERS.items():
    ts = []
    for st, cam in places:
        if name(st, cam, lv) not in rows: continue
        ts.append(tile(name(st, cam, 'today'), f'OFF (today)   camera {CAMS[cam]}'))
        ts.append(tile(name(st, cam, lv), f'ON  look.forest_{lv}   camera {CAMS[cam]}', (255, 226, 140)))
    if ts: sheet(ts, 2, f'{title}   switch look.forest_{lv}', 'In nature: ' + nature + '   ' + HDR[:44], f'lever_{lv}.png')

six = [('day', 'a'), ('day', 'b'), ('day', 'c'), ('day', 'd'), ('night', 'e'), ('blizzard', 'f')]
sheet([tile(name(s, c, 'today'), f'TODAY (every switch off)   camera {CAMS[c]}') for s, c in six], 2, 'TODAY: the six cameras with every look switch OFF', HDR, 'set_today.png')
sheet([tile(name(s, c, 'best'), f'COMBINED SET   camera {CAMS[c]}', (255, 226, 140)) for s, c in six], 2, 'COMBINED "best forest" set: the six cameras', HDR, 'set_combined.png')
for k in (0, 3):
    ts = []
    for s, c in six[k:k + 3]:
        ts.append(tile(name(s, c, 'today'), f'TODAY   camera {CAMS[c]}')); ts.append(tile(name(s, c, 'best'), f'COMBINED SET   camera {CAMS[c]}', (255, 226, 140)))
    sheet(ts, 2, f'TODAY vs COMBINED SET, cameras {" ".join(c for _, c in six[k:k + 3])}', HDR, f'pairs_{"abc" if k == 0 else "def"}.png')
if name('day', 'a', 'control') in rows:
    ts = []
    for s, c in six:
        if name(s, c, 'control') in rows: ts.append(tile(name(s, c, 'today'), f'TODAY (game shaders)   camera {CAMS[c]}')); ts.append(tile(name(s, c, 'control'), f'CONTROL (bench shaders, every lever 0)   camera {CAMS[c]}', (160, 220, 255)))
    sheet(ts, 2, 'CONTROL: how far the bench\'s bare shaders are from the game\'s own (should look the same)', HDR, 'control.png')

# the fog thinned
ts = []
for set_, head in (('today', 'TODAY'), ('best', 'COMBINED SET')):
    for c in ('a', 'b'):
        for st, fog, what in (('day', '', 'approved fog'), ('day', '_fogx2.5', 'FOG THINNED BY THE BENCH x2.5'), ('calm', '', 'game weather Calm'), ('clear', '', 'game weather Clear')):
            fn = name(st, c, set_, fog)
            if fn in rows: ts.append(tile(fn, f'{head}  {what}  camera {c}', (255, 226, 140) if set_ == 'best' else (255, 255, 255)))
if ts: sheet(ts, 4, 'FOG THINNED: does the forest hold up with little fog? (only the first column is the approved white day)', HDR, 'fog_thinned.png')

# switches off again = the picture he has today
lines = []
for fn in sorted(rows):
    if fn.endswith('_today_again.png'):
        a = Image.open(os.path.join(src, fn)).convert('RGB'); b = Image.open(os.path.join(src, fn.replace('_today_again', '_today'))).convert('RGB')
        box = ImageChops.difference(a, b).getbbox(); n = 0
        if box: n = sum(1 for p in ImageChops.difference(a, b).convert('L').getdata() if p)
        lines.append(f"{fn.replace('_today_again.png', '')}: {'identical, every pixel' if not box else f'{n} of {a.width * a.height} pixels differ'}")
open(os.path.join(out, 'off_again_check.txt'), 'w').write('Each camera: the picture with every switch off BEFORE any lever was thrown, against the picture with every switch off AFTER all of them had been on (time standing still).\n' + '\n'.join(lines) + '\n')
print('\n'.join(lines))
