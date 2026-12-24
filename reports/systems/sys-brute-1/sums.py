# SYS-BRUTE-1: the count of SYS-RAID-DAY-2/3 (same waves, same bites, same shooter) with big ones among the small. Only the big ones are new.
# He stands still, shoots the nearest, never dodges, never aims at the eye. A big one runs like the rest, but bites without a ticket.
import sys,os,random,statistics as st
sys.dont_write_bytecode=True; sys.path[:0]=[os.path.join(os.path.dirname(os.path.abspath(__file__)),"..","sys-raid-day-1")]
import sums as R
FOUND,SEE,AIM,DT=21.,26.,.4,.05
def plan(mode,every=5):                       # big ones in each wave
    out=[];c=0
    for w,n in enumerate(R.N):
        if mode=="none": out.append(0)
        elif mode=="wave": out.append(n//every)
        elif mode=="raid": out.append((c+n)//every-c//every)
        elif mode=="waves": out.append(1 if (w+1)%every==0 else 0)
        c+=n
    return out
def fight(h,rounds,bigs,HP=60.,HURT=28.,SPD=1.2,CYC=1.8,hb=None,swap=False,dodge=0.,rnd=random):
    t=0;hp=100.;b=[];mag=45;left=rounds-45;busy=0;shot=ks=kb=i=0;bites=[0.]*3;held=0;owed=[];sent=0;hurtB=0
    while t<120:
        t+=DT; hp=min(100,hp+.67*DT)
        while i<9 and t>=FOUND+R.AT[i]:
            B=min(bigs[i],40-len(b)); n=min(R.N[i]-(B if swap else 0),40-len(b)-B); sent+=n+B; i+=1
            for k in range(n+B):
                g=k<B; b.append([rnd.uniform(40,55),R.WALK*(SPD if g else rnd.uniform(.92,1.08)),HP if g else 20.,"B" if g else "-",0.])
        b.sort(key=lambda m:m[0]); owed=[x for x in owed if x>t]
        for m in b:
            if m[3]=="-" and m[0]<25 and held+len(owed)<12: m[3]="h"; held+=1
            if m[0]>(2.5 if m[3]=="-" else 1.): m[0]-=m[1]*DT
            if m[3]=="B" and m[0]<=1.35:
                m[4]+=DT
                if m[4]>=CYC: m[4]=0; miss=rnd.random()<dodge; hp-=0 if miss else HURT; hurtB+=0 if miss else HURT
                # the first bite comes after the wind-up of 0.8 s
                elif m[4]-DT==0: m[4]=CYC-.8
        at=sum(1 for m in b if m[3]=="h" and m[0]<=1.35)
        for k in range(3):
            if at>k:
                if bites[k]<.7<=bites[k]+DT: hp-=14
                bites[k]=(bites[k]+DT)%R.CYC
            else: bites[k]=0
        if hp<=0: break
        busy-=DT
        while busy<=0 and b and b[0][0]<SEE:
            if mag==0:
                if left<=0: break
                k=min(45,left); mag=k; left-=k; busy+=2.; continue
            mag-=1; shot+=1; busy+=1/R.RPS; m=b[0]
            if rnd.random()<(hb if hb and m[3]=="B" else h):
                m[2]-=10
                if m[2]<=0:
                    if m[3]=="h": held-=1; owed.append(t+1.5)
                    if m[3]=="B": kb+=1
                    else: ks+=1
                    b.pop(0); busy+=AIM
        busy=max(busy,0)
    return dict(live=hp>0,t=t,hp=hp,shot=shot,ks=ks,kb=kb,sent=sent,hurtB=hurtB)
def row(h,bigs,rounds=578,**k):
    q=[fight(h,rounds,bigs,rnd=random.Random(s),**k) for s in range(300)]; L=[x for x in q if x["live"]]; m=lambda f:st.mean([x[f] for x in L]) if L else float("nan")
    return f"holds {100*len(L)/300:3.0f}% | who holds: rounds {m('shot'):3.0f}, small killed {m('ks'):4.1f}, big killed {m('kb'):4.1f}, health {m('hp'):3.0f}, sent {m('sent'):4.1f}"
if __name__=="__main__":
    M=[("none","none",5),("one big a five waves","waves",5),("1 to 5, each wave alone","wave",5),("1 to 5, counted through the raid","raid",5),("1 to 10, through the raid","raid",10)]
    IN=sum(1 for a in R.AT if a+FOUND<120)
    for nm,mode,e in M: p=plan(mode,e); print(f"{nm:34}",p,"small and big before the ice is off:",sum(R.N[:IN]),sum(p[:IN]))
    print("small ones 27 / 40 / 53 sent -> big ones, 1 to 5:",27//5,40//5,53//5)
    for HP in (40,60,80,100): print("big health",HP,"= body hits",-(-HP//10),"| x1.3 a tier:",[round(HP*1.3**i) for i in range(6)])
    print("578 rounds (128 carried and the box)")
    for nm,mode,e in M:
        for h in (.2,.25,.3,.4): print(f"  {nm:34} hits {h:.2f}:",row(h,plan(mode,e)))
    print("big health, 1 to 5 through the raid, hits 0.25 and 0.30")
    for HP in (40,60,80,100): print("  ",HP,row(.25,plan("raid"),HP=HP),"||",row(.3,plan("raid"),HP=HP))
    print("he hits the big one more easily (0.25 small, 0.40 big)")
    for HP in (40,60,80): print("  ",HP,row(.25,plan("raid"),HP=HP,hb=.4))
    print("THE BIG ONE TAKES A SMALL ONE'S PLACE: every sixth machine, the raid stays 53")
    six=plan("raid",6); IN=7; print("  big ones a wave",six,"before the ice is off: small",sum(R.N[:IN])-sum(six[:IN]),"big",sum(six[:IN]),"| raids of 27, 40, 53 machines:",[(n-n//6,n//6) for n in (27,40,53)])
    for HP in (40,60,80):
        for h in (.2,.25,.3,.4): print(f"  health {HP} hits {h:.2f}:",row(h,six,HP=HP,swap=True))
    print("  health 60, he steps out of half its bites:"); [print(f"  hits {h:.2f}:",row(h,six,HP=60,swap=True,dodge=.5)) for h in (.2,.25,.3)]
    print("  health 60, one thing changed at a time, hits 0.25: speed as the small",row(.25,six,swap=True,SPD=1.),"\n   bite 14",row(.25,six,swap=True,HURT=14.),"\n   bite 42",row(.25,six,swap=True,HURT=42.),"\n   speed x1.4",row(.25,six,swap=True,SPD=1.4))
    print("  health 60, he hits the big one at 0.40 and the small at 0.25:",row(.25,six,swap=True,hb=.4))
    print("  315 rounds and no box, health 60, hits 0.25:",row(.25,six,315,swap=True))
