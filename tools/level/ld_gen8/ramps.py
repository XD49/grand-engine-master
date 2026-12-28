# Where a short ramp joins a sled area that is shut off (land at least 400 m inside the flat snow). python ramps.py <name> <seeds...>
from check8 import *
def ramps(d,cap=16,minha=8):
    N,c=d['N'],d['cell']; ok=(d['sl']<=cap)&(d['E8']>400); lab,n=label(ok,np.ones((3,3))); z=np.bincount(lab.ravel())*c*c/1e4; me=lab.flat[d['i0']]; big=lab==me
    st=np.where(d["E8"].ravel()>400,d["sl"].ravel(),90); H=d['H'].ravel(); rd=lambda p,q,L:np.where((st[p]>42)|(st[q]>42),np.inf,L*(.002+np.where(np.maximum(st[p],st[q])>cap,1,0))); t,p=dijkstra(graph(d,rd),indices=d['i0'],return_predecessors=True); o=[]
    for k in range(1,n+1):
        if k==me or z[k]<minha: continue
        i=np.where((lab.ravel()==k),t,np.inf).argmin(); 
        if not np.isfinite(t.flat[i]): continue
        q=path(p,i); bad=np.where(st[q]>cap)[0]; a,b=q[max(0,bad[0]-1)],q[min(len(q)-1,bad[-1]+1)]
        o.append(dict(ha=z[k],steep=len(bad)*c,a=a,b=b,rise=H[b]-H[a],run=np.hypot(d['X'].flat[a]-d['X'].flat[b],d['Z'].flat[a]-d['Z'].flat[b]),max=st[q].max(),D=d['D'].flat[b],k=k,path=q))
    return sorted(o,key=lambda r:r['steep']),big,z
if __name__=='__main__':
    for s in sys.argv[2:]:
        d=load8(sys.argv[1],s); o,big,z=ramps(d); S=d['S']; L=d['E8']>400; print(f'== {s}: Watcher seat {S["seatD"]:.0f} m +{S["seatH"]:.0f}, peak {S["peakD"]:.0f}; start inland {d["E8"].flat[d["i0"]]:.0f}; sled land inside the storm band joined {big.sum()/L.sum()*100:.0f}%, reaches {d["D"][big].max():.0f} m')
        for r in o[:6]: print(f'   {r["ha"]:.0f} ha, steep {r["steep"]:.0f} m, rise {r["rise"]:.0f} over {r["run"]:.0f} m, max {r["max"]:.0f} deg, {r["D"]:.0f} m out at {d["X"].flat[r["a"]]:.0f},{d["Z"].flat[r["a"]]:.0f} -> {d["X"].flat[r["b"]]:.0f},{d["Z"].flat[r["b"]]:.0f}')
