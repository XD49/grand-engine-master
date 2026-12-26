# LD-DENSITY-1: how thick 16, 24 and 32 daughters lie: ground for each, the way to the next one, the patrol circles on six walks from home, and how often one is in view. python density_count.py <bio> <folder of density_place.py> <out> <seed>
# Walks: one up (home to the highest ground he reaches on foot) and five outward (one in each other sixth round home, WALK_ m long). They do not know where the daughters stand, so every case is walked the same way
import sys,json; _k=sys.argv; from daughter_place import *; import cross; from eight import way,sector; from eight_sight import rays; from scipy.sparse.csgraph import dijkstra; from scipy.sparse import coo_matrix
WALK_=5000; SPEED=2.18; PATROL=800; PX=771.; LINES=15; STACK=41.; ROOF=18.; GLOW=3000.   # m; m/s, the game's walk; m, my guess; screen lines per metre at 1 m; lines a thing must be tall to be noticed (LD-WRECK-SEEN-1); m, Art's stack and product hall; m, how far a glow carries at night, my guess
CASES_=('8 4 2 2','14 6 2 2','18 8 3 3','20 8 2 2')
def fog(x,h): v=np.interp(x,[0,30,90,135,180],[0,.1,.5,.9,.98]); k=np.clip(1-(h+10)/110,0,1); v=v*(.35+.65*k*k*(3-2*k)); return 1-(1-v)*(1-np.clip((x-180)/640,0,1))   # the share hidden by the game's day fog, as trip1.fog
q3=lambda v:[round(float(np.percentile(v,p)),1) for p in(0,50,100)] if len(v) else None
class Foot:   # the ground he can walk, as a net
    def __init__(o,d):
        o.d=d; cross.C=d['cell']; f=(d['k']==1)&d['L']; o.ix,o.no,r,c,w=cross.edges(f,d['H']); o.G=coo_matrix((w,(r,c)),shape=(len(o.ix),)*2).tocsr(); o.cells=np.stack(np.divmod(o.ix,d['n']),-1)
    def node(o,a): j=np.hypot(*(o.cells-np.array(a)).T).argmin(); return int(j)
    def far(o,a): v=np.full(o.d['n']**2,np.inf); v[o.ix]=dijkstra(o.G,directed=False,indices=o.node(a)); return v.reshape(o.d['n'],-1)
def routes(d):   # name -> cells and minutes from home
    t=np.where((d['k']==1)&d['L'],d['t'],np.inf); ok=np.isfinite(t); o={}; i=np.unravel_index(np.where(ok,d['up'],-1e9).argmax(),t.shape); T_=[('up',i)]; zz,xx=np.indices(t.shape); sec=sector(d,zz,xx); p=d['S']['peak']; a=(np.arctan2(d['Z'].reshape(t.shape)-d['st'][1],d['X'].reshape(t.shape)-d['st'][0])-np.arctan2(p[1]-d['st'][1],p[0]-d['st'][0]))/(np.pi/3)
    for q in range(1,6):
        m=ok&(sec==q); g=min(WALK_,t[m].max()); m&=np.abs(t-g)<=60; off=np.abs((a-q+3)%6-3); T_.append((f'out{q}',np.unravel_index(np.where(m,off,9).argmin(),t.shape)))
    for nm,i in T_:
        w=way(d,tuple(int(v) for v in i))[::-1]; l=d['t'][w[:,0],w[:,1]]; l=l-l[0]; assert np.isfinite(l).all() and (np.diff(l)>0).all(),nm; f=np.arange(0,l[-1],10.); g=np.stack([np.interp(f,l,w[:,0]),np.interp(f,l,w[:,1])],-1)   # the raw walk field: a way may cross ground that needs the hands, and those cells have a time too
        assert (np.hypot(*np.diff(g,axis=0).T)*d['cell']).max()<100,(nm,'the walk jumps'); o[nm]=(g,f/SPEED/60)
    return o
def entries(D,mins,R):   # D = distance of every step to every place. When he comes within R of each for the first time; the minutes between two such moments, home counting as the first; the longest stretch with none near
    I=D<=R; e=sorted(float(mins[v.argmax()]) for v in I.T if v.any()); gaps=np.diff([0.]+e).tolist(); any_=I.any(1); b=0; run=0
    for v in any_: run=0 if v else run+1; b=max(b,run)
    step=mins[1]-mins[0]; return dict(n=len(e),gaps=[round(g,1) for g in gaps],share=round(100*float(any_.mean()),1),empty=round(float(b*step),1),at=[round(v,1) for v in e])
def target(d,p,L_):   # the cells of her stack and of her tallest hall, and how high each top stands over the ground there
    f=L_[p[4]][p[5]]; m=np.array(p[1:3]); o=[]; w=m+f['wall']
    for nm,h in(('MELT',STACK),('MAKE',ROOF)):
        c=np.array([m+f['st'][nm]]).reshape(-1,2); fl=d['H'][tuple(c.T)].max(); a=c[np.hypot(*(c-c.mean(0)).T).argmin()]; o.append((int(a[0]),int(a[1]),float(fl-d['H'][tuple(a)]),h))
    return o,(int(m[0]+f['gate'][0][0]),int(m[1]+f['gate'][0][1]))
def views(d,e,A,B):   # from the eye's cell: which daughters he notices on a clear day, in the day fog (40 % and 10 % come through), and by their glow at night
    out=[]
    for K in(A,B):
        T_=K[:,:2].astype(int); D=np.hypot(T_[:,0]-e[0],T_[:,1]-e[1])*d['cell']; D=np.maximum(D,1); half=rays(d,e,T_,K[:,2]+K[:,3]/2); h=d['up'][tuple(T_.T)]+K[:,2]+K[:,3]*.75; big=K[:,3]*PX/D>=LINES; c=1-np.array([fog(x,y) for x,y in zip(D,h)]); out.append((half&big,half&big&(c>=.4),half&big&(c>=.1),rays(d,e,T_,K[:,2]+K[:,3]-5)&(D<=GLOW)))
    return [out[0][0]|out[1][0],out[0][1]|out[1][1],out[0][2]|out[1][2],out[0][3]]
def one(d,F,k,W,L_,pk,Q=None):
    c=d['cell']; b=np.array([p[0] for p in pk]); P=np.array([p[1:3] for p in pk],float); T_=[target(d,p,L_) for p in pk]; A=np.array([t[0][0] for t in T_]); B=np.array([t[0][1] for t in T_]); gate=[t[1] for t in T_]; D=np.hypot(P[:,None,0]-P[None,:,0],P[:,None,1]-P[None,:,1])*c+1e9*np.eye(len(P)); G=[]
    for g in gate:
        if g not in F.memo: F.memo[g]=F.far(g)
        G.append([F.memo[g][tuple(F.cells[F.node(h)])] for h in gate])
    G=np.array(G)+1e9*np.eye(len(P)); L=d['L']; km=lambda m:float(m.sum()*c*c/1e6); tier=b//10; zz,xx=np.indices(L.shape); U=np.zeros(L.shape,bool)
    for z,x in P: U|=np.hypot(zz-z,xx-x)*c<=PATROL
    r=dict(n=len(pk),types=len(set(b.tolist())),land=round(km(L),1),tiers={t:dict(km2=round(km(L&(k==t)),1),n=int((tier==t).sum()),circle=round(100*float((U&L&(k==t)).sum()/(L&(k==t)).sum()),1)) for t in(1,2,3,4)},circle=round(100*float((U&L).sum()/L.sum()),1),straight=[round(float(v)) for v in D.min(1)],walk=[round(float(v)) if v<1e8 else None for v in G.min(1)],tier=tier.tolist(),home=sorted(round(float(d['t'][g])) for g in [tuple(F.cells[F.node(h)]) for h in gate])[:3],routes={})
    for nm,(w,m) in W.items():
        E=np.hypot(w[:,None,0]-P[None,:,0],w[:,None,1]-P[None,:,1])*c; v=entries(E,m,PATROL); s=np.array([[x.sum() for x in views(d,(int(z),int(y)),A,B)] for z,y in w[::5].round().astype(int)]); v['view']=[round(100*float((s[:,j]>0).mean()),1) for j in range(4)]; v['many']=[round(float(s[:,j].mean()),2) for j in range(4)]; v['min']=round(float(m[-1]),1); r['routes'][nm]=v
    ring=[]
    for R in range(250,3001,250):   # 24 eyes round each daughter
        s=np.zeros(4); n=0
        for i in range(len(P)):
            for a in np.arange(24)*np.pi/12:
                e=(int(round(P[i,0]+R/c*np.sin(a))),int(round(P[i,1]+R/c*np.cos(a))))
                if min(e)<3 or max(e)>=d['n']-3 or not L[e]: continue
                n+=1; s+=[x[0] for x in views(d,e,A[i:i+1],B[i:i+1])]
        ring.append([R,n,*s.astype(int).tolist()])
    r['ring']=ring; return r
if __name__=='__main__':
    s=int(_k[4]); d=field('n',s); k=np.load(f'{_k[1]}/b{s}.npz')['k']; L_=(compounds(),fortresses()); F=Foot(d); F.memo={}; W=routes(d); J=json.load(open(f'{_k[2]}/p{s}.json')); o={sp:dict(fits=J[sp]['fits'],**(one(d,F,k,W,L_,J[sp]['pick']) if J[sp]['fits'] else dict(n=0,straight=[],walk=[],circle=None,routes={}))) for sp in CASES_}; o['walks']={n:dict(min=round(float(m[-1]),1),line=w[::10].round().astype(int).tolist()) for n,(w,m) in W.items()}
    json.dump(o,open(f'{_k[3]}/d{s}.json','w')); print(s,{q:(o[q]['n'],q3([v for v in o[q]['walk'] if v is not None]),[(v['n'],v['share'],v['view']) for v in o[q]['routes'].values()][:2]) for q in CASES_})
