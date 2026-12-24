# LD-WRECK-SEEN-1: how a natural world could lead him from the pilot to the small wreck. 8 km land, 1 m ground.
# LDGEN2_DATA=<dump folder> FINE=<folder with gN_0.bin> python wreck_seen.py <folder with f2_N.pkl> <out.json> <seeds...>
import sys; _t2=sys.argv; sys.argv=[_t2[0],_t2[1],'x']
from trip1 import *; import trip1 as T1, land1m as LM, free2 as F2
from scipy.ndimage import map_coordinates
PX=1080/2/np.tan(np.radians(35)); TALL_W=4.5; MINPX,CLEAR=15,.4   # 4.5: the hull on its snow; its fin is thin and stands about 7.6. 70 degrees is the game (OneValleySettings, fov). guesses, 1080 lines; he notices a dark thing that is 15 lines tall and keeps 40 % of its darkness in the day fog
KIND=[('wing',3.7),('chute',5.)]; STRIP=40.; ART=.15
def see(d,e,p,tall,eye=1.7,part=.5):   # e, p: metres from the crash. True when the upper half of the thing is in free sight on the 1 m ground
    h=d['raw']; at=lambda x,z: map_coordinates(h,[np.atleast_1d(z)+1000,np.atleast_1d(x)+1000],order=1,mode='nearest'); a=float(at(*e)[0])+eye; b=float(at(*p)[0])+tall*part; D=float(np.hypot(p[0]-e[0],p[1]-e[1])); u=np.arange(2,max(3,D-2))/max(D,3); return bool((at(e[0]+(p[0]-e[0])*u,e[1]+(p[1]-e[1])*u)<=a+(b-a)*u).all())
def left(d,e,p): D=float(np.hypot(p[0]-e[0],p[1]-e[1])); return 1-T1.fog(D,float(d['raw'][int(round(p[1]))+1000,int(round(p[0]))+1000]-d['h0']))
def notice(d,e,p,tall): D=float(np.hypot(p[0]-e[0],p[1]-e[1])); return tall*PX/max(D,1)>=MINPX and left(d,e,p)>=CLEAR and see(d,e,p,tall)
def reach_m(tall,up): return max(x for x in range(20,700,5) if tall*PX/x>=MINPX and 1-T1.fog(x,up)>=CLEAR)
def sky(d,e,p,tall):   # his line over the middle of the thing goes on without meeting land inside the dumped box
    h=d['raw']; a=float(h[int(round(e[1]))+1000,int(round(e[0]))+1000])+1.7; b=float(h[int(round(p[1]))+1000,int(round(p[0]))+1000])+tall/2; D=float(np.hypot(p[0]-e[0],p[1]-e[1])); u=np.arange(D+10,2600,4)/D; X=e[0]+(p[0]-e[0])*u; Z=e[1]+(p[1]-e[1])*u; k=(abs(X)<999)&(abs(Z)<999); return bool((map_coordinates(h,[Z[k]+1000,X[k]+1000],order=1)<=(a+(b-a)*u)[k]).all())
def chain(d,a,b,t1):   # fewest pieces in a strip along the straight line a to b, each noticed from the one before, the wreck noticed from the last
    a,b=np.array(a,float),np.array(b,float); D=np.hypot(*(b-a)); u=(b-a)/D; n=np.array([-u[1],u[0]]); C=[]
    for s in np.arange(15,D-14,10):
        for w in np.arange(-STRIP,STRIP+1,20):
            p=a+u*s+n*w; k=(int(round(p[1])),int(round(p[0])))
            if max(map(abs,k))>980: continue
            i=int((k[0]+1000)/2)*d['N']+int((k[1]+1000)/2)
            if d['sl'].flat[i]<=20 and not d['open'].flat[i] and d['W'].flat[i]<=0 and np.isfinite(t1[i]): C.append((s,p))
    from collections import deque
    front=[(0.,tuple(a),())]; seen_=set(); lay=0
    if notice(d,a,b,TALL_W): return dict(pieces=0,at=[])
    while front and lay<14:
        lay+=1; nxt=[]
        for s0,p0,h in sorted(front,key=lambda q:-q[0])[:12]:
            for j,(s,p) in enumerate(C):
                if j in seen_ or s<=s0 or s-s0>330: continue
                if notice(d,p0,p,KIND[lay%2][1]): seen_.add(j); nxt.append((s,tuple(p),h+(tuple(int(v) for v in p),)))
        for s,p,h in sorted(nxt,key=lambda q:-q[0]):
            if notice(d,p,b,TALL_W): return dict(pieces=lay,at=[list(q) for q in h])
        front=nxt
    return None
def world(s):
    V=pickle.load(open(f'{_t2[1]}/f2_{s}.pkl','rb')); o=V['o']; r=dict(seed=s)
    if not o['pilot']: return r
    q=T1.base(s); d=q['d']; N=d['N']; up=d['H']-d['h0']; st_=np.array(d['start']); P=o['pilot']['xz']; kp=o['pilot']['k']; G=graph(d,cost(d)); D,R=dijkstra(G,indices=[d['i0'],kp],return_predecessors=True); D/=60
    X,Z=d['X'].ravel()-st_[0],d['Z'].ravel()-st_[1]; sh,off=LM.sheet(d['H'],2); b=q['coarse']; bz,bx=[(d[k]-b[k][0,0])/b['cell'] for k in('Z','X')]; e8=map_coordinates(b['E8'].astype(float),[bz,bx],order=1); inn=np.ones((N,N),bool); inn[:10]=inn[-10:]=False; inn[:,:10]=inn[:,-10:]=False
    m0=(inn&(q['dw']>25)&(up>=80)&(up<=110)&(e8>300)).ravel()&(D[0]<=14)&np.isfinite(D[1])
    turn=np.abs((np.degrees(np.arctan2(X,Z)-np.arctan2(*P))+180)%360-180); okc={}
    def ok(k):
        if k not in okc:
            pa=np.asarray(path(R[0],k)); okc[k]=LM.around(d,X[k],Z[k])<=42 and bool(F2.trip('suit',D[0][pa],up.flat[pa])) and not F2.trip('made',D[0][pa],up.flat[pa])
        return okc[k]
    def tell(k):
        xz=[round(float(X[k])),round(float(Z[k]))]; f=notice(d,P,xz,TALL_W); pb=path(R[1],k); pc=path(R[0],k)
        v=dict(k=int(k),xz=xz,up=round(float(up.flat[k])),slope=round(float(sh.flat[k])),hump=round(float(off.flat[k]),2),turn=round(float(turn[k])),from_pilot_m=round(float(np.hypot(X[k]-P[0],Z[k]-P[1]))),min_from_pilot=round(float(D[1][k]),1),min_from_crash=round(float(D[0][k]),1),clear_from_pilot=round(left(d,P,xz),2),free_sight_from_pilot=see(d,P,xz,TALL_W),px_from_pilot=round(TALL_W*PX/max(1,np.hypot(X[k]-P[0],Z[k]-P[1]))),noticed_from_pilot=f,sky_from_pilot=sky(d,P,xz,TALL_W),noticed_from_crash=notice(d,(0,0),xz,TALL_W),clear_from_crash=round(left(d,(0,0),xz),2))
        w=[(X[i],Z[i]) for i in pb]; first=next((j for j,p in enumerate(w) if notice(d,p,xz,TALL_W)),None) if w else None; L=np.r_[0,np.cumsum(np.hypot(*np.diff(np.array(w),axis=0).T))] if len(w)>1 else [0]
        v['way_m']=round(float(L[-1])); v['unseen_m']=None if first is None else round(float(L[first])); v['way']=[[round(float(a)),round(float(c))] for a,c in w[::4]]; v['way_ice_m']=round(float((d['W'].flat[pb]>0).sum()*2)); v['way_steep']=round(float(d['sl'].flat[pb].max()))
        v['chain']=chain(d,P,xz,D[1]); return v
    def first(m,key,good=ok,step=1):
        w=np.flatnonzero(m); w=w[np.argsort(key[w],kind='stable')][::step]
        for k in w[:4000]:
            if good(k): return tell(int(k))
    r['pilot']=dict(xz=P,up=o['pilot']['up']); s15=(sh<=15).ravel(); fl=(off<=ART).ravel(); r6=(off<=.6).ravel(); r['cells']=dict(rule=int((m0&s15&r6).sum()),flat015=int((m0&s15&fl).sum()),flat03=int((m0&s15&(off<=.3).ravel()).sum()),side45=int((m0&s15&r6&(turn<=45)).sum()),side45_flat015=int((m0&s15&fl&(turn<=45)).sum()))
    r['flattest']=round(float(off.ravel()[m0&s15].min()),2) if (m0&s15).any() else None; r['today']=o['wreck'] and tell(o['wreck']['k'])
    r['soonest_from_pilot']=first(m0&s15&r6,D[1]); r['side45']=first(m0&s15&r6&(turn<=45),D[0])
    M=m0&s15&r6&(np.hypot(X-P[0],Z-P[1])<=reach_m(TALL_W,110)); r['cells']['near_enough_to_notice']=int(M.sum())
    r['noticed']=first(M,D[1],lambda k: notice(d,P,(X[k],Z[k]),TALL_W) and ok(k),3); r['noticed_sky']=first(M,D[1],lambda k: notice(d,P,(X[k],Z[k]),TALL_W) and sky(d,P,(X[k],Z[k]),TALL_W) and ok(k),3)
    for nm,lim in(('soonest_flat015',.15),('soonest_flat03',.3)): r[nm]=first(m0&s15&(off<=lim).ravel(),D[1])
    return r
if __name__=='__main__':
    O=[]; print('noticed to (m) wing 40 m up',reach_m(3.7,40),'chute',reach_m(5,40),'wreck 90 m up',reach_m(TALL_W,90),flush=True)
    for s in map(int,_t2[3:]): r=world(s); O.append(r); print(json.dumps({k:({a:b for a,b in v.items() if a!='way'} if isinstance(v,dict) else v) for k,v in r.items()},default=lambda x: x.item()),flush=True)
    json.dump(O,open(_t2[2],'w'),default=lambda x: x.item())
