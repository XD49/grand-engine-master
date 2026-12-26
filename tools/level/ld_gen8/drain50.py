# LD-SOUND-LAND-1 a: does the finished land still drain, after home's circle and the eight daughters' squares were made level? Counts only, changes nothing
# LDGEN2_DATA=<land dumps n_N.bin, .edge> python drain50.py <biome cache> <out.json> <seeds...>
import sys,json,heapq,struct,os,numpy as np
from scipy.ndimage import label,binary_dilation
LAKE=.4; DIR=os.environ['LDGEN2_DATA']; EIGHT=np.ones((3,3))
def land(s):
    b=open(f'{DIR}/n_{s}.bin','rb').read(); N,c,has,sx,sz,o=struct.unpack_from('<ififfi',b,0); a=[np.frombuffer(b,'<f4',N*N,24+k*N*N*4).reshape(N,N).astype(float) for k in range(3)]
    land.out=divmod(o,N); return N,c,(int(sz/c),int(sx/c)),*a,np.fromfile(f'{DIR}/n_{s}.edge','<f4').reshape(N,N)>0
def flood(H,L):   # the height water stands at: it leaves anywhere at the land's edge. A cell with F above H is under water when every hollow is full
    N=H.shape[1]; h=H.ravel().tolist(); F=list(h); done=(~L).ravel().tolist(); q=[(h[i],i) for i in np.flatnonzero((~L&binary_dilation(L,EIGHT)).ravel()).tolist()]; heapq.heapify(q); pop,push=heapq.heappop,heapq.heappush; D=(-N-1,-N,-N+1,-1,1,N-1,N,N+1)
    while q:
        f,i=pop(q)
        for d in D:
            j=i+d
            if done[j]: continue
            done[j]=True; v=h[j]; v=v if v>f else f; F[j]=v; push(q,(v,j))
    return np.array(F).reshape(H.shape)
def hollows(m,dep,c,at=None):   # joined patches of m: where, how deep, how large
    lab,n=label(m,EIGHT); o=[]
    for k in range(1,n+1):
        z=np.argwhere(lab==k); w=dep[lab==k]; o.append(dict(at=[int(v) for v in z[w.argmax()]],deep=round(float(w.max()),2),m2=round(len(z)*c*c)))
    return sorted(o,key=lambda e:-e['deep'])
if __name__=='__main__':
    out={}
    for s in map(int,sys.argv[3:]):
        N,c,st,H,W,A,L=land(s); F=flood(H,L); d0=np.where(L,F-H,0); J=json.load(open(f'{sys.argv[1]}/near{s}.json'))
        dry=(d0>=LAKE)&(W<=0); new=hollows(dry,d0,c); zz,xx=np.indices(H.shape); dh=np.hypot(zz-st[0],xx-st[1])*c
        # sorted by cause: the river mouth's plug (water stands at the plain's height, 0), home's circle (within 250 m of home), the rest
        lab,_=label(dry,EIGHT); mouth=np.zeros(H.shape,bool); homes=mouth.copy(); other=mouth.copy(); oz,ox=land.out; plug=bool(L[oz,ox] and d0[oz,ox]>=LAKE)
        hole=label((d0>=.01),EIGHT)[0]; hole=(hole==hole[oz,ox]) if plug else mouth
        for k in range(1,lab.max()+1):
            m=lab==k; (mouth if (m&hole).any() else homes if dh[m].min()<250 else other)[m]=True
        eight=json.load(open(f'{sys.argv[1]}/b{s}.json'))['eight']; R=os.environ.get('RAILS',os.environ['S']+'/fsn32')+f'/f{s}.json'
        cls=dict(plug=plug,plug_deep=round(float(d0[oz,ox]),1) if plug else 0,hole_deep=round(float(d0[hole].max()),1) if plug else 0,hole_ha=round(hole.sum()*c*c/1e4,1),hole_dry_ha=round(mouth.sum()*c*c/1e4,1),hole_spots=[int(b) for b,e in eight.items() if hole[tuple(e['spot'])]],hole_daughters=[e['b'] for e in J if hole[tuple(e['at'])]],hole_home_m=round(float(dh[hole].min())) if plug else None,
            home=[dict(e,m=round(float(dh[tuple(e['at'])]))) for e in hollows(homes,d0,c)],home_near=round(float(dh[homes].min())) if homes.any() else None,other=hollows(other,d0,c),into_home_hollow_ha=round(float(A[homes].max())/1e4,1) if homes.any() else 0)
        # the eight squares, 5 x 5 cells (49 m, the least the grid can show of 40 m), made level at their mean height
        G=H.copy(); pads=[]
        for e in J: z,x=e['at']; w=np.s_[z-2:z+3,x-2:x+3]; G[w]=H[w].mean(); pads.append((e['b'],w,z,x))
        F1=flood(G,L); d1=np.where(L,F1-G,0); r=[]
        for b,w,z,x in pads:
            near=np.zeros(H.shape,bool); near[max(z-20,0):z+21,max(x-20,0):x+21]=True; add=near&(d1>=LAKE)&(d0<LAKE)&(W<=0); lake=float(W[w].max())
            r.append(dict(b=b,at=[z,x],water=round(float(d1[w].max()),2),before=round(float(d0[w].max()),2),lake=round(lake,2),new_m2=round(add.sum()*c*c),new_deep=round(float(d1[add].max()),2) if add.any() else 0.,flow_ha=round(float(A[w].max())/1e4 if A.max()>1e5 else float(A[w].max()),1),climb=round(float(np.ptp(H[w])),1)))
        out[s]=dict(**cls,mismatch=round(float(np.abs(np.where(W>0,W-d0,0)).max()),2),lakes=int(label(W>0,EIGHT)[1]),stuck=int((~np.isfinite(F)&L).sum()),pads=r)
        print(s,cls,'| squares under water 0.1 m+',[(p['b'],p['water'],p['before'],p['new_m2']) for p in r if p['water']>=.1],flush=True)
    json.dump(out,open(sys.argv[2],'w'))
