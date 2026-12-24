# LD-BEAT-3: how much of a walk has something worth walking to in sight. 8 km land, 1 m ground, day fog of the model.
# LDGEN2_DATA=<dumps> FINE=<folder with gN_0.bin> python beat3.py <folder with f2_N.pkl> <folder with wsN.json> <mode> ...
import sys; _b=sys.argv; sys.argv=[_b[0],_b[1],'x']
from wreck_seen import *; import wreck_seen as WS
# kind: height that shows (m), who made it, Art has it. Heights from Art's pages; reeds and the burnt tree are guesses
K=dict(tail=(6.3,'man','block-out'),fin=(5.5,'man','block-out'),nose=(4.1,'man','block-out'),slice=(4.,'man','block-out'),engine=(3.4,'man','block-out'),wing=(2.3,'man','yes'),chute=(5.,'man','yes'),camp=(1.9,'man','yes'),soldier=(.9,'man','yes'),
 rock=(3.4,'nature','yes'),burnt=(6.,'nature','no'),reeds=(1.4,'nature','no'),mast=(17.7,'man','yes'),wreck=(4.5,'man','yes'),sleeper=(2.5,'man','stand-in'))
MAN=['wing','soldier','chute','slice','soldier','camp','fin','soldier','chute','nose','soldier','tail']; EYE=1.7
FX=np.arange(0,1201,5.); FH=np.arange(-20,161,5.); FT=np.array([[T1.fog(x,h) for h in FH] for x in FX])
def fogv(D,h): D=np.atleast_1d(np.asarray(D,float)); return map_coordinates(FT,[D/5,np.full(len(D),(np.clip(h,-20,160)+20)/5)],order=1,mode='nearest')
class Land1:
    def __init__(L,s): q=T1.base(s); L.q=q; L.d=d=q['d']; L.h=d['raw']; L.h0=d['h0']; L.dw=q['dw']; L.wet=d['wet']; L.opn=d['opn']; L.s=s
    def at(L,x,z): r=map_coordinates(L.h,[np.atleast_1d(np.asarray(z,float))+1000,np.atleast_1d(np.asarray(x,float))+1000],order=1,mode='nearest'); return r if np.ndim(x) else r[0]
    def sees(L,ex,ez,p,tall):   # many eyes, one thing: noticed (15 lines tall, `clear` of its darkness left, upper half in free sight)
        ex,ez=np.asarray(ex,float),np.asarray(ez,float); D=np.hypot(ex-p[0],ez-p[1]); g=float(L.at(*p)); ok=(tall*PX/np.maximum(D,1)>=MINPX)&(1-fogv(D,g-L.h0)>=L.clear); out=np.zeros(len(D),bool)
        for i in np.flatnonzero(ok):
            n=max(2,int(D[i]/2)); u=np.arange(1,n)/n; a=float(L.at(ex[i],ez[i]))+EYE; b=g+tall*.5; out[i]=(L.at(ex[i]+(p[0]-ex[i])*u,ez[i]+(p[1]-ez[i])*u)<=a+(b-a)*u+.05).all()
        return out
    clear=CLEAR; fin=True; face=None
    def shows(L,ex,ez,p,kind):   # the small wreck: its hull is 4.5 m high; the fin of Art's version 5 reaches 8.2 m, is 2.6 m wide and 0.2 m thick, so it shows only from the side (4 lines wide or more, a guess). Its facing comes from the seed unless `face` is set
        v=L.sees(ex,ez,p,K[kind][0])
        if kind!='wreck' or not L.fin: return v
        f=L.face if L.face is not None else np.random.default_rng([L.s,9]).uniform(0,np.pi); dx,dz=np.asarray(ex,float)-p[0],np.asarray(ez,float)-p[1]; wide=.2+2.6*np.abs(np.sin(np.arctan2(dx,dz)-f)); return v|(L.sees(ex,ez,p,8.2)&(wide*PX/np.maximum(np.hypot(dx,dz),1)>=4))
def lines(L,n=20,length=600,seed=0,all_=False):   # straight walks from the crash; those over open water or over more than 15 m of rock steeper than 42 degrees are thrown again
    rng=np.random.default_rng(1000*L.s+seed); O=[]; bad=0
    for b in (np.arange(0,360,3) if all_ else rng.uniform(0,360,400)):
        r=np.arange(0,length+1,1.); x,z=np.sin(np.radians(b))*r,np.cos(np.radians(b))*r; j,i=np.round(z).astype(int)+1000,np.round(x).astype(int)+1000; h=L.h[j,i]; sl=np.degrees(np.arctan(np.abs(np.diff(L.at(x,z)))))
        if L.opn[j,i].any() or (sl>42).sum()>15: bad+=1; continue
        sm=np.abs(np.convolve(np.diff(L.at(x,z)),np.ones(5)/5,'same')); sec=(1+(np.degrees(np.arctan(sm))/20)**2)/1.7; O.append(dict(b=float(b),x=x[::5],z=z[::5],t=np.r_[0,np.cumsum(sec)][::5]/60))
        if len(O)==n and not all_: break
    return O,bad
def measure(L,W,T,look=90.):   # T: [(x,z,kind)]. look: half angle in front of him. A thing is visited once he came within 12 m
    R=[]; X=np.concatenate([w['x'] for w in W]); Z=np.concatenate([w['z'] for w in W]); n=len(W[0]['x']); V=np.array([L.shows(X,Z,t[:2],t[2]) for t in T]).reshape(len(T),len(W),n) if T else np.zeros((0,len(W),n),bool)
    for k,w in enumerate(W):
        on=np.zeros(n,bool); cnt=np.zeros(n,int)
        for j,t in enumerate(T):
            dx,dz=t[0]-w['x'],t[1]-w['z']; D=np.hypot(dx,dz); a=np.abs((np.degrees(np.arctan2(dx,dz))-w['b']+180)%360-180); been=np.logical_or.accumulate(D<12); v=V[j,k]&~been&(a<=look); on|=v; cnt+=v
        dt=np.diff(w['t']); g=on[:-1]; e=m=0.
        for q,u in zip(g,dt): e=0. if q else e+u; m=max(m,e)
        R.append(dict(share=float(dt[g].sum()/dt.sum()),empty=m,on=on,min=float(w['t'][-1])))
    return R
def total(R): t=sum(r['min'] for r in R); return sum(r['share']*r['min'] for r in R)/t, float(np.median([r['empty'] for r in R])), max(r['empty'] for r in R)
DECK=['chute','wing','soldier','slice','camp','soldier','fin','tail']   # with the two soldiers and the parachute of the clothes: SYS-SMALL-FINDS-1's 2 crates under a chute, 1 camp, 4 lone soldiers, 4 torn pieces
def rule(L,fixed,cell=160.,p=.75,man=.115,tries=12,R=1000,stones=0.,clothes=True):   # the beat: one square of `cell` metres holds one thing or, with 1-p, nothing. Only the seed and the square's own number decide where. What people left is dealt from the crash outward, kind by kind. `stones`: share of the nature squares that hold a rock with stones, the rest are burnt trees
    n=int(R//cell)+1; A=[]
    for cz in range(-n,n+1):
        for cx in range(-n,n+1):
            rng=np.random.default_rng([L.s,cx+500,cz+500,77]); u=rng.random(4); best=None
            for k in range(tries):
                x,z=(cx+.5+rng.uniform(-.38,.38))*cell,(cz+.5+rng.uniform(-.38,.38))*cell
                if np.hypot(x,z)>R-20 or np.hypot(x,z)<70: continue
                i,j=int((x+1000)//2),int((z+1000)//2)
                if not(5<i<995 and 5<j<995) or L.d['sl'][j-4:j+5,i-4:i+5].max()>25 or L.dw[j,i]<6: continue
                if any(np.hypot(x-f[0],z-f[1])<cell*.6 for f in fixed): continue
                a=np.radians(np.arange(0,360,30)); ex=np.r_[x+np.sin(a)*45,x+np.sin(a)*85]; ez=np.r_[z+np.cos(a)*45,z+np.cos(a)*85]; k_=(abs(ex)<998)&(abs(ez)<998); g=float(L.at(x,z)); s=0
                for q in range(24):
                    if not k_[q]: continue
                    v=np.arange(1,12)/12; e=float(L.at(ex[q],ez[q]))+EYE; s+=(L.at(ex[q]+(x-ex[q])*v,ez[q]+(z-ez[q])*v)<=e+(g+1.2-e)*v).all()
                if best is None or s>best[0]: best=(s,x,z,L.dw[j,i])
            if best is None: continue
            _,x,z,w=best; A.append(dict(x=round(x,1),z=round(z,1),r=float(np.hypot(x,z)),up=float(L.at(x,z))-L.h0,full=bool(u[0]<=p),man=bool(u[1]<man),w=w,u=u[3],kind=None))
    A.sort(key=lambda o:o['r'])
    if clothes:   # LD-CRAFT-CLOTHES-1: the two nearest EMPTY squares under 25 m get a dead soldier, so nothing tall goes away; the full square at 25 to 45 m nearest to the pilot the parachute
        lo=[o for o in A if o['up']<=25 and o['r']<300]; lo.sort(key=lambda o:(o['full'],o['r'])); [o.update(kind='soldier',cloth=1,full=True) for o in lo[:2]]
        mid=[o for o in A if o['full'] and not o['kind'] and 25<o['up']<=45]; mid.sort(key=lambda o:np.hypot(o['x']-fixed[0][0],o['z']-fixed[0][1])); [o.update(kind='chute',cloth=3) for o in mid[:1]]
    D=[o for o in A if o['full'] and o['man'] and not o['kind']]; [o.update(kind=DECK[(i+L.s)%len(DECK)]) for i,o in enumerate(D)]
    for o in A:
        if o['full'] and not o['kind']: o['kind']='reeds' if o['w']<25 and o['u']<.5 else 'rock' if o['u']>1-stones else 'burnt'
    L.squares=A; return [(o['x'],o['z'],o['kind']) for o in A if o['full']]
def fixed(s): J=json.load(open(f'{_b[2]}/ws{s}.json'))[0]; return [(*J['pilot']['xz'],'mast'),(*J['soonest_from_pilot']['xz'],'wreck')],[(*J['pilot']['xz'],'mast'),(*J['today']['xz'],'wreck')]
def wander(L,T,start,goal,n=300,up=False,most=20.):   # a curious man leaves the pilot: he walks to any unvisited thing he notices, one minute there; with nothing in sight he goes on straight, or uphill. Minutes until he notices the wreck
    rng=np.random.default_rng(L.s*31+up); O=[]; P=np.array([q[:2] for q in T]).reshape(-1,2); H=[K[q[2]][0] for q in T]
    def step(p,b):   # 10 m on; turns when open water or a wall lies ahead
        for k in range(12):
            a=np.radians(b); r=np.arange(1,11.); x,z=p[0]+np.sin(a)*r,p[1]+np.cos(a)*r
            if abs(x).max()<985 and abs(z).max()<985:
                h=L.at(np.r_[p[0],x],np.r_[p[1],z]); j,i=np.round(z).astype(int)+1000,np.round(x).astype(int)+1000
                if not L.opn[j,i].any() and np.degrees(np.arctan(np.abs(np.diff(h)).max()))<=42: return (x[-1],z[-1]),b,10*(1+(np.degrees(np.arctan(abs(h[-1]-h[0])/10))/20)**2)/1.7/60
            b+=rng.choice([-1,1])*rng.uniform(25,70)
        return p,b+180,.05
    for _ in range(n):
        L.face=rng.uniform(0,np.pi); p=tuple(start); b=rng.uniform(0,360); t=0.; been=np.zeros(len(T),bool); aim=None; got=None; k=0
        while t<most:
            if k%2==0:
                if L.shows([p[0]],[p[1]],goal,'wreck')[0]: got=t; break
                if aim is None and len(T):
                    D=np.hypot(P[:,0]-p[0],P[:,1]-p[1]); c=[i for i in np.flatnonzero((D<450)&~been) if L.sees([p[0]],[p[1]],T[i][:2],H[i])[0]]
                    if c: aim=int(rng.choice(c)); turns=0
            k+=1
            if aim is not None:
                q=T[aim]; d=np.hypot(q[0]-p[0],q[1]-p[1]); turns+=1
                if d<12 or turns>60: been[aim]=True; aim=None; t+=1.; b=rng.uniform(0,360) if d<12 else b; continue
                b=np.degrees(np.arctan2(q[0]-p[0],q[1]-p[1]))
            elif up and k%4==0:
                a=np.radians(np.arange(0,360,20)); g=L.at(np.clip(p[0]+np.sin(a)*40,-990,990),np.clip(p[1]+np.cos(a)*40,-990,990)); b=float(np.degrees(a[int(g.argmax())]))+rng.uniform(-25,25)
            p,b,u=step(p,b); t+=u
        O.append(got)
    L.face=None; g=[x for x in O if x is not None]; return dict(found=round(len(g)/n,2),in10=round(sum(x<=10 for x in g)/n,2),median_min=round(float(np.median(g)),1) if g else None)
def count(s):
    L=Land1(s); W,bad=lines(L); A,_=lines(L,all_=True); new,old=fixed(s); T=rule(L,new); q=new+T; f=lambda R:dict(zip(('share','empty_middle_min','empty_longest_min'),(round(float(v),2) for v in total(R)))); tr=[(x,z,'burnt') for x,z in np.loadtxt(f"{os.environ['FINE']}/g{s}_0.txt") if np.hypot(x,z)<900]; man=[x for x in q if K[x[2]][1]=='man']
    R=measure(L,W,q,180); r=dict(seed=s,walks_thrown_again=bad,walk_min=round(float(np.mean([w['t'][-1] for w in W])),1),things=[dict(at=x[:2],kind=x[2],up=round(float(L.at(*x[:2]))-L.h0)) for x in q],man_made=len(man)-2,nature=len(q)-len(man),
      today=f(measure(L,W,old,180)),rule=f(R),rule_every_direction=dict(lines=len(A),**f(measure(L,A,q,180))),rule_in_front_half=f(measure(L,W,q,90)),rule_on_screen_straight_ahead=f(measure(L,W,q,45.6)),man_made_only=f(measure(L,W,man,180)),without_burnt_trees=f(measure(L,W,[x for x in q if x[2]!='burnt'],180)),ordinary_dead_trees=f(measure(L,W,tr,180)))
    L.clear=.2; r['rule_if_he_looks_hard_20pc']=f(measure(L,W,q,180)); L.clear=CLEAR
    P,G=new[0][:2],new[1][:2]; r['wreck_from_pilot']={'rule':wander(L,T,P,G),'rule, uphill when nothing is in sight':wander(L,T,P,G,up=True),'nothing on the land':wander(L,[],P,G),'nothing, uphill':wander(L,[],P,G,up=True)}
    r['clothes']=[dict(at=[o['x'],o['z']],kind=o['kind'],cloth=o['cloth'],up=round(o['up'],1)) for o in L.squares if 'cloth' in o]; r['walks']=[dict(bearing=round(w['b']),share=round(x['share'],2),empty_min=round(x['empty'],1)) for w,x in zip(W,R)]; return r,L,W,R,q
def draw(r,L,W,R,q,out):
    import matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt; from matplotlib.colors import LightSource,to_rgb; from matplotlib.lines import Line2D; from matplotlib.patches import Patch
    plt.rcParams['font.family']='Segoe UI'; INK='#20242a'; SEE,NO='#1f5f8c','#b5483c'; B=[(-999,20,'#efefec'),(20,50,'#d7dde2'),(50,80,'#b9c5d0'),(80,9999,'#95a8ba')]; s=r['seed']
    E=np.array([(0,0)]+[x[:2] for x in q[:2]]); HW=max(700,np.abs(E).max()+120); d=L.d; g=HW/520; a=np.arange(-HW,HW,g); XX,ZZ=np.meshgrid(a,a); C=[(ZZ+1000)/2,(XX+1000)/2]; f=lambda F: map_coordinates(F.astype(float),C,order=1,mode='nearest'); h=f(d['H']); u=h-d['h0']; I=np.zeros(h.shape+(3,))
    for lo,hi,c in B: I[(u>=lo)&(u<hi)]=to_rgb(c)
    I*=(LightSource(315,40).hillshade(h,vert_exag=1.4,dx=g,dy=g)*.55+.55)[...,None]; I[f(d['sl'])>42]=(.36,.33,.31); I[f(d['W']>0)>.5]=to_rgb('#a9c9dc'); I[f(d['open'])>.5]=to_rgb('#3f6d8c')
    fig=plt.figure(figsize=(10.8,14.6),dpi=100,facecolor='white'); T=lambda y,t,**k: fig.text(.03,1-y/1460,t,va='center',color=INK,**k); T(38,f"Seed {s}: something in sight {round(100*r['rule']['share'])} % of the time",fontsize=26,weight='bold'); T(78,f"Today: {round(100*r['today']['share'])} %. New 8 km land, counted, not played. A map from numbers, not the game.",fontsize=16)
    ax=fig.add_axes([.03,.235,.94,.94*1080/1460]); ax.imshow(np.clip(I,0,1),extent=(-HW,HW,-HW,HW),origin='lower'); ax.set(xlim=(-HW,HW),ylim=(-HW,HW),xticks=[],yticks=[])
    o=sorted(range(len(W)),key=lambda k:R[k]['share']); pick=[]
    for want in(0,len(o)//2,len(o)-1):   # the emptiest, the middle one, the fullest; a neighbour in the order when two would lie on each other
        c=sorted(range(len(o)),key=lambda j:abs(j-want)); pick.append(next(o[j] for j in c if all(abs((W[o[j]]['b']-W[p]['b']+180)%360-180)>25 for p in pick)))
    for k in pick:
        w,x=W[k],R[k]; ax.plot(w['x'],w['z'],color='white',lw=11,zorder=4,solid_capstyle='round')
        for j in range(len(w['x'])-1): ax.plot(w['x'][j:j+2],w['z'][j:j+2],color=SEE if x['on'][j] else NO,lw=6,zorder=5,solid_capstyle='butt')
        e=np.array([w['x'][-1],w['z'][-1]])*1.075; e=np.clip(e,-HW*.93,HW*.93); ax.text(*e,f"{round(100*x['share'])} %",fontsize=18,weight='bold',color=INK,ha='center',va='center',bbox=dict(fc='white',ec=INK,pad=3),zorder=9)
    for x in q[2:]:
        big=K[x[2]][0]>=3.3; m=K[x[2]][1]=='man'
        if max(abs(x[0]),abs(x[1]))<HW: ax.plot(x[0],x[1],'D' if m else 'o',ms=(15 if m else 14) if big else 9,mfc='#e8c34a' if m else '#5d6b57',mec=INK if m else 'white',mew=1.6,zorder=6)
    for p,t,mk in(((0,0),'Crash','s'),(q[0][:2],'Pilot','^'),(q[1][:2],'Small wreck','P')): ax.plot(*p,mk,ms=22,mfc=INK,mec='white',mew=2.5,zorder=8); ax.annotate(t,p,(0,-19 if p[1]>-HW*.85 else 19),textcoords='offset points',ha='center',va='top' if p[1]>-HW*.85 else 'bottom',fontsize=17,weight='bold',color=INK,bbox=dict(fc='white',ec=INK,pad=3),zorder=9)
    ax.plot([HW*.93-200,HW*.93],[-HW*.95]*2,color='white',lw=10); ax.plot([HW*.93-200,HW*.93],[-HW*.95]*2,color=INK,lw=5); ax.text(HW*.93-100,-HW*.90,'200 m',ha='center',fontsize=16,weight='bold',bbox=dict(fc='white',ec='none',pad=2))
    M=lambda mk,c,e,z,l: Line2D([],[],marker=mk,ls='',ms=z,mfc=c,mec=e,mew=1.6,label=l)
    fig.legend(handles=[Line2D([],[],color=SEE,lw=6,label='Something in sight'),Line2D([],[],color=NO,lw=6,label='Nothing in sight'),Patch(fc='#5c544f',label='Rock over 42°'),M('D','#e8c34a',INK,15,'Man-made, big'),M('D','#e8c34a',INK,9,'Man-made, small'),Patch(fc='#a9c9dc',label='Ice'),M('o','#5d6b57','white',15,'Burnt tree'),M('o','#5d6b57','white',9,'Reeds at the ice'),Patch(fc='#3f6d8c',label='Open water')],loc='lower center',ncol=3,fontsize=16,frameon=False,bbox_to_anchor=(.5,.118)); fig.text(.03,.095,'The three walks are the emptiest, a middle one and the fullest of 20 straight lines of 600 m.',fontsize=15.5,color=INK); fig.text(.03,.068,f"The longest empty stretch of the 20 is {r['rule']['empty_longest_min']:.1f} minutes. A middle walk has one of {r['rule']['empty_middle_min']:.1f} minutes.",fontsize=15.5,color=INK); fig.text(.03,.041,'"In sight" counts all round him, in day fog. Ordinary dead trees do not count.',fontsize=15.5,color=INK)
    fig.savefig(out,facecolor='white'); plt.close(fig)
if __name__=='__main__' and _b[3]=='final':   # ... final <outdir> <seeds>
    for s in map(int,_b[5:]): r,L,W,R,q=count(s); json.dump(r,open(f'{_b[4]}/beat_seed{s}.json','w'),separators=(',',':'),default=lambda x:x.item()); draw(r,L,W,R,q,f'{_b[4]}/beat_seed{s}.png'); print(json.dumps({k:v for k,v in r.items() if k not in('things','walks')},default=lambda x:x.item()),flush=True)
if __name__=='__main__' and _b[3]=='check':   # ... check <out.json> <seed>: what each part of the rule does to the share, and to finding the wreck
    s=int(_b[5]); L=Land1(s); W,_=lines(L); new,old=fixed(s); f=lambda q:round(total(measure(L,W,q,180))[0],3); T=rule(L,new); r=dict(seed=s,today=f(old),rule=f(new+T),longest_empty_min=round(total(measure(L,W,new+T,180))[2],1),things=len(T),man_made=sum(K[x[2]][1]=='man' for x in T),kinds={k:sum(x[2]==k for x in T) for k in K if any(x[2]==k for x in T)})
    r['cloth_places']=[dict(at=[o['x'],o['z']],kind=o['kind'],up=round(o['up'],1)) for o in L.squares if 'cloth' in o]
    r['rule_without_the_clothes']=f(new+rule(L,new,clothes=False)); r['one_try_per_square']=f(new+rule(L,new,tries=1)); r['one_square_in_seven_empty']=f(new+rule(L,new,p=.85)); r['four_in_ten_nature_things_are_rocks_with_stones']=f(new+rule(L,new,stones=.4)); T4=rule(L,new,stones=.4); r['same_but_he_ignores_the_rocks']=f(new+[x for x in T4 if x[2]!='rock'])
    if s<=6:
        P,G=new[0][:2],new[1][:2]; near=[x for x in rule(L,new,p=1.) if np.hypot(x[0]-G[0],x[1]-G[1])<270]; TORN=['slice','fin','nose','wing']; D_=[x for x in T if np.hypot(x[0]-G[0],x[1]-G[1])>=270]+[(x[0],x[1],TORN[i%4]) for i,x in enumerate(sorted(near,key=lambda q:np.hypot(q[0]-G[0],q[1]-G[1])))]; w=r['wreck_found_in_20_min_from_the_pilot']={}
        for fn in(False,True): L.fin=fn; n='with its fin' if fn else 'hull only'; w[n]={'nothing on the land':wander(L,[],P,G),'rule':wander(L,T,P,G),'rule, uphill when nothing is in sight':wander(L,T,P,G,up=True),'torn pieces round the wreck':wander(L,D_,P,G)}
    json.dump(r,open(_b[4],'w'),default=lambda x:x.item()); print(json.dumps(r,default=lambda x:x.item()),flush=True)
