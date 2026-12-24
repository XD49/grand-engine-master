# The wind that grows with height (approved 24 Dec), with clothes that keep out wind: made 2 m/s, suit 4 m/s, the bite whole 1 m/s later.
# extra wind(h) = S x (h - H0) above H0 metres over the crash, at most TOP, on top of today's 3.3% per 10 m. Run: python -B curve.py
import os,sys; sys.dont_write_bytecode=True; O=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,O+'/../sys-wreck-4'); sys.path.insert(0,O)
from flat import *
K={'coat':(3,C.chill),'made':(6,keep(2.,1.)),'suit':(9,keep(4.,1.))}
class Z(X):
    S=.05;H0=10.;TOP=99.
    def tick(z,h,c,dt,heat=0,cut=0): z.ex=min(z.TOP,z.S*max(0,h-z.H0)); super().tick(h,c,dt,heat,cut)
def mk(slow,wind,S,H0,TOP,cl='made'): z=Z(slow,wind,K[cl][1]); z.S,z.H0,z.TOP=S,H0,TOP; return z
def trip(s,slow,wind,S,H0,TOP=99.,got=True,to=None):
    q=W[s]; z=mk(slow,wind,S,H0,TOP).go(q['low'],6).go(q['climb'],6)
    if got: z.stand(30,q['climb'][-1][0],6); z.ch=K['suit'][1]
    return z.go(q[to or BEST[s]],9 if got else 6)
def last(cl,h,wind,S,H0,TOP=99.,cap=60):
    z=mk(1,wind,S,H0,TOP,cl); c=K[cl][0]; e=None
    while z.dead is None and z.t<cap*60:
        z.tick(h,c,1)
        if z.w<=0 and e is None: e=z.t/60
    return e,z.dead
def updown(cl,wind,S,H0,TOP=99.,slope=.25,spd=2.18,stay=60):       # highest place he goes to, one minute there, and back, with warmth left
    best=0;c=K[cl][0]
    for H in range(5,401,5):
        T=H*(1+slope**2)**.5/slope/spd; z=mk(1,wind,S,H0,TOP,cl); t=0
        while t<2*T+stay and z.dead is None and z.w>0: z.tick(H*min(1,t/T,max(0,(2*T+stay-t)/T)),c,1); t+=1
        if z.dead or z.w<=0: break
        best=H
    return best
if __name__=='__main__':
    print('SCAN on the 36 old walks. S per m, H0, | suit lives, lowest health | no suit lives (of 36), on a 1.2 day by seed | up and back made / suit at 1.2 and at 2.0')
    for H0 in(0,10,15,20,25):
        for S in(.03,.04,.05,.06,.08,.1,.15):
            a=[trip(s,x,v,S,H0) for s in W for x,v in CASES]; n=[trip(s,x,v,S,H0,got=False) for s in W for x,v in CASES]
            print(H0,S,'+1.5 at',round(H0+1.5/S),'|',sum(z.dead is None for z in a),round(min(0 if z.dead else z.lowh for z in a)),'|',sum(z.dead is None for z in n),[str(trip(s,1,1.2,S,H0,got=False)) for s in W],'|',*[f"{updown('made',v,S,H0)}/{updown('suit',v,S,H0)}" for v in(1.2,2.)])
