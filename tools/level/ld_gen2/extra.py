# LD-GEN-2: does climbing save time; river lengths; a line at 40 deg or less to high ground
from routes import *
for s in(1,2,3):
    d=prep(s); H,sl=d['H'].ravel(),d['sl'].ravel(); D=d['D'].ravel()
    a=dijkstra(graph(d,walkw(d,0)),indices=d['i0'])
    def f(p,q,L):
        t=np.abs(H[q]-H[p])/L; m=np.maximum(sl[p],sl[q]); return np.where(m>42,np.hypot(L,H[q]-H[p])/.25,L/(1.75*np.exp(-1.6*t)))
    b=dijkstra(graph(d,f),indices=d['i0']); m=np.isfinite(a)&(D>300)&(D<2500); g=(a-b)[m]/60
    print(s,'climb saves: ground with >=3 min saved %.0f%%, max %.1f min; walkable ground not reachable on foot %.2f%%'%((g>=3).mean()*100,g.max(),((sl<=42)&~np.isfinite(a)).mean()*100))
    def ln(lo,hi): return sum(np.hypot(np.diff(r[:,0]),np.diff(r[:,1]))[(r[1:,2]>=lo)&(r[1:,2]<hi)].sum() for _,_,r in d['R'])/1000
    print('  river km %.1f creek km %.1f'%(ln(8e6,1e9),ln(1.5e6,8e6)))
    R=dijkstra(graph(d,lambda p,q,L:np.where(np.abs(H[q]-H[p])/L<=np.tan(np.radians(40)),np.hypot(L,H[q]-H[p]),np.inf)),indices=d['i0']); hi=(H-d['h0']>300)&(D<2500); print('  line <=40 deg to +300 m: shortest %.0f m'%R[hi].min())
    fl=(d['sl']<=16); print('  8 heat bands, share of land per 75 m:',[round(float(((H-d['h0']>=k*75)&(H-d['h0']<(k+1)*75)).mean()*100)) for k in range(-1,8)])
    J=[(r[0,0],r[0,1]) for fr,_,r in d['R'] if fr<0]; J=np.array(J); q=np.hypot(J[:,None,0]-J[None,:,0],J[:,None,1]-J[None,:,1]); np.fill_diagonal(q,9e9); print('  sources',len(J),'nearest neighbour median',np.median(q.min(1)).round())
