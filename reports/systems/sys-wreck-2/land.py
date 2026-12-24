# Land measured for SYS-WRECK-2 and SYS-ICE-2 on the Level Designer's 8 km dumps (read only).
# Run: LDGEN2_DATA=<dump folder> python land.py <folder for the results>
import sys; RESULTS=sys.argv[1]
import sys; R='D:/Game Dev/Dopamine Factory/tools/level/'; sys.path[:0]=[R+'ld_gen8',R+'ld_gen2']; sys.argv=['first8.py','m','x']
import runpy; ns=runpy.run_path(R+'ld_gen8/first8.py',run_name='x'); globals().update({k:v for k,v in ns.items() if not k.startswith('__')})
import numpy as np, contextlib, io, pickle
from scipy.ndimage import label as lab_
from scipy.sparse.csgraph import dijkstra as dj
sm=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def lakef(mask,x,z,c):   # NetLakeShape without its small wobble
    g=np.pad(mask.astype(float),3)
    for _ in range(2):
        for ax in(0,1): p=np.pad(g,1,mode='edge'); p=p[:,1:-1] if ax==0 else p[1:-1]; g=(.25*p[:-2]+.5*p[1:-1]+.25*p[2:]) if ax==0 else (.25*p[:,:-2]+.5*p[:,1:-1]+.25*p[:,2:])
    gx=x/c-.5+3; gz=z/c-.5+3; i=np.floor(gx).astype(int); j=np.floor(gz).astype(int); fx=gx-i; fz=gz-j; fx=fx*fx*(3-2*fx); fz=fz*fz*(3-2*fz)
    f=(g[j,i]*(1-fx)+g[j,i+1]*fx)*(1-fz)+(g[j+1,i]*(1-fx)+g[j+1,i+1]*fx)*fz
    return np.where(f>.5,np.clip((f-.5)/.4,0,1),0)

from scipy.ndimage import maximum_filter, distance_transform_edt as edt_
S=RESULTS
for s in '123':
    with contextlib.redirect_stdout(io.StringIO()): q=plan8('m',s)
    d=q['d']; c=d['cell']; N=d['N']; X,Z=d['X'].ravel(),d['Z'].ravel(); W=d['W']; L,n=lab_(W>.4); h0=d['h0']; H=d['H'].ravel(); xy=q['xy']
    pa=path(q['pr'],q['P']['Body']); t=q['t0'][pa]/60; up=d['up'].ravel()[pa]; k=int(np.where(~up)[0].max())+1
    print('== seed',s,'last leaves the lower land at',round(t[k],1),'min, +%d m'%(H[pa[k]]-h0)); 
    gs=[(z*N+x) for z,x in q['A']['g']]; j=min(range(len(pa)),key=lambda i:min(np.hypot(X[pa[i]]-X[g],Z[pa[i]]-Z[g]) for g in gs)+(0 if t[i]<14 else 1e6)); print('  gate nearest on way at',round(t[j],1)); t0=t[j]
    sl9=maximum_filter(d['sl'],size=3); dw=edt_(W<=0)*c; E=q['eye'][0]
    f,pp=dijkstra(graph(d,cost(d,gate=q['A']['G'])),indices=pa[j],return_predecessors=True); f=(f/60).reshape(N,N)
    g1=q['P']['Gate']; f1=dijkstra(graph(d,cost(d,gate=q['A']['G'])),indices=g1).reshape(N,N)/60; print('  first gate at',round(q['T0'].flat[g1],1),'to this gate',round(f1.flat[pa[j]],1),'to Body',round(f1.flat[q['P']['Body']],1))
    for m in range(1,13):
        i=int(np.abs(t-(t0+m)).argmin()); near=(np.hypot(d['X']-X[pa[i]],d['Z']-Z[pa[i]])<100)&d['up']&(dw>20); flat=(near&(sl9<=8)).sum(); ok,an,r=los(d,q['H'],xy(pa[i]),E,hb=('abs',q['eye'][1])); print(f"  +{m} min: height {H[pa[i]]-h0:+.0f} m, felt day clothed {-4-.06*(H[pa[i]]-h0)+6:+.1f}, night dawn {-14-.06*(H[pa[i]]-h0)+6:+.1f}; flat cells within 100 m {flat}; eye {'seen' if ok else 'hidden'} {r:.0f} m {an:.0f} deg; lake {dw.flat[pa[i]]:.0f} m; up {d['up'].flat[pa[i]]}")
    # mouths on the crossed lakes
    lk={'1':[('Gate',26)],'2':[('Body',14)],'3':[('Sleeper',29),('Gate',36)]}[s]; M={}
    for key,l in lk:
        m=L==l; mo=[]; dp=W[m].max(); tt=[]
        for fr,to,a4 in d['R']:
            rx,rz=a4[:,0],a4[:,1]; ins=np.array([m[int(np.clip(v/c,0,N-1)),int(np.clip(u/c,0,N-1))] for u,v in zip(rx,rz)])
            for jj in np.where(ins[1:]!=ins[:-1])[0]: mo.append((rx[jj],rz[jj]))
        pp_=path(q['pr'],q['P'][key]); px=np.interp(np.linspace(0,1,40000),np.linspace(0,1,len(pp_)),X[pp_]); pz=np.interp(np.linspace(0,1,40000),np.linspace(0,1,len(pp_)),Z[pp_]); r=np.r_[0,np.cumsum(np.hypot(np.diff(px),np.diff(pz)))]
        fs=lakef(m,px-X[0]+c/2,pz-Z[0]+c/2,c); dm=np.min([np.hypot(px-a,pz-b) for a,b in mo],0); mth=sm(6,31,dm); today=30*(.25+.75*sm(0,1,fs/.35))*mth
        gx,gz=np.meshgrid(np.arange(X.min(),X.max(),2.),np.arange(Z.min(),Z.max(),2.)) if 0 else (None,None)
        bb=np.argwhere(m); z0,x0=bb.min(0)-3; z1,x1=bb.max(0)+3; ax=np.arange(d['X'][0,x0],d['X'][0,x1],1.); az=np.arange(d['Z'][z0,0],d['Z'][z1,0],1.); AX,AZ=np.meshgrid(ax,az); F=lakef(m,AX-X[0]+c/2,AZ-Z[0]+c/2,c); sd=edt_(F>.02); DM=np.min([np.hypot(AX-a,AZ-b) for a,b in mo],0); MT=sm(6,31,DM); T=30*(.25+.75*sm(0,1,F/.35))*MT; PL=(6+24*np.clip((sd-4)/7,0,1))*MT; on=F>.02
        ii=np.clip((pz-az[0]).round().astype(int),0,len(az)-1); jj_=np.clip((px-ax[0]).round().astype(int),0,len(ax)-1); inb=(px>=ax[0])&(px<=ax[-1])&(pz>=az[0])&(pz<=az[-1]); PLw=np.where(inb,PL[ii,jj_],99); w=fs>.02; st=r[-1]/len(r)
        print(f'  LAKE {l} way to {key}: mouths {len(mo)}, deepest {dp:.1f}; whole lake {on.sum()} m2; deep over 1.5 m where open (<5 cm) today {(on&(T<5)&(dp*F>1.5)).sum()} m2, deepest open water {(dp*F)[on&(T<5)].max():.1f} m')
        for nm,I,Iw in(('today',T,today),('plan',PL,PLw)):
            for kg in(80,143,154,180,203):
                br=w&(3.5*Iw**2<kg)&(Iw>=5); op=w&(Iw<5); cr=w&(3.5*Iw**2*.9<kg)&~br&~op; al=on&(3.5*I**2<kg)&(I>=5); print(f'    {nm} {kg} kg: on his way open {op.sum()*st:.1f} m, breaks {br.sum()*st:.1f} m (deepest {dp*fs[br].max() if br.any() else 0:.2f} m), creaks {cr.sum()*st:.1f} m; of the lake breaks {al.sum()/on.sum()*100:.0f}% open {(on&(I<5)).sum()/on.sum()*100:.0f}% deepest break {(dp*F)[al].max() if al.any() else 0:.1f} m')
        M[key]=dict(ax=ax,az=az,T=T,PL=PL,F=F,dp=dp,px=px,pz=pz,mo=mo,r=r,today=today,plan=PLw,fs=fs)
    pickle.dump(dict(H=d['H'],h0=h0,up=d['up'],W=W,X=X,Z=Z,N=N,c=c,start=d['start'],E=E,P=q['P'],body=pa,gate=path(q['pr'],q['P']['Gate']),sleeper=path(q['pr'],q['P']['Sleeper']),t=t,k=j,sl=d['sl'],M=M),open(f'{S}/w_{s}.pkl','wb'))

# ---- the two stops: flat ground close to the way, 3-5 min and about 6-8.5 min past the gate
for s in '123':
    with contextlib.redirect_stdout(io.StringIO()): q=plan8('m',s)
    w=pickle.load(open(f'{S}/w_{s}.pkl','rb')); d=q['d']; c=d['cell']; N=d['N']; X,Z=d['X'],d['Z']; GR=graph(d,cost(d,gate=q['A']['G'])); gi=int(w['body'][w['k']]); bi=q['P']['Body']; h0=d['h0']
    def go(i): a,p=dijkstra(GR,indices=i,return_predecessors=True); return (a/60).reshape(N,N),p
    f,_=go(gi); b,_=go(bi); dirct=f.flat[bi]; sl9=maximum_filter(d['sl'],size=3); dw=edt_(d['W']<=0)*c; E=q['eye'][0]; out={'gate':gi}
    print('== seed',s,'gate',round(q['T0'].flat[gi],1),'direct to body',round(dirct,1),'first gate to that gate over the top', '')
    f1,_=go(q['P']['Gate'])
    for nm,lo,hi in(('A',3,5),('B',6.5 if s!='2' else 5.8,8.5)):
        base=d['up']&(dw>25)&(f>=lo)&(f<=hi)&(d['E8']>300)
        for cap in(6,8,10,12,14,16,20): ok=base&(sl9<=cap); print('   ',nm,'slope up to',cap,'least detour',round(float(np.where(ok,f+b-dirct,99).min()),1))
        ok=base&(sl9<=20); jj=int(np.where(ok,(f+b-dirct)+np.maximum(sl9-6,0)*.12+abs(f-(lo+hi)/2)*.1,1e9).argmin()); cap=round(float(sl9.flat[jj]))
        for j in [jj]:
            g,p=go(int(j)); out[nm]=int(j); print(f"  {nm}: slope<={cap}, sites {ok.sum()}, {f.flat[j]:.1f} min past the gate, {q['T0'].flat[gi]+f.flat[j]:.1f} from the crash, then {g.flat[bi]:.1f} to the body, detour {f.flat[j]+g.flat[bi]-dirct:.1f} min; back to crash {g.flat[q['P']['Crash']]:.1f}; height {d['H'].flat[j]-h0:+.0f}; from first gate {f1.flat[j]:.1f}; eye {los(d,q['H'],q['xy'](j),E,hb=('abs',q['eye'][1]))}"); out[nm+'t']=(f.flat[j],g.flat[bi],d['H'].flat[j]-h0,g.flat[q['P']['Crash']])
            if nm=='B': print('   A to B',round(gA.flat[j],1)); out['AB']=gA.flat[j]
            else: gA=g
    w['stops']=out; pickle.dump(w,open(f'{S}/w_{s}.pkl','wb'))
