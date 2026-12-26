# LD-DENSITY-1: 16 and 32 daughters by the same rules as the 24 (daughter_place.py, 35 degrees). python density_place.py <bio> <spots folder with 'off'> <folder of daughter_place.py> <out> <seed>
# The 24 are not picked anew: they are read from daughter_place.py. Where a split does not fit, the most that fits is kept
import sys,json,time; _d=sys.argv; from daughter_place import *
MORE=((8,4,2,2),(18,8,3,3),(20,8,2,2))   # 14/6/2/2 made smaller, and larger in two ways. No tier can go under 2, because every type must be there
s=int(_d[5]); t0=time.time(); d,k,F,D=setup(_d[1],_d[2],s); n=d['n']; V=fields(d); P=pool(d,k,F,D); R={}
for f,lim,L_ in(('C',GENTLE,compounds()),('F',35.,fortresses())):
    U=np.unique(np.concatenate([p[6][f] for p in P if f=='F' or p[0] not in FORT])); b_,w_,i_,_=stand(V,n,U,L_,lim); R[f,lim]=[np.full(n*n,np.inf,'f4'),np.full(n*n,-1),np.zeros((n*n,8),'f4')]
    for a,v in zip(R[f,lim],(b_,w_,i_)): a[U]=v
o,_=picks(P,R,n,35.,GENTLE); M=model(d,o); kinds={(p[0],p[3],p[4]):p for p in o}; old=json.load(open(f'{_d[3]}/f{s}.json'))['35']; out={sp:dict(fits=old[sp]['fits'],pick=old[sp]['pick']) for sp in('14 6 2 2',)}
for sp in MORE:
    g,_=solve(M,sp,d['i']); c=[sum(p[0]//10==t for p in g) for t in(1,2,3,4)]
    if c==list(sp):   # wide ground is a compound, as in daughter_place.py
        h,_=solve(M,sp,d['i'],cost=lambda P:np.array([.03*kinds[int(p[0]),int(p[3]),int(p[4])][8] for p in P]),gap=.0004,limit=60); g=h if len(h)==sum(sp) else g
    out[' '.join(map(str,sp))]=dict(fits=c==list(sp),got=c,pick=[[int(p[0]),int(p[3]),int(p[4]),int(p[7]),*kinds[int(p[0]),int(p[3]),int(p[4])][8:]] for p in g])
json.dump(out,open(f'{_d[4]}/p{s}.json','w')); print(s,{q:v.get('got',v['fits']) for q,v in out.items()},round(time.time()-t0))
