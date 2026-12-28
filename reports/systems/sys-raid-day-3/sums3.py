# SYS-RAID-DAY-3: the count of SYS-RAID-DAY-2 (sys-raid-day-2/sums2.py, unchanged) with the ammo box.
# The box, read from the code at tag first-raid-fun-12-20 (Loop/Grid/GridBuild.cs): boxFullMags 10, boxTakeM 1.4 m, boxBeatS 0.4 s a magazine,
# fills the spares only, up to the most he may carry. Rifle magazine 45 (LoopGun.cs). Crash world: 6 spare at most (CrashWatchSettings.cs, 8ca10b18a).
# The count takes the box as rounds he has at once. One fill before the fight (315) gives the same, see the rows below.
import sys,os,random,statistics as st
sys.dont_write_bytecode=True; sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","sys-raid-day-2"))
from sums2 import fight
BOX=10*45; CARRY=45+6*45
def row(h,r,**k):
    q=[fight(h,r,rnd=random.Random(s),**k) for s in range(300)]; L=[x for x in q if x["live"]]; m=lambda f:st.mean([x[f] for x in L]) if L else float("nan"); u=sorted(x["shot"] for x in L)
    left=r-m("shot"); return f"holds {100*len(L)/300:3.0f}%  of those who hold: rounds {m('shot'):3.0f} (9 of 10 use under {u[int(.9*len(u))] if u else 0}), kills {m('kills'):4.1f}, health {m('hp'):3.0f}, machines left {m('alive'):4.1f}, rounds left {left:3.0f}, he can carry {min(left,CARRY):3.0f}"
if __name__=="__main__":
    print("the box",BOX,"rounds; the most he carries",CARRY)
    for nm,c in (("run 2, the worst: 71 carried",71),("run 1: 128 carried",128),("all five cases: 313 carried",313)):
        for b in (0,BOX):
            print(nm,"+ box" if b else "no box")
            for h in (.15,.2,.25,.3,.4): print(f"  hits {h:.2f}:",row(h,c+b))
    print("128 + box, 1 s to the next machine")
    for h in (.15,.2,.25,.3): print(f"  hits {h:.2f}:",row(h,128+BOX,aim=1.))
    print("128 + box, starts with health 35")
    for h in (.2,.25): print(f"  hits {h:.2f}:",row(h,128+BOX,hp0=35))
    print("one fill before the fight: 315 rounds, then no box")
    for h in (.15,.2,.25,.3): print(f"  hits {h:.2f}:",row(h,315))
    print("  hits 0.25, 1 s to the next machine:",row(.25,315,aim=1.))
    print("the smallest stock at hits 0.25 (carried and box together)")
    for r in (180,200,215,230,245,260): print(f"  {r}:",row(.25,r))
