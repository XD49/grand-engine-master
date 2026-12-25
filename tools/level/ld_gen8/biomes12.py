# LD-BIOME-1 on the open 12 km land (LD-GIANT-3). Like biomes.py, with four changes: a storm coast; far tier 1 split in two; no patch grows past CAP where another choice exists; the bosses lie in order of the walk
# LDGEN2_DATA=<folder with n_<seed>.bin/.edge> python biomes12.py <cache> <seeds...>
import sys,json; _c=sys.argv; import biomes; from biomes import *
biomes.SITE=650; CAP=177; COAST=450   # ha: a round patch 1.5 km across; m from the land's edge
NAMES={11:'Valley floor',12:'Open slopes',13:'Low ridges',14:'Far valleys',15:'Far hills',16:'Storm coast',21:'Mountain foot',22:'Upper valleys',23:'High ridges',30:'Tier 3',40:'Tier 4'}; BOSS=(11,23,30,40); BAND=((1000,2500),(2500,4000),(4000,5500),(5500,1e6)); biomes.NAMES=NAMES
def give(m,q,score,use,classes,ha):   # areas from low to high get the classes in equal shares; an area that would make a patch over CAP takes its next best class
    n=np.bincount(q[m],minlength=q.max()+1)*ha; ok=np.flatnonzero(use&(n>0)); out=np.zeros(len(n),int)
    if len(ok)==0: return out
    o=ok[np.argsort(score[ok],kind='stable')]; c=np.zeros(len(n)); c[o]=(np.cumsum(n[o])-n[o]/2)/n[o].sum(); K=len(classes); mid=(np.arange(K)+.5)/K
    qq=np.where(m,q,-1); E=set()
    for a,b in((qq[:-1],qq[1:]),(qq[:,:-1],qq[:,1:])): t=(a!=b)&(a>=0)&(b>=0); E|=set(zip(a[t].tolist(),b[t].tolist()))
    N={}; [ (N.setdefault(a,set()).add(b),N.setdefault(b,set()).add(a)) for a,b in E]; S=set(o.tolist())
    for i in sorted(S,key=lambda i:(min(abs(c[i]-mid)),i)):   # the clearest areas first
        best=None
        for k in np.argsort(abs(c[i]-mid)):
            seen={i}; st=[i]; z=0
            while st:
                j=st.pop(); z+=n[j]
                for v in N.get(j,()):
                    if v not in seen and out[v]==classes[k]: seen.add(v); st.append(v)
            if best is None or z<best[0]: best=(z,classes[k]) if best is None or best[0]>CAP else best
            if z<=CAP: best=(z,classes[k]); break
        out[i]=best[1]
    return out
def split(d,s):
    k=tier_of(d); q=sites(d,s); R=rel(d); L=d['L']; ha=d['cell']**2/1e4; pk=np.hypot(d['X'].reshape(k.shape)-d['S']['peak'][0],d['Z'].reshape(k.shape)-d['S']['peak'][1]); edge=EDT(np.pad(L,1))[1:-1,1:-1]*d['cell']; B=np.where(k==3,30,np.where(k==4,40,0)).astype('i2')
    def mean(m,v): n=np.bincount(q[m],minlength=q.max()+1); return np.bincount(q[m],v[m],minlength=len(n))/np.maximum(n,1)
    m=k==1; co=mean(m,edge)<COAST; far=~co&(mean(m,np.minimum(d['t'],1e5))>=FAR); r=mean(m,R); B[m]=(np.where(co,16,0)+give(m,q,r,far,(14,15),ha)+give(m,q,r,~far&~co,(11,12,13),ha))[q[m]]
    m=k==2; foot=mean(m,pk)<=2300; B[m]=(np.where(foot,21,0)+give(m,q,mean(m,R),~foot,(22,23),ha))[q[m]]
    for t in(1,2):
        small=np.zeros(k.shape,bool)
        for b in [b for b in NAMES if b//10==t]: lab,_=label(B==b,np.ones((3,3))); z=np.bincount(lab.ravel())*ha; small|=(B==b)&(z[lab]<MIN)
        ok=(k==t)&~small; I=EDT(~ok,return_distances=False,return_indices=True); B=np.where(small,B[tuple(I)],B)
    return k,B
def bosses(d,B):   # each boss has a band of the walk from the start; its heart is the deepest spot of its biome in that band, on foot where there is one of 100 m
    c=d['cell']; o={}
    for b,(lo,hi) in zip(BOSS,BAND):
        e=EDT(np.pad(B==b,1))[1:-1,1:-1]*c; best=None
        for m in(d['k']==1,d['k']>=1):
            v=np.where(m&(d['t']>=lo)&(d['t']<hi),e,0)
            if v.max()>=100: i=np.unravel_index(v.argmax(),v.shape); best=dict(heart=[int(i[0]),int(i[1])],deep=round(float(e[i])),walk=round(float(d['t'][i])),up=round(float(d['up'][i])),foot=bool(d['k'][i]==1)); break
        o[b//10]=best
    return o
def run(F,s):
    d=field('n',s); k,B=split(d,s); T=d['L'].sum(); A=d['cell']**2/1e6; o=dict(seed=s,land=round(float(T*A),1),tier=[round(float((k==v).sum()*A),1) for v in range(1,5)],start=[int(v) for v in d['i']],start_in=int(B[d['i']]),peak=[int(d['S']['peak'][1]/d['cell']),int(d['S']['peak'][0]/d['cell'])],sub={})
    near=np.hypot(d['X'].reshape(k.shape)-d['S']['peak'][0],d['Z'].reshape(k.shape)-d['S']['peak'][1])<=2600; o['t4_giant']=round(float(((k==4)&near).sum()/max(1,(k==4).sum())*100))
    for b in NAMES: p=pats(d,B,b); o['sub'][b]=dict(km2=round(float((B==b).sum()*A),2),n=len(p),big=sum(q['ha']>=28 for q in p),patches=p)
    o['boss']=bosses(d,B); ends={b:min((p for p in o['sub'][b]['patches'] if p['ha']>=28 and p['walk']>=800),key=lambda p:p['walk'],default=None) for b in(11,12,13,14)}; ends={b:p['heart'] for b,p in ends.items() if p}; o['ends']=ends; o['rail']=rail(d,ends); np.savez_compressed(f'{F}/b{s}.npz',B=B,k=k,up=d['up'].astype('f4'),L=d['L']); json.dump(o,open(f'{F}/b{s}.json','w'))
    print(s,'tiers',o['tier'],'t4 on giant',o['t4_giant'],'start in',o['start_in'],{b:(v['km2'],v['n'],v['big'],v['patches'][0]['ha'] if v['n'] else 0) for b,v in o['sub'].items()},'boss',{t:(p and (p['deep'],p['walk'],p['up'],p['foot'])) for t,p in o['boss'].items()},'rail',{b:{x:y for x,y in v.items() if x!='line'} for b,v in o['rail'].items()},flush=True)
if __name__=='__main__':
    for s in _c[2:]: run(_c[1],int(s))
