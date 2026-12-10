"""TEX-2 part 2: labelled sheets from AnimCheck.CheckDensity's raw crops.
usage: python tex2_sheets.py <reports/playtest/2026-12-10_tex2>
per object: (a) | (b) at 3 m 1440p, (a) 5 m 1080p | play look 5 m 1080p, and a x2 nearest crop of the 3 m 1440p middle;
plus overview.jpg (every object, (a) review 3 m 1080p)."""
import csv, os, sys
from PIL import Image, ImageDraw, ImageFont

root = sys.argv[1]; raw = os.path.join(root, 'raw')
items = {}
for r in csv.DictReader(open(os.path.join(root, 'items.tsv'), encoding='utf8'), delimiter='\t'):
    items.setdefault(r['item'], {})[r['mode']] = r
shots = list(csv.DictReader(open(os.path.join(root, 'shots.tsv'), encoding='utf8'), delimiter='\t'))
try: font = ImageFont.truetype('arial.ttf', 22); small = ImageFont.truetype('arial.ttf', 18)
except OSError: font = small = ImageFont.load_default()

def shot(item, mode, look, dist, res):
    for s in shots:
        if s['item'] == item and s['mode'] == mode and s['look'] == look and s['dist'] == dist and s['res'] == res:
            return Image.open(os.path.join(raw, s['file'] + '.png')).convert('RGB')

def label(it, m):
    r = items[it][m]
    t = f"({m}) {r['tex']} px, {r['px_m']} px/m"
    if r['short'] == '1': t += f"  -  needs {r['want']} px, source has {r['have']}"
    return t

def fit(im, w, h):
    s = min(w / im.width, h / im.height); return im.resize((max(1, int(im.width * s)), max(1, int(im.height * s))), Image.LANCZOS)

def cell(im, w, h, text, warn=False):
    c = Image.new('RGB', (w, h + 34), (24, 24, 24)); f = fit(im, w, h); c.paste(f, ((w - f.width) // 2, 34 + (h - f.height) // 2))
    ImageDraw.Draw(c).text((8, 6), text, fill=(255, 190, 100) if warn else (235, 235, 235), font=small); return c

def save(im, name): im.save(os.path.join(root, name), quality=88)

body = None
order = []
for s in shots:
    if s['item'] not in order: order.append(s['item'])
for n, it in enumerate(order):
    a3 = shot(it, 'a', 'review', '3', '1440'); b3 = shot(it, 'b', 'review', '3', '1440')
    a5 = shot(it, 'a', 'review', '5', '1080'); p5 = shot(it, 'a', 'play', '5', '1080')
    same = items[it]['a']['tex'] == items[it]['b']['tex']
    W, H = 960, 600
    sheet = Image.new('RGB', (2 * W, 60 + 2 * (H + 34)), (12, 12, 12)); d = ImageDraw.Draw(sheet)
    head = f"{it}: source {items[it]['a']['source']} px = {items[it]['a']['px_m_at_source']} px/m (p10-p90 {items[it]['a']['p10']}-{items[it]['a']['p90']})   |   character 1024 px = 328 px/m (target 330)"
    if same: head += "   |   (a) = (b): same texture, nothing to upscale from"
    d.text((10, 16), head, fill=(255, 255, 255), font=font)
    sheet.paste(cell(a3, W, H, label(it, 'a') + '   review light, 3 m, 1440p', items[it]['a']['short'] == '1'), (0, 60))
    sheet.paste(cell(b3, W, H, label(it, 'b') + '   review light, 3 m, 1440p', items[it]['b']['short'] == '1'), (W, 60))
    sheet.paste(cell(a5, W, H, '(a) review light, 5 m, 1080p'), (0, 60 + H + 34))
    sheet.paste(cell(p5, W, H, '(a) play look, 5 m, 1080p'), (W, 60 + H + 34))
    key = f"{n}_{''.join(ch if ch.isalnum() else '_' for ch in it)}"
    save(sheet, f"sheet_{key}.jpg")
    # x2 nearest: the middle half of the 3 m 1440p frame (character and the near side of the prop)
    w, h = a3.size; c = a3.crop((w // 4, h // 4, w * 3 // 4, h * 3 // 4)); c = c.resize((c.width * 2, c.height * 2), Image.NEAREST)
    save(c, f"x2_{key}.jpg")
# overview
tw, th = 640, 400; cols = 4; rows = (len(order) + cols - 1) // cols
ov = Image.new('RGB', (cols * tw, rows * (th + 34)), (12, 12, 12))
for n, it in enumerate(order):
    r = items[it]['a']
    t = f"{it}: {r['tex']} px, {r['px_m']} px/m" + (f" (needs {r['want']})" if r['short'] == '1' else '')
    ov.paste(cell(shot(it, 'a', 'review', '3', '1080'), tw, th, t, r['short'] == '1'), ((n % cols) * tw, (n // cols) * (th + 34)))
save(ov, 'overview.jpg')
print('sheets', len(order))
