# Dusk and night for SYS-RAID-DAY-1. The game's zero rule: walking, running and work do not change the cold (LoopNight.asset zeroRule 1).
import sys,random; sys.dont_write_bytecode=True
import sums; C=sums.C
CL=(("coat",3),("made",6),("suit",9)); RUN=.75; DT=1/60       # 150 m in 45 s: the logged bot runs
def clock(t): h=(19+t/C.HOUR) if t>=0 else 19+t*.6; h%=24; return f"{int(h):02d}:{int(h%1*60+.01):02d}"
def go(cloth,t0,minutes,near=.5,w=100.,hp=100.,fire=0,shelter=0):
    t=t0
    while t<t0+minutes:
        heat=C.openfire(max(1.3,C.nwind(t)*(1-.85*shelter)))*near if fire else 0
        w,hp=C.step(w,hp,C.felt(C.nair(t),C.nwind(t),cloth=cloth,heat=heat,shelter=shelter),1); t+=DT
        if hp<=0: return t,w,0
    return t,w,hp
FIGHT=.5+2+.1        # catch (GUESS) + thaw + take
def back(cloth,light,m,spd=2.18):      # he lights at `light`, warm. Home (a lit fire) is m metres away
    t,w,hp=go(cloth,light,FIGHT,fire=1); 
    return go(cloth,t,RUN*min(m,150)/150+max(0,m-150)/spd/60,w=w,hp=hp) if hp>0 else (t,w,hp)
def far(cloth,light,spd,safe,f=back):
    b=0
    for m in range(25,1525,25):
        t,w,hp=f(cloth,light,m,spd)
        if (w>0 if safe else hp>0): b=m
        else: break
    return "1500+" if b==1500 else b
def trip(cloth,leave,m,spd=2.18):      # out and back in the dark: he leaves a warm home at `leave`
    t,w,hp=go(cloth,leave,m/spd/60)
    if hp<=0: return t,w,hp
    t,w,hp=go(cloth,t,FIGHT,w=w,hp=hp,fire=1)
    return go(cloth,t,RUN*min(m,150)/150+max(0,m-150)/spd/60,w=w,hp=hp) if hp>0 else (t,w,hp)
print("RAID LIT AT, home (or his own warm camp) at most this far, m: safe = warmth left, / he just lives")
for sp,nm in ((2.18,"firm"),(1.2,"deep, the first 150 m still run")):
    print(nm)
    for m in (-6,-4,-2,-1,0,1.67,2.5,4.17,6.67): print("  lit",clock(m),*[f"{n} {far(c,m,sp,1)}/{far(c,m,sp,0)}" for n,c in CL],sep="  ")
print("ALL OF IT AT NIGHT: leaves home warm at, walks out, fights, walks back. Farthest sleeper, m: safe / just lives (firm)")
for m in (-4,-2,0,.83,1.67,2.5,4.17,6.67): print("  leaves",clock(m),*[f"{n} {far(c,m,2.18,1,trip)}/{far(c,m,2.18,0,trip)}" for n,c in CL],sep="  ")
print("400 m, leaves at, dead at minute after leaving (or warmth, health):")
for m in (-2,0,1.67,4.17,6.67):
    o=[]
    for n,c in CL:
        t,w,hp=trip(c,m,400); o.append(f"{n} "+(f"dead {t-m:.1f}" if hp<=0 else f"w{w:.0f} h{hp:.0f}"))
    print("  ",clock(m),*o,sep="  ")
print("at the fire during the fight, felt, full/half of the fire's warmth, made clothes:",{clock(m):(round(C.felt(C.nair(m),C.nwind(m),cloth=6,heat=C.openfire(max(1.3,C.nwind(m))))),round(C.felt(C.nair(m),C.nwind(m),cloth=6,heat=.5*C.openfire(max(1.3,C.nwind(m)))))) for m in (-2,0,1.67,4.17,6.67)})
print("camp fire till 07:00 from 20:00 in walls, wood logs of 7 min, two at a time in still air:",[ (sh,[C.say(C.night(c,lambda t,sh=sh:C.openfire(max(1.3,C.nwind(t)*(1-.85*sh))),shelter=sh,t0=.8)) for _,c in CL]) for sh in (0,.42,.59)])
print("DARK: he sees a machine later (GUESS)")
for s in (35,25,15,10): 
    for h in (.2,.25,.3,.4): print("  sees at",s,"m, hits",h,sums.many(h,see=s)[:190])
print("LATEST LIGHT for a 400 m walk home, safe / just lives:")
for sp,nm in ((2.18,"firm"),(1.2,"deep")):
    for n,c in CL:
        L=[None,None]
        for q in range(-32,1):
            t,w,hp=back(c,q*.25,400,sp)
            if w>0 and hp>0: L[0]=q*.25
            if hp>0: L[1]=q*.25
        print("  ",nm,n,*[clock(x) if x is not None else "never" for x in L])
