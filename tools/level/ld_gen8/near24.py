import sys; a=sys.argv; sys.argv=['x','a','b']
import json,numpy as np; from biomes12 import field; from eight import *
for s in map(int,a[2:]):
    d=field('n',s); c=d['cell']; B=np.load(f'{a[1]}/b{s}.npz')['B']; E=json.load(open(f'{a[1]}/b{s}.json'))['eight']; k=np.where(np.isfinite(d['t']),d['k'],0); g=mothergate(d); ga=np.array((g[1]/c-.5,g[0]/c-.5)); r=[]
    for b in map(int,E):
        m=B==b; f=beside(B,b); at,i=stand(d,b,m,f if True else f&False,k,E[str(b)]['spot']); z,x=np.nonzero(m)
        r.append(dict(b=b,at=at,o80=i[80],beside=i.get('beside'),home=round(float(np.hypot(*(np.array(at)-d['i']))*c)) if at else None,gate=round(float(np.hypot(*(np.array(at)-ga))*c)) if at else None,edge=round(float(np.hypot(z-ga[0],x-ga[1]).min()*c)),foot=round(onfoot(d,m,E[str(b)]['spot']),3)))
    json.dump(r,open(f'{a[1]}/near{s}.json','w'))
