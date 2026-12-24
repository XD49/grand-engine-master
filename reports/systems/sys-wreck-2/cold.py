# SYS-WRECK-2: the cold on the way and in the wreck, with the game's own air (../cold_rules.py). Run: python cold.py <folder with r_1..3.pkl from stops.py>
import sys,os,pickle,numpy as np; sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..')); from cold_rules import *
D={s:pickle.load(open(f"{sys.argv[1]}/r_{s}.pkl","rb")) for s in '123'}
def legs(q):    # five legs, each a list of (height, seconds)
    X,Z,H=q['X'],q['Z'],q['H'].ravel()-q['h0']; w=np.array(q['way']); st=q['st']; c=[0]+[int(np.where(w==st[k])[0][0]) for k in('gate','before','wreck','after')]+[len(w)-1]; out=[]
    for a,b,m in zip(c,c[1:],q['legs']): p=w[a:b+1]; d=np.hypot(np.diff(X[p]),np.diff(Z[p])); out.append([(h,s) for h,s in zip(H[p][1:],d/d.sum()*m*60)])
    return out
def walk(ls,cl,wind=DAYWIND,warm=(),food=(),fw=1.5):  # warm: legs after which he stands at a fire until he is warm (1.5 min); food: legs that start with a hot ration (+4 for 4 min)
    w=hp=100.; t=0; low=100; left=0
    for n,l in enumerate(ls):
        if n in food: left=240
        for h,s in l:
            for q in range(max(1,int(np.ceil(s)))):
                ds=s/max(1,int(np.ceil(s))); T=t/60; a,v=(DAY,wind) if T<20 else (nair(T-20),nwind(T-20))
                w,hp=step(w,hp,felt(a,v,h,0,cl,4 if left>0 else 0),ds); t+=ds; left-=ds; low=min(low,w)
                if hp<=0: return f"dead {t/60:.1f}"
        if n in warm: w=100; t+=fw*60
    return f"w{w:.0f} (low {low:.0f}) h{hp:.0f} at {t/60:.0f}"
if __name__=="__main__":
    for s,q in D.items():
        L=legs(q); up=L[:3]; two=[L[3],L[4],L[4][::-1],L[3][::-1]]; hs=[q['H'].flat[q['st'][k]]-q['h0'] for k in('before','wreck','after')]+[L[4][-1][0]]
        print(f"== seed {s}: heights wing, wreck, camp, 300 m",[round(float(h)) for h in hs],"felt by day in clothes, 1.2 m/s:",[round(felt(DAY,DAYWIND,h,0,6),1) for h in hs])
        for c in (3,6,9): print(f"  day one +{c}: straight {walk(up,c)} | no wind {walk(up,c,0)} | fire at the wing {walk(up,c,warm=(1,))} | fires at the gate and the wing {walk(up,c,warm=(0,1))}")
        for c in (6,9,12,14,16,18): print(f"  day two +{c}: straight {walk(two,c)} | no wind {walk(two,c,0)} | fire at the camp both ways {walk(two,c,warm=(0,2))} | and a hot ration {walk(two,c,warm=(0,2),food=(1,))} | and a fire at the 300 m point {walk(two,c,warm=(0,1,2))}")
        print("  only to the cold camp and back, +6:",walk([two[0],two[3]],6),"| fire there:",walk([two[0],two[3]],6,warm=(0,)),"| +9:",walk([two[0],two[3]],9,warm=(0,)))
        h=hs[1]; on=lambda t:FIRE
        def gap(a,m): return lambda t:FIRE if t<a or t>=a+m else FIRE*EMBER if t<a+.55 else 0
        for c in (6,9): print(f"  night in the wreck +{c}: fed {say(night(c,on,h))} | out 1 min {say(night(c,gap(5,1),h))} | 2 min {say(night(c,gap(5,2),h))} | 3 min {say(night(c,gap(5,3),h))} | no fire {say(night(c,lambda t:0,h))} || open fire {say(night(c,lambda t:32 if nwind(t)<1.3 else OPENFIRE,h,0))}")
    print("crash +6: out 1, 2, 3 min",[say(night(6,gap(5,m))) for m in(1,2,3)],"no fire",say(night(6,lambda t:0)),"open",say(night(6,lambda t:32 if nwind(t)<1.3 else OPENFIRE,0,0)))
    print("THE PLAN: made clothes to the last gate, the flight suit from there")
    for s,q in D.items():
        L=legs(q)
        def go(ls,cs):
            w=hp=100.; t=0; r=[]
            for l,c in zip(ls,cs):
                for h,sec in l:
                    n=max(1,int(np.ceil(sec)))
                    for k in range(n):
                        T=t/60; a,v=(DAY,DAYWIND) if T<20 else (nair(T-20),nwind(T-20)); w,hp=step(w,hp,felt(a,v,h,0,c),sec/n); t+=sec/n
                        if hp<=0: return r+[f"dead {t/60:.1f}"]
                r.append(f"warmth {w:.0f} health {hp:.0f} at {t/60:.1f}")
            return r
        print(f"  seed {s}: gate, wing, wreck:",go(L[:3],(6,9,9)),"| home from the gate in the suit:",go([L[0],L[0][::-1]],(6,9))[1:],"| home from the wing in the suit:",go([L[0],L[1],L[1][::-1],L[0][::-1]],(6,9,9,9))[2:],"| day two, home from the wreck in the suit:",go([L[2][::-1],L[1][::-1],L[0][::-1]],(9,9,9))[-1])
        for c in (12,13,14,15,16,20,22,24): print(f"     the last walk and back at +{c}:",walk([L[3],L[4],L[4][::-1],L[3][::-1]],c))
    print("wood for one night: 6 pieces (Coder 3 measured 5 to 6 at the crash), 2 lie in the wreck, he brings 4 x 5 = 20 of 500")
    print("the wind chill starts at 4.8 km/h: at 1.2 m/s that is at 34 m up. Felt in clothes at 33 m %.1f, at 34 m %.1f"%(felt(DAY,DAYWIND,33,0,6),felt(DAY,DAYWIND,34,0,6)))
    print("HOW THIN IT IS: the first day and the night after it, with the suit found at the wing or already at the gate")
    def trip(ls,cs,slow=1.,wind=DAYWIND,w=100.,hp=100.,rest=()):   # rest: seconds lost at a stop, in the open
        t=0; r=[]
        for n,(l,c) in enumerate(zip(ls,cs)):
            for h,sec in l+([(l[-1][0],rest[n])] if n<len(rest) else []):
                sec*=slow; k=max(1,int(np.ceil(sec)))
                for _ in range(k):
                    T=t/60; a,v=(DAY,wind) if T<20 else (nair(T-20),nwind(T-20)*(wind/DAYWIND if T<21 else 1)); w,hp=step(w,hp,felt(a,v,h,0,c),sec/k); t+=sec/k
                    if hp<=0: return None,0,t/60,r
            r.append((round(w),round(hp),round(t/60,1)))
        return w,hp,t/60,r
    sh=lambda x: f"dead {x[2]:.1f}" if x[0] is None else f"warmth {x[0]:.0f} health {x[1]:.0f} at {x[2]:.1f}"
    def stay(w,hp,t0,h,heat,c=9):
        t=max(0,t0-20); b=t
        while t<NIGHT:
            w,hp=step(w,hp,felt(nair(t),nwind(t),h,HULL,c,heat(t)),1); t+=1/60
            if hp<=0: return f"dead after {t-b:.1f} min"
        return f"warmth {w:.0f} health {hp:.0f}"
    for s,q in D.items():
        L=legs(q)[:3]; h=q['H'].flat[q['st']['wreck']]-q['h0']
        for nm,cs in (("wing",(6,6,9)),("gate",(6,9,9))):
            a=trip(L,cs); print(f"  seed {s}, suit at the {nm}:",a[3],"|",sh(a))
            print("     slower by 4, 8, 12, 16, 20, 30%:",[sh(trip(L,cs,1+x/100)) for x in (4,8,12,16,20,30)])
            print("     a minute lost at the gate:",sh(trip(L,cs,rest=(60,))),"| wind 1.3, 1.4, 2, 3 m/s:",[sh(trip(L,cs,1,v)) for v in(1.3,1.4,2,3)])
            if a[0] is not None: print("     no fire, as he arrives:",stay(a[0],a[1],a[2],h,lambda t:0),"| lit after 1, 2 min:",[stay(a[0],a[1],a[2],h,lambda t,m=m:FIRE if t>=max(0,a[2]-20)+m else 0) for m in(1,2)])
        print("     gear +9 from the crash:",sh(trip(L,(9,9,9))),"at 1.4 m/s",sh(trip(L,(9,9,9),1,1.4)))
        on=[(5,2),(7,2)]
        print("     fire out 2 min at minute 5, 7, +9:",[say(night(9,lambda t,a=a,m=m:FIRE if t<a or t>=a+m else FIRE*EMBER if t<a+.55 else 0,h)) for a,m in on])
        g=[round(float(L[0][-1][0])),max(round(float(x)) for x,_ in L[0])]; print("     height of the gate, highest before it:",g,"| +6 to the gate at 1.4:",sh(trip(L[:1],(6,),1,1.4)))
