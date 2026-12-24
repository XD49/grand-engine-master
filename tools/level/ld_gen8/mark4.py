# LD-MARK-4: the mast rule again, with the mast on the slope as it lies (ART-MAST-5), tested where the mast really stands, and on EVERY spot of the cliff's foot, also where the generator would have to shape the ground.
# LDGEN2_DATA=<dump folder> python mark4.py <name> <outdir> <seeds...>   After mark3.py. Writes mark4.pkl; mark4_read.py counts.
import sys; _r=sys.argv; sys.argv=[_r[0],'','']
from mark3 import *
sys.argv=_r
from scipy.spatial import cKDTree
def foots(d,five,R=520.):   # every dry spot of the cliff's foot within R of the crash: cell, direction into the cliff, slope of the foot, how level along it, slope behind, five straight pieces, water in front. The same sums as cliff8.ways, no limits
    c=d['cell']; H=d['H']; gz,gx=np.gradient(gaussian_filter(np.where(np.abs(d['rel'])<=.021,0,d['g8']-d['h']),1)); P=np.argwhere(C8.edge8(d)&np.isfinite(d['tfoot'])&(d['D']>C8.BARE0)&(d['D']<=R)&(d['W']<=0)&(d['E8']>C8.STORM)); q=P[:,::-1].astype(float)
    if not len(P): return []
    n=np.c_[at(gx,q),at(gz,q)]; n/=np.hypot(*n.T)[:,None]+1e-9; e=np.c_[-n[:,1],n[:,0]]; f=at(H,q); fs=np.degrees(np.arctan((f-at(H,q-n*14/c))/14)); lv=np.abs(at(H,q+e*8/c)-at(H,q-e*8/c)); a10=at(H,q+n*10/c); bs=np.degrees(np.arctan((at(H,q+n*30/c)-a10)/20)); wet=at((d['W']>0).astype(float),q-n*10/c)>0; run5=cKDTree(five).query(q*c)[0]<=8
    return [(int(P[i,0]),int(P[i,1]),n[i],dict(fs=float(fs[i]),lv=float(lv[i]),bs=float(bs[i]),run5=bool(run5[i]),wet=bool(wet[i]))) for i in range(len(P))]
def mneed(q,d,p,n):   # metres of the mast hidden from the crash, for the mast left and right of the way, where it stands; the cliff's own edge 8 m in front of it counts
    H=dict(d); H['R_']=d['H']; g=lambda a:float(hat(H,[a[0]],[a[1]],'R_')[0]); e=np.array((-n[1],n[0])); o=[]
    for k in(1,-1):
        m=p+n*BACK+e*k*SIDE; top=g(m)+TALL; mm,y0,r=ray(q,q['cr'],m,top); hid=y0+np.tan(np.radians(mm))*r-top; v=(m-q['cr'])/r; w=BACK/max(.3,float(v@n)); lip=g(p+e*k*SIDE)+TALL; hid=max(hid,y0+(lip-y0)*r/max(r-w,1)-top); o.append(max(0.,float(hid)))
    return o
def test4(d,five):
    N,c=d['N'],d['cell']; o={}; d['tfoot']=T(d,d['i0']); g,_=C8.gates(d,C8.NG); G=mask(d,g,2); b,_,_=C8.ways(d,g,five); f0=cost(d,gate=G); X,Z=d['X'],d['Z']
    t0,pr=dijkstra(graph(d,f0),indices=d['i0'],return_predecessors=True); T0=t0.reshape(N,N)/60; o['gates']=sorted(float(T0[z,x]) for z,x in g); o['storm']=float(d['E8'].flat[d['i0']]); o['any']=[]; q=dict(d=d,A=dict(g=g,b=b,G=G),H=raised(d),t0=t0,pr=pr,cr=np.array(d['start'])); keep=[]; o['near']=0
    for z,x,n,k in foots(d,five):
        nb=[(z+i)*N+x+j for i in range(-3,4) for j in range(-3,4) if not d['up'][z+i,x+j]]; f=min(nb,key=lambda i:t0[i]); t=t0[f]/60
        if t>6: continue
        o['near']+=1; p=np.array((X[z,x],Z[z,x])); mn=mneed(q,d,p,n); w=dict(p=p+n*5,top=d['H'][z,x]+TALL,foot=f); nd,r=need(q,q['cr'],w['p'],w['top']); k.update(gate=float(min([np.hypot(z-u,x-v)*c for u,v in g],default=1e9)),need=float(nd),mneed=mn,r=float(r),t=float(t)); keep.append((p,n,f,w,k))
    E=np.array(d['E'][:2]); ok=d['up']&(d['sl']<=40); B=np.where((np.hypot(X-E[0],Z-E[1])<=300)&d['up'],T0,np.inf).argmin(); o['bygate']=float(T0.flat[B]); bk=dijkstra(graph(d,f0),indices=B)/60
    for p,n,f,w,k in keep:
        if min(k['mneed'])<=4: k['lamp']=lampk(q,w)
        ht=np.where(ok,np.hypot(X-w['p'][0],Z-w['p'][1]),1e9).argmin(); pa=path(pr,f); k.update(all=float(k['t']+CLIMB+bk[ht]),p=tuple(map(float,w['p'])),n=tuple(map(float,n)),foot=int(f),icep=ice(d,X.ravel()[pa],Z.ravel()[pa]),gr=ground(d,p,n)); o['any'].append(k)
    E0=d['E']; e1=(E0[0],E0[1],E0[2]+TALL*bool(d['up'][int(E0[1]/c),int(E0[0]/c)])); d['v']=seenby(d,q['H'],e1,600.)   # the crash's old rules, as in mark3
    k=[k for k in C4.sleeper(d,300,420) if d['home'].flat[k['i']] and k['up']<=40 and 30<=k['hid']<=58]; k7=[v for v in k if T0.flat[v['i']]<=7]; o['nsl']=len(k7)
    sl=sorted(k7,key=lambda k:-min(k['ws'],3)*1.2+abs(k['hid']-45)/12+k['flat']*.25+abs(k['up']-25)/15)[0] if k7 else None
    m=(d['D']>100)&(d['D']<130)&d['home']&(maximum_filter((d['W']>0).astype(int),size=5)==0); st=np.where(m,maximum_filter(d['sl'],size=3),99); o['trees']=float(T0.flat[st.argmin()])
    s_=d['sl'].ravel(); u=d['up'].ravel(); h=lambda a,b_,L:np.where((np.maximum(s_[a],s_[b_])<=16)&~u[a]&~u[b_],L,np.inf); ts=dijkstra(graph(d,h),indices=d['i0'],limit=1600.).reshape(N,N); far=np.ones((N,N),bool)
    for z,x in [q_[:2] for q_ in b]+list(g): far&=np.hypot(X-X[z,x],Z-Z[z,x])>80
    cq=(edt(~d['up'])*c<25)&d['home']&(d['W']<=0)&far&(ts>=500)&(ts<=1500)
    if sl: cq&=np.hypot(X-sl['x'],Z-sl['z'])>350
    o['ncoal']=int(cq.sum()); return o
def job4(a):
    name,s,ids=a; d0,five=pickle.load(open(f'{DATA}/mark2_base_{s}.pkl','rb')); r=[]
    for i in ids:
        t=time.process_time(); d=move(d0,i); e=None
        if d is not None:
            try: e=test4(d,five); e['sec']=time.process_time()-t
            except Exception as x: e=dict(err=repr(x))
        r.append((s,i,e))
    return r
if __name__=='__main__':
    from multiprocessing import Pool
    name,out,SS=_r[1],_r[2],[int(v) for v in _r[3:]]; t0=time.time()
    with Pool(8) as P:
        J=[]
        for s in SS: ids=near3(name,s); J+=[(name,s,ids[k:k+3]) for k in range(0,len(ids),3)]
        print('spots',sum(len(j[2]) for j in J),flush=True); R=[]
        for r in P.imap_unordered(job4,J): R+=r; print(len(R),round(time.time()-t0),[e['err'] for *_,e in r if e and 'err' in e],flush=True)
    pickle.dump(R,open(f'{out}/mark4.pkl','wb')); print('done')
