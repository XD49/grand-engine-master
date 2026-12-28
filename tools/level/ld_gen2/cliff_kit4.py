# LD-CLIFF-2, part 4: lay Art's pieces along the line (8 m straight, turns of 45 degrees only): how far off the line, how many corners. python cliff_kit4.py
from cliff_kit import *; from scipy.spatial import cKDTree; from itertools import product
def lay(q,look=4,pen=.6):   # q = the line in m, 8 m apart; at each piece take the turn whose next few pieces stay closest
    s=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))]; f=np.arange(0,s[-1],1.); L=np.c_[np.interp(f,s,q[:,0]),np.interp(f,s,q[:,1])]; T=cKDTree(L)
    v=L[min(16,len(L)-1)]-L[0]; h=np.arctan2(v[1],v[0]); p=L[0].copy(); k=0; opts=np.array(list(product((-1,0,1),repeat=look)))*np.pi/4; out=[p]; corners=0
    while k<len(L)-8*look-2 and len(out)<3*len(q):
        a=h+np.cumsum(opts,1); P=p+np.cumsum(np.stack([np.cos(a),np.sin(a)],2)*8,1)
        tg=L[np.minimum(k+8*np.arange(1,look+1),len(L)-1)]; c=np.hypot(*(P-tg).transpose(2,0,1)).sum(1)+pen*(opts!=0).sum(1); i=c.argmin(); t=opts[i,0]; h+=t; corners+=t!=0; p=P[i,0]; out.append(p)
        w=slice(max(0,k),min(len(L),k+24)); k+=int(np.hypot(*(L[w]-p).T).argmin())
    o=np.array(out); m=(o[1:]+o[:-1])/2; return o,np.r_[T.query(o)[0],T.query(m)[0]],corners
if __name__=='__main__':
    for w,pen in((1.,.6),(.25,.6),(.25,6.),(.25,14.)):   # pen: how dear a corner is, m
        cliff.wander=lambda s,x,z:W0(s,x,z)*w
        for s in(1,2,3):
            d=prep(s); h,up,home,rel=line(d); ps,tot=trace(d,rel,up); D=[]; C=n=0; F=[]
            for p in ps:
                o,e,c=lay(p*d['cell'],5 if pen>1 else 4,pen); D+=list(e); C+=c; n+=len(o)-1; F+=list(np.abs(np.diff(at(d['H'],o/d['cell']))))
            print(f"wander x{w} corner price {pen} seed {s}: {n} pieces, corners {C/n*100:.0f}% ; off the line med {np.median(D):.1f}, 95% {np.percentile(D,95):.1f}, most {max(D):.1f} m; ground under the pieces changes over 0.5 m per piece on {(np.array(F)>.5).mean()*100:.0f}%, med {np.median(F):.1f}")
