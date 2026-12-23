# LD-CLIFF-1: can the first coal lie below the line and be reached on foot with the sledge? python cliff_coal.py
from cliff import *
for s in(1,2,3):
    d=prep(s); h,up,home,rel=line(d); st=d['sl'].ravel(); u=up.ravel(); w=d['W'].ravel(); c=d['cell']; H=d['H'].ravel()
    for cap in(10,16,20):
        f=lambda p,q,L:np.where((np.maximum(st[p],st[q])<=cap)&~u[p]&~u[q]&(w[p]<=0)&(w[q]<=0),L,np.inf)
        t=dijkstra(graph(d,f),indices=d['i0']); D=d['D'].ravel(); k=np.isfinite(t)
        far=k&(t>=400)&(t<=1500); print(s,'cap',cap,'reached below the line %.2f km2, farthest path %.0f m; 400-1500 m out by path: %.2f km2; near a foot of the cliff (<40 m) there: %d cells'%(k.sum()*c*c/1e6,t[k].max(),far.sum()*c*c/1e6,(far&(edt(~up).ravel()*c<40)).sum()))
