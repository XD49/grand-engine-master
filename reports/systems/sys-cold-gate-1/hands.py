# Climbing by hand: a wall of C metres at the end of the way, up and down at VC m/s, one minute on top. And the night with that minute. Run: python -B hands.py
from curve3 import *
def cl(c,H,C_,VC,wind=1.2,f=1.):
    A=H-C_; T=A*17**.5/2.18/f; U=C_/VC; z=mk(1,wind,*P,c); t=0; E=2*(T+U)+60
    while t<E and z.dead is None and z.w>0:
        q=min(t,E-t); z.tick(H if q>=T+U else A+(q-T)*VC if q>=T else A*q/T if T else 0,K[c][0],1); t+=1
    return z.dead is None and z.w>0
def top(c,C_,VC,**k): return max([0]+[H for H in range(C_,250,5) if cl(c,H,C_,VC,**k)])
print()
for VC in(.25,.5,1.):
    for C_ in(10,20,30): print('hand',VC,'m/s, last',C_,'m a wall: made',top('made',C_,VC),'suit',top('suit',C_,VC))
def nup1(c,t0,H):
    T=H*17**.5/2.18; w=hp=100.;s=0
    while s<2*T+60:
        h=H*min(1,s/T,(2*T+60-s)/T); w,hp=step(w,hp,felt(nair(t0+s/60),nwind(t0+s/60),h,c),1); s+=1
        if w<=0: return False
    return True
print('night with one minute there',{(n,c):max([0]+[H for H in range(5,100,5) if nup1(c,t,H)]) for n,t in(('19:00',0),('21:00',2*C.HOUR),('00:00',5*C.HOUR)) for c in('made','suit')})
