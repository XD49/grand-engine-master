# LD-REBUILD-3: how tall a stack must be to show from 12 of 24 sides at 500 m, and what the masts and the rail add. Clear day, bare land
# LDGEN2_DATA=<lands> python stack_height.py <biome cache> <foundry cache> <out.json> <seeds...>
import sys,json; _h=sys.argv; sys.argv=['x','a','b']; import numpy as np; from biomes12 import field; from eight import PLACES; from scipy.ndimage import map_coordinates
TIP=5.; MAST=30.; GAP=200.; R=500.   # MY PICKS: the top TIP m must show before a man notices it; a mast is MAST m tall, one each GAP m
def ring(d,m):   # 24 eyes, R m from a point given in cells; None where the point has no land
    c=d['cell']; o=[]
    for a in np.arange(24)*np.pi/12:
        z,x=m[0]+R/c*np.sin(a),m[1]+R/c*np.cos(a); o.append((int(round(z)),int(round(x))) if 0<=z<d['n']-1 and 0<=x<d['n']-1 and d['L'][int(round(z)),int(round(x))] else None)
    return o
def need(d,e,p):   # how high over the ground at p a point must be for the eye at e to see it: the steepest ground between them, drawn on to p
    c=d['cell']; up=d['up']; D=float(np.hypot(p[0]-e[0],p[1]-e[1])); n=max(60,int(D*c/4)); q=np.linspace(0,1,n+2)[1:-1]; q=q[(1-q)*D>1.]; ez=float(up[e])+1.7; h=map_coordinates(up,[e[0]+(p[0]-e[0])*q,e[1]+(p[1]-e[1])*q],order=1,mode='nearest'); g=float(map_coordinates(up,[[p[0]],[p[1]]],order=1)[0])
    return max(0.,float(((h-.3-ez)/q).max())+ez-g) if len(q) else 0.
def tall(N,k):   # the height at which k of the sides see the top TIP m; None = never
    v=sorted(x for x in N if x is not None); return round(v[k-1]+TIP,1) if len(v)>=k else None
def along(L,step,c):   # points each `step` m down a line of cells
    L=np.array(L,float); s=np.r_[0,np.cumsum(np.hypot(*np.diff(L,axis=0).T))*c]; q=np.arange(0,s[-1],step); return np.c_[np.interp(q,s,L[:,0]),np.interp(q,s,L[:,1])]
def one(bio,fo,s):
    d=field('n',s); c=d['cell']; B=np.load(f'{bio}/b{s}.npz')['B']; o=json.load(open(f'{fo}/f{s}.json')); r={}; walk=(d['k']==1)&np.isfinite(d['t'])
    for b in map(int,o['daughters']):
        at=np.array(o['daughters'][str(b)]['at'],float); m=B==b; z,x=np.nonzero(m); mid=(float(z.mean()),float(x.mean())); E=ring(d,at); N=[None if e is None else need(d,e,at) for e in E]; v=dict(at=at.tolist(),sides=sum(e is not None for e in E),need=[None if n is None else round(n,1) for n in N],tall6=tall(N,6),tall12=tall(N,12),shows={h:sum(n is not None and n+TIP<=h for n in N) for h in(12,30,45,60,80)})
        # the same from the 24 eyes round the middle of the PLACE: stack, masts, rail
        G=[e for e in ring(d,mid)]; see=lambda P,h:[any(need(d,e,p)+TIP<=h for p in P if np.hypot(*(np.array(p)-mid))*c<=600) if e else False for e in G]
        hi=np.unravel_index(np.where(m&walk,d['up'],-1e9).argmax(),m.shape); ml=o['mast'].get(str(b)); rl=o['rail'].get(str(b)); w={f'stack{h}':see([at],h) for h in(12,30,45,60)}
        w['top_mast']=see([hi],MAST); LM=[tuple(map(float,q)) for q in along(ml['line'] if np.hypot(*(np.array(ml['line'][0])-at))<np.hypot(*(np.array(ml['line'][-1])-at)) else ml['line'][::-1],GAP,c)[1:] if np.hypot(*(q-mid))*c<=600] if ml else []; w['masts']=see(LM,MAST)
        if rl:   # the rail's own bed, each 10 m, with a 4 m wagon on it; the bed may lie in a cut or on a pylon
            L=np.array(rl['line'],float); q=np.linspace(0,1,len(rl['bed'])); s_=np.r_[0,np.cumsum(np.hypot(*np.diff(L,axis=0).T))]; s_=s_/s_[-1]; P=np.c_[np.interp(q,s_,L[:,0]),np.interp(q,s_,L[:,1])]; lift=np.array(rl['bed'])-np.array(rl['ground']); j=np.flatnonzero(np.hypot(*(P-mid).T)*c<=600)[::3]
            w['rail']=[bool(e) and sum(need(d,e,P[i])<=lift[i]+4 for i in j)>=2 for e in G]   # at least two points 30 m apart: a piece of line, not a dot
        else: w['rail']=[False]*24
        w['top+stack30']=[a or b_ for a,b_ in zip(w['top_mast'],w['stack30'])]; w['masts+stack30']=[a or b_ for a,b_ in zip(w['masts'],w['stack30'])]; w['all']=[any(t) for t in zip(w['top_mast'],w['masts'],w['stack30'])]
        v['place']={k:sum(map(bool,t)) for k,t in w.items()}; v['top']=[int(t) for t in hi]; v['masts_at']=LM; v['eyes']={k:[int(bool(u)) for u in w[k]] for k in('stack30','top_mast','masts','rail')}; v['top_from_daughter_m']=round(float(np.hypot(*(np.array(hi)-at))*c)); v['top_over_daughter_m']=round(float(d['up'][hi]-d['up'][tuple(at.astype(int))])); r[b]=v
    return r
if __name__=='__main__':
    O={s:one(_h[1],_h[2],int(s)) for s in _h[4:]}; json.dump(O,open(_h[3],'w'))
    for s,r in O.items():
        for b,v in r.items(): print(s,PLACES[b][0],'6:',v['tall6'],'12:',v['tall12'],v['shows'],v['place'],v['top_from_daughter_m'],v['top_over_daughter_m'])
