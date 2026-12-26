"""SYS-TOWER-1: which daughters carry a tower and where lone towers stand, by rule only (no chance).
Reads the Level Designer's lands and places, changes nothing. Run from tools/level/ld_gen8:
  python towers.py <folder with bio34 and sp7> <out> <seed>      one land
  python towers.py sum <out>                                     the table
Every number here is Systems' stand-in."""
import sys, json, glob, numpy as np
TOP=27.; BODY=1.0; SEE=150; HOME=900; OFFD=800; APART=1200; OPEN=.70; WIDE=400; BEHIND=1.0; LONE={1:4,2:3,3:2,4:1}; CARRY=8
# m: the lookout's eye over the ground; a crouched to standing body; clear sight; lone tower to home, to a daughter, to each other; share of the ground in sight; how far round her the ground must lie open; km2 of land whose shortest way from home runs through; lone towers per tier; daughters with a tower

import os; RULE=os.environ.get('RULE','way')   # way: beside a busy way. knoll: anywhere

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
    f=np.zeros(walk.size); f[ix]=a; return f.reshape(walk.shape)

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
    d=field('n',s); c=d['cell']; H=d['H'].astype('f4'); L=d['L']; walk=(d['k']==1)&L; tier=np.load(f'{T}/bio34/b{s}.npz')['k']; J=json.load(open(f'{T}/sp7/s{s}.json'))
    DD=[q for q in J['after']['all'] if q['layer']=='daughter']; zz,xx=np.indices(L.shape); far=lambda p:np.hypot(zz-p[0],xx-p[1])*c; home=far(d['i']); O=openness(H,L,c,SEE); O4=openness(H,L,c,WIDE); F=traffic(d,walk)
    from scipy.ndimage import maximum_filter
    k=int(100/c); yy,xk=np.mgrid[-k:k+1,-k:k+1]; way=maximum_filter(F,footprint=np.hypot(yy,xk)*c<=100)>=BEHIND   # a busy way within 100 m
    ring=np.mean([shift(H,int(round(SEE/c*np.sin(a))),int(round(SEE/c*np.cos(a))),np.nan) for a in np.arange(16)*np.pi/8],0); up=np.nan_to_num(H-ring,nan=-1e3)
    near=[]
    for q in DD:   # her own tower: the best spot just outside her wall, 250 m square, up to 200 m from her middle
        y,x=q['at']; m=(np.maximum(abs(zz-y),abs(xx-x))*c>130)&(far((y,x))<=200)&walk
        i=np.unravel_index(np.where(m,O4,-1).argmax(),L.shape); near.append(dict(at=[int(v) for v in i],mid=q['at'],open=float(O4[i]),tier=q['tier'],kind=q['kind'],state=q['state'],home=float(home[i]),ok=bool(m.any())))
    carry=sorted((q for q in near if q['ok']),key=lambda q:-q['open'])[:CARRY]
    base=walk&(O>=OPEN)&(home>=HOME)
    if RULE=='way': base&=way
    for q in DD: base&=far(q['at'])>=OFFD
    lone=[]; room={}
    for t in LONE:      # the highest knoll first
        m=base&(tier==t); n=0; free=m.copy()
        for p in lone: m=m&(far(p['at'])>=APART); 
        while m.any():
            i=np.unravel_index(np.where(m,up,-1e9).argmax(),L.shape); n+=1; m&=far(i)>=APART
            if n<=LONE[t]:
                j=min(DD,key=lambda q:np.hypot(q['at'][0]-i[0],q['at'][1]-i[1])); lone.append(dict(at=[int(v) for v in i],tier=t,up=float(up[i]),open=float(O[i]),home=float(home[i]),state=j['state'],to=float(np.hypot(j['at'][0]-i[0],j['at'][1]-i[1])*c)))
        room[t]=n
    al=carry+lone; A=np.array([q['at'] for q in al]); h=np.array([d['i']],float)
    hv=[bool(sees(H,c,a,h,1e9)[0]) for a in A]
    lit=np.zeros(L.shape,bool)
    for a in A: lit|=far(a)<=SEE
    D=np.hypot(A[:,None,0]-A[None,:,0],A[:,None,1]-A[None,:,1])*c+1e9*np.eye(len(A))
    W={}
    for nm,w in J['walks'].items():   # points 50 m apart
        w=np.array(w); v=np.zeros((len(al),len(w)),bool)
        for i,a in enumerate(A): v[i]=sees(H,c,a,w,SEE)
        W[nm]=dict(n=len(w),lone=int(v[len(carry):].any(1).sum()),lit=int(v.any(0).sum()),towers=int(v.any(1).sum()),near=float((np.hypot(w[:,None,0]-A[None,:,0],w[:,None,1]-A[None,:,1]).min(0)*c).min()))
    json.dump(dict(seed=s,all=near,carry=carry,lone=lone,room=room,homeview=hv,land=float(L.sum()*c*c/1e6),litland=float((lit&L).sum()*c*c/1e6),apart=float(D.min()),tierland={t:float((L&(tier==t)).sum()*c*c/1e6) for t in LONE},walks=W,home=[int(v) for v in d['i']],cell=c),open(f'{out}/t{s}.json','w')); print(s,len(carry),len(lone),room)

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
    W=[w for j in J for w in j['walks'].values()]; print('walks',len(W),'towers whose light he crosses:',{k:sum(w['towers']==k for w in W) for k in range(6)},'| per land, six walks',q([sum(w['towers'] for w in j['walks'].values()) for j in J]),'| lone ones only',{k:sum(w['lone']==k for w in W) for k in range(6)},'| points lit %.2f %%'%(100*sum(w['lit'] for w in W)/sum(w['n'] for w in W)))
    print('towers he passes within 1,388 m (seen on a clear day, if nothing stands between):','see near',q([w['near'] for w in W]))

if __name__=='__main__':
    if sys.argv[1]=='sum': summary(sys.argv[2])
    else: one(sys.argv[1],sys.argv[2],int(sys.argv[3]))
