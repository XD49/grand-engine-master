# SYS-RAID-DAY-1. First sleeper raid, setup of 20 Dec. Numbers from the code (origin/survival/one-1, 1e017d397) unless marked GUESS.
import sys,os,random,statistics as st
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),"..")); sys.dont_write_bytecode=True
import cold_rules as C
AT=[0,22,42,60,75,86,96,103,108]; N=[2,3,5,8,10,12,13,15,16]; T0=.08*120   # first beat at thaw 0.08 of 120 s
HP,DMG,RPS,MAG,REL=20,10,10,45,2.0; SPARE=12; BOX=10; CAP=40; WALK=2.18
BITE,BT,CYC=14,3,1.0+.3        # 0.4 wind-up + 0.6 rest, + 0.3 s to step in (GUESS)
AIM=.4; SEE=35.                # GUESS: seconds to swing to the next machine; m at which he starts to shoot
def fight(h,deck=False,rnd=random,dt=.05,aim=AIM,see=SEE,tmax=240,every=False):
    # a machine: [distance to him, speed, health, role, seconds at the wood]. Role "h" = holds one of the 12 hunt tickets, kept until it dies.
    t=0;hp=100.;b=[];mag=MAG;busy=0;shot=kills=i=sent=top=wood=0;bites=[0.]*BT;gn=0.;wall=fw=None;held=0;owed=[];at120=None
    while t<tmax:
        t+=dt; hp=min(100,hp+.67*dt)
        while i<9 and t<120 and t>=T0+AT[i]:
            n=min(N[i],CAP-len(b)); sent+=n; i+=1
            for _ in range(n): b.append([rnd.uniform(40,55),WALK*rnd.uniform(.92,1.08),HP,rnd.choices("fwg",(45,35,20))[0],0.])
        if at120 is None and t>=120:
            at120=len(b); b=[m for m in b if m[0]>8]        # the last blast kills inside 8 m
            for m in b:
                if m[0]<16: m[0]+=6
        top=max(top,len(b)); b.sort(key=lambda m:m[0]); owed=[x for x in owed if x>t]
        for m in b:
            if m[3]!="h" and m[0]<25 and held+len(owed)<12: m[3]="h"; held+=1
            H=m[3]=="h"
            if m[0]>(1.0 if H else 2.5): m[0]-=m[1]*dt
            elif m[3]=="f" and t<120:
                m[4]+=dt
                if m[4]>4.5/m[1]: m[4]=-10; wood+=1; fw=fw or t
            if deck and (H or m[3]=="w") and m[0]<=2.5: gn+=dt*6
        if deck and wall is None and gn>=60*3: wall=t       # GUESS: three pieces (60 health each) gone = he falls
        atHim=sum(1 for m in b if m[3]=="h" and m[0]<=1.35)
        if not deck or wall:
            for k in range(BT):
                if atHim>k:
                    if bites[k]<.7<=bites[k]+dt: hp-=BITE
                    bites[k]=(bites[k]+dt)%CYC
                else: bites[k]=0
        if hp<=0 or (t>120 and not b): break
        busy-=dt
        while busy<=0 and b and b[0][0]<see:
            if mag==0:
                if shot>=(1+SPARE+BOX)*MAG: break
                mag=MAG; busy+=REL; continue
            mag-=1; shot+=1; busy+=1/RPS
            if rnd.random()<h:
                b[0][2]-=DMG
                if b[0][2]<=0:
                    if b[0][3]=="h": held-=1; owed.append(t+1.5)
                    b.pop(0); kills+=1; busy+=aim
        busy=max(busy,0)
    return dict(dead=t if hp<=0 else None,shot=shot,kills=kills,top=top,wood=wood,fw=fw,sent=sent,wall=wall,hp=max(hp,0),end=t,at120=at120 or 0)
def many(h,n=300,**k):
    r=[fight(h,rnd=random.Random(s),**k) for s in range(n)]; m=lambda q:st.mean(x[q] for x in r)
    d=[x["dead"] for x in r if x["dead"]]; w=[x["wall"] for x in r if x["wall"]]; f=[x["fw"] for x in r if x["fw"]]
    th=sum(1 for x in r if not x["dead"] or x["dead"]>120)
    return f"alive at the thaw {100*th/n:3.0f}%, to the end {100-100*len(d)/n:3.0f}%  dies at {st.median(d) if d else 0:4.0f} s  health left {st.mean([x['hp'] for x in r if not x['dead']] or [0]):3.0f}  rounds {m('shot'):4.0f}  kills {m('kills'):3.0f} of {m('sent'):3.0f}  most alive {m('top'):3.0f}  alive at the thaw {st.mean([x['at120'] for x in r if x['at120']] or [0]):3.0f}  over at {m('end'):3.0f} s  wood pulled {m('wood'):4.1f}, first {st.median(f) if f else 0:3.0f} s"+(f"  deck falls {100*len(w)/n:3.0f}% at {st.median(w) if w else 0:.0f} s" if k.get('deck') else "")
if __name__=="__main__":
    print("machines",sum(N),"rounds for all",sum(N)*2,"carried",13*MAG,"with the box",23*MAG,"hit share that just empties carried",round(sum(N)*2/(13*MAG),2),"with box",round(sum(N)*2/(23*MAG),2))
    for d in (0,1):
        print("ON A DECK two pieces high" if d else "ON THE SNOW, no wall")
        for h in (.1,.15,.2,.25,.3,.4,.5,.7): print(f" hit {h:.2f}",many(h,deck=bool(d)))
    print("guess check, hit .3 on the snow:")
    for a,s in ((.25,35),(.7,35),(1.,35),(.4,25),(.4,45)): print("  swing",a,"see",s,many(.3,aim=a,see=s)); 
    for h in (.2,.3,.4): print("  swing 1.0 hit",h,many(h,aim=1.))
    print("three biters kill 100 health in", 'about',round(-(-100//(BITE*BT))*CYC-.6,1),"s after the first is in reach; slowest one",C.K)
    print("COLD. day, standing, minutes until warmth is empty:",{n:(round(100/(C.K*-C.felt(C.DAY,C.DAYWIND,cloth=c))/60,1) if C.felt(C.DAY,C.DAYWIND,cloth=c)<0 else "never") for n,c in (("coat",3),("made",6),("suit",9),("none",0))})
    # dusk: warm at the fire, light it at clock t0, 0.5 min to catch, 2 min thaw, 0.5 min take, then the walk home 400 m with no fire
    for spd,nm in ((2.18,"firm snow 3.1 min"),(1.2,"deep snow 5.6 min")):
        for n,c in (("coat",3),("made",6),("suit",9)):
            out=[]
            for q in range(-40,13):
                t0=q*.25; w=hp=100.; t=t0; end=t0+3; home=end+400/spd/60; dead=False
                while t<home:
                    heat=C.openfire(max(1.3,C.nwind(t)))*.5 if t<end else 0   # GUESS: he stands where half the fire's warmth reaches
                    w,hp=C.step(w,hp,C.felt(C.nair(t),C.nwind(t),cloth=c,heat=heat),1); t+=1/60
                    if hp<=0: dead=True;break
                out.append((t0,w,hp,dead))
            f=lambda m:(f"{int(m//1)*-1 if 0 else round(-m,2)} min before 19:00" if m<0 else f"{round(m,2)} min after 19:00")
            def last(cond):
                L=None
                for o in out:
                    if cond(o): L=o[0]
                    else: break
                return f(L) if L is not None else "never"
            print(nm,n,"last light with warmth left at home:",last(lambda o:o[1]>0),"| last light that he lives:",last(lambda o:not o[3]),"| lit at 19:00: warmth",round(out[40][1]),"health",round(out[40][2]))
    # by day the way out AND home in the coat, no fire before
    for spd in (2.18,1.2): 
        w=100-C.K*3*400/spd; print("day, coat: warmth after 400 m at",spd,round(w))
    print("dies in the open from full warmth, light clothes 6, no fire, from 21:00/24:00:",[round(C.night(6,lambda t:0,shelter=0,t0=m*C.HOUR)[0]-m*C.HOUR,1) for m in (0,1,2,5)])
    print("STAYING at the sleeper's fire all night, fed, (full warmth / half):")
    for n,c in (("coat",3),("made",6),("suit",9)):
        for sh in (0,.42,.59,.75): print(" ",n,"wind cut",sh,"|",*[C.say(C.night(c,lambda t,k=k,sh=sh:C.openfire(max(1.3,C.nwind(t)*(1-.85*sh)))*k,shelter=sh)) for k in (1,.5)],sep="  ")
    runs="1 1 0 1  0 1 1 0 1 1 1 0  1 0  1 1 1 1 1 1 0 1 1 1".split(); print("bot runs out to 150 m (siege_escape_runs.txt):",runs.count("1"),"of",len(runs),"lived")
    k=12*60/20; print("clock of a light m min before 19:00 (20 min of day = 07:00 to 19:00):",{m:f"{int((19*60-m*k)//60)}:{int((19*60-m*k)%60):02d}" for m in (6.75,6.25,5.5,5.25,4.5,3.75,3.5,3,2.75,2)})
    print("no walls against walls: one 1 m piece has 60 health; one machine 6 a second = 10 s, four = 2.5 s")
    print("ring: 1 m cells. U of 3 sides 5+5+5 m = 15 pieces, two high = 30 pieces,",30*3,"sticks; six pieces one high =",6*3)
