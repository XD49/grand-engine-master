from sight import *; from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import dijkstra
from scipy.ndimage import maximum_filter, minimum_filter, binary_dilation
def nb(N):
    I=np.arange(N*N).reshape(N,N); P=[]
    for dz,dx in((0,1),(1,0),(1,1),(1,-1)):
        a=I[:N-dz, max(0,-dx):N-max(0,dx)].ravel(); b=(a+dz*N+dx); P.append((a,b,np.hypot(dz,dx)))
    return P
def graph(d,wf):
    N=d['N']; r=[];c=[];w=[]
    for a,b,l in nb(N):
        for p,q in((a,b),(b,a)):
            ww=wf(p,q,l*d['cell']); ok=np.isfinite(ww); r.append(p[ok]);c.append(q[ok]);w.append(ww[ok])
    return coo_matrix((np.concatenate(w),(np.concatenate(r),np.concatenate(c))),shape=(N*N,N*N)).tocsr()
def path(pr,i):
    o=[i]
    while pr[i]>=0: i=pr[i]; o.append(i)
    return np.array(o[::-1])
def prep(s,kind='live'):
    d=load(f'out/{kind}_{s}.bin'); N,c=d['N'],d['cell']; d['s']=s
    gz,gx=np.gradient(d['H'],c); d['sl']=np.degrees(np.arctan(np.hypot(gx,gz))); g=(np.arange(N)+.5)*c; d['X'],d['Z']=np.meshgrid(g,g)
    d['D']=np.hypot(d['X']-d['start'][0],d['Z']-d['start'][1]); d['h0']=float(hat(d,[d['start'][0]],[d['start'][1]])[0]); d['i0']=int(d['start'][1]/c)*N+int(d['start'][0]/c)
    if kind=='live': d['E']=eye(d,s); d['v']=seen(d,d['E'])[0]; d['dc']=edt(d['v'])*c
    return d
def walkw(d,k):
    H,sl,v=d['H'].ravel(),d['sl'].ravel(),d['v'].ravel()
    def f(p,q,L):
        t=np.abs(H[q]-H[p])/L; w=L/(1.75*np.exp(-1.6*t))*(1+k*(v[p]*.5+v[q]*.5)); w[(sl[p]>42)|(sl[q]>42)]=np.inf; return w
    return f
def pstat(d,p):
    H,v=d['H'].ravel(),d['v'].ravel(); x,z=d['X'].ravel()[p],d['Z'].ravel()[p]; L=np.hypot(np.diff(x),np.diff(z)); t=(L/(1.75*np.exp(-1.6*np.abs(np.diff(H[p]))/L)))
    run=best=0
    for a,l in zip(v[p][1:],L): run=run+l if a else 0; best=max(best,run)
    return L.sum(),t.sum()/60,(L*v[p][1:]).sum()/L.sum()*100,best
def goals(d):
    X,Z,D=d['X'],d['Z'],d['D']; out=[]; W=d['N']*d['cell']
    src=[(r[2][0,0],r[2][0,1]) for r in d['R'] if r[0]<0]; src=[p for p in src if 1200<np.hypot(p[0]-d['start'][0],p[1]-d['start'][1])<2600 and 150<p[0]<W-150 and 150<p[1]<W-150]
    src.sort(key=lambda p:abs(np.hypot(p[0]-d['start'][0],p[1]-d['start'][1])-1900))
    for p in src:
        if all(np.hypot(p[0]-q[0],p[1]-q[1])>900 for q in out): out.append(p)
        if len(out)==3: break
    return out
def bases(d):
    sl,N,c=d['sl'],d['N'],d['cell']; r=4; yy,xx=np.mgrid[-r:r+1,-r:r+1]; f=xx**2+yy**2<=r*r
    H=d['H']; rng=maximum_filter(H,footprint=f)-minimum_filter(H,footprint=f); wet=d['W']>0; dr=edt(~((d['A']>=1.5e6)|wet))*c
    ok=(rng<=6)&(dr>35)&(dr<300)&~binary_dilation(wet,iterations=4); cand=np.argwhere(ok); cand=cand[np.argsort(rng[ok])]; o=[]
    for z,x in cand:
        if min(x,z,N-x,N-z)*c<250: continue
        if all(np.hypot(z-a,x-b)*c>400 for a,b in o): o.append((z,x))
    res=[]
    for z,x in o:
        op=0
        for a in range(24):
            t=a*np.pi/12; q=np.arange(3,21); zz,xx2=np.clip((z+q*np.sin(t)).astype(int),0,N-1),np.clip((x+q*np.cos(t)).astype(int),0,N-1); op+=(sl[zz,xx2]<=35).all()
        res.append((x*c,z*c,op,bool(d['v'][z,x]),float(d['D'][z,x])))
    return res
if __name__=='__main__':
  for s in(1,2,3):
    d=prep(s); N,c=d['N'],d['cell']; print('== seed',s); G=[]
    for k in(0,6): 
        t,p=dijkstra(graph(d,walkw(d,k)),indices=d['i0'],return_predecessors=True); G.append((t,p))
    print(' walk reachable <=42: %.1f%%'%(np.isfinite(G[0][0]).mean()*100))
    for gx,gz in goals(d):
        i=int(gz/c)*N+int(gx/c); 
        if not np.isfinite(G[0][0][i]): print('  goal unreachable',gx,gz); continue
        a,b=[pstat(d,path(q[1],i)) for q in G]; print(f'  goal {gx:.0f},{gz:.0f} D {d["D"].flat[i]:.0f} up {d["H"].flat[i]-d["h0"]:.0f}: fast {a[0]:.0f} m {a[1]:.0f} min seen {a[2]:.0f}% longest {a[3]:.0f}; hidden {b[0]:.0f} m {b[1]:.0f} min seen {b[2]:.0f}% longest {b[3]:.0f}')
    st=d['sl'].ravel()
    for cap in(16,21):
        rd=lambda p,q,L:L*(.002+np.where(np.maximum(st[p],st[q])>cap,1,0)); t,p=dijkstra(graph(d,rd),indices=d['i0'],return_predecessors=True); Dr=d['D'].ravel()
        for R in(1000,1500,2200,3000):
            m=np.where(np.abs(Dr-R)<30,t,np.inf); i=m.argmin(); q=path(p,i); bad=(st[q]>cap); print(f'  sled {cap}: to {R} m: too steep {bad.sum()*c:.0f} m in {int((np.diff(bad.astype(int))==1).sum())} places, length {np.hypot(np.diff(d["X"].ravel()[q]),np.diff(d["Z"].ravel()[q])).sum():.0f}')
    b=bases(d); print(' base sites',len(b),'hidden',sum(not q[3] for q in b),'open dirs of 24 median',np.median([q[2] for q in b]),'within 2.5km',sum(q[4]<2500 for q in b), 'few lanes(2-8)',sum(2<=q[2]<=8 for q in b))
    W=N*c; g=np.arange(-5000,5000,25.); X,Z=np.meshgrid(g,g); m=np.hypot(X,Z)<5000; ins=(X+d['start'][0]>0)&(X+d['start'][0]<W)&(Z+d['start'][1]>0)&(Z+d['start'][1]<W); print(' mirrored share of walkable circle %.0f%%, nearest edge %.0f m'%((~ins)[m].mean()*100,min(*d['start'],W-d['start'][0],W-d['start'][1])))
    # greedy cover on ground <=30 deg, seen, further than 45 from cover, within 2500
    need=d['v']&(d['dc']>45)&(d['sl']<=30)&(d['D']<2500)&(d['W']<=0); left=need.copy(); n=0; r=int(45/c); yy,xx=np.mgrid[-r:r+1,-r:r+1]; f=(xx**2+yy**2)*c*c<=45*45
    for z,x in np.argwhere(need):
        if not left[z,x]: continue
        z2,x2=min(z+3,N-1),min(x+1,N-1); n+=1; za,xa=max(0,z2-r),max(0,x2-r); sub=left[za:z2+r+1,xa:x2+r+1]; sub&=~f[za-z2+r:za-z2+r+sub.shape[0],xa-x2+r:xa-x2+r+sub.shape[1]]
    A=(d['D']<2500).sum()*c*c/1e6; print(f' cover gaps {need.sum()*c*c/1e6:.2f} km2 of gentle ground {((d["sl"]<=30)&(d["D"]<2500)).sum()*c*c/1e6:.2f}; rock groups to close all: {n} ({n/A:.0f}/km2 of {A:.1f})')
    # climb bands
    cl=d['sl']>42; Lb,nn=label(cl); sz=np.bincount(Lb.ravel())[1:]; print(' climb 42-60 %.1f%%, >60 %.2f%%, bands %d, share of walls by river(<400m) %.0f%%'%(((d['sl']>42)&(d['sl']<=60)).mean()*100,(d['sl']>60).mean()*100,(sz>20).sum(),(edt(~(d['A']>=4e5))[cl]*c<400).mean()*100))
