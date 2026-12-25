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
def curve(p,sea,TOL=10.,RMIN=300.,LMIN=300.):   # LD-GIANT-5: the longest pieces that stay within TOL of one circle of RMIN or wider (a smaller circle is a hill, not an arc) and turn less than half way round. Length is along the border
    N=len(p); l=np.r_[0,np.cumsum(np.hypot(*np.diff(p,axis=0).T))]; m=p.mean(0); x,y=(p-m).T/1000.; z=x*x+y*y; one=np.ones(N); S=[np.r_[0,np.cumsum(v)] for v in(one,x,y,x*x,x*y,y*y,x*z,y*z,z)]; O=[]; stop=np.r_[np.flatnonzero(sea),N]
    def fit(a,b):
        n,sx,sy,xx,xy,yy,xz,yz,zz=[s[b]-s[a] for s in S]
        try: u,v,w=np.linalg.solve([[xx,xy,sx],[xy,yy,sy],[sx,sy,n]],[xz,yz,zz])
        except np.linalg.LinAlgError: return False
        cx,cy=u/2,v/2; r2=w+cx*cx+cy*cy
        if r2<=0: return False
        r=r2**.5; return r*1000>=RMIN and l[b-1]-l[a]<np.pi*r*1000 and np.abs(np.hypot(x[a:b]-cx,y[a:b]-cy)-r).max()*1000<=TOL
    for a in range(N):
        if sea[a]: continue
        end=int(stop[np.searchsorted(stop,a)]); lo=int(np.searchsorted(l,l[a]+LMIN))+1; best=0
        while lo<=min(end,N):   # steps of two points: a fit may fail once and hold again farther on
            if fit(a,lo): best=lo; miss=0
            elif best and miss>10: break
            elif not best: break
            else: miss+=1
            lo+=2
        if best: O.append((float(l[best-1]-l[a]),a,best-1))
    return O
def runs(B,L,arc=False):   # arc = evenly curved pieces instead of straight ones
    return _runs(B,L,arc)
def _runs(B,L,arc):   # L = where a border counts; it breaks where a neighbour cell is not in L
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
                best+=[(v,int(b),i[a].tolist(),i[e].tolist(),i[(a+e)//2].tolist()) for v,a,e in curve(p,sea)]; continue
            for a,ok in far(p,sea,N,TOL,REACH): best.append((float(np.hypot(*(p[ok]-p[a]))),int(b),i[a].tolist(),i[ok].tolist()))
    return sorted(best,reverse=True)
if __name__=='__main__':
    o=[]
    for s in sys.argv[3:]:
        z=np.load(f'{sys.argv[1]}/b{s}.npz'); L=z['L']; T=np.where(z['B']>0,z['B']//10,0); R=[runs(np.where(T==k,z['B'],0),T==k) for k in np.unique(T[T>0])]; r=sorted(sum(R,[]),reverse=True); t=runs(T,L); u=runs(T,L,True); n=sum(x[0]>200 for x in r); o.append(dict(seed=int(s),longest_m=round(r[0][0]),over_200=n,runs=len(r),biome=r[0][1],cell=r[0][2],tier_border_longest_m=round(t[0][0]),tier_border_arc_m=round(u[0][0]) if u else 0)); print(o[-1],[(round(x[0]),x[1]) for x in r[:200:40]],flush=True)
    json.dump(o,open(sys.argv[2],'w'),indent=1)
