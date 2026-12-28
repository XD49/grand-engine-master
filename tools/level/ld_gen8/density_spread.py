# LD-DENSITY-1, second round: half of the nests and rebel bases, and most natural landmarks, go to the EMPTY ground. python density_spread.py <bio> <folder of density_place.py> <rail folder> <foundry folder> <out> <seed>
# No chance: every spot is the one that brings the most empty ground within REACH of a landmark. Every count and distance here is a stand-in. The daughters, their states and the pulled pairs are those of density_layers.py
import sys,json; _z=sys.argv; import density_layers as Y_; from density_layers import *; from scipy.signal import fftconvolve
REACH=800; FARD=1000; APARTL=800; PASS=400; FOGSEE=135; FIRST15=15*60*SPEED   # m: a landmark takes the emptiness off this much ground round it; from a daughter's middle; between two landmarks, but not between a nest and its wreck; he passes one; m at which the day fog hides nine tenths of a thing; m on foot in 15 minutes
FLOOR=dict(fall=25,gorge=30,rock=20,cave=100,vent=45)   # m, and for the vent 60 less the slope: about what the weakest one of the first round had
WRECKS=(3,8); MORE=36; SCRAP=(300,500); LOOK=30   # MORE = further wrecks, only to see how many it would take; old wrecks in the first 15 minutes and beyond them, and one aircraft graveyard more; m from a wreck to its nest; m a ridge stands over the ground 300 m round it
WAYS=('wreck','nest')   # these go where the most trips from home still pass nothing within PASS m. The others go where the most ground is empty within REACH m
def trips(d):   # how many cells of the land have their shortest way from home over each cell. It knows no single walk, only where all ways run together
    t=np.where((d['k']==1)&d['L'],d['t'],np.inf); n=t.shape[0]; to=np.full(n*n,-1); f=t.ravel(); left=np.isfinite(t)
    for w in(3,7,13): m=MN(np.where(np.isfinite(t),t,1e9),w); r_=w//2; p=np.pad(np.where(np.isfinite(t),t,1e9),r_,constant_values=1e9); q=np.flatnonzero(left.ravel()&(to<0)&(m.ravel()<f)); z,x=q//n,q%n; b=np.full(len(q),1e9); a=np.zeros(len(q),int); [(lambda v,u:(a.__setitem__(u,(z[u]+i)*n+x[u]+j),b.__setitem__(u,v[u])))(v,v<b) for i in range(-r_,r_+1) for j in range(-r_,r_+1) for v in(p[z+i+r_,x+j+r_],)]; to[q]=a
    T_=left.ravel().astype(float).tolist(); P=to.tolist()
    for i in np.argsort(-np.where(left.ravel(),f,-1))[:int(left.sum())].tolist():
        if P[i]>=0: T_[P[i]]+=T_[i]
    return np.array(T_).reshape(n,n)
def disc(r,c): n=int(r/c); z,x=np.ogrid[-n:n+1,-n:n+1]; return ((z*z+x*x)*c*c<=r*r).astype('f4')
class Empty:
    def __init__(o,d,k,DD,L0):
        o.d=d; o.c=d['cell']; o.k=k; L=d['L']; o.zz,o.xx=np.indices(L.shape); o.t=np.where((d['k']==1)&L,d['t'],np.inf); o.foot=np.isfinite(o.t); o.A=list(DD)+list(L0); o.nd=np.min([o.D(q['at']) for q in DD],0); edge=np.minimum(np.minimum(o.zz,o.xx),d['n']-1-np.maximum(o.zz,o.xx))>20; o.ok=o.foot&edge&(d['icethick']<=.4)&(d['A']<25e4)&(o.nd>=FARD)&(o.D(d['i'])>=300); o.w=np.where(o.foot,trips(d),0); o.sl=uniform_filter(d['sl'].reshape(L.shape).astype('f4'),5)
    def D(o,a): return np.hypot(o.zz-a[0],o.xx-a[1])*o.c
    def put(o,m,layer,kind,score=None,reach=None,ground=None,apart=APARTL,free=()):   # of all spots in m the one that opens the most empty ground
        m=m.copy(); by=layer in WAYS and ground is None; reach=reach or (PASS if by else REACH); e=(o.foot if ground is None else ground).copy(); w=o.w if by else 1.
        for q in o.A: v=o.D(q['at']); e&=v>reach; m&=v>=(0 if any(q is u for u in free) else apart)
        if not m.any(): return None
        g=fftconvolve((e*w).astype('f4'),disc(reach,o.c),'same'); i=np.unravel_index(np.where(m,g,-1).argmax(),m.shape); q=dict(layer=layer,kind=kind,at=[int(v) for v in i],size=round(float(score[i]),1) if score is not None else round(float(o.sl[i]),1),tier=int(o.k[i]),opens=round(float(g[i])*o.c**2/1e6,2),where='empty'); o.A.append(q); return q
def spread(d,k,F,DD,NA,NE,RB,sites):
    c=d['cell']; H=d['H']; keep=[next(q for q in NA if q['kind']==b) for b in('fall','gorge','rock')]; n=lambda b,w,m:[q for q in b if q['kind']==w][:m]
    ne=n(NE,'dead daughter',2)+n(NE,'slag tip',2); rb=n(RB,'over a daughter',2)+n(RB,'over the rail',1); E=Empty(d,k,DD,keep+ne+rb); M=natural(d,k,F,True); N=[];B=[];R=[];W=[]
    g=[q for q in sites if q['code']==402]
    if g: i=[int(v) for v in g[0]['at']]; W.append(dict(layer='wreck',kind='aircraft graveyard',at=i,size=0,tier=int(k[tuple(i)]))); E.A.append(W[0])
    near=E.foot&(E.t<=FIRST15); flat=E.ok&(E.sl<=12)
    for j in range(WRECKS[0]): q=E.put(flat&(E.t>=60*4*SPEED)&(E.t<=(60*8*SPEED if j==0 else FIRST15)),'wreck','near home',None,PASS,near,400); W+=[q] if q else []
    for b,m in(('gorge',1),('rock',1),('fall',2),('vent',1),('cave',2)):   # the kinds with the least good ground first
        for _ in range(m): q=E.put((M[b]>=FLOOR[b])&(E.nd>=FARD)&(E.D(d['i'])>=300),'natural',b,M[b]); N+=[q] if q else []
    over=uniform_filter(H-ringmean(H,c,300),3)
    for _ in range(6-len(rb)): q=E.put(E.ok&(E.sl<=32)&(over>=LOOK),'rebel','ridge over a valley',over); B+=[q] if q else []
    for _ in range(WRECKS[1]): q=E.put(flat,'wreck','old wreck'); W+=[q] if q else []
    for _ in range(8-len(ne)):   # at scrap, on its emptiest side; a wreck feeds one nest
        m=np.zeros(H.shape,bool); used=[tuple(q['by']) for q in R]; f=[w for w in W if tuple(w['at']) not in used and w['kind']!='near home']
        for w in f: v=E.D(w['at']); m|=(v>=SCRAP[0])&(v<=SCRAP[1])
        q=E.put(m&E.ok&(E.sl<=20),'nest','at a wreck',None,free=f)
        if q: q['by']=min((w['at'] for w in f),key=lambda a:np.hypot(a[0]-q['at'][0],a[1]-q['at'][1])); R.append(q)
    X=[]
    for _ in range(MORE): q=E.put(flat,'wreck','one more',apart=500); X+=[q] if q else []
    return keep+N,ne+R,rb+B,W,X
half=lambda A:np.array([(55 if q['fort'] else 125) if q['layer']=='daughter' else 0 for q in A],float)   # m from the middle to the wall: a daughter is passed when he comes near her wall
def stats(d,F,DD,O_,W,memo):
    A=DD+O_; c=d['cell']; P=np.array([q['at'] for q in A],float); o=dict(all=A,count={l:sum(q['layer']==l for q in A) for l in('daughter','natural','nest','rebel','wreck')},pairs=pairs(A,c),routes={},first={}); cl=[tuple(F.cells[F.node(q['at'])]) for q in A]
    for a in cl:
        if a not in memo: memo[a]=F.far(a)
    G=np.array([[memo[a][b] for b in cl] for a in cl]); h=[float(d['t'][a]) for a in cl]; o['near_all']=[round(float(v)/SPEED/60,1) for v in (G+1e9*np.eye(len(A))).min(1)]; o['tour_all']=tour(G,h,range(len(A))); o['home']=[round(v/SPEED/60,1) for v in h]
    for nm,(w,m) in W.items():
        E=np.hypot(w[:,None,0]-P[None,:,0],w[:,None,1]-P[None,:,1])*c-half(A); r=entries(E,m,PASS); r['min']=round(float(m[-1]),1); r['who']=[int(j) for j in sorted((j for j in range(len(A)) if (E[:,j]<=PASS).any()),key=lambda j:(E[:,j]<=PASS).argmax())]; r['close']=entries(E,m,FOGSEE)['at']; o['routes'][nm]=r
    zz,xx=np.indices(d['L'].shape); foot=(d['k']==1)&d['L']&np.isfinite(d['t']); near=np.min([np.hypot(zz-p[0],xx-p[1])*c-h_ for p,h_ in zip(P,half(A))],0); n15=foot&(d['t']<=FIRST15); o['first']=dict(ground=round(100*float((near[n15]<=PASS).mean()),1),landmarks=sum(v<=15 for v in o['home'])); o['empty_ground']=[round(100*float((near[foot]>r).mean()),1) for r in(400,800,1200)]; return o
if __name__=='__main__':
    s=int(_z[6]); d=field('n',s); k=np.load(f'{_z[1]}/b{s}.npz')['k']; F=Foot(d); F.memo={}; pk=json.load(open(f'{_z[2]}/p{s}.json'))[SP]['pick']; fo=json.load(open(f'{_z[4]}/f{s}.json')); DD,NA,NE,RB=build(d,k,F,pk,json.load(open(f'{_z[3]}/r{s}.json')),fo['sites'],fo['gate']); W=routes(d); m={}; N,R,B,X,X2=spread(d,k,F,DD,NA,NE,RB,fo['sites'])
    o=dict(before=stats(d,F,DD,NA+NE+RB,W,m),moved=stats(d,F,DD,N+R+B,W,m),after=stats(d,F,DD,N+R+B+X,W,m),walks={a:w[0][::5].round(1).tolist() for a,w in W.items()})
    P=np.array([q['at'] for q in DD+N+R+B+X+X2],float); hw=half(DD+N+R+B+X+X2); n0=len(P)-len(X2); o['more']={len(X)+j:[entries(np.hypot(w[:,None,0]-P[None,:n0+j,0],w[:,None,1]-P[None,:n0+j,1])*d['cell']-hw[:n0+j],m_,PASS)['empty'] for w,m_ in W.values()] for j in range(0,len(X2)+1,12)}
    json.dump(o,open(f'{_z[5]}/s{s}.json','w'))
    for a in('before','moved','after'): v=o[a]; print(s,a,v['count'],'300 m',sum(p[0]<=300 for p in v['pairs']),'empty',[r['empty'] for r in v['routes'].values()],'passed',[r['n'] for r in v['routes'].values()],v['first'],v['empty_ground'],'tour',round(sum(v['tour_all'])))
