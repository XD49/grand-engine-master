# LD-CLIFF-3: the cliff line on the round 8 km land. LDGEN2_DATA=<dump folder> python cliff8.py <name> <seeds...>
import sys; _a=sys.argv; sys.argv=[_a[0]]
from check8 import *; from maps import shade; import cliff_kit2 as K2, cliff; from cliff_kit2 import *; from cliff_kit4 import lay; sys.argv=_a
FADE=800.; WANDER=.25; TALL=24.; NG=3
def world8(name,s):
    d=load8(name,s); d['s']=int(s); c=d['cell']; inn=d['E8']>FADE; g=d['H']-d['h0']+W0(d['s'],d['X'],d['Z'])*WANDER
    ix=edt(~inn,return_distances=False,return_indices=True); g=g[ix[0],ix[1]]          # in the band where the land sinks to the storm the line keeps the height it had at the band's inner edge: it runs straight out
    h=np.quantile(g[inn],.125); up=g>=h; up=np.where(inn,up,gaussian_filter(up.astype(float),12)>.5); mn=15000/c**2; L=d['land']   # out in the band no thin spikes
    lab,n=label(up); z=np.bincount(lab.ravel()); up=up&(z[lab]>=mn)
    lab,n=label(~up&L); home=lab==lab.flat[d['i0']]; z=np.bincount(lab.ravel()); pock=(~up)&L&~home&(z[lab]>=mn)
    d.update(h=h,inn=inn,pock=pock,home=home,up=L&~home,g8=g); r=np.maximum(np.abs(g-h),.02); d['rel']=np.where(home|(~L&~up),-r,r); d['sl0']=d['sl'].copy(); return d
STORM=400.
def cost(d,gate=None,bare=None,hands=False,cross=True):
    H=np.maximum(d['H'],d['ice']).ravel(); sl=d['sl'].ravel(); u=d['up'].ravel(); off=(~d['land']).ravel(); z=np.zeros(H.size,bool); G=z if gate is None else gate.ravel(); B=z if bare is None else bare.ravel()
    def f(p,q,L):
        dh=np.abs(H[q]-H[p]); m=np.maximum(sl[p],sl[q]); w=np.where(m<=42,L/FOOT(dh/L),np.where((m<=60)&hands,np.hypot(L,dh)/VB,np.inf)); w=np.where(off[p]|off[q],np.inf,w)
        return np.where(u[p]==u[q],w,np.where(G[p]&G[q],L/FOOT(dh/L)+LIFT/.12/1.75,np.where(B[p]&B[q],np.hypot(L,TALL)/VB,np.inf)))
    return f
def T(d,i,**k): return dijkstra(graph(d,cost(d,**k)),indices=i).reshape(d['up'].shape)/60
def mask(d,P,r):
    B=np.zeros(d['up'].shape,bool)
    for z,x in P: B[max(0,z-r):z+r+1,max(0,x-r):x+r+1]=True
    return B
def edge8(d): return d['home']&binary_dilation(d['up'])
def gates(d,n,taken=()):
    c=d['cell']; q=edge8(d)&(maximum_filter(d['sl'],size=3)<=22)&np.isfinite(d['tfoot'])&(d['W']<=0)&(d['E8']>STORM)&(d['tfoot']*60*1.6>GATE0); C=np.argwhere(q); C=C[np.argsort(d['tfoot'][q])]; g=list(taken); k=len(g)
    for z,x in C:
        if len(g)-k==n: break
        if all(np.hypot(z-a,x-b)*c>GATEGAP for a,b in g): g.append((z,x))
    return g[k:],len(C)
def openfoot(d,wide=300.):   # the open slope: the nearest stretch of the line, 300 m wide, where he can simply walk up; land there stays as it is
    c=d['cell']; e=edge8(d)&(d['E8']>STORM); ok=e&(maximum_filter(d['sl'],size=5)<=25)&(d['W']<=0)&np.isfinite(d['tfoot']); P=np.argwhere(e); from scipy.spatial import cKDTree
    k=cKDTree(P); s=ok[P[:,0],P[:,1]]; r=int(wide/2/c); sh=np.array([s[i].mean() for i in k.query_ball_point(P,r)]); dd=d['tfoot'][P[:,0],P[:,1]]; best=None
    for t in(.9,.8,.7,.6,.5):
        m=(sh>=t)&s&(dd*60*1.6>150)
        if m.any() and (best is None or dd[m].min()<best[1]*.6): i=np.where(m,dd,1e9).argmin(); best=(P[i],dd[i],sh[i])
    z,x=best[0]; Q=[tuple(p) for p in P[np.hypot(P[:,0]-z,P[:,1]-x)<=r]]; return (z,x),mask(d,Q,1),best[2]
def ways(d,g,five,gap=450.,foot=20):   # hand ways: room for the cone, level foot, and ground behind the notch he can walk on, nearest to the crash first
    c=d['cell']; H=d['H']; gz,gx=np.gradient(gaussian_filter(np.where(np.abs(d['rel'])<=.021,0,d['g8']-d['h']),1)); P=np.argwhere(edge8(d)&np.isfinite(d['tfoot'])&(d['D']>BARE0)&(d['W']<=0)&(d['E8']>STORM)); q=P[:,::-1].astype(float); n=np.c_[at(gx,q),at(gz,q)]; n/=np.hypot(*n.T)[:,None]+1e-9; e=np.c_[-n[:,1],n[:,0]]
    f=at(H,q); fs=np.degrees(np.arctan((f-at(H,q-n*14/c))/14)); lv=np.abs(at(H,q+e*8/c)-at(H,q-e*8/c)); a10=at(H,q+n*10/c); bk=at(H,q+n*18/c)-a10; bs=np.degrees(np.arctan((at(H,q+n*30/c)-a10)/20)); wet=at((d['W']>0).astype(float),q-n*10/c)>0
    from scipy.spatial import cKDTree; run5=cKDTree(five).query(q*c)[0]<=8; A=(fs<=foot)&(lv<=2)&~wet; B=A&(bs<=35)&run5; b=[]; tot=len(P); d['cand']=(P[B],n[B]); D=d['D'][P[:,0],P[:,1]]
    for i in np.argsort(D):
        z,x=P[i]
        if B[i] and all(np.hypot(z-u,x-k)*c>gap for u,k,*_ in b) and all(np.hypot(z-u,x-k)*c>250 for u,k in g): b.append((z,x,bs[i],bk[i],*n[i]))
    return b,A.sum()/tot,B.sum()/tot
def around(d,src,**k):   # for every spot of the line: the shortest way from its foot to the land right above it, through the given ways up
    c=d['cell']; e=edge8(d)&(d['E8']>STORM); best=np.full(e.shape,np.inf); top=np.full(e.shape,np.inf)
    for z,x in src:
        t=T(d,z*d['N']+x,**k); u=np.where(d['up'],t,np.inf); n=minimum_filter(u,size=3); best=np.minimum(best,np.where(e,t+n,np.inf))
    return best,e
def version(d,kind,ng):
    N=d['N']; d['tfoot']=T(d,d['i0']); og=None; om=np.zeros(d['up'].shape,bool); tk=[]
    if kind=='open': og,om,sh=openfoot(d); d['osh']=sh; tk=[og]
    g,nc=gates(d,ng,tk); G=mask(d,g,2)|om; y=laid(d,kind,om if kind=='open' else None); b,A,B=ways(d,g+tk,y['five']); W=mask(d,[q[:2] for q in b],1)&~G; tf=T(d,d['i0'],gate=G); th=T(d,d['i0'],gate=G,bare=W,hands=True)
    rf,e=around(d,g+tk,gate=G); rh,_=around(d,g+tk+[q[:2] for q in b],gate=G,bare=W,hands=True); return dict(kind=kind,g=g,og=og,om=om,G=G,b=b,A=A,B=B,W=W,tf=tf,th=th,rf=rf,rh=rh,e=e,nc=nc,lay={k:q for k,q in y.items() if k not in('off','F','five')})
def tell(d,v):
    c=d['cell']; near=d['up']&(d['D']<2000)&(d['sl']<=42)&(d['W']<=0)&np.isfinite(v['tf']); f=v['tf'][near]; h=v['th'][near]; e=v['e']; k=e&np.isfinite(v['rf']); q=v['rf'][k]; kh=e&np.isfinite(v['rh']); w=v['rh'][kh]; n2=k&(d['D']<2000); cut=e&~k
    allup=d['up']&(d['sl']<=42)&(d['E8']>STORM); print(f"  {v['kind']}, gates {len(v['g'])} of {v['nc']} places: min {[round(float(d['tfoot'][z,x]),1) for z,x in v['g']]}"+(f", open slope {d['tfoot'][v['og']]:.1f} min, {d['D'][v['og']]:.0f} m, good on {d['osh']*100:.0f}%, {(v['om']&edge8(d)).sum()*c*.9:.0f} m of line" if v['og'] else '')+f"; cone fits {v['A']*100:.0f}%, with dip and five straight pieces {v['B']*100:.0f}%; hand ways {len(v['b'])}, within 1.5 km {sum(d['D'][q[0],q[1]]<1500 for q in v['b'])}, nearest {[round(d['D'][q[0],q[1]]) for q in v['b'][:3]]}, slope behind {[round(float(q[2])) for q in v['b']]}; land above within 2 km typical foot {np.median(f):.0f} tenth {np.percentile(f,90):.0f} hand {np.median(h):.0f} tenth {np.percentile(h,90):.0f}, saves5 {((f-h)>=5).mean()*100:.0f}%; walk-round on foot: middle {np.median(q):.0f}, longest {q.max():.0f}, longest within 2 km {v['rf'][n2].max():.0f} min; with hands middle {np.median(w):.0f} longest {w.max():.0f}, within 2 km {v['rh'][kh&(d['D']<2000)].max():.0f}; line cells with no way round {cut.sum()/e.sum()*100:.0f}%; land above on foot {np.isfinite(v['tf'][allup]).mean()*100:.0f}%, hand {np.isfinite(v['th'][allup]).mean()*100:.0f}%",flush=True)
def line8(d,skip=None):   # the line as runs of points 8 m apart, cut where the land ends and, for the open version, where the open slope is
    ps,_=trace(d,d['rel'].copy(),d['up']); keep=[]
    for p in ps:
        ok=at(d['E8'],p)>0
        if skip is not None: ok&=at(skip.astype(float),p)<.5
        i=np.flatnonzero(np.diff(np.r_[0,ok.astype(int),0])); keep+=[p[a:b] for a,b in zip(i[::2],i[1::2]) if b-a>=6]
    return keep
def runs(y,m=2.):   # level runs: how often the pieces must step up or down, if a run may drift 2 m
    n=i=0
    while i<len(y):
        k=i+1
        while k<len(y) and np.ptp(y[i:k+1])<=m: k+=1
        i=k; n+=1
    return n
def pieces(d,ps):   # Art's kit laid on it: 8 m pieces, turns of 45 degrees, the middle case of LD-CLIFF-2
    c=d['cell']; n=k=st=0; off=[]; F=[]; O=[]
    for p in ps:
        o,e,q=lay(p*c,5,6.); y=at(np.maximum(d['H'],d['ice']),o/c); n+=len(o)-1; k+=q; off+=list(e); F+=list(np.abs(np.diff(y))); st+=runs(y)-1; O.append(o)
    return n,k,st,np.array(off),np.array(F),O
def straights(d,O):   # middles of runs of five pieces in one straight line: a hand way and two plain pieces on each side need that
    g=[]
    for o in O:
        t=np.diff(o,axis=0); a=np.round(np.degrees(np.arctan2(t[:,1],t[:,0]))/45); m=(o[1:]+o[:-1])/2; g+=[m[i] for i in range(2,len(a)-2) if (a[i-2:i+3]==a[i]).all()]
    return np.array(g)
def laid(d,kind,skip):
    L=d.setdefault('laid',{})
    if kind not in L:
        ps=line8(d,skip); n,k,st,off,F,O=pieces(d,ps); L[kind]=dict(km=sum(map(len,ps))*8/1000,n=n,corners=k/n,steps=st,off=off,F=F,five=straights(d,O),band=(at(d['E8'],np.concatenate(ps))<STORM).mean())
    return L[kind]
if __name__=='__main__':
    import pickle,json
    for s in _a[2:]:
        d=world8(_a[1],s); c=d['cell']; print('== seed',s); V={}
        for kind in('closed','open'):
            for ng in((3,4,5) if kind=='closed' else (2,3)):
                v=version(d,kind,ng); tell(d,v); V[kind,ng]=v
        for kind,y in d['laid'].items(): print(f"  line {kind}: {y['km']:.1f} km, {y['band']*100:.0f}% of it in the last 400 m before the storm; {y['n']} columns, corners {y['corners']*100:.0f}%, off the line med {np.median(y['off']):.1f} 95% {np.percentile(y['off'],95):.1f}, step places {y['steps']}, ground changes over 0.5 m on {(y['F']>.5).mean()*100:.0f}% of joins",flush=True)
        pickle.dump({k:{a:b for a,b in v.items()} for k,v in V.items()},open(f"{DATA}/cliff8_{s}.pkl",'wb'))
