# BIOME-LAYERS-1, layer 2: the six phenomena, laid over the geography map of geo.py. No chance; the seed makes the land and tilts the coal. LANDS=<folder with d<seed>.pkl>
from geo import *; from scipy.ndimage import binary_dilation as BD,binary_closing as BC
PH={1:'Burning ground',2:'Clear ice lakes',3:'Iron ridges',4:'Dead air hollows',5:'Geyser fields',6:'Lightning crown'}
UPKM=100             # this many m above the start count as one km farther
NEAR=1000            # m: nothing nearer, measured to the edge of the area
FIRST=(1200,1600)    # m: the middle of the first place
ZONE=(2,4,6)         # km, height counted
SHARE={1:(.04,.03,.03,0,0,0),2:(.06,.03,.06,.05,.05,0),3:(.05,.02,.07,.05,.09,.12)}   # how the 10, 25 and 40 % are divided between the six, in the order of PH
FROM={1:0,2:0,3:2,4:3,5:4,6:5}   # km, height counted: the nearest each may lie
SIZE={0:15,1:20,2:35,3:60}; CROWNHA=120; LEASTHA=10   # ha: how large one area may grow, on the crown larger, and the smallest that counts
GAP=120; SAME=900    # m between two areas; m between the middles of two areas of the same kind
BED,THICK,DIP=150,12,(.03,.06)   # coal: m of height between two seams; m over and under a seam where it shows; how much a seam falls, m per m
def coal(f,s):   # seams are flat sheets under the whole land, tilted by the seed. Where the ground cuts through one, coal lies open
    g=np.random.default_rng(4100+s); a=g.uniform(0,2*np.pi); k=g.uniform(*DIP); o=g.uniform(0,BED); I=np.indices(f['L'].shape)*f['C']; q=f['up']-(I[0]*np.sin(a)+I[1]*np.cos(a))*k-o; near=np.abs((q+BED/2)%BED-BED/2)
    return (near<=THICK)&f['L'],dict(falls_towards=round(float(np.degrees(np.arctan2(-np.cos(a),-np.sin(a)))%360)),dip_pct=round(k*100,1))
def ground(f,B,s):   # where each may lie, and how well each spot suits it
    C=f['C']; L=f['L']; h,st,sh,rel=f['h'],f['steep'],f['shel'],f['rel']; seam,info=coal(f,s); part=mean(seam.astype(float),L,200,C); lab,n=label(f['wet']); z=np.bincount(lab.ravel())*C*C/1e4; z[0]=0; big=(z[lab]>=3); ice=mean(big.astype(float),L,150,C); size=np.zeros(L.shape); D,I=EDT(~big,return_indices=True); size=z[lab[tuple(I)]]
    hill=np.isin(B,(1,3,4,8,9))&(h>=10)&(h<CROWN)
    M={1:hill&(part>=.18),2:np.isin(B,(2,7))&(D*C<=80),3:(B==4),4:(B==6),5:np.isin(B,(2,3,7))&(h<LOW)&(st<=17)&(f['water']<=1000),6:(np.isin(B,(10,11))|(B==4)&(h>=CROWN))&(sh<SHELT+4)}
    V={1:part,2:ice+size/40,3:rel/40-sh/40,4:-rel/40+sh/40,5:-st/14-f['water']/1400,6:h/100-sh/20}
    for p in M: M[p]=BC(np.pad(M[p],4),np.ones((3,3)),iterations=3)[4:-4,4:-4]&L; M[p]=BD(M[p],iterations=3)&L if p in(3,4,6) else M[p]
    return M,{p:mean(v,L,150,C) for p,v in V.items()},seam,info
def place(f,B,st,s,away=None):   # away=(cell, m): the best spot of the first place keeps this far from that cell, as from the mother's gate
    C=f['C']; ha=C*C/1e4; L=f['L']; M,V,seam,info=ground(f,B,s); I=np.indices(L.shape); R=np.hypot(I[0]-st[0],I[1]-st[1])*C; F_=R/1000+np.maximum(f['h']-f['h'][st],0)/UPKM; Zn=np.digitize(F_,ZONE); Zn[(R<ZONE[0]*1000)]=0
    O=np.zeros(L.shape,int); A=[]; free=L&(R>=NEAR); far={p:np.full(L.shape,1e9) for p in PH}; dead={p:np.zeros(L.shape,bool) for p in PH}
    def grow(p,i,top,m): # the ground of kind p that hangs together with i, nearest first, up to top ha
        r=2.2*np.sqrt(top*1e4/np.pi)/C; b=tuple(slice(max(0,int(v-r)-1),int(v+r)+2) for v in i); q=np.hypot(I[0][b]-i[0],I[1][b]-i[1]); lab,_=label(m[b]&(q<=r)); v=lab[i[0]-b[0].start,i[1]-b[1].start]; w=(lab==v)&(v>0); v_=V[p][b]; d=np.where(w,q-70/C*np.clip((v_-v_[w].mean())/(v_[w].std()+1e-6),-2,2),1e9); d[i[0]-b[0].start,i[1]-b[1].start]=-1e6; n=int(top/ha); cut=np.partition(d.ravel(),min(n,d.size-1))[min(n,d.size-1)]; w&=d<cut; lab,_=label(w); w=(lab==lab[i[0]-b[0].start,i[1]-b[1].start])&w; o=np.zeros(L.shape,bool); o[b]=w; return o
    def put(p,w,i,z):
        nonlocal free; O[w]=p; free&=EDT(~w)*C>GAP; far[p]=np.minimum(far[p],np.hypot(I[0]-i[0],I[1]-i[1])*C); a=np.argwhere(w); c=a.mean(0); A.append(dict(kind=PH[p],no=p,zone=z,at=[int(v) for v in i],middle=[round(float(v)) for v in c],ha=round(float(w.sum()*ha),1),from_start_m=round(float(np.hypot(*(c-st))*C)),nearest_edge_m=round(float(R[w].min())),height_counted_km=round(float(F_[w].mean()),1),up=round(float(f['up'][w].mean())),lands={NAME[b]:round(float((B[w]==b).mean()*100)) for b in NAME if (B[w]==b).mean()>=.05}))
    def one(p,m,z,top):
        m=m&M[p]&free; c=m&(far[p]>=SAME)&~dead[p]
        while c.any():
            i=np.unravel_index(np.where(c,V[p],-1e9).argmax(),L.shape); w=grow(p,i,top,m)
            if w.sum()*ha>=LEASTHA: put(p,w,i,z); return w.sum()*ha
            dead[p]|=w; dead[p][i]=True; c&=~dead[p]
        return 0
    best=[]   # the first place: the land picks between the two mildest. The one with more of its ground in one piece there wins
    for p in(1,2):
        m=(R>=NEAR)&(R<=FIRST[1]+100)&M[p]; c=m&(R>=FIRST[0])&(R<=FIRST[1])
        if away: c&=np.hypot(I[0]-away[0][0],I[1]-away[0][1])*C>=away[1]
        if c.any(): i=np.unravel_index(np.where(c,V[p],-1e9).argmax(),L.shape); best.append((round(grow(p,i,200,m).sum()*ha,1),-p,i,grow(p,i,SIZE[0],m)))
    first=[(PH[-b[1]],b[0]) for b in best]; b=max(best,key=lambda b:b[:2]); put(-b[1],b[3],b[2],0); short={}
    for z in(1,2,3):
        T=((Zn==z)&L); need={p:SHARE[z][p-1]*T.sum()*ha for p in PH}; got={p:0. for p in PH}; m={p:T&(F_>=FROM[p]) for p in PH}; stop=set(); goal=sum(need.values())
        while sum(got.values())<goal and len(stop)<6:   # the kind that is farthest behind its share goes next; what one cannot fill, the others take
            c=[p for p in PH if p not in stop and SHARE[z][p-1]>0]; 
            if not c: break
            p=min(c,key=lambda p:got[p]/need[p]); r=one(p,m[p],z,min(CROWNHA if p==6 else SIZE[z],goal-sum(got.values())+LEASTHA)); got[p]+=r
            if not r: stop.add(p)
        short[z]={PH[p]:[round(need[p]/100,2),round(got[p]/100,2)] for p in PH if need[p]}
    return O,A,dict(first=first,asked_and_got_km2=short,coal=info),R,F_,Zn,seam
