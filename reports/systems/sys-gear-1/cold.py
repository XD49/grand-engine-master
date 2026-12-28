import sys; sys.dont_write_bytecode=True
import os; D=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))+"/"
sys.path[:0]=[D+"sys-cold-gate-1",D+"sys-wreck-4",D]
import curve as V
P=(.05,20,1.5)
def add(n,c,k): V.K[n]=(c,V.keep(k,1.))
for c,k in [(9,4),(10,4),(11,4),(12,4),(10,4.33),(11,4.67),(12,5),(13.5,4),(15,4),(15,5),(7,2),(8,2),(9,2),(12,2)]: add(f"{c}/{k}",c,k)
f=lambda r:'no limit' if r[1] is None and r[0] is None else f"{r[0]:.1f}/"+(f"{r[1]:.1f}" if r[1] else '-')
for v in(1.2,2.):
    print('wind',v)
    for n in V.K: print(f"{n:9s} up&back",V.updown(n,v,*P),*[f"{h}:{f(V.last(n,h,v,*P))}" for h in(25,50,81,95,125,150,200)])
