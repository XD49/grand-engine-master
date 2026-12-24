# LD-ABOVE-2: from the marked way to the small wreck, with a next thing in sight at most every 3 minutes. On the crash places of LD-MARK-3.
# LDGEN2_DATA=<dump folder> python above2.py <name> <mark3.pkl> <outdir> <seeds...>
import sys; _z=sys.argv
if __name__=='__main__': sys.argv=[_z[0],_z[2],'']; from mark3_read import best; import mark3_read as MR   # above3.py takes its places from LD-MARK-4
sys.argv=[_z[0],'','']
from mark3 import *; import above1 as A1, pickle, json
sys.argv=_z; sys.path.insert(0,'D:/Game Dev/Dopamine Factory/reports/systems/sys-wreck-3'); import cold as CW   # Systems' own sums, given my new ways
SIGN=120.   # metres from where a small sign is counted as seen by day (ART-SIGN-1 measured to 120 m)
FIN=200.    # the same for the small wreck, 8 m tall, without its lamp. A guess: ART-WRECK-S1 looked from 60 m only
GAP=3.; TOP=14.; TAKE=.5; SH=2.; LAMPH=8.
def load(name,s,i,w0):
    d0,five=pickle.load(open(f'{DATA}/mark2_base_{s}.pkl','rb')); d=move(d0,i); N,c=d['N'],d['cell']; X,Z=d['X'],d['Z']; d['tfoot']=T(d,d['i0']); g,_=C8.gates(d,C8.NG); G=mask(d,g,2); b,_,_=C8.ways(d,g,five)
    GR=graph(d,cost(d,gate=G)); t0,pr=dijkstra(GR,indices=d['i0'],return_predecessors=True); q=dict(d=d,A=dict(g=g,b=b,G=G),H=raised(d),t0=t0,pr=pr,cr=np.array(d['start']),GR=GR,T0=t0.reshape(N,N)/60); q['xy']=lambda k:np.array((X.flat[k],Z.flat[k]))
    E0=d['E']; E=np.array(E0[:2]); e1=(E0[0],E0[1],E0[2]+TALL*bool(d['up'][int(E[1]/c),int(E[0]/c)])); q['eye']=(E,e1[2]); H1=d['H']; d['H']=q['H']; q['vis']=seen(d,e1)[0]; d['H']=H1
    p=np.array(w0['p']); ht=int(np.where(d['up']&(d['sl']<=40),np.hypot(X-p[0],Z-p[1]),1e9).argmin()); q['w']=dict(p=p,foot=w0['foot'],t=w0['t']); q['in_']={'hand':(ht,w0['t']+CLIMB)}
    def go(k): a,p_=dijkstra(GR,indices=k,return_predecessors=True); return (a/60).reshape(N,N),p_
    q['go']=go; q['f']={'hand':go(ht)}; de=np.hypot(X-E[0],Z-E[1]); q['R']={r:(dijkstra(GR,indices=np.flatnonzero((de<=r)&d['up']),min_only=True)/60).reshape(N,N) for r in(820,300)}
    q['sl3']=maximum_filter(d['sl'],size=3); q['dw']=edt(d['W']<=0)*c; q['cl']=edt(d['up'])*c; q['dc']=edt(q['vis'])*c; hid=d['up']&~q['vis']; q['near']=edt(~hid)*c; q['hid']=hid; return q
def sees(q,i,j,h,rng):   # from his eyes at i the thing at j, h m tall: its upper third shows over the land, and it is near enough
    a,b=q['xy'](i),q['xy'](j); r=np.hypot(*(b-a)); return r<=rng and (r<12 or need(q,a,b,q['H'].flat[j])[0]<=h*2/3)
def wreck(q):   # where the small wreck stands
    d=q['d']; top,t0=q['in_']['hand']; f=q['f']['hand'][0]; b=q['R'][300]; hi=TOP-t0-TAKE; base=d['up']&(q['dw']>25)&(d['E8']>300)&(q['cl']>25)&(f+b-b.flat[top]<=1)
    for sl,lo in((11,5),(16,5),(11,4),(16,4),(16,3),(20,3),(24,3)):
        ix=np.flatnonzero(base&(q['sl3']<=sl)&(f>=min(lo,hi-1))&(f<=hi))
        if len(ix): break
    if not len(ix): print('  no wreck place within 1 min of the way; up to 3 min off it', int((d['up']&(f<=hi)).sum())); base=d['up']&(q['dw']>25)&(d['E8']>300)&(q['cl']>25)&(f+b-b.flat[top]<=3); ix=next((k for k in (np.flatnonzero(base&(q['sl3']<=s_)&(f>=3)&(f<=hi)) for s_ in(11,16,20,24)) if len(k)),[]); sl=99
    n=len(ix); po=np.array([A1.post(q,top,i) for i in ix]); keep=ix[np.argsort(np.minimum(po,40)*.05+q['sl3'].flat[ix]*.05+np.minimum(q['near'].flat[ix],100)*.005)[:30]]; R=[]
    for A in keep:
        p=path(q['f']['hand'][1],A); v=A1.onto(q,p,A,LAMPH); tau=f.flat[p[:-1]]; first=tau[np.argmax(v)] if v.any() else 99; hole=max([np.sum(np.diff(np.r_[tau,f.flat[A]])[k]) for k in blocks(~v)],default=0)
        R.append((first*.6+hole*.6+q['sl3'].flat[A]*.05+min(q['near'].flat[A],100)*.01,int(A),float(first),float(hole),float(v.mean())))
    return dict(zip(('score','A','first','hole','share'),min(R)),n=n,sl=sl)
def blocks(m):   # runs of True as lists of indices
    o=[];k=[]
    for i,v in enumerate(m):
        if v: k.append(i)
        elif k: o.append(k); k=[]
    return o+([k] if k else [])
def signs(q,p,tau,hend,rend,start=0.):   # fewest signs along the way p so that he is at most GAP min without a next thing in sight; then the same number spread as evenly as the land allows
    d=q['d']; X,Z=d['X'],d['Z']; ok=d['up']&(q['dw']>15)&(q['cl']>8); C=[]; L=tau[-1]
    for k in range(4,len(p)-3):   # at each step of the way the best cell within 25 m of it
        a=q['xy'](p[k]); m=np.flatnonzero((np.hypot(X-a[0],Z-a[1])<=25)&ok&(q['sl3']<=16)); m=m if len(m) else np.flatnonzero((np.hypot(X-a[0],Z-a[1])<=25)&ok&(q['sl3']<=24)); m=m if len(m) else np.flatnonzero((np.hypot(X-a[0],Z-a[1])<=40)&d['up']&(q['dw']>10)&(q['sl3']<=30))
        if not len(m): continue
        j=int(m[np.argmin(q['sl3'].flat[m]+0)]); v=[u for u in range(k) if sees(q,p[u],j,SH+1.,SIGN)]
        if not v: continue
        u=v[-1]
        while u-1 in v: u-=1
        C.append((float(tau[u]),float(tau[k]),j))      # comes in sight at, he is there at, cell
    ve=[u for u in range(len(p)-1) if sees(q,p[u],p[-1],hend,rend)]; u=ve[-1] if ve else len(p)-1
    while u-1 in ve: u-=1
    se=float(tau[u])
    def run(g):
        at=start; o=[]
        while se-at>g+1e-9:
            c=[k for k in C if k[1]>at+.3 and k[0]-at<=g]
            if not c: return None
            k=max(c,key=lambda k:(k[1],-q['sl3'].flat[k[2]])); o.append(k); at=k[1]
            if len(o)>12: return None
        return o
    g0=GAP; o=run(g0)
    while o is None and g0<12: g0+=.25; o=run(g0)
    if o is None: return None
    n=len(o); lo,hi=0.,g0
    for _ in range(14):
        m=(lo+hi)/2; r=run(m)
        if r is not None and len(r)<=n: o,hi=r,m
        else: lo=m
    at=[start]+[k[1] for k in o]; g=[k[0]-a for k,a in zip(o,at)]+[se-at[-1]]; return dict(s=o,gap=[max(0,x) for x in g],end=se,ok=g0==GAP)
def cover(q,p,tau):   # share of the way the Watcher sees; and with hidden ground within 45 m (what one sprint reaches, SYS-WATCH-1); longest walk without
    v=q['vis'].flat[p]; far=q['near'].flat[p]>45; r=[tau[k[-1]]-tau[k[0]] for k in blocks(far)]; return float(v.mean()),float((~far).mean()),float(max(r,default=0))
def shelter(q,p):   # the same way pulled towards ground the Watcher does not see: how much longer, how much more cover
    d=q['d']; fc=cost(d,gate=q['A']['G']); pen=np.where(q['near'].ravel()>45,1.6,1.); f=lambda a,b,L:fc(a,b,L)*(pen[a]+pen[b])/2; _,pr=dijkstra(graph(d,f),indices=p[0],return_predecessors=True); p2=path(pr,p[-1]); a=np.asarray(p2); dt=np.array([q['GR'][i,j] for i,j in zip(a[:-1],a[1:])]).ravel()/60; return a,np.r_[0,np.cumsum(dt)]
def one(name,s,i,w0):
    q=load(name,s,i,w0); d=q['d']; f,pf=q['f']['hand']; top,t0=q['in_']['hand']; S=wreck(q); A=S['A']; Xo=lambda k:tuple(float(v) for v in np.round(q['xy'](k)-q['cr'])); H=d['H'].ravel()-d['h0']; E=q['eye'][0]
    p=np.asarray(path(pf,A)); tau=f.flat[p]; sg=signs(q,p,tau,LAMPH,FIN); cv=cover(q,p,tau); p2,tau2=shelter(q,p); cv2=cover(q,p2,tau2); fa,pa=q['go'](A); ra=q['R'][300]
    tot=float(ra.flat[A])
    for sl,k,o_ in((12,1.,1.5),(12,2.5,1.5),(16,2.5,1.5),(16,5,1.5),(20,5,1.5),(20,8,3),(30,12,5)):
        m=np.flatnonzero(d['up']&(q['dw']>25)&(d['E8']>300)&(q['cl']>25)&(fa+ra-tot<=o_)&(q['sl3']<=sl)&(abs(fa-ra)<=k))
        if len(m): break
    B=int(m[np.argmin(abs(fa-ra).flat[m]+q['sl3'].flat[m]*.2+np.minimum(q['near'].flat[m],200)*.01)]); fb,pb=q['go'](B); end=int(np.where(ra<=0,fb,np.inf).argmin()); pc=np.asarray(path(pa,B)); tc=fa.flat[pc]; pe=np.asarray(path(pb,end)); te=fb.flat[pe]; s2=signs(q,pc,tc,3.,SIGN); s3=signs(q,pe,te,40.,1e9)
    lg=lambda pp,mm:[[float(h),float(t)] for h,t in A1.leg(q,pp,mm)]; low=path(q['pr'],q['w']['foot']); hl,ht=H[low[-1]],H[top]; k=str(s); up=lg(p,float(f.flat[A]))
    CW.W[k]=dict(low=lg(low,t0-CLIMB),climb=[[hl+(ht-hl)*(u+.5)/9,CLIMB*60/9] for u in range(9)],up=up,camp=lg(pc,float(fa.flat[B])),last=lg(pe,float(fb.flat[end])))
    r=dict(seed=s,crash=[float(v) for v in d['start']],mast=Xo(top),t=q['w']['t'],top=t0,wreck=dict(xz=Xo(A),h=float(H[A]),slope=float(q['sl3'].flat[A]),watcher=float(np.hypot(*(q['xy'](A)-E))),places=S['n'],cap=S['sl'],walk=float(f.flat[A]),at=t0+TAKE+float(f.flat[A]),lampfirst=S['first'],lamphole=S['hole'],lampshare=S['share'],hidden=bool(q['hid'].flat[A]),hid=float(q['near'].flat[A]),off=float(f.flat[A]+ra.flat[A]-ra.flat[top])),
        camp=dict(xz=Xo(B),h=float(H[B]),slope=float(q['sl3'].flat[B]),watcher=float(np.hypot(*(q['xy'](B)-E))),walk=float(fa.flat[B]),on=float(fb.flat[end]),hid=float(q['near'].flat[B])),cover=cv,cover2=(*cv2,float(tau2[-1]-tau[-1])),legs={})
    for n,g,pp in(('wreck',sg,p),('camp',s2,pc),('300',s3,pe)): r['legs'][n]=None if g is None else dict(ok=g['ok'],gaps=[round(v,1) for v in g['gap']],end=g['end'],signs=[dict(xz=Xo(j),see=round(a,1),at=round(b_,1),slope=round(float(q['sl3'].flat[j])),h=round(float(H[j])),turn=round(float(np.degrees(np.arctan2(*(q['xy'](pp[max(0,int(np.argmin(np.hypot(*(np.array([q['xy'](u) for u in pp])-q['xy'](j)).T)))-8)])-q['xy'](j)))))%360)) for a,b_,j in g['s']])
    r['cold']=dict(now=str(CW.first(k)),nowworst=str(CW.room(k)),late=str(CW.first(k,chill=CW.late)),lateworst=str(CW.room(k,chill=CW.late)),home=str(CW.home(k,9,CW.S30,2.,CW.late)),nosuit=str(CW.first(k,suit=6,chill=CW.late)),campback=str(CW.camp(k,9,CW.S30,2.,CW.late)),campbacknow=str(CW.camp(k)))
    r['way']=[Xo(u) for u in p]; r['way2']=[Xo(u) for u in p2]; r['later']=[Xo(u) for u in np.r_[pc,pe]]; r['low']=[Xo(u) for u in low]; q['r']=r; q['res']=(A,B,p,pc,pe,low,p2); return q
if __name__=='__main__':
    O=[]
    for s in _z[4:]:
        s=int(s); b=best(s,{**MR.L0,**MR.PICK})
        if b is None: print('seed',s,'THROWN AWAY',flush=True); continue
        try: q=one(_z[1],s,b[2],b[3])
        except Exception as x: print('seed',s,'FAILS',repr(x),flush=True); continue
        r=q['r']; O.append(r); print('== seed',s,json.dumps({k:v for k,v in r.items() if k not in('way','way2','later','low')},default=str,indent=0).replace('\n',' '),flush=True)
        q['go']=q['xy']=None; pickle.dump({k:q[k] for k in('d','vis','hid','eye','res','r','w','A')},open(f'{_z[3]}/above2_{s}.pkl','wb'))
    json.dump(O,open(f'{_z[3]}/above2.json','w'),indent=1)
