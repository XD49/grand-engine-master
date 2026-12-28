# SYS-TUMBLE-1: what a tumble costs. The fall rule is MoveSettings.cs FallRules.Hurt; the slope share is Systems' stand-in.
FREE,AT2,PERM,SOFT=1.5,10.,10.,.5
def fall(h,soft=False):
    if h<FREE: return 0.
    x=AT2*(h-FREE)/(2-FREE) if h<=2 else AT2+PERM*(h-2)
    return x*(SOFT if soft else 1)
LOW,TOP,LEAST=42.,75.,1/3     # stand-in: a third of the fall rule at 42 degrees, all of it at 75
def share(deg): return LEAST+(1-LEAST)*min(1,max(0,(deg-LOW)/(TOP-LOW)))
def soft_slope(h,deg,soft=False): return fall(h,soft)*share(deg)
def deadly(f):                # the lowest height that takes 100 health
    h=0.
    while f(h)<100: h+=.01
    return h
BACK=.67                      # health back each second while warmth is 50 or more (the sheet, cold.health_back)
if __name__=="__main__":
    print("share",{d:round(share(d),2) for d in (42,45,50,55,60,61,75)})
    print("height | full rule, hard snow, loose snow | softer at 45, 50, 60 degrees (hard)")
    for h in (1,2,3,4,6,8,10,11,15,20): print(h,round(fall(h)),round(fall(h,1)),[round(soft_slope(h,d)) for d in (45,50,60)],"minutes to heal full rule",round(fall(h)/BACK/60,1))
    print("kills from full health at: full",round(deadly(fall),1),"loose",round(deadly(lambda h:fall(h,1)),1),"softer",{d:(round(deadly(lambda h:soft_slope(h,d)),1),round(deadly(lambda h:soft_slope(h,d,1)),1)) for d in (45,50,60)})
    for h in (.7,6.2,6.4): print("place",h,"full",round(fall(h)),round(fall(h,1)),"softer 61",round(soft_slope(h,61)),round(soft_slope(h,61,1)))
