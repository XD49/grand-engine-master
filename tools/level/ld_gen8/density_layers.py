# LD-DENSITY-1, second part: other landmarks beside the daughters. Every count and rule here is a stand-in for the director to judge. python density_layers.py <bio> <folder of density_place.py> <rail folder> <foundry folder> <out> <seed>
# No chance anywhere: each kind takes the ground that shows it best. The layers do not keep clear of each other, and nests and rebel bases are drawn to the daughters on purpose
import sys,json; _y=sys.argv; import density_count as Q; from density_count import *; from tier1_forms import face; from landform import shift,A16
SP='14 6 2 2'; CRIPPLED=400   # m, my guess: a crippled daughter sends her patrols half as far, a dead one sends none
NAT=(('fall',1),('fall',1),('fall',2),('gorge',1),('gorge',2),('rock',1),('rock',1),('cave',1),('cave',3),('vent',2)); NN=dict(fall='Frozen fall',gorge='Gorge',rock='Lone rock',cave='Cave mouth',vent='Hot vent')   # kind and tier. The land makes falls, gorges and lone rocks. Caves and vents it does not make: these are only good ground for one
def ringmean(H,c,r,f=np.mean): return f(np.stack([shift(H,int(round(r*np.cos(a)/c)),int(round(r*np.sin(a)/c))) for a in A16]),0)
def natural(d,k,F,maps=False):   # maps=True: only how well every spot shows each kind
    c=d['cell']; H=d['H']; L=d['L']; walk=(d['k']==1)&L; riv=L&(d['A']>=25e4); n=d['n']; zz,xx=np.indices(L.shape); home=np.hypot(zz-d['i'][0],xx-d['i'][1])*c; near=MX(walk.astype('u1'),7)>0; sl=d['sl'].reshape(L.shape); M={}
    low=MN(np.where(riv,H,1e9),7); M['fall']=np.where(riv&near,H-low,-1)   # m a river drops within 30 m
    o=np.full(L.shape,-99.,'f4')
    for a in np.arange(8)*np.pi/8: z,x=int(round(60*np.sin(a)/c)),int(round(60*np.cos(a)/c)); o=np.maximum(o,np.minimum(shift(H,x,z),shift(H,-x,-z))-H)
    w=uniform_filter(riv.astype('f4'),15); M['gorge']=np.where(riv&near,uniform_filter(np.where(riv,o,0),15)/np.maximum(w,1e-6),-1)   # m its walls stand over it on both sides 60 m away, over 150 m of river
    M['rock']=np.where(L&near&(H==MX(H,9)),H-ringmean(H,c,60,lambda v,ax:np.sort(v,0)[-3]),-1)   # m it stands over the ground 60 m round it in 14 of 16 directions
    M['cave']=np.where(walk,face(d,False)[0],-1); p=d['S']['peak']; pk=np.hypot(d['X'].reshape(L.shape)-p[0],d['Z'].reshape(L.shape)-p[1]); M['vent']=np.where(walk&(k==2)&(pk<=3000)&~riv&(d['icethick']<=.4),60-uniform_filter(sl.astype('f4'),21),-1); O=[]
    if maps: return M
    for kind,t in NAT:
        m=(M[kind]>0)&(k==t)&(home>=300)
        for q in O: m&=np.hypot(zz-q['at'][0],xx-q['at'][1])*c>=(2000 if q['kind']==kind else 800)
        if not m.any(): continue
        i=np.unravel_index(np.where(m,M[kind],-1).argmax(),L.shape); O.append(dict(layer='natural',kind=kind,at=[int(v) for v in i],size=round(float(M[kind][i]),1),tier=t))
    return O
def seen(d,e,m):   # % of 13 points of a daughter's yard and roofs, 10 m over the ground, that he sees
    a=np.arange(12)*np.pi/6; T_=np.concatenate([[m],np.stack([m[0]+7*np.sin(a),m[1]+7*np.cos(a)],-1)]).round().astype(int); return round(100*float(rays(d,(int(e[0]),int(e[1])),T_,10.).mean()))
def states(DD):   # the Lead's three rulings of 26 Dec, step by step as on SYS-LANDMARKS-1: 1. of each type the nearest to home runs (The Cut always, the others with rail). 2. every other one without rail is starved, so crippled. 3. from home outward: 6 dead, then struck by the rebels until 6 are crippled, then running. Tiers 3 and 4 always run
    for b in {q['kind'] for q in DD}: K=[q for q in DD if q['kind']==b]; p=min(K if b==17 else [q for q in K if q['rail']] or K,key=lambda q:q['walk']); p.update(state='running',why='picked')
    for q in DD:
        if 'state' not in q and not q['rail']: q.update(state='crippled',why='starved')
    left=sorted((q for q in DD if 'state' not in q and q['tier']<=2),key=lambda q:q['walk']); n=max(0,6-sum(q.get('state')=='crippled' for q in DD))
    for i,q in enumerate(left): q.update(dict(state='dead',why='dead') if i<6 else dict(state='crippled',why='struck') if i<6+n else dict(state='running',why='far'))
    for q in DD: q.setdefault('state','running'); q.setdefault('why','far')
def build(d,k,F,pk,rail,sites,mother):
    c=d['cell']; H=d['H']; up=d['up']; L=d['L']; walk=(d['k']==1)&L&(d['icethick']<=.4)&(d['A']<25e4); sl=uniform_filter(d['sl'].reshape(L.shape).astype('f4'),3); zz,xx=np.indices(L.shape); D=lambda a:np.hypot(zz-a[0],xx-a[1])*c; hol=ringmean(H,c,80)-H; edge=np.minimum(np.minimum(zz,xx),d['n']-1-np.maximum(zz,xx))>20; walk&=edge; seenb={}; DD=[]; mw=F.far(mother)
    for p in pk:
        n=seenb.get(p[0],0); seenb[p[0]]=n+1; g=tuple(F.cells[F.node(p[1:3])]); DD.append(dict(layer='daughter',kind=p[0],at=p[1:3],walk=float(d['t'][g]),mother=float(mw[g]),rail=rail[str(p[0]*100+n)]['climb'] is not None,fort=p[4],tier=p[0]//10))
    states(DD)
    near=np.min([D(q['at']) for q in DD],0); NE=[]; clear=lambda a:all(np.hypot(a[0]-q['at'][0],a[1]-q['at'][1])*c>=600 for q in NE)
    def nest(q,lo,hi,why,below=False):
        e=D(q['at']); m=walk&(sl<=20)&(e>=lo)&(e<=hi)
        if below: m&=up<up[tuple(q['at'])]-3
        if not m.any(): return
        i=np.unravel_index(np.where(m,hol,-1e9).argmax(),L.shape)
        if clear(i): NE.append(dict(layer='nest',kind=why,at=[int(v) for v in i],size=round(float(hol[i]),1),tier=int(k[i])))
    for q in sorted((q for q in DD if q['state']=='dead'),key=lambda q:q['walk']):
        if len(NE)<4: nest(q,170,280,'dead daughter')
    for q in sorted((q for q in DD if q['state']=='crippled'),key=lambda q:q['walk']):
        if len(NE)<7: nest(q,200,350,'slag tip',True)
    for q in [q for q in sites if q['code']==402]: nest(dict(at=q['at']),0,250,'fallen aircraft')
    RB=[]; C_o=[]
    for q in DD:   # the best lookout over every running daughter and every struck one
        if q['state']!='running' and q['why']!='struck': continue
        e=D(q['at']); m=walk&(sl<=32)&(e>=350)&(e<=600)&(up>=up[tuple(q['at'])]+20); a=np.argwhere(m&(zz%2==0)&(xx%2==0))
        if not len(a): continue
        a=a[np.argsort(-(up[tuple(a.T)]-.05*e[tuple(a.T)]))[:60]]; v=[(seen(d,i,q['at']),-float(e[tuple(i)]),tuple(int(x) for x in i)) for i in a]; b=max(v)
        if b[0]>=30: C_o.append((b[0],b[1],b[2],q))
    C_o.sort(key=lambda v:(v[0]-(v[1]+0)*-.05),reverse=True)
    for turn in('struck','running')*2:   # dealt in turns: over a struck one, over a running one
        for v in C_o:
            if (v[3]['why']=='struck')==(turn=='struck') and all(np.hypot(v[2][0]-r['at'][0],v[2][1]-r['at'][1])*c>=1200 for r in RB): RB.append(dict(layer='rebel',kind='over a daughter',over=turn,at=list(v[2]),size=v[0],away=round(-v[1]),tier=int(k[v[2]]))); break
    R=[]
    for q in rail.values():
        if q['line']: l=np.array(q['line'],float); f=np.r_[0,np.cumsum(np.hypot(*np.diff(l,axis=0).T))*c]; s=np.arange(0,f[-1],100.); R.append(np.stack([np.interp(s,f,l[:,0]),np.interp(s,f,l[:,1])],-1))
    R=np.unique(np.concatenate(R).round().astype(int),axis=0); near_r=EDT(~np.isin(np.arange(d['n']**2),R[:,0]*d['n']+R[:,1]).reshape(L.shape))*c; best=None
    for a in R[near[tuple(R.T)]>=1000]:
        s=np.s_[max(0,a[0]-30):a[0]+31,max(0,a[1]-30):a[1]+31]; m=walk[s]&(sl[s]<=32)&(near_r[s]>=120)&(near_r[s]<=300)&(up[s]>=up[tuple(a)]+20)
        if not m.any(): continue
        i=np.unravel_index(np.where(m,up[s],-1e9).argmax(),m.shape); i=(int(i[0]+s[0].start),int(i[1]+s[1].start)); T_=R[np.hypot(*(R-np.array(i)).T)*c<=800]; v=int(rays(d,i,T_,4.).sum()); 
        if (best is None or v>best[0]) and all(np.hypot(i[0]-r['at'][0],i[1]-r['at'][1])*c>=1200 for r in RB): best=(v,i)
    if best: RB.append(dict(layer='rebel',kind='over the rail',at=list(best[1]),size=best[0]*100,tier=int(k[best[1]])))
    m=walk&(sl<=15)&(k==2)&(near>=1000)&(near_r>=400); 
    for r in RB: m&=D(r['at'])>=1200
    if m.any(): i=np.unravel_index(np.where(m,uniform_filter(ringmean(H,c,150)-H,5),-1e9).argmax(),L.shape); RB.append(dict(layer='rebel',kind='hidden',at=[int(v) for v in i],size=round(float((ringmean(H,c,150)-H)[i])),tier=2))
    return DD,natural(d,k,F),NE,RB
def pairs(A,c):   # m between two landmarks, a daughter measured from her wall: half of 250 m, or of 109 for a fortress
    P=np.array([q['at'] for q in A],float); w=np.array([0 if q['layer']!='daughter' else 55 if q['fort'] else 125 for q in A]); D=np.maximum(0,np.hypot(P[:,None,0]-P[None,:,0],P[:,None,1]-P[None,:,1])*c-w[:,None]-w[None,:]); return [(round(float(D[i,j])),i,j) for i in range(len(A)) for j in range(i+1,len(A)) if D[i,j]<=500]
def tour(G,h,ok,n=8):   # from home to the nearest landmark, then always to the nearest one he has not seen: the minutes of each leg
    left=set(ok); o=[]; at=min(left,key=lambda i:h[i]); o.append(h[at]); left.discard(at)
    while left and len(o)<n: j=min(left,key=lambda i:G[at][i]); o.append(G[at][j]); at=j; left.discard(j)
    return [round(float(v)/SPEED/60,1) for v in o]
if __name__=='__main__':
    s=int(_y[6]); d=field('n',s); c=d['cell']; k=np.load(f'{_y[1]}/b{s}.npz')['k']; F=Foot(d); F.memo={}; pk=json.load(open(f'{_y[2]}/p{s}.json'))[SP]['pick']; fo=json.load(open(f'{_y[4]}/f{s}.json')); DD,NA,NE,RB=build(d,k,F,pk,json.load(open(f'{_y[3]}/r{s}.json')),fo['sites'],fo['gate']); A=DD+NA+NE+RB; W=routes(d); L=d['L']; zz,xx=np.indices(L.shape); P=np.array([q['at'] for q in A],float); rad=np.array([{'running':PATROL,'crippled':CRIPPLED,'dead':-1}[q['state']] for q in DD])
    U=np.zeros(L.shape,bool)
    for q,r in zip(DD,rad): U|=np.hypot(zz-q['at'][0],xx-q['at'][1])*c<=r
    o=dict(all=A,count={l:sum(q['layer']==l for q in A) for l in('daughter','natural','nest','rebel')},states={t:sum(q['state']==t for q in DD) for t in('running','crippled','dead')},state_tier={t:[sum(q['state']==t and q['tier']==u for q in DD) for u in(1,2,3,4)] for t in('running','crippled','dead')},pairs=pairs(A,c),circle=round(100*float((U&L).sum()/L.sum()),1),routes={}); D=np.hypot(P[:,None,0]-P[None,:,0],P[:,None,1]-P[None,:,1])*c+1e9*np.eye(len(P)); o['straight']=[round(float(v)) for v in D.min(1)]; o['in_circle']={l:sum(any(np.hypot(q['at'][0]-g['at'][0],q['at'][1]-g['at'][1])*c<=r for g,r in zip(DD,rad)) for q in A if q['layer']==l) for l in('natural','nest','rebel')}
    cl=[tuple(F.cells[F.node(q['at'])]) for q in A]; G=np.array([[f[c_] for c_ in cl] for f in (F.far(q['at']) for q in A)]); h=[float(d['t'][c_]) for c_ in cl]; n_=len(DD); g=G+1e9*np.eye(len(A)); o['near_all']=[round(float(v)/SPEED/60,1) for v in g.min(1)]; o['near_daughters']=[round(float(v)/SPEED/60,1) for v in g[:n_,:n_].min(1)]; o['tour_all']=tour(G,h,range(len(A))); o['tour_daughters']=tour(G,h,range(n_))
    for nm,(w,m) in W.items():
        E=np.hypot(w[:,None,0]-P[None,:,0],w[:,None,1]-P[None,:,1])*c; o['routes'][nm]=dict(daughters=entries(E[:,:len(DD)],m,400),all=entries(E,m,400),circles=entries(E[:,:len(DD)]*PATROL/np.where(rad>0,rad,1e-3),m,PATROL),min=round(float(m[-1]),1))
    json.dump(o,open(f'{_y[5]}/l{s}.json','w')); print(s,o['count'],o['states'],o['state_tier'],'300 m:',sum(v[0]<=300 for v in o['pairs']),'500 m:',len(o['pairs']),'circle',o['circle'],o['in_circle'],[(r['daughters']['n'],r['all']['n']) for r in o['routes'].values()],{q['kind']:q['size'] for q in NA})
