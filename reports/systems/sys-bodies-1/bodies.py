"""SYS-BODIES-1: how many bodies lie on the ground.  python bodies.py  (writes out.json beside my picture script when given a path)
The curve is raid-tables-1/sums.py, unchanged. The fight is the one of sys-raid-day-2/sums2.py, with the curve, the big one and the charger, and a man who cannot die (so it counts the MOST bodies)."""
import sys,os,random,json,statistics as st
sys.dont_write_bytecode=True; H=os.path.dirname(os.path.abspath(__file__)); sys.path[:0]=[os.path.join(H,"..","raid-tables-1")]
from sums import FROM,SIZE,WAIT,level
ALIVE=[10,18,26,34,40]          # RAID-CURVE-2: most alive at once
LIGHT=24                        # attention a minute in the Watcher's light
BIG=6                           # every 6th machine is a big one (SYS-BRUTE-1)
HP=dict(s=20,b=60,c=100); W=dict(s=1,b=2,c=2)   # health; a body's weight in small machines (charger 2 = 800/400 of CORPSE-COUNT-1; big one 2 = MINE)
SP=dict(s=2.18,b=2.6,c=4.)
RAIDS=dict(short=("Short: found while exploring, level 1",20,LIGHT,60,8,None),
 siege1=("Siege, tier 1",20,20+LIGHT,130,8,100),
 siege2=("Siege, tier 2",60,10+LIGHT,130,4,100),
 daughter=("Running daughter, level 4",75,LIGHT,180,4,None),
 long=("Long stand, 10 minutes, tier 1",20,20+LIGHT,600,8,None))
def waves(start,rate,secs):
    a=start;nxt=0;t=0;out=[]
    while t<secs:
        if t>=nxt: L=level(a); out.append((t,SIZE[L],L)); nxt=t+WAIT[L]
        a=min(100,a+rate/60); t+=1
    return out
def ceiling(start,rate,secs,ring):          # every machine that is sent dies: nothing can lie more
    n=dict(s=0,b=0,c=0);k=0;line=[]
    for i,(t,m,L) in enumerate(waves(start,rate,secs),1):
        for _ in range(m): k+=1; n["b" if k%BIG==0 else "s"]+=1
        if i%ring==0: n["c"]+=1
        line.append((t,sum(n[x]*W[x] for x in n),sum(n.values())))
    return n,line
def fight(h,start,rate,secs,ring,core=None,rounds=10**9,see=26.,aim=.4,rnd=random,dt=.05):
    w=waves(start,rate,secs);t=0;i=k=0;b=[];mag=45;left=rounds-45;busy=0;shot=0;held=0;owed=[];dead=[];capped=0;blast=0;done=False
    while t<secs:
        t+=dt
        while i<len(w) and t>=w[i][0]:
            _,m,L=w[i]; i+=1; n=max(0,min(m,ALIVE[L]-len(b))); capped+=m-n
            for _ in range(n): k+=1; q="b" if k%BIG==0 else "s"; b.append([rnd.uniform(40,55),SP[q]*rnd.uniform(.92,1.08),HP[q],q,False])
            if i%ring==0 and not any(x[3]=="c" for x in b): b.append([55.,SP["c"],HP["c"],"c",True])
        b.sort(key=lambda m:m[0]); owed=[x for x in owed if x>t]
        for m in b:
            if m[3]=="s" and not m[4] and m[0]<25 and held+len(owed)<12: m[4]=True; held+=1
            if m[0]>(1. if m[4] or m[3]!="s" else 2.5): m[0]-=m[1]*dt
        if core and t>=core and not done:      # the core's last blast kills what stands inside 8 m, never a charger (the game today)
            done=True
            for m in [m for m in b if m[0]<=8 and m[3]!="c"]: dead.append((t,m[0],m[3])); held-=m[4] and m[3]=="s"; blast+=1
            b=[m for m in b if m[0]>8 or m[3]=="c"]
        busy-=dt
        while busy<=0 and b and b[0][0]<see:
            if mag==0:
                if left<=0: break
                j=min(45,left); mag=j; left-=j; busy+=2.; continue
            mag-=1; shot+=1; busy+=.1
            if rnd.random()<h:
                b[0][2]-=10
                if b[0][2]<=0:
                    m=b.pop(0); dead.append((t,m[0],m[3])); busy+=aim
                    if m[3]=="s" and m[4]: held-=1; owed.append(t+1.5)
        busy=max(busy,0)
    return dict(dead=dead,shot=shot,capped=capped,blast=blast,left=len(b))
def many(h,key,n=60,**kw):
    _,s,r,secs,ring,core=RAIDS[key]; secs=kw.pop("secs",secs); q=[fight(h,s,r,secs,ring,core,rnd=random.Random(i),**kw) for i in range(n)]; M=lambda f:st.mean(f(x) for x in q)
    al=[d for x in q for d in x["dead"]]; c=lambda T:M(lambda x:sum(d[2]==T for d in x["dead"])); N=max(1,len(al)); tot=sorted(len(x["dead"]) for x in q)
    return dict(s=c("s"),b=c("b"),c=c("c"),n=len(al)/n,hi=tot[-1],w=sum(W[d[2]] for d in al)/n,shot=M(lambda x:x["shot"]),blast=M(lambda x:x["blast"]),in3=sum(d[1]<=3 for d in al)/N,in10=sum(d[1]<=10 for d in al)/N,far=sum(d[1]>10 for d in al)/N,
      line=[sum(W[d[2]] for d in al if d[0]<=T)/n for T in range(0,secs+1,10)])
def when(line,lim): return next((t for t,w,_ in line if w>=lim),None)
NIGHT=8*20      # the hauler starts 2 min after dark, the night is 10 min, it takes 20 a minute: 160 bodies a night, one place
def nights(place_day,days,places=1):      # bodies made each day at each of `places`; the hauler empties one place a night
    p=[0.]*places;top=[]
    for d in range(days):
        p=[x+place_day for x in p]; top.append((max(p),sum(p))); j=max(range(places),key=lambda i:p[i])
        if p[j]>=20: p[j]=max(0,p[j]-NIGHT)
    return top
if __name__=="__main__":
    out=dict(per=[],raids={})
    print("1. SENT A MINUTE at each level (the most bodies a minute)")
    for i in range(5):
        r=SIZE[i]*60/WAIT[i]; ch=[60/WAIT[i]/k for k in (8,4)]; o=dict(level=i+1,all=r,s=r*5/6,b=r/6,c1=ch[0],c2=ch[1],w1=r*7/6+2*ch[0],w2=r*7/6+2*ch[1])
        for h in (.25,.5):   # a person who fights 5 minutes at exactly this level
            q=[fight(h,FROM[i],0,300,8,None,rnd=random.Random(s)) for s in range(30)]; o["k%d"%(h*100)]=st.mean(len(x["dead"]) for x in q)/5; o["r%d"%(h*100)]=st.mean(x["shot"] for x in q)/5
        out["per"].append(o); print("  ",{k:round(v,1) for k,v in o.items()})
    print("2. A RAID")
    for k,(nm,s,r,secs,ring,core) in RAIDS.items():
        n,line=ceiling(s,r,secs,ring); o=dict(name=nm,secs=secs,ceil=dict(n,n=sum(n.values()),w=sum(n[x]*W[x] for x in n)),levels=[(t,L+1) for t,_,L in waves(s,r,secs)]); print(" ",nm,secs,"s  all die:",o["ceil"])
        for h in (.25,.5):
            for nr,rd in (("",10**9),(" 765 rounds",765),(" 315 rounds",315)):
                q=many(h,k,rounds=rd,n=20 if k=="long" else 60); o["h%d%s"%(h*100,{765:"b",315:"g"}.get(rd,""))]=q; print(f"     hits {h:.2f}{nr:11}: bodies {q['n']:5.1f} (most {q['hi']}) = small {q['s']:.1f} big {q['b']:.1f} charger {q['c']:.1f}, weight {q['w']:.0f}, rounds {q['shot']:.0f}, blast {q['blast']:.1f} | within 3 m {q['in3']:.0%}, within 10 m {q['in10']:.0%}, farther {q['far']:.0%}")
        out["raids"][k]=o
    print("3. WHEN ONE RAID BREAKS A LIMIT (weight in small machines), seconds")
    out["brk"]={}
    for k in ("siege1","siege2","daughter"):
        _,s,r,_,ring,core=RAIDS[k]; _,line=ceiling(s,r,3600,ring); row={"all":[when(line,x) for x in (200,400,800)]}
        for h in (.25,.5):
            q=many(h,k,secs=3000,n=4); L=q["line"]; row[h]=[next((i*10 for i,w in enumerate(L) if w>=x),None) for x in (200,400,800)]; row["rounds a min %s"%h]=round(q["shot"]/50)
        out["brk"][k]=row; print("  ",k,row)
    print("4. BETWEEN TWO HAULER VISITS (30 min): bodies, weight. 25 % and 50 % hits, then all that are sent")
    R=out["raids"]; g=lambda k,h:(R[k][h]["n"],R[k][h]["w"]); C=lambda k:(R[k]["ceil"]["n"],R[k]["ceil"]["w"]); out["day"]=[]
    for nm,k,n,a,b,full in (("one tier 1 siege","siege1",1,"h25b","h50b",1),("three tier 1 sieges","siege1",3,"h25b","h50b",1),("three tier 2 sieges","siege2",3,"h25b","h50b",1),("four visits to a daughter, 7 magazines each","daughter",4,"h25g","h50g",0),
        ("10 minutes, rounds without end","long",1,"h25","h50",1),("four players, one tier 1 siege","siege1",4,"h25b","h50b",1),("four players, one tier 2 siege","siege2",4,"h25b","h50b",1),("four players, a daughter, 765 rounds each","daughter",4,"h25b","h50b",1)):
        q=[(x[0]*n,x[1]*n) for x in (g(k,a),g(k,b))]+([(C(k)[0]*n,C(k)[1]*n)] if full else []); out["day"].append((nm,q)); print("  ",nm,[(round(x),round(w)) for x,w in q])
    kg=7/6; print("   limits in mixed bodies (one big in six weighs 2):",[round(x/kg) for x in (200,400,800)])
    print("5. NIGHTS at one place: bodies a day, then the first day the pile (before the hauler) passes 343 and 686 bodies, of 200 days"); out["nights"]={}
    for d in (19,45,90,160,180,200,250,300,400):
        T=[x[0] for x in nights(d,200)]; f=lambda L:next((i+1 for i,x in enumerate(T) if x>L),None); out["nights"][d]=(f(343),f(686),T[:30]); print("  ",d,f(343),f(686),"day 10:",round(T[9]))
    print("   three places at once, all bodies, day 10 and 30:",{d:(round(nights(d,30,3)[9][1]),round(nights(d,30,3)[29][1])) for d in (30,45,53,60,90)})
    print("6. TIER 2 SIEGE with the tier rules to try, 765 rounds: bodies, weight, weight of three"); base=dict(HP)
    for t,x in (("health x1.3",1.3),("health x1.3, gun x1.7",1.3/1.7)):
        HP.update({k:v*x for k,v in base.items()})
        for h in (.25,.5): q=many(h,"siege2",rounds=765); print(f"    {t:22} hits {h:.2f}: {q['n']:.0f} {q['w']:.0f} {q['w']*3:.0f}")
    HP.update(base)
    if len(sys.argv)>1: json.dump(out,open(sys.argv[1],"w"))
