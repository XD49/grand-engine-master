# LD-CLIFF-1: where a closed line at one height would fall. python cliff_scan.py
from rocks import *
def smooth(s,x,z): return (field(s,x,z,420.)-.5)*36+(field(s+50,x,z,130.)-.5)*12   # the line wanders up and down +-24 m
if __name__=='__main__':
  for s in(1,2,3):
    d=prep(s); c=d['cell']; km=c*c/1e6; G=d['H']-d['h0']+smooth(s,d['X'],d['Z']); sl=d['sl']; tot=sl.size*km; D=d['D']; print('seed',s,'H-h0 pct 5,25,50,75,95,100',np.percentile(d['H']-d['h0'],[5,25,50,75,95,100]).round())
    for h in(40,60,80,100,120,150,180,220,260):
        low=(G<h); L,_=label(low); me=L==L[int(d['start'][1]/c),int(d['start'][0]/c)]; edge=me&(binary_dilation(~me)); edge&=binary_dilation(G>=h); other=low&~me
        e=sl[edge]; print(f"  +{h}: inside {me.sum()*km:.1f} km2 ({me.mean()*100:.0f}%), other low land cut off {other.mean()*100:.0f}%, above {(~low).mean()*100:.0f}%; line {edge.sum()*c/1000*.9:.1f} km, nearest {D[edge].min():.0f}, median {np.median(D[edge]):.0f} m; reaches {D[me].max():.0f}; slope there median {np.median(e):.0f}, under 10 deg {(e<10).mean()*100:.0f}%, over 25 {(e>25).mean()*100:.0f}%; seen above {d['v'][~low&(D<2500)].mean()*100:.0f}% below {d['v'][me&(D<2500)].mean()*100:.0f}%")
