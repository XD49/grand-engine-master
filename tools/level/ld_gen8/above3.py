# LD-ABOVE-2 version 2: from the marked way to the small wreck, on the crash places of LD-MARK-4. The Watcher is no goal here (Lead, 24 Dec): its sight is only written down.
# LDGEN2_DATA=<dump folder> python above3.py <mark4b.pkl> <outdir> <seeds...>
import sys; _z=sys.argv; sys.argv=[_z[0],_z[1],'']
import mark4_read as MR
sys.argv=[_z[0],'','']
from above2 import *; import mark3
sys.path.insert(0,'D:/Game Dev/Dopamine Factory/reports/systems/sys-wreck-5'); import grow as GW   # Systems' own sums: the cliff wind grows to 1.7 m/s over 40 m, clothes keep out 2, the suit 4
sys.argv=_z; import os; WIN=((0,40),1.7); STEEP=float(os.environ.get('STEEP',11)); TRY=int(os.environ.get('TRY',6))   # the wreck's slope: 11 first, 15 for a world that has none (ART-WRECK-S3 stands on up to 15)
def slopes(q):   # the hull's own ground: the slope of a flat sheet laid over 3 x 3 land points (20 x 20 m), how far the land leaves that sheet, and the direction up the hill
    H=q['d']['H']; c=q['d']['cell']; r=np.roll; S=lambda dz,dx:r(r(H,-dz,0),-dx,1); gx=sum(S(a,1)-S(a,-1) for a in(-1,0,1))/6/c; gz=sum(S(1,a)-S(-1,a) for a in(-1,0,1))/6/c; m=sum(S(a,b) for a in(-1,0,1) for b in(-1,0,1))/9
    off=np.max([np.abs(S(a,b)-m-gz*a*c-gx*b*c) for a in(-1,0,1) for b in(-1,0,1)],0); return np.degrees(np.arctan(np.hypot(gx,gz))),off,np.degrees(np.arctan2(gx,gz))%360
def spots(ix,X,Z,gap=30.):   # how many places at least 30 m apart
    k=[]
    for i in ix:
        if all((X.flat[i]-X.flat[j])**2+(Z.flat[i]-Z.flat[j])**2>=gap*gap for j in k): k.append(i)
    return len(k)
def place(q):
    d=q['d']; top,t0=q['in_']['hand']; f=q['f']['hand'][0]; hi=TOP-t0-TAKE; sl,off,up=q['pl']; base=d['up']&(q['dw']>25)&(d['E8']>300)&(q['cl']>45)&(sl>=3)&(sl<=STEEP)&(off<=1.)&(d['H']>=d['H'].flat[top]); X,Z=d['X'],d['Z']; N={}
    for n,a,b in(('5',5.,hi),('4',4.,hi),('3',3.,hi)): N[n]=np.flatnonzero(base&(f>=a)&(f<=b))
    n5=spots(N['5'],X,Z); n3=spots(N['3'],X,Z); ix=N['5'] if len(N['5']) else N['4'] if len(N['4']) else N['3']; any_=int((d['up']&(f>=5)&(f<=hi)&(q['dw']>25)&(q['cl']>45)).sum()); hidn=int(q['hid'].flat[ix].sum()) if len(ix) else 0
    if not len(ix): return dict(n5=n5,n3=n3,any=any_,A=None)
    po=np.array([A1.post(q,top,i) for i in ix]); keep=ix[np.argsort(np.minimum(po,40)*.05+np.abs(f.flat[ix]-6.5)*.15)[:30]]; R=[]
    for A in keep:
        p=path(q['f']['hand'][1],A); v=A1.onto(q,p,A,LAMPH); tau=f.flat[p[:-1]]; first=tau[np.argmax(v)] if v.any() else 99; hole=max([np.sum(np.diff(np.r_[tau,f.flat[A]])[k]) for k in blocks(~v)],default=0); R.append((first*.6+hole*.6+abs(f.flat[A]-6.5)*.2,int(A),float(first),float(hole),float(v.mean())))
    return dict(zip(('score','A','first','hole','share'),min(R)),n5=n5,n3=n3,any=any_,hidn=hidn,ncell=len(ix))
def pilot(q,k,side,S_=10.,B_=14.):   # from the dip behind the notch: where the pilot stands, when he first shows. u along the edge towards the mast, y behind the front. The dip as in test2.py
    d=q['d']; D_=dict(d); D_['R_']=d['H']; n=np.array(k['n']); p=np.array(k['p'])-n*5; e=np.array((-n[1],n[0]))*(1 if side==0 else -1); s=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1)); lip=float(hat(D_,[p[0]],[p[1]],'R_')[0])
    def g(u,y): w=p+n*y+e*u; r=float(hat(D_,[w[0]],[w[1]],'R_')[0]); r=lip+(r-lip)*float(s(4.,20.,y)); return r-4*float(s(3.5,2.4,abs(u))*s(25,11,y))   # the kit's top is level for the first metres, then the land takes over
    o={}
    for nm,u,y in(('beside the mast',S_-2.4,B_),('at the end of the dip',0.,27.)):
        t=g(u,y)+.7; r=None
        for y0 in np.arange(9.,26.,1.):
            z0=g(0.,y0)+1.7; v=np.linspace(0,1,40)[1:-1]; 
            if all(z0+(t-z0)*a>=g(u*a,y0+(y-y0)*a) for a in v): r=y0; break
        o[nm]=dict(dist=round(float(np.hypot(u,y-9)),1),walk=None if r is None else round(float(r-9),0),angle=round(float(np.degrees(np.arctan2(u,y-9)))),seen=None if r is None else round(float(np.hypot(u,y-r)),1),h=round(g(u,y)-g(0,9.),1))
    z0=g(0.,9.)+1.7; B=None; v=np.linspace(0,1,60)[1:-1]   # the nearest place whose pilot shows the moment he stands up at the top of the climb, with 1 m of him in sight
    for y in np.arange(12.,71.,1.):
        for u in np.arange(-20.,20.1,2.):
            r=float(np.hypot(u,y-9))
            if B and r>=B['dist']: continue
            t=g(u,y)+.2
            if all(z0+(t-z0)*a>=g(u*a,9+(y-9)*a) for a in v): B=dict(dist=round(r,1),u=float(u),y=float(y),angle=round(float(np.degrees(np.arctan2(u,y-9)))),h=round(g(u,y)-g(0,9.),1),from_mast=round(float(np.hypot(u-S_,y-B_)),1))
    o['at once']=B
    F=None   # straight ahead: the farthest place on the dip's floor (at most 12 degrees steep) up to which everything shows at once
    for y in np.arange(12.,40.,.5):
        t=g(0,y)+.2
        if not all(z0+(t-z0)*a>=g(0,9+(y-9)*a) for a in v): break
        if abs(g(0,y+.7)-g(0,y-.7))/1.4<=np.tan(np.radians(12)): F=dict(dist=round(float(y-9),1),y=float(y),h=round(g(0,y)-g(0,9.),1))
        E_=float(y-9)
    o['ahead']=dict(F or {},seen_to=E_)
    return o
def one3(s,i,w0):
    q=load('m',s,i,w0); q['pl']=slopes(q); d=q['d']; S=place(q); r=dict(seed=s,cell=int(i),t=float(q['w']['t']),storm=float(d['E8'].flat[d['i0']]),n5=S['n5'],n3=S['n3'],anyflat=S['any']); h,j,S_,B_,mn,_a,_s=MR.sides(w0,MR.L0)[0]; r.update(rise=round(float(h),1),side='LR'[j],hidden=round(mn,1),beside=S_,behind=B_,r=round(w0['r']),crash=[float(v) for v in d['start']])
    q['r']=r; r['pilot']=pilot(q,w0,j,S_,B_)
    if S['A'] is None: return q
    f,pf=q['f']['hand']; top,t0=q['in_']['hand']; A=S['A']; Xo=lambda k:tuple(float(v) for v in np.round(q['xy'](k)-q['cr'])); H=d['H'].ravel()-d['h0']; p=np.asarray(path(pf,A)); tau=f.flat[p]; sg=signs(q,p,tau,LAMPH,FIN); extra=False
    if sg and not sg['s'] and f.flat[A]>=4:   # seed 2's fault: no find and minutes of nothing. One about half way
        extra=True; X,Z=d['X'],d['Z']; m=int(np.argmin(abs(tau-tau[-1]/2))); a=q['xy'](p[m]); c=np.flatnonzero((np.hypot(X-a[0],Z-a[1])<=40)&d['up']&(q['dw']>10)&(q['sl3']<=30)); v=[int(k) for k in c if any(sees(q,p[u],k,SH+1.,SIGN) for u in range(m))]; k=min(v or [int(p[m])],key=lambda k:q['sl3'].flat[k]); u=next((u for u in range(m) if sees(q,p[u],k,SH+1.,SIGN)),m); ve=[u for u in range(len(p)-1) if sees(q,p[u],A,LAMPH,FIN)]; e=ve[-1] if ve else len(p)-1
        while e-1 in ve: e-=1
        sg=dict(s=[(float(tau[u]),float(tau[m]),k)],gap=[float(tau[u]),max(0.,float(tau[e]-tau[m]))],end=float(tau[e]),ok=True)
    low=path(q['pr'],q['w']['foot']); lg=lambda pp,mm:[[float(a),float(b)] for a,b in A1.leg(q,pp,mm)]; hl,ht=H[low[-1]],H[top]; k=str(s); GW.W[k]=dict(low=lg(low,t0-CLIMB),climb=[[hl+(ht-hl)*(u+.5)/9,CLIMB*60/9] for u in range(9)],up=lg(p,float(f.flat[A]))); GW.BEST[k]='up'
    a=[GW.walkY(k,x,v,WIN[0],True,WIN[1]) for x,v in GW.CASES]; n=GW.walkY(k,1.,1.2,WIN[0],False,WIN[1]); ff={v:GW.walkY(k,1/v,1.2,WIN[0],False,WIN[1]).dead is not None for v in(1.15,1.2,1.25,1.3)}
    sl,off,up=q['pl']; r.update(top=float(t0),wreck=dict(xz=Xo(A),h=float(H[A]),over_top=float(H[A]-H[top]),slope=round(float(sl.flat[A]),1),rough=round(float(off.flat[A]),2),face=round(float(up.flat[A])),watcher=round(float(np.hypot(*(q['xy'](A)-q['eye'][0])))),seen=bool(q['vis'].flat[A])),walk=float(f.flat[A]),at=float(t0+TAKE+f.flat[A]),slow=float((t0+f.flat[A])*1.3+TAKE),lamp=S['first'],lamphole=S['hole'],hidn=S['hidn'],ncell=S['ncell'],mast=Xo(top),extra=extra,
        signs=None if sg is None else dict(ok=sg['ok'],gaps=[round(v,1) for v in sg['gap']],s=[dict(xz=Xo(j_),see=round(a_,1),at=round(b_,1),slope=round(float(q['sl3'].flat[j_]))) for a_,b_,j_ in sg['s']]),
        cold=dict(suit=f"{sum(z.dead is None for z in a)}/{len(a)}",low=round(min(0 if z.dead else z.lowh for z in a)),nosuit=str(n),fast_dies=ff),seenway=float(q['vis'].flat[p].mean()),way=[Xo(u) for u in p],low=[Xo(u) for u in low])
    r['legs']=dict(wreck=dict(gaps=r['signs']['gaps'],signs=r['signs']['s'])) if r['signs'] else {}; r['wreck']['at']=r['at']; return q
if __name__=='__main__':
    from multiprocessing import Pool
    def work(s):
        P=MR.good(s,MR.L0); L=sorted(((min(ws,key=lambda k:k['t']),i) for i,ws in P.items()),key=lambda a:a[0]['t']); B=None
        for w,i in L[:TRY]:
            q=one3(s,i,w); r=q['r']; sc=(('wreck' not in r),(r.get('cold') or {}).get('suit')!='12/12',r.get('n5',0)==0,not (r.get('cold') or dict(fast_dies={1.25:False}))['fast_dies'][1.25],(r.get('signs') or dict(ok=False))['ok'] is False)
            if B is None or sc<B[0]: B=(sc,q)
            if not any(sc): break
        return s,B
    O=[]
    for s in map(int,_z[3:]):
        s,B=work(s)
        if B is None: print('seed',s,'THROWN AWAY',flush=True); continue
        q=B[1]; r=q['r']; r['tries']=B[0]; O.append(r); print('== seed',s,json.dumps({k:v for k,v in r.items() if k not in('way','low','legs')},default=str),flush=True); q['go']=q['xy']=None
        if 'wreck' in r: pickle.dump({k:q[k] for k in('d','vis','hid','eye','r')},open(f'{_z[2]}/above2_{s}.pkl','wb'))
    json.dump(O,open(f'{_z[2]}/above3_{_z[3]}.json','w'),indent=1,default=str)
