# SYS-WRECK-5: the cliff wind grows along the way instead of one step. Run: python -B grow.py
# Place d in metres: 0 = the top of the climb, minus = before it, plus = past it. On the climb d is height (the climb is 10 to 15 m high). On the flat 1.63 m/s x the plan's seconds (9.8 m per step).
import os,sys; O=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,O+'/../sys-wreck-4')
from flat import *
MADE,SUIT=2.,4.; V=9.8/6.05
def way(s,to=None):                       # list of (height, seconds, d at the start, d at the end)
    q=W[s]; c=q['climb']; hc=(c[-1][0]-c[0][0])*9/8; d=-hc-V*sum(t for _,t in q['low']); L=[]
    for h,t in q['low']: L.append((h,t,d,d+V*t)); d+=V*t
    for h,t in c: L.append((h,t,d,d+hc/9)); d+=hc/9
    u=[]; d=0.
    for h,t in q[to or BEST[s]]: u.append((h,t,d,d+V*t)); d+=V*t
    return L,u
class Y(X):
    prof=(0.,0.); G=1.6; lim=None
    def ext(z,d): a,b=z.prof; return z.G*(1. if d>=b else 0. if d<=-a else (d+a)/(a+b)) if a+b>0 else (z.G if d>=0 else 0.)
    def goto(z,L,c,stop=None):            # stop: seconds left to walk; gives back what was walked
        done=[]; n=0
        for h,t,d0,d1 in L:
            left=t*z.slow; T=left
            while left>1e-6 and z.dead is None:
                f=1-left/T; z.ex=z.ext(d0+(d1-d0)*f); z.d=d0+(d1-d0)*f; k=min(1.,left/z.legs()); z.tick(h,c,k); left-=k*z.legs(); n+=k; z.see()
                if stop is not None and n>=stop: done.append((h,t*(1-left/T),d0,d0+(d1-d0)*(1-left/T))); return done
            done.append((h,t,d0,d1))
        return done
    def see(z):                           # when each sign comes: seconds from the top (plus) or before it (minus)
        for n,ok in (('bite',z.felt()<z.cc+z.air()[0]-.06*z.hh-1.),('frost',z.w<=83),('w70',z.w<=70),('shiver',z.w<=45),('empty',z.w<=0),('slow',z.hp<60)):
            if ok and n not in z.sg: z.sg[n]=(round(z.t),round(z.d))
    def felt(z): a,v=z.air(); return z.ch(a-.06*z.hh,v*min(2,1+.0033*z.hh)+z.ex)+z.cc
    def tick(z,h,c,dt,heat=0,cut=0): z.hh,z.cc=h,c; super().tick(h,c,dt,heat,cut)
def new(slow,wind,prof,G=1.6): z=Y(slow,wind,keep(MADE,1.)); z.prof=prof; z.G=G; z.sg={}; z.d=0; return z
def walkY(s,slow,wind,prof,got=True,G=1.6,to=None):
    a,b=way(s,to); z=new(slow,wind,prof,G); z.goto(a,6); z.top=z.t
    if got:
        z.ex=z.ext(0.)
        for _ in range(30): z.tick(a[-1][0],6,1); z.see()
        z.ch=keep(SUIT,1.)
    z.goto(b,9 if got else 6); return z
def back(s,sec,prof,wind=1.2,G=1.6,slow=1.,suit=False):          # no suit: sec seconds past the top, then back and down to the foot
    a,b=way(s); z=new(slow,wind,prof,G); z.goto(a,6); z.top=z.t; c=6
    if suit:
        z.ex=z.ext(0.)
        for _ in range(30): z.tick(a[-1][0],6,1)
        z.ch=keep(SUIT,1.); c=9
    w=z.goto(b,c,stop=sec) if sec>0 else []; z.sg0=dict(z.sg); r=[(h,t,e,d) for h,t,d,e in w[::-1]]+[(h,t,e,d) for h,t,d,e in a[::-1][:9]]; z.goto(r,c); return z
def latest(s,prof,**k):
    n=0
    while n<900 and back(s,n+5,prof,**k).dead is None: n+=5
    return n
P=[(0,0),(10,0),(20,0),(40,0),(0,20),(0,40),(0,80),(0,120),(10,40),(10,80),(0,160)]
if __name__=='__main__':
    print('climb height',{s:round(-way(s)[0][-9][2],1) for s in W})
    for p in P:
        a=[walkY(s,x,v,p) for s in W for x,v in CASES]; n=[walkY(s,x,v,p,got=False) for s in W for x,v in CASES]; f=[walkY(s,1/1.15,1.2,p,got=False) for s in W]
        print(f'grows from {p[0]} m before to {p[1]} m past: suit lives',sum(z.dead is None for z in a),'lowest health',round(min(0 if z.dead else z.lowh for z in a)),'| no suit lives',sum(z.dead is None for z in n),'hurried',[str(z) for z in f])
        for s in W:
            z=walkY(s,1,1.2,p,got=False); g={k:round(t-z.top) for k,(t,_) in z.sg.items()}; l=latest(s,p); print('   seed',s,'warmth at the top',round(back(s,0,p).w and walkY(s,1,1.2,p,got=False).w*0+[q for q in [new(1,1.2,p)] if q.goto(way(s)[0],6)][0].w),'signs, s past the top',g,'dead',round((z.dead or 0)*60-z.top),'| last turn back',l,'warning from frost',l-g.get('frost',0),'from shiver',l-g.get('shiver',0))
