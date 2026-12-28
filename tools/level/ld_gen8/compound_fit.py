# LD-DAUGHTER-BIOME-1: which places can hold a compound of 150, 200 or 250 m, and how many fit. python compound_fit.py <bio> <spots folder with 'off'> <out> <seed>
# A compound = a circle W m across that holds STATIONS[W] station plots and one yard, all joined on foot. A plot is 20 m with a 10 m way round it and may fall FALL m from its highest to its lowest side. The yard is 40 m and may fall YARD m. No river bed and no thick ice under a plot.
# Everything else is the present rule: 1500 m in a tier, 900 m across tiers, 900 m from home, 600 m and half a compound from the mother's gate, her own tier, the view, the walk. The first of each type may move too, because she needs a compound as well; only ONE of each type may stand nearer to home than 2000 m, and only one of each type may use an eased landform
import sys,json,pickle,time; _q=sys.argv; sys.argv=['x','a','b']; import numpy as np; import eight as E; from biomes12 import field; from eight import *; from scipy.signal import fftconvolve; from scipy.ndimage import minimum_filter as MN,maximum_filter as MX; import tier_split as T; from scipy.optimize import milp,LinearConstraint,Bounds; from scipy.sparse import coo_matrix
STATIONS={150:8,200:10,250:12}; YARDTAKES=4; YARD=4.; FAR=2000; C_=9.8039; GR={}
def disc(r): n=int(r); z,x=np.mgrid[-n:n+1,-n:n+1]; return (np.hypot(z,x)<=r).astype('f4')
def wide(v,r):   # the greatest value within r cells
    n=int(r); o=v.copy()
    for a in range(-n,n+1):
        w=int((r*r-a*a)**.5); m=MX(v,(1,2*w+1)); q=np.full_like(v,-999); q[max(0,-a):v.shape[0]-max(0,a)]=m[max(0,a):v.shape[0]-max(0,-a)]; np.maximum(o,q,out=o)
    return o
CUT=(14.,24.)   # Lone Hill and Wind Gap stand on ground of about 35 degrees. There every plot and the yard get a cut step, as decided for the old square: a plot may fall 14 m before the cut, the yard 24 m
def rise(H,p,n):   # m between the lowest and the highest of the n plots that lie most level with each other
    h=np.sort(H[tuple(p.T)]); return float((h[n-1:]-h[:len(h)-n+1]).min())
def plots(d,fall,yard=YARD):   # where a 20 m plot may stand, and a 40 m yard
    H=d['H']; dry=d['L']&(d['icethick']<=.4)&(d['A']<25e4)&(d['k']==1); f=lambda q,m:(MX(H,q)-MN(H,q)<=m)&(MN(dry.astype('u1'),q)>0); return f(3,fall),f(5,yard)
def room(d,W,P,Y):   # for every cell as the middle: the most plots of one 3-cell lattice inside the circle, and is a yard in it
    c=d['cell']; D=disc((W/2-10)/c); best=np.zeros(P.shape,'f4'); ph=np.zeros(P.shape,'i1'); zz,xx=np.indices(P.shape)
    for i in range(9):
        m=P&(zz%3==i//3)&(xx%3==i%3); v=np.round(fftconvolve(m.astype('f4'),D,mode='same')); u=v>best; best[u]=v[u]; ph[u]=i
    return best,ph,fftconvolve(Y.astype('f4'),disc((W/2-20)/c),mode='same')>.5
def inside(d,W,P,Y,z,x,ph):   # the plots of a compound that are joined on foot
    c=d['cell']; r=int(W/2/c)+1; s=np.s_[z-r:z+r+1,x-r:x+r+1]; a,b=np.indices((2*r+1,)*2); q=np.hypot(a-r,b-r)*c; lab,n=label((d['k'][s]==1)&(q<=W/2)); m=P[s]&(q<=W/2-10)&((a+z-r)%3==ph//3)&((b+x-r)%3==ph%3); l=lab[m]; l=l[l>0]
    if not len(l): return np.zeros((0,2),int)
    g=np.bincount(l).argmax(); y=Y[s]&(q<=W/2-20)&(lab==g)
    return np.argwhere(m&(lab==g))+[z-r,x-r] if y.any() else np.zeros((0,2),int)
def place(d,W,P,Y):   # the middles that work, by the rules that do not depend on the type
    c=d['cell']; best,ph,yd=room(d,W,P,Y); gate=mothergate(d); zz,xx=np.indices(P.shape); st=d['i']; return best,ph,(best>=STATIONS[W]+YARDTAKES)&yd&(np.hypot(zz-st[0],xx-st[1])*c>=900)&(np.hypot((xx+.5)*c-gate[0],(zz+.5)*c-gate[1])>=600+W/2)
def pools(d,k,F,D,W,PY,form_at=True):   # PY = {steep or not: (plots, yards)}
    c=d['cell']; need=STATIONS[W]+YARDTAKES; A=[place(d,W,*PY[v]) for v in(0,1)]; o=[]; miss={}
    for b,(nm,kind,least) in PLACES.items():
        if b>99: continue
        best,ph,ok=A[b in STEEP]; P,Y=PY[b in STEEP]
        G=wide(F[kind],(W/2+(100 if b==18 else 0))/c)/least;   # her circle reaches ground that shows her landform in full. The lake shows it out on the ice, so its shore gets 100 m more
        okb=ok&(k>0) if b==18 else ok&(k==b//10); gw=D['J'][str(b//10*10+7)]['walk']; n=[0,0]
        for q in D['C'][b]:
            strict=not(q['seen'] is None or q['form']<1 or q['share']<.6 or q['vis']<25 or q['seen']<25 or q['of']<(.8 if b==48 else .6)); eased=q['seen'] is not None and q['form']>=.4 and q['share']>=.4 and q['vis']>=10 and q['seen']>=12 and q['of']>=.4
            if q['edge']<300 or q['walk']<gw or not(strict or eased) or (b in T.OFFT and q['off']<1000): continue
            z,x=q['z'],q['x']; r=int((290+(200 if b==18 else 0))/c)+1; s=np.s_[z-r:z+r+1,x-r:x+r+1]
            if min(z,x)<r or max(z,x)>=k.shape[0]-r or not okb[s].any(): n[1]+=strict; continue
            if (b,z,x) not in GR: GR[b,z,x]=grow(d,kind,(z,x),k==b//10)[s]
            g=GR[b,z,x]; m=g if b!=18 else EDT(~g)*c<=200; m=m&okb[s]&(G[s]>=(1 if strict else .4)*form_at); n[1]+=strict
            if not m.any(): continue
            a,e=np.nonzero(m); i=np.argsort(np.hypot(a-r,e-r)-.6*np.minimum(best[s][a,e],need+6))[:3]
            for i_ in i:
                u,w=int(a[i_]+z-r),int(e[i_]+x-r); p=inside(d,W,P,Y,u,w,int(ph[u,w]))
                if len(p)>=need: o.append((b,z,x,u,w,q['form'],q['walk'],int(not strict),len(p),round(rise(d['H'],p,need),1))); n[0]+=strict; break
        miss[b]=n
    return o,miss,A
def model(d,o):
    P=np.array(o,float); X=[]; keep=[]; seen=set()
    for i in np.lexsort((-P[:,5],P[:,7])):
        q=(P[i,0],P[i,3]//8,P[i,4]//8)
        if q not in seen: seen.add(q); keep.append(i)
    P=P[keep]; X=T.bad(P,P); np.fill_diagonal(X,False); r=[];c=[];L=0; U=np.triu(X,1).copy()
    for i in range(len(P)):
        while U[i].any():
            j=int(U[i].argmax()); q=[i,j]; m=X[i]&X[j]
            while m.any(): v=int((m&(U[i]|U[j]) if (m&(U[i]|U[j])).any() else m).argmax()); q.append(v); m=m&X[v]
            q=np.array(q); U[np.ix_(q,q)]=False; r+=[L]*len(q); c+=q.tolist(); L+=1
    return P,r,c,L
def solve(M,caps,home,every=True,types=None,limit=40,cost=None,gap=.004):   # caps = most in each tier; every = one of each type or nothing; types = {type: most}
    P,r,c,L=M; r=list(r);c=list(c); up=[1.]*L; lo=[-np.inf]*L; n=len(P); near=np.hypot(P[:,3]-home[0],P[:,4]-home[1])*C_<FAR
    def row(m,a,b): nonlocal L; q=np.flatnonzero(m); r.extend([L]*len(q)); c.extend(q.tolist()); lo.append(a); up.append(b); L+=1
    for t in(1,2,3,4): row(P[:,0]//10==t,-np.inf,caps[t-1])
    for b in T.T8:
        m=P[:,0]==b; row(m,1 if every and caps[b//10-1] else -np.inf,(types or {}).get(b,99)); row(m&near,-np.inf,1); row(m&(P[:,7]>0),-np.inf,1)
    A=coo_matrix((np.ones(len(r)),(r,c)),shape=(L,n)).tocsr(); W=1+.001*np.minimum(P[:,5],2)-.01*P[:,7]-(cost(P) if cost else 0); z=milp(-W,constraints=LinearConstraint(A,lo,up),integrality=np.ones(n),bounds=Bounds(0,1),options=dict(time_limit=limit,mip_rel_gap=gap))
    return ([],False) if z.x is None else (P[z.x>.5].tolist(),z.status==0)
def setup(bio,sp,s): d=field('n',s); return d,np.load(f'{bio}/b{s}.npz')['k'],forms(d),pickle.load(open(f'{sp}/s{s}.pkl','rb'))
if __name__=='__main__':
    s=int(_q[4]); t0=time.time(); d,k,F,D=setup(_q[1],_q[2],s); st={r['b']:r['at'] for r in json.load(open(f'{_q[1]}/near{s}.json')) if r['b']<100}; o={}
    for W,fall,cut in((150,4,1),(200,4,1),(250,4,1),(200,3,1),(200,6,1),(200,4,0)):
        print(W,fall,round(time.time()-t0),flush=True); N_=plots(d,fall); PY={0:N_,1:plots(d,*CUT) if cut else N_}; c,miss,A=pools(d,k,F,D,W,PY); r=dict(spots={b:v for b,v in miss.items()}); c_=d['cell']
        zz,xx=np.indices(k.shape); r['first8']={b:bool((A[b in STEEP][2]&(np.hypot(zz-a[0],xx-a[1])*c_<=100)).any()) for b,a in st.items()}   # does the present place of the first eight hold one, its middle moved by 100 m at most
        print(' pool',len(c),round(time.time()-t0),flush=True); M=model(d,c) if c else None; print(' model',len(M[0]) if M else 0,round(time.time()-t0),flush=True)
        for t in(1,2,3,4): g,pr=solve(M,[99 if u==t else 0 for u in(1,2,3,4)],d['i']) if M else ([],True); r[f'tier{t}']=(len(g),pr)
        for sp in((6,6,6,6),(12,7,3,2),(13,7,2,2),(14,6,2,2)) if fall==4 and cut else((14,6,2,2),):
            g,pr=solve(M,sp,d['i']) if M else ([],True); n=[sum(p[0]//10==t for p in g) for t in(1,2,3,4)]; f=n==list(sp)
            if f and sp[0]>6:   # tier 1's two types as evenly as can be
                for cap in range(-(-sp[0]//2),sp[0]):
                    h,_=solve(M,sp,d['i'],types={17:cap,18:cap},limit=20)
                    if len(h)==24: g=h; break
            r[' '.join(map(str,sp))]=dict(fits=f,proved=pr,got=n,pick=[[int(v) if i!=5 else round(v,2) for i,v in enumerate(p)] for p in g])
        o[f'{W} {fall}'+('' if cut else ' nocut')]=r
    json.dump(o,open(f'{_q[3]}/c{s}.json','w')); print(s,round(time.time()-t0),{w:([v[f'tier{t}'][0] for t in(1,2,3,4)],[v[q]['got'] for q in v if ' ' in q],sum(v['first8'].values())) for w,v in o.items()})
