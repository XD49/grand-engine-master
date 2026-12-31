# OUTCROPS-1: rock that stands out of the dead forest, from the game's own river net; and what lies at its foot, by the office's fill rule. Uses forest_rule.py.
# python outcrops.py <folder with g_<seed>.bin> <out.json> <seeds...>
import sys,json; from forest_rule import *; from scipy.ndimage import find_objects,binary_dilation
FACE=42                       # degrees over one 10 m cell: more than half bare stone in the game, which draws rock from 36 and bare from 46
LONG=(30,150); HIGH=8         # m, corner to corner: longer is a cliff of the land, not an outcrop. HIGH: its top over its own foot, m
APART,FOOT=60,60              # two rocks nearer than this are one outcrop; its foot = walkable ground this near to the rock
SHARE,FLAT=2/3,12             # stand-in: so many deserve a find; degrees, as the office's rows for soldier and crate
WIND=315; SPACE=dict(machine=200,crate=150,soldier=90)   # his spacings, m, in the order they pick
def outcrops(f,F):   # each piece of joined steep ground of the right size in the forest is an outcrop
    t=f['H']+f['W']; C=f['C']; lab,n=label((f['sl']>=FACE)&f['L'],np.ones((3,3))); out=[]
    for k,w in enumerate(find_objects(lab),1):
        r=8; w=tuple(slice(max(a.start-r,0),a.stop+r) for a in w); m=lab[w]==k; z,x=np.nonzero(m); lon=float(np.hypot(np.ptp(z)+1,np.ptp(x)+1)*C); d=binary_dilation(m,np.ones((3,3))); hi=float(np.ptp(t[w][d]))
        if not(LONG[0]<=lon<=LONG[1] and hi>=HIGH and F[w][d].mean()>.5): continue
        o=dict(i=(float(z.mean()+w[0].start),float(x.mean()+w[1].start)),high=hi,long=lon,face=float(f['sl'][w][m].max()),cells=[(int(a+w[0].start),int(b+w[1].start)) for a,b in zip(z,x)])
        E=EDT(~m)*C; ft=(E<=FOOT)&F[w]&f['foot'][w]&(f['sl'][w]<=FLAT)&(f['W'][w]<=0)&(t[w]<=np.median(t[w][m]))&(f['river'][w]>=8)&(f['edge'][w]>0); o['foot']=[(int(p[0]+w[0].start),int(p[1]+w[1].start)) for p in np.argwhere(ft)]; out.append(o)
    out.sort(key=lambda o:-o['high']); keep=[]
    for o in out:   # the higher of two near ones keeps both
        c=np.array(o['cells']); near=[q for q in keep if np.hypot(*(np.array(q['cells'])[:,None]-c[None]).transpose(2,0,1)).min()*C<APART]
        if near: near[0]['cells']+=o['cells']; near[0]['foot']+=o['foot']
        else: keep.append(o)
    return keep
def h01(seed,i,k): return np.random.default_rng([seed,k,int(i[0]),int(i[1])]).random()
def fill(f,F,seed,k,apart,ok,near=()):   # the office's fill: cells of a quarter of the spacing, one spot and one rank each, lowest rank first
    C=f['C']; m=apart/4; rng=np.random.default_rng([seed,{'machine':1,'crate':2,'soldier':3}[k]]); n=int(f['n']*C/m); z=(np.arange(n)[:,None]+rng.random((n,n)))*m; x=(np.arange(n)[None]+rng.random((n,n)))*m; rk=rng.random((n,n)).ravel(); z,x=z.ravel(),x.ravel(); good=ok[np.minimum((z/C).astype(int),f['n']-1),np.minimum((x/C).astype(int),f['n']-1)]; P=list(near); out=[]; grid={}
    def add(p): grid.setdefault((int(p[0]//apart),int(p[1]//apart)),[]).append(p)
    for p in P: add(p)
    for j in np.argsort(rk):
        if not good[j]: continue
        p=(z[j],x[j]); a,b=int(p[0]//apart),int(p[1]//apart)
        if all((q[0]-p[0])**2+(q[1]-p[1])**2>=apart**2 for u in(-1,0,1) for v in(-1,0,1) for q in grid.get((a+u,b+v),())): add(p); out.append(p)
    return out
def finds(f,F,O,seed):   # which outcrops get a find and which one. The seed picks two in three of those with a foot. Each takes the rarest kind that its spacing still allows, at the nearest level ground under the rock, on the side away from the wind if there is a choice
    C=f['C']; t=f['H']+f['W']; have={k:[] for k in SPACE}; a=np.radians(WIND); w=np.array((np.cos(a),np.sin(a)))
    for o in O: o['kind']=None; o['why']='no level foot' if not o['foot'] else 'the seed says no' if h01(seed,o['i'],1)>=SHARE else ''
    for o in sorted(O,key=lambda o:h01(seed,o['i'],2)):
        if o['why']: continue
        i=o['i']; c=np.array(o['cells']); near=lambda p:np.hypot(c[:,0]-p[0],c[:,1]-p[1]).min()*C; m=min(map(near,o['foot'])); P=[p for p in o['foot'] if near(p)<=m+15]; s=lambda p:-np.dot((p[0]-i[0],p[1]-i[1]),w)*C; P.sort(key=s); at=P[-1]; o['at']=at; o['lee']=bool(s(at)>0); o['off']=float(near(at)); o['over']=float(max(t[p] for p in o['cells'])-t[at])
        for k,d in SPACE.items():
            if all(np.hypot(q[0]-at[0],q[1]-at[1])*C>=d for q in have[k]) and not(k=='machine' and h01(seed,i,3)>.34) and not(k=='crate' and h01(seed,i,4)>.6): break
        have[k].append(at); o['kind']=k
    return have
def one(p,s):
    f=facts(net(f'{p}/g_{s}.bin'),WIND); F,_=forest(f); st=start({**f,'foot':f['foot']&(f['up']<=15)},F); O=outcrops(f,F); have=finds(f,F,O,s); C=f['C']; A=np.array([o['i'] for o in O],float)*C; q=dict(seed=s,ha=round(F.sum()*C*C/1e4),n=len(O))
    if len(O)>1:
        D=np.hypot(*(A[:,None]-A[None]).transpose(2,0,1)); np.fill_diagonal(D,1e9); nn=D.min(1); q['next']=[round(float(v)) for v in(nn.min(),np.median(nn),nn.max())]
    M=np.ones(F.shape,bool)
    for o in O: M[tuple(np.array(o['cells']).T)]=0
    E=EDT(M)*C; q['way']=[round(float(v)) for v in(np.median(E[F]),E[F].max())]; q['start']=round(float(E[st['i']])); q['kinds']={k:len(v) for k,v in have.items()}; q['nofoot']=sum(o['why']=='no level foot' for o in O); q['high']=[round(float(v)) for v in np.percentile([o['high'] for o in O],(0,50,100))]; q['long']=[round(float(v)) for v in np.percentile([o['long'] for o in O],(0,50,100))]
    ok=F&f['foot']&(f['sl']<=FLAT)&(f['W']<=0)&(f['river']>=8); hit=set(); today={}
    for k,d in SPACE.items():   # what today's rows would lay near them by luck: every place, and two in three of them laid
        L=fill(f,F,s,k,d,ok); L=[v for v in L if h01(s,(int(v[0]),int(v[1])),9)<2/3]; today[k]=len(L)
        for j,o in enumerate(O):
            c=np.array(o['cells'])*C
            if any(np.hypot(v[0]-c[:,0],v[1]-c[:,1]).min()<=FOOT for v in L): hit.add(j)
    q['today']=today; q['luck']=len(hit); return f,F,st,O,q
if __name__=='__main__':
    R=[]
    for s in map(int,sys.argv[3:]):
        f,F,st,O,q=one(sys.argv[1],s); q['start_xz']=xz(f,st['i']); q['outcrops']=[dict(xz=xz(f,o['i']),**{k:(round(v,1) if isinstance(v,float) else v) for k,v in o.items() if k not in('i','foot','at','cells')},**({'find_xz':xz(f,o['at'])} if o.get('at') else {})) for o in O]; R.append(q); print({k:v for k,v in q.items() if k!='outcrops'},flush=True)
    json.dump(R,open(sys.argv[2],'w'),indent=1)
