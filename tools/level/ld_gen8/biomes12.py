# LD-BIOME-1 on the open 12 km land (LD-GIANT-3). Like biomes.py, with: a storm coast; far tier 1, the mountain foot and tier 3 split in two; bent borders; shares that the seed moves within limits; no patch grows past CAP where another choice exists; the bosses lie in order of the walk
# LDGEN2_DATA=<folder with n_<seed>.bin/.edge> python biomes12.py <cache> <seeds...>
import sys,json; _c=sys.argv; import biomes; from biomes import *
biomes.SITE=480; BEND=(.38,.30,.12); CAP=64; COAST=450; FOOT=2300   # m; ha: a round patch 900 m across; m from the land's edge; m from the top
NAMES={11:'Valley floor',12:'Open slopes',13:'Low ridges',14:'Far valleys',15:'Far hills',16:'Storm coast',21:'Mountain foot',22:'Upper valleys',23:'High ridges',24:'Broken foot',31:'High basins',32:'High walls',41:'High shelves',42:'Dark crown'}; BOSS=(11,23,31,41); FIRST=(800,1300); STEP=1.5; FROM=(0,1900,3200,5000); ROOMS=((0,500,600,1e6),(0,500,300,1e6),(0,300,300,1e6),(0,300,150,1e6),(0,150,150,1e6))   # the first boss's walk; each boss at least STEP times as far as the one before and at least FROM; ROOMS = how much farther it may lie, the first set that puts boss 4 on the giant and on foot, else the first that has it on foot; biomes.NAMES=NAMES
def noise(d,s,wave,k):   # smooth noise, about -1 to 1, its bumps wave m wide
    from scipy.ndimage import map_coordinates; n=int(d['n']*d['cell']/wave)+4; g=np.random.default_rng(7000+50*s+k).uniform(-1,1,(n,n)); return map_coordinates(g,[d['Z'].ravel()/wave+1,d['X'].ravel()/wave+1],order=3).reshape(d['L'].shape)
def bend(d,s,k): A=biomes.SITE; return BEND[0]*A*noise(d,s,A,k)+BEND[1]*A*noise(d,s,A/2.6,k+1)+BEND[2]*A*noise(d,s,A/6,k+2)
def areas(d,s):   # like biomes.sites, but the ground is bent before it is cut, so no border is straight
    A=biomes.SITE; e=dict(d); e['X']=(d['X'].reshape(d['L'].shape)+bend(d,s,0)).ravel(); e['Z']=(d['Z'].reshape(d['L'].shape)+bend(d,s,3)).ravel(); return sites(e,s)
def shares(s,k,K):   # the seed moves each share of a group by up to 30 % up or down before they are made to add up to 1
    w=np.random.default_rng(9000+50*s+k).uniform(.7,1.3,K); return w/w.sum()
def give(m,q,score,use,classes,ha,w):   # areas from low to high get the classes by the shares w; an area that would make a patch over CAP takes its next best class
    n=np.bincount(q[m],minlength=q.max()+1)*ha; ok=np.flatnonzero(use&(n>0)); out=np.zeros(len(n),int)
    if len(ok)==0: return out
    o=ok[np.argsort(score[ok],kind='stable')]; c=np.zeros(len(n)); c[o]=(np.cumsum(n[o])-n[o]/2)/n[o].sum(); mid=np.cumsum(w)-w/2; off=lambda i:abs(c[i]-mid)/w
    qq=np.where(m,q,-1); E=set()
    for a,b in((qq[:-1],qq[1:]),(qq[:,:-1],qq[:,1:])): t=(a!=b)&(a>=0)&(b>=0); E|=set(zip(a[t].tolist(),b[t].tolist()))
    N={}; [ (N.setdefault(a,set()).add(b),N.setdefault(b,set()).add(a)) for a,b in E]
    for i in sorted(o.tolist(),key=lambda i:(min(off(i)),i)):   # the clearest areas first
        best=None
        for k in np.argsort(off(i)):
            seen={i}; st=[i]; z=0
            while st:
                j=st.pop(); z+=n[j]
                for v in N.get(j,()):
                    if v not in seen and out[v]==classes[k]: seen.add(v); st.append(v)
            if z<=CAP: best=(z,classes[k]); break
            if best is None or z<best[0]: best=(z,classes[k])
        out[i]=best[1]
    return out
def unstraight(B,k,most=190):   # where a border inside a tier still runs straight for more than `most` metres, its middle is pushed about 28 m aside; again until none is left
    from border_straight import runs; n=B.shape[0]; c=12000/1224
    for t in range(1,5):
        for turn in range(120):
            R=[r for r in runs(np.where(k==t,B,0),k==t) if r[0]>most]; done=[]
            if not R: break
            for _,_,a,e in R:   # a, e = x, y of the ends
                m=((a[0]+e[0])/2,(a[1]+e[1])/2)
                if any(np.hypot(m[0]-u[0],m[1]-u[1])<14 for u in done): continue
                done.append(m); v=np.array([-(e[1]-a[1]),e[0]-a[0]],float); v*=(28/c)/np.hypot(*v)*(1 if (len(done)+turn)%2 else -1)*(1 if turn<40 else 1.2+.4*np.sin(turn)); y0,x0=max(0,int(m[1])-10),max(0,int(m[0])-10); y,x=np.mgrid[y0:min(n,y0+21),x0:min(n,x0+21)]
                w=np.exp(-((x-m[0])**2+(y-m[1])**2)/(2*(30/c)**2)); yy=np.clip((y+w*v[1]).round().astype(int),0,n-1); xx=np.clip((x+w*v[0]).round().astype(int),0,n-1); new=np.where((k[y,x]==t)&(k[yy,xx]==t),B[yy,xx],B[y,x]); B[y,x]=new
        else: print('still straight in tier',t,len(R),round(R[0][0]))
    return B
def split(d,s):
    k=tier_of(d); q=areas(d,s); R=rel(d); L=d['L']; ha=d['cell']**2/1e4; pk=np.hypot(d['X'].reshape(k.shape)-d['S']['peak'][0],d['Z'].reshape(k.shape)-d['S']['peak'][1]); edge=EDT(np.pad(L,1))[1:-1,1:-1]*d['cell']; B=np.zeros(k.shape,'i2'); S=d['sl'].reshape(k.shape)
    def mean(m,v): n=np.bincount(q[m],minlength=q.max()+1); return np.bincount(q[m],v[m],minlength=len(n))/np.maximum(n,1)
    m=k==1; co=mean(m,edge)<COAST; far=~co&(mean(m,np.minimum(d['t'],1e5))>=FAR); r=mean(m,R); B[m]=(np.where(co,16,0)+give(m,q,r,far,(14,15),ha,shares(s,0,2))+give(m,q,r,~far&~co,(11,12,13),ha,shares(s,1,3)))[q[m]]
    m=k==2; foot=mean(m,pk)<=FOOT; B[m]=(give(m,q,mean(m,S),foot,(21,24),ha,shares(s,2,2))+give(m,q,mean(m,R),~foot,(22,23),ha,shares(s,3,2)))[q[m]]
    m=k==3; B[m]=give(m,q,mean(m,S),np.ones(q.max()+1,bool),(31,32),ha,shares(s,4,2))[q[m]]
    m=k==4; B[m]=give(m,q,mean(m,S),np.ones(q.max()+1,bool),(41,42),ha,shares(s,5,2))[q[m]]
    by,bx=np.indices(k.shape); lim=k.shape[0]-1; by=np.clip(by+(40*noise(d,s,170,11)/d['cell']).round().astype(int),0,lim); bx=np.clip(bx+(40*noise(d,s,170,12)/d['cell']).round().astype(int),0,lim)   # small patches go to a neighbour along a bent line too
    for t in(1,2,3,4):
        small=np.zeros(k.shape,bool)
        for b in [b for b in NAMES if b//10==t]: lab,_=label(B==b,np.ones((3,3))); z=np.bincount(lab.ravel())*ha; small|=(B==b)&(z[lab]<MIN)
        ok=(k==t)&~small; I=EDT(~ok,return_distances=False,return_indices=True); B=np.where(small,B[I[0][by,bx],I[1][by,bx]],B)
    return k,unstraight(B,k)
def bosses(d,B):
    p=d['S']['peak']; c=d['cell']; T=[place(d,B,R) for R in ROOMS]; on=[o for o in T if all(v and v['foot'] for v in o.values())]; high=[o for o in on if np.hypot(o[4]['heart'][1]*c-p[0],o[4]['heart'][0]*c-p[1])<=3000]; return (high or on or T)[0]
def place(d,B,ROOM):   # each boss has a band of the walk, set by the boss before it; its heart is the deepest spot of its biome in that band, on foot where there is one of 100 m; bosses 3 and 4 stand within 3 km of the top where such a spot exists
    c=d['cell']; o={}; g=np.hypot(d['X'].reshape(B.shape)-d['S']['peak'][0],d['Z'].reshape(B.shape)-d['S']['peak'][1])<=3000
    last=0
    for n,b in enumerate(BOSS):
        lo=max(FROM[n],np.ceil(STEP*last)) if n else FIRST[0]; hi=lo+ROOM[n] if n else FIRST[1]; e=EDT(np.pad(B==b,1))[1:-1,1:-1]*c; best=None
        for m in((g&(d['k']==1),) if b>=30 else ())+(d['k']==1,d['k']>=1):
            v=np.where(m&(d['t']>=lo)&(d['t']<hi),e,0)
            if v.max()>=100: i=np.unravel_index(v.argmax(),v.shape); best=dict(heart=[int(i[0]),int(i[1])],deep=round(float(e[i])),walk=round(float(d['t'][i])),up=round(float(d['up'][i])),foot=bool(d['k'][i]==1)); break
        o[b//10]=best; last=best['walk'] if best else lo/STEP
    return o
def run(F,s):
    d=field('n',s); k,B=split(d,s); T=d['L'].sum(); A=d['cell']**2/1e6; o=dict(seed=s,land=round(float(T*A),1),tier=[round(float((k==v).sum()*A),1) for v in range(1,5)],start=[int(v) for v in d['i']],start_in=int(B[d['i']]),peak=[int(d['S']['peak'][1]/d['cell']),int(d['S']['peak'][0]/d['cell'])],sub={})
    near=np.hypot(d['X'].reshape(k.shape)-d['S']['peak'][0],d['Z'].reshape(k.shape)-d['S']['peak'][1])<=2600; o['t4_giant']=round(float(((k==4)&near).sum()/max(1,(k==4).sum())*100))
    for b in NAMES: p=pats(d,B,b); o['sub'][b]=dict(km2=round(float((B==b).sum()*A),2),n=len(p),big=sum(q['ha']>=28 for q in p),patches=p)
    o['boss']=bosses(d,B); ends={b:min((p for p in o['sub'][b]['patches'] if p['ha']>=28 and p['walk']>=800),key=lambda p:p['walk'],default=None) for b in(11,12,13,14)}; ends={b:p['heart'] for b,p in ends.items() if p}; o['ends']=ends; o['rail']=rail(d,ends); np.savez_compressed(f'{F}/b{s}.npz',B=B,k=k,up=d['up'].astype('f4'),L=d['L']); json.dump(o,open(f'{F}/b{s}.json','w'))
    print(s,'tiers',o['tier'],'t4 on giant',o['t4_giant'],'start in',o['start_in'],{b:(v['km2'],v['n'],v['big'],v['patches'][0]['ha'] if v['n'] else 0) for b,v in o['sub'].items()},'boss',{t:(p and (p['deep'],p['walk'],p['up'],p['foot'])) for t,p in o['boss'].items()},'rail',{b:{x:y for x,y in v.items() if x!='line'} for b,v in o['rail'].items()},flush=True)
if __name__=='__main__':
    for s in _c[2:]: run(_c[1],int(s))
