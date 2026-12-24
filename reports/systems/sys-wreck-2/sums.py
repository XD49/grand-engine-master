# SYS-WRECK-2 sums: a night in a wreck above the first cliff. Run: python sums.py
# Rules as in ../sys-coal-1/sums.py: warmth 100, 0.104 a second per degree under 0, health x1.5 when it is empty; night air -4 to -14;
# 0.06 degrees colder a metre; clothes +6, coat +3; a good fire +17, embers half of that for 0.55 min; a wreck piece flames 3.1 min.
# Minutes, metres and heights come from land.py on the Level Designer's 8 km land.
K=.104; HX=1.5; P=3.1
SEEDS={'1':dict(gate=9.0,A=3.9,body=8.0,direct=20.5,h=49),'2':dict(gate=12.7,A=4.1,body=4.7,direct=21.4,h=53),'3':dict(gate=8.8,A=4.9,body=6.8,direct=20.5,h=25)}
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
def gap(a,m): return lambda t:17 if t<a or t>=a+m else 8.5 if t<a+.55 else 0
if __name__=="__main__":
    for s,v in SEEDS.items():
        A=v['gate']+v['A']; print(f"seed {s}: wreck {A:.1f} min from the crash, +{v['h']} m; by day in clothes {-4-.06*v['h']+6:+.1f}, in the coat {-4-.06*v['h']+3:+.1f}")
        print(f"   body and back in one go from the crash {2*v['direct']:.0f} min; from the wreck {2*v['body']:.0f} min; body, then home {v['body']+v['direct']:.0f} min")
        for c,n in ((6,'clothes'),(3,'coat')):
            print(f"   {n}: fire all night: {night(v['h'],c,on)} | out 2 min from minute 5: {night(v['h'],c,gap(5,2))} | out 3 min: {night(v['h'],c,gap(5,3))} | out 4 min: {night(v['h'],c,gap(5,4))} | no fire: {night(v['h'],c,lambda t:0)}")
    print("at the crash, clothes: out 3 min:",night(0,6,gap(5,3)),"| out 4:",night(0,6,gap(5,4)),"| no fire:",night(0,6,lambda t:0))
    print("wood: a night is",round(10/P,1),"pieces end to end; the crash nights took 5 to 6 (Coder 3, measured). 6 wreck pieces weigh 30 of 500, 6 sticks 12")
    print("metal: 40 x 20 =",40*20,"; free weight after a 132 long-trip pack:",500-132,"=",(500-132)//20,"metal")
