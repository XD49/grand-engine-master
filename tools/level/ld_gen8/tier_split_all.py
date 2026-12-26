# LD-TIER-SPLIT-1: tests splits on every seed. python tier_split_all.py <spots> <near> <out> <seed> "14 5 3 2" "13 6 3 2" ...   A split counts as fitting when every tier reaches its number at once. FAR=2000 keeps the new ones that many m from home
import sys,json,os; from tier_split import *
a=sys.argv; s=int(a[4]); D,st=load(a,s); FAR=float(os.environ.get('FAR',0)); h=D['start']; M=build(D,[p for p in cands(D) if np.hypot(p[3]-h[0],p[4]-h[1])*C_>=FAR],st); o={}
for sp in a[5:]:
    q=[int(v)-2 for v in sp.split()]; g,ok=solve(M,q,None,(8,9,10,10),60); n=tiers(g); f=n==q; best=g; cap=None
    if f:   # the most even use of tier 1's two types that still fits
        for cap in range((q[0]+2+1)//2,q[0]+2):
            h,_=solve(M,q,{17:cap-1,18:cap-1},None,30)
            if tiers(h)==q: best=h; break
        else: cap=None
    o[sp]=dict(fits=f,proved=ok,got=[v+2 for v in n],even=cap,types={b:1+sum(p[0]==b for p in best) for b in T8},pick=[[int(p[0]),int(p[3]),int(p[4]),int(p[1]),int(p[2]),round(p[5],2),round(p[6])] for p in best])
json.dump(o,open(f'{a[3]}/s{s}.json','w')); print(s,{k:(v['fits'],v['got'],v['even']) for k,v in o.items()})
