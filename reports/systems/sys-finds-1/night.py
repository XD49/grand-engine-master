# SYS-FINDS-1: the first night in the small wreck T, with Art's wind numbers. Run: python -B night.py
# Wind rule: WindShelter.cs. Felt fire heat x exp(-w/6.2), w = mean of the wind at the fire and at the body, each x (1 - 0.85 x shelter). Wood burns x (1 + 0.25 x wind at the fire).
# Checked on the crash log facts12worked_seed1.txt: fire shelter 0.96, body 0.91, heat 33.2 in calm and 27.5 in the storm; 2 pieces lit at 20:00, 5 more fetched, about 1 left at 07:12.
import os,sys; O=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,O+'/../sys-wreck-3'); sys.path.insert(0,O+'/..')
import cold as Q; from cold_rules import *
RAW=33.7
import math
def at(v,h,s): return v*min(2,1+.0033*h)*(1-.85*s)
def heat(v,h,sf,sb): return RAW*math.exp(-.5*(at(v,h,sf)+at(v,h,sb))/6.2)
import math
def eat(v,h,sf): return 1+.25*at(v,h,sf)
def real(clock): return (clock-19)*HOUR      # clock hour (after midnight +24) -> real minutes after 19:00
def units(t0,t1,h,sf):                       # piece-seconds burnt between two real minutes
    s=0; t=t0
    while t<t1: s+=eat(nwind(t) if t>=0 else DAYWIND,h,sf); t+=1/60
    return s
PIECE=units(real(20),real(31.2),0,.96)/6.1   # seconds one piece lasts in still air: 7 pieces, 0.13 of 0.14 kg left over
K=.104
SEED={'1':(51,9.5,43),'2':(38,5.9,1),'3':(28,4.1,45)}   # height, minutes of day left, warmth on arrival (LD-ABOVE-1 v2)
ARR={s:Q.first(s) for s in SEED}             # the same with 30 s for the suit: warmth, health
SH={'crash hull':(.96,.91),'T average':(.92,.89),'T worst wind':(.75,.71),'N open, worst':(.11,.37),'N blanket, worst':(.50,.56)}
def run(s,sf,sb,c=9,w=100.,hp=100.,t0=0.,on=lambda t:1.,trips=(),far=8,chillf=chill):   # trips: real minutes at which he goes out for wood, far seconds each, in the open
    h=SEED[s][0]; t=t0; low=w; lh=hp; out=[]
    while t<NIGHT:
        a,v=(nair(t),nwind(t)) if t>=0 else (DAY,DAYWIND); o=any(q<=t<q+far/60 for q in trips)
        x=chillf(a-.06*h,at(v,h,0 if o else sb))+c+(0 if o else on(t)*heat(v,h,sf,sb))
        w,hp=step(w,hp,x,1)
        if x>=0 and w>=50: hp=min(100,hp+.67)
        low=min(low,w); lh=min(lh,hp); out.append((t,w,hp,x)); t+=1/60
        if hp<=0: return dict(dead=t,low=0,lh=0,tr=out)
    return dict(dead=None,low=low,lh=lh,tr=out)
def S(r): return f"dead {r['dead']:.1f}" if r['dead'] else f"w{r['low']:.0f} h{r['lh']:.0f}"
def fire(until,dark=None):                   # burning until this real minute, then embers at half for 0.55 min
    return lambda t:1. if t<until else .5 if t<until+.55 else 0.
if __name__=='__main__':
    P=print; P('one piece in still air',round(PIECE),'s | arrival (min, warmth, health)',{s:ARR[s].log[-1] for s in ARR})
    P('1 the storm at 03:00, by the fire: felt degrees and warmth a second')
    for n,(sf,sb) in SH.items():
        P(f'  {n:18}',{s:(round(heat(6,SEED[s][0],sf,sb),1),round(chill(-20.5-.06*SEED[s][0],at(6,SEED[s][0],sb))+9+heat(6,SEED[s][0],sf,sb),1)) for s in SEED},'wood burns x',round(eat(6,38,sf),2))
    P('2 the whole night from 19:00, fed fire; no fire; from the arrival warmth')
    for n,(sf,sb) in SH.items():
        for c in(9,6): P(f'  {n:18}+{c}',{s:(S(run(s,sf,sb,c)),'none',S(run(s,sf,sb,c,on=lambda t:0))) for s in SEED})
    P('   fire on arrival warmth, T average',{s:S(run(s,.92,.89,w=ARR[s].w,hp=ARR[s].hp,t0=-SEED[s][1])) for s in SEED},'| no fire at all',{s:S(run(s,.92,.89,w=ARR[s].w,hp=ARR[s].hp,t0=-SEED[s][1],on=lambda t:0)) for s in SEED})
    P('   bare open ground, fed fire',{s:S(run(s,0,0)) for s in SEED})
    P('3 pieces needed to keep it alight from .. to ..')
    for a in(20,21,22): P(f'  from {a}:00',{(n,b):{s:round(units(real(a),real(b),SEED[s][0],SH[n][0])/PIECE,1) for s in SEED} for n in('crash hull','T average','T worst wind') for b in(29,30,31)})
    P('  from arrival to 20:00',{s:round(units(-SEED[s][1],real(20),SEED[s][0],.92)/PIECE,1) for s in SEED})
    P('4 the fire burns from 20:00 until ..: does he live')
    for n in('T average','T worst wind'):
        for u in(25,26,27,28,29,29.5,30): P(f'  {n:14}{u%24:4}:00',{s:S(run(s,*SH[n],on=fire(real(u)))) for s in SEED})
    P('  latest clock he can light it, from arrival warmth kept inside with no fire until then')
    for s in SEED: P('  ',s,{u:S(run(s,.92,.89,w=ARR[s].w,hp=ARR[s].hp,t0=-SEED[s][1],on=lambda t,u=u:0. if t<real(u) else 1.)) for u in(19,20,20.5,21,22,23)})
    P('5 trips outside for one piece, 8 s each: warmth cost');
    for u in(20,22,24,26,28): P('  ',u%24,{s:round(8*K*-(chill(nair(real(u))-.06*SEED[s][0],at(nwind(real(u)),SEED[s][0],0))+9),0) for s in SEED})
    TR=[real(x) for x in(22.5,24.3,26,27.5,29)]
    for n in('T average','T worst wind'): P('  ',n,'five trips',{s:S(run(s,*SH[n],trips=TR)) for s in SEED},'two trips',{s:S(run(s,*SH[n],trips=TR[1:3])) for s in SEED})
    P('6 at the door on arrival, no fire: seconds of digging until warmth is gone, until dead');
    for s in SEED:
        z=ARR[s]; w,hp=z.w,z.hp; h=SEED[s][0]; t=0; e=None
        while hp>0 and t<3000:
            w,hp=step(w,hp,chill(DAY-.06*h,at(DAYWIND,h,0))+9,1); t+=1
            if w<=0 and e is None: e=t
        P('  ',s,'felt',round(chill(DAY-.06*h,at(DAYWIND,h,0))+9,1),e,t,'after 30 s',tuple(round(q) for q in (lambda r:(r[0],r[1]))(__import__('functools').reduce(lambda a,_:step(*a,chill(DAY-.06*h,at(DAYWIND,h,0))+9,1),range(30),(z.w,z.hp)))))
    P('7 home next day in the suit',{s:str(Q.home(s)) for s in SEED})
