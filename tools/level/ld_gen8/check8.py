# LD-MAP8-1 checks on the round 8 km land. LDGEN2_DATA=<dump folder> python check8.py <name> <seeds...>
import sys,os; sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','ld_gen2'))
from routes import *
def seat(d):
    # the seat: on the line from the top toward the start, the lowest spot within 300-900 m of the top (the game's rule: CrashWatchRig.Seat, at most 900 m out for a 1000 m figure; it has no rule for the distance to the start); eye about 890 m over the seat (measured on the three live seeds: 854-917)
    i=int(np.where(d['E8']>0,d['H'],-1).argmax()); px,pz=d['X'].flat[i],d['Z'].flat[i]; sx,sz=d['start']; r=np.hypot(px-sx,pz-sz); ux,uz=(sx-px)/r,(sz-pz)/r
    t=np.arange(300,min(r-1000,900)+1,8.); h=hat(d,px+ux*t,pz+uz*t); k=int(h.argmin()); x,z=px+ux*t[k],pz+uz*t[k]
    return dict(peak=(px,pz),top=d['H'].flat[i]-d['h0'],peakD=r,seat=(x,z),seatD=np.hypot(x-sx,z-sz),seatH=h[k]-d['h0'],eye=(x,z,h[k]+890.))
def slope(d):   # a sled and a walker go over the ice, so a lake counts at its surface
    T=np.maximum(d['H'],d['ice']); gz,gx=np.gradient(T,d['cell']); d['sl']=np.degrees(np.arctan(np.hypot(gx,gz)))
def load8(name,s):
    d=prep(f'{s}',name); N=d['N']; d['ice']=np.where(d['W']>.4,d['H']+d['W'],-1e9); slope(d); d['E8']=np.fromfile(f'{DATA}/{name}_{s}.edge','<f4').reshape(N,N); d['land']=d['E8']>0; d['S']=seat(d); d['E']=d['S']['eye']; d['v']=seen(d,d['E'])[0]; d['dc']=edt(d['v'])*d['cell']; return d
def steepway(d,i,cap=16,wide=False):
    st=d['sl'].ravel(); off=~d['land'].ravel(); rd=lambda p,q,L:L*(.002+np.where(np.maximum(st[p],st[q])>cap,1,0)+np.where(off[p]|off[q],5,0)); return dijkstra(graph(d,rd),indices=i,return_predecessors=True)
def main():
    for s in sys.argv[2:]:
        d=load8(sys.argv[1],s); N,c=d['N'],d['cell']; L=d['land']; S=d['S']; sl=d['sl']; D=d['D']; X,Z=d['X'],d['Z']; sx,sz=d['start']
        print(f'== {sys.argv[1]} {s}: start inland {d["E8"].flat[d["i0"]]:.0f} m; top +{S["top"]:.0f} at {S["peakD"]:.0f} m; seat +{S["seatH"]:.0f} at {S["seatD"]:.0f} m; look down at start {np.degrees(np.arctan2(S["seatH"]+890,S["seatD"])):.0f} deg')
        a=np.arange(0,360,2.); ray=[]
        for q in np.radians(a):
            t=np.arange(0,6000,c); u=L[np.clip(((sz+t*np.sin(q))/c).astype(int),0,N-1),np.clip(((sx+t*np.cos(q))/c).astype(int),0,N-1)]; ray.append(t[~u].min() if (~u).any() else 6000)
        ray=np.array(ray); print(f'  storm: nearest {ray.min():.0f} m, 3 km or more in {(ray>=3000).mean()*100:.0f}% of directions, farthest {ray.max():.0f} m')
        ok=(sl<=16)&L; lab,n=label(ok); big=lab==lab.flat[d['i0']]; land=L.sum()
        w,_=dijkstra(graph(d,walkw(d,0)),indices=d['i0'],return_predecessors=True); w=w.reshape(N,N)
        b=[q for q in bases(d) if L[int(q[1]/c),int(q[0]/c)]]; far=[q for q in b if q[4]>=2000]; on=[q for q in far if big[int(q[1]/c),int(q[0]/c)]]
        print(f'  walk reaches {np.isfinite(w[L]).mean()*100:.0f}% of the land; <=16 deg {ok.sum()/land*100:.0f}%; sled joined from start {big.sum()/land*100:.1f}%, out to {D[big].max():.0f} m; >42 deg {(sl[L]>42).mean()*100:.0f}%')
        t,p=steepway(d,d['i0']); st=sl.ravel()
        for R in(1000,1500,2200,3000):
            m=np.where((np.abs(D.ravel()-R)<30)&L.ravel(),t,np.inf); i=m.argmin(); q=path(p,i); bad=st[q]>16; print(f'    sled to {R}: too steep {bad.sum()*c:.0f} m')
        print(f'  base sites {len(b)}, 2 km or more away {len(far)}, of them on the sled land {len(on)}, two 1.5 km apart: {any(np.hypot(p[0]-q[0],p[1]-q[1])>1500 for p in on for q in on)}')
        need=[]
        for q in sorted(far,key=lambda q:t[int(q[1]/c)*N+int(q[0]/c)])[:4]:
            pp=path(p,int(q[1]/c)*N+int(q[0]/c)); need.append(int((st[pp]>16).sum()*c))
        print('  steep metres on the way to the four easiest far bases',need)
        inr=L&(D<2500); print(f'  Watcher sees {d["v"][L].mean()*100:.0f}% of the land, {d["v"][inr].mean()*100:.0f}% within 2.5 km, start seen {bool(d["v"].flat[d["i0"]])}')
        ring=L&(d['E8']<800); print(f'  edge band: slope median {np.median(sl[ring]):.0f}, p90 {np.percentile(sl[ring],90):.0f} deg; height over start at the line max {d["H"][L&(d["E8"]<60)].max()-d["h0"]:.0f} m; lakes {label((d["W"]>.4)&L)[1]}, {((d["W"]>.4)&L).sum()*c*c/1e4:.0f} ha; heights p50 {np.percentile(d["H"][L]-d["h0"],50):.0f} p90 {np.percentile(d["H"][L]-d["h0"],90):.0f}')
        fl=(D<=60); print(f'  start circle: range {np.ptp(d["H"][fl]):.1f} m, slope max {sl[fl].max():.0f}; nearest lake {D[d["W"]>.4].min():.0f} m; nearest river (1.5 km2) {D[(d["A"]>=1.5e6)&L].min():.0f} m; land {land*c*c/1e6:.0f} km2')
if __name__=='__main__': main()
