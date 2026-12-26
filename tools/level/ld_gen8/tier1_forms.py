# LD-LOOK-1: landforms of tier 1 that could look unlike The Cut and Still Lake: under a bare rock wall, on top of one, a river fork, a field of knolls. forms4(d) gives each in its own measure for every cell. A higher number = a clearer case
import numpy as np; from scipy.ndimage import uniform_filter,maximum_filter,gaussian_filter,convolve,label
from landform import shift,A16
ROCK=42; BRANCH=150e4; KNOLL=12   # degrees: steeper ground holds no snow; m2 each river of a fork must drain, less is a dry ravine in the game; m a knoll must stand over the ground 60 m round it
def face(d,down):   # m of bare rock straight behind her (down=False) or straight below her (down=True), 30 to 180 m away, as wide as 45 degrees of her view, with level ground under her. The other side: open ground in front, or no higher ground behind her, so that she stands on the skyline
    c=d['cell']; H=np.where(d['L'],d['up'],-5).astype('f4'); s=d['sl'].reshape(H.shape); flat=uniform_filter(s.astype('f4'),7); R=[]; F=[]; g_=-1 if down else 1
    for a in A16:
        q=[(int(round(r*np.cos(a)/c)),int(round(r*np.sin(a)/c))) for r in np.arange(30,186,c)]; g=np.zeros(H.shape,'f4'); p=shift(H,*q[0]); ps=shift(s,*q[0])>=ROCK
        for u in q[1:]: h=shift(H,*u); st=shift(s,*u)>=ROCK; g+=np.where(st|ps,np.maximum(0,g_*(h-p)),0); p,ps=h,st
        R.append(g); F.append(shift(H,int(round(250*np.cos(a)/c)),int(round(250*np.sin(a)/c)))-H)
    R=np.stack(R); F=np.stack(F); m=np.minimum(np.minimum(R,np.roll(R,1,0)),np.roll(R,-1,0)); other=np.max([np.roll(F,-8+j,0) for j in(-2,-1,0,1,2)],0); v=np.where(other<=(15 if down else 12),m,-999.); return v.max(0)-np.maximum(0,flat-14)*6,v.argmax(0)
def fork(d):   # m of dry ground between two rivers 200 m above the spot where they meet. She stands on the point between them
    c=d['cell']; A=d['A']; L=d['L']; o=np.full(A.shape,-999.,'f4'); W=np.full(A.shape,0,'i1'); n=A.shape[0]; K=[(a,b) for a in(-1,0,1) for b in(-1,0,1) if a or b]
    def up(z,x,seen,far=20):   # up a river, always along the branch that drains the most
        q=[(z,x)]
        for _ in range(far):
            z,x=q[-1]; e=[(A[z+a,x+b],z+a,x+b) for a,b in K if 0<=z+a<n and 0<=x+b<n and A[z+a,x+b]<A[z,x] and (z+a,x+b) not in seen]
            if not e or max(e)[0]<BRANCH*.6: break
            q.append(max(e)[1:]); seen.add(q[-1])
        return q
    for z,x in np.argwhere(L&(A>=2*BRANCH)&(d['k']>0)):
        if min(z,x)<2 or max(z,x)>n-3: continue
        e=sorted([(A[z+a,x+b],z+a,x+b) for a,b in K if BRANCH<=A[z+a,x+b]<A[z,x]],reverse=True)
        if len(e)<2: continue
        best=[f for f in e[1:] if e[0][0]+f[0]<=A[z,x]*1.02]
        if not best: continue
        s={(z,x),e[0][1:],best[0][1:]}; p=up(*e[0][1:],s); q=up(*best[0][1:],s)
        if min(len(p),len(q))<15: continue
        p,q=np.array(p[14:20]).mean(0),np.array(q[14:20]).mean(0); w=float(np.hypot(*(p-q))*c); m=((p+q)/2+np.array([z,x]))/2; i=tuple(m.round().astype(int))
        for a in(-3,0,3):
            for b in(-3,0,3):
                if 0<=i[0]+a<n and 0<=i[1]+b<n: o[i[0]+a,i[1]+b]=max(o[i[0]+a,i[1]+b],min(w,400)-abs(a)-abs(b))
    return o,W
def knolls(d):   # how many knolls stand within 250 m of her, times 10
    c=d['cell']; H=gaussian_filter(np.where(d['L'],d['up'],-5).astype('f4'),1); a=np.arange(12)*np.pi/6; ring=np.median(np.stack([shift(H,int(round(60*np.cos(q)/c)),int(round(60*np.sin(q)/c))) for q in a]),0); worst=np.sort(np.stack([shift(H,int(round(60*np.cos(q)/c)),int(round(60*np.sin(q)/c))) for q in a]),0)[9]; t=(H==maximum_filter(H,9))&(H-worst>=KNOLL*.5)&(H-ring>=KNOLL)&d['L']; r=int(250/c); z,x=np.mgrid[-r:r+1,-r:r+1]; from scipy.signal import fftconvolve; n=fftconvolve(t.astype('f4'),(np.hypot(z,x)<=r).astype('f4'),mode='same'); flat=uniform_filter(d['sl'].reshape(H.shape).astype('f4'),7); return (10*np.round(n)-np.maximum(0,flat-15)*2).astype('f4'),t
def forms4(d): return dict(wall=face(d,False)[0],top=face(d,True)[0],fork=fork(d)[0],knolls=knolls(d)[0])
