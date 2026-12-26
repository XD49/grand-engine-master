# LD-DENSITY-1, version 2: 16, 24 and 32 daughters by the rules of daughter_place.py at 35 degrees, AND by the two walking rules that daughter_place.py does not look at. python density_place.py <bio> <spots folder with 'off'> <out> <seed>
# WALKING RULES. Line 6: the nearest The Cut lies GATE m on foot from home. Line 5: the nearest Great Step, Closed Bowl and White Table each lie STEP times as far as the one before. Walks are measured to where the drawing stands, not to the middle of the landform.
# When a land cannot keep both with all its daughters, the least is given up, in the order of EASE, and the file says what
# TIER ORDER, decided: bosses are met in order of distance. The nearest of each type is a longer walk from home than the nearest of both types of the tier before.
# OTHER HALF OF LINE 5: a type that is not on the way out keeps WAYOFF m from the four walks out. Give an older output folder as the fifth argument: a land that keeps the rule there stays as it is, and only the others are placed again. A sixth argument names the only splits to look at, as '14 6 2 2,8 4 2 2'
import sys,json,time; _d=sys.argv; from eight import way; from daughter_place import *; from density_count import Foot; from scipy.sparse import coo_matrix; from scipy.optimize import milp,LinearConstraint,Bounds
SPL=((14,6,2,2),(8,4,2,2),(18,8,3,3),(20,8,2,2)); ON=(17,27,37,47); GATE=(800,1400); WAYOFF=1000
EASE=(('both',1400,1.5),('steps 1.25',1400,1.25),('order only',1400,1.),('The Cut to 1800, steps 1.5',1800,1.5),('The Cut to 1800, order only',1800,1.),('The Cut only',1400,0),('none',1e9,0))
def extra(P,R,n,W,every=False):   # more standing places for the four types on the way out: in each spot the valid middle with the shortest walk, and the one with the longest. picks() takes only those near the spot's middle
    o=[]
    for b,z,x,form,walk,eased,m in P:
        if b not in ON and not every: continue
        for f in 'CF':
            if f=='C' and b in FORT: continue
            best,who,info=R[f,GENTLE if f=='C' else 35.]; c=m[f]; v=c[who[c]>=0]
            if not len(v): continue
            w=W.ravel()[v]; w=np.where(np.isfinite(w),w,np.nan)
            if np.isnan(w).all(): continue
            for a in {int(np.nanargmin(w)),int(np.nanargmax(w))}: o.append((b,z,x,int(v[a])//n,int(v[a])%n,form,walk,eased,0 if f=='C' else 1,int(who[v[a]]),round(float(best[v[a]]),1),*[round(float(t),3) for t in info[v[a]]]))
            break
    return o
def model2(d,o,W,every=False):   # as model() in compound_fit, but one of each 80 m square is kept for every 100 m of walk, so that a nearer one is not lost
    P=np.array(o,float); w=np.array([W(p[3:5]) for p in P]); ok=np.isfinite(w); P,w=P[ok],w[ok]; keep=[]; seen=set()
    for i in np.lexsort((-P[:,5],P[:,7])):
        q=(P[i,0],P[i,3]//8,P[i,4]//8,w[i]//100 if every or P[i,0] in ON else 0)
        if q not in seen: seen.add(q); keep.append(i)
    P,w=P[keep],w[keep]; X=T.bad(P,P); np.fill_diagonal(X,False); r=[];c=[];L=0; U=np.triu(X,1).copy()
    for i in range(len(P)):
        while U[i].any():
            j=int(U[i].argmax()); q=[i,j]; m=X[i]&X[j]
            while m.any(): v=int((m&(U[i]|U[j]) if (m&(U[i]|U[j])).any() else m).argmax()); q.append(v); m=m&X[v]
            q=np.array(q); U[np.ix_(q,q)]=False; r+=[L]*len(q); c+=q.tolist(); L+=1
    return P,w,r,c,L
TIERS=((17,18),(27,28),(37,38),(47,48)); ALL8=tuple((a,b) for A,B in zip(TIERS,TIERS[1:]) for a in A for b in B)   # DECIDED: the boss is met by distance. The nearest of each type of a tier is a shorter walk than the nearest of each type of the next tier
def broken(P):   # pairs of types that stand in the wrong order; P = (type, walk) of every daughter
    m={}; [m.__setitem__(b,min(v,m.get(b,1e9))) for b,v in P]; return [(a,b) for a,b in ALL8 if m[a]>=m[b]]
def lines(d,Z,a): return np.array(way(d,tuple(int(v) for v in Z.cells[Z.node(a)])),float)   # the walk from home to a place
def offway(d,Z,pick):   # for each daughter of a type off the way out: how far she stands from the four walks out, in m
    t=lambda p:float(d['t'][tuple(Z.cells[Z.node(p[1:3])])]); w=np.concatenate([lines(d,Z,min((p for p in pick if p[0]==b),key=t)[1:3]) for b in ON]); return [float(np.hypot(*(w-np.array(p[1:3])).T).min()*C_) for p in pick if p[0] not in ON]
def beside(d,Z,P):   # which places of the other four types lie too near the walk to each place of the four on the way
    Y=np.flatnonzero(np.isin(P[:,0],ON)); J=np.flatnonzero(~np.isin(P[:,0],ON)); m=np.zeros((len(Y),len(J)),bool); memo={}
    for a,i in enumerate(Y):
        k=Z.node(P[i,3:5])
        if k not in memo: w=lines(d,Z,P[i,3:5])[::2]; memo[k]=(np.hypot(P[J,3][:,None]-w[None,:,0],P[J,4][:,None]-w[None,:,1])*C_).min(1)<WAYOFF+20
        m[a]=memo[k]
    return Y,J,m
def solve2(M,caps,home,hi,step,forts=0.,gap=.004,limit=60,off=None,order=()):   # exactly caps in each tier, or nothing. x = it stands, y = it is the nearest of its type to home
    P,w,r,c,L=M; r=list(r);c=list(c);v=[1.]*len(r); lo=[-np.inf]*L; up=[1.]*L; n=len(P); near=np.hypot(P[:,3]-home[0],P[:,4]-home[1])*C_<CF.FAR; TY=ON+tuple(b for b in T.T8 if b not in ON) if order else ON; Y=np.flatnonzero(np.isin(P[:,0],TY)); at={int(i):n+j for j,i in enumerate(Y)}; N=n+len(Y)
    def row(q,co,a,b): nonlocal L; r.extend([L]*len(q)); c.extend(int(k) for k in q); v.extend(co); lo.append(a); up.append(b); L+=1
    one=lambda m,a,b:row(np.flatnonzero(m),[1.]*int(m.sum()),a,b)
    for t in(1,2,3,4): one(P[:,0]//10==t,caps[t-1],caps[t-1])
    for b in T.T8: m=P[:,0]==b; one(m,1,99); one(m&near,-np.inf,1); one(m&(P[:,7]>0),-np.inf,1)
    G=[]
    for b in TY:
        q=np.flatnonzero(P[:,0]==b); q=q[np.argsort(w[q])]; G.append(q); row([at[int(i)] for i in q],[1.]*len(q),1,1)
        for k,i in enumerate(q): row([at[int(i)],i],[1.,-1.],-np.inf,0); u=[at[int(j)] for j in q[k+1:] if w[j]>w[i]]; row([*u,i],[1.]*(len(u)+1),-np.inf,1)   # it stands, and none of its type stands nearer
    row([at[int(i)] for i in G[0]],[w[i]/1000 for i in G[0]],GATE[0]/1000,hi/1000)
    if step:
        for A,B in zip(G[:4],G[1:4]): row([at[int(i)] for i in(*B,*A)],[*(w[B]/1000),*(-step*w[A]/1000)],0,np.inf)
    for a,b in order: A,B=G[TY.index(a)],G[TY.index(b)]; row([at[int(i)] for i in(*B,*A)],[*(w[B]/1000),*(-w[A]/1000)],0,np.inf)   # the nearest of type b is a longer walk from home than the nearest of type a
    if off is not None:
        for j,i in enumerate(off[1]):
            for b in ON:
                u=off[0][off[2][:,j]&(P[off[0],0]==b)]
                if len(u): row([*[at[int(k)] for k in u],i],[1.]*(len(u)+1),-np.inf,1)   # one of these is the nearest of its type, or she stands here, not both
    W=np.r_[1+.001*np.minimum(P[:,5],2)-.01*P[:,7]-forts*P[:,8],np.zeros(len(Y))]
    z=milp(-W,constraints=LinearConstraint(coo_matrix((v,(r,c)),shape=(L,N)).tocsr(),lo,up),integrality=np.ones(N),bounds=Bounds(0,1),options=dict(time_limit=limit,mip_rel_gap=gap))
    return (None,z.status) if z.x is None else (np.flatnonzero(z.x[:n]>.5),z.status)
if __name__=='__main__':
    s=int(_d[4]); t0=time.time(); d,k,F,D=setup(_d[1],_d[2],s); n=d['n']; V=fields(d); P=pool(d,k,F,D); R={}
    for f,lim,L_ in(('C',GENTLE,compounds()),('F',35.,fortresses())):
        U=np.unique(np.concatenate([p[6][f] for p in P if f=='F' or p[0] not in FORT])); b_,w_,i_,_=stand(V,n,U,L_,lim); R[f,lim]=[np.full(n*n,np.inf,'f4'),np.full(n*n,-1),np.zeros((n*n,8),'f4')]
        for a,v in zip(R[f,lim],(b_,w_,i_)): a[U]=v
    Z=Foot(d); walk=lambda a:float(d['t'][tuple(Z.cells[Z.node(a)])]); o,_=picks(P,R,n,35.,GENTLE); M=model2(d,o+extra(P,R,n,np.where(d['k']==1,d['t'],np.inf),True),walk,True); out={}; cut=M[1][M[0][:,0]==17]
    old=json.load(open(f'{_d[5]}/p{s}.json')) if len(_d)>5 else {}; OFF=None
    for sp in SPL:
        nm_=' '.join(map(str,sp)); q=old.get(nm_)
        if q and (len(_d)>6 and nm_ not in _d[6].split(',') or not q['fits'] or min(offway(d,Z,q['pick']))>=WAYOFF and not broken([(p[0],walk(p[1:3])) for p in q['pick']])): out[nm_]=dict(q,wrong=broken([(p[0],walk(p[1:3])) for p in q['pick']]) if q['fits'] else None); continue
        if OFF is None: OFF=beside(d,Z,M[0])
        e=dict(fits=False,got=None,rules=None,pick=[],tried=[])
        for nm,hi,step,of,od in [(*v,OFF,ALL8) for v in EASE[:4]]+([] if q else [(*v,OFF,()) for v in EASE[:4]]+[(*v,None,()) for v in EASE]):
            g,st=solve2(M,sp,d['i'],hi,step,off=of,order=od,limit=240 if of else 60); e['tried'].append((nm+('' if of else ', off the way given up')+('' if od else ', tier order given up'),int(st)))
            if g is None: continue
            h,_=solve2(M,sp,d['i'],hi,step,.03,.0004,off=of,order=od,limit=120); g=g if h is None else h; q=M[0][g]
            e.update(fits=True,got=list(sp),rules=nm,pick=[[int(p[0]),int(p[3]),int(p[4]),int(p[7]),*[int(p[8]),int(p[9]),*map(float,p[10:])]] for p in q],off_way=of is not None,walk=[round(float(v)) for v in M[1][g]]); e['way']=[min(v for p,v in zip(q,e['walk']) if p[0]==b) for b in ON]; e['wrong']=broken(list(zip(M[0][g,0],M[1][g]))); break
        if not e['fits'] and q: e=dict(q,wrong=broken([(p[0],walk(p[1:3])) for p in q['pick']]),order_tried=e['tried'])   # no order found: the land stays as it was
        out[' '.join(map(str,sp))]=e
    json.dump(out,open(f'{_d[3]}/p{s}.json','w')); json.dump({'35':{'14 6 2 2':out['14 6 2 2']}},open(f'{_d[3]}/f{s}.json','w'))
    print(s,len(M[0]),'The Cut in reach',int((cut<=1400).sum()),{a:(e['rules'],e.get('way'),e.get('wrong'),e['tried']) for a,e in out.items()},round(time.time()-t0))
