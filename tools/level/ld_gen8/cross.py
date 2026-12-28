# LD-TIERS-1 items 8 and 9: height crossed with walking distance. LDGEN2_DATA=<net dumps> python cross.py field <folder with rN_0.bin> <seeds...>   writes rN_dist.npz there
import sys,os,json; _c=sys.argv; from tiers import *; sys.argv=_c
from scipy.ndimage import distance_transform_edt as EDT
DIRS=((0,1),(1,0),(1,1),(1,-1),(1,2),(2,1),(1,-2),(2,-1))
def edges(use,H):
    n=len(use); no=np.full(n*n,-1,np.int32); ix=np.flatnonzero(use.ravel()); no[ix]=np.arange(len(ix)); no=no.reshape(n,n); R_,C_,W_=[],[],[]
    for dz,dx in DIRS:
        def at(A,a,b): return A[2+a:n-2+a,2+b:n-2+b]   # the outer 2 cells are storm, never land
        k=at(use,0,0)&at(use,dz,dx)
        if abs(dz)+abs(dx)==3:   # a long step needs both cells it passes between
            s=1 if dx>0 else -1; m=((0,s),(1,s)) if abs(dx)==2 else ((1,0),(1,s)); k&=at(use,*m[0])&at(use,*m[1])
        R_.append(at(no,0,0)[k]); C_.append(at(no,dz,dx)[k]); W_.append(np.sqrt((C*np.hypot(dz,dx))**2+(at(H,dz,dx)[k]-at(H,0,0)[k])**2))
    return ix,no,np.concatenate(R_),np.concatenate(C_),np.concatenate(W_)
def walkdist(d):   # metres along the ground from the start. kind 1 = all on foot, 2 = the last part with hands, 0 = not reached (takes the number of the nearest ground)
    H,L,sl,n=d['H'],d['L'],d['sl'],d['n']; foot=reach((sl<=42)&L,d['i']); hand=reach((sl<=60)&L,d['i'])|foot; t=np.full(n*n,np.inf)
    ix,no,r,c,w=edges(foot,H); i=d['i']; j=no[i]
    if j<0: a=np.argwhere(foot); i=a[np.hypot(*(a-np.array(i)).T).argmin()]; j=no[tuple(i)]
    t[ix]=dijkstra(coo_matrix((w,(r,c)),shape=(len(ix),)*2).tocsr(),directed=False,indices=j); t=t.reshape(n,n)
    rim=foot&binary_dilation(hand&~foot,np.ones((5,5))); ix,no,r,c,w=edges((hand&~foot)|rim,H); q=no[rim]; m=len(ix)
    r=np.r_[r,np.full(len(q),m)]; c=np.r_[c,q]; w=np.r_[w,t[rim]]; u=np.full(n*n,np.inf); u[ix]=dijkstra(coo_matrix((w,(r,c)),shape=(m+1,)*2).tocsr(),directed=False,indices=m)[:m]; u=u.reshape(n,n)
    kind=np.where(foot,1,np.where(hand&np.isfinite(u),2,0)).astype('u1'); t=np.where(foot,t,u); I=EDT(kind==0,return_distances=False,return_indices=True); return np.where(L,t[tuple(I)],-1).astype('f4'),kind
def main():
    F=_c[2]
    for s in _c[3:]:
        d=land(F,'r'+s); t,k=walkdist(d); up=(d['H']-d['h0']).astype('f4'); L=d['L']; np.savez(f'{F}/r{s}_dist.npz',t=t,k=k,up=up,L=L,st=d['st'],i=d['i'],seat=d['seat'],peak=d['peak'],e=d['e'].astype('f4'),sl=d['sl'].astype('f4'))
        p=(int(d['peak'][1]/C),int(d['peak'][0]/C)); q=(int(d['seat'][1]/C),int(d['seat'][0]/C)); T=L.sum()
        print(s,'dist deciles',np.percentile(t[L],range(0,101,10)).round().astype(int).tolist(),'kind',[round(float((k[L]==v).mean()*100),1) for v in(1,2,0)],'peak',round(float(t[p])),'seat',round(float(t[q])),flush=True)
        S_=np.hypot(d['X']-d['st'][0],d['Z']-d['st'][1]); print('   straight deciles',np.percentile(S_[L],range(0,101,10)).round().astype(int).tolist())
        for lo,hi in((-99,95),(95,191),(191,286),(286,999)): print('  ',lo,[round(float((L&(up>=lo)&(up<hi)&(t>=a)&(t<b)).sum()/T*100),2) for a,b in((0,1500),(1500,3000),(3000,4500),(4500,6000),(6000,7500),(7500,1e9))])
if __name__=='__main__' and len(_c)>1 and _c[1]=='field': main()
