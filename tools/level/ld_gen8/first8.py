# LD-FIRST-8: the first two hours on the round 8 km land. After cliff8.py. LDGEN2_DATA=<dump folder> python first8.py <name> <outdir> <seeds...>
import sys,pickle; _c=sys.argv; sys.argv=[_c[0],'','','']
from cliff8_draw import *; import crash4 as C4
sys.argv=_c; COAL=(24,24,28); SLP=(150,60,90); WOOD=(120,96,60); EMPTY=(214,150,96); VIEWC=(250,250,250)
def fog(x,h):   # the game's own day fog (DayFog.cs, DayFogVeil.shader, LoopTerrainSettings): a low layer. x = distance, h = the height of the thing seen over the crash's ground
    x=np.asarray(x,float); P=[(0,0),(30,.1),(90,.5),(135,.9),(180,.98)]; v=np.interp(x,*zip(*P)); k=np.clip(1-(np.asarray(h,float)+10)/110,0,1); v=v*(.35+.65*k*k*(3-2*k)); return 1-(1-v)*(1-np.clip((x-180)/640,0,1))   # all gone at 820 m, as measured in WORLD-CW-2
def raised(d): return np.maximum(d['H'],d['ice'])+TALL*(d['up']|d['pock'])
def los(d,H,a,b,ha=1.7,hb=1.7):   # can he see from a to b (x,z)?  hb = height of the target over the ground, or an absolute height if given as ('abs',h)
    q=dict(d); q['R_']=H; g=lambda x,z:hat(q,x,z,'R_'); r=np.hypot(b[0]-a[0],b[1]-a[1]); t=np.linspace(0,1,max(8,int(r/5))); y0=g([a[0]],[a[1]])[0]+ha; y1=hb[1] if isinstance(hb,tuple) else g([b[0]],[b[1]])[0]+hb
    y=g(a[0]+(b[0]-a[0])*t,a[1]+(b[1]-a[1])*t); return bool((y[1:-1]<=y0+(y1-y0)*t[1:-1]+.3).all()),np.degrees(np.arctan2(y1-y0,r)),r
def plan8(name,s):
    d=world8(name,s); V=pickle.load(open(f'{DATA}/cliff8_{s}.pkl','rb')); A,B=V['closed',3],V['open',2]; N,c=d['N'],d['cell']; X,Z,D=d['X'],d['Z'],d['D']; H=raised(d); xy=lambda i:np.array((X.flat[i],Z.flat[i])); cr=np.array(d['start'])
    t0,pr=dijkstra(graph(d,cost(d,gate=A['G'])),indices=d['i0'],return_predecessors=True); T0=t0.reshape(N,N)/60
    E0=d['E']; e1=(E0[0],E0[1],E0[2]+TALL*bool(d['up'][int(E0[1]/c),int(E0[0]/c)])); H1=d['H']; v0=d['v']; d['H']=H; d['v']=seen(d,e1)[0]; d['H']=H1; print(f"  first land in the Watcher's sight: without the cliff {v0[d['home']&d['land']].mean()*100:.0f}%, with it {d['v'][d['home']&d['land']].mean()*100:.0f}%")
    def pick(q):
        k0=[k for k in C4.sleeper(q,300,420) if d['home'].flat[k['i']] and k['up']<=40]; k=[k for k in k0 if 30<=k['hid']<=58 and T0.flat[k['i']]<=7]; print(f"  sleeper places: {len(k0)} seen, {len(k)} with cover 30-58 m and at most 7 min away"); return sorted(k,key=lambda k:-min(k['ws'],3)*1.2+abs(k['hid']-45)/12+k['flat']*.25+abs(k['up']-25)/15)[0]
    C4.pick=pick; p=C4.plan(d); sl=p['q']
    m=(D>100)&(D<130)&d['home']&(maximum_filter((d['W']>0).astype(int),size=5)==0); st=np.where(m,maximum_filter(d['sl'],size=3),99).argmin()
    st_=d['sl'].ravel(); u=d['up'].ravel(); f=lambda a,b,L:np.where((np.maximum(st_[a],st_[b])<=16)&~u[a]&~u[b],L,np.inf); ts,ps=dijkstra(graph(d,f),indices=d['i0'],return_predecessors=True); ts=ts.reshape(N,N)
    foot=(edt(~d['up'])*c<25)&d['home']&(d['W']<=0); far=np.ones((N,N),bool)
    for z,x in [q[:2] for q in A['b']]+list(A['g'])+[B['og']]: far&=np.hypot(X-X[z,x],Z-Z[z,x])>80
    q=foot&far&(ts>=500)&(ts<=1500)&(np.hypot(X-sl['x'],Z-sl['z'])>350); n=q.sum(); co=np.where(q,ts,np.inf).argmin()
    E=np.array(d['E'][:2]); eh=d['E'][2]+TALL*bool((d['up'])[int(E[1]/c),int(E[0]/c)]); de=np.hypot(X-E[0],Z-E[1]); edge=np.where((de<=820)&d['up'],T0,np.inf).argmin(); body=np.where((de<=300)&d['up'],T0,np.inf).argmin(); near=np.where((de<=515),T0,np.inf).argmin()
    g=A['g'][0]; gi=g[0]*N+g[1]; P=dict(Crash=d['i0'],Stand=st,Sleeper=sl['i'],Coal=co,Gate=gi,Edge=edge,Near=near,Body=body)   # Body: 300 m, the farthest the game's log WORLD-CW-3 ever saw the body, and on seed 3 only
    return dict(d=d,A=A,B=B,p=p,T0=T0,t0=t0,pr=pr,ts=ts,ps=ps,P=P,H=H,eye=(E,eh),ncoal=n,xy=xy)
def things(q):   # what is planned on this land: everything he can walk to and do something with
    d,A,B=q['d'],q['A'],q['B']; N=d['N']; T=[q['P'][k] for k in('Crash','Stand','Sleeper','Coal')]+[z*N+x for z,x in A['g']]+[k[0]*N+k[1] for k in A['b']]+[q['p']['cross'],q['p']['two'][0]]; return T
def gaps(q,path_):   # the longest walk on this way with nothing planned within 90 m
    d=q['d']; X,Z=d['X'].ravel(),d['Z'].ravel(); t=q['t0'][path_]/60; T=np.array(things(q)); near=np.min([np.hypot(X[path_]-X[i],Z[path_]-Z[i]) for i in T],0)<=90; best=(0,0,0); last=0
    for i in range(len(path_)):
        if near[i]:
            if t[i]-t[last]>best[0]: best=(t[i]-t[last],last,i)
            last=i
    if t[-1]-t[last]>best[0]: best=(t[-1]-t[last],last,len(path_)-1)
    return best
def tell8(q,s):
    d=q['d']; c=d['cell']; P=q['P']; h0=d['h0']; xy=q['xy']; print(f"== seed {s}: Watcher eye {q['eye'][1]-h0:.0f} m up; coal places {q['ncoal']}"); L=[]
    for k,i in P.items():
        a=xy(i); ok,an,r=los(d,q['H'],a,q['eye'][0],hb=('abs',q['eye'][1])); see=[]
        for k2,j in P.items():
            if j==i or k2 in('Edge','Body','Near'): continue
            o,_,r2=los(d,q['H'],a,xy(j),hb=3.); see.append(f"{k2} {r2:.0f} m {'open' if o else 'hidden'} fog {float(fog(r2,d['H'].flat[j]-h0+1.5))*100:.0f}%")
        e=edge8(d); de=np.where(e,np.hypot(d['X']-a[0],d['Z']-a[1]),1e9); pa=path(q['pr'],i); G=gaps(q,pa); Lm=C4.L_(d,pa)
        print(f"  {k}: straight {np.hypot(*(a-xy(P['Crash']))):.0f} m, walk {Lm:.0f} m {q['T0'].flat[i]:.1f} min, {d['H'].flat[i]-h0:+.0f} m; eye {'seen' if ok else 'HIDDEN'} at {an:.0f} deg, {r:.0f} m; cliff {de.min():.0f} m; empty stretch on the way {G[0]:.1f} min; sees: {'; '.join(see)}")
    gs=[z*d['N']+x for z,x in q['A']['g']]; pb=path(q['pr'],P['Body']); last=[i for i in pb if min(np.hypot(d['X'].flat[i]-d['X'].flat[g],d['Z'].flat[i]-d['Z'].flat[g]) for g in gs)<=30]; last=last[-1] if len(last) else P['Gate']
    for n,g in(('first gate',P['Gate']),('last gate on the way',last)):
        tt=dijkstra(graph(d,cost(d,gate=q['A']['G'])),indices=g)/60; print(f"  from the {n} ({q['T0'].flat[g]:.1f} min from the crash): 820 m {tt[P['Edge']]:.1f} min, 500 m {tt[P['Near']]:.1f}, 300 m {tt[P['Body']]:.1f}")
    pi=path(q['pr'],P['Body']); print('  metres on lake ice on the way: Watcher',*[f"{k} {(d['W'].ravel()[path(q['pr'],P[k])]>0).sum()*c:.0f}" for k in('Body','Sleeper','Coal','Gate')])
    print(f"  coal by sledge {q['ts'].flat[P['Coal']]:.0f} m; first scout line {C4.L_(d,q['p']['line']):.0f} m; open slope {q['T0'][q['B']['og']]:.1f} min; sleeper {q['p']['q']['D']:.0f} m, hide {q['p']['hide'][2]:.0f} m")
    f=dijkstra(graph(d,cost(d,gate=q['A']['G'])),indices=things(q),min_only=True).reshape(d['up'].shape)/60; w=d['home']&(d['E8']>STORM)&(d['sl']<=42)&(d['W']<=0); u=d['up']&(d['D']<2000)&(d['sl']<=42)&(d['E8']>STORM); q['f']=f
    print(f"  first land {w.sum()*c*c/1e6:.2f} km2: more than 5 min from anything planned {(f[w]>5).mean()*100:.0f}%, farthest {f[w][np.isfinite(f[w])].max():.0f} min; land above within 2 km: {(f[u]>5).mean()*100:.0f}%",flush=True)
def draw8(q,s,out):
    d=q['d']; X,Z=d['X'].ravel(),d['Z'].ravel(); P=q['P']; o=[]; W=d['N']*d['cell']; ln=line8(d); E=q['eye'][0]; cr=np.array(d['start'])
    def view(cn,h,far):
        cn=np.clip(cn,h,W-h); m=canvas(d,(cn[0]-h,cn[1]-h,cn[0]+h,cn[1]+h)); c=d['cell']
        e=(q['f']>5)&(d['sl']<=42)&(d['E8']>STORM)&(d['W']<=0)&(d['home']|d['up'])
        if not far:
            im=np.array(m.im).astype(float); a,b,e0,f0=int(round(m.b[1]/c)),int(round(m.b[3]/c)),int(round(m.b[0]/c)),int(round(m.b[2]/c)); k=np.array(Image.fromarray((e[a:b,e0:f0][::-1]*255).astype('u1')).resize((SZ,SZ),Image.NEAREST))>127; im[k]=im[k]*.6+np.array(EMPTY)*.4; m.im=Image.fromarray(im.astype('u1')); m.g=ImageDraw.Draw(m.im)
        lines(m,ln,LINE,6 if far else 8); return m
    def dot(m,i,col,r=14): a,b=m.p(X[i],Z[i]); m.g.ellipse((a-r,b-r,a+r,b+r),fill=col,outline=(255,255,255),width=4); m.keep(X[i],Z[i],r+3)
    def way(m,i,col=GATE): p=path(q['pr'],i); m.line(*C4.rs(X[p],Z[p]),col,6,True)
    T=lambda i:f"{q['T0'].flat[i]:.0f} min"
    pts=np.array([cr]+[(X[P[k]],Z[P[k]]) for k in('Stand','Sleeper','Coal','Gate')]); h=max(np.ptp(pts,0).max()/2+260,700); m=view((pts.min(0)+pts.max(0))/2,h,False)
    for k in('Sleeper','Coal','Gate'): way(m,P[k])
    for k,v in(('Stand',WOOD),('Sleeper',SLP),('Coal',COAL),('Gate',GATE)): dot(m,P[k],v)
    for z,x,*_ in q['A']['b']:
        a,b=m.p(d['X'][z,x],d['Z'][z,x])
        if 15<a<SZ-15 and 15<b<SZ-15: m.g.polygon([(a,b-14),(a+13,b+10),(a-13,b+10)],fill=HAND,outline=(255,255,255)); m.keep(d['X'][z,x],d['Z'][z,x],13)
    scale(m); start(m,'Crash + hull'); m.tag(X[P['Stand']],Z[P['Stand']],'First trees, 1-2 min',22); m.tag(X[P['Sleeper']],Z[P['Sleeper']],'First sleeper, '+T(P['Sleeper']),22); m.tag(X[P['Coal']],Z[P['Coal']],'First coal, '+T(P['Coal']),22); m.tag(X[P['Gate']],Z[P['Gate']],'First gate, '+T(P['Gate']),22)
    o.append((m.im,'1. Near the crash',[('dot',WOOD,'First trees'),('dot',SLP,'First sleeper'),('dot',COAL,'First coal'),('dot',GATE,'Gate: he can walk up here'),('tri',HAND,'Way up with bare hands'),('dash',GATE,'His way on foot'),('line',LINE,'Cliff line, closed'),('box',(196,172,150),'Over 5 min from anything'),('box',ICE,'Lake'),('box',(128,132,140),'Above the line')]))
    pts=np.array([cr,E]); h=np.ptp(pts,0).max()/2+650; m=view(pts.mean(0),h,True); way(m,P['Body']); a,b=m.p(*E); r=300/(m.b[2]-m.b[0])*SZ; m.g.ellipse((a-r,b-r,a+r,b+r),outline=INK,width=4)
    m.g.ellipse((a-22,b-22,a+22,b+22),fill=(255,255,255),outline=INK,width=5); m.g.ellipse((a-7,b-7,a+7,b+7),fill=INK); m.keep(*E,24); inb=lambda x,z:m.b[0]+60<x<m.b[2]-60 and m.b[1]+60<z<m.b[3]-60; gs=[z*d['N']+x for z,x in q['A']['g'] if inb(d['X'][z,x],d['Z'][z,x])]; [dot(m,i,GATE) for i in gs]; dot(m,P['Body'],VIEWC); scale(m); start(m,'Crash'); m.tag(*E,'Watcher, 1000 m tall',24); [m.tag(X[i],Z[i],'Gate, '+T(i),22) for i in gs]; m.tag(X[P['Body']],Z[P['Body']],'300 m from it, '+T(P['Body']),22)
    o.append((m.im,'2. The way to the Watcher',[('line',INK,'300 m from it'),('dash',GATE,'Shortest way on foot'),('line',LINE,'Cliff line, closed'),('dot',VIEWC,'He gets to 300 m'),('dot',GATE,'Gate')]))
    sheet(f'The first two hours, seed {s}',['Walking times by day, one way. A day is 20 minutes, a night is 10.','Real generator land. The places are picked by my rules. Nothing is built.'],o,f'{out}/first8_seed{s}.png')
if __name__=='__main__':
    for s in _c[3:]: q=plan8(_c[1],s); tell8(q,s); draw8(q,s,_c[2])
