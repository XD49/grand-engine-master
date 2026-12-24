# One rule: the extra wind is a flat number at his place, after the growth with height. Scan. Run: python -B flat.py
from two import *
class X(Q.R):
    ex=0.
    def air(z): a,v=super().air(); return a,v
    def tick(z,h,c,dt,heat=0,cut=0):
        b=z.wind; a,v=z.air(); g=min(2,1+.0033*h)
        if z.dead is None:
            x=z.ch(a-.06*h,(v*g+z.ex)*(1-cut))+c+heat; z.w,z.hp=step(z.w,z.hp,x,dt)
            if x>=0 and z.w>=50: z.hp=min(100.,z.hp+.67*dt)
            z.t+=dt; z.low=min(z.low,z.w); z.lowh=min(z.lowh,z.hp)
            if z.hp<=0: z.dead=z.t/60
def ftrip(s,slow,wind,G,Lm=2.,Ls=4.,w=1.,got=True,to=None):
    q=W[s]; m,u=keep(Lm,w),keep(Ls,w); z=X(slow,wind,m).go(q['low'],6).go(q['climb'],6); z.ex=G
    if got: z.stand(30,q['climb'][-1][0],6); z.ch=u
    return z.go(q[to or BEST[s]],9 if got else 6)
if __name__=='__main__':
    for G in(1.25,1.5,1.6,1.7,1.75,1.8,1.9,2.):
        a=[ftrip(s,x,v,G) for s in W for x,v in CASES]; n=[ftrip(s,x,v,G,got=False) for s in W for x,v in CASES]
        print(G,'suit lives',sum(z.dead is None for z in a),'lowest health',round(min(0 if z.dead else z.lowh for z in a)),'warmth at the wreck',round(min(z.w for z in a)),'| no suit lives',sum(z.dead is None for z in n),'hurried',[str(ftrip(s,1/1.15,1.2,G,got=False)) for s in W],'| suit at',{v:[str(ftrip(s,1,v,G)) for s in W] for v in(2.25,2.5,3.)})
