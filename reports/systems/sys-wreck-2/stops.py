# SYS-WRECK-2: the wreck and the small stops on the way to 300 m from the Watcher, on the Level Designer's 8 km dumps (read only).
# Run: LDGEN2_DATA=<dump folder> python stops.py <folder for the results>
import sys; RESULTS=sys.argv[1]
R='D:/Game Dev/Dopamine Factory/tools/level/'; sys.path[:0]=[R+'ld_gen8',R+'ld_gen2']; sys.argv=['first8.py','m','x']
import runpy; ns=runpy.run_path(R+'ld_gen8/first8.py',run_name='x'); globals().update({k:v for k,v in ns.items() if not k.startswith('__')})
import numpy as np, contextlib, io, pickle
from scipy.ndimage import maximum_filter, distance_transform_edt as edt_
for s in '123':
    with contextlib.redirect_stdout(io.StringIO()): q=plan8('m',s)
    d=q['d']; c=d['cell']; N=d['N']; X,Z=d['X'],d['Z']; h0=d['h0']; H=d['H']; GR=graph(d,cost(d,gate=q['A']['G'])); pa=path(q['pr'],q['P']['Body']); bi=q['P']['Body']; T0=q['T0']
    gs=[z*N+x for z,x in q['A']['g']]; near=[i for i in pa if min(np.hypot(X.flat[i]-X.flat[g],Z.flat[i]-Z.flat[g]) for g in gs)<=30]; gi=int(near[-1])
    def go(i): a,p=dijkstra(GR,indices=int(i),return_predecessors=True); return (a/60).reshape(N,N),p
    f,pf=go(gi); b,_=go(bi); D=f.flat[bi]; sl9=maximum_filter(d['sl'],size=3); dw=edt_(d['W']<=0)*c; E=q['eye'][0]; base=d['up']&(dw>25)&(d['E8']>300)
    print(f"== seed {s}: crash to the gate on the way {T0.flat[gi]:.1f}, gate to 300 m {D:.1f}, all {T0.flat[bi]:.1f}; ice on the way {(d['W'].flat[pa]>0).sum()*c:.0f} m; longest empty piece {gaps(q,pa)[0]:.1f}")
    st={'gate':gi}
    def spot(nm,F,B,tot,lo,hi,mid,cap):
        ok=base&(F>=lo)&(F<=hi)
        for k in (6,10,14,20): print('     ',nm,'slope up to',k,'least detour',round(float(np.where(ok&(sl9<=k),F+B-tot,99).min()),1))
        return int(np.where(ok&(sl9<=cap),(F+B-tot)+np.maximum(sl9-6,0)*.12+abs(F-mid)*.15,1e9).argmin())
    tm=T0.flat[bi]; best=(tm+10)/2 if tm<30 else 20+(2*tm-60)/3; m0=best-T0.flat[gi]; print(f'   wreck wanted {best:.1f} min from the crash, {m0:.1f} past the gate'); w=spot('wreck',f,b,D,m0-.8,m0+.8,m0,20); g,pw=go(w); st['wreck']=w; a=f.flat[w]; r=g.flat[bi]
    s1=spot('before',f,g,a,a*.4,a*.6,a*.5,20); s2=spot('after',g,b,r,r*.4,r*.6,r*.5,28); st['before']=s1; st['after']=s2
    g1,_=go(s1); g2,_=go(s2); way=np.r_[path(q['pr'],gi),path(dijkstra(GR,indices=gi,return_predecessors=True)[1],s1),path(dijkstra(GR,indices=s1,return_predecessors=True)[1],w),path(pw,s2),path(dijkstra(GR,indices=s2,return_predecessors=True)[1],bi)]
    legs=[T0.flat[gi],f.flat[s1],g1.flat[w],g.flat[s2],g2.flat[bi]]; print('   legs crash>gate>small 1>wreck>small 2>300 m:',np.round(legs,1),' crash to wreck',round(sum(legs[:3]),1),' home from the wreck',round(g.flat[q['P']['Crash']],1),' wreck to 300 m and back',round(2*sum(legs[3:]),1))
    for n,i in st.items():
        ok,an,rr=los(d,q['H'],q['xy'](i),E,hb=('abs',q['eye'][1])); print(f"   {n}: height {H.flat[i]-h0:+.0f}, slope {sl9.flat[i]:.0f}, eye {'seen' if ok else 'hidden'} {rr:.0f} m; by day in clothes {-4-.06*(H.flat[i]-h0)+6:+.1f}")
    hb=H.flat[bi]-h0; print(f"   300 m point: height {hb:+.0f}")
    # warmth and health on the way: 0.104/s per degree under 0, health x1.5 when warmth is empty; night falls at minute 20
    def leg(P,G,back=False): p=path(P,G); return p[::-1] if back else p
    p1=dijkstra(GR,indices=gi,return_predecessors=True)[1]; p2=dijkstra(GR,indices=s2,return_predecessors=True)[1]
    def trek(legs_,cl,t0=0.,warm=(),food=()):   # legs_: index lists; warm: legs after which he warms up at a fire (1.5 min)
        wa=hp=100.; tt=t0; lo=100
        for n,p in enumerate(legs_):
            mins=TL[n] if n<len(TL) else 0; hs=H.flat[p]-h0; ds=np.hypot(np.diff(X.flat[p]),np.diff(Z.flat[p])); dt=ds/ds.sum()*mins*60
            ft=240. if n in food else 0.   # an officer's ration: +4 for 4 min, eaten hot at the start of this leg
            for h_,s_ in zip(hs[1:],dt):
                a=-4 if tt<20 else -4-10*(1-(1-min(1,(tt-20)/10))**3); x=a-.06*h_+cl+(4 if ft>0 else 0); ft-=s_
                if wa<=0 and x<0: hp+=.104*x*1.5*s_
                else: wa=min(100,max(0,wa+.104*x*s_))
                tt+=s_/60; lo=min(lo,wa)
                if hp<=0: return f'dead at minute {tt:.1f}'
            if n in warm: wa=100; tt+=1.5
        return f'warmth {wa:.0f}, health {hp:.0f}, back at minute {tt:.1f}'
    out_=[leg(pw,s2),leg(p2,bi),leg(p2,bi,True),leg(pw,s2,True)]; TL=[legs[3],legs[4],legs[4],legs[3]]
    for n,cl in(('clothes',6),('coat',3)):
        print('   day two',n,'| no fire:',trek(out_,cl),'| fire at the stop, out and back:',trek(out_,cl,0,(0,2)),'| only out:',trek(out_,cl,0,(0,)))
    for cl in (6,8,9,10,11,12,14): print(f'   day two at +{cl}: straight there and back {trek(out_,cl)} | fire at the stop both ways {trek(out_,cl,0,(0,2))} | that and one hot ration on the leg up {trek(out_,cl,0,(0,2),(1,))}')
    TL=[legs[0],legs[1]+legs[2]]; print('   day one, clothes:',trek([path(q['pr'],gi),leg(pf,w)],6),'| coat:',trek([path(q['pr'],gi),leg(pf,w)],3))
    q2=dict(d=d,A=q['A'],B=q['B'],p=q['p'],P=dict(q['P'])); T=things(q)+[s1,w,s2]; nr=np.min([np.hypot(X.flat[way]-X.flat[i],Z.flat[way]-Z.flat[i]) for i in T],0)<=90
    tw=np.r_[0,np.cumsum(np.hypot(np.diff(X.flat[way]),np.diff(Z.flat[way])))]; tw=tw/tw[-1]*sum(legs); idx=np.where(nr)[0]; gp=np.diff(tw[idx]).max(); print('   longest empty piece with the stops (by share of metres)',round(gp,1),'and the last one',round(tw[-1]-tw[idx[-1]],1))
    pickle.dump(dict(H=H,h0=h0,up=d['up'],W=d['W'],X=X.ravel(),Z=Z.ravel(),N=N,c=c,E=E,P=q['P'],way=way,st=st,legs=legs,first=q['P']['Gate']),open(f'{RESULTS}/r_{s}.pkl','wb'))
