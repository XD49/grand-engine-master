# LD-SLEEPER-1 version 3: one rule that gives ALL good places for a sleeper on a seed, and three of them for the first proof.
# LDGEN2_DATA=<dump folder> python sleeper2.py <outdir> <seeds...>
import sys; _u=sys.argv; sys.argv=[_u[0],'','']
from sleeper1 import *; import itertools
sys.argv=_u; APART=150.; STORM=400.   # metres. APART: he has escaped at 150 m, so two sleepers never share one fight. STORM: not at the map's edge
def good(q):   # the ground test, for every point of the land at once. Knows only the land, the lakes, the trees' rule and where he can walk
    t,_=search(q); d=q['d']; return t['flat']&t['bank']&t['water']&t['trees']&d['home']&(d['E8']>STORM)&(d['D']>=APART)   # the crash is his first home: nothing within 150 m of it
def places(q,ok,seed,apart=APART,taken=(),first=()):   # `first`: places that go into the list before the random ones. good points in a random order (the seed's), each at least `apart` from the ones kept and from `taken` (old places, his buildings), and with two sides or more open to machines
    d=q['d']; X,Z=d['X'].ravel(),d['Z'].ravel(); free=ok.copy().ravel(); c=d['cell']; N=d['N']; r=int(apart/c)+1; y,x=np.mgrid[-r:r+1,-r:r+1]; disc=np.hypot(x,y)*c<apart; F=free.reshape(N,N); K=[]
    def block(k):
        i,j=divmod(int(k),N); a,b=max(0,i-r),max(0,j-r); e,f=min(N,i+r+1),min(N,j+r+1); F[a:e,b:f]&=~disc[a-i+r:e-i+r,b-j+r:f-j+r]
    for k in taken: block(k)
    for k in first: K.append(int(k)); block(k)
    for k in np.random.default_rng(seed).permutation(np.flatnonzero(ok)):
        if not F.flat[k]: continue
        n,_=sides(rays(d,X[k],Z[k])[1])
        if n>=2: K.append(int(k)); block(k)
        else: F.flat[k]=False
    return K
def easy(q,v): return v[2]==0 and v[3]<=20 and q['bank'].flat[v[1]]<=10   # dry, no more than 20 degrees on the way, no more than 10 near the sleeper
def three(q,ok):   # the first proof: three places 300 to 600 m out, in directions at least 90 degrees apart, with a dry and gentle way
    d=q['d']; X,Z=d['X'],d['Z']; T=q['T0']; b=np.degrees(np.arctan2(X-d['start'][0],Z-d['start'][1]))%360; C=[]; hid=edt(~(d['land']&~q['vis']))*d['cell']
    for need,lo,hi,ang in((1,300,600,90),(1,300,600,75),(1,300,600,60),(0,300,600,90),(0,300,600,75),(0,250,800,90),(0,250,800,60)):   # need: one of the three must be easy; the angle gives way first
        m=ok&(d['D']>=lo)&(d['D']<=hi)&(T<=10); A=[]
        for g in range(0,360,10):   # the best place in each 10 degrees of the compass
            ix=np.flatnonzero(m&(b>=g)&(b<g+10)); R=[]
            for k in ix[np.argsort(T.flat[ix])][::max(1,len(ix)//60)]:
                p=np.asarray(path(q['pr'],k)); ice=float((d['W'].flat[p]>0).sum()*d['cell']); st=float(d['sl'].flat[p].max()); R.append((abs(d['D'].flat[k]-420)/60+ice/30+max(0,st-15)/4+q['bank'].flat[k]/8,int(k),ice,st))
            open2=lambda v:sides(rays(d,X.flat[v[1]],Z.flat[v[1]])[1])[0]>=2; R.sort(); A+=[v for v in R[:3] if open2(v)][:1]+[v for v in R if easy(q,v) and open2(v)][:1]   # the best of this direction, and the best easy one
        far=lambda u,v:abs((b.flat[u[1]]-b.flat[v[1]]+180)%360-180); best=min(((u[0]+v[0]+w[0],(u,v,w)) for u,v,w in itertools.combinations(A,3) if min(far(u,v),far(u,w),far(v,w))>=ang and(not need or any(easy(q,a) for a in(u,v,w)))),default=None,key=lambda a:a[0])
        if best: return best[1],(lo,hi,ang)
    return sorted(A)[:1],None
def row(q,v):
    d=q['d']; X,Z=d['X'],d['Z']; k=v[1]; p=np.asarray(path(q['pr'],k)); s_,fr,_=rays(d,X.flat[k],Z.flat[k]); n,_=sides(fr); P=lambda a:[round(float(X.flat[a]-d['start'][0]),1),round(float(Z.flat[a]-d['start'][1]),1)]
    return dict(sleeper_world_xz=[round(float(X.flat[k]),1),round(float(Z.flat[k]),1)],sleeper_from_crash_xz=P(k),straight=round(float(d['D'].flat[k])),walk_m=round(float(np.hypot(np.diff(X.flat[p]),np.diff(Z.flat[p])).sum())),walk_min=round(float(q['T0'].flat[k]),1),bearing_from_crash=round(float(np.degrees(np.arctan2(*P(k)))%360)),steepest25=round(float(q['bank'].flat[k]),1),rays25=[round(float(a),1) for a in s_[:,:10].max(1)],sides_open=n,faces=round(float((q['pl'][2].flat[k]+180)%360)),easy=bool(easy(q,v)),steepest_way=round(v[3],1),lake_ice_on_way_m=round(v[2]),height=round(float(d['H'].flat[k]-d['h0']),1),seen_by_watcher=bool(q['vis'].flat[k]),way=[P(a) for a in p])
def one2(s):
    q=plain(s); q['pl']=slopes(q); ok=good(q); d=q['d']; V,how=three(q,ok); K=places(q,ok,s,first=[v[1] for v in V]); D,up,T=d['D'].flat[K],(d['H']-d['h0']).flat[K],q['T0'].flat[K]; near=K[int(np.argmin(D))]; again=places(q,ok,s+1000,taken=K[:20])
    return dict(seed=s,crash_world_xz=[round(float(v),1) for v in d['start']],places_1km=int((D<=1000).sum()),places_1km_walk10=int(((D<=1000)&(T<=10)).sum()),places_all=len(K),low20=int((up<=20).sum()),low50=int((up<=50).sum()),good_share=round(float(ok.sum()/d['land'].sum()),3),second_run=len(again),limits=how,places=[row(q,v) for v in V]),dict(K=K,V=[v[1] for v in V],d={k:d[k] for k in('N','cell','start','H','W','sl','X','Z','D','h0','land')},pr=[[int(a) for a in path(q['pr'],v[1])] for v in V])
if __name__=='__main__':
    O=[]
    for s in map(int,_u[2:]):
        o,V=one2(s); O.append(o); pickle.dump(V,open(f'{_u[1]}/s3_{s}.pkl','wb')); print({k:v for k,v in o.items() if k!='places'},[(p['straight'],p['walk_min'],p['bearing_from_crash'],p['steepest25'],p['steepest_way'],p['lake_ice_on_way_m']) for p in o['places']],flush=True)
    json.dump(O,open(f'{_u[1]}/s3_{_u[2]}.json','w'))
