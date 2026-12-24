# SYS-SHEET-PLAN-1: the worked examples, by hand sums. No Unity.
import math
print("bar at felt -6, s:", round(100/(0.104*6)), " loss/s:", round(0.104*6,2))
for stop in (0,.85): w=6*(1-stop); m=7/(1+.25*w); print(f"log, 6 m/s, {stop:.0%} stopped: {m:.1f} min, logs for 10 min: {math.ceil(10/m)}")
print("rounds at the crash:",43+(1+5)*45,"| slots of 6 for 6 spare:",math.ceil(6/6),"| for 12 (raid page):",math.ceil(12/6))
at=[0,22,42,60,75,86,96,103,108]; n=[2,3,5,8,10,12,13,15,16]; print("come by wave 7:",sum(n[:7]),"at",at[6],"s")
own=[0,1,1,2,2,3,3,3]; arrive=[0,0,1,1,2,2,3,3]
for base in (20,30,40):
    hp=[base*1.3**t for t in range(8)]; hits=lambda st:[math.ceil(h/(10*1.7**s)-1e-9) for h,s in zip(hp,st)]
    print("base",base,"health",[round(h) for h in hp],"damage",[round(10*1.7**s) for s in own],"arrive",hits(arrive),"own",hits(own))
