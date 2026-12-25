# LD-BIOME-1: the longest straight run on the borders between sub-biomes. A run is straight while the border stays within TOL of the line between its ends.
# Borders inside a tier and borders between tiers are counted apart: the second kind is the land's own height and walk line.
# python border_straight.py <cache with b<seed>.npz> <out.json> <seeds...>
import sys,json; import numpy as np, contourpy
C=12000/1224; TOL=10.; REACH=260   # points looked ahead: at least 1.8 km of border
def far(p,sea,N,TOL,REACH):   # from every point: the farthest later point where the whole border between them stays within TOL of the line through the two. All points are tried, so one small step does not end a run
    O=[]
    for A in range(N):
        if sea[A]: continue
        w=p[A+1:A+REACH]; s=sea[A+1:A+REACH]
        if s.any(): w=w[:int(np.argmax(s))]
        if len(w)<2: continue
        d=w-p[A]; r=np.hypot(d[:,0],d[:,1]); th=np.arctan2(d[:,1],d[:,0]); c=np.flatnonzero(r>TOL)
        if len(c)==0: continue
        u=np.remainder(th-th[c[0]]+np.pi/2,np.pi)-np.pi/2; h=np.where(r>TOL,np.arcsin(np.minimum(1,TOL/np.maximum(r,TOL))),9.)   # directions of a line, against the first point farther than TOL
        lo=np.maximum.accumulate(u-h); hi=np.minimum.accumulate(u+h); g=np.flatnonzero((u>=lo-1e-9)&(u<=hi+1e-9)&(r>TOL))
        if len(g): e=g[np.argmax(r[g])]; O.append((A,A+1+int(e)))
    return O
def cheb(A,y,idx):   # the closest fit: least largest miss of A*v against y, by exchange of one point at a time. Returns v
    m,n=A.shape; idx=list(idx)
    for _ in range(60):
        R=A[idx]; u=np.linalg.svd(R.T)[2][-1]; e=float(u@y[idx])/max(np.abs(u).sum(),1e-12); g=np.sign(u); g[g==0]=1; v=np.linalg.lstsq(R,y[idx]-e*g,rcond=None)[0]; r=y-A@v; w=int(np.abs(r).argmax())
        if abs(r[w])<=abs(e)*(1+1e-4)+1e-9 or w in idx: break
        s=np.sign(r[w])*np.sign(e if e else 1); lam=u*(1 if u@y[idx]*e>=0 else -1)*np.sign(e if e else 1); sg=np.sign(r[w]); mu=np.linalg.lstsq(R.T,sg*A[w],rcond=None)[0]; al=np.abs(u); D=np.where(e>=0,1,-1)*g   # which point leaves: the dual ratio test
        q=mu*D; ok=q>1e-12
        if not ok.any(): break
        idx[int(np.where(ok,al/np.where(ok,q,1),np.inf).argmin())]=w
    return v
def miss(q,RMIN=300.):   # the largest distance, m, of the points q from the closest circle of RMIN or wider (a line counts too)
    m=q.mean(0); D=q-m; ux,uy=np.linalg.eigh(D.T@D)[1][:,1]; h=max(float(np.abs(D@(ux,uy)).max()),1.); x=((q[:,0]-m[0])*ux+(q[:,1]-m[1])*uy)/h; y=(-(q[:,0]-m[0])*uy+(q[:,1]-m[1])*ux)/h; z=(x*x+y*y)/2; n=len(q); A=np.c_[np.ones(n),x,z]; K0=h/RMIN
    v=cheb(A,y,np.linspace(0,n-1,4).round().astype(int))
    if abs(v[2])>K0: K=K0*np.sign(v[2]); w=cheb(A[:,:2],y-K*z,np.linspace(0,n-1,3).round().astype(int)); v=np.r_[w,K]
    a,b,K=v; g=max(1+b*b-2*K*a,1e-9)**.5
    if abs(K)<1e-6: return float(np.abs(A@v-y).max()/g*h)
    return float(np.abs(np.hypot(x+b/K,y-1/K)-g/abs(K)).max()*h)
def curve(p,sea,TOL=10.,RMIN=300.,LMIN=390.,step=1,quick=False):   # the longest pieces within TOL of the CLOSEST circle of RMIN or wider, longer than LMIN and less than half way round. Length is along the border. A part of a good piece is good too, so the search is exact. quick: only where such pieces lie, one each 120 m
    N=len(p); l=np.r_[0,np.cumsum(np.hypot(*np.diff(p,axis=0).T))]; m=p.mean(0); x,y=(p-m).T/1000.; z=x*x+y*y; one=np.ones(N); S=[np.r_[0,np.cumsum(v)] for v in(one,x,y,x*x,x*y,y*y,x*z,y*z,z,z*z)]; O=[]; stop=np.r_[np.flatnonzero(sea),N]
    a=np.flatnonzero(~sea)[::step]; e=np.searchsorted(l,l[a]+LMIN)+1; k=(e<=stop[np.searchsorted(stop,a)])&(e<=N); a,e=a[k],e[k]
    if not len(a): return O
    n,sx,sy,xx,xy,yy,xz,yz,zz,z2=[s[e]-s[a] for s in S]; M=np.stack([np.stack(r,-1) for r in((z2,xz,yz,zz),(xz,xx,xy,sx),(yz,xy,yy,sy),(zz,sx,sy,n))],-2)/n[:,None,None]; Q=np.array(((0,0,0,-.5),(0,1,0,0),(0,0,1,0),(-.5,0,0,0)))   # F=A*z+B*x+C*y+D with B*B+C*C-4*A*D=1 is the miss itself, for a line too: so the least mean of F over all circles is a true lower bound of the closest circle's largest miss
    g=np.linalg.eigvals(Q@M); g=np.where((np.abs(g.imag)<1e-9)&(g.real>0),g.real,np.inf).min(-1); rms=np.where(np.isfinite(g),np.sqrt(g),0)*1000
    k=rms<=TOL*(1+TOL/RMIN)+.05; end=0; skip=-1.
    for i,o in zip(a[k].tolist(),e[k].tolist()):
        if quick:
            if l[i]>=skip and miss(p[i:o],RMIN)<=TOL: O.append((float(l[o-1]-l[i]),i,o-1)); skip=l[i]+120
            continue
        if end<=o:
            if miss(p[i:o],RMIN)>TOL: continue
            end=o
        T=int(stop[np.searchsorted(stop,i)])
        while end<min(T,N) and l[end]-l[i]<np.pi*RMIN and miss(p[i:end+1],RMIN)<=TOL: end+=1
        O.append((float(l[end-1]-l[i]),i,end-1))
    return O
def runs(B,L,arc=False,**kw):   # arc = evenly curved pieces instead of straight ones
    return _runs(B,L,arc,kw)
def _runs(B,L,arc,kw):   # L = where a border counts; it breaks where a neighbour cell is not in L
    best=[]
    P=np.pad(B,1)
    for b in np.unique(B[B>0]):
        for q in contourpy.contour_generator(z=(P==b).astype(float)).lines(.5):
            if len(q)<12: continue
            i=np.clip(q.round().astype(int)-1,0,B.shape[0]-1); sea=np.zeros(len(q),bool)
            for a in(-1,0,1):
                for c in(-1,0,1): sea|=~L[np.clip(i[:,1]+a,0,B.shape[0]-1),np.clip(i[:,0]+c,0,B.shape[1]-1)]
            p=q*C; N=len(p)
            if np.allclose(p[0],p[-1]): N-=1; more=min(N,REACH); p=np.concatenate([p[:N],p[:more]]); i=np.concatenate([i[:N],i[:more]]); sea=np.concatenate([sea[:N],sea[:more]])   # a closed border: a run may cross the place where it starts
            if arc:
                best+=[(v,int(b),i[a].tolist(),i[e].tolist(),i[(a+e)//2].tolist()) for v,a,e in curve(p,sea,**kw)]; continue
            for a,ok in far(p,sea,N,TOL,REACH): best.append((float(np.hypot(*(p[ok]-p[a]))),int(b),i[a].tolist(),i[ok].tolist()))
    return sorted(best,reverse=True)
def unstraight(B,k,most=190,say=True):   # where a border inside a tier still runs straight for more than `most` metres, its middle is pushed about 28 m aside; again until none is left
    n=B.shape[0]; c=12000/1224
    for t in range(1,5):
        for turn in range(120):
            R=[r for r in runs(np.where(k==t,B,0),k==t) if r[0]>most]; done=[]
            if not R: break
            for _,_,a,e in R:   # a, e = x, y of the ends
                m=((a[0]+e[0])/2,(a[1]+e[1])/2)
                if any(np.hypot(m[0]-u[0],m[1]-u[1])<14 for u in done): continue
                done.append(m); v=np.array([-(e[1]-a[1]),e[0]-a[0]],float); v*=(28/c)/np.hypot(*v)*(1 if (len(done)+turn)%2 else -1)*(1 if turn<40 else 1.2+.4*np.sin(turn)); y0,x0=max(0,int(m[1])-10),max(0,int(m[0])-10); y,x=np.mgrid[y0:min(n,y0+21),x0:min(n,x0+21)]
                w=np.exp(-((x-m[0])**2+(y-m[1])**2)/(2*(30/c)**2)); yy=np.clip((y+w*v[1]).round().astype(int),0,n-1); xx=np.clip((x+w*v[0]).round().astype(int),0,n-1); new=np.where((k[y,x]==t)&(k[yy,xx]==t),B[yy,xx],B[y,x]); B[y,x]=new
        else: say and print('still straight in tier',t,len(R),round(R[0][0]))
    return B
if __name__=='__main__':
    o=[]
    for s in sys.argv[3:]:
        z=np.load(f'{sys.argv[1]}/b{s}.npz'); L=z['L']; T=np.where(z['B']==50,4,z['B']//10)*(z['B']>0); R=[runs(np.where(T==k,z['B'],0),T==k) for k in np.unique(T[T>0])]; r=sorted(sum(R,[]),reverse=True); t=runs(T,L); u=runs(T,L,True); n=sum(x[0]>200 for x in r); o.append(dict(seed=int(s),longest_m=round(r[0][0]),over_200=n,runs=len(r),biome=r[0][1],cell=r[0][2],tier_border_longest_m=round(t[0][0]),tier_border_arc_m=round(u[0][0]) if u else 'under 390')); print(o[-1],[(round(x[0]),x[1]) for x in r[:200:40]],flush=True)
    json.dump(o,open(sys.argv[2],'w'),indent=1)
