# The cold in the game, for every sums script of Systems. Read on origin/survival/one-1, 1e017d397. Nothing here is a guess unless it says so.
# Air: LoopNight.asset (day 0.5, night -4 to -14) + coldShiftC -6.5 (FrozenDead.cs) = -6 by day (the director's number, 19 Dec), -10.5 to -20.5 at night.
# Night: the log reports/world/crash-watcher/facts10worked_seed1.txt, hour by hour. 1 game hour = 50 seconds, the night = 10 minutes. Minute 0 = 19:00.
# Felt.cs: 0.06 colder a metre up, wind +3.3% per 10 m up (x2 at most), a full shelter cuts 85% of the wind, wind chill from 4.8 km/h.
# Cold.cs: warmth moves 0.104 a second x the felt degrees; when it is empty, health falls 1.5 times as fast.
import numpy as np
K=.104; HX=1.5; COAT=3; CLOTHES=6; DAY=-6.; DAYWIND=1.2
_T=[0,1.07,1.5,2,2.5,3,3.5,4,4.5,5,5.5,6,6.5,7,7.5,8,8.5,9,9.5,10,10.5,11,11.5,12]   # game hours after 19:00
_A=[-6,-9.4,-14.5,-15.5,-16.5,-17.3,-17.9,-18.5,-19,-19.4,-19.7,-20,-20.2,-20.3,-20.4,-20.5,-20.5,-20.5,-20.5,-19.4,-15.9,-11.5,-7.6,-6]
_W=[1.2,.7,.5,.5,.5,.5,.5,.5,.5,3.9,6,6,6,6,6,6,6,6,6,6,6,1.2,1.2,1.2]
HOUR=50/60.       # a game hour of the night in real minutes: 10 minutes for 19:00 to 07:00 (DayClock.cs, and the first line of the log)
def nair(t): return float(np.interp(t/HOUR,_T,_A))     # t = real minutes after 19:00
def nwind(t): return float(np.interp(t/HOUR,_T,_W))
NIGHT=10.0        # minutes, 19:00 to 07:00
HULL=.89          # shelter the log shows in the crashed hull
FIRE=29.; EMBER=.5   # fed fire of 6 to 9 kW in the hull (log); embers half of it for 0.55 min (guess)
def openfire(v): return float(np.interp(v,[1.3,3.9,6],[31,22.5,17]))   # a fed fire in the open: the wind eats it. Mean of the four open-fire logs (facts10open_seed1, facts11open_seed1 to 3); the best of them has 21 at 6 m/s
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
