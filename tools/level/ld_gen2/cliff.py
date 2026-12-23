# LD-CLIFF-1: the first cliff line, its gates (on foot), the bare-hand ways and what climbing gear saves. python cliff.py -> numbers
import sys; from rocks import *
SHARE=.125  # the line sits so that this share of the land lies under it: the edge of the first of the eight heat steps
LIFT=18.    # everything above the line stands this much higher, m
GATES=3; GATE0=700.; GATEGAP=900.   # walking gates: how many, the nearest one this far on foot, this far apart
BAREGAP=450.; BARE0=250.           # bare-hand ways: one per this much of the line; none this near to the start
VB,VG=.84,.84                      # climbing, m/s: CLIMB-1c measured 12.9 m up on a full bar at 6.5 stamina a second; the low band runs at the same rate
FOOT=lambda t:1.75*np.exp(-1.6*t)
def wander(s,x,z): return (field(s,x,z,420.)-.5)*36+(field(s+50,x,z,130.)-.5)*12
def line(d,share=SHARE):
    g=d['H']-d['h0']+wander(d['s'],d['X'],d['Z']); h=np.quantile(g,share); up=g>=h
    L,n=label(up); z=np.bincount(L.ravel()); 
    for k in range(1,n+1):
        if z[k]*d['cell']**2<15000: up[L==k]=False          # no crumbs above
    L,n=label(~up); i=d['i0']; home=L==L.ravel()[i]
    z=np.bincount(L.ravel())
    for k in range(1,n+1):
        if z[k]*d['cell']**2<15000 and k!=L.ravel()[i]: up[L==k]=True
    return h,up,home,g-h
def times(d,up,gate=None,bare=None,gear=False,hands=True,lift=LIFT):
    H=(d['H']+up*lift).ravel(); sl=d['sl'].ravel(); u=up.ravel(); H0=d['H'].ravel()
    G=np.zeros(H.size,bool) if gate is None else gate.ravel(); B=np.zeros(H.size,bool) if bare is None else bare.ravel()
    def f(p,q,L):
        dh=np.abs(H0[q]-H0[p]); t=dh/L; m=np.maximum(sl[p],sl[q]); w=np.where(m>42,np.hypot(L,dh)/VB if hands else np.inf,L/FOOT(t))
        x=u[p]!=u[q]; tot=np.hypot(L,np.abs(H[q]-H[p])); g=G[p]&G[q]; b=B[p]&B[q]
        return np.where(~x,w,np.where(g,w+lift/.12/1.75,np.where(b,tot/VB,tot/VG+20 if gear else np.inf)))   # a gate = a ramp of about 7 deg more; gear: 20 s of rests
    return f
def spots(d,up,home):
    c=d['cell']; e=home&binary_dilation(up); t,pr=dijkstra(graph(d,times(d,up,hands=False)),indices=d['i0'],return_predecessors=True); t=t.reshape(up.shape); d['tfoot']=t
    # gates: where the ground at the line is gentle on both sides, wide valleys first
    gentle=(maximum_filter(d['sl'],size=3)<=22); q=e&gentle&np.isfinite(t)&(d['W']<=0); M=60/FOOT(0)
    dist=t*1.6; C=np.argwhere(q&(dist>GATE0)); C=C[np.argsort([dist[z,x] for z,x in C])] if len(C) else C; g=[]
    for z,x in C:
        if all(np.hypot(z-a,x-b)*c>GATEGAP for a,b in g): g.append((z,x))
        if len(g)==GATES: break
    gate=np.zeros(up.shape,bool)
    for z,x in g: gate[max(0,z-2):z+3,max(0,x-2):x+3]=True
    ok=e&np.isfinite(t)&(d['D']>BARE0)&(d['sl']<=60)&~gate; above=binary_dilation((d['sl']<=42)&up); ok&=above; b=[]
    C=np.argwhere(ok); R=np.array([h01(d['s'],x,z,9) for z,x in C]); vis=np.array([d['v'][z,x] for z,x in C])
    for z,x in C[np.argsort(-R)]:
        if all(np.hypot(z-a,x-k)*c>BAREGAP for a,k in b) and all(np.hypot(z-a,x-k)*c>250 for a,k in g): b.append((z,x))
    bare=np.zeros(up.shape,bool)
    for z,x in b: bare[max(0,z-1):z+2,max(0,x-1):x+2]=True
    return g,b,gate,bare
def world(s):
    d=prep(s); h,up,home,rel=line(d); g,b,gate,bare=spots(d,up,home); d.update(h=h,up=up,home=home,rel=rel,g=g,b=b,gate=gate,bare=bare)
    for k,a in(('foot',dict(gate=gate,hands=False)),('hand',dict(gate=gate,bare=bare)),('gear',dict(gate=gate,bare=bare,gear=True))):
        t,p=dijkstra(graph(d,times(d,up,**a)),indices=d['i0'],return_predecessors=True); d['t_'+k]=t.reshape(up.shape)/60; d['p_'+k]=p
    d['t_now']=dijkstra(graph(d,times(d,up*False,hands=False)),indices=d['i0']).reshape(up.shape)/60
    return d
if __name__=='__main__':
  for s in(1,2,3):
    d=world(s); c=d['cell']; e=d['home']&binary_dilation(d['up']); u=d['up']; D=d['D']; near=u&(D<2000)&(d['sl']<=42)&(d['W']<=0); X,Z=d['X'],d['Z']; st=d['start']
    print(f"seed {s}: line {d['h']:.0f} m over the start; home side {d['home'].mean()*100:.0f}% of the land ({d['home'].sum()*c*c/1e6:.1f} km2), pockets {((~u)&~d['home']).mean()*100:.1f}%; line {e.sum()*c*.9/1000:.1f} km; nearest {D[e].min():.0f}, median {np.median(D[e]):.0f}; on it slope med {np.median(d['sl'][e]):.0f}")
    print('  gates (E,N,walk min):',[(round(X[z,x]-st[0]),round(Z[z,x]-st[1]),round(d['t_foot'][z,x],1)) for z,x in d['g']],' bare ways',len(d['b']),'within 1.5 km',sum(D[z,x]<1500 for z,x in d['b']))
    n=near; f,a,g,now=[d['t_'+k][n] for k in('foot','hand','gear','now')]
    print(f"  ground above within 2 km {n.sum()*c*c/1e6:.2f} km2: on foot today {np.isfinite(now).mean()*100:.0f}%, with line on foot {np.isfinite(f).mean()*100:.0f}%, + bare {np.isfinite(a).mean()*100:.0f}%, + gear {np.isfinite(g).mean()*100:.0f}%")
    k=np.isfinite(f); print(f"  median min: today {np.median(now[np.isfinite(now)]):.0f}, foot {np.median(f[k]):.0f}, hand {np.median(a[k]):.0f}, gear {np.median(g[k]):.0f}; saves>=5: hand {(f-a)[k].__ge__(5).mean()*100:.0f}%, gear {(f-g)[k].__ge__(5).mean()*100:.0f}%, gear over hand>=5 {(a-g)[np.isfinite(a)].__ge__(5).mean()*100:.0f}%")
    lo=d['home']&(D<2000); print(f"  Watcher sees below {d['v'][lo].mean()*100:.0f}%, above {d['v'][n].mean()*100:.0f}%")
    fo=np.isfinite(d['t_foot'])&u; print(f"  foot-only: share of ALL land above reachable {fo.sum()/u.sum()*100:.0f}%")
