# LD-GIANT-6: the summit as its own biome, and eight one-of-a-kind boss places, two in each tier. No chance: the same land always gives the same places
import heapq; import numpy as np; from scipy.ndimage import maximum_filter,uniform_filter,gaussian_filter,label,binary_fill_holes,distance_transform_edt as EDT; from scipy.spatial import cKDTree; from landform import forms
BAND=973; RISE=50   # the cliff band is drawn from 985 m over the lowest gap; after the wear its foot lies about here. Its height, m
SUMMIT=50
PLACES={17:('The Cut','cut',50),18:('Still Lake','lake',60),27:('Great Step','shelf',45),28:('Lone Hill','hill',45),37:('Closed Bowl','bowl',35),38:('Wind Gap','pass',35),47:('White Table','table',25),48:('Long Spur','spur',50)}   # code: working name, kind of land, the least a spot must show of it, m. x7 = on the way out, x8 = off the path
FULL={'lake':140,'hill':90,'cut':110,'shelf':110,'bowl':75,'spur':130,'table':70,'pass':90}   # more than this counts no further
GATE1=(800,1400); STEP=1.5; FROM=(0,1900,3200,5000); ROOM=(600,1200,2500); APART=1500; TOUCH=900; OFF=1000; HA=15; WIDE=290; WALK=.6   # WALK = this share of a place must be ground he can walk on, in one piece with its middle; m; OFF = an off-path place lies this far from every walk to a gate and to the summit
def summit(d):   # everything inside the outer foot of the cliff band, in one piece with the top
    c=d['cell']; p=d['S']['peak']; i=(int(p[1]/c),int(p[0]/c)); near=d['L']&(np.hypot(d['X'].reshape(d['L'].shape)-p[0],d['Z'].reshape(d['L'].shape)-p[1])<=520); f=BAND-d['h0']
    def over(h): lab,_=label(near&(d['up']>=h),np.ones((3,3))); return lab==lab[i]
    m=binary_fill_holes(over(f)); top=binary_fill_holes(over(f+RISE)); return m,top,f
def sector(d,z,x):   # six equal sectors round the start; the middle of sector 0 looks at the top
    p=d['S']['peak']; s=d['st']; c=d['cell']; a=np.arctan2((np.asarray(z)+.5)*c-s[1],(np.asarray(x)+.5)*c-s[0])-np.arctan2(p[1]-s[1],p[0]-s[0]); return np.floor(a/(np.pi/3)+.5).astype(int)%6
def way(d,i):   # the shortest walk from the start to a spot, down the walk field
    t=np.where(d['L'],d['t'],np.inf); n=t.shape[0]; z,x=i; o=[(z,x)]
    while t[z,x]>=15:   # a step of the walk field may jump over cells, so look wider until lower ground shows
        for r in(1,3,6,12,24,48):
            a,b=max(0,z-r),max(0,x-r); w=t[a:z+r+1,b:x+r+1]; j=np.unravel_index(w.argmin(),w.shape); j=(a+j[0],b+j[1])
            if t[j]<t[z,x]: break
        else: raise RuntimeError(f'no way home from {i}')
        z,x=j; o.append((z,x))
    return np.array(o)
def grow(d,kind,i,ok,ha=HA):   # the place itself: the ground that belongs to the landform first, never farther than WIDE from its heart, until it holds ha
    c=d['cell']; r=int(WIDE/c)+3; z0,x0=max(0,i[0]-r),max(0,i[1]-r); sl=np.s_[z0:i[0]+r+1,x0:i[1]+r+1]; up=gaussian_filter(d['up'][sl],1.5); ok=ok[sl]; h0=up[i[0]-z0,i[1]-x0]; z,x=np.indices(up.shape); D=np.hypot(z-(i[0]-z0),x-(i[1]-x0))*c; s=uniform_filter(d['sl'].reshape(d['L'].shape)[sl].astype('f4'),5)
    foot=(d['k']==1)[sl]; v={'lake':lambda:EDT(~(d['icethick'][sl]>.4))*c*1.,'hill':lambda:h0-up,'spur':lambda:h0-up,'bowl':lambda:up-h0,'cut':lambda:up-h0,'shelf':lambda:s*4,'table':lambda:s*4,'pass':lambda:np.abs(up-h0)}[kind](); v=v+.22*D+45.*~foot; ok=ok&(D<=WIDE); q=[(0.,i[0]-z0,i[1]-x0)]; got=np.zeros(up.shape,bool); seen=got.copy(); seen[q[0][1:]]=True; left=int(ha*1e4/c/c)
    while q and left:
        _,a,b=heapq.heappop(q); got[a,b]=True; left-=1
        for y,w in((a-1,b),(a+1,b),(a,b-1),(a,b+1)):
            if 0<=y<up.shape[0] and 0<=w<up.shape[1] and ok[y,w] and not seen[y,w]: seen[y,w]=True; heapq.heappush(q,(float(v[y,w]),y,w))
    g=(gaussian_filter(got.astype('f4'),2.2)>.5)&ok; lab,n=label(g); g=lab==np.bincount(lab.ravel())[1:].argmax()+1 if n else got; m=np.zeros(d['L'].shape,bool); m[sl]=binary_fill_holes(g)&ok; return m
def afoot(d,W,i):   # the shortest walk from the start to a spot, on foot all the way
    import cross; from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import dijkstra
    ix,no,r,c,w=cross.edges(W,d['H']); P=dijkstra(coo_matrix((w,(r,c)),shape=(len(ix),)*2).tocsr(),directed=False,indices=no[d['i']],return_predecessors=True)[1]; q=[no[tuple(i)]]
    while P[q[-1]]>=0: q.append(P[q[-1]])
    assert q[-1]==no[d['i']]; return [tuple(map(int,divmod(int(ix[v]),d['n']))) for v in q]
def onfoot(d,g,i):   # the share of a place that he can walk in: one joined piece of ground on foot with the middle in it
    lab,n=label(g&(d['k']==1)); return float((lab==lab[tuple(i)]).sum()/g.sum()) if lab[tuple(i)] else 0.
EYES=24; SEEN=.1; LEAST=25   # from 500 m: how many eyes stand round it; an eye sees it when this share of its ground is in view; the least % of eyes that must
def visible(d,z,x):   # the % of eyes, 1.7 m up and 500 m away all round, that see the middle 400 m of a spot. The count is over the eyes that stand on land
    c=d['cell']; up=d['up']; n=up.shape[0]; a=np.arange(EYES)*2*np.pi/EYES; ez=(z+500/c*np.sin(a)).round().astype(int); ex=(x+500/c*np.cos(a)).round().astype(int); ok=(ez>=0)&(ex>=0)&(ez<n)&(ex<n); ez,ex=ez[ok],ex[ok]; ok=d['L'][ez,ex]; ez,ex=ez[ok],ex[ok]
    if not len(ez): return 0
    i=np.arange(40); r=200/c*np.sqrt((i+.5)/40); f=i*2.39996; pz=np.clip((z+r*np.sin(f)).round().astype(int),0,n-1); px=np.clip((x+r*np.cos(f)).round().astype(int),0,n-1); q=np.linspace(0,1,42)[1:-1][:,None,None]
    Z=(ez[:,None]+(pz-ez[:,None])*q).round().astype(int); X=(ex[:,None]+(px-ex[:,None])*q).round().astype(int); h=up[ez,ex][:,None]+1.7; return round(float(((up[Z,X]<=h+(up[pz,px]+.5-h)*q).all(0).mean(1)>=SEEN).mean()*100))
def spread(v,most,each):   # the best ones, but only a few for each set of sectors, so the search keeps ways that lie apart
    n={}; o=[]
    for u in sorted(v,key=lambda u:-u[0]):
        s=tuple(q[4] for _,q in u[1]); n[s]=n.get(s,0)+1
        if n[s]<=each: o.append(u)
        if len(o)>=most: break
    return o
def eight(d,k,foot,say=False):   # the limits are eased in two steps only if no set of eight fits
    for ease in(1.,.85,.7):
        o,p=pick8(d,k,foot,ease,say)
        if o: [v.update(ease=ease) for v in o.values()]; return o,p
    return o,p
def pick8(d,k,foot,ease,say):   # k = tiers, foot = the summit's mask. Returns the eight spots, or None and why
    c=d['cell']; F=forms(d); t=d['t']; W=d['k']==1; share={n:uniform_filter((k==n).astype('f4'),int(520/c)|1) for n in(1,2,3,4)}; C={}
    for b,(name,kind,least) in PLACES.items():
        least=least*ease
        v=np.where((k==b//10)&W&(share[b//10]>=.6),F[kind],-999.); g=10; n=v.shape[0]//g; w=v[:n*g,:n*g].reshape(n,g,n,g).transpose(0,2,1,3).reshape(n,n,-1); a=w.argmax(-1); u=w.max(-1); zz,xx=np.nonzero(u>=least); pk=np.c_[zz*g+a[zz,xx]//g,xx*g+a[zz,xx]%g]; q=[(min(1.,(v[z,x]-least)/(FULL[kind]-least)),int(z),int(x),float(t[z,x]),int(sector(d,z,x)),float(v[z,x])) for z,x in pk]; q=[u for u in q if b!=17 or GATE1[0]<=u[3]<=GATE1[1]]; q=sorted(q,reverse=True)[:260]; w=[visible(d,u[1],u[2]) for u in q]; C[b]=sorted([(.6*u[0]+.4*min(1,y/70),)+u[1:]+(y,) for u,y in zip(q,w) if y>=LEAST*ease],reverse=True)
        C[b]=[u for u in C[b] if onfoot(d,grow(d,kind,u[1:3],k==b//10),u[1:3])>=WALK]
    if say: print({PLACES[b][0]:len(v) for b,v in C.items()})
    top=d['S']['peak']; top=(int(top[1]/c),int(top[0]/c)); assert np.isfinite(t[top]); e=np.argwhere(W); ways=[way(d,top),afoot(d,W,tuple(e[np.hypot(*(e-top).T).argmin()]))]   # the quickest way to the tower, hands and all, and the walk to the ground on foot nearest to it. Both on every seed
    def fits(o,b,q):
        s=[u[4] for _,u in o]
        if s.count(q[4])>=2: return False
        for a,u in o:
            r=np.hypot(u[1]-q[1],u[2]-q[2])*c
            if r<(APART if a//10==b//10 else TOUCH): return False
        return True
    beam=[(0.,[])]   # the first place should lie on the mountain's side, so that it is on the way out
    for n,b in enumerate((17,27,37,47)):
        new=[]
        for v,o in beam:
            last=o[-1][1][3] if o else 0; lo=max(FROM[n],STEP*last) if n else GATE1[0]; hi=lo+ROOM[n-1] if n else GATE1[1]
            for q in C[b]:
                if lo<=q[3]<=hi and fits(o,b,q): new.append((v+q[0]-.25*(q[3]-lo)/(hi-lo)-(1.5 if b==17 and q[4] in(2,3,4) else 0),o+[(b,q)]))
        beam=spread(new,600,8)
        if not beam: return None,'no gate '+PLACES[b][0]
    best=None; P={}
    for v,o in beam:
        if best and v+4<=best[0]: continue
        for _,q in o:
            if q[1:3] not in P: P[q[1:3]]=way(d,q[1:3])
        T=cKDTree(np.concatenate([P[q[1:3]] for _,q in o]+ways)); cand={}
        for (b,g) in o:
            e=[q for q in C[b+1] if q[3]>=g[3]]
            if e: r=T.query([q[1:3] for q in e])[0]*c; e=[q for q,x in zip(e,r) if x>=OFF]
            cand[b+1]=e[:120]
        part=[(v,o)]
        for b in sorted(cand,key=lambda b:len(cand[b])): part=spread([(u+q[0]-.12*min(1,q[3]/9000),w+[(b,q)]) for u,w in part for q in cand[b] if fits(w,b,q)],150,6)
        for u,w in part:
            if len({q[4] for _,q in w})>=5 and (best is None or u>best[0]): best=(u,w,T); break
    if best is None: return None,'gates fit, the off-path ones do not '+str({PLACES[b][0]:len(v) for b,v in cand.items()})
    return {b:dict(spot=[q[1],q[2]],walk=round(q[3]),sector=q[4],shows=round(q[5]),up=round(float(d['up'][q[1],q[2]])),seen500=q[6],off=round(float(best[2].query(q[1:3])[0]*c))) for b,q in sorted(best[1])},P
