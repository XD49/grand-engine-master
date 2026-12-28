# SYS-COAL-2: coal as a plain better fuel. Run: python -B sums.py > sums_out.txt
import os,sys
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..')); import cold_rules as C
LOG=7.; COAL=100.; DAYNIGHT=30.; UP=1.2        # minutes a log, minutes a crate, day + night, heat against wood (the last two are my proposals)
WOOD=C.FIRE; HOT=WOOD*UP
def n(cloth,heat,**k): return C.say(C.night(cloth,heat,**k))
def windy(k): return lambda t:k*C.openfire(C.nwind(t))
if __name__=="__main__":
    print("fire heat, closed hut: wood +%.0f, coal +%.0f"%(WOOD,HOT))
    print("felt at the coldest, +6 clothes, closed hut: wood %+.1f coal %+.1f none %+.1f"%tuple(C.nair(8*C.HOUR)+6+h for h in(WOOD,HOT,0)))
    for c in(6,9): print("closed hut, clothes +%d, fire burns all night: wood"%c,n(c,lambda t:WOOD,wind=False),"| coal",n(c,lambda t:HOT,wind=False))
    for sh in(0,.3,.5,.7,.89):
        f=lambda k:(lambda t:k*(C.openfire(C.nwind(t))+(WOOD-C.openfire(C.nwind(t)))*sh))
        print("walls keep out %d%% of the wind, +6: wood"%(sh*85),n(6,f(1),shelter=sh),"| coal",n(6,f(UP),shelter=sh), "| felt at the coldest %.1f / %.1f"%tuple(C.felt(-20.5,6,0,sh,6,f(k)(7))for k in(1,UP)))
    print("few lumps, heat = share of a crate (linear, a guess), closed hut, no wood:")
    for l in(3,5,8,10,12,15,20): print("  %2d lumps +%.0f:"%(l,HOT*l/20),n(6,lambda t:HOT*l/20,wind=False),"| suit +9",n(9,lambda t:HOT*l/20,wind=False))
    for l in(5,): print("  5 lumps that burn at full heat, one after the other: %.1f min"%(COAL*l/20))
    print("warmth 0 to 100 at the fire, evening air -9.4, closed hut: wood %.0f s, coal %.0f s"%tuple(100/(C.K*(-9.4+6+h)) for h in(WOOD,HOT)))
    print("nights: goes out, laid at dusk, after minutes",[(b,round(b/DAYNIGHT,2)) for b in(7,14,30,45,60,90,120)])
    for b in(45,60,75,90):   # coal laid at dusk of night 1, nobody touches it: which night does it stop, and what does it cost
        k=int(b//DAYNIGHT); t=b-k*DAYNIGHT
        print("  %d min: goes out %.0f min after dusk of night %d ->"%(b,t,k+1), n(6,lambda x:HOT if x<t else 0,wind=False))
    top=[h for h in range(0,800,25)]
    for nm,k in(("wood",1),("coal",UP)):
        for c in(6,9): print("highest closed camp that lives, %s, +%d:"%(nm,c),max(h for h in top if C.night(c,lambda t:k*WOOD,h=h,shelter=.89)[0] is None and C.night(c,lambda t:k*WOOD,h=h,shelter=.89)[2]>=100),"m, no health lost")
    LOGS=4; print("3 nights: wood %d logs = %.1f big trees = %.0f min chopping; coal 1 crate"%(3*LOGS,3*LOGS/6,3*LOGS/6*3.9))
    print("fire kept burning day and night for 90 min on wood: %.0f logs"%(COAL/LOG*2))
    for turret in(0,1): print("a sledge (4 crates), turret %s: %.0f nights"%("runs every night" if turret else "off",4/(1/3+turret)))
    print("walk there and back to the first coal, minutes, seeds 1 to 3:",[2*m for m in(5,8,6)])
    print("open wind 6 m/s, burn time / 2.5: log %.1f, coal crate %.0f"%(LOG/2.5,COAL/2.5))
    print("how much hotter should it be? open field in the night wind, no walls, fire burns all night; and the highest closed camp in +6")
    for u in(1,1.1,1.2,1.25,1.3,1.4,1.5):
        print("  x%.2f (+%.0f closed): +6"%(u,WOOD*u),n(6,windy(u),shelter=0),"| +9",n(9,windy(u),shelter=0),"| camp to",max(h for h in top if C.night(6,lambda t:u*WOOD,h=h,shelter=.89)[0] is None and C.night(6,lambda t:u*WOOD,h=h,shelter=.89)[2]>=100),"m | 5 lumps closed hut",n(6,lambda t:WOOD*u/4,wind=False),"| wall 25%:",n(6,lambda t:u*(C.openfire(C.nwind(t))+(WOOD-C.openfire(C.nwind(t)))*.3),shelter=.3))
