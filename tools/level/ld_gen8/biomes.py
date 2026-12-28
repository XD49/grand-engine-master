# LD-BIOME-1: the four tiers of the massif land, tiers 1 and 2 split into sub-biomes by rule. No chance: the seed only moves the places.
# LDGEN2_DATA=<folder with m_<seed>.bin/.edge> python biomes.py <cache folder> <seeds...>   writes <cache>/b<seed>.npz and b<seed>.json
import sys,os,json; _b=sys.argv; import sizes; from sizes import *; from scipy.ndimage import uniform_filter,label,distance_transform_edt as EDT
SITE=700; FAR=4500; MIN=5   # an area is about 700 m wide; far = 4.5 km on foot; a patch under 5 ha joins its neighbour
NAMES={11:'Valley floor',12:'Open slopes',13:'Low ridges',14:'Far low land',21:'Mountain foot',22:'Upper valleys',23:'High ridges',30:'Tier 3',40:'Tier 4'}; BOSS=(14,23,30,40)
def pads(d): return (d['n']-1224)//2   # rows of cells the 1308 grid adds on each side of the 12 km square. The chance numbers inside the square stay what they were on the 1224 grid
def rim(d,wave): return int(np.ceil(pads(d)*d['cell']/wave))+1 if pads(d) else 0
def wider(g,m,seed):   # m more rows of random numbers round g
    if not m: return g
    o=np.random.default_rng(seed).uniform(-1,1,(g.shape[0]+2*m,g.shape[1]+2*m)); o[m:-m,m:-m]=g; return o
def sites(d,s):   # one point in every 700 m square, moved by the seed, and each cell's nearest point
    from scipy.spatial import cKDTree; p=pads(d); m=int((d['n']-2*p)*d['cell']/SITE)+2; r=np.random.default_rng(1000+s).random((m,m,2)); u=rim(d,SITE); r=np.stack([wider(r[...,j]*2-1,u,1100+s+500*j)/2+.5 for j in(0,1)],-1) if u else r; g=np.arange(-u,m+u)+p*d['cell']/SITE; P=np.stack([(g[None,:]+.15+.7*r[...,0])*SITE,(g[:,None]+.15+.7*r[...,1])*SITE],-1).reshape(-1,2)
    return cKDTree(P).query(np.c_[d['X'].ravel(),d['Z'].ravel()])[1].reshape(d['L'].shape)
def rel(d):   # height over the mean of the land 1 km round: below = valley, above = ridge
    w=int(1000/d['cell'])|1; L=d['L'].astype(float); return d['up']-uniform_filter(np.where(d['L'],d['up'],0.),w)/np.maximum(uniform_filter(L,w),1e-6)
def split(d,s):
    k=tier_of(d); q=sites(d,s); R=rel(d); pk=np.hypot(d['X'].reshape(k.shape)-d['S']['peak'][0],d['Z'].reshape(k.shape)-d['S']['peak'][1]); B=np.where(k==3,30,np.where(k==4,40,0)).astype('i2')
    def by(m): n=np.bincount(q[m],minlength=q.max()+1); return n,lambda v:np.bincount(q[m],v[m],minlength=len(n))/np.maximum(n,1)
    def rank(n,v,use,cuts): # areas sorted from valley to ridge, cut at equal shares of the ground
        o=np.flatnonzero(use&(n>0)); o=o[np.argsort(v[o])]; c=(np.cumsum(n[o])-n[o]/2)/n[o].sum(); r=np.zeros(len(n),int); r[o]=np.digitize(c,cuts); return r
    m=k==1; n,mean=by(m); far=mean(d['t'])>=FAR; r=rank(n,mean(R),~far,(1/3,2/3)); B[m]=np.where(far,14,11+r)[q[m]]
    m=k==2; n,mean=by(m); foot=mean(pk)<=2300; r=rank(n,mean(R),~foot,(1/2,)); B[m]=np.where(foot,21,22+r)[q[m]]
    ha=d['cell']**2/1e4
    for t in(1,2):   # crumbs join the nearest larger patch of the same tier
        small=np.zeros(k.shape,bool)
        for b in [b for b in NAMES if b//10==t]: lab,_=label(B==b,np.ones((3,3))); z=np.bincount(lab.ravel())*ha; small|=(B==b)&(z[lab]<MIN)
        ok=(k==t)&~small; I=EDT(~ok,return_distances=False,return_indices=True); B=np.where(small,B[tuple(I)],B)
    return k,B
def pats(d,B,b):
    c=d['cell']; ha=c*c/1e4; lab,n=label(B==b,np.ones((3,3))); z=np.bincount(lab.ravel(),minlength=n+1)*ha; z[0]=0; o=[]; e=EDT(np.pad(B==b,1))[1:-1,1:-1]*c
    for j in np.flatnonzero(z>=MIN): i=np.unravel_index(np.where(lab==j,e,0).argmax(),B.shape); o.append(dict(ha=round(float(z[j]),1),heart=[int(i[0]),int(i[1])],deep=round(float(e[i])),walk=round(float(d['t'][i])),up=round(float(d['up'][i])),foot=bool(d['k'][i]==1)))
    return sorted(o,key=lambda p:-p['ha'])
def rail(d,ends,G=.06):   # the cheapest line for a train: steps steeper than 6 % cost a lot more, as cuts, banks and bridges do
    from scipy.sparse.csgraph import dijkstra; from scipy.sparse import coo_matrix; H=uniform_filter(d['H'],5); ix,no,r,c,w=cross.edges(d['L'],H); h=H.ravel()[ix]; g=np.abs(h[r]-h[c])/np.maximum(w,1); D,P=dijkstra(coo_matrix((w*(1+25*np.maximum(0,g-G)/G),(r,c)),shape=(len(ix),)*2).tocsr(),directed=False,indices=no[d['i']],return_predecessors=True); o={}
    for b,i in ends.items():
        j=no[tuple(i)]; q=[j]
        while P[q[-1]]>=0: q.append(P[q[-1]])
        q=np.array(q[::-1]); z,x=np.divmod(ix[q],d['n']); L=np.hypot(np.hypot(np.diff(x),np.diff(z))*d['cell'],0); y=h[q]; f=np.arange(0,L.sum(),50); y5=np.interp(f,np.r_[0,L.cumsum()],y); gg=np.abs(np.diff(y5))/50
        o[b]=dict(km=round(float(L.sum()/1000),1),straight=round(float(np.hypot(x[-1]-x[0],z[-1]-z[0])*d['cell']/1000),1),rise=round(float(y[-1]-y[0])),climb=round(float(np.maximum(np.diff(y5),0).sum())),drop=round(float(np.maximum(-np.diff(y5),0).sum())),steep=round(float((gg>G).mean()*100)),line=[[int(a),int(b_)] for a,b_ in zip(z[::6],x[::6])])
    return o
def run(F,s):
    d=field('m',s); k,B=split(d,s); T=d['L'].sum(); A=d['cell']**2/1e6; o=dict(seed=s,land=round(float(T*A),1),tier=[round(float((k==v).sum()*A),1) for v in range(1,5)],start=[int(v) for v in d['i']],start_in=int(B[d['i']]),peak=[int(d['S']['peak'][1]/d['cell']),int(d['S']['peak'][0]/d['cell'])],sub={})
    for b in NAMES: p=pats(d,B,b); o['sub'][b]=dict(km2=round(float((B==b).sum()*A),2),n=len(p),big=sum(q['ha']>=30 for q in p),patches=p)
    o['boss']={b//10:(max(o['sub'][b]['patches'],key=lambda q:q['deep']) if o['sub'][b]['n'] else None) for b in BOSS}
    ends={b:o['sub'][b]['patches'][0]['heart'] for b in(11,12,13,14) if o['sub'][b]['n']}; o['rail']=rail(d,ends); np.savez_compressed(f'{F}/b{s}.npz',B=B,k=k,up=d['up'].astype('f4'),L=d['L']); json.dump(o,open(f'{F}/b{s}.json','w'))
    print(s,'tiers',o['tier'],'start in',o['start_in'],{b:(v['km2'],v['n'],v['big'],v['patches'][0]['ha'] if v['n'] else 0) for b,v in o['sub'].items()},'boss',{t:(p and (p['ha'],p['deep'],p['walk'],p['up'],p['foot'])) for t,p in o['boss'].items()},'rail',{b:{x:y for x,y in v.items() if x!='line'} for b,v in o['rail'].items()},flush=True)
if __name__=='__main__':
    for s in _b[2:]: run(_b[1],int(s))
