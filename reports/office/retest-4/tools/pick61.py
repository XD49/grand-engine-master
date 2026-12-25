"""Pick the outside pictures to keep for the page: around each black (the picture before, its first, middle and last picture, the first picture after and 1 s after).
Cropped to the Game view and the Play button row (x 372-1472, y 56-638), so no other part of the desktop or the editor is kept."""
import csv, os, sys, shutil
from PIL import Image
grab, tag, out = sys.argv[1], sys.argv[2], sys.argv[3]
os.makedirs(out, exist_ok=True); lines = []
for phase in ['first', 'death', 'altr', 'second']:
    d = os.path.join(grab, tag, phase); c = os.path.join(d, f'{tag}_{phase}_classes.csv')
    if not os.path.exists(c): continue
    rows = list(csv.DictReader(open(c))); shutil.copy(c, os.path.join(out, f'{phase}_classes.csv'))
    keep = {}
    for i, r in enumerate(rows):
        if r['cls'] == 'black' and (i == 0 or rows[i - 1]['cls'] != 'black'):
            j = i
            while j + 1 < len(rows) and rows[j + 1]['cls'] == 'black': j += 1
            if i > 0: keep[i - 1] = 'before the black'
            keep[i] = 'the first black'; keep[(i + j) // 2] = 'the middle of the black'; keep[j] = 'the last black'
            # each change of the words inside the black
            for k in range(i + 1, j + 1):
                if abs(int(rows[k]['words_px'] or 0) - int(rows[k - 1]['words_px'] or 0)) > 100: keep.setdefault(k, 'the words change')
            if j + 1 < len(rows): keep[j + 1] = 'the first picture after the black'
            if j + 4 < len(rows): keep[j + 4] = 'about 1 s after the black'
    for i in sorted(keep):
        r = rows[i]
        if not r['file'].endswith('.png'): continue
        name = f"{phase}_{r['file'][:4]}_{r['cls']}.png"
        Image.open(os.path.join(d, r['file'])).crop((372, 56, 1472, 638)).save(os.path.join(out, name), optimize=True)
        lines.append(f"{name}\t{r['wall']}\t{keep[i]}\tclass {r['cls']}, mean {r['mean']}, black {r['black']}%, lit words px {r['words_px']}, brightest {r['words_max']}, window hung {r['hung']}")
open(os.path.join(out, 'pictures.txt'), 'w', encoding='utf-8').write('file\twall_ms\twhy kept\twhat it shows (measured)\n' + '\n'.join(lines) + '\n')
print(tag, len(lines), 'pictures')
