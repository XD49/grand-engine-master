# Lowest health on the way, who gets cold, the wreck wood from arrival, and the other way (colder air above the cliff). Run: python -B more.py
from nights import *
P=print
a={(s,x,v):trip(s,x,v) for s in W for x,v in CASES}
P('lowest health ON the way, 36 walks',round(min(z.lowh for z in a.values())),'| walks that lose health',[(s,round(1/x,2),v,f'low warmth {z.low:.0f} low health {z.lowh:.0f} end {z.hp:.0f}') for (s,x,v),z in a.items() if z.lowh<99.5])
P('warmth at the wreck, lowest',round(min(z.w for z in a.values())),'| latest at the wreck, minute',round(max(z.t for z in a.values())/60,1))
for g in(1.25,1.5,1.6,1.8,2.):
    b=[trip(s,x,v,G=g) for s in W for x,v in CASES]; P('extra',g,'lives',sum(z.dead is None for z in b),'lowest health',round(min(z.lowh if not z.dead else 0 for z in b)),'no suit, normal',[str(trip(s,1,1.2,got=False,G=g)) for s in W],'hurried',[str(trip(s,1/1.15,1.2,got=False,G=g)) for s in W])
P('day winds, normal speed',{v:[f'{str(z)} low {z.lowh:.0f}' for z in(trip(s,1,v) for s in W)] for v in(1.2,1.5,2.,2.25,2.5,3.)})
P('--- the other way: no extra wind, the air above the cliff D colder, suit warmer')
def cold(s,x,v,D,c,Ls,got=True):
    q=W[s]; z=Q.R(x,v,keep(MADE,RAMP)).go(q['low'],6).go(q['climb'],6)
    if got: z.stand(30,q['climb'][-1][0],6-D); z.ch=keep(Ls,RAMP)
    return z.go(q[BEST[s]],(c if got else 6)-D)
for D in(2,3,4,5,6):
    for c in(9,10,12):
        b=[cold(s,x,v,D,c,2.5) for s in W for x,v in CASES]; n=[cold(s,1,1.2,D,c,2.5,False) for s in W]
        P(' colder by',D,'suit',c,'lives',sum(z.dead is None for z in b),'lowest health',round(min(z.lowh if not z.dead else 0 for z in b)),'no suit',[str(z) for z in n])
P('--- weak point 7: a shelter 70% closed, a small fire (+15), low ground, whole night')
def small(c,ch,heat=15.,sh=.7):
    w=hp_=100.;low=100.;t=0.
    while t<NIGHT:
        x=ch(nair(t),nwind(t)*(1-.85*sh))+c+heat; w,hp_=step(w,hp_,x,1); low=min(low,w)
        if x>=0 and w>=50: hp_=min(100,hp_+.67)
        t+=1/60
        if hp_<=0: return f'dead {t:.1f}'
    return f'w{w:.0f} h{hp_:.0f} lowest warmth {low:.0f}'
for n,c,ch in(('made today',6,C.chill),('made new',6,keep(MADE,RAMP)),('suit today',9,C.chill),('suit new',9,keep(SUIT,RAMP))): P(' ',n,small(c,ch),'| no fire',small(c,ch,0))
P('--- wood in T, pieces burnt until 05:30, lit on arrival / at 20:00, average and worst wind')
def burn(h,sf,t,ex):
    s=0
    while t<F.real(29.5): v=(nwind(t) if t>=0 else 1.2)*min(2,1+.0033*h)+ex; s+=1+.25*v*(1-.85*sf); t+=1/60
    return s/F.PIECE
for s in W:
    h=W[s][BEST[s]][-1][0]; ar=-(20-trip(s,1,1.2).t/60)
    P(' ',s,{(n,e):[round(burn(h,sf,t,e),1) for t in(ar,F.real(20))] for n,sf in(('average',.92),('worst',.75)) for e in(0,G)})
P('--- a bad day only above the cliff: low wind stays 1.2 or 2, the extra grows. In the suit; 20 min at the crash stays warm up to 2')
for g in(1.6,2.,2.5,3.,3.5,4.): P(' extra',g,{v:[str(trip(s,1,v,G=g)) for s in W] for v in(1.2,2.)},'the way home',{v:[str(home(s,1,v,G=g)) for s in W] for v in(1.2,2.)})
P('--- T at Art worst by the fire, 0.57 at both, suit / made',[night(W[s][BEST[s]][-1][0],.75,.57,9,keep(SUIT,RAMP)) for s in W],[night(W[s][BEST[s]][-1][0],.75,.57,6,keep(MADE,RAMP)) for s in W])
P('--- same, today rules, SYS-FINDS-1',[F.S(F.run(s,.75,.57,c)) for c in(9,6) for s in W])
P('--- 2 pieces on arrival, 6 at dark, in T worst: seconds burnt till 20:00 not counted; pieces from 20:00',[round(burn(W[s][BEST[s]][-1][0],.75,F.real(20),G),1) for s in W])
P('arrival, minute of the day',{s:round(trip(s,1,1.2).t/60,1) for s in W})
