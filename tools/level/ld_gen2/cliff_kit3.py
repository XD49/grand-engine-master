# LD-CLIFF-2, part 3: the line I advise: a quarter of the wander, hand ways nearest first and only where a cone fits. python cliff_kit3.py
from cliff_kit2 import *
if __name__=='__main__':
    for w in(1.,.25):
      cliff.wander=lambda s,x,z:W0(s,x,z)*w
      for s in(1,2,3):
        d=prep(s); h,up,home,rel=line(d); near=up&(d['D']<2000)&(d['sl']<=42)&(d['W']<=0); u=[]
        for k in(3,4):
            cliff.GATES=k; g,_,gate,_=spots(d,up,home); t0=run(d,up,gate,None,hands=False)
            for gap in(450,300):
                b,B,sh=sites(d,up,home,rel,g,gap,20,90,True); t=run(d,up,gate,B); m=near&np.isfinite(t0)&np.isfinite(t); D=sorted(d['D'][z,x] for z,x in b)
                print(f"wander x{w} seed {s} gates {k} gap {gap}: cone fits {sh*100:.0f}% of the line; hand ways {len(b)}, nearest {[round(q) for q in D[:3]]}, within 1.5 km {sum(q<1500 for q in D)}; foot typical {np.median(t0[m]):.0f}, tenth {np.percentile(t0[m],90):.0f}, >40 {(t0[m]>40).mean()*100:.0f}%; hand typical {np.median(t[m]):.0f}, tenth {np.percentile(t[m],90):.0f}, saves 5+ {((t0-t)[m]>=5).mean()*100:.0f}%; gates {[round(d['tfoot'][z,x]/60) for z,x in g]}")
