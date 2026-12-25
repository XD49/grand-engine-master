# LD-BIOME-1 on the open 12 km land (LD-GIANT-3). Like biomes.py, with: a storm coast; far tier 1, the mountain foot and tier 3 split in two; bent borders; shares that the seed moves within limits; no patch grows past CAP where another choice exists; the bosses lie in order of the walk
# LDGEN2_DATA=<folder with n_<seed>.bin/.edge> python biomes12.py <cache> <seeds...>
import sys,json,os,pickle; _c=sys.argv; import biomes; from biomes import *; import eight as E8_; _field=field
def field(n,s):   # LANDS=<folder with d<seed>.pkl>: the land with its walks, counted once
    f=os.environ.get('LANDS','')+f'/d{s}.pkl'; 
    if os.path.exists(f): return pickle.load(open(f,'rb'))
    d=_field(n,s); e=d['e']; d['icethick']=(np.maximum(e['ice'],e['H'])-e['H']).astype('f4'); return d
from scipy.ndimage import binary_erosion; from scipy.ndimage import binary_dilation,map_coordinates
biomes.SITE=480; BEND=(.38,.30,.12); CAP=64; COAST=450; FOOT=2300   # m; ha: a round patch 900 m across; m from the land's edge; m from the top
NAMES={11:'Valley floor',12:'Open slopes',13:'Low ridges',14:'Far valleys',15:'Far hills',16:'Storm coast',21:'Mountain foot',22:'Upper valleys',23:'High ridges',24:'Broken foot',31:'High basins',32:'High walls',41:'High shelves',42:'Black walls',43:'Bare tops'}; biomes.NAMES=NAMES
def noise(d,s,wave,k):   # smooth noise, about -1 to 1, its bumps wave m wide
    from scipy.ndimage import map_coordinates; n=int(d['n']*d['cell']/wave)+4; g=np.random.default_rng(7000+50*s+k).uniform(-1,1,(n,n)); return map_coordinates(g,[d['Z'].ravel()/wave+1,d['X'].ravel()/wave+1],order=3).reshape(d['L'].shape)
def bend(d,s,k): A=biomes.SITE; return BEND[0]*A*noise(d,s,A,k)+BEND[1]*A*noise(d,s,A/2.6,k+1)+BEND[2]*A*noise(d,s,A/6,k+2)
def areas(d,s):   # like biomes.sites, but the ground is bent before it is cut, so no border is straight
    A=biomes.SITE; e=dict(d); e['X']=(d['X'].reshape(d['L'].shape)+bend(d,s,0)).ravel(); e['Z']=(d['Z'].reshape(d['L'].shape)+bend(d,s,3)).ravel(); return sites(e,s)
def shares(s,k,K):   # the seed moves each share of a group by up to 30 % up or down before they are made to add up to 1
    w=np.random.default_rng(9000+50*s+k).uniform(.7,1.3,K); return w/w.sum()
def give(m,q,score,use,classes,ha,w):   # areas from low to high get the classes by the shares w; an area that would make a patch over CAP takes its next best class
    n=np.bincount(q[m],minlength=q.max()+1)*ha; ok=np.flatnonzero(use&(n>0)); out=np.zeros(len(n),int)
    if len(ok)==0: return out
    o=ok[np.argsort(score[ok],kind='stable')]; c=np.zeros(len(n)); c[o]=(np.cumsum(n[o])-n[o]/2)/n[o].sum(); mid=np.cumsum(w)-w/2; off=lambda i:abs(c[i]-mid)/w
    qq=np.where(m,q,-1); E=set()
    for a,b in((qq[:-1],qq[1:]),(qq[:,:-1],qq[:,1:])): t=(a!=b)&(a>=0)&(b>=0); E|=set(zip(a[t].tolist(),b[t].tolist()))
    N={}; [ (N.setdefault(a,set()).add(b),N.setdefault(b,set()).add(a)) for a,b in E]
    for i in sorted(o.tolist(),key=lambda i:(min(off(i)),i)):   # the clearest areas first
        best=None
        for k in np.argsort(off(i)):
            seen={i}; st=[i]; z=0
            while st:
                j=st.pop(); z+=n[j]
                for v in N.get(j,()):
                    if v not in seen and out[v]==classes[k]: seen.add(v); st.append(v)
            if z<=CAP: best=(z,classes[k]); break
            if best is None or z<best[0]: best=(z,classes[k])
        out[i]=best[1]
    return out
def unstraight(B,k,most=190):   # where a border inside a tier still runs straight for more than `most` metres, its middle is pushed about 28 m aside; again until none is left
    from border_straight import runs; n=B.shape[0]; c=12000/1224
    for t in range(1,5):
        for turn in range(120):
            R=[r for r in runs(np.where(k==t,B,0),k==t) if r[0]>most]; done=[]
            if not R: break
            for _,_,a,e in R:   # a, e = x, y of the ends
                m=((a[0]+e[0])/2,(a[1]+e[1])/2)
                if any(np.hypot(m[0]-u[0],m[1]-u[1])<14 for u in done): continue
                done.append(m); v=np.array([-(e[1]-a[1]),e[0]-a[0]],float); v*=(28/c)/np.hypot(*v)*(1 if (len(done)+turn)%2 else -1)*(1 if turn<40 else 1.2+.4*np.sin(turn)); y0,x0=max(0,int(m[1])-10),max(0,int(m[0])-10); y,x=np.mgrid[y0:min(n,y0+21),x0:min(n,x0+21)]
                w=np.exp(-((x-m[0])**2+(y-m[1])**2)/(2*(30/c)**2)); yy=np.clip((y+w*v[1]).round().astype(int),0,n-1); xx=np.clip((x+w*v[0]).round().astype(int),0,n-1); new=np.where((k[y,x]==t)&(k[yy,xx]==t),B[yy,xx],B[y,x]); B[y,x]=new
        else: print('still straight in tier',t,len(R),round(R[0][0]))
    return B
LEAST=1.0; ROUND=28   # LD-GIANT-4: every sub-biome holds at least LEAST km2 and one patch of ROUND ha (600 m across)
def enough(B,b,ha,x=1.):   # has it both, with x to spare
    m=B==b; lab,n=label(m,np.ones((3,3))); return n>0 and m.sum()*ha>=LEAST*100*x and np.bincount(lab.ravel())[1:].max()*ha>=ROUND*x
def ensure(d,B,k,q,F,say=[]):   # the guarantee: a sub-biome that is short takes whole areas of its own tier, first those that touch its largest patch and fit it best; it never takes one that would leave the giver short
    from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components; ha=d['cell']**2/1e4; n=B.size; I=np.arange(n).reshape(B.shape); key=(q*8+k)*64+B; r=[]; c=[]
    for a,b in((np.s_[1:],np.s_[:-1]),(np.s_[:,1:],np.s_[:,:-1])): m=(key[a]==key[b])&(k[a]>0); r.append(I[a][m]); c.append(I[b][m])
    P=connected_components(coo_matrix((np.ones(sum(map(len,r)),'i1'),(np.concatenate(r),np.concatenate(c))),shape=(n,n)),directed=False)[1].reshape(B.shape); z=np.bincount(P.ravel()); first=np.zeros(len(z),int); first[P.ravel()]=np.arange(n); pt=k.ravel()[first]
    for b in NAMES:
        score=np.bincount(P.ravel(),F[b].ravel(),minlength=len(z))/np.maximum(z,1); no=set(); took=0
        while not enough(B,b,ha,1.08):
            lab,m=label(B==b,np.ones((3,3)))
            if m: big=np.argmax(np.bincount(lab.ravel())[1:])+1; near=np.unique(P[binary_dilation(lab==big,np.ones((3,3)))&(k==b//10)&(B!=b)])
            else: near=np.array([],int)
            near=[i for i in near if i not in no]; al=[i for i in np.flatnonzero((pt==b//10)&(z*ha>=MIN)) if i not in no and B.ravel()[first[i]]!=b]; done=False
            for i in sorted(near,key=lambda i:score[i])+sorted(al,key=lambda i:score[i]):
                m=P==i; g=int(B.ravel()[first[i]]); C=np.where(m,b,B)
                if not enough(B,g,ha,1.08) or enough(C,g,ha,1.08): B=C; took+=1; done=True; break
                no.add(i)
            if not done: print('NOT ENOUGH',b,flush=True); break
        if took: say.append((b,took))
    return B
CROWN=50; PIECE=18; REACH=300; MOST=390   # LD-GIANT-5: ha round the tower that are always tier 4; how far a tier border may leave the pure walk line, m; the longest straight or evenly curved piece of a tier border, m
WALK=[a for a,h in sizes.LADDERS['middle']]; HIGH=[h for a,h in sizes.LADDERS['middle']]
def crown(d):   # the highest CROWN ha round the tower, in one piece: the line runs level round the top, so the land draws it
    c=d['cell']; p=d['S']['peak']; i=(int(p[1]/c),int(p[0]/c)); near=d['L']&(np.hypot(d['X'].reshape(d['L'].shape)-p[0],d['Z'].reshape(d['L'].shape)-p[1])<=700); U=uniform_filter(d['up'],3); lo,hi=300.,float(U[i])-5; out=None
    for _ in range(16):
        h=(lo+hi)/2; lab,_n=label(near&(U>=h),np.ones((3,3))); m=lab==lab[i] if lab[i] else np.zeros(near.shape,bool)
        if m.sum()*c*c/1e4>CROWN: lo=h
        else: hi=h; out=m
    from scipy.ndimage import binary_fill_holes; d['crown_from']=round(hi); return binary_fill_holes(out)&d['L']
def crests(d,s):   # high on a ridge line and on a valley line: how far the ground lies over or under the mean 300 m round it
    H=uniform_filter(d['up'],3); w=int(300/d['cell'])|1; return np.abs(H-uniform_filter(H,w))+6*noise(d,s,120,21)
def flood(E,M):   # M: 1 and 2 = the two sides, 0 = to be shared out, -1 = not land. The sides grow over the lowest ground of E first, so they meet on its crests
    import heapq; n=E.shape[1]; e=E.ravel().tolist(); m=M.ravel().copy(); q=[]; z=m==0; near=np.zeros(M.shape,bool); Z=z.reshape(M.shape); near=binary_dilation(Z)&(M>0); t=0; m=m.tolist(); N=len(m)
    for i in np.flatnonzero(near).tolist(): q.append((e[i],t,i)); t+=1
    heapq.heapify(q)
    while q:
        v,_,i=heapq.heappop(q)
        for j in(i-1,i+1,i-n,i+n):
            if 0<=j<N and m[j]==0: m[j]=m[i]; heapq.heappush(q,(max(v,e[j]),t,j)); t+=1
    return np.array(m).reshape(M.shape)
def tiers12(d,s):   # far AND high as before, but the far line follows the ridge or valley line nearest to it; the crown is tier 4 by its own rule
    from border_straight import runs; L=d['L']; c=d['cell']; pure=tier_of(d); E=crests(d,s); k=np.where(L,1,0).astype('i1'); prev=L; got=[[],[]]; hot=E>np.percentile(E[L],75); T=np.where(np.isfinite(d['t']),d['t'],1e9).reshape(L.shape); wob=REACH*(.72+.28*np.clip(1.6*noise(d,s,260,31),-1,1))
    for n,(a,h) in enumerate(zip(WALK,HIGH)):
        f=L&(T>=a); g=L&~f; di=np.where(f,EDT(~g)*c,EDT(~f)*c); M=np.where(~L,-1,np.where(di<=wob,0,np.where(f,2,1))); F=flood(E,M)
        for v_,w in((f,got[0]),(F==2,got[1])): w.append(hot[L&np.roll(L,1,0)&np.roll(L,1,1)&((v_!=np.roll(v_,1,0))|(v_!=np.roll(v_,1,1)))&(d['up']>=h-20)])
        f=(F==2)&prev; k[f&(d['up']>=h)]=n+2; prev=f
    C=crown(d); k[C]=4; n=L.shape[0]; left=0
    exact=False
    for turn in range(150):   # what is still straight or evenly curved for too long (a line is the widest circle): its middle is pushed about 30 m aside, as inside the tiers
        R=[(r[0],r[4],r[2],r[3]) for r in runs(k,L,True,LMIN=MOST,step=1 if exact else 3,quick=True)]; done=[]; left=len(R)
        if not R and exact: break
        exact=not R or (exact and left<12)
        for _,m,a,e in sorted(R,key=lambda r:-r[0]):
            if any(np.hypot(m[0]-u[0],m[1]-u[1])<16 for u in done): continue
            done.append(m); v=np.array([-(e[1]-a[1]),e[0]-a[0]],float); v*=(32/c)/max(np.hypot(*v),1e-6)*(1 if (len(done)+turn)%2 else -1)*(1 if turn<15 else 1.2+.4*np.sin(turn)); y0,x0=max(0,int(m[1])-11),max(0,int(m[0])-11); y,x=np.mgrid[y0:min(n,y0+23),x0:min(n,x0+23)]
            w=np.exp(-((x-m[0])**2+(y-m[1])**2)/(2*(32/c)**2)); yy=np.clip((y+w*v[1]).round().astype(int),0,n-1); xx=np.clip((x+w*v[0]).round().astype(int),0,n-1); k[y,x]=np.where(L[y,x]&L[yy,xx],k[yy,xx],k[y,x])
    C=C&(k==4)   # the pushes may have moved its edge
    if left: print('tier border still',left,flush=True)
    A=c*c/1e4; up=~C&(k>pure); q=np.r_[0,WALK][np.maximum(k-1,0)]; hq=np.r_[0,HIGH][np.maximum(k-1,0)]; o=k!=pure
    d['cost']=dict(crest_before=round(float(np.concatenate(got[0]).mean()*100)),crest_now=round(float(np.concatenate(got[1]).mean()*100)),changed=round(float((o&L).sum()/L.sum()*100),1),harder=round(float(up.sum()/L.sum()*100),1),easier=round(float((k<pure).sum()/L.sum()*100),1),short_walk=round(float(np.percentile((q-T)[up],[50,95,100])[1])) if up.any() else 0,short_walk_max=round(float((q-T)[up].max())) if up.any() else 0,low_ha=round(float((up&(d['up']<hq)).sum()*A),1),low_max=round(float((hq-d['up'])[up].max())) if up.any() else 0,crown_ha=round(float(C.sum()*A),1),crown_from=d['crown_from'],crown_new=round(float((C&(pure<4)).sum()*A),1),left=left); return k,C
GROUP=((11,12,13),(14,15),(21,24),(22,23),(31,32),(41,42,43))
def limit(d,s,B,k,q,F,C):   # no patch over CAP where another kind of the same group can take one of its areas: the pass goes on as long as ground over the limit goes down
    from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components; ha=d['cell']**2/1e4; n=B.size; I=np.arange(n).reshape(B.shape); key=(q*8+k)*64+B; r=[]; c=[]
    for a,b in((np.s_[1:],np.s_[:-1]),(np.s_[:,1:],np.s_[:,:-1])): m=(key[a]==key[b])&(k[a]>0); r.append(I[a][m]); c.append(I[b][m])
    P=connected_components(coo_matrix((np.ones(sum(map(len,r)),'i1'),(np.concatenate(r),np.concatenate(c))),shape=(n,n)),directed=False)[1]; P=places(d,s,np.where(k>0,np.unique(P,return_inverse=True)[1].reshape(B.shape)+1,0),PIECE)[0].ravel()   # large areas are first cut in two along their ridge or valley lines
    _,first,P=np.unique(P,return_index=True,return_inverse=True); P=P.reshape(B.shape); z=np.bincount(P.ravel())*ha; cl=B.ravel()[first].copy(); fixed=np.bincount(P.ravel(),C.ravel())>0
    N=[set() for _ in z]
    for a,b in((P[:-1],P[1:]),(P[:,:-1],P[:,1:]),(P[:-1,:-1],P[1:,1:]),(P[:-1,1:],P[1:,:-1])): m=a!=b; [ (N[x].add(y),N[y].add(x)) for x,y in set(zip(a[m].tolist(),b[m].tolist()))]
    al={b:g for g in GROUP for b in g}; score={}; T=np.bincount(cl,z,minlength=64)
    for g in GROUP:   # the misfit of a piece: how far its rank lies from the kind's own share, 0 to 1
        for b in g: v=np.bincount(P.ravel(),F[b].ravel(),minlength=len(z))/np.maximum(np.bincount(P.ravel()),1); o=[i for i in range(len(z)) if cl[i] in g]; o=sorted(o,key=lambda i:v[i]); u=np.cumsum(z[o]); w=T[b]/max(1e-9,sum(T[x] for x in g)); score.update({(i,b):max(0.,u[j]/u[-1]-w) for j,i in enumerate(o)})
    def clus(i,skip=-1):
        s={i}; st=[i]
        while st:
            for v in N[st.pop()]:
                if v not in s and v!=skip and cl[v]==cl[i]: s.add(v); st.append(v)
        return s
    ex=lambda s:max(0.,sum(z[list(s)])-CAP*.92); moved=0; tabu={}
    for turn in range(2500):
        seen=set(); big=[]
        for i in range(len(z)):
            if i in seen or cl[i] not in al: continue
            s=clus(i); seen|=s
            if ex(s)>0: big.append((ex(s),s))
        if not big: break
        best=None
        for e0,s in sorted(big,key=lambda v:-v[0])[:6]:
            for i in s:
                if fixed[i] or tabu.get(i,-99)>turn-25 or z[i]<3: continue
                old=cl[i]; rest=0.; got=set()
                for v in N[i]:
                    if v in s and v not in got: u=clus(v,i); got|=u; rest+=ex(u)
                for b in al[old]:
                    if b==old or T[old]-z[i]<LEAST*115: continue
                    cl[i]=b; before=0.; got=set()
                    for v in N[i]:
                        if cl[v]==b and v not in got: u=clus(v,i); got|=u; before+=ex(u)
                    gain=e0-rest+before-ex(clus(i)); cl[i]=old; val=gain-5*(score.get((i,b),1.)-score.get((i,old),0.))
                    if best is None or val>best[0]: best=(val,gain,i,b)
        if best is None or best[1]<=0.3: 
            if best is None or turn>2000: break
        _,g_,i,b=best; T[cl[i]]-=z[i]; T[b]+=z[i]; cl[i]=b; tabu[i]=turn; moved+=1
        tot=sum(v[0] for v in big)
        if turn==0 or tot<keep[0]: keep=(tot,cl.copy())
    if moved:
        tot=0; seen=set()
        for i in range(len(z)):
            if i not in seen and cl[i] in al: s=clus(i); seen|=s; tot+=ex(s)
        if tot>keep[0]: cl=keep[1]
    d['swapped']=round(float(z[cl!=B.ravel()[first]].sum()/z[B.ravel()[first]>0].sum()*100),1); return np.where(k>0,cl[P],B).astype(B.dtype)
def places(d,s,B,most=None):   # what is still over CAP is cut along its strongest ridge or valley line into places of CAP or less. Both sides stay the same sub-biome. Gives a number to each place, and for each cut how much of it lies on a real crest
    CAPS=most or CAP; ha=d['cell']**2/1e4; E=crests(d,s); Q=np.zeros(B.shape,'i4'); n=0; seam=np.zeros(B.shape,bool); base=float(np.median(E[d['L']])); on=[]
    from scipy.sparse.csgraph import dijkstra
    from scipy.sparse import coo_matrix; from scipy.ndimage import find_objects
    def graph(m):
        no=np.full(m.shape,-1,'i4'); no[m]=np.arange(m.sum()); r=[]; c=[]
        for u,v in((np.s_[1:],np.s_[:-1]),(np.s_[:,1:],np.s_[:,:-1])): w=m[u]&m[v]; r.append(no[u][w]); c.append(no[v][w])
        r=np.concatenate(r); c=np.concatenate(c); return coo_matrix((np.ones(len(r)),(r,c)),shape=(int(m.sum()),)*2).tocsr()
    if most: lab=B   # B holds numbered pieces, not kinds
    else:
        lab=np.zeros(B.shape,'i4')
        for b in NAMES: l_,_n=label(B==b,np.ones((3,3))); lab=np.where(l_>0,l_+lab.max(),lab)
    if 1:
        for j,sl in enumerate(find_objects(lab)):
            if sl is None: continue
            st=[(np.pad(lab[sl]==j+1,1),sl[0].start-1,sl[1].start-1)]
            while st:
                m,y0,x0=st.pop(); yy,xx=np.nonzero(m)
                if m.sum()*ha<=CAPS: n+=1; Q[yy+y0,xx+x0]=n; continue
                a,b_=yy.min()-1,xx.min()-1; y0+=a; x0+=b_; m=m[a:yy.max()+2,b_:xx.max()+2]; yy,xx=np.nonzero(m); m8=label(m)[0]
                if m8.max()>1: v=np.bincount(m8.ravel())[1:].argmax()+1; st+=[(m8==v,y0,x0),(m&(m8!=v),y0,x0)]; continue   # joined only at a corner
                e=np.full(m.shape,9e9); e[m]=E[yy+y0,xx+x0]; g=graph(m); dj=lambda i:dijkstra(g,unweighted=True,indices=int(i)); D=dj(dj(0).argmax()); w=D-dj(D.argmax()); sh=max(.18,.6/max(2,np.ceil(m.sum()*ha/CAPS))); o=np.argsort(w,kind='stable'); f=int(sh*len(w)); v=np.zeros(len(w),int); v[o[:f]]=1; v[o[-f:]]=2
                M=np.full(m.shape,-1); M[m]=v; r=flood(e,M); x=r==1; y=m&~x; cut=x&binary_dilation(y); on.append((float((e[cut]>base).mean()),int(cut.sum()))); st+=[(x,y0,x0),(y,y0,x0)]
    return Q,on
def split(d,s):
    k,C=tiers12(d,s); m,top,h=E8_.summit(d); k[m]=5; got,why=E8_.eight(d,k,m); full=k; Z=np.zeros(k.shape,'i2')   # LD-GIANT-6: the summit is outside the four tiers; the eight places are cut out before the rest is shared
    if got is None: print('NO EIGHT',s,why,flush=True); got={}
    for b,v in got.items(): g=E8_.grow(d,E8_.PLACES[b][1],v['spot'],(k==b//10)&(Z==0)); Z[g]=b
    d['eight']=got; d['summit']=(m,top,h); k=np.where((Z>0)|m,0,k); C=np.zeros(k.shape,bool); q=areas(d,s); R=rel(d); L=d['L']; ha=d['cell']**2/1e4; pk=np.hypot(d['X'].reshape(k.shape)-d['S']['peak'][0],d['Z'].reshape(k.shape)-d['S']['peak'][1]); edge=EDT(np.pad(L,1))[1:-1,1:-1]*d['cell']; B=np.zeros(k.shape,'i2'); S=d['sl'].reshape(k.shape)
    def mean(m,v): n=np.bincount(q[m],minlength=q.max()+1); return np.bincount(q[m],v[m],minlength=len(n))/np.maximum(n,1)
    m=k==1; co=mean(m,edge)<COAST; far=~co&(mean(m,np.minimum(d['t'],1e5))>=FAR); r=mean(m,R); B[m]=(np.where(co,16,0)+give(m,q,r,far,(14,15),ha,shares(s,0,2))+give(m,q,r,~far&~co,(11,12,13),ha,shares(s,1,3)))[q[m]]
    m=k==2; foot=mean(m,pk)<=FOOT; B[m]=(give(m,q,mean(m,S),foot,(21,24),ha,shares(s,2,2))+give(m,q,mean(m,R),~foot,(22,23),ha,shares(s,3,2)))[q[m]]
    m=k==3; B[m]=give(m,q,mean(m,S),np.ones(q.max()+1,bool),(31,32),ha,shares(s,4,2))[q[m]]
    m=k==4; w=shares(s,5,3); hi=give(m,q,mean(m,R),np.ones(q.max()+1,bool),(40,43),ha,np.array([1-w[2],w[2]])); lo=give(m,q,mean(m,S),hi==40,(41,42),ha,w[:2]/w[:2].sum()); B[m]=np.where(hi==43,43,lo)[q[m]]
    by,bx=np.indices(k.shape); lim=k.shape[0]-1; by=np.clip(by+(40*noise(d,s,170,11)/d['cell']).round().astype(int),0,lim); bx=np.clip(bx+(40*noise(d,s,170,12)/d['cell']).round().astype(int),0,lim)   # small patches go to a neighbour along a bent line too
    for t in(1,2,3,4):
        small=np.zeros(k.shape,bool)
        for b in [b for b in NAMES if b//10==t]: lab,_=label(B==b,np.ones((3,3))); z=np.bincount(lab.ravel())*ha; small|=(B==b)&(z[lab]<MIN)
        ok=(k==t)&~small; I=EDT(~ok,return_distances=False,return_indices=True); B=np.where(small,B[I[0][by,bx],I[1][by,bx]],B)
    t=np.minimum(d['t'],1e5).reshape(k.shape); SAID.clear(); F={11:R,12:abs(R),13:-R,14:-t,15:-t,16:edge,21:pk,24:pk,22:-pk,23:-pk,31:S,32:-S,41:S,42:-S,43:-R}
    B=limit(d,s,ensure(d,B,k,q,F,SAID),k,q,F,C); B=ensure(d,B,k,q,F,SAID); B[Z>0]=Z[Z>0]; B[full==5]=50; k=full; B=unstraight(B,k); short=[b for b in NAMES if not enough(B,b,ha)]
    if short: print('SHORT',s,short,flush=True)
    return k,B
SAID=[]
RING=((1,0),(2,1),(1,1),(1,2),(0,1),(-1,2),(-1,1),(-2,1),(-1,0),(-2,-1),(-1,-1),(-1,-2),(0,-1),(1,-2),(1,-1),(2,-1))   # the 16 directions a line may take, on a 29 m grid
def track(d,heart=None):   # LD-GIANT-5: a line that can only turn to the next direction at each step, so it has real curves. Returns the search over (spot, direction)
    from scipy.sparse import coo_matrix; H=uniform_filter(d['H'],5); st=3; n=d['n']//st; c=d['cell']*st; h=H[1::st,1::st][:n,:n]; L=d['L'][1::st,1::st][:n,:n]; I=np.arange(n*n).reshape(n,n); R=[];Cc=[];W=[];Gr=[]
    for k,(dx,dz) in enumerate(RING):
        z,x=np.nonzero(L); a,b=z+dz,x+dx; ok=(a>=0)&(b>=0)&(a<n)&(b<n); z,x,a,b=z[ok],x[ok],a[ok],b[ok]; mz,mx=(z*st+a*st)//2+1,(x*st+b*st)//2+1; ok=L[a,b]&d['L'][mz,mx]; z,x,a,b,mz,mx=[v[ok] for v in(z,x,a,b,mz,mx)]; w=np.hypot(dx,dz)*c; y0,y1,ym=h[z,x],h[a,b],H[mz,mx]; g=np.maximum(np.abs(ym-y0),np.abs(y1-ym))/(w/2)
        for j in(-1,0,1): R.append(I[z,x]*16+(k+j)%16); Cc.append(I[a,b]*16+k); W.append(np.full(len(z),w*(1 if j==0 else 1.03))); Gr.append(g)
    return n,c,st,I,np.concatenate(R),np.concatenate(Cc),np.concatenate(W),np.concatenate(Gr)
def railway(d,B,targets,G=.06,kinds=(11,12,13,14,15,16)):   # no metre of the line is steeper than G. It may leave the ground: a cut or a bank of `work` m at most. Of the eight nearest patches of 28 ha (Storm coast: 40 nearest places) it takes the line that pick() likes best
    from scipy.sparse.csgraph import dijkstra; from scipy.sparse import coo_matrix; n,c,st,I,R,Cc,W,Gr=track(d); N=n*n*16; A={b:[] for b in kinds}; f=lambda i:(min(n-1,i[0]//st),min(n-1,i[1]//st)); s0=int(I[f(d['i'])])*16
    for K in(8,40,200):
        r=np.r_[R,np.full(16,N)]; q=np.r_[Cc,s0+np.arange(16)]; w=np.r_[W*(1+K*np.maximum(0,Gr-G*.8)/G),np.full(16,1e-3)]; D,P=dijkstra(coo_matrix((w,(r,q)),shape=(N+1,)*2).tocsr(),directed=True,indices=N,return_predecessors=True)
        for b in A:
            for p in sorted((p for p in targets[b]['patches'] if p['ha']>=28 and p['walk']>=800),key=lambda p:p['walk'])[:40 if b==16 else 8]:
                e=int(I[f(p['heart'])])*16; e+=int(D[e:e+16].argmin())
                if not np.isfinite(D[e]): continue
                q=[e]
                while P[q[-1]]>=0 and P[q[-1]]!=N: q.append(int(P[q[-1]]))
                v=np.array(q[::-1])//16; z,x=np.divmod(v,n); X=(x*st+1.5)*d['cell']; Z=(z*st+1.5)*d['cell']; l=np.r_[0,np.cumsum(np.hypot(np.diff(X),np.diff(Z)))]
                if len(l)<4: continue
                L=np.arange(0,l[-1]+1,10.); xs,zs=np.interp(L,l,X),np.interp(L,l,Z); y=map_coordinates(d['H'],[zs/d['cell']-.5,xs/d['cell']-.5],order=1); a=y-G*L; u=y+G*L
                work=max((a-np.minimum.accumulate(a)).max(),(np.maximum.accumulate(u)-u).max())/2; lo=np.minimum(np.minimum.accumulate(u[::-1])[::-1]-G*L,np.minimum.accumulate(a)+G*L); hi=np.maximum(np.maximum.accumulate(u)-G*L,np.maximum.accumulate(a[::-1])[::-1]+G*L); up=(lo+hi)/2; gr=np.abs(np.diff(up))/10; assert gr.max()<=G+1e-6 and np.abs(up-y).max()<=work+1e-6
                far=np.hypot(xs[None]-xs[:,None],zs[None]-zs[:,None])<25 if len(xs)<1500 else np.zeros((1,1),bool); loop=bool(np.triu(far,12).any())   # comes back to within 25 m of itself
                A[b].append(dict(km=round(float(l[-1]/1000),1),straight=round(float(np.hypot(X[-1]-X[0],Z[-1]-Z[0])/1000),1),rise=round(float(up[-1]-up[0])),climb=round(float(np.maximum(np.diff(up),0).sum())),drop=round(float(np.maximum(-np.diff(up),0).sum())),steep=round(float(gr.max()*100),1),work=round(float(work),1),cut=round(float(max(0,(y-up).max())),1),pylon=round(float(max(0,(up-y).max())),1),cut_pct=round(float((y-up>.5).mean()*100)),pylon_pct=round(float((up-y>.5).mean()*100)),lift=[round(float(v),1) for v in np.interp(l,L,up-y)],off2=round(float((np.abs(up-y)>2).mean()*100)),off4=round(float((np.abs(up-y)>4).mean()*100)),loop=loop,heart=p['heart'],line=[[round(float(u),1),round(float(v),1)] for u,v in zip(Z/d['cell']-.5,X/d['cell']-.5)]))
    def pick(v):   # LD-GIANT-6: cuts and pylons of 8 m are allowed. The shortest line within that, without a loop and at most 2.2 times the straight way; if none, the next allowance
        for most in(8,10,12,15,25,99):
            q=[o for o in v if o['work']<=most and o['km']<=2.2*max(.3,o['straight']) and not o['loop']]
            if q: return min(q,key=lambda o:o['km'])
        return min(v,key=lambda o:(o['loop'],o['km']/max(.3,o['straight'])))
    return {b:pick(v) for b,v in A.items() if v}
def spots(d,Q,m):   # the places of a sub-biome as patches: size, deepest spot, walk to it
    c=d['cell']; o=[]
    for v in np.unique(Q[m&(Q>0)]):
        g=Q==v; ha=float(g.sum()*c*c/1e4)
        if ha<28: continue
        z,x=np.nonzero(g); a,b=z.min(),x.min(); e=EDT(np.pad(g[a:z.max()+1,b:x.max()+1],1))[1:-1,1:-1]; i=np.unravel_index(e.argmax(),e.shape); i=(int(i[0]+a),int(i[1]+b)); o.append(dict(ha=ha,heart=list(i),walk=float(min(d['t'][i],1e9)),foot=bool(d['k'][i]==1)))
    return o
def summary(d,B,k):   # the summit: its size, its cliff band, and how closed the band is for bare hands
    m,top,h=d['summit']; c=d['cell']; A=c*c/1e4; f=lambda v:(v.sum()*c*c/np.pi)**.5; ring=m&~top; sl=d['sl'].reshape(m.shape); a=np.arange(0,360,3); z0,x0=int(d['S']['peak'][1]/c),int(d['S']['peak'][0]/c); sh=0
    for v in np.radians(a):   # is there rock over 60 degrees on the straight line from the top outward, inside the band
        q=np.arange(0,520/c,.5); z=np.clip((z0+q*np.sin(v)).round().astype(int),0,m.shape[0]-1); x=np.clip((x0+q*np.cos(v)).round().astype(int),0,m.shape[1]-1); sh+=bool((ring[z,x]&(sl[z,x]>60)).any())
    return dict(ha=round(float((B==50).sum()*A),1),across=round(2*f(m)),band=round(f(m)-f(top)),foot=round(h),top=round(float(d['up'][z0,x0])),walk=round(float(d['t'][z0,x0])),steep_dirs=round(sh/len(a)*100),hands=bool(d['k'][z0,x0]==2),on_foot=bool(d['k'][z0,x0]==1),round_it=sorted(set((k[binary_dilation(m,iterations=2)&~m]).tolist())))
def eightcount(d,B):   # each place: size, how it stands out, and who sees it from 500 m
    c=d['cell']; up=d['up']; sl=d['sl'].reshape(B.shape); o={}
    for b,v in d['eight'].items():
        m=B==b; z,x=np.nonzero(m); r=EDT(~m)*c; ring=(r>0)&(r<=300)&d['L']; cz,cx=z.mean(),x.mean(); seen_=0; ext=max(np.ptp(z*np.cos(a)+x*np.sin(a)) for a in np.arange(0,np.pi,np.pi/12))*c; pick=np.linspace(0,len(z)-1,60).astype(int); share=[]
        for a in np.arange(24)*np.pi/12:   # an eye 1.7 m up, 500 m from the middle, all round
            ez,ex=cz+500/c*np.sin(a),cx+500/c*np.cos(a)
            if not(0<=ez<B.shape[0]-1 and 0<=ex<B.shape[1]-1) or not d['L'][int(ez),int(ex)]: continue
            h=up[int(ez),int(ex)]+1.7; q=np.linspace(0,1,52)[1:-1][:,None]; Z=ez+(z[pick]-ez)*q; X=ex+(x[pick]-ex)*q; H=up[Z.round().astype(int),X.round().astype(int)]; line=h+(up[z[pick],x[pick]]+.5-h)*q; share.append(float((H<=line).all(0).mean()))
        o[b]=dict(v,name=E8_.PLACES[b][0],kind=E8_.PLACES[b][1],ha=round(float(m.sum()*c*c/1e4),1),on_foot=round(E8_.onfoot(d,m,v['spot'])*100),longest=round(float(ext)),over=round(float(up[m].mean()-up[ring].mean())),slope=[round(float(sl[m].mean())),round(float(sl[ring].mean()))],ice=round(float((m&(d['icethick']>.4)).sum()*c*c/1e4),1),seen_from=round(float(np.mean([x>=E8_.SEEN for x in share])*100)) if share else 0,seen_share=round(float(np.mean(share)*100)) if share else 0)
    return o
def run(F,s):
    d=field('n',s); k,B=split(d,s); T=d['L'].sum(); A=d['cell']**2/1e6; o=dict(seed=s,land=round(float(T*A),1),tier=[round(float((k==v).sum()*A),1) for v in range(1,5)],start=[int(v) for v in d['i']],start_in=int(B[d['i']]),peak=[int(d['S']['peak'][1]/d['cell']),int(d['S']['peak'][0]/d['cell'])],sub={})
    near=np.hypot(d['X'].reshape(k.shape)-d['S']['peak'][0],d['Z'].reshape(k.shape)-d['S']['peak'][1])<=2600; o['t4_giant']=round(float(((k==4)&near).sum()/max(1,(k==4).sum())*100))
    for b in NAMES: p=pats(d,B,b); o['sub'][b]=dict(km2=round(float((B==b).sum()*A),2),n=len(p),big=sum(q['ha']>=28 for q in p),patches=p)
    o['summit_at']=summary(d,B,k); o['eight']=eightcount(d,B); Q,on=places(d,s,B); o['rail']=railway(d,B,{**o['sub'],16:dict(patches=[p for p in spots(d,Q,B==16) if p['foot']])}); o['ends']={b:v['heart'] for b,v in o['rail'].items()};  o['cost']=dict(d['cost'],swapped=d['swapped']); o['places']={b:[round(float(v)*A*100,1) for v in np.unique(Q[(B==b)],return_counts=True)[1]] for b in NAMES}; o['cuts']=[len(on),round(float(sum(a*b for a,b in on)/max(1,sum(b for a,b in on))*100))]; o['ensured']=list(SAID); i,j=o['peak']; o['summit']=[int(k[i,j]),int(B[i,j])]; o['ok']=not [b for b in NAMES if not enough(B,b,d['cell']**2/1e4)]; np.savez_compressed(f'{F}/b{s}.npz',B=B,Q=Q,k=k,up=d['up'].astype('f4'),L=d['L']); json.dump(o,open(f'{F}/b{s}.json','w'))
    print(s,'cost',o['cost'],'over64',{b:sum(p['ha']>64 for p in v['patches']) for b,v in o['sub'].items()},'cuts',o['cuts'],'largest place',max(max(v) for v in o['places'].values()),flush=True); print(s,'tiers',o['tier'],'t4 on giant',o['t4_giant'],'start in',o['start_in'],'summit',o['summit'],'ensured',o['ensured'],{b:(v['km2'],v['n'],v['big'],v['patches'][0]['ha'] if v['n'] else 0) for b,v in o['sub'].items()},'summit',o['summit_at'],'eight',o['eight'],'ok',o['ok'],'rail',{b:{x:y for x,y in v.items() if x not in('line','heart','lift')} for b,v in o['rail'].items()},flush=True)
if __name__=='__main__':
    for s in _c[2:]: run(_c[1],int(s))
