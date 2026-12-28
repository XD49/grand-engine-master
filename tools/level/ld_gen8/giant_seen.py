# LD-GIANT-2: how big the mountain stands on the skyline, from the start and from 400 places on low ground. LDGEN2_DATA=<net dumps> python giant_seen.py <out.json> name_seed ...
import sys,json; A=sys.argv; sys.argv=[A[0],'','','']; from check8 import *
O={}
for nm in A[2:]:
    n,s=nm.split('_'); d=load8(n,s); c=d['cell']; T=np.maximum(d['H'],d['ice']); U=T-d['h0']; N=d['N']; a=np.radians(np.arange(0,360,.5)); r=[10.]
    while r[-1]<7600: r.append(r[-1]+max(5,r[-1]*.004))
    r=np.array(r); px,pz=d['S']['peak']
    def look(x,z):
        q=[(z+np.outer(r,np.sin(a)))/c-.5,(x+np.outer(r,np.cos(a)))/c-.5]; h=map_coordinates(T,q,order=1,mode='constant',cval=-500); e=np.degrees(np.arctan((h-map_coordinates(T,[[z/c-.5],[x/c-.5]],order=1)[0]-1.7)/r[:,None])); k=e.argmax(0); hh=h[k,np.arange(len(a))]-d['h0']; m=hh>=286; run=np.maximum.accumulate(e,0); v=(e>=run)&(h-d['h0']>=286)
        return float(np.where(m,e[k,np.arange(len(a))],0).max()),float(m.sum()*.5),float((h-d['h0'])[v].max()) if v.any() else 0.
    rg=np.random.default_rng(4); q=np.argwhere(d['land']&(U<95.4)&(d['sl']<20)); q=q[rg.choice(len(q),400,False)]; P=np.array([look((x+.5)*c,(z+.5)*c) for z,x in q]); b=look(*d['start'])
    O[nm]=dict(start=[round(v,1) for v in b],high_deg=round(float(np.median(P[:,0])),1),wide_deg=round(float(np.median(P[:,1]))),sees600=round(float((P[:,2]>=600).mean()*100)),sees286=round(float((P[:,2]>=286).mean()*100))); print(nm,O[nm],flush=True)
json.dump(O,open(A[1],'w'),indent=1)
