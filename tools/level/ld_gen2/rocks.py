# LD-ROCK-1 (cover): the rule for rocks to hide behind. python rocks.py  -> numbers; rocks_draw.py draws. LDGEN2_DATA = the dump folder.
# Everything comes from hash(seed, cell, try): no order, no memory, so a cell can be made alone.
import sys; from crash4 import *
SPRINT=45.; CELL=64.; TRIES=4; SPACE=62.; FIELD=140.; BARE=.70; START=100.; ROAD=12.
def h01(*a):   # a plain integer hash, 0..1
    v=2166136261
    for q in a: v=((v^(int(q)&0xffffffff))*16777619)&0xffffffff; v^=v>>13; v=(v*1540483477)&0xffffffff; v^=v>>15
    return v/4294967296.
def field(s,x,z,L=FIELD):   # smooth value noise from the seed: high = kept bare
    gx,gz=x/L,z/L; i,j=np.floor(gx).astype(int),np.floor(gz).astype(int); u,w=gx-i,gz-j; u,w=u*u*(3-2*u),w*w*(3-2*w)
    T={}
    f=np.vectorize(lambda a,b:T.setdefault((a,b),h01(s,a,b,77)))
    return (f(i,j)*(1-u)+f(i+1,j)*u)*(1-w)+(f(i,j+1)*(1-u)+f(i+1,j+1)*u)*w
def roads(d):   # the sled road does not exist yet: the gentlest lines from the start to 1500 m in three directions stand in for it
    st=d['sl'].ravel(); wt=d['W'].ravel(); rd=lambda p,q,L:L*(1+np.where(np.maximum(st[p],st[q])>16,40,0)+np.where(np.maximum(wt[p],wt[q])>0,40,0)); t,pr=dijkstra(graph(d,rd),indices=d['i0'],return_predecessors=True); D=d['D'].ravel(); A=np.arctan2(d['Z'].ravel()-d['start'][1],d['X'].ravel()-d['start'][0]); m=np.abs(D-1500)<40; o=[]
    for _ in range(3):
        far=np.ones(len(D),bool)
        for a in o: far&=np.abs(np.angle(np.exp(1j*(A-a[1]))))>1.2
        w=np.where(m&far,t,np.inf)
        if not np.isfinite(w.min()): break
        i=w.argmin(); o.append((path(pr,i),A[i]))
    return [a[0] for a in o]
def place(d,sleeper=None,keep=()):
    N,c=d['N'],d['cell']; s=d['s']; W=N*c; v=d['v']; X,Z=d['X'],d['Z']; rm=np.zeros((N,N),bool)
    for r in roads(d): rm.ravel()[r]=True
    dr=edt(~rm)*c; wet=edt(d['W']<=0)*c; cr=edt(d['A']<1.5e6)*c; F=field(s,X,Z); d['F'],d['dr']=F,dr
    ok=v&(d['dc']>SPRINT)&(d['sl']<=25)&(d['D']>START)&(dr>ROAD)&(wet>12)&(cr>12)&(F<BARE)
    if sleeper is not None: ok&=np.hypot(X-sleeper[0],Z-sleeper[1])>28
    d['okr']=ok; n=int(np.ceil(W/CELL)); C={}
    for cz in range(n):
        for cx in range(n):
            for k in range(TRIES):
                x,z=(cx+h01(s,cx,cz,k,1))*CELL,(cz+h01(s,cx,cz,k,2))*CELL; i,j=int(z/c),int(x/c)
                if i<N and j<N and ok[i,j]: C.setdefault((cx,cz),[]).append((h01(s,cx,cz,k,3),x,z))
    P=np.array([q for l in C.values() for q in l]); R=np.array([(9.,*q) for q in keep]).reshape(-1,3); left=P
    for rnd in range(3):   # three rounds: a spot stays if no better spot is within SPACE and nothing kept earlier is
        from scipy.spatial import cKDTree
        if len(R): left=left[cKDTree(R[:,1:]).query(left[:,1:])[0]>SPACE]
        if not len(left): break
        t=cKDTree(left[:,1:]); K=[i for i,nn in enumerate(t.query_ball_point(left[:,1:],SPACE)) if left[i,0]>=left[nn,0].max()]; R=np.vstack([R,left[K]]); left=np.delete(left,K,0)
    return R
def after(d,R):
    from scipy.spatial import cKDTree
    q=cKDTree(R[:,1:]).query(np.c_[d['X'].ravel(),d['Z'].ravel()])[0].reshape(d['X'].shape); return np.minimum(d['dc'],q)
# ---- one rock group and its shadow. A rock = a cone stump: base ellipse, top 62% of it. (x across the eye line, y away from the eye)
def shadow(rocks,elev,pts=(1.6,.9),step=.1):
    g=np.arange(-9,9.01,step); x,y=np.meshgrid(g,g); hid=np.ones(x.shape,bool); t=np.tan(np.radians(elev)); solid=np.zeros(x.shape,bool)
    def inside(x,y,h):
        o=np.zeros(x.shape,bool)
        for rx,ry,H,w,dp in rocks:
            k=1-.38*np.clip(h/H,0,1); o|=(h<=H)&(((x-rx)/(w/2*k))**2+((y-ry)/(dp/2*k))**2<1)
        return o
    solid=inside(x,y,np.zeros_like(x)+.05)
    for p in pts:
        b=np.zeros(x.shape,bool)
        for r in np.arange(0,11,.05): b|=inside(x,y-r,p+r*t*np.ones_like(x))
        hid&=b
    return x,y,hid&~solid,solid
GROUPS={'A tall stone':[(0,0,3.5,4.4,3.2),(-3.4,.9,2.0,2.4,2.2),(3.2,1.8,1.1,1.6,1.4)],'A low wall':[(-1.7,0,3.0,3.8,3.),(2.1,.4,2.6,3.4,2.6),(4.9,1.2,1.1,1.5,1.3)],'A giant':[(0,0,4.0,5.0,3.8),(3.7,1.2,1.5,2.0,1.8)]}
def hop(d,S,R):   # the longest single run he must make from the sleeper to the crash field, going from cover to cover the best way
    from scipy.sparse.csgraph import minimum_spanning_tree; from scipy.spatial.distance import cdist
    v=d['v']; e=(~v)&(edt(~v)*d['cell']<15)&(d['D']<900)&(d['sl']<=42); P=np.vstack([[S],np.c_[d['X'][e],d['Z'][e]],R[:,1:][np.hypot(R[:,1]-d['start'][0],R[:,2]-d['start'][1])<900] if len(R) else np.zeros((0,2))]); s=np.array(d['start'])
    q=cdist(P,P); lo=np.full(len(P),np.inf); lo[0]=0; done=np.zeros(len(P),bool); fr=-np.ones(len(P),int)
    end=np.maximum(np.hypot(P[:,0]-s[0],P[:,1]-s[1])-100,0); best=np.inf; bi=0
    while True:
        i=np.where(done,np.inf,lo).argmin()
        if done[i] or not np.isfinite(lo[i]) or lo[i]>=best: break
        done[i]=True; t=max(lo[i],end[i])
        if t<best: best=t; bi=i
        n=np.maximum(lo[i],q[i]); m=n<lo; lo[m]=n[m]; fr[m]=i
    c=[bi]
    while fr[c[-1]]>=0: c.append(fr[c[-1]])
    return best,P[c[::-1]]
RUN=57.
def mend(d,S,R,most=6):   # the way home from the first sleeper: a rock in the middle of the longest run, till no run is over one sprint
    X,Z=d['X'],d['Z']; s=np.array(d['start']); ok=(d['sl']<=30)&(d['dr']>ROAD)&(edt(d['W']<=0)*d['cell']>12)&(edt(d['A']<1.5e6)*d['cell']>12)&(np.hypot(X-S[0],Z-S[1])>28)&(d['D']>START); add=[]
    first=hop(d,S,R)[0]
    for _ in range(most):
        b,P=hop(d,S,R)
        if b<=RUN: break
        u=(s-P[-1])/np.hypot(*(s-P[-1])); P=np.vstack([P,P[-1]+u*max(np.hypot(*(s-P[-1]))-100,0)]); L=np.hypot(*np.diff(P,axis=0).T); i=L.argmax(); m=(P[i]+P[i+1])/2; t=np.where(ok,np.hypot(X-m[0],Z-m[1]),1e9); j=t.argmin(); q=(X.flat[j],Z.flat[j])
        if t.min()>25: break
        add.append(q); R=np.vstack([R,(9.,*q)])
    return first,b if b<=RUN else hop(d,S,R)[0],add,R
def seedplan(s):
    d=prep(s); p=plan(d); S=p['S']; R=place(d,S); f,l,add,R=mend(d,S,R); d['runs']=(hop(d,S,np.zeros((0,3)))[0],f,l); return d,p,S,add,R
if __name__=='__main__':
    for k,g in GROUPS.items(): print(k,[(e,round(float(shadow(g,e)[2].sum()*.01),1)) for e in(20,25,30,35)])
    for s in(1,2,3):
        d,p,S,keep,R=seedplan(s); a=after(d,R); z=(d['D']<1000)&(d['sl']<=30)&(d['W']<=0)&d['v']; z2=(d['sl']<=30)&(d['W']<=0)&d['v']; r1=(np.hypot(R[:,1]-d['start'][0],R[:,2]-d['start'][1])<1000).sum(); el=np.degrees(np.arctan2(d['E'][2]-d['H'],np.hypot(d['X']-d['E'][0],d['Z']-d['E'][1])))
        from scipy.spatial import cKDTree
        nn=cKDTree(R[:,1:]).query(R[:,1:],k=2)[0][:,1]; b=d['D']<1000; W=d['N']*d['cell']; ds=np.hypot(R[:,1]-S[0],R[:,2]-S[1]).min()
        e_=el[z]; print(f"seed {s}: groups {r1} / {len(R)} in the whole map; cover {(d['dc'][z]<=45).mean()*100:.0f} -> {(a[z]<=45).mean()*100:.0f} (whole map {(d['dc'][z2]<=45).mean()*100:.0f} -> {(a[z2]<=45).mean()*100:.0f}); bare fields {(d['F'][z]>=BARE).mean()*100:.0f}%; farthest from cover {d['dc'][z].max():.0f} -> {a[z].max():.0f}; spacing median {np.median(nn):.0f}, 5-95% {np.percentile(nn,[5,95]).round()}; Watcher sees {d['v'][b].mean()*100:.1f}% in 1 km, minus rock shadow {r1*10/(b.sum()*d['cell']**2)*100:.2f}%; angle {np.percentile(e_,[5,50,95]).round()}; longest run home: today, rule, mended {[round(float(q)) for q in d['runs']]}; nearest group to the sleeper {ds:.0f}; added {[(round(q[0]-d['start'][0]),round(q[1]-d['start'][1])) for q in keep]}")
