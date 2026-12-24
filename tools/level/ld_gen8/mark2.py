# LD-MARK-2: where can the crash lie so that the marked way up is close and in sight? Tests every flat, dry spot of a land. After cliff8.py.
# LDGEN2_DATA=<dump folder with m_N.bin, .edge, .cand, .wide> python mark2.py <name> <outdir> <seeds...>     (.cand/.wide: every spot the generator's start search allows, and a wider list; see the README)
import sys,time; _q=sys.argv; sys.argv=[_q[0],'','']
from mark1 import *; import mark1 as M1, cliff8 as C8
sys.argv=_q
def spots(name,s):   # (cell, allowed today?) and the numbers of the wide list: height range, metres to the mountain, to the storm, to a lake, a river, a junction, stands above its water
    a=np.loadtxt(f'{DATA}/{name}_{s}.wide',ndmin=2); g={int(l.split()[0]) for l in open(f'{DATA}/{name}_{s}.cand')}; a=a[(a[:,1]<=5)&(a[:,7]>0)]; return a,g
def move(d0,i):   # the same land with the crash on cell i. The cliff line does not hang on the crash
    d=dict(d0); N,c=d['N'],d['cell']; low=d['land']&~(d['up']&~d['pock']); lab=d['lab']
    if not low.flat[i]: return None
    z=d['labn']; home=lab==lab.flat[i]
    if z[lab.flat[i]]<15000/c**2: return None
    d['i0']=i; d['start']=np.array((d['X'].flat[i],d['Z'].flat[i])); d['h0']=float(hat(d,[d['start'][0]],[d['start'][1]])[0]); d['D']=np.hypot(d['X']-d['start'][0],d['Z']-d['start'][1])
    d['pock']=low&~home&(z[lab]>=15000/c**2); d['home']=home; d['up']=d['land']&~home; r=np.maximum(np.abs(d['rel']),.02); d['rel']=np.where(home|(~d['land']&~d['up']),-r,r); d['S']=seat(d); d['E']=d['S']['eye']; return d
def lamp(q,w): t,P,L,_,tot=onway(q,w,10); return L.mean(),tot
def seenby(d,H,E,R):   # sight.seen on the raised land, for the cells within R of the crash only
    dd=dict(d); dd['R_']=H; k=np.where(d['D']<=R); x,z=d['X'][k],d['Z'][k]; T_=H[k]+d['W'][k]+1.7; v=np.ones(x.size,bool)
    for f in np.linspace(.005,.997,300): v&=hat(dd,E[0]+(x-E[0])*f,E[1]+(z-E[1])*f,'R_')<=E[2]+(T_-E[2])*f+.3
    o=np.ones(H.shape,bool); o[k]=v; return o
def test(d,five,full=False):
    N,c=d['N'],d['cell']; o={}; d['tfoot']=T(d,d['i0']); g,_=C8.gates(d,C8.NG); G=mask(d,g,2); b,_,_=C8.ways(d,g,five); cand,cn=d['cand']; A=dict(g=g,b=b,G=G)
    t0,pr=dijkstra(graph(d,cost(d,gate=G)),indices=d['i0'],return_predecessors=True); q=dict(d=d,A=A,H=raised(d),t0=t0,pr=pr,cr=np.array(d['start'])); T0=t0.reshape(N,N)/60; X,Z=d['X'],d['Z']; E=np.array(d['E'][:2]); up_=d['up']; ok=up_&(d['sl']<=40)
    B=np.where((np.hypot(X-E[0],Z-E[1])<=300)&up_,T0,np.inf).argmin(); bg=T0.flat[B]; bk=dijkstra(graph(d,cost(d,gate=G)),indices=B)/60; W=ways(q); o['bygate']=bg   # the same sums as mark1.leads
    for w in W: w['all']=w['t']+CLIMB+bk[np.where(ok,np.hypot(X-w['p'][0],Z-w['p'][1]),1e9).argmin()]
    near=[w for w in W if w['t']<=8]; o['ways']=[(w['t'],w['need'],*lamp(q,w),w['all']-bg,w['r'],*w['p']) for w in near]
    # any spot of the line where a hand way fits, not only the ones laid 450 m apart
    o['any']=[]
    for (z,x),n in zip(cand,cn):
        if d['D'][z,x]>520 or any(np.hypot(z-u,x-k)*c<=250 for u,k in g): continue
        nb=[(z+i)*N+x+j for i in range(-3,4) for j in range(-3,4) if not d['up'][z+i,x+j]]; f=min(nb,key=lambda i:t0[i]); t=t0[f]/60
        if t>6: continue
        p=np.array((X[z,x],Z[z,x])); top=d['H'][z,x]+TALL; w=dict(p=p+n*5,top=top,foot=f); nd,r=need(q,q['cr'],w['p'],top)
        if nd>3: continue
        ht=np.where(ok,np.hypot(X-w['p'][0],Z-w['p'][1]),1e9).argmin(); o['any'].append((t,nd,*lamp(q,w),t+CLIMB+bk[ht]-bg,r,*w['p']))
    o['gates']=sorted(float(T0[z,x]) for z,x in g); o['storm']=float(d['E8'].flat[d['i0']]); o['mountain']=d['S']['peakD']; o['watcher']=d['S']['seatD']; o['xz']=tuple(d['start'])
    if not full and not any(w[0]<=6 and w[1]<=3 and w[2]>=.7 and w[4]<=8 for w in o['ways']+o['any']): return o   # far from any marked way: the old rules are not worth the time
    # the crash's old rules (LD-FIRST-8)
    E0=d['E']; e1=(E0[0],E0[1],E0[2]+TALL*bool(d['up'][int(E0[1]/c),int(E0[0]/c)])); d['v']=seenby(d,q['H'],e1,600.)
    k=[k for k in C4.sleeper(d,300,420) if d['home'].flat[k['i']] and k['up']<=40 and 30<=k['hid']<=58]; k7=[v for v in k if T0.flat[v['i']]<=7]; o['nsl']=len(k7)
    sl=sorted(k7,key=lambda k:-min(k['ws'],3)*1.2+abs(k['hid']-45)/12+k['flat']*.25+abs(k['up']-25)/15)[0] if k7 else None; o['sleeper']=T0.flat[sl['i']] if sl else np.nan; o['slD']=sl['D'] if sl else np.nan
    m=(d['D']>100)&(d['D']<130)&d['home']&(maximum_filter((d['W']>0).astype(int),size=5)==0); st=np.where(m,maximum_filter(d['sl'],size=3),99); o['treeslope']=st.min(); o['trees']=T0.flat[st.argmin()]
    s_=d['sl'].ravel(); u=d['up'].ravel(); f=lambda a,b,L:np.where((np.maximum(s_[a],s_[b])<=16)&~u[a]&~u[b],L,np.inf); ts=dijkstra(graph(d,f),indices=d['i0'],limit=1600.).reshape(N,N)
    far=np.ones((N,N),bool)
    for z,x in [q_[:2] for q_ in b]+list(g): far&=np.hypot(X-X[z,x],Z-Z[z,x])>80
    cq=(edt(~d['up'])*c<25)&d['home']&(d['W']<=0)&far&(ts>=500)&(ts<=1500)
    if sl: cq&=np.hypot(X-sl['x'],Z-sl['z'])>350
    o['ncoal']=int(cq.sum()); co=np.where(cq,ts,np.inf).argmin(); o['coal']=T0.flat[co] if cq.any() else np.nan; o['sledge']=ts.flat[co]
    o['seen']=bool(d['v'].flat[d['i0']]); return o
def base(name,s):
    d=world8(name,s); c=d['cell']; low=d['land']&~(d['up']&~d['pock']); lab,n=label(low); d['lab']=lab; d['labn']=np.bincount(lab.ravel()); five=C8.laid(d,'closed',None)['five']; return d,five
def job(a):
    name,s,ids=a; d0,five=pickle.load(open(f'{DATA}/mark2_base_{s}.pkl','rb')); r=[]
    for i in ids:
        d=move(d0,i); e=None
        if d is not None:
            try: e=test(d,five,i==d0['i0'])
            except Exception as x: e=dict(err=repr(x))
        r.append((s,i,e))
    return r
def mk(a):
    import os; f=f'{DATA}/mark2_base_{a[1]}.pkl'
    if not os.path.exists(f): pickle.dump(base(*a),open(f,'wb'))
if __name__=='__main__':
    from multiprocessing import Pool
    name,out,S=_q[1],_q[2],[int(v) for v in _q[3:]]; t0=time.time()
    with Pool(8) as P:
        P.map(mk,[(name,s) for s in S],1); print('lands',time.time()-t0,flush=True); J=[]
        for s in S:
            a,g=spots(name,s); D0=load8(name,s); ids=sorted({int(v) for v in a[:,0]}|g|{D0['i0']}); J+=[(name,s,ids[k:k+4]) for k in range(0,len(ids),4)]
        near={(s,int(v)) for s in S for a,g in [spots(name,s)] for v in list(a[(a[:,3]>=1500)&(a[:,2]>=2700)&(a[:,2]<=3700)][:,0])+list(g)}; I=[(s,i) for _,s,ids in J for i in ids]; K={}
        for s,i in I: K.setdefault(((s,i) in near,s),[]).append(i)
        J=[(name,s,v[k:k+3]) for (n_,s),v in sorted(K.items(),key=lambda e:not e[0][0]) for k in range(0,len(v),3)]; print('spots',len(I),'near today\'s limits',len(near),flush=True)
        R=[]
        for r in P.imap_unordered(job,J): R+=r; print(len(R),round(time.time()-t0),flush=True); pickle.dump(R,open(f'{out}/mark2.pkl','wb'))
    pickle.dump(R,open(f'{out}/mark2.pkl','wb'))
