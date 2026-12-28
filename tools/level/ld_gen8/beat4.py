# LD-BEAT-PLACE-1 and LD-BEAT-4: only interesting things count (made by people, or one-off nature). Ordinary rocks and trees do not.
# python beat4.py place <folder with liveN_0.bin, 2000x2000 round the crash> <out.json> <seeds...>     the land the game has today
# FINE=<folder with gN_0.bin> python beat4.py count <out.json> <seed>   (also: kinds, show)              the new 8 km land
import sys,json,os,re,numpy as np
from scipy.ndimage import map_coordinates,distance_transform_edt as edt,maximum_filter
PX=1080/2/np.tan(np.radians(35)); EYE=1.7; R=1000
# id: what it could be, made by, metres high, tall or lit. The ids are the fact; the names are candidates, no design
KIND={'K01':('hull slice, standing','man',4.,0),'K02':('wing piece','man',2.3,0),'K03':('parachute in a tree, crate under it','man',5.,0),'K04':('old camp','man',1.9,0),'K05':('dead soldier with a flag pole','man',2.2,0),'K06':('engine in its own hole','man',3.4,0),'K07':('broken walker, frozen','man',3.5,0),'K08':('stone cairn with a rag','man',2.,0),
 'K09':('radio mast with a lamp','man',14.,1),'K10':('tail fin with a burning flare','man',12.,1),
 'K11':('strange rock form, leaning','nature',5.,0),'K12':('rock arch','nature',5.,0),'K13':('cave mouth','nature',3.,0),'K14':('ring of standing stones by nature','nature',2.5,0),'K15':('ice spikes','nature',3.,0),'K16':('huge skeleton','nature',3.,0),'K17':('warm spring with steam','nature',2.5,0),'K18':('giant fallen tree','nature',3.,0),
 'K19':('single giant tree','nature',25.,1),'K20':('frozen waterfall or tall ice pillar','nature',14.,1)}
IDS=list(KIND); TALL=[k for k in IDS if KIND[k][3]]; COL={}; FAR=150.   # guess: a tall or lit thing shows from 150 m
def fogp(x,h): v=np.interp(x,[0,30,90,135,180],[0,.1,.5,.9,.98]); k=np.clip(1-(h+10)/110,0,1); v=v*(.35+.65*k*k*(3-2*k)); return 1-(1-v)*(1-np.clip((x-180)/640,0,1))   # trip1.fog for arrays
class Land:
    def __init__(L,f,n):
        h,w,i=np.fromfile(f,'<f4').reshape(3,n,n).astype(float); wet=w>h; L.h=np.where(wet,w,h); L.opn=wet&(i<.05); L.wet=wet; L.h0=float(L.h[R,R]); L.dw=edt(~wet); gz,gx=np.gradient(L.h); L.rough=maximum_filter(np.degrees(np.arctan(np.hypot(gx,gz))),17)
        g=np.arange(n)-R; X,Z=np.meshgrid(g,g); D=np.hypot(X,Z)<=R-20; L.km2=float((D&~wet).sum())/1e6; L.wet_share=float((D&wet).sum()/D.sum())
    def at(L,x,z): x,z=np.broadcast_arrays(np.asarray(x,float),np.asarray(z,float)); r=map_coordinates(L.h,[np.atleast_1d(z)+R,np.atleast_1d(x)+R],order=1,mode='nearest'); return r if x.ndim else r[0]
def sight(L,X,Z,T,far=FAR):   # eyes x things: noticed. 15 lines tall and 40 % of its darkness left in the day fog (a tall or lit thing: any distance up to `far`), and its upper half in free sight on the bare ground
    V=np.zeros((len(T),len(X)),bool); ye=L.at(X,Z)+EYE
    if not T: return V
    P=np.array([t[:2] for t in T],float); H=np.array([t[2] for t in T],float); lit=np.array([bool(t[3]) for t in T]); g=L.at(P[:,0],P[:,1])
    for j in range(len(T)):
        D=np.hypot(X-P[j,0],Z-P[j,1]); ok=(H[j]*PX/np.maximum(D,1)>=15)&(1-fogp(D,g[j]-L.h0)>=.4)
        if lit[j]: ok|=D<=far
        k=np.flatnonzero(ok)
        if not len(k): continue
        n=max(4,int(D[k].max()/2)); u=np.arange(1,n)/n; a,b=ye[k][:,None],g[j]+H[j]*.5; x=X[k][:,None]+(P[j,0]-X[k])[:,None]*u; z=Z[k][:,None]+(P[j,1]-Z[k])[:,None]*u; V[j,k]=(L.at(x,z)<=a+(b-a)*u+.05).all(1)
    return V
def path(L,x0,z0,b,length,edge=R-15):   # one straight walk; None when it meets open water, more than 15 m of rock over 42 degrees, or the end of the land I have
    r=np.arange(0,length+1,1.); x,z=x0+np.sin(np.radians(b))*r,z0+np.cos(np.radians(b))*r
    if max(abs(x).max(),abs(z).max())>edge: return None
    j,i=np.round(z).astype(int)+R,np.round(x).astype(int)+R; h=L.at(x,z)
    if L.opn[j,i].any() or (np.degrees(np.arctan(np.abs(np.diff(h))))>42).sum()>15: return None
    sm=np.abs(np.convolve(np.diff(h),np.ones(5)/5,'same')); sec=(1+(np.degrees(np.arctan(sm))/20)**2)/1.7; return dict(b=float(b),x=x[::5],z=z[::5],t=np.r_[0,np.cumsum(sec)][::5]/60)
def lines(L,s,n=20,length=600):   # the same 20 walks from the crash as LD-BEAT-3
    O=[]
    for b in np.random.default_rng(1000*s).uniform(0,360,400):
        w=path(L,0,0,b,length); O+=[w] if w else []
        if len(O)==n: break
    return O
def long_lines(L,s,n=60,length=1000):   # about ten minutes, from anywhere to anywhere
    rng=np.random.default_rng(1000*s+5); O=[]
    for _ in range(6000):
        a,q=rng.uniform(0,2*np.pi),850*np.sqrt(rng.random()); b=rng.uniform(0,360); x,z=np.sin(a)*q,np.cos(a)*q; w=path(L,x,z,b,length) if np.hypot(x+np.sin(np.radians(b))*length,z+np.cos(np.radians(b))*length)<=850 else None; O+=[w] if w else []   # stays 130 m inside the last things
        if len(O)==n: break
    return O
def look(L,W,T,half=180.,V=None):   # share of the time with an unvisited thing in sight (visited: he came within 12 m), the longest empty stretch, and what each walk saw
    n=len(W[0]['x']); X=np.concatenate([w['x'] for w in W]); Z=np.concatenate([w['z'] for w in W]); V=sight(L,X,Z,T) if V is None else V; O=[]
    P=np.array([t[:2] for t in T],float).reshape(-1,2)
    for k,w in enumerate(W):
        dx,dz=P[:,:1]-w['x'],P[:,1:]-w['z']; D=np.hypot(dx,dz); a=np.abs((np.degrees(np.arctan2(dx,dz))-w['b']+180)%360-180); v=V[:,k*n:(k+1)*n]&~np.logical_or.accumulate(D<12,axis=1)&(a<=half); on=v.any(0); dt=np.diff(w['t']); e=m=0.
        for q,u in zip(on[:-1],dt): e=0. if q else e+u; m=max(m,e)
        O.append(dict(on=on,sec=float(dt[on[:-1]].sum()),min=float(dt.sum()),empty=float(m),seen=np.flatnonzero(v.any(1))))
    return O
def total(O): return dict(share=sum(o['sec'] for o in O)/sum(o['min'] for o in O),empty_middle=float(np.median([o['empty'] for o in O])),empty_longest=max(o['empty'] for o in O))
def scatter(L,key,cell,p,keep=(),tries=12,west=-9e9,south=-9e9):   # one square of `cell` metres holds one thing or, with 1-p, nothing. Of 12 spots the one seen from most sides wins. keep: [(x,z,metres)] to stay clear of
    n=int(R//cell)+1; O=[]
    for cz in range(-n,n+1):
        for cx in range(-n,n+1):
            rng=np.random.default_rng([*key,cx+500,cz+500]); full=rng.random()<p
            if not full: continue
            q=np.array([((cx+.5+rng.uniform(-.38,.38))*cell,(cz+.5+rng.uniform(-.38,.38))*cell) for _ in range(tries)]); q=q[(np.hypot(*q.T)<=R-20)&(q[:,0]>west)&(q[:,1]>south)]
            q=np.array([o for o in q if L.rough[int(round(o[1]))+R,int(round(o[0]))+R]<=25 and L.dw[int(round(o[1]))+R,int(round(o[0]))+R]>=6 and all(np.hypot(o[0]-a,o[1]-b)>=c for a,b,c in keep)]).reshape(-1,2)
            if not len(q): continue
            a=np.radians(np.arange(0,360,30)); u=np.arange(1,12)/12; S=[]
            for o in q:
                ex=np.r_[o[0]+np.sin(a)*45,o[0]+np.sin(a)*85]; ez=np.r_[o[1]+np.cos(a)*45,o[1]+np.cos(a)*85]; e=L.at(ex,ez)+EYE; g=float(L.at(*o)); S.append((L.at(ex[:,None]+(o[0]-ex)[:,None]*u,ez[:,None]+(o[1]-ez)[:,None]*u)<=e[:,None]+(g+1.2-e)[:,None]*u).all(1).sum())
            O.append(tuple(np.round(q[int(np.argmax(S))],1)))
    return sorted(O,key=lambda o:np.hypot(*o))
def deal(P,key,ids=IDS,crash=True):   # from the crash outward: each thing gets the kind whose nearest twin is farthest away; kinds not used yet come first, in a shuffled order
    rng=np.random.default_rng([*key,3]); order=list(rng.permutation(ids)); K=[]; at={k:[] for k in ids}
    for p in P:
        d=[min([np.hypot(p[0]-q[0],p[1]-q[1]) for q in at[k]],default=1e9) for k in order]; k=order[int(np.argmax(d))]; at[k].append(p); K.append(str(k))
    return K
def things(P,K): return [(p[0],p[1],KIND[k][2],KIND[k][3]) for p,k in zip(P,K)]
def art():   # the placeholders Art built (ART-BEAT-PLACEHOLDERS-1): their real heights, and which four are tall and glow
    J=json.load(open('ArtSource/Props/BeatKinds/v01/kinds.json',encoding='utf8')); 
    for k,v in J.items(): KIND[k]=(v['shape'],'man' if v['made_by']=='people' else 'nature',float(v['height_m']),int(v['emissive'])); COL[k]=v['colour']
def spawn(f): return [float(v) for v in re.search(r'spawn (\S+) (\S+)',open(f).read()).groups()]   # metres from the wake field's zero to the land's west and south edge
if __name__=='__main__' and sys.argv[1] in('place','draw'): art()
if __name__=='__main__' and sys.argv[1]=='place':
    F,out=sys.argv[2:4]; PF=.8; old={w['seed']:w for w in json.load(open('reports/level/ld-crash-place-1/crash_places_game_40.json'))['worlds']}; txt={int(l.split()[0]):list(map(float,l.split())) for l in open('reports/level/ld-sleeper-game-2/first_sleepers_game_40.txt') if l[:1].isdigit()}
    WL=[]
    for s in map(int,sys.argv[4:]):
        L=Land(f'{F}/live{s}_0.bin',2*R); t=txt[s]; keep=[(0,0,80.)]+[(t[3+6*i],t[4+6*i],70.) for i in range((len(t)-3)//6)]; w=old[s]; c=w['crash_scene_xz']; keep+=[(c[0]-8,c[1]+130,80.)]+[(p['scene_xz'][0]-8,p['scene_xz'][1]+130,70.) for p in w['proof_places']]
        W=lines(L,s); M=long_lines(L,s); e_=[60-spawn(f'{F}/log{s}.txt')[0]-8,60-spawn(f'{F}/log{s}.txt')[1]+130]; best=None   # many tries: the arrangement where both kinds of walk come nearest to 65 %
        for CELL in range(100,156,5):
            for v in range(8):
                P=scatter(L,(s,44,v),CELL,PF,keep,west=e_[0],south=e_[1]); K=deal(P,(s,44,v)); T=things(P,K); q=[total(look(L,w,T))['share'] for w in (W,M)]; e=max(abs(x-.65) for x in q)
                if best is None or e<best[0]: best=(e,CELL,v,P,K,T)
        _,CELL,v,P,K,T=best; V=look(L,W,T); a=total(V); f=total(look(L,W,T,90.)); N=look(L,M,T); D=np.array([[np.hypot(p[0]-q[0],p[1]-q[1]) if i!=j and K[i]==K[j] else 9e9 for j,q in enumerate(P)] for i,p in enumerate(P)]).min(1); rep=[len(set(K[i] for i in o['seen']))<len(o['seen']) for o in N]
        WL.append(dict(seed=s,square_m=CELL,try_no=v,crash_scene_xz=[8,-130],count=len(P),per_km2_dry_land=round(len(P)/L.km2,1),in_sight=round(a['share'],3),in_sight_front_half=round(f['share'],3),in_sight_long_walks=round(total(N)['share'],3),walk_shares=[round(o['sec']/o['min'],2) for o in V],longest_empty_min=round(a['empty_longest'],1),middle_empty_min=round(a['empty_middle'],1),nearest_same_kind_m=[round(float(D.min())),round(float(np.median(D)))],long_walks_with_a_repeat=f'{sum(rep)} of {len(rep)}',
          places=[dict(place=i+1,kind=k,big=KIND[k][2]>=3,tall_or_lit=bool(KIND[k][3]),from_crash_xz=[float(p[0]),float(p[1])],scene_xz=[round(float(p[0])+8,1),round(float(p[1])-130,1)],ground_m=round(float(L.at(*p)),1),slope8=round(float(L.rough[int(round(p[1]))+R,int(round(p[0]))+R]))) for i,(p,k) in enumerate(zip(P,K))])); print({k:v for k,v in WL[-1].items() if k!='places'},'kinds',{k:K.count(k) for k in IDS},flush=True)
    json.dump(dict(land="The land the game's crash world runs on 24 Dec 2026. NOT the 8 km land.",units='metres; x east, z north; scene_xz = from_crash_xz + crash_scene_xz',what='LD-BEAT-PLACE-1: placeholders. One shape and one colour per kind. Only things that count in the beat',kinds={k:dict(art_shape=v[0],made_by='people' if v[1]=='man' else 'nature',height_m=v[2],big=v[2]>=3,tall_or_lit=bool(v[3])) for k,v in KIND.items()},worlds=WL),open(out,'w'),separators=(',',':'))
def picture(L,W,V,P,K,title,sub,notes,out,marks,size=1000):
    import matplotlib; matplotlib.use('Agg'); import matplotlib.pyplot as plt; from matplotlib.colors import LightSource,to_rgb; from matplotlib.lines import Line2D; from matplotlib.patches import Patch
    plt.rcParams['font.family']='Segoe UI'; INK='#20242a'; SEE,NO='#1f5f8c','#b5483c'; h=L.h[::2,::2]; I=np.full(h.shape+(3,),to_rgb('#e4e6e6'))*(LightSource(315,40).hillshade(h,vert_exag=1.4,dx=2,dy=2)*.55+.55)[...,None]; I[L.wet[::2,::2]]=to_rgb('#a9c9dc'); I[L.opn[::2,::2]]=to_rgb('#3f6d8c')
    fig=plt.figure(figsize=(10.8,15.4),dpi=100,facecolor='white'); f=lambda y,t,**k: fig.text(.03,1-y/1540,t,va='center',color=INK,**k); f(38,title,fontsize=26,weight='bold'); f(80,sub,fontsize=16.5)
    ax=fig.add_axes([.03,.27,.94,.94*1080/1540]); ax.imshow(np.clip(I,0,1),extent=(-R,R,-R,R),origin='lower'); ax.set(xlim=(-size,size),ylim=(-size,size),xticks=[],yticks=[])
    for w,v in zip(W,V):
        c=np.array([w['x'],w['z']]).T; ax.plot(*c.T,color='white',lw=5,zorder=3)
        for q,col in((v['on'],SEE),(~v['on'],NO)): y=np.where(q,c[:,1],np.nan); ax.plot(c[:,0],y,color=col,lw=2.6,zorder=4)
    for p,k in zip(P,K): t=KIND[k][3]; m=KIND[k][1]=='man'; ax.plot(p[0],p[1],'*' if t else 'D' if m else 'o',ms=38 if t else 24,mfc=COL.get(k,'#e8c34a' if m else '#5d6b57'),mec=INK,mew=1.4,zorder=6); ax.text(p[0],p[1]-(3 if t else 0),str(int(k[1:])),fontsize=12.5,weight='bold',color=INK if np.dot(to_rgb(COL.get(k,'#e8c34a' if m else '#5d6b57')),(.3,.59,.11))>.42 else 'white',ha='center',va='center',zorder=7)
    for p,t in marks: ax.plot(*p,'s',ms=17,mfc=INK,mec='white',mew=2,zorder=8); ax.annotate(t,p,(0,-15),textcoords='offset points',ha='center',va='top',fontsize=15,weight='bold',color=INK,bbox=dict(fc='white',ec=INK,pad=2),zorder=9)
    ax.plot([size*.93-200,size*.93],[-size*.95]*2,color='white',lw=10); ax.plot([size*.93-200,size*.93],[-size*.95]*2,color=INK,lw=5); ax.text(size*.93-100,-size*.91,'200 m',ha='center',fontsize=15,weight='bold',bbox=dict(fc='white',ec='none',pad=2))
    M=lambda mk,c,z,l: Line2D([],[],marker=mk,ls='',ms=z,mfc=c,mec=INK,label=l)
    fig.legend(handles=[M('D','#e8c34a' if not COL else 'white',15,'Made by people'),M('o','#5d6b57' if not COL else 'white',15,'One-off nature'),M('*','white',22,'Lit (star)'),Line2D([],[],color=SEE,lw=5,label='Something in sight'),Line2D([],[],color=NO,lw=5,label='Nothing in sight'),Patch(fc='#a9c9dc',label='Ice')],loc='lower center',ncol=3,fontsize=16,frameon=False,bbox_to_anchor=(.5,.185))
    for i,t in enumerate(notes): fig.text(.03,.165-.024*i,t,fontsize=16,color=INK)
    fig.savefig(out,facecolor='white'); plt.close(fig)
if __name__=='__main__' and sys.argv[1]=='draw':   # draw <folder with liveN_0.bin> <beat_places.json> <outdir>
    for w in json.load(open(sys.argv[3]))['worlds']:
        s=w['seed']; L=Land(f'{sys.argv[2]}/live{s}_0.bin',2*R); P=[p['from_crash_xz'] for p in w['places']]; K=[p['kind'] for p in w['places']]; W=lines(L,s); V=look(L,W,things(P,K)); t=[l.split() for l in open('reports/level/ld-sleeper-game-2/first_sleepers_game_40.txt') if l.startswith(f'{s} ')][0]; assert abs(total(V)['share']-w['in_sight'])<.001
        picture(L,W,V,P,K,f"Seed {s}: {w['count']} placeholders, {round(100*w['in_sight'])} % in sight",'The land the game has today, 2 km across. Counted, not played. Not the game.',[f"Each number is a kind: K01 to K20. The same number is the same colour and shape.",f"The lines are 20 straight walks of 600 m. The longest empty stretch is {w['longest_empty_min']:.1f} minutes.",f"Ordinary rocks and trees do not count. Two things of one kind lie {w['nearest_same_kind_m'][0]} m apart or more.",'"In sight" counts all round him, in day fog.'],f'{sys.argv[4]}/places_seed{s}.png',[((0,0),'Crash')]+[((float(t[3+6*i]),float(t[4+6*i])),'Sleeper') for i in range((len(t)-3)//6)])
def rows(L,W,M,s,share_tall,cells,n=8):   # LD-BEAT-4: how much is in sight against how many things, 8 arrangements each. Every ordinary thing 3 m high; share_tall of them 14 m and seen from FAR
    O=[]
    for c in cells:
        for v in range(n):
            P=scatter(L,(s,60,v),c,.8); u=np.random.default_rng([s,61,v,int(c)]).permutation(len(P)); k=round(len(P)*share_tall); T=[(p[0],p[1],14. if u[i]<k else 3.,int(u[i]<k)) for i,p in enumerate(P)]; r=dict(cell=c,d=len(P)/L.km2,n=len(P))
            for nm,w in(('crash',W),('far',M)):
                X=np.concatenate([q['x'] for q in w]); Z=np.concatenate([q['z'] for q in w]); V=sight(L,X,Z,T)
                for h,a in((180.,'all'),(90.,'front')): t=total(look(L,w,T,h,V)); r[nm+'_'+a]=t['share']; r[nm+'_'+a+'_empty']=t['empty_longest']; r[nm+'_'+a+'_mid']=t['empty_middle']
            O.append(r)
    return O
if __name__=='__main__' and sys.argv[1]=='count':   # count <out.json> <seed>
    s=int(sys.argv[3]); L=Land(f"{os.environ['FINE']}/g{s}_0.bin",2*R+1); W=lines(L,s); M=long_lines(L,s); C=[70,80,90,100,110,120,130,140,155,170,190]; D=dict(seed=s,dry_km2=L.km2,wet_share=L.wet_share,walk_min=float(np.mean([w['t'][-1] for w in W])),long_walk_min=float(np.mean([w['t'][-1] for w in M])),rows={f'{q:.2f}@{f:.0f}':rows(L,W,M,s,q,C) for q,f in((0,150),(.2,150),(1/3,150))})
    FAR0=FAR
    _s=sight; sight=lambda L,X,Z,T,far=200.: _s(L,X,Z,T,far); D['rows'].update({f'{q:.2f}@200':rows(L,W,M,s,q,C) for q in(.2,1/3)}); json.dump(D,open(sys.argv[2],'w'),default=float); print(s,'done',L.km2,L.wet_share,D['walk_min'],D['long_walk_min'])
if __name__=='__main__' and sys.argv[1]=='kinds':   # kinds <out.json> <seed> <cell of 60> <65> <70 %>: how many things he sees in a walk of 680 m, about ten minutes, and how often he sees one kind twice, dealt with care or by chance
    s=int(sys.argv[3]); L=Land(f"{os.environ['FINE']}/g{s}_0.bin",2*R+1); M=long_lines(L,s,60,680); D=[]
    for c in map(float,sys.argv[4:]):
        seen=[]; A=[]
        for v in range(8):
            P=scatter(L,(s,60,v),c,.8); u=np.random.default_rng([s,61,v,int(c)]).permutation(len(P)); k=round(len(P)*.2); T=[(p[0],p[1],14. if u[i]<k else 3.,int(u[i]<k)) for i,p in enumerate(P)]; O=look(L,M,T); seen+=[len(o['seen']) for o in O]; A.append((P,O))
        r=dict(cell=c,seen_middle=float(np.median(seen)),seen_9_of_10=float(np.percentile(seen,90)),seen_most=max(seen),dealt={},chance={})
        for n in(4,6,8,10,12,14,16,18,20,24,28,32,40):
            ids=[str(i) for i in range(n)]; a=[]; b=[]; g=[]
            for v,(P,O) in enumerate(A):
                K=deal(P,(s,62,v),ids); C=[ids[i] for i in np.random.default_rng([s,63,v]).integers(0,n,len(P))]; t=lambda Q:[len({Q[i] for i in o['seen']})<len(o['seen']) for o in O]; a+=t(K); b+=t(C); q=np.array(P); d=np.hypot(*(q[:,None]-q[None]).transpose(2,0,1)); K=np.array(K); d[(K[:,None]!=K[None])|np.eye(len(K),dtype=bool)]=9e9; g+=[x for x in d.min(1) if x<9e8]
            r['dealt'][n]=round(float(np.mean(a)),3); r['chance'][n]=round(float(np.mean(b)),3); r.setdefault('nearest_twin_m',{})[n]=round(float(np.median(g))) if g else None
        D.append(r)
    json.dump(dict(seed=s,walk_min=float(np.mean([w['t'][-1] for w in M])),rows=D),open(sys.argv[2],'w')); print(s,D,flush=True)
if __name__=='__main__' and sys.argv[1]=='show':   # show <out.png> <seed> <cell>: of 8 arrangements the one nearest to their average, 1 in 5 tall or lit
    s=int(sys.argv[3]); L=Land(f"{os.environ['FINE']}/g{s}_0.bin",2*R+1); M=long_lines(L,s); A=[]
    for v in range(8):
        P=scatter(L,(s,60,v),float(sys.argv[4]),.8); K=deal(P,(s,62,v)); T=[(p[0],p[1],14. if KIND[k][3] else 3.,KIND[k][3]) for p,k in zip(P,K)]; O=look(L,M,T); A.append((total(O),P,K,O))
    m=np.mean([a[0]['share'] for a in A]); t,P,K,O=min(A,key=lambda a:abs(a[0]['share']-m)); one=np.array([o['sec']/o['min'] for o in O]); far=sorted(range(len(M)),key=lambda i:O[i]['empty'])[-1]; pick=list(range(16))+([far] if far>15 else [])
    print(s,len(P),round(len(P)/L.km2,1),t,'average',m,'single walks',one.min(),one.max(),np.median(one),'tall',sum(KIND[k][3] for k in K),'spread of 8',[round(a[0]['share'],2) for a in A],'gentle share',float((L.rough<=25).mean()))
    picture(L,[M[i] for i in pick],[O[i] for i in pick],P,K,f"Seed {s}: {len(P)} interesting things, {round(100*t['share'])} % in sight",'The 8 km land, the 2 km round the crash. Counted, not played. Not the game.',[f"{len(P)/L.km2:.0f} things on each square km. 1 in 5 must be lit (stars). Tall alone does not show in the fog.",f"Lines: {len(pick)} of 60 straight walks of 1 km. The longest empty stretch is {t['empty_longest']:.0f} minutes.","Each number is one of 20 kinds. The names are in the text. Ordinary rocks and trees do not count.",'"In sight" counts all round him, in day fog. In front of him only, it is less.'],sys.argv[2],[((0,0),'Crash')])
