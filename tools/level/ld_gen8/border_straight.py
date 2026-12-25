# LD-BIOME-1: the longest straight run on the borders between sub-biomes. A run is straight while the border stays within TOL of the line between its ends.
# Borders inside a tier and borders between tiers are counted apart: the second kind is the land's own height and walk line.
# python border_straight.py <cache with b<seed>.npz> <out.json> <seeds...>
import sys,json; import numpy as np, contourpy
C=12000/1224; TOL=10.
def runs(B,L):   # L = where a border counts; it breaks where a neighbour cell is not in L
    best=[]
    P=np.pad(B,1)
    for b in np.unique(B[B>0]):
        for q in contourpy.contour_generator(z=(P==b).astype(float)).lines(.5):
            if len(q)<12: continue
            i=np.clip(q.round().astype(int)-1,0,B.shape[0]-1); sea=np.zeros(len(q),bool)
            for a in(-1,0,1):
                for c in(-1,0,1): sea|=~L[np.clip(i[:,1]+a,0,B.shape[0]-1),np.clip(i[:,0]+c,0,B.shape[1]-1)]
            p=q*C; a=0
            while a<len(p)-2:
                e=a+2; ok=a+1
                while e<len(p) and not sea[e]:
                    d=p[e]-p[a]; n=np.hypot(*d)
                    if n<1e-6 or np.abs(np.cross(d,p[a:e+1]-p[a])/n).max()>TOL: break
                    ok=e; e+=1
                if not sea[a]: best.append((float(np.hypot(*(p[ok]-p[a]))),int(b),i[a].tolist(),i[ok].tolist()))
                a+=2
    return sorted(best,reverse=True)
if __name__=='__main__':
    o=[]
    for s in sys.argv[3:]:
        z=np.load(f'{sys.argv[1]}/b{s}.npz'); L=z['L']; T=np.where(z['B']>0,z['B']//10,0); R=[runs(np.where(T==k,z['B'],0),T==k) for k in np.unique(T[T>0])]; r=sorted(sum(R,[]),reverse=True); t=runs(T,L); n=sum(x[0]>200 for x in r); o.append(dict(seed=int(s),longest_m=round(r[0][0]),over_200=n,runs=len(r),biome=r[0][1],cell=r[0][2],tier_border_longest_m=round(t[0][0]))); print(o[-1],[(round(x[0]),x[1]) for x in r[:200:40]],flush=True)
    json.dump(o,open(sys.argv[2],'w'),indent=1)
