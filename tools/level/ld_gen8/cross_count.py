# LD-TIERS-1 items 8 and 9, the counts. python cross_count.py <folder with rN_dist.npz> <out.json> <seeds...>
import sys,json,os; import numpy as np
from scipy.ndimage import label,map_coordinates
C=4; EIGHT=np.ones((3,3)); SPEED=2.175; HB=(95,191,286); DB=(1500,3000,4500)   # walkSpeed 1.5 x walkSpeedMul 1.45 in MoveSettings.asset on survival/sleeper-1, m a second
LADDERS={'low':((1000,60),(2000,120),(3000,180)),'middle':((1500,95),(3000,191),(4500,286)),'high':((2000,120),(4000,240),(5500,360))}
NEAR=((1000,95),(1800,191),(2500,286))   # straight-line steps
WAY=('north','north-east','east','south-east','south','south-west','west','north-west')
def load(F,s): return dict(np.load(f'{F}/r{s}_dist.npz'))
def tiers(d,lad,t=None):   # rule AND: the highest tier whose distance AND height both hold
    t=d['t'] if t is None else t; k=np.where(d['L'],1,0).astype('i1')
    for n,(a,h) in enumerate(lad): k[d['L']&(t>=a)&(d['up']>=h)]=n+2
    return k
def cells(d): return np.where(d['L'],np.digitize(d['up'],HB)*4+np.digitize(d['t'],DB),-1)
def patches(d,m,T):   # patches of 1 hectare or more
    lab,n=label(m,EIGHT); z=np.bincount(lab.ravel(),minlength=n+1)*C*C/1e4; z[0]=0; big=np.flatnonzero(z>=1); r=dict(share=round(float(m.sum()/T*100),2),km2=round(float(m.sum()*C*C/1e6),2),n=len(big),n10=int((z>=10).sum()))
    if len(big)==0: return r|dict(largest=0,way='-',walk=None,hand=None),lab,0
    b=int(z.argmax()); zz,xx=np.nonzero(lab==b); q=np.degrees(np.arctan2(xx.mean()*C-d['st'][0],zz.mean()*C-d['st'][1]))%360; ok=(z>=1)[lab]; f=ok&(d['k']==1); h=ok&(d['k']==2); mn=lambda v:round(float(d['t'][v].min()/SPEED/60),1) if v.any() else None
    fl=(lab==b)&(d['k']==1); return r|dict(largest=round(float(z[b]/100),2),bearing=round(float(q)),way=WAY[int((q+22.5)//45)%8],walk=mn(f),hand=mn(h),walk_largest=mn(fl),foot=round(float((m&(d['k']==1)).sum()/max(m.sum(),1)*100))),lab,b
def sight(d,target,below,rng,no=1500,nt=60):   # from how much of the ground below can he see any of 60 points spread over the patch. His eyes 1.7 m up; no fog, no trees
    H=d['up'].astype('f4'); a=np.argwhere(target); b=np.argwhere(below); top=a[H[target].argmax()]
    a=np.vstack([top,a[rng.choice(len(a),min(nt-1,len(a)),replace=False)]]); b=b[rng.choice(len(b),min(no,len(b)),replace=False)]; seen=np.zeros(len(b),bool); near=np.full(len(b),1e9); r=np.zeros(len(b),bool)
    for j,q in enumerate(a):
        D=np.hypot(*(b-q).T)*C; n=max(2,int(D.max()/8)); f=np.linspace(0,1,n)[1:-1]; h0=H[tuple(b.T)]+1.7; h1=H[tuple(q)]+1.; v=np.ones(len(b),bool)
        for g in np.array_split(f,max(1,len(f)//64)):
            i=np.flatnonzero(v)
            if len(i)==0: break
            P=b[i][:,None,:]+(q-b[i])[:,None,:]*g[None,:,None]; hh=map_coordinates(H,[P[...,0],P[...,1]],order=1); ray=h0[i][:,None]+(h1-h0[i])[:,None]*g[None]; far=(g[None]*D[i][:,None]>6)&((1-g[None])*D[i][:,None]>6); v[i]=~((hh>ray+.1)&far).any(1)
        seen|=v; near=np.where(v,np.minimum(near,D),near)
    e=near[seen]; return dict(seen=round(float(seen.mean()*100)),half=round(float(np.median(e))) if len(e) else None,far=round(float(np.percentile(e,95))) if len(e) else None,within1=round(float((seen&(near<=1000)).mean()*100)))
def one(F,s):
    d=load(F,s); L=d['L']; T=L.sum(); g=np.arange(L.shape[0])*C; X,Z=np.meshgrid(g,g); st=np.hypot(X-d['st'][0],Z-d['st'][1]); rng=np.random.default_rng(1); at=lambda p:(int(p[1]/C),int(p[0]/C)); r=dict(seed=s)
    c=cells(d); r['cells']=[[round(float((c==h*4+k).sum()/T*100),2) for k in range(4)] for h in range(4)]; r['cellp']=[[patches(d,c==h*4+k,T)[0] for k in range(4)] for h in range(4)]
    r['foot']=[[round(float(((c==h*4+k)&(d['k']==1)).sum()/max((c==h*4+k).sum(),1)*100)) for k in range(4)] for h in range(4)]
    r['peak']=[int(c[at(d['peak'])]),round(float(d['t'][at(d['peak'])])),round(float(st[at(d['peak'])]))]; r['seat']=[int(c[at(d['seat'])]),round(float(d['t'][at(d['seat'])])),round(float(st[at(d['seat'])]))]
    m=np.hypot(X-d['peak'][0],Z-d['peak'][1])<700; r['mount']={int(k):round(float((c[m]==k).mean()*100)) for k in np.unique(c[m])}
    # how the storm cuts the rings: of the ground at that straight distance from the start, how much lies inside the storm; and how far the storm is in 8 directions
    r['cut']=[round(float((L&(st>=a)&(st<a+1000)).sum()*C*C/(np.pi*((a+1000)**2-a*a))*100)) for a in range(0,6000,1000)]; an=np.degrees(np.arctan2(X-d['st'][0],Z-d['st'][1]))%360
    r['storm']=[round(float(st[L&(np.abs((an-q*45+180)%360-180)<3)].max())) for q in range(8)]; r['maxwalk']=round(float(d['t'][L&(d['k']==1)].max())); r['ringway']=[[round(float((L&(np.digitize(d['t'],DB)==k)&(((an+22.5)//45).astype(int)%8==q)).sum()/max(1,(L&(np.digitize(d['t'],DB)==k)).sum())*100)) for q in range(8)] for k in range(4)]
    r['and']={}
    for n,lad in LADDERS.items():
        k=tiers(d,lad); q=[]
        for v in range(1,5):
            p,lab,b=patches(d,k==v,T)
            if v>1 and b and n=='middle': p['sight']=sight(d,lab==b,k==v-1,rng); p['sight_all']=sight(d,lab==b,(k>0)&(k<v),rng)
            q.append(p)
        r['and'][n]=q
    k=tiers(d,LADDERS['middle'],st); r['straight']=[patches(d,k==v,T)[0] for v in range(1,5)]
    k=tiers(d,NEAR,st); r['straight_near']=[patches(d,k==v,T)[0] for v in range(1,5)]
    return r
if __name__=='__main__':
    out=[]
    for s in sys.argv[3:]: out.append(one(sys.argv[1],int(s))); print(s,json.dumps(out[-1]['and']['middle'])[:900],flush=True); json.dump(out,open(sys.argv[2],'w'))
