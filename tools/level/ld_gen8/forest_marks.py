# FOREST-RULE-1, page 2: what stands in the forest the player wakes in, by rule and seed. python forest_marks.py <folder with g_<seed>.bin> <out.json> <seed>
import sys,json,os; from forest_rule import *
from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import dijkstra
G1,G2=(int(v) for v in os.environ.get('GAPS','160 220').split())
SPEED=1.5                       # m/s through deep snow, a guess: the game's walk is 2.18
BAND=dict(hull=(300,600),soldier=(200,400),crate=(400,800),ritual=(700,1200),machine=(900,1500))   # walk from the wreck where the FIRST of a kind must lie, m
HA=dict(hull=40,soldier=25,crate=40,machine=65,box=18)      # one of these for so many ha of the patch
LOW_N=dict(hull=3,soldier=4,crate=3,machine=2,box=5)       # at least
APART=dict(hull=450,soldier=250,crate=350,machine=500,box=150,ritual=0,berry=0)   # from the same kind, m
SLOPE=dict(hull=18,soldier=25,crate=22,machine=12,ritual=10,box=28,berry=30)       # mean over 40 m, degrees
CLEAR=dict(hull=120,soldier=80,crate=100,machine=200,ritual=200,box=90,berry=90)   # from every other find, m
SEE=dict(hull=90,ritual=90,machine=60,crate=45,soldier=35,box=30,berry=25)         # from how far he notices one between the trees, m; guesses
GAP=((600,G1),(1e9,G2))      # no spot of the forest farther than this from a find: up to 600 m walk from the wreck, then beyond, m
LANE=int(os.environ.get('LANE','300')); INLANE=10   # m long; m from its middle line at which he is in it
WRECK=150; RIM=30; ORDER=('hull','ritual','machine','soldier','crate','box'); ALL=ORDER+('berry',)
def noise(seed,shape,k): return np.random.default_rng([seed,k]).random(shape)
def walks(f,P):   # shortest walks inside the patch, on ground he can walk
    n=P.shape[0]; ix=np.full(P.shape,-1); c=np.argwhere(P); ix[tuple(c.T)]=np.arange(len(c)); t=(f['H']+f['W']); A=[];B=[];D=[]
    for dz,dx in((0,1),(1,0),(1,1),(1,-1),(1,2),(2,1),(1,-2),(2,-1)):
        q=np.roll(ix,(-dz,-dx),(0,1)); m=(ix>=0)&(q>=0); u=np.roll(t,(-dz,-dx),(0,1)); A.append(ix[m]); B.append(q[m]); D.append(np.sqrt((dz*dz+dx*dx)*f['C']**2+(u-t)[m]**2))
    return c,ix,coo_matrix((np.concatenate(D),(np.concatenate(A),np.concatenate(B))),shape=(len(c),)*2).tocsr()
def lane(f,P,Wk,i,st):   # the lane of broken trees an old hull cut as it came down: LANE m, straight, through forest he can walk, and as square as it can be to the way from the wreck, so that he walks into it
    if not LANE: return None
    C=f['C']; best=None
    for a in range(0,360,10):
        r=np.arange(0,LANE,C/2); z=np.rint(i[0]+r*np.cos(np.radians(a))/C).astype(int); x=np.rint(i[1]+r*np.sin(np.radians(a))/C).astype(int); ok=P[z,x]; v=ok.mean()+.35*abs(np.sin(np.radians(a)-np.arctan2(i[1]-st[1],i[0]-st[0])))
        if best is None or v>best[0]: best=(v,a)
    a=np.radians(best[1]); return dict(deg=best[1],end=[round(i[0]+LANE*np.cos(a)/C,1),round(i[1]+LANE*np.sin(a)/C,1)])
def place(f,F,st,seed):
    C=f['C']; lab,z=big(F,C); P=(lab==lab[st])&f['foot']&(f['sl']<=WALK); lb,_=label(P,np.ones((3,3))); P=lb==lb[st]; ha=float(z[lab[st]]); c,ix,G=walks(f,P); w,pr=dijkstra(G,directed=False,indices=ix[st],return_predecessors=True)
    Wk=np.full(P.shape,np.inf); Wk[tuple(c.T)]=w; sl=mean(f['sl'],f['L'],40,C); I=np.indices(P.shape); D=lambda a:np.hypot(I[0]-a[0],I[1]-a[1])*C; rim=EDT(np.pad(lab==lab[st],1))[1:-1,1:-1]*C
    base=P&np.isfinite(Wk)&(rim>=RIM)&(f['river']>=20)&(f['W']<=0)&(D(st)>=WRECK); low=-f['rel']; M=[]
    N_={k:np.full(P.shape,9999.) for k in (None,)+ALL}; near=lambda k=None:N_[k]
    def seen(k,i): e=D(i); N_[None]=np.minimum(N_[None],e); N_[k]=np.minimum(N_[k],e)
    def put(k,ok,score,why,e=0):   # e = how far the limits have eased, 0 to 7: only for a kind that would else be short of its least number
        ok=ok&base&(sl<=SLOPE[k]*(1+.12*e))&(near()>=CLEAR[k]*(1-.11*e))&(near(k)>=APART[k]*(1-.11*e))
        if not ok.any(): return False
        i=np.unravel_index(np.where(ok,score,-1e9).argmax(),ok.shape); M.append(dict(kind=k,at=[int(i[0]),int(i[1])],xz=list(map(int,xz(f,i))),m=round(float(D(st)[i])),walk=round(float(Wk[i])),up=round(float(f['up'][i]-f['up'][st])),slope=round(float(sl[i])),why=why)); seen(k,i)
        if k=='hull': M[-1]['lane']=lane(f,P,Wk,i,st)
        return True
    for k in ORDER:
        n=1 if k=='ritual' else max(LOW_N[k],round(ha/HA[k])); r=noise(seed,P.shape,ORDER.index(k)+1); hulls=near('hull')
        # the cause of each kind, as a score of 0 to about 1; the seed only parts spots that are about as good
        even=np.clip(near()/600,0,1)
        why=dict(hull='the slope that caught it',ritual='calm ground, far from the hulls',machine='level ground, room for a big fire',soldier='in the lee, on his way from a hull',crate='fell from a hull, on the line behind it',box='the emptiest spot left')[k]
        s=dict(hull=1-np.abs(sl-12)/12+even,ritual=1-sl/10+np.clip(hulls/600,0,1),machine=1-sl/12+even,soldier=np.clip(f['shel']/25,0,1)+np.where((hulls>=100)&(hulls<=300),.6,0)+.6*even,crate=np.where((hulls>=150)&(hulls<=400),.6,0)+.8*even,box=3*np.clip(near()/600,0,1.5))[k]+.25*r
        got=0; least=LOW_N.get(k,1)
        if k in BAND:
            a,b=BAND[k]
            for e in range(8):
                if put(k,(Wk>=a*(1-.08*e))&(Wk<=(b*(1+.2*e) if e<7 else 1e9)),s-np.where(np.isfinite(Wk),(Wk-a)/(b-a),0),why,e): got=1; M[-1].update(first=True,eased=e); break
        a=BAND[k][0] if k in BAND else 0
        while got<n and put(k,Wk>=a,s,why): got+=1
        for e in range(1,8):
            while got<least and put(k,Wk>=a*(1-.08*e),s,why,e): got+=1; M[-1]['eased']=e
    lim=np.where(Wk<=GAP[0][0],GAP[0][1],GAP[1][1]).astype(float)   # frozen berries close the empty stretches, the emptiest first
    while True:
        a=np.where(P&np.isfinite(Wk)&(D(st)>=WRECK),np.minimum(near(),D(st))/lim,0)
        if a.max()<=1 or len(M)>150: break
        i=np.unravel_index(a.argmax(),a.shape); e=D(i); r=noise(seed,P.shape,9)
        if not put('berry',e<=60,-e/60+.5*r,'closes an empty stretch'): P2=e<=60; lim[P2]=1e9
    return M,Wk,P,(c,ix,pr,w),ha
def beats(f,st,M,T,P):   # he walks from the wreck to far places by the shortest way in the forest: the minutes between two new finds
    c,ix,pr,w=T; C=f['C']; far=np.argwhere(P&np.isfinite(ix)); W=w[ix[tuple(far.T)]]; want=far[W>=min(900,.6*np.nanmax(W[np.isfinite(W)]))]; ends=[]
    for i in want[np.argsort(-w[ix[tuple(want.T)]],kind='stable')]:
        if all(np.hypot(*(i-e))*C>=150 for e in ends): ends.append(i)
    at=np.array([m['at'] for m in M]); see=np.array([SEE[m['kind']] for m in M]); G=[];first=[];N=[]
    for e in ends:
        p=[ix[tuple(e)]]
        while pr[p[-1]]>=0: p.append(pr[p[-1]])
        p=np.array(p[::-1]); q=c[p]; t=w[p]/SPEED/60; h=np.hypot(q[:,None,0]-at[None,:,0],q[:,None,1]-at[None,:,1])*C<=see
        for j,m in enumerate(M):
            if m.get('lane'): a=np.array(m['at'],float); v=np.array(m['lane']['end'])-a; u=np.clip(((q-a)@v)/(v@v),0,1); h[:,j]|=np.hypot(*(q-a-u[:,None]*v).T)*C<=INLANE
        hit=np.where(h.any(0),t[h.argmax(0)],np.inf); s=np.sort(hit[np.isfinite(hit)]); g=np.diff(np.r_[0,s,t[-1]]); G+=list(g); first.append(s[0] if len(s) else np.inf); N.append((len(s),t[-1],g.max()))
    N=np.array(N); return dict(ways=len(ends),empty_ways=int((N[:,0]==0).sum()),gap_median=round(float(np.median(G)),1),gap_90=round(float(np.percentile(G,90)),1),worst_median=round(float(np.median(N[:,2])),1),worst=round(float(N[:,2].max()),1),first_median=round(float(np.median(first)),1),first_worst=round(float(max(first)),1),finds_a_way=round(float(N[:,0].mean()),1),minutes_a_way=round(float(N[:,1].mean()),1))
if __name__=='__main__':
    s=int(sys.argv[3]); f=facts(net(f'{sys.argv[1]}/g_{s}.bin')); F,_=forest(f); st=start(f,F)['i']; M,Wk,P,T,ha=place(f,F,st,s); b=beats(f,st,M,T,P); n={k:sum(m['kind']==k for m in M) for k in ALL}
    o=dict(seed=s,start=st,patch_ha=round(ha),farthest_walk=round(float(Wk[np.isfinite(Wk)].max())),counts=n,first={k:min((m['walk'] for m in M if m['kind']==k),default=None) for k in ALL},beats=b,marks=M); json.dump(o,open(sys.argv[2],'w'),indent=1); print({k:v for k,v in o.items() if k!='marks'}); np.savez_compressed(sys.argv[2]+'.npz',Wk=Wk,F=F,P=P)
