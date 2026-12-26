# LD-TIER-SPLIT-1: how many daughters each tier holds under the full old rules, with no cap of six, and which splits fit. python tier_split.py <spots folder with 'off'> <near folder> <out> <seed>
# The first eight stand where they stand. Every other one: 100 % of the landform, 60 % of the ground its own tier's, 25 % of eyes, 1500 m in a tier, 900 m across tiers, 900 m from home, 600 and 300 m from the gate, the river rule, never a shorter walk than the first 'on the way' place of its tier; the types off the way 1000 m from every way he walks
import sys,pickle,json,time,numpy as np; from scipy.optimize import milp,LinearConstraint,Bounds; from scipy.sparse import coo_matrix
C_=9.8039; OFFT=(18,28,38,48); T8=(17,18,27,28,37,38,47,48); THIRD=(15,16,19)
def cands(D,off=True,types=T8):
    o=[]
    for b in types:
        gate=D['J'][str(b//10*10+7)]['walk']
        for q in D['C'][b]:
            if q['seen'] is None or q['form']<1 or q['share']<.6 or q['vis']<25 or q['seen']<25 or q['of']<(.8 if b==48 else .6) or q['edge']<300 or q['all'][0] is None or q['walk']<gate: continue
            if off and b in OFFT and q['off']<1000: continue
            o.append((b,q['z'],q['x'],*q['all'][0],q['form'],q['walk']))
    return o
dist=lambda P,Q:np.hypot(P[:,None,0]-Q[None,:,0],P[:,None,1]-Q[None,:,1])*C_
def bad(P,Q):
    sp=dist(P[:,3:5],Q[:,3:5])   # from square to square, as in the rules
    return np.where((P[:,None,0]//10)==(Q[None,:,0]//10),sp<1500,sp<900)
def ledge(H,c,z,x):   # is the level square itself on a ledge? The wall: how much higher the land is 150 m behind it. The drop: how much lower 150 m in front. Both along the best of 36 directions, each the middle of 70 degrees. m
    g=lambda a:H[np.clip(np.round(z+150/c*np.sin(a)).astype(int),0,H.shape[0]-1),np.clip(np.round(x+150/c*np.cos(a)).astype(int),0,H.shape[1]-1)]-H[int(z),int(x)]
    q=g(np.radians(np.arange(0,360,10))); m=np.array([q[[(i+j)%36 for j in range(-3,4)]].mean() for i in range(36)]); w=np.minimum(m,-np.roll(m,18)); i=int(w.argmax()); return float(m[i]),float(-m[(i+18)%36])
def build(D,cand,st):
    F=np.array([(int(b),*v['spot'],*st[int(b)]) for b,v in D['J'].items()],float)
    if not cand: return None
    P=np.array(cand,float); P=P[~bad(P,F).any(1)]
    if not len(P): return None
    seen=set(); keep=[]
    for i in np.argsort(-P[:,5],kind='stable'):   # the best form in each 80 m square of a type
        k=(P[i,0],P[i,1]//8,P[i,2]//8)
        if k not in seen: seen.add(k); keep.append(i)
    P=P[keep]; X=bad(P,P); np.fill_diagonal(X,False); r=[];c=[];L=0; U=np.triu(X,1).copy()
    for i in range(len(P)):
        while U[i].any():
            j=int(U[i].argmax()); q=[i,j]; m=X[i]&X[j]
            while m.any(): k=int((m&(U[i]|U[j]) if (m&(U[i]|U[j])).any() else m).argmax()); q.append(k); m=m&X[k]
            q=np.array(q); U[np.ix_(q,q)]=False; r+=[L]*len(q); c+=q.tolist(); L+=1
    return P,r,c,L
def solve(M,caps,tcap=None,w=None,limit=30):   # caps = most NEW ones in tiers 1 to 4; tcap = {type: most new}. Returns the set and whether it is proved best
    if M is None: return [],True
    P,r,c,L=M; r=list(r); c=list(c); ub=[1]*L; n=len(P)
    for t in(1,2,3,4):
        q=np.flatnonzero(P[:,0]//10==t); r+=[L]*len(q); c+=q.tolist(); ub.append(caps[t-1]); L+=1
    for b,m in (tcap or {}).items(): q=np.flatnonzero(P[:,0]==b); r+=[L]*len(q); c+=q.tolist(); ub.append(m); L+=1
    A=coo_matrix((np.ones(len(r)),(r,c)),shape=(L,n)).tocsr(); W=1+.001*np.minimum(P[:,5],2)
    if w: W=W*np.array([w[int(b)//10-1] for b in P[:,0]])
    z=milp(-W,constraints=LinearConstraint(A,-np.inf,ub),integrality=np.ones(n),bounds=Bounds(0,1),options=dict(time_limit=limit,mip_rel_gap=.004))
    if z.x is None: return [],False
    return P[np.flatnonzero(z.x>.5)].tolist(),z.status==0
def tiers(g): return [int(sum(p[0]//10==t for p in g)) for t in(1,2,3,4)]
def load(a,s): return pickle.load(open(f'{a[1]}/s{s}.pkl','rb')),{r['b']:r['at'] for r in json.load(open(f'{a[2]}/near{s}.json')) if r['b']<100}
if __name__=='__main__':
    a=sys.argv; s=int(a[4]); D,st=load(a,s); t0=time.time(); o={}
    for nm,off in(('full',True),('no1000',False)):
        M=build(D,cands(D,off),st)
        for t in(1,2,3,4): g,ok=solve(M,[99 if t==u else 0 for u in(1,2,3,4)]); o[f'{nm} tier{t}']=(len(g)+2,ok,{b:1+sum(p[0]==b for p in g) for b in T8 if b//10==t})
        g,ok=solve(M,[99]*4); o[f'{nm} all']=(len(g)+8,ok,[v+2 for v in tiers(g)])
    for b in THIRD:
        M=build(D,cands(D,True,(17,18,b)),st); g,ok=solve(M,[99,0,0,0]); o[f'third {b}']=(len(g)+2,ok,sum(p[0]==b for p in g)); M=build(D,cands(D,True,(b,)),st); g,ok=solve(M,[99,0,0,0]); o[f'only {b}']=(len(g),ok)
    M=build(D,cands(D,True,(17,18,*THIRD)),st); g,ok=solve(M,[99,0,0,0]); o['third any']=(len(g)+2,ok)
    json.dump(o,open(f'{a[3]}/t{s}.json','w')); print(s,o,round(time.time()-t0))
