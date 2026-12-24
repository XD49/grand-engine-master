# SYS-WRECK-2 sums: a night in a wreck above the first cliff. Run: python sums.py
# Rules as in ../sys-coal-1/sums.py: warmth 100, 0.104 a second per degree under 0, health x1.5 when it is empty; night air -4 to -14;
# 0.06 degrees colder a metre; coat +3, made clothes +6, flight suit +9; a good fire +17, embers half of that for 0.55 min; a wreck piece flames 3.1 min.
# Minutes, metres and heights come from stops.py on the Level Designer's 8 km land.
K=.104; HX=1.5; P=3.1
SEEDS={'1':dict(wreck=21.2,on=10.4,h=35),'2':dict(wreck=19.9,on=9.9,h=68),'3':dict(wreck=19.0,on=9.1,h=42)}   # minutes crash to wreck, wreck to 300 m from the Watcher, height
def night(h,cloth,fire):            # fire(t) -> degrees
    w=hp=100.; t=0; dt=1/60; low=100
    while t<10:
        x=-4-10*(1-(1-t/10)**3)-.06*h+cloth+fire(t)
        if w<=0 and x<0: hp+=K*x*HX
        else: w=min(100,max(0,w+K*x))
        low=min(low,w)
        if hp<=0: return f"dead after {t:.1f} min"
        t+=dt
    return f"lives, lowest warmth {low:.0f}, health {hp:.0f}, feels {x:+.0f} at dawn"
on=lambda t:17
def open_(h,cloth,v0,dt=1/60):   # a fed fire with no wreck: the game's wind chill (Felt.cs), wind +3.3% per 10 m up, the fire's heat stripped 3% per m/s (LoopNight.asset)
    v=v0*(1+.0033*h); w=hp=100.; t=0; low=100; k=(v*3.6)**.16
    while t<10:
        a=-4-10*(1-(1-t/10)**3)-.06*h; c=13.12+.6215*a-11.37*k+.3965*a*k if v*3.6>=4.8 else a; x=c+cloth+17*(1-.03*v)
        if w<=0 and x<0: hp+=K*x*HX
        else: w=min(100,max(0,w+K*x))
        low=min(low,w)
        if hp<=0: return f"dead after {t:.1f} min, felt {x:+.0f}"
        t+=dt
    return f"lives, lowest warmth {low:.0f}, health {hp:.0f}, feels {x:+.0f} at dawn"
def gap(a,m): return lambda t:17 if t<a or t>=a+m else 8.5 if t<a+.55 else 0
if __name__=="__main__":
    for s,v in SEEDS.items():
        print(f"seed {s}: crash to 300 m and back {2*(v['wreck']+v['on']):.0f} min; from the wreck and back {2*v['on']:.0f}; day two, then straight home {2*v['on']+v['wreck']:.0f}")
        for c,n in ((3,'coat'),(6,'clothes'),(9,'suit')):
            print(f"   {n}: fire all night: {night(v['h'],c,on)} | out 2 min from minute 5: {night(v['h'],c,gap(5,2))} | out 3 min: {night(v['h'],c,gap(5,3))} | no fire: {night(v['h'],c,lambda t:0)}")
    print("at the crash, clothes: out 3 min:",night(0,6,gap(5,3)),"| no fire:",night(0,6,lambda t:0))
    print("wood: a night is",round(10/P,1),"pieces end to end; the crash nights took 5 to 6 (Coder 3, measured). Two nights 12, 2 lie in the wreck, so 10 x 5 =",10*5,"of 500")
    print("free after a 132 long-trip pack and the wood:",500-132-50,"=",(500-132-50)//20,"metal")
    for n,h in (("crash",0),("seed 1",35),("seed 2",68),("seed 3",42)):
        for v in (1,6,9): print(f"fed fire, no wreck, {n}, wind {v} m/s: clothes {open_(h,6,v)} | suit {open_(h,9,v)}")
