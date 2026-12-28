# SYS-LANDMARKS-1: has a daughter a height that a rebel base could look down from? The Level Designer's own rule (density_layers.py): 350 to 600 m away, 20 m higher, at least 30 % of her in free sight.
# run in tools/level/ld_gen8 with LANDS set:   python -B lookouts.py <bio> <stored runs> <out> <seed>
import sys, os, json; sys.path.insert(0, os.getcwd()); A_ = sys.argv[1:]; sys.argv = [sys.argv[0]]+A_
from density_layers import *
s = int(A_[3]); d = field('n', s); c = d['cell']; up = d['up']; L = d['L']; DD = [q for q in json.load(open(f"{A_[1]}/l{s}.json"))["all"] if q["layer"] == "daughter"]
zz, xx = np.indices(L.shape); walk = (d['k'] == 1)&L&(d['icethick'] <= .4)&(d['A'] < 25e4); sl = uniform_filter(d['sl'].reshape(L.shape).astype('f4'), 3); walk &= np.minimum(np.minimum(zz, xx), d['n']-1-np.maximum(zz, xx)) > 20; O = []
for q in DD:
    e = np.hypot(zz-q['at'][0], xx-q['at'][1])*c; m = walk&(sl <= 32)&(e >= 350)&(e <= 600)&(up >= up[tuple(q['at'])]+20); a = np.argwhere(m&(zz%2 == 0)&(xx%2 == 0)); b = 0
    if len(a): a = a[np.argsort(-(up[tuple(a.T)]-.05*e[tuple(a.T)]))[:60]]; b = max(seen(d, i, q['at']) for i in a)
    O.append(dict(at=q['at'], kind=q['kind'], seen=b))
json.dump(O, open(f"{A_[2]}/o{s}.json", "w")); print(s, sum(o['seen'] >= 30 for o in O))
