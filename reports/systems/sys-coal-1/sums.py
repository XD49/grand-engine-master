# SYS-COAL-1: how long wood burns in the game's own rule, what one missed feeding costs, what a coal bed changes.
# Code (origin/survival/one-1): life = lifeS*cm^lifePow / burnSpeed * fuelLastsMul; it flames for 1-sqrt(emberShare) of it; embers 0.3 of it.
# Wind in the open eats x(1+0.25*wind). CW-11: embers warm him about 40 game min (33 s), a new piece catches on them in 30 s at most.
import math
FL=1-math.sqrt(.15); NIGHT=10.0; K=.104; HX=1.5; GOOD=17; BED=4; CLOTH=6
def life(cm,lifeS=120,pow_=1.6,mul=3,speed=3): return lifeS*cm**pow_/speed*mul/60
def show(nm,cap=1e9,**k):
    print(nm)
    for n,cm in (("wreck piece",1.8),("stick",2.0),("log",10.2),("round",25)):
        L=min(life(cm,**k),cap/FL); print("  %-12s flames %.1f min in shelter, %.1f in 6 m/s wind, embers %.1f more"%(n,L*FL,L*FL/2.5,L*.3))
def air(t): return -4-10*(1-(1-t/NIGHT)**3)      # dusk -4, end of night -14, the code's curve
def night(fed,burn,coal,cloth=CLOTH):               # fed = minutes he feeds; returns lowest warmth, health at dawn, minute the warmth is empty
    w=h=100.0; t=0; dt=1/60; low=100; e=dead=None
    while t<NIGHT:
        last=max([f for f in fed if f<=t],default=None)
        f=GOOD if last is not None and t-last<burn else (GOOD*.5 if last is not None and t-last<burn+.55 else 0)
        if coal: f=max(f,BED)
        felt=air(t)+cloth+f
        if w<=0 and felt<0: h+=K*felt*HX
        else: w=min(100,max(0,w+K*felt))
        low=min(low,w)
        if w<=0 and e is None: e=round(t,1)
        if h<=0: return "dies at %.1f min, warmth empty at %.1f"%(t,e)
        t+=dt
    return "lowest warmth %.0f, health at dawn %.0f, warmth empty at %s"%(low,h,e)
if __name__=="__main__":
    show("IN THE GAME NOW"); show("MY PROPOSAL: no piece flames over 7 min (only the burning away, heat as today)",cap=7); show("WITHOUT THE x3 OF 17 DEC",mul=1)
    print("unchanged up to %.1f cm"%((7/FL/life(1))**(1/1.6)))
    b=7.0
    for nm,f in (("both feedings",(0,b)),("second one missed",(0,)),("second one 1 min late",(0,b+1)),("both missed",())):
        for c in (0,1): print("%-22s %-5s"%(nm,"coal" if c else "wood"),night(f,b,c), "| no clothes:",night(f,b,c,0))
    print("felt at dawn: good fire",air(10)+CLOTH+GOOD,"coal bed",air(10)+CLOTH+BED,"no fire",air(10)+CLOTH)
