# LD-GIANT-6: the summit as its own biome, and eight one-of-a-kind boss places, two in each tier. No chance: the same land always gives the same places
import heapq; import numpy as np; from scipy.ndimage import map_coordinates,maximum_filter,minimum_filter,uniform_filter,gaussian_filter,label,binary_fill_holes,distance_transform_edt as EDT; from scipy.spatial import cKDTree; from landform import forms
BAND=973; RISE=50   # the cliff band is drawn from 985 m over the lowest gap; after the wear its foot lies about here. Its height, m
SUMMIT=50
PLACES={17:('The Cut','cut',50),18:('Still Lake','lake',60),27:('Great Step','shelf',45),28:('Lone Hill','hill',45),37:('Closed Bowl','bowl',35),38:('Wind Gap','pass',35),47:('White Table','table',25),48:('Long Spur','spur',50)}   # code: working name, kind of land, the least a spot must show of it, m. x7 = on the way out, x8 = off the path
BASE=tuple(PLACES); AGAIN=int(__import__('os').environ.get('AGAIN',2))   # LD-DAUGHTERS-24, decided 26 Dec: three of each type. AGAIN = how many more of each after the first eight, 0 = the old eight. Code + 100 is the second, + 200 the third
PLACES.update({b+100*n:PLACES[b] for n in(1,2) for b in BASE}); tier=lambda b:b%100//10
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
def bent(g,ok):   # the place's own edge without long straight runs, so that the finished map leaves it as it is
    from border_straight import unstraight; w=max(g.shape)+12; B=np.zeros((w,w),'i2'); k=np.zeros((w,w),'i1'); s=np.s_[6:6+g.shape[0],6:6+g.shape[1]]; k[s]=ok; B[s]=np.where(g,2,1)*ok; return (unstraight(B,k,say=False)==2)[s]
def grow(d,kind,i,ok,ha=HA):   # the place itself: the ground that belongs to the landform first, never farther than WIDE from its heart, until it holds ha
    c=d['cell']; r=int(WIDE/c)+3; z0,x0=max(0,i[0]-r),max(0,i[1]-r); sl=np.s_[z0:i[0]+r+1,x0:i[1]+r+1]; up=gaussian_filter(d['up'][sl],1.5); ok=ok[sl]; h0=up[i[0]-z0,i[1]-x0]; z,x=np.indices(up.shape); D=np.hypot(z-(i[0]-z0),x-(i[1]-x0))*c; s=uniform_filter(d['sl'].reshape(d['L'].shape)[sl].astype('f4'),5)
    foot=(d['k']==1)[sl]; v={'lake':lambda:EDT(~(d['icethick'][sl]>.4))*c*1.,'hill':lambda:h0-up,'spur':lambda:h0-up,'bowl':lambda:up-h0,'cut':lambda:up-h0,'shelf':lambda:s*4,'table':lambda:s*4,'pass':lambda:np.abs(up-h0)}[kind](); v=v+.22*D+45.*~foot; ok=ok&(D<=WIDE); q=[(0.,i[0]-z0,i[1]-x0)]; got=np.zeros(up.shape,bool); seen=got.copy(); seen[q[0][1:]]=True; left=int(ha*1e4/c/c)
    while q and left:
        _,a,b=heapq.heappop(q); got[a,b]=True; left-=1
        for y,w in((a-1,b),(a+1,b),(a,b-1),(a,b+1)):
            if 0<=y<up.shape[0] and 0<=w<up.shape[1] and ok[y,w] and not seen[y,w]: seen[y,w]=True; heapq.heappush(q,(float(v[y,w]),y,w))
    g=(gaussian_filter(got.astype('f4'),2.2)>.5)&ok; lab,n=label(g); g=lab==np.bincount(lab.ravel())[1:].argmax()+1 if n else got; g=binary_fill_holes(g)&ok; m=np.zeros(d['L'].shape,bool); m[sl]=bent(g,ok); return m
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
MOUTH=((150.,690.),(20.,1050.)); TOPWALL=40   # the mother's wall: the pocket's lower end in the massif's own axes; m of wall
HOLD=600; EDGE=300; SEEN500=25; SPUR=.8   # Not decided. LEAD'S PICKS, the first two: no DAUGHTER within HOLD m of the mother's gate, and no edge of her PLACE within EDGE m (a place that breaks it is dropped and the landform's next best ground is taken). The LEVEL DESIGNER'S OWN, the last two: at least SEEN500 % of the eyes at 500 m see the finished place; Long Spur is at least SPUR walkable
SIDES=(80,40,120); SHORE=200; FLAT=8; STEEP=(28,38)   # squares, m; a daughter may stand up to SHORE m beside her place when the place has no square within FLAT m, or only squares too near the gate; STEEP: these two get a cut flat step inside the place
HOMEOUT=float(__import__('os').environ.get('HOMEOUT',900))   # LEAD'S PICK, not decided: no daughter's middle stands within HOMEOUT m of home (straight). Patrols go 800 m, so 100 m is spare. 0 = off
RIVER=float(__import__('os').environ.get('RIVER',25))   # LEAD'S PICK: no river bed under the levelled 40 m of a daughter. A river drains this many ha or more (the game's own limit). Her free 80 m may touch one. 0 = off
def riverfree(d,s):   # spots whose 5 x 5 cells, 49 m, hold no river bed
    if not RIVER: return np.ones(d['H'][s].shape,bool)
    return ~maximum_filter(d['A'][s]>=RIVER*1e4,5)
def mothergate(d):
    if '_gate' not in d: d['_gate']=dam(d)[3]
    return d['_gate']
def stand(d,b,g,free,k,spot):   # where a daughter stands: the flattest dry square of 80 m on foot, all of it HOLD m or more from the mother's gate. g = her place, free = ground beside it she may take, k = 1 on foot
    b=b%100; c=d['cell']; r=int((WIDE+SHORE+160)/c); z0,x0=max(0,spot[0]-r),max(0,spot[1]-r); s=np.s_[z0:spot[0]+r+1,x0:spot[1]+r+1]; H=d['H'][s]; L=d['L'][s]; m0=g[s]&L; out=EDT(~m0)*c; m1=m0|((out<=SHORE)&L&free[s]); firm=d['icethick'][s]<=.4; gate=mothergate(d); zz,xx=np.indices(H.shape); far=np.hypot(zz+z0-spot[0],xx+x0-spot[1])*c; hold=np.where(np.hypot(zz+z0-d['i'][0],xx+x0-d['i'][1])*c>=HOMEOUT,np.hypot((xx+x0+.5)*c-gate[0],(zz+z0+.5)*c-gate[1]),-1.)
    o={}; at=None; walk=(k[s]==1)&riverfree(d,s)
    for w in SIDES:
        q=int(round(w/c))|1; step=maximum_filter(H,q)-minimum_filter(H,q); best=None
        for n,m in enumerate((m1,) if b==18 else (m0,m1)):
            dry=m&firm&walk; whole=uniform_filter((m&firm).astype('f4'),q); ok=dry&(whole>=.9)&(hold>=HOLD+w*.71); v=np.where(ok,step+.01*far,np.inf); i=np.unravel_index(v.argmin(),v.shape)
            if np.isfinite(v[i]) and (best is None or v[i]<best[0]): best=(float(v[i]),i,float(step[i]))
            if best and (best[2]<=FLAT or b in STEEP): break
        o['kept' if w==80 else f'kept{w}']=best is not None; o[w]=round(best[2],1) if best else None
        if w==80 and best: i=best[1]; at=[int(i[0]+z0),int(i[1]+x0)]; o['beside']=round(float(out[i]))
    return at,o
def dam(d,TOPWALL=TOPWALL):   # the wall stands across the pocket's lower end, where the gap between ground TOPWALL m higher on both sides is narrowest
    C=d['n']*d['cell']/2; p=d['S']['peak']; a=np.arctan2(p[1]-C,p[0]-C); ca,sa=np.cos(a),np.sin(a); f=lambda q:np.stack([C+1700*ca+q[...,0]*sa-q[...,1]*ca,C+1700*sa-q[...,0]*ca-q[...,1]*sa],-1); c=d['cell']; h=lambda P:map_coordinates(d['up'],[P[:,1]/c-.5,P[:,0]/c-.5],order=1,mode='nearest')
    A,B=map(np.array,MOUTH); t=(B-A)/np.hypot(*(B-A)); nn=np.array((-t[1],t[0])); best=None; q=np.arange(-700,701,5.)
    for along in np.arange(0,261,10.):
        for tilt in(-.35,-.17,0,.17,.35):
            m=nn*np.cos(tilt)+t*np.sin(tilt); P=f(B+t*along+q[:,None]*m); y=h(P); mid=np.flatnonzero(np.abs(q)<=180); j=mid[y[mid].argmin()]; l=np.flatnonzero(y[:j]>=y[j]+TOPWALL); r=np.flatnonzero(y[j:]>=y[j]+TOPWALL)
            if len(l) and len(r):
                w=(j+r[0]-l[-1])*5.
                v=w if w>=200 else 200+3*(200-w)   # a gorge under 200 m is no fortress wall
                if best is None or v<best[-1]: best=(w,P[l[-1]],P[j+r[0]],P[j],float(y[j]),along,f(B+t*(along+60)+q[j]*nn)-f(B+t*along+q[j]*nn),v)
    return (*best[:-1],TOPWALL) if best else (dam(d,TOPWALL-5) if TOPWALL>15 else None)   # if the valley sides are lower, the wall is lower
def seen(d,g):   # the % of 24 eyes, 1.7 m up, 500 m from the middle of a finished place, that see a tenth of its ground or more
    c=d['cell']; up=d['up']; z,x=np.nonzero(g); cz,cx=z.mean(),x.mean(); pick=np.linspace(0,len(z)-1,60).astype(int); o=[]; q=np.linspace(0,1,52)[1:-1][:,None]
    for a in np.arange(24)*np.pi/12:
        ez,ex=cz+500/c*np.sin(a),cx+500/c*np.cos(a)
        if not(0<=ez<g.shape[0]-1 and 0<=ex<g.shape[1]-1) or not d['L'][int(ez),int(ex)]: continue
        h=up[int(ez),int(ex)]+1.7; H=up[(ez+(z[pick]-ez)*q).round().astype(int),(ex+(x[pick]-ex)*q).round().astype(int)]; o.append((H<=h+(up[z[pick],x[pick]]+.5-h)*q).all(0).mean()>=SEEN)
    return round(float(np.mean(o))*100) if o else 0
def fit(d,b,g,i,free,see,spur):   # None if the finished place breaks a rule; or else what it loses: ground he cannot walk, and a daughter's ground that climbs more than FLAT m
    b=b%100; f=onfoot(d,g,i); q=mothergate(d); z,x=np.nonzero(g); c=d['cell']
    if np.hypot((x+.5)*c-q[0],(z+.5)*c-q[1]).min()<EDGE: return None
    if f<(spur if b==48 else WALK) or seen(d,g)<see: return None
    o=stand(d,b,g,free,np.where(np.isfinite(d['t']),d['k'],0),i)[1]
    return (1-f)+(0 if b in STEEP else min(.8,.03*max(0,o[80]-FLAT))) if o['kept'] else None
def broken(d,B):   # the places of a finished map that no longer keep the rules they were picked by. The second and third of a type are held to their own floor, and every daughter to the least spacing
    o=[(b,*map(int,v['spot'])) for b,v in d['eight'].items() if not (B[tuple(v['spot'])]==b and fit(d,b,B==b,v['spot'],beside(B,b),*(TRY[v['step']][2:] if b<100 else LOW[2:])) is not None)]
    if o or not AGAIN: return o
    kw=np.where(np.isfinite(d['t']),d['k'],0); at={b:stand(d,b,B==b,beside(B,b),kw,v['spot'])[0] for b,v in d['eight'].items()}
    return [(b,*map(int,d['eight'][b]['spot'])) for b in at if b>=100 and any(np.hypot(at[b][0]-u[0],at[b][1]-u[1])*d['cell']<NEARMID-1 and (a<100 or a<b) for a,u in at.items() if a!=b)]
def beside(B,b): return (B>0)&~np.isin(B,[*PLACES,SUMMIT])&((B//10==tier(b))|(b%100==18))   # ground of no other place, in the same tier; the lake's shore may be of any tier
def spread(v,most,each):   # the best ones, but only a few for each set of sectors, so the search keeps ways that lie apart
    n={}; o=[]
    for u in sorted(v,key=lambda u:-u[0]):
        s=tuple(q[4] for _,q in u[1]); n[s]=n.get(s,0)+1
        if n[s]<=each: o.append(u)
        if len(o)>=most: break
    return o
TRY=((1.,260,SEEN500,SPUR),(.85,260,SEEN500,SPUR),(.7,260,SEEN500,SPUR),(.7,900,SEEN500,SPUR),(.7,900,18,.7),(.7,900,12,.6))   # share of the landform's least, spots looked at, view from 500 m, Long Spur's walking. The 600 m from a daughter to the mother's gate is never eased
_FIRST={}
def eight(d,k,foot,say=False):
    key=(tuple(d['i']),tuple(d['S']['peak']),tuple(sorted(u for u in d.get('ban',()) if u[0]<100)))
    if key not in _FIRST: _FIRST[key]=_eight(d,k,foot,say)
    o,p=_FIRST[key]; return (o and {b:dict(v) for b,v in o.items()}),p
def _eight(d,k,foot,say=False):   # the next step is taken only if no set of eight fits
    for n,(ease,pool,see,spur) in enumerate(TRY):
        o,p=pick8(d,k,foot,ease,say,pool,see,spur)
        if o: [v.update(ease=ease,step=n) for v in o.values()]; return o,p
    return o,p
def pick8(d,k,foot,ease,say=False,pool=260,see=SEEN500,spur=SPUR):   # k = tiers, foot = the summit's mask. Returns the eight spots, or None and why
    c=d['cell']; F=forms(d); t=d['t']; W=d['k']==1; share={n:uniform_filter((k==n).astype('f4'),int(520/c)|1) for n in(1,2,3,4)}; C={}
    for b in BASE:
        name,kind,least=PLACES[b]; least=least*ease
        v=np.where((k==b//10)&W&(share[b//10]>=.6),F[kind],-999.); g=10; j=((v.shape[0]-1224)//2)%g; n=(v.shape[0]-j)//g; w=v[j:j+n*g,j:j+n*g].reshape(n,g,n,g).transpose(0,2,1,3).reshape(n,n,-1); a=w.argmax(-1); u=w.max(-1); zz,xx=np.nonzero(u>=least); pk=np.c_[j+zz*g+a[zz,xx]//g,j+xx*g+a[zz,xx]%g]; q=[(min(1.,(v[z,x]-least)/(FULL[kind]-least)),int(z),int(x),float(t[z,x]),int(sector(d,z,x)),float(v[z,x])) for z,x in pk]; q=[u for u in q if b!=17 or GATE1[0]<=u[3]<=GATE1[1]]; q=sorted(q,reverse=True)[:pool]; w=[visible(d,u[1],u[2]) for u in q]; C[b]=sorted([(.6*u[0]+.4*min(1,y/70),)+u[1:]+(y,) for u,y in zip(q,w) if y>=LEAST*ease],reverse=True)
        w=[(u,fit(d,b,grow(d,kind,u[1:3],k==b//10),u[1:3],(k==b//10) if b!=18 else k>0,see,spur)) for u in C[b] if (b,u[1],u[2]) not in d.get('ban',())]; C[b]=sorted([(float(u[0])-y,)+u[1:] for u,y in w if y is not None],reverse=True)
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

LOW=(.4,.4,12,.6)   # the second and third of a type may show this share of their landform's least, in ground that is this share their own tier's, seen by this % of eyes at least, Long Spur this walkable. Each step down costs score, so better ground is always taken first
APARTD=(1200,1050,900); NEARMID=900; TOUCHP=1600   # LD-DAUGHTERS-24, the LEVEL DESIGNER'S PICKS: two daughters stand this far apart at least; two places' middles; under this the patrols of two daughters meet, and the set loses a little
def choose(C,first,c,width=240,only=90,D=1200,want=2):   # C: {type: [(score,z,x,az,ax,...)]}, first: the eight that stand, as (z,x,az,ax). Two more of each type. The scarcest type goes first; a slot nobody fits stays empty and costs 10. The same input always gives the same set
    fz=np.array(first,float); R={}
    for b,v in C.items():
        o=[]; cell=set()
        for q in sorted(v,key=lambda q:(-round(q[0],6),q[1],q[2])):
            if (np.hypot(*(fz[:,2:]-q[3:5]).T)*c).min()<D or (np.hypot(*(fz[:,:2]-q[1:3]).T)*c).min()<NEARMID: continue
            h=(int(q[3])//20,int(q[4])//20)   # one of each 200 m square is enough
            if h in cell: continue
            cell.add(h); o.append(q)
        R[b]=o
    al=[(b,q) for b in sorted(R,key=lambda b:(len(R[b]),b)) for q in R[b][:only]]; st={}; en={}
    for i,(b,q) in enumerate(al): st.setdefault(b,i); en[b]=i+1
    n=len(al)
    if n:
        P=np.array([q[1:5] for _,q in al],float); w=np.array([q[0] for _,q in al]); at=np.hypot(P[:,None,2]-P[None,:,2],P[:,None,3]-P[None,:,3])*c; md=np.hypot(P[:,None,0]-P[None,:,0],P[:,None,1]-P[None,:,1])*c; ok=(at>=D)&(md>=NEARMID); near=.15*np.maximum(0,1-(at-D)/max(1,TOUCHP-D)); near[at>=TOUCHP]=0; w=w-.15*(np.hypot(P[:,None,2]-fz[None,:,2],P[:,None,3]-fz[None,:,3])*c<TOUCHP).sum(1)
    beam=[(0.,(),np.ones(n,bool),np.zeros(n))]
    for b in sorted(R,key=lambda b:(len(R[b]),b)):
        for slot in range(want):
            new=[]
            for v,o,free,cost in beam:
                new.append((v-10,o,free,cost,-1))
                if b in st:
                    lo=st[b] if not o or al[o[-1]][0]!=b else o[-1]+1
                    for i in range(lo,en[b]):
                        if free[i]: new.append((v+w[i]-cost[i],o+(i,),None,None,i))
            new.sort(key=lambda u:(-round(u[0],6),u[1])); keep=[]; per={}; par={o:(f,k) for _,o,f,k in beam}; seen=set()
            for v,o,f,k,i in new:
                if o in seen: continue
                if per.get(i,0)>=max(6,width//12): continue
                per[i]=per.get(i,0)+1; seen.add(o)
                if i>=0: f0,k0=par[o[:-1]]; f=f0&ok[i]; k=k0+near[i]
                keep.append((v,o,f,k))
                if len(keep)>=width: break
            beam=keep
    return [al[i] for i in beam[0][1]],beam[0][0]

_POOL={}
def pool(d,k):   # every spot that could hold one more place, with its score
    key=tuple(d['i'])+tuple(d['S']['peak']); c=d['cell']
    if key in _POOL: return _POOL[key]
    F=forms(d); t=d['t']; W=d['k']==1; kw=np.where(np.isfinite(t),d['k'],0); C={}
    for b in BASE:
        name,kind,least=PLACES[b]; share=uniform_filter((k==b//10).astype('f4'),int(520/c)|1); v=np.where((k==b//10)&W&(share>=LOW[1]),F[kind],-999.); g=10; j=((v.shape[0]-1224)//2)%g; n=(v.shape[0]-j)//g; w=v[j:j+n*g,j:j+n*g].reshape(n,g,n,g).transpose(0,2,1,3).reshape(n,n,-1); a=w.argmax(-1); u=w.max(-1); zz,xx=np.nonzero(u>=least*LOW[0]); pk=sorted([(-float(v[z,x]),int(z),int(x)) for z,x in zip(j+zz*g+a[zz,xx]//g,j+xx*g+a[zz,xx]%g)]); o=[]
        if len(pk)>400:   # one of each 160 m square is enough
            got=set(); q=[]
            for e in pk:
                h=(e[1]//16,e[2]//16)
                if h not in got: got.add(h); q.append(e)
            pk=q
        for f,z,x in pk:
            f=-f/least; vis=visible(d,z,x)
            if vis<LEAST*LOW[0]: continue
            m=grow(d,kind,(z,x),k==b//10); y=fit(d,b,m,(z,x),(k==b//10) if b!=18 else k>0,LOW[2],LOW[3])
            if y is None: continue
            se=seen(d,m); at=stand(d,b,m,(k==b//10) if b!=18 else k>0,kw,(z,x))[0]
            o.append((.6*min(1.,(f*least-least)/(FULL[kind]-least))+.4*min(1,vis/70)-y-2*max(0,1-f)-max(0,SEEN500-se)/12-2*max(0,.6-float(share[z,x])),z,x,*at,round(f,2),float(t[z,x]),se,vis))
        C[b]=o
    _POOL[key]=C; return C
def more(d,k,got):   # two more of each type round the eight that stand. None of them is a shorter walk than the way-out place of its tier, so the chain keeps its order, unless there is no other way to have all 24
    c=d['cell']; kw=np.where(np.isfinite(d['t']),d['k'],0); C=pool(d,k); ban=d.get('ban',()); first=[]
    for b,v in got.items(): i=tuple(v['spot']); first.append((*i,*stand(d,b,grow(d,PLACES[b][1],i,k==b//10),(k==b//10) if b!=18 else k>0,kw,i)[0]))
    free={b:[q for q in v if not {(b+100,q[1],q[2]),(b+200,q[1],q[2])}&set(ban)] for b,v in C.items()}; best=None; gate=lambda b,loose:got[b//10*10+7]['walk'] if not loose or b<20 else got[b//10*10-3]['walk']
    for loose in(0,1):   # the last way out: a shorter walk than the way-out place of its own tier, but never shorter than the one of the tier before
        for D in APARTD:   # the wide spacing first; a narrower one only if more daughters fit with it
            s,v=choose({b:[q for q in v if q[6]>=gate(b,loose)] for b,v in free.items()},first,c,D=D,want=AGAIN)
            if best is None or len(s)>len(best[0]): best=(s,D,loose)
            if len(best[0])==len(BASE)*AGAIN: break
        if len(best[0])==len(BASE)*AGAIN: break
    n={}; o={}
    for b,q in sorted(best[0],key=lambda u:(u[0],u[1][6],u[1][1],u[1][2])): n[b]=n.get(b,0)+1; o[b+100*n[b]]=dict(spot=[q[1],q[2]],walk=round(q[6]),sector=int(sector(d,q[1],q[2])),shows=round(q[5]*PLACES[b][2]),up=round(float(d['up'][q[1],q[2]])),seen500=q[8],off=None,ease=q[5],step=0,spacing=best[1],loose=best[2])
    return o
