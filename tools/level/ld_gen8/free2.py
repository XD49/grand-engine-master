# LD-CLIFF-FREE-1, second part: how far the cold lets him go, which finds he gets, and where the pilot, the mast and the small wreck go.
# LDGEN2_DATA=<dump folder> python free2.py <folder with fr_N.pkl of free1.py> <outdir> <seeds...>
import sys; _x=sys.argv; sys.argv=[_x[0],'','']
from free1 import *; import free1
R_='D:/Game Dev/Dopamine Factory/reports/systems/sys-cold-gate-1'; sys.path.insert(0,R_); _c=os.getcwd(); import curve2 as SY; os.chdir(_c); sys.argv=_x; P=(.05,20,1.5); WIND=1.2; STAY=60; DT=4   # Systems' approved-rule curve, version 2, a calm day; one minute at the far end
FULL=10.   # minutes: the Lead's limit for one way
def trip(cl,t,h):   # Systems' body, along the way (minutes, metres above the crash), one minute there, and back. True: some warmth left
    z=SY.mk(1,WIND,*P,cl); T=t[-1]*60
    for u in np.arange(0,2*T+STAY,DT):
        z.tick(float(np.interp(min(u,T,max(0,2*T+STAY-u)),t*60,h)),SY.K[cl][0],DT)
        if z.dead is not None or z.w<=0: return False
    return True
def tree(d,lim):
    f=cost(d,hands=True); sl=d['sl'].ravel(); H=d['H'].ravel()
    if lim>60: g=f; f=lambda p,q,L:(lambda w,m:np.where(np.isfinite(w)|(m<=60)|~d['land'].ravel()[p]|~d['land'].ravel()[q],w,np.hypot(L,np.abs(H[q]-H[p]))/C8VB))(g(p,q,L),np.maximum(sl[p],sl[q]))
    a,pr=dijkstra(graph(d,f),indices=d['i0'],return_predecessors=True); return a/60,pr
import cliff; C8VB=cliff.VB
def one(s):
    V=pickle.load(open(f'{_x[1]}/fr_{s}.pkl','rb')); q=base(s); d=q['d']; N,c=d['N'],d['cell']; up=d['H']-d['h0']; X,Z=d['X'],d['Z']; t,pr=tree(d,60); tg,pg=tree(d,91); memo={}
    def ok(cl,k,gear=False):
        m=(cl,k,gear)
        if m not in memo: p=np.asarray(path(pg if gear else pr,k)); memo[m]=len(p)<2 or trip(cl,(tg if gear else t)[p],up.flat[p])
        return memo[m]
    F=[]
    for f in V['F']:
        k=f['i']*N+f['j']; a=t[k] if f['hands'] else tg[k]; e=dict(k=int(k),up=f['up'],climb=f['climb'],hands=f['hands'],t=float(a),xz=[float(X.flat[k]-d['start'][0]),float(Z.flat[k]-d['start'][1])])
        if a<=FULL*1.5: e.update({cl:ok(cl,k,not f['hands']) for cl in('coat','made','suit')})
        F.append(e)
    rock=V['rock']; walk=np.isfinite(q['T0'])&d['land']&(d['W']<=0)&~rock
    T=t.reshape(N,N); sl3=maximum_filter(d['sl'],size=3); eye=(d['start'][0],d['start'][1],d['h0']+1.7); see=seen(d,eye,t=14.)[0]   # the lamp of the 16 m mast shows from the crash
    c1=[k for k in np.flatnonzero(walk&see&(up>=25)&(up<=45)&(d['sl']<=20)&(q['dw']>25)) if 4<=t[k]<=8]; c1.sort(key=lambda k:t[k]); pilot=next((k for k in c1[:80] if ok('made',k)),None)
    sh,off,_=slopes(q); wr=None; tw=None; first=None
    if pilot is not None:
        a,_=dijkstra(graph(d,cost(d,hands=True)),indices=pilot,return_predecessors=True); a=a/60; w=np.zeros(0,int); lim=None
        for lim in(11,15,20):   # the wreck's ground: ART-WRECK-S3 stands well to 15 degrees, and to 20 at most
            w=np.flatnonzero((up>=80)&(up<=110)&(sh<=lim)&(off<=1.2)&(q['dw']>25)&(d['E8']>300)&(T<=14)); w=w[np.argsort(t[w])]; wr=next((int(k) for k in w[:400] if ok('suit',k) and not ok('made',k)),None)
            if wr is not None: break
       
        first=next((float(a[k]) for k in w[:1]),None); tw=None if wr is None else float(a[wr])
    pt=lambda k:None if k is None else dict(k=int(k),xz=[round(float(X.flat[k]-d['start'][0])),round(float(Z.flat[k]-d['start'][1]))],up=round(float(up.flat[k])),t=round(float(t[k]),1),slope=round(float(d['sl'].flat[k])),seen=bool(q['vis'].flat[k]),steepest_way=round(float(d['sl'].flat[np.asarray(path(pr,k))].max())),walk_only=round(float(q['T0'].flat[k]),1),way=[[round(float(X.flat[p]-d['start'][0])),round(float(Z.flat[p]-d['start'][1]))] for p in path(pr,k)])
    out=dict(seed=s,pilot=pt(pilot),wreck=pt(wr),pilot_to_wreck=tw,nearest_flat_80_110=first); G=[f for f in F if f['t']<=FULL]
    out.update(find10=len(G),hand10=sum(f['hands'] for f in G),gear10=sum(not f['hands'] for f in G),**{cl+'10':sum(f[cl] for f in G) for cl in('coat','made','suit')},bar10=sum(f['climb']<=12.9 for f in G),nearest=min(f['t'] for f in F),find15=sum(f['t']<=15 for f in F),finds=F)
    if s in MAPS:   # how far he gets: every third cell he can reach in 15 minutes
        m=np.zeros((N,N),np.int8); ii=[int(k) for k in np.flatnonzero(T<=15) if (k//N)%3==1 and (k%N)%3==1]; M={cl:{} for cl in('coat','made','suit')}
        for k in ii:
            v=3 if t[k]<=0 else sum(1 for cl in('coat','made','suit') if ok(cl,k)); i,j=divmod(k,N); m[i-1:i+2,j-1:j+2]=v+1
        m[T>15]=0; V['reach']=m; hi={}
        for n,cl in enumerate(('coat','made','suit')): z=(m>=4-n)&(T<=FULL); z2=(m>=4-n); hi[cl]=dict(high10=round(float(np.percentile(up[z],99.5))),far10=round(float(d['D'][z].max())),high15=round(float(np.percentile(up[z2],99.5))),share10=round(float(z.sum()/((T<=FULL)&(m>0)).sum()),2))
        out['reach']=hi
    V.update(T=T,o=out); pickle.dump(V,open(f'{_x[2]}/f2_{s}.pkl','wb')); return out
MAPS=tuple(json.loads(os.environ.get('MAPS','[1,2,3]')))
if __name__=='__main__':
    O=[]
    for s in map(int,_x[3:]): o=one(s); O.append(o); print(json.dumps({k:v for k,v in o.items() if k!='finds'}),flush=True)
    json.dump(O,open(f'{_x[2]}/f2_{_x[3]}.json','w'))
