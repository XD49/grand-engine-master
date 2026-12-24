# SYS-RAID-DAY-2: the count of SYS-RAID-DAY-1 set beside the bot's runs (survival/sleeper-1 8ca10b18a, reports/sleeper1/walk).
import sys,os,random,re,statistics as st
sys.dont_write_bytecode=True; sys.path[:0]=[os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","sys-raid-day-1")]
import sums; C=sums.C
# what differs from version 1: the raid clock starts when the Watcher FINDS him (20 to 22 s after the fire is lit in the runs, version 1 had 9.6 s),
# the rounds he really has, the health he starts with, he shoots from 26 m (the bot's own number, version 1 guessed 35)
AT,N=sums.AT,sums.N; FOUND=21.
def fight(h,rounds,hp0=100.,see=26.,aim=.4,rnd=random,dt=.05,rps=sums.RPS,found=FOUND):
    t=0;hp=hp0;b=[];mag=45;left=rounds-45;busy=0;shot=kills=i=sent=0;bites=[0.]*3;held=0;owed=[];dry=None;nb=0
    while t<120:
        t+=dt; hp=min(100,hp+.67*dt)
        while i<9 and t>=found+AT[i]:
            n=min(N[i],40-len(b)); sent+=n; i+=1
            for _ in range(n): b.append([rnd.uniform(40,55),sums.WALK*rnd.uniform(.92,1.08),20,"-"])
        b.sort(key=lambda m:m[0]); owed=[x for x in owed if x>t]
        for m in b:
            if m[3]!="h" and m[0]<25 and held+len(owed)<12: m[3]="h"; held+=1
            if m[0]>(1. if m[3]=="h" else 2.5): m[0]-=m[1]*dt
        at=sum(1 for m in b if m[3]=="h" and m[0]<=1.35)
        for k in range(3):
            if at>k:
                if bites[k]<.7<=bites[k]+dt: hp-=14; nb+=1
                bites[k]=(bites[k]+dt)%sums.CYC
            else: bites[k]=0
        if hp<=0: break
        busy-=dt
        while busy<=0 and b and b[0][0]<see:
            if mag==0:
                if left<=0: dry=dry or t; break
                k=min(45,left); mag=k; left-=k; busy+=2.; continue
            mag-=1; shot+=1; busy+=1/rps
            if rnd.random()<h:
                b[0][2]-=10
                if b[0][2]<=0:
                    if b[0][3]=="h": held-=1; owed.append(t+1.5)
                    b.pop(0); kills+=1; busy+=aim
        busy=max(busy,0)
    return dict(live=hp>0,t=t,hp=max(hp,0),shot=shot,kills=kills,alive=len(b),near=sum(8<m[0]<15 for m in b),in8=sum(m[0]<=8 for m in b),dry=dry,nb=nb)
def many(h,r,n=300,**k):
    q=[fight(h,r,rnd=random.Random(s),**k) for s in range(n)]; m=lambda f,l=q:st.mean([x[f] for x in l]) if l else float('nan')
    L=[x for x in q if x["live"]]; D=[x["t"] for x in q if not x["live"]]; dry=[x["dry"] for x in q if x["dry"]]
    return f"lives to the ice off {100*len(L)/n:3.0f}%  dies at {st.median(D) if D else 0:4.0f} s  gun empty {100*len(dry)/n:3.0f}% at {st.median(dry) if dry else 0:4.0f} s  rounds {m('shot'):4.0f}  kills {m('kills'):4.1f}  alive at the end {m('alive'):4.1f}  | of those who live: kills {m('kills',L):4.1f} rounds {m('shot',L):4.0f} health {m('hp',L):3.0f} machines left {m('alive',L):4.1f}, inside 8 m {m('in8',L):4.1f}"
if __name__=="__main__":
    print("A. THE BOT, read from the ten files")
    ROOT=sys.argv[1] if len(sys.argv)>1 else None
    if ROOT:
        for i in list(range(1,11)):
            s=open(f"{ROOT}/run{i}.txt",encoding="utf-8").read(); h0=re.search(r"raid 0 s:.*?health (\d+), warmth (\d+), rifle (\d+)\+(\d+)",s); k=re.search(r"killed (\d+) with (\d+) rounds",s); d=re.search(r"until he fell: (\d+) s, thaw ([\d.]+), wave (\d+), most alive (\d+)",s); a=re.search(r"nearest machine was ([\d.]+) m, (\d+) alive",s); w=re.search(r"in (\d+) s \(([\d.]+) m/s\), stuck.*?warmth (\d+) to (\d+)",s)
            print(f"  run {i:2}: walk {w.groups() if w else '-'}  fight starts with health, warmth, gun {h0.groups() if h0 else '-'}  kills, rounds {k.groups() if k else '-'} = {int(k[2])/int(k[1]):.1f} a kill" if k else f"  run {i:2}: walk {w.groups() if w else '-'}  no fight at the sleeper", "| fell at s, thaw, wave, most alive",d.groups() if d else '-',"| nearest, alive",a.groups() if a else '-')
    print("B. MY COUNT ON THE BOT'S TERMS: about 128 rounds, health 35, first wave 21 s after the fire")
    for h in (.15,.2,.25,.3,.35,.4,.5): print(f"  hits {h:.2f}:",many(h,128,hp0=35))
    print("   the same with version 1's rounds (585) and health 100, first wave 9.6 s, sees 35 m")
    for h in (.2,.25,.3): print(f"  hits {h:.2f}:",many(h,585,see=35,found=9.6))
    print("   ONE THING CHANGED AT A TIME, hits 0.25")
    for nm,k in (("bot's terms",dict(r=128,hp0=35)),("full health",dict(r=128,hp0=100)),("6 spare magazines",dict(r=315,hp0=35)),("both",dict(r=315,hp0=100))): r=k.pop("r"); print(f"  {nm:18}",many(.25,r,**k))
    print("C. A CAREFUL PERSON: every magazine at the crash (45 in the gun + 6 spare = 315), warm, health 100")
    for r in (128,180,225,270,315):
        for h in (.2,.25,.3,.4,.5): print(f"  rounds {r} hits {h:.2f}:",many(h,r))
    print("   hands a little slower: 1 s to the next machine")
    for h in (.25,.3,.4,.5): print(f"  315, hits {h:.2f}:",many(h,315,aim=1.))
    print("   he wakes with 43 in the rifle: 313; and after the patrol cost 62: 251")
    for q in (313,251):
        for h in (.2,.25,.3): print(f"  rounds {q} hits {h:.2f}:",many(h,q))
    print("D. waves in by the end of the thaw (120 s):",[(a+21,n) for a,n in zip(AT,N) if a+21<=120],"sum",sum(n for a,n in zip(AT,N) if a+21<=120))
    print("E. THE WALK AT NOON, coat +3")
    k=C.K; f=lambda h,cl:C.felt(C.DAY,C.DAYWIND,h=h,cloth=cl)
    print("  flat ground felt, warmth a second: coat",f(0,3),round(-k*f(0,3),3),"| made clothes",f(0,6),"| none",f(0,0))
    print("  400 m at 2.18 m/s flat: loses",round(-k*f(0,3)*400/2.18),"| 401 m in 231 s flat: loses",round(-k*f(0,3)*231))
    W=[(0,97),(30,87),(60,83),(90,73),(120,63),(150,51),(180,38),(210,21),(231,11)]
    for (a,p),(b2,q) in zip(W,W[1:]): print(f"  {a:3}-{b2:3} s: lost {p-q:2}, {(p-q)/(b2-a):.2f} a second = feels {-(p-q)/(b2-a)/k:.1f}")
    print("  felt in the coat by metres over the crash:",{h:round(f(h,3),1) for h in (0,10,20,24,30,33,34,40,60)})
    print("  in made clothes:",{h:round(f(h,6),1) for h in (0,10,20,24,30,33,34,40,60)})
    print("  what the height and the hill took:",97-11-round(-k*f(0,3)*231),"so in made clothes he arrives with about",97-(97-11-round(-k*f(0,3)*231)))
    print("  then 80 to 90 s for the tree and the wood at +24 m, coat:",[round(-k*f(24,3)*s) for s in (80,90)],"so warmth 11 is empty after",round(11/(-k*f(24,3))),"s; then health falls",round(-k*f(24,3)*1.5,2),"a second")
    print("  the same in made clothes:",round(-k*f(24,6)*90,1))
