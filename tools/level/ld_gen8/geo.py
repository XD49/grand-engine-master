# BIOME-GEO-1: each spot gets its biome from facts of the land only. No chance; the seed only makes the land. LANDS=<folder with d<seed>.pkl>
import os,pickle,numpy as np
from scipy.ndimage import uniform_filter,gaussian_filter,distance_transform_edt as EDT,label,shift
def mean(a,L,m,C): w=int(round(m/C))|1; return uniform_filter(np.where(L,a,0.).astype(float),w)/np.maximum(uniform_filter(L.astype(float),w),1e-6)
def facts(s,wind=315,reach=600):
    d=pickle.load(open(os.environ['LANDS']+f'/d{s}.pkl','rb')); L=d['L']; C=d['cell']; up=d['up'].astype(float); h=np.where(L,up,-90)
    f=dict(d=d,L=L,C=C,up=up,k=d['k'],t=d['t']); f['steep']=mean(d['sl'],L,100,C); f['h']=mean(up,L,200,C); f['rel']=mean(up,L,100,C)-mean(up,L,1000,C)
    b=np.radians(wind); uz,ux=np.cos(b),np.sin(b)   # towards where the wind comes from; +z is up on the map
    hs=mean(h,np.ones_like(L),50,C); S_=np.full(h.shape,-90.)
    for db in(-15,0,15):
        a=b+np.radians(db); m=np.full(h.shape,-90.)
        for r in range(4,int(reach/C)+1,4):
            q=shift(hs,(-r*np.cos(a),-r*np.sin(a)),order=0,mode='nearest'); m=np.maximum(m,np.degrees(np.arctan2(q-hs-2,r*C)))
        S_=m if db==-15 else S_+m
    f['shel']=mean(S_/3,L,100,C)
    w=(d['icethick']>.05)&L; lab,n=label(w); z=np.bincount(lab.ravel())*C*C/1e4; z[0]=0; f['wet']=z[lab]>=.5; f['water']=EDT(~f['wet'])*C; f['edge']=EDT(np.pad(L,1))[1:-1,1:-1]*C; return f
NAME={1:'Dead tree forest',2:'Frozen river and lake flats',3:'Open snowfield',4:'Bare ridges',5:'Cliffs and scree',6:'Drift hollows',7:'Storm coast',8:'Sheltered high slopes',9:'Open high slopes',10:'Crown basins',11:'Crown shelves'}
LOW,CROWN=95,286      # m above home: the height steps of tier 2 and tier 4, as they are today
CLIFF=36              # degrees, mean over 100 m
SHELT=8               # degrees: how high the land stands up towards the wind within 600 m, as seen from the spot
WATER,FLAT=260,17     # m from ice of 0.5 ha or more; degrees
HOLLOW,DEEP=(-30,17)  # m under the mean of the land 1 km round; sheltered more than this: wind-blown snow drops here
RIDGE,BARE=22,8       # m over the mean of the land 1 km round; sheltered less than this
COAST=450             # m from the edge of the land
CRUMB=5; LEAST,ROUND=100,28   # ha: smaller patches join the neighbour; the guarantee, 1 km2 and one patch as big as a circle 600 m across
def raw(f,e):   # e: how far the guarantee has eased a rule, 0 = not at all
    g=lambda b:e.get(b,0); h,st,sh,rel=f['h'],f['steep'],f['shel'],f['rel']; low=h<LOW; B=np.where(h>=CROWN,np.where(sh>=SHELT-g(10)+g(11),10,11),np.where(low,np.where(sh>=SHELT-g(1)+g(3),1,3),np.where(sh>=SHELT-g(8)+g(9),8,9)))
    B[(rel>=RIDGE-3*g(4))&(sh<BARE+g(4))]=4; B[(rel<=HOLLOW+3*g(6))&(sh>=DEEP-g(6))]=6
    B[low&(f['water']<=WATER+30*g(2))&(st<=FLAT+g(2))]=2; B[st>=CLIFF-g(5)]=5; B[f['edge']<=COAST]=7; B[~f['L']]=0; return B
def tidy(f,B):   # each spot takes what most of the ground round it is (about 60 m), then crumbs join their neighbour
    L,C=f['L'],f['C']; v=np.stack([gaussian_filter((B==b).astype('f4'),45/C) for b in NAME]); B=np.where(L,v.argmax(0)+1,0)
    for _ in range(2):
        bad=np.zeros(L.shape,bool)
        for b in NAME: lab,n=label(B==b); z=np.bincount(lab.ravel())*C*C/1e4; bad|=(B==b)&(z[lab]<CRUMB)
        I=EDT(~(L&~bad),return_distances=False,return_indices=True); B=np.where(bad,B[tuple(I)],B)
    return B
def patches(f,B,b): lab,n=label(B==b); z=np.bincount(lab.ravel(),minlength=n+1)*f['C']**2/1e4; z[0]=0; return lab,z
def geo(f):
    e={}; first=None
    for _ in range(40):
        B=tidy(f,raw(f,e)); short=[b for b in NAME if (lambda z:z.sum()<LEAST or z.max()<ROUND)(patches(f,B,b)[1])]; first=short if first is None else first
        if not short: break
        for b in short: e[b]=e.get(b,0)+1
    return B,e,first,short
def start(f,B,near=2000):   # the largest forest patch with a deep spot within 2 km of the middle of the land; the start is its deepest gentle walkable spot
    L,C=f['L'],f['C']; m=np.argwhere(L).mean(0); lab,z=patches(f,B,1); D=EDT(np.pad(lab>0,1))[1:-1,1:-1]*C; ok=(f['k']==1)&(f['steep']<=20); I=np.indices(L.shape); R=np.hypot(I[0]-m[0],I[1]-m[1])*C
    for j in np.argsort(-z):
        q=np.where((lab==j)&ok&(R<=near),D,0)
        if q.max()>=100: i=np.unravel_index(q.argmax(),L.shape); return tuple(map(int,i)),float(z[j]),float(D[i]),float(R[i])
