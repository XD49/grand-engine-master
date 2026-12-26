# LD-DENSITY-1: what the walks with the long empty stretches have in common. python walk_why.py <bio> <folder of density_spread.py> [seeds]
import sys,json; _w=sys.argv; import density_spread as Y; from density_spread import *
rows=[]
for s in range(2,51):
    d=field('n',s); T=json.load(open(f'{_w[2]}/s{s}.json')); W=routes(d); k=np.load(f'{_w[1]}/b{s}.npz')['k']; t=np.where((d['k']==1)&d['L'],d['t'],np.inf); w_=np.where(np.isfinite(t),trips(d),0); sl=uniform_filter(d['sl'].reshape(t.shape).astype('f4'),5)
    zz,xx=np.indices(t.shape); D=[q for q in T['after']['all'] if q['layer']=='daughter']
    nd=np.min([np.hypot(zz-q['at'][0],xx-q['at'][1]) for q in D],0)*d['cell']; ok=np.isfinite(t)&(d['icethick']<=.4)&(d['A']<25e4)&(nd>=FARD); flat=ok&(sl<=12)
    for nm,(w,m) in W.items():
        o=dict(s=s,w=nm,min=round(float(m[-1]),1)); R=T['after']['routes'][nm]; P=np.array([q['at'] for q in T['after']['all']],float); I=(np.hypot(w[:,None,0]-P[None,:,0],w[:,None,1]-P[None,:,1])*d['cell']-half(T['after']['all'])<=PASS).any(1)
        a=b=0; r=0
        for i,v in enumerate(I):
            r=0 if v else r+1
            if r>b-a: a,b=i-r+1,i+1
        g=w[a:b].round().astype(int); c=tuple(g.T); o.update(empty=R['empty'],b=T['before']['routes'][nm]['empty'],mv=T['moved']['routes'][nm]['empty'],start=round(float(m[a]),1),end=round(float(m[b-1]),1),last=bool(b>=len(m)-1),tier=round(float(np.mean(k[c])),1),slope=round(float(np.median(sl[c]))),hands=round(100*float((d['k'][c]!=1).mean())),ice=round(100*float((d['icethick'][c]>.4).mean())),trips=round(float(np.median(w_[c]))),dau=round(float(np.median(nd[c]))))
        N=np.zeros(t.shape,bool); r=int(PASS/d['cell'])
        for z,x in g[::10]: N[max(z-r,0):z+r+1,max(x-r,0):x+r+1]|=disc(PASS,d['cell'])[:min(2*r+1,N.shape[0]-z+r),:min(2*r+1,N.shape[1]-x+r)][max(r-z,0):,max(r-x,0):]>0
        o['room']=round(100*float((ok&N).sum()/N.sum())); o['flat']=round(100*float((flat&N).sum()/N.sum())); rows.append(o)
json.dump(rows,open(f'{_w[2]}/why.json','w'))
