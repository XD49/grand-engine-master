# LD-CLIFF-1: more numbers: cliff height, frozen falls, the Watcher after the lift, the view from the top, and a second line for gear only
import cliff; from cliff import *
def view(H,c,z,x,eye=1.7,far=2000.):   # share of the land within 2 km he sees from here
    N=len(H); e=H[z,x]+eye; n=0; tot=0
    for a in np.linspace(0,2*np.pi,360,endpoint=False):
        r=np.arange(1,int(far/c)); zz=(z+r*np.sin(a)).round().astype(int); xx=(x+r*np.cos(a)).round().astype(int); k=(zz>=0)&(zz<N)&(xx>=0)&(xx<N); r,zz,xx=r[k],zz[k],xx[k]
        if not len(r): continue
        an=(H[zz,xx]-e)/(r*c); m=np.maximum.accumulate(an); vis=an>=m-1e-9; n+=(vis*r).sum(); tot+=r.sum()
    return n/tot*100
if __name__=='__main__':
  for s in(1,2,3):
    d=world(s); c=d['cell']; u=d['up']; e=d['home']&binary_dilation(u); H2=d['H']+u*LIFT; mx=maximum_filter(d['H'],footprint=np.array([[0,1,0],[1,1,1],[0,1,0]])); tot=LIFT+(mx-d['H'])[e]
    print('seed',s,'cliff height med',np.round(np.percentile(tot,[5,50,95])),'line within 1 km of start: km',round((e&(d['D']<1000)).sum()*c*.9/1000,1),'nearest',round(d['D'][e].min()))
    R=d['Recv'] if 'Recv' in d else None; cr=(e&(d['A']>=4e5)); L,n=label(binary_dilation(cr)); g=len(set(L[d['gate']&(L>0)])); print('  streams over the line (0.4 km2+):',n,'at gates',g,' within 1.5 km',len(set(L[(L>0)&(d['D']<1500)])))
    d2=dict(d); d2['H']=H2; E=(d['E'][0],d['E'][1],d['E'][2]+(LIFT if u[int(d['E'][1]/c),int(d['E'][0]/c)] else 0)); v2=seen(d2,E)[0]
    for nm,m in(('home side<2km',d['home']&(d['D']<2000)),('above<2km',u&(d['D']<2000)&(d['sl']<=42)),('within 1km',d['D']<1000)): print('  Watcher sees',nm,round(d['v'][m].mean()*100),'->',round(v2[m].mean()*100))
    rng=np.random.default_rng(1); f=lambda m:[view(H2,c,z,x) for z,x in rng.permutation(np.argwhere(m))[:60]]
    near=binary_dilation(~u,iterations=4)&u&(d['sl']<=30)&(d['D']<1500); lo=d['home']&(d['sl']<=16)&(d['D']<1500); print('  view: below med %.0f%%, on the edge above med %.0f%%'%(np.median(f(lo)),np.median(f(near))))
    k=u&(d['D']<2000)&(d['sl']<=42)&(d['W']<=0); up=(d['H']-d['h0'])[k]; print('  gentle ground above within 2 km: %.1f km2'%((k&(d['sl']<=16)).sum()*c*c/1e6))
    h2,up2,home2,_=line(d,.25); print('  second line at +%.0f m (over the first line %.0f)'%(h2,h2-d['h'])); g2,b2,gt2,_b=spots(d,up2,home2)
    T=[dijkstra(graph(d,times(d,up2,gate=gt2,**a)),indices=d['i0']).reshape(u.shape)/60 for a in(dict(),dict(gear=True))]; m=up2&(d['D']<2000)&(d['sl']<=42)&(d['W']<=0)&np.isfinite(T[0]); print('   above it: without gear med %.0f min, with gear %.0f; saves>=5 on %.0f%%, >=10 on %.0f%%'%(np.median(T[0][m]),np.median(T[1][m]),((T[0]-T[1])[m]>=5).mean()*100,((T[0]-T[1])[m]>=10).mean()*100))
