# LD-MARK-3: the mast rule as a seed check. After the generator's dump with the spot lists (spots.diff.txt).
# LDGEN2_DATA=<dump folder> python mark3.py <name> <outdir> <seeds...>   Tests every spot of today's search and of the slightly wider one, and writes down everything, so that mark3_read.py can move the limits.
import sys,time,os; _r=sys.argv; sys.argv=[_r[0],'','']
from mark2 import *; import mark2 as M2
sys.argv=_r; MAST=16.; ARM=15.; SIDE=5.5; BACK=8.   # Art's 16 m mast with two crossed cloths: each stay meets the ground 15 m out, at a right angle to the other. The mast stands 5.5 m beside the way and 8 m behind the front
def lampk(q,w): t,P,L,_,tot=onway(q,w,MAST); return float(L.mean())
def ice(d,x,z):   # metres of ice under a line of points
    s=np.r_[0,np.cumsum(np.hypot(np.diff(x),np.diff(z)))]; t=np.arange(0,s[-1],2.); c=d['cell']; a,b=np.interp(t,s,x),np.interp(t,s,z); return float((d['W'][(b/c).astype(int),(a/c).astype(int)]>0).sum()*2)
def ground(d,p,n):   # for the mast left and right of the way: how much the land at the two stays differs from the cliff's top (m), and the slope at the mast. The stays point along the edge away from the way, and straight back
    H=dict(d); H['R_']=d['H']; g=lambda a:float(hat(H,[a[0]],[a[1]],'R_')[0]); top=g(p); e=np.array((-n[1],n[0])); o=[]
    for k in(1,-1): m=p+n*BACK+e*k*SIDE; h=g(m); o.append((g(p+e*k*(SIDE+ARM))-top,g(m+n*ARM)-top,h-top,max(abs(g(m+u*5)-h)/5 for u in(e,-e,n))))   # along the edge, behind, at the mast; steepest metre a metre at its foot
    return o
def test3(d,five):
    N,c=d['N'],d['cell']; o={}; d['tfoot']=T(d,d['i0']); g,_=C8.gates(d,C8.NG); G=mask(d,g,2); b,_,_=C8.ways(d,g,five); cand,cn=d['cand']; f0=cost(d,gate=G)
    t0,pr=dijkstra(graph(d,f0),indices=d['i0'],return_predecessors=True); T0=t0.reshape(N,N)/60; X,Z=d['X'],d['Z']; o['gates']=sorted(float(T0[z,x]) for z,x in g); o['storm']=float(d['E8'].flat[d['i0']]); o['mountain']=d['S']['peakD']; o['watcher']=d['S']['seatD']; o['xz']=tuple(d['start']); o['any']=[]
    m=d['D']<=2000; o['land2']=float((d['land']&m).sum()/m.sum()); pre=[]
    for (z,x),n in zip(cand,cn):
        if d['D'][z,x]>520 or any(np.hypot(z-u,x-k)*c<=250 for u,k in g): continue
        nb=[(z+i)*N+x+j for i in range(-3,4) for j in range(-3,4) if not d['up'][z+i,x+j]]; f=min(nb,key=lambda i:t0[i]); t=t0[f]/60
        if t<=5: pre.append((z,x,n,f,t))
    if not pre: return o
    q=dict(d=d,A=dict(g=g,b=b,G=G),H=raised(d),t0=t0,pr=pr,cr=np.array(d['start'])); keep=[]
    for z,x,n,f,t in pre:
        p=np.array((X[z,x],Z[z,x])); w=dict(p=p+n*5,top=d['H'][z,x]+TALL,foot=f); nd,r=need(q,q['cr'],w['p'],w['top'])
        if nd<=6: keep.append((p,n,f,t,nd,r,w))
    if not keep: return o
    E=np.array(d['E'][:2]); ok=d['up']&(d['sl']<=40); B=np.where((np.hypot(X-E[0],Z-E[1])<=300)&d['up'],T0,np.inf).argmin(); bg=T0.flat[B]; bk=dijkstra(graph(d,f0),indices=B)/60; o['bygate']=float(bg)
    w_=(d['W']>0).ravel(); fd=lambda a,b_,L:np.where(w_[a]|w_[b_],np.inf,f0(a,b_,L)); dry=dijkstra(graph(d,fd),indices=d['i0'],limit=420.)/60
    for p,n,f,t,nd,r,w in keep:
        ht=np.where(ok,np.hypot(X-w['p'][0],Z-w['p'][1]),1e9).argmin(); pa=path(pr,f); x,z=X.ravel()[pa],Z.ravel()[pa]; a=q['cr']
        o['any'].append(dict(t=float(t),need=float(nd),lamp=lampk(q,w),all=float(t+CLIMB+bk[ht]),r=float(r),p=tuple(w['p']),n=tuple(n),foot=int(f),icep=ice(d,x,z),icel=ice(d,np.array([a[0],X.flat[f]]),np.array([a[1],Z.flat[f]])),dry=float(dry[f]),gr=ground(d,p,n)))
    if not any(w['t']<=5 and w['need']<=6 and w['lamp']>=.8 and w['all']<=max(55,bg+4) for w in o['any']): return o
    E0=d['E']; e1=(E0[0],E0[1],E0[2]+TALL*bool(d['up'][int(E0[1]/c),int(E0[0]/c)])); d['v']=seenby(d,q['H'],e1,600.)   # the crash's old rules, as in mark2.test
    k=[k for k in C4.sleeper(d,300,420) if d['home'].flat[k['i']] and k['up']<=40 and 30<=k['hid']<=58]; k7=[v for v in k if T0.flat[v['i']]<=7]; o['nsl']=len(k7)
    sl=sorted(k7,key=lambda k:-min(k['ws'],3)*1.2+abs(k['hid']-45)/12+k['flat']*.25+abs(k['up']-25)/15)[0] if k7 else None; o['sleeper']=float(T0.flat[sl['i']]) if sl else np.nan
    m=(d['D']>100)&(d['D']<130)&d['home']&(maximum_filter((d['W']>0).astype(int),size=5)==0); st=np.where(m,maximum_filter(d['sl'],size=3),99); o['trees']=float(T0.flat[st.argmin()])
    s_=d['sl'].ravel(); u=d['up'].ravel(); h=lambda a,b_,L:np.where((np.maximum(s_[a],s_[b_])<=16)&~u[a]&~u[b_],L,np.inf); ts=dijkstra(graph(d,h),indices=d['i0'],limit=1600.).reshape(N,N); far=np.ones((N,N),bool)
    for z,x in [q_[:2] for q_ in b]+list(g): far&=np.hypot(X-X[z,x],Z-Z[z,x])>80
    cq=(edt(~d['up'])*c<25)&d['home']&(d['W']<=0)&far&(ts>=500)&(ts<=1500)
    if sl: cq&=np.hypot(X-sl['x'],Z-sl['z'])>350
    o['ncoal']=int(cq.sum()); o['coal']=float(T0.flat[np.where(cq,ts,np.inf).argmin()]) if cq.any() else np.nan; o['seen']=bool(d['v'].flat[d['i0']]); return o
def job3(a):
    name,s,ids=a; d0,five=pickle.load(open(f'{DATA}/mark2_base_{s}.pkl','rb')); r=[]
    for i in ids:
        t=time.process_time(); d=move(d0,i); e=None
        if d is not None:
            try: e=test3(d,five); e['sec']=time.process_time()-t
            except Exception as x: e=dict(err=repr(x))
        r.append((s,i,e))
    return r
def mk3(a):
    f=f'{DATA}/mark2_base_{a[1]}.pkl'; t=time.process_time()
    if not os.path.exists(f): pickle.dump(base(*a),open(f,'wb')); return a[1],time.process_time()-t
def near3(name,s):
    a,g=spots(name,s); return sorted({int(v) for v in a[(a[:,3]>=1500)&(a[:,2]>=2700)&(a[:,2]<=3700)][:,0]}|g)
if __name__=='__main__':
    from multiprocessing import Pool
    name,out,SS=_r[1],_r[2],[int(v) for v in _r[3:]]; t0=time.time()
    with Pool(8) as P:
        tb=dict(v for v in P.map(mk3,[(name,s) for s in SS],1) if v); print('lands',round(time.time()-t0),'s; one land',tb,flush=True); J=[]
        for s in SS: ids=near3(name,s); J+=[(name,s,ids[k:k+3]) for k in range(0,len(ids),3)]
        print('spots',sum(len(j[2]) for j in J),flush=True); R=[]
        for r in P.imap_unordered(job3,J): R+=r; print(len(R),round(time.time()-t0),flush=True)
    pickle.dump(dict(R=R,base=tb),open(f'{out}/mark3.pkl','wb')); print('done')
