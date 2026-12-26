# LD-SOUND-LAND-1 b: how close the land comes to the grid's edge, what stands there, and what a wider margin would cost. Counts only, changes nothing
# LANDS=<cache> LDGEN2_DATA=<dumps> python edge50.py <biome cache> <rail cache> <ext.txt: the uncut coast, cells past the grid> <out.json>
import sys,json,re; from biomes12 import *; from biomes12 import NAMES
from scipy.ndimage import binary_erosion
P=(50,100,200,300); ext={int(m[1]):[int(v) for v in m.groups()[1:]] for m in re.finditer(r'EXT (\d+) W (\d+) E (\d+) N (\d+) S (\d+)',open(sys.argv[3]).read())}; O={}
for s in range(1,51):
    d=field('n',s); c=d['cell']; n=d['n']; L=d['L']; B=np.load(f'{sys.argv[1]}/b{s}.npz')['B']; zz,xx=np.indices(L.shape); g=np.minimum(np.minimum(zz,n-1-zz),np.minimum(xx,n-1-xx))*c   # flat left outside this cell, m
    E=np.fromfile(f'{os.environ["LDGEN2_DATA"]}/n_{s}.edge','<f4').reshape(n,n); cut=L&(np.abs(E-(g+.5*c-2*c))<.05)&(g<2.5*c); foot=d['k']==1; near=json.load(open(f'{sys.argv[1]}/near{s}.json')); J=json.load(open(f'{sys.argv[1]}/b{s}.json')); F=json.load(open(f'{sys.argv[2]}/f{s}.json'))
    gm=lambda p:round(float(g[int(p[0]),int(p[1])])); o=dict(closest_cells=int(round(g[L].min()/c)),straight_m=round(cut.sum()*c),coast_m=round((L&~binary_erosion(L)).sum()*c),foot_on_line=round(float(foot[cut].mean()),2) if cut.any() else 0.,height_max=round(float((d['H'])[cut].max(initial=0.)),1),past=ext.get(s,[0]*4),home=gm(d['i']),daughters=min(gm(e['at']) for e in near),spots=min(gm(e['spot']) for e in J['eight'].values()),peak=gm(J['peak']))
    for m in P:
        q=L&(g<m); z=np.bincount(B[q].astype(int),minlength=60); o[str(m)]=dict(ha=round(q.sum()*c*c/1e4,1),share=round(100*q.sum()/L.sum(),2),foot=round(float((foot&q).sum()/max(q.sum(),1)),2),kinds={NAMES.get(k,str(k)):round(z[k]*c*c/1e4,1) for k in np.flatnonzero(z)},line_m=round((q&~(L&(g<m-c))).sum()*c))
    O[s]=o
json.dump(O,open(sys.argv[4],'w'))
v=lambda k:sorted((o[k],s) for s,o in O.items())
for k in('closest_cells','straight_m','coast_m','foot_on_line','height_max','home','daughters','spots','peak'): x=v(k); print(k,'min',x[0],'median',x[25][0],'max',x[-1])
print('past the grid, cells: worst',max((max(o['past']),s) for s,o in O.items()),'sides over 0',sum(q>0 for o in O.values() for q in o['past']))
for m in map(str,P):
    x=sorted((o[m]['ha'],s) for s,o in O.items()); t={}
    for o in O.values():
        for k,h in o[m]['kinds'].items(): t[k]=t.get(k,0)+h
    print(m,'m: ha min/med/max',x[0],x[25][0],x[-1],'share med',sorted(o[m]['share'] for o in O.values())[25],'foot med',sorted(o[m]['foot'] for o in O.values())[25],'line med',sorted(o[m]['line_m'] for o in O.values())[25],{k:round(h/50,1) for k,h in sorted(t.items(),key=lambda e:-e[1])})
