# The pick at night and beside a fire. Run: python -B curve3.py
from curve2 import *
S,H0,TOP=P=(.05,20,1.5); ex=lambda h:min(TOP,S*max(0,h-H0))
def felt(a,v,h,cl,heat=0): c,k=K[cl]; return k(a-.06*h,v*min(2,1+.0033*h)+ex(h))+c+heat
def nl(cl,h,t0):
    w=hp=100.;m=0;e=None
    while hp>0 and m<30:
        w,hp=step(w,hp,felt(nair(t0+m),nwind(t0+m),h,cl),1); m+=1/60
        if w<=0 and e is None: e=m
    return f"{e:.1f}/{m:.1f}"
def nup(cl,t0,H,sl=.25):
    T=H*(1+sl**2)**.5/sl/2.18; w=hp=100.;s=0
    while s<2*T:
        w,hp=step(w,hp,felt(nair(t0+s/60),nwind(t0+s/60),H*min(1,s/T,2-s/T),cl),1); s+=1
        if w<=0: return False
    return True
print('NIGHT minutes, empty/dead')
for h in(0,50,100,200): print(h,*[f"{n} made {nl('made',h,t)} suit {nl('suit',h,t)}" for n,t in(('19:00',0),('21:00',2*C.HOUR),('00:00',5*C.HOUR))],sep=' | ')
print('night up and back, 1 in 4, no stay',{(n,c):max([0]+[H for H in range(5,200,5) if nup(c,t,H)]) for n,t in(('19:00',0),('21:00',2*C.HOUR),('00:00',5*C.HOUR)) for c in('made','suit')})
print('beside a fed open fire by day, felt, made/suit',{h:(round(felt(-6,1.2,h,'made',C.openfire(max(1.3,1.2*min(2,1+.0033*h)+ex(h))))),round(felt(-6,1.2,h,'suit',C.openfire(max(1.3,1.2*min(2,1+.0033*h)+ex(h)))))) for h in(0,50,100,150,200,300)})
print('feels by day',{h:tuple(round(felt(-6,1.2,h,c),1) for c in K) for h in(0,20,30,35,50,75,100,125,150)})
