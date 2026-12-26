import sys,pickle,json,time,numpy as np; from scipy.optimize import milp,LinearConstraint,Bounds; from scipy.sparse import coo_matrix
S=sys.argv[1]; C_=9.8039; TRY=((1.,25,.8,.6),(.85,25,.8,.6),(.7,25,.8,.6),(.7,18,.7,.6),(.55,18,.6,.4),(.4,12,.6,.4)); T=(17,18,27,28,37,38,47,48)
def cands(D,step,rule,order=True,edge=300):
    e,see,spur,sh=TRY[step]; J=D['J']; o=[]
    for b,v in D['C'].items():
        gate=J[str(b//10*10+7)]['walk']
        for q in v:
            if q['seen'] is None or q['form']<e or q['share']<sh or q['vis']<25*e or q['seen']<see or q['of']<(spur if b==48 else .6) or q['edge']<edge or q[rule][0] is None: continue
            if order and q['walk']<gate: continue
            o.append((b,q['z'],q['x'],*q[rule][0],q['form'],q['walk'],q[rule][1]))
    return o
def dist(P,Q): return np.hypot(P[:,None,0]-Q[None,:,0],P[:,None,1]-Q[None,:,1])*C_
def bad(P,Q,mode):   # P,Q rows: b,z,x,az,ax ; mode ('old',) or ('d',D) or ('no',)
    sp=dist(P[:,1:3],Q[:,1:3]); at=dist(P[:,3:5],Q[:,3:5])
    if mode[0]=='no': return sp<600
    same=(P[:,None,0]//10)==(Q[None,:,0]//10)
    if mode[0]=='old': return np.where(same,sp<1500,sp<900)
    return (at<mode[1])|(sp<900)
def solve(D,cand,mode,stands,limit=20):
    F=[(int(b),*v['spot'],*stands[int(b)]) for b,v in D['J'].items()]; F=np.array(F,float)
    if not cand: return {b:0 for b in T},[]
    P=np.array(cand,float); ok=~bad(P,F,mode).any(1); P=P[ok]
    # thin: the best form in each 150 m square of a type
    if len(P)==0: return {b:0 for b in T},[]
    o=np.argsort(-P[:,5],kind='stable'); seen=set(); keep=[]
    for i in o:
        key=(P[i,0],P[i,3]//8,P[i,4]//8)
        if key not in seen: seen.add(key); keep.append(i)
    P=P[keep]; n=len(P); X=bad(P,P,mode); np.fill_diagonal(X,False)
    # greedy clique cover of the conflicts
    rows=[];L=0; r=[];c=[]; U=np.triu(X,1).copy()
    for i in range(n):
        while U[i].any():
            j=int(U[i].argmax()); q=[i,j]; m=X[i]&X[j]
            while m.any(): k=int((m&(U[i]|U[j]) if (m&(U[i]|U[j])).any() else m).argmax()); q.append(k); m=m&X[k]
            q=np.array(q); U[np.ix_(q,q)]=False; r+=[L]*len(q); c+=q.tolist(); L+=1
    ub=[1]*L
    for b in T: q=np.flatnonzero(P[:,0]==b); r+=[L]*len(q); c+=q.tolist(); ub.append(2); L+=1
    A=coo_matrix((np.ones(len(r)),(r,c)),shape=(L,n)).tocsr(); w=1+.001*np.minimum(P[:,5],2)
    z=milp(-w,constraints=LinearConstraint(A,-np.inf,ub),integrality=np.ones(n),bounds=Bounds(0,1),options=dict(time_limit=limit,mip_rel_gap=.004)); 
    if z.x is None: return {b:-9 for b in T},[]
    g=np.flatnonzero(z.x>.5); return {b:int((P[g,0]==b).sum()) for b in T},P[g].tolist()
if __name__=='__main__':
    s=int(sys.argv[2]); D=pickle.load(open(f'{S}/sp24/s{s}.pkl','rb')); st={r['b']:r['at'] for r in json.load(open(f'{S}/bio33/near{s}.json'))}; o={}; t=time.time()
    def go(k,step,rule,mode,**kw): n,_=solve(D,cands(D,step,rule,**kw),mode,st); o[k]=n
    go('present',0,'all',('old',))
    for i in(1,2,3,4,5): go(f'present step{i}',i,'all',('old',))
    for d in(1000,1200,1400,1600,1800,2000): go(f'D{d}',0,'all',('d',d)); go(f'D{d} step2',2,'all',('d',d)); go(f'D{d} step5',5,'all',('d',d))
    go('no spacing',0,'all',('no',)); go('no home',0,'nohome',('old',)); go('no hold',0,'nohold',('old',),edge=0); go('no edge',0,'all',('old',),edge=0); go('no river',0,'noriver',('old',)); go('no order',0,'all',('old',),order=False)
    json.dump(o,open(f'{S}/sp24/fit{s}.json','w')); print(s,{k:(sum(v.values())+8,[int(b) for b,x in v.items() if x<2]) for k,v in o.items()},round(time.time()-t))
