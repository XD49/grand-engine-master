# SYS-DAUGHTER-1: every counted number on the page. python -B count.py
import sys,os,json,statistics as st; HERE=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,HERE+"/../raid-tables-1"); from sums import raid,tot,SIZE,WAIT,FROM
D=json.load(open(HERE+"/home_spots.json"))                 # metres in a straight line from home to each daughter, 50 seeds, Level Designer's study land
R=[(1500,4),(2500,2),(4000,1)]                              # STAND-INS: a daughter within this many metres sends this many night attacks in 8 nights
DAY,NIGHT,AFTER,RATE,LEAST=20,10,2,20,5                    # minutes; hauler after dark; bodies a minute; STAND-IN: loot is safe this long at least
def sends(m): return next((n for r,n in R if m<=r),0)
def nights(x,taken,asleep=0): x=[v for v in x if v>asleep]; return sum(sends(v) for v in sorted(x)[taken:])
def taken_by(end,least=LEAST,n=84):                          # minute it starts, bodies of n it gets before the day comes
    h=hauler(end,least); return h,min(n,int((30-h%30)*RATE))
def hauler(end,least=LEAST):                                # minute the hauler starts on a fight that ended at this minute; None = it would be day, so the next night
    t=end+least
    for k in range(4):
        a,b=k*30+DAY+AFTER,(k+1)*30
        if max(a,t)<b: return max(a,t)
if __name__=="__main__":
    X=[list(d.values()) for d in D.values()]
    print("home inside 800 m of a daughter:",[s for s,d in D.items() if min(d.values())<=800])
    for r in(1500,2500,4000): c=[sum(v<=r for v in x) for x in X]; print("daughters within",r,min(c),st.median(c),max(c))
    for k in range(5): v=[nights(x,k) for x in X]; print("night attacks in 8 nights, nearest",k,"taken: least, middle, most",min(v),st.median(v),max(v),"seeds with none",v.count(0))
    for a in(0,1500,2500): v=[nights(x,0,a) for x in X]; print("asleep within",a,"m, none taken:",min(v),st.median(v),max(v))
    print("circle of 800 m:",round(3.14159*.8**2,2),"km2, eight at most",round(8*3.14159*.64/(3.14159*36)*100),"% of a round land 12 km across")
    for L in(3,4,5):
        w=raid(FROM[L-1],0,600); m=[tot(w,t) for t in(60,120,180)]; last=next(t for t in range(600) if tot(w,t)*2>7*45)
        print("level",L,"after 1,2,3 min",m,"rounds",[x*2 for x in m],"magazines",[round(x*2/45,1) for x in m],"7 magazines last",last,"s; hidden: free after",FROM[L-1]/2,"s; in the light level 5 after",round(max(0,90-FROM[L-1])/24*60),"s")
    for e in(4,12,19,22,26): print("fight ends at minute",e,"| safe for, bodies taken of 84:"," ".join(f"[at least {q} min: {taken_by(e,q)[0]-e} min, {taken_by(e,q)[1]}]" for q in(0,5,10)),"| until dawn:",(30 if e<=30-84/RATE else 60)-84/RATE-e,"| next night:",hauler(e,0)+30-e)
    print("84 bodies take",84/RATE,"min; scavengers by dark:",(DAY-4-3)*2*2,"; killing 228 takes magazines",round(456/45,1),"and gives parts",228//20,"; 7 magazines kill",7*45//2,"and give parts",7*45//2//20)
