"""SYS-TOWER-1: which daughters carry a tower and where lone towers stand, by rule only (no chance).
Reads the Level Designer's lands and places, changes nothing. Run from tools/level/ld_gen8:
  python towers.py <folder with bio34 and sp9> <out> <seed>      one land
  python towers.py sum <out>                                     the table
Every number here is Systems' stand-in."""
import sys, json, glob, numpy as np
TOP=25.; BODY=1.0; SEE=150; HOME=900; OFFD=800; APART=1200; OPEN=.70; WIDE=400; BEHIND=1.0; LONE={1:4,2:3,3:2,4:1}; CARRY=8; FAN=60; NEAR=15; FOG=60; EYE=dict(running=1,crippled=.5,dead=0)
# m: the lookout's eye over the ground; a crouched to standing body; clear sight; lone tower to home, to a daughter, to each other; share of the ground in sight; how far round her the ground must lie open; km2 of land whose shortest way from home runs through; lone towers per tier; daughters with a tower; degrees the light reaches to each side of straight ahead; blind ground at the foot, ahead, if the lamp stands at the front edge; sight in fog; share of the sight by state

def shift(a,dy,dx,fill):
    o=np.full(a.shape,fill,a.dtype); n,m=a.shape
    o[max(0,-dy):n-max(0,dy),max(0,-dx):m-max(0,dx)]=a[max(0,dy):n-max(0,-dy),max(0,dx):m-max(0,-dx)]; return o

def openness(H,L,c,R):
    """for every cell: share of the disc of radius R round it that is land and in sight from TOP over it"""
    seen=np.zeros(H.shape,'f4'); tot=0.; r=int(R/c)
    for a in np.arange(48)*2*np.pi/48:
        run=np.full(H.shape,-1e9,'f4')
        for k in range(1,r+1):
            dy,dx=int(round(k*np.sin(a))),int(round(k*np.cos(a))); D=np.hypot(dy,dx)*c
            h=shift(H,dy,dx,1e6)-H-TOP; seen+=k*(((h+BODY)/D>=run)&shift(L,dy,dx,False)); tot+=k; run=np.maximum(run,h/D)
    return seen/tot

def traffic(d,walk):
    """km2 of ground he reaches from home by the shortest walk through each cell"""
    import cross; from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import dijkstra
    c=d['cell']; cross.C=c; ix,no,r,cc,w=cross.edges(walk,d['H']); D,P=dijkstra(coo_matrix((w,(r,cc)),shape=(len(ix),)*2).tocsr(),directed=False,indices=no[d['i']],return_predecessors=True)
    a=np.where(np.isfinite(D),c*c/1e6,0.); o=np.argsort(np.where(np.isfinite(D),D,-1))[::-1]
    for i in o:
        if P[i]>=0 and D[i]>0: a[P[i]]+=a[i]
    f=np.zeros(walk.size); f[ix]=a
    def path(p):   # the shortest walk from home to the nearest cell he can stand on, home first
        n=no.reshape(walk.shape); y,x=np.nonzero(walk&(n>=0)); k=np.hypot(y-p[0],x-p[1]); k[~np.isfinite(D[n[y,x]])]=1e9; j=k.argmin(); q=n[y[j],x[j]]; o=[]
        while q>=0: o.append(np.unravel_index(ix[q],walk.shape)); q=P[q]
        return np.array(o[::-1])
    return f.reshape(walk.shape),path

def hidden(a):
    """m of ground the block tower hides from its lamp, a degrees off straight ahead (+ = the stair side). Lamp 1.35 m over the low slab, 2.72 m behind its front edge, 5.5 m from its stair end and 1.5 m from the other. Gives Art's 51, 28 and 103"""
    a=np.radians(a); s=abs(np.sin(a)); return 25.35/1.35*min(2.72/max(np.cos(a),1e-6),(5.5 if a>0 else 1.5)/max(s,1e-6))

def inlight(c,t,face,P,built):
    """which points lie in the 120 degrees ahead and past the blind ground"""
    o=[]
    for p in P:
        v=(np.array(p)-t)*c; D=np.hypot(*v); a=np.degrees(np.arctan2(face[0]*v[1]-face[1]*v[0],face@v)); o.append(abs(a)<=FAN and D>=(hidden(a) if built else NEAR))
    return np.array(o)

def sees(H,c,t,P,R):
    """which points P (cells) the tower at t sees within R"""
    o=np.zeros(len(P),bool)
    for i,p in enumerate(P):
        D=np.hypot(*(np.array(p)-t))*c
        if D>R: continue
        q=np.linspace(0,1,max(3,int(D/5)))[1:-1,None]; w=(np.array(t)+(np.array(p)-t)*q).round().astype(int)
        e=H[tuple(t)]+TOP; b=H[tuple(np.array(p).round().astype(int))]+BODY; o[i]=(H[w[:,0],w[:,1]]<=e+(b-e)*q[:,0]+.3).all()
    return o

def one(T,out,s):
    from eight_sight import field
    d=field('n',s); c=d['cell']; H=d['H'].astype('f4'); L=d['L']; walk=(d['k']==1)&L; tier=np.load(f'{T}/bio34/b{s}.npz')['k']; J=json.load(open(f'{T}/sp9/s{s}.json'))
    DD=[q for q in J['after']['all'] if q['layer']=='daughter']; zz,xx=np.indices(L.shape); far=lambda p:np.hypot(zz-p[0],xx-p[1])*c; home=far(d['i']); O=openness(H,L,c,SEE); O4=openness(H,L,c,WIDE); F,path=traffic(d,walk)
    from scipy.ndimage import maximum_filter
    HER=[path(q['at']) for q in DD if q['state']=='running']; F2=np.zeros(L.shape)   # his walks to the running daughters, and how many run through each cell
    for w in HER: F2[w[:,0],w[:,1]]+=1
    k=int(100/c); yy,xk=np.mgrid[-k:k+1,-k:k+1]; way=maximum_filter(F,footprint=np.hypot(yy,xk)*c<=100)>=BEHIND; hers=maximum_filter(F2,footprint=np.hypot(yy,xk)*c<=100)>0   # a busy way, a walk to a running daughter, within 100 m
    ring=np.mean([shift(H,int(round(SEE/c*np.sin(a))),int(round(SEE/c*np.cos(a))),np.nan) for a in np.arange(16)*np.pi/8],0); up=np.nan_to_num(H-ring,nan=-1e3)
    near=[]
    for q in DD:   # her own tower: the best spot just inside her wall, 250 m square
        y,x=q['at']; m=(np.maximum(abs(zz-y),abs(xx-x))*c>=105)&(np.maximum(abs(zz-y),abs(xx-x))*c<=123)&L
        i=np.unravel_index(np.where(m,O4,-1).argmax(),L.shape); f=np.array([i[0]-y,i[1]-x],float); near.append(dict(face=(f/np.hypot(*f)).tolist(),at=[int(v) for v in i],mid=q['at'],open=float(O4[i]),tier=q['tier'],kind=q['kind'],state=q['state'],home=float(home[i]),ok=bool(m.any())))
    carry=sorted((q for q in near if q['ok']),key=lambda q:-q['open'])[:CARRY]
    def way_at(i,M):   # a lone tower looks at the busiest way within 100 m
        m=np.where(far(i)<=100,M,0); m[tuple(i)]=0; j=np.unravel_index(m.argmax(),m.shape); f=np.array([j[0]-i[0],j[1]-i[1]],float); return (f/max(np.hypot(*f),1e-9)).tolist()
    def alone(rule):
        base=walk&(O>=OPEN)&(home>=HOME)
        if rule=='way': base&=way
        if rule=='her': base&=hers
        for q in DD: base&=far(q['at'])>=OFFD
        lone=[]; room={}
        for t in LONE:      # the highest knoll first
            m=base&(tier==t); n=0; free=m.copy()
            for p in lone: m=m&(far(p['at'])>=APART); 
            while m.any():
                i=np.unravel_index(np.where(m,up,-1e9).argmax(),L.shape); n+=1; m&=far(i)>=APART
                if n<=LONE[t]:
                    j=min(DD,key=lambda q:np.hypot(q['at'][0]-i[0],q['at'][1]-i[1])); g=way_at(i,F2 if rule=='her' else F); lone.append(dict(face=g,at=[int(v) for v in i],tier=t,up=float(up[i]),open=float(O[i]),home=float(home[i]),state=j['state'],to=float(np.hypot(j['at'][0]-i[0],j['at'][1]-i[1])*c)))
            room[t]=n
        return lone,room
    lone,room=alone('way'); other,_=alone('knoll'); her,hroom=alone('her')
    al=carry+lone; A=np.array([q['at'] for q in al]); h=np.array([d['i']],float)
    hv=[bool(sees(H,c,a,h,1e9)[0]) for a in A]
    lit=np.zeros(L.shape,bool)
    for q in al:
        if EYE[q['state']]: lit|=far(q['at'])<=SEE*EYE[q['state']]
    D=np.hypot(A[:,None,0]-A[None,:,0],A[:,None,1]-A[None,:,1])*c+1e9*np.eye(len(A))
    W={}
    def cross(Q,w,R,fan=True,built=False):   # rows: towers. Is this point of the walk in ground the tower can light? By its state, its 120 degrees and its blind foot
        o=np.zeros((len(Q),len(w)),bool)
        for i,q in enumerate(Q):
            if EYE[q['state']]:
                o[i]=sees(H,c,np.array(q['at']),w,R*EYE[q['state']])
                if fan: o[i]&=inlight(c,np.array(q['at']),np.array(q['face']),w,built)
        return o
    for nm,w in J['walks'].items():   # points 50 m apart
        w=np.array(w); K=dict(all18=(al,SEE),lone=(lone,SEE),her=(her,SEE),herfog=(her,FOG),knoll=(other,SEE),round=(al,SEE,False),built=(al,SEE,True,True),fog=(al,FOG),fogbuilt=(al,FOG,True,True)); W[nm]=dict(n=len(w),near=float((np.hypot(w[:,None,0]-A[None,:,0],w[:,None,1]-A[None,:,1]).min(0)*c).min()))
        for k,(Q,R,*e) in K.items(): v=cross(Q,w,R,*e); W[nm][k]=int(v.any(1).sum()); W[nm][k+'_lit']=int(v.any(0).sum())
    HW=[]
    for w in HER:
        w=w[::max(1,int(25/c))]; HW.append({k:int(cross(Q,w,R).any(1).sum()) for k,(Q,R) in dict(way=(al,SEE),wayfog=(al,FOG),her=(carry+her,SEE),herfog=(carry+her,FOG),ways=(lone,SEE),hers=(her,SEE)).items()})
    json.dump(dict(hw=HW,her=her,hroom=hroom,seed=s,all=near,carry=carry,lone=lone,room=room,homeview=hv,land=float(L.sum()*c*c/1e6),litland=float((lit&L).sum()*c*c/1e6),apart=float(D.min()),tierland={t:float((L&(tier==t)).sum()*c*c/1e6) for t in LONE},walks=W,home=[int(v) for v in d['i']],cell=c),open(f'{out}/t{s}.json','w')); print(s,len(carry),len(lone),room)

def summary(out):
    J=[json.load(open(p)) for p in sorted(glob.glob(f'{out}/t*.json'))]; n=len(J); q=lambda v:'least %.4g, middle %.4g, most %.4g'%(min(v),np.median(v),max(v))
    print(n,'lands')
    print('her own spot, share in sight, all 24:',q([x['open'] for j in J for x in j['all']]),'| the 8:',q([x['open'] for j in J for x in j['carry']]))
    print('daughters with a possible spot:',q([sum(x['ok'] for x in j['all']) for j in J]))
    for t in range(1,5): print(' tier',t,'carry',q([sum(x['tier']==t for x in j['carry']) for j in J]),'of',q([sum(x['tier']==t for x in j['all']) for j in J]),'| lone placed',q([sum(x['tier']==t for x in j['lone']) for j in J]),'| room',q([j['room'][str(t)] for j in J]),'| km2',q([j['tierland'][str(t)] for j in J]),'| lands short',sum(sum(x['tier']==t for x in j['lone'])<LONE[t] for j in J))
    for k in('running','crippled','dead'): print(' state',k,'carry',q([sum(x['state']==k for x in j['carry']) for j in J]),'lone',q([sum(x['state']==k for x in j['lone']) for j in J]))
    K={}
    for j in J:
        for x in j['carry']: K[x['kind']]=K.get(x['kind'],0)+1
    print(' types',K)
    print('home to nearest tower:',q([min(x['home'] for x in j['carry']+j['lone']) for j in J]),'| to nearest working tower',q([min(x['home'] for x in j['carry']+j['lone'] if x['state']!='dead') for j in J]))
    print('open line from a tower top to home, towers per land:',q([sum(j['homeview']) for j in J]))
    print('nearest two towers:',q([j['apart'] for j in J]),'| land in sight circles %:',q([100*j['litland']/j['land'] for j in J]))
    print('lone: over the ground round it',q([x['up'] for j in J for x in j['lone']]),'| open',q([x['open'] for j in J for x in j['lone']]),'| to nearest daughter',q([x['to'] for j in J for x in j['lone']]))
    W=[w for j in J for w in j['walks'].values()]
    for k,x in(('all18','all, clear day'),('round','if they watched all round'),('built','lamp as Art built it'),('lone','lone ones, busy way rule'),('knoll','lone ones, knoll rule'),('her','lone ones, beside walks to running daughters'),('herfog','the same, fog'),('fog','all, fog'),('fogbuilt','fog, lamp as built')): print(' walks that cross lit ground,',x,':',sum(w[k]>0 for w in W),'of',len(W),'| times',sum(w[k] for w in W),'| per land',q([sum(w[k] for w in j['walks'].values()) for j in J]),'| points %.2f %%'%(100*sum(w[k+'_lit'] for w in W)/sum(w['n'] for w in W)))
    X=[h for j in J for h in j['hw']]; print('his walks to the running daughters:',len(X)); [print('  that cross lit ground,',k,sum(h[k]>0 for h in X),'times',sum(h[k] for h in X),'| per land, walks',q([sum(h[k]>0 for h in j['hw']) for j in J])) for k in X[0]]
    print(' rule her: placed',q([len(j['her']) for j in J]),{t:q([j['hroom'][str(t)] for j in J]) for t in LONE},'states',{z:sum(x['state']==z for j in J for x in j['her']) for z in EYE},'nearest home',q([min(x['home'] for x in j['carry']+j['her']) for j in J]),'not dead',q([min(x['home'] for x in j['carry']+j['her'] if x['state']!='dead') for j in J]))
    print('nearest is not dead on',sum(min(x['home'] for x in j['carry']+j['lone'])==min(x['home'] for x in j['carry']+j['lone'] if x['state']!='dead') for j in J),'| no tower on a daughter of tiers 3, 4:',sum(not any(x['tier']>2 for x in j['carry']) for j in J))
    a=np.arange(-FAN,FAN+1); h=np.array([hidden(x) for x in a]); print('as built hidden ahead',h.min(),h.max(),'share of the 120 degrees seen, by sight',{R:round(100*float(np.clip(1-(h/R)**2,0,1).mean())) for R in(150,100,60,30)},'lamp at the edge',{R:round(100*(1-(NEAR/R)**2)) for R in(150,100,60,30)},'sides',hidden(90),hidden(-90))
    print('towers he passes within 1,388 m (seen on a clear day, if nothing stands between):','see near',q([w['near'] for w in W]))

if __name__=='__main__':
    if sys.argv[1]=='sum': summary(sys.argv[2])
    else: one(sys.argv[1],sys.argv[2],int(sys.argv[3]))
