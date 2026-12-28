# LD-GIANT-4: a hard test of the guarantee. On each seed every sub-biome is erased in turn (its ground goes to another one of its tier), then ensure() must bring all 14 back to 1 km2 and one patch of 28 ha. LDGEN2_DATA=<folder> python biomes12_erase.py <out.json> <seeds>
import sys,json; _e=sys.argv; sys.argv=['x','','']; import biomes12 as M; from biomes12 import *
OUT=[]
for s in map(int,_e[2:]):
    keep={}; real=M.ensure
    def spy(d,B,k,q,F,say=[]): keep.update(d=d,B=B.copy(),k=k,q=q,F=F); return real(d,B,k,q,F,say)
    M.ensure=spy; keep0=M.unstraight; M.unstraight=lambda B,k:B; d=field('n',s); split(d,s); M.ensure=real; M.unstraight=keep0; ha=d['cell']**2/1e4
    for b in NAMES:
        to=[x for x in NAMES if x//10==b//10 and x!=b][-1]; B=keep['B'].copy(); B[B==b]=to; said=[]; B=real(keep['d'],B,keep['k'],keep['q'],keep['F'],said); short=[x for x in NAMES if not enough(B,x,ha)]; OUT.append(dict(seed=s,erased=NAMES[b],areas_taken=sum(x[1] for x in said),km2=round(float((B==b).sum()*ha/100),2),short=[NAMES[x] for x in short],tiers_kept=bool((B//10==keep['k']).all()))); print(OUT[-1],flush=True)
json.dump(OUT,open(_e[1],'w'),indent=1)
