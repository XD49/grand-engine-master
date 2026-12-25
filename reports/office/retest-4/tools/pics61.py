"""OFFICE-RETEST-4: read the outside pictures of the Unity window (grab61/<tag>/<phase>/) into a timeline.
Each picture is classed by its Game view (the editor's Game tab, found by its fixed place in this layout) and the Play button:
  opening   - Unity's small start window, not the editor yet
  edit      - the editor, Play not on (the Play button grey)
  nocam     - Play on, the Game view black with the editor's own grey 'Display 1 / No cameras rendering'
  black     - Play on, the Game view black (words on it are measured: their brightest pixels, and how many)
  picture   - Play on, a picture of the world (mean brightness given)
python pics61.py <grabdir> <tag>  -> prints segments; writes <tag>_<phase>_classes.csv next to the pictures
"""
import csv, os, sys
import numpy as np
from PIL import Image

GX0, GX1, GY0, GY1 = 372, 1472, 132, 638          # the Game view in a 1936x1048 window (found from the pictures; checked by eye)
NOCAM = (780, 1060, 340, 400)                      # where 'No cameras rendering' sits


def classify(path):
    im = Image.open(path).convert('RGB'); a = np.asarray(im).astype(np.int16)
    if a.shape[0] < 1000 or a.shape[1] < 1900:
        return dict(cls='opening', mean=-1, black=-1, words_px=0, words_max=0, words_p95=0, words_mean=0)
    pb = a[60:76, 924:942].reshape(-1, 3).mean(axis=0)
    playing = pb[2] - pb[0] > 15                     # the Play button turns blue
    g = a[GY0:GY1, GX0:GX1].mean(axis=2)
    blackfrac = float((g < 12).mean()); mean = float(g.mean())
    lit = g[g > 40]
    words = dict(words_px=int(lit.size), words_max=int(lit.max()) if lit.size else 0,
                 words_p95=int(np.percentile(lit, 95)) if lit.size else 0, words_mean=round(float(lit.mean()), 1) if lit.size else 0)
    if not playing:
        cls = 'edit'
    elif blackfrac > 0.97:
        x0, x1, y0, y1 = NOCAM
        c = a[y0:y1, x0:x1].mean(axis=2)
        # the editor's 'No cameras rendering' is grey-white text in the middle, about 1500-1700 bright pixels there, none elsewhere
        cls = 'nocam' if 1200 < (c > 150).sum() < 2200 and words['words_px'] < 4000 and 200 <= words['words_max'] <= 255 and _nocam_shape(a) else 'black'
    else:
        cls = 'picture'
    return dict(cls=cls, mean=round(mean, 1), black=round(blackfrac * 100, 1), **words)


def _nocam_shape(a):
    # two lines of text: 'Display 1' around y 340-358 and 'No cameras rendering' around y 368-392, both centred on x ~922
    g = a[330:400, 760:1090].mean(axis=2) > 150
    rows = g.sum(axis=1)
    top = rows[5:30].sum(); bot = rows[35:65].sum()
    return top > 150 and bot > 300


def run(grab, tag):
    out = []
    for phase in ['first', 'death', 'altr', 'second']:
        d = os.path.join(grab, tag, phase); idx = os.path.join(d, 'index.csv')
        if not os.path.exists(idx):
            continue
        rows = list(csv.DictReader(open(idx, encoding='utf-8-sig')))
        res = []
        for r in rows:
            f = r['file']
            if not f or not f.endswith('.png'):
                res.append(dict(wall=int(r['wall_ms']), file=f, cls='none', hung=r['hung'])); continue
            c = classify(os.path.join(d, f)); c.update(wall=int(r['wall_ms']), file=f, hung=r['hung']); res.append(c)
        with open(os.path.join(d, f'{tag}_{phase}_classes.csv'), 'w', newline='', encoding='utf-8') as fh:
            w = csv.DictWriter(fh, fieldnames=['wall', 'file', 'cls', 'mean', 'black', 'words_px', 'words_max', 'words_p95', 'words_mean', 'hung'])
            w.writeheader(); [w.writerow({k: x.get(k, '') for k in w.fieldnames}) for x in res]
        # segments
        seg = []
        for x in res:
            if seg and seg[-1]['cls'] == x['cls']:
                s = seg[-1]; s['end'] = x['wall']; s['n'] += 1; s['last'] = x['file']
                if x['cls'] == 'black': s['wmax'] = max(s['wmax'], x.get('words_max', 0)); s['wp95'].append(x.get('words_p95', 0)); s['wpx'].append(x.get('words_px', 0))
                if x.get('hung') == 'True': s['hung'] += 1
            else:
                seg.append(dict(cls=x['cls'], start=x['wall'], end=x['wall'], n=1, first=x['file'], last=x['file'], wmax=x.get('words_max', 0), wp95=[x.get('words_p95', 0)], wpx=[x.get('words_px', 0)], hung=1 if x.get('hung') == 'True' else 0))
        for s in seg:
            extra = ''
            if s['cls'] == 'black':
                extra = f"; words: brightest {s['wmax']}, 95th pct of lit pixels {min(s['wp95'])}-{max(s['wp95'])}, lit pixels {min(s['wpx'])}-{max(s['wpx'])}"
            out.append(f"{tag} {phase:6s} {s['cls']:8s} {s['start']} .. {s['end']}  ({(s['end'] - s['start']) / 1000:6.2f} s, {s['n']} pictures, {s['first']} .. {s['last']}{', window hung in ' + str(s['hung']) if s['hung'] else ''}){extra}")
    return out


if __name__ == '__main__':
    for line in run(sys.argv[1], sys.argv[2]):
        print(line)
