# The cold in the game, for every sums script of Systems. Read on origin/survival/one-1, 1e017d397. Nothing here is a guess unless it says so.
# Air: LoopNight.asset (day 0.5, night -4 to -14) + coldShiftC -6.5 (FrozenDead.cs) = -6 by day (the director's number, 19 Dec), -10.5 to -20.5 at night.
# Night: the log reports/world/crash-watcher/facts10worked_seed1.txt, hour by hour. 1 game hour of the night = about 1 minute. Minute 0 = 19:00.
# Felt.cs: 0.06 colder a metre up, wind +3.3% per 10 m up (x2 at most), a full shelter cuts 85% of the wind, wind chill from 4.8 km/h.
# Cold.cs: warmth moves 0.104 a second x the felt degrees; when it is empty, health falls 1.5 times as fast.
import numpy as np
K=.104; HX=1.5; COAT=3; CLOTHES=6; DAY=-6.; DAYWIND=1.2
_T=[0,1.07,2,3,4,5,6,7,8,9,10,10.5,11,12]; _A=[-6,-9.4,-15.5,-17.3,-18.5,-19.4,-20,-20.3,-20.5,-20.5,-19.4,-15.9,-11.5,-6]
_W=[1.2,.7,.5,.5,.5,3.9,6,6,6,6,6,6,1.2,1.2]
def nair(t): return float(np.interp(t,_T,_A))
def nwind(t): return float(np.interp(t,_T,_W))
NIGHT=11.0        # minutes, 19:00 to 06:00
HULL=.89          # shelter the log shows in the crashed hull
FIRE=29.; OPENFIRE=21.; EMBER=.5   # fed fire of 6 to 9 kW: in the hull, and in the open at 6 m/s (log); embers half of it for 0.55 min (guess)
def chill(a,v):
    v*=3.6
    if v<4.8: return a
    p=v**.16; return 13.12+.6215*a-11.37*p+.3965*a*p
def felt(air,wind,h=0,shelter=0,cloth=0,heat=0): return chill(air-.06*h,wind*min(2,1+.0033*h)*(1-.85*shelter))+heat+cloth
def step(w,hp,x,dt):     # dt in seconds
    if w<=0 and x<0: return w,hp+K*x*HX*dt
    return min(100.,max(0.,w+K*x*dt)),hp
def night(cloth,heat,h=0,shelter=HULL,wind=True,t0=0.,t1=NIGHT):   # heat(t) in degrees -> (minute of death or None, lowest warmth, health, minute the warmth is empty)
    w=hp=100.; low=100.; t=t0; e=None
    while t<t1:
        w,hp=step(w,hp,felt(nair(t),nwind(t) if wind else 0,h,shelter,cloth,heat(t)),1); low=min(low,w)
        if w<=0 and e is None: e=t
        if hp<=0: return t,0,0,e
        t+=1/60
    return None,low,hp,e
def say(r): return f"dead {r[0]:.1f} min" if r[0] is not None else f"warmth {r[1]:.0f}, health {r[2]:.0f}"
