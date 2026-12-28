# LD-PLAY-MAP-3: is there a dry way from the crash to a sleeper place, and how much longer is it than the straight line? On 1 m ground (dumps of patch/raid.cs.txt), the land the game has today.
# python dry1.py <dump folder> <list.txt> <out.json> seed...
# Dry = never nearer than KEEP m to open water (water with under 5 cm of ice, the game's MinWalkIce). Walkable = no metre of the walk steeper than MAXS degrees (the game's body slides at 45; the bot stuck on 35 to 50), and no ground over 40 degrees, not even slantwise.
import sys,json,math,numpy as np; from scipy.sparse import csr_matrix; from scipy.sparse.csgraph import dijkstra; from scipy.ndimage import distance_transform_edt as edt,map_coordinates as mc
KEEP,MAXS,N0=3,35,1200; TAN=math.tan(math.radians(MAXS))
STEP=[(0,1),(1,0),(1,1),(1,-1),(1,2),(2,1),(1,-2),(2,-1)]
def land(f):
    h,w,i=np.fromfile(f,'<f4').reshape(3,N0,N0).astype(float); wet=w>h; return dict(raw=h,h=np.where(wet,w,h),ice=wet&(i>=.05),open=wet&(i<.05),cm=np.where(wet,i*100,-1),deep=np.where(wet,w-h,0))
at=lambda F,x,z,o=1: mc(F.astype(float),[np.atleast_1d(z)+N0/2,np.atleast_1d(x)+N0/2],order=o,mode='nearest')
def solve(H,ok,easy):   # easy: seconds (1.7 m/s on the flat, slower with the slope); else metres
    I=np.arange(N0*N0).reshape(N0,N0); A=[];B=[];C=[]
    for a,b in STEP:
        s=np.s_[0:N0-a,max(0,-b):N0-max(0,b)]; t=np.s_[a:N0,max(0,b):N0-max(0,-b)]; m=math.hypot(a,b); g=np.abs(H[t]-H[s])/m; k=ok[s]&ok[t]&(g<=TAN); c=m*(1+(np.degrees(np.arctan(g))/20)**2)/1.7 if easy else np.full(g.shape,m); A.append(I[s][k]);B.append(I[t][k]);C.append(c[k])
    G=csr_matrix((np.concatenate(C),(np.concatenate(A),np.concatenate(B))),shape=(N0*N0,)*2); return dijkstra(G,directed=False,indices=N0//2*N0+N0//2,return_predecessors=True)
def way(P,x,z):
    n=round(z+N0/2)*N0+round(x+N0/2); W=[]
    while n>=0: W.append((n%N0-N0/2,n//N0-N0/2)); n=P[n]
    return np.array(W[::-1]) if len(W)>1 else None
def sample(W): g=np.r_[0,np.cumsum(np.hypot(*np.diff(W,axis=0).T))]; s=np.arange(0,g[-1],1.); return g[-1],np.interp(s,g,W[:,0]),np.interp(s,g,W[:,1])
def free(H,ok,p,q):
    l,x,z=sample(np.array([p,q])); h=at(H,x,z); return bool((at(ok,x,z,0)>.5).all() and (np.abs(np.diff(h))<=TAN).all())
def pull(H,ok,W):   # the corners of the grid taken out: a straight walk wherever one is free
    o=[W[0]]; i=0
    while i<len(W)-1:
        j=next((j for j in range(len(W)-1,i+1,-3) if free(H,ok,W[i],W[j])),i+1); o.append(W[j]); i=j
    return np.array(o)
def facts(L,W):
    l,x,z=sample(W); h=at(L['h'],x,z); o=at(L['open'],x,z,0)>.5; ic=at(L['ice'],x,z,0)>.5; g=np.degrees(np.arctan(np.abs(np.gradient(h)))); d=edt(~L['open']) if L['open'].any() else np.full(L['h'].shape,999.); r=np.flatnonzero(o)
    return dict(m=round(l),min=round(float((1+(g/20)**2).sum()/1.7/60),1),open_m=int(o.sum()),open_from_to=[int(r[0]),int(r[-1])] if len(r) else None,deepest=round(float(at(L['deep'],x,z)[o].max()),1) if len(r) else 0,ice_m=int(ic.sum()),ice_thinnest_cm=round(float(at(L['cm'],x,z,0)[ic].min()),1) if ic.any() else None,steepest=round(float(g.max())),to_open_m=round(float(at(d,x,z).min())),climb=round(float(np.clip(np.diff(h),0,None).sum())))
def ground(f):
    L=land(f); L['ok']=np.ones((N0,N0),bool) if not L['open'].any() else edt(~L['open'])>=KEEP; y,x=np.ogrid[:N0,:N0]; L['ok'][(np.hypot(y-N0/2,x-N0/2)<=KEEP)&~L['open']]=True; g=np.degrees(np.arctan(np.hypot(*np.gradient(L['raw'])))); L['walk']=(g<=40)|L['ice']|L['open']|(np.hypot(y-N0/2,x-N0/2)<=KEEP); L['ok']&=L['walk']; return L
if __name__=='__main__':
    D,F,O=sys.argv[1:4]; T={int(l.split()[0]):l.split() for l in open(F) if l[0].isdigit()}; R=[]
    for s in map(int,sys.argv[4:]):
        L=ground(f'{D}/live{s}_0.bin'); H=L['h']; al=L['walk']; dA,pA=solve(H,al,0); dB,pB=solve(H,L['ok'],0); dT,pT=solve(H,L['ok'],1); v=T[s][3:]
        for k in range(3):
            x,z=float(v[k*6]),float(v[k*6+1]); S0=np.array([[0,0],[x,z]]); r=dict(seed=s,place=k+1,xz=[x,z],easy=v[k*6+3]=='1',up=round(float(at(L['raw'],x,z)[0]-at(L['raw'],0,0)[0]),1),straight=facts(L,S0))
            for n,P,ok in(('any',pA,al),('dry',pB,L['ok']),('dry_easy',pT,L['ok'])):
                W=way(P,x,z); r[n]=None
                if W is not None: W=pull(H,ok,W) if n!='dry_easy' else W; r[n]=facts(L,W); r[n]['way']=[[round(float(a),1),round(float(b),1)] for a,b in W]
            R.append(r); f=lambda q:None if q is None else {a:b for a,b in q.items() if a!='way'}; print(s,k+1,'up',r['up'],'| line',f(r['straight']),'| any',f(r['any']),'| dry',f(r['dry']),'| easy',f(r['dry_easy']),flush=True)
    json.dump(R,open(O,'w'))
