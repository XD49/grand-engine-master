# Walker gate (PlaygroundClimb.Gate): compares a run's red lines with the named list walker_known.txt.
# Usage: python -B walker_reds.py <gate log or result txt> [more runs ...]
# A file name with 'walkoff' is a run with the free climb off, with 'walkon' a run with it on; the list says which lines belong to which.
# A red line's key is its name and its words with every number taken out, so a measured value that moves a little is the same line.
# Prints, per run: known reds seen, known reds NOT seen (gone or flipped), and NEW reds (not on the list). Exit 1 if any run has a new red.
import re, sys, os
HERE = os.path.dirname(os.path.abspath(__file__))
def key(l):
    l = re.sub(r'^.*?FAIL\s+', '', l.strip())
    i = l.find('): '); j = l.find(': ')
    if i >= 0: name, rest = l[:i + 1], l[i + 3:]
    elif j >= 0: name, rest = l[:j], l[j + 2:]
    else: name, rest = l, ''
    return name + ' | ' + re.sub(r'-?\d+(\.\d+)?', 'N', rest)
def reds(path):
    out = {}
    for l in open(path, encoding='utf-8', errors='replace'):
        if 'FAIL' in l and 'GATE FAILED' not in l: out.setdefault(key(l), l.strip())
    return out
def known():
    k = {}
    for l in open(os.path.join(HERE, 'walker_known.txt'), encoding='utf-8'):
        l = l.rstrip('\n')
        if not l or l.startswith('#'): continue
        cls, when, kk = l.split('\t', 2); k[kk] = (cls, when)
    return k
if __name__ == '__main__':
    K = known(); bad = 0
    for p in sys.argv[1:]:
        R = reds(p); new = [k for k in R if k not in K]; mode = 'off' if 'walkoff' in os.path.basename(p) else 'on' if 'walkon' in os.path.basename(p) else ''
        gone = [k for k in K if k not in R and K[k][0] != 'FLIP' and (not mode or K[k][1] in ('both', mode))]; seen = [k for k in R if k in K]
        by = {}
        for k in seen: by[K[k][0]] = by.get(K[k][0], 0) + 1
        print(f'{p}: {len(R)} red; on the list {len(seen)} ({", ".join(f"{c} {n}" for c, n in sorted(by.items()))}); NEW {len(new)}; listed but not red here {len(gone)}')
        for k in new: print('   NEW   ' + R[k][:260])
        for k in gone: print(f'   not red here ({K[k][0]}, {K[k][1]})   ' + k[:200])
        bad += len(new)
    sys.exit(1 if bad else 0)
