# LD-TIERS-1: how high he gets when hands stop at 42, 50 and 60 degrees. LDGEN2_DATA=<net dumps> python hands50.py <folder with rN_0.bin>
import sys; sys.path.insert(0,'tools/level/ld_gen8'); D=sys.argv[1]
from tiers import *
for k in('r1','r2','r3','r4','r5'):
    d=land(D,k); H=d['H']-d['h0']; print(k,[(a,round(float(H[reach((d['sl']<=a)&d['L'],d['i'])].max()))) for a in(42,50,60)],flush=True)
