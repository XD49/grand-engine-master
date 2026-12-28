# LD-CLIFF-TEST-2: what the 15 degree walls change on the whole line. My own laying rule (cliff_kit4.lay) with any set of turns. After mark2.py. LDGEN2_DATA=<dump folder> python count15.py <seeds...>
import sys; _z=sys.argv; sys.argv=[_z[0],'','']
from cliff8 import *; import pickle; from scipy.spatial import cKDTree; from itertools import product; sys.argv=_z
def layn(q,turns,look,pen=6.):   # cliff_kit4.lay: at each piece take the turn whose next few pieces stay closest to the line; pen = how dear a turn is, m
    s=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))]; f=np.arange(0,s[-1],1.); L=np.c_[np.interp(f,s,q[:,0]),np.interp(f,s,q[:,1])]; K=cKDTree(L); v=L[min(16,len(L)-1)]-L[0]; h=np.arctan2(v[1],v[0]); p=L[0].copy(); k=0; opts=np.radians(np.array(list(product(turns,repeat=look)),float)); cu=np.cumsum(opts,1); fee=pen*(opts!=0).sum(1); out=[p]; used=[]
    while k<len(L)-8*look-2 and len(out)<3*len(q):
        a=h+cu; P=p+np.cumsum(np.stack([np.cos(a),np.sin(a)],2)*8,1); i=(np.hypot(*(P-L[np.minimum(k+8*np.arange(1,look+1),len(L)-1)]).transpose(2,0,1)).sum(1)+fee).argmin(); h+=opts[i,0]; used.append(abs(np.degrees(opts[i,0]))); p=P[i,0]; out.append(p); w=slice(max(0,k),min(len(L),k+24)); k+=int(np.hypot(*(L[w]-p).T).argmin())
    o=np.array(out); return o,np.r_[K.query(o)[0],K.query((o[1:]+o[:-1])/2)[0]],used
R={}
for s in _z[1:]:
    d,_=pickle.load(open(f'{DATA}/mark2_base_{s}.pkl','rb')); c=d['cell']; ps=line8(d); Y=np.maximum(d['H'],d['ice'])
    for nm,t,look in(('45',(-45,0,45),5),('15+45',(-45,-15,0,15,45),5),('15+45, look 4',(-45,-15,0,15,45),4)):
        off,F,U,n,st=[],[],[],0,0
        for p in ps:
            o,e,u=layn(p*c,t,look); y=at(Y,o/c); off+=list(e); U+=u; n+=len(o)-1; F+=list(np.abs(np.diff(y))); st+=runs(y)-1
        F=np.array(F); U=np.array(U); r=(np.median(off),np.percentile(off,95),(U>.1).mean()*100,(np.abs(U-15)<.1).mean()*100,(F>.5).mean()*100,(F>2).mean()*100,st/n*100,n); R.setdefault(nm,[]).append(r)
        print(f'seed {s} {nm:14s} off {r[0]:.1f} / {r[1]:.1f} m, turning {r[2]:.0f}% (15: {r[3]:.0f}%), ground step over 0.5 m {r[4]:.0f}%, over 2 m {r[5]:.1f}%, places for a 2 m step piece {r[6]:.0f} per 100 columns, columns {n}',flush=True)
for k,v in R.items(): v=np.array(v); print(k,'min',v.min(0).round(1),'mean',v.mean(0).round(1),'max',v.max(0).round(1))
