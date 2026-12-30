# every spot of a seed that could hold one more place of each type, with each rule measured apart: spots24.py <bio> <out> <seed>
import sys,json,pickle,time; a=sys.argv; sys.argv=['x','a','b']; import numpy as np; import eight as E; from biomes12 import field; from eight import *
s=int(a[3]); t0=time.time(); d=field('n',s); k=np.load(f'{a[1]}/b{s}.npz')['k']; J=json.load(open(f'{a[1]}/b{s}.json'))['eight']; c=d['cell']; F=forms(d); W=d['k']==1; t=d['t']; share={n:uniform_filter((k==n).astype('f4'),int(520/c)|1) for n in(1,2,3,4)}; kw=np.where(np.isfinite(t),d['k'],0); q0=mothergate(d); C={}; N={}
for b,(name,kind,least) in [v for v in PLACES.items() if v[0]<100]:
    v=np.where((k==b//10)&W&(share[b//10]>=.4),F[kind],-999.); g=10; j=((v.shape[0]-1224)//2)%g; n=(v.shape[0]-j)//g; w=v[j:j+n*g,j:j+n*g].reshape(n,g,n,g).transpose(0,2,1,3).reshape(n,n,-1); A=w.argmax(-1); u=w.max(-1); zz,xx=np.nonzero(u>=least*.4); r=[]; tot=len(zz)
    pk=sorted([(float(v[z,x]),int(z),int(x)) for z,x in zip(j+zz*g+A[zz,xx]//g,j+xx*g+A[zz,xx]%g)],reverse=True)
    if len(pk)>400:
        got=set(); q=[]
        for e in pk:
            h=(e[1]//16,e[2]//16)
            if h not in got: got.add(h); q.append(e)
        pk=q
    for f,z,x in pk:
        if d['A'] is None: pass
        vis=visible(d,z,x)
        if vis<LEAST*.4: continue
        g_=grow(d,kind,(z,x),k==b//10); of=onfoot(d,g_,(z,x)); y_,x_=np.nonzero(g_); e=dict(z=z,x=x,form=f/least,share=float(share[b//10][z,x]),vis=vis,walk=float(t[z,x]),of=of,edge=float(np.hypot((x_+.5)*c-q0[0],(y_+.5)*c-q0[1]).min()),sector=int(sector(d,z,x)),seen=None); 
        if of<WALK: r.append(e); continue
        e['seen']=seen(d,g_); fr=(k==b//10) if b!=18 else k>0
        for nm,(h,ho,ri) in dict(all=(600,900,25),nohold=(0,900,25),nohome=(600,0,25),noriver=(600,900,0),none=(0,0,0)).items():
            E.HOLD,E.HOMEOUT,E.RIVER=h,ho,ri; at,o=E.stand(d,b,g_,fr,kw,(z,x)); e[nm]=(at,o[80])
            if nm=='all' and at: 
                for m in('nohold','nohome','noriver','none'): e[m]=(at,o[80])
                break
        r.append(e)
    C[b]=r; N[b]=(tot,len(r))
pickle.dump(dict(C=C,J=J,start=tuple(int(v) for v in d['i']),gate=(q0[1]/c-.5,q0[0]/c-.5),N=N),open(f'{a[2]}/s{s}.pkl','wb')); print(s,N,{b:sum(bool(e.get('all') and e['all'][0]) for e in v) for b,v in C.items()},round(time.time()-t0),'s')
