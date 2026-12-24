# SYS-WRECK-3: the cold on the marked way (LD-ABOVE-1), and how much room for error each change gives. Run: python -B cold.py
# New since SYS-WRECK-2, read in LoopNight.asset and ColdBody.cs: under 60 health his legs give 0.7 of the speed, under 25 only 0.3, and he stumbles (x0.95).
# Health comes back 0.67 a second when warmth is 50 or more and he does not lose any.
import json,os,sys; O=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,O+'/..'); import cold_rules as C
from cold_rules import *
W=json.load(open(O+'/ways.json')); S30=1/.7            # 30% slower = 0.7 of the speed = 1.43 times the minutes
LAY=30; STAY=60; TAKE=30                               # guesses, seconds: lay and light a fire; stand at it; take and put on the suit
def ease(a,v):                                         # wind chill without the jump: the public index has its own line under 5 km/h
    k=v*3.6; return a+(-1.59+.1345*a)/5*k if k<5 else C.chill(a,v)
def late(a,v): return a if v<=2.4 else a+(C.chill(a,v)-a)*min(1,(v-2.4)/1.)   # a wind up to 2.4 m/s at his place (2 m/s on low ground, 60 m up) chills nothing, whole again at 3.4: the night's 6 m/s stays as it is
class R:
    def __init__(z,slow=1.,wind=DAYWIND,chill=C.chill,t=0.): z.w=z.hp=100.; z.t=t*60; z.slow=slow; z.wind=wind; z.ch=chill; z.dead=None; z.low=100.; z.lowh=100.; z.log=[]
    def air(z):
        T=z.t/60; return (nair(T-20),nwind(T-20)*(z.wind/DAYWIND if T<21 else 1)) if 20<=T<30 else (DAY,z.wind)
    def legs(z): return 1 if z.hp>=60 else .7*.95 if z.hp>=25 else .3*.95
    def tick(z,h,c,dt,heat=0,cut=0):
        if z.dead is not None: return
        a,v=z.air(); x=z.ch(a-.06*h,v*min(2,1+.0033*h)*(1-cut))+c+heat; z.w,z.hp=step(z.w,z.hp,x,dt)
        if x>=0 and z.w>=50: z.hp=min(100.,z.hp+.67*dt)
        z.t+=dt; z.low=min(z.low,z.w); z.lowh=min(z.lowh,z.hp)
        if z.hp<=0: z.dead=z.t/60
    def go(z,pts,c,cut=0):
        for h,s in pts:
            left=s*z.slow
            while left>1e-6 and z.dead is None: d=min(1.,left/z.legs()); z.tick(h,c,d,0,cut); left-=d*z.legs()
        z.log.append((round(z.t/60,1),round(z.w),round(z.hp))); return z
    def stand(z,sec,h,c,heat=0,cut=0):
        for _ in range(int(sec)): z.tick(h,c,1,heat,cut)
        return z
    def fire(z,h,c): z.stand(LAY,h,c); return z.stand(STAY,h,c,openfire(z.wind))
    def __str__(z): return f"DEAD {z.dead:.1f}" if z.dead is not None else f"w{z.w:.0f} h{z.hp:.0f} @{z.t/60:.1f}"
def cutin(l,n): k=len(l)*n; return l[:int(k)],l[int(k):]
def first(s,slow=1.,wind=DAYWIND,suit=9,chill=C.chill,cut=0.,to='up',made=6,fires=()):   # crash -> hand way -> suit at the top -> the wreck. fires: 'low' half way to the foot, 'foot', 'top', 'half' of the upper way
    q=W[s]; z=R(slow,wind,chill); a,b=cutin(q['low'],.5); u,v=cutin(q[to],.5); top=q['climb'][-1][0]
    z.go(a,made); 'low' in fires and z.fire(a[-1][0],made); z.go(b,made); 'foot' in fires and z.fire(b[-1][0],made)
    z.go(q['climb'],made).stand(TAKE,top,made); 'top' in fires and z.fire(top,suit)
    z.go(u,suit,cut); 'half' in fires and z.fire(u[-1][0],suit); return z.go(v,suit,cut)
def back(l): return l[::-1]
def home(s,suit=9,slow=1.,wind=DAYWIND,chill=C.chill,to='up'): q=W[s]; return R(slow,wind,chill).go(back(q[to]),suit).go(back(q['climb']),suit).go(back(q['low']),suit)
def camp(s,suit=9,slow=1.,wind=DAYWIND,chill=C.chill,fire=True):
    q=W[s]; z=R(slow,wind,chill).go(q['camp'],suit)
    if fire: z.fire(q['camp'][-1][0],suit)
    return z.go(back(q['camp']),suit)
CASES=[(1/f,v) for f in(1.,.85,.7) for v in(1.2,1.4,1.7,2.)]
def room(s,**k): return min((first(s,a,b,**k) for a,b in CASES),key=lambda z:(z.dead is None,z.lowh,z.low))   # the worst of twelve trips
def least(s,chill,to,cases=CASES,made=6,fires=()):  # smallest suit that keeps his health whole in every case
    for c in range(6,26):
        if all((z:=first(s,a,b,suit=c,chill=chill,to=to,made=made,fires=fires)).dead is None and z.lowh>=99 for a,b in cases): return c
if __name__=='__main__':
    P=print
    P("1 the plan as it stands (made +6, suit +9 at the top), day wind 1.2: half way, foot, top, half way, wreck as (min, warmth, health)")
    for s in W: z=first(s); P(' ',s,z.log,z,'| home next day',home(s),'| wreck to camp and back',camp(s,fire=False),'with a fire there',camp(s))
    P("2 today's plan against slow and wind")
    for s in W:
        for n,f in(('normal',1),('10% slower',.9),('20%',.8),('30%',.7)): P(' ',s,f'{n:11}',{v:str(first(s,1/f,v)) for v in(1.2,1.4,1.7,2.)})
    P("  without any suit found, +6 all the way:",{s:str(first(s,suit=6)) for s in W}); P("  in +6 on flat ground, minutes to death by wind:",{v:round(next(t for t in range(1,99999) if (lambda x:t*-x*.104>=100+100/1.5)(felt(DAY,v,0,0,6)))/60,1) for v in(1.4,1.7,2.)})
    P("3 changes: a = 30% slower at 2 m/s | b = 30% slower at 1.2 | c = normal speed at 2")
    N=dict(to='near'); L=dict(chill=late)
    T={'today':{},'no jump, index line':dict(chill=ease),'no chill to 2 m/s':L,'near wreck':N,'no chill, near':{**L,**N},**{f'suit +{c}':dict(suit=c) for c in(11,12,13,15)},'suit stops 85% wind':dict(cut=.85),'made +9':dict(made=9),'made +9 suit +15':dict(made=9,suit=15),
       'fire half':dict(fires=('half',)),'fire foot, half':dict(fires=('foot','half')),'fire low, foot, top, half':dict(fires=('low','foot','top','half')),**{f'no chill, suit +{c}':dict(suit=c,**L) for c in(10,11,12)},**{f'no chill, near, suit +{c}':dict(suit=c,**L,**N) for c in(10,11,12)}}
    for n,k in T.items(): P(f'  {n:27}',' | '.join(f"{s}: {str(first(s,S30,2.,**k)):16} {str(first(s,S30,1.2,**k)):16} {str(first(s,1,2.,**k)):16}" for s in W))
    P("4 the smallest suit that never empties his warmth, in all twelve trips (normal to 30% slower, 1.2 to 2 m/s)")
    calm=[c for c in CASES if c[1]==1.2]
    for n,ch,cs in(('today, but the day wind never leaves 1.2',C.chill,calm),('no chill to 2 m/s',late,CASES),('today with all winds',C.chill,CASES)):
        for to in('up','near'): P(f'  {n:42}{to:5}',{s:least(s,ch,to,cs) for s in W})
    P('  today, all winds, made +12:',{s:least(s,C.chill,'near',made=12) for s in W})
    P("5 night, home and camp for the picks")
    for c in(9,10,11,12):
        fire=lambda t:FIRE; h={s:W[s]['up'][-1][0] for s in W}
        P(f'  +{c}: night in the wreck, fed fire',[say(night(c,fire,h[s])) for s in W],'fire out 3 min',[say(night(c,lambda t:0 if 5.55<=t<8 else FIRE*.5 if 5<=t<5.55 else FIRE,h[s])) for s in W],'no fire',[say(night(c,lambda t:0,h[s])) for s in W],'open, fed fire',[say(night(c,lambda t:openfire(nwind(t)),h[s],0)) for s in W])
        P(f'     home at 30% slower: 1.2 m/s',[str(home(s,c,S30)) for s in W],'2 m/s no chill',[str(home(s,c,S30,2.,late)) for s in W],'camp and back, fire there, no chill 2 m/s 30% slower',[str(camp(s,c,S30,2.,late)) for s in W])
    P("6 the pick: clothes keep out a wind up to 2 m/s, wreck near on seed 3 (+9 suit). And what the suit is worth")
    best={'1':'up','2':'up','3':'near'}
    for c in(6,7,8,9,10): P(f'  +{c} above:',{s:[str(first(s,a,b,suit=c,chill=late,to=best[s])) for a,b in((1,1.2),(1,2.),(S30,2.))] for s in W})
    P('  worst of twelve at +9:',{s:str(room(s,chill=late,to=best[s])) for s in W},'| 40% slower (over 500 kg):',{s:str(first(s,1/.6,2.,chill=late,to=best[s])) for s in W},'| lost for 3 min at the top:',{s:str(R(1,2.,late).go(W[s]['low'],6).go(W[s]['climb'],6).stand(180,W[s]['climb'][-1][0],6).go(W[s][best[s]],9)) for s in W})
    P('  wind on that day, normal speed:',{s:{v:str(first(s,1,v,chill=late,to=best[s])) for v in(2.5,3.,4.)} for s in W}); P('  home, 30% slower, 2 m/s:',[str(home(s,9,S30,2.,late,best[s])) for s in W])
    P('  the made clothes alone at the crash, 20 minutes at',{v:str(R(1,v,late).stand(1200,0,6)) for v in(1.2,1.7,2.,2.5,3.)})
    P("7 the later trip: a night at the cold camp, then to 300 m from the Watcher and back to the camp in one day. Smallest total of warm things, warmth never empty; and the lowest where he lives at all")
    def watch(s,c,slow,ch,wind=1.2): q=W[s]['last']; return R(slow,wind,ch).go(q,c).go(back(q),c)
    for n,ch in(('today',C.chill),('clothes keep out 2 m/s',late)):
        for nm,sl in(('normal',1),('10% slower',1/.9),('30% slower',S30)):
            P(f'  {n:24}{nm:11}',{s:tuple(next((c for c in range(6,40) if (z:=watch(s,c,sl,ch)).dead is None and z.lowh>=lim and z.low>=lw),None) for lim,lw in((99,1),(1,0),(99,20))) for s in W},{s:round(watch(s,40,sl,ch).t/60,1) for s in W})
    P('  felt there, no clothes:',{s:(round(W[s]['last'][-1][0]),round(felt(DAY,1.2,W[s]['last'][-1][0]),1),round(late(DAY-.06*W[s]['last'][-1][0],1.2*min(2,1+.0033*W[s]['last'][-1][0])),1)) for s in W})
    P('  the night in the open camp by a fed fire, clothes needed to live:',{s:next((c for c in range(6,40) if night(c,lambda t:openfire(nwind(t)),W[s]['camp'][-1][0],0)[0] is None),None) for s in W},'and behind a wall that cuts the wind (shelter 0.89):',{s:next((c for c in range(6,40) if night(c,lambda t:FIRE,W[s]['camp'][-1][0],HULL)[0] is None),None) for s in W})
    P("snow: speed on flat ground by loose snow, share of the 1.75 m/s the Level Designer counts:",{d:round(2.175*float(np.interp(d/85,[0,.18,.53,.88],[1,.8,.5,.22]))*(1-.15*(lambda x:x*x*(3-2*x))(min(1,max(0,(d/85-.325)/.21))))/1.75,2) for d in(0,10,15,20,25,30,35,40)})
    def withfire(s,c,ch): q=W[s]['last']; a,b=cutin(q,.5); return R(1,1.2,ch).go(a,c).fire(a[-1][0],c).go(b,c).go(back(b),c).fire(a[-1][0],c).go(back(a),c)
    P('  with a fire half way, both ways:',{n:{s:(next((c for c in range(6,40) if (z:=withfire(s,c,ch)).dead is None and z.lowh>=99),None),round(withfire(s,40,ch).t/60,1)) for s in W} for n,ch in(('today',C.chill),('clothes',late))})
