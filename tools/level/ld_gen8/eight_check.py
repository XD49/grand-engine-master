# LD-GIANT-6: counts the finished maps apart from the rule that made them. Walks are found again with their own path search. LANDS=<pickles> python eight_check.py <cache with b<seed>> <out.json> <seeds...>
import sys,json; _k=sys.argv; import open_draw; from open_draw import way as walk,reach; from biomes12 import *; from scipy.spatial import cKDTree
F_,out,R=_k[1],_k[2],[]
for s in map(int,_k[3:]):
    d=field('n',s); B=np.load(f'{F_}/b{s}.npz')['B']; o=json.load(open(f'{F_}/b{s}.json')); c=d['cell']; W=reach((d['sl'].reshape(B.shape)<=42)&d['L'],d['i']); sp={int(b):tuple(v['spot']) for b,v in o['eight'].items()}; BS=tuple(sorted(sp))   # LD-DAUGHTERS-24: every daughter that stands, 117 and 217 are the second and third The Cut
    top=np.argwhere(W); p=d['S']['peak']; top=tuple(top[np.hypot(top[:,0]*c-p[1],top[:,1]*c-p[0]).argmin()])   # the ground on foot nearest the tower
    P={b:np.array(walk(d,sp[b])) for b in(17,27,37,47)}; P[50]=np.array(walk(d,top)); T={k:cKDTree(v) for k,v in P.items()}; al=cKDTree(np.concatenate(list(P.values()))); r=dict(seed=s,places={})
    for b in BS:
        m=B==b; l,n=label(m&W); q=np.argwhere(m); r['places'][b]=dict(walkable=round(float((m&W).sum()/m.sum()*100)),joined=round(float((l==l[sp[b]]).sum()/m.sum()*100)) if l[sp[b]] else 0,from_any_walk=round(float(al.query(sp[b])[0]*c)),edge_from_any_walk=round(float(al.query(q)[0].min()*c)),from_summit_walk=round(float(T[50].query(sp[b])[0]*c)),from_37_walk=round(float(T[37].query(sp[b])[0]*c)))
    K={b:cKDTree(np.argwhere(B==b)) for b in BS}; r['nearest_edges']=round(min(float(K[a].query(K[b].data)[0].min()*c) for a in BS for b in BS if a<b)); r['nearest_middles']=round(min(float(np.hypot(*np.subtract(sp[a],sp[b]))*c) for a in BS for b in BS if a<b)); r['same_tier_edges']=round(min(float(K[b].query(K[b+1].data)[0].min()*c) for b in(17,27,37,47))); r['foot_ends_from_tower']=round(float(np.hypot(top[0]*c-p[1],top[1]*c-p[0]))); R.append(r); print(r,flush=True)
json.dump(R,open(out,'w'))
