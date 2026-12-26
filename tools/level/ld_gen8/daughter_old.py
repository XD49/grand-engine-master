# LD-FORTRESS-1: the 1200 places of LD-DAUGHTER-BIOME-1 (250 m, 14 / 6 / 2 / 2) once more. python daughter_old.py <old counts folder> <out> <seed>
# old = could that page's drawing rule lay 12 stations there. new = does a whole drawing with Art's true sizes, wall and rail stand within 100 m
import sys,json; _o=sys.argv; from daughter_place import *; from compound_draw import lay
s=int(_o[3]); d=field('n',s); c=d['cell']; n=d['n']; V=fields(d); PY={0:plots(d,4),1:plots(d,*CUT)}; J=json.load(open(f'{_o[1]}/c{s}.json'))['250 4']['14 6 2 2']['pick']; C=compounds(); FO=fortresses(); a,e=np.mgrid[-10:11,-10:11]; m=np.hypot(a,e)*c<=100; o=[]
for p in J:
    b,z,x=int(p[0]),int(p[3]),int(p[4]); k=len(lay(d,250,b,z,x,PY,12)[1]); q=((np.clip(a[m]+z,25,n-26))*n+np.clip(e[m]+x,25,n-26)); r={}
    r['compound25']=bool((stand(V,n,q,C,25.)[1]>=0).any())
    for L in(35.,45.): r[f'fortress{int(L)}']=bool((stand(V,n,q,FO,L)[1]>=0).any())
    o.append(dict(b=b,old=k,**r))
json.dump(o,open(f'{_o[2]}/o{s}.json','w')); print(s,sum(v['old']<12 for v in o))
