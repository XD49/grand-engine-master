# LD-MARK-4, second pass: the mast 10 m beside the notch and 14 m behind the front (LD-CLIFF-TEST-3), not 5.5 and 8. Same spots, only what the mast's place changes: metres hidden and the ground at its stays.
# 'free' holds every place from 8 to 20 m beside and 12 to 20 m behind: side, back, left/right, metres hidden, ground.
# LDGEN2_DATA=<dump folder> python mark4b.py <mark4.pkl> <mark4b.pkl>
import sys; _b=sys.argv; sys.argv=[_b[0],'','']
import mark3, mark4; from mark4 import *
sys.argv=_b
for M_ in(mark3,mark4): M_.BACK,M_.SIDE=14.,10.
def ground(d,p,n):   # mark3's test, corrected: the side stay ends 15 m beside the MAST, not on the cliff's edge in front of it. Mast and both ends must lie on the upper land
    H=dict(d); H['R_']=d['H']; H['U_']=d['U_']; g=lambda a,k='R_':float(hat(H,[a[0]],[a[1]],k)[0]); top=g(p); e=np.array((-n[1],n[0])); o=[]; A=mark3.ARM
    for k in(1,-1):
        m=p+n*mark3.BACK+e*k*mark3.SIDE; h=g(m); s=m+e*k*A; b=m+n*A; up=min(g(m,'U_'),g(s,'U_'),g(b,'U_'))>=.5
        o.append((g(s)-top if up else -99.,g(b)-top,h-top,max(abs(g(m+u*5)-h)/5 for u in(e,-e,n))))
    return o
SIDES,BACKS=(8.,10.,12.,14.,16.,18.,20.),(12.,14.,16.,18.,20.)   # places the mast may take beside the notch
def free(q,d,p,n,k):
    o=[]
    if k['t']>6 or k['r']<200 or k['wet'] or k['bs']>35 or k['fs']>30 or k['lv']>6: return o   # never passes, whatever the generator levels
    for S_ in SIDES:
        for B_ in BACKS:
            for M_ in(mark3,mark4): M_.BACK,M_.SIDE=B_,S_
            o+=[(S_,B_,j,mn,g) for j,(mn,g) in enumerate(zip(mark4.mneed(q,d,p,n),ground(d,p,n)))]
    for M_ in(mark3,mark4): M_.BACK,M_.SIDE=14.,10.
    return o
def job(a):
    s,L=a; d0,_=pickle.load(open(f'{DATA}/mark2_base_{s}.pkl','rb')); o=[]
    for i,e in L:
        if e and 'err' not in e and any(min(k['mneed'])<=4 for k in e['any']):
            d=move(d0,i); d['U_']=d['up'].astype(float); q=dict(d=d,H=raised(d),cr=np.array(d['start']))
            for k in e['any']:
                if min(k['mneed'])<=4: n=np.array(k['n']); p=np.array(k['p'])-n*5; k['old']=(k['mneed'],k['gr']); k['mneed']=mark4.mneed(q,d,p,n); k['gr']=ground(d,p,n); k['free']=free(q,d,p,n,k)
        o.append((s,i,e))
    return o
if __name__=='__main__':
    from multiprocessing import Pool
    R=pickle.load(open(_b[1],'rb')); J=[(s,[(i,e) for t,i,e in R if t==s]) for s in sorted({r[0] for r in R})]
    with Pool(8) as P: O=[r for o in P.imap_unordered(job,J) for r in o]
    pickle.dump(O,open(_b[2],'wb')); print('done',len(O))
