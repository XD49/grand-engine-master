# LD-TIER-SPLIT-1: tier 1 spots of three more landforms (low ridge gap, ledge, lone hill), and for every spot of the old eight types its distance to the ways he walks. python tier1_spots.py <bio> <spots24 folder> <out> <seed>
import sys,json,pickle; a=sys.argv; _A=a[1:]; import numpy as np; src=open('spots24.py',encoding='utf8').read().split('\n',1)[1]
i=src.index('s=int(a[3])'); head,body=src[:i],src[i:]; body=body.replace("open(f'{a[2]}/s{s}.pkl','wb')","open(f'{a[2]}/x{s}.pkl','wb')")
_o=a[2]; seed=a[4]; sys.argv=['x',a[1],a[3],seed]; exec(head); PLACES.clear(); PLACES.update({15:('Low Gap','pass',35),16:('Low Ledge','shelf',45),19:('Low Hill','hill',45)}); E.STEEP=(28,38,15,19); exec(body); a=['x',*_A]
from scipy.spatial import cKDTree
J=json.load(open(f'{a[1]}/b{seed}.json'))['eight']; top=d['S']['peak']; top=(int(top[1]/c),int(top[0]/c)); e=np.argwhere(W); ways=[way(d,top),afoot(d,W,tuple(e[np.hypot(*(e-top).T).argmin()]))]+[way(d,tuple(J[str(b)]['spot'])) for b in(17,27,37,47)]
T=cKDTree(np.concatenate(ways)); D=pickle.load(open(f'{_o}/s{seed}.pkl','rb')); X=pickle.load(open(f'{a[3]}/x{seed}.pkl','rb'))
for C_ in(D['C'],X['C']):
    for v in C_.values():
        for q in v: q['off']=float(T.query((q['z'],q['x']))[0]*c)
assert all(abs(T.query(J[str(b)]['spot'])[0]*c-J[str(b)]['off'])<2 for b in(18,28,38,48)),[(T.query(J[str(b)]['spot'])[0]*c,J[str(b)]['off']) for b in(18,28,38,48)]
D['C'].update(X['C']); D['X']=X['N']; pickle.dump(D,open(f'{a[3]}/s{seed}.pkl','wb')); print(seed,'ok',{b:len(v) for b,v in X['C'].items()})
