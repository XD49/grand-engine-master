# How high the land is and how long the walk up is, on the 15 worlds of LD-ABOVE-2 (the Level Designer's saved files, read only). His walking speeds, no cliffs and no locks in the way: so the shortest it can be. Run: python -B land.py <folder with above2_*.pkl>
import sys,glob,pickle,json,os,re; import numpy as np
R='D:/Game Dev/Dopamine Factory/tools/level/'; sys.path[:0]=[R+'ld_gen8',R+'ld_gen2']; src=sys.argv[1]; here=os.path.dirname(os.path.abspath(__file__)); sys.argv=['x','','']
from cliff import *
HS=(25,50,100,175,275,400,560,700,740); out={}
for p in sorted(glob.glob(src+'/above2_*.pkl'),key=lambda p:int(re.findall(r'_(\d+)\.pkl',p)[0])):
    d=pickle.load(open(p,'rb'))['d']; H=np.asarray(d['H'])-d['h0']; u=np.zeros(H.shape,bool); i=d['i0']
    t=dijkstra(graph(d,times(d,u,hands=True)),indices=i).reshape(H.shape)/60; f=dijkstra(graph(d,times(d,u,hands=False)),indices=i).reshape(H.shape)/60
    g=lambda t,h:round(float(t[(H>=h)&np.isfinite(t)].min()),1) if ((H>=h)&np.isfinite(t)).any() else None
    out[str(d['s'])]=dict(top=round(float(H.max())),foot={h:g(f,h) for h in HS},hands={h:g(t,h) for h in HS},under={h:round(float((H<h).mean()*100)) for h in HS}); print(d['s'],out[str(d['s'])],flush=True)
json.dump(out,open(here+'/land.json','w'))
for k in('foot','hands','under'): print(k,{h:(min(v),round(float(np.median(v))),max(v)) if None not in(v:=[o[k][h] for o in out.values()]) else (v.count(None),'cannot') for h in HS})
