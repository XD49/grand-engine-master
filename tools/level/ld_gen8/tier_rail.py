# LD-TIER-SPLIT-1: rails and patrol cover for the splits. python tier_rail.py <bio> <foundry> <splits folder> <out> <seed> "14 5 3 2" ...   'now' = today's 24
import sys,json; _r=sys.argv; sys.argv=['x','a','b']; from foundry import *
import foundry; foundry.RAIL='25'
s=int(_r[5]); d=field('n',s); c=d['cell']; L=d['L']; K=np.load(f'{_r[1]}/b{s}.npz')['k']; near=json.load(open(f'{_r[1]}/near{s}.json')); fo=json.load(open(f'{_r[2]}/f{s}.json')); gate=tuple(fo['gate']); st=d['i']; zz,xx=np.indices(L.shape); D0=np.hypot(zz-st[0],xx-st[1])*c; ln=linetree(d,gate); o={}; H=json.load(open(f'{_r[3]}/s{s}.json'))
def tohome(line): q=np.array(line,float); m=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))]; x=np.arange(0,m[-1]+.5,.5); return float(np.hypot(np.interp(x,m,q[:,0])-st[0],np.interp(x,m,q[:,1])-st[1]).min()*c)
for sp in ['now']+_r[6:]:
    if sp=='now': g={r['b']:r['at'] for r in near}
    elif not H[sp]['fits']: continue
    else:
        g={r['b']:r['at'] for r in near if r['b']<100}; n={}
        for p in sorted(H[sp]['pick'],key=lambda p:p[6]): n[p[0]]=n.get(p[0],0)+1; g[p[0]+100*n[p[0]]]=[p[1],p[2]]
    U=np.zeros(L.shape,bool)
    for a in g.values(): U|=np.hypot(zz-a[0],xx-a[1])*c<=800
    hd={b:float(np.hypot(a[0]-st[0],a[1]-st[1])*c) for b,a in g.items()}; r=dict(n=len(g),at={str(b):[int(v) for v in a] for b,a in g.items()},**{f'home{q}':round(100*float((U&L&(D0<=q)).sum()/(L&(D0<=q)).sum()),1) for q in(1000,2000)},land=round(100*float((U&L).sum()/L.sum()),1),tier1=round(100*float((U&L&(K==1)).sum()/(L&(K==1)).sum()),1),nearest=sorted(round(v) for v in hd.values())[:4],under2=sum(v<2000 for v in hd.values()))
    most={}
    for b,a in g.items():
        v=ln(a)
        if v is not None: most[b]=float(np.hypot(*np.diff(v,axis=0).T).sum()*c)+300
    R=rails25(d,gate,{b:a for b,a in g.items() if b in most},most); lm=np.zeros(L.shape,bool)
    for v in R.values(): q=np.array(v['line']); m=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))]; x=np.arange(0,m[-1],.7); lm[tuple(np.stack([np.interp(x,m,q[:,0]),np.interp(x,m,q[:,1])]).round().astype(int))]=True
    r.update(rails=len(R),norail=[int(b) for b in g if b not in R],rail_km=round(float(length(lm)*c/1000),1),rail_home=round(min(tohome(v['line']) for v in R.values())),climb={str(b):v['climb'] for b,v in R.items()},over15_km=round(sum(float((np.abs(np.diff(v['bed']))>1.5).sum())/100 for v in R.values()),2),line={str(b):v['line'] for b,v in R.items()},mast={str(b):ln(a)[::4].tolist() for b,a in g.items() if b in most}); o[sp]=r
json.dump(o,open(f'{_r[4]}/r{s}.json','w')); print(s,{k:{q:v[q] for q in('n','home1000','home2000','under2','rails','rail_km','rail_home')} for k,v in o.items()})
