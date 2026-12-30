# FOREST-RULE-1: the dead tree forest and the start in it, from the game's own river net (origin/survival/land-12k-1), with nothing of the other tools.
# python forest_rule.py <folder with g_<seed>.bin> <seed> [wind, degrees it comes from, 315]   (g_ files: forest_net.sh)
import sys,struct,numpy as np
from scipy.ndimage import uniform_filter,gaussian_filter,distance_transform_edt as EDT,label,shift,maximum_filter,minimum_filter
LOW=95; SHELT=8; COAST=450; CLIFF=36; WATER,FLAT=260,17; HOLLOW,DEEP=-30,17; RIDGE=22; CRUMB=5; LEAST,ROUND=100,28; IN,GENTLE,WALK=80,20,42; PASS=((17,2000,100),(17,3000,100),(25,3000,28),(1e9,1e9,0)); RIVER,DRY,LEE=85,60,10; DRAIN=2.5e5; PAD=42
def net(p):
    b=open(p,'rb').read(); n,C,_,sx,sz,_=struct.unpack('<ififfi',b[:24]); H,W,A,E=[np.frombuffer(b,'<f4',n*n,24+4*n*n*k).reshape(n,n).astype(float) for k in range(4)]
    return dict(n=n,C=C,sx=sx,sz=sz,H=H,W=W,L=E>0,river=EDT(A<DRAIN)*C)
def mean(a,L,m,C): w=int(round(m/C))|1; return uniform_filter(np.where(L,a,0.),w)/np.maximum(uniform_filter(L.astype(float),w),1e-6)
def big(m,C): lab,k=label(m); z=np.bincount(lab.ravel(),minlength=k+1)*C*C/1e4; z[0]=0; return lab,z
def facts(g,wind=315):
    C,L=g['C'],g['L']; top=g['H']+g['W']; i=(int(g['sz']//C)+PAD,int(g['sx']//C)+PAD); up=top-np.median(top[i[0]-3:i[0]+4,i[1]-3:i[1]+4]); gz,gx=np.gradient(top,C); sl=np.degrees(np.arctan(np.hypot(gx,gz)))
    f=dict(g,home=i,up=up,sl=sl,steep=mean(sl,L,100,C),h=mean(up,L,200,C)); f['rel']=mean(up,L,100,C)-mean(up,L,1000,C); hs=uniform_filter(np.where(L,up,-90),int(round(50/C))|1); s=0.
    for db in(-15,0,15):
        a=np.radians(wind+db); m=np.full(hs.shape,-90.)
        for r in range(4,int(600/C)+1,4): q=shift(hs,(-r*np.cos(a),-r*np.sin(a)),order=0,mode='nearest'); m=np.maximum(m,np.degrees(np.arctan2(q-hs-2,r*C)))
        s=s+m
    f['shel']=mean(s/3,L,100,C); lab,z=big((g['W']>.05)&L,C); f['water']=EDT(~(z[lab]>=.5))*C; f['edge']=EDT(np.pad(L,1))[1:-1,1:-1]*C; lab,_=label((sl<=WALK)&L,np.ones((3,3))); f['foot']=lab==lab[i]; return f
TESTS=[('coast',lambda f,e:f['edge']<=COAST),('cliff',lambda f,e:f['steep']>=CLIFF),('flats',lambda f,e:(f['h']<LOW)&(f['water']<=WATER)&(f['steep']<=FLAT)),('hollow',lambda f,e:(f['rel']<=HOLLOW)&(f['shel']>=DEEP)),('ridge',lambda f,e:(f['rel']>=RIDGE)&(f['shel']<SHELT)),('high',lambda f,e:f['h']>=LOW),('open',lambda f,e:f['shel']<SHELT-e)]
def rule(f,e=0):   # the first test that says yes keeps the forest out
    why=np.zeros(f['L'].shape,int)
    for k in range(len(TESTS),0,-1): why[TESTS[k-1][1](f,e)]=k
    return np.where(f['L'],why,-1)
def tidy(f,why):   # each spot takes the kind that has most of the ground round it; then, twice, pieces under 5 ha take the nearest kind that is not such a piece
    L,C=f['L'],f['C']; K=range(len(TESTS)+1); B=np.stack([gaussian_filter((why==k).astype('f4'),45/C) for k in K]).argmax(0); B[~L]=-1
    for _ in range(2):
        bad=np.zeros(L.shape,bool)
        for k in K: lab,z=big(B==k,C); bad|=(B==k)&(z[lab]<CRUMB)
        I=EDT(~(L&~bad),return_distances=False,return_indices=True); B=np.where(bad,B[tuple(I)],B)
    return B
def forest(f):
    for e in range(40):
        F=tidy(f,rule(f,e))==0; _,z=big(F,f['C'])
        if z.sum()>=LEAST and z.max()>=ROUND: return F,e
def rough(f,m=60): r=int(m/f['C']); z,x=np.ogrid[-r:r+1,-r:r+1]; q=z*z+x*x<=r*r; t=f['H']+f['W']; return maximum_filter(t,footprint=q)-minimum_filter(t,footprint=q)
def start(f,F):   # passes: most height inside 60 m, metres from the middle of the land, least size of the patch in ha. The first pass with an answer wins; in it the largest patch wins; in it the flattest spot
    C,L=f['C'],f['L']; mid=np.argwhere(L).mean(0); lab,z=big(F,C); D=EDT(np.pad(F,1))[1:-1,1:-1]*C; I=np.indices(L.shape); R=np.hypot(I[0]-mid[0],I[1]-mid[1])*C; ro=rough(f)
    ok=F&f['foot']&(f['steep']<=GENTLE)&(D>=IN)&(f['shel']>=LEE)&(f['river']>=RIVER)&(EDT(f['W']<=0)*C>DRY)
    for n,(most,near,ha) in enumerate(PASS):
        for j in np.argsort(-z,kind='stable'):
            q=(lab==j)&ok&(ro<=most)&(R<=near)
            if z[j]>max(ha,0) and q.any(): i=np.unravel_index(np.where(q,ro,1e9).argmin(),q.shape); return dict(i=tuple(map(int,i)),ha=float(z[j]),deep=float(D[i]),mid=float(R[i]),rough=float(ro[i]),river=float(f['river'][i]),pas=n+1)
xz=lambda f,i:(round((i[1]+.5-PAD)*f['C']-f['sx']),round((i[0]+.5-PAD)*f['C']-f['sz']))
if __name__=='__main__':
    f=facts(net(f'{sys.argv[1]}/g_{sys.argv[2]}.bin'),float(sys.argv[3]) if len(sys.argv)>3 else 315); F,e=forest(f); lab,z=big(F,f['C']); q=start(f,F); print('seed',sys.argv[2],'forest',round(z.sum()),'ha,',round(100*F.sum()/f['L'].sum(),1),'% of the land,',(z>0).sum(),'patches, largest',round(z.max()),'ha, shelter limit eased',e,'deg; start',xz(f,q['i']),q)
