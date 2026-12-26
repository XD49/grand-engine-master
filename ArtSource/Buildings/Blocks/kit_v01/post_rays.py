# Rays into the rebel post, counting hits on the back of a face. From this folder: blender -b --factory-startup -P post_rays.py
import sys,os; sys.dont_write_bytecode=True; sys.path.insert(0,os.getcwd()); import kit,modules as md,random
from mathutils import Vector as V; from mathutils.bvhtree import BVHTree; from collections import Counter
G=md.rebel_post().G; F=kit.build(G); vs,fs=[],[]
for f in F: i=len(vs); vs+=f[0]; fs.append(tuple(range(i,i+len(f[0]))))
t=BVHTree.FromPolygons(vs,fs); R=random.Random(1); xs=[k[0] for k in G]; ys=[k[1] for k in G]; C=Counter(); ex={}; n=0
def nr(p):
    r=V((0,0,0))
    for i in range(1,len(p)-1): r+=(V(p[i])-V(p[0])).cross(V(p[i+1])-V(p[0]))
    return r.normalized()
N=[nr(f[0]) for f in F]
P=[V((k[0]+.5+R.uniform(-.3,.3),k[1]+.5+R.uniform(-.3,.3),k[2]+1.65)) for k in G if G[k][0]=="Panel" and all((k[0],k[1],k[2]+i) not in G for i in (1,2))]
P+=[V((R.uniform(min(xs)-6,max(xs)+7),R.uniform(min(ys)-6,max(ys)+7),1.6)) for _ in range(400)]
P=[p for p in P if tuple(int(c//1) for c in p) not in G]
for p in P:
    for _ in range(200):
        d=V((R.gauss(0,1),R.gauss(0,1),R.gauss(0,.5))).normalized(); q,_n,i,_d=t.ray_cast(p,d)
        if i is None: continue
        n+=1; a=N[i].dot(d)
        if a>1e-3: k=(F[i][3],F[i][2],F[i][1]); C[k]+=1; ex.setdefault(k,[]).append((tuple(round(c,2) for c in q),round(a,2),tuple(round(c,1) for c in p),tuple(round(c,1) for c in N[i])))
print("P",n,sum(C.values()))
for k,c in C.most_common(14): print("P",k,c,ex[k][:2])
