# How long N pieces last and who lives. Run: python -B wood.py
from night import *
def lasts(n,t0,h,sf):                        # real minute at which n pieces are burnt, lit at t0
    t=t0; u=n*PIECE
    while u>0 and t<NIGHT: u-=eat(nwind(t) if t>=0 else DAYWIND,h,sf); t+=1/60
    return t
def clock(t): c=19+t/HOUR if t>=0 else 19+t*60/100; m=round(c*60)%1440; return f'{m//60:02}:{m%60:02}'
def go(s,n,lit,wind='T average'):            # n pieces, lit at a real minute; from his real arrival
    sf,sb=SH[wind]; h,day,_=SEED[s]; e=lasts(n,lit,h,sf); f=fire(e); z=ARR[s]
    return e,run(s,sf,sb,w=z.w,hp=z.hp,t0=-day,on=lambda t:0. if t<lit else f(t))
if __name__=='__main__':
    for w in('T average','T worst wind'):
        for nm,L in(('lit as he arrives',None),('lit at 20:00',real(20))):
            for n in(2,4,5,6,7,8,9,10,12):
                print(f'{w:13} {nm:18}{n:3}',{s:(lambda r:(clock(r[0]),S(r[1])))(go(s,n,-SEED[s][1]+.5 if L is None else L,w)) for s in SEED})
    print('smallest number that saves him, lit at 20:00 / on arrival',{(w,s):[next(n for n in range(1,20) if (lambda r:r[1]['dead'] is None and r[1]['tr'][-1][2]>=60)(go(s,n,L,w))) for L in(real(20),-SEED[s][1]+.5)] for w in('T average','T worst wind') for s in SEED})
    print('fire lit 30 s after he arrives: full again after s',{s:next(i for i,q in enumerate(run(s,.92,.89,w=ARR[s].w,hp=ARR[s].hp,t0=-SEED[s][1])['tr']) if q[1]>=99.9) for s in SEED})
