"""For each lift (black -> picture) in a grab timeline: how much the Game view changes between the first pictures after it (0 = a frozen picture)."""
import csv, os, sys
import numpy as np
from PIL import Image
def g(d, f): return np.asarray(Image.open(os.path.join(d, f)).convert('L')).astype(np.int16)[132:638, 372:1472]
grab, tag = sys.argv[1], sys.argv[2]
for phase in ['first', 'death', 'altr', 'second']:
    d = os.path.join(grab, tag, phase); c = os.path.join(d, f'{tag}_{phase}_classes.csv')
    if not os.path.exists(c): continue
    rows = list(csv.DictReader(open(c)))
    for i in range(1, len(rows)):
        if rows[i]['cls'] == 'picture' and rows[i - 1]['cls'] in ('black', 'nocam'):
            seq = [r for r in rows[i:i + 6] if r['cls'] == 'picture']
            diffs = [float(np.abs(g(d, seq[k + 1]['file']) - g(d, seq[k]['file'])).mean()) for k in range(len(seq) - 1)]
            print(f"{tag} {phase} lift at {rows[i]['file']}: mean change between the next pictures {', '.join(f'{x:.1f}' for x in diffs)} (0 = the same picture)")
