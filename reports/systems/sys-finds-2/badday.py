# After the Checker's notes: a bad morning (2 m/s below, 3 more above) spent in the wreck without fire, then the way home. Run: python -B badday.py
from wood2 import *
def homeward(s,z,wind,ex):
    a,b=way(s); z.ch=keep(4.,1.); L=[(h,t,e,d) for h,t,d,e in b[::-1]]+[(h,t,e,d) for h,t,d,e in a[::-1]]; z.v=wind; z.G=ex; z.goto(L,9); return z
def wait(s,hours,w0=60.):          # morning in T on the bed, worst wind side, no fire
    h=W[s][BEST[s]][-1][0]; w,hp=w0,100.
    for _ in range(int(hours*100)): w,hp=step(w,hp,SUITF(DAY-.06*h,(2*(1+.0033*h)+3)*(1-.85*.71))+9,1)
    return w,hp
if __name__=='__main__':
    for s in W: m=sum(t for k in(BEST[s],'climb','low') for _,t in W[s][k])/60; print('seed',s,'minutes home',round(m,1),'leave by',F.clock(-m),'| 30% slower leave by',F.clock(-m/.7))
    for H in(3,5,12): print('wait hours',H,{s:tuple(round(x) for x in wait(s,H)) for s in W})
    for wind,ex in((1.2,1.7),(2.,1.7),(2.,3.)):
        r={}
        for s in W:
            for sl in(1,.7):
                w,hp=wait(s,3); z=new(1/sl,wind,PR,ex); z.w,z.hp=w,hp; z.lowh=hp; homeward(s,z,wind,ex); r[s,sl]=str(z)
        print('way home, wind',wind,'extra',ex,r)
