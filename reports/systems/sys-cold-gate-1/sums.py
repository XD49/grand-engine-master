# SYS-COLD-GATE-1: height above the crash against minutes he lasts. The game's own rules (cold_rules.py). Nobody ran the game.
import sys,os; sys.dont_write_bytecode=True; sys.path.insert(0,"..")
import cold_rules as C
CL=(("coat",3),("made",6),("suit",9)); HS=(0,10,20,30,35,40,50,75,100,125,150,200,250,300,400)
def last(cl,h,t=None,wind=C.DAYWIND,cap=120):       # stands (or walks: the same) at height h from full warmth: minutes to empty, to death
    w=hp=100.;m=0;e=None
    while m<cap:
        a,v=(C.DAY,wind) if t is None else (C.nair(t+m),C.nwind(t+m))
        w,hp=C.step(w,hp,C.felt(a,v,h,cloth=cl),1); m+=1/60
        if w<=0 and e is None: e=m
        if hp<=0: return e,m
    return e,None
f=lambda r:f"{r[0]:.1f}/{r[1]:.1f}" if r[1] else ("no limit" if r[0] is None else f"{r[0]:.1f}/-")
def table(name,t,wind=C.DAYWIND):
    print(name)
    for h in HS: print(f"  {h:4d} m  feels bare {C.felt(C.DAY if t is None else C.nair(t),wind if t is None else C.nwind(t),h):6.1f} ",*[f"{n} {f(last(c,h,t,wind)):>12}" for n,c in CL],sep="   ")
def climb(cl,spd,slope,wind=C.DAYWIND,t=None,stay=0,alive=False):   # highest place he can walk to and come back from, with warmth left; metres of height
    best=0
    for H in range(5,1001,5):
        T=H*(1+slope**2)**.5/slope/spd; w=hp=100.;s=0;m=0;ok=True
        prof=lambda s:H*s/T if s<T else (H if s<T+stay*60 else H*(1-(s-T-stay*60)/T))
        while s<2*T+stay*60:
            a,v=(C.DAY,wind) if t is None else (C.nair(t+s/60),C.nwind(t+s/60))
            w,hp=C.step(w,hp,C.felt(a,v,max(0,prof(s)),cloth=cl),1); s+=1
            if hp<=0 or (w<=0 and not alive): ok=False;break
        if not ok: break
        best=H
    return best if best<1000 else "1000+"
if __name__=="__main__":
    table("DAY, wind 1.2 m/s (the only day wind in the game today). warmth empty / dead, minutes",None)
    table("DAY, wind 2.0",None,2.0)
    table("NIGHT from 19:00",0); table("NIGHT from 21:00",2*C.HOUR); table("NIGHT from 00:00 (windy)",5*C.HOUR)
    print("UP AND BACK, highest place above the crash, m, warmth left (in brackets: he just lives)")
    for sl,sn in ((.1,"1 up in 10"),(.25,"1 in 4"),(.5,"1 in 2")):
        for spd in (2.18,1.2):
            print("  day",sn,spd,"m/s |",*[f"{n} {climb(c,spd,sl)} ({climb(c,spd,sl,alive=True)}) with 1 min there {climb(c,spd,sl,stay=1)}" for n,c in CL],sep="   ")
    for t,nm in ((0,"19:00"),(2*C.HOUR,"21:00"),(5*C.HOUR,"00:00")): print("  night from",nm,"1 in 4, 2.18 |",*[f"{n} {climb(c,2.18,.25,t=t)} ({climb(c,2.18,.25,t=t,alive=True)})" for n,c in CL],sep="   ")
    print("one fire in the open by day at height, felt (full warmth):",{h:round(C.felt(C.DAY,C.DAYWIND,h,cloth=6,heat=C.openfire(max(1.3,C.DAYWIND*(1+.0033*h))))) for h in HS})
    print("a niche that stops 85% of all wind (closed), made clothes by day:",{h:f(last(6,h,wind=0)) for h in HS})
