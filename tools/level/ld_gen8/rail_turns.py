# LD-GIANT-6: rail lines that turn right back. python rail_turns.py <cache> <out.json>   A line counts when its way changes by more than 135 degrees within 400 m along it. The way at a point is taken over 60 m
import sys,json,numpy as np
o=[]; W=60; C=12000/1224
for s in range(1,51):
    J=json.load(open(f'{sys.argv[1]}/b{s}.json'))
    for b,v in J['rail'].items():
        q=np.array(v['line'],float)*C; l=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))]; f=np.arange(0,l[-1],10.); p=np.c_[np.interp(f,l,q[:,0]),np.interp(f,l,q[:,1])]; k=W//10; d=p[k:]-p[:-k]; a=np.unwrap(np.arctan2(d[:,0],d[:,1])); t=max((float(np.ptp(a[i:i+int((400-W)/10)])) for i in range(max(1,len(a)-int((400-W)/10)))),default=0); o.append(dict(seed=s,to=b,km=v['km'],turn=round(np.degrees(t))))
n=[x for x in o if x['turn']>135]; r=dict(lines=len(o),turn_back=len(n),seeds=sorted({x['seed'] for x in n}),by={b:sum(x['to']==b for x in n) for b in('11','12','13','14','15','16')},worst=max(x['turn'] for x in o),all=o); json.dump(r,open(sys.argv[2],'w')); print({k:v for k,v in r.items() if k!='all'})
