# SNOW-LOOK-2: puts the bench's raw stills (ForestLookBench -flMode snow, 1920x1080 png + shots.csv) on labelled sheets.
#   python make_snow_sheets.py <folder of raw stills> [<more folders>] <folder for the sheets>
# Every picture carries its label ON the picture: the place, the weather the game was in, the time, the fog and what the bench forced.
import csv, os, sys
from PIL import Image, ImageDraw, ImageFont, ImageChops

srcs, out = sys.argv[1:-1], sys.argv[-1]
os.makedirs(out, exist_ok=True)
rows = {}
for src in srcs:
    for r in csv.reader(open(os.path.join(src, 'shots.csv'))):
        rows[r[0]] = dict(src=src, cam=r[1], set=r[2], state=r[3], kind=r[4], time=r[5], fog0=r[7], fog1=r[8], wind=r[10], forced=r[13] if len(r) > 13 else '')
W, H, BAR = 1280, 720, 46
try:
    F1 = ImageFont.truetype('arialbd.ttf', 20); F2 = ImageFont.truetype('arial.ttf', 15); F3 = ImageFont.truetype('arialbd.ttf', 26)
except OSError:
    F1 = F2 = F3 = ImageFont.load_default()
CAMS = {'gs1': 'in the forest', 'gs2': 'open ground at the forest edge', 'g2': 'by the fire', 'e': 'by the fire, bench camera at eye height (NOT the game camera)'}
STATE = {'day': 'white overcast day, snow falling', 'trail': 'white day: he walked this line five times (the game\'s own walker), the last pass is fresh',
         'blizzard': 'blizzard by day (weather held by the bench)', 'night': 'night, its first minutes: the game\'s own calm clear air, one campfire'}
LEVERS = {  # switch look.snow_<name>: (title, what it is in nature)
    's_form': ('Form in flat light', 'Under closed cloud light comes from the whole sky and throws no shadow. A hollow sees less sky and is a tone darker; a crest sees it all.'),
    's_blue': ('Blue in the shade', 'Light goes into snow and comes out again having lost its red. So shade, hollows and footprints are blue-grey, never neutral grey, never black.'),
    's_kinds': ('Surface kinds: powder, wind crust, packed trail', 'Fresh powder is soft and matt. Where wind took the loose snow a hard crust is left, a touch glossy, with fine ridges along the wind. Trodden snow is denser and a tone darker.'),
    's_contact': ('Contact: things sit in the snow', 'Where a trunk, rock or log meets snow, the snow beside it sees less sky: a soft dark line. Without it things look placed on top.'),
    's_tracks': ('Tracks', 'A footprint is a dent lit only through the snow: blue inside, bluer the deeper. Crumbs of snow lie kicked out at its edge.'),
    's_sparkle': ('Sparkle', 'Snow crystals are tiny mirrors. One flashes only when a small bright light, the crystal and the eye line up: by fire and lamp, almost never under cloud.'),
    's_blown': ('Blown snow', 'In wind the loose top layer streams over the surface ankle high in long thin veils and softens what lies under it. A STILL SHOWS LITTLE OF IT.'),
    's_fire': ('Fire on snow', 'Firelight soaks into snow and wraps round a drift. Right by the fire the snow melts and refreezes into a glazed ring that mirrors the flame.'),
    's_drifts': ('Drift relief (drawn only)', 'Wind never leaves snow flat: it lays long low swells across its path, a few metres apart. Under flat light the troughs read a tone darker.'),
    's_wells': ('Wells and tails at the trunks (drawn only)', 'Wind digs a hollow in front of and round each trunk foot and lays a tail of snow behind it.'),
}


def tile(fn, head, colour=(255, 255, 255)):
    r = rows[fn]
    im = Image.open(os.path.join(r['src'], fn)).convert('RGB').resize((W, H), Image.LANCZOS)
    t = Image.new('RGB', (W, H + BAR), (22, 24, 28)); t.paste(im, (0, BAR)); d = ImageDraw.Draw(t)
    d.text((8, 3), head, font=F1, fill=colour)
    forced = 'clock paused' + (', ' + r['forced'] if r['forced'] else '')
    cam = 'bench camera' if r['cam'] == 'e' else "THE GAME'S CAMERA behind him, HUD off"
    d.text((8, 26), f"{cam} | {CAMS.get(r['cam'], r['cam'])} | {STATE.get(r['state'], r['state'])} | game weather {r['kind']} | {'midnight' if r['time'] == 'night' else 'midday'} | fog {float(r['fog0']):.0f}-{float(r['fog1']):.0f} m | wind {r['wind']} m/s | forced: {forced}", font=F2, fill=(190, 198, 208))
    return t


def sheet(tiles, cols, title, sub, path):
    n = len(tiles); rws = (n + cols - 1) // cols; top = 74
    s = Image.new('RGB', (cols * W, top + rws * (H + BAR)), (12, 13, 16)); d = ImageDraw.Draw(s)
    d.text((10, 6), title, font=F3, fill=(255, 255, 255)); d.text((10, 44), sub, font=F2, fill=(200, 206, 214))
    for i, t in enumerate(tiles): s.paste(t, ((i % cols) * W, top + (i // cols) * (H + BAR)))
    s.save(os.path.join(out, path), optimize=True); print('made', path, s.size)


HDR = 'Stills taken the HDR way, in the real game (seed 1). Textures are not touched: the levers are light and shade only. A proposal: every switch is OFF in the game he plays.'
places = sorted({(r['state'], r['cam']) for r in rows.values()})
for lv, (title, nature) in LEVERS.items():
    ts = []
    for st, cam in places:
        a, b = f'{st}_{cam}_today.png', f'{st}_{cam}_{lv}.png'
        if a in rows and b in rows: ts += [tile(a, 'OFF (today)', (255, 170, 150)), tile(b, f'ON  look.snow_{lv[2:]}', (160, 255, 170))]
    if ts: sheet(ts, 2, f'{title}   [look.snow_{lv[2:]}]', 'In nature: ' + nature + '   ' + HDR, f'lever_{lv[2:]}.png')
ts = []
for st, cam in places:
    a, b = f'{st}_{cam}_today.png', f'{st}_{cam}_snowbest.png'
    if a in rows and b in rows: ts += [tile(a, 'TODAY (every switch off)', (255, 170, 150)), tile(b, 'THE PICK (the snow levers together)', (160, 255, 170))]
if ts: sheet(ts, 2, 'SNOW-LOOK-2: today against the pick, every place', HDR, 'pairs_all.png')
with open(os.path.join(out, 'off_again_check.txt'), 'w') as f:
    for st, cam in places:
        a, b = f'{st}_{cam}_today.png', f'{st}_{cam}_today_again.png'
        if a in rows and b in rows:
            d = ImageChops.difference(Image.open(os.path.join(rows[a]['src'], a)).convert('RGB'), Image.open(os.path.join(rows[b]['src'], b)).convert('RGB')); bb = d.getbbox()
            n = sum(1 for p in d.getdata() if p != (0, 0, 0)) if bb else 0
            f.write(f'{st} {cam}: ' + ('identical, every pixel' if not bb else f'{n} of {d.size[0] * d.size[1]} pixels differ, largest step {max(d.getextrema()[k][1] for k in range(3))} of 255') + '\n')
print(open(os.path.join(out, 'off_again_check.txt')).read())
