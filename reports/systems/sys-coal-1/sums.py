# SYS-COAL-1: how long wood burns in the game's own rule, what one missed feeding costs, what a coal bed changes.
# Code (origin/survival/one-1): life = lifeS*cm^lifePow / burnSpeed * fuelLastsMul; it flames for 1-sqrt(emberShare) of it; embers 0.3 of it.
# Wind in the open eats x(1+0.25*wind). CW-11: embers warm him about 40 game min (33 s), a new piece catches on them in 30 s at most.
import math,os,sys
FL=1-math.sqrt(.15); BED=(0,4,8,10,12); CLOTH=6
def life(cm,lifeS=120,pow_=1.6,mul=3,speed=3): return lifeS*cm**pow_/speed*mul/60
def show(nm,cap=1e9,**k):
    print(nm)
    for n,cm in (("wreck piece",1.8),("stick",2.0),("log",10.2),("round",25)):
        L=min(life(cm,**k),cap/FL); print("  %-12s flames %.1f min in shelter, %.1f in 6 m/s wind, embers %.1f more"%(n,L*FL,L*FL/2.5,L*.3))
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..')); import cold_rules as C   # the game's own night air and fire heat
def night(fed,burn,bed,cloth=CLOTH):   # fed = minutes he feeds, bed = degrees of a coal bed; a closed hut, no wind
    def heat(t):
        last=max([f for f in fed if f<=t],default=None)
        f=C.FIRE if last is not None and t-last<burn else (C.FIRE*C.EMBER if last is not None and t-last<burn+.55 else 0)
        return max(f,bed)
    d,low,h,e=C.night(cloth,heat,wind=False)
    return "dies at %.1f min, warmth empty at %.1f"%(d,e) if d is not None else "lowest warmth %.0f, health at dawn %.0f, warmth empty at %s"%(low,h,e and round(e,1))
if __name__=="__main__":
    show("IN THE GAME NOW"); show("MY PROPOSAL: no piece flames over 7 min (only the burning away, heat as today)",cap=7); show("WITHOUT THE x3 OF 17 DEC",mul=1)
    print("unchanged up to %.1f cm"%((7/FL/life(1))**(1/1.6)))
    for b in (7.0,6.5):
     print('logs of',b,'min')
     for nm,f in (("both feedings",(0,b)),("second one missed",(0,)),("second one 1 min late",(0,b+1)),("both missed",())):
         for c in BED: print("%-22s bed %+3d"%(nm,c),night(f,b,c), "| no clothes:",night(f,b,c,0),"| flight suit +9:",night(f,b,c,9))
    print("felt at the coldest: good fire %+.0f, no fire %+.0f, beds"%(C.nair(8*C.HOUR)+CLOTH+C.FIRE,C.nair(8*C.HOUR)+CLOTH),[round(C.nair(8*C.HOUR)+CLOTH+c,1) for c in BED[1:]])
