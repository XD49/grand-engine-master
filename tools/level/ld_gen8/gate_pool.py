# LD-TIERS-1: closes every best place of every tier again and counts all eight tiers against it. Needs S=<folder with tier/rN_0.bin and tier/fix/rN.json>. python gate_pool.py <seeds>
import sys,os,json; A=sys.argv; sys.argv=[A[0],'','','']; sys.path.insert(0,'tools/level/ld_gen8')
from tiers import *; S=os.environ['S']; O={}
for s in map(int,A[1:]):
    d=land(S+'/tier',f'r{s}'); o=json.load(open(f'{S}/tier/fix/r{s}.json'))[f'r{s}']; H=d['H']-d['h0']; L=d['L']; ed=np.linspace(0,o['top'],9); yy,xx=np.mgrid[-K:K+1,-K:K+1]; disc=np.hypot(yy,xx)*C<=R; O[s]={}
    for mode,lim in(('gate_foot',42),('gate_hand',60)):
        ok=(d['sl']<=lim)&L; re=reach(ok,d['i']); P={(b['z']//C,b['x']//C) for r in o['A'] for m in('gate_foot','gate_hand') if r.get(m) for b in r[m]['best']}; T=[re&(H>=ed[k])&((H<ed[k+1])|(k==7)) for k in range(8)]; tot=[t.sum() for t in T]; best=[[] for _ in T]
        for z,x in P:
            b=ok.copy(); b[z-K:z+K+1,x-K:x+K+1]&=~disc; q=reach(b,d['i'])
            for k in range(8):
                if tot[k]*16>=1e4: best[k].append((round((T[k]&~q).sum()/tot[k]*100,1),round(float(H[z,x])),x*C,z*C))
        O[s][mode]=[sorted(b,reverse=True)[:3] if tot[k]*16>=1e4 else None for k,b in enumerate(best)]; print(s,mode); [print('   T',k+1,O[s][mode][k]) for k in range(1,8)]
json.dump(O,open(f'{S}/tier/fix/pool.json','w'))
